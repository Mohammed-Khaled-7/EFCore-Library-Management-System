using System;
using System.Collections.Generic;
using System.Text;
using LMS.Models;
namespace LMS.Models;

public class Loan : BaseEntity
{
    public DateTime LoanDate { get; set; } = DateTime.UtcNow;

    public DateTime DueDate { get; set; }

    public DateTime? ReturnDate { get; set; }

    public LoanStatus Status { get; set; } = LoanStatus.Borrowed;

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public Fine? Fine { get; set; }
}

