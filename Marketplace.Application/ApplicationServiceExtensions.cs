using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Marketplace.Application;
/*
    TODO:
    додати id в update реквести
    додати : IRequest<Guid> до store реквестів
    додати : IRequest<Unit> до update реквестів
    розбіратись з address
    зарефакторити всі ентіті (як Category)
    перенести всі реквести в папку Commands.НазваКласу та розбити їх на окремі файли
    зробити маппінги для всіх класів,
    класи command для store/update,
    класи query
 */
public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services, string connectionString)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // Реєстрація AutoMapper
        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        // Реєстрація валідації (FluentValidation)
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Реєстрація поведінки валідації для MediatR (опціонально)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}

