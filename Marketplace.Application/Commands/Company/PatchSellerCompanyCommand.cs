﻿using MediatR;

namespace Marketplace.Application.Commands.Company;

public record PatchSellerCompanyCommand(
    Guid UserId,
    Dictionary<string, object> PatchData
) : IRequest<bool>;
