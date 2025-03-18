using MediatR;

namespace Marketplace.Application.Commands.Rating;

public record UpdateRatingCommand(
    Guid Id,
    int? Service,
    int? DeliveryTime,
    int? Accuracy,
    string? Comment
) : IRequest<Unit>;