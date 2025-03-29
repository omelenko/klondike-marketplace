using MediatR;

namespace Marketplace.Application.Commands.Address;

public record DeleteAddressCommand(Guid Id) : IRequest<bool>;
