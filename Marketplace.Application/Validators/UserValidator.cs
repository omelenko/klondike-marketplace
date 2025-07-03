using FluentValidation;
using Marketplace.Application.Commands.User;
using Marketplace.Application.Extensions;
using Marketplace.Domain.ValueObjects;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Validators;

public class CreateUserRequestValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Електронна пошта не може бути пустою.")
            .MustBeValueObject(value => new Email(value));

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Ім'я користувача не може бути пустим!");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль не може бути пустим.")
            .MinimumLength(8).WithMessage("Пароль повинен містити не менше 8 символів.")
            .Matches(@"[A-Z]").WithMessage("Пароль повинен містити хоча б одну велику літеру.")
            .Matches(@"[0-9]").WithMessage("Пароль повинен містити хоча б одну цифру.")
            .Matches(@"[!@#$%^&*]").WithMessage("Пароль повинен містити хоча б один спеціальний символ (!@#$%^&*).");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Невірна роль.");

        RuleFor(x => x.Phone)
            .MustBeValueObject(value => new Phone(value))
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Невірна стать.")
            .When(x => x.Gender.HasValue);

        RuleFor(x => x.Language)
            .IsInEnum().WithMessage("Невірна мова спілкування.")
            .When(x => x.Language.HasValue);

        RuleFor(x => x.FirstName)
            .MaximumLength(50).WithMessage("Ім'я не має перевищувати 50 символів.")
            .When(x => !string.IsNullOrEmpty(x.FirstName));

        RuleFor(x => x.LastName)
            .MaximumLength(50).WithMessage("Прізвище не має перевищувати 50 символів.")
            .When(x => !string.IsNullOrEmpty(x.LastName));

        RuleFor(x => x.Birthday)
            .LessThan(DateTime.Now).WithMessage("Дата народження має бути меншою за поточну дату.")
            .When(x => x.Birthday.HasValue);
    }
}

public class StoreUserRequestValidator : AbstractValidator<StoreUserCommand>
{
    public StoreUserRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Електронна пошта не може бути пустою.")
            .MustBeValueObject(value => new Email(value));
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Ім'я користувача не може бути пустим!");
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Пароль не може бути пустим.")
            .MustBeValueObject(value => new Password(value));

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Невірна роль.");

        RuleFor(x => x.Phone)
            .MustBeValueObject(value => new Phone(value))
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Невірна стать.")
            .When(x => x.Gender.HasValue);

        RuleFor(x => x.Language)
            .IsInEnum().WithMessage("Невірна мова спілкування.")
            .When(x => x.Language.HasValue);

        RuleFor(x => x.FirstName)
            .MaximumLength(50).WithMessage("Ім'я не має перевищувати 50 символів.")
            .When(x => !string.IsNullOrEmpty(x.FirstName));

        RuleFor(x => x.LastName)
            .MaximumLength(50).WithMessage("Прізвище не має перевищувати 50 символів.")
            .When(x => !string.IsNullOrEmpty(x.LastName));

        RuleFor(x => x.Birthday)
            .LessThan(DateTime.Now).WithMessage("Дата народження має бути меншою за поточну дату.")
            .When(x => x.Birthday.HasValue);
    }
}

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserRequestValidator()
    {
        RuleFor(x => x.Email)
            .MustBeValueObject(value => new Email(value))
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Ім'я користувача не може бути пустим!")
            .When(x => !string.IsNullOrEmpty(x.Username));

        RuleFor(x => x.Password)
            .MustBeValueObject(value => new Password(value))
            .When(x => !string.IsNullOrEmpty(x.Password));

        RuleFor(x => x.Birthday)
            .NotEmpty().WithMessage("Дата народження не може бути пустою.")
            .LessThan(DateTime.Now).WithMessage("Дата народження має бути меншою за поточну дату.")
            .When(x => x.Birthday.HasValue);

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Невірна роль.")
            .When(x => x.Role.HasValue);

        RuleFor(x => x.Phone)
            .MustBeValueObject(value => new Phone(value))
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Невірна стать.")
            .When(x => x.Gender.HasValue);

        RuleFor(x => x.Language)
            .IsInEnum().WithMessage("Невірна мова спілкування.")
            .When(x => x.Language.HasValue);

        RuleFor(x => x.FirstName)
            .MaximumLength(50).WithMessage("Ім'я не має перевищувати 50 символів.")
            .When(x => !string.IsNullOrEmpty(x.FirstName));

        RuleFor(x => x.LastName)
            .MaximumLength(50).WithMessage("Прізвище не має перевищувати 50 символів.")
            .When(x => !string.IsNullOrEmpty(x.LastName));

        RuleFor(x => x.IsApproved)
            .NotNull().WithMessage("Статус затвердження не може бути пустим.")
            .When(x => x.IsApproved.HasValue);

        RuleFor(x => x.ApprovedAt)
            .NotEmpty().WithMessage("Дата затвердження не може бути пустою.")
            .When(x => x.ApprovedAt.HasValue);

        RuleFor(x => x.ApprovedByUserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача, який затвердив, не може бути пустим.")
            .When(x => x.ApprovedByUserId.HasValue);
    }
}

public class UpdateUserProfileRequestValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileRequestValidator()
    {
        RuleFor(x => x.Email)
            .MustBeValueObject(value => new Email(value))
            .When(x => !string.IsNullOrEmpty(x.Email));

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Ім'я користувача не може бути пустим!")
            .When(x => !string.IsNullOrEmpty(x.Username));

        RuleFor(x => x.Birthday)
            .LessThan(DateTime.Now).WithMessage("Дата народження має бути меншою за поточну дату.")
            .When(x => x.Birthday.HasValue);

        RuleFor(x => x.Phone)
            .MustBeValueObject(value => new Phone(value))
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Невірна стать.")
            .When(x => x.Gender.HasValue);

        RuleFor(x => x.Language)
            .IsInEnum().WithMessage("Невірна мова спілкування.")
            .When(x => x.Language.HasValue);

        RuleFor(x => x.FirstName)
            .MaximumLength(50).WithMessage("Ім'я не має перевищувати 50 символів.")
            .When(x => !string.IsNullOrEmpty(x.FirstName));

        RuleFor(x => x.LastName)
            .MaximumLength(50).WithMessage("Прізвище не має перевищувати 50 символів.")
            .When(x => !string.IsNullOrEmpty(x.LastName));
    }
}

