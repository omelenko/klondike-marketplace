﻿using Marketplace.Application.Responses.Admin;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Admin;

public class GetAdminOrdersByStatusQueryHandler : IRequestHandler<GetAdminOrdersByStatusQuery, List<AdminOrdersByStatusItem>>
{
    private readonly IOrderRepository _orderRepository;

    public GetAdminOrdersByStatusQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<List<AdminOrdersByStatusItem>> Handle(GetAdminOrdersByStatusQuery request, CancellationToken cancellationToken)
    {
        // Get all orders
        var orders = await _orderRepository.GetAllAsync(
            filter: null,
            cancellationToken: cancellationToken);

        // Group orders by status
        var ordersByStatus = orders
            .GroupBy(o => o.Status)
            .Select(g => new AdminOrdersByStatusItem
            {
                Status = g.Key.ToString(),
                Count = g.Count()
            })
            .ToList();

        return ordersByStatus;
    }
}
