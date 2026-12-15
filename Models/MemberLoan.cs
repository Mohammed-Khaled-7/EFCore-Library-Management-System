using System;
using System.Collections.Generic;
using System.Text;

namespace LMS.Models
{
    public class MemberLoan : BaseEntity
    {
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; }

        public int LoanId { get; set; }
        public Loan Loan { get; set; }
    }
}
