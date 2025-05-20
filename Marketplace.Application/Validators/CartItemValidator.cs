﻿using FluentValidation;
using Marketplace.Application.Commands.CartItem;

namespace Marketplace.Application.Validators;

public class StoreCartItemRequestValidator : AbstractValidator<StoreCartItemCommand>
{
    public StoreCartItemRequestValidator()
    {
        RuleFor(x => x.CartId)
            .NotEmpty().WithMessage("Ідентифікатор кошика не може бути пустим.");

        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("Ідентифікатор товару не може бути пустим.");

        RuleFor(x => x.Quantity)
            .GreaterThan((uint)0).WithMessage("Кількість має бути більшою за нуль.");
    }
}

public class UpdateCartItemRequestValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Ідентифікатор елемента кошика не може бути пустим.");

        RuleFor(x => x.Quantity)
            .GreaterThan((uint)0).WithMessage("Кількість має бути більшою за нуль.");
    }
}

public class DeleteCartItemRequestValidator : AbstractValidator<DeleteCartItemCommand>
{
    public DeleteCartItemRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Ідентифікатор елемента кошика не може бути пустим.");
    }
}
