﻿using Marketplace.Application.Responses.Admin;
using MediatR;

namespace Marketplace.Application.Queries.Admin;

public record GetAdminPendingSellerRequestsQuery(int Limit) : IRequest<List<AdminSellerRequestResponse>>;
