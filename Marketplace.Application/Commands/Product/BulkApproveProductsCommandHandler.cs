﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class BulkApproveProductsCommandHandler : IRequestHandler<BulkApproveProductsCommand, int>
{
    private readonly IProductRepository _repository;

    public BulkApproveProductsCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(BulkApproveProductsCommand request, CancellationToken cancellationToken)
    {
        int approvedCount = 0;

        try
        {
            // Використовуємо системний ID для схвалення, оскільки ми не маємо доступу до ID користувача в обробнику команд
            // В контролері ми передамо ID поточного користувача
            await _repository.BulkApproveAsync(request.Ids, Guid.Empty, cancellationToken);
            approvedCount = request.Ids.Count;
        }
        catch (Exception)
        {
            // Якщо виникла помилка, повертаємо кількість успішно схвалених продуктів
        }

        return approvedCount;
    }
}
