using Marketplace.Infrastructure.Persistence;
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
                sqlOptions.MigrationsAssembly("MyApp.Infrastructure")));

        // Реєстрація репозиторіїв або інших сервісів інфраструктури
        //services.AddScoped<IUserRepository, UserRepository>();
        //services.AddScoped<IOrderService, OrderService>();

        // Додавання логування (як приклад)
        services.AddLogging();

        return services;
    }
}
