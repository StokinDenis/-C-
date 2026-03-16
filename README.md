# Сокращатель URL

Тестовое задание: веб-приложение для сокращения URL на ASP.NET Core 9 с MySQL (MariaDB).

## Запуск

1. Укажите строку подключения в `appsettings.json` или `appsettings.Development.json`:
   ```
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=urlshortener;User=root;Password=ваш_пароль;"
   }
   ```

2. Запустите приложение:
   ```bash
   dotnet run --project UrlShortener
   ```

3. Откройте в браузере: http://localhost:5000

БД создаётся автоматически при первом запуске (миграции применяются автоматически).

## Требования

- .NET 9.0 SDK
- MySQL или MariaDB

## Функционал

- Сокращение URL с непредсказуемыми кодами (криптостойкий RNG)
- Редирект по короткой ссылке с подсчётом переходов
- Редактирование длинной ссылки (попап)
- Удаление записей
- Валидация ввода

## Тесты

```bash
dotnet test
```

## Структура

- `UrlShortener/` — веб-приложение
- `UrlShortener.Tests/` — модульные тесты
