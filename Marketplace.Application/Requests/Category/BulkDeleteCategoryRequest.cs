﻿namespace Marketplace.Application.Requests.Category;

public class BulkDeleteCategoryRequest
{
    public List<Guid> Ids { get; set; } = new List<Guid>();
}
