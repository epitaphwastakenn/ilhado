using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourBulwark : EnemyBehaviourAlien
    {
        const byte slamming = 1;
        const byte bracing = 2;
        const byte charging = 3;
        const byte stunned = 4;
        const byte whirling = 5;
        const byte bursting = 6;

        public float guardAngle = 66f;
        public float guardShare = 0.08f;
        public float blastShare = 0.45f;
        public float sideShare = 0.7f;
        public float backShare = 1.3f;
        public float openShare = 1.15f;
        public float slamRange = 3.1f;
        public float slamAhead = 1.75f;
        public float slamRadius = 2.7f;
        public float slamDamage = 38f;
        public float slamTime = 2.2f;
        public float slamContact = 0.5f;
        public Vector2 slamPause = new Vector2(1.6f, 2.6f);
        public Vector2 chargeRange = new Vector2(6f, 20f);
        public Vector2 chargePause = new Vector2(7f, 11f);
        public float braceTime = 1.2f;
        public float chargeTime = 2f;
        public float chargeSpeed = 8.4f;
        public float chargeTurn = 0.45f;
        public float chargeDamage = 30f;
        public float stunTime = 3f;
        public float whirlTime = 1.7f;
        public float whirlRadius = 2.9f;
        public float whirlDamage = 24f;
        public float whirlPatience = 1.3f;
        public float burstTime = 1.3f;
        public GameObject clangVfx;
        public GameObject slamVfx;
        public GameObject crashVfx;
        public GameObject burstVfx;
        public Transform[] sacs = new Transform[0];
        public Color tone = Color.white;

        readonly HashSet<ulong> struck = new HashSet<ulong>();
        readonly float[] deflated = new float[3];
        float slamWait = 1f;
        float chargeWait = 3f;
        float whirlWait;
        float cornered;
        int burst;
        bool slammed;
        float clangTime;
        Vector3 way;
        Transform hump;
        Vector3 humpOffset;

        public int burstCount => burst;
        public override bool isBusy => phase.Value != 0;
        public override bool passesPlayers => phase.Value == charging;
        public override bool holdsCourse => phase.Value == charging;

        protected override void Awake()
        {
            base.Awake();
            Slim(0.54f, 2f);
            hump = sacs.Length > 0 && sacs[0] != null ? sacs[0].parent : null;
            if (hump != null) humpOffset = hump.InverseTransformPoint(transform.TransformPoint(enemy.headCenter));
        }

        public override void ServerBegin() => burst = 0;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            for (int i = 0; i < deflated.Length; i++) deflated[i] = i < Spent() ? 1f : 0f;
            if (IsServer && Game.world != null && Game.world.map != null) enemy.lootTableId = Game.world.map.id + "_" + PoiDeadZone.caseTable;
        }

        int Spent() => Mathf.Clamp(3 - Mathf.CeilToInt(enemy.health01 * 3f), 0, 3);

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (slamWait > 0f) slamWait -= dt;
            if (chargeWait > 0f) chargeWait -= dt;
            if (whirlWait > 0f) whirlWait -= dt;
            PlayerAgent target = enemy.target;
            switch (phase.Value)
            {
                case slamming:
                    if (phaseClock < slamTime * 0.36f && target != null) enemy.Face(target.transform.position - position);
                    if (!slammed && phaseClock >= slamTime * slamContact) Slam();
                    if (phaseClock >= slamTime) Enter(0);
                    return true;
                case bracing:
                    if (target != null) enemy.Face(target.transform.position - position);
                    if (phaseClock < braceTime) return true;
                    way = target != null ? Flat(target.transform.position - position).normalized : enemy.facing;
                    struck.Clear();
                    Enter(charging);
                    return true;
                case charging:
                    desired = Charge(dt, position, target);
                    return true;
                case stunned:
                    if (phaseClock >= stunTime) Enter(0);
                    return true;
                case whirling:
                    if (phaseClock >= whirlTime * 0.5f && phaseClock <= whirlTime * 0.78f) Whirl(position);
                    if (phaseClock >= whirlTime) Enter(0);
                    return true;
                case bursting:
                    if (phaseClock < burstTime) return true;
                    Enter(0);
                    slamWait = 0.4f;
                    return true;
            }
            if (target == null) return false;
            enemy.HoldAttack(1f);
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            float angle = Vector3.Angle(enemy.facing, Flat(offset));
            bool sees = Mathf.Abs(offset.y) < 2.6f && enemy.Reaches(target);
            cornered = sees && distance < whirlRadius && angle > 95f ? cornered + dt : Mathf.Max(0f, cornered - dt);
            if (cornered > whirlPatience && whirlWait <= 0f)
            {
                cornered = 0f;
                whirlWait = 4f;
                struck.Clear();
                Enter(whirling);
                CryRpc(SfxId.BulwarkHurt, 0.9f, 0.9f);
                return true;
            }
            if (sees && slamWait <= 0f && distance <= slamRange && angle < 48f)
            {
                slammed = false;
                slamWait = slamTime + Random.Range(slamPause.x, slamPause.y);
                Enter(slamming);
                CryRpc(SfxId.BulwarkVoice, 1f, 1.25f);
                return true;
            }
            if (!sees || chargeWait > 0f || distance < chargeRange.x || distance > chargeRange.y || !Clear(position, target.transform.position)) return false;
            chargeWait = Random.Range(chargePause.x, chargePause.y);
            Enter(bracing);
            CryRpc(SfxId.BulwarkRoar, 1f, Random.Range(0.97f, 1.04f));
            return true;
        }

        static bool Clear(Vector3 from, Vector3 to)
        {
            Vector3 offset = Flat(to - from);
            return !Physics.SphereCast(from + Vector3.up * 1.25f, 0.65f, offset.normalized, out RaycastHit hit, Mathf.Max(0f, offset.magnitude - 1f), Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) || hit.normal.y > 0.6f;
        }

        Vector3 Charge(float dt, Vector3 position, PlayerAgent target)
        {
            if (target != null)
            {
                Vector3 want = Flat(target.transform.position - position).normalized;
                if (Vector3.Dot(want, way) > 0.3f) way = Vector3.RotateTowards(way, want, chargeTurn * dt, 0f);
            }
            enemy.FaceNow(way);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player) || struck.Contains(player.OwnerClientId)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 2f || Flat(offset).magnitude > 1.75f || Vector3.Dot(Flat(offset), way) < -0.1f || !enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                Vector3 aside = Vector3.Cross(Vector3.up, way) * (Vector3.Dot(offset, Vector3.Cross(Vector3.up, way)) >= 0f ? 1f : -1f);
                if (enemy.Hurt(player, chargeDamage, way, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock((way + aside * 0.8f).normalized * 8f + Vector3.up * 3f);
                CryRpc(SfxId.BulwarkClang, 1f, 0.7f);
            }
            bool wall = Physics.SphereCast(position + Vector3.up * 1.2f, 0.5f, way, out RaycastHit hit, enemy.radius + 0.75f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.55f;
            if (wall && phaseClock > 0.2f)
            {
                Enter(stunned);
                CrashRpc(hit.point, hit.normal);
                return Vector3.zero;
            }
            if (phaseClock < chargeTime) return way * chargeSpeed;
            Enter(0);
            slamWait = Mathf.Max(slamWait, 0.6f);
            return Vector3.zero;
        }

        void Slam()
        {
            slammed = true;
            Vector3 point = GroundBelow(transform.position + enemy.facing * slamAhead);
            SlamRpc(point);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - point;
                float distance = Flat(offset).magnitude;
                if (distance > slamRadius || Mathf.Abs(offset.y) > 1.6f || !enemy.Reaches(player)) continue;
                Vector3 push = distance > 0.1f ? Flat(offset) / distance : enemy.facing;
                if (enemy.Hurt(player, slamDamage * Mathf.Lerp(1f, 0.55f, distance / slamRadius), push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 7f + Vector3.up * 3.5f);
            }
        }

        void Whirl(Vector3 position)
        {
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player) || struck.Contains(player.OwnerClientId)) continue;
                Vector3 offset = player.transform.position - position;
                if (Flat(offset).magnitude > whirlRadius || Mathf.Abs(offset.y) > 2f || !enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                Vector3 push = Flat(offset).normalized;
                if (enemy.Hurt(player, whirlDamage, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 7.5f + Vector3.up * 2.5f);
                CryRpc(SfxId.BulwarkClang, 1f, 0.75f);
            }
        }

        bool Bare()
        {
            float t = phaseClock;
            switch (phase.Value)
            {
                case slamming: return t > slamTime * 0.12f && t < slamTime * 0.47f;
                case bracing: return t > braceTime * 0.15f && t < braceTime * 0.62f;
                case stunned: return t > 0.1f && t < stunTime * 0.9f;
                case bursting: return true;
                case whirling: return t > whirlTime * 0.45f && t < whirlTime * 0.8f;
                default: return false;
            }
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (info.source == DamageSource.Poison || info.source == DamageSource.Fire) return Endure(info, amount);
            bool blast = info.source == DamageSource.Explosion;
            Vector3 toward = blast ? Flat(info.point - transform.position) : -Flat(info.direction);
            if (toward.sqrMagnitude < 0.0001f) toward = Flat(info.point - transform.position);
            float angle = Vector3.Angle(enemy.facing, toward);
            if (angle < guardAngle)
            {
                if (Bare()) return Endure(info, amount * openShare);
                if (blast) return Endure(info, amount * blastShare);
                quietHit = true;
                if (Time.time >= clangTime)
                {
                    clangTime = Time.time + 0.05f;
                    ClangRpc(info.point, info.direction);
                }
                return Endure(info, amount * guardShare, false);
            }
            return Endure(info, amount * (angle > 118f ? backShare : sideShare));
        }

        float Endure(DamageInfo info, float amount, bool cries = true)
        {
            if (cries) base.ServerFilterDamage(info, amount);
            float left = enemy.health.Value - amount;
            if (left <= 0f || burst >= 2) return amount;
            float mark = enemy.healthMax.Value * (2 - burst) / 3f;
            if (left > mark) return amount;
            BurstRpc((byte)burst);
            burst++;
            chargeWait = Mathf.Max(chargeWait, 2f);
            Enter(bursting);
            return Mathf.Min(amount, enemy.health.Value - mark * 0.98f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void ClangRpc(Vector3 point, Vector3 direction)
        {
            if (clangVfx != null) Vfx.Spawn(clangVfx, point, direction.sqrMagnitude > 0.001f ? Quaternion.LookRotation(-direction) : Quaternion.identity);
            Sfx.PlayAt(SfxId.BulwarkClang, point, 0.8f, Random.Range(0.92f, 1.1f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SlamRpc(Vector3 point)
        {
            if (slamVfx != null) Vfx.Spawn(slamVfx, point + Vector3.up * 0.05f, Quaternion.identity);
            Sfx.PlayAt(SfxId.BulwarkSlam, point, 1f, Random.Range(0.96f, 1.04f));
            Shake(0.55f, 13f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CrashRpc(Vector3 point, Vector3 normal)
        {
            if (crashVfx != null) Vfx.Spawn(crashVfx, point, Quaternion.LookRotation(normal));
            Sfx.PlayAt(SfxId.BulwarkSlam, point, 1f, 1.12f);
            Shake(0.45f, 14f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BurstRpc(byte index)
        {
            Transform sac = index < sacs.Length ? sacs[index] : transform;
            if (burstVfx != null) Vfx.Spawn(burstVfx, sac.position, Quaternion.LookRotation(-transform.forward));
            Sfx.PlayAt(SfxId.BulwarkSac, sac.position, 1f, Random.Range(0.96f, 1.05f));
        }

        void Shake(float amount, float range)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null) return;
            float distance = Vector3.Distance(local.transform.position, transform.position);
            if (distance < range) local.cameraRig.AddShake(amount * (1f - distance / range));
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == charging ? EnemyAnim.Move : phase.Value != 0 ? EnemyAnim.Idle : next;

        protected override void ShowPhase(byte value)
        {
            if (look.isDead) return;
            switch (value)
            {
                case slamming:
                    body.Play("pancada", 0.1f, body.Length("pancada") / slamTime);
                    Telegraph(BossTelegraphShape.Circle, GroundBelow(transform.position + transform.forward * slamAhead) + Vector3.up * 0.05f, slamRadius, slamTime * slamContact, tone);
                    break;
                case bracing: body.Play("preparo", 0.1f, body.Length("preparo") / braceTime); break;
                case charging: body.Play("investida", 0.1f, chargeSpeed / 3.4f * body.Length("investida")); break;
                case stunned: body.Play("tonto", 0.05f, body.Length("tonto") / stunTime); break;
                case whirling: body.Play("giro", 0.08f, body.Length("giro") / whirlTime); break;
                case bursting: body.Play("estouro", 0.05f, body.Length("estouro") / burstTime); break;
                default: body.Stop(0.2f); break;
            }
        }

        protected override void Marked(string mark)
        {
            if (mark == "passo")
            {
                Sfx.PlayAt(SfxId.BulwarkStep, transform.position, 0.8f, Random.Range(0.94f, 1.06f));
                Shake(phase.Value == charging ? 0.14f : 0.07f, 11f);
            }
            else if (mark == "cai")
            {
                Sfx.PlayAt(SfxId.BulwarkSlam, transform.position, 0.8f, 0.8f);
                Shake(0.35f, 14f);
            }
            else if (mark == "joelho") Sfx.PlayAt(SfxId.BulwarkStep, transform.position, 1f, 0.8f);
        }

        protected override void Behold(float dt) => body.gazeWeight = 0f;

        protected override void Move(float dt)
        {
            float warn = phase.Value == bracing ? Mathf.Clamp01(phaseAge / braceTime) * (1.1f + Mathf.Sin(Time.time * 34f) * 0.3f) : phase.Value == slamming && phaseAge < slamTime * slamContact ? 0.8f * phaseAge / (slamTime * slamContact) : phase.Value == charging ? 0.9f : phase.Value == stunned ? -0.35f + 0.25f * Mathf.Sin(Time.time * 9f) : 0f;
            body.shine = 1f + warn + Mathf.Sin(Time.time * 1.9f) * 0.12f;
            if (hump != null) TrackHead(hump, humpOffset);
        }

        protected override void Animate(float dt)
        {
            base.Animate(dt);
            int spent = look.isDead ? 3 : Spent();
            for (int i = 0; i < sacs.Length; i++)
            {
                deflated[i] = Mathf.MoveTowards(deflated[i], i < spent ? 1f : 0f, dt * (look.isDead ? 0.6f : 7f));
                if (deflated[i] > 0f && sacs[i] != null) sacs[i].localScale *= Mathf.Lerp(1f, 0.45f, deflated[i]);
            }
        }
    }
}
