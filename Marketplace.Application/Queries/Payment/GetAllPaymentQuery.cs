using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Payment;

public record GetAllPaymentQuery() : IRequest<List<PaymentResponse>>;
