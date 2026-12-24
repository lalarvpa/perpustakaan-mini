import { useEffect, useState } from 'react'
import { api } from '../api.js'

export default function Crud({ path, fields, run, search, extra }) {
  const empty = Object.fromEntries(fields.map(f => [f.key, '']))
  const [rows, setRows] = useState([])
  const [form, setForm] = useState(empty)
  const [editId, setEditId] = useState(null)
  const [query, setQuery] = useState('')
  const load = () => run(async () => setRows(await api(search ? `${path}?search=${encodeURIComponent(query)}` : path)))
  useEffect(() => { load() }, [query])
  const reset = () => { setForm(empty); setEditId(null) }

  const save = async (e) => {
    e.preventDefault()
    const ok = await run(() => api(editId ? `${path}/${editId}` : path, editId ? 'PUT' : 'POST', form))
    if (ok) { reset(); load() }
  }
  const remove = async (id) => {
    if (confirm('Hapus data ini?') && await run(() => api(`${path}/${id}`, 'DELETE'))) load()
  }

  return (
    <>
      <form onSubmit={save}>
        {fields.map(f => <input key={f.key} required type={f.type || 'text'} min="0" placeholder={f.label} value={form[f.key]}
          onChange={e => setForm({ ...form, [f.key]: f.type === 'number' ? Number(e.target.value) : e.target.value })} />)}
        <button>{editId ? 'Simpan' : 'Tambah'}</button>
        {editId && <button type="button" onClick={reset}>Batal</button>}
      </form>
      {search && <input placeholder="Cari judul atau penulis" value={query} onChange={e => setQuery(e.target.value)} />}
      <table>
        <thead><tr>{fields.map(f => <th key={f.key}>{f.label}</th>)}{extra && <th>{extra.label}</th>}<th>Aksi</th></tr></thead>
        <tbody>{rows.map(r => <tr key={r.id}>
          {fields.map(f => <td key={f.key}>{r[f.key]}</td>)}
          {extra && <td>{r[extra.key]}</td>}
          <td>
            <button onClick={() => { setEditId(r.id); setForm(Object.fromEntries(fields.map(f => [f.key, r[f.key]]))) }}>Ubah</button>
            <button onClick={() => remove(r.id)}>Hapus</button>
          </td>
        </tr>)}</tbody>
      </table>
      {!rows.length && <p>Belum ada data.</p>}
    </>
  )
}
