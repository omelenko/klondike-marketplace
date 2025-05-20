﻿using FluentValidation;
using Marketplace.Application.Commands.Product;

namespace Marketplace.Application.Validators.Product;

public class ModeratorBulkRejectProductsCommandValidator : AbstractValidator<ModeratorBulkRejectProductsCommand>
{
    public ModeratorBulkRejectProductsCommandValidator()
    {
        RuleFor(x => x.ProductIds)
            .NotEmpty().WithMessage("Список ID продуктів не може бути порожнім")
            .Must(ids => ids.Count > 0).WithMessage("Список ID продуктів повинен містити хоча б один елемент");
            
        RuleForEach(x => x.ProductIds)
            .NotEmpty().WithMessage("ID продукту не може бути порожнім");

        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Причина відхилення не може бути порожньою")
            .MaximumLength(500).WithMessage("Причина відхилення не може перевищувати 500 символів");
    }
}
