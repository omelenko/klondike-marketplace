﻿using MediatR;
using Marketplace.Application.Responses;

namespace Marketplace.Application.Queries.SellerRequest;

public record GetUserSellerRequestQuery(Guid RequestId, Guid UserId) : IRequest<SellerRequestResponse>;
