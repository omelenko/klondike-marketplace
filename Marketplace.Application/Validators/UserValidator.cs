using FluentValidation;
using Marketplace.Application.Commands.User;
using Marketplace.Application.Extensions;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Application.Validators;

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

