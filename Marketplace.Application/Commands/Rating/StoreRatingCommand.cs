using MediatR;

namespace Marketplace.Application.Commands.Rating;

public record StoreRatingCommand(
    Guid UserId,
    Guid ProductId,
    int Service,
    int DeliveryTime,
    int Accuracy,
    string? Comment
) : IRequest<Guid>;
