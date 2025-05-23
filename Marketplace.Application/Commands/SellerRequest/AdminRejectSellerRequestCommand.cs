﻿﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record AdminRejectSellerRequestCommand(Guid RequestId, Guid AdminId, string? Reason = null) : IRequest<bool>;
