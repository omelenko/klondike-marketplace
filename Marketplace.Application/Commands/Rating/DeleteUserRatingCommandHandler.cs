﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Rating;

public class DeleteUserRatingCommandHandler : IRequestHandler<DeleteUserRatingCommand, bool>
{
    private readonly IRatingRepository _repository;

    public DeleteUserRatingCommandHandler(IRatingRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteUserRatingCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо рейтинг за ID
        var rating = await _repository.GetByIdAsync(request.RatingId, cancellationToken);

        // Перевіряємо, чи рейтинг існує і належить вказаному користувачу
        if (rating == null || rating.UserId != request.UserId)
            return false;

        // Видаляємо рейтинг
        await _repository.DeleteAsync(rating.Id, cancellationToken);

        return true;
    }
}
