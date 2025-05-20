﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Review;

public class ModeratorBulkDeleteReviewsCommandHandler : IRequestHandler<ModeratorBulkDeleteReviewsCommand, int>
{
    private readonly IReviewRepository _repository;

    public ModeratorBulkDeleteReviewsCommandHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(ModeratorBulkDeleteReviewsCommand request, CancellationToken cancellationToken)
    {
        int deletedCount = 0;

        foreach (var id in request.ReviewIds)
        {
            try
            {
                var review = await _repository.GetByIdAsync(id, cancellationToken);
                if (review != null)
                {
                    await _repository.DeleteAsync(review.Id, cancellationToken);
                    deletedCount++;
                }
            }
            catch
            {
                // Ігноруємо помилки для окремих відгуків
            }
        }

        return deletedCount;
    }
}
