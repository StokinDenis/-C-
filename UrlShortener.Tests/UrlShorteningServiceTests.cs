using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Services;
using Xunit;

namespace UrlShortener.Tests;

public class UrlShorteningServiceTests
{
    private static UrlShortenerDbContext CreateDb()
    {
        // InMemory провайдер EF не поддерживает ExecuteUpdateAsync
        var opts = new DbContextOptionsBuilder<UrlShortenerDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        var db = new UrlShortenerDbContext(opts);
        db.Database.OpenConnection();
        db.Database.EnsureCreated();
        return db;
    }

    [Fact]
    public async Task CreateShortUrl_Returns_NonEmptyCode()
    {
        await using var db = CreateDb();
        var service = new UrlShorteningService(db);

        var code = await service.CreateShortUrlAsync("https://example.com");

        Assert.NotEmpty(code);
        Assert.InRange(code.Length, 6, 20);
    }

    [Fact]
    public async Task CreateShortUrl_CodesAreUnpredictable()
    {
        await using var db = CreateDb();
        var service = new UrlShorteningService(db);

        var codes = new List<string>();
        for (int i = 0; i < 20; i++)
            codes.Add(await service.CreateShortUrlAsync($"https://example.com/{i}"));

        var distinct = codes.Distinct().ToList();
        Assert.Equal(20, distinct.Count);

        var sorted = codes.OrderBy(c => c).ToList();
        Assert.NotEqual(codes, sorted);
    }

    [Fact]
    public async Task GetLongUrl_Returns_CorrectUrl()
    {
        await using var db = CreateDb();
        var service = new UrlShorteningService(db);
        var longUrl = "https://github.com/dotnet";
        var code = await service.CreateShortUrlAsync(longUrl);

        var result = await service.GetLongUrlAsync(code);

        Assert.Equal(longUrl, result);
    }

    [Fact]
    public async Task GetLongUrl_ReturnsNull_ForUnknownCode()
    {
        await using var db = CreateDb();
        var service = new UrlShorteningService(db);

        var result = await service.GetLongUrlAsync("nonexistent");

        Assert.Null(result);
    }

    [Fact]
    public async Task IncrementClickCount_IncreasesCount()
    {
        await using var db = CreateDb();
        var service = new UrlShorteningService(db);
        var code = await service.CreateShortUrlAsync("https://example.com");

        await service.IncrementClickCountAsync(code);
        await service.IncrementClickCountAsync(code);

        var entity = await service.GetByShortCodeAsync(code);
        Assert.NotNull(entity);
        Assert.Equal(2, entity.ClickCount);
    }

    [Fact]
    public async Task UpdateLongUrl_ChangesUrl()
    {
        await using var db = CreateDb();
        var service = new UrlShorteningService(db);
        var code = await service.CreateShortUrlAsync("https://old.com");

        var ok = await service.UpdateLongUrlAsync(code, "https://new.com");
        var entity = await service.GetByShortCodeAsync(code);

        Assert.True(ok);
        Assert.NotNull(entity);
        Assert.Equal("https://new.com", entity.LongUrl);
    }

    [Fact]
    public async Task Delete_RemovesRecord()
    {
        await using var db = CreateDb();
        var service = new UrlShorteningService(db);
        var code = await service.CreateShortUrlAsync("https://example.com");

        var ok = await service.DeleteAsync(code);
        var entity = await service.GetByShortCodeAsync(code);

        Assert.True(ok);
        Assert.Null(entity);
    }
}
