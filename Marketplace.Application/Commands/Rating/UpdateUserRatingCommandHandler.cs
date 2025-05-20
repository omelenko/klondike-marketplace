﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Rating;

public class UpdateUserRatingCommandHandler : IRequestHandler<UpdateUserRatingCommand, bool>
{
    private readonly IRatingRepository _repository;

    public UpdateUserRatingCommandHandler(IRatingRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(UpdateUserRatingCommand request, CancellationToken cancellationToken)
    {
        // Отримуємо рейтинг за ID
        var rating = await _repository.GetByIdAsync(request.RatingId, cancellationToken);
        
        // Перевіряємо, чи рейтинг існує і належить вказаному користувачу
        if (rating == null || rating.UserId != request.UserId)
            return false;
        
        // Оновлюємо рейтинг
        rating.Update(
            request.Service,
            request.DeliveryTime,
            request.Accuracy,
            request.Comment
        );
        
        // Зберігаємо зміни
        await _repository.UpdateAsync(rating, cancellationToken);
        
        return true;
    }
}
