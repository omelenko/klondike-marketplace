using MediatR;

namespace Marketplace.Application.Commands.Product;

public record BulkUpdateProductCategoryCommand(
    Guid FromCategoryId,
    Guid ToCategoryId
) : IRequest<int>;
