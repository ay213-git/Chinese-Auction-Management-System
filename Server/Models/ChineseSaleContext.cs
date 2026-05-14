
using EF_core.Models;
using Microsoft.EntityFrameworkCore;
using projectApi.Models;

namespace EF_core.DAL
{
    public class ChineseSaleContext : DbContext
    {
        public DbSet<Donor> Donors { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Gift> Gifts { get; set; }
        public DbSet<Purchase> Purchases { get; set; }

        public ChineseSaleContext(DbContextOptions<ChineseSaleContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Email ייחודי לתורם
            modelBuilder.Entity<Donor>()
                .HasIndex(d => d.Email)
                .IsUnique();

            modelBuilder.Entity<Donor>()
                .Property(d => d.Name)
                .HasMaxLength(50);

            // Email ייחודי למשתמש
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            // Email ייחודי למשתמש
            modelBuilder.Entity<Gift>()
                .HasIndex(g => g.Name)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .IsRequired();

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.User)
                .WithMany(u => u.Purchases)
                .HasForeignKey(p => p.UserId);

            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Gift)
                .WithMany(g => g.Purchases)
                .HasForeignKey(p => p.GiftId);

            modelBuilder.Entity<Gift>()
                .Property(g => g.Price)
                .HasPrecision(18, 2);
           
     
        }
    } }
