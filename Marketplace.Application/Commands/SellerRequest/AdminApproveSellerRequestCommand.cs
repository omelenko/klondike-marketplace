﻿﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

public record AdminApproveSellerRequestCommand(Guid RequestId, Guid AdminId) : IRequest<bool>;
