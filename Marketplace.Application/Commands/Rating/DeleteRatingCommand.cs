using MediatR;

namespace Marketplace.Application.Commands.Rating;

public record DeleteRatingCommand(Guid Id) : IRequest<bool>;
