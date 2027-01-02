using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FamilyHunt
    {
        public const int highest = 4;
        public const float longestWait = 600f;
        public const float sirenSeconds = 26f;
        const float step = 0.25f;
        const float searchSeconds = 70f;
        const float hideSeconds = 40f;
        const float slipSeconds = 8f;
        const float sirenGap = 8f;
        const float nearDistance = 46f;
        const float farDistance = 76f;
        const float keepAway = 38f;
        const float roadReach = 45f;
        const float wildPace = 0.8f;
        const float reinforceAfter = 35f;
        const float vehicleSight = 10f;
        const float noticePause = 180f;

        static float timer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetSession() => timer = 0f;

        public static void Tick(float dt)
        {
            timer += dt;
            if (timer < step) return;
            float elapsed = Mathf.Min(timer, 1f);
            timer = 0f;
            if (!Game.worldReady || Game.terrain == null || !Game.terrain.isGenerated) return;
            FamilyJobs.ServerTick(elapsed);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isIdentified) continue;
                Greet(player);
                MafiaRules.ServerTickCover(player, player.family, elapsed);
                Step(player, player.family, elapsed);
                player.ServerTickFamily(elapsed);
            }
        }

        static void Greet(PlayerAgent player)
        {
            FamilyRecord record = player.family;
            bool suit = MafiaRules.FullSuit(player);
            if (suit == record.dressed) return;
            record.dressed = suit;
            if (!suit || Time.time - record.dressedNotice < noticePause) return;
            record.dressedNotice = Time.time;
            MafiaRules.Tell(player, "Traje completo da Família: matar jogador não tira reputação e os capangas confiam em você. A polícia não.", UiTheme.accent);
        }

        public static float RollWait(int level) => Random.Range(420f - 15f * level, 500f - 25f * level);

        public static bool Marked(PlayerAgent player) => MafiaRules.FullSuit(player) || player.family.package != 0;

        static void Step(PlayerAgent player, FamilyRecord record, float dt)
        {
            if (!player.isAlive)
            {
                if (record.phase != HuntPhase.Calm) Finish(player, record, -1, null, UiTheme.text);
                return;
            }
            switch (record.phase)
            {
                case HuntPhase.Calm:
                    Wait(player, record, dt);
                    break;
                case HuntPhase.Siren:
                    Approach(player, record, dt);
                    break;
                case HuntPhase.Search:
                    Search(player, record, dt);
                    break;
                case HuntPhase.Chase:
                    Chase(player, record, dt);
                    break;
            }
        }

        static void Wait(PlayerAgent player, FamilyRecord record, float dt)
        {
            bool suit = MafiaRules.FullSuit(player);
            if (suit)
            {
                if (record.wait <= 0f) record.wait = RollWait(record.level);
                record.wait = Mathf.Max(0.01f, record.wait - dt * (Crowded(player.transform.position) ? 1f : wildPace));
            }
            if (record.package != 0 && record.call > 0f) record.call = Mathf.Max(0f, record.call - dt);
            bool called = record.package != 0 && record.call == 0f;
            if (!called && (!suit || record.wait > 0.02f)) return;
            if (PoliceWatch.IsWanted(player.OwnerClientId) || Busy(player) || Shielded(player) || !FindSpot(player, out Vector3 spot))
            {
                if (called) record.call = 5f;
                else record.wait = 5f;
                return;
            }
            record.call = -1f;
            record.spot = spot;
            record.phase = HuntPhase.Siren;
            record.clock = sirenSeconds;
            record.sirenTimer = 0f;
            MafiaRules.Tell(player, called && !suit ? "Alguém contou do pacote. Sirene ao longe: saia de vista." : "Sirene ao longe. Suma de vista ou troque de roupa.", UiTheme.accent);
        }

        static void Approach(PlayerAgent player, FamilyRecord record, float dt)
        {
            if (!Marked(player))
            {
                Finish(player, record, -1, "Com outra roupa, a viatura passou direto.", UiTheme.good);
                return;
            }
            if (Shielded(player))
            {
                Finish(player, record, -1, "A sirene passou direto. Ninguém viu você.", UiTheme.good);
                return;
            }
            record.clock -= dt;
            record.sirenTimer -= dt;
            if (record.sirenTimer <= 0f)
            {
                record.sirenTimer = sirenGap;
                Vector3 way = record.spot - player.transform.position;
                way.y = 0f;
                float near = 1f - Mathf.Clamp01(record.clock / sirenSeconds);
                player.ServerSiren(player.transform.position + way.normalized * Mathf.Lerp(230f, 80f, near) + Vector3.up * 3f, Mathf.Lerp(0.55f, 1f, near));
            }
            if (record.clock > 0f) return;
            if ((record.spot - player.transform.position).sqrMagnitude > farDistance * farDistance * 1.7f || NearAnyPlayer(record.spot)) FindSpot(player, out record.spot);
            Deploy(player, record);
        }

        static void Deploy(PlayerAgent player, FamilyRecord record)
        {
            record.squad.Clear();
            Send(player, record, record.level + 1);
            if (record.squad.Count == 0)
            {
                Finish(player, record, 0, "A patrulha errou o caminho.", UiTheme.good);
                return;
            }
            record.phase = HuntPhase.Search;
            record.clock = searchSeconds;
            record.hints = 5;
            record.hintTimer = 0f;
            record.spotted = 0f;
            record.engaged = 0f;
            record.reinforced = false;
        }

        static void Send(PlayerAgent player, FamilyRecord record, int count)
        {
            if (Game.enemies.PrefabFor(PolicePatrol.officerId) == null) return;
            for (int i = 0; i < count; i++)
            {
                Vector2 offset = Random.insideUnitCircle * 2.6f;
                Enemy officer = Game.enemies.ServerSpawn(PolicePatrol.officerId, record.spot + new Vector3(offset.x, 0f, offset.y), 1f + 0.12f * (record.level - 1));
                if (officer == null) continue;
                officer.ServerFace(player.transform.position - officer.transform.position);
                officer.ServerSearch(Guess(player, 14f));
                record.squad.Add(officer);
            }
        }

        static Vector3 Guess(PlayerAgent player, float blur)
        {
            Vector2 offset = Random.insideUnitCircle * blur;
            Vector3 point = player.transform.position + new Vector3(offset.x, 0f, offset.y);
            if (!Game.terrain.hasCeiling) point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static void Search(PlayerAgent player, FamilyRecord record, float dt)
        {
            Prune(record);
            if (PoliceWatch.IsWanted(player.OwnerClientId))
            {
                record.phase = HuntPhase.Chase;
                record.engaged = 0f;
                return;
            }
            if (record.squad.Count == 0)
            {
                Beaten(player, record);
                return;
            }
            record.clock -= dt;
            record.hintTimer -= dt;
            if (record.hints > 0 && record.hintTimer <= 0f)
            {
                record.hintTimer = 13f;
                record.hints--;
                for (int i = 0; i < record.squad.Count; i++) record.squad[i].ServerSearch(Guess(player, 9f + i * 3f));
            }
            Enemy witness = Marked(player) ? WitnessOf(player, record.squad) : null;
            record.spotted = witness != null ? record.spotted + dt : Mathf.Max(0f, record.spotted - dt * 0.5f);
            if (record.spotted >= 0.75f)
            {
                PoliceWatch.Recognize(player, witness, MafiaRules.FullSuit(player) ? "A polícia reconheceu o terno. Corra ou resista!" : "A polícia viu o pacote. Corra ou resista!");
                record.phase = HuntPhase.Chase;
                record.engaged = 0f;
                return;
            }
            if (record.clock <= 0f) Finish(player, record, -1, "Você despistou a patrulha.", UiTheme.good);
        }

        static Enemy WitnessOf(PlayerAgent player, IReadOnlyList<Enemy> officers)
        {
            PlayerTrace trace = Game.enemies.TraceOf(player);
            float reach = player.seat != null && player.seat.isSeated ? vehicleSight : float.MaxValue;
            for (int i = 0; i < officers.Count; i++)
            {
                Enemy officer = officers[i];
                if (officer == null || !officer.isPolice || !officer.isAlive || officer.isDismissed) continue;
                float distance = Vector3.Distance(officer.transform.position, player.transform.position);
                if (distance <= reach && officer.Sees(player, trace, distance, false)) return officer;
            }
            return null;
        }

        public static Enemy PackageWitness(PlayerAgent player) => WitnessOf(player, Game.enemies.active);

        static void Chase(PlayerAgent player, FamilyRecord record, float dt)
        {
            Prune(record);
            record.engaged += dt;
            if (record.squad.Count == 0)
            {
                Beaten(player, record);
                return;
            }
            if (!PoliceWatch.IsWanted(player.OwnerClientId))
            {
                Finish(player, record, -1, null, UiTheme.good);
                return;
            }
            float unseen = PoliceWatch.Unseen(player.OwnerClientId);
            bool changed = !Marked(player);
            if (unseen >= hideSeconds || unseen >= slipSeconds && (changed || Shielded(player)))
            {
                PoliceWatch.Forgive(player.OwnerClientId);
                Finish(player, record, -1, changed ? "Com outra roupa, a polícia perdeu você." : "Você despistou a polícia.", UiTheme.good);
                return;
            }
            if (record.reinforced || record.level < 3 || record.engaged < reinforceAfter || unseen > 6f || !FindSpot(player, out record.spot)) return;
            record.reinforced = true;
            Send(player, record, 2);
            Vector3 way = record.spot - player.transform.position;
            player.ServerSiren(player.transform.position + way.normalized * 90f + Vector3.up * 3f, 1f);
            MafiaRules.Tell(player, "Chegou reforço da polícia.", UiTheme.bad);
        }

        static void Beaten(PlayerAgent player, FamilyRecord record)
        {
            bool top = record.level >= highest;
            Finish(player, record, 1, top ? "A patrulha caiu de novo. Mais que isso eles não têm para mandar." : "A patrulha caiu. Da próxima vez vem mais gente.", UiTheme.accent);
        }

        static void Finish(PlayerAgent player, FamilyRecord record, int change, string text, Color color)
        {
            for (int i = 0; i < record.squad.Count; i++)
            {
                Enemy officer = record.squad[i];
                if (officer == null || !officer.IsSpawned || !officer.isAlive) continue;
                officer.ServerCalm();
                officer.ServerDismiss();
            }
            record.squad.Clear();
            record.phase = HuntPhase.Calm;
            record.level = Mathf.Clamp(record.level + change, 1, highest);
            record.wait = RollWait(record.level);
            record.spotted = 0f;
            if (text != null) MafiaRules.Tell(player, text, color);
        }

        public static void Clear(PlayerAgent player)
        {
            FamilyRecord record = player.family;
            if (record.phase != HuntPhase.Calm) Finish(player, record, 0, null, UiTheme.text);
        }

        static void Prune(FamilyRecord record)
        {
            for (int i = record.squad.Count - 1; i >= 0; i--)
            {
                Enemy officer = record.squad[i];
                if (officer == null || !officer.IsSpawned || !officer.isAlive) record.squad.RemoveAt(i);
            }
        }

        static bool Crowded(Vector3 point) => Game.terrain.roadMap != null && Game.terrain.roadMap.Near(point.x, point.z, roadReach) || Game.pois != null && Game.pois.IsInsidePoi(point, 20f);

        static bool Busy(PlayerAgent player)
        {
            if (player.vitals != null && player.vitals.isProtected || BossBase.IsFighting(player)) return true;
            if (player.motor != null && player.motor.isSwimming) return true;
            Vehicle ride = player.seat != null && player.seat.isSeated ? player.seat.vehicle : null;
            return ride != null && ride.isAircraft;
        }

        public static bool Shielded(PlayerAgent player)
        {
            Vector3 point = player.transform.position;
            TerrainGenerator terrain = Game.terrain;
            if (terrain.IsInsideCave(point) || Deadzone.Contains(point, 40f)) return true;
            if (Game.pois != null && Game.pois.IsSafeZone(point) || MafiaRules.InEstate(point)) return true;
            if (!terrain.hasCeiling && terrain.SurfaceHeight(point.x, point.z) - point.y > 2.4f) return true;
            return InClosedBase(point);
        }

        public static bool InClosedBase(Vector3 point)
        {
            if (Game.building == null || !Game.building.IsBuiltNear(point, 6f)) return false;
            Vector3 chest = point + Vector3.up * 1.1f;
            if (!Physics.Raycast(chest, Vector3.up, 12f, Layers.structureMask, QueryTriggerInteraction.Ignore)) return false;
            const int mask = Layers.structureMask | Layers.worldMask | Layers.defaultMask;
            for (int i = 0; i < 16; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward;
                if (!Physics.Raycast(chest, way, out RaycastHit hit, 14f, mask, QueryTriggerInteraction.Ignore) || hit.collider.gameObject.layer != Layers.structure && hit.distance > 3f) return false;
            }
            return true;
        }

        static bool FindSpot(PlayerAgent player, out Vector3 spot)
        {
            Vector3 around = player.transform.position;
            spot = around + Vector3.forward * farDistance;
            TerrainGenerator terrain = Game.terrain;
            PlayerTrace trace = Game.enemies.TraceOf(player);
            Vector3 motion = trace != null ? trace.velocity : Vector3.zero;
            motion.y = 0f;
            if (motion.magnitude > 8f) around += Vector3.ClampMagnitude(motion * 3f, 70f);
            float best = float.MaxValue;
            for (int attempt = 0; attempt < 22; attempt++)
            {
                if (!terrain.TrySpawnPoint(around, nearDistance, farDistance, out Vector3 point)) continue;
                if (terrain.hasCeiling && Mathf.Abs(point.y - around.y) > 9f || NearAnyPlayer(point)) continue;
                if (Game.pois != null && Game.pois.IsSafeZone(point) || Deadzone.Contains(point, EnemyManager.zoneClearance + 3.5f) || MafiaRules.InEstate(point)) continue;
                if (Game.building != null && Game.building.IsBuiltNear(point, 6f)) continue;
                float road = terrain.roadMap != null ? Mathf.Min(60f, Mathf.Max(0f, terrain.roadMap.Edge(point.x, point.z))) : 60f;
                bool open = !Physics.Linecast(player.eyePosition, point + Vector3.up * 1.4f, Layers.worldMask | Layers.structureMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
                float cost = road + (open ? 40f : 0f) + Random.Range(0f, 12f);
                if (cost >= best) continue;
                best = cost;
                spot = point;
            }
            return best < float.MaxValue;
        }

        static bool NearAnyPlayer(Vector3 point)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.isAlive && (player.transform.position - point).sqrMagnitude < keepAway * keepAway) return true;
            }
            return false;
        }
    }
}
