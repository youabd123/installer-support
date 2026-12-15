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

  return { data, hasError }
}

function CaseDetails({ caseId, token }) {
  const { data: details, hasError } = useCaseData(`/api/cases/${caseId}`, token)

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
        <dd>{details.status}</dd>
      </dl>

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

export default function SupportQueue({ token }) {
  const [selectedCaseId, setSelectedCaseId] = useState(null)
  const { data: cases, hasError } = useCaseData('/api/cases', token)

  if (hasError) return <p role="alert">Det gick inte att hämta ärendena.</p>
  if (cases === null) return <p role="status">Laddar ärenden…</p>
  if (cases.length === 0) return <p>Det finns inga öppna ärenden.</p>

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
        <CaseDetails key={selectedCaseId} caseId={selectedCaseId} token={token} />
      )}
    </>
  )
}