using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared.Appearance;

[RegisterComponent, NetworkedComponent]
public sealed partial class ScaleVisualsComponent : Component;

[Serializable, NetSerializable]
public enum ScaleVisuals : byte
{
    Scale,
}
