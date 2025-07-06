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

    [HttpPost("avatar")]
    public async Task<IActionResult> UploadAvatar(IFormFile file, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (file == null || file.Length == 0)
        {
            return BadRequest(ApiResponse.Failure("Файл не вибрано."));
        }

        // Перевірка типу файлу
        if (!file.ContentType.StartsWith("image/"))
        {
            return BadRequest(ApiResponse.Failure("Дозволені тільки файли зображень."));
        }

        // Перевірка розміру файлу (максимум 5MB)
        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest(ApiResponse.Failure("Розмір файлу не повинен перевищувати 5MB."));
        }

        try
        {
            // Створюємо унікальне ім'я файлу
            var fileName = $"{userId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "avatars");

            // Створюємо директорію якщо не існує
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            var filePath = Path.Combine(uploadsPath, fileName);

            // Зберігаємо файл
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            // Створюємо URL для аватарки
            var avatarUrl = $"/uploads/avatars/{fileName}";

            // Оновлюємо профіль користувача з новою аватаркою
            var updateCommand = new UpdateUserProfileCommand(
                Id: userId.Value,
                Username: null,
                Email: null,
                Birthday: null,
                Phone: null,
                Gender: null,
                Language: null,
                FirstName: null,
                LastName: null,
                AvatarUrl: avatarUrl
            );

            var result = await _mediator.Send(updateCommand, cancellationToken);

            if (result)
            {
                return Ok(ApiResponse<object>.SuccessWithData(new { url = avatarUrl }, "Аватарку успішно завантажено."));
            }

            return BadRequest(ApiResponse.Failure("Не вдалося оновити аватарку в профілі."));
        }
        catch (Exception ex)
        {
            return StatusCode(500, ApiResponse.Failure($"Помилка завантаження файлу: {ex.Message}"));
        }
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
