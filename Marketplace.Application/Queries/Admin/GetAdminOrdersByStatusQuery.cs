﻿using Marketplace.Application.Responses.Admin;
using MediatR;

namespace Marketplace.Application.Queries.Admin;

public record GetAdminOrdersByStatusQuery() : IRequest<List<AdminOrdersByStatusItem>>;
