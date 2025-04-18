using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public AuthController(IMediator mediator, IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    //[HttpPost("login")]
    //public async Task<IActionResult> Login([FromBody] LoginCommand command)
    //{
    //    // Перевірка логіну (наприклад, через MediatR)
    //    var user = await _mediator.Send(command); // Припускаємо, що повертає User або null
    //    if (user == null)
    //        return Unauthorized("Invalid credentials");

    //    // Генерація JWT-токена
    //    var tokenHandler = new JwtSecurityTokenHandler();
    //    var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);
    //    var tokenDescriptor = new SecurityTokenDescriptor
    //    {
    //        Subject = new ClaimsIdentity(new[]
    //        {
    //            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    //            new Claim(ClaimTypes.Name, user.Username),
    //            new Claim(ClaimTypes.Role, user.Role.ToString() ?? "User")
    //        }),
    //        Expires = DateTime.UtcNow.AddHours(1),
    //        Issuer = _configuration["Jwt:Issuer"],
    //        Audience = _configuration["Jwt:Audience"],
    //        SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
    //    };
    //    var token = tokenHandler.CreateToken(tokenDescriptor);
    //    var tokenString = tokenHandler.WriteToken(token);

    //    return Ok(new { Token = tokenString });
    //}

    //[HttpPost("register")]
    //public async Task<IActionResult> Register([FromBody] RegisterCommand command)
    //{

    //}
}
