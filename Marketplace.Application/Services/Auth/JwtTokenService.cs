using Marketplace.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Marketplace.Application.Services.Auth;

public interface IJwtTokenService
{
    Task<string> GenerateTokenAsync(User user, CancellationToken cancellationToken);
}
public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task<string> GenerateTokenAsync(User user, CancellationToken cancellationToken)
    {
        try
        {
            Console.WriteLine($"Generating token for user: {user.Username}, Role: {user.Role}");

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(ClaimTypes.Role, user.Role.ToString())
            };

            // Log JWT configuration
            Console.WriteLine($"JWT Key configured: {!string.IsNullOrEmpty(_configuration["Jwt:Key"])}");
            Console.WriteLine($"JWT Issuer: {_configuration["Jwt:Issuer"]}");
            Console.WriteLine($"JWT Audience: {_configuration["Jwt:Audience"]}");
            Console.WriteLine($"JWT Expiry Days: {_configuration["Jwt:ExpiryInDays"]}");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key is not configured.")));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddDays(Convert.ToDouble(_configuration["Jwt:ExpiryInDays"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            // Log token generation success
            Console.WriteLine($"Token generated successfully. Length: {tokenString.Length}");

            return Task.FromResult(tokenString);
        }
        catch (Exception ex)
        {
            // Log any errors during token generation
            Console.WriteLine($"Error generating token: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }
}
