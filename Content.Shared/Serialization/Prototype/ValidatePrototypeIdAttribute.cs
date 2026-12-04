using Robust.Shared.Prototypes;

namespace Content.Shared.Serialization.Prototype;

/// <summary>
/// Marks a string constant or collection of strings for prototype ID validation by the YAML linter.
/// </summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class ValidatePrototypeIdAttribute<T> : Attribute
    where T : class, IPrototype
{
}
