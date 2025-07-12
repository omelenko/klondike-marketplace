using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public record Url
{
    public string Value { get; init; }

    public Url(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("URL cannot be empty.");

        // Нормалізуємо URL перед валідацією
        var normalizedValue = NormalizeUrl(value);

        if (!Uri.TryCreate(normalizedValue, UriKind.Absolute, out var uriResult) ||
            (uriResult.Scheme != Uri.UriSchemeHttp && uriResult.Scheme != Uri.UriSchemeHttps))
            throw new DomainException("Must be a valid HTTP/HTTPS URL.");

        Value = normalizedValue;
    }

    private static string NormalizeUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return url;

        // Якщо URL вже абсолютний, повертаємо як є
        if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return url;

        // Якщо URL відносний і починається з /, це локальний файл
        if (url.StartsWith("/"))
        {
            // Для локальних файлів використовуємо HTTP схему з localhost для розробки
            // В продакшені це буде замінено на реальний домен через конфігурацію
            return $"http://localhost:5296{url}";
        }

        // Якщо URL не починається з /, додаємо /
        return $"http://localhost:5296/{url}";
    }

    public static implicit operator string(Url url) => url.Value;

    public override string ToString() => Value;
}