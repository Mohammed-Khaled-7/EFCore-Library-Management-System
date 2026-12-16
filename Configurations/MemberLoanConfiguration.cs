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
            builder.HasKey(m => new
            {
                m.MemberId,
                m.LoanId,
                m.BookId
            });

            builder.HasOne(ml => ml.Member)
                .WithMany(m => m.MemberLoans)
                .HasForeignKey(m => m.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ml => ml.Book)
                .WithMany(b => b.MemberLoans)
                .HasForeignKey(m => m.BookId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(ml => ml.Loan)
                .WithOne(l => l.MemberLoan)
                .HasForeignKey<MemberLoan>(m => m.LoanId);
        }
    }
}
