using LMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace LMS.Configurations
{
    public class MemberLoanConfiguration : IEntityTypeConfiguration<MemberLoan>
    {
        public void Configure(EntityTypeBuilder<MemberLoan> builder)
        {
            builder.ToTable("MemberLoans");

            builder.HasOne(ml => ml.Member)
                .WithOne(m => m.MemberLoan)
                .HasForeignKey<MemberLoan>(m => m.MemberId);

            builder.HasOne(ml => ml.Book)
                .WithOne(b => b.MemberLoan)
                .HasForeignKey<MemberLoan>(m => m.BookId);

            builder.HasOne(ml => ml.Loan)
                .WithOne(l => l.MemberLoan)
                .HasForeignKey<MemberLoan>(m => m.LoanId);
        }
    }
}
