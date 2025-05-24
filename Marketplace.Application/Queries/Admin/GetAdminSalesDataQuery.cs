﻿using Marketplace.Application.Responses.Admin;
using MediatR;

namespace Marketplace.Application.Queries.Admin;

public record GetAdminSalesDataQuery(string Period) : IRequest<List<AdminSalesDataItem>>;
