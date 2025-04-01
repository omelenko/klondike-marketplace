using Marketplace.Infrastructure;
using Marketplace.Infrastructure.Persistence;
using Marketplace.Presentation.Configs;
using Marketplace.Presentation.Pages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.Configure<RouteOptions>(options =>
        {
            options.LowercaseUrls = true; // робить усі URL в нижньому регістрі
        });

        builder.Services.Configure<FrontendConfig>(
            builder.Configuration.GetSection("Frontend"));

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