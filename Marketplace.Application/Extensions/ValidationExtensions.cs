using FluentValidation;
using Marketplace.Domain.Exceptions;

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
