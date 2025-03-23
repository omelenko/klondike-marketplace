using FluentValidation;
using Marketplace.Application.Behaviors;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Marketplace.Application;
/*
    TODO:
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

