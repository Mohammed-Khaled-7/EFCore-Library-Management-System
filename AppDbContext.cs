using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text;
//<<<<<<<<< Temporary merge branch 1
using LMS.Migrations;
//using LMS.Models;
//=========
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
//>>>>>>>>> Temporary merge branch 2

namespace LMS
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.\\DB;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
              typeof(AppDbContext).Assembly);
        }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        //public DbSet<MemberLoan> MemberLoans { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Fine> Fines { get; set; }
    }

}
