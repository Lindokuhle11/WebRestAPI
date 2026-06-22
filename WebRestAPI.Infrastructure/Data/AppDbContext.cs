using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using WebRestAPI.Domain.Entities;

namespace WebRestAPI.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(user => user.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(user => user.Name)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(user => user.Email)
                .IsRequired();

            modelBuilder.Entity<User>()
                .Property(user => user.CreatedAt)
                .IsRequired();

            modelBuilder.Entity<Product>()
                .Property(product => product.Name)
                .IsRequired();

            modelBuilder.Entity<Product>()
                .Property(product => product.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            modelBuilder.Entity<Product>()
                .Property(product => product.CreatedAt)
                .IsRequired();

            modelBuilder.Entity<Product>()
                .HasOne(product => product.User)
                .WithMany(user => user.Products)
                .HasForeignKey(product => product.UserId);
        }
    }
}