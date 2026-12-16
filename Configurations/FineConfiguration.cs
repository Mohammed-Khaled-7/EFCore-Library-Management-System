using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LMS.Models;

namespace LMS.Configures
{
    public class FineConfiguration : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            builder.ToTable("Fines");

            builder.Property(f => f.Amount)
                .HasColumnType("decimal(6,2)")
                .IsRequired();

            builder.Property(f => f.IssuedDate)
                .IsRequired()
                .HasDefaultValueSql("GetDate()");

            builder.Property(f => f.Status)
                 .HasConversion<string>()
                .IsRequired();
        }
    }
}

