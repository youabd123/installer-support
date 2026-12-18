import { useEffect, useState } from 'react'

export default function CaseTransferForm({ caseId, token }) {
  const [colleagues, setColleagues] = useState(null)
  const [hasLoadError, setHasLoadError] = useState(false)
  const [assignedToUserId, setAssignedToUserId] = useState('')
  const [isSaving, setIsSaving] = useState(false)
  const [feedback, setFeedback] = useState(null)

  useEffect(() => {
    const controller = new AbortController()

    async function loadColleagues() {
      try {
        const response = await fetch('/api/cases/support-colleagues', {
          headers: { Authorization: `Bearer ${token}` },
          signal: controller.signal,
        })

        if (!response.ok) throw new Error()

        setColleagues(await response.json())
      } catch {
        if (!controller.signal.aborted) setHasLoadError(true)
      }
    }

    loadColleagues()
    return () => controller.abort()
  }, [token])

  async function handleSubmit(event) {
    event.preventDefault()
    if (!assignedToUserId || isSaving) return

    setFeedback(null)
    setIsSaving(true)

    try {
      const query = new URLSearchParams({ assignedToUserId })
      const response = await fetch(`/api/cases/${caseId}/transfer?${query}`, {
        method: 'PATCH',
        headers: { Authorization: `Bearer ${token}` },
      })

      if (!response.ok) throw new Error()

      setAssignedToUserId('')
      setFeedback({ text: 'Ärendet har lämnats över.', isError: false })
    } catch {
      setFeedback({ text: 'Det gick inte att lämna över ärendet.', isError: true })
    } finally {
      setIsSaving(false)
    }
  }

  if (hasLoadError) return <p role="alert">Det gick inte att hämta supportkollegorna.</p>
  if (colleagues === null) return <p role="status">Hämtar supportkollegor…</p>
  if (colleagues.length === 0) return <p>Det finns inga supportkollegor att lämna över till.</p>

  return (
    <form onSubmit={handleSubmit}>
      <fieldset disabled={isSaving}>
        <legend>Överlämna ärende</legend>
        <label>
          Kollegan som tar över
          <select
            value={assignedToUserId}
            onChange={(event) => setAssignedToUserId(event.target.value)}
            required
          >
            <option value="">Välj kollega</option>
            {colleagues.map((colleague) => (
              <option key={colleague.userId} value={colleague.userId}>
                {colleague.fullName}
              </option>
            ))}
          </select>
        </label>
        <button type="submit" disabled={!assignedToUserId}>
          {isSaving ? 'Sparar…' : 'Lämna över'}
        </button>
      </fieldset>
      {feedback && <p role={feedback.isError ? 'alert' : 'status'}>{feedback.text}</p>}
    </form>
  )
}