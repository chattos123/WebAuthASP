using Microsoft.EntityFrameworkCore;
using WebApplicationTest.Models;
using WebApplicationTest.Models.PaintingDTO;

namespace WebApplicationTest.DataAccess;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Painting> Paintings => Set<Painting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureUsers(modelBuilder);
        ConfigurePaintings(modelBuilder);
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(u => u.PasswordHash)
                .IsRequired();
        });
    }

    private static void ConfigurePaintings(ModelBuilder modelBuilder)
    {
        // Minimal valid 1x1 PNG bytes for quick seeding (replace with real PNG/JPEG bytes if desired)
        byte[] samplePng = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8BQDwAEhQGAhKmMIQAAAABJRU5ErkJggg==");

        modelBuilder.Entity<Painting>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Title)
                .HasMaxLength(150)
                .IsRequired();
            entity.Property(p => p.ArtistName)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(p => p.ImageContentType)
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(p => p.ImageData)
                .IsRequired();

            entity.HasData(
                new Painting
                {
                    Id = 1,
                    Title = "Morning Over Nilgiri",
                    ArtistName = "Aarav Sen",
                    Price = 120.00m,
                    ImageContentType = "image/png",
                    ImageData = samplePng,
                    IsDefaultFeatured = true
                },
                new Painting
                {
                    Id = 2,
                    Title = "Monsoon Lanterns",
                    ArtistName = "Meera Nair",
                    Price = 185.00m,
                    ImageContentType = "image/png",
                    ImageData = samplePng,
                    IsDefaultFeatured = true
                }
            );
        });
    }

}