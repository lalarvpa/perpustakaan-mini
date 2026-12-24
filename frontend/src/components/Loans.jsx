import { useEffect, useState } from 'react'
import { api } from '../api.js'

export default function Loans({ run }) {
  const [books, setBooks] = useState([])
  const [members, setMembers] = useState([])
  const [loans, setLoans] = useState([])
  const [bookId, setBookId] = useState('')
  const [memberId, setMemberId] = useState('')
  const [history, setHistory] = useState('')

  const load = () => run(async () => {
    setBooks(await api('books'))
    setMembers(await api('members'))
    setLoans(await api(history ? `loans?memberId=${history}` : 'loans?active=true'))
  })
  useEffect(() => { load() }, [history])

  const act = async (path, body) => { if (await run(() => api(path, 'POST', body))) load() }
  const memberOptions = members.map(m => <option key={m.id} value={m.id}>{m.name}</option>)
  const date = d => d ? new Date(d.endsWith('Z') ? d : d + 'Z').toLocaleDateString('id-ID') : null

  return (
    <>
      <form onSubmit={e => { e.preventDefault(); act('loans', { bookId: Number(bookId), memberId: Number(memberId) }) }}>
        <select required value={memberId} onChange={e => setMemberId(e.target.value)}>
          <option value="">Pilih anggota</option>{memberOptions}
        </select>
        <select required value={bookId} onChange={e => setBookId(e.target.value)}>
          <option value="">Pilih buku</option>
          {books.map(b => <option key={b.id} value={b.id}>{b.title} (tersedia {b.available})</option>)}
        </select>
        <button>Pinjam</button>
      </form>
      <select value={history} onChange={e => setHistory(e.target.value)}>
        <option value="">Semua peminjaman aktif</option>{memberOptions}
      </select>
      <table>
        <thead><tr><th>Buku</th><th>Anggota</th><th>Dipinjam</th><th>Dikembalikan</th></tr></thead>
        <tbody>{loans.map(l => <tr key={l.id}>
          <td>{l.book}</td><td>{l.member}</td><td>{date(l.borrowedAt)}</td>
          <td>{date(l.returnedAt) || <button onClick={() => act(`loans/${l.id}/return`)}>Kembalikan</button>}</td>
        </tr>)}</tbody>
      </table>
      {!loans.length && <p>Belum ada peminjaman.</p>}
    </>
  )
}
