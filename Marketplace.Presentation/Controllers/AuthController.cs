using Marketplace.Application.Commands.Auth;
using Marketplace.Application.Queries.User;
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

    public AuthController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Register), user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);

        // If response is null, it means authentication failed
        if (response == null)
        {
            Console.WriteLine($"Authentication failed for user with email: {command.Email}");

            // Try to determine if the user exists but password is wrong
            var user = await _mediator.Send(new GetUserByEmailQuery(command.Email), cancellationToken);

            if (user == null)
            {
                return Unauthorized(new {
                    message = "Користувача з такою електронною поштою не знайдено.",
                    code = "user_not_found"
                });
            }
            else
            {
                return Unauthorized(new {
                    message = "Невірний пароль. Перевірте правильність введених даних.",
                    code = "invalid_password"
                });
            }
        }

        // Log the response for debugging
        Console.WriteLine($"Login successful for user with email: {command.Email}");
        Console.WriteLine($"Token generated: {response.Token != null}");
        Console.WriteLine($"User data present: {response.User != null}");

        if (response.User != null)
        {
            Console.WriteLine($"User role: {response.User.Role}");
        }

        // Return a properly structured response
        return Ok(new {
            token = response.Token,
            user = response.User
        });
    }

    [HttpGet("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromBody] ConfirmEmailCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Email confirmed successfully" });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] RequestPasswordResetCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Password reset email sent" });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Password reset successfully" });
    }

    [HttpPost("google-login")]
    public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginCommand command, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(command, cancellationToken);
        return Ok(response);
    }

    [HttpPut("password")]
    [Authorize]
    public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordCommand command, CancellationToken cancellationToken)
    {
        //var userGuid = GetCurrentUserId();
        //if (!userGuid.HasValue)
        //{
        //    return Unauthorized();
        //}
        await _mediator.Send(command, cancellationToken);
        return Ok(new { message = "Password updated successfully" });
    }

    [HttpPut("profile")]
    [Authorize]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileCommand command, CancellationToken cancellationToken)
    {
        //var userGuid = GetCurrentUserId();
        //if (!userGuid.HasValue)
        //{
        //    return Unauthorized();
        //}

        var user = await _mediator.Send(command, cancellationToken);
        return Ok(user);
    }


}
