﻿using FluentValidation;
using Marketplace.Application.Commands.Message;
using Marketplace.Domain.Repositories;

namespace Marketplace.Application.Validators.Message;

public class ModeratorUpdateMessageCommandValidator : AbstractValidator<ModeratorUpdateMessageCommand>
{
    private readonly IMessageRepository _repository;

    public ModeratorUpdateMessageCommandValidator(IMessageRepository repository)
    {
        _repository = repository;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID повідомлення не може бути порожнім")
            .MustAsync(ExistAsync).WithMessage("Повідомлення з вказаним ID не існує");

        RuleFor(x => x.MessageText)
            .NotEmpty().WithMessage("Текст повідомлення не може бути порожнім")
            .MaximumLength(1000).WithMessage("Текст повідомлення не може перевищувати 1000 символів");
    }

    private async Task<bool> ExistAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _repository.ExistsAsync(id, cancellationToken);
    }
}
