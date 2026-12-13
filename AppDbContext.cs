using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text;

namespace LMS
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                           "Server=.\\SQLEXPRESS02;Database=LibraryDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
              typeof(AppDbContext).Assembly);
        }
        
    }

}
