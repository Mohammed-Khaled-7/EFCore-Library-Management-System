using System;
using System.Collections.Generic;
using System.Text;
using LMS.Models;
namespace LMS.Models;

public class Loan : BaseEntity
{
    
    public DateTime LoanDate { get; set; } = DateTime.UtcNow;

    public LoanStatus Status { get; set; } = LoanStatus.Borrowed;
    public Fine? Fine { get; set; }

    public MemberLoan MemberLoan { get; set; }
}
