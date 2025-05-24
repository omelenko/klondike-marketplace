﻿﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record AdminBulkApproveSellerRequestsCommand(List<Guid> RequestIds, Guid AdminId) : IRequest<int>;
