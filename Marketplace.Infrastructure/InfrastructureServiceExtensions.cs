using Marketplace.Domain.Entities;
using Marketplace.Infrastructure.Persistence;
using Microsoft.AspNet.Identity.EntityFramework;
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
            options.UseNpgsql(connectionString, sqlOptions =>
                sqlOptions.MigrationsAssembly("Marketplace.Infrastructure")));

        //TODO: зареєструвати всі репозиторії, придумати кастомні методи для репозиторіїв (при потребі)

        // Реєстрація репозиторіїв або інших сервісів інфраструктури
        //services.AddScoped<IUserRepository, UserRepository>();
        //services.AddScoped<IOrderService, OrderService>();

        // Додавання логування (як приклад)
        services.AddLogging();

        return services;
    }
}
