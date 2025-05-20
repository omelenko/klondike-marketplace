using FluentValidation;
using Marketplace.Presentation.Controllers.UserCarts;

namespace Marketplace.Presentation.Validators;

public class AddCartItemRequestValidator : AbstractValidator<AddCartItemRequest>
{
    public AddCartItemRequestValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор товару не може бути пустим.");

        RuleFor(x => x.Quantity)
            .GreaterThan((uint)0).WithMessage("Кількість має бути більшою за нуль.");
    }
}

public class UpdateCartItemRequestValidator : AbstractValidator<UpdateCartItemRequest>
{
    public UpdateCartItemRequestValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan((uint)0).WithMessage("Кількість має бути більшою за нуль.");
    }
}
