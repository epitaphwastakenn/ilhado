using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class FireSystem
    {
        sealed class BodyState
        {
            public Component target;
            public NetworkObject body;
            public float damagePerSecond;
            public float remaining;
            public float tick;
            public ulong attacker;
            public int generation;
            public bool warned;
        }

        const float burnTick = 0.5f;
        const float contactDamage = 4f;
        const float contactSeconds = 3f;
        const float warnPause = 30f;

        public int maxBodies = 40;

        readonly List<BodyState> bodyStates = new List<BodyState>();
        readonly List<StructurePiece> nearPieces = new List<StructurePiece>();
        readonly Dictionary<ulong, float> warnings = new Dictionary<ulong, float>();
        float contactTimer;

        static DamageInfo Heat(float amount, Vector3 point, ulong attacker)
        {
            AttackerKind kind = attacker != DamageInfo.noClient ? AttackerKind.Player : AttackerKind.World;
            return new DamageInfo(amount, point, Vector3.up, DamageSource.Fire).WithAttacker(kind, attacker, 0);
        }

        public void ServerIgniteTarget(Component target, float damagePerSecond, float seconds, ulong attacker) => Ignite(target, damagePerSecond, seconds, attacker, 0);

        void Ignite(Component target, float damagePerSecond, float seconds, ulong attacker, int generation)
        {
            if (!IsServer || target == null || damagePerSecond <= 0f || seconds <= 0f) return;
            IDamageable damageable = target as IDamageable;
            if (damageable == null) damageable = target.GetComponentInParent<IDamageable>();
            var owner = damageable as Component;
            if (owner == null || !damageable.isAlive) return;
            Vector3 point = Middle(owner);
            if (!DamageSystem.CanDamage(Heat(1f, point, attacker), owner)) return;
            var piece = owner as StructurePiece;
            if (piece != null && piece.tier != BuildTier.Wood) return;
            if (owner is WorldDoor)
            {
                DamageSystem.Apply(damageable, Heat(damagePerSecond * Mathf.Min(1f, seconds), point, attacker));
                return;
            }
            if (piece == null && Submerged(owner.transform.position)) return;
            NetworkObject body = owner.GetComponentInParent<NetworkObject>();
            if (body == null || !body.IsSpawned) return;
            float now = clock;
            for (int i = 0; i < bodyStates.Count; i++)
            {
                BodyState known = bodyStates[i];
                if (known.body != body) continue;
                known.damagePerSecond = Mathf.Max(known.damagePerSecond, damagePerSecond);
                if (attacker != DamageInfo.noClient) known.attacker = attacker;
                if (seconds <= known.remaining) return;
                known.remaining = seconds;
                BodyBurn entry = bodies[i];
                if (now + seconds - entry.until < 0.4f) return;
                entry.until = now + seconds;
                bodies[i] = entry;
                return;
            }
            if (bodyStates.Count >= maxBodies) return;
            bodies.Add(new BodyBurn { objectId = body.NetworkObjectId, time = now, until = now + seconds });
            bodyStates.Add(new BodyState { target = owner, body = body, damagePerSecond = damagePerSecond, remaining = seconds, tick = burnTick, attacker = attacker, generation = generation });
        }

        static Vector3 Middle(Component owner)
        {
            switch (owner)
            {
                case StructurePiece piece: return piece.center;
                case Enemy enemy: return enemy.center;
                case BossBase boss: return boss.center;
                default: return owner.transform.position + Vector3.up;
            }
        }

        static bool Submerged(Vector3 feet)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || feet.y > terrain.seaLevel - 0.25f) return false;
            return terrain.GetHeight(feet.x, feet.z) < terrain.seaLevel - 0.2f;
        }

        void TickBodies(float dt)
        {
            contactTimer -= dt;
            if (contactTimer <= 0f)
            {
                contactTimer = burnTick;
                Contacts(clock);
            }
            for (int i = bodyStates.Count - 1; i >= 0; i--)
            {
                if (i >= bodyStates.Count) continue;
                BodyState state = bodyStates[i];
                var target = state.target as IDamageable;
                if (state.target == null || state.body == null || !state.body.IsSpawned || target == null || !target.isAlive)
                {
                    Douse(i);
                    continue;
                }
                float speed = Smother(state);
                state.remaining -= dt * speed;
                if (state.remaining <= 0f)
                {
                    Douse(i);
                    continue;
                }
                if (speed > 1.5f) Shorten(i, state);
                state.tick -= dt;
                if (state.tick > 0f) continue;
                state.tick += burnTick;
                Warn(state);
                if (state.target is StructurePiece piece) Creep(state, piece);
                DamageSystem.Apply(target, Heat(state.damagePerSecond * burnTick, Middle(state.target), state.attacker));
            }
        }

        void Shorten(int index, BodyState state)
        {
            BodyBurn entry = bodies[index];
            float until = clock + state.remaining;
            if (entry.until - until < 0.5f) return;
            entry.until = until;
            bodies[index] = entry;
        }

        static float Smother(BodyState state)
        {
            if (state.target is StructurePiece) return 1f;
            if (Submerged(state.target.transform.position)) return 60f;
            float soaked = Weather.isRaining && !WeatherSystem.Covered(state.target.transform.position + Vector3.up * 1.5f) ? 3f : 1f;
            var vitals = state.target as PlayerVitals;
            if (vitals == null) return soaked;
            PlayerAgent agent = vitals.GetComponent<PlayerAgent>();
            PlayerMotor motor = agent != null ? agent.motor : null;
            if (motor == null || !motor.isProne) return soaked;
            Vector3 velocity = motor.velocity;
            velocity.y = 0f;
            return Mathf.Max(soaked, velocity.sqrMagnitude > 0.2f ? 5f : 2f);
        }

        void Warn(BodyState state)
        {
            if (state.warned) return;
            state.warned = true;
            var vitals = state.target as PlayerVitals;
            if (vitals == null || (warnings.TryGetValue(vitals.OwnerClientId, out float last) && Time.time - last < warnPause)) return;
            warnings[vitals.OwnerClientId] = Time.time;
            if (Game.chat != null) Game.chat.ServerNotify(vitals.OwnerClientId, "Você está pegando fogo! Corra para a água ou deite e role no chão.", UiTheme.bad);
        }

        void Creep(BodyState state, StructurePiece piece)
        {
            if (state.generation >= 2 || Random.value > 0.09f || Game.building == null) return;
            Game.building.QueryNearby(piece.transform.position, 3.2f, nearPieces);
            if (nearPieces.Count == 0) return;
            StructurePiece next = nearPieces[Random.Range(0, nearPieces.Count)];
            if (next == piece || next.tier != BuildTier.Wood || Mathf.Abs(next.center.y - piece.center.y) > 4f || IsBurning(next) || !DamageSystem.Exposed(piece.center, next, piece)) return;
            Ignite(next, state.damagePerSecond, 6f, state.attacker, state.generation + 1);
        }

        public bool IsBurning(Component target)
        {
            for (int i = 0; i < bodyStates.Count; i++)
            {
                if (bodyStates[i].target == target) return true;
            }
            return false;
        }

        void Douse(int index)
        {
            bodies.RemoveAt(index);
            bodyStates.RemoveAt(index);
        }

        void IgnitePieces(Vector3 position, float radius, ulong attacker, float chance)
        {
            if (Game.building == null) return;
            Game.building.QueryNearby(position, radius + 1.6f, nearPieces);
            for (int i = 0; i < nearPieces.Count; i++)
            {
                StructurePiece piece = nearPieces[i];
                if (piece.tier != BuildTier.Wood || Mathf.Abs(piece.center.y - position.y) > 3.2f || Random.value > chance || IsBurning(piece) || !DamageSystem.Exposed(position + Vector3.up * 0.6f, piece)) continue;
                Ignite(piece, 5f, 7f, attacker, 0);
            }
        }

        void Contacts(float now)
        {
            if (grounds.Count == 0 && trees.Count == 0) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive || player.vitals == null) continue;
                Touch(player.vitals, player.transform.position, 0.3f, now);
            }
            if (Game.enemies == null) return;
            IReadOnlyList<Enemy> active = Game.enemies.active;
            for (int i = active.Count - 1; i >= 0; i--)
            {
                if (i >= active.Count) continue;
                Enemy enemy = active[i];
                if (enemy == null || !enemy.isAlive) continue;
                Touch(enemy, enemy.transform.position, enemy.radius, now);
            }
        }

        void Touch(Component target, Vector3 feet, float width, float now)
        {
            for (int k = 0; k < grounds.Count; k++)
            {
                GroundBurn burn = grounds[k];
                if (!burn.flaming) continue;
                float age = now - burn.time;
                if (age > BurnTiming.Flames(burn.kind) || age < 0.4f) continue;
                float dx = burn.x - feet.x;
                float dz = burn.z - feet.z;
                float reach = burn.radius * BurnTiming.Growth(burn.kind, age) * 0.85f + width;
                if (dx * dx + dz * dz > reach * reach) continue;
                if (Mathf.Abs(feet.y - Game.terrain.SurfaceHeight(burn.x, burn.z)) > 1.3f) continue;
                Singe(target, groundStates[k].outbreak.attacker);
                return;
            }
            for (int k = 0; k < treeStates.Count; k++)
            {
                TreeState state = treeStates[k];
                if (now - trees[k].time > state.seconds) continue;
                Vector3 offset = state.plant.position - feet;
                float reach = 0.9f + state.plant.crown * 0.18f + width;
                if (offset.x * offset.x + offset.z * offset.z > reach * reach || offset.y > 1.5f || -offset.y > state.plant.height) continue;
                Singe(target, state.outbreak.attacker);
                return;
            }
        }

        void Singe(Component target, ulong attacker)
        {
            var damageable = target as IDamageable;
            if (damageable == null) return;
            DamageInfo info = Heat(contactDamage * burnTick, target.transform.position + Vector3.up * 0.5f, attacker);
            if (!DamageSystem.CanDamage(info, target)) return;
            DamageSystem.Apply(damageable, info);
            if (damageable.isAlive) Ignite(target, 5f, contactSeconds, attacker, 0);
        }
    }
}
