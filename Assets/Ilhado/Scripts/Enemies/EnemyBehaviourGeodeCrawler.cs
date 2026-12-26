using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourGeodeCrawler : EnemyBehaviour
    {
        const byte charging = 1;
        const byte releasing = 2;
        const byte curling = 3;
        const byte rolling = 4;
        const byte dazed = 5;
        const byte biting = 6;
        const int wallMask = Layers.worldMask | Layers.structureMask;
        const float curlClip = 0.62f;
        const float openClip = 0.6f;
        const string pickaxe = "picareta";

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly Color shardLight = new Color(1f, 0.46f, 0.82f);
        static readonly Color shardDark = new Color(0.52f, 0.3f, 0.96f);
        static readonly List<ParticleSystem> painted = new List<ParticleSystem>(6);
        static readonly Color[] tones = { Color.white, new Color(0.46f, 1.62f, 1.2f), new Color(1.08f, 1.4f, 0.42f), new Color(0.66f, 0.98f, 1.26f), Color.white };

        public float shardHealth = 24f;
        public float shardLeak = 0.15f;
        public float rockShare = 0.5f;
        public float coreWeakness = 1.35f;
        public float burstRange = 8.5f;
        public Vector2 burstPause = new Vector2(5.5f, 8f);
        public float chargeTime = 1.15f;
        public float hurriedCharge = 0.75f;
        public float releaseTime = 0.75f;
        public float shardReach = 12f;
        public float shardSpeed = 18f;
        public float shardDamage = 14f;
        public Vector2 rollRange = new Vector2(5f, 17f);
        public Vector2 rollPause = new Vector2(6.5f, 10f);
        public float curlTime = 1.1f;
        public float rollSpeed = 12f;
        public float rollTime = 1.55f;
        public float rollSteer = 0.35f;
        public float rollWidth = 0.95f;
        public float rollDamage = 26f;
        public float ballHeight = 0.7f;
        public Vector3 ballCenter = new Vector3(0f, 0.4f, 0.01f);
        public float crashDaze = 3f;
        public float missDaze = 1.5f;
        public float biteRange = 2.35f;
        public float biteTime = 1f;
        public float biteMark = 0.6f;
        public float biteDamage = 18f;
        public float regrowDelay = 9f;
        public Color dangerColor = new Color(1f, 0.36f, 0.72f, 1f);
        public Transform[] shards = new Transform[0];
        public BoxCollider[] shardHits = new BoxCollider[0];
        public float[] shardTurns = new float[0];
        public Renderer crystals;
        public EnemyDart dartPrefab;
        public GameObject breakVfx;
        public GameObject chipVfx;
        public GameObject crashVfx;
        public GameObject flareVfx;
        public ParticleSystem grind;

        readonly NetworkVariable<byte> broken = new NetworkVariable<byte>(0);
        readonly HashSet<ulong> struck = new HashSet<ulong>();

        BeastBody body;
        MaterialPropertyBlock block;
        float[] shardLife;
        float[] shardGrow;
        Vector3 way;
        float burstWait = 2.5f;
        float rollWait = 1.5f;
        float biteWait;
        float dazeLength;
        float calm;
        float chargeLength;
        float chipTimer;
        bool again;
        bool landed;
        float slopeFollow;
        float ball;
        float spin;
        float spinSpeed;
        float glow = 1f;
        float crawl;
        float size = 1f;

        Color tone => tones[enemy.lookSeed / 7 % tones.Length];
        public int brokenCount => Count(broken.Value);
        public override bool passesPlayers => phase.Value == rolling;
        public override bool holdsCourse => phase.Value == rolling;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
            slopeFollow = body.slopeFollow;
            shardLife = new float[shards.Length];
            shardGrow = new float[shards.Length];
            Slim(0.55f, 1.15f);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
            body.Crown("nucleo");
            for (int i = 0; i < shardHits.Length; i++) body.Cling(shardHits[i], "caco" + i);
            for (int i = 0; i < shards.Length; i++)
            {
                shardLife[i] = shardHealth * size;
                shardGrow[i] = 1f;
            }
            if (IsServer) broken.Value = 0;
            broken.OnValueChanged += OnBroken;
            OnBroken(0, broken.Value);
            Tint(tone);
        }

        public override void OnNetworkDespawn()
        {
            broken.OnValueChanged -= OnBroken;
            base.OnNetworkDespawn();
        }

        void Tint(Color tone)
        {
            body.Tone(0, tone);
            body.Tone(1, tone);
            if (crystals == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            Material source = crystals.sharedMaterial;
            crystals.GetPropertyBlock(block);
            block.SetColor(baseColorId, source.GetColor(baseColorId) * tone);
            block.SetColor(emissionId, source.GetColor(emissionId) * tone);
            crystals.SetPropertyBlock(block);
        }

        void Burst(GameObject prefab, Vector3 at, Quaternion turn, float scale)
        {
            GameObject shown = BossFx.Spawn(prefab, at, turn, scale);
            if (shown == null) return;
            Color light = Solid(shardLight * tone);
            Color dark = Solid(shardDark * tone);
            shown.GetComponentsInChildren(true, painted);
            for (int i = 0; i < painted.Count; i++)
            {
                ParticleSystem.MainModule main = painted[i].main;
                string part = painted[i].name;
                if (part == "Lascas") main.startColor = new ParticleSystem.MinMaxGradient(light, dark);
                else if (part == "Cacos") main.startColor = new ParticleSystem.MinMaxGradient(Color.Lerp(light, Color.white, 0.5f), light);
                else if (part == "Brilhos") main.startColor = new ParticleSystem.MinMaxGradient(Color.white, light);
                else if (part == "Clarao") main.startColor = new ParticleSystem.MinMaxGradient(light, Color.Lerp(light, Color.white, 0.4f));
            }
            painted.Clear();
        }

        static Color Solid(Color value) => new Color(Mathf.Clamp01(value.r), Mathf.Clamp01(value.g), Mathf.Clamp01(value.b), 1f);

        public override void Enlarge(float scale)
        {
            size = scale;
            burstRange *= scale * 0.8f;
            biteRange *= scale * 0.9f;
            rollRange.x *= 1.3f;
            rollWidth *= scale * 0.8f;
            shardReach *= 1.4f;
            for (int i = 0; i < shardLife.Length; i++) shardLife[i] = shardHealth * scale;
        }

        static int Count(int mask)
        {
            int count = 0;
            for (; mask != 0; mask &= mask - 1) count++;
            return count;
        }

        bool Whole(int index) => (broken.Value & 1 << index) == 0;

        void OnBroken(byte previous, byte current)
        {
            for (int i = 0; i < shardHits.Length; i++) if (shardHits[i] != null) shardHits[i].enabled = (current & 1 << i) == 0;
            for (int i = 0; i < shardGrow.Length; i++) if ((current & 1 << i) != 0) shardGrow[i] = 0f;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (burstWait > 0f) burstWait -= dt;
            if (rollWait > 0f) rollWait -= dt;
            if (biteWait > 0f) biteWait -= dt;
            if (chipTimer > 0f) chipTimer -= dt;
            PlayerAgent target = enemy.target;
            Regrow(dt, target);
            switch (phase.Value)
            {
                case charging:
                    if (phaseClock >= chargeLength) Release(position);
                    return true;
                case releasing:
                    if (phaseClock < releaseTime) return true;
                    if (again && target != null && brokenCount < shards.Length)
                    {
                        again = false;
                        enemy.FaceNow(Quaternion.Euler(0f, 22.5f, 0f) * enemy.facing);
                        BeginCharge(position, hurriedCharge);
                        return true;
                    }
                    Enter(0);
                    return true;
                case curling:
                    enemy.Face(way);
                    if (phaseClock < curlTime) return true;
                    struck.Clear();
                    Enter(rolling);
                    CryRpc(SfxId.CrystalCharge, 0.8f, 1.3f);
                    return true;
                case rolling:
                    Roll(dt, position);
                    return true;
                case dazed:
                    if (phaseClock >= dazeLength) Enter(0);
                    return true;
                case biting:
                    if (target != null && phaseClock < biteMark - 0.18f) enemy.Face(target.transform.position - position);
                    if (phaseClock > biteMark - 0.12f && phaseClock < biteMark + 0.06f) desired = enemy.facing * 4.5f;
                    if (!landed && phaseClock >= biteMark) Snap(position);
                    if (phaseClock >= biteTime) Enter(0);
                    return true;
            }
            if (target == null) return false;
            enemy.HoldAttack(0.5f);
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            if (enemy.isStaggered || Mathf.Abs(offset.y) > 2.4f || !enemy.Reaches(target)) return false;
            int left = shards.Length - brokenCount;
            if (burstWait <= 0f && left >= 2 && distance < burstRange && enemy.isGrounded)
            {
                burstWait = enemy.TrialRest(Random.Range(burstPause.x, burstPause.y), chargeTime);
                again = enemy.health01 < 0.5f && left >= 3;
                BeginCharge(position, chargeTime);
                return true;
            }
            if (biteWait <= 0f && distance < biteRange && Vector3.Angle(enemy.facing, Flat(offset)) < 55f)
            {
                biteWait = enemy.TrialRest(biteTime + Random.Range(0.35f, 0.8f), biteMark);
                landed = false;
                Enter(biting);
                CryRpc(SfxId.CrystalCrawl, 1f, 0.7f);
                return true;
            }
            if (rollWait > 0f || distance < rollRange.x || distance > rollRange.y || !enemy.isGrounded || !Clear(position, target.transform.position)) return false;
            rollWait = enemy.TrialRest(Random.Range(rollPause.x, rollPause.y), curlTime);
            way = Flat(target.transform.position + Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * 0.55f, 3f) - position).normalized;
            Enter(curling);
            LineRpc(position, position + way * Mathf.Min(distance + 4f, rollSpeed * rollTime * 0.85f), rollWidth * 1.7f, curlTime + 0.1f);
            CryRpc(SfxId.CrystalCharge, 1f, 0.85f);
            return true;
        }

        public void ServerHurry()
        {
            rollWait = 0f;
            burstWait = 0f;
            biteWait = 0f;
        }

        void Regrow(float dt, PlayerAgent target)
        {
            calm = target == null ? calm + dt : 0f;
            if (calm < regrowDelay || broken.Value == 0) return;
            calm -= 1.4f;
            for (int i = 0; i < shards.Length; i++)
            {
                if (Whole(i)) continue;
                shardLife[i] = shardHealth * size;
                broken.Value = (byte)(broken.Value & ~(1 << i));
                return;
            }
        }

        static bool Clear(Vector3 from, Vector3 to)
        {
            Vector3 offset = Flat(to - from);
            return !Physics.SphereCast(from + Vector3.up * 0.9f, 0.5f, offset.normalized, out RaycastHit hit, Mathf.Max(0f, offset.magnitude - 0.9f), wallMask, QueryTriggerInteraction.Ignore) || hit.normal.y > 0.6f;
        }

        Vector3 ShardWay(int index) => Quaternion.Euler(0f, shardTurns[index], 0f) * enemy.facing;

        void BeginCharge(Vector3 position, float seconds)
        {
            chargeLength = seconds;
            Enter(charging);
            ChargeRpc(position, enemy.facing, seconds);
        }

        void Release(Vector3 position)
        {
            Enter(releasing);
            byte mask = 0;
            Vector3 from = position + Vector3.up * (0.85f * size);
            for (int i = 0; i < shards.Length; i++)
            {
                if (!Whole(i)) continue;
                mask |= (byte)(1 << i);
                EnemyVolley.ServerFire(from + ShardWay(i) * (0.5f * size), ShardWay(i) * shardSpeed, shardReach / shardSpeed, 0.3f * size, shardDamage, 3f, enemy.attackerId);
            }
            ReleaseRpc(from, enemy.facing, mask);
        }

        void Snap(Vector3 position)
        {
            landed = true;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                if (Mathf.Abs(offset.y) > 1.7f * size || Flat(offset).magnitude > biteRange + 0.35f || Vector3.Angle(enemy.facing, Flat(offset)) > 58f || !enemy.Reaches(player)) continue;
                if (enemy.Hurt(player, biteDamage, enemy.facing, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(enemy.facing * 3.2f + Vector3.up);
                CryRpc(SfxId.MeleeHit, 0.9f, 1.15f);
            }
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (phase.Value != rolling) return false;
            Vector3 step = enemy.StayOnLand(position, way * (rollSpeed * enemy.speedScale * dt));
            enemy.Glide(step / Mathf.Max(dt, 0.0001f) + Vector3.down * 7f, dt);
            return true;
        }

        void Roll(float dt, Vector3 position)
        {
            PlayerAgent target = enemy.target;
            if (target != null && struck.Count == 0)
            {
                Vector3 want = Flat(target.transform.position - position).normalized;
                if (Vector3.Dot(want, way) > 0.4f) way = Vector3.RotateTowards(way, want, rollSteer * dt, 0f);
            }
            enemy.Face(way);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || struck.Contains(player.OwnerClientId) || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - position;
                Vector3 flat = Flat(offset);
                float along = Vector3.Dot(flat, way);
                if (offset.y < -1.2f || offset.y > 1.35f * size || along < -0.5f || along > 1.15f * size || (flat - way * along).magnitude > rollWidth || !enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                if (enemy.Hurt(player, rollDamage, way, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock((way + Vector3.Cross(Vector3.up, way) * (Vector3.Dot(flat, Vector3.Cross(Vector3.up, way)) > 0f ? 0.5f : -0.5f)).normalized * 7f + Vector3.up * 3f);
                CryRpc(SfxId.MeleeHit, 1f, 0.75f);
            }
            if (phaseClock > 0.12f && Physics.SphereCast(position + Vector3.up * (0.8f * size), 0.42f, way, out RaycastHit wall, enemy.radius + 0.5f * size, wallMask, QueryTriggerInteraction.Ignore) && wall.normal.y < 0.5f)
            {
                Smash(wall);
                Daze(crashDaze);
                CrashRpc(wall.point, wall.normal);
                return;
            }
            if (phaseClock >= rollTime) Daze(missDaze);
        }

        void Smash(RaycastHit wall)
        {
            StructurePiece piece = wall.collider.GetComponentInParent<StructurePiece>();
            if (piece == null || !piece.isAlive || !BuildingSystem.CommonEnemyCanBreak(piece) || !enemy.TargetOwns(piece)) return;
            piece.ApplyDamage(new DamageInfo(rollDamage * enemy.structureDamageMultiplier, wall.point, way, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, enemy.attackerId, 0));
        }

        void Daze(float seconds)
        {
            enemy.Halt();
            dazeLength = enemy.isTrial ? seconds * 1.15f : seconds;
            burstWait = Mathf.Max(burstWait, 1.2f);
            Enter(dazed);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (info.source == DamageSource.Poison) return amount;
            bool open = phase.Value == dazed;
            if (info.source == DamageSource.Explosion)
            {
                int near = ShardAt(info.point, 99f);
                for (int k = 0; k < 3 && near >= 0; k++)
                {
                    Break(near, info.direction);
                    near = ShardAt(info.point, 99f);
                }
                if (phase.Value == rolling || phase.Value == curling) Daze(missDaze);
                return amount * (open ? 1.2f : 0.8f);
            }
            if (info.source != DamageSource.Bullet && info.source != DamageSource.Melee) return amount;
            if (phase.Value == rolling || phase.Value == curling && phaseClock > 0.35f)
            {
                quietHit = true;
                Chip(info, 0.8f);
                return amount * 0.2f;
            }
            if (open) return amount * (info.critical ? coreWeakness : 1.1f);
            int shard = ShardAt(info.point, info.source == DamageSource.Melee ? 0.55f : 0.16f);
            if (shard >= 0)
            {
                quietHit = true;
                shardLife[shard] -= amount * (Mines(info) ? 4f : 1f);
                if (shardLife[shard] <= 0f) Break(shard, info.direction);
                else Chip(info, 1.35f);
                return amount * shardLeak;
            }
            return info.critical ? amount * coreWeakness : amount * Mathf.Lerp(rockShare, 1f, brokenCount / (float)Mathf.Max(1, shards.Length));
        }

        static bool Mines(DamageInfo info)
        {
            ItemDefinition tool = info.weaponItem != 0 && Game.items != null ? Game.items.Get(info.weaponItem) : null;
            return tool != null && tool.id.StartsWith(pickaxe);
        }

        int ShardAt(Vector3 point, float reach)
        {
            Vector3 local = transform.InverseTransformPoint(point);
            int best = -1;
            float limit = reach;
            for (int i = 0; i < shardHits.Length; i++)
            {
                if (!Whole(i) || shardHits[i] == null) continue;
                Vector3 off = local - shardHits[i].center;
                Vector3 half = shardHits[i].size * 0.5f;
                var outside = new Vector3(Mathf.Max(0f, Mathf.Abs(off.x) - half.x), Mathf.Max(0f, Mathf.Abs(off.y) - half.y), Mathf.Max(0f, Mathf.Abs(off.z) - half.z));
                float distance = outside.magnitude + off.magnitude * 0.02f;
                if (distance >= limit) continue;
                limit = distance;
                best = i;
            }
            return best;
        }

        void Break(int index, Vector3 direction)
        {
            broken.Value |= (byte)(1 << index);
            shardLife[index] = 0f;
            BreakRpc((byte)index, direction);
            if (phase.Value == 0) enemy.Daze(0.4f);
            if (Random.value < 0.3f && Game.items != null) WorldItem.ServerSpawn(Game.items.Create("pedra", Random.Range(2, 5)), transform.TransformPoint(shardHits[index].center) + Vector3.up * 0.2f);
        }

        void Chip(DamageInfo info, float pitch)
        {
            if (chipTimer > 0f) return;
            chipTimer = 0.07f;
            ChipRpc(info.point, -info.direction, pitch);
        }

        public override void ServerDied(DamageInfo info)
        {
            byte left = (byte)(~broken.Value & 255);
            broken.Value = 255;
            ShatterRpc(left);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LineRpc(Vector3 origin, Vector3 end, float width, float seconds) => BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Line, origin = origin, target = end, size = width, seconds = seconds, color = dangerColor });

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ChargeRpc(Vector3 position, Vector3 facing, float seconds)
        {
            for (int i = 0; i < shards.Length; i++)
            {
                if (!Whole(i)) continue;
                Vector3 toward = Quaternion.Euler(0f, shardTurns[i], 0f) * facing;
                float reach = EnemyVolley.Reach(position + Vector3.up * 0.8f, toward, shardReach);
                Vector3 end = GroundBelow(position + toward * reach);
                BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Line, origin = position + toward * (0.9f * size), target = end, size = 0.62f * size, seconds = seconds, color = dangerColor });
            }
            Sfx.PlayAt(SfxId.CrystalCharge, enemy.center, 1f, 1.15f / Mathf.Max(0.7f, seconds) * Random.Range(0.97f, 1.03f));
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ReleaseRpc(Vector3 from, Vector3 facing, byte mask)
        {
            Sfx.PlayAt(SfxId.CrystalBreak, from, 1f, 0.85f);
            BossFx.Shake(from, 13f, 0.25f);
            Burst(flareVfx, from, Quaternion.LookRotation(facing), size);
            if (!BossFx.canRender || dartPrefab == null) return;
            for (int i = 0; i < shards.Length; i++)
            {
                if ((mask & 1 << i) == 0) continue;
                Vector3 toward = Quaternion.Euler(0f, shardTurns[i], 0f) * facing;
                Vector3 start = from + toward * (0.5f * size);
                EnemyDart dart = Pools.Spawn(dartPrefab, start, Quaternion.LookRotation(toward));
                if (dart == null) continue;
                dart.transform.localScale = Vector3.one * size;
                dart.Launch(toward * shardSpeed, EnemyVolley.Reach(start, toward, shardReach) / shardSpeed, tone);
            }
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BreakRpc(byte index, Vector3 direction)
        {
            if (index >= shards.Length) return;
            Vector3 at = shards[index].position;
            Burst(breakVfx, at, direction.sqrMagnitude > 0.01f ? Quaternion.LookRotation(direction) : Quaternion.identity, size);
            Sfx.PlayAt(SfxId.CrystalBreak, at, 1f, Random.Range(0.95f, 1.12f));
            if (LocalNear(8f)) BossFx.Shake(at, 9f, 0.12f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void ShatterRpc(byte left)
        {
            for (int i = 0; i < shards.Length; i++) if ((left & 1 << i) != 0) Burst(breakVfx, shards[i].position, shards[i].rotation, size);
            Burst(flareVfx, enemy.center, Quaternion.identity, size);
            Sfx.PlayAt(SfxId.CrystalBreak, enemy.center, 1f, 0.7f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        void ChipRpc(Vector3 point, Vector3 normal, float pitch)
        {
            Vector3 at = (point - enemy.center).sqrMagnitude < 9f * size * size ? point : enemy.center;
            Burst(chipVfx, at, normal.sqrMagnitude > 0.01f ? Quaternion.LookRotation(normal) : Quaternion.identity, 1f);
            Sfx.PlayAt(SfxId.CrystalBreak, at, 0.4f, pitch * Random.Range(1.35f, 1.6f));
            body.Kick(-normal, 2f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void CrashRpc(Vector3 point, Vector3 normal)
        {
            Burst(crashVfx, point, Quaternion.LookRotation(normal), size);
            BossFx.Shake(point, 18f, 0.42f);
            Sfx.PlayAt(SfxId.RockBreak, point, 1f, 1.05f);
            Sfx.PlayAt(SfxId.CrystalBreak, point, 0.9f, 0.8f);
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value == 0 ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            switch (value)
            {
                case charging:
                    body.PlayFor("armar", chargeTime, 0.14f);
                    break;
                case releasing:
                    body.PlayFor("disparar", releaseTime, 0.04f);
                    break;
                case curling:
                    body.PlayFor("enrolar", curlClip, 0.12f);
                    break;
                case rolling:
                    body.Play("bola", 0.05f);
                    break;
                case dazed:
                    body.PlayFor("desenrolar", openClip, 0.06f);
                    break;
                case biting:
                    body.PlayFor("bote", biteTime, 0.1f);
                    break;
                default:
                    body.Stop(0.28f);
                    break;
            }
            if (grind == null) return;
            if (value == rolling || value == curling) grind.Play();
            else grind.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        protected override void Animate(float dt)
        {
            bool dead = look.isDead;
            Shine(dt, dead);
            if (dead)
            {
                if (grind != null && grind.isEmitting) grind.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                ball = 0f;
                body.slopeFollow = slopeFollow;
                look.poseOffset = Vector3.zero;
                body.Fall(dt);
                Seat(dt);
                return;
            }
            byte now = phase.Value;
            if (now == curling && phaseAge > curlClip && body.action != "bola") body.Play("bola", 0.05f);
            if (now == dazed && phaseAge > openClip && body.action != "tonto") body.Play("tonto", 0.2f);
            bool round = now == rolling || now == curling && phaseAge > curlClip * 0.55f;
            ball = Mathf.MoveTowards(ball, round ? 1f : 0f, dt * (round ? 6f : 4.5f));
            body.slopeFollow = ball > 0.01f ? 0f : slopeFollow;
            body.gazeWeight = now == 0 ? 1f : 0f;
            body.Tick(dt);
            Tumble(now, dt);
            Seat(dt);
            Scrape(dt);
        }

        void Tumble(byte now, float dt)
        {
            float reach = ballHeight * size;
            float wanted = now == rolling ? look.planarVelocity.magnitude / reach * Mathf.Rad2Deg : now == curling && phaseAge > curlClip ? Mathf.Lerp(120f, 1080f, Mathf.InverseLerp(curlClip, curlTime, phaseAge)) : 0f;
            spinSpeed = Mathf.MoveTowards(spinSpeed, wanted, dt * 5200f);
            if (ball <= 0.001f)
            {
                spin = 0f;
                look.poseOffset = Vector3.zero;
                return;
            }
            if (now == rolling || now == curling) spin = Mathf.Repeat(spin + spinSpeed * dt, 360f);
            else spin = Mathf.MoveTowardsAngle(spin, 0f, dt * 1100f);
            Quaternion turn = Quaternion.Euler(spin, 0f, 0f);
            Vector3 lifted = Vector3.up * ballHeight - turn * ballCenter;
            Vector3 low = ballCenter - turn * ballCenter;
            look.poseTilt = turn;
            look.poseOffset = Vector3.Lerp(low, lifted, ball) * look.poseScale.x;
        }

        void Seat(float dt)
        {
            float shiver = phase.Value == charging ? Mathf.Clamp01(phaseAge / chargeTime) : 0f;
            for (int i = 0; i < shards.Length; i++)
            {
                bool whole = Whole(i);
                shardGrow[i] = whole ? Mathf.MoveTowards(shardGrow[i], 1f, dt * 0.9f) : 0f;
                float grow = shardGrow[i];
                float pulse = shiver > 0f ? 1f + shiver * (0.1f + 0.05f * Mathf.Sin(Time.time * 71f + i * 2.4f)) : 1f;
                shards[i].localScale = grow <= 0f ? Vector3.one * 0.0001f : Vector3.one * (grow * pulse);
            }
        }

        void Shine(float dt, bool dead)
        {
            float goal = 0.75f + Mathf.Sin(Time.time * 2.1f + body.seed) * 0.2f;
            float rate = 4f;
            switch (phase.Value)
            {
                case charging:
                    goal = 1f + 2.6f * Mathf.Clamp01(phaseAge / chargeTime);
                    rate = 9f;
                    break;
                case releasing:
                    goal = phaseAge < 0.15f ? 4f : 0.5f;
                    rate = 22f;
                    break;
                case curling:
                case rolling:
                    goal = 2f;
                    break;
                case dazed:
                    goal = 2.5f + Mathf.Sin(Time.time * 11f) * 0.7f;
                    rate = 14f;
                    break;
            }
            if (dead) goal = 0f;
            glow = Mathf.MoveTowards(glow, goal, dt * (dead ? 2.4f : rate));
            body.Glow(0, glow);
            body.Glow(1, dead ? glow * 0.5f : phase.Value == dazed ? Mathf.PerlinNoise(Time.time * 7f, body.seed) > 0.5f ? 1f : 0.2f : Mathf.Lerp(1f, glow, 0.6f));
        }

        void Scrape(float dt)
        {
            crawl -= dt;
            if (crawl > 0f || phase.Value != rolling || !LocalNear(30f)) return;
            crawl = 0.14f;
            Sfx.PlayAt(SfxId.CrystalCrawl, transform.position, 1f, Random.Range(1.15f, 1.35f));
        }
    }
}
