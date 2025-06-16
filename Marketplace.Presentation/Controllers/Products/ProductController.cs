﻿using Marketplace.Application.Commands.Meta;
using Marketplace.Application.Commands.Product;
using Marketplace.Application.Commands.ProductImage;
using Marketplace.Application.Queries.Product;
using Marketplace.Application.Queries.ProductImage;
using Marketplace.Application.Requests.Common;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Products;

[ApiController]
[Route("api/products")]
public class ProductController : BasicApiController
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationRequest request,
        [FromQuery] string? status = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? stock = null,
        CancellationToken cancellationToken = default)
    {
        // Parse status if provided
        Domain.Entities.ProductStatus? productStatus = null;
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<Domain.Entities.ProductStatus>(status, true, out var parsedStatus))
        {
            productStatus = parsedStatus;
        }

        var query = new GetAllProductQuery(
            request.Filter,
            request.OrderBy,
            request.Descending,
            request.Page,
            request.PageSize,
            productStatus,
            categoryId,
            stock);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpGet("slug/{slug}")]
    public async Task<IActionResult> GetBySlug([FromRoute] string slug, CancellationToken cancellationToken)
    {
        var query = new GetProductBySlugQuery(slug);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(response) : NotFound();
    }

    [HttpGet("{id}/images")]
    public async Task<IActionResult> GetImages([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductImagesQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }
}
