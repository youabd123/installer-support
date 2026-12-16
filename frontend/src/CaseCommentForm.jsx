import { useState } from 'react'

export default function CaseCommentForm({ caseId, token, onCommentAdded }) {
  const [isSending, setIsSending] = useState(false)
  const [error, setError] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()

    const form = event.currentTarget
    const values = new FormData(form)
    const message = String(values.get('message') ?? '').trim()

    if (!message) {
      setError('Skriv en kommentar innan du skickar.')
      return
    }

    setError('')
    setIsSending(true)

    try {
      const response = await fetch(`/api/cases/${caseId}/comments`, {
        method: 'POST',
        headers: {
          Authorization: `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ message }),
      })

      if (!response.ok) {
        setError('Det gick inte att skicka kommentaren. Försök igen.')
        return
      }

      const savedComment = await response.json()
      onCommentAdded(savedComment)
      form.reset()
    } catch {
      setError('Kunde inte nå API:t. Försök igen.')
    } finally {
      setIsSending(false)
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <div>
        <label htmlFor="case-comment">Ny kommentar</label>
        <textarea id="case-comment" name="message" rows={3} required disabled={isSending} />
      </div>
      <button type="submit" disabled={isSending}>
        {isSending ? 'Skickar…' : 'Skicka kommentar'}
      </button>
      {error && <p role="alert">{error}</p>}
    </form>
  )
}