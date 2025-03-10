using FluentValidation;
using Marketplace.Application.Requests;
using Marketplace.Application.Extensions;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Validators;

public class StoreCompanyRequestValidator : AbstractValidator<StoreCompanyRequest>
{
    public StoreCompanyRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ім'я не може бути пустим.")
            .MaximumLength(100).WithMessage("Ім'я не має перевищувати 100 символів.");

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .WithName("Slug");

        RuleFor(x => x.ContactEmail)
            .MustBeValueObject(value => new Email(value))
            .WithName("ContactEmail");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Опис не може бути пустим.")
            .MaximumLength(500).WithMessage("Опис не має перевищувати 500 символів.");

        RuleFor(x => x.ImageUrl)
            .MustBeValueObject(value => new Url(value))
            .WithName("ImageUrl");

        RuleFor(x => x.ContactPhone)
            .MustBeValueObject(value => new Phone(value))
            .WithName("ContactPhone");

        RuleFor(x => x.AddressStreet)
            .NotEmpty().WithMessage("Вулиця не може бути пустою.");

        RuleFor(x => x.AddressCity)
            .NotEmpty().WithMessage("Місто не може бути пустим.");

        RuleFor(x => x.AddressCountry)
            .NotEmpty().WithMessage("Країна не може бути пустою.");
    }
}

public class UpdateCompanyRequestValidator : AbstractValidator<UpdateCompanyRequest>
{
    public UpdateCompanyRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ім'я не може бути пустим.")
            .MaximumLength(100).WithMessage("Ім'я не має перевищувати 100 символів.");

        RuleFor(x => x.Slug)
            .MustBeValueObject(value => new Slug(value))
            .WithName("Slug");

        RuleFor(x => x.ContactEmail)
            .MustBeValueObject(value => new Email(value))
            .WithName("ContactEmail");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Опис не може бути пустим.")
            .MaximumLength(500).WithMessage("Опис не має перевищувати 500 символів.");

        RuleFor(x => x.ImageUrl)
            .MustBeValueObject(value => new Url(value))
            .WithName("ImageUrl");

        RuleFor(x => x.ContactPhone)
            .MustBeValueObject(value => new Phone(value))
            .WithName("ContactPhone");

        RuleFor(x => x.AddressStreet)
            .NotEmpty().WithMessage("Вулиця не може бути пустою.");

        RuleFor(x => x.AddressCity)
            .NotEmpty().WithMessage("Місто не може бути пустим.");

        RuleFor(x => x.AddressCountry)
            .NotEmpty().WithMessage("Країна не може бути пустою.");
    }
}
