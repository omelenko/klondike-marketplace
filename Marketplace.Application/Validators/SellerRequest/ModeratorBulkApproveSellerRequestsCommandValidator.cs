﻿using FluentValidation;
using Marketplace.Application.Commands.SellerRequest;

namespace Marketplace.Application.Validators.SellerRequest;

public class ModeratorBulkApproveSellerRequestsCommandValidator : AbstractValidator<ModeratorBulkApproveSellerRequestsCommand>
{
    public ModeratorBulkApproveSellerRequestsCommandValidator()
    {
        RuleFor(x => x.RequestIds)
            .NotEmpty().WithMessage("Список ID запитів не може бути порожнім")
            .Must(ids => ids.Count > 0).WithMessage("Список ID запитів повинен містити хоча б один елемент");
            
        RuleForEach(x => x.RequestIds)
            .NotEmpty().WithMessage("ID запиту не може бути порожнім");

        RuleFor(x => x.ModeratorId)
            .NotEmpty().WithMessage("ID модератора не може бути порожнім");
    }
}
