using MediatR;

namespace Marketplace.Application.Commands.ShippingMethod;

public record DeleteShippingMethodCommand(Guid Id) : IRequest<bool>;
