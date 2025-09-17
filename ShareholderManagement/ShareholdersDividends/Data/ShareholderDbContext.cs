using Microsoft.EntityFrameworkCore;
using ShareholderManagement.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ShareholderManagement.Data
{
    public class ShareholderDbContext : DbContext
    {
        public ShareholderDbContext(DbContextOptions<ShareholderDbContext> options) : base(options)
        {
        }

        public DbSet<Shareholder> Shareholders { get; set; }
        public DbSet<Shareholding> Shareholdings { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Dividend> Dividends { get; set; }
        public DbSet<DividendPayment> DividendPayments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Shareholder Configuration
            modelBuilder.Entity<Shareholder>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.IdentityNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.Phone).HasMaxLength(20);
                entity.Property(e => e.BankAccount).HasMaxLength(100);
                entity.Property(e => e.Address).HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");

                // Index cho tìm kiếm nhanh
                entity.HasIndex(e => e.IdentityNumber).IsUnique();
                entity.HasIndex(e => e.Email);
            });

            // Shareholding Configuration
            modelBuilder.Entity<Shareholding>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.PurchaseDate).IsRequired();
                entity.Property(e => e.Note).HasMaxLength(255);

                entity.HasOne(e => e.Shareholder)
                    .WithMany(s => s.Shareholdings)
                    .HasForeignKey(e => e.ShareholderId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Transaction Configuration
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.TransactionDate).IsRequired();
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Note).HasMaxLength(255);

                entity.HasOne(e => e.FromShareholder)
                    .WithMany(s => s.FromTransactions)
                    .HasForeignKey(e => e.FromShareholderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ToShareholder)
                    .WithMany(s => s.ToTransactions)
                    .HasForeignKey(e => e.ToShareholderId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Dividend Configuration
            modelBuilder.Entity<Dividend>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DeclarationDate).IsRequired();
                entity.Property(e => e.RecordDate).IsRequired();
                entity.Property(e => e.DividendPerShare).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Status).HasDefaultValue(DividendStatus.DRAFT);
                entity.Property(e => e.Note).HasMaxLength(255);

                // Index cho tìm kiếm theo ngày
                entity.HasIndex(e => e.RecordDate);
                entity.HasIndex(e => e.DeclarationDate);
            });

            // DividendPayment Configuration
            modelBuilder.Entity<DividendPayment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SharesAtRecordDate).IsRequired();
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(e => e.PaymentStatus).HasDefaultValue(PaymentStatus.UNPAID);

                entity.HasOne(e => e.Dividend)
                    .WithMany(d => d.DividendPayments)
                    .HasForeignKey(e => e.DividendId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Shareholder)
                    .WithMany(s => s.DividendPayments)
                    .HasForeignKey(e => e.ShareholderId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Unique constraint: một cổ đông chỉ có một record cho mỗi đợt cổ tức
                entity.HasIndex(e => new { e.DividendId, e.ShareholderId }).IsUnique();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}