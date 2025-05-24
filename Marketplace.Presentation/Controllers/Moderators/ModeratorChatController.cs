using Marketplace.Application.Commands.Message;
using Marketplace.Application.Queries.Chat;
using Marketplace.Application.Queries.Message;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Moderators;

[ApiController]
[Route("api/moderators/chats")]
[Authorize(Roles = "Admin, Moderator")]
public class ModeratorChatController : BasicApiController
{
    private readonly IMediator _mediator;

    public ModeratorChatController(IMediator mediator)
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
        var query = new GetAllChatQuery(
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<ChatResponse>>.SuccessWithData(response));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var query = new GetChatQuery(id);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null
            ? Ok(ApiResponse<ChatResponse>.SuccessWithData(response))
            : NotFound(ApiResponse.Failure("Чат не знайдено."));
    }

    [HttpGet("{id}/messages")]
    public async Task<IActionResult> GetChatMessages(
        [FromRoute] Guid id,
        [FromQuery] string? filter = null,
        [FromQuery] string? orderBy = null,
        [FromQuery] bool descending = false,
        [FromQuery] int? page = null,
        [FromQuery] int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetMessagesByChatQuery(
            id,
            filter,
            orderBy,
            descending,
            page,
            pageSize);
        var response = await _mediator.Send(query, cancellationToken);

        return Ok(ApiResponse<PaginatedResponse<MessageResponse>>.SuccessWithData(response));
    }

    [HttpPut("{id}/messages/{messageId}")]
    public async Task<IActionResult> UpdateMessage(
        [FromRoute] Guid id,
        [FromRoute] Guid messageId,
        [FromBody] ModeratorUpdateMessageCommand command,
        CancellationToken cancellationToken)
    {
        var commandWithId = command with { Id = messageId };
        var result = await _mediator.Send(commandWithId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Повідомлення успішно оновлено."))
            : NotFound(ApiResponse.Failure("Повідомлення не знайдено або не може бути оновлене."));
    }

    [HttpDelete("{id}/messages/{messageId}")]
    public async Task<IActionResult> DeleteMessage(
        [FromRoute] Guid id,
        [FromRoute] Guid messageId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteMessageCommand(messageId);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? NoContent()
            : NotFound(ApiResponse.Failure("Повідомлення не знайдено або не може бути видалене."));
    }
}
