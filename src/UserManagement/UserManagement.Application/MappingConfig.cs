using System.Reflection;
using Mapster;

namespace UserManagement.Application;

public static class MappingConfig
{
    public static void RegisterMappings(TypeAdapterConfig config)
    {
        ApplyMappingsFromAssembly(config, typeof(MappingConfig).Assembly);
    }

    private static void ApplyMappingsFromAssembly(TypeAdapterConfig config, Assembly assembly)
    {
        var dtoTypes = assembly.GetTypes()
            .Where(t =>
                t.IsClass &&
                !t.IsAbstract &&
                !t.IsGenericType &&
                t.BaseType != null &&
                t.BaseType.IsGenericType &&
                t.BaseType.GetGenericTypeDefinition() == typeof(BaseDto<>));

        foreach (var dtoType in dtoTypes)
        {
            var entityType = dtoType.BaseType!.GetGenericArguments()[0];
            var mapConfig = config.NewConfig(entityType, dtoType);
            var reverseMapConfig = config.NewConfig(dtoType, entityType);

            var entityPropertyNames = entityType
                .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Select(p => p.Name)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var dtoProperty in dtoType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (!entityPropertyNames.Contains(dtoProperty.Name))
                {
                    continue;
                }

                if (dtoProperty.GetCustomAttributes(typeof(IgnoreMappingAttribute), true).Any())
                {
                    mapConfig.Ignore(dtoProperty.Name);
                    reverseMapConfig.Ignore(dtoProperty.Name);
                }
            }
        }
    }
}

