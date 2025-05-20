﻿namespace Marketplace.Application.Responses;

public class CategoryTreeNode
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public List<CategoryTreeNode> Children { get; set; } = new List<CategoryTreeNode>();
}
