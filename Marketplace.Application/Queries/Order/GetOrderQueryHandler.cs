using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.Entities;
using MediatR;

namespace Marketplace.Application.Queries.Order;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderResponse>
{
    private readonly IOrderRepository _repository;
    private readonly IMapper _mapper;

    public GetOrderQueryHandler(IOrderRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<OrderResponse> Handle(GetOrderQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken,
            o => o.Customer,
            o => o.ShippingMethod,
            o => o.ShippingAddress);
        if (item == null)
            return null;

        var response = _mapper.Map<OrderResponse>(item);

        // Set payment status text based on enum value
        response.PaymentStatusText = response.PaymentStatus switch
        {
            Marketplace.Domain.Entities.PaymentStatus.Pending => "Pending",
            Marketplace.Domain.Entities.PaymentStatus.Completed => "Completed",
            Marketplace.Domain.Entities.PaymentStatus.Refunded => "Refunded",
            Marketplace.Domain.Entities.PaymentStatus.Failed => "Failed",
            _ => "Unknown"
        };

        // Set payment method text based on enum value
        response.PaymentMethodText = response.PaymentMethod switch
        {
            Marketplace.Domain.Entities.PaymentMethod.Card => "Card",
            Marketplace.Domain.Entities.PaymentMethod.PayPal => "PayPal",
            Marketplace.Domain.Entities.PaymentMethod.BankTransfer => "Bank Transfer",
            _ => "Unknown"
        };

        return response;
    }
}
