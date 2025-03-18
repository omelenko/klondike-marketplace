using FluentValidation;
using Marketplace.Application.Commands.Chat;

namespace Marketplace.Application.Validators;

public class StoreChatRequestValidator : AbstractValidator<StoreChatCommand>
{
    public StoreChatRequestValidator()
    {
        RuleFor(x => x.SellerId)
            .NotEmpty().WithMessage("Ідентифікатор продавця не може бути порожнім.");

        RuleFor(x => x.BuyerId)
            .NotEmpty().WithMessage("Ідентифікатор покупця не може бути порожнім.");
    }
}

public class UpdateChatRequestValidator : AbstractValidator<UpdateChatCommand>
{
    public UpdateChatRequestValidator()
    {
        RuleFor(x => x.SellerId)
            .NotEmpty().WithMessage("Ідентифікатор продавця не може бути порожнім.")
            .When(x => x.SellerId.HasValue);

        RuleFor(x => x.BuyerId)
            .NotEmpty().WithMessage("Ідентифікатор покупця не може бути порожнім.")
            .When(x => x.BuyerId.HasValue);
    }
}

