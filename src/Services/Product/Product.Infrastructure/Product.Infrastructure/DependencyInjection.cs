﻿using Common.Interfaces;
using EventBus.Abstractions;
using EventBus.RabbitMQ;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Product.Application.Interfaces;
using Product.Domain.Interfaces;
using Product.Infrastructure.Persistence;
using Product.Infrastructure.Repositories;
using Product.Infrastructure.Services;
using StackExchange.Redis;

namespace Product.Infrastructure;

/// <summary>
/// Dependency Injection configuration for Product.Infrastructure layer.
/// Configures database, caching, and messaging services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddProductInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure DbContext
        var connectionString = configuration.GetConnectionString("ProductDb");
        
        if (connectionString?.Contains("Data Source=") == true)
        {
            // SQLite for development
            services.AddDbContext<ProductDbContext>(options =>
                options.UseSqlite(connectionString));
        }
        else
        {
            // SQL Server for production
            services.AddDbContext<ProductDbContext>(options =>
                options.UseSqlServer(
                    connectionString,
                    b => b.MigrationsAssembly(typeof(ProductDbContext).Assembly.FullName)));
        }

        // Configure Redis Cache (optional for development)
        var redisConnection = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        
        try
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnection;
                options.InstanceName = "ProductService:";
            });

            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var configOptions = ConfigurationOptions.Parse(redisConnection);
                configOptions.AbortOnConnectFail = false;
                return ConnectionMultiplexer.Connect(configOptions);
            });
        }
        catch (Exception)
        {
            // Redis not available - use in-memory cache
            services.AddMemoryCache();
        }

        // Configure RabbitMQ Event Bus (optional for development)
        try
        {
            services.AddSingleton<IEventBus>(sp =>
            {
                var logger = sp.GetRequiredService<ILogger<RabbitMQEventBus>>();
                var rabbitMQHost = configuration["RabbitMQ:Host"] ?? "localhost";
                var rabbitMQUser = configuration["RabbitMQ:Username"] ?? "guest";
                var rabbitMQPassword = configuration["RabbitMQ:Password"] ?? "guest";
                var exchangeName = configuration["RabbitMQ:ExchangeName"] ?? "microservices_exchange";

                return new RabbitMQEventBus(
                    rabbitMQHost,
                    rabbitMQUser,
                    rabbitMQPassword,
                    exchangeName,
                    sp,
                    logger);
            });
        }
        catch (Exception)
        {
            // RabbitMQ not available - use no-op implementation
            services.AddSingleton<IEventBus, NoOpEventBus>();
        }

        // Register repositories
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register cache service
        services.AddScoped<ICacheService>(sp =>
        {
            try
            {
                var connectionMultiplexer = sp.GetService<IConnectionMultiplexer>();
                if (connectionMultiplexer != null)
                {
                    var distributedCache = sp.GetRequiredService<Microsoft.Extensions.Caching.Distributed.IDistributedCache>();
                    var logger = sp.GetRequiredService<ILogger<RedisCacheService>>();
                    return new RedisCacheService(distributedCache, connectionMultiplexer, logger);
                }
                else
                {
                    return new InMemoryCacheService(sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>());
                }
            }
            catch
            {
                return new InMemoryCacheService(sp.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>());
            }
        });

        return services;
    }
}
