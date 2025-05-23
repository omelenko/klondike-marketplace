﻿﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record AdminBulkRejectSellerRequestsCommand(List<Guid> RequestIds, Guid AdminId, string? Reason = null) : IRequest<int>;
