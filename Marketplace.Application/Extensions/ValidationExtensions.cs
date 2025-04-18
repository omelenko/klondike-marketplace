using FluentValidation;
using Marketplace.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace Marketplace.Application.Extensions;

public static class ValidationExtensions
{
    public static IRuleBuilderOptions<T, string> MustBeValueObject<T, TValueObject>(
        this IRuleBuilder<T, string> ruleBuilder,
        Func<string, TValueObject> factory)
    {
        return (IRuleBuilderOptions<T, string>)ruleBuilder.Custom((value, context) =>
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    context.AddFailure("Значення не може бути пустим.");
                    return;
                }

                try
                {
                    factory(value); // Спроба створити VO
                }
                catch (DomainException ex)
                {
                    context.AddFailure(ex.Message); // Додаємо помилку з DomainException
                }
            });
    }
    public static bool IsValidPassword(string password)
    {
        var hasNumber = new Regex(@"[0-9]+"); //мінімум одна цифра
        var hasUpperChar = new Regex(@"[A-Z]+"); //мінімум одна велика літера
        var hasMinimum8Chars = new Regex(@".{8,}"); //мінімум 8 символів

        var isValidated = hasNumber.IsMatch(password) && hasUpperChar.IsMatch(password) && hasMinimum8Chars.IsMatch(password);
        return isValidated;
    }
    public static bool BeAValidUrl(string? url)
    {
        return string.IsNullOrEmpty(url) ||
               (Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps));
    }
    public static bool BeAValidPostalCode(string postalCode)
    {
        // Приклад валідації, можна адаптувати під конкретний формат
        return postalCode.Length >= 5 && postalCode.All(char.IsLetterOrDigit);
    }
}
