﻿using MediatR;

namespace Marketplace.Application.Commands.Product;

public record ApproveProductCommand(Guid Id) : IRequest<bool>;
