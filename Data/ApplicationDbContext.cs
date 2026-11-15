using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AgricultureEquipmentRental.Models;

namespace AgricultureEquipmentRental.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<EquipmentOwner> EquipmentOwners { get; set; } = null!;
    public DbSet<EquipmentCategory> EquipmentCategories { get; set; } = null!;
    public DbSet<Equipment> Equipment { get; set; } = null!;
    public DbSet<EquipmentImage> EquipmentImages { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;
    public DbSet<Review> Reviews { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.

        // --- EquipmentOwner configuration ---
        modelBuilder.Entity<EquipmentOwner>(entity =>
        {
            entity.ToTable("EquipmentOwners");
            entity.HasKey(eo => eo.OwnerId);
            entity.HasOne(eo => eo.User)
                  .WithOne(u => u.OwnerProfile)
                  .HasForeignKey<EquipmentOwner>(eo => eo.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // --- EquipmentCategory configuration ---
        modelBuilder.Entity<EquipmentCategory>(entity =>
        {
            entity.ToTable("EquipmentCategories");
            entity.HasKey(ec => ec.CategoryId);
            entity.HasIndex(ec => ec.CategoryName).IsUnique();
        });

        // --- Equipment configuration ---
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.ToTable("Equipment");
            entity.HasKey(e => e.EquipmentId);
            
            entity.HasOne(e => e.Owner)
                  .WithMany(o => o.Equipment)
                  .HasForeignKey(e => e.OwnerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Equipment)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(e => e.DailyRate).HasPrecision(18, 2);
            entity.Property(e => e.WeeklyRate).HasPrecision(18, 2);
            entity.Property(e => e.SecurityDeposit).HasPrecision(18, 2);
        });

        // --- EquipmentImage configuration ---
        modelBuilder.Entity<EquipmentImage>(entity =>
        {
            entity.ToTable("EquipmentImages");
            entity.HasKey(ei => ei.ImageId);
            
            entity.HasOne(ei => ei.Equipment)
                  .WithMany(e => e.Images)
                  .HasForeignKey(ei => ei.EquipmentId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // --- Booking configuration ---
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Bookings");
            entity.HasKey(b => b.BookingId);
            entity.HasIndex(b => b.BookingCode).IsUnique();

            entity.HasOne(b => b.Equipment)
                  .WithMany(e => e.Bookings)
                  .HasForeignKey(b => b.EquipmentId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Farmer)
                  .WithMany(u => u.Bookings)
                  .HasForeignKey(b => b.FarmerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Owner)
                  .WithMany(o => o.BookingsReceived)
                  .HasForeignKey(b => b.OwnerId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(b => b.DailyRate).HasPrecision(18, 2);
            entity.Property(b => b.SecurityDeposit).HasPrecision(18, 2);
            entity.Property(b => b.SubTotal).HasPrecision(18, 2);
            entity.Property(b => b.TotalAmount).HasPrecision(18, 2);
            entity.Property(b => b.AdditionalCharges).HasPrecision(18, 2);
            entity.Property(b => b.TravelCost).HasPrecision(18, 2);
        });

        // --- Payment configuration ---
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payments");
            entity.HasKey(p => p.PaymentId);

            entity.HasOne(p => p.Booking)
                  .WithOne(b => b.Payment)
                  .HasForeignKey<Payment>(p => p.BookingId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.User)
                  .WithMany()
                  .HasForeignKey(p => p.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.Property(p => p.Amount).HasPrecision(18, 2);
        });

        // --- Review configuration ---
        modelBuilder.Entity<Review>(entity =>
        {
            entity.ToTable("Reviews");
            entity.HasKey(r => r.ReviewId);

            // One review per booking
            entity.HasIndex(r => r.BookingId).IsUnique();

            entity.HasOne(r => r.Booking)
                  .WithOne(b => b.Review)
                  .HasForeignKey<Review>(r => r.BookingId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.User)
                  .WithMany(u => u.Reviews)
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Equipment)
                  .WithMany(e => e.Reviews)
                  .HasForeignKey(r => r.EquipmentId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // --- Notification configuration ---
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.ToTable("Notifications");
            entity.HasKey(n => n.NotificationId);

            entity.HasOne(n => n.User)
                  .WithMany(u => u.Notifications)
                  .HasForeignKey(n => n.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
