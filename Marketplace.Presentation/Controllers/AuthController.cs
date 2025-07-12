using AutoMapper;
using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Queries.User;
using Marketplace.Application.Responses;
using Marketplace.Presentation.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : BasicApiController
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;
    private readonly IMapper _mapper;

    public AuthController(IMediator mediator, IConfiguration configuration, IMapper mapper)
    {
        _mediator = mediator;
        _configuration = configuration;
        _mapper = mapper;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
    {
        var userResponse = await _mediator.Send(command, cancellationToken);

        // Map to RegisterUserDto with minimal fields for registration response
        var registerUserDto = _mapper.Map<RegisterUserDto>(userResponse);

        // Return success response with user data and message
        return CreatedAtAction(
            nameof(Register),
            new { id = registerUserDto.Id },
            ApiResponse<RegisterUserDto>.SuccessWithData(
                registerUserDto,
                "Реєстрація успішна! Перевірте вашу електронну пошту для підтвердження облікового запису."
            )
        );
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);

        // If response is null, it means authentication failed
        if (response == null)
        {
            // Try to determine if the user exists but password is wrong
            var user = await _mediator.Send(new GetUserByEmailQuery(command.Email), cancellationToken);

            if (user == null)
            {
                return Unauthorized(ApiResponse.Failure("Користувача з такою електронною поштою не знайдено."));
            }
            else
            {
                return Unauthorized(ApiResponse.Failure("Невірний пароль. Перевірте правильність введених даних."));
            }
        }

        // Map user to UserDto for consistency with other responses
        var userDto = _mapper.Map<UserDto>(response.User);

        // Create a custom response object with token and user data
        var loginResponse = new
        {
            token = response.Token,
            user = userDto
        };

        return Ok(ApiResponse<object>.SuccessWithData(loginResponse));
    }

    // Метод для підтвердження email для неавторизованих користувачів (після реєстрації)
    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);

        return Ok(ApiResponse.SuccessResponse("Електронну пошту успішно підтверджено. Тепер ви можете увійти в систему."));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] RequestPasswordResetCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Ok(ApiResponse.SuccessResponse("Інструкції щодо скидання пароля надіслано на вашу електронну пошту."));
    }

    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; }
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromQuery] ResetPasswordCommand command, [FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        // Оновлюємо пароль з тіла запиту
        var resetCommand = command with { NewPassword = request.NewPassword };
        await _mediator.Send(resetCommand, cancellationToken);

        return Ok(ApiResponse.SuccessResponse("Пароль успішно змінено. Тепер ви можете увійти з новим паролем."));
    }

    [HttpPost("google-login")]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginCommand command, CancellationToken cancellationToken)
    {
        Console.WriteLine($"AuthController: Received Google login request");
        Console.WriteLine($"AuthController: Token received: {!string.IsNullOrEmpty(command.idToken)}");

        var response = await _mediator.Send(command, cancellationToken);

        Console.WriteLine($"AuthController: Google login successful for user: {response.User.Email}");

        // Map user to UserDto for consistency with other responses
        var userDto = _mapper.Map<UserDto>(response.User);

        // Create a custom response object with token and user data
        var loginResponse = new
        {
            token = response.Token,
            user = userDto
        };

        return Ok(ApiResponse<object>.SuccessWithData(loginResponse));
    }

    // Методи для роботи з профілем користувача перенесені в UserProfileController

}
