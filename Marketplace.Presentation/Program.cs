using Marketplace.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Marketplace.Presentation.Pages;
using Marketplace.Infrastructure.Persistence;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddInfrastructure(connectionString);

        builder.Services.AddDbContext<MarketplaceDbContext>(options =>
               options.UseNpgsql(connectionString));

        builder.Services.AddAuthentication()
            .AddScheme<AuthenticationSchemeOptions, MockAuthenticationHandler>("MockAuthentication", options => { });
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
        });

        builder.Services.AddRazorPages();

        var app = builder.Build();

        app.Use(async (context, next) =>
        {
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "Admin"),
                new Claim(ClaimTypes.Role, "Admin")
            }, "MockAuthentication"));

            context.User = user;
            await next();
        });

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapRazorPages();
        app.Run();
    }
}