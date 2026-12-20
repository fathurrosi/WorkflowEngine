using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Workflow.Application;
using Workflow.Application.Abstractions;
using Workflow.Application.Abstractions.Repositories;
using Workflow.Infrastructure.Persistence.Repositories;
using WorkflowDbContext = Workflow.Infrastructure.Persistence.DbContext;

namespace Workflow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found in configuration.");

        services.AddDbContext<WorkflowDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions =>
                sqlOptions.EnableRetryOnFailure())); 

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>(); 

        services.Scan(scan => scan
            .FromAssemblies(typeof(MappingConfig).Assembly)
            .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Handler")))
            .AsSelf()
            .WithScopedLifetime()
            .AddClasses(classes => classes.Where(type => type.Name.EndsWith("Service")))
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.Scan(scan => scan
            .FromAssemblies(typeof(DependencyInjection).Assembly)
            .AddClasses(classes => classes.InNamespaces(
                    "Workflow.Infrastructure.Persistence.Repositories",
                    "Workflow.Infrastructure.Persistence.Procedures",
                    "Workflow.Infrastructure.Services")
                .Where(type =>
                    type.Name.EndsWith("Repository") ||
                    type.Name.EndsWith("Executor") ||
                    type.Name.EndsWith("Service") ||
                    type.Name.EndsWith("Provider") ||
                    type.Name.EndsWith("Publisher") ||
                    type.Name == "UnitOfWork"))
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
