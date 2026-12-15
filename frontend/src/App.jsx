import { useState } from 'react'
import SupportQueue, { ProductStatistics } from './SupportQueue.jsx'

export default function App() {
  const [session, setSession] = useState(null)
  const [error, setError] = useState('')
  const [isSigningIn, setIsSigningIn] = useState(false)

  async function handleLogin(event) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    setError('')
    setIsSigningIn(true)

    try {
      const response = await fetch('/api/auth/login', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          email: form.get('email'),
          password: form.get('password'),
        }),
      })

      if (!response.ok) {
        setError(response.status === 401
          ? 'Kontrollera e-postadressen och lösenordet.'
          : 'Det gick inte att logga in. Försök igen.')
        return
      }

      const login = await response.json()

            if (!['Support', 'Elektriker', 'Kvalitet'].includes(login.role)) {
        setError('Det här kontot saknar behörighet till appen.')
        return
      }

      setSession(login)
    } catch {
      setError('Kunde inte nå API:t. Kontrollera att det körs.')
    } finally {
      setIsSigningIn(false)
    }
  }
  if (session?.role === 'Kvalitet') {
    return (
      <main>
        <h1>Produktstatistik</h1>
        <ProductStatistics token={session.token} />
      </main>
    )
  }

  return (
    <main>
      <h1>{session?.role === 'Elektriker' ? 'Mina ärenden' : 'Inkommande ärenden'}</h1>

      {session ? (
        <SupportQueue token={session.token} canChangeStatus={session.role === 'Support'} />
      ) : (
        <form onSubmit={handleLogin}>
          <div>
            <label htmlFor="email">E-post</label>
            <input id="email" name="email" type="email" autoComplete="username" required />
          </div>
          <div>
            <label htmlFor="password">Lösenord</label>
            <input id="password" name="password" type="password" autoComplete="current-password" required />
          </div>
          <button type="submit" disabled={isSigningIn}>
            {isSigningIn ? 'Loggar in…' : 'Logga in'}
          </button>
          {error && <p role="alert">{error}</p>}
        </form>
      )}
    </main>
  )
}