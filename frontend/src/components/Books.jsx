import Crud from './Crud.jsx'
const fields = [{ key: 'title', label: 'Judul' }, { key: 'author', label: 'Penulis' }, { key: 'stock', label: 'Stok', type: 'number' }]
export default function Books({ run }) {
  return <Crud run={run} path="books" fields={fields} search extra={{ key: 'available', label: 'Tersedia' }} />
}
