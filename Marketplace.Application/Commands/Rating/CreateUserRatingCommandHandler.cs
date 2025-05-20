﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Rating;

public class CreateUserRatingCommandHandler : IRequestHandler<CreateUserRatingCommand, Guid>
{
    private readonly IRatingRepository _ratingRepository;
    private readonly IProductRepository _productRepository;

    public CreateUserRatingCommandHandler(
        IRatingRepository ratingRepository,
        IProductRepository productRepository)
    {
        _ratingRepository = ratingRepository;
        _productRepository = productRepository;
    }

    public async Task<Guid> Handle(CreateUserRatingCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо, чи існує продукт
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new InvalidOperationException($"Продукт з ID {request.ProductId} не знайдений.");

        // Перевіряємо, чи вже існує рейтинг від цього користувача для цього продукту
        var existingRatings = await _ratingRepository.GetAllAsync(
            filter: r => r.UserId == request.UserId && r.ProductId == request.ProductId,
            cancellationToken: cancellationToken
        );

        if (existingRatings.Any())
            throw new InvalidOperationException("Ви вже оцінили цей продукт. Ви можете оновити існуючий рейтинг.");

        // Створюємо новий рейтинг
        var rating = new Domain.Entities.Rating(
            request.UserId,
            request.ProductId,
            request.Service,
            request.DeliveryTime,
            request.Accuracy,
            request.Comment
        );

        await _ratingRepository.AddAsync(rating, cancellationToken);
        return rating.Id;
    }
}
