using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.Entities;
using MediatR;
using System.Linq;

namespace Marketplace.Application.Queries.Order;

public class GetOrderQueryHandler : IRequestHandler<GetOrderQuery, OrderResponse>
{
    private readonly IOrderRepository _repository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IMapper _mapper;

    public GetOrderQueryHandler(IOrderRepository repository, IPaymentRepository paymentRepository, IMapper mapper)
    {
        _repository = repository;
        _paymentRepository = paymentRepository;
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

        // Get payment information for this order
        var payment = await _paymentRepository.GetAllAsync(
            filter: p => p.OrderId == request.Id,
            cancellationToken: cancellationToken);
        var orderPayment = payment.FirstOrDefault();

        if (orderPayment != null)
        {
            // Set payment information from Payment entity
            response.PaymentStatus = orderPayment.Status;
            response.PaymentMethod = orderPayment.PaymentMethod;
            response.PaymentStatusText = orderPayment.Status switch
            {
                Marketplace.Domain.Entities.PaymentStatus.Pending => "Pending",
                Marketplace.Domain.Entities.PaymentStatus.Completed => "Completed",
                Marketplace.Domain.Entities.PaymentStatus.Refunded => "Refunded",
                Marketplace.Domain.Entities.PaymentStatus.Failed => "Failed",
                _ => "Unknown"
            };
            response.PaymentMethodText = orderPayment.PaymentMethod switch
            {
                Marketplace.Domain.Entities.PaymentMethod.Card => "Card",
                Marketplace.Domain.Entities.PaymentMethod.PayPal => "PayPal",
                Marketplace.Domain.Entities.PaymentMethod.BankTransfer => "Bank Transfer",
                _ => "Unknown"
            };
        }
        else
        {
            // Set default values if no payment found
            response.PaymentStatus = null;
            response.PaymentMethod = null;
            response.PaymentStatusText = "Unknown";
            response.PaymentMethodText = "Unknown";
        }

        return response;
    }
}
