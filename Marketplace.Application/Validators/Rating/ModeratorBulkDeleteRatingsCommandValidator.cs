﻿using FluentValidation;
using Marketplace.Application.Commands.Rating;

namespace Marketplace.Application.Validators.Rating;

public class ModeratorBulkDeleteRatingsCommandValidator : AbstractValidator<ModeratorBulkDeleteRatingsCommand>
{
    public ModeratorBulkDeleteRatingsCommandValidator()
    {
        RuleFor(x => x.RatingIds)
            .NotEmpty().WithMessage("Список ID рейтингів не може бути порожнім")
            .Must(ids => ids.Count > 0).WithMessage("Список ID рейтингів повинен містити хоча б один елемент");
            
        RuleForEach(x => x.RatingIds)
            .NotEmpty().WithMessage("ID рейтингу не може бути порожнім");
    }
}
