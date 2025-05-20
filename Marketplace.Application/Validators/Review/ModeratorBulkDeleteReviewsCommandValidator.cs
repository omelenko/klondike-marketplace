﻿using FluentValidation;
using Marketplace.Application.Commands.Review;

namespace Marketplace.Application.Validators.Review;

public class ModeratorBulkDeleteReviewsCommandValidator : AbstractValidator<ModeratorBulkDeleteReviewsCommand>
{
    public ModeratorBulkDeleteReviewsCommandValidator()
    {
        RuleFor(x => x.ReviewIds)
            .NotEmpty().WithMessage("Список ID відгуків не може бути порожнім")
            .Must(ids => ids.Count > 0).WithMessage("Список ID відгуків повинен містити хоча б один елемент");
            
        RuleForEach(x => x.ReviewIds)
            .NotEmpty().WithMessage("ID відгуку не може бути порожнім");
    }
}
