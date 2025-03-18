using FluentValidation;
using Marketplace.Application.Commands.Message;

namespace Marketplace.Application.Validators;

public class StoreMessageRequestValidator : AbstractValidator<StoreMessageCommand>
{
    public StoreMessageRequestValidator()
    {
        RuleFor(x => x.ChatId)
            .NotEmpty().WithMessage("Ідентифікатор чату не може бути пустим.");

        RuleFor(x => x.SenderId)
            .NotEmpty().WithMessage("Ідентифікатор відправника не може бути пустим.");

        RuleFor(x => x.MessageText)
            .NotEmpty().WithMessage("Текст повідомлення не може бути пустим.")
            .MaximumLength(1000).WithMessage("Текст повідомлення не має перевищувати 1000 символів.");
    }
}

public class UpdateMessageRequestValidator : AbstractValidator<UpdateMessageCommand>
{
    public UpdateMessageRequestValidator()
    {
        RuleFor(x => x.ChatId)
            .NotEmpty().WithMessage("Ідентифікатор чату не може бути пустим.")
            .When(x => x.ChatId.HasValue);

        RuleFor(x => x.SenderId)
            .NotEmpty().WithMessage("Ідентифікатор відправника не може бути пустим.")
            .When(x => x.SenderId.HasValue);

        RuleFor(x => x.MessageText)
            .MaximumLength(1000).WithMessage("Текст повідомлення не має перевищувати 1000 символів.")
            .When(x => !string.IsNullOrEmpty(x.MessageText));

        RuleFor(x => x.IsRead)
            .NotNull().WithMessage("Статус прочитання не може бути пустим.")
            .When(x => x.IsRead.HasValue);
    }
}

