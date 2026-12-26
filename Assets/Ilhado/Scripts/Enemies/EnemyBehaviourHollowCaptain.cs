using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourHollowCaptain : EnemyBehaviourHollow
    {
        const byte ordering = 6;
        const byte planting = 7;
        const int threadPoints = 9;
        const float threadSeconds = 0.55f;

        public float orderTime = 1.75f;
        public float orderContact = 0.5f;
        public float orderRadius = 15f;
        public Vector2 orderPause = new Vector2(13f, 18f);
        public float orderBreak = 60f;
        public float oathRadius = 13f;
        public float oathShare = 0.2f;
        public float oathMost = 0.6f;
        public float plantTime = 1.7f;
        public float plantContact = 0.47f;
        public float plantRadius = 4.4f;
        public float plantDamage = 14f;
        public float plantPush = 8f;
        public float dismaySeconds = 2f;
        public float lastSeconds = 1.75f;
        public string lastClip = "ajoelha";
        public GameObject orderVfx;
        public GameObject plantVfx;
        public GameObject[] banners = new GameObject[0];
        public LineRenderer[] threads = new LineRenderer[0];

        public NetworkVariable<Vector3> bannerAt = new NetworkVariable<Vector3>(Vector3.zero);

        readonly List<EnemyBehaviourHollow> allies = new List<EnemyBehaviourHollow>(16);
        readonly Vector3[] points = new Vector3[threadPoints];
        float orderWait = 2.5f;
        float broken;
        bool done;
        float oathTime;
        float threadAge = 9f;
        int guards;
        float guardTimer;
        float alone;
        HollowBanner banner;
        bool stoodLast;

        public override HollowRank rank => HollowRank.Captain;
        public override bool isBare => (marks.Value & plantedMark) != 0;
        public int guardCount => guards;
        protected override float LastStand => lastSeconds;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            stoodLast = false;
            threadAge = 9f;
            for (int i = 0; i < threads.Length; i++) threads[i].enabled = false;
        }

        public override void OnNetworkDespawn()
        {
            if (banner != null) banner.Leave();
            banner = null;
            base.OnNetworkDespawn();
        }

        protected override void Cool(float dt)
        {
            if (orderWait > 0f) orderWait -= dt;
            guardTimer -= dt;
            if (guardTimer > 0f) return;
            guardTimer = 0.4f;
            guards = HollowOrder.Allies(transform.position, orderRadius, this, allies);
            alone = guards == 0 ? alone + 0.4f : 0f;
        }

        protected override bool Command(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            byte now = phase.Value;
            PlayerAgent target = enemy.target;
            if (now == ordering)
            {
                enemy.Face(target != null ? target.transform.position - position : enemy.facing);
                if (!done && phaseClock >= orderTime * orderContact) Order(position);
                if (phaseClock >= orderTime) Enter(ready);
                return true;
            }
            if (now == planting)
            {
                enemy.Face(target != null && phaseClock < plantTime * 0.3f ? target.transform.position - position : enemy.facing);
                if (!done && phaseClock >= plantTime * plantContact) Plant(position);
                if (phaseClock >= plantTime) Enter(ready);
                return true;
            }
            if (now != ready || target == null || enemy.isStaggered) return false;
            float distance = Planar(target.transform.position, position);
            if (!isBare && alone > 0.7f && distance < 13f)
            {
                done = false;
                Enter(planting);
                CryRpc(SfxId.HollowCall, 1f, 0.68f);
                WarnRpc(GroundBelow(position) + Vector3.up * 0.05f, plantRadius * grown, plantTime * plantContact, danger);
                return true;
            }
            if (isBare || orderWait > 0f || guards == 0 || distance < 3.6f || distance > 30f) return false;
            done = false;
            broken = 0f;
            orderWait = Random.Range(orderPause.x, orderPause.y);
            Enter(ordering);
            CryRpc(SfxId.HollowCall, 1f, 0.84f);
            return true;
        }

        void Order(Vector3 position)
        {
            done = true;
            HollowOrder.Allies(position, orderRadius, this, allies);
            for (int i = 0; i < allies.Count; i++) allies[i].Embolden(boldSeconds);
            OrderRpc(position);
        }

        void Plant(Vector3 position)
        {
            done = true;
            Vector3 side = new Vector3(enemy.facing.z, 0f, -enemy.facing.x);
            Vector3 point = GroundBelow(position + enemy.facing * 0.3f - side * 0.62f);
            bannerAt.Value = point;
            marks.Value |= plantedMark;
            PlantRpc(point);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                float distance = Flat(offset).magnitude;
                if (distance > plantRadius * grown || Mathf.Abs(offset.y) > 1.4f || !enemy.Reaches(player)) continue;
                Vector3 push = distance > 0.1f ? Flat(offset) / distance : enemy.facing;
                if (enemy.Hurt(player, plantDamage, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * plantPush + Vector3.up * 3f);
            }
        }

        protected override bool Fight(float dt, PlayerAgent target, Vector3 position, Vector3 offset, float distance, out Vector3 desired)
        {
            if (isBare || guards == 0 || distance < 3.3f) return base.Fight(dt, target, position, offset, distance, out desired);
            desired = Vector3.zero;
            enemy.Face(offset);
            if (hasSlot) desired = March(dt, position);
            else if (distance < 6f) desired = -Flat(offset).normalized * (guardPace * 0.7f);
            return true;
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (phase.Value == dazed || phase.Value == opened) return amount * 1.2f;
            int near = HollowOrder.Allies(transform.position, oathRadius, this, null);
            float kept = Mathf.Min(oathMost, near * oathShare);
            if (kept > 0f)
            {
                amount *= 1f - kept;
                if (Time.time > oathTime)
                {
                    oathTime = Time.time + 0.4f;
                    OathRpc();
                }
            }
            if (phase.Value != ordering || done) return amount;
            broken += amount;
            if (broken >= orderBreak * grown) Enter(dazed);
            return amount;
        }

        public override void ServerDied(DamageInfo info)
        {
            HollowOrder.Allies(transform.position, orderRadius + 4f, this, allies);
            for (int i = 0; i < allies.Count; i++) allies[i].Dismay(dismaySeconds);
            base.ServerDied(info);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void OrderRpc(Vector3 center)
        {
            if (orderVfx != null) Vfx.Spawn(orderVfx, center + Vector3.up * 0.1f, Quaternion.identity);
            Sfx.PlayAt(SfxId.HollowCall, enemy.center, 1f, 1.3f);
            threadAge = -0.9f;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void OathRpc() => threadAge = Mathf.Min(threadAge, 0f);

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void PlantRpc(Vector3 point)
        {
            if (plantVfx != null) Vfx.Spawn(plantVfx, point + Vector3.up * 0.05f, Quaternion.identity);
            Sfx.PlayAt(SfxId.HollowFall, point, 1f, 0.62f);
            BossFx.Shake(point, 14f, 0.45f);
        }

        protected override void ShowMarks(byte before, byte after)
        {
            base.ShowMarks(before, after);
            bool planted = (after & plantedMark) != 0;
            gear.ShowPole(!planted);
            if (!planted || banner != null || gear.look >= banners.Length || look.isDead) return;
            body.Stance(bareClip, bareWalk);
            GameObject made = Pools.Spawn(banners[gear.look], bannerAt.Value, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
            if (made != null) banner = made.GetComponent<HollowBanner>();
        }

        protected override void ShowPhase(byte value)
        {
            if (value != ordering && value != planting || look.isDead)
            {
                base.ShowPhase(value);
                return;
            }
            body.brace = 1f;
            Act(value == ordering ? "ordem" : "finca", 0.12f, value == ordering ? orderTime : plantTime);
        }

        protected override void Move(float dt)
        {
            base.Move(dt);
            byte now = phase.Value;
            if (now == ordering || now == planting) body.shine = 1f + Mathf.Clamp01(phaseAge / (now == ordering ? orderTime * orderContact : plantTime * plantContact)) * 2f;
            Weave(dt);
        }

        void Weave(float dt)
        {
            threadAge += dt;
            float fade = threadAge < 0f ? 1f : 1f - Mathf.Clamp01(threadAge / threadSeconds);
            int used = 0;
            if (fade > 0f && Game.enemies != null)
            {
                Vector3 heart = enemy.center + Vector3.up * 0.35f;
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count && used < threads.Length; i++)
                {
                    Enemy other = all[i];
                    if (other == null || other == enemy || !other.isAlive || !(other.special is EnemyBehaviourHollow hollow) || hollow.rank == HollowRank.Captain) continue;
                    Vector3 end = other.center + Vector3.up * 0.25f;
                    if ((end - heart).sqrMagnitude > oathRadius * oathRadius) continue;
                    LineRenderer thread = threads[used++];
                    if (thread.positionCount != threadPoints) thread.positionCount = threadPoints;
                    float sag = Mathf.Min(1.1f, Vector3.Distance(heart, end) * 0.12f);
                    for (int k = 0; k < threadPoints; k++)
                    {
                        float t = k / (threadPoints - 1f);
                        points[k] = Vector3.Lerp(heart, end, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * (sag + Mathf.Sin(Time.time * 9f + k * 1.7f + i) * 0.05f));
                    }
                    thread.SetPositions(points);
                    thread.widthMultiplier = 0.09f * fade;
                    thread.enabled = true;
                }
            }
            for (int i = used; i < threads.Length; i++) if (threads[i].enabled) threads[i].enabled = false;
        }

        protected override void StandLast(float dt)
        {
            if (!stoodLast)
            {
                stoodLast = true;
                gear.Trail(false);
                gear.Edge(0f);
                body.gazeWeight = 0f;
                Act(lastClip, 0.12f, lastSeconds);
                for (int i = 0; i < threads.Length; i++) threads[i].enabled = false;
                if (banner != null) banner.Leave();
                Sfx.PlayAt(SfxId.HollowCall, enemy.center, 0.9f, 0.6f);
            }
            body.shine = Mathf.Lerp(1.8f, 0.6f, look.deathSeconds / lastSeconds) + Mathf.PerlinNoise(Time.time * 11f, 2f) * 0.5f;
            body.Tick(dt);
        }
    }
}
