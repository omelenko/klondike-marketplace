using FluentValidation;
using Marketplace.Application.Commands.Notification;

namespace Marketplace.Application.Validators;

public class StoreNotificationRequestValidator : AbstractValidator<StoreNotificationCommand>
{
    public StoreNotificationRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Заголовок не може бути пустим.")
            .MaximumLength(100).WithMessage("Заголовок не має перевищувати 100 символів.");
    }
}

public class UpdateNotificationRequestValidator : AbstractValidator<UpdateNotificationCommand>
{
    public UpdateNotificationRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.")
            .When(x => x.UserId.HasValue);

        RuleFor(x => x.Title)
            .MaximumLength(100).WithMessage("Заголовок не має перевищувати 100 символів.")
            .When(x => !string.IsNullOrEmpty(x.Title));

        RuleFor(x => x.IsRead)
            .NotNull().WithMessage("Статус прочитання не може бути пустим.")
            .When(x => x.IsRead.HasValue);
    }
}

