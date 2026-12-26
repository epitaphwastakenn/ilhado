using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourCapHealer : EnemyBehaviour
    {
        const byte healing = 1;
        const byte startled = 2;
        const byte puffing = 3;
        const byte fleeing = 4;
        const int blockMask = Layers.worldMask | Layers.structureMask;

        static readonly List<Enemy> allies = new List<Enemy>(24);

        public float healRange = 15f;
        public float holdRange = 19f;
        public float healShare = 0.06f;
        public Vector2 healBounds = new Vector2(7f, 34f);
        public float linkDelay = 0.45f;
        public float snapPause = 4f;
        public float cutWidth = 0.6f;
        public float shockDamage = 4f;
        public float fearRange = 8f;
        public float farRange = 14f;
        public float startleTime = 0.6f;
        public float puffTime = 0.95f;
        public float puffMark = 0.56f;
        public float puffRange = 2.9f;
        public float puffDamage = 7f;
        public Vector2 puffPause = new Vector2(4f, 6.5f);
        public float breakDamage = 9f;
        public Color dangerColor = new Color(1f, 0.38f, 0.74f, 1f);
        public Transform lantern;
        public EnemyThread thread;
        public GameObject puffVfx;
        public GameObject snapVfx;

        readonly NetworkVariable<ulong> patient = new NetworkVariable<ulong>(0);

        BeastBody body;
        Enemy friend;
        Enemy shownFriend;
        ulong shownId;
        float seekTimer;
        float healWait;
        float puffWait;
        float hidden;
        float cornered;
        float turnTimer;
        Vector3 escape;
        float fleeUntil;
        bool puffed;
        float glow = 1f;
        float hum;
        float squeal;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
            if (thread != null) thread.Hide();
            shownFriend = null;
            shownId = 0;
        }

        public override void OnNetworkDespawn()
        {
            if (thread != null) thread.Hide();
            base.OnNetworkDespawn();
        }

        public override void Enlarge(float scale)
        {
            healRange *= 1.4f;
            holdRange *= 1.4f;
            healShare *= 0.32f;
            fearRange *= 1.15f;
            puffRange *= scale * 0.85f;
            breakDamage *= 9f;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (healWait > 0f) healWait -= dt;
            if (puffWait > 0f) puffWait -= dt;
            if (squeal > 0f) squeal -= dt;
            Seek(position, dt);
            PlayerAgent target = enemy.target;
            PlayerAgent threat = NearestPlayer(position, farRange + 4f);
            if (threat != null && (IsSheltered(threat) || enemy.isLeaving)) threat = null;
            float distance = threat != null ? Planar(threat.transform.position, position) : 99f;
            switch (phase.Value)
            {
                case startled:
                    if (phaseClock < startleTime) return true;
                    if (threat != null && distance < farRange) Flee(1.6f);
                    else Enter(0);
                    return true;
                case puffing:
                    if (threat != null && phaseClock < puffMark - 0.1f) enemy.Face(threat.transform.position - position);
                    if (!puffed && phaseClock >= puffMark) Puff(position);
                    if (phaseClock >= puffTime) Flee(2.4f);
                    return true;
                case healing:
                    return Tend(dt, position, threat, distance, out desired);
                case fleeing:
                    desired = Run(dt, position, threat, distance);
                    return true;
            }
            if (threat != null && target != null && distance < fearRange && enemy.Reaches(threat))
            {
                if (squeal <= 0f)
                {
                    squeal = 7f;
                    Enter(startled);
                    CryRpc(SfxId.FungusHeal, 1f, 1.7f);
                    return true;
                }
                Flee(1.8f);
                return true;
            }
            if (friend != null && healWait <= 0f)
            {
                float gap = Vector3.Distance(friend.center, enemy.center);
                if (gap < healRange && Linked(friend))
                {
                    patient.Value = friend.NetworkObjectId;
                    hidden = 0f;
                    hum = 0f;
                    Enter(healing);
                    CryRpc(SfxId.FungusHeal, 1f, Random.Range(0.96f, 1.04f));
                    return true;
                }
                desired = enemy.Guide(position, friend.transform.position, dt) * (enemy.moveSpeed * 0.8f);
                enemy.Face(desired);
                return true;
            }
            if (target == null) return false;
            enemy.HoldAttack(0.5f);
            desired = Shelter(target, position, dt);
            return true;
        }

        void Seek(Vector3 position, float dt)
        {
            if (friend != null && (!friend.IsSpawned || !friend.isAlive || friend.isDismissed)) friend = null;
            seekTimer -= dt;
            if (seekTimer > 0f) return;
            seekTimer = 0.45f;
            if (phase.Value == healing && friend != null && friend.health01 < 0.995f) return;
            friend = null;
            float best = 0.02f;
            Game.enemies.QueryRadius(position, healRange + 9f, allies);
            for (int i = 0; i < allies.Count; i++)
            {
                Enemy ally = allies[i];
                if (ally == enemy || ally.isPolice || ally.isDismissed || ally.health01 > 0.97f || Mathf.Abs(ally.transform.position.y - position.y) > 9f) continue;
                float need = (1f - ally.health01) * (ally.isChampion ? 2f : Mathf.Lerp(0.8f, 1.5f, Mathf.InverseLerp(40f, 320f, ally.healthMax.Value)));
                if (ally.special is EnemyBehaviourCapHealer) need *= 0.35f;
                need -= Planar(ally.transform.position, position) * 0.008f;
                if (need <= best) continue;
                best = need;
                friend = ally;
            }
            allies.Clear();
        }

        Vector3 Source() => transform.position + Vector3.up * (1.35f * transform.localScale.y);

        bool Linked(Enemy ally) => ally != null && !Physics.Linecast(Source(), ally.center, blockMask, QueryTriggerInteraction.Ignore);

        bool Tend(float dt, Vector3 position, PlayerAgent threat, float distance, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (friend == null || friend.health01 >= 0.995f)
            {
                Loosen();
                Enter(0);
                return true;
            }
            Vector3 offset = friend.center - enemy.center;
            hidden = Linked(friend) ? 0f : hidden + dt;
            if (hidden > linkDelay || offset.magnitude > holdRange)
            {
                Snap(false);
                return true;
            }
            enemy.Face(offset);
            if (threat != null && distance < fearRange * 0.62f && enemy.Reaches(threat))
            {
                Snap(true);
                return true;
            }
            if (phaseClock > linkDelay)
            {
                float amount = Mathf.Clamp(friend.healthMax.Value * healShare, healBounds.x, healBounds.y);
                friend.ServerMend(amount * dt / Mathf.Max(1f, friend.healthMax.Value));
                if (Crossed(out PlayerAgent cutter))
                {
                    enemy.Hurt(cutter, shockDamage, Flat(offset).normalized, DamageSource.Melee);
                    Snap(true);
                    return true;
                }
            }
            hum -= dt;
            if (hum <= 0f)
            {
                hum = 2.3f;
                CryRpc(SfxId.FungusHeal, 0.7f, Random.Range(0.97f, 1.03f));
            }
            float reach = Flat(offset).magnitude;
            if (reach > healRange * 0.8f) desired = Flat(offset).normalized * (enemy.moveSpeed * 0.45f);
            else if (threat != null && distance < farRange * 0.8f) desired = Flat(position - threat.transform.position).normalized * (enemy.moveSpeed * 0.3f);
            return true;
        }

        bool Crossed(out PlayerAgent cutter)
        {
            cutter = null;
            Vector3 from = Source();
            Vector3 to = friend.center;
            Vector3 way = to - from;
            float flat = way.x * way.x + way.z * way.z;
            if (flat < 1f) return false;
            float margin = (friend.radius + 0.45f) / Mathf.Sqrt(flat);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive) continue;
                Vector3 feet = player.transform.position;
                float along = ((feet.x - from.x) * way.x + (feet.z - from.z) * way.z) / flat;
                if (along < 0.07f || along > 1f - margin) continue;
                Vector3 near = from + way * along + Vector3.down * (4f * along * (1f - along) * 0.45f);
                float aside = new Vector2(near.x - feet.x, near.z - feet.z).magnitude;
                if (aside > cutWidth || near.y < feet.y - 0.1f || near.y > feet.y + 1.95f) continue;
                cutter = player;
                return true;
            }
            return false;
        }

        void Loosen()
        {
            patient.Value = 0;
            healWait = 0.6f;
        }

        void Snap(bool violent)
        {
            SnapRpc(friend != null ? (Source() + friend.center) * 0.5f : Source());
            patient.Value = 0;
            healWait = enemy.isTrial ? snapPause * 1.4f : snapPause;
            friend = null;
            seekTimer = 0.8f;
            if (violent)
            {
                Enter(startled);
                CryRpc(SfxId.FungusHeal, 1f, 1.7f);
            }
            else Enter(0);
        }

        void Flee(float seconds)
        {
            fleeUntil = Time.time + seconds;
            turnTimer = 0f;
            patient.Value = 0;
            Enter(fleeing);
        }

        Vector3 Run(float dt, Vector3 position, PlayerAgent threat, float distance)
        {
            if (threat == null || Time.time > fleeUntil && distance > fearRange * 1.35f || distance > farRange)
            {
                Enter(0);
                return Vector3.zero;
            }
            if (distance < puffRange * 0.9f) cornered += dt;
            else cornered = Mathf.Max(0f, cornered - dt);
            if (cornered > 0.35f && puffWait <= 0f && enemy.Reaches(threat))
            {
                cornered = 0f;
                puffed = false;
                puffWait = Random.Range(puffPause.x, puffPause.y);
                Enter(puffing);
                WarnRpc(GroundBelow(position) + Vector3.up * 0.05f, puffRange, puffMark, dangerColor);
                return Vector3.zero;
            }
            turnTimer -= dt;
            if (turnTimer <= 0f)
            {
                turnTimer = 0.7f;
                escape = Escape(position, threat);
            }
            Vector3 way = enemy.Guide(position, escape, dt);
            if (way.sqrMagnitude < 0.01f) turnTimer = 0f;
            enemy.Face(way);
            return way * enemy.moveSpeed;
        }

        Vector3 Escape(Vector3 position, PlayerAgent threat)
        {
            Vector3 away = Flat(position - threat.transform.position);
            away = away.sqrMagnitude > 0.01f ? away.normalized : enemy.facing;
            Vector3 best = position + away * 8f;
            float most = float.MinValue;
            Enemy guard = Guard(position);
            for (int i = 0; i < 7; i++)
            {
                Vector3 way = Quaternion.Euler(0f, (i + 1) / 2 * (i % 2 == 0 ? 34f : -34f), 0f) * away;
                Vector3 spot = position + way * 8.5f;
                if (!Game.enemies.nav.Sample(spot, 2.5f, enemy.bodySize, out Vector3 snapped)) snapped = GroundBelow(spot);
                float score = Planar(snapped, threat.transform.position) - i * 0.7f;
                if (Physics.Linecast(threat.transform.position + Vector3.up * 1.5f, snapped + Vector3.up * 0.8f, blockMask, QueryTriggerInteraction.Ignore)) score += 4f;
                if (guard != null) score -= Mathf.Max(0f, Planar(snapped, guard.transform.position) - 7f) * 0.8f;
                if (Mathf.Abs(snapped.y - position.y) > 4f || InSafeZone(snapped)) score -= 12f;
                if (score <= most) continue;
                most = score;
                best = snapped;
            }
            return best;
        }

        Enemy Guard(Vector3 position)
        {
            Game.enemies.QueryRadius(position, 18f, allies);
            Enemy best = null;
            float toughest = 60f;
            for (int i = 0; i < allies.Count; i++)
            {
                if (allies[i] == enemy || allies[i].isPolice || allies[i].health.Value <= toughest) continue;
                toughest = allies[i].health.Value;
                best = allies[i];
            }
            allies.Clear();
            return best;
        }

        Vector3 Shelter(PlayerAgent target, Vector3 position, float dt)
        {
            Vector3 prey = target.transform.position;
            Vector3 offset = Flat(position - prey);
            float distance = offset.magnitude;
            enemy.Face(-offset);
            Enemy guard = Guard(position);
            if (guard != null)
            {
                Vector3 behind = guard.transform.position + Flat(guard.transform.position - prey).normalized * 5.5f;
                if (Planar(behind, position) < 1.6f) return Vector3.zero;
                return enemy.Guide(position, behind, dt) * (enemy.moveSpeed * 0.7f);
            }
            if (distance < farRange * 0.85f)
            {
                Flee(1.5f);
                return Vector3.zero;
            }
            return Vector3.zero;
        }

        void Puff(Vector3 position)
        {
            puffed = true;
            PuffRpc(GroundBelow(position));
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 1.8f || Flat(offset).magnitude > puffRange || !enemy.Reaches(player)) continue;
                Vector3 push = Flat(offset).sqrMagnitude > 0.01f ? Flat(offset).normalized : enemy.facing;
                bool filtered = GasMask.TryWorn(player, out _);
                if (!enemy.Hurt(player, filtered ? puffDamage * 0.5f : puffDamage, push, DamageSource.Poison) || !player.isAlive) continue;
                if (!filtered) player.vitals.ApplySlow(35f, 1.6f);
                if (player.motor != null) player.motor.ServerKnock(push * 7.5f + Vector3.up * 2f);
            }
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (info.source == DamageSource.Poison) return amount * 0.35f;
            if (phase.Value == healing && amount >= breakDamage && enemy.health.Value > amount) Snap(true);
            return amount;
        }

        public override void ServerDied(DamageInfo info) => patient.Value = 0;

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SnapRpc(Vector3 at)
        {
            BossFx.Spawn(snapVfx, at, Quaternion.identity, 1f);
            Sfx.PlayAt(SfxId.FungusHeal, at, 0.8f, 2f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void PuffRpc(Vector3 ground)
        {
            BossFx.Spawn(puffVfx, ground + Vector3.up * 0.5f, Quaternion.identity, puffRange / 2.9f);
            Sfx.PlayAt(SfxId.FungusPuff, ground, 1f, 1.35f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            switch (value)
            {
                case healing:
                    body.Play("curar", 0.25f);
                    break;
                case startled:
                    body.PlayFor("susto", startleTime, 0.05f);
                    break;
                case puffing:
                    body.PlayFor("soprar", puffTime, 0.08f);
                    break;
                default:
                    body.Stop(0.2f);
                    break;
            }
        }

        Enemy Patient()
        {
            ulong id = patient.Value;
            if (id == 0) return null;
            if (shownId == id && shownFriend != null) return shownFriend;
            shownId = id;
            shownFriend = Game.enemies != null ? Game.enemies.Find(id) : null;
            return shownFriend;
        }

        protected override void Animate(float dt)
        {
            bool dead = look.isDead;
            Shine(dt, dead);
            if (dead) body.Fall(dt);
            else
            {
                body.gazeWeight = phase.Value == 0 ? 1f : 0f;
                body.Tick(dt);
            }
            if (thread == null || !BossFx.canRender) return;
            Enemy ally = dead ? null : Patient();
            bool active = ally != null && ally.isAlive && phase.Value == healing;
            if (!active && !thread.isShown) return;
            thread.Drive(active, lantern.position, active ? ally.center : lantern.position, active ? ally.radius : 0.5f, dt);
        }

        void Shine(float dt, bool dead)
        {
            float goal = 0.9f + Mathf.Sin(Time.time * 1.8f + body.seed) * 0.15f;
            float rate = 4f;
            if (phase.Value == healing)
            {
                goal = 2.6f + Mathf.Sin(Time.time * 12f) * 0.5f;
                rate = 9f;
            }
            else if (phase.Value == puffing) goal = 2f;
            else if (phase.Value == fleeing || phase.Value == startled) goal = 0.6f + Mathf.PerlinNoise(Time.time * 9f, body.seed) * 0.8f;
            if (dead) goal = 0f;
            glow = Mathf.MoveTowards(glow, goal, dt * (dead ? 1.2f : rate));
            body.Glow(0, glow);
            body.Glow(1, dead ? glow : Mathf.Lerp(0.55f, 1.4f, Mathf.InverseLerp(0.8f, 2.6f, glow)));
            body.Glow(2, dead ? glow : 1f);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => allies.Clear();
    }
}
