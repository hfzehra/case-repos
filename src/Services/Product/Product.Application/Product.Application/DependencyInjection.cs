using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Common.Behaviors;
using Product.Application.Mappings;

namespace Product.Application;

/// <summary>
/// Dependency Injection configuration for Product.Application layer.
/// Follows Dependency Inversion Principle (DIP).
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddProductApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // Register MediatR for CQRS
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        
        // Register FluentValidation validators
        services.AddValidatorsFromAssembly(assembly);
        
        // Register validation pipeline behavior
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        // Register AutoMapper
        services.AddAutoMapper(typeof(ProductMappingProfile).Assembly);

        return services;
    }
}
