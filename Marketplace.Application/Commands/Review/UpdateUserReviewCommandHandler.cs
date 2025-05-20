﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Review;

public class UpdateUserReviewCommandHandler : IRequestHandler<UpdateUserReviewCommand, bool>
{
    private readonly IReviewRepository _repository;

    public UpdateUserReviewCommandHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateUserReviewCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо відгук за ID
        var review = await _repository.GetByIdAsync(request.ReviewId, cancellationToken);
        
        // Перевіряємо, чи відгук існує і належить вказаному користувачу
        if (review == null || review.UserId != request.UserId)
            return false;
        
        // Оновлюємо відгук
        review.Update(request.Comment);
        
        // Зберігаємо зміни
        await _repository.UpdateAsync(review, cancellationToken);
        
        return true;
    }
}
