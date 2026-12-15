import { useState } from 'react'

export default function CaseCloseForm({ caseId, token, onClosed }) {
  const [isSaving, setIsSaving] = useState(false)
  const [saveError, setSaveError] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()

    const formData = new FormData(event.currentTarget)
    const solution = String(formData.get('solution') ?? '').trim()
    const outcome = formData.get('outcome')

    if (!solution || !outcome) {
      setSaveError('Beskriv lösningen och välj ett utfall.')
      return
    }

    setSaveError('')
    setIsSaving(true)

    try {
      const response = await fetch(`/api/cases/${caseId}/close`, {
        method: 'POST',
        headers: {
          Authorization: `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ solution, outcome }),
      })

      if (response.status === 409) {
        setSaveError('Ärendet är redan avslutat.')
        return
      }

      if (!response.ok) {
        setSaveError('Det gick inte att avsluta ärendet.')
        return
      }

      onClosed(caseId)
    } catch {
      setSaveError('Kunde inte nå API:t. Försök igen.')
    } finally {
      setIsSaving(false)
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <fieldset disabled={isSaving}>
        <legend>Avsluta ärende</legend>

        <label htmlFor="case-solution">Lösning</label>
        <textarea id="case-solution" name="solution" rows={3} required />

        <label htmlFor="case-outcome">Utfall</label>
        <select id="case-outcome" name="outcome" defaultValue="" required>
          <option value="">Välj utfall</option>
          <option value="Löst på distans">Löst på distans</option>
          <option value="Återbesök behövs">Återbesök behövs</option>
          <option value="Produktbyte">Produktbyte</option>
        </select>

        <button type="submit">{isSaving ? 'Avslutar…' : 'Avsluta'}</button>
      </fieldset>

      {saveError && <p role="alert">{saveError}</p>}
    </form>
  )
}