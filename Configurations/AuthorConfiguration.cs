using System;
using System.Collections.Generic;
using System.Text;
using LMS.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LMS.Configures

{
    public class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable("Authors");
            builder.Property(a => a.FirstName)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(a => a.LastName)
                .IsRequired()
                .HasMaxLength(20);

            builder.HasMany(a => a.Books)
                .WithOne(b => b.Author)
                .HasForeignKey(b => b.AuthorId);

            builder.HasData(
                new Author
                {
                    Id = 1,
                    FirstName = "Ahmed",
                    LastName = "Ali",
                    DateOfBirth = new DateOnly(1975, 3, 15)
                },
                new Author
                {
                    Id = 2,
                    FirstName = "Sara",
                    LastName = "Hassan",
                    DateOfBirth = new DateOnly(1980, 7, 22)
                },
                new Author
                {
                    Id = 3,
                    FirstName = "Omar",
                    LastName = "Khaled",
                    DateOfBirth = new DateOnly(1990, 11, 5)
                },
                new Author
                {
                    Id = 4,
                    FirstName = "Mona",
                    LastName = "Gaber",
                    DateOfBirth = new DateOnly(1985, 4, 9)
                },
                new Author
                {
                    Id = 5,
                    FirstName = "Khaled",
                    LastName = "Nasser",
                    DateOfBirth = new DateOnly(1978, 12, 1)
                },
                new Author
                {
                    Id = 6,
                    FirstName = "Layla",
                    LastName = "Tawfik",
                    DateOfBirth = new DateOnly(1992, 8, 17)
                }
            );

        }
    }
}

