import { useState } from 'react'

export default function CreateCaseForm({ installations, token, onCreated }) {
  const [isSaving, setIsSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState(false)

  async function handleSubmit(event) {
    event.preventDefault()

    const form = event.currentTarget
    const values = new FormData(form)
    const installationId = Number(values.get('installationId'))
    const title = String(values.get('title') ?? '').trim()
    const symptom = values.get('symptom')
    const description = String(values.get('description') ?? '').trim()
    const problemStartedAt = new Date(String(values.get('problemStartedAt') ?? ''))
    const customerAffected = values.get('customerAffected')

    setSuccess(false)
    if (
      installationId <= 0 ||
      !title ||
      !symptom ||
      !description ||
      Number.isNaN(problemStartedAt.getTime()) ||
      !['true', 'false'].includes(customerAffected)
    ) {
      setError('Fyll i alla uppgifter innan du skickar ärendet.')
      return
    }

    setError('')
    setIsSaving(true)

    try {
      const response = await fetch('/api/cases', {
        method: 'POST',
        headers: {
          Authorization: `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          installationId,
          title,
          symptom,
          description,
          problemStartedAt: problemStartedAt.toISOString(),
          customerAffected: customerAffected === 'true',
        }),
      })

      if (!response.ok) {
        setError('Det gick inte att skapa ärendet. Kontrollera uppgifterna och försök igen.')
        return
      }

      const createdCase = await response.json()
      onCreated(createdCase)
      form.reset()
      setSuccess(true)
    } catch {
      setError('Kunde inte nå API:t. Försök igen.')
    } finally {
      setIsSaving(false)
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <fieldset disabled={isSaving}>
        <legend>Skapa supportärende</legend>

        <div>
          <label htmlFor="create-installation">Installation</label>
          <select id="create-installation" name="installationId" defaultValue="" required>
            <option value="">Välj installation</option>
            {installations.map((installation) => (
              <option key={installation.installationId} value={installation.installationId}>
                {installation.alias} ({installation.referenceNumber})
              </option>
            ))}
          </select>
        </div>

        <div>
          <label htmlFor="create-title">Rubrik</label>
          <input id="create-title" name="title" required />
        </div>

        <div>
          <label htmlFor="create-symptom">Symtom</label>
          <select id="create-symptom" name="symptom" defaultValue="" required>
            <option value="">Välj symtom</option>
            <option>Belysningen svarar inte</option>
            <option>Problem med appen</option>
            <option>Problem med anslutningen</option>
            <option>Annat</option>
          </select>
        </div>

        <div>
          <label htmlFor="create-description">Beskriv problemet</label>
          <textarea id="create-description" name="description" rows={3} required />
        </div>

        <div>
          <label htmlFor="create-started-at">När började problemet?</label>
          <input id="create-started-at" name="problemStartedAt" type="datetime-local" required />
        </div>

        <div>
          <label htmlFor="create-customer-affected">Är slutkunden påverkad?</label>
          <select id="create-customer-affected" name="customerAffected" defaultValue="" required>
            <option value="">Välj Ja eller Nej</option>
            <option value="true">Ja</option>
            <option value="false">Nej</option>
          </select>
        </div>

        <button type="submit">{isSaving ? 'Skickar…' : 'Skapa ärende'}</button>
      </fieldset>

      {error && <p role="alert">{error}</p>}
      {success && <p role="status">Ärendet är skapat.</p>}
    </form>
  )
}