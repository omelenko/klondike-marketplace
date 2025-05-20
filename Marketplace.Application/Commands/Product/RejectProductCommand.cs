﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record RejectProductCommand(Guid Id, string Reason) : IRequest<bool>;
