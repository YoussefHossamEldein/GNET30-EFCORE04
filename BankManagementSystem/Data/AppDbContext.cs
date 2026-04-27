using BankManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementSystem.Data
{
    internal class AppDbContext :DbContext
    {
   
        public DbSet<Account>  Accounts { get; set; }

        public DbSet<Branch> Branches { get; set; }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<CustomersAccounts> CustomersAccounts { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;Database=BankDb;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            modelBuilder.Entity<Transaction>().HasKey(t => t.TransactionNumber);

            modelBuilder.Entity<CustomersAccounts>().HasKey(ca => new { ca.AccountId, ca.CustomerId });
            modelBuilder.Entity<CustomersAccounts>().HasOne(ca => ca.Account)
                                                    .WithMany(a => a.CustomersAccounts)
                                                    .HasForeignKey(ca => ca.AccountId);
            modelBuilder.Entity<CustomersAccounts>().HasOne(ca => ca.Customer)
                                                    .WithMany(c => c.CustomersAccounts)
                                                    .HasForeignKey(ca => ca.CustomerId);

            modelBuilder.Entity<Branch>().HasData(new Branch
            {
                Address = "Cairo",
                Name = "Bank Of Egypt",
                ManagerId = 12,
                Code = 1,
                PhoneNumber = "37858597"
               
            });
            modelBuilder.Entity<Manager>().HasData(new Manager
            {
                FullName = "Youssef Hossam",
                Email = "YoussefHossam@gmail.com",
                Id = 12,
                PhoneNumber = "01000177992"
               
               

            });
        }


    }
}
