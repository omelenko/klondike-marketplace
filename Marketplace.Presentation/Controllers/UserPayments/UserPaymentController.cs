using Marketplace.Application.Commands.Payment;
using Marketplace.Application.Queries.Payment;
using Marketplace.Application.Responses;
using Marketplace.Application.Services;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.UserPayments;

[ApiController]
[Route("api/users/me/payments")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Admin,Moderator")]
public class UserPaymentController : BasicApiController
{
    private readonly IMediator _mediator;
    private readonly IPaymentProcessingService _paymentService;

    public UserPaymentController(IMediator mediator, IPaymentProcessingService paymentService)
    {
        _mediator = mediator;
        _paymentService = paymentService;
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
        var userId = GetCurrentUserId().Value;

        // Отримуємо платежі поточного користувача
        var query = new GetPaymentsByUserIdQuery(
            userId,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<PaymentResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        var query = new GetUserPaymentQuery(id, userId);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<PaymentResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Платіж не знайдено або він не належить вам."));
    }

    [HttpPost]
    [Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
    public async Task<IActionResult> Create([FromBody] InitiatePaymentCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId().Value;

        // Встановлюємо UserId для команди
        var commandWithUserId = command with { UserId = userId };
        var paymentId = await _mediator.Send(commandWithUserId, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = paymentId },
            ApiResponse<object>.SuccessWithData(new { id = paymentId }, "Платіж успішно ініційовано."));
    }

    [HttpPost("/pay")]
    public async Task<IActionResult> ProcessPayment([FromBody] InitiatePaymentCommand payment)
    {
        var result = await _paymentService.ProcessPaymentAsync(payment);
        return Ok(result);
    }

    [HttpGet("order/{orderId}")]
    [Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
    public async Task<IActionResult> GetByOrderId(Guid orderId, CancellationToken cancellationToken)
    {
        var query = new GetPaymentByOrderIdQuery(orderId);
        var payment = await _mediator.Send(query, cancellationToken);

        if (payment == null)
            return NotFound(ApiResponse.Failure("Платіж для цього замовлення не знайдено."));

        return Ok(ApiResponse<PaymentResponse>.SuccessWithData(payment, "Платіж успішно знайдено."));
    }
}
