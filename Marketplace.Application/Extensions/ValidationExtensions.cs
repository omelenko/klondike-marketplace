using FluentValidation;
using Marketplace.Domain.Exceptions;

namespace Marketplace.Application.Extensions;

public static class ValidationExtensions
{
    public static IRuleBuilderOptions<T, string> MustBeValueObject<T, TValueObject>(
        this IRuleBuilder<T, string> ruleBuilder,
        Func<string, TValueObject> factory)
    {
        return ruleBuilder.Custom((value, context) =>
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
}
