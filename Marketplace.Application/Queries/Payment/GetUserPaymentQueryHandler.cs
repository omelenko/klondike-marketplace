﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Payment;

public class GetUserPaymentQueryHandler : IRequestHandler<GetUserPaymentQuery, PaymentResponse>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public GetUserPaymentQueryHandler(
        IPaymentRepository paymentRepository, 
        IOrderRepository orderRepository,
        IMapper mapper)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<PaymentResponse> Handle(GetUserPaymentQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо платіж за ID
        var payment = await _paymentRepository.GetByIdAsync(
            request.PaymentId, 
            cancellationToken,
            new Expression<Func<Domain.Entities.Payment, object>>[] {
                p => p.Order
            });

        if (payment == null)
            return null;

        // Перевіряємо, чи замовлення належить користувачу
        var order = await _orderRepository.GetByIdAsync(payment.OrderId, cancellationToken);
        if (order == null || order.CustomerId != request.UserId)
            return null;

        return _mapper.Map<PaymentResponse>(payment);
    }
}
