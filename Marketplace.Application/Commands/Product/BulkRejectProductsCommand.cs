﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record BulkRejectProductsCommand(List<Guid> Ids, string Reason) : IRequest<int>;
