using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace Marketplace.Application.Services.Auth;

public interface ITokenService
{
    string GenerateToken();
}

public class TokenService : ITokenService
{
    public string GenerateToken()
    {
        var tokenBytes = Encoding.UTF8.GetBytes(Guid.NewGuid().ToString());
        return WebEncoders.Base64UrlEncode(tokenBytes);
    }
}