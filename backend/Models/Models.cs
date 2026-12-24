using System.ComponentModel.DataAnnotations;
namespace Backend.Models;

public class Book
{
    public int Id { get; set; }
    [Required] public string Title { get; set; } = "";
    [Required] public string Author { get; set; } = "";
    [Range(0, 10000)] public int Stock { get; set; } // jumlah eksemplar yang dimiliki
}

public class Member
{
    public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
}

public class Loan
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; } // null = masih dipinjam
}
