# Perpustakaan Mini
Aplikasi pengelolaan buku, anggota, dan peminjaman (ASP.NET Core + EF Core + SQLite, React + Vite).

## Aturan inti (divalidasi di backend)
- Buku tidak bisa dipinjam kalau stok tersedia habis.
- Satu anggota maksimal meminjam 3 buku sekaligus.

## Cara menjalankan
Butuh .NET 10 SDK dan Node.js LTS.
1. `cd backend` lalu `dotnet run` (API: http://localhost:5000, Swagger: /swagger)
2. Di terminal lain: `cd frontend`, `npm install`, `npm run dev`
3. Buka http://localhost:5173

## Bonus
Pencarian buku, riwayat peminjaman per anggota, Swagger.

## Asumsi dan keputusan
- Satu anggota tidak boleh meminjam buku yang sama dua kali bersamaan.
- Tanpa login, jatuh tempo, dan denda.
- Buku/anggota dengan pinjaman aktif tidak bisa dihapus. Jika tidak ada pinjaman aktif, penghapusan ikut menghapus riwayatnya.
- "Stok" adalah jumlah eksemplar milik perpustakaan. "Tersedia" = stok dikurangi pinjaman aktif.
