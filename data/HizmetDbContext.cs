using System;
using Microsoft.EntityFrameworkCore;
using hizmetkapınızda.Models; // <-- Düzeltildi: hizmetkapınızda

namespace hizmetkapınızda.Data
{
    public class HizmetDbContext : DbContext
    {
        public HizmetDbContext(DbContextOptions<HizmetDbContext> options) : base(options) { }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<BalanceTransaction> BalanceTransactions { get; set; }
        public DbSet<CustomerAd> CustomerAds { get; set; }
        public DbSet<Offer> Offers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Role ayarları
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.RoleId);
                entity.HasIndex(e => e.RoleName).IsUnique();
                entity.Property(e => e.RoleName).IsRequired().HasMaxLength(50);
            });

            // User ayarları
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasOne<Role>()
                      .WithMany()
                      .HasForeignKey(u => u.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Phone).IsRequired().HasMaxLength(20);
                entity.Property(u => u.Email).HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(u => u.TCIdentity).HasMaxLength(11);
                entity.Property(u => u.Address).HasMaxLength(300);
                entity.Property(u => u.City).HasMaxLength(100);        // <-- Ekledik
                entity.Property(u => u.District).HasMaxLength(100);    // <-- Ekledik
                entity.Property(u => u.AvatarUrl).HasMaxLength(255);
                entity.Property(u => u.Balance).HasDefaultValue(300);
                entity.Property(u => u.IsDeleted).HasDefaultValue(false);
                entity.Property(u => u.DeleteRequestedAt);
                entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(u => u.UpdatedAt).HasDefaultValueSql("GETDATE()");
            });

            // BalanceTransaction ayarları
            modelBuilder.Entity<BalanceTransaction>(entity =>
            {
                entity.HasKey(e => e.TransactionId);
                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(b => b.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.Amount).IsRequired();
                entity.Property(e => e.TransactionType).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            // CustomerAd ayarları
            modelBuilder.Entity<CustomerAd>(entity =>
            {
                entity.HasKey(e => e.AdId);
                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(a => a.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description);
                entity.Property(e => e.Video).HasMaxLength(255);
                entity.Property(e => e.Image).HasMaxLength(255);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.ExpiresAt).HasDefaultValueSql("DATEADD(DAY,30,GETDATE())");
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            });

            // Offer ayarları
            modelBuilder.Entity<Offer>(entity =>
            {
                entity.HasKey(e => e.OfferId);
                entity.HasOne<CustomerAd>()
                      .WithMany()
                      .HasForeignKey(o => o.AdId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<User>()
                      .WithMany()
                      .HasForeignKey(o => o.UstaId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(e => e.Description);
                entity.Property(e => e.Price).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.ExpiresAt).HasDefaultValueSql("DATEADD(DAY,7,GETDATE())");
                entity.Property(e => e.IsAccepted).HasDefaultValue(false);
                entity.Property(e => e.IsDeleted).HasDefaultValue(false);
            });
        }
    }
}
