namespace UrlShortener.Models;

public class ShortUrl
{
    public int Id { get; set; }
    public required string LongUrl { get; set; }
    public required string ShortCode { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public long ClickCount { get; set; }
}
