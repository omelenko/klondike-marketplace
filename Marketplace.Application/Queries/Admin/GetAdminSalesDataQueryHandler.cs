﻿using Marketplace.Application.Responses.Admin;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Admin;

public class GetAdminSalesDataQueryHandler : IRequestHandler<GetAdminSalesDataQuery, List<AdminSalesDataItem>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IOrderItemRepository _orderItemRepository;

    public GetAdminSalesDataQueryHandler(
        IOrderRepository orderRepository,
        IOrderItemRepository orderItemRepository)
    {
        _orderRepository = orderRepository;
        _orderItemRepository = orderItemRepository;
    }

    public async Task<List<AdminSalesDataItem>> Handle(GetAdminSalesDataQuery request, CancellationToken cancellationToken)
    {
        // Get all orders
        var orders = await _orderRepository.GetAllAsync(
            filter: null,
            cancellationToken: cancellationToken);

        // Determine date range based on period
        DateTime startDate;
        string format;
        Func<DateTime, string> groupByFunc;

        switch (request.Period.ToLower())
        {
            case "year":
                startDate = DateTime.UtcNow.AddYears(-1);
                format = "MMM yyyy";
                groupByFunc = d => d.ToString("MMM yyyy");
                break;
            case "month":
                startDate = DateTime.UtcNow.AddMonths(-1);
                format = "dd MMM";
                groupByFunc = d => d.ToString("dd MMM");
                break;
            case "week":
            default:
                startDate = DateTime.UtcNow.AddDays(-7);
                format = "dd MMM";
                groupByFunc = d => d.ToString("dd MMM");
                break;
        }

        // Filter orders by date range
        var filteredOrders = orders.Where(o => o.CreatedAt >= startDate).ToList();

        // Get order items for filtered orders
        var orderIds = filteredOrders.Select(o => o.Id).ToList();
        var orderItems = await _orderItemRepository.GetAllAsync(
            filter: oi => orderIds.Contains(oi.OrderId),
            cancellationToken: cancellationToken);

        // Group by date and calculate total sales
        var salesByDate = filteredOrders
            .GroupBy(o => groupByFunc(o.CreatedAt))
            .Select(g => new
            {
                Date = g.Key,
                Orders = g.ToList()
            })
            .OrderBy(g => g.Orders.Min(o => o.CreatedAt))
            .ToList();

        var result = new List<AdminSalesDataItem>();

        foreach (var group in salesByDate)
        {
            var groupOrderIds = group.Orders.Select(o => o.Id).ToList();
            var groupOrderItems = orderItems.Where(oi => groupOrderIds.Contains(oi.OrderId)).ToList();
            var totalSales = groupOrderItems.Sum(oi => oi.Price.Amount * oi.Quantity);

            result.Add(new AdminSalesDataItem
            {
                Label = group.Date,
                Value = totalSales
            });
        }

        return result;
    }
}
