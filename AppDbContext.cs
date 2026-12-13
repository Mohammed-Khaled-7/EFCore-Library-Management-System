using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using LMS.Migrations;
//using LMS.Models;

namespace LMS
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;"); // Noticeserver name and database name
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
        }
        
    }

}
