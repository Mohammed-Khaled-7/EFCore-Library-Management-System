using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace LMS.Models;


public class Fine : BaseEntity
{
    public decimal Amount { get; set; }

    public DateTime IssuedDate { get; set; } = DateTime.UtcNow;

    public DateTime? PaidDate { get; set; }

    public FineStatus Status { get; set; } = FineStatus.Pending;

    public int LoanId { get; set; }
    public Loan Loan { get; set; } = null!;
}
