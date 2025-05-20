﻿using Marketplace.Application.Responses;
using MediatR;

namespace Marketplace.Application.Queries.Common;

/// <summary>
/// Базовий клас для запитів з пагінацією, фільтрацією та сортуванням
/// </summary>
/// <typeparam name="TResponse">Тип відповіді, яка буде повернута</typeparam>
public abstract record PaginatedQuery<TResponse>(
    string? Filter = null,
    string? OrderBy = null,
    bool Descending = false,
    int? Page = null,
    int? PageSize = null
) : IRequest<PaginatedResponse<TResponse>>;
