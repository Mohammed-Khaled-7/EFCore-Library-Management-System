using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LMS.Models;

namespace LMS.Configures
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");
            builder.Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(b => b.Price)
                .HasColumnType("decimal(6,2)");

            builder.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
                builder.HasData(
                    new Book
                    {
                        Id = 1,
                        Title = "Love Across the Nile",
                        Price = 180.00m,
                        AvailableCopies = 6,
                        TotalCopies = 6,
                        PublicationYear = 2021,
                        AuthorId = 2,
                        CategoryId = 1
                    },
                    new Book
                    {
                        Id = 2,
                        Title = "Cairo Hearts",
                        Price = 150.00m,
                        AvailableCopies = 5,
                        TotalCopies = 5,
                        PublicationYear = 2019,
                        AuthorId = 4,
                        CategoryId = 1
                    },
                    new Book
                    {
                        Id = 3,
                        Title = "Modern Egypt: A Political History",
                        Price = 340.00m,
                        AvailableCopies = 6,
                        TotalCopies = 6,
                        PublicationYear = 2021,
                        AuthorId = 6,
                        CategoryId = 2
                    },
                    new Book
                    {
                        Id = 4,
                        Title = "Egyptian Kitchen Classics",
                        Price = 180.00m,
                        AvailableCopies = 5,
                        TotalCopies = 5,
                        PublicationYear = 2019,
                        AuthorId = 4,
                        CategoryId = 4
                    },
                    new Book
                    {
                        Id = 5,
                        Title = "Spices of the Middle East",
                        Price = 200.00m,
                        AvailableCopies = 6,
                        TotalCopies = 6,
                        PublicationYear = 2021,
                        AuthorId = 3,
                        CategoryId = 4
                    },
                    new Book
                    {
                        Id = 6,
                        Title = "C# Fundamentals",
                        Price = 320.00m,
                        AvailableCopies = 6,
                        TotalCopies = 6,
                        PublicationYear = 2021,
                        AuthorId = 5,
                        CategoryId = 7
                    },
                    new Book
                    {
                        Id = 7,
                        Title = "Mastering .NET",
                        Price = 450.00m,
                        AvailableCopies = 5,
                        TotalCopies = 5,
                        PublicationYear = 2023,
                        AuthorId = 4,
                        CategoryId = 7
                    },
                    new Book
                    {
                        Id = 8,
                        Title = "Data Structures in Java",
                        Price = 350.00m,
                        AvailableCopies = 6,
                        TotalCopies = 6,
                        PublicationYear = 2022,
                        AuthorId = 2,
                        CategoryId = 7
                    },
                    new Book
                    {
                        Id = 9,
                        Title = "Algorithms Explained",
                        Price = 400.00m,
                        AvailableCopies = 5,
                        TotalCopies = 5,
                        PublicationYear = 2024,
                        AuthorId = 3,
                        CategoryId = 7
                    }
                );
            }
        }
    }


