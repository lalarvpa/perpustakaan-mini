using Backend.Data;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Backend.Controllers;

[ApiController, Route("api/members")]
public class MembersController(LibraryDb db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await db.Members.ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(Member member)
    {
        member.Id = 0;
        db.Members.Add(member);
        await db.SaveChangesAsync();
        return Ok(member);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Member input)
    {
        var member = await db.Members.FindAsync(id);
        if (member == null) return NotFound(new { message = "Anggota tidak ditemukan" });
        (member.Name, member.Email) = (input.Name, input.Email);
        await db.SaveChangesAsync();
        return Ok(member);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        using var tx = await db.Database.BeginTransactionAsync();
        var member = await db.Members.FindAsync(id);
        if (member == null) return NotFound(new { message = "Anggota tidak ditemukan" });
        if (await db.Loans.AnyAsync(l => l.MemberId == id && l.ReturnedAt == null))
            return BadRequest(new { message = "Anggota masih meminjam buku, tidak bisa dihapus" });
        db.Members.Remove(member);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return NoContent();
    }
}
