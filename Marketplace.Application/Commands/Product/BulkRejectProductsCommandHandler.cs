﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class BulkRejectProductsCommandHandler : IRequestHandler<BulkRejectProductsCommand, int>
{
    private readonly IProductRepository _repository;

    public BulkRejectProductsCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(BulkRejectProductsCommand request, CancellationToken cancellationToken)
    {
        int rejectedCount = 0;

        try
        {
            await _repository.BulkRejectAsync(request.Ids, request.Reason, cancellationToken);
            rejectedCount = request.Ids.Count;
        }
        catch (Exception)
        {
            // Якщо виникла помилка, повертаємо кількість успішно відхилених продуктів
        }

        return rejectedCount;
    }
}
