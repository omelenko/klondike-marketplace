﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Review;

public class ModeratorUpdateReviewCommandHandler : IRequestHandler<ModeratorUpdateReviewCommand, bool>
{
    private readonly IReviewRepository _repository;

    public ModeratorUpdateReviewCommandHandler(IReviewRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ModeratorUpdateReviewCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var review = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (review == null)
                return false;

            // Оновлюємо відгук
            review.Update(request.Comment);

            await _repository.UpdateAsync(review, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
