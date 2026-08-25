using CustomerPortal.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerPortal.Infrastructure.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<PaymentLink> PaymentLinks { get; set; }
        public DbSet<Transaction> Transactions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasIndex(c=>c.Email).IsUnique();
                entity.Property(c => c.Name).HasMaxLength(200).IsRequired();
                entity.Property(c=> c.Email).HasMaxLength(200).IsRequired();
            });

            modelBuilder.Entity<PaymentLink>(entity =>
            {
                entity.Property(p => p.Amount).HasColumnType("decimal(18, 2)");
                entity.Property(p => p.TaxPercent).HasColumnType("decimal(8,2)");
                entity.Property(p => p.TransactionChargePercent).HasColumnType("decimal(5,2)");

                entity.HasOne(p => p.Customer)
                      .WithMany(c => c.PaymentLinks)
                      .HasForeignKey(p => p.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.Property(t => t.Amount).HasColumnType("decimal(18,2)");
                entity.Property(t => t.TaxAmount).HasColumnType("decimal(18,2)");
                entity.Property(t => t.ChargeAmount).HasColumnType("decimal(18,2)");
                entity.Property(t => t.TotalAmount).HasColumnType("decimal(18,2)");

                entity.HasOne(t => t.Customer)
                     .WithMany(c => c.Transactions)
                     .HasForeignKey(t => t.CustomerId)
                     .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.PaymentLink)
                .WithMany(p => p.Transactions)
                .HasForeignKey(t => t.PaymentLinkId)
                .OnDelete(DeleteBehavior.Restrict);
            });
        }

    }
   
}
