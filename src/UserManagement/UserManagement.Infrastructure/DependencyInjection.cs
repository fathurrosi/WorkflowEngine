using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Application;
using UserManagement.Application.Abstractions;
using UserManagement.Application.Abstractions.Repositories;
using UserManagement.Application.Abstractions.Services;
using UserManagement.Application.Services;
using UserManagement.Infrastructure.Persistence;
using UserManagement.Infrastructure.Persistence.Repositories;

namespace UserManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUserManagementServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found in configuration.");

        services.AddDbContext<UserManagementDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
                sqlOptions.EnableRetryOnFailure()));

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped(typeof(ICrudService<,>), typeof(CrudService<,>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.Scan(scan => scan
            .FromAssemblies(typeof(MappingConfig).Assembly)
            .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Service") && !type.IsGenericTypeDefinition))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.Scan(scan => scan
            .FromAssemblies(typeof(DependencyInjection).Assembly)
            .AddClasses(classes => classes.InNamespaces(
                    "UserManagement.Infrastructure.Persistence.Repositories",
                    "UserManagement.Infrastructure.Services")
                .Where(type =>
                    (type.Name.EndsWith("Repository") && !type.IsGenericTypeDefinition) ||
                    type.Name.EndsWith("Provider") ||
                    type.Name.EndsWith("Service")))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        var mapsterConfig = TypeAdapterConfig.GlobalSettings;
        mapsterConfig.Default.IgnoreAttribute(typeof(IgnoreMappingAttribute));
        MappingConfig.RegisterMappings(mapsterConfig);
        services.AddSingleton(mapsterConfig);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}

