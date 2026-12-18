import { useState } from 'react'

export default function CaseReopenButton({ caseId, token, onSuccess, requestOnly = false }) {
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')

  const action = requestOnly ? 'reopen-request' : 'reopen'
  const buttonText = requestOnly ? 'Begär återöppning' : 'Återöppna ärende'
  const errorText = requestOnly
    ? 'Det gick inte att skicka begäran.'
    : 'Det gick inte att återöppna ärendet.'

  async function handleClick() {
    setIsSaving(true)
    setError('')

    try {
      const response = await fetch(`/api/cases/${caseId}/${action}`, {
        method: 'POST',
        headers: { Authorization: `Bearer ${token}` },
      })

      if (!response.ok) {
        const message = requestOnly && response.status === 400
          ? await response.text()
          : ''
        setError(message || errorText)
        return
      }

      onSuccess()
    } catch {
      setError(errorText)
    } finally {
      setIsSaving(false)
    }
  }

  return (
    <>
      <button type="button" onClick={handleClick} disabled={isSaving}>
        {isSaving ? 'Sparar…' : buttonText}
      </button>
      {error && <p role="alert">{error}</p>}
    </>
  )
}