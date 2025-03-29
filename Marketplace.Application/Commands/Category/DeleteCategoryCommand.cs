using MediatR;

namespace Marketplace.Application.Commands.Category;

public record DeleteCategoryCommand(Guid Id) : IRequest<bool>;
