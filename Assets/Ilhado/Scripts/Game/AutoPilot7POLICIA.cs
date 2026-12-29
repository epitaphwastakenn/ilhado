using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot7POLICIA
    {
        static bool started;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            started = false;
            failed = 0;
            AutoPilot.RegisterMode("policiaTeste", Run);
            AutoPilot.ShareMode("policiaTeste");
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (started || t < 4f) return;
            started = true;
            bool guestMode = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-convidado") >= 0;
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-soGuarda") >= 0)
            {
                pilot.StartCoroutine(Guards(pilot, player));
                return;
            }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-extras") >= 0)
            {
                pilot.StartCoroutine(Extras(pilot, player));
                return;
            }
            if (!Game.isHost || !guestMode) pilot.StartCoroutine(Actor(player));
            if (Game.isHost) pilot.StartCoroutine(Judge(pilot, player, guestMode));
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (!ok) failed++;
            Debug.Log("[Policia] " + (ok ? "OK " : "FALHA ") + text);
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator Jump(PlayerAgent player)
        {
            Vector3 last = player.transform.position;
            while ((player.transform.position - last).sqrMagnitude < 2.2f)
            {
                last = player.transform.position;
                yield return null;
            }
            Debug.Log("[Policia] ator: teleporte");
            yield return new WaitForSeconds(0.5f);
        }

        static void Steal(PlayerAgent player)
        {
            GroundLoot loot = GroundLoot.instance;
            int best = -1;
            float nearest = 9f;
            for (int i = 0; i < loot.entries.Count; i++)
            {
                if (loot.entries[i].isEmpty || GroundLoot.Blocked(player, loot.entries[i].position)) continue;
                float distance = (loot.entries[i].position - player.transform.position).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                best = i;
            }
            if (best >= 0) loot.RequestPickup(best, loot.entries[best].stack);
        }

        static void Select(PlayerAgent player, bool gun)
        {
            if (!gun)
            {
                player.inventory.RequestSelectRpc(0);
                return;
            }
            for (int slot = 1; slot <= 9; slot++)
            {
                if (!player.inventory.TryGetSlot(slot, out _, out ItemStack stack) || stack.isEmpty || stack.definition.weapon == null || !stack.definition.weapon.isGun) continue;
                player.inventory.RequestSelectRpc((byte)slot);
                return;
            }
        }

        static Enemy Closest(PlayerAgent player)
        {
            Enemy best = null;
            float nearest = float.MaxValue;
            foreach (Enemy enemy in Game.enemies.active)
            {
                if (!enemy.isPolice || !enemy.isAlive) continue;
                float distance = (enemy.transform.position - player.transform.position).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                best = enemy;
            }
            return best;
        }

        static IEnumerator Actor(PlayerAgent player)
        {
            yield return Jump(player);
            GameInput.simulatedCrouch = true;
            yield return new WaitForSeconds(1.5f);
            Steal(player);
            yield return Jump(player);
            GameInput.simulatedCrouch = false;
            Select(player, true);
            float end = Time.time + 6f;
            while (Time.time < end)
            {
                Enemy officer = Closest(player);
                if (officer != null) AutoPilot4B.LookAt(player, player.eyePosition * 2f - officer.center);
                GameInput.simulatedMove = Time.time > end - 4f ? Vector2.up : Vector2.zero;
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            yield return new WaitForSeconds(3f);
            Select(player, false);
            yield return Jump(player);
            Select(player, true);
            yield return new WaitForSeconds(1.5f);
            GameInput.simulatedAim = true;
            end = Time.time + 7f;
            while (Time.time < end)
            {
                Enemy officer = Closest(player);
                if (officer != null) AutoPilot4B.LookAt(player, officer.center);
                yield return null;
            }
            Enemy near = Closest(player);
            Ray ray = player.AimRay();
            Debug.Log($"[Policia] ator: item={(player.weapon.heldItem != null ? player.weapon.heldItem.id : "nada")} mira={player.weapon.isAiming} bloqueio={UiFocus.gameplayBlocked} angulo={(near != null ? Vector3.Angle(ray.direction, near.center - ray.origin) : -1f):0} longe={(near != null ? Vector3.Distance(near.center, ray.origin) : -1f):0}");
            GameInput.simulatedAim = false;
            Select(player, false);
            yield return Jump(player);
            yield return new WaitForSeconds(1.5f);
            Steal(player);
        }

        static PolicePatrol TownPatrol()
        {
            Game.pois.TryFind(PoiKind.Town, out PoiInfo town);
            PolicePatrol best = null;
            foreach (PolicePatrol one in Object.FindObjectsByType<PolicePatrol>(FindObjectsSortMode.None)) if (best == null || (one.center - town.position).sqrMagnitude < (best.center - town.position).sqrMagnitude) best = one;
            return best;
        }

        static bool FindLoot(out Vector3 feet, out Vector3 item, float clear)
        {
            GroundLoot loot = GroundLoot.instance;
            float best = 0f;
            feet = item = Vector3.zero;
            for (int i = 0; i < loot.entries.Count; i++)
            {
                if (loot.entries[i].isEmpty) continue;
                Vector3 place = loot.entries[i].position;
                if (PolicePatrol.StationAt(place) == null || PolicePatrol.StationAt(place) != TownPatrol()) continue;
                for (int k = 0; k < 12; k++)
                {
                    Vector3 spot = place + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * 1.1f + Vector3.up * 0.3f;
                    if (!Physics.Raycast(spot + Vector3.up * 0.4f, Vector3.down, out RaycastHit hit, 2f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                    spot = hit.point + Vector3.up * 0.06f;
                    if (PolicePatrol.StationAt(spot) == null || Physics.CheckCapsule(spot + Vector3.up * 0.5f, spot + Vector3.up * 1.4f, 0.36f, Layers.worldMask | Layers.defaultMask | Layers.enemyMask, QueryTriggerInteraction.Ignore)) continue;
                    if (GroundLoot.Blocked(spot + Vector3.up * 1f, place) || GroundLoot.Blocked(spot + Vector3.up * 1.6f, place)) continue;
                    float near = 30f;
                    foreach (Enemy enemy in Game.enemies.active)
                    {
                        if (enemy.isPolice && enemy.isAlive) near = Mathf.Min(near, Vector3.Distance(enemy.transform.position, spot));
                    }
                    if (near <= best || near < clear) continue;
                    best = near;
                    feet = spot;
                    item = place;
                }
            }
            return best > 0f;
        }

        static void Place(PlayerAgent player, Vector3 feet, Vector3 toward)
        {
            toward.y = 0f;
            player.ServerTeleport(feet, Quaternion.LookRotation(toward).eulerAngles.y);
            Physics.SyncTransforms();
        }

        static int Stock(PlayerAgent player)
        {
            int total = 0;
            for (int i = 1; i < 4000; i++)
            {
                if (Game.items.Get((ushort)i) != null) total += player.inventory.ServerCount((ushort)i);
            }
            return total;
        }

        static bool Spot(Enemy officer, float distance, out Vector3 feet)
        {
            for (int k = 0; k < 24; k++)
            {
                float angle = (k % 2 == 0 ? k : -k) * 7f;
                Vector3 point = officer.transform.position + Quaternion.Euler(0f, angle, 0f) * officer.transform.forward * distance;
                point.y = Game.terrain.GetHeight(point.x, point.z) + 0.25f;
                feet = point;
                if (Mathf.Abs(point.y - officer.transform.position.y) > 1.5f) continue;
                if (Physics.CheckCapsule(point + Vector3.up * 0.5f, point + Vector3.up * 1.5f, 0.4f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.Linecast(officer.transform.position + Vector3.up * 1.5f, point + Vector3.up * 1.4f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) continue;
                return true;
            }
            feet = Vector3.zero;
            return false;
        }

        static Enemy Walker()
        {
            PolicePatrol beat = TownPatrol();
            Enemy other = null;
            foreach (Enemy enemy in Game.enemies.active)
            {
                if (!enemy.isPolice || !enemy.isAlive || !enemy.walksBeat || enemy.target != null || beat != null && (enemy.transform.position - beat.center).magnitude > 130f) continue;
                if (enemy.gun.item.weapon.weaponClass == WeaponClass.Pistol) return enemy;
                other = enemy;
            }
            return other;
        }

        static IEnumerator Guards(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Game.pois.TryFind(PoiKind.Town, out PoiInfo town);
            PolicePatrol patrol = TownPatrol();
            Place(player, town.position + Vector3.up, Vector3.forward);
            yield return new WaitForSeconds(3f);
            float ready = Time.time + 60f;
            while (Time.time < ready && !(Game.enemies.nav.Ready(town.position, 0) && Game.enemies.nav.idle)) yield return null;
            var near = new Collider[12];
            foreach (PoiLootRoom room in Game.pois.lootRooms)
            {
                if (room.outdoor || !patrol.Covers(room.center, 0.2f)) continue;
                Place(player, patrol.OpenSpot(room), Vector3.forward);
                yield return new WaitForSeconds(0.5f);
                PoliceWatch.Forgive(player.OwnerClientId);
                PoliceWatch.ReportTheft(player, player.transform.position);
                float start = Time.time;
                float told = Time.time + 6f;
                bool found = false;
                while (!found && Time.time - start < 16f)
                {
                    foreach (Enemy enemy in Game.enemies.active)
                    {
                        if (!enemy.isPolice || !enemy.isAlive) continue;
                        found |= enemy.target == player;
                        if (Time.time < told || !patrol.Covers(enemy.transform.position, 1f)) continue;
                        Vector3 local = Quaternion.Euler(0f, -room.yaw, 0f) * (enemy.transform.position - room.center);
                        int count = Physics.OverlapCapsuleNonAlloc(enemy.transform.position + Vector3.up * 0.45f, enemy.transform.position + Vector3.up * 1.5f, 0.5f, near, Layers.worldMask | Layers.defaultMask | Layers.enemyMask, QueryTriggerInteraction.Ignore);
                        var names = new System.Text.StringBuilder();
                        for (int i = 0; i < count; i++) names.Append(near[i].name).Append(near[i].GetComponentInParent<WorldDoor>() != null ? "(porta " + near[i].GetComponentInParent<WorldDoor>().state + ") " : " ");
                        Debug.Log($"[Policia]   {enemy.NetworkObjectId} em {local:0.0} {enemy.Describe()} preso={enemy.stuckSeconds:0.0} perto: {names}");
                    }
                    if (Time.time >= told) told = Time.time + 3f;
                    yield return null;
                }
                Check(pilot, found, $"ladrão em {room.tag} {room.half} achado em {Time.time - start:0.0} s, procurado={PoliceWatch.IsWanted(player.OwnerClientId)}");
                PoliceWatch.Forgive(player.OwnerClientId);
                player.ServerTeleport(town.position + new Vector3(0f, 60f, 0f), 0f);
                foreach (Enemy enemy in Game.enemies.active) if (enemy.isPolice) enemy.ServerCalm();
                yield return new WaitForSeconds(9f);
            }
            pilot.Leave();
        }

        static void Photo(AutoPilot pilot, string name, Enemy officer, PlayerAgent player)
        {
            Transform body = officer.transform;
            Vector3 chest = body.position + Vector3.up * 1.3f;
            pilot.DroneShot(name + "_perto", chest + body.forward * 2.6f + body.right * 1.3f + Vector3.up * 0.3f, chest + Vector3.up * 0.25f, 46f, 400f);
            pilot.DroneShot(name + "_lado", chest + body.right * 2f + body.forward * 0.9f, chest - Vector3.up * 0.1f, 46f, 400f);
            Vector3 back = (player.transform.position - body.position).normalized;
            pilot.DroneShot(name + "_longe", player.transform.position + back * 2.5f + Vector3.up * 2.1f, chest, 55f, 400f);
        }

        static void Night()
        {
            WorldState world = Game.world;
            float time = world.dayLength.Value + 0.5f * world.nightLength.Value;
            world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - time;
        }

        static Enemy Recruit(Vector3 place, bool pistol)
        {
            for (int i = 0; i < 30; i++)
            {
                Enemy officer = Game.enemies.ServerSpawn(PolicePatrol.officerId, place, 1f);
                if (officer == null) return null;
                if (officer.gun.item.weapon.weaponClass == WeaponClass.Pistol == pistol) return officer;
                officer.ServerVanish();
            }
            return null;
        }

        static bool CrateSpot(PlayerAgent player, out LootCrate crate, out Vector3 feet)
        {
            crate = null;
            feet = Vector3.zero;
            foreach (LootCrate one in Object.FindObjectsByType<LootCrate>())
            {
                if (!one.IsSpawned || PolicePatrol.StationAt(one.transform.position) == null) continue;
                for (int k = 0; k < 16; k++)
                {
                    Vector3 spot = one.transform.position + Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward * 1.3f + Vector3.up * 0.4f;
                    if (!Physics.Raycast(spot, Vector3.down, out RaycastHit hit, 1.6f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                    spot = hit.point + Vector3.up * 0.06f;
                    if (PolicePatrol.StationAt(spot) == null || Physics.CheckCapsule(spot + Vector3.up * 0.5f, spot + Vector3.up * 1.4f, 0.36f, Layers.worldMask | Layers.defaultMask | Layers.enemyMask, QueryTriggerInteraction.Ignore)) continue;
                    if (GroundLoot.Blocked(spot + Vector3.up * 1.6f, one.transform.position + Vector3.up * 0.5f)) continue;
                    crate = one;
                    feet = spot;
                    return true;
                }
            }
            return false;
        }

        static IEnumerator Extras(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            ulong id = player.OwnerClientId;
            Game.pois.TryFind(PoiKind.Town, out PoiInfo town);
            Place(player, town.position + Vector3.up, Vector3.forward);
            float ready = Time.time + 60f;
            yield return new WaitForSeconds(3f);
            while (Time.time < ready && !(Game.enemies.nav.Ready(town.position, 0) && Game.enemies.nav.idle)) yield return null;
            Check(pilot, CrateSpot(player, out LootCrate crate, out Vector3 feet), "caixa alcançável na delegacia");
            if (crate != null)
            {
                Place(player, feet, crate.transform.position - feet);
                yield return new WaitForSeconds(1.5f);
                crate.Interact(player);
                yield return new WaitForSeconds(1f);
                Check(pilot, !crate.isEmpty && !PoliceWatch.IsWanted(id), $"só abrir a caixa não é roubo: itens={crate.EnsureGrid().items.Count} procurado={PoliceWatch.IsWanted(id)}");
                int before = Stock(player);
                if (!crate.isEmpty)
                {
                    GridItem first = crate.EnsureGrid().items[0];
                    player.inventory.RequestDropRpc(ItemLocation.AtContainer(crate, first.x, first.y), 0);
                }
                yield return new WaitForSeconds(0.5f);
                Check(pilot, PoliceWatch.IsWanted(id), $"tirou da caixa em pé: procurado={PoliceWatch.IsWanted(id)} guardou={Stock(player) - before}");
            }
            Game.ui.CloseAll();
            PoliceWatch.Forgive(id);
            Place(player, town.position + new Vector3(0f, 40f, 0f), Vector3.forward);
            foreach (Enemy enemy in Game.enemies.active) if (enemy.isPolice) enemy.ServerCalm();
            yield return new WaitForSeconds(2f);
            Vehicle car = null;
            foreach (Vehicle one in Vehicle.all) if (one.isPatrol && PolicePatrol.StationAt(one.transform.position) != null) car = one;
            Check(pilot, car != null, "viatura na garagem da delegacia");
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(Game.items.Find("fuzil_ak")), 1, 30));
            yield return new WaitForSeconds(0.3f);
            if (car != null)
            {
                bool entered = player.seat.ServerEnter(car, 0);
                yield return new WaitForSeconds(0.5f);
                Check(pilot, entered && PoliceWatch.IsWanted(id), $"entrou na viatura={entered}: procurado={PoliceWatch.IsWanted(id)}");
                Select(player, true);
                yield return new WaitForSeconds(0.5f);
                Check(pilot, !PoliceWatch.IsArmed(player), "motorista não conta como armado");
                player.ServerTeleport(town.position + Vector3.up, 0f);
                yield return new WaitForSeconds(1f);
                PoliceWatch.Forgive(id);
                entered = player.seat.ServerEnter(car, 1);
                yield return new WaitForSeconds(1.5f);
                Check(pilot, entered && PoliceWatch.IsArmed(player) && !PoliceWatch.IsWanted(id), $"carona com fuzil na mão conta como armado={PoliceWatch.IsArmed(player)}, carona não rouba={!PoliceWatch.IsWanted(id)}");
                player.ServerTeleport(town.position + Vector3.up, 0f);
                yield return new WaitForSeconds(1f);
            }
            PoliceWatch.Forgive(id);
            Select(player, false);
            foreach (Enemy enemy in new List<Enemy>(Game.enemies.active)) if (enemy.isPolice) enemy.ServerVanish();
            Night();
            yield return new WaitForSeconds(4f);
            Enemy officer = Recruit(OfficerSpot(town, player, 0f), true);
            Enemy second = Recruit(OfficerSpot(town, player, 2.2f), false);
            officer.ServerFace(player.transform.position - officer.transform.position);
            second.ServerFace(player.transform.position - second.transform.position);
            yield return new WaitForSeconds(1.5f);
            Photo(pilot, "noite_neutro", officer, player);
            officer.ServerFace(player.transform.position - officer.transform.position);
            second.ServerVanish();
            Select(player, true);
            float start = Time.time;
            while (officer.watchedPlayer == null && Time.time - start < 9f)
            {
                AutoPilot4B.LookAt(player, player.eyePosition * 2f - officer.center);
                yield return null;
            }
            Check(pilot, officer.watchedPlayer == player, $"noite: pistola desconfia em {Time.time - start:0.0} s");
            yield return new WaitForSeconds(1.2f);
            Photo(pilot, "noite_desconfiado", officer, player);
            Vector3 gaze = officer.center + Vector3.right * 1.6f;
            AutoPilot4B.LookAt(player, gaze);
            yield return new WaitForSeconds(0.4f);
            pilot.Shot("noite_primeira_pessoa");
            GameInput.simulatedAim = true;
            start = Time.time;
            while (!PoliceWatch.IsWanted(id) && Time.time - start < 6f)
            {
                AutoPilot4B.LookAt(player, officer.center);
                yield return null;
            }
            Check(pilot, PoliceWatch.IsWanted(id), $"noite: mirou, procurado em {Time.time - start:0.0} s");
            yield return new WaitForSeconds(0.6f);
            Photo(pilot, "noite_hostil", officer, player);
            pilot.Shot("noite_hostil_primeira_pessoa");
            GameInput.simulatedAim = false;
            pilot.Note(failed == 0 ? "FIM: tudo certo" : $"FIM: {failed} falhas");
            pilot.Leave();
        }

        static Vector3 OfficerSpot(PoiInfo town, PlayerAgent player, float aside)
        {
            for (int k = 0; k < 24; k++)
            {
                Quaternion turn = Quaternion.Euler(0f, k * 15f, 0f);
                Vector3 point = player.transform.position + turn * new Vector3(aside, 0f, 7f);
                point.y = Game.terrain.GetHeight(point.x, point.z) + 0.25f;
                if (Physics.CheckCapsule(point + Vector3.up * 0.5f, point + Vector3.up * 1.5f, 0.45f, Layers.worldMask | Layers.defaultMask | Layers.enemyMask, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.Linecast(player.eyePosition, point + Vector3.up * 1.5f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) continue;
                return point;
            }
            return town.position + Vector3.up;
        }

        static IEnumerator Judge(AutoPilot pilot, PlayerAgent host, bool guestMode)
        {
            host.vitals.godMode = true;
            PlayerAgent player = host;
            if (guestMode)
            {
                float limit = Time.time + 60f;
                while (Game.players.Count < 2 && Time.time < limit) yield return null;
                yield return new WaitForSeconds(6f);
                player = Game.players.Find(one => one != host);
                if (player == null)
                {
                    Check(pilot, false, "convidado não entrou");
                    yield break;
                }
            }
            player.vitals.godMode = true;
            ulong id = player.OwnerClientId;
            string who = guestMode ? "convidado" : "anfitrião";
            Game.pois.TryFind(PoiKind.Town, out PoiInfo town);
            PolicePatrol patrol = TownPatrol();
            float ready = Time.time + 60f;
            while (Time.time < ready && !(Game.enemies.nav.Ready(town.position, 0) && Game.enemies.nav.idle)) yield return null;
            int inside = 0;
            foreach (Enemy enemy in Game.enemies.active) if (enemy.isPolice && patrol != null && patrol.Covers(enemy.transform.position, 1f)) inside++;
            Check(pilot, patrol != null && inside >= 2, $"delegacia achada, {inside} policiais dentro");
            if (!FindLoot(out Vector3 feet, out Vector3 item, 5f))
            {
                Check(pilot, false, "nenhum saque alcançável na delegacia");
                yield break;
            }
            int before = Stock(player);
            Place(player, feet, item - feet);
            yield return new WaitForSeconds(4f);
            bool low = Game.enemies.TraceOf(player).crouched;
            Check(pilot, low && Stock(player) > before && !PoliceWatch.IsWanted(id), $"{who} agachado={low} pegou {Stock(player) - before} e procurado={PoliceWatch.IsWanted(id)}");
            player.inventory.ServerClear();
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(Game.items.Find("fuzil_ak")), 1, 30));
            yield return new WaitForSeconds(0.5f);
            Enemy officer = Walker();
            Photo(pilot, "neutro", officer, player);
            Spot(officer, 6f, out feet);
            Place(player, feet, feet - officer.transform.position);
            officer.ServerFace(feet - officer.transform.position);
            float start = Time.time;
            while (officer.watchedPlayer != player && Time.time - start < 6f)
            {
                officer.ServerFace(player.transform.position - officer.transform.position);
                yield return null;
            }
            if (officer.watchedPlayer != player) pilot.Note($"sem suspeita: a {Vector3.Distance(officer.transform.position, player.transform.position):0.0} m, vê {officer.Sees(player, Game.enemies.TraceOf(player), 6f, false)}, zona calma {Game.pois.IsSafeZone(player.transform.position)}, do centro {Vector3.Distance(player.transform.position, patrol.center):0} de {patrol.guardRadius:0}, parceiro {officer.isAlerted}, armado {PoliceWatch.IsArmed(player)}, em {officer.transform.position:0} e {player.transform.position:0}");
            Check(pilot, officer.watchedPlayer == player && officer.isBystander, $"{who} com arma na mão: policial desconfia em {Time.time - start:0.0} s sem atacar");
            Vector3 origin = officer.transform.position;
            yield return new WaitForSeconds(1.2f);
            Photo(pilot, "desconfiado", officer, player);
            int most = 0;
            float until = Time.time + 6.5f;
            float moved = 0f;
            float gap = Vector3.Distance(player.transform.position, officer.transform.position);
            float watching = 0f;
            while (Time.time < until)
            {
                most = Mathf.Max(most, PoliceWatch.WatchersOf(player));
                if (officer.watchedPlayer == player)
                {
                    watching += Time.deltaTime;
                    moved = Mathf.Max(moved, Vector3.Distance(origin, officer.transform.position));
                    gap = Vector3.Distance(player.transform.position, officer.transform.position);
                }
                yield return null;
            }
            Photo(pilot, "seguindo", officer, player);
            Check(pilot, moved > 2f && gap < 14f && most <= PoliceWatch.maxWatchers && !PoliceWatch.IsWanted(id), $"segue de longe por {watching:0.0} s: andou {moved:0.0} m, ficou a {gap:0.0} m, no máximo {most} atrás, procurado={PoliceWatch.IsWanted(id)}");
            start = Time.time;
            while (PoliceWatch.WatchersOf(player) > 0 && Time.time - start < 14f) yield return null;
            Check(pilot, PoliceWatch.WatchersOf(player) == 0 && !PoliceWatch.IsWanted(id), $"guardou a arma: polícia sossegou em {Time.time - start:0.0} s");
            officer = Walker();
            officer.healthMax.Value = officer.health.Value = 5000f;
            bool placed = false;
            for (int i = 0; i < 8 && (!placed || (feet - player.transform.position).sqrMagnitude < 16f); i++)
            {
                officer.ServerFace(Quaternion.Euler(0f, 45f * i, 0f) * Vector3.forward);
                placed = Spot(officer, 8f, out feet);
            }
            Place(player, feet, officer.transform.position - feet);
            officer.ServerFace(feet - officer.transform.position);
            start = Time.time;
            bool aimed = false;
            while (!PoliceWatch.IsWanted(id) && Time.time - start < 9f)
            {
                foreach (Enemy enemy in Game.enemies.active) aimed |= enemy.isPolice && PoliceWatch.IsArmed(player) && PoliceWatch.IsAimingAt(player, enemy);
                yield return null;
            }
            Check(pilot, PoliceWatch.IsWanted(id), $"{who} mirou no policial: procurado em {Time.time - start:0.0} s (lugar={placed} mira={aimed} arma={PoliceWatch.IsArmed(player)})");
            float marked = Time.time;
            while (officer.target != player && Time.time - marked < 5f) yield return null;
            yield return new WaitForSeconds(0.35f);
            Photo(pilot, "hostil", officer, player);
            while (officer.shotsFired == 0 && Time.time - marked < 7f) yield return null;
            Check(pilot, officer.shotsFired > 0, $"policial atirou {Time.time - marked:0.0} s depois");
            yield return new WaitForSeconds(5f);
            PoliceWatch.Forgive(id);
            foreach (Enemy enemy in new List<Enemy>(Game.enemies.active)) if (enemy.isPolice && !patrol.Covers(enemy.transform.position, 1f)) enemy.ServerVanish();
            yield return new WaitForSeconds(2f);
            foreach (Enemy enemy in Game.enemies.active) if (enemy.isPolice && enemy.isAlive) inside++;
            if (!FindLoot(out feet, out item, 3f))
            {
                Check(pilot, false, "sem saque para o roubo em pé");
                yield break;
            }
            before = Stock(player);
            Place(player, feet, item - feet);
            start = Time.time;
            while (!PoliceWatch.IsWanted(id) && Time.time - start < 6f) yield return null;
            Check(pilot, PoliceWatch.IsWanted(id) && Stock(player) > before, $"{who} em pé pegou {Stock(player) - before} e procurado={PoliceWatch.IsWanted(id)}");
            start = Time.time;
            Enemy chaser = null;
            float told = 0f;
            while (chaser == null && Time.time - start < 15f)
            {
                if (Time.time > told)
                {
                    told = Time.time + 3f;
                    foreach (Enemy enemy in Game.enemies.active) if (enemy.isPolice && enemy.isAlive) Debug.Log($"[Policia] guarda {enemy.NetworkObjectId}: {enemy.mood} a {Vector3.Distance(enemy.transform.position, player.transform.position):0.0} m, interesse a {Vector3.Distance(enemy.interestPoint, player.transform.position):0.0} m, rota {enemy.currentRoute}, preso {enemy.stuckSeconds:0.0}, dentro={patrol.Covers(enemy.transform.position, 1f)} saindo={enemy.isLeaving} rival={enemy.rival != null}");
                }
                foreach (Enemy enemy in Game.enemies.active) if (enemy.isPolice && enemy.target == player) chaser = enemy;
                yield return null;
            }
            Check(pilot, chaser != null, $"policial da delegacia achou o ladrão em {Time.time - start:0.0} s");
            if (chaser != null)
            {
                int shots = chaser.shotsFired;
                start = Time.time;
                while (chaser.shotsFired == shots && Time.time - start < 10f) yield return null;
                Check(pilot, chaser.shotsFired > shots, $"atirou no ladrão {Time.time - start:0.0} s depois");
                Photo(pilot, "ladrao", chaser, player);
            }
            pilot.Note(failed == 0 ? "FIM: tudo certo" : $"FIM: {failed} falhas");
            pilot.Leave();
        }
    }
}
