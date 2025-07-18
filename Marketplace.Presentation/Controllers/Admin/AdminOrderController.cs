using Marketplace.Application.Commands.Order;
using Marketplace.Application.Commands.OrderItem;
using Marketplace.Application.Queries.Order;
using Marketplace.Application.Queries.OrderNote;
using Marketplace.Application.Queries.OrderItem;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Models;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Marketplace.Domain.Entities;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Presentation.Controllers.Admin;

[ApiController]
[Authorize(Roles = "Admin,Moderator")]
[Route("api/admin/orders")]
public class AdminOrderController : BasicApiController
{
    private readonly IMediator _mediator;

    public AdminOrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllOrders(
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        [FromQuery] OrderStatus? status = null,
        [FromQuery] PaymentStatus? paymentStatus = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllOrderQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize,
            status,
            paymentStatus);

        var response = await _mediator.Send(query, cancellationToken);
        return Ok(ApiResponse<PaginatedResponse<OrderResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetOrderById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetOrderQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<OrderResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Замовлення не знайдено."));
    }

    [HttpGet("{id}/items")]
    public async Task<IActionResult> GetOrderItems(
        [FromRoute] Guid id,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        // Create a query to get order items for admin (no user restriction)
        var query = new GetAdminOrderItemsQuery(
            id,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<PaginatedResponse<OrderItemResponse>>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Замовлення не знайдено."));
    }

    [HttpPost("{id}/items")]
    public async Task<IActionResult> AddOrderItem(
        [FromRoute] Guid id,
        [FromBody] AddOrderItemRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            // Parse currency
            if (!Enum.TryParse<Currency>(request.PriceCurrency, true, out var currency))
            {
                return BadRequest(ApiResponse.Failure($"Invalid currency: {request.PriceCurrency}"));
            }

            var command = new StoreOrderItemCommand(
                id,
                request.ProductId,
                (uint)request.Quantity,
                currency,
                request.PriceAmount
            );

            var itemId = await _mediator.Send(command, cancellationToken);

            return Created(
                $"/api/admin/orders/{id}/items/{itemId}",
                ApiResponse<object>.SuccessWithData(new { id = itemId }, "Товар успішно додано до замовлення."));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.Failure($"Помилка при додаванні товару: {ex.Message}"));
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(
        [FromRoute] Guid id,
        [FromBody] UpdateOrderWithItemsRequest request,
        CancellationToken cancellationToken)
    {
        // Add detailed logging
        Console.WriteLine($"UpdateOrder called with id: {id}");
        Console.WriteLine($"Request data: Status='{request.Status}', PaymentStatus='{request.PaymentStatus}', Items count={request.Items?.Count ?? 0}");

        // Parse and validate Status
        OrderStatus? status = null;
        if (!string.IsNullOrEmpty(request.Status))
        {
            if (Enum.TryParse<OrderStatus>(request.Status, out var parsedStatus))
            {
                status = parsedStatus;
                Console.WriteLine($"Successfully parsed Status: {status}");
            }
            else
            {
                Console.WriteLine($"Failed to parse Status: '{request.Status}'. Valid values: {string.Join(", ", Enum.GetNames<OrderStatus>())}");
                return BadRequest(ApiResponse.Failure($"Invalid order status: {request.Status}"));
            }
        }

        // Parse and validate PaymentStatus
        PaymentStatus? paymentStatus = null;
        if (!string.IsNullOrEmpty(request.PaymentStatus))
        {
            if (Enum.TryParse<PaymentStatus>(request.PaymentStatus, out var parsedPaymentStatus))
            {
                paymentStatus = parsedPaymentStatus;
                Console.WriteLine($"Successfully parsed PaymentStatus: {paymentStatus}");
            }
            else
            {
                Console.WriteLine($"Failed to parse PaymentStatus: '{request.PaymentStatus}'. Valid values: {string.Join(", ", Enum.GetNames<PaymentStatus>())}");
                return BadRequest(ApiResponse.Failure($"Invalid payment status: {request.PaymentStatus}"));
            }
        }

        var command = new UpdateOrderWithItemsCommand
        {
            Id = id,
            Status = status,
            PaymentStatus = paymentStatus,
            ShippingAddress = request.ShippingAddress,
            PostalCode = request.PostalCode,
            ShippingMethodId = request.ShippingMethodId,
            Notes = request.Notes,
            Items = request.Items?.Select(item => new UpdateOrderItemDto
            {
                Id = item.Id,
                Quantity = item.Quantity,
                PriceAmount = item.PriceAmount,
                PriceCurrency = item.PriceCurrency
            }).ToList()
        };

        var response = await _mediator.Send(command, cancellationToken);

        return response.Success
            ? Ok(ApiResponse.SuccessResponse(response.Message))
            : BadRequest(ApiResponse.Failure(response.Message));
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        [FromRoute] Guid id,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken cancellationToken)
    {
        // Parse OrderStatus if provided
        OrderStatus? orderStatus = null;
        if (!string.IsNullOrEmpty(request.Status))
        {
            if (Enum.TryParse<OrderStatus>(request.Status, true, out var parsedOrderStatus))
            {
                orderStatus = parsedOrderStatus;
            }
            else
            {
                return BadRequest(ApiResponse.Failure($"Invalid order status: {request.Status}"));
            }
        }

        // Parse PaymentStatus if provided
        PaymentStatus? paymentStatus = null;
        if (!string.IsNullOrEmpty(request.PaymentStatus))
        {
            if (Enum.TryParse<PaymentStatus>(request.PaymentStatus, true, out var parsedPaymentStatus))
            {
                paymentStatus = parsedPaymentStatus;
            }
            else
            {
                return BadRequest(ApiResponse.Failure($"Invalid payment status: {request.PaymentStatus}"));
            }
        }

        var command = new UpdateOrderCommand
        {
            Id = id,
            Status = orderStatus,
            PaymentStatus = paymentStatus,
            Notes = request.Notes
        };

        var response = await _mediator.Send(command, cancellationToken);

        return response.Success
            ? Ok(ApiResponse.SuccessResponse(response.Message))
            : BadRequest(ApiResponse.Failure(response.Message));
    }

    [HttpPatch("{id}/payment-status")]
    public async Task<IActionResult> UpdatePaymentStatus(
        [FromRoute] Guid id,
        [FromBody] UpdatePaymentStatusRequest request,
        CancellationToken cancellationToken)
    {
        // Add detailed logging
        Console.WriteLine($"UpdatePaymentStatus called with id: {id}, paymentStatus: '{request.PaymentStatus}'");

        if (string.IsNullOrEmpty(request.PaymentStatus))
        {
            Console.WriteLine("PaymentStatus is null or empty");
            return BadRequest(ApiResponse.Failure("Payment status is required"));
        }

        if (!Enum.TryParse<PaymentStatus>(request.PaymentStatus, out var paymentStatus))
        {
            Console.WriteLine($"Failed to parse PaymentStatus: '{request.PaymentStatus}'. Valid values: {string.Join(", ", Enum.GetNames<PaymentStatus>())}");
            return BadRequest(ApiResponse.Failure($"Invalid payment status: {request.PaymentStatus}"));
        }

        Console.WriteLine($"Successfully parsed PaymentStatus: {paymentStatus}");

        var command = new UpdateOrderCommand
        {
            Id = id,
            PaymentStatus = paymentStatus
        };

        var response = await _mediator.Send(command, cancellationToken);

        return response.Success
            ? Ok(ApiResponse.SuccessResponse(response.Message))
            : BadRequest(ApiResponse.Failure(response.Message));
    }

    [HttpPost("{id}/notes")]
    public async Task<IActionResult> AddOrderNote(
        [FromRoute] Guid id,
        [FromBody] AddOrderNoteRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = GetCurrentUserId();
        if (!currentUserId.HasValue)
        {
            return Unauthorized(ApiResponse.Failure("Користувач не автентифікований."));
        }

        var command = new AddOrderNoteCommand(id, request.Note, currentUserId);
        var response = await _mediator.Send(command, cancellationToken);

        return response != null
            ? Ok(ApiResponse<OrderNoteResponse>.SuccessWithData(response, "Нотатка успішно додана."))
            : BadRequest(ApiResponse.Failure("Не вдалося додати нотатку."));
    }

    [HttpGet("{id}/notes")]
    public async Task<IActionResult> GetOrderNotes([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetOrderNotesQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<List<OrderNoteResponse>>.SuccessWithData(response));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteOrderCommand(id);
        var result = await _mediator.Send(command, cancellationToken);

        return result 
            ? NoContent() 
            : NotFound(ApiResponse.Failure("Замовлення не знайдено."));
    }
}
