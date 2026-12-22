using System.Reflection;
using NEXORA.Domain.Entities;

namespace NEXORA.Domain.Constants.Permissions;

public static class PermissionRegistry
{
    public static IReadOnlyList<PermissionInfo> GetAll()
    {
        var assembly = typeof(PermissionRegistry).Assembly;
        var namespaceName = typeof(PermissionRegistry).Namespace;

        return assembly.GetTypes()
            .Where(type => type.Namespace == namespaceName && type.IsClass && type.IsAbstract && type.IsSealed)
            .SelectMany(type => type.GetFields(
                BindingFlags.Public | BindingFlags.Static))
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => new PermissionInfo
            {
                Name = field.GetRawConstantValue()?.ToString() ?? string.Empty,
                Module = field.GetRawConstantValue()?.ToString()?.Split('.')[0] ?? string.Empty
            })
            .Where(permission => !string.IsNullOrWhiteSpace(permission.Name))
            .OrderBy(permission => permission.Module)
            .ThenBy(permission => permission.Name)
            .ToList();
    }
}