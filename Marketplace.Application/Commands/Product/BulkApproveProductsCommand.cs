﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record BulkApproveProductsCommand(List<Guid> Ids) : IRequest<int>;
