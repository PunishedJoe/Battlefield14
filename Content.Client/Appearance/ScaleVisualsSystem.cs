using System.Numerics;
using Content.Shared.Appearance;
using Robust.Client.GameObjects;

namespace Content.Client.Appearance;

public sealed class ScaleVisualsSystem : EntitySystem
{
    [Dependency] private readonly SpriteSystem _sprites = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<ScaleVisualsComponent, AppearanceChangeEvent>(OnAppearanceChanged);
    }

    private void OnAppearanceChanged(Entity<ScaleVisualsComponent> entity, ref AppearanceChangeEvent args)
    {
        if (args.Sprite is { } sprite &&
            args.AppearanceData.TryGetValue(ScaleVisuals.Scale, out var value) &&
            value is Vector2 scale)
        {
            _sprites.SetScale((entity.Owner, sprite), scale);
        }
    }
}
