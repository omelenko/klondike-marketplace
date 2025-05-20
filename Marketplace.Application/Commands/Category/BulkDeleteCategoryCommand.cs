﻿using MediatR;

namespace Marketplace.Application.Commands.Category;

public record BulkDeleteCategoryCommand(List<Guid> Ids) : IRequest<int>;
