namespace Marketplace.Presentation.Pages
{
    using Microsoft.AspNetCore.Authentication;
    using Microsoft.Extensions.Options;
    using System.Security.Claims;
    using System.Text.Encodings.Web;
    using System.Threading.Tasks;

    // This is a mock authentication handler that is not used in the application.
    // It's kept here for reference purposes only.
    public class MockAuthenticationHandler_NotUsed : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public MockAuthenticationHandler_NotUsed(IOptionsMonitor<AuthenticationSchemeOptions> options,
                                         ILoggerFactory logger,
                                         UrlEncoder encoder,
                                         ISystemClock clock)
            : base(options, logger, encoder, clock) { }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // Створюємо фіктивного користувача
            var claims = new[] {
            new Claim(ClaimTypes.Name, "Admin"),
            new Claim(ClaimTypes.Role, "Admin")
        };

            var identity = new ClaimsIdentity(claims, "MockAuthentication");
            var principal = new ClaimsPrincipal(identity);

            var ticket = new AuthenticationTicket(principal, "MockAuthentication");

            // Повертаємо результат аутентифікації
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }

}
