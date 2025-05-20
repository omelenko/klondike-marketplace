﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Review;

public class DeleteUserReviewCommandHandler : IRequestHandler<DeleteUserReviewCommand, bool>
{
    private readonly IReviewRepository _repository;

    public DeleteUserReviewCommandHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteUserReviewCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо відгук за ID
        var review = await _repository.GetByIdAsync(request.ReviewId, cancellationToken);

        // Перевіряємо, чи відгук існує і належить вказаному користувачу
        if (review == null || review.UserId != request.UserId)
            return false;

        // Видаляємо відгук
        await _repository.DeleteAsync(review.Id, cancellationToken);

        return true;
    }
}
