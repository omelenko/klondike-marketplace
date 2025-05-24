﻿using Marketplace.Application.Responses.Admin;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Admin;

public class GetAdminRecentOrdersQueryHandler : IRequestHandler<GetAdminRecentOrdersQuery, List<AdminRecentOrderResponse>>
{
    private readonly IOrderRepository _orderRepository;

    public GetAdminRecentOrdersQueryHandler(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<List<AdminRecentOrderResponse>> Handle(GetAdminRecentOrdersQuery request, CancellationToken cancellationToken)
    {
        // Get recent orders
        var orders = await _orderRepository.GetAllAsync(
            filter: null,
            orderBy: "CreatedAt",
            descending: true,
            page: 1,
            pageSize: request.Limit,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.Order, object>>[]
            {
                o => o.Customer
            });

        // Map to response
        var result = orders.Select(o => new AdminRecentOrderResponse
        {
            Id = o.Id,
            CustomerName = o.Customer?.Username ?? "Unknown",
            Total = o.TotalPrice.Amount,
            Status = o.Status.ToString(),
            CreatedAt = o.CreatedAt
        }).ToList();

        return result;
    }
}
