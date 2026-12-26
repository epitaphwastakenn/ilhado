using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public enum HollowRank : byte
    {
        Shield,
        Spear,
        Bow,
        Captain
    }

    public enum HollowSign : byte
    {
        None,
        Cone,
        Lane,
        Ring
    }

    [Serializable]
    public class HollowBlow
    {
        public string clip = "corte";
        public float seconds = 1.5f;
        public float aim = 0.36f;
        public Vector2 hit = new Vector2(0.48f, 0.56f);
        public Vector2 step = new Vector2(0.42f, 0.54f);
        public float stride = 0.8f;
        public float reach = 2.3f;
        public float arc = 55f;
        public float width;
        public float ahead;
        public float damage = 20f;
        public float push = 3f;
        public float lift = 1f;
        public Vector2 range = new Vector2(0f, 2.3f);
        public float cone = 40f;
        public float weight = 1f;
        public float rest = 1.2f;
        public float pause;
        public Vector2 guard = new Vector2(0f, 1f);
        public int next = -1;
        public float chain;
        public bool bare;
        public bool shielded;
        public bool lonely;
        public HollowSign sign;
        public float signReach;
        public bool quake;
        public bool plain;
        [NonSerialized] public float wait;
    }

    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(HollowGear))]
    public abstract class EnemyBehaviourHollow : EnemyBehaviourAlien
    {
        public const byte calm = 0;
        public const byte ready = 1;
        public const byte opened = 2;
        public const byte dazed = 3;
        public const byte calling = 4;
        public const byte waking = 5;
        public const byte firstBlow = 10;
        protected const byte crackedMark = 1;
        protected const byte brokenMark = 2;
        protected const byte boldMark = 4;
        protected const byte plantedMark = 8;
        const float statuePatrol = 1.6f;
        const float callRest = 14f;
        const float planPatience = 1.6f;
        const float menaceRange = 18f;
        const float storeyGap = 1.6f;
        const float stepAhead = 0.75f;

        static float lastCall = -100f;

        public NetworkVariable<byte> marks = new NetworkVariable<byte>(0);

        public HollowBlow[] blows = new HollowBlow[0];
        public float engageRange = 7.5f;
        public float guardPace = 1.75f;
        public Vector2 keepRange = new Vector2(1.5f, 2.1f);
        public float openTime = 1.7f;
        public float dazeTime = 1.7f;
        public float callTime = 1.3f;
        public float wakeTime = 1.05f;
        public float boldSeconds = 11f;
        public string readyClip = "guarda";
        public string readyWalk = "guarda_passo";
        public string bareClip = "guarda2";
        public string bareWalk = "passo2";
        public string bareSwipe = "corte2";
        public Color danger = new Color(1f, 0.42f, 0.2f, 1f);
        public GameObject clangVfx;
        public GameObject soulVfx;
        public GameObject boldVfx;
        public GameObject quakeVfx;
        public float fadeFrom = 3.4f;
        public float fadeSeconds = 2.1f;

        [NonSerialized] public HollowOrder.Line line;
        [NonSerialized] public bool hasSlot;
        [NonSerialized] public float aside;
        [NonSerialized] public float shotAt = -100f;

        protected HollowGear gear;
        protected Transform skull;
        protected float wait = 0.8f;
        protected float grown = 1f;
        protected float strafe;
        protected float strafeSide = 1f;
        protected bool frontRow;
        protected Vector3 slot;
        protected Vector3 slotFront = Vector3.forward;
        protected Vector3 post = Vector3.forward;
        protected float jolt;
        readonly List<ulong> struck = new List<ulong>(4);
        readonly HollowRemains remains = new HollowRemains();
        bool kept;
        bool rallied;
        PlayerAgent menace;
        float menaceTimer;
        bool shook;
        bool fallen;
        bool freed;
        bool dark;
        bool bashing;
        float boldUntil;
        float quiet;
        int plan = -1;
        float planAge;
        float shineNow = 0.4f;
        float edgeNow;
        byte shownMarks = 255;
        Vector3 skullOffset;

        public abstract HollowRank rank { get; }
        public PlayerAgent foe => enemy.target;
        public bool stands => IsSpawned && enemy.isAlive;
        public bool striking => phase.Value >= firstBlow;
        public bool isBold => (marks.Value & boldMark) != 0;
        public virtual bool isBare => (marks.Value & brokenMark) != 0;
        public bool isFallen => fallen;
        public HollowRemains debris => remains;
        public bool fights => stands && phase.Value != calm && enemy.target != null && !enemy.isLeaving && (enemy.target.transform.position - transform.position).sqrMagnitude < 256f;
        protected float tempo => isBold ? 0.88f : 1f;
        public override bool isBusy => phase.Value > ready;
        public override bool holdsCourse => striking;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => lastCall = -100f;

        protected override void Awake()
        {
            base.Awake();
            gear = GetComponent<HollowGear>();
            skull = gear.skull;
            if (skull != null) skullOffset = skull.InverseTransformPoint(transform.TransformPoint(enemy.headCenter));
        }

        public override void ServerBegin()
        {
            HollowOrder.Join(this);
            marks.Value = 0;
            wait = Random.Range(0.4f, 1.1f);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            fallen = false;
            freed = false;
            Glow(true);
            remains.Stop();
            gear.Dress(enemy.lookSeed);
            shownMarks = 255;
            body.Stance(readyClip, readyWalk);
        }

        void Glow(bool on)
        {
            dark = !on;
            for (int i = 0; i < body.shines.Length; i++) if (body.shines[i].enabled != on) body.shines[i].enabled = on;
        }

        public virtual void Wear(int chosen)
        {
            body.Dress(chosen);
            gear.Dress(chosen);
            shownMarks = 255;
            body.Stance(readyClip, readyWalk);
        }

        public override void OnNetworkDespawn()
        {
            HollowOrder.Leave(this);
            base.OnNetworkDespawn();
        }

        public override void Enlarge(float scale)
        {
            grown = scale;
            engageRange *= Mathf.Lerp(1f, scale, 0.6f);
            keepRange *= scale;
        }

        public void TakeSlot(Vector3 place, Vector3 front, bool first)
        {
            hasSlot = true;
            slot = place;
            slotFront = front;
            frontRow = first;
        }

        public void Embolden(float seconds)
        {
            if (!IsServer || !enemy.isAlive) return;
            boldUntil = Time.time + seconds;
            if (!isBold) marks.Value |= boldMark;
            wait = Mathf.Min(wait, 0.5f);
            Hearten();
        }

        protected virtual void Hearten() { }

        public void Dismay(float seconds)
        {
            if (!IsServer || !enemy.isAlive) return;
            boldUntil = 0f;
            marks.Value &= unchecked((byte)~boldMark);
            Enter(dazed);
        }

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            HollowOrder.Tick();
            if (!kept)
            {
                kept = true;
                post = enemy.facing;
                Settle();
            }
            if (wait > 0f) wait -= dt;
            for (int i = 0; i < blows.Length; i++) if (blows[i].wait > 0f) blows[i].wait -= dt;
            if (isBold && Time.time > boldUntil) marks.Value &= unchecked((byte)~boldMark);
            Cool(dt);
            if (enemy.staggerLeft > 0.85f && phase.Value != dazed && phase.Value != opened) Enter(dazed);
            else if (enemy.isStaggered && striking && blows[phase.Value - firstBlow].aim > phaseClock / BlowTime(phase.Value - firstBlow)) Enter(ready);
            byte now = phase.Value;
            if (now >= firstBlow)
            {
                desired = Swing(position);
                return true;
            }
            if (now == opened || now == dazed || now == calling || now == waking)
            {
                float end = now == opened ? openTime : now == dazed ? dazeTime : now == calling ? callTime : wakeTime;
                if (now >= calling && enemy.target != null) enemy.Face(enemy.target.transform.position - position);
                else enemy.Face(enemy.facing);
                if (phaseClock >= end) Enter(ready);
                return true;
            }
            if (Command(dt, position, out desired)) return true;
            PlayerAgent target = enemy.target;
            if (target == null)
            {
                quiet += dt;
                if (quiet > 2.2f)
                {
                    rallied = false;
                    if (now == ready && enemy.mood == EnemyMood.Patrol) Enter(calm);
                }
                if (now == calm && enemy.isAlerted)
                {
                    Enter(enemy.planarSpeed < 0.3f ? waking : ready);
                    return true;
                }
                return enemy.isLeaving ? Withdraw(dt, position, out desired) : Keep(dt, position, out desired);
            }
            quiet = 0f;
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            if ((now == calm || !rallied) && Rouse(now, distance)) return true;
            bool level = Mathf.Abs(offset.y) < 2.4f;
            bool sees = level && distance < Mathf.Max(engageRange, hasSlot ? 12f : 0f) && enemy.Reaches(target);
            if (enemy.targetInReach || sees) enemy.HoldAttack(0.4f);
            if (!sees) return false;
            bool fighting = Fight(dt, target, position, offset, distance, out desired);
            desired = Footing(position, Tether(position, desired));
            return fighting;
        }

        protected virtual float slack => 0.65f;

        protected virtual void Settle() { }

        bool Rouse(byte now, float distance)
        {
            rallied = true;
            if (distance > 7f && Time.time - lastCall > callRest)
            {
                lastCall = Time.time;
                Enter(calling);
                CryRpc(SfxId.HollowCall, 0.9f, rank == HollowRank.Captain ? 0.8f : Random.Range(1f, 1.12f));
                return true;
            }
            if (now != calm) return false;
            Enter(enemy.planarSpeed < 0.3f && distance > 4f ? waking : ready);
            return true;
        }

        Vector3 Tether(Vector3 position, Vector3 desired)
        {
            float leash = enemy.leashRange;
            Vector3 outward = Flat(position - enemy.home);
            float far = outward.magnitude;
            if (leash <= 0f || far < leash - 0.9f) return desired;
            outward /= far;
            float push = Vector3.Dot(desired, outward);
            return push > 0f ? desired - outward * push : desired;
        }

        protected Vector3 Footing(Vector3 position, Vector3 desired)
        {
            if (desired.sqrMagnitude < 0.04f) return desired;
            Vector3 ahead = position + desired.normalized * stepAhead + Vector3.up * 0.9f;
            if (Physics.Raycast(ahead, Vector3.down, 2.1f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return desired;
            strafeSide = -strafeSide;
            strafe = 1.2f;
            return Vector3.zero;
        }

        PlayerAgent Menace(float dt, Vector3 position)
        {
            menaceTimer -= dt;
            if (menaceTimer <= 0f)
            {
                menaceTimer = 0.35f;
                menace = NearestPlayer(position, menaceRange);
                if (menace != null && !enemy.Reaches(menace)) menace = null;
            }
            return menace != null && menace.isAlive ? menace : null;
        }

        bool Withdraw(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            PlayerAgent near = phase.Value == ready ? Menace(dt, position) : null;
            if (near == null) return false;
            desired = enemy.Guide(position, enemy.home, dt) * (guardPace * 1.35f);
            if (desired.sqrMagnitude < 0.01f) return false;
            enemy.Face(near.transform.position - position);
            return true;
        }

        protected virtual void Cool(float dt) { }

        protected virtual bool Command(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            return false;
        }

        protected virtual bool Keep(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (enemy.mood != EnemyMood.Patrol || enemy.isLeaving || enemy.isRoamer || enemy.patrolRadius > statuePatrol && (enemy.lookSeed / 11 & 3) == 0) return false;
            Vector3 gap = Flat(enemy.home - position);
            float far = gap.magnitude;
            float rise = Mathf.Abs(enemy.home.y - position.y);
            if (far > slack || rise > storeyGap)
            {
                PlayerAgent near = phase.Value == ready ? Menace(dt, position) : null;
                float pace = near != null ? guardPace : far > 6f ? 2.2f : 1.3f;
                desired = far < 1.4f && rise < 0.6f ? gap / Mathf.Max(0.01f, far) * Mathf.Min(pace, 0.3f + far * 2f) : enemy.Guide(position, enemy.home, dt) * pace;
                if (near != null) enemy.Face(near.transform.position - position);
                else enemy.Face(far > 0.9f && desired.sqrMagnitude > 0.01f ? desired : post);
                return true;
            }
            enemy.Face(post);
            return true;
        }

        protected virtual bool Fight(float dt, PlayerAgent target, Vector3 position, Vector3 offset, float distance, out Vector3 desired)
        {
            desired = Vector3.zero;
            Vector3 way = distance > 0.05f ? Flat(offset) / distance : enemy.facing;
            if (Choose(dt, distance, Vector3.Angle(enemy.facing, way))) return true;
            if (hasSlot)
            {
                desired = March(dt, position);
                enemy.Face(Vector3.Slerp(slotFront, way, frontRow ? 0.45f : 0.75f));
                return true;
            }
            enemy.Face(way);
            strafe -= dt;
            if (strafe <= 0f)
            {
                strafe = Random.Range(1.3f, 2.8f);
                strafeSide = Random.value < 0.5f ? -1f : 1f;
            }
            float pace = guardPace * (isBold ? 1.15f : 1f);
            Vector3 side = new Vector3(way.z, 0f, -way.x) * strafeSide;
            Vector2 wanted = Wanted();
            if (distance > wanted.y) desired = (enemy.Guide(position, target.transform.position, dt) + side * 0.18f).normalized * pace;
            else if (distance < wanted.x) desired = (side * 0.5f - way).normalized * (pace * 0.85f);
            else desired = side * (pace * 0.42f);
            return true;
        }

        Vector2 Wanted()
        {
            if (plan < 0 || wait > 0.5f) return keepRange;
            HollowBlow blow = blows[plan];
            return new Vector2(Mathf.Max(0.9f, blow.range.x), Mathf.Max(1.1f, blow.range.y - 0.25f)) * grown;
        }

        protected Vector3 March(float dt, Vector3 position)
        {
            Vector3 gap = Flat(slot - position);
            float far = gap.magnitude;
            if (far < 0.1f) return Vector3.zero;
            float speed = far > 3.2f ? enemy.moveSpeed : Mathf.Lerp(0.5f, guardPace * 1.45f, far / 1.1f);
            return (far > 2f ? enemy.Guide(position, slot, dt) : gap / far) * speed;
        }

        bool Allowed(int index)
        {
            HollowBlow blow = blows[index];
            return blow.weight > 0f && blow.wait <= 0f && !(blow.bare && !isBare) && !(blow.shielded && isBare) && !(blow.lonely && hasSlot);
        }

        bool Suits(int index, float distance, float angle)
        {
            HollowBlow blow = blows[index];
            return distance >= blow.range.x * grown && distance <= blow.range.y * grown && angle <= blow.cone;
        }

        protected virtual bool Choose(float dt, float distance, float angle)
        {
            planAge += dt;
            if (wait > 0f || enemy.isStaggered) return false;
            if (plan < 0 || !Allowed(plan) || planAge > planPatience)
            {
                bool strict = planAge > planPatience;
                planAge = 0f;
                plan = Draw(strict, distance, angle);
                if (plan < 0) return false;
            }
            if (!Suits(plan, distance, angle) || hasSlot && !frontRow && rank == HollowRank.Shield) return false;
            if (!HollowOrder.Claim(this, 0.55f + 0.12f * blows[plan].seconds)) return false;
            int chosen = plan;
            plan = -1;
            Strike(chosen);
            return true;
        }

        int Draw(bool strict, float distance, float angle)
        {
            float total = 0f;
            for (int i = 0; i < blows.Length; i++) if (Allowed(i) && (!strict || Suits(i, distance, angle))) total += blows[i].weight;
            if (total <= 0f) return -1;
            float roll = Random.value * total;
            for (int i = 0; i < blows.Length; i++)
            {
                if (!Allowed(i) || strict && !Suits(i, distance, angle)) continue;
                roll -= blows[i].weight;
                if (roll <= 0f) return i;
            }
            return -1;
        }

        protected float BlowTime(int index) => blows[index].seconds * tempo;

        public void Strike(int index)
        {
            struck.Clear();
            shook = false;
            blows[index].wait = blows[index].pause;
            Enter((byte)(firstBlow + index));
        }

        Vector3 Swing(Vector3 position)
        {
            int index = phase.Value - firstBlow;
            HollowBlow blow = blows[index];
            float length = BlowTime(index);
            float t = phaseClock / length;
            PlayerAgent target = enemy.target;
            Vector3 offset = target != null ? Flat(target.transform.position - position) : enemy.facing * 3f;
            enemy.Face(t < blow.aim && target != null ? offset : enemy.facing);
            if (blow.quake && !shook && t >= blow.hit.x)
            {
                shook = true;
                QuakeRpc(GroundBelow(position + enemy.facing * (blow.ahead * grown)), blow.reach * grown);
            }
            if (t >= blow.hit.x && t <= blow.hit.y) Sweep(blow, position);
            Struck(index, t);
            if (t >= 1f)
            {
                Finish(index);
                return Vector3.zero;
            }
            if (t < blow.step.x || t > blow.step.y || offset.magnitude < 1.15f * grown) return Vector3.zero;
            return Footing(position, enemy.facing * (blow.stride * grown / Mathf.Max(0.05f, (blow.step.y - blow.step.x) * length)));
        }

        protected virtual void Struck(int index, float t) { }

        void Sweep(HollowBlow blow, Vector3 position)
        {
            Vector3 facing = enemy.facing;
            Vector3 origin = position + facing * (blow.ahead * grown);
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerAgent player = players[i];
                if (player == null || !player.IsSpawned || !player.isAlive || struck.Contains(player.OwnerClientId) || IsSheltered(player)) continue;
                Vector3 offset = player.transform.position - origin;
                if (offset.y > 2f * grown || offset.y < -1.7f) continue;
                Vector3 flat = Flat(offset);
                float distance = flat.magnitude;
                float reach = blow.reach * grown;
                if (blow.width > 0f)
                {
                    float along = Vector3.Dot(flat, facing);
                    if (along < -0.15f || along > reach || Mathf.Abs(Vector3.Dot(flat, new Vector3(facing.z, 0f, -facing.x))) > blow.width * grown + 0.3f) continue;
                }
                else if (distance > reach || distance > 0.6f && Vector3.Angle(facing, flat) > blow.arc) continue;
                if (!enemy.Reaches(player)) continue;
                struck.Add(player.OwnerClientId);
                Vector3 push = blow.ahead > 0f && distance > 0.2f ? flat / distance : Vector3.Slerp(facing, distance > 0.1f ? flat / distance : facing, 0.5f);
                if (!enemy.Hurt(player, blow.damage * (isBold ? 1.12f : 1f), push, DamageSource.Melee) || player.motor == null) continue;
                player.motor.ServerKnock(push * blow.push + Vector3.up * blow.lift);
                Landed(blow, player);
            }
        }

        protected virtual void Landed(HollowBlow blow, PlayerAgent player) { }

        protected virtual void Finish(int index)
        {
            HollowBlow blow = blows[index];
            PlayerAgent target = enemy.target;
            if (blow.next >= 0 && blow.next < blows.Length && target != null && Random.value < blow.chain * (isBold ? 1.3f : 1f))
            {
                float distance = Flat(target.transform.position - transform.position).magnitude;
                HollowBlow after = blows[blow.next];
                if (distance <= (after.range.y + 0.5f) * grown && Mathf.Abs(target.transform.position.y - transform.position.y) < 2.2f && enemy.Reaches(target))
                {
                    Strike(blow.next);
                    return;
                }
            }
            float rest = blow.rest * Random.Range(0.85f, 1.3f) * (isBold ? 0.72f : 1f);
            wait = enemy.isTrial ? enemy.TrialRest(rest, BlowTime(index) * blow.hit.x) : rest;
            plan = -1;
            Enter(ready);
        }

        public override void ServerDied(DamageInfo info) => HollowOrder.Leave(this);

        public override EnemyAnim ServerPose(EnemyAnim next) => phase.Value > ready ? EnemyAnim.Idle : next;

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void QuakeRpc(Vector3 point, float radius)
        {
            if (quakeVfx != null) Vfx.Spawn(quakeVfx, point + Vector3.up * 0.04f, Quaternion.identity, radius);
            Sfx.PlayAt(SfxId.HollowFall, point, 0.9f, 0.7f);
            BossFx.Shake(point, 10f, 0.3f);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, Delivery = RpcDelivery.Unreliable)]
        protected void ClangRpc(Vector3 point, Vector3 normal, float force)
        {
            jolt = Mathf.Max(jolt, force);
            if (clangVfx != null) Vfx.Spawn(clangVfx, point, normal.sqrMagnitude > 0.001f ? Quaternion.LookRotation(normal) : Quaternion.identity, Mathf.Lerp(0.8f, 1.3f, force));
            Sfx.PlayAt(SfxId.HollowShield, point, Mathf.Lerp(0.6f, 1f, force), Random.Range(0.9f, 1.12f));
            if (!striking && phase.Value <= ready && body != null && !body.Plays(Kind("baque"))) body.Play(Kind("baque"), 0.05f, 1f, true);
        }

        protected override void ShowPhase(byte value)
        {
            if (look.isDead) return;
            body.brace = value == calm ? 0f : 1f;
            if (value >= firstBlow)
            {
                int index = value - firstBlow;
                if (index >= blows.Length) return;
                HollowBlow blow = blows[index];
                body.Play(blow.clip, 0.1f, body.Length(blow.clip) / BlowTime(index));
                Sfx.PlayAt(SfxId.HollowStep, enemy.center, 0.8f, Random.Range(0.62f, 0.72f));
                ShowSign(blow, BlowTime(index) * blow.hit.x);
                return;
            }
            switch (value)
            {
                case opened: Act("aberto", 0.05f, openTime); break;
                case dazed: Act("tonto", 0.05f, dazeTime); break;
                case calling: Act("chamado", 0.12f, callTime); break;
                case waking: Act("desperta", 0.15f, wakeTime); break;
                default: if (!body.Plays(Kind("baque"))) body.Stop(0.22f); break;
            }
        }

        protected string Kind(string clip) => isBare && body.Has(clip + "2") ? clip + "2" : clip;

        protected void Act(string clip, float blend, float seconds)
        {
            clip = Kind(clip);
            body.Play(clip, blend, body.Length(clip) / seconds);
        }

        void ShowSign(HollowBlow blow, float seconds)
        {
            Vector3 feet = transform.position + Vector3.up * 0.04f;
            Vector3 facing = transform.forward;
            float reach = blow.reach * grown;
            switch (blow.sign)
            {
                case HollowSign.Cone: BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Cone, origin = feet, target = facing, size = reach, angle = blow.arc * 2f, seconds = seconds, color = danger }); break;
                case HollowSign.Lane: BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Line, origin = feet + facing * 0.5f, target = feet + facing * (blow.signReach > 0f ? blow.signReach * grown : reach), size = blow.width * 2f * grown + 0.3f, seconds = seconds, color = danger }); break;
                case HollowSign.Ring: BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Circle, origin = GroundBelow(transform.position + facing * (blow.ahead * grown)) + Vector3.up * 0.04f, size = reach, seconds = seconds, color = danger }); break;
            }
        }

        protected override void Marked(string mark)
        {
            float voice = Random.Range(0.94f, 1.07f);
            switch (mark)
            {
                case "passo": Sfx.PlayAt(SfxId.HollowStep, transform.position, body.brace > 0.5f ? 0.62f : 0.42f, voice * stepPitch); break;
                case "vento": Sfx.PlayAt(SfxId.HollowSwing, enemy.center, 0.85f, voice * stepPitch); break;
                case "pisa": Sfx.PlayAt(SfxId.HollowStep, transform.position, 0.95f, voice * 0.8f * stepPitch); break;
                case "range": Sfx.PlayAt(SfxId.HollowShield, enemy.center, 0.45f, voice * 0.62f); break;
                case "bate": Sfx.PlayAt(SfxId.HollowShield, enemy.center, 0.85f, voice); break;
            }
        }

        protected override void Behold(float dt)
        {
            byte now = phase.Value;
            PlayerAgent near = now == calm ? null : NearestPlayer(transform.position, 22f);
            bool watching = now == ready || now == calling || striking && phaseAge < BlowTime(now - firstBlow) * blows[now - firstBlow].aim;
            body.gazeWeight = near != null && watching ? 0.85f : 0f;
            if (near != null) body.gazePoint = near.eyePosition + Vector3.down * 0.25f;
        }

        protected override void Animate(float dt)
        {
            if (look.isDead)
            {
                Perish(dt);
                return;
            }
            Breach();
            Behold(dt);
            Move(dt);
            body.Tick(dt);
            Follow();
        }

        void Breach()
        {
            bool winding = phase.Value <= ready && enemy.state == EnemyAnim.Windup;
            string swipe = isBare ? bareSwipe : swipeClip;
            if (winding && !bashing) body.Play(swipe, 0.08f, body.Length(swipe) * swipeContact / Mathf.Max(0.1f, enemy.attackWindup));
            if (bashing && !winding && enemy.state != EnemyAnim.Attack && body.Plays(swipe) && phase.Value <= ready && body.actTime01 < swipeContact * 0.9f) body.Stop(0.12f);
            if (phase.Value <= ready && body.isActing && body.actTime01 >= 1f) body.Stop(0.15f);
            bashing = winding;
        }

        protected override void Move(float dt)
        {
            byte now = phase.Value;
            if (marks.Value != shownMarks) ShowMarks(shownMarks == 255 ? marks.Value : shownMarks, marks.Value);
            jolt = Mathf.MoveTowards(jolt, 0f, dt * 5f);
            float shine = now == calm ? 0.42f : isBold ? 1.35f : 1f;
            float edge = isBold ? 0.35f : 0f;
            float gait = Mathf.Sin(Time.time * 3.1f + enemy.lookSeed % 17) * 0.07f;
            bool cutting = false;
            if (now >= firstBlow && now - firstBlow < blows.Length)
            {
                HollowBlow blow = blows[now - firstBlow];
                float t = phaseAge / BlowTime(now - firstBlow);
                float charge = Mathf.Clamp01(t / Mathf.Max(0.05f, blow.hit.x));
                bool after = t > blow.hit.y;
                shine += after ? 0f : charge * charge * 1.5f + (t > blow.aim ? 0.5f : 0f);
                edge = after ? Mathf.Clamp01(1f - (t - blow.hit.y) * 7f) * 2.6f : charge * 1.7f + (t > blow.aim ? 1.6f + Mathf.Sin(Time.time * 60f) * 0.25f : 0f);
                cutting = !blow.plain && t > blow.hit.x - 0.07f && t < blow.hit.y + 0.05f;
            }
            else if (now == dazed || now == opened) shine = 0.25f + Mathf.PerlinNoise(Time.time * 13f, enemy.lookSeed % 31) * 0.55f;
            else if (now == waking || now == calling) shine = Mathf.Lerp(0.3f, 2.1f, Mathf.SmoothStep(0f, 1f, phaseAge / 0.45f)) - Mathf.Clamp01((phaseAge - 0.6f) * 1.6f);
            shineNow = Mathf.Lerp(shineNow, shine + gait + jolt * 0.7f + look.hurt01 * 0.5f, 1f - Mathf.Exp(-14f * dt));
            edgeNow = Mathf.Lerp(edgeNow, edge, 1f - Mathf.Exp(-20f * dt));
            body.shine = shineNow;
            gear.Edge(Charged(edgeNow));
            gear.Trail(cutting);
            gear.Flame(Mathf.Clamp(shineNow, 0.25f, 2f));
        }

        protected virtual float Charged(float edge) => edge;

        protected virtual void ShowMarks(byte before, byte after)
        {
            shownMarks = after;
            bool bare = (after & brokenMark) != 0;
            gear.ShowShield(bare ? 2 : (after & crackedMark) != 0 ? 1 : 0);
            if (bare && bareClip.Length > 0) body.Stance(bareClip, bareWalk);
            if ((after & boldMark) != 0 && (before & boldMark) == 0 && boldVfx != null) Vfx.Spawn(boldVfx, enemy.center, Quaternion.identity, grown, transform);
        }

        protected virtual void Follow()
        {
            if (skull != null) TrackHead(skull, skullOffset);
            if (gear.board == null || !gear.board.enabled || gear.arm == null) return;
            gear.board.transform.SetPositionAndRotation(gear.arm.position, gear.arm.rotation * Quaternion.Euler(0f, -90f, 0f));
        }

        protected virtual float Violence() => enemy.isChampion ? 1.5f : 1f;

        protected virtual float LastStand => 0f;

        protected virtual void StandLast(float dt) { }

        protected override void Perish(float dt)
        {
            float age = look.deathSeconds - LastStand;
            if (age < 0f)
            {
                StandLast(dt);
                return;
            }
            if (!fallen)
            {
                fallen = true;
                gear.Trail(false);
                gear.Edge(0f);
                if (gear.board != null) gear.board.enabled = false;
                if (gear.worn != null) remains.Begin(gear.worn.pieces, transform.position, look.deathDirection, look.planarVelocity, Violence());
                Collapse();
            }
            look.poseTilt = Quaternion.identity;
            look.poseOffset = Vector3.zero;
            remains.Tick(dt, LocalNear(45f));
            if (!freed && age > 0.84f)
            {
                freed = true;
                gear.Quench();
                if (soulVfx != null && skull != null) Vfx.Spawn(soulVfx, skull.TransformPoint(skullOffset), Quaternion.identity, grown);
            }
            body.shine = age < 0.84f ? 1f + age * 1.5f + Mathf.Sin(age * 50f) * 0.3f : Mathf.Max(0f, 1.6f - (age - 0.84f) * 3.4f);
            body.Shine();
            if (body.shine <= 0f && !dark) Glow(false);
            if (age > fadeFrom) gear.Vanish(Mathf.Clamp01((age - fadeFrom) / fadeSeconds));
        }
    }
}
