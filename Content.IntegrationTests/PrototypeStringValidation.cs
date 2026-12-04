using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Content.Shared.Serialization.Prototype;

namespace Content.IntegrationTests;

public static class PrototypeStringValidation
{
    public static IEnumerable<string> ValidateFields(Type type, Dictionary<Type, HashSet<string>> prototypes)
    {
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic |
                                   BindingFlags.DeclaredOnly;
        if (type.ContainsGenericParameters)
            yield break;

        foreach (var field in type.GetFields(flags))
        {
            if (!TryGetPrototypeType(field, out var prototypeType))
                continue;

            var value = field.GetValue(null);
            if (value is not (string or IEnumerable<string>))
                continue;

            IEnumerable<string> ids = value is string id ? [id] : (IEnumerable<string>) value;
            if (!prototypes.TryGetValue(prototypeType, out var knownIds))
            {
                yield return $"Unknown prototype kind {prototypeType.Name} for {type.FullName}.{field.Name}.";
                continue;
            }

            foreach (var candidate in ids)
            {
                if (!knownIds.Contains(candidate))
                    yield return $"Unknown {prototypeType.Name} ID '{candidate}' for {type.FullName}.{field.Name}.";
            }
        }
    }

    private static bool TryGetPrototypeType(FieldInfo field, [NotNullWhen(true)] out Type? prototypeType)
    {
        foreach (var attribute in field.CustomAttributes)
        {
            if (attribute.AttributeType.IsGenericType &&
                attribute.AttributeType.GetGenericTypeDefinition() == typeof(ValidatePrototypeIdAttribute<>))
            {
                prototypeType = attribute.AttributeType.GenericTypeArguments[0];
                return true;
            }
        }

        prototypeType = null;
        return false;
    }
}
