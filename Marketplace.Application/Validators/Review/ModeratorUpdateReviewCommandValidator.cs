﻿using FluentValidation;
using Marketplace.Application.Commands.Review;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Validators.Review;

public class ModeratorUpdateReviewCommandValidator : AbstractValidator<ModeratorUpdateReviewCommand>
{
    private readonly IReviewRepository _repository;

    public ModeratorUpdateReviewCommandValidator(IReviewRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID відгуку не може бути порожнім")
            .MustAsync(ExistAsync).WithMessage("Відгук з вказаним ID не існує");

        RuleFor(x => x.Comment)
            .NotEmpty().WithMessage("Коментар не може бути порожнім")
            .MaximumLength(1000).WithMessage("Коментар не може перевищувати 1000 символів");
    }

    private async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ExistsAsync(id, cancellationToken);
    }
}
