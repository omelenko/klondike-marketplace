﻿namespace Marketplace.Application.Requests.Common;

/// <summary>
/// DTO для параметрів пагінації, фільтрації та сортування
/// </summary>
public class PaginationRequest
{
    /// <summary>
    /// Рядок фільтрації
    /// </summary>
    public string? Filter { get; set; }
    
    /// <summary>
    /// Поле для сортування
    /// </summary>
    public string? OrderBy { get; set; }
    
    /// <summary>
    /// Напрямок сортування (true - за спаданням, false - за зростанням)
    /// </summary>
    public bool Descending { get; set; }
    
    /// <summary>
    /// Номер сторінки (починається з 1)
    /// </summary>
    public int? Page { get; set; }
    
    /// <summary>
    /// Кількість елементів на сторінці
    /// </summary>
    public int? PageSize { get; set; }
}
