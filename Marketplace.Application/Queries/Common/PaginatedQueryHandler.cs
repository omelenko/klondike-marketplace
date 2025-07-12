﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using Microsoft.Extensions.Configuration;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Common;

/// <summary>
/// Базовий клас для обробників запитів з пагінацією
/// </summary>
/// <typeparam name="TQuery">Тип запиту</typeparam>
/// <typeparam name="TEntity">Тип сутності</typeparam>
/// <typeparam name="TResponse">Тип відповіді</typeparam>
public abstract class PaginatedQueryHandler<TQuery, TEntity, TResponse>
    where TQuery : PaginatedQuery<TResponse>
    where TEntity : class
    where TResponse : class
{
    protected readonly IMapper Mapper;
    protected readonly string BaseUrl;

    protected PaginatedQueryHandler(IConfiguration configuration, IMapper mapper)
    {
        Mapper = mapper;
        BaseUrl = configuration["Frontend:BaseUrl"]
            ?? throw new ArgumentNullException("Frontend:BaseUrl is not configured.");
    }

    /// <summary>
    /// Створює пагіновану відповідь з результату пагінації
    /// </summary>
    /// <param name="request">Запит</param>
    /// <param name="pagedResult">Результат пагінації</param>
    /// <param name="path">Шлях для URL</param>
    /// <returns>Пагінована відповідь</returns>
    protected PaginatedResponse<TResponse> CreatePaginatedResponse(
        TQuery request,
        PagedResult<TEntity> pagedResult,
        string path)
    {
        var mappedData = Mapper.Map<List<TResponse>>(pagedResult.Items);

        int page = pagedResult.Page;
        int pageSize = pagedResult.PageSize;
        int total = pagedResult.TotalCount;
        int lastPage = pagedResult.TotalPages;
        int from = total == 0 ? 0 : ((page - 1) * pageSize) + 1;
        int to = Math.Min(from + pageSize - 1, total);

        var queryParams = new Dictionary<string, string?>
        {
            { "filter", request.Filter },
            { "orderBy", request.OrderBy },
            { "descending", request.Descending.ToString().ToLower() },
            { "pageSize", pageSize.ToString() }
        };

        string BuildUrl(int pageNum) =>
            $"{BaseUrl}/{path}?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value ?? string.Empty)}"))}&page={pageNum}";

        return new PaginatedResponse<TResponse>
        {
            Total = total,
            PerPage = pageSize,
            CurrentPage = page,
            LastPage = lastPage,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(lastPage),
            NextPageUrl = page < lastPage ? BuildUrl(page + 1) : null,
            PrevPageUrl = page > 1 ? BuildUrl(page - 1) : null,
            Path = $"{BaseUrl}/{path}",
            From = from,
            To = to,
            Data = mappedData
        };
    }

    /// <summary>
    /// Створює порожню пагіновану відповідь
    /// </summary>
    /// <param name="request">Запит</param>
    /// <param name="path">Шлях для URL</param>
    /// <returns>Порожня пагінована відповідь</returns>
    protected PaginatedResponse<TResponse> CreateEmptyPaginatedResponse(
        TQuery request,
        string path)
    {
        var queryParams = new Dictionary<string, string?>
        {
            { "filter", request.Filter },
            { "orderBy", request.OrderBy },
            { "descending", request.Descending.ToString().ToLower() },
            { "pageSize", (request.PageSize ?? 15).ToString() }
        };

        string BuildUrl(int pageNum) =>
            $"{BaseUrl}/{path}?{string.Join("&", queryParams
                .Where(kvp => kvp.Value != null)
                .Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value ?? string.Empty)}"))}&page={pageNum}";

        return new PaginatedResponse<TResponse>
        {
            Total = 0,
            PerPage = request.PageSize ?? 15,
            CurrentPage = 1,
            LastPage = 1,
            FirstPageUrl = BuildUrl(1),
            LastPageUrl = BuildUrl(1),
            NextPageUrl = null,
            PrevPageUrl = null,
            Path = $"{BaseUrl}/{path}",
            From = 0,
            To = 0,
            Data = new List<TResponse>()
        };
    }

    /// <summary>
    /// Отримує пагіновані дані з репозиторію
    /// </summary>
    /// <param name="repository">Репозиторій</param>
    /// <param name="filter">Фільтр</param>
    /// <param name="request">Запит</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <param name="includes">Включення</param>
    /// <returns>Результат пагінації</returns>
    protected async Task<PagedResult<TEntity>> GetPagedDataAsync<TRepository>(
        TRepository repository,
        Expression<Func<TEntity, bool>>? filter,
        TQuery request,
        CancellationToken cancellationToken,
        params Expression<Func<TEntity, object>>[] includes)
        where TRepository : IRepository<TEntity>
    {
        // Отримання пагінованих даних з використанням нового методу
        return await repository.GetPagedAsync(
            filter: filter,
            orderBy: request.OrderBy,
            descending: request.Descending,
            page: request.Page ?? 1,
            pageSize: request.PageSize ?? 15,
            cancellationToken: cancellationToken,
            includes: includes);
    }
}
