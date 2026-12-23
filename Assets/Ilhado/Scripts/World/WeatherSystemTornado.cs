using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class WeatherSystem
    {
        const float grabInterval = 0.2f;
        const float fellReach = 17f;
        const float breakReach = 26f;
        const float breakShare = 0.036f;
        const float breakFloor = 0.35f;
        const float bruiseReach = 30f;
        const float bruiseFloor = 9f;
        const float safeMargin = 105f;

        [NonSerialized] public NetworkVariable<TornadoNow> route = new NetworkVariable<TornadoNow>();

        readonly List<BurnPlant> crownsNear = new List<BurnPlant>();
        readonly List<StructurePiece> battered = new List<StructurePiece>();
        readonly List<Vector4> safeSpots = new List<Vector4>();
        readonly Dictionary<ulong, float> tossedAt = new Dictionary<ulong, float>();
        float grabTimer;
        float bruiseTimer;
        float breakTimer;
        float itemTimer;

        public int felledCount { get; private set; }
        public int tossedCount { get; private set; }

        void TickTornado(float dt)
        {
            WeatherNow current = now.Value;
            if (current.kind != WeatherKind.Tornado || !isLive || route.Value.start != current.start || Game.terrain == null || !Game.terrain.isGenerated)
            {
                if (Tornado.isLive) Tornado.Clear();
                return;
            }
            TornadoNow plan = route.Value;
            float seconds = Mathf.Max(0f, age);
            Vector2 spot = TornadoPlan.At(plan, seconds);
            Vector2 ahead = TornadoPlan.At(plan, seconds + 0.5f);
            float sea = Game.terrain.seaLevel;
            float ground = Game.terrain.GetHeight(spot.x, spot.y);
            float height = Mathf.Max(ground, sea);
            var foot = new Vector3(spot.x, height, spot.y);
            if (Tornado.isLive) foot.y = Mathf.Lerp(Tornado.foot.y, height, 1f - Mathf.Exp(-3.5f * dt));
            bool fresh = !Tornado.isLive;
            Tornado.isLive = true;
            Tornado.foot = foot;
            Tornado.velocity = new Vector3(ahead.x - spot.x, 0f, ahead.y - spot.y) * 2f;
            Tornado.lean = new Vector2(Tornado.velocity.x, Tornado.velocity.z) * 5.2f;
            Tornado.phase = plan.phase;
            Tornado.time = seconds;
            Tornado.grow = TornadoPlan.Grow(seconds);
            float rope = TornadoPlan.Rope(seconds, current.duration);
            Tornado.rope = fresh ? rope : Mathf.MoveTowards(Tornado.rope, rope, dt * 0.16f);
            Tornado.power = TornadoPlan.Power(seconds, current.duration);
            Tornado.force = TornadoPlan.Force(seconds, current.duration) * Mathf.Lerp(0.6f, 1f, strength);
            Tornado.wet = ground < sea - 0.3f;
            Blow();
            if (IsServer && Tornado.force > 0.02f) Ravage(dt);
        }

        static void SoundAlarm()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null) return;
            Vector3 ear = player.transform.position;
            float least = 700f;
            Vector3 tower = Vector3.zero;
            for (int i = 0; Game.pois != null && i < Game.pois.pois.Count; i++)
            {
                PoiInfo poi = Game.pois.pois[i];
                if (poi.kind != PoiKind.Town && poi.kind != PoiKind.Village && poi.kind != PoiKind.Military) continue;
                float gap = Vector3.Distance(poi.position, ear);
                if (gap >= least) continue;
                least = gap;
                tower = poi.position;
            }
            if (least < 700f) Sfx.PlayAt(SfxId.TornadoAlarm, tower + Vector3.up * 14f, 1f);
            else Sfx.Play(SfxId.TornadoAlarm, 0.3f);
        }

        static void Blow()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null) return;
            Vector3 feet = player.transform.position;
            float grip = Tornado.Grip(feet);
            if (grip < 0.002f) return;
            Tornado.Compass(feet, out Vector3 inward, out Vector3 around, out _);
            Weather.wind = Vector3.Lerp(Weather.wind, around * 17f + inward * 8f, Mathf.Sqrt(grip));
            Weather.windShare = Mathf.Max(Weather.windShare, Mathf.Sqrt(grip));
            Weather.flightShake = Mathf.Max(Weather.flightShake, 0.35f + grip * 1.2f);
        }

        void Ravage(float dt)
        {
            grabTimer -= dt;
            if (grabTimer <= 0f)
            {
                grabTimer = grabInterval;
                GrabPlayers();
                GrabEnemies();
                FellTrees();
            }
            bruiseTimer -= dt;
            if (bruiseTimer <= 0f)
            {
                bruiseTimer = 0.8f;
                Bruise();
            }
            breakTimer -= dt;
            if (breakTimer <= 0f)
            {
                breakTimer = 0.5f;
                BatterWood(0.5f);
            }
            itemTimer -= dt;
            if (itemTimer <= 0f)
            {
                itemTimer = 0.35f;
                FlingItems();
            }
        }

        void GrabPlayers()
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || player.motor == null || player.motor.isTossed) continue;
                if (player.seat != null && player.seat.isLinked || player.vitals == null || player.vitals.godMode || player.vitals.isProtected) continue;
                Vector3 feet = player.transform.position;
                if (Tornado.Distance(feet) > Tornado.core || feet.y - Tornado.foot.y > Tornado.ceiling || feet.y - Tornado.foot.y < -9f) continue;
                if (tossedAt.TryGetValue(player.OwnerClientId, out float last) && Time.time - last < 9f) continue;
                if (Tornado.Exposure(feet) < 0.9f) continue;
                if (player.seat != null && player.seat.isChaired)
                {
                    player.seat.ServerRise();
                    continue;
                }
                tossedAt[player.OwnerClientId] = Time.time;
                tossedCount++;
                player.motor.ServerToss(Tornado.Carry(feet, 0f, 1f, 0.5f) * 0.7f + Vector3.up * 5f);
            }
        }

        void GrabEnemies()
        {
            if (Game.enemies == null) return;
            IReadOnlyList<Enemy> active = Game.enemies.active;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                if (i >= active.Count) continue;
                Enemy enemy = active[i];
                if (enemy == null || !enemy.isAlive || enemy.isTossed) continue;
                Vector3 feet = enemy.transform.position;
                float grip = Tornado.Grip(feet);
                if (grip < 0.06f || feet.y - Tornado.foot.y < -9f || Tornado.Exposure(feet) < 0.9f) continue;
                if (Tornado.Distance(feet) < Tornado.core && enemy.ServerWhirl()) continue;
                Tornado.Compass(feet, out Vector3 inward, out Vector3 around, out _);
                enemy.Shove((inward * 3.4f + around * 2.6f) * grip);
            }
        }

        void FellTrees()
        {
            FireSystem fires = FireSystem.instance;
            if (fires == null || !fires.isReady || Game.resources == null) return;
            fires.plants.Near(Tornado.foot, fellReach, crownsNear);
            int felled = 0;
            for (int i = 0; i < crownsNear.Count && felled < 4; i++)
            {
                BurnPlant plant = crownsNear[i];
                if (plant.node == null || plant.node.kind != ResourceKind.Wood || plant.node.isDepleted || Mathf.Abs(plant.position.y - Tornado.foot.y) > 25f) continue;
                Tornado.Compass(plant.position, out Vector3 inward, out Vector3 around, out _);
                if (!Game.resources.ServerFell(plant.node.nodeId, around + inward * 0.5f)) continue;
                felled++;
                felledCount++;
            }
        }

        void Bruise()
        {
            for (int i = Game.players.Count - 1; i >= 0; i--)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || player.vitals == null || player.seat != null && player.seat.isLinked) continue;
                Vector3 feet = player.transform.position;
                float gap = Tornado.Distance(feet);
                if (gap > bruiseReach || feet.y - Tornado.foot.y < -9f || Tornado.Exposure(feet) < 0.9f) continue;
                float amount = Mathf.Min((player.motor != null && player.motor.isTossed ? 6f : 4f) * Tornado.force, player.vitals.health.Value - bruiseFloor);
                if (amount > 0.2f) Hit(player.vitals, feet, amount);
            }
            if (Game.enemies == null) return;
            IReadOnlyList<Enemy> active = Game.enemies.active;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                if (i >= active.Count || active[i] == null || !active[i].isAlive) continue;
                Vector3 feet = active[i].transform.position;
                if (Tornado.Distance(feet) < Tornado.core * 1.4f && (active[i].isTossed || Tornado.Exposure(feet) > 0.9f)) Hit(active[i], feet, 14f * Tornado.force);
            }
        }

        static void Hit(IDamageable target, Vector3 feet, float amount)
        {
            Tornado.Compass(feet, out _, out Vector3 around, out _);
            DamageSystem.Apply(target, new DamageInfo(amount, feet + Vector3.up, around, DamageSource.Tornado));
        }

        void BatterWood(float seconds)
        {
            if (Game.building == null) return;
            Game.building.QueryNearby(Tornado.foot, breakReach, battered);
            for (int i = 0; i < battered.Count; i++)
            {
                StructurePiece piece = battered[i];
                if (piece == null || !piece.isAlive || piece.tier != BuildTier.Wood || piece.kind == PieceKind.Placeable) continue;
                if (Mathf.Abs(piece.transform.position.y - Tornado.foot.y) > 30f || DamageSystem.UnderRock(piece.transform.position)) continue;
                piece.ServerBatter(breakShare * seconds * Tornado.force, breakFloor);
            }
        }

        void FlingItems()
        {
            IReadOnlyList<WorldItem> items = WorldItem.all;
            int flung = 0;
            for (int i = items.Count - 1; i >= 0 && flung < 5; i--)
            {
                WorldItem item = items[i];
                if (item == null || !item.IsSpawned || !item.canFling || Tornado.Distance(item.transform.position) > Tornado.core * 0.9f) continue;
                Vector3 from = item.transform.position;
                if (Mathf.Abs(from.y - Tornado.foot.y) > 20f || Tornado.Exposure(from) < 0.9f) continue;
                if (!Landing(from, out Vector3 to)) continue;
                item.ServerFling(to);
                flung++;
            }
        }

        static bool Landing(Vector3 from, out Vector3 to)
        {
            to = from;
            for (int attempt = 0; attempt < 6; attempt++)
            {
                float turn = Random.Range(0f, Mathf.PI * 2f);
                Vector3 spot = Game.terrain.ClampToBounds(from + new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * Random.Range(14f, 34f) + Tornado.velocity * 1.5f);
                if (!Game.terrain.IsLand(spot.x, spot.z) || Game.terrain.IsCaveFootprint(spot.x, spot.z)) continue;
                spot.y = Game.terrain.SurfaceHeight(spot.x, spot.z);
                if (Physics.Raycast(spot + Vector3.up * 40f, Vector3.down, 38.8f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                to = spot;
                return true;
            }
            return false;
        }

        TornadoNow PlanTornado(float duration, out float seconds)
        {
            float speed = Random.Range(TornadoPlan.slowest, TornadoPlan.fastest);
            seconds = Mathf.Min(duration, TornadoPlan.LongestFor(speed));
            Vector2 goal = Quarry();
            FindSafeSpots();
            TornadoNow best = default;
            float least = float.MaxValue;
            for (int attempt = 0; attempt < 28; attempt++)
            {
                TornadoNow plan = Draft(goal, speed);
                float cost = Cost(plan, seconds) + Random.value * 4f;
                if (cost >= least) continue;
                least = cost;
                best = plan;
            }
            best.phase = Random.Range(0f, 6f);
            return best;
        }

        static Vector2 Quarry()
        {
            int alive = 0;
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null && Game.players[i].isAlive && Game.players[i].isIdentified) alive++;
            }
            int pick = alive > 0 ? Random.Range(0, alive) : -1;
            for (int i = 0; i < Game.players.Count && pick >= 0; i++)
            {
                if (Game.players[i] == null || !Game.players[i].isAlive || !Game.players[i].isIdentified || pick-- > 0) continue;
                Vector3 position = Game.players[i].transform.position;
                return new Vector2(position.x, position.z);
            }
            return Random.insideUnitCircle * (Game.terrain.boundaryRadius * 0.5f);
        }

        static TornadoNow Draft(Vector2 goal, float speed)
        {
            const int anchor = 4;
            var plan = new TornadoNow { speed = speed };
            float heading = Random.Range(0f, Mathf.PI * 2f);
            plan[anchor] = goal + Random.insideUnitCircle * 48f;
            float course = heading;
            for (int i = anchor + 1; i < TornadoPlan.stops; i++)
            {
                course += Random.Range(-0.5f, 0.5f);
                plan[i] = plan[i - 1] + new Vector2(Mathf.Cos(course), Mathf.Sin(course)) * TornadoPlan.stride;
            }
            course = heading;
            for (int i = anchor - 1; i >= 0; i--)
            {
                course += Random.Range(-0.3f, 0.3f);
                plan[i] = plan[i + 1] - new Vector2(Mathf.Cos(course), Mathf.Sin(course)) * TornadoPlan.stride;
            }
            return plan;
        }

        void FindSafeSpots()
        {
            safeSpots.Clear();
            if (Game.pois == null) return;
            for (int i = 0; i < Game.pois.pois.Count; i++)
            {
                PoiInfo poi = Game.pois.pois[i];
                if (poi.kind == PoiKind.Trader) safeSpots.Add(new Vector4(poi.position.x, poi.position.z, safeMargin, 0f));
            }
        }

        float Cost(TornadoNow plan, float duration)
        {
            float cost = 0f;
            float limit = Game.terrain.boundaryRadius;
            for (float seconds = TornadoPlan.walkStart; seconds <= duration + 6f; seconds += 4f)
            {
                Vector2 spot = TornadoPlan.At(plan, seconds);
                float beyond = spot.magnitude - limit;
                if (beyond > 0f) cost += 1f + beyond * 0.03f;
                else if (!Game.terrain.IsLand(spot.x, spot.y)) cost += 0.5f;
                for (int i = 0; i < safeSpots.Count; i++)
                {
                    float gap = (new Vector2(safeSpots[i].x, safeSpots[i].y) - spot).magnitude;
                    if (gap < safeSpots[i].z) cost += 60f + (safeSpots[i].z - gap);
                }
            }
            return cost;
        }

        void SaveRoute(WeatherSave state)
        {
            TornadoNow plan = route.Value;
            state.route = new float[TornadoPlan.stops * 2];
            for (int i = 0; i < TornadoPlan.stops; i++)
            {
                state.route[i * 2] = plan[i].x;
                state.route[i * 2 + 1] = plan[i].y;
            }
            state.pace = plan.speed;
            state.phase = plan.phase;
        }

        static bool TryLoadRoute(WeatherSave state, out TornadoNow plan)
        {
            plan = new TornadoNow { speed = state.pace, phase = state.phase };
            if (state.route == null || state.route.Length != TornadoPlan.stops * 2 || !float.IsFinite(state.pace) || state.pace < 1f || state.pace > 20f || !float.IsFinite(state.phase)) return false;
            for (int i = 0; i < TornadoPlan.stops; i++)
            {
                var spot = new Vector2(state.route[i * 2], state.route[i * 2 + 1]);
                if (!float.IsFinite(spot.x) || !float.IsFinite(spot.y)) return false;
                plan[i] = Vector2.ClampMagnitude(spot, 4000f);
            }
            return true;
        }
    }
}
