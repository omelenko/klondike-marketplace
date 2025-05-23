﻿using Marketplace.Application.Responses.Admin;
using MediatR;

namespace Marketplace.Application.Queries.Admin;

public record GetAdminRecentOrdersQuery(int Limit) : IRequest<List<AdminRecentOrderResponse>>;
