export async function api(path, method = 'GET', body) {
  const res = await fetch('/api/' + path, {
    method,
    headers: body && { 'Content-Type': 'application/json' },
    body: body && JSON.stringify(body),
  })
  const data = await res.json().catch(() => null)
  if (!res.ok) {
    const detail = data?.errors && Object.values(data.errors).flat().join(', ')
    throw new Error(data?.message || detail || 'Server bermasalah, cek apakah backend jalan')
  }
  return data
}
