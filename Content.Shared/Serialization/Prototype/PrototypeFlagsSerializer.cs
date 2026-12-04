using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using Robust.Shared.Serialization.Manager;
using Robust.Shared.Serialization.Markdown;
using Robust.Shared.Serialization.Markdown.Sequence;
using Robust.Shared.Serialization.Markdown.Validation;
using Robust.Shared.Serialization.Markdown.Value;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Generic;
using Robust.Shared.Serialization.TypeSerializers.Interfaces;
using Robust.Shared.Utility;

namespace Content.Shared.Serialization.Prototype;

/// <summary>
/// Keeps existing tool flags readable from either a single prototype ID or a list of IDs.
/// </summary>
[TypeSerializer]
public sealed class PrototypeFlagsSerializer<T> :
    ITypeSerializer<PrototypeFlags<T>, SequenceDataNode>,
    ITypeSerializer<PrototypeFlags<T>, ValueDataNode>,
    ITypeCopyCreator<PrototypeFlags<T>>
    where T : class, IPrototype
{
    public ValidationNode Validate(ISerializationManager manager, SequenceDataNode node,
        IDependencyCollection dependencies, ISerializationContext? context = null)
    {
        return new ValidatedSequenceNode(node.Select(child =>
            child is ValueDataNode value
                ? ProtoIdSerializer<T>.Validate(dependencies, value)
                : new ErrorNode(child, "Expected a prototype ID.")).ToList());
    }

    public ValidationNode Validate(ISerializationManager manager, ValueDataNode node,
        IDependencyCollection dependencies, ISerializationContext? context = null)
        => ProtoIdSerializer<T>.Validate(dependencies, node);

    public PrototypeFlags<T> Read(ISerializationManager manager, SequenceDataNode node,
        IDependencyCollection dependencies, SerializationHookContext hookContext, ISerializationContext? context = null,
        ISerializationManager.InstantiationDelegate<PrototypeFlags<T>>? instanceProvider = null)
        => new(node.OfType<ValueDataNode>().Select(value => value.Value));

    public PrototypeFlags<T> Read(ISerializationManager manager, ValueDataNode node,
        IDependencyCollection dependencies, SerializationHookContext hookContext, ISerializationContext? context = null,
        ISerializationManager.InstantiationDelegate<PrototypeFlags<T>>? instanceProvider = null)
        => new(node.Value);

    public DataNode Write(ISerializationManager manager, PrototypeFlags<T> value,
        IDependencyCollection dependencies, bool alwaysWrite = false, ISerializationContext? context = null)
        => new SequenceDataNode(value.ToArray());

    public PrototypeFlags<T> CreateCopy(ISerializationManager manager, PrototypeFlags<T> source,
        IDependencyCollection dependencies, SerializationHookContext hookContext, ISerializationContext? context = null)
        => new(source);
}
