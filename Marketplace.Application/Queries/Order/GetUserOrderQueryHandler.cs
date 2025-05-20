﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Order;

public class GetUserOrderQueryHandler : IRequestHandler<GetUserOrderQuery, OrderResponse>
{
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;

    public GetUserOrderQueryHandler(IOrderRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<OrderResponse> Handle(GetUserOrderQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо замовлення за ID
        var order = await _repository.GetByIdAsync(
            request.OrderId, 
            cancellationToken,
            new Expression<Func<Domain.Entities.Order, object>>[] {
                o => o.ShippingMethod,
                o => o.ShippingAddress
            });

        // Перевіряємо, чи замовлення існує і належить вказаному користувачу
        if (order == null || order.CustomerId != request.UserId)
            return null;

        return _mapper.Map<OrderResponse>(order);
    }
}
