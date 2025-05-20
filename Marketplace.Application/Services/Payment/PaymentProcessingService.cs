using Marketplace.Application.Commands.Payment;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;
using Marketplace.Infrastructure.Payments;

namespace Marketplace.Application.Services;

public interface IPaymentProcessingService
{
    Task<string> ProcessPaymentAsync(InitiatePaymentCommand dto);
}

public class PaymentProcessingService : IPaymentProcessingService
{
    private readonly IPaymentService _paymentService;

    public PaymentProcessingService(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public async Task<string> ProcessPaymentAsync(InitiatePaymentCommand dto)
    {
        // Map DTO to Domain entity
        var payment = new Payment(
            dto.OrderId,
            dto.PaymentMethod,
            new Money(dto.AmountAmount, dto.AmountCurrency),
            PaymentStatus.Pending);

        // Delegate to infrastructure
        return await _paymentService.ProcessPaymentAsync(payment, dto.UserId);
    }
}