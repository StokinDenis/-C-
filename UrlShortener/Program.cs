using Microsoft.EntityFrameworkCore;
using UrlShortener.Data;
using UrlShortener.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddScoped<UrlShorteningService>();

var conn = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' не задана");

builder.Services.AddDbContext<UrlShortenerDbContext>(options =>
{
    if (conn.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase) ||
        conn.StartsWith("Filename=", StringComparison.OrdinalIgnoreCase))
    {
        options.UseSqlite(conn);
    }
    else
    {
        options.UseMySql(conn, ServerVersion.AutoDetect(conn));
    }
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UrlShortenerDbContext>();
    if (conn.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase) ||
        conn.StartsWith("Filename=", StringComparison.OrdinalIgnoreCase))
    {
        await db.Database.EnsureCreatedAsync();
    }
    else
    {
        await db.Database.MigrateAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();

// иначе /Index и т.п. ушли бы в редирект как shortCode
var reservedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "index", "privacy", "create", "edit", "delete", "favicon.ico"
};

app.MapGet("/{shortCode:minlength(1):maxlength(20)}", async (
    string shortCode,
    UrlShorteningService service,
    CancellationToken ct) =>
{
    if (reservedPaths.Contains(shortCode))
        return Results.NotFound();

    var longUrl = await service.GetLongUrlAsync(shortCode, ct);
    if (longUrl == null)
        return Results.NotFound();

    await service.IncrementClickCountAsync(shortCode, ct);
    return Results.Redirect(longUrl, permanent: false);
});

app.Run();
