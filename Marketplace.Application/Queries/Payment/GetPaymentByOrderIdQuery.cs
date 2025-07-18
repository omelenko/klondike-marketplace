using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Payment;

public record GetPaymentByOrderIdQuery(Guid OrderId) : IRequest<PaymentResponse?>;
