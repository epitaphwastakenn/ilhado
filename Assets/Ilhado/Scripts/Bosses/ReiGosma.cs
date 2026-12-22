using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public class ReiGosma : BossBase
    {
        const byte animCrouch = 2;
        const byte animAirborne = 3;
        const byte animLand = 4;
        const byte animSpit = 5;
        const byte animSummon = 6;
        const byte animSplit = 7;
        const byte animHop = 8;
        const byte tagGoo = 1;
        const string moveLeap = "salto";
        const string moveGoo = "cuspe";
        const string moveSummon = "lacaios";
        const string moveSplit = "divisao";

        public Transform body;
        public Transform eyes;
        public Transform mouth;
        public Transform crown;
        public GameObject miniKingPrefab;
        public string minionId = "gosma";
        public float slamRadius = 8f;
        public float slamDamage = 1.2f;
        public float leapHeight = 15f;
        public float hopDistance = 8f;
        public float gooSplash = 3.2f;
        public float puddleRadius = 3.8f;
        public Color gooColor = new Color(0.36f, 0.56f, 1f, 1f);
        public int fxSlam;
        public int fxSplash = 1;
        public int fxSplit = 2;

        Vector3 crownRest;
        Vector3 mouthRest = Vector3.one;
        Vector3 eyesRest = Vector3.one;
        bool posed;
        float squash;
        float squashVelocity;
        float lastVertical;
        float blinkTimer = 3f;
        float blink;
        bool splitPending;
        float nextSummon;

        protected override void OnPhaseChanged(int newPhase)
        {
            if (newPhase > 0) splitPending = true;
        }

        protected override void OnDied(string killerName)
        {
            SnapToSurface();
        }

        protected override IEnumerator MarchStep(Vector3 waypoint, float pace)
        {
            Vector3 offset = waypoint - transform.position;
            offset.y = 0f;
            float distance = offset.magnitude;
            if (distance < 0.5f)
            {
                yield return Wait(0.2f);
                yield break;
            }
            Vector3 landing = transform.position + offset / distance * Mathf.Min(hopDistance * pace * 1.15f, distance);
            SetAnimState(animHop);
            float timer = 0f;
            while (timer < 0.35f && isAlive)
            {
                FaceDirection(offset, Time.deltaTime, 2.5f);
                timer += Time.deltaTime;
                yield return null;
            }
            yield return Leap(landing, 0.75f, 3f);
            if (!isAlive) yield break;
            SetAnimState(animLand);
            Vector3 ground = Ground(transform.position);
            PlaySharedFx(BossSharedFx.Dust, ground, 2.4f);
            ShakePlayers(ground, 40f, 0.18f);
            PlaySound(SfxId.BossSlam, ground, 0.4f, 1.35f);
            yield return Wait(0.22f);
        }

        protected override IEnumerator Ravage(Vector3 point)
        {
            Vector3 landing = LandingSpot(point);
            float flight = 1.1f;
            float windup = Mathf.Max(1.2f, CircleEscape(slamRadius) - flight);
            TelegraphCircle(landing, slamRadius, windup + flight);
            TelegraphShadow(landing, slamRadius * 0.72f, windup + flight);
            SetAnimState(animCrouch);
            PlaySound(SfxId.EnemyGrowl, center, 0.9f, 0.4f);
            yield return Wait(windup);
            if (!isAlive) yield break;
            SetAnimState(animAirborne);
            PlaySound(SfxId.Jump, transform.position, 1f, 0.45f);
            yield return LeapTo(landing, flight, leapHeight);
            if (!isAlive) yield break;
            SetAnimState(animLand);
            Slam(landing);
            yield return Wait(1.2f);
        }

        protected override IEnumerator ServerBrain()
        {
            if (splitPending)
            {
                yield return Split();
                yield break;
            }
            if (target == null) yield break;
            if (DistanceToTarget() > 28f) yield return Hops(2);
            if (!isAlive || target == null) yield break;
            float leapWeight = Fresh(moveLeap, 3f);
            float gooWeight = DistanceToTarget() > 36f ? 0f : Fresh(moveGoo, 3f);
            float summonWeight = Time.time >= nextSummon && summonCount < 2 ? Fresh(moveSummon, 1.4f) : 0f;
            float roll = Random.value * (leapWeight + gooWeight + summonWeight);
            if ((roll -= summonWeight) < 0f) yield return SummonMinions();
            else if ((roll -= leapWeight) < 0f) yield return LeapSlam();
            else yield return GooVolley();
            SetAnimState(animIdle);
            yield return WaitFacingTarget(inPhaseTwo ? 0.2f : 0.45f, 1f);
        }

        IEnumerator Hops(int count)
        {
            for (int i = 0; i < count && isAlive; i++)
            {
                PlayerAgent prey = target;
                if (prey == null) break;
                Vector3 position = transform.position;
                Vector3 offset = prey.transform.position - position;
                offset.y = 0f;
                float distance = offset.magnitude;
                if (distance < 20f) break;
                Vector3 landing = position + offset / distance * Mathf.Min(hopDistance, distance - 16f);
                SetAnimState(animHop);
                yield return WaitFacingTarget(0.3f, 2.5f);
                yield return Leap(landing, 0.7f, 2.6f);
                if (!isAlive) yield break;
                SetAnimState(animLand);
                Vector3 ground = Ground(transform.position);
                PlaySharedFx(BossSharedFx.Dust, ground, 2.4f);
                ShakePlayers(ground, 40f, 0.18f);
                PlaySound(SfxId.BossSlam, ground, 0.4f, 1.35f);
                yield return Wait(0.25f);
            }
            SetAnimState(animIdle);
        }

        IEnumerator LeapSlam()
        {
            BeginMove(moveLeap);
            float flight = inPhaseTwo ? 1f : 1.15f;
            float windup = Mathf.Max(inPhaseTwo ? 1.05f : 1.25f, CircleEscape(slamRadius) - flight);
            Vector3 landing = LandingSpot(PredictTargetPosition(0.3f));
            TelegraphCircle(landing, slamRadius, windup + flight);
            TelegraphShadow(landing, slamRadius * 0.72f, windup + flight);
            SetAnimState(animCrouch);
            PlaySound(SfxId.EnemyGrowl, center, 0.9f, 0.4f);
            float timer = 0f;
            while (timer < windup && isAlive)
            {
                FaceDirection(landing - transform.position, Time.deltaTime, 3f);
                timer += Time.deltaTime;
                yield return null;
            }
            if (!isAlive) yield break;
            SetAnimState(animAirborne);
            PlaySound(SfxId.Jump, transform.position, 1f, 0.45f);
            yield return LeapTo(landing, flight, leapHeight);
            if (!isAlive) yield break;
            SetAnimState(animLand);
            Slam(landing);
            yield return Recover(2.1f, 1.5f);
        }

        void Slam(Vector3 point)
        {
            DamageCircle(point, slamRadius, baseDamage * slamDamage, false, 9f);
            if (inPhaseTwo) Shockwave(point, 22f, 10.5f, baseDamage * 0.5f, gooColor);
            PlayFx(fxSlam, point, slamRadius / 5f);
            ShakePlayers(point, 70f, 0.7f);
            PlaySound(SfxId.BossSlam, point, 1f, 0.75f);
        }

        IEnumerator GooVolley()
        {
            BeginMove(moveGoo);
            SetAnimState(animSpit);
            yield return WaitFacingTarget(0.75f, 2f);
            if (!isAlive) yield break;
            int ring = inPhaseTwo ? 5 : 3;
            Vector3 mouthPoint = transform.position + forward * (radius * 0.95f) + Vector3.up * (height * 0.42f);
            Vector3 focus = PredictTargetPosition(0.4f);
            var volley = new BossVolley { damage = baseDamage * 0.5f, gravity = 1f, color = gooColor, size = 1.4f, splashRadius = gooSplash, lifetime = 10f, knockback = 3f, tag = tagGoo };
            Lob(mouthPoint, focus, 8f, volley, true);
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < ring; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, start + i * 360f / ring, 0f) * Vector3.forward;
                Lob(mouthPoint, Ground(ClampToLeash(focus + direction * Random.Range(9.5f, 12.5f))), Random.Range(8f, 12f), volley, true);
            }
            PlayFx(fxSplash, mouthPoint, 1.6f, forward);
            PlaySound(SfxId.Spit, mouthPoint, 1f, 0.55f);
            yield return Recover(1.9f, 1.4f);
        }

        protected override void OnOrbImpact(byte tag, Vector3 point, bool onGround)
        {
            if (tag != tagGoo) return;
            PlayFx(fxSplash, point, 1.1f);
            if (onGround) HazardZone(point, puddleRadius, 6f, baseDamage * 0.12f, 25f, gooColor);
        }

        IEnumerator SummonMinions()
        {
            BeginMove(moveSummon);
            nextSummon = Time.time + (inPhaseTwo ? 24f : 30f);
            SetAnimState(animSummon);
            PlaySound(SfxId.EnemyGrowl, center, 1f, 0.5f);
            yield return Wait(1f);
            if (!isAlive) yield break;
            int count = inPhaseTwo ? 3 : 2;
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < count; i++)
            {
                Vector3 direction = Quaternion.Euler(0f, start + i * 360f / count, 0f) * Vector3.forward;
                Vector3 point = transform.position + direction * (radius + Random.Range(2.5f, 5f));
                Summon(minionId, point);
                PlayFx(fxSplash, Ground(point), 1.2f);
            }
            ShakePlayers(transform.position, 40f, 0.3f);
            yield return Recover(1.6f, 1.2f);
        }

        IEnumerator Split()
        {
            splitPending = false;
            BeginMove(moveSplit);
            SetAnimState(animSplit);
            Roar();
            yield return Wait(1.4f);
            if (!isAlive) yield break;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 point = transform.position + right * (side * (radius + 4f));
                if (miniKingPrefab != null) Summon(miniKingPrefab, point);
                else Summon(minionId, point);
                PlayFx(fxSplit, Ground(point), 1.8f);
            }
            ShakePlayers(transform.position, 60f, 0.6f);
            PlaySound(SfxId.Splash, center, 1f, 0.5f);
            yield return Recover(1.6f, 1.6f);
            SetAnimState(animIdle);
        }

        void CachePose()
        {
            if (posed) return;
            posed = true;
            if (crown != null) crownRest = crown.localPosition;
            if (mouth != null) mouthRest = mouth.localScale;
            if (eyes != null) eyesRest = eyes.localScale;
        }

        protected override void ClientAnimate(float dt)
        {
            if (body == null) return;
            CachePose();
            byte state = animState.Value;
            float t = animStateTime;
            bool dead = state == animDead;
            float goal = Mathf.Sin(clock * 2.1f) * 0.025f;
            float jiggle = 0f;
            float mouthOpen = 0.35f;
            switch (state)
            {
                case animCrouch:
                    goal += 0.28f;
                    jiggle = 0.035f;
                    mouthOpen = 0.15f;
                    break;
                case animHop:
                    goal += 0.16f;
                    break;
                case animAirborne:
                    goal -= 0.16f;
                    mouthOpen = 0.9f;
                    break;
                case animSpit:
                    goal += t < 0.75f ? 0.12f : -0.1f;
                    mouthOpen = t < 0.75f ? 0.6f + t : 1.6f;
                    break;
                case animSummon:
                    goal -= 0.05f;
                    jiggle = 0.08f;
                    mouthOpen = 0.8f;
                    break;
                case animSplit:
                    goal -= 0.14f;
                    jiggle = 0.12f;
                    mouthOpen = 1.4f;
                    break;
            }
            float vertical = velocity.y;
            if (!dead && Mathf.Abs(vertical) > 1f) goal += Mathf.Clamp(-vertical * 0.012f, -0.2f, 0.12f);
            if (lastVertical < -5f && vertical > -1f) squashVelocity += 4.5f;
            lastVertical = vertical;
            float roar = roarBlend;
            if (roar > 0f)
            {
                goal -= 0.1f * roar;
                mouthOpen = Mathf.Max(mouthOpen, 1.5f * roar);
                jiggle = Mathf.Max(jiggle, 0.05f * roar);
            }
            squashVelocity += (goal - squash) * 90f * dt;
            squashVelocity *= Mathf.Exp(-9f * dt);
            squash = Mathf.Clamp(squash + squashVelocity * dt, -0.4f, 0.5f);
            float shake = jiggle * Mathf.Sin(clock * 47f);
            float scaleY = 1f - squash + shake;
            float scaleXZ = 1f + squash * 0.55f - shake * 0.5f;
            float melt = dead ? deathProgress : 0f;
            if (dead)
            {
                scaleY = Mathf.Lerp(scaleY, 0.22f, melt);
                scaleXZ = Mathf.Lerp(scaleXZ, 1.5f, melt);
                mouthOpen = 1.2f;
            }
            body.localScale = new Vector3(scaleXZ, scaleY, scaleXZ);
            if (crown != null)
            {
                var crownPosition = new Vector3(crownRest.x, crownRest.y * scaleY, crownRest.z);
                float tilt = -8f + Mathf.Sin(clock * 3.1f) * 3f + shake * 60f;
                if (dead)
                {
                    crownPosition += new Vector3(melt * 4f, -crownRest.y * 0.55f * melt, melt * 1.5f);
                    tilt -= 75f * melt;
                }
                crown.localPosition = crownPosition;
                crown.localRotation = Quaternion.Euler(Mathf.Sin(clock * 2.3f) * 3f, clock * 4f, tilt);
            }
            if (eyes != null)
            {
                blinkTimer -= dt;
                if (blinkTimer <= 0f)
                {
                    blinkTimer = Random.Range(2.5f, 5.5f);
                    blink = 1f;
                }
                blink = Mathf.MoveTowards(blink, 0f, dt * 6f);
                float closed = dead ? 0.15f : 1f - 0.9f * Mathf.Sin(blink * Mathf.PI);
                eyes.localScale = new Vector3(eyesRest.x, eyesRest.y * closed, eyesRest.z);
            }
            if (mouth != null) mouth.localScale = new Vector3(mouthRest.x, mouthRest.y * Mathf.Max(0.15f, mouthOpen), mouthRest.z);
        }
    }
}
