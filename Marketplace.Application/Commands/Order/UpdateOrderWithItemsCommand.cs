using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public class UpdateOrderWithItemsCommand : IRequest<UpdateOrderResponse>
{
    public Guid Id { get; set; }
    public OrderStatus? Status { get; set; }
    public PaymentStatus? PaymentStatus { get; set; }
    public string? ShippingAddress { get; set; }
    public string? PostalCode { get; set; }
    public Guid? ShippingMethodId { get; set; }
    public string? Notes { get; set; }
    public List<UpdateOrderItemDto>? Items { get; set; }
}

public class UpdateOrderItemDto
{
    public Guid Id { get; set; }
    public int Quantity { get; set; }
    public decimal? PriceAmount { get; set; }
    public string? PriceCurrency { get; set; }
}
