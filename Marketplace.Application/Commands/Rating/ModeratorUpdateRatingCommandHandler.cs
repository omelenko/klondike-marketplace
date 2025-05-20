﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Rating;

public class ModeratorUpdateRatingCommandHandler : IRequestHandler<ModeratorUpdateRatingCommand, bool>
{
    private readonly IRatingRepository _repository;

    public ModeratorUpdateRatingCommandHandler(IRatingRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ModeratorUpdateRatingCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var rating = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (rating == null)
                return false;

            // Оновлюємо рейтинг
            rating.Update(
                service: request.Service,
                deliveryTime: request.DeliveryTime,
                accuracy: request.Accuracy,
                comment: request.Comment
            );

            await _repository.UpdateAsync(rating, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
