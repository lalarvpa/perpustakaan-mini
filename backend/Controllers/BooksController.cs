using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Backend.Controllers;

[ApiController, Route("api/books")]
public class BooksController(LibraryDb db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(string? search) => Ok(await db.Books
        .Where(b => search == null || EF.Functions.Like(b.Title, $"%{search}%") || EF.Functions.Like(b.Author, $"%{search}%"))
        .Select(b => new { b.Id, b.Title, b.Author, b.Stock,
            Available = b.Stock - db.Loans.Count(l => l.BookId == b.Id && l.ReturnedAt == null) })
        .ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Book book)
    {
        book.Id = 0;
        db.Books.Add(book);
        await db.SaveChangesAsync();
        return Ok(book);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Book input)
    {
        using var tx = await db.Database.BeginTransactionAsync();
        var book = await db.Books.FindAsync(id);
        if (book == null) return NotFound(new { message = "Buku tidak ditemukan" });
        var borrowed = await db.Loans.CountAsync(l => l.BookId == id && l.ReturnedAt == null);
        if (input.Stock < borrowed) return BadRequest(new { message = $"Stok tidak boleh kurang dari yang sedang dipinjam ({borrowed})" });
        (book.Title, book.Author, book.Stock) = (input.Title, input.Author, input.Stock);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(book);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var tx = await db.Database.BeginTransactionAsync();
        var book = await db.Books.FindAsync(id);
        if (book == null) return NotFound(new { message = "Buku tidak ditemukan" });
        if (await db.Loans.AnyAsync(l => l.BookId == id && l.ReturnedAt == null))
            return BadRequest(new { message = "Buku masih dipinjam, tidak bisa dihapus" });
        db.Books.Remove(book);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return NoContent();
    }
}
