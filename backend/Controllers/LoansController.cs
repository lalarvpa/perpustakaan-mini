using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Backend.Controllers;

public record BorrowRequest(int BookId, int MemberId);

[ApiController, Route("api/loans")]
public class LoansController(LibraryDb db) : ControllerBase
{
    private const int MaxLoans = 3;

    [HttpGet]
    public async Task<IActionResult> Get(bool active = false, int? memberId = null) => Ok(await db.Loans
        .Where(l => (!active || l.ReturnedAt == null) && (memberId == null || l.MemberId == memberId))
        .OrderByDescending(l => l.Id)
        .Select(l => new { l.Id, Book = l.Book!.Title, Member = l.Member!.Name, l.BorrowedAt, l.ReturnedAt })
        .ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Borrow(BorrowRequest req)
    {
        // Transaksi: cek dan simpan jadi satu, supaya dua request bersamaan tidak lolos
        using var tx = await db.Database.BeginTransactionAsync();
        var book = await db.Books.FindAsync(req.BookId);
        if (book == null || !await db.Members.AnyAsync(m => m.Id == req.MemberId))
            return NotFound(new { message = "Buku atau anggota tidak ditemukan" });

        var active = db.Loans.Where(l => l.ReturnedAt == null);
        if (await active.CountAsync(l => l.BookId == req.BookId) >= book.Stock)
            return BadRequest(new { message = "Stok buku habis" });
        if (await active.CountAsync(l => l.MemberId == req.MemberId) >= MaxLoans)
            return BadRequest(new { message = $"Anggota sudah meminjam {MaxLoans} buku" });
        if (await active.AnyAsync(l => l.MemberId == req.MemberId && l.BookId == req.BookId))
            return BadRequest(new { message = "Anggota sedang meminjam buku ini" });

        db.Loans.Add(new Loan { BookId = req.BookId, MemberId = req.MemberId, BorrowedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(new { message = "Peminjaman berhasil" });
    }

    [HttpPost("{id}/return")]
    public async Task<IActionResult> Return(int id)
    {
        var loan = await db.Loans.FindAsync(id);
        if (loan == null) return NotFound(new { message = "Peminjaman tidak ditemukan" });
        if (loan.ReturnedAt != null) return BadRequest(new { message = "Buku sudah dikembalikan" });
        loan.ReturnedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new { message = "Buku dikembalikan" });
    }
}
