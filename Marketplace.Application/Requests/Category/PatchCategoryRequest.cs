﻿namespace Marketplace.Application.Requests.Category;

public class PatchCategoryRequest
{
    public string? Name { get; set; }
    public string? Slug { get; set; }
    public string? Description { get; set; }
    public string? Image { get; set; }
    public Guid? ParentId { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaImage { get; set; }
    public string? MetaDescription { get; set; }
}
