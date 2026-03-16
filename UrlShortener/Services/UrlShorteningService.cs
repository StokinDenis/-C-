using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Models;

namespace UrlShortener.Services;

public class UrlShorteningService
{
    // без 0/O и 1/l — путаются при копировании
    private const string Base62Chars = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int CodeLength = 8;

    private readonly UrlShortenerDbContext _db;
    private static readonly RandomNumberGenerator _rng = RandomNumberGenerator.Create();

    public UrlShorteningService(UrlShortenerDbContext db)
    {
        _db = db;
    }

    public async Task<string> CreateShortUrlAsync(string longUrl, CancellationToken ct = default)
    {
        string code;
        int attempts = 0;
        const int maxAttempts = 10;

        do
        {
            code = GenerateRandomCode();
            var exists = await _db.ShortUrls.AnyAsync(s => s.ShortCode == code, ct);
            if (!exists) break;
            attempts++;
        }
        while (attempts < maxAttempts);

        if (attempts >= maxAttempts)
            throw new InvalidOperationException("Не удалось сгенерировать уникальный код");

        var entity = new ShortUrl
        {
            LongUrl = longUrl,
            ShortCode = code,
            CreatedAt = DateTime.UtcNow
        };

        _db.ShortUrls.Add(entity);
        await _db.SaveChangesAsync(ct);
        return code;
    }

    private static string GenerateRandomCode()
    {
        var bytes = new byte[CodeLength];
        _rng.GetBytes(bytes);

        var result = new char[CodeLength];
        for (int i = 0; i < CodeLength; i++)
            result[i] = Base62Chars[bytes[i] % Base62Chars.Length];

        return new string(result);
    }

    public async Task<string?> GetLongUrlAsync(string shortCode, CancellationToken ct = default) =>
        await _db.ShortUrls
            .Where(s => s.ShortCode == shortCode)
            .Select(s => s.LongUrl)
            .FirstOrDefaultAsync(ct);

    public async Task IncrementClickCountAsync(string shortCode, CancellationToken ct = default)
    {
        await _db.ShortUrls
            .Where(s => s.ShortCode == shortCode)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.ClickCount, x => x.ClickCount + 1), ct);
    }

    public async Task<ShortUrl?> GetByShortCodeAsync(string shortCode, CancellationToken ct = default) =>
        await _db.ShortUrls.FirstOrDefaultAsync(s => s.ShortCode == shortCode, ct);

    public async Task<List<ShortUrl>> GetAllAsync(CancellationToken ct = default) =>
        await _db.ShortUrls.OrderByDescending(s => s.CreatedAt).ToListAsync(ct);

    public async Task<bool> UpdateLongUrlAsync(string shortCode, string newLongUrl, CancellationToken ct = default)
    {
        var entity = await _db.ShortUrls.FirstOrDefaultAsync(s => s.ShortCode == shortCode, ct);
        if (entity == null) return false;

        entity.LongUrl = newLongUrl;
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteAsync(string shortCode, CancellationToken ct = default)
    {
        var entity = await _db.ShortUrls.FirstOrDefaultAsync(s => s.ShortCode == shortCode, ct);
        if (entity == null) return false;

        _db.ShortUrls.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
