using System;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public class EnemyBehaviourHollowArcher : EnemyBehaviourHollow
    {
        const byte drawing = 6;
        const byte loosing = 7;
        const byte lofting = 8;
        const byte lofted = 9;
        const float eyeHeight = 1.62f;
        const float peekStep = 0.55f;
        const int peekTries = 4;
        const float watchSeconds = 7f;
        const float lookoutStep = 0.4f;
        const int lookoutTries = 12;
        const float viewReach = 16f;
        const float viewWanted = 62f;

        [Serializable]
        public class Bow
        {
            public string idle = "vigilia";
            public string walk = "ronda";
            public string ready = "guarda";
            public string step = "guarda_passo";
            public string draw = "puxa";
            public string loose = "solta";
            public string loft = "puxa_alto";
            public string lofted = "solta_alto";
            public string bash = "coronhada";
            public float drawTime = 1.25f;
            public float lockAt = 0.8f;
            public float looseTime = 0.95f;
            public float speed = 34f;
            public float gravity = 7f;
            public float damage = 20f;
            public float push = 2.5f;
            public Vector2 pause = new Vector2(1.1f, 2f);
            public SfxId drawSound = SfxId.BowDraw;
            public SfxId looseSound = SfxId.BowShot;
        }

        public Bow[] bows = new Bow[0];
        public int[] bowOfLook = new int[0];
        public float shootRange = 48f;
        public float closeRange = 2.3f;
        public float lead = 0.6f;
        public float spread = 0.011f;
        public float loftWait = 2.2f;
        public float loftRadius = 1.15f;
        public float shotGap = 0.85f;
        public GameObject arrowPrefab;
        public GameObject boltPrefab;
        public GameObject looseVfx;

        Bow bow;
        Vector3 aim;
        bool locked;
        float hidden;
        float peek;
        float loftTimer;
        Vector3 perch;
        bool perched;
        float watching;
        Vector3 ground;

        public override HollowRank rank => HollowRank.Bow;
        public Bow held => bow;
        public int volleys { get; private set; }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            Arm();
            perched = false;
        }

        public override void Wear(int chosen)
        {
            base.Wear(chosen);
            Arm();
        }

        void Arm()
        {
            int look = gear.look;
            bow = bows[look < bowOfLook.Length ? bowOfLook[look] : 0];
            body.Gait(bow.idle, bow.walk);
            body.Stance(bow.ready, bow.step);
        }

        protected override float slack => 0.18f;

        protected override void Settle()
        {
            enemy.leashRange = Mathf.Max(enemy.leashRange, shootRange);
            Vector3 position = transform.position;
            Vector3 ahead = enemy.facing;
            Vector3 side = new Vector3(ahead.z, 0f, -ahead.x);
            Vector3 choice = position;
            float best = Outlook(position, ahead);
            for (int i = 0; i < lookoutTries && best < viewWanted; i++)
            {
                float shift = (i / 2 + 1) * lookoutStep * (i % 2 == 0 ? 1f : -1f);
                if (!Footed(position, position + side * shift, out Vector3 spot)) continue;
                float view = Outlook(spot, ahead);
                if (view <= best + 4f) continue;
                best = view;
                choice = spot;
            }
            if (choice == position) return;
            enemy.Rehome(choice);
            enemy.Relocate(choice);
        }

        static float Outlook(Vector3 position, Vector3 ahead)
        {
            Vector3 eye = position + Vector3.up * eyeHeight;
            float total = 0f;
            for (int i = -2; i <= 2; i++)
            {
                Vector3 way = Quaternion.AngleAxis(i * 9f, Vector3.up) * ahead + Vector3.down * 0.12f;
                total += Physics.Raycast(eye, way, out RaycastHit hit, viewReach, HollowArrow.solidMask, QueryTriggerInteraction.Ignore) ? hit.distance : viewReach;
            }
            return total;
        }

        static bool Footed(Vector3 from, Vector3 spot, out Vector3 floor)
        {
            floor = spot;
            if (!Physics.Raycast(spot + Vector3.up, Vector3.down, out RaycastHit hit, 1.6f, Layers.groundMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(hit.point.y - from.y) > 0.5f) return false;
            floor = hit.point;
            if (Physics.CheckCapsule(spot + Vector3.up * 0.7f, spot + Vector3.up * 1.6f, 0.3f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            return !Physics.Linecast(from + Vector3.up, floor + Vector3.up, Layers.groundMask, QueryTriggerInteraction.Ignore);
        }

        protected override bool Keep(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            if (!enemy.isAlerted)
            {
                watching = 0f;
                return base.Keep(dt, position, out desired);
            }
            watching += dt;
            enemy.Face(Quaternion.Euler(0f, Mathf.Sin(watching * 0.9f) * 24f, 0f) * Flat(enemy.interestPoint - position));
            if (watching < watchSeconds) return true;
            watching = 0f;
            enemy.DropInterest();
            return true;
        }

        static bool Clear(Vector3 eye, PlayerAgent target)
        {
            Vector3 feet = target.transform.position;
            if (!Physics.Linecast(eye, feet + Vector3.up * 1.15f, HollowArrow.solidMask, QueryTriggerInteraction.Ignore)) return true;
            return !Physics.Linecast(eye, target.eyePosition, HollowArrow.solidMask, QueryTriggerInteraction.Ignore);
        }

        protected override bool Command(float dt, Vector3 position, out Vector3 desired)
        {
            desired = Vector3.zero;
            PlayerAgent target = enemy.target;
            byte now = phase.Value;
            if (now >= drawing && now <= lofted)
            {
                Shoot(now, target, position);
                return true;
            }
            if (target == null || now == calm) return false;
            Vector3 offset = target.transform.position - position;
            float distance = Flat(offset).magnitude;
            if (distance > shootRange) return false;
            enemy.HoldAttack(0.4f);
            enemy.Face(offset);
            if (distance < closeRange * grown && Mathf.Abs(offset.y) < 1.8f && enemy.Reaches(target)) return false;
            Vector3 eye = position + Vector3.up * (eyeHeight * grown);
            bool sees = Clear(eye, target);
            hidden = sees ? 0f : hidden + dt;
            peek -= dt;
            if (!sees && peek <= 0f)
            {
                peek = 0.7f;
                Peek(position, target);
            }
            if (sees && wait <= 0f && !enemy.isStaggered && HollowOrder.ClaimShot(target, shotGap))
            {
                shotAt = Time.time;
                locked = false;
                Enter(drawing);
                return true;
            }
            loftTimer -= dt;
            if (hidden > loftWait && wait <= 0f && loftTimer <= 0f && bow.loft.Length > 0 && distance > 6f && HollowOrder.ClaimShot(target, shotGap * 2f))
            {
                loftTimer = 0.6f;
                ground = GroundBelow(enemy.believedPosition);
                if (HollowShot.Lob(eye + Vector3.up * 0.3f, ground, bow.gravity * 2f).isFree)
                {
                    shotAt = Time.time;
                    locked = false;
                    Enter(lofting);
                    return true;
                }
            }
            if (distance < 5f && wait > 0.2f && Mathf.Abs(offset.y) < 1.8f && Planar(position, enemy.home) < 5f)
            {
                Vector3 back = -Flat(offset).normalized;
                desired = Footing(position, back * guardPace);
                return true;
            }
            if (!perched) return true;
            Vector3 gap = Flat(perch - position);
            if (gap.magnitude > 0.15f) desired = gap.normalized * Mathf.Min(guardPace, gap.magnitude * 3f);
            else perched = false;
            return true;
        }

        protected override bool Fight(float dt, PlayerAgent target, Vector3 position, Vector3 offset, float distance, out Vector3 desired)
        {
            desired = Vector3.zero;
            enemy.Face(offset);
            if (Choose(dt, distance, Vector3.Angle(enemy.facing, Flat(offset)))) return true;
            if (wait > 0.3f && Planar(position, enemy.home) < 2.4f) desired = Flat(offset).normalized * (-guardPace * 0.7f);
            return true;
        }

        void Peek(Vector3 position, PlayerAgent target)
        {
            Vector3 way = Flat(target.transform.position - position).normalized;
            Vector3 side = new Vector3(way.z, 0f, -way.x);
            for (int i = 1; i <= peekTries * 2; i++)
            {
                Vector3 spot = position + side * ((i + 1) / 2 * peekStep * (i % 2 == 0 ? 1f : -1f));
                if (Planar(spot, enemy.home) > Mathf.Max(2.6f, enemy.patrolRadius)) continue;
                if (!Footed(position, spot, out Vector3 floor) || !Clear(floor + Vector3.up * eyeHeight, target)) continue;
                perch = floor;
                perched = true;
                return;
            }
        }

        Vector3 Nock(Vector3 position, Vector3 way) => position + Vector3.up * (1.5f * grown) + way * (0.55f * grown);

        void Shoot(byte now, PlayerAgent target, Vector3 position)
        {
            if (enemy.isStaggered)
            {
                wait = 0.8f;
                Enter(ready);
                return;
            }
            bool high = now == lofting || now == lofted;
            if (now == loosing || now == lofted)
            {
                enemy.Face(enemy.facing);
                if (phaseClock < bow.looseTime * tempo) return;
                wait = Random.Range(bow.pause.x, bow.pause.y) * (isBold ? 0.6f : 1f);
                Enter(ready);
                return;
            }
            float length = bow.drawTime * tempo;
            if (!locked)
            {
                if (target == null && !high)
                {
                    wait = 0.5f;
                    Enter(ready);
                    return;
                }
                enemy.Face((high ? ground : target.transform.position) - position);
                if (phaseClock < length * bow.lockAt) return;
                locked = true;
                if (!high)
                {
                    Vector3 chest = target.transform.position + Vector3.up * Mathf.Max(0.4f, (target.eyePosition.y - target.transform.position.y) * 0.72f);
                    float distance = Vector3.Distance(position, chest);
                    aim = chest + Flat(PlayerVelocity(target)) * (distance / bow.speed * lead) + Random.insideUnitSphere * (distance * spread);
                }
                return;
            }
            enemy.Face((high ? ground : aim) - position);
            if (phaseClock < length) return;
            Vector3 goal = high ? ground + Vector3.up * 0.2f : aim;
            Vector3 way = Flat(goal - position).normalized;
            Vector3 from = Nock(position, high ? Vector3.Slerp(way, Vector3.up, 0.66f) : (goal - position - Vector3.up * 1.5f).normalized);
            if (Physics.Linecast(position + Vector3.up * (1.5f * grown), from, HollowArrow.solidMask, QueryTriggerInteraction.Ignore)) from = position + Vector3.up * (1.5f * grown);
            HollowShot shot = high ? HollowShot.Lob(from, goal, bow.gravity * 2f) : HollowShot.Aim(from, goal, bow.speed, bow.gravity, false);
            volleys++;
            HollowVolley.ServerLoose(shot, bow.damage * (isBold ? 1.12f : 1f), bow.push, enemy.attackerId);
            LooseRpc(shot, high);
            hidden = 0f;
            Enter(high ? lofted : loosing);
        }

        [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
        void LooseRpc(HollowShot shot, bool high)
        {
            GameObject prefab = bow != null && bow.looseSound == SfxId.CrossbowShot ? boltPrefab : arrowPrefab;
            GameObject arrow = Pools.Spawn(prefab, shot.from, Quaternion.LookRotation(shot.velocity));
            if (arrow != null && arrow.TryGetComponent(out HollowArrow flying)) flying.Launch(shot);
            if (looseVfx != null) Vfx.Spawn(looseVfx, shot.from, Quaternion.LookRotation(shot.velocity));
            Sfx.PlayAt(bow != null ? bow.looseSound : SfxId.BowShot, shot.from, 1f, Random.Range(0.94f, 1.06f));
            if (high) Telegraph(BossTelegraphShape.Circle, shot.At(shot.seconds) + Vector3.up * 0.05f, loftRadius, shot.seconds, danger);
        }

        protected override void ShowPhase(byte value)
        {
            if (value < drawing || value > lofted || look.isDead)
            {
                base.ShowPhase(value);
                return;
            }
            body.brace = 1f;
            bool drawn = value == drawing || value == lofting;
            string clip = value == drawing ? bow.draw : value == loosing ? bow.loose : value == lofting ? bow.loft : bow.lofted;
            body.Play(clip, drawn ? 0.16f : 0.04f, body.Length(clip) / ((drawn ? bow.drawTime : bow.looseTime) * tempo));
            if (drawn) Sfx.PlayAt(bow.drawSound, enemy.center, 0.9f, Random.Range(0.95f, 1.05f));
        }

        protected override void Behold(float dt)
        {
            byte now = phase.Value;
            PlayerAgent near = now == calm ? null : NearestPlayer(transform.position, shootRange);
            bool aiming = now == ready || now == drawing;
            body.gazeWeight = near != null && aiming ? 1f : now == loosing ? body.gazeWeight : 0f;
            if (near != null && aiming) body.gazePoint = near.transform.position + Vector3.up * 1.2f;
        }

        protected override void Marked(string mark)
        {
            if (mark == "range" && bow.looseSound == SfxId.CrossbowShot && body.Plays(bow.loose)) Sfx.PlayAt(SfxId.CrossbowLoad, enemy.center, 0.8f, Random.Range(0.95f, 1.06f));
            else base.Marked(mark);
        }

        float Pull() => phase.Value == drawing || phase.Value == lofting ? Mathf.Clamp01(phaseAge / (bow.drawTime * tempo)) : 0f;

        protected override float Charged(float edge)
        {
            float pull = Pull();
            float glint = pull > bow.lockAt ? 1.8f + Mathf.Sin(Time.time * 55f) * 0.3f : 0f;
            return Mathf.Max(phase.Value == calm ? 0.3f : 0.6f, edge) + pull * pull * 2.2f + glint;
        }

        protected override void Move(float dt)
        {
            base.Move(dt);
            float pull = Pull();
            if (pull > 0f) body.shine = 1f + pull * 0.9f;
        }
    }
}
