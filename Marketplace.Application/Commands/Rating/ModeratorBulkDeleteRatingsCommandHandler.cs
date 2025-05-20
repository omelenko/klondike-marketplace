﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Rating;

public class ModeratorBulkDeleteRatingsCommandHandler : IRequestHandler<ModeratorBulkDeleteRatingsCommand, int>
{
    private readonly IRatingRepository _repository;

    public ModeratorBulkDeleteRatingsCommandHandler(IRatingRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(ModeratorBulkDeleteRatingsCommand request, CancellationToken cancellationToken)
    {
        int deletedCount = 0;

        foreach (var id in request.RatingIds)
        {
            try
            {
                var rating = await _repository.GetByIdAsync(id, cancellationToken);
                if (rating != null)
                {
                    await _repository.DeleteAsync(rating.Id, cancellationToken);
                    deletedCount++;
                }
            }
            catch
            {
                // Ігноруємо помилки для окремих рейтингів
            }
        }

        return deletedCount;
    }
}
