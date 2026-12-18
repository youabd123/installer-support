import { useEffect, useState } from 'react'
import CaseCloseForm from './CaseCloseForm.jsx'
import CreateCaseForm from './CreateCaseForm.jsx'
import CaseCommentForm from './CaseCommentForm.jsx'
import ProductInvestigationCell from './ProductInvestigationCell.jsx'
import CaseTransferForm from './CaseTransferForm.jsx'
import CaseReopenButton from './CaseReopenButton.jsx'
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
function CaseProductForm({ caseId, installationId, installationProductId, token }) {
  const { data: products, hasError } =
    useCaseData(`/api/installations/${installationId}/products`, token)

  const [linkedProductId, setLinkedProductId] =
    useState(String(installationProductId ?? ''))
  const [selectedProductId, setSelectedProductId] =
    useState(String(installationProductId ?? ''))
  const [isSaving, setIsSaving] = useState(false)
  const [saveError, setSaveError] = useState('')

  async function handleSave(event) {
    event.preventDefault()
    setSaveError('')
    setIsSaving(true)

    try {
      const response = await fetch(`/api/cases/${caseId}/product`, {
        method: 'PATCH',
        headers: {
          Authorization: `Bearer ${token}`,
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({
          installationProductId: Number(selectedProductId),
        }),
      })

      if (!response.ok) {
        throw new Error(`HTTP ${response.status}`)
      }

      setLinkedProductId(selectedProductId)
    } catch {
      setSaveError('Det gick inte att koppla produkten till ärendet.')
    } finally {
      setIsSaving(false)
    }
  }

  if (hasError) return <p role="alert">Det gick inte att hämta produkterna.</p>
  if (products === null) return <p role="status">Laddar produkter…</p>
  if (products.length === 0) return <p>Installationen saknar produkter.</p>

  const linkedProduct = products.find(
    (product) => String(product.installationProductId) === linkedProductId,
  )

  return (
    <form onSubmit={handleSave}>
      <p aria-live="polite">
        {linkedProduct
          ? `${linkedProduct.name} är kopplad till ärendet.`
          : 'Ingen produkt är kopplad till ärendet.'}
      </p>

      <label htmlFor="case-product">Produkt</label>
      <select
        id="case-product"
        value={selectedProductId}
        onChange={(event) => setSelectedProductId(event.target.value)}
        disabled={isSaving}
        required
      >
        <option value="">Välj produkt</option>
        {products.map((product) => (
          <option key={product.installationProductId} value={product.installationProductId}>
            {product.name} ({product.model})
          </option>
        ))}
      </select>
      <button
        type="submit"
        disabled={isSaving || !selectedProductId || selectedProductId === linkedProductId}
      >
        {isSaving ? 'Sparar…' : 'Spara produkt'}
      </button>

      {saveError && <p role="alert">{saveError}</p>}
    </form>
  )
}
function CaseDetails({ caseId, token, canChangeStatus, onStatusChanged, onClosed }) {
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
{canChangeStatus && (
  <CaseProductForm
    caseId={caseId}
    installationId={details.installationId}
    installationProductId={details.installationProductId}
    token={token}
  />
)}
            {canChangeStatus && details.status !== 'Avslutad' && (
        <>
          <CaseTransferForm caseId={caseId} token={token} />
          <CaseCloseForm caseId={caseId} token={token} onClosed={onClosed} />
        </>
      )}
            {canChangeStatus && details.status === 'Avslutad' && details.reopenRequest && (
        <>
          <p>Återöppning begärd</p>
          <CaseReopenButton
            caseId={caseId}
            token={token}
            onSuccess={() => {
              setDetails((current) => ({
                ...current,
                status: 'Hanteras',
                reopenRequest: false,
              }))
              onStatusChanged?.(caseId, 'Hanteras')
            }}
          />
        </>
      )}

      {!canChangeStatus && details.status === 'Avslutad' && (
        details.reopenRequest ? (
          <p role="status">Begäran om återöppning har skickats.</p>
        ) : (
          <CaseReopenButton
            caseId={caseId}
            token={token}
            requestOnly
            onSuccess={() => {
              setDetails((current) => ({ ...current, reopenRequest: true }))
            }}
          />
        )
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
           {!canChangeStatus && (
        <CaseCommentForm
          caseId={caseId}
          token={token}
          onCommentAdded={(comment) => setDetails((current) => ({
            ...current,
            comments: [...current.comments, comment],
          }))}
        />
      )}
    </section>
  )
}

function AvoidedVisits({ token }) {
  const { data, hasError } = useCaseData('/api/statistics/avoided-visits', token)

  if (hasError) return <p role="alert">Det gick inte att hämta antalet undvikna återbesök.</p>
  if (data === null) return <p role="status">Laddar antal undvikna återbesök…</p>

  return <p>Undvikna återbesök: <strong>{data.count}</strong></p>
}
export function ProductStatistics({ token }) {
  const [search, setSearch] = useState({ query: '', id: 0 })
  const [dateError, setDateError] = useState('')

  const path = search.query
    ? `/api/statistics/products?${search.query}`
    : '/api/statistics/products'

  function applySearch(query) {
    setDateError('')
    setSearch((current) => ({ query, id: current.id + 1 }))
  }
  function refreshStatistics() {
    setSearch((current) => ({ ...current, id: current.id + 1 }))
  }
  function handleSearch(event) {
    event.preventDefault()

    const formData = new FormData(event.currentTarget)
    const fromDate = formData.get('fromDate')
    const toDate = formData.get('toDate')

    if (fromDate && toDate && fromDate > toDate) {
      setDateError('Från-datum får inte vara senare än till-datum.')
      return
    }

    const params = new URLSearchParams()

    for (const [name, value] of formData) {
      const trimmedValue = String(value).trim()
      if (trimmedValue) {
        params.set(name, trimmedValue)
      }
    }

    applySearch(params.toString())
  }

  return (
    <>
      <form onSubmit={handleSearch} onReset={() => applySearch('')}>
        <fieldset>
          <legend>Filtrera produktstatistik</legend>

          <div>
            <label>
              Produktmodell
              <input name="model" type="text" />
            </label>
          </div>

          <div>
            <label>
              Firmwareversion
              <input name="firmwareVersion" type="text" />
            </label>
          </div>

          <div>
            <label>
              Från-datum (UTC)
              <input name="fromDate" type="date" />
            </label>
          </div>

          <div>
            <label>
              Till-datum (UTC)
              <input name="toDate" type="date" />
            </label>
          </div>

          <button type="submit">Filtrera</button>
          <button type="reset">Rensa filter</button>
          {dateError && <p role="alert">{dateError}</p>}
        </fieldset>
      </form>

      <ProductStatisticsResults
        key={search.id}
        path={path}
        token={token}
        hasFilters={search.query !== ''}
        onFlagged={refreshStatistics}
      />
    </>
  )
}

function ProductStatisticsResults({ path, token, hasFilters, onFlagged }) {
  const { data: statistics, hasError } = useCaseData(path, token)

  if (hasError) {
    return <p role="alert">Det gick inte att hämta produktstatistiken.</p>
  }

  if (statistics === null) {
    return <p role="status">Laddar produktstatistik…</p>
  }

  if (statistics.length === 0) {
    return (
      <p role="status">
        {hasFilters
          ? 'Inga ärenden matchar filtren.'
          : 'Det finns ingen produktstatistik att visa.'}
      </p>
    )
  }

  return (
    <table>
      <thead>
        <tr>
          <th scope="col">Produktmodell</th>
          <th scope="col">Firmwareversion</th>
          <th scope="col">Antal ärenden</th>
        <th scope="col">Utredningsstatus</th>
        </tr>
      </thead>
      <tbody>
        {statistics.map((row) => (
          <tr key={JSON.stringify([row.model, row.firmwareVersion])}>
            <td>{row.model}</td>
            <td>{row.firmwareVersion}</td>
            <td>{row.caseCount}</td>
             <ProductInvestigationCell row={row} token={token} onFlagged={onFlagged} />
          </tr>
        ))}
      </tbody>
    </table>
  )
}
function CompanyCaseForm({ token, onCreated }) {
  const { data: installations, hasError } = useCaseData('/api/installations', token)

  if (hasError) return <p role="alert">Det gick inte att hämta installationerna.</p>
  if (installations === null) return <p role="status">Laddar installationer…</p>
  if (installations.length === 0) return <p>Ditt företag har inga installationer att välja.</p>

  return <CreateCaseForm installations={installations} token={token} onCreated={onCreated} />
}

export default function SupportQueue({ token, canChangeStatus }) {
  const [selectedCaseId, setSelectedCaseId] = useState(null)
  const [statisticsVersion, setStatisticsVersion] = useState(0)
  const { data: cases, setData: setCases, hasError } = useCaseData('/api/cases', token)

  function updateStatusInQueue(caseId, status) {
    setCases((current) => current.map((item) =>
      item.supportCaseId === caseId ? { ...item, status } : item,
    ))
  }

  function removeClosedCase(caseId) {
    setCases((current) => current.filter((item) => item.supportCaseId !== caseId))
    setSelectedCaseId((current) => current === caseId ? null : current)
    setStatisticsVersion((current) => current + 1)
  }

  if (hasError) return <p role="alert">Det gick inte att hämta ärendena.</p>
  if (cases === null) return <p role="status">Laddar ärenden…</p>

  return (
    <>
      {canChangeStatus && <AvoidedVisits key={statisticsVersion} token={token} />}
      {!canChangeStatus && (
        <CompanyCaseForm
          token={token}
          onCreated={(createdCase) => setCases((current) => [createdCase, ...current])}
        />
      )}
      {cases.length === 0 ? (
        <p>Det finns inga ärenden att visa.</p>
      ) : (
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
      )}

      {selectedCaseId !== null && (
        <CaseDetails
          key={selectedCaseId}
          caseId={selectedCaseId}
          token={token}
          canChangeStatus={canChangeStatus}
          onStatusChanged={updateStatusInQueue}
          onClosed={removeClosedCase}
        />
      )}
    </>
  )
}