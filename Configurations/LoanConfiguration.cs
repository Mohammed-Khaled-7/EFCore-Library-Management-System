using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LMS.Models;

namespace LMS.Configures
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.ToTable("Loans");
            builder.Property(l => l.LoanDate)
                .IsRequired();

            builder.Property(l => l.DueDate)
                .IsRequired();

            builder.Property(l => l.Status)
                 .HasConversion<string>()
                .IsRequired();

            builder.HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId);

            builder.HasOne(l => l.Book)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.BookId);

            builder.HasOne(l => l.Fine)
                .WithOne(f => f.Loan)
                .HasForeignKey<Fine>(f => f.LoanId);
        }
    }
}

