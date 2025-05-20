﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Review;

public class CreateUserReviewCommandHandler : IRequestHandler<CreateUserReviewCommand, Guid>
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IRatingRepository _ratingRepository;
    private readonly IProductRepository _productRepository;

    public CreateUserReviewCommandHandler(
        IReviewRepository reviewRepository,
        IRatingRepository ratingRepository,
        IProductRepository productRepository)
    {
        _reviewRepository = reviewRepository;
        _ratingRepository = ratingRepository;
        _productRepository = productRepository;
    }

    public async Task<Guid> Handle(CreateUserReviewCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує продукт
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new InvalidOperationException($"Продукт з ID {request.ProductId} не знайдений.");

        // Перевіряємо, чи існує рейтинг
        var rating = await _ratingRepository.GetByIdAsync(request.RatingId, cancellationToken);
        if (rating == null)
            throw new InvalidOperationException($"Рейтинг з ID {request.RatingId} не знайдений.");

        // Перевіряємо, чи рейтинг належить користувачу
        if (rating.UserId != request.UserId)
            throw new InvalidOperationException("Ви не можете використовувати чужий рейтинг для відгуку.");

        // Перевіряємо, чи рейтинг стосується того ж продукту
        if (rating.ProductId != request.ProductId)
            throw new InvalidOperationException("Рейтинг повинен стосуватися того ж продукту, що і відгук.");

        // Перевіряємо, чи існує батьківський відгук, якщо він вказаний
        if (request.ParentId.HasValue)
        {
            var parentReview = await _reviewRepository.GetByIdAsync(request.ParentId.Value, cancellationToken);
            if (parentReview == null)
                throw new InvalidOperationException($"Батьківський відгук з ID {request.ParentId.Value} не знайдений.");

            // Перевіряємо, чи батьківський відгук стосується того ж продукту
            if (parentReview.ProductId != request.ProductId)
                throw new InvalidOperationException("Батьківський відгук повинен стосуватися того ж продукту.");
        }

        // Створюємо новий відгук
        var review = new Domain.Entities.Review(
            request.UserId,
            request.ProductId,
            rating,
            request.ParentId,
            request.Comment
        );

        await _reviewRepository.AddAsync(review, cancellationToken);
        return review.Id;
    }
}
