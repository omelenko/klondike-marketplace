﻿using FluentValidation;
using Marketplace.Application.Commands.Rating;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Validators.Rating;

public class ModeratorUpdateRatingCommandValidator : AbstractValidator<ModeratorUpdateRatingCommand>
{
    private readonly IRatingRepository _repository;

    public ModeratorUpdateRatingCommandValidator(IRatingRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID рейтингу не може бути порожнім")
            .MustAsync(ExistAsync).WithMessage("Рейтинг з вказаним ID не існує");

        RuleFor(x => x.Service)
            .InclusiveBetween(1, 5).When(x => x.Service.HasValue).WithMessage("Оцінка сервісу повинна бути від 1 до 5");

        RuleFor(x => x.DeliveryTime)
            .InclusiveBetween(1, 5).When(x => x.DeliveryTime.HasValue).WithMessage("Оцінка часу доставки повинна бути від 1 до 5");

        RuleFor(x => x.Accuracy)
            .InclusiveBetween(1, 5).When(x => x.Accuracy.HasValue).WithMessage("Оцінка точності повинна бути від 1 до 5");

        RuleFor(x => x.Comment)
            .MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Comment)).WithMessage("Коментар не може перевищувати 1000 символів");
    }

    private async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ExistsAsync(id, cancellationToken);
    }
}
