﻿using MediatR;

namespace Marketplace.Application.Commands.SellerRequest;

/// <summary>
/// Команда для відхилення запиту на роль продавця адміністратором або модератором
/// </summary>
/// <param name="RequestId">ID запиту на роль продавця</param>
/// <param name="AdminId">ID адміністратора або модератора, який відхиляє запит</param>
/// <param name="Reason">Причина відхилення (опціонально)</param>
public record AdminRejectSellerRequestCommand(Guid RequestId, Guid AdminId, string? Reason = null) : IRequest<bool>;
