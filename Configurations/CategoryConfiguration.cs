using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LMS.Models;

namespace LMS.Configures
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.Description)
                .HasMaxLength(100);

            builder.HasData(
                new Category
                {
                    Id = 1,
                    Title = "Romance",
                    Description = "Books about love and relationships."
                },
                new Category
                {
                    Id = 2,
                    Title = "History",
                    Description = "Books covering historical events and figures."
                },
                new Category
                {
                    Id = 3,
                    Title = "Travel",
                    Description = "Books about journeys, places, and cultures."
                },
                new Category
                {
                    Id = 4,
                    Title = "Cooking",
                    Description = "Recipe books and culinary guides."
                },
                new Category
                {
                    Id = 5,
                    Title = "Health & Fitness",
                    Description = "Books on wellness, exercise, and healthy living."
                },
                new Category
                {
                    Id = 6,
                    Title = "Art",
                    Description = "Books exploring visual arts, design, and creativity."
                },
                new Category
                {
                    Id = 7,
                    Title = "Programming",
                    Description = "Books about coding, software development, and computer science."
                }
            );
        }
    }
}

