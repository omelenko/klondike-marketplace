using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Persistence;
using Marketplace.Infrastructure.Persistence.Implementation;
using Marketplace.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Marketplace.Infrastructure;

public static class InfrastructureServiceExtensions
{
    // Extension-метод для IServiceCollection
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Додавання DbContext
        services.AddDbContext<MarketplaceDbContext>(options =>
        {
            // Only enable sensitive data logging in development
            if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
            {
                options.EnableSensitiveDataLogging();
            }

            options.UseNpgsql(connectionString, sqlOptions =>
                sqlOptions.MigrationsAssembly("Marketplace.Infrastructure"));
        });

        //TODO: зареєструвати всі репозиторії, придумати кастомні методи для репозиторіїв (при потребі)

        // Реєстрація репозиторіїв або інших сервісів інфраструктури
        //services.AddScoped<IUserRepository, UserRepository>();
        //services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAddressRepository, AddressRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IChatRepository, ChatRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<ICompanyScheduleRepository, CompanyScheduleRepository>();
        services.AddScoped<ICompanyUserRepository, CompanyUserRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IOrderCouponRepository, OrderCouponRepository>();
        services.AddScoped<IOrderItemRepository, OrderItemRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IProductImageRepository, ProductImageRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRatingRepository, RatingRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<ISellerRequestRepository, SellerRequestRepository>();
        services.AddScoped<IShippingMethodRepository, ShippingMethodRepository>();
        services.AddScoped<IWishlistItemRepository, WishlistItemRepository>();
        services.AddScoped<IWishlistRepository, WishlistRepository>();
        services.AddScoped<ISellerRequestRepository, SellerRequestRepository>();

        // Register seeders
        services.AddScoped<Persistence.Seeders.UserSeeder>();
        services.AddScoped<Persistence.Seeders.CompanySeeder>();
        services.AddScoped<Persistence.Seeders.SellerRequestSeeder>();


        // Додавання логування (як приклад)
        services.AddLogging();

        return services;
    }
}
