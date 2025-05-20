﻿using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class RejectProductCommandHandler : IRequestHandler<RejectProductCommand, bool>
{
    private readonly IProductRepository _repository;

    public RejectProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(RejectProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var product = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (product == null)
                return false;

            await _repository.RejectAsync(request.Id, request.Reason, cancellationToken);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
