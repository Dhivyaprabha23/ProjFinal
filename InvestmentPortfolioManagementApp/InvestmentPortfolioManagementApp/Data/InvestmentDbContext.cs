using InvestmentPortfolioApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace InvestmentPortfolioApp.Data
{
    public class InvestmentDbContext : DbContext
    {
        public InvestmentDbContext(DbContextOptions<InvestmentDbContext> options) : base(options)
        {

        }

        public virtual DbSet<Asset> Assets { get; set; }
        public virtual DbSet<Performance> Performances { get; set; }
        public virtual DbSet<Portfolio> Portfolios { get; set; }
        public virtual DbSet<Report> Reports { get; set; }
        public virtual DbSet<Risk> Risks { get; set; }
        public virtual DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Store enums as strings
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            // Seed initial data
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    UserName = "admin1",
                    Password = "Adminpsw",
                    Email = "admin1@gmail.com",
                    Role = Role.Admin
                },
                new User
                {
                    UserId = 2,
                    UserName = "user1",
                    Password = "User1psw",
                    Email = "user1@gmail.com",
                    Role = Role.Investor
                },
                new User
                {
                    UserId = 3,
                    UserName = "Dhivya",
                    Password = "Dhivya123",
                    Email = "dhivya@gmail.com",
                    Role = Role.Investor
                }

            );

        }
    }
}
