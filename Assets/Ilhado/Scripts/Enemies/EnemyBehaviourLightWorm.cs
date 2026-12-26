using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace Ilhado
{
    public class EnemyBehaviourLightWorm : EnemyBehaviour
    {
        const byte hidden = 0;
        const byte warning = 1;
        const byte emerging = 2;
        const byte watching = 3;
        const byte charging = 4;
        const byte spitting = 5;
        const byte rearing = 6;
        const byte biting = 7;
        const byte stuck = 8;
        const byte torn = 9;
        const byte diving = 10;
        const ulong nobody = ulong.MaxValue;
        const int solidMask = Layers.worldMask | Layers.structureMask;
        const int samples = 26;
        const int spotTries = 22;

        static readonly Vector3[] curve = new Vector3[samples + 1];
        static readonly float[] lengths = new float[samples + 1];
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        public Transform[] segments = new Transform[0];
        public Transform[] blades = new Transform[0];
        public SphereCollider[] shells = new SphereCollider[0];
        public int[] shellSegments = new int[0];
        public Transform hole;
        public Transform bolus;
        public Renderer[] glows = new Renderer[0];
        public Renderer bolusGlow;
        public Light lamp;
        public ParticleSystem dust;
        public float segmentLength = 0.25f;
        public float rootLift = 0.35f;
        public float senseRange = 17f;
        public float leash = 34f;
        public Vector2 spotRange = new Vector2(3.4f, 9.5f);
        public float underfootShare = 0.35f;
        public float warnTime = 1.05f;
        public float emergeTime = 0.55f;
        public float emergeRadius = 1.25f;
        public float emergeDamage = 20f;
        public Vector2 watchTime = new Vector2(0.7f, 1.3f);
        public float chargeTime = 1.15f;
        public float spitGap = 0.36f;
        public int spitCount = 3;
        public float spitReach = 19f;
        public float seedSpeed = 15f;
        public float seedFuse = 0.95f;
        public float seedRadius = 1.9f;
        public float seedDamage = 21f;
        public float biteRange = 3.3f;
        public float rearTime = 0.68f;
        public float biteTime = 0.2f;
        public float biteRadius = 0.95f;
        public float biteDamage = 25f;
        public float stuckTime = 1.25f;
        public float tearShare = 0.16f;
        public float tornTime = 2.9f;
        public float tornWeakness = 1.5f;
        public float diveTime = 0.55f;
        public Vector2 hideTime = new Vector2(0.7f, 1.5f);
        public float fleeShare = 0.38f;
        public GameObject seedPrefab;
        public GameObject emergeVfx;
        public GameObject oldHolePrefab;
        public GameObject spitVfx;
        public GameObject biteVfx;
        public GameObject tearVfx;
        public GameObject popVfx;
        public Color dangerColor = new Color(1f, 0.24f, 0.28f, 1f);
        public Color seedColor = new Color(0.66f, 0.95f, 1f, 1f);

        readonly NetworkVariable<Vector3> surface = new NetworkVariable<Vector3>(Vector3.up);
        readonly NetworkVariable<ulong> hunted = new NetworkVariable<ulong>(nobody);
        readonly NetworkVariable<Vector3> mark = new NetworkVariable<Vector3>(Vector3.zero);
        readonly Vector3[] spots = new Vector3[17];
        readonly Quaternion[] turns = new Quaternion[17];
        readonly float[] sizes = new float[17];

        NetworkTransform mover;
        Quaternion[] bladeRests;
        MaterialPropertyBlock block;
        Color[] tones;
        Color bolusTone;
        Vector3 head;
        Vector3 axis = Vector3.up;
        Vector3 aim;
        Vector3 lastSide = Vector3.forward;
        float open;
        float holeSize;
        float shine = 1f;
        float throat = 1f;
        float lampPower;
        float wait = 1f;
        float searchTimer;
        float hurtOut;
        float hurtStuck;
        float cry;
        float lostTimer;
        int deeds;
        int spat;
        bool bitten;
        bool struckPrey;
        bool posed;
        bool popped;
        float seed;

        public Vector3 headPoint => head;
        public Vector3 normal => surface.Value.sqrMagnitude > 0.01f ? surface.Value.normalized : Vector3.up;
        public override bool passesPlayers => true;
        public override bool isBusy => phase.Value != watching;
        float size => transform.localScale.x;
        Vector3 mouth => transform.position - normal * rootLift;
        bool isOut => phase.Value >= emerging;

        protected override void Awake()
        {
            base.Awake();
            mover = GetComponent<NetworkTransform>();
            block = new MaterialPropertyBlock();
            bladeRests = new Quaternion[blades.Length];
            for (int i = 0; i < blades.Length; i++) bladeRests[i] = blades[i].localRotation;
            tones = new Color[glows.Length];
            for (int i = 0; i < glows.Length; i++) tones[i] = glows[i].sharedMaterial.GetColor(emissionId);
            if (bolusGlow != null) bolusTone = bolusGlow.sharedMaterial.GetColor(emissionId);
            if (lamp != null) lampPower = lamp.intensity;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            look.frozen = true;
            enemy.SetSolid(false);
            seed = enemy.lookSeed % 97 * 0.61f;
            posed = false;
            popped = false;
            holeSize = 0f;
            if (hole != null) hole.localScale = Vector3.zero;
            Vanish(0f);
        }

        public override void ServerBegin()
        {
            surface.Value = Vector3.up;
            hunted.Value = nobody;
            wait = Random.Range(0.4f, 1.4f);
        }

        public override void Enlarge(float scale)
        {
            segmentLength *= scale;
            biteRange *= scale * 0.9f;
            biteRadius *= 1.5f;
            emergeRadius *= scale * 0.8f;
            seedRadius *= 1.35f;
            rootLift *= scale;
        }

        PlayerAgent Prey() => hunted.Value == nobody ? null : Game.FindPlayer(hunted.Value);

        static Vector3 Chest(PlayerAgent player) => player.transform.position + Vector3.up * 1.05f;

        static bool Clear(Vector3 from, Vector3 to) => !Physics.Linecast(from, to, solidMask, QueryTriggerInteraction.Ignore);

        bool Lost(PlayerAgent prey) => prey == null || !prey.isAlive || IsSheltered(prey) || EnemyBehaviourAlien.Sealed(prey.transform.position) || Planar(prey.transform.position, enemy.home) > leash + 8f;

        bool Sees(PlayerAgent prey) => Clear(mouth + normal * (1.1f * size), Chest(prey)) || Clear(head, Chest(prey));

        PlayerAgent Seek(Vector3 position)
        {
            PlayerAgent best = null;
            float limit = senseRange * senseRange;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (Lost(player)) continue;
                Vector3 offset = player.transform.position - position;
                offset.y *= 2.4f;
                if (offset.sqrMagnitude >= limit) continue;
                limit = offset.sqrMagnitude;
                best = player;
            }
            return best;
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (wait > 0f) wait -= dt;
            if (cry > 0f) cry -= dt;
            PlayerAgent prey = Prey();
            bool lost = Lost(prey);
            switch (phase.Value)
            {
                case hidden:
                    Lurk(dt, position);
                    return true;
                case warning:
                    if (phaseClock < warnTime) return true;
                    Burst();
                    Enter(emerging);
                    return true;
                case emerging:
                    if (phaseClock < emergeTime) return true;
                    wait = Random.Range(watchTime.x, watchTime.y) * 0.6f;
                    deeds = 0;
                    hurtOut = 0f;
                    lostTimer = 0f;
                    Enter(watching);
                    return true;
                case watching:
                    Watch(dt, prey, lost);
                    return true;
                case charging:
                    if (lost)
                    {
                        Dive();
                        return true;
                    }
                    if (phaseClock < chargeTime) return true;
                    spat = 0;
                    Enter(spitting);
                    return true;
                case spitting:
                    if (!lost && spat < spitCount && phaseClock >= spat * spitGap)
                    {
                        Spit(prey, spat);
                        spat++;
                    }
                    if (phaseClock < spitCount * spitGap + 0.25f) return true;
                    Done();
                    return true;
                case rearing:
                    if (lost)
                    {
                        Dive();
                        return true;
                    }
                    if (phaseClock < rearTime * 0.55f) AimBite(prey);
                    if (phaseClock < rearTime) return true;
                    bitten = false;
                    struckPrey = false;
                    Enter(biting);
                    return true;
                case biting:
                    if (!bitten && phaseClock >= biteTime * 0.8f) Bite();
                    if (phaseClock < biteTime) return true;
                    hurtStuck = 0f;
                    if (struckPrey) Done();
                    else Enter(stuck);
                    return true;
                case stuck:
                    if (hurtStuck >= enemy.healthMax.Value * tearShare)
                    {
                        Enter(torn);
                        TearRpc();
                        return true;
                    }
                    if (phaseClock >= stuckTime) Done();
                    return true;
                case torn:
                    if (phaseClock >= tornTime) Dive();
                    return true;
                case diving:
                    if (phaseClock < diveTime) return true;
                    wait = Random.Range(hideTime.x, hideTime.y);
                    Enter(hidden);
                    return true;
            }
            return true;
        }

        void Lurk(float dt, Vector3 position)
        {
            if (wait > 0f) return;
            wait = 0.4f;
            PlayerAgent near = Seek(position);
            if (near == null && Planar(position, enemy.home) > 1f) near = Seek(enemy.home);
            if (near == null)
            {
                lostTimer += 0.4f;
                if (lostTimer < 6f || Planar(position, enemy.home) < 0.6f) return;
                hunted.Value = nobody;
                surface.Value = Vector3.up;
                Move(enemy.home + Vector3.up * rootLift);
                return;
            }
            lostTimer = 0f;
            hunted.Value = near.OwnerClientId;
            if (!FindSpot(near, out Vector3 point, out Vector3 facing))
            {
                wait = 0.7f;
                return;
            }
            surface.Value = facing;
            Move(point + facing * rootLift);
            Enter(warning);
            WarnRiseRpc(point, facing);
        }

        void Move(Vector3 point)
        {
            enemy.Halt();
            enemy.Relocate(point);
            if (mover != null) mover.Teleport(transform.position, transform.rotation, transform.localScale);
        }

        bool FindSpot(PlayerAgent prey, out Vector3 point, out Vector3 facing)
        {
            point = Vector3.zero;
            facing = Vector3.up;
            Vector3 feet = prey.transform.position;
            Vector3 chest = Chest(prey);
            float best = float.MinValue;
            if (Random.value < underfootShare)
            {
                Vector3 under = GroundBelow(feet + Vector3.ClampMagnitude(Flat(PlayerVelocity(prey)) * (warnTime * 0.45f), 2.5f));
                if (Mathf.Abs(under.y - feet.y) < 1.2f && Usable(under, Vector3.up))
                {
                    point = under;
                    return true;
                }
            }
            for (int i = 0; i < spotTries; i++)
            {
                Vector3 way = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
                Vector3 candidate;
                Vector3 outward;
                float bonus;
                int kind = i % 3;
                if (kind == 0)
                {
                    candidate = feet + way * Random.Range(spotRange.x, spotRange.y);
                    if (!Physics.Raycast(candidate + Vector3.up * 1.4f, Vector3.down, out RaycastHit floor, 3f, Layers.worldMask, QueryTriggerInteraction.Ignore) || floor.normal.y < 0.86f) continue;
                    candidate = floor.point;
                    outward = Vector3.up;
                    bonus = 0f;
                }
                else if (kind == 1)
                {
                    if (!Physics.Raycast(feet + Vector3.up * Random.Range(1.2f, 2.3f), way, out RaycastHit wall, spotRange.y * 1.35f, Layers.worldMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(wall.normal.y) > 0.35f || wall.distance < 2.2f) continue;
                    candidate = wall.point;
                    outward = wall.normal;
                    bonus = 3.8f;
                }
                else
                {
                    Vector3 below = feet + way * Random.Range(1.5f, spotRange.y * 0.7f);
                    if (!Physics.Raycast(below + Vector3.up * 0.8f, Vector3.up, out RaycastHit roof, 7.2f, Layers.worldMask, QueryTriggerInteraction.Ignore) || roof.normal.y > -0.85f || roof.distance < 1.7f) continue;
                    candidate = roof.point;
                    outward = Vector3.down;
                    bonus = 3.9f;
                }
                if (!Usable(candidate, outward) || !Clear(candidate + outward * (1.1f * size), chest)) continue;
                float gap = Vector3.Distance(candidate, chest);
                float behind = Vector3.Angle(prey.transform.forward, Flat(candidate - feet)) / 180f;
                float worth = bonus - Mathf.Abs(gap - 5.5f) * 0.5f - behind * 2.2f + Random.Range(0f, 2.4f);
                if (worth <= best) continue;
                best = worth;
                point = candidate;
                facing = outward;
            }
            return best > float.MinValue;
        }

        bool Usable(Vector3 point, Vector3 outward)
        {
            if (InSafeZone(point) || EnemyBehaviourAlien.Sealed(point + outward * 0.4f) || Planar(point, enemy.home) > leash) return false;
            if (enemy.isZoneNative && !Deadzone.Contains(point, 0f)) return false;
            Vector3 side = Vector3.Cross(outward, Mathf.Abs(outward.y) > 0.7f ? Vector3.forward : Vector3.up).normalized;
            Vector3 other = Vector3.Cross(outward, side);
            for (int i = 0; i < 4; i++)
            {
                Vector3 edge = point + (i < 2 ? side : other) * (i % 2 == 0 ? 0.36f : -0.36f) * size;
                if (!Physics.Raycast(edge + outward * 0.5f, -outward, out RaycastHit hit, 0.75f, Layers.worldMask, QueryTriggerInteraction.Ignore) || Vector3.Angle(hit.normal, outward) > 24f) return false;
            }
            return !Physics.SphereCast(point + outward * 0.42f, 0.28f, outward, out _, 1.25f * size, solidMask, QueryTriggerInteraction.Ignore);
        }

        void Burst()
        {
            Vector3 center = mouth + normal * 0.6f;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = Chest(player) - center;
                if (offset.magnitude > emergeRadius + 0.55f || !Clear(center, Chest(player))) continue;
                Vector3 push = Flat(offset).sqrMagnitude > 0.01f ? Flat(offset).normalized : -player.transform.forward;
                if (enemy.Hurt(player, emergeDamage, push, DamageSource.Melee) && player.motor != null) player.motor.ServerKnock(push * 4f + Vector3.up * 4.5f);
            }
        }

        void Watch(float dt, PlayerAgent prey, bool lost)
        {
            if (hurtOut > enemy.healthMax.Value * fleeShare || deeds >= 2 && wait <= 0f)
            {
                Dive();
                return;
            }
            bool sees = !lost && Sees(prey);
            lostTimer = sees ? 0f : lostTimer + dt;
            if (lostTimer > 1.6f)
            {
                Dive();
                return;
            }
            if (wait > 0f || !sees || enemy.isStaggered) return;
            float gap = Vector3.Distance(Chest(prey), mouth);
            if (gap < biteRange && Random.value < 0.75f)
            {
                AimBite(prey);
                Enter(rearing);
                CryRpc(SfxId.SpiderHiss, 1f, Random.Range(0.62f, 0.7f));
                return;
            }
            if (gap > spitReach) return;
            Enter(charging);
            CryRpc(SfxId.LumeCast, 0.8f, 0.62f);
        }

        void Done()
        {
            deeds++;
            wait = Random.Range(watchTime.x, watchTime.y);
            Enter(watching);
        }

        void Dive()
        {
            Enter(diving);
            CryRpc(SfxId.Burrow, 0.9f, Random.Range(0.9f, 1f));
        }

        void AimBite(PlayerAgent prey)
        {
            Vector3 goal = Chest(prey) + Vector3.ClampMagnitude(Flat(PlayerVelocity(prey)) * 0.16f, 0.8f) + Vector3.down * 0.35f;
            Vector3 offset = goal - mouth;
            float reach = biteRange + 0.45f * size;
            goal = mouth + Vector3.ClampMagnitude(offset, reach);
            Vector3 from = mouth + normal * (0.9f * size);
            if (Physics.Linecast(from, goal, out RaycastHit hit, solidMask, QueryTriggerInteraction.Ignore)) goal = hit.point;
            else if (Physics.Raycast(goal, Vector3.down, out RaycastHit floor, 1.25f, solidMask, QueryTriggerInteraction.Ignore)) goal = Vector3.Lerp(goal, floor.point, 0.72f);
            if ((goal - mark.Value).sqrMagnitude > 0.01f) mark.Value = goal;
        }

        void Bite()
        {
            bitten = true;
            Vector3 at = mark.Value;
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.isAlive || IsSheltered(player)) continue;
                Vector3 offset = Chest(player) + Vector3.down * 0.3f - at;
                if (offset.magnitude > biteRadius + 0.3f || !Clear(mouth + normal * (0.8f * size), Chest(player))) continue;
                Vector3 push = Flat(at - mouth).sqrMagnitude > 0.01f ? Flat(at - mouth).normalized : Flat(offset).normalized;
                if (!enemy.Hurt(player, biteDamage, push, DamageSource.Melee)) continue;
                struckPrey = true;
                if (player.motor != null) player.motor.ServerKnock(push * 4f + Vector3.up * 1.4f);
            }
            BiteRpc(at, struckPrey);
        }

        void Spit(PlayerAgent prey, int index)
        {
            Vector3 from = head + axis * (0.25f * size);
            if (!Clear(mouth + normal * (0.8f * size), from)) from = mouth + normal * (0.8f * size);
            Vector3 feet = prey.transform.position;
            float flight = Mathf.Clamp(Vector3.Distance(from, feet) / seedSpeed, 0.35f, 1.1f);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(prey)) * (flight + seedFuse * 0.45f), 5f);
            Vector3 goal = feet + (index == 1 ? lead * 0.35f : lead);
            if (index == 2 && lead.sqrMagnitude < 1f) goal += Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * 1.7f;
            goal = GroundBelow(goal) + Vector3.up * 0.12f;
            if (Physics.Linecast(from, goal + Vector3.up * 0.4f, out RaycastHit hit, solidMask, QueryTriggerInteraction.Ignore)) goal = hit.point + hit.normal * 0.12f;
            var path = new EnemyLobPath { from = from, to = goal, arch = Mathf.Lerp(0.25f, 0.8f, Mathf.InverseLerp(4f, 16f, Vector3.Distance(from, goal))), seconds = flight };
            EnemyLob.ServerQueue(goal, flight + seedFuse, new EnemyLobImpact { radius = seedRadius, damage = seedDamage, knockback = 4f, source = DamageSource.Lightning, attackerId = enemy.attackerId });
            SeedRpc(path);
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired) => true;

        public override EnemyAnim ServerPose(EnemyAnim next) => EnemyAnim.Idle;

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (!isOut) return 0f;
            if (phase.Value == torn) amount *= tornWeakness;
            hurtOut += amount;
            if (phase.Value == stuck || phase.Value == biting) hurtStuck += amount;
            if (cry <= 0f && enemy.health.Value > amount)
            {
                cry = Random.Range(0.9f, 1.8f);
                CryRpc(SfxId.SpiderHiss, 0.8f, Random.Range(0.85f, 0.95f));
            }
            return amount;
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void WarnRiseRpc(Vector3 point, Vector3 outward)
        {
            if (outward.y > 0.7f) Telegraph(BossTelegraphShape.Circle, point + Vector3.up * 0.04f, emergeRadius, warnTime, dangerColor);
            Sfx.PlayAt(SfxId.MoleRumble, point, 0.8f, Random.Range(1.25f, 1.4f), 26f);
            Sfx.PlayAt(SfxId.MoleCrack, point, 0.7f, Random.Range(1.1f, 1.25f), 26f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void SeedRpc(EnemyLobPath path)
        {
            Vfx.Spawn(spitVfx, path.from, Quaternion.LookRotation(path.to - path.from));
            Sfx.PlayAt(SfxId.LumeCast, path.from, 1f, Random.Range(1.1f, 1.22f));
            Telegraph(BossTelegraphShape.Circle, GroundBelow(path.to) + Vector3.up * 0.03f, seedRadius, path.seconds + seedFuse, seedColor);
            throat = 0.25f;
            open = 88f;
            if (!BossFx.canRender || seedPrefab == null) return;
            GameObject spawned = Pools.Spawn(seedPrefab, path.from, Quaternion.identity);
            if (spawned != null && spawned.TryGetComponent(out EnemySeedVisual visual)) visual.Launch(path, seedFuse);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void BiteRpc(Vector3 at, bool flesh)
        {
            Sfx.PlayAt(flesh ? SfxId.MeleeHit : SfxId.RockBreak, at, 1f, flesh ? 0.75f : 1.2f);
            if (!flesh) Vfx.Spawn(biteVfx, at, Quaternion.identity);
            BossFx.Shake(at, 10f, 0.25f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void TearRpc()
        {
            Vfx.Spawn(tearVfx, mouth + normal * 0.2f, Quaternion.LookRotation(normal));
            Sfx.PlayAt(SfxId.RockBreak, mouth, 1f, 0.8f);
            Sfx.PlayAt(SfxId.SpiderHiss, head, 1f, 1.15f);
        }

        protected override void ShowPhase(byte value)
        {
            bool shown = value != hidden && value != warning;
            look.hidden = false;
            look.muted = !shown;
            for (int i = 0; i < shells.Length; i++) if (shells[i] != null) shells[i].enabled = shown && enemy.isAlive;
            if (enemy.headHit != null) enemy.headHit.enabled = shown && enemy.isAlive;
            if (dust != null)
            {
                if (value == warning) dust.Play(true);
                else dust.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            if (value == emerging)
            {
                head = mouth;
                axis = normal;
                posed = false;
                Vfx.Spawn(emergeVfx, mouth, Quaternion.FromToRotation(Vector3.up, normal));
                Sfx.PlayAt(SfxId.MoleBreach, mouth, 0.8f, Random.Range(1.3f, 1.45f), 40f);
                Sfx.PlayAt(SfxId.SpiderHiss, mouth, 0.9f, 0.7f);
                BossFx.Shake(mouth, 12f, 0.35f);
            }
            if (value == hidden && holeSize > 0.5f)
            {
                if (oldHolePrefab != null && LocalNear(70f)) Pools.Spawn(oldHolePrefab, mouth, Quaternion.FromToRotation(Vector3.up, normal));
                holeSize = 0f;
            }
        }

        protected override void Animate(float dt)
        {
            byte now = phase.Value;
            holeSize = Mathf.MoveTowards(holeSize, now == hidden && !look.isDead ? 0f : 1f, dt / (now == warning ? warnTime * 0.8f : 0.2f));
            if (hole != null)
            {
                hole.SetPositionAndRotation(mouth, Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.Euler(0f, seed * 57f, 0f));
                float shake = now == warning ? 1f + 0.07f * Mathf.Sin(Time.time * 47f) : 1f;
                hole.localScale = Vector3.one * (holeSize * holeSize * (3f - 2f * holeSize) * shake);
            }
            if (now == hidden && !look.isDead || now == warning)
            {
                Vanish(dt);
                return;
            }
            Pose(dt, now);
            Shine(dt, now);
            Follow();
        }

        void Vanish(float dt)
        {
            for (int i = 0; i < segments.Length; i++) segments[i].localScale = Vector3.zero;
            if (bolus != null) bolus.localScale = Vector3.zero;
            if (lamp != null) lamp.enabled = false;
            head = mouth;
            axis = normal;
            posed = false;
            shine = 1f;
        }

        void Pose(float dt, byte now)
        {
            Vector3 root = mouth;
            Vector3 up = normal;
            PlayerAgent prey = Prey();
            Vector3 wanted = prey != null && prey.isAlive ? Chest(prey) : root + up * 1.4f + transform.forward * 3f;
            aim = aim == Vector3.zero ? wanted : Vector3.Lerp(aim, wanted, 1f - Mathf.Exp(-8f * dt));
            Vector3 toward = aim - root;
            Vector3 aside = toward - up * Vector3.Dot(toward, up);
            aside = aside.sqrMagnitude > 0.04f ? aside.normalized : lastSide;
            lastSide = Vector3.Slerp(lastSide, aside, 1f - Mathf.Exp(-6f * dt)).normalized;
            aside = lastSide;
            Vector3 cross = Vector3.Cross(up, aside).normalized;
            bool wall = Mathf.Abs(up.y) < 0.7f;
            float t = Time.time + seed;
            float high = (wall ? 1.45f : 1.75f) * size;
            Vector3 sway = cross * (Mathf.Sin(t * 1.35f) * 0.24f * size) + up * (Mathf.Sin(t * 2.05f) * 0.1f * size);
            Vector3 goal = root + up * high + aside * (0.38f * size) + sway;
            Vector3 heading = (aim - goal).normalized;
            float mouthOpen = 16f + 8f * Mathf.Sin(t * 2.7f);
            float speed = 7f;
            float lay = 0f;
            float stretchA = 1f;
            float stretchB = 0.8f;
            if (look.isDead)
            {
                Limp(root, up, aside, wall, ref goal, ref heading);
                mouthOpen = 34f;
                speed = 4.5f;
            }
            else
            {
                switch (now)
                {
                    case emerging:
                        float rise = Mathf.Clamp01(phaseAge / emergeTime);
                        float kick = 1f - (1f - rise) * (1f - rise);
                        goal = root + up * ((high * 1.28f + 0.2f * Mathf.Sin(rise * Mathf.PI)) * kick) + aside * (0.1f * kick);
                        heading = Vector3.Slerp(up, (aim - goal).normalized, rise * 0.55f);
                        mouthOpen = 70f * Mathf.Sin(rise * Mathf.PI);
                        speed = 26f;
                        break;
                    case charging:
                        float load = Mathf.Clamp01(phaseAge / chargeTime);
                        goal = root + up * (high * 0.96f) - aside * (0.3f * load * size) + sway * (1f - load) + Random.insideUnitSphere * (0.022f * load);
                        heading = (aim + Vector3.up * 0.4f - goal).normalized;
                        mouthOpen = Mathf.Lerp(10f, 66f, load * load * load);
                        break;
                    case spitting:
                        goal = root + up * high + aside * (0.42f * size) - heading * (throat < 0.6f ? 0.3f : 0f);
                        mouthOpen = 74f;
                        speed = 13f;
                        break;
                    case rearing:
                        float back = Mathf.Clamp01(phaseAge / (rearTime * 0.7f));
                        goal = root + up * (high * 0.92f) - aside * (0.72f * back * size) + Random.insideUnitSphere * (0.03f * back);
                        heading = (mark.Value - goal).normalized;
                        mouthOpen = Mathf.Lerp(16f, 84f, back);
                        speed = 11f;
                        break;
                    case biting:
                        goal = mark.Value;
                        heading = (mark.Value - (root + up * (high * 0.7f))).normalized;
                        mouthOpen = phaseAge < biteTime * 0.75f ? 78f : 6f;
                        speed = 34f;
                        stretchA = 0.75f;
                        stretchB = 0.5f;
                        break;
                    case stuck:
                        float tug = Mathf.Sin(t * 21f) * 0.05f;
                        goal = mark.Value - (mark.Value - root).normalized * (0.1f + tug) + cross * (Mathf.Sin(t * 17f) * 0.04f);
                        heading = (mark.Value - (root + up * (high * 0.8f))).normalized;
                        mouthOpen = 8f;
                        speed = 30f;
                        stretchA = 0.95f + tug * 2f;
                        stretchB = 0.6f;
                        break;
                    case torn:
                        lay = 1f;
                        mouthOpen = 40f + 30f * Mathf.Sin(t * 13f);
                        break;
                    case diving:
                        float sink = Mathf.Clamp01(phaseAge / diveTime);
                        goal = root + up * (high * Mathf.Max(0f, 1f - sink * 1.35f)) + aside * (0.25f * (1f - sink));
                        heading = Vector3.Slerp((aim - goal).normalized, up, sink * 1.4f);
                        mouthOpen = 3f;
                        speed = 17f;
                        break;
                }
            }
            if (!posed)
            {
                head = now == emerging ? root : goal;
                axis = now == emerging ? up : heading;
            }
            head = Vector3.Lerp(head, goal, 1f - Mathf.Exp(-speed * dt));
            axis = Vector3.Slerp(axis, heading, 1f - Mathf.Exp(-(speed + 3f) * dt)).normalized;
            open = Mathf.Lerp(open, mouthOpen, 1f - Mathf.Exp(-(now == biting ? 45f : 14f) * dt));
            throat = Mathf.MoveTowards(throat, 1f, dt * 2.6f);
            if (lay > 0f) Writhe(dt, root, up, aside);
            else Arrange(dt, root, up, wall ? Vector3.down : aside, stretchA, stretchB, now);
            for (int i = 0; i < segments.Length; i++)
            {
                segments[i].SetPositionAndRotation(spots[i], turns[i]);
                segments[i].localScale = Vector3.one * sizes[i];
            }
            posed = true;
            for (int i = 0; i < blades.Length; i++)
            {
                float angle = i * 360f / blades.Length;
                Vector3 hinge = Quaternion.Euler(0f, angle, 0f) * Vector3.right;
                float flutter = open > 20f ? Mathf.Sin(t * 15f + i * 1.7f) * 3f : 0f;
                blades[i].localRotation = bladeRests[i] * Quaternion.AngleAxis(open + flutter, hinge);
            }
        }

        void Limp(Vector3 root, Vector3 up, Vector3 aside, bool wall, ref Vector3 goal, ref Vector3 heading)
        {
            float fall = Mathf.Clamp01(look.deathSeconds / 0.7f);
            fall *= fall;
            Vector3 rest;
            Vector3 way;
            float swing = Mathf.Sin(look.deathSeconds * 4.2f) * Mathf.Exp(-look.deathSeconds * 1.1f);
            if (up.y > 0.7f)
            {
                rest = GroundBelow(root + aside * (1.75f * size) + Vector3.up * 0.6f) + Vector3.up * (0.2f * size);
                way = (aside + Vector3.down * 0.15f).normalized;
            }
            else
            {
                float drop = (wall ? 1.75f : 2.15f) * size;
                rest = root + up * (wall ? 0.42f * size : 0f) + Vector3.down * drop + aside * (swing * 0.35f);
                float floor = GroundBelow(root + up * 0.6f + Vector3.down * drop).y + 0.22f * size;
                rest.y = Mathf.Max(rest.y, floor);
                way = (Vector3.down + aside * swing * 0.4f).normalized;
            }
            goal = Vector3.Lerp(goal, rest, fall);
            heading = Vector3.Slerp(heading, way, fall);
        }

        void Arrange(float dt, Vector3 root, Vector3 up, Vector3 belly, float first, float second, byte now)
        {
            float chord = Vector3.Distance(root, head);
            Vector3 a = root + up * (chord * first);
            Vector3 b = head - axis * (chord * second);
            curve[0] = root;
            lengths[0] = 0f;
            for (int i = 1; i <= samples; i++)
            {
                float t = i / (float)samples;
                float u = 1f - t;
                curve[i] = root * (u * u * u) + a * (3f * u * u * t) + b * (3f * u * t * t) + head * (t * t * t);
                lengths[i] = lengths[i - 1] + Vector3.Distance(curve[i], curve[i - 1]);
            }
            float total = lengths[samples];
            int last = segments.Length - 1;
            float step = Mathf.Max(segmentLength, total / last);
            float bead = -10f;
            if (now == charging) bead = Mathf.Lerp(-0.2f, total, Mathf.Clamp01(phaseAge / chargeTime * 1.02f));
            else if (now == spitting) bead = total * Mathf.Repeat(phaseAge / spitGap, 1f) * 0.35f + total * 0.65f;
            Vector3 z = belly;
            float follow = posed ? 1f - Mathf.Exp(-(now == biting || now == emerging ? 70f : 26f) * dt) : 1f;
            for (int i = 0; i <= last; i++)
            {
                float s = total - (last - i) * step;
                Vector3 place = s <= 0f ? root : Along(s, total);
                Vector3 tangent = i == last ? axis : s <= 0f ? up : (Along(Mathf.Min(total, s + 0.09f), total) - Along(Mathf.Max(0f, s - 0.09f), total)).normalized;
                if (tangent.sqrMagnitude < 0.01f) tangent = up;
                z -= tangent * Vector3.Dot(z, tangent);
                z = z.sqrMagnitude > 0.0025f ? z.normalized : Vector3.Cross(tangent, Vector3.Cross(up, tangent)).normalized;
                if (z.sqrMagnitude < 0.5f) z = Vector3.Cross(tangent, transform.right).normalized;
                Quaternion turn = Quaternion.LookRotation(z, tangent);
                float bulge = 1f + 0.4f * Mathf.Exp(-(s - bead) * (s - bead) / 0.05f) + 0.035f * Mathf.Sin(Time.time * 4f - i * 0.9f);
                float scale = s <= 0f ? 0f : Mathf.Clamp01(0.4f + s * 2.6f / size) * bulge;
                spots[i] = posed ? Vector3.Lerp(spots[i], place, follow) : place;
                turns[i] = posed ? Quaternion.Slerp(turns[i], turn, follow) : turn;
                sizes[i] = posed ? Mathf.Lerp(sizes[i], scale, follow) : scale;
            }
            if (bolus == null) return;
            bool shown = bead > 0.02f && bead < total + 0.05f;
            bolus.position = shown ? Along(Mathf.Clamp(bead, 0f, total), total) : root;
            float pulse = 1f + 0.1f * Mathf.Sin(Time.time * 30f);
            bolus.localScale = shown ? Vector3.one * (pulse * size * Mathf.Clamp01(0.5f + bead)) : Vector3.zero;
        }

        static Vector3 Along(float distance, float total)
        {
            int low = 0;
            int high = samples;
            while (high - low > 1)
            {
                int middle = (low + high) / 2;
                if (lengths[middle] <= distance) low = middle;
                else high = middle;
            }
            float span = lengths[high] - lengths[low];
            return Vector3.Lerp(curve[low], curve[high], span > 0.0001f ? (distance - lengths[low]) / span : 0f);
        }

        void Writhe(float dt, Vector3 root, Vector3 up, Vector3 aside)
        {
            Vector3 outward = Flat(up).sqrMagnitude > 0.2f ? Flat(up).normalized : -aside;
            Vector3 origin = root + (up.y > 0.7f ? Vector3.up * 0.2f : up * 0.55f);
            float floor = GroundBelow(origin + outward * 0.9f).y;
            Vector3 side = Vector3.Cross(Vector3.up, outward);
            int last = segments.Length - 1;
            float t = Time.time + seed;
            float calm = Mathf.Clamp01((tornTime - phaseAge) / 0.5f);
            float slide = Mathf.Clamp01(phaseAge / 0.4f);
            float follow = 1f - Mathf.Exp(-Mathf.Lerp(7f, 18f, slide) * dt);
            Vector3 previous = Vector3.zero;
            for (int i = 0; i <= last; i++)
            {
                float s = (0.35f + i * segmentLength / size * 0.92f) * size;
                float wave = Mathf.Sin(s * 2.7f / size - t * 9.5f) * (0.16f + 0.05f * i / last) * size * (0.4f + 0.6f * calm);
                float flop = Mathf.Max(0f, Mathf.Sin(s * 1.9f / size - t * 7.3f)) * 0.4f * size * calm * Mathf.Sin(Mathf.PI * i / last);
                Vector3 place = root + outward * s + side * (wave * 1.6f);
                place.y = floor + 0.2f * size + flop;
                place = Vector3.Lerp(spots[i], place, follow);
                Vector3 tangent = i == 0 ? outward : (place - previous).normalized;
                if (tangent.sqrMagnitude < 0.01f) tangent = outward;
                Vector3 z = Vector3.down + side * (Mathf.Sin(t * 8f - i * 0.6f) * 0.9f);
                z -= tangent * Vector3.Dot(z, tangent);
                spots[i] = place;
                turns[i] = Quaternion.Slerp(turns[i], Quaternion.LookRotation(z.normalized, tangent), follow);
                sizes[i] = Mathf.Lerp(sizes[i], 1f, follow);
                previous = place;
            }
            head = spots[last];
            axis = turns[last] * Vector3.up;
            if (bolus != null) bolus.localScale = Vector3.zero;
        }

        void Shine(float dt, byte now)
        {
            float goal = 0.95f + 0.12f * Mathf.Sin(Time.time * 2.3f + seed);
            if (now == charging) goal = 1f + 2.1f * Mathf.Clamp01(phaseAge / chargeTime);
            else if (now == spitting) goal = 2.4f;
            else if (now == rearing) goal = 1f + 1.8f * Mathf.Clamp01(phaseAge / rearTime);
            else if (now == torn) goal = 0.55f + 0.5f * Mathf.PerlinNoise(Time.time * 8f, seed);
            else if (now == stuck) goal = 0.7f;
            if (look.isDead) goal = 1.4f * Mathf.Clamp01(1f - look.deathSeconds / 1.8f) * (0.6f + 0.4f * Mathf.Sin(look.deathSeconds * 26f));
            goal *= 1f + look.hurt01 * 1.2f;
            shine = Mathf.MoveTowards(shine, goal, dt * 8f);
            for (int i = 0; i < glows.Length; i++)
            {
                block.SetColor(emissionId, tones[i] * shine);
                glows[i].SetPropertyBlock(block);
            }
            if (bolusGlow != null)
            {
                block.SetColor(emissionId, bolusTone * (1.2f + 0.5f * Mathf.Sin(Time.time * 24f)));
                bolusGlow.SetPropertyBlock(block);
            }
            if (lamp == null) return;
            lamp.enabled = shine > 0.08f && LocalNear(40f);
            lamp.transform.position = head + axis * (0.95f * size);
            lamp.intensity = lampPower * shine * Mathf.Clamp01(0.35f + open / 70f);
        }

        void Follow()
        {
            Vector3 local = transform.InverseTransformPoint(head + axis * (0.12f * size));
            enemy.headCenter = local;
            if (enemy.headHit is SphereCollider crown) crown.center = local;
            for (int i = 0; i < shells.Length; i++)
            {
                int segment = i < shellSegments.Length ? Mathf.Clamp(shellSegments[i], 0, segments.Length - 1) : 0;
                if (shells[i] == null) continue;
                bool shown = isOut && !look.isDead && sizes[segment] > 0.35f;
                if (shells[i].enabled != shown) shells[i].enabled = shown;
                shells[i].center = transform.InverseTransformPoint(spots[segment] + turns[segment] * Vector3.up * (segmentLength * 0.5f));
            }
            if (!look.isDead || popped || look.deathSeconds < 0.12f) return;
            popped = true;
            Vfx.Spawn(popVfx, head, Quaternion.LookRotation(axis));
        }
    }
}
