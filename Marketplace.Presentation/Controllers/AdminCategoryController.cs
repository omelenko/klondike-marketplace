﻿using Marketplace.Application.Commands.Category;
using Marketplace.Application.Queries.Category;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/admin/categories")]
[Authorize(Roles = "Admin")]
public class AdminCategoryController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminCategoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllCategoryQuery(filter, orderBy, descending, page, pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        // Format the response to match what the frontend expects
        return Ok(new { categories = response.Data, totalCount = response.Total });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCategoryQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] StoreCategoryCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);

        return response != null
            ? CreatedAtAction(nameof(GetById), new { id = response }, new { success = true, category = response })
            : BadRequest(new { success = false, message = "Failed to create category" });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        // Ensure the ID in the route matches the ID in the command
        if (id != command.Id)
        {
            return BadRequest(new { success = false, message = "ID mismatch between route and body" });
        }

        var response = await _mediator.Send(command, cancellationToken);

        return response != null
            ? Ok(new { success = true, category = response })
            : BadRequest(new { success = false, message = "Failed to update category" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteCategoryCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(new { success = true, message = "Category deleted successfully" })
            : NotFound(new { success = false, message = "Category not found" });
    }

    [HttpGet("tree")]
    public async Task<IActionResult> GetCategoryTree(CancellationToken cancellationToken)
    {
        var query = new GetAllCategoryQuery(null, "name", false, null, null);
        var response = await _mediator.Send(query, cancellationToken);

        // Build a tree structure from the flat list
        var allCategories = response.Data.ToList();
        var rootCategories = allCategories.Where(c => c.ParentId == Guid.Empty).ToList();

        var tree = BuildCategoryTree(rootCategories, allCategories);

        return Ok(tree);
    }

    [HttpPatch("{id}/move")]
    public async Task<IActionResult> MoveCategory(
        [FromRoute] Guid id,
        [FromBody] MoveCategoryRequest request,
        CancellationToken cancellationToken)
    {
        // Get the category to update
        var getQuery = new GetCategoryQuery(id);
        var category = await _mediator.Send(getQuery, cancellationToken);

        if (category == null)
        {
            return NotFound(new { success = false, message = "Category not found" });
        }

        // Create an update command with the new parent ID
        var updateCommand = new UpdateCategoryCommand(
            id,
            category.Name,
            category.Description,
            null, // slug
            null, // image
            request.ParentId,
            null, // status
            null, // metaTitle
            null  // metaDescription
        );

        var result = await _mediator.Send(updateCommand, cancellationToken);

        return result != null
            ? Ok(new { success = true, message = "Category moved successfully" })
            : BadRequest(new { success = false, message = "Failed to move category" });
    }

    [HttpGet("{id}/products")]
    public async Task<IActionResult> GetCategoryProducts(
        [FromRoute] Guid id,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        // This would typically call a query to get products by category ID
        // For now, we'll return a simple response
        await Task.Delay(100, cancellationToken); // Just to make it actually async

        return Ok(new {
            products = new object[] { },
            pagination = new {
                total = 0,
                page = page ?? 1,
                limit = pageSize ?? 10,
                totalPages = 0
            }
        });
    }

    // Helper method to build a category tree
    private List<CategoryTreeNode> BuildCategoryTree(
        List<Application.Responses.CategoryResponse> rootCategories,
        List<Application.Responses.CategoryResponse> allCategories)
    {
        var result = new List<CategoryTreeNode>();

        foreach (var category in rootCategories)
        {
            var node = new CategoryTreeNode
            {
                Id = category.Id.ToString(),
                Name = category.Name,
                Slug = category.Slug,
                Image = category.Image,
                Children = new List<CategoryTreeNode>()
            };

            // Find children
            var children = allCategories.Where(c => c.ParentId == category.Id).ToList();
            if (children.Any())
            {
                node.Children = BuildCategoryTree(children, allCategories);
            }

            result.Add(node);
        }

        return result;
    }
}

// Helper classes
public class MoveCategoryRequest
{
    public Guid? ParentId { get; set; }
}

public class CategoryTreeNode
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public List<CategoryTreeNode> Children { get; set; } = new List<CategoryTreeNode>();
}
