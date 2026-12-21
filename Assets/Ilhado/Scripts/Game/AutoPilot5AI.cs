using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5AI
    {
        const int sightMask = Layers.worldMask | Layers.structureMask | Layers.defaultMask;

        static readonly Vector3[] corners = new Vector3[40];
        static Vector2 wantMove;
        static bool wantSprint;
        static bool wantCrouch;
        static int failures;
        static int checks;
        static Vector3 site;
        static Vector3 ahead;
        static int blockedShots;
        static int totalShots;
        static float shotDistance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Still();
            failures = 0;
            checks = 0;
            blockedShots = 0;
            totalShots = 0;
            shotDistance = 0f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("aiOuvir", (pilot, player, t) => Drive(pilot, player, t, Hearing));
            AutoPilot.RegisterMode("aiVer", (pilot, player, t) => Drive(pilot, player, t, Sight));
            AutoPilot.RegisterMode("aiPorta", (pilot, player, t) => Drive(pilot, player, t, Doors));
            AutoPilot.RegisterMode("aiTiro", (pilot, player, t) => Drive(pilot, player, t, Firefight));
            AutoPilot.RegisterMode("aiCarga", (pilot, player, t) => Drive(pilot, player, t, Load));
            AutoPilot.RegisterMode("aiPolicia", (pilot, player, t) => Drive(pilot, player, t, Police));
            AutoPilot.RegisterMode("aiRonda", (pilot, player, t) => Drive(pilot, player, t, Beat));
            AutoPilot.RegisterMode("aiNoite", (pilot, player, t) => Drive(pilot, player, t, Night));
            AutoPilot.RegisterMode("aiMalha", (pilot, player, t) => Drive(pilot, player, t, Coverage));
            AutoPilot.RegisterMode("aiFotos", (pilot, player, t) => Drive(pilot, player, t, Portraits));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-aiPolicia") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var dummy = new GameObject("[AiDummy]");
            Object.DontDestroyOnLoad(dummy);
            dummy.AddComponent<Dummy>();
        }

        sealed class Dummy : MonoBehaviour
        {
            void Update()
            {
                if (Game.localPlayer != null && Game.worldReady) UiFocus.Push(this);
            }
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            if (t < 1.5f) return;
            if (pilot.Once("aiStart"))
            {
                if (player.vitals != null) player.vitals.godMode = true;
                pilot.StartCoroutine(routine(pilot, player));
            }
            GameInput.simulatedMove = wantMove;
            GameInput.simulatedSprint = wantSprint;
            GameInput.simulatedCrouch = wantCrouch;
        }

        static void Still()
        {
            wantMove = Vector2.zero;
            wantSprint = false;
            wantCrouch = false;
        }

        static void Expect(AutoPilot pilot, bool ok, string text)
        {
            checks++;
            if (!ok) failures++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Close(AutoPilot pilot)
        {
            Still();
            pilot.Note($"TOTAL verificacoes={checks} FALHAS={failures}");
            pilot.Leave();
        }

        static float YawTo(Vector3 direction) => Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static void Place(PlayerAgent player, Vector3 feet, Vector3 facing)
        {
            player.ServerTeleport(feet + Vector3.up * 0.08f, YawTo(facing));
            Physics.SyncTransforms();
        }

        static IEnumerator OpenGround(AutoPilot pilot, float length)
        {
            var random = new System.Random(5);
            float best = float.MaxValue;
            float limit = Game.terrain.islandRadius * 0.8f;
            for (int attempt = 0; attempt < 6000; attempt++)
            {
                if (attempt % 400 == 399) yield return null;
                var point = new Vector3((float)random.NextDouble() * 2f - 1f, 0f, (float)random.NextDouble() * 2f - 1f) * limit;
                Vector3 direction = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f) * Vector3.forward;
                float cost = Roughness(point, direction, length);
                if (cost >= best) continue;
                best = cost;
                site = Ground(point);
                ahead = direction;
            }
            pilot.Note($"campo aberto em {site:0} custo={best:0.00}");
        }

        static float Roughness(Vector3 point, Vector3 direction, float length)
        {
            Vector3 start = Ground(point);
            Vector3 side = Vector3.Cross(Vector3.up, direction);
            float cost = 0f;
            for (float along = 0f; along <= length; along += 3f)
            {
                for (int lane = -1; lane <= 1; lane++)
                {
                    Vector3 spot = Ground(point + direction * along + side * (lane * 7f));
                    if (!Game.terrain.IsLand(spot.x, spot.z) || Game.pois.IsSafeZone(spot) || Game.pois.IsInsidePoi(spot, 25f)) return float.MaxValue;
                    if (Physics.Linecast(start + Vector3.up * 1.2f, spot + Vector3.up * 0.35f, sightMask, QueryTriggerInteraction.Ignore)) return float.MaxValue;
                    if (Physics.CheckSphere(spot + Vector3.up * 1f, 0.6f, sightMask, QueryTriggerInteraction.Ignore)) return float.MaxValue;
                    cost = Mathf.Max(cost, Mathf.Abs(spot.y - start.y));
                }
            }
            return cost;
        }

        static Enemy Sentry(string id, Vector3 position, Vector3 facing)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, position, 20f);
            if (enemy == null) return null;
            enemy.moveSpeed = enemy.lungeSpeed = enemy.patrolRadius = enemy.knockbackScale = 0f;
            enemy.aggroRange = 30f;
            enemy.leashRange = 0f;
            enemy.ServerFace(facing);
            return enemy;
        }

        static StructurePiece Wall(PlayerAgent player, Vector3 position, float yaw) => Build(player, "parede_pedra", position, yaw);

        static StructurePiece Build(PlayerAgent player, string id, Vector3 position, float yaw)
        {
            BuildPiece piece = Game.building.catalog.Find(id);
            var state = new StructureSave { pieceId = piece.id, position = position, rotation = Quaternion.Euler(0f, yaw, 0f), health = piece.maxHealth, ownerName = player.displayName, groupId = player.groupId.Value };
            return Game.building.ServerSpawn(piece, state, true);
        }

        static IEnumerator SetStance(PlayerAgent player, int stance)
        {
            yield return new WaitForSeconds(0.4f);
            bool prone = player.motor.isProne;
            wantCrouch = stance == 1;
            if (prone != (stance == 0)) GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
        }

        static IEnumerator Hearing(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            yield return OpenGround(pilot, 38f);
            Game.enemies.ServerKillAll(site, 150f);
            Vector3 side = Vector3.Cross(Vector3.up, ahead);
            string[] names = { "deitado", "agachado", "andando", "correndo" };
            float[] radii = { PlayerTrace.proneNoise, PlayerTrace.crouchNoise, PlayerTrace.walkNoise, PlayerTrace.runNoise };
            for (int walled = 0; walled < 2; walled++)
            {
                StructurePiece wall = walled == 1 ? Wall(player, site + ahead * 1.3f + Vector3.up * -0.1f, YawTo(ahead)) : null;
                yield return new WaitForSeconds(0.4f);
                for (int stance = 0; stance < 4; stance++)
                {
                    for (int far = 0; far < (walled == 1 ? 1 : 2); far++)
                    {
                        float distance = radii[stance] * (far == 1 ? 1.2f : 0.8f);
                        float pace = stance == 0 ? 1f : stance == 1 ? 2.4f : stance == 2 ? 5f : 8f;
                        const float seconds = 1.3f;
                        Place(player, Ground(site + ahead * distance - side * (pace * seconds * 0.5f)), side);
                        yield return SetStance(player, stance);
                        Enemy sentry = Sentry("mumia", site, -ahead);
                        yield return new WaitForSeconds(0.5f);
                        bool early = sentry.mood != EnemyMood.Patrol;
                        wantSprint = stance == 3;
                        wantMove = Vector2.up;
                        float loudest = 0f;
                        float nearest = float.MaxValue;
                        float end = Time.time + seconds;
                        while (Time.time < end)
                        {
                            loudest = Mathf.Max(loudest, Game.enemies.TraceOf(player).noise);
                            nearest = Mathf.Min(nearest, Vector3.Distance(player.transform.position, sentry.transform.position));
                            yield return null;
                        }
                        wantMove = Vector2.zero;
                        wantSprint = false;
                        yield return new WaitForSeconds(0.35f);
                        bool heard = sentry.mood != EnemyMood.Patrol || sentry.target != null;
                        bool expected = far == 0 && walled == 0;
                        Expect(pilot, !early && heard == expected, $"{names[stance]} a {nearest:0.0} m {(walled == 1 ? "atras de parede" : "campo aberto")}: ouviu={heard} esperado={expected} ruido={loudest:0} m antes={early}");
                        sentry.ServerKill();
                    }
                }
                if (wall != null) wall.NetworkObject.Despawn(true);
            }
            yield return SetStance(player, 2);
            Place(player, Ground(site + ahead * 5f), side);
            yield return new WaitForSeconds(0.8f);
            Enemy calm = Sentry("mumia", site, -ahead);
            yield return new WaitForSeconds(2f);
            Expect(pilot, calm.mood == EnemyMood.Patrol, $"parado a 5 m pelas costas: ouviu={calm.mood != EnemyMood.Patrol} ruido={Game.enemies.TraceOf(player).noise:0}");
            calm.ServerKill();
            Place(player, Ground(site + ahead * 24f), side);
            yield return new WaitForSeconds(0.8f);
            calm = Sentry("mumia", site, -ahead);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(1.1f);
            Expect(pilot, calm.mood != EnemyMood.Patrol, $"pulo a 24 m: ouviu={calm.mood != EnemyMood.Patrol}");
            calm.ServerKill();
            for (int k = 0; k < 4; k++)
            {
                bool muffled = k >= 2;
                float distance = k == 0 ? 36f : k == 1 ? 50f : k == 2 ? 10f : 22f;
                StructurePiece[] box = muffled ? new[] { Wall(player, site + ahead * 1.7f, YawTo(ahead)), Wall(player, site - ahead * 1.7f, YawTo(ahead)), Wall(player, site + side * 1.7f, YawTo(side)), Wall(player, site - side * 1.7f, YawTo(side)), Roof(player, site + Vector3.up * 2.9f) } : null;
                yield return new WaitForSeconds(0.3f);
                Enemy listener = Sentry("mumia", site, -ahead);
                yield return new WaitForSeconds(0.6f);
                Place(player, Ground(site + ahead * 44f), side);
                yield return new WaitForSeconds(0.5f);
                Vector3 shot = Ground(site + ahead * distance) + Vector3.up * 1.4f;
                Game.enemies.ReportShot(shot, AttackerKind.Player, 9999);
                yield return new WaitForSeconds(0.4f);
                bool heard = listener.mood != EnemyMood.Patrol;
                float error = Vector3.Distance(listener.interestPoint, shot);
                Expect(pilot, heard == (k == 0 || k == 2), $"tiro a {distance:0} m {(muffled ? "de dentro de casa" : "ao ar livre")}: ouviu={heard} erro do palpite={(heard ? error : 0f):0.0} m sabe onde o jogador esta={listener.target != null}");
                listener.ServerKill();
                if (box == null) continue;
                foreach (StructurePiece piece in box) if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            }
            Close(pilot);
        }

        static StructurePiece Roof(PlayerAgent player, Vector3 position) => Build(player, "piso_pedra", position, YawTo(ahead));

        static IEnumerator Night(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            yield return OpenGround(pilot, 24f);
            Vector3 side = Vector3.Cross(Vector3.up, ahead);
            float yaw = YawTo(ahead);
            Vector3 floor = site + ahead * 8f;
            floor.y += 0.45f;
            const float half = BuildingSystem.halfCell;
            StructurePiece[] hut = { Build(player, "fundacao_madeira", floor, yaw), Build(player, "parede_madeira", floor + ahead * half, yaw), Build(player, "parede_madeira", floor - ahead * half, yaw), Build(player, "parede_madeira", floor + side * half, yaw + 90f), Build(player, "parede_madeira", floor - side * half, yaw + 90f), Build(player, "piso_madeira", floor + Vector3.up * BuildingSystem.storeyHeight, yaw) };
            Place(player, floor, ahead);
            yield return new WaitForSeconds(0.5f);
            Game.enemies.ServerKillAll(site, 200f);
            Game.world.SkipToNight();
            float before = 0f;
            foreach (StructurePiece piece in hut) before += piece.health.Value;
            int most = 0;
            int hostile = 0;
            float nearest = float.MaxValue;
            float end = Time.time + 80f;
            while (Time.time < end)
            {
                yield return new WaitForSeconds(0.25f);
                most = Mathf.Max(most, Game.enemies.roamerCount);
                foreach (Enemy enemy in Game.enemies.active)
                {
                    if (!enemy.isRoamer || !enemy.isAlive) continue;
                    nearest = Mathf.Min(nearest, Vector3.Distance(enemy.transform.position, player.transform.position));
                    if (enemy.target != null) hostile++;
                }
            }
            float after = 0f;
            foreach (StructurePiece piece in hut) if (piece != null) after += piece.health.Value;
            Expect(pilot, most > 0 && hostile == 0 && Mathf.Approximately(before, after), $"80 s parado numa cabana de madeira fechada, de noite: criaturas rondando={most}, mais perto={nearest:0} m, amostras com alvo={hostile}, vida da cabana {before:0} -> {after:0}");
            Place(player, Ground(site), ahead);
            yield return new WaitForSeconds(0.5f);
            if (!player.flashlight.Value) GameInput.SimulatePress(GameButton.Flashlight);
            float started = Time.time;
            float found = -1f;
            yield return Wander(player, site + ahead * 10f, 18f, 60f, () =>
            {
                if (found >= 0f) return;
                foreach (Enemy enemy in Game.enemies.active) if (enemy.isRoamer && enemy.isAlive && enemy.target == player) found = Time.time - started;
            });
            Expect(pilot, found >= 0f, $"andando com lanterna do lado de fora: primeira criatura percebeu o jogador em {found:0} s");
            pilot.Note(NavReport());
            Close(pilot);
        }

        struct View
        {
            public string name;
            public float distance;
            public float angle;
            public int stance;
            public bool night;
            public bool light;
            public bool wall;
            public bool expected;
        }

        static IEnumerator Sight(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            yield return OpenGround(pilot, 42f);
            Game.enemies.ServerKillAll(site, 150f);
            var views = new[]
            {
                new View { name = "dia frente 15 m", distance = 15f, stance = 2, expected = true },
                new View { name = "dia frente 32 m", distance = 32f, stance = 2, expected = true },
                new View { name = "dia frente 40 m", distance = 40f, stance = 2 },
                new View { name = "dia 50 graus 20 m", distance = 20f, angle = 50f, stance = 2, expected = true },
                new View { name = "dia 72 graus 20 m", distance = 20f, angle = 72f, stance = 2 },
                new View { name = "dia pelas costas 6 m", distance = 6f, angle = 180f, stance = 2 },
                new View { name = "dia agachado 19 m", distance = 19f, stance = 1, expected = true },
                new View { name = "dia agachado 27 m", distance = 27f, stance = 1 },
                new View { name = "dia deitado 11 m", distance = 11f, stance = 0, expected = true },
                new View { name = "dia deitado 19 m", distance = 19f, stance = 0 },
                new View { name = "dia parede 10 m", distance = 10f, stance = 2, wall = true },
                new View { name = "noite 11 m", distance = 11f, stance = 2, night = true, expected = true },
                new View { name = "noite 20 m", distance = 20f, stance = 2, night = true },
                new View { name = "noite 20 m com lanterna", distance = 20f, stance = 2, night = true, light = true, expected = true }
            };
            bool night = false;
            foreach (View view in views)
            {
                if (view.night && !night)
                {
                    night = true;
                    Game.world.SkipToNight();
                    yield return new WaitForSeconds(0.5f);
                }
                Vector3 facing = Quaternion.Euler(0f, -view.angle, 0f) * ahead;
                StructurePiece wall = view.wall ? Wall(player, site + ahead * 2f + Vector3.up * -0.1f, YawTo(ahead)) : null;
                Place(player, Ground(site + ahead * view.distance), -ahead);
                yield return SetStance(player, view.stance);
                if (player.flashlight.Value != view.light) GameInput.SimulatePress(GameButton.Flashlight);
                yield return new WaitForSeconds(0.5f);
                Enemy sentry = Sentry("mumia", site, facing);
                float started = Time.time;
                float noticed = -1f;
                while (Time.time - started < 2.6f)
                {
                    if (noticed < 0f && sentry.target != null) noticed = Time.time - started;
                    yield return null;
                }
                Expect(pilot, noticed >= 0f == view.expected, $"{view.name}: viu={noticed >= 0f} esperado={view.expected}{(noticed >= 0f ? $" em {noticed:0.00} s" : string.Empty)}");
                sentry.ServerKill();
                if (wall != null) wall.NetworkObject.Despawn(true);
            }
            Close(pilot);
        }

        static IEnumerator WaitNav(Vector3 position)
        {
            float limit = Time.time + 90f;
            while (Time.time < limit && !(Game.enemies.nav.Ready(position, 0) && Game.enemies.nav.idle)) yield return null;
        }

        static IEnumerator Doors(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            var rooms = new List<PoiLootRoom>();
            var used = new List<Vector3>();
            PoiKind[] kinds = { PoiKind.Military, PoiKind.Military, PoiKind.Town, PoiKind.Town, PoiKind.Village };
            for (int k = 0; k < kinds.Length; k++)
            {
                foreach (PoiLootRoom room in Game.pois.lootRooms)
                {
                    if (room.outdoor || Game.pois.pois[room.poiIndex].kind != kinds[k]) continue;
                    if (Mathf.Abs(room.center.y - Game.terrain.GetHeight(room.center.x, room.center.z)) > 1.2f) continue;
                    if (used.Exists(point => (point - room.center).sqrMagnitude < 144f)) continue;
                    used.Add(room.center);
                    rooms.Add(room);
                    pilot.Note($"sala {room.tag} em {Game.pois.pois[room.poiIndex].name} {room.center:0.0} chao={Game.terrain.GetHeight(room.center.x, room.center.z):0.0}");
                    break;
                }
            }
            foreach (PoiLootRoom room in rooms) yield return Raid(pilot, player, room);
            pilot.Note(NavReport());
            Close(pilot);
        }

        static IEnumerator Coverage(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            EnemyNav nav = Game.enemies.nav;
            int total = 0;
            int bare = 0;
            int closed = 0;
            var spots = new List<Vector3>();
            for (int poi = 0; poi < Game.pois.pois.Count; poi++)
            {
                bool here = false;
                foreach (PoiLootRoom room in Game.pois.lootRooms)
                {
                    if (room.poiIndex != poi || room.outdoor) continue;
                    if (!here)
                    {
                        here = true;
                        Place(player, Ground(Game.pois.pois[poi].position) + Vector3.up * 0.3f, Vector3.forward);
                        yield return new WaitForSeconds(1.2f);
                        yield return WaitNav(player.transform.position);
                    }
                    if ((room.center - player.transform.position).sqrMagnitude > 38f * 38f)
                    {
                        Place(player, room.center + Vector3.up * 0.1f, Vector3.forward);
                        yield return new WaitForSeconds(1.2f);
                        yield return WaitNav(room.center);
                    }
                    total++;
                    string label = $"{Game.pois.pois[poi].name}/{room.tag} {room.center:0.0} meia={room.half:0.0} altura={room.center.y - Game.terrain.GetHeight(room.center.x, room.center.z):0.0}";
                    spots.Clear();
                    int points = 0;
                    Quaternion turn = Quaternion.Euler(0f, room.yaw, 0f);
                    for (float x = -room.half.x + 0.3f; x <= room.half.x - 0.3f; x += 0.5f)
                    {
                        for (float z = -room.half.y + 0.3f; z <= room.half.y - 0.3f; z += 0.5f)
                        {
                            points++;
                            if (nav.Sample(room.center + turn * new Vector3(x, 0f, z), 0.45f, 0, out Vector3 floor)) spots.Add(floor);
                        }
                    }
                    if (spots.Count == 0)
                    {
                        bare++;
                        float roof = Physics.Raycast(room.center + Vector3.up * 0.3f, Vector3.up, out RaycastHit above, 8f, sightMask, QueryTriggerInteraction.Ignore) ? above.distance + 0.3f : -1f;
                        string near = nav.Sample(room.center, 4f, 0, out Vector3 other) ? (other - room.center).ToString("0.0") : "nada";
                        pilot.Note($"SEM MALHA {label} pontos={points} teto={roof:0.0} vizinho={near}");
                        continue;
                    }
                    bool open = false;
                    int starts = 0;
                    int ends = 0;
                    for (int i = 0; i < 16 && !open; i++)
                    {
                        Vector3 candidate = Ground(room.center + Quaternion.Euler(0f, i * 67.5f, 0f) * Vector3.forward * (9f + i));
                        if (!nav.Sample(candidate, 1.2f, 0, out candidate) || Physics.Raycast(candidate + Vector3.up * 0.3f, Vector3.up, 12f, sightMask, QueryTriggerInteraction.Ignore)) continue;
                        starts++;
                        Vector3 goal = spots[(i * 7 + spots.Count / 2) % spots.Count];
                        NavRoute route = nav.FindRoute(candidate, goal, 0, corners, out ends);
                        while (route == NavRoute.Busy)
                        {
                            yield return null;
                            route = nav.FindRoute(candidate, goal, 0, corners, out ends);
                        }
                        open = route == NavRoute.Complete;
                    }
                    if (open) continue;
                    closed++;
                    pilot.Note($"SEM CAMINHO {label} pontos com malha={spots.Count}/{points} partidas={starts} parou em {(ends > 0 ? corners[ends - 1] - room.center : Vector3.zero):0.0}");
                    if (closed <= 6) Explain(pilot, room, closed);
                }
            }
            Expect(pilot, bare == 0 && closed == 0, $"comodos fechados por predio: {total}, sem malha={bare}, sem caminho desde a rua={closed}");
            pilot.Note(NavReport());
            Close(pilot);
        }

        static void Explain(AutoPilot pilot, PoiLootRoom room, int index)
        {
            float best = float.MaxValue;
            PoiDoorway entry = default;
            foreach (PoiDoorway doorway in Game.pois.doorways)
            {
                float gap = (doorway.position - room.center).sqrMagnitude;
                if (doorway.interior || gap >= best) continue;
                best = gap;
                entry = doorway;
            }
            Vector3 outward = entry.rotation * Vector3.forward;
            string text = $"porta {entry.position:0.0} largura={entry.width:0.00} altura={entry.height:0.00} saida={outward:0.00}:";
            for (float along = -1.75f; along <= 1.76f; along += 0.25f)
            {
                Vector3 point = entry.position + outward * along;
                float floor = Physics.Raycast(point + Vector3.up * 1.6f, Vector3.down, out RaycastHit hit, 6f, sightMask, QueryTriggerInteraction.Ignore) ? hit.point.y - entry.position.y : -9f;
                bool mesh = Game.enemies.nav.Sample(point + Vector3.up * floor, 0.2f, 0, out _);
                Collider[] solids = Physics.OverlapCapsule(point + Vector3.up * (floor + 0.8f), point + Vector3.up * (floor + 1.4f), 0.3f, sightMask, QueryTriggerInteraction.Ignore);
                text += $" [{along:0.00} piso={floor:0.00} malha={(mesh ? 1 : 0)}{(solids.Length > 0 ? " " + solids[0].name + "/" + solids[0].transform.parent?.name : string.Empty)}]";
            }
            pilot.Note(text);
            pilot.DroneShot("fechado" + index, entry.position + outward * 5f + Vector3.up * 2.2f + Vector3.Cross(Vector3.up, outward) * 2f, entry.position + Vector3.up * 0.8f, 55f, 300f);
        }

        static IEnumerator Raid(AutoPilot pilot, PlayerAgent player, PoiLootRoom room)
        {
            string label = Game.pois.pois[room.poiIndex].name + "/" + room.tag;
            Place(player, room.center + Vector3.up * 0.1f, Vector3.forward);
            yield return new WaitForSeconds(0.4f);
            yield return WaitNav(room.center);
            Game.enemies.ServerKillAll(room.center, 90f);
            EnemyNav nav = Game.enemies.nav;
            if (nav.Sample(room.center, 3f, 0, out Vector3 stand)) Place(player, stand, Vector3.forward);
            yield return new WaitForSeconds(0.4f);
            Vector3 feet = player.transform.position;
            Vector3 outside = Vector3.zero;
            float longest = 0f;
            int walkable = 0;
            int hidden = 0;
            float shortest = 999f;
            for (int i = 0; i < 24; i++)
            {
                Vector3 candidate = feet + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * (i % 2 == 0 ? 11f : 14f);
                if (!nav.Sample(Ground(candidate), 1.2f, 0, out candidate)) continue;
                if (Mathf.Abs(candidate.y - Game.terrain.GetHeight(candidate.x, candidate.z)) > 0.5f) continue;
                walkable++;
                if (!Physics.Linecast(candidate + Vector3.up * 1.4f, feet + Vector3.up * 1.2f, sightMask, QueryTriggerInteraction.Ignore)) continue;
                hidden++;
                NavRoute route = nav.FindRoute(candidate, feet, 0, corners, out int count);
                while (route == NavRoute.Busy)
                {
                    yield return null;
                    route = nav.FindRoute(candidate, feet, 0, corners, out count);
                }
                float length = 0f;
                for (int c = 1; c < count; c++) length += Vector3.Distance(corners[c - 1], corners[c]);
                if (route == NavRoute.Complete) shortest = Mathf.Min(shortest, length);
                if (route != NavRoute.Complete || length <= longest || length > 48f) continue;
                longest = length;
                outside = candidate;
            }
            if (longest <= 0f)
            {
                Expect(pilot, false, $"{label}: nenhum ponto de partida (pisaveis={walkable} sem visao={hidden} jogador a {feet.y - room.center.y:0.0} m do piso, menor rota completa={shortest:0} m)");
                yield break;
            }
            string soldierId = Game.world.map.militaryEnemies[0];
            Enemy soldier = Game.enemies.ServerSpawn(soldierId, outside, 5f);
            soldier.ServerFace(feet - outside);
            soldier.leashRange = 0f;
            soldier.Investigate(feet, true);
            float started = Time.time;
            float reached = -1f;
            while (Time.time - started < 22f && reached < 0f)
            {
                if (soldier.mood == EnemyMood.Patrol) soldier.Investigate(feet, true);
                if (soldier.shotsFired > 0) reached = Time.time - started;
                yield return null;
            }
            float gap = Vector3.Distance(soldier.transform.position, player.transform.position);
            Expect(pilot, reached >= 0f, $"{label}: soldado de fora ({Vector3.Distance(outside, feet):0} m em linha reta, {longest:0} m de caminho) achou e atirou em {reached:0.0} s, a {gap:0.0} m, humor={soldier.mood}");
            soldier.ServerKill();
            string hunterId = Game.world.map.campEnemies[Game.world.map.campEnemies.Length - 1];
            if (Game.enemies.PrefabFor("mumia") != null) hunterId = "mumia";
            Enemy hunter = Game.enemies.ServerSpawn(hunterId, outside, 5f);
            hunter.ServerHunt(player);
            started = Time.time;
            reached = -1f;
            while (Time.time - started < 22f && reached < 0f)
            {
                if ((hunter.transform.position - player.transform.position).sqrMagnitude < 4.4f && hunter.targetInReach) reached = Time.time - started;
                yield return null;
            }
            Expect(pilot, reached >= 0f, $"{label}: {hunterId} chegou ate o jogador pela porta em {reached:0.0} s (distancia final {Vector3.Distance(hunter.transform.position, player.transform.position):0.0} m, rota={hunter.currentRoute})");
            hunter.ServerKill();
        }

        static string NavReport()
        {
            EnemyNav nav = Game.enemies.nav;
            return $"malha: celulas={nav.cellCount} fontes={nav.sourceCount} montagens={nav.builds} pior coleta={nav.worstCollect:0.00} ms pior disparo={nav.worstStart:0.00} ms (juntar {nav.worstMerge:0.00}) pior montagem em segundo plano={nav.worstBuild * 1000f:0} ms consulta media={nav.averageQuery:0.000} pior={nav.worstQuery:0.00} ms, passos acima de 3 ms={nav.slowSteps}";
        }

        static void CountShot(Enemy shooter, Vector3 muzzle, Vector3 aim)
        {
            totalShots++;
            shotDistance += Vector3.Distance(muzzle, aim);
            if (Physics.Linecast(muzzle, aim, sightMask, QueryTriggerInteraction.Ignore)) blockedShots++;
        }

        static IEnumerator Wander(PlayerAgent player, Vector3 center, float radius, float seconds, System.Action sample)
        {
            EnemyNav nav = Game.enemies.nav;
            float end = Time.time + seconds;
            float nextSample = 0f;
            int count = 0;
            int index = 0;
            float legEnd = 0f;
            float pause = 0f;
            while (Time.time < end)
            {
                Vector3 position = player.transform.position;
                if (index >= count || Time.time > legEnd)
                {
                    Vector2 offset = Random.insideUnitCircle * radius;
                    if (nav.Sample(Ground(center + new Vector3(offset.x, 0f, offset.y)), 3f, 0, out Vector3 goal) && nav.FindRoute(position, goal, 0, corners, out count) == NavRoute.Complete)
                    {
                        index = 1;
                        legEnd = Time.time + 9f;
                        pause = Time.time + Random.Range(0f, 1.6f);
                    }
                    else count = 0;
                }
                if (index < count && Time.time > pause)
                {
                    Vector3 toward = corners[index] - position;
                    toward.y = 0f;
                    if (toward.magnitude < 0.6f) index++;
                    else
                    {
                        Vector3 local = Quaternion.Euler(0f, -player.motor.yaw, 0f) * toward.normalized;
                        wantMove = new Vector2(local.x, local.z);
                    }
                }
                else wantMove = Vector2.zero;
                if (Time.time > nextSample)
                {
                    nextSample = Time.time + 0.25f;
                    sample();
                }
                yield return null;
            }
            wantMove = Vector2.zero;
        }

        static IEnumerator Firefight(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            Game.pois.TryFind(PoiKind.Military, out PoiInfo base_);
            Place(player, Ground(base_.position + new Vector3(3f, 0f, 6f)) + Vector3.up * 0.2f, Vector3.forward);
            yield return WaitNav(base_.position);
            if (Game.enemies.nav.Sample(player.transform.position, 6f, 0, out Vector3 spot)) Place(player, spot, Vector3.forward);
            var troop = new List<Enemy>();
            foreach (Enemy enemy in Game.enemies.active)
            {
                if ((enemy.transform.position - base_.position).sqrMagnitude < 45f * 45f) troop.Add(enemy);
            }
            foreach (Enemy enemy in troop) enemy.health.Value = enemy.healthMax.Value = 5000f;
            Game.enemies.enemyShot += CountShot;
            Game.enemies.nav.ResetStats();
            int samples = 0;
            int fighting = 0;
            int searching = 0;
            int stacked = 0;
            int covered = 0;
            float worstStuck = 0f;
            float stuckTotal = 0f;
            int stuckNotes = 0;
            yield return Wander(player, base_.position, 24f, 60f, () =>
            {
                for (int i = 0; i < troop.Count; i++)
                {
                    if (troop[i] == null || !troop[i].isAlive) continue;
                    samples++;
                    if (troop[i].target != null) fighting++;
                    if (troop[i].mood == EnemyMood.Search || troop[i].mood == EnemyMood.Suspicious) searching++;
                    if (troop[i].inCover) covered++;
                    worstStuck = Mathf.Max(worstStuck, troop[i].stuckSeconds);
                    if (troop[i].stuckSeconds > 1f && Game.enemies.nav.idle)
                    {
                        stuckTotal += 0.25f;
                        if (stuckNotes++ < 12) pilot.Note($"travado em {troop[i].transform.position - base_.position:0.0} {troop[i].Describe()}");
                    }
                    for (int k = i + 1; k < troop.Count; k++)
                    {
                        if (troop[k] != null && troop[k].isAlive && (troop[k].transform.position - troop[i].transform.position).sqrMagnitude < 1f) stacked++;
                    }
                }
            });
            Game.enemies.enemyShot -= CountShot;
            Expect(pilot, totalShots > 20 && blockedShots == 0, $"60 s de luta na base com {troop.Count} soldados: tiros={totalShots}, contra parede={blockedShots}, distancia media={shotDistance / Mathf.Max(1, totalShots):0.0} m");
            Expect(pilot, stuckTotal < troop.Count * 60f * 0.02f, $"tempo empurrando parede: {stuckTotal:0.0} s de {troop.Count * 60} s de soldado (pior sequencia {worstStuck:0.0} s)");
            Expect(pilot, stacked < samples * 0.05f, $"amostras={samples} em combate={fighting * 100 / Mathf.Max(1, samples)}% procurando={searching * 100 / Mathf.Max(1, samples)}% em cobertura={covered * 100 / Mathf.Max(1, samples)}% empilhados={stacked * 100f / Mathf.Max(1, samples):0.0}%");
            pilot.Note(NavReport());
            Close(pilot);
        }

        static IEnumerator Load(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            Game.pois.TryFind(PoiKind.Military, out PoiInfo base_);
            Place(player, Ground(base_.position + new Vector3(3f, 0f, 6f)) + Vector3.up * 0.2f, Vector3.forward);
            yield return WaitNav(base_.position);
            string[] pool = { Game.world.map.militaryEnemies[0], Game.world.map.campEnemies[0], Game.world.map.campEnemies[1], Game.world.map.campEnemies[2] };
            int guard = 0;
            while (Awake() < 45 && guard++ < 400)
            {
                yield return null;
                Vector2 offset = Random.insideUnitCircle * 34f;
                if (Game.enemies.nav.Sample(Ground(base_.position + new Vector3(offset.x, 0f, offset.y)), 3f, 0, out Vector3 point)) Game.enemies.ServerSpawn(pool[guard % pool.Length], point, 40f);
            }
            yield return new WaitForSeconds(3f);
            Game.enemies.nav.ResetStats();
            float total = 0f;
            float worst = 0f;
            float worstFrame = 0f;
            int frames = 0;
            int slow = 0;
            Enemy.serverMilliseconds = 0f;
            yield return Wander(player, base_.position, 22f, 30f, () => { });
            float end = Time.time + 20f;
            while (Time.time < end)
            {
                Enemy.serverMilliseconds = 0f;
                yield return null;
                if (Enemy.serverMilliseconds > 4f) slow++;
                total += Enemy.serverMilliseconds;
                worst = Mathf.Max(worst, Enemy.serverMilliseconds);
                worstFrame = Mathf.Max(worstFrame, Time.unscaledDeltaTime);
                frames++;
            }
            Expect(pilot, total / frames < 3f, $"servidor com {Awake()} inimigos acordados: media={total / frames:0.00} ms por quadro, pior={worst:0.00} ms, quadros acima de 4 ms={slow}, pior quadro={worstFrame * 1000f:0.0} ms, quadros={frames}");
            pilot.Note(NavReport());
            Close(pilot);
        }

        static int Awake()
        {
            int count = 0;
            foreach (Enemy enemy in Game.enemies.active) if (enemy.isAlive && enemy.isAwake) count++;
            return count;
        }

        static List<Enemy> Officers()
        {
            var list = new List<Enemy>();
            foreach (Enemy enemy in Game.enemies.active) if (enemy.isPolice && enemy.isAlive) list.Add(enemy);
            return list;
        }

        static IEnumerator Beat(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            Game.pois.TryFind(PoiKind.Town, out PoiInfo town);
            Place(player, Ground(town.position) + Vector3.up * 0.4f, Vector3.forward);
            yield return WaitNav(town.position);
            yield return new WaitForSeconds(3f);
            List<Enemy> officers = Officers();
            PolicePatrol patrol = Object.FindAnyObjectByType<PolicePatrol>();
            Expect(pilot, officers.Count >= 6 && patrol != null, $"policiais na cidade={officers.Count} pontos de ronda={(patrol != null ? patrol.nodeCount : 0)} salas de delegacia={(patrol != null ? patrol.postCount : 0)}");
            if (patrol == null)
            {
                Close(pilot);
                yield break;
            }
            var traveled = new float[officers.Count];
            var last = new Vector3[officers.Count];
            for (int i = 0; i < last.Length; i++) last[i] = officers[i].transform.position;
            int near = 0;
            int paired = 0;
            int walking = 0;
            int samples = 0;
            int pairs = 0;
            float stuck = 0f;
            float end = Time.time + 45f;
            while (Time.time < end)
            {
                yield return new WaitForSeconds(0.5f);
                for (int i = 0; i < officers.Count; i++)
                {
                    if (officers[i] == null || !officers[i].isAlive) continue;
                    Vector3 position = officers[i].transform.position;
                    traveled[i] += Vector3.Distance(position, last[i]);
                    last[i] = position;
                    stuck = Mathf.Max(stuck, officers[i].stuckSeconds);
                    if (!officers[i].walksBeat) continue;
                    samples++;
                    if (NearSidewalk(patrol, position)) near++;
                    if (officers[i].patrolLeader == null) continue;
                    pairs++;
                    if ((officers[i].patrolLeader.transform.position - position).sqrMagnitude < 9f) paired++;
                }
            }
            for (int i = 0; i < officers.Count; i++)
            {
                if (officers[i] == null || !officers[i].walksBeat) continue;
                walking++;
                Expect(pilot, traveled[i] > 20f, $"policial {i} andou {traveled[i]:0} m em 45 s");
            }
            Expect(pilot, near > samples * 0.8f, $"na calcada: {near * 100 / Mathf.Max(1, samples)}% das {samples} amostras de {walking} policiais, pior travada={stuck:0.0} s");
            Expect(pilot, paired > pairs * 0.8f, $"duplas juntas (ate 3 m): {paired * 100 / Mathf.Max(1, pairs)}%");
            Expect(pilot, PoliceWatch.wantedCount == 0 && officers.TrueForAll(officer => officer.target == null), "ninguem procurado e nenhum policial com alvo");
            var guns = new Dictionary<string, int>();
            int before = WorldItem.all.Count;
            var seen = new HashSet<WorldItem>(WorldItem.all);
            int killed = 0;
            for (int round = 0; round < 6; round++)
            {
                for (int i = 0; i < 20; i++)
                {
                    Enemy officer = Game.enemies.ServerSpawn(PolicePatrol.officerId, Ground(town.position + new Vector3(i % 5 * 3f - 6f, 0f, i / 5 * 3f - 6f)), 1f);
                    if (officer == null) continue;
                    officer.ServerKill();
                    killed++;
                }
                yield return null;
                foreach (WorldItem item in new List<WorldItem>(WorldItem.all))
                {
                    if (!seen.Add(item) || item.definition == null) continue;
                    string id = item.definition.id;
                    guns.TryGetValue(id, out int count);
                    guns[id] = count + 1;
                }
                foreach (WorldItem item in new List<WorldItem>(WorldItem.all)) if (item != null && item.IsSpawned) item.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(1.8f);
            }
            int weapons = 0;
            var text = new System.Text.StringBuilder();
            foreach (KeyValuePair<string, int> pair in guns)
            {
                ItemDefinition item = Game.items.Find(pair.Key);
                if (item.weapon != null && item.weapon.isGun) weapons += pair.Value;
                text.Append(pair.Key).Append('=').Append(pair.Value).Append(' ');
            }
            Expect(pilot, weapons > killed * 0.25f && weapons < killed * 0.46f, $"{killed} policiais mortos largaram {weapons} armas ({weapons * 100f / killed:0}%): {text}");
            Close(pilot);
        }

        static bool NearSidewalk(PolicePatrol patrol, Vector3 position)
        {
            for (int i = 0; i < patrol.nodeCount; i++)
            {
                Vector3 offset = patrol.Node(i) - position;
                offset.y = 0f;
                if (offset.sqrMagnitude < 5.2f * 5.2f) return true;
            }
            return false;
        }

        static bool ClearSpot(Vector3 from, float distance, out Vector3 spot)
        {
            for (int i = 0; i < 24; i++)
            {
                Vector3 candidate = from + Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * distance;
                if (!Game.enemies.nav.Sample(candidate, 1.5f, 0, out spot)) continue;
                if (!Physics.Linecast(from + Vector3.up * 1.5f, spot + Vector3.up * 1.2f, sightMask, QueryTriggerInteraction.Ignore)) return true;
            }
            spot = from;
            return false;
        }

        static void Hit(PlayerAgent attacker, PlayerAgent victim)
        {
            Vector3 direction = (victim.transform.position - attacker.transform.position).normalized;
            bool shielded = victim.vitals.godMode;
            victim.vitals.godMode = false;
            DamageSystem.Apply(victim.vitals, new DamageInfo(6f, victim.transform.position + Vector3.up, direction, DamageSource.Bullet).WithAttacker(AttackerKind.Player, attacker.OwnerClientId, 0));
            victim.vitals.godMode = shielded;
        }

        static IEnumerator Police(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 60f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            if (Game.players.Count < 2)
            {
                Expect(pilot, false, "cliente nao entrou");
                Close(pilot);
                yield break;
            }
            yield return new WaitForSeconds(4f);
            PlayerAgent guest = Game.players[0] == player ? Game.players[1] : Game.players[0];
            ulong host = player.OwnerClientId;
            ulong client = guest.OwnerClientId;
            player.vitals.godMode = false;
            player.vitals.ServerHeal(500f);
            Game.world.SetPvp(true);
            Game.pois.TryFind(PoiKind.Town, out PoiInfo town);
            Place(player, Ground(town.position) + Vector3.up * 0.4f, Vector3.forward);
            yield return WaitNav(town.position);
            yield return new WaitForSeconds(1f);
            List<Enemy> officers = Officers();
            Enemy officer = officers.Find(candidate => candidate.walksBeat && candidate.patrolLeader == null);
            officer.health.Value = officer.healthMax.Value = 4000f;
            ClearSpot(officer.transform.position, 5f, out Vector3 near);
            Place(player, near, officer.transform.position - near);
            ClearSpot(near, 3f, out Vector3 beside);
            Place(guest, beside, near - beside);
            float health = player.vitals.health.Value;
            yield return new WaitForSeconds(7f);
            Expect(pilot, officer.target == null && PoliceWatch.wantedCount == 0 && player.vitals.health.Value >= health - 0.5f, $"neutro: 7 s a {Vector3.Distance(officer.transform.position, player.transform.position):0} m do policial sem ser atacado (alvo={(officer.target != null)})");
            Game.enemies.ReportShot(player.eyePosition, AttackerKind.Player, host);
            yield return new WaitForSeconds(0.5f);
            int curious = Officers().FindAll(candidate => candidate.mood == EnemyMood.Suspicious).Count;
            Expect(pilot, curious > 0 && Officers().TrueForAll(candidate => candidate.isBystander), $"tiro do jogador na cidade: {curious} policiais foram olhar e nenhum virou alvo automatico");
            for (int i = 0; i < 4; i++)
            {
                DamageSystem.Apply(officer, new DamageInfo(3f, officer.center, Vector3.up, DamageSource.Fire).WithAttacker(AttackerKind.Player, host, 0));
                DamageSystem.Apply(officer, new DamageInfo(3f, officer.center, Vector3.up, DamageSource.Explosion) { indirect = true }.WithAttacker(AttackerKind.Player, host, 0));
                yield return new WaitForSeconds(0.4f);
            }
            Expect(pilot, officer.health.Value < officer.healthMax.Value - 20f && !PoliceWatch.IsWanted(host) && officer.target == null, $"policial pisou no fogo do jogador: vida={officer.health.Value:0} procurado={PoliceWatch.IsWanted(host)} alvo={officer.target != null}");
            Place(player, Ground(town.position + new Vector3(170f, 0f, 0f) * Mathf.Sign(-town.position.x)), Vector3.forward);
            Vector3 far = player.transform.position;
            yield return new WaitForSeconds(0.5f);
            Place(guest, player.transform.position + Vector3.right * 2f, Vector3.left);
            yield return new WaitForSeconds(0.8f);
            Hit(player, guest);
            yield return new WaitForSeconds(0.3f);
            Expect(pilot, !PoliceWatch.IsWanted(host), $"briga a {Vector3.Distance(player.transform.position, town.position):0} m da cidade, sem policial vendo: procurado={PoliceWatch.IsWanted(host)}");
            yield return new WaitForSeconds(0.5f);
            for (float waited = 0f; waited < 46f; waited += 1f) yield return new WaitForSeconds(1f);
            officer = Officers().Find(candidate => candidate.walksBeat && candidate.patrolLeader == null);
            ClearSpot(officer.transform.position + officer.transform.forward * 3f, 5f, out near);
            Place(player, near, officer.transform.position - near);
            ClearSpot(near, 3f, out beside);
            Place(guest, beside, near - beside);
            yield return new WaitForSeconds(1.2f);
            Vector3 look = near - officer.transform.position;
            officer.ServerFace(look);
            Hit(guest, player);
            Hit(player, guest);
            yield return new WaitForSeconds(0.2f);
            Expect(pilot, PoliceWatch.IsWanted(client) && !PoliceWatch.IsWanted(host), $"legitima defesa: quem atacou primeiro procurado={PoliceWatch.IsWanted(client)}, quem revidou procurado={PoliceWatch.IsWanted(host)}");
            float start = Time.time;
            bool engaged = false;
            while (Time.time - start < 12f && !engaged)
            {
                engaged = Officers().Exists(candidate => candidate.target == guest && candidate.shotsFired > 0);
                yield return null;
            }
            Expect(pilot, engaged && !Officers().Exists(candidate => candidate.target == player), $"protetores: policia atirou no agressor em {Time.time - start:0.0} s e nao mira na vitima");
            Expect(pilot, player.isAlive && player.vitals.health.Value > 60f, $"vitima ao lado do agressor segue viva: vida={player.vitals.health.Value:0}");
            player.vitals.godMode = true;
            guest.vitals.ApplyDamage(new DamageInfo(9999f, guest.transform.position, Vector3.down, DamageSource.Debug));
            yield return new WaitForSeconds(1f);
            Expect(pilot, !PoliceWatch.IsWanted(client) && !Officers().Exists(candidate => candidate.target != null), $"agressor morto: procurado={PoliceWatch.IsWanted(client)}, policiais acalmados={!Officers().Exists(candidate => candidate.target != null)}");
            officer = Officers().Find(candidate => candidate.walksBeat);
            ClearSpot(officer.transform.position, 7f, out near);
            string pest = Game.world.map.campEnemies[0];
            Enemy monster = Game.enemies.ServerSpawn(pest, near, 1f);
            start = Time.time;
            bool exposed = false;
            while (monster != null && monster.isAlive && Time.time - start < 20f)
            {
                exposed |= Officers().Exists(candidate => candidate.rival != null && !candidate.isBystander);
                yield return null;
            }
            Expect(pilot, !exposed, $"policial lutando com monstro continua fora da mira automatica: {!exposed}");
            Expect(pilot, monster == null || !monster.isAlive, $"monstro ({pest}) na cidade morto pela policia em {Time.time - start:0.0} s (jogador vivo={player.isAlive} vida={player.vitals.health.Value:0})");
            ClearSpot(officer.transform.position, 9f, out near);
            Place(player, near, officer.transform.position - near);
            yield return new WaitForSeconds(0.6f);
            DamageSystem.Apply(officer, new DamageInfo(5f, officer.center, (officer.transform.position - near).normalized, DamageSource.Bullet).WithAttacker(AttackerKind.Player, host, 0));
            yield return new WaitForSeconds(6f);
            int joined = Officers().FindAll(candidate => candidate.target == player || candidate.mood == EnemyMood.Suspicious || candidate.mood == EnemyMood.Search).Count;
            Expect(pilot, PoliceWatch.IsWanted(host) && joined >= 1, $"atacou policial: procurado={PoliceWatch.IsWanted(host)}, policiais envolvidos={joined}");
            float hidden = Time.time;
            Place(player, far, Vector3.forward);
            yield return new WaitForSeconds(1f);
            while (PoliceWatch.IsWanted(host) && Time.time - hidden < 110f) yield return null;
            float calm = Time.time - hidden;
            Expect(pilot, calm > 80f && calm < 100f, $"policia desistiu depois de {calm:0} s sem ver o agressor");
            Close(pilot);
        }

        static IEnumerator Portraits(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(1f);
            Game.pois.TryFind(PoiKind.Town, out PoiInfo town);
            Place(player, Ground(town.position) + Vector3.up * 0.4f, Vector3.forward);
            yield return WaitNav(town.position);
            yield return new WaitForSeconds(2f);
            List<Enemy> officers = Officers();
            for (int i = 0; i < officers.Count; i++)
            {
                Transform body = officers[i].transform;
                Vector3 chest = body.position + Vector3.up * 1.15f;
                Vector3 eye = chest + body.forward * 2.3f + body.right * (i % 2 == 0 ? 0.9f : -0.9f) + Vector3.up * 0.35f;
                pilot.DroneShot("p" + i + "_frente", eye, chest, 42f, 400f);
                if (i > 3) continue;
                pilot.DroneShot("p" + i + "_costas", chest - body.forward * 2.3f + body.right * 1.1f + Vector3.up * 0.3f, chest, 42f, 400f);
                pilot.DroneShot("p" + i + "_rosto", chest + body.forward * 0.95f + body.right * 0.25f + Vector3.up * 0.55f, chest + Vector3.up * 0.42f, 40f, 400f);
            }
            for (int k = 0; k < 5; k++)
            {
                yield return new WaitForSeconds(4f);
                Enemy leader = officers.Find(candidate => candidate.walksBeat && candidate.patrolLeader == null && officers.IndexOf(candidate) >= k % officers.Count) ?? officers[0];
                Transform body = leader.transform;
                pilot.DroneShot("ronda" + k, body.position + body.forward * 6.5f - body.right * 3.2f + Vector3.up * 2.4f, body.position + Vector3.up * 1f, 55f, 600f);
            }
            pilot.DroneShot("cidade", town.position + new Vector3(-26f, 24f, -30f), town.position, 60f, 900f);
            Game.world.SkipToNight();
            yield return new WaitForSeconds(4f);
            Enemy walker = officers.Find(candidate => candidate.walksBeat) ?? officers[0];
            pilot.DroneShot("noite", walker.transform.position + walker.transform.forward * 4.5f + Vector3.up * 1.9f, walker.transform.position + Vector3.up * 1f, 55f, 600f);
            Close(pilot);
        }
    }
}
