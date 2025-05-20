using AutoMapper;
using Marketplace.Application.Commands.User;
using Marketplace.Application.Queries.User;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers.Users;

[ApiController]
[Route("api/users/me")]
[Authorize(Roles = "Buyer,Seller,SellerOwner,Moderator,Admin")]
public class UserProfileController : BasicApiController
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public UserProfileController(IMediator mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var query = new GetCurrentUserQuery(userId.Value);
        var response = await _mediator.Send(query, cancellationToken);

        return response != null ? Ok(ApiResponse<UserDto>.SuccessWithData(response)) : NotFound(ApiResponse.Failure("Профіль користувача не знайдено."));
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfileCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Встановлюємо ID користувача з токена
        var commandWithUserId = command with { Id = userId.Value };
        var result = await _mediator.Send(commandWithUserId, cancellationToken);

        if (result)
        {
            // Отримуємо оновлений профіль
            var query = new GetCurrentUserQuery(userId.Value);
            var updatedProfile = await _mediator.Send(query, cancellationToken);

            return Ok(ApiResponse<UserDto>.SuccessWithData(updatedProfile, "Профіль користувача успішно оновлено."));
        }

        return BadRequest(ApiResponse.Failure("Не вдалося оновити профіль користувача."));
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        // Встановлюємо ID користувача з токена
        var commandWithUserId = command with { UserId = userId.Value };
        var result = await _mediator.Send(commandWithUserId, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Пароль успішно змінено."))
            : BadRequest(ApiResponse.Failure("Не вдалося змінити пароль."));
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteAccount(CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var command = new DeleteUserCommand(userId.Value);
        var result = await _mediator.Send(command, cancellationToken);

        return result
            ? Ok(ApiResponse.SuccessResponse("Обліковий запис успішно видалено."))
            : BadRequest(ApiResponse.Failure("Не вдалося видалити обліковий запис."));
    }
}
