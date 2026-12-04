using System.Collections.Generic;
using Content.Shared.Weapons.Ranged;
using Content.Shared.Weapons.Ranged.Components;
using Content.Shared.Weapons.Ranged.Events;
using Content.Shared.Weapons.Ranged.Systems;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests;

[TestFixture]
public sealed class PredictedChamberingTest
{
    [Test]
    public async Task PredictedShotChambersARewindableRound()
    {
        await using var pair = await PoolManager.GetServerClient(new PoolSettings { Connected = true });
        var (server, client) = pair;
        var map = await pair.CreateTestMap();
        var serverGun = EntityUid.Invalid;
        await server.WaitPost(() =>
        {
            serverGun = server.EntMan.SpawnAtPosition("WeaponPistolMk58", map.GridCoords);
            var provider = server.EntMan.GetComponent<ChamberMagazineAmmoProviderComponent>(serverGun);
            server.System<SharedGunSystem>().SetBoltClosed(serverGun, provider, true);
        });
        await pair.RunTicksSync(5);

        var gun = pair.ToClientUid(serverGun);
        await client.WaitAssertion(() =>
        {
            var entities = client.EntMan;
            var containers = client.System<SharedContainerSystem>();
            Assert.That(containers.TryGetContainer(gun, "gun_chamber", out var chamber), Is.True);
            var slot = (ContainerSlot) chamber!;
            Assert.That(slot.ContainedEntity, Is.Not.Null);

            var ammo = new List<(EntityUid? Entity, IShootable Shootable)>();
            var coords = entities.GetComponent<TransformComponent>(gun).Coordinates;
            var takeAmmo = new TakeAmmoEvent(1, ammo, coords, null, willBeFired: true);
            entities.EventBus.RaiseLocalEvent(gun, takeAmmo);

            Assert.That(ammo, Has.Count.EqualTo(1), takeAmmo.Reason);
            Assert.That(slot.ContainedEntity, Is.Not.Null);
            var nextRound = slot.ContainedEntity!.Value;
            Assert.That(nextRound, Is.Not.EqualTo(ammo[0].Entity));
            Assert.That(entities.IsClientSide(nextRound), Is.True);
            Assert.That(entities.HasComponent<PredictedSpawnComponent>(nextRound), Is.True);
        });

        await pair.CleanReturnAsync();
    }
}
