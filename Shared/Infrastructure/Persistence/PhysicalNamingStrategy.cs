using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AmericanAirlines.FleetManagement.u20221b756.Shared.Infrastructure.Persistence;

/// <summary>Applies plural table names and snake_case table and column names to the EF Core model.</summary>
/// <remarks>Author: Sebastian Becerra.</remarks>
public static class PhysicalNamingStrategy
{
    /// <summary>Converts every entity table and mapped column to the relational naming convention.</summary>
    /// <param name="modelBuilder">The model currently being configured.</param>
    public static void Apply(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!entityType.IsOwned())
            {
                entityType.SetTableName(ToPluralSnakeCase(entityType.ClrType.Name));
            }
        }

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var tableName = entityType.GetTableName();
            if (tableName is null)
            {
                continue;
            }

            var storeObject = StoreObjectIdentifier.Table(tableName, entityType.GetSchema());
            foreach (var property in entityType.GetProperties())
            {
                if (property.IsShadowProperty())
                {
                    continue;
                }

                var name = entityType.IsOwned()
                    ? $"{entityType.ShortName()}_{property.Name}"
                    : property.Name;
                property.SetColumnName(ToSnakeCase(name), storeObject);
            }
        }
    }

    private static string ToPluralSnakeCase(string name)
    {
        var plural = name.EndsWith('s') ? name : $"{name}s";
        return ToSnakeCase(plural);
    }

    private static string ToSnakeCase(string value)
    {
        var result = new StringBuilder(value.Length + 8);
        for (var index = 0; index < value.Length; index++)
        {
            var character = value[index];
            if (char.IsUpper(character) && index > 0
                && (char.IsLower(value[index - 1])
                    || (index + 1 < value.Length && char.IsLower(value[index + 1]))))
            {
                result.Append('_');
            }

            result.Append(char.ToLowerInvariant(character));
        }

        return result.ToString();
    }
}
