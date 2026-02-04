using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Common.Behaviors;

namespace Auth.Application;

/// <summary>
/// Dependency Injection configuration for Auth.Application layer.
/// Follows Dependency Inversion Principle (DIP).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddAuthApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
