using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UrlShortener.Services;

namespace UrlShortener.Pages;

public class IndexModel : PageModel
{
    private readonly UrlShorteningService _service;

    public IndexModel(UrlShorteningService service)
    {
        _service = service;
    }

    public List<Models.ShortUrl> Items { get; set; } = [];
    public string? Message { get; set; }
    public bool IsError { get; set; }

    [BindProperty]
    [Url(ErrorMessage = "Введите корректный URL (например, https://example.com)")]
    [Required(ErrorMessage = "Укажите URL")]
    [StringLength(2048)]
    public string? NewLongUrl { get; set; }

    public string GetShortUrl(string shortCode)
    {
        var request = HttpContext.Request;
        return $"{request.Scheme}://{request.Host}/{shortCode}";
    }

    public async Task OnGetAsync()
    {
        Items = await _service.GetAllAsync();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (string.IsNullOrWhiteSpace(NewLongUrl))
        {
            Message = "Укажите URL для сокращения";
            IsError = true;
            Items = await _service.GetAllAsync();
            return Page();
        }

        if (!Uri.TryCreate(NewLongUrl, UriKind.Absolute, out var uri) || !uri.Scheme.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            Message = "Некорректный URL. Должен начинаться с http:// или https://";
            IsError = true;
            Items = await _service.GetAllAsync();
            return Page();
        }

        try
        {
            var code = await _service.CreateShortUrlAsync(NewLongUrl.Trim());
            Message = $"Ссылка создана: {GetShortUrl(code)}";
            Items = await _service.GetAllAsync();
            return Page();
        }
        catch (Exception ex)
        {
            Message = ex.Message;
            IsError = true;
            Items = await _service.GetAllAsync();
            return Page();
        }
    }

    public async Task<IActionResult> OnPostEditAsync(string shortCode, string newLongUrl)
    {
        if (string.IsNullOrWhiteSpace(shortCode) || string.IsNullOrWhiteSpace(newLongUrl))
        {
            Message = "Некорректные данные";
            IsError = true;
            Items = await _service.GetAllAsync();
            return Page();
        }

        if (!Uri.TryCreate(newLongUrl.Trim(), UriKind.Absolute, out var uri) || !uri.Scheme.StartsWith("http", StringComparison.OrdinalIgnoreCase))
        {
            Message = "Некорректный URL. Должен начинаться с http:// или https://";
            IsError = true;
            Items = await _service.GetAllAsync();
            return Page();
        }

        var ok = await _service.UpdateLongUrlAsync(shortCode, newLongUrl.Trim());
        Message = ok ? "Ссылка обновлена" : "Ссылка не найдена";
        if (!ok) IsError = true;
        Items = await _service.GetAllAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(string shortCode)
    {
        if (string.IsNullOrWhiteSpace(shortCode))
        {
            Message = "Некорректные данные";
            IsError = true;
            Items = await _service.GetAllAsync();
            return Page();
        }

        var ok = await _service.DeleteAsync(shortCode);
        Message = ok ? "Ссылка удалена" : "Ссылка не найдена";
        if (!ok) IsError = true;
        Items = await _service.GetAllAsync();
        return Page();
    }
}
