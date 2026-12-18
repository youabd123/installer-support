import { useState } from 'react'

export default function ProductInvestigationCell({ row, token, onFlagged }) {
  const [isSaving, setIsSaving] = useState(false)
  const [hasError, setHasError] = useState(false)

  async function handleFlag() {
    setIsSaving(true)
    setHasError(false)

    const params = new URLSearchParams({
      model: row.model,
      firmwareVersion: row.firmwareVersion,
    })

    try {
      const response = await fetch(`/api/statistics/products/flag?${params}`, {
        method: 'POST',
        headers: { Authorization: `Bearer ${token}` },
      })

      if (!response.ok) {
        throw new Error(`HTTP ${response.status}`)
      }

      onFlagged()
    } catch {
      setHasError(true)
    } finally {
      setIsSaving(false)
    }
  }

  return (
    <td>
      {row.underInvestigation ? (
        <span>Under utredning</span>
      ) : (
        <button type="button" onClick={handleFlag} disabled={isSaving}>
          {isSaving ? 'Sparar…' : 'Flagga för utredning'}
        </button>
      )}

      {hasError && <p role="alert">Det gick inte att flagga produkten.</p>}
    </td>
  )
}