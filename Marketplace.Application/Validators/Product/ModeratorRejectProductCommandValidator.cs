﻿using FluentValidation;
using Marketplace.Application.Commands.Product;

namespace Marketplace.Application.Validators.Product;

public class ModeratorRejectProductCommandValidator : AbstractValidator<ModeratorRejectProductCommand>
{
    public ModeratorRejectProductCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("ID продукту не може бути порожнім");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Причина відхилення не може бути порожньою")
            .MaximumLength(500).WithMessage("Причина відхилення не може перевищувати 500 символів");
    }
}
