import { useEffect, useState } from 'react'

function useCaseData(path, token) {
  const [data, setData] = useState(null)
  const [hasError, setHasError] = useState(false)

  useEffect(() => {
    const controller = new AbortController()

    async function loadData() {
      try {
        const response = await fetch(path, {
          headers: { Authorization: `Bearer ${token}` },
          signal: controller.signal,
        })

        if (!response.ok) {
          throw new Error(`HTTP ${response.status}`)
        }

        setData(await response.json())
      } catch {
        if (!controller.signal.aborted) {
          setHasError(true)
        }
      }
    }

    loadData()
    return () => controller.abort()
  }, [path, token])

  return { data, setData, hasError }
}

function CaseDetails({ caseId, token, canChangeStatus, onStatusChanged }) {
  const { data: details, setData: setDetails, hasError } =
    useCaseData(`/api/cases/${caseId}`, token)
  const [isSaving, setIsSaving] = useState(false)
  const [saveError, setSaveError] = useState('')

  async function handleStatusChange(event) {
    event.preventDefault()
    const status = new FormData(event.currentTarget).get('status')
    setSaveError('')
    setIsSaving(true)

    try {
      const response = await fetch(`/api/cases/${caseId}/status`, {
        method: 'PATCH',
        headers: {
          Authorization: `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ status }),
      })

      if (response.status === 409) {
        setSaveError('Ärendet är redan avslutat.')
        return
      }

      if (!response.ok) {
        throw new Error(`HTTP ${response.status}`)
      }

      setDetails((current) => ({ ...current, status }))
      onStatusChanged(caseId, status)
    } catch {
      setSaveError('Det gick inte att spara statusen.')
    } finally {
      setIsSaving(false)
    }
  }

  if (hasError) return <p role="alert">Det gick inte att öppna ärendet.</p>
  if (details === null) return <p role="status">Laddar ärendedetaljer…</p>

  return (
    <section aria-labelledby="case-title">
      <h2 id="case-title">{details.title}</h2>

      <dl>
        <dt>Installation</dt>
        <dd>{details.installationAlias}</dd>
        <dt>Problembeskrivning</dt>
        <dd>{details.description}</dd>
        <dt>Status</dt>
        <dd aria-live="polite">{details.status}</dd>
      </dl>

      {canChangeStatus && details.status !== 'Avslutad' && (
        <form onSubmit={handleStatusChange}>
          <label htmlFor="case-status">Ny status</label>
          <select id="case-status" name="status" defaultValue="" required disabled={isSaving}>
            <option value="">Välj status</option>
            <option value="Hanteras">Hanteras</option>
            <option value="Väntar på elektriker">Väntar på elektriker</option>
          </select>
          <button type="submit" disabled={isSaving}>
            {isSaving ? 'Sparar…' : 'Spara status'}
          </button>
          {saveError && <p role="alert">{saveError}</p>}
        </form>
      )}

      <h3>Kommentarer</h3>
      {details.comments.length === 0 ? (
        <p>Det finns inga kommentarer ännu.</p>
      ) : (
        <ul>
          {details.comments.map((comment) => (
            <li key={comment.commentId}>{comment.message}</li>
          ))}
        </ul>
      )}
    </section>
  )
}

export default function SupportQueue({ token, canChangeStatus }) {
  const [selectedCaseId, setSelectedCaseId] = useState(null)
  const { data: cases, setData: setCases, hasError } = useCaseData('/api/cases', token)

  function updateStatusInQueue(caseId, status) {
    setCases((current) => current.map((item) =>
      item.supportCaseId === caseId ? { ...item, status } : item,
    ))
  }

  if (hasError) return <p role="alert">Det gick inte att hämta ärendena.</p>
  if (cases === null) return <p role="status">Laddar ärenden…</p>
  if (cases.length === 0) return <p>Det finns inga ärenden att visa.</p>

  return (
    <>
      <ol>
        {cases.map((item) => (
          <li key={item.supportCaseId}>
            <button
              type="button"
              aria-pressed={selectedCaseId === item.supportCaseId}
              onClick={() => setSelectedCaseId(item.supportCaseId)}
            >
              {item.title} – {item.status}
            </button>
          </li>
        ))}
      </ol>

      {selectedCaseId !== null && (
        <CaseDetails
          key={selectedCaseId}
          caseId={selectedCaseId}
          token={token}
          canChangeStatus={canChangeStatus}
          onStatusChanged={updateStatusInQueue}
        />
      )}
    </>
  )
}