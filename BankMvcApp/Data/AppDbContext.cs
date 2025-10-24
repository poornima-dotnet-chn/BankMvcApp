using BankMvcApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BankMvcApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<AccountTransaction> Transactions => Set<AccountTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.AccountNumber)
                .IsUnique();

            modelBuilder.Entity<Customer>()
                .Property(c => c.Balance).HasColumnType("decimal(18,2)");

            modelBuilder.Entity<AccountTransaction>()
                .Property(t => t.Amount).HasColumnType("decimal(18,2)");
        }
    }
}
