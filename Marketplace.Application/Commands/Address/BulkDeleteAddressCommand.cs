﻿using MediatR;

namespace Marketplace.Application.Commands.Address;

public record BulkDeleteAddressCommand(List<Guid> Ids) : IRequest<int>;
