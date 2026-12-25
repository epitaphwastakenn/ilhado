using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot74PAREDE
    {
        static IEnumerator Storeys()
        {
            player.vitals.godMode = true;
            AutoPilot5ST.FreezeEnemies();
            LootFloors();
            House("metal", player.displayName);
            float storey = BuildingSystem.storeyHeight;
            yield return Stand(At(1.5f, 0f, 0f), At(1.5f, storey, 1.5f), 0.5f);
            int tried = 0;
            int below = 0;
            int above = 0;
            int aimed = 0;
            int kept = 0;
            int calls = 0;
            var trouble = new List<string>();
            var clock = new System.Diagnostics.Stopwatch();
            foreach (BuildPiece piece in Game.data.buildCatalog.pieces)
            {
                if (piece.prefab == null || piece.kind != PieceKind.Placeable || piece.mount == MountKind.Wall || piece.prefab.GetComponent<IInteractable>() == null || piece.prefab.GetComponent<StructurePiece>().boundsSize.x > 3f) continue;
                bool hung = piece.mount == MountKind.Ceiling;
                var shape = piece.prefab.GetComponent<StructurePiece>();
                StructurePiece made = hung ? Spawn(piece.id, At(1.5f, BuildingSystem.wallHeight - 0.01f - shape.boundsSize.y * 0.5f - shape.boundsCenter.y, 1.5f), 0f, player.displayName) : Spawn(piece.id, At(1.5f, storey, 1.5f), 0f, player.displayName);
                if (made == null) continue;
                Physics.SyncTransforms();
                var use = made.GetComponent<IInteractable>();
                tried++;
                int leaks = 0;
                clock.Start();
                for (int i = 0; i < 245; i++)
                {
                    float y = hung ? storey + 0.4f + i / 49 * 0.35f : 0.8f + i / 49 * 0.45f;
                    calls++;
                    if (InteractSight.Reaches(At(0.3f + i % 7 * 0.4f, y, 0.3f + i / 7 % 7 * 0.4f), use)) leaks++;
                }
                clock.Stop();
                if (hung) above += leaks;
                else below += leaks;
                yield return Stand(At(1.1f, hung ? storey : 0f, 1f), made.center, 0.15f);
                if (Current(made.gameObject))
                {
                    aimed++;
                    leaks++;
                }
                if (leaks > 0) trouble.Add(piece.id + " vazou " + leaks);
                if (InteractSight.Reaches(At(1.5f, hung ? 1.6f : storey + 1.6f, 0.2f), use)) kept++;
                else trouble.Add(piece.id + " não alcança no mesmo andar");
                made.NetworkObject.Despawn(true);
                yield return null;
            }
            foreach (string line in trouble) pilot.Note("   " + line);
            Check(below == 0 && above == 0 && aimed == 0, $"outro andar: {below} por baixo do piso, {above} por cima do teto, {aimed} miras, em {tried} objetos");
            Check(kept == tried, $"mesmo andar: {kept} de {tried}");
            pilot.Note($"custo de um alvo escondido: {clock.Elapsed.TotalMilliseconds * 1000d / Mathf.Max(1, calls):0.0} us");
            WorldItem item = WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf("madeira"), 5), At(1.5f, storey + 0.3f, 1.5f));
            yield return Wait(1f);
            Vector3 rest = item.transform.position;
            int raw = 0;
            int fixedLeaks = 0;
            for (int i = 0; i < 245; i++)
            {
                Vector3 eye = At(0.3f + i % 7 * 0.4f, 0.8f + i / 49 * 0.45f, 0.3f + i / 7 % 7 * 0.4f);
                if (!GroundLoot.Blocked(eye, rest)) raw++;
                if (InteractSight.Reaches(eye, item)) fixedLeaks++;
            }
            yield return Stand(At(1.2f, 0f, 1.2f), rest, 0.4f);
            bool seen = Current(item.gameObject);
            item.RequestPickupRpc();
            yield return Wait(0.2f);
            bool stayed = item != null && item.IsSpawned;
            Check(fixedLeaks == 0 && !seen && stayed, $"item no piso de cima, visto de baixo: conta antiga {raw} de 245, agora {fixedLeaks}, mira={seen}, ficou={stayed}");
            yield return Stand(At(1.5f, storey, 0.4f), rest, 0.4f);
            seen = item != null && Current(item.gameObject);
            if (item != null) item.RequestPickupRpc();
            yield return Wait(0.2f);
            Check(seen && (item == null || !item.IsSpawned), "item no piso de cima é pego de cima");
            yield return Crowd();
            pilot.Leave();
        }

        static IEnumerator Crowd()
        {
            var boxes = new List<StructurePiece>();
            for (int i = 0; i < 6; i++) boxes.Add(Spawn("caixa_madeira", At(0.5f + i % 3 * 0.9f, i / 3 * 0.8f, 2.4f), 180f, player.displayName));
            for (int i = 0; i < 4; i++) boxes.Add(Spawn("bancada", At(1.5f, 1.6f + i * 0.02f, 2.35f), 180f, player.displayName));
            Physics.SyncTransforms();
            yield return Stand(At(1.5f, 0f, 3.5f), At(1.5f, 1.3f, 2.4f), 0.5f);
            System.Reflection.MethodInfo find = typeof(PlayerInteractor).GetMethod("FindTarget", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            var clock = System.Diagnostics.Stopwatch.StartNew();
            object found = null;
            for (int i = 0; i < 200; i++) found = find.Invoke(player.interactor, null);
            clock.Stop();
            pilot.Note($"depósito cheio atrás da parede: {clock.Elapsed.TotalMilliseconds / 200d:0.000} ms por quadro, alvo={found}");
            foreach (StructurePiece box in boxes) if (box != null) box.NetworkObject.Despawn(true);
        }

        static IEnumerator GuestExtras(PlayerAgent guest)
        {
            WorldItem item = WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf("madeira"), 5), At(1.5f, 0.3f, 2.72f));
            guest.ServerTeleport(At(1.5f, 0.05f, 3.6f), 180f);
            yield return Wait(3f);
            bool stayed = item != null && item.IsSpawned;
            guest.ServerTeleport(At(1.5f, 0.05f, 1.6f), 0f);
            yield return Wait(3f);
            Check(stayed && (item == null || !item.IsSpawned), $"item no chão: convidado por fora deixou={stayed}, por dentro pegou={(item == null || !item.IsSpawned)}");
            StructurePiece wall = shell.First(piece => Vector3.Distance(piece.transform.position, At(1.5f, 0f, 3f)) < 0.2f);
            wall.NetworkObject.Despawn(true);
            shell.Remove(wall);
            Spawn("batente_metal", At(1.5f, 0f, 3f), 0f, string.Empty);
            StructurePiece leaf = Spawn("porta_metal", At(1.5f, 0f, 3f), 0f, string.Empty);
            for (int side = 0; side < 2; side++)
            {
                guest.ServerTeleport(At(1.5f, 0.05f, side == 0 ? 4.5f : 1.6f), side == 0 ? 180f : 0f);
                int turns = 0;
                bool was = leaf.door.isOpen;
                for (float t = 0f; t < 4f; t += Time.unscaledDeltaTime)
                {
                    if (leaf.door.isOpen != was) turns++;
                    was = leaf.door.isOpen;
                    yield return null;
                }
                Check(turns > 1, $"porta: convidado {(side == 0 ? "por fora" : "por dentro")} mexeu {turns} vezes");
            }
            guest.ServerTeleport(At(-1.5f, 0.05f, 4.5f), 180f);
            leaf.door.open.Value = false;
            yield return Wait(1f);
            pilot.Note($"porta vista de lado: anfitrião aceita={InteractSight.ServerReaches(guest, leaf.door)} distância={Vector3.Distance(guest.eyePosition, leaf.center):0.0}");
        }

        static IEnumerator GuestOthers(HashSet<string> seen)
        {
            WorldItem item = WorldItem.all.FirstOrDefault(thing => thing != null && thing.IsSpawned && Vector3.Distance(thing.transform.position, player.transform.position) < 3f);
            StructurePiece leaf = Game.building.structures.FirstOrDefault(piece => piece != null && piece.isAlive && piece.door != null && Vector3.Distance(piece.center, player.transform.position) < 3.5f);
            if (item == null && leaf == null) yield break;
            Vector3 goal = item != null ? item.transform.position : leaf.center;
            for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
            {
                AutoPilot5ST.Aim(player, goal);
                yield return null;
            }
            GameObject seenThing = item != null ? item.gameObject : leaf != null ? leaf.gameObject : null;
            if (seenThing == null) yield break;
            string line = $"{seenThing.name} z={player.transform.position.z:0.0} mira={Current(seenThing)}";
            if (seen.Add(line)) pilot.Note(line);
            if (item != null) item.RequestPickupRpc();
            else leaf.door.Interact(player);
        }

        static void LootFloors()
        {
            int floors = 0;
            int raw = 0;
            int leaks = 0;
            int near = 0;
            int lost = 0;
            foreach (LootSpot spot in GroundLoot.instance.serverSpots)
            {
                Vector3 item = spot.position;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 way = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward;
                    Vector3 under = item + way * 0.6f + Vector3.down * 1.5f;
                    if (Physics.Raycast(under, Vector3.up, out RaycastHit slab, 1.6f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore) && slab.normal.y < -0.5f && !Physics.CheckSphere(under, 0.25f, Layers.groundMask, QueryTriggerInteraction.Ignore) && Physics.Raycast(under, Vector3.down, 2f, Layers.groundMask, QueryTriggerInteraction.Ignore))
                    {
                        floors++;
                        if (!GroundLoot.Blocked(under, item)) raw++;
                        if (!GroundLoot.Hidden(under, item)) leaks++;
                    }
                    Vector3 over = item + way * 1.1f + Vector3.up * 0.4f;
                    if (Physics.CheckSphere(over, 0.1f, Layers.groundMask, QueryTriggerInteraction.Ignore) || !Physics.Raycast(over, Vector3.down, out RaycastHit ground, 2.8f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    for (int k = 0; k < 2; k++)
                    {
                        Vector3 eye = ground.point + Vector3.up * (k == 0 ? 1.62f : 1.05f);
                        if (GroundLoot.Blocked(eye, item)) continue;
                        near++;
                        if (GroundLoot.Overhead(eye, item)) lost++;
                    }
                }
            }
            Check(leaks == 0, $"saque do mundo visto do andar de baixo: conta antiga {raw}, agora {leaks}, em {floors} olhos");
            Check(lost == 0, $"saque do mundo visto do mesmo andar: {lost} perdidos em {near}");
        }

        static Vector3 Ground(float z) => new Vector3(site.x, Game.terrain.GetHeight(site.x, site.z + z) + 0.05f, site.z + z);

        static IEnumerator Strikers()
        {
            string[] kinds = { "gosma", "lobo", "formiga_leao", "morcegao", "aranha_gelo", "brutamonte", "caranguejo_escudeiro" };
            foreach (bool walled in new[] { false, true })
            {
                site = AutoPilot4G.TestSite();
                if (walled) House("metal", player.displayName);
                foreach (string kind in kinds)
                {
                    player.vitals.godMode = true;
                    yield return Stand(walled ? At(0f, 0f, 2.35f) : Ground(0f), walled ? At(0f, 1f, 5f) : Ground(5f) + Vector3.up, 0.5f);
                    player.vitals.health.Value = 100f;
                    Enemy enemy = Game.enemies.ServerSpawn(kind, walled ? At(0f, 0.1f, 4.4f) : Ground(5f), 50f, true);
                    if (enemy == null)
                    {
                        pilot.Note("   sem inimigo " + kind);
                        continue;
                    }
                    player.vitals.godMode = false;
                    float hurt = 0f;
                    float last = player.vitals.health.Value;
                    for (float t = 0f; t < (walled ? 9f : 14f) && (walled || hurt <= 0f); t += Time.deltaTime)
                    {
                        yield return null;
                        if (Time.frameCount % 20 == 0 && enemy != null && enemy.isAlive) enemy.Pursue(player);
                        float now = player.vitals.health.Value;
                        hurt += Mathf.Max(0f, last - now);
                        last = now;
                        if (now < 50f) player.vitals.health.Value = last = 100f;
                    }
                    Check(walled ? hurt <= 0f : hurt > 0f, $"{kind} {(walled ? "atrás da parede" : "em campo aberto")}: jogador perdeu {hurt:0.0}");
                    player.vitals.godMode = true;
                    if (enemy != null && enemy.IsSpawned) enemy.NetworkObject.Despawn(true);
                    yield return Wait(0.3f);
                }
            }
            pilot.Leave();
        }
    }
}
