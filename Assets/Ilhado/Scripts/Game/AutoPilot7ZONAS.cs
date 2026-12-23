using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot7ZONAS
    {
        static AutoPilot6GRAFICOS.Tripod lens;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            lens = null;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("zonaPlano", (pilot, player, t) => Begin(pilot, t, () => Plan(pilot)));
            AutoPilot.RegisterMode("zonaFotos", (pilot, player, t) => Begin(pilot, t, () => Photos(pilot, player)));
            AutoPilot.RegisterMode("zonaRede", (pilot, player, t) => Begin(pilot, t, () => Share(pilot)));
            AutoPilot.ShareMode("zonaRede");
            AutoPilot.RegisterMode("zonaVida", (pilot, player, t) => Begin(pilot, t, () => Live(pilot, player)));
            AutoPilot.RegisterMode("zonaProva", (pilot, player, t) => Begin(pilot, t, () => Prove(pilot, player)));
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1f && pilot.Once("zonasStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static string Argument(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static IEnumerator Wait(float seconds)
        {
            yield return new WaitForSeconds(seconds);
        }

        static Dictionary<int, Vector3> Nature()
        {
            var result = new Dictionary<int, Vector3>();
            foreach (ResourceNode node in Object.FindObjectsByType<ResourceNode>(FindObjectsInactive.Exclude)) result[node.nodeId] = node.transform.position;
            return result;
        }

        static IEnumerator Plan(AutoPilot pilot)
        {
            TerrainGenerator terrain = Game.terrain;
            MapDefinition definition = Game.data.Map(pilot.mapNumber);
            string[] seeds = Argument("-zonaSementes", "7,42,1337,5,99,2024").Split(',');
            foreach (string word in seeds)
            {
                int seed = int.Parse(word);
                terrain.guestChooser = null;
                terrain.annexChooser = null;
                terrain.GenerateWorld(definition, seed, 3);
                yield return null;
                bool found = Game.pois.TryFind(PoiKind.DeadZone, out PoiInfo zone);
                float steep = 0f;
                float low = float.MaxValue;
                foreach (DeadzonePath path in terrain.deadzonePaths)
                {
                    for (int i = 1; i < path.points.Count; i++)
                    {
                        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(path.points[i - 1], path.points[i]) / 2f));
                        for (int k = 0; k < steps; k++)
                        {
                            Vector2 a = Vector2.Lerp(path.points[i - 1], path.points[i], k / (float)steps);
                            Vector2 b = Vector2.Lerp(path.points[i - 1], path.points[i], (k + 1f) / steps);
                            float from = terrain.GetHeight(a.x, a.y);
                            low = Mathf.Min(low, from - terrain.seaLevel);
                            steep = Mathf.Max(steep, Mathf.Atan(Mathf.Abs(terrain.GetHeight(b.x, b.y) - from) / Mathf.Max(0.1f, Vector2.Distance(a, b))) * Mathf.Rad2Deg);
                        }
                    }
                }
                int crates = 0;
                foreach (PoiCrateSpot crate in Game.pois.crateSpots) if (found && crate.poiIndex == zone.index) crates++;
                var kinds = new Dictionary<PoiKind, int>();
                foreach (PoiInfo info in Game.pois.pois) kinds[info.kind] = kinds.TryGetValue(info.kind, out int had) ? had + 1 : 1;
                var text = new System.Text.StringBuilder();
                foreach (KeyValuePair<PoiKind, int> pair in kinds) text.Append(pair.Key).Append(' ').Append(pair.Value).Append(' ');
                Check(pilot, found && terrain.deadzoneDistricts.Count >= 8 && steep < 40f && low > 0.6f, $"mapa {pilot.mapNumber} semente {seed} geração 3: zona {(found ? zone.position.ToString() : "nenhuma")} raio {(found ? zone.radius : 0f)}, distritos {terrain.deadzoneDistricts.Count}, trilhas {terrain.deadzonePaths.Count}, rampa máxima {steep:0} graus, ponto mais baixo {low:0.0} m, caixas {crates}, lugares {Game.pois.pois.Count}, tempo {terrain.lastGenerationMilliseconds} ms | {text}");
                foreach (int old in new[] { 2, 1 })
                {
                    terrain.guestChooser = spots => PoiDeadZone.FreeSlot(spots, null);
                    terrain.annexChooser = null;
                    terrain.GenerateWorld(definition, seed, old);
                    yield return null;
                    Dictionary<int, Vector3> before = Nature();
                    int doors = Game.pois.doorways.Count;
                    int places = Game.pois.pois.Count;
                    var crateSpots = new List<PoiCrateSpot>(Game.pois.crateSpots);
                    int candidates = 0;
                    terrain.annexChooser = spots =>
                    {
                        candidates = spots.Count;
                        return PoiDeadZone.FreeAnnexes(spots, null);
                    };
                    terrain.GenerateWorld(definition, seed, old);
                    yield return null;
                    Dictionary<int, Vector3> after = Nature();
                    int moved = 0;
                    int hidden = 0;
                    foreach (KeyValuePair<int, Vector3> pair in before)
                    {
                        if (after.TryGetValue(pair.Key, out Vector3 now))
                        {
                            if ((now - pair.Value).sqrMagnitude > 0.0001f) moved++;
                        }
                        else if (NearAnnex(terrain, pair.Value)) hidden++;
                        else moved++;
                    }
                    bool same = Game.pois.crateSpots.Count >= crateSpots.Count;
                    for (int i = 0; same && i < crateSpots.Count; i++) same = (Game.pois.crateSpots[i].position - crateSpots[i].position).sqrMagnitude < 0.0001f;
                    Check(pilot, moved == 0 && same && Game.pois.doorways.Count == doors, $"mapa {pilot.mapNumber} semente {seed} geração {old}: zona {Deadzone.exists}, anexos {terrain.deadzoneDistricts.Count} de {candidates}, natureza movida {moved}, retirada {hidden}, caixas antigas iguais {same}, lugares {places} e agora {Game.pois.pois.Count}");
                }
            }
            pilot.Note($"resultado zonaPlano: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator Share(AutoPilot pilot)
        {
            yield return Wait(3f);
            int mark = 17;
            foreach (DeadzoneDistrict place in Game.terrain.deadzoneDistricts) mark = WorldNoise.Combine(WorldNoise.Combine(mark, place.host * 31 + Mathf.RoundToInt(place.yaw)), Mathf.RoundToInt(place.position.x * 10f) * 7919 + Mathf.RoundToInt(place.position.z * 10f));
            int skins = 0;
            foreach (Deadzone.Shelter shelter in Deadzone.shelters) if (shelter.set != null) skins += shelter.set.GetComponentsInChildren<MeshRenderer>(true).Length;
            pilot.Note($"REDE servidor={Game.isServer} raio={Deadzone.radius} distritos={Game.terrain.deadzoneDistricts.Count} anexos={Deadzone.annexes.Count} mascara={Game.world.deadzoneAnnexes.Value} lugares={Deadzone.shelters.Count} pecas={skins} marca={mark}");
        }

        static bool NearAnnex(TerrainGenerator terrain, Vector3 point)
        {
            foreach (DeadzoneDistrict place in terrain.deadzoneDistricts)
            {
                if (Vector2.Distance(place.center, new Vector2(point.x, point.z)) < place.flat + 14f) return true;
            }
            return false;
        }

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static IEnumerator Gaze(AutoPilot pilot, PlayerAgent player, string name, Vector3 eye, Vector3 target, float settle)
        {
            if (lens == null) lens = new GameObject("[Olho]").AddComponent<AutoPilot6GRAFICOS.Tripod>();
            lens.pilot = pilot;
            lens.vista = new AutoPilot6GRAFICOS.Vista { name = name, eye = eye, forward = (target - eye).normalized };
            lens.active = true;
            float until = Time.time + settle;
            while (Time.time < until)
            {
                player.motor.Teleport(eye + Vector3.down * 1.62f - (target - eye).normalized * 5f, Mathf.Atan2(target.x - eye.x, target.z - eye.z) * Mathf.Rad2Deg);
                yield return null;
            }
            lens.pending = name;
            yield return null;
            yield return null;
        }

        static Vector3 Above(Vector3 point, float height) => new Vector3(point.x, Game.terrain.GetHeight(point.x, point.z) + height, point.z);

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Game.ui.hud.gameObject.SetActive(false);
            string only = Argument("-zonaSo", string.Empty);
            bool night = Argument("-zonaNoite", "0") == "1";
            SetClock(night, 0.36f);
            yield return Wait(1f);
            if (only.Length == 0 || only == "mato")
            {
                yield return Gaze(pilot, player, "a0_mapa", Deadzone.World(new Vector3(20f, 150f, 190f)), Deadzone.World(new Vector3(0f, 0f, 10f)), 2.5f);
                yield return Gaze(pilot, player, "a1_alto", Deadzone.World(new Vector3(-150f, 80f, 60f)), Deadzone.World(new Vector3(0f, 0f, 0f)), 1.5f);
                yield return Gaze(pilot, player, "a2_chegando", Above(Deadzone.World(new Vector3(3f, 0f, Deadzone.radius + 26f)), 1.7f), Above(Deadzone.World(new Vector3(0f, 0f, Deadzone.radius - 30f)), 2.6f), 1.5f);
                for (int i = 0; i < 8; i++)
                {
                    float angle = (i * 45f + 22f) * Mathf.Deg2Rad;
                    var way = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                    var side = new Vector3(way.z, 0f, -way.x);
                    yield return Gaze(pilot, player, "m" + i + "_mato", Above(Deadzone.World(way * 96f), 1.7f), Above(Deadzone.World(way * 92f + side * 30f), 2f), 1f);
                }
            }
            IReadOnlyList<DeadzoneDistrict> places = Game.terrain.deadzoneDistricts;
            for (int i = 0; i < places.Count; i++)
            {
                DeadzoneDistrict place = places[i];
                if (only.Length > 0 && !place.prefab.name.Contains(only)) continue;
                var home = new Deadzone.Shelter { position = place.position, yaw = place.yaw };
                string tag = "d" + i + "_" + place.prefab.name.Substring(place.prefab.name.LastIndexOf('_') + 1);
                yield return Gaze(pilot, player, tag + "_1frente", Above(home.World(new Vector3(3f, 0f, place.flat + 3f)), 1.7f), home.World(new Vector3(-1f, 2.4f, -2f)), 1.6f);
                yield return Gaze(pilot, player, tag + "_2alto", home.World(new Vector3(-18f, 13f, 20f)), home.World(new Vector3(1f, 1f, -2f)), 0.8f);
                if (Argument("-zonaVolta", "0") == "1")
                {
                    for (int k = 0; k < 8; k++)
                    {
                        Vector3 way = Quaternion.Euler(0f, k * 45f + 20f, 0f) * Vector3.forward;
                        yield return Gaze(pilot, player, tag + "_volta" + k, Above(home.World(way * place.flat * 0.62f), 1.7f), home.World(Quaternion.Euler(0f, 25f, 0f) * -way * 4f + Vector3.up * 1.7f), 0.7f);
                    }
                    for (int r = 0; r < place.set.rooms.Length; r++)
                    {
                        DeadzoneSet.Spot room = place.set.rooms[r];
                        Quaternion turn = Quaternion.Euler(0f, room.yaw, 0f);
                        for (int k = 0; k < 2; k++)
                        {
                            float side = k == 0 ? -1f : 1f;
                            yield return Gaze(pilot, player, tag + "_canto" + r + (k == 0 ? "a" : "b"), home.World(room.position + turn * new Vector3(room.size.x * 0.36f * side, 1.65f, room.size.z * -0.36f * side)), home.World(room.position + turn * new Vector3(room.size.x * -0.3f * side, k == 0 ? 0.7f : 1.9f, room.size.z * 0.3f * side)), 0.6f);
                        }
                    }
                    continue;
                }
                for (int r = 0; r < place.set.rooms.Length && r < 9; r++)
                {
                    DeadzoneSet.Spot room = place.set.rooms[r];
                    Vector3 corner = room.position + Quaternion.Euler(0f, room.yaw, 0f) * new Vector3(room.size.x * 0.38f, 1.65f, room.size.z * 0.38f);
                    Vector3 aim = room.position + Quaternion.Euler(0f, room.yaw, 0f) * new Vector3(-room.size.x * 0.2f, 0.9f, -room.size.z * 0.3f);
                    yield return Gaze(pilot, player, tag + "_sala" + r, home.World(corner), home.World(aim), 0.7f);
                }
            }
            pilot.Note($"fotos de {places.Count} distritos");
            pilot.Leave();
        }

        static bool Grounded(Enemy enemy, float reach) => Physics.Raycast(enemy.transform.position + Vector3.up * 0.7f, Vector3.down, reach, Layers.groundMask, QueryTriggerInteraction.Ignore);

        static string CrateText()
        {
            var lines = new List<string>();
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>())
            {
                if (!crate.isLooted || !Deadzone.Contains(crate.transform.position, 0f)) continue;
                var text = new System.Text.StringBuilder(crate.transform.position.ToString("0.0"));
                foreach (GridItem item in crate.EnsureGrid().items) text.Append(' ').Append(item.stack.definition.id).Append('x').Append(item.stack.amount).Append('+').Append(item.stack.extra);
                lines.Add(text.ToString());
            }
            lines.Sort(string.CompareOrdinal);
            return $"anexos {Game.world.deadzoneAnnexes.Value} distritos {Game.terrain.deadzoneDistricts.Count} | {string.Join(" | ", lines)}";
        }

        static IEnumerator Live(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            string file = System.IO.Path.Combine(Game.save.savesFolder, "zona-" + Argument("-port", "0") + ".txt");
            if (Argument("-loadWorld", null) != null)
            {
                yield return Wait(2f);
                string before = System.IO.File.ReadAllText(file);
                string now = CrateText();
                Check(pilot, before == now, "zona igual depois de salvar e recarregar: " + now + (before == now ? string.Empty : "\nantes: " + before));
                pilot.Note($"resultado zonaVida: {passed} OK, {failed} falhas");
                pilot.Leave();
                yield break;
            }
            foreach (DeadzoneDistrict place in Game.terrain.deadzoneDistricts)
            {
                if (place.set.lairs.Length == 0) continue;
                var home = new Deadzone.Shelter { position = place.position, yaw = place.yaw };
                Vector3 lair = home.World(place.set.lairs[0].position);
                player.ServerTeleport(Above(home.World(new Vector3(0f, 0f, place.flat + 14f)), 0.3f), place.yaw + 180f);
                Enemy giant = null;
                for (float until = Time.time + 20f; Time.time < until && giant == null;)
                {
                    foreach (Enemy enemy in Game.enemies.active) if (enemy != null && enemy.isAlive && enemy.enemyId == DeadzoneHorde.bruteId && Vector3.Distance(enemy.transform.position, lair) < 12f) giant = enemy;
                    yield return null;
                }
                Check(pilot, giant != null && Grounded(giant, 1.8f), $"{place.set.title}: Colosso na toca {(giant != null ? home.Local(giant.transform.position).ToString("0.0") : "não nasceu")}");
                if (giant == null) continue;
                Vector3 gate = Above(home.World(new Vector3(0f, 0f, place.flat - 3f)), 0f);
                player.ServerTeleport(gate + Vector3.up * 0.3f, place.yaw + 180f);
                yield return Wait(2f);
                EnemyNav nav = Game.enemies.nav;
                int size = EnemyNav.SizeFor(giant.radius);
                for (float until = Time.time + 25f; Time.time < until && (!nav.idle || !nav.Ready(gate, size) || !nav.Ready(lair, size));) yield return null;
                var corners = new Vector3[256];
                NavRoute route = NavRoute.Busy;
                int count = 0;
                for (int attempt = 0; attempt < 14 && route == NavRoute.Busy; attempt++)
                {
                    route = nav.FindRoute(lair, gate, size, corners, out count);
                    yield return null;
                }
                Check(pilot, route == NavRoute.Complete, $"{place.set.title}: caminho do Colosso da toca ao portão {route}, para em {(count > 0 ? home.Local(corners[count - 1]).ToString("0.0") : "nada")}");
                giant.ServerAlert(player);
                float nearest = float.MaxValue;
                for (float until = Time.time + 35f; Time.time < until && nearest > 4.2f && giant != null && giant.isAlive;)
                {
                    nearest = Mathf.Min(nearest, Vector3.Distance(giant.transform.position, player.transform.position));
                    if (giant.target == null) giant.ServerAlert(player);
                    if (Vector3.Distance(player.transform.position, gate) > 3f) player.ServerTeleport(gate + Vector3.up * 0.3f, place.yaw + 180f);
                    yield return null;
                }
                Check(pilot, nearest <= 4.2f, $"{place.set.title}: Colosso saiu da toca e chegou a {nearest:0.0} m do jogador no portão, parou em {(giant != null ? home.Local(giant.transform.position).ToString("0.0") : "morto")}");
            }
            int opened = 0;
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>())
            {
                if (!Deadzone.Contains(crate.transform.position, 0f) || !crate.tableId.EndsWith(PoiDeadZone.districtTable) && !crate.tableId.EndsWith(PoiDeadZone.coreTable)) continue;
                crate.ServerOpen(player);
                if (!crate.EnsureGrid().isEmpty) opened++;
                else Check(pilot, false, $"caixa {crate.tableId} vazia em {crate.transform.position}");
            }
            Check(pilot, opened > 0, $"caixas abertas com saque: {opened}");
            string text = CrateText();
            Check(pilot, Game.save.SaveSilently(), "mundo salvo: " + text);
            System.IO.File.WriteAllText(file, text);
            pilot.Note($"resultado zonaVida: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            EnemyNav nav = Game.enemies.nav;
            IReadOnlyList<DeadzoneDistrict> places = Game.terrain.deadzoneDistricts;
            Check(pilot, places.Count > 0, $"zona raio {Deadzone.radius}, anexos {Deadzone.annexes.Count}, distritos {places.Count}");
            var corners = new Vector3[256];
            for (int i = 0; i < places.Count; i++)
            {
                DeadzoneDistrict place = places[i];
                var home = new Deadzone.Shelter { position = place.position, yaw = place.yaw };
                Vector3 front = home.World(new Vector3(0f, 0f, place.flat - 1f));
                front.y = Game.terrain.GetHeight(front.x, front.z);
                player.ServerTeleport(front + Vector3.up * 0.3f, place.yaw + 180f);
                float limit = Time.time + 30f;
                yield return Wait(1.5f);
                while (Time.time < limit && (!nav.idle || !nav.Ready(front, 0) || !nav.Ready(place.position, 0))) yield return null;
                int alive = 0;
                int outside = 0;
                var loose = new List<(Enemy enemy, Vector3 first)>();
                var floors = new System.Text.StringBuilder();
                foreach (Enemy enemy in Game.enemies.active)
                {
                    if (enemy == null || !enemy.isAlive) continue;
                    float distance = Vector2.Distance(new Vector2(enemy.transform.position.x, enemy.transform.position.z), place.center);
                    if (distance > place.flat + 8f) continue;
                    alive++;
                    float nearest = float.MaxValue;
                    float climb = 0f;
                    foreach (DeadzoneSet.Spot den in place.set.dens)
                    {
                        Vector3 spot = home.World(den.position);
                        float flat = Vector2.Distance(new Vector2(spot.x, spot.z), new Vector2(enemy.transform.position.x, enemy.transform.position.z));
                        if (flat + Mathf.Abs(enemy.transform.position.y - spot.y) * 2f >= nearest) continue;
                        nearest = flat + Mathf.Abs(enemy.transform.position.y - spot.y) * 2f;
                        climb = enemy.transform.position.y - spot.y;
                    }
                    floors.Append(' ').Append(climb.ToString("0.0"));
                    if (!Grounded(enemy, 1.8f)) loose.Add((enemy, enemy.transform.position));
                }
                var levels = new System.Text.StringBuilder();
                foreach (DeadzoneSet.Spot den in place.set.dens) levels.Append(' ').Append(den.position.y.ToString("0.0"));
                pilot.Note($"{place.prefab.name} tocas nas alturas{levels} | mortos acima da toca mais perto{floors}");
                if (loose.Count > 0) yield return Wait(2.5f);
                var gaps = new System.Text.StringBuilder();
                foreach ((Enemy enemy, Vector3 first) in loose)
                {
                    if (enemy == null || !enemy.isAlive) continue;
                    bool settled = Grounded(enemy, 1.8f);
                    if (!settled) outside++;
                    gaps.Append(' ').Append(enemy.enemyId).Append(settled ? " pousou" : " no ar").Append(" de ").Append(home.Local(first).ToString("0.0")).Append(" para ").Append(home.Local(enemy.transform.position).ToString("0.0")).Append(" chão ").Append(Physics.Raycast(enemy.transform.position + Vector3.up * 0.7f, Vector3.down, out RaycastHit hit, 40f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance - 0.7f : -1f).Append(';');
                }
                var goals = new List<(string name, Vector3 point)>();
                foreach (DeadzoneSet.Spot room in place.set.rooms) goals.Add(("sala", home.World(room.position)));
                foreach (DeadzoneSet.Spot den in place.set.dens) goals.Add(("toca", home.World(den.position)));
                int floating = 0;
                foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>())
                {
                    if (Vector2.Distance(new Vector2(crate.transform.position.x, crate.transform.position.z), place.center) > place.flat) continue;
                    goals.Add(("caixa", crate.transform.position - crate.transform.forward * 0.9f));
                    if (!Physics.Raycast(crate.transform.position + Vector3.up * 0.3f, Vector3.down, 0.55f, Layers.worldMask, QueryTriggerInteraction.Ignore)) floating++;
                }
                int reached = 0;
                var lost = new System.Text.StringBuilder();
                foreach ((string name, Vector3 point) in goals)
                {
                    NavRoute route = NavRoute.Busy;
                    int count = 0;
                    for (int attempt = 0; attempt < 14 && route == NavRoute.Busy; attempt++)
                    {
                        route = nav.FindRoute(front, point, 0, corners, out count);
                        yield return null;
                    }
                    float end = count > 0 ? Vector3.Distance(corners[count - 1], point) : 99f;
                    if (route == NavRoute.Complete || end < 1.6f) reached++;
                    else lost.Append(' ').Append(name).Append(' ').Append(home.Local(point)).Append(" falta ").Append(end.ToString("0.0")).Append(';');
                }
                Check(pilot, reached == goals.Count && alive > 0 && outside == 0 && floating == 0, $"{place.prefab.name} ({place.set.title}, perigo {place.danger}): alcançados {reached} de {goals.Count}, mortos {alive}, sem chão {outside}, caixas no ar {floating}{lost}{gaps}");
            }
            pilot.Note($"resultado zonaProva: {passed} OK, {failed} falhas");
            pilot.Leave();
        }
    }
}
