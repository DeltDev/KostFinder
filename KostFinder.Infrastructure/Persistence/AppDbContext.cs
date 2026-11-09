using KostFinder.Domain.Enums;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Persistence;

public class AppDbContext(
    DbContextOptions<AppDbContext> options
) : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<KostProperty> KostProperties => Set<KostProperty>();
    public DbSet<KostImage> KostImages => Set<KostImage>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<KostFacility> KostFacilities => Set<KostFacility>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(150);
        });

        builder.Entity<KostProperty>(entity =>
        {
            entity.ToTable("KostProperties");

            entity.HasKey(k => k.Id);

            entity.Property(k => k.Name)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(k => k.Description)
                .IsRequired()
                .HasMaxLength(3000);

            entity.Property(k => k.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(k => k.Address)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(k => k.Latitude)
                .HasPrecision(9, 6);

            entity.Property(k => k.Longitude)
                .HasPrecision(9, 6);

            entity.Property(k => k.GmapsUrl)
                .HasMaxLength(500);

            entity.Property(k => k.DistanceToOfficeMeters)
                .HasDefaultValue(0);

            entity.Property(k => k.BasePriceMonthly)
                .HasPrecision(18, 2);

            entity.Property(k => k.ElectricityIncluded)
                .HasDefaultValue(false);

            entity.Property(k => k.WaterIncluded)
                .HasDefaultValue(false);

            entity.Property(k => k.TotalRooms)
                .HasDefaultValue(0);

            entity.Property(k => k.AvailableRooms)
                .HasDefaultValue(0);

            entity.Property(k => k.ContactWhatsApp)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(k => k.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(KostStatus.Draft);

            entity.Property(k => k.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(k => k.OwnerId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(k => k.OwnerId);
            entity.HasIndex(k => k.Status);
            entity.HasIndex(k => k.Type);
        });

        builder.Entity<KostImage>(entity =>
        {
            entity.ToTable("KostImages");

            entity.HasKey(i => i.Id);

            entity.Property(i => i.ImagePath)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(i => i.ThumbnailPath)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(i => i.Caption)
                .HasMaxLength(255);

            entity.Property(i => i.IsPrimary)
                .HasDefaultValue(false);

            entity.Property(i => i.DisplayOrder)
                .HasDefaultValue(0);

            entity.HasOne(i => i.Kost)
                .WithMany(k => k.Images)
                .HasForeignKey(i => i.KostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(i => new { i.KostId, i.DisplayOrder });
        });

        builder.Entity<Facility>(entity =>
        {
            entity.ToTable("Facilities");

            entity.HasKey(f => f.Id);

            entity.Property(f => f.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(f => f.Category)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.Property(f => f.IconName)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(f => f.Name)
                .IsUnique();
        });

        builder.Entity<KostFacility>(entity =>
        {
            entity.ToTable("KostFacilities");

            entity.HasKey(kf => new { kf.KostId, kf.FacilityId });

            entity.HasOne(kf => kf.Kost)
                .WithMany(k => k.KostFacilities)
                .HasForeignKey(kf => kf.KostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(kf => kf.Facility)
                .WithMany(f => f.KostFacilities)
                .HasForeignKey(kf => kf.FacilityId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");

            entity.HasKey(rt => rt.Id);

            entity.Property(rt => rt.Token)
                .IsRequired()
                .HasMaxLength(256);

            entity.Property(rt => rt.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(rt => rt.ExpiresAt)
                .IsRequired();

            entity.Property(rt => rt.ReplacedByToken)
                .HasMaxLength(256);

            entity.HasIndex(rt => rt.Token)
                .IsUnique();

            entity.HasIndex(rt => rt.UserId);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
