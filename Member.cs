using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace LMS.Models;

public class Member : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^01[0125][0-9]{8}$")]
    public string PhoneNumber { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public DateTime MembershipDate { get; set; } = DateTime.UtcNow;

    public MemberStatus Status { get; set; } = MemberStatus.Active;

    public ICollection<Loan> Loans { get; set; } = new List<Loan>();
}
