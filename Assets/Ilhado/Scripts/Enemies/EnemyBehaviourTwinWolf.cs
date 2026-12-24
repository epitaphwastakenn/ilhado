using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(BeastBody))]
    public class EnemyBehaviourTwinWolf : EnemyBehaviour
    {
        const byte snarling = 1;
        const byte crouching = 2;
        const byte leaping = 3;
        const byte landed = 4;
        const byte biting = 5;
        const byte howling = 6;
        const byte firstDead = 16;
        const byte secondDead = 32;
        const byte actMask = 15;
        const float packRange = 24f;
        const float flankAngle = 95f;
        const float flankHurry = 0.55f;
        const float breakOffShort = 1.3f;
        const float breakOffLong = 2.1f;
        const float fleeRange = 14f;
        const float leapKnock = 2.3f;
        const float biteKnock = 1.5f;

        static readonly Dictionary<ulong, float> lastPounce = new Dictionary<ulong, float>();
        static readonly List<Enemy> pack = new List<Enemy>(16);

        public Vector2 ring = new Vector2(4.6f, 6.6f);
        public float watchAngle = 40f;
        public Vector2 watchedPatience = new Vector2(3.4f, 5.4f);
        public Vector2 unseenPatience = new Vector2(0.7f, 1.5f);
        public Vector2 leapRange = new Vector2(3f, 8f);
        public float crouchTime = 0.6f;
        public float leapSpeed = 12.5f;
        public float leapArch = 0.55f;
        public float firstBite = 14f;
        public float secondBite = 12f;
        public float secondDelay = 0.26f;
        public float landTime = 0.7f;
        public float biteRange = 2.1f;
        public float biteTime = 1.15f;
        public Vector2 biteMarks = new Vector2(0.52f, 0.78f);
        public float biteReach = 1.35f;
        public float biteStep = 2.6f;
        public float howlTime = 2f;
        public float headShare = 0.42f;
        public Vector3 firstHead = new Vector3(-0.22f, 1.16f, 0.95f);
        public Vector3 secondHead = new Vector3(0.38f, 0.92f, 0.94f);

        BeastBody body;
        Vector3 from;
        Vector3 to;
        float seconds;
        float patience = 1f;
        float pressure;
        float frenzy;
        float retreat;
        float retreatRange;
        float cry;
        float secondBiteAt = -1f;
        float side = 1f;
        float sideTimer;
        int bites;
        readonly float[] headHurt = new float[2];
        Vector3 leapWay;
        Transform firstBone;
        Transform secondBone;
        Vector3 firstOffset;
        Vector3 secondOffset;

        byte act => (byte)(phase.Value & actMask);
        bool firstLives => (phase.Value & firstDead) == 0;
        bool secondLives => (phase.Value & secondDead) == 0;
        public override bool isBusy => act != 0;
        public override bool passesPlayers => act == leaping;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<BeastBody>();
            enemy.headCenter = (firstHead + secondHead) * 0.5f;
            enemy.headRadius = 0.5f;
            firstBone = body.Bone("cabecaA");
            secondBone = body.Bone("cabecaB");
            if (firstBone == null || secondBone == null) return;
            firstOffset = body.OffsetOf(firstBone, firstHead);
            secondOffset = body.OffsetOf(secondBone, secondHead);
            BoxCollider[] boxes = body.Parts<BoxCollider>();
            if (boxes.Length < 4) return;
            boxes[2].size = boxes[3].size = new Vector3(0.44f, 0.54f, 0.58f);
            body.Cling(boxes[2], "cabecaA");
            body.Cling(boxes[3], "cabecaB");
        }

        void Track()
        {
            if (firstBone == null || secondBone == null) return;
            firstHead = body.LocalOf(firstBone, firstOffset);
            secondHead = body.LocalOf(secondBone, secondOffset);
            enemy.headCenter = (firstHead + secondHead) * 0.5f;
            enemy.headRadius = Mathf.Max(0.5f, Vector3.Distance(firstHead, secondHead) * 0.5f + 0.18f);
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            body.Dress(enemy.lookSeed);
        }

        public override void Enlarge(float scale)
        {
            ring *= 1.4f;
            leapRange.y *= 1.4f;
            leapSpeed *= 1.3f;
            biteRange *= scale * 0.85f;
            biteReach *= scale * 0.85f;
            biteStep *= 1.4f;
        }

        public override void ServerBegin()
        {
            side = NetworkObjectId % 2 == 0 ? 1f : -1f;
            patience = Random.Range(watchedPatience.x, watchedPatience.y);
            headHurt[0] = headHurt[1] = 0f;
        }

        void Step(byte value) => Enter((byte)(value | phase.Value & ~actMask));

        public override bool ServerSteer(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            phaseClock += dt;
            if (frenzy > 0f) frenzy -= dt;
            if (retreat > 0f) retreat -= dt;
            if (cry > 0f) cry -= dt;
            PlayerAgent target = enemy.target;
            TickSecondBite(position);
            switch (act)
            {
                case crouching:
                    if (target == null || enemy.isStaggered)
                    {
                        Step(0);
                        return true;
                    }
                    enemy.Face(target.transform.position - position);
                    if (phaseClock >= crouchTime) Launch(target, position);
                    return true;
                case leaping:
                    return true;
                case landed:
                    if (phaseClock >= landTime) BreakOff();
                    return true;
                case biting:
                    Snap(target, position);
                    if (target != null && phaseClock < biteMarks.y && Planar(target.transform.position, position) > biteReach) desired = enemy.facing * biteStep;
                    return true;
                case howling:
                    if (phaseClock >= howlTime) Step(0);
                    return true;
            }
            if (target == null)
            {
                if (act != 0) Step(0);
                return false;
            }
            enemy.HoldAttack(0.5f);
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            bool reaches = Mathf.Abs(offset.y) < 2.4f && enemy.Reaches(target);
            if (retreat > 0f && distance < retreatRange) return Leave(target, position, dt, out desired);
            if (!reaches || distance > 15f)
            {
                if (act != 0) Step(0);
                return false;
            }
            float angle = Vector3.Angle(target.transform.forward, Flat(position - target.transform.position));
            bool watched = angle < watchAngle;
            bool behind = angle > flankAngle;
            float hurry = frenzy > 0f ? 0.45f : 1f;
            float unseen = Mathf.Lerp(unseenPatience.x, unseenPatience.y, Mathf.Repeat(NetworkObjectId * 0.37f, 1f));
            pressure += dt / (watched ? patience : behind ? unseen : patience * flankHurry);
            bool ready = pressure > hurry;
            if (!enemy.isStaggered && enemy.isGrounded && ready && TryAttack(target, position, distance)) return true;
            Prowl(target, position, distance, watched, behind, dt, out desired);
            return true;
        }

        void BreakOff()
        {
            Step(0);
            pressure = 0f;
            retreat = Random.Range(breakOffShort, breakOffLong) * (frenzy > 0f ? 0.5f : 1f);
            retreatRange = ring.y;
        }

        bool TryAttack(PlayerAgent target, Vector3 position, float distance)
        {
            ulong prey = target.OwnerClientId;
            if (lastPounce.TryGetValue(prey, out float last) && Time.time - last < 0.75f && Time.time >= last) return false;
            if (distance < biteRange)
            {
                bites = 0;
                Step(biting);
            }
            else if (distance >= leapRange.x && distance <= leapRange.y)
            {
                Step(crouching);
                CryRpc(SfxId.TwinGrowl, 0.9f, Random.Range(1.1f, 1.2f));
            }
            else return false;
            lastPounce[prey] = Time.time;
            pressure = 0f;
            patience = Random.Range(watchedPatience.x, watchedPatience.y);
            return true;
        }

        void Prowl(PlayerAgent target, Vector3 position, float distance, bool watched, bool behind, float dt, out Vector3 desired)
        {
            Vector3 prey = target.transform.position;
            Vector3 outward = Flat(position - prey).normalized;
            sideTimer -= dt;
            if (sideTimer <= 0f)
            {
                sideTimer = Random.Range(1.6f, 3f);
                side = Spread(position, outward, prey);
            }
            float want = Mathf.Lerp(ring.x, ring.y, Mathf.Repeat(NetworkObjectId * 0.61f, 1f));
            bool close = frenzy > 0f || behind;
            Vector3 goal;
            if (behind && distance > biteRange * 0.8f) goal = prey + outward * Mathf.Min(distance, leapRange.x + 0.8f);
            else goal = prey + Quaternion.Euler(0f, side * 48f, 0f) * outward * want;
            Vector3 way = enemy.Guide(position, goal, dt);
            Vector3 gap = Flat(goal - position);
            bool blocked = Physics.SphereCast(position + Vector3.up * 0.6f, 0.3f, way.sqrMagnitude > 0.01f ? way : enemy.facing, out RaycastHit hit, 0.9f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore) && hit.normal.y < 0.6f;
            if (blocked) side = -side;
            float speed = distance > ring.y + 3f || close && distance > leapRange.y ? enemy.moveSpeed : enemy.moveSpeed * 0.36f;
            desired = gap.magnitude > 0.5f && !blocked ? way * speed : Vector3.zero;
            enemy.Face(desired.sqrMagnitude > 0.1f ? Vector3.Lerp(-outward, desired.normalized, 0.6f) : -outward);
            byte wanted = watched && distance < ring.y + 2f ? snarling : (byte)0;
            if (act == wanted) return;
            Step(wanted);
            if (wanted == snarling && cry <= 0f)
            {
                cry = Random.Range(2.5f, 4.5f);
                CryRpc(SfxId.TwinGrowl, 0.75f, Random.Range(0.94f, 1.04f));
            }
        }

        float Spread(Vector3 position, Vector3 outward, Vector3 prey)
        {
            Mates(position);
            float push = 0f;
            for (int i = 0; i < pack.Count; i++)
            {
                if (pack[i] == enemy) continue;
                Vector3 other = Flat(pack[i].transform.position - prey).normalized;
                float angle = Vector3.SignedAngle(outward, other, Vector3.up);
                if (Mathf.Abs(angle) < 95f) push -= Mathf.Sign(angle);
            }
            pack.Clear();
            return push != 0f ? Mathf.Sign(push) : Random.value < 0.5f ? 1f : -1f;
        }

        void Mates(Vector3 position)
        {
            Game.enemies.QueryRadius(position, packRange, pack);
            for (int i = pack.Count - 1; i >= 0; i--) if (pack[i].enemyId != enemy.enemyId || !pack[i].isAlive) pack.RemoveAt(i);
        }

        bool Leave(PlayerAgent target, Vector3 position, float dt, out Vector3 desired)
        {
            if (act != 0) Step(0);
            Vector3 away = Flat(position - target.transform.position).normalized;
            desired = enemy.Guide(position, position + away * 7f, dt) * enemy.moveSpeed;
            enemy.Face(desired);
            return true;
        }

        void Launch(PlayerAgent target, Vector3 position)
        {
            from = position;
            Vector3 feet = target.transform.position;
            seconds = Mathf.Clamp(Vector3.Distance(feet, from) / leapSpeed, 0.3f, 0.65f);
            Vector3 lead = Vector3.ClampMagnitude(Flat(PlayerVelocity(target)) * (seconds * 0.5f), 2f);
            leapWay = Flat(feet + lead - from).normalized;
            to = GroundBelow(feet + lead + leapWay * 0.5f) + Vector3.up * 0.06f;
            Step(leaping);
            CryRpc(SfxId.TwinBite, 0.8f, 0.85f);
        }

        public override bool ServerMove(float dt, Vector3 position, Vector3 desired)
        {
            if (act != leaping) return false;
            float t = Mathf.Clamp01(phaseClock / seconds);
            Vector3 goal = Vector3.Lerp(from, to, t) + Vector3.up * (4f * leapArch * t * (1f - t));
            enemy.Face(leapWay);
            CollisionFlags touched = enemy.Glide((goal - position) / Mathf.Max(dt, 0.0001f), dt);
            PlayerAgent near = NearestPlayer(transform.position, 1.7f);
            if (near != null && !IsSheltered(near) && Mathf.Abs(near.transform.position.y - transform.position.y) < 1.7f && enemy.Reaches(near))
            {
                if (firstLives) Bite(near, firstBite, 0f, leapKnock);
                secondBiteAt = firstLives && secondLives ? Time.time + secondDelay : -1f;
                if (!firstLives) Bite(near, secondBite, 0f, leapKnock);
                enemy.Halt();
                Step(landed);
                return true;
            }
            if (t >= 1f || (touched & CollisionFlags.Sides) != 0 && phaseClock > 0.12f) Land();
            return true;
        }

        void Land()
        {
            Step(landed);
            enemy.Shove(leapWay * 3f);
        }

        void TickSecondBite(Vector3 position)
        {
            if (secondBiteAt < 0f || Time.time < secondBiteAt) return;
            secondBiteAt = -1f;
            PlayerAgent near = NearestPlayer(position, biteRange + 0.3f);
            if (near != null && !IsSheltered(near) && Vector3.Angle(enemy.facing, Flat(near.transform.position - position)) < 75f && Mathf.Abs(near.transform.position.y - position.y) < 1.8f && enemy.Reaches(near)) Bite(near, secondBite, 20f, biteKnock);
            CryRpc(SfxId.TwinBite, 0.9f, 1.18f);
        }

        void Snap(PlayerAgent target, Vector3 position)
        {
            if (target != null && phaseClock < biteMarks.y - 0.1f) enemy.Face(target.transform.position - position);
            if (bites == 0 && phaseClock >= biteMarks.x)
            {
                bites = 1;
                if (firstLives) TryBite(position, firstBite, 1f);
            }
            if (bites == 1 && phaseClock >= biteMarks.y)
            {
                bites = 2;
                if (secondLives) TryBite(position, secondBite, 1.18f);
            }
            if (phaseClock >= biteTime) BreakOff();
        }

        void TryBite(Vector3 position, float amount, float pitch)
        {
            CryRpc(SfxId.TwinBite, 1f, pitch);
            PlayerAgent near = NearestPlayer(position, biteRange + 0.35f);
            if (near != null && !IsSheltered(near) && Vector3.Angle(enemy.facing, Flat(near.transform.position - position)) < 60f && Mathf.Abs(near.transform.position.y - position.y) < 1.8f && enemy.Reaches(near)) Bite(near, amount, 15f, biteKnock);
        }

        void Bite(PlayerAgent victim, float amount, float slow, float knock)
        {
            Vector3 push = Flat(victim.transform.position - transform.position).normalized;
            if (!enemy.Hurt(victim, amount, push, DamageSource.Melee)) return;
            if (slow > 0f && victim.isAlive) victim.vitals.ApplySlow(slow, 0.9f);
            if (victim.motor != null) victim.motor.ServerKnock(push * knock);
        }

        public override float ServerFilterDamage(DamageInfo info, float amount)
        {
            if (info.critical) HurtHead(info.point, amount);
            if (cry <= 0f && enemy.health.Value > amount)
            {
                cry = Random.Range(0.8f, 1.6f);
                CryRpc(SfxId.TwinYelp, 0.7f, Random.Range(0.95f, 1.1f));
            }
            return amount;
        }

        void HurtHead(Vector3 point, float amount)
        {
            Vector3 local = transform.InverseTransformPoint(point);
            int head = (local - firstHead).sqrMagnitude <= (local - secondHead).sqrMagnitude ? 0 : 1;
            byte flag = head == 0 ? firstDead : secondDead;
            byte other = head == 0 ? secondDead : firstDead;
            if ((phase.Value & flag) != 0) return;
            headHurt[head] += amount;
            if (headHurt[head] < enemy.healthMax.Value * headShare || (phase.Value & other) != 0 || amount >= enemy.health.Value) return;
            phase.Value = (byte)(phase.Value & ~actMask | flag);
            phaseClock = 0f;
            secondBiteAt = -1f;
            retreat = 2.6f;
            retreatRange = fleeRange;
            frenzy = 9f;
            enemy.Daze(0.5f);
            CryRpc(SfxId.TwinYelp, 1f, 0.8f);
        }

        public override void ServerDied(DamageInfo info)
        {
            Mates(transform.position);
            bool called = false;
            for (int i = 0; i < pack.Count; i++)
            {
                if (pack[i] == enemy || !(pack[i].special is EnemyBehaviourTwinWolf mate)) continue;
                mate.Mourn(!called);
                called = true;
            }
            pack.Clear();
        }

        void Mourn(bool howl)
        {
            frenzy = 7f;
            if (!howl || act == leaping || act == biting || act == crouching) return;
            Step(howling);
            CryRpc(SfxId.TwinHowl, 1f, Random.Range(0.94f, 1.04f));
        }

        public override EnemyAnim ServerPose(EnemyAnim next) => act == 0 || act == snarling ? next : EnemyAnim.Idle;

        protected override void ShowPhase(byte value)
        {
            switch (value & actMask)
            {
                case crouching:
                    body.PlayFor("armar", crouchTime, 0.1f);
                    break;
                case leaping:
                    body.Play("bote", 0.05f);
                    break;
                case landed:
                    body.PlayFor("aterrar", landTime, 0.08f);
                    break;
                case biting:
                    body.PlayFor("morder", biteTime, 0.1f);
                    break;
                case howling:
                    body.PlayFor("uivar", howlTime, 0.2f);
                    break;
                default:
                    body.Stop(0.22f);
                    break;
            }
        }

        protected override void Animate(float dt)
        {
            byte value = phase.Value;
            body.limp[0] = Mathf.MoveTowards(body.limp[0], (value & firstDead) != 0 ? 1f : 0f, dt * 5f);
            body.limp[1] = Mathf.MoveTowards(body.limp[1], (value & secondDead) != 0 ? 1f : 0f, dt * 5f);
            if (look.isDead)
            {
                body.Fall(dt);
                return;
            }
            int now = value & actMask;
            if (now == 0 || now == snarling)
            {
                bool still = now == snarling && look.planarVelocity.sqrMagnitude < 0.12f;
                if (still && body.action != "rosnar") body.Play("rosnar", 0.25f);
                else if (!still && body.action == "rosnar") body.Stop(0.2f);
                if (now == 0 && look.windup01 > 0f && body.action != "morder") body.PlayFor("morder", enemy.attackWindup + 0.6f, 0.1f);
                else if (now == 0 && body.action == "morder" && body.actionAge01 >= 1f) body.Stop(0.15f);
            }
            body.gazeWeight = now == 0 || now == snarling || now == crouching ? 1f : 0f;
            body.Tick(dt);
            Track();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            lastPounce.Clear();
            pack.Clear();
        }
    }
}
