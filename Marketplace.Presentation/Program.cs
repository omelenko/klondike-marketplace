using Marketplace.Application;
using Marketplace.Application.Configs;
using Marketplace.Infrastructure;
using Marketplace.Infrastructure.DatabaseSeeder;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Конфігурація сервісів
        ConfigureServices(builder);

        var app = builder.Build();

        // Конфігурація middleware
        ConfigureMiddleware(app);

        // Ініціалізація даних
        SeedDatabase(app);

        app.Run();
    }

    private static void ConfigureServices(WebApplicationBuilder builder)
    {
        // Налаштування маршрутів
        builder.Services.Configure<RouteOptions>(options => options.LowercaseUrls = true);

        // Конфігурація з appsettings.json
        builder.Services.Configure<FrontendConfig>(builder.Configuration.GetSection("Frontend"));

        // Додавання контролерів
        builder.Services.AddControllers();

        // Swagger
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Marketplace API",
                Version = "v1",
                Description = "API для Marketplace"
            });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                In = ParameterLocation.Header,
                Description = "Please enter JWT with Bearer into field",
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                    },
                    Array.Empty<string>()
                }
            });
        });

        // Підключення до бази даних та інфраструктури
        string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddInfrastructure(connectionString);

        // Реєстрація прикладного шару
        builder.Services.AddApplication();

        // Аутентифікація JWT
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "default-secret-key"))
                };
            });

        //builder.Services.AddAuthentication()
        //            .AddScheme<AuthenticationSchemeOptions, MockAuthenticationHandler>("MockAuthentication", options => { });
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
        });

        // Авторизація
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
        });

        // Razor Pages
        builder.Services.AddRazorPages();
    }

    private static void ConfigureMiddleware(WebApplication app)
    {
        // Увімкнення Swagger лише в режимі розробки
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Marketplace API v1");
                c.RoutePrefix = string.Empty;
            });
        }

        // Основний порядок middleware
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        // Налаштування ендпоінтів
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapRazorPages();
        });
    }

    private static void SeedDatabase(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
        seeder.Seed(15);
    }
}