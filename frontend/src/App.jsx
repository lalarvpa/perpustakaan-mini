import { useState } from 'react'
import Books from './components/Books.jsx'
import Members from './components/Members.jsx'
import Loans from './components/Loans.jsx'

const pages = { Buku: Books, Anggota: Members, Peminjaman: Loans }

export default function App() {
  const [page, setPage] = useState('Buku')
  const [error, setError] = useState('')
  const Page = pages[page]
  // Semua aksi lewat run() supaya pesan error API selalu tampil
  const run = async (action) => {
    setError('')
    try { await action(); return true } catch (e) { setError(e.message); return false }
  }
  return (
    <main>
      <h1>Perpustakaan Mini</h1>
      <nav>{Object.keys(pages).map(p =>
        <button key={p} className={p === page ? 'on' : ''} onClick={() => { setPage(p); setError('') }}>{p}</button>)}
      </nav>
      {error && <p role="alert">{error}</p>}
      <Page run={run} />
    </main>
  )
}
