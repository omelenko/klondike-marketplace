﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

/// <summary>
/// Команда для схвалення запиту на роль продавця адміністратором або модератором
/// </summary>
/// <param name="RequestId">ID запиту на роль продавця</param>
/// <param name="AdminId">ID адміністратора або модератора, який схвалює запит</param>
public record AdminApproveSellerRequestCommand(Guid RequestId, Guid AdminId) : IRequest<bool>;
