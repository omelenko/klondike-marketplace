﻿using FluentValidation;
using Marketplace.Application.Commands.Cart;
using Marketplace.Application.Queries.Cart;

namespace Marketplace.Application.Validators;

public class GetCartRequestValidator : AbstractValidator<GetCartQuery>
{
    public GetCartRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");
    }
}

public class ClearCartRequestValidator : AbstractValidator<ClearCartCommand>
{
    public ClearCartRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");
    }
}

public class CheckoutCartRequestValidator : AbstractValidator<CheckoutCartCommand>
{
    public CheckoutCartRequestValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("Ідентифікатор користувача не може бути пустим.");

        RuleFor(x => x.ShippingAddressId)
            .NotEmpty().WithMessage("Ідентифікатор адреси доставки не може бути пустим.");

        RuleFor(x => x.ShippingMethodId)
            .NotEmpty().WithMessage("Ідентифікатор методу доставки не може бути пустим.");
    }
}
