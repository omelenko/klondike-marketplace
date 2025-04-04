using Marketplace.Infrastructure;
using Marketplace.Infrastructure.DatabaseSeeder;
using Marketplace.Infrastructure.Persistence;
using Marketplace.Presentation.Configs;
using Marketplace.Presentation.Pages;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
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

        builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

        builder.Services.AddControllers();
        //builder.Services.AddScoped<AddressController>();
        //builder.Services.AddScoped<CategoryController>();
        //builder.Services.AddScoped<UserController>();
        //builder.Services.AddScoped<ChatController>();
        //builder.Services.AddScoped<CompanyController>();
        //builder.Services.AddScoped<CompanyScheduleController>();
        //builder.Services.AddScoped<CompanyUserController>();
        //builder.Services.AddScoped<CouponController>();
        //builder.Services.AddScoped<FavoriteController>();
        //builder.Services.AddScoped<MessageController>();
        //builder.Services.AddScoped<NotificationController>();
        //builder.Services.AddScoped<OrderCouponController>();
        //builder.Services.AddScoped<OrderItemController>();
        //builder.Services.AddScoped<OrderController>();
        //builder.Services.AddScoped<PaymentController>();
        //builder.Services.AddScoped<ProductImageController>();
        //builder.Services.AddScoped<ProductController>();
        //builder.Services.AddScoped<RatingController>();
        //builder.Services.AddScoped<ReviewController>();
        //builder.Services.AddScoped<ShippingMethodController>();
        //builder.Services.AddScoped<WishlistItemController>();
        //builder.Services.AddScoped<WishlistController>();

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Marketplace API",
                Version = "v1",
                Description = "API для Marketplace"
            });
        });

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

        builder.Services.AddScoped<DatabaseSeeder>();
        builder.Services.AddRazorPages();

        var app = builder.Build();

        app.UseRouting();


        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Marketplace API v1");
            c.RoutePrefix = string.Empty; // Swagger доступний за /swagger
        });

        using (var scope = app.Services.CreateScope())
        {
            var seeder = scope.ServiceProvider.GetRequiredService<DatabaseSeeder>();
            seeder.Seed(15);
        }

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