import Crud from './Crud.jsx'
const fields = [{ key: 'name', label: 'Nama' }, { key: 'email', label: 'Email', type: 'email' }]
export default function Members({ run }) {
  return <Crud run={run} path="members" fields={fields} />
}
