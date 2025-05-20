﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class ApproveProductCommandHandler : IRequestHandler<ApproveProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public ApproveProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(ApproveProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null)
                return false;

            // Використовуємо системний ID для схвалення, оскільки ми не маємо доступу до ID користувача в обробнику команд
            // В контролері ми передамо ID поточного користувача
            await _repository.ApproveAsync(request.Id, Guid.Empty, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
