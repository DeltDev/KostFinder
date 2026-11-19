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
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<KostImage> KostImages => Set<KostImage>();
    public DbSet<RoomImage> RoomImages => Set<RoomImage>();
    public DbSet<Facility> Facilities => Set<Facility>();
    public DbSet<KostFacility> KostFacilities => Set<KostFacility>();
    public DbSet<RoomFacility> RoomFacilities => Set<RoomFacility>();
    public DbSet<Office> Offices => Set<Office>();
    public DbSet<KostOfficeDistance> KostOfficeDistances => Set<KostOfficeDistance>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<ReviewImage> ReviewImages => Set<ReviewImage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(u => u.IsDeleted)
                .HasDefaultValue(false);

            entity.HasIndex(u => u.IsDeleted);

            entity.HasQueryFilter(u => !u.IsDeleted);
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

            entity.Property(k => k.BasePriceMonthly)
                .HasPrecision(18, 2);

            entity.Property(k => k.ContactName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(k => k.ContactNumber)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(k => k.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(PublicationStatus.Private);

            entity.Property(k => k.IsRecommended)
                .HasDefaultValue(false);

            entity.Property(k => k.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(k => k.ConcurrencyStamp)
                .IsRequired()
                .HasMaxLength(36)
                .IsConcurrencyToken();

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(k => k.OwnerId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(k => k.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(k => k.UpdatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(k => k.OwnerId);
            entity.HasIndex(k => k.Status);
            entity.HasIndex(k => k.Type);
            entity.HasIndex(k => k.DeletedAt);

            entity.HasQueryFilter(k => k.DeletedAt == null);
        });

        builder.Entity<Room>(entity =>
        {
            entity.ToTable("Rooms");

            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(r => r.AvailableRooms)
                .HasDefaultValue(0);

            entity.Property(r => r.PriceMonthly)
                .HasPrecision(18, 2);

            entity.Property(r => r.Length)
                .HasPrecision(4, 2);

            entity.Property(r => r.Width)
                .HasPrecision(4, 2);

            entity.Property(r => r.Description)
                .HasMaxLength(1000);

            entity.Property(r => r.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(r => r.Kost)
                .WithMany(k => k.Rooms)
                .HasForeignKey(r => r.KostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(r => r.KostId);
            entity.HasIndex(r => r.DeletedAt);

            entity.HasQueryFilter(r => r.DeletedAt == null && r.Kost != null && r.Kost.DeletedAt == null);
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

            entity.Property(i => i.DisplayOrder)
                .HasDefaultValue(0);

            entity.HasOne(i => i.Kost)
                .WithMany(k => k.Images)
                .HasForeignKey(i => i.KostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(i => new { i.KostId, i.DisplayOrder });

            entity.HasQueryFilter(i => i.Kost != null && i.Kost.DeletedAt == null);
        });

        builder.Entity<RoomImage>(entity =>
        {
            entity.ToTable("RoomImages");

            entity.HasKey(i => i.Id);

            entity.Property(i => i.ImagePath)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(i => i.ThumbnailPath)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(i => i.Caption)
                .HasMaxLength(255);

            entity.Property(i => i.DisplayOrder)
                .HasDefaultValue(0);

            entity.HasOne(i => i.Room)
                .WithMany(r => r.Images)
                .HasForeignKey(i => i.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(i => new { i.RoomId, i.DisplayOrder });

            entity.HasQueryFilter(i => i.Room != null && i.Room.DeletedAt == null && i.Room.Kost != null && i.Room.Kost.DeletedAt == null);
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

            entity.HasQueryFilter(kf => kf.Kost != null && kf.Kost.DeletedAt == null);
        });

        builder.Entity<RoomFacility>(entity =>
        {
            entity.ToTable("RoomFacilities");

            entity.HasKey(rf => new { rf.RoomId, rf.FacilityId });

            entity.HasOne(rf => rf.Room)
                .WithMany(r => r.RoomFacilities)
                .HasForeignKey(rf => rf.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(rf => rf.Facility)
                .WithMany(f => f.RoomFacilities)
                .HasForeignKey(rf => rf.FacilityId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasQueryFilter(rf => rf.Room != null && rf.Room.DeletedAt == null && rf.Room.Kost != null && rf.Room.Kost.DeletedAt == null);
        });

        builder.Entity<Office>(entity =>
        {
            entity.ToTable("Offices");

            entity.HasKey(o => o.Id);

            entity.Property(o => o.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(o => o.Address)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(o => o.City)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(o => o.Latitude)
                .HasPrecision(9, 6);

            entity.Property(o => o.Longitude)
                .HasPrecision(9, 6);

            entity.Property(o => o.IsActive)
                .HasDefaultValue(true);

            entity.Property(o => o.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(o => o.DeletedAt);

            entity.HasQueryFilter(o => o.DeletedAt == null);
        });

        builder.Entity<KostOfficeDistance>(entity =>
        {
            entity.ToTable("KostOfficeDistances");

            entity.HasKey(kod => new { kod.KostId, kod.OfficeId });

            entity.HasOne(kod => kod.Kost)
                .WithMany(k => k.KostOfficeDistances)
                .HasForeignKey(kod => kod.KostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(kod => kod.Office)
                .WithMany(o => o.KostOfficeDistances)
                .HasForeignKey(kod => kod.OfficeId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasQueryFilter(kod => kod.Kost != null && kod.Kost.DeletedAt == null);
        });

        builder.Entity<Review>(entity =>
        {
            entity.ToTable("Reviews", table =>
            {
                table.HasCheckConstraint("CK_Reviews_Rating", "\"Rating\" BETWEEN 1 AND 5");
                table.HasCheckConstraint("CK_Reviews_CleanlinessRating",
                    "\"CleanlinessRating\" IS NULL OR \"CleanlinessRating\" BETWEEN 1 AND 5");
                table.HasCheckConstraint("CK_Reviews_SafetyRating",
                    "\"SafetyRating\" IS NULL OR \"SafetyRating\" BETWEEN 1 AND 5");
            });

            entity.HasKey(r => r.Id);

            entity.Property(r => r.Rating)
                .IsRequired();

            entity.Property(r => r.Comment)
                .IsRequired()
                .HasMaxLength(1000);

            entity.Property(r => r.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(r => r.Kost)
                .WithMany(k => k.Reviews)
                .HasForeignKey(r => r.KostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(r => r.IdempotencyKey)
                .HasMaxLength(64);

            entity.HasIndex(r => r.KostId);
            entity.HasIndex(r => r.UserId);
            entity.HasIndex(r => new { r.UserId, r.IdempotencyKey })
                .IsUnique();

            entity.HasQueryFilter(r => r.Kost != null && r.Kost.DeletedAt == null);
        });

        builder.Entity<ReviewImage>(entity =>
        {
            entity.ToTable("ReviewImages");

            entity.HasKey(i => i.Id);

            entity.Property(i => i.ImagePath)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(i => i.ThumbnailPath)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(i => i.Caption)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasOne(i => i.Review)
                .WithMany(r => r.Images)
                .HasForeignKey(i => i.ReviewId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(i => i.ReviewId);

            entity.HasQueryFilter(i => i.Review != null && i.Review.Kost != null && i.Review.Kost.DeletedAt == null);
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