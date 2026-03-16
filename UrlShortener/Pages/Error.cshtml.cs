using Microsoft.AspNetCore.Mvc.RazorPages;

namespace UrlShortener.Pages;

public class ErrorModel : PageModel
{
    public string ErrorMessage { get; set; } = "Произошла ошибка при обработке запроса.";
}
