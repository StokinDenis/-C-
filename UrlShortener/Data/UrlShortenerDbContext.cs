using Microsoft.EntityFrameworkCore;
using UrlShortener.Models;

namespace UrlShortener.Data;

public class UrlShortenerDbContext : DbContext
{
    public UrlShortenerDbContext(DbContextOptions<UrlShortenerDbContext> options)
        : base(options)
    {
    }

    public DbSet<ShortUrl> ShortUrls => Set<ShortUrl>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortUrl>(e =>
        {
            e.Property(s => s.LongUrl).HasMaxLength(2048);
            e.Property(s => s.ShortCode).HasMaxLength(20);

            e.HasIndex(s => s.ShortCode).IsUnique();
            e.HasIndex(s => s.CreatedAt);
        });
    }
}
