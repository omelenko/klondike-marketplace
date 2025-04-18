namespace Marketplace.Application.Responses;

public class AuthResponse
{
    public string Token;
    public UserResponse User;
    public AuthResponse() { }
    public AuthResponse(string token, UserResponse user)
    {
        Token = token;
        User = user;
    }
}
