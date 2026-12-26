using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class DragaoGeodo
    {
        const float takeOffRadius = 8.5f;
        const float landRadius = 6.5f;
        const int laneCuts = 5;
        const int songWaves = 5;

        static readonly float[] laneTurns = { 0f, 24f, -24f, 48f, -48f, 78f, -78f, 110f, -110f, 180f };

        readonly List<Vector4> spots = new List<Vector4>(32);
        float perchAngle;

        static float Roof(Vector3 at) => Game.terrain != null && Game.terrain.isGenerated && Game.terrain.hasCeiling ? Game.terrain.CeilingAt(at.x, at.z) : float.MaxValue;

        float CruiseLevel(Vector3 at, Vector3 way, float height)
        {
            float floor = GroundHeight(at);
            float roof = Roof(at);
            for (int i = 0; i < 4; i++)
            {
                Vector3 point = at + way * (9f * i);
                float ground = GroundHeight(point);
                float above = Roof(point);
                float from = Mathf.Min(Mathf.Max(ground, at.y) + 30f, above - 3f);
                floor = Mathf.Max(floor, BossWorld.ObstacleTop(point, from, ground));
                roof = Mathf.Min(roof, above);
            }
            return Mathf.Min(floor + height, Mathf.Max(floor + 4f, roof - 15f));
        }

        void Steer(Vector3 goal, float speed, float push, float dt)
        {
            Vector3 want = goal - transform.position;
            float distance = want.magnitude;
            Vector3 desired = distance > 0.01f ? want / distance * Mathf.Min(speed, 2.5f + distance * 1.5f) : Vector3.zero;
            flight = Vector3.MoveTowards(flight, desired, push * dt);
            Glide(transform.position + flight * dt);
        }

        void Glide(Vector3 next)
        {
            Vector3 kept = ClampToLeash(TundraBossKit.Bounded(next));
            float floor = GroundHeight(kept);
            kept.y = Mathf.Clamp(next.y, floor + 0.15f, Mathf.Max(floor + 2f, Roof(kept) - 13f));
            transform.position = kept;
        }

        void Loiter(Vector3 focus, float range, float dt)
        {
            Vector3 offset = TundraBossKit.Planar(transform.position - focus);
            if (offset.sqrMagnitude < 1f) offset = forward;
            Vector3 lead = TundraBossKit.Rotate(offset.normalized, loiterWay * 46f);
            Vector3 goal = focus + lead * range;
            goal.y = CruiseLevel(transform.position, TundraBossKit.PlanarDirection(transform.position, goal, forward), cruiseHeight);
            Steer(goal, cruiseSpeed, 17f, dt);
            FaceDirection(flight, dt, 2.2f);
        }

        IEnumerator TakeOff(bool strike)
        {
            SetAct(DragonAct.TakeOff);
            Vector3 here = Ground(transform.position);
            float windup = strike ? Mathf.Max(1.3f, BodyCircleEscape(takeOffRadius, 0f)) : 1.15f;
            if (strike) TelegraphCircle(here, takeOffRadius, windup);
            yield return Wait(windup);
            if (!isAlive) yield break;
            fallen = false;
            strainValue = 0f;
            strain.Value = 0;
            flying = true;
            flight = Vector3.up * 11f + forward * 2f;
            SetAct(DragonAct.Climb);
            if (strike) DamageCircle(here, takeOffRadius, baseDamage * 0.45f, false, 12f);
            PlayFx(fxGust, here, 2.4f);
            PlaySound(SfxId.DragonWing, here + Vector3.up * 5f, 1f, 0.7f);
            ShakePlayers(here, 45f, 0.45f);
            BreakCrystalsAt(here, 7f);
            float timer = 0f;
            while (timer < 1.25f && isAlive)
            {
                Vector3 goal = transform.position + forward * 5f;
                goal.y = CruiseLevel(transform.position, forward, cruiseHeight);
                Steer(goal, 14f, 20f, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator DiveAttack(PlayerAgent prey, bool airborne)
        {
            BeginMove(moveDive);
            neverDived = false;
            if (!airborne) yield return TakeOff(true);
            if (!isAlive) yield break;
            if (airborne)
            {
                fallen = false;
                strainValue = 0f;
                strain.Value = 0;
            }
            SetAct(DragonAct.Fly);
            loiterWay = Random.value < 0.5f ? -1 : 1;
            float timer = 0f;
            float circling = enraged ? 1.7f : 2.6f;
            while (timer < circling && isAlive && !fallen)
            {
                Loiter(target != null ? target.transform.position : homePoint, 22f, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            int passes = enraged ? 3 : 2;
            for (int i = 0; i < passes && isAlive && !fallen; i++)
            {
                PlayerAgent next = i == 0 && IsValidTarget(prey) ? prey : RandomTarget();
                if (i == passes - 1 && Time.time >= snatchReady && CanSnatch(next))
                {
                    yield return SnatchPass(next);
                    break;
                }
                if (next == null || !ChooseLane(Keep(TundraBossKit.Predict(next, 0.5f, 3f)), out Vector3 from, out Vector3 to)) break;
                yield return DivePass(from, to);
            }
            diveReady = Time.time + (enraged ? 13f : 17f);
            if (!isAlive) yield break;
            if (fallen)
            {
                yield return Fall();
                yield break;
            }
            if (!flying) yield break;
            Vector3 near = target != null ? target.transform.position : homePoint;
            yield return Touchdown(near + TundraBossKit.PlanarDirection(near, transform.position, forward) * 14f);
            if (isAlive && !flying) yield return Rest(2.3f, 1.6f);
        }

        IEnumerator SnatchAlone(PlayerAgent prey)
        {
            BeginMove(moveSnatch);
            yield return TakeOff(false);
            if (!isAlive) yield break;
            SetAct(DragonAct.Fly);
            float timer = 0f;
            while (timer < 1f && isAlive && !fallen)
            {
                Loiter(prey.transform.position, 22f, Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            if (isAlive && !fallen) yield return SnatchPass(prey);
            if (!isAlive) yield break;
            if (fallen) yield return Fall();
            else if (flying)
            {
                Vector3 near = prey != null ? prey.transform.position : homePoint;
                yield return Touchdown(near + TundraBossKit.PlanarDirection(near, transform.position, forward) * 14f);
                if (isAlive && !flying) yield return Rest(2.3f, 1.6f);
            }
        }

        bool ChooseLane(Vector3 through, out Vector3 from, out Vector3 to)
        {
            Vector3 straight = TundraBossKit.PlanarDirection(transform.position, through, forward);
            float best = 7f;
            from = through;
            to = through;
            for (int k = 0; k < laneTurns.Length; k++)
            {
                Vector3 way = TundraBossKit.Rotate(straight, laneTurns[k]);
                float cost = Mathf.Abs(laneTurns[k]) * 0.012f;
                float previous = GroundHeight(through - way * diveReach);
                for (float d = -diveReach; d <= diveReach; d += 4.2f)
                {
                    Vector3 point = through + way * d;
                    float ground = GroundHeight(point);
                    if (BossWorld.ObstacleTop(point, ground + 9f, ground) > ground + 2.4f) cost += 1.6f;
                    cost += Mathf.Max(0f, Mathf.Abs(ground - previous) - 1.6f);
                    previous = ground;
                }
                if ((BurrowStep(transform.position, through + way * diveReach) - (through + way * diveReach)).sqrMagnitude > 0.1f) cost += 3f;
                if (cost >= best) continue;
                best = cost;
                from = Keep(through - way * diveReach);
                to = Keep(through + way * diveReach);
            }
            return best < 7f && PlanarDistance(from, to) > diveReach;
        }

        IEnumerator DivePass(Vector3 from, Vector3 to)
        {
            Vector3 way = TundraBossKit.PlanarDirection(from, to, forward);
            Vector3 start = from - way * diveRunUp;
            start.y = Mathf.Max(CruiseLevel(start, way, cruiseHeight + 2f), GroundHeight(from) + cruiseHeight);
            SetAct(DragonAct.Fly);
            float timer = 0f;
            while (timer < 3f && isAlive && !fallen && (transform.position - start).sqrMagnitude > 16f)
            {
                Steer(start, cruiseSpeed * 1.5f, 34f, Time.deltaTime);
                FaceDirection(PlanarDistance(transform.position, start) > 12f ? flight : way, Time.deltaTime, 2.6f);
                timer += Time.deltaTime;
                yield return null;
            }
            if (!isAlive || fallen) yield break;
            SetAct(DragonAct.Aim);
            float runUp = Mathf.Max(8f, PlanarDistance(transform.position, from));
            float lane = PlanarDistance(from, to);
            float swoop = 1.65f * runUp / diveSpeed;
            float cross = lane / diveSpeed;
            float hold = Mathf.Max(0.7f, LineEscape(diveWidth) + 0.15f - swoop - cross * 0.5f / laneCuts);
            for (int k = 0; k < laneCuts; k++) TelegraphLine(Vector3.Lerp(from, to, k / (float)laneCuts), Vector3.Lerp(from, to, (k + 1f) / laneCuts), diveWidth, hold + swoop + cross * (k + 0.5f) / laneCuts, telegraphColor);
            PlaySound(SfxId.DragonRoar, transform.position + Vector3.up * bodyLift, 0.8f, 1.25f);
            timer = 0f;
            while (timer < hold && isAlive && !fallen)
            {
                Steer(start, 5f, 26f, Time.deltaTime);
                FaceDirection(way, Time.deltaTime, 3f);
                timer += Time.deltaTime;
                yield return null;
            }
            if (!isAlive || fallen) yield break;
            SetAct(DragonAct.Dive);
            PlaySound(SfxId.DragonWing, transform.position + Vector3.up * bodyLift, 1f, 1.2f);
            Vector3 high = transform.position;
            Vector3 entry = from + Vector3.up * 0.7f;
            Vector3 along = TundraBossKit.PlanarDirection(high, from, way);
            float clock = 0f;
            while (clock < swoop && isAlive && !fallen)
            {
                clock += Time.deltaTime;
                float t = Mathf.Clamp01(clock / swoop);
                float gone = 0.35f * t + 0.65f * t * t;
                Vector3 next = Vector3.Lerp(high, entry, gone);
                next.y = Mathf.Lerp(high.y, entry.y, t * t * (3f - 2f * t));
                flight = along * Mathf.Lerp(8f, diveSpeed, t) + Vector3.up * ((next.y - transform.position.y) / Mathf.Max(0.001f, Time.deltaTime));
                Glide(next);
                FaceDirection(way, Time.deltaTime, 3f);
                yield return null;
            }
            clock = 0f;
            int struck = 0;
            float level = transform.position.y;
            FellAlong(from, to, diveWidth * 0.5f);
            while (clock < cross && isAlive && !fallen)
            {
                clock += Time.deltaTime;
                float t = Mathf.Clamp01(clock / cross);
                Vector3 next = Vector3.Lerp(from, to, t);
                level = Mathf.Lerp(level, GroundHeight(next + way * 3f) + 0.7f + Mathf.Max(0f, t - 0.8f) * 9f, 1f - Mathf.Exp(-12f * Time.deltaTime));
                next.y = Mathf.Max(level, GroundHeight(next) + 0.25f);
                flight = way * diveSpeed;
                Glide(next);
                FaceDirection(way, Time.deltaTime, 3f);
                while (struck < laneCuts && t >= (struck + 0.5f) / laneCuts)
                {
                    Vector3 first = Vector3.Lerp(from, to, struck / (float)laneCuts);
                    Vector3 second = Vector3.Lerp(from, to, (struck + 1f) / laneCuts);
                    DamageLine(first, second, diveWidth, baseDamage * diveDamage, true, 11f);
                    Vector3 middle = Ground((first + second) * 0.5f);
                    PlayFx(fxSlam, middle, 1f, way);
                    PlayFx(fxScar, middle, 1f, Ground(second) - Ground(first));
                    ImpactWorld(middle, 3f, 0.55f);
                    ShakePlayers(middle, 34f, 0.4f);
                    if (struck % 2 == 0) PlaySound(SfxId.BossSlam, middle, 0.7f, 1.1f);
                    StartCoroutine(Furrow(first, second, struck));
                    struck++;
                }
                yield return null;
            }
            if (!isAlive || fallen) yield break;
            SetAct(DragonAct.Climb);
            PlaySound(SfxId.DragonWing, transform.position + Vector3.up * bodyLift, 1f, 0.85f);
            flight = way * diveSpeed * 0.85f + Vector3.up * 7f;
            timer = 0f;
            while (timer < 1f && isAlive && !fallen)
            {
                Vector3 goal = transform.position + way * 16f;
                goal.y = CruiseLevel(transform.position, way, cruiseHeight + 1f);
                Steer(goal, cruiseSpeed * 1.2f, 24f, Time.deltaTime);
                FaceDirection(flight, Time.deltaTime, 1.6f);
                timer += Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator Furrow(Vector3 from, Vector3 to, int index)
        {
            yield return new WaitForSeconds(0.26f);
            if (!IsSpawned || !isAlive) yield break;
            Vector3 side = Vector3.Cross(Vector3.up, TundraBossKit.PlanarDirection(from, to, forward));
            for (int k = 0; k < 2; k++)
            {
                Vector3 point = Keep(Vector3.Lerp(from, to, 0.25f + 0.5f * k) + side * (((index + k) % 2 == 0 ? 1f : -1f) * Random.Range(0.7f, 1.9f)));
                Plant(sproutKind, point, Random.Range(0f, 360f));
                PlayFx(fxErupt, point, 0.75f);
            }
            PlaySound(SfxId.DragonCrystal, (from + to) * 0.5f, 0.7f, Random.Range(1.05f, 1.3f));
        }

        IEnumerator Touchdown(Vector3 near)
        {
            Vector3 spot = LandingSpot(near);
            SetAct(DragonAct.Fly);
            Vector3 above = spot + Vector3.up * 8.5f;
            float timer = 0f;
            while (timer < 4.5f && isAlive && !fallen && (transform.position - above).sqrMagnitude > 30f)
            {
                Vector3 goal = above;
                if (PlanarDistance(transform.position, above) > 14f) goal.y = Mathf.Max(goal.y, CruiseLevel(transform.position, TundraBossKit.PlanarDirection(transform.position, above, forward), 8f));
                Steer(goal, cruiseSpeed * 1.1f, 24f, Time.deltaTime);
                FaceDirection(flight, Time.deltaTime, 2f);
                timer += Time.deltaTime;
                yield return null;
            }
            if (!isAlive) yield break;
            if (fallen)
            {
                yield return Fall();
                yield break;
            }
            SetAct(DragonAct.Land);
            float windup = Mathf.Max(1.5f, CircleEscape(landRadius));
            TelegraphCircle(spot, landRadius, windup);
            PlaySound(SfxId.DragonWing, transform.position + Vector3.up * bodyLift, 1f, 0.75f);
            Vector3 from = transform.position;
            float clock = 0f;
            while (clock < windup && isAlive)
            {
                clock += Time.deltaTime;
                float t = Mathf.Clamp01(clock / windup);
                float flat = Mathf.Clamp01(t / 0.62f);
                flat = flat * (2f - flat);
                Vector3 next = Vector3.Lerp(from, spot, flat);
                next.y = Mathf.Lerp(from.y, spot.y, Mathf.Pow(t, 2.4f));
                transform.position = next;
                PlayerAgent prey = target;
                if (prey != null) FaceDirection(prey.transform.position - transform.position, Time.deltaTime, 1.8f);
                yield return null;
            }
            if (!isAlive) yield break;
            flying = false;
            flight = Vector3.zero;
            transform.position = spot;
            ImpactWorld(spot, radius * 0.95f, 1f);
            BreakCrystalsAt(spot, 6f);
            DamageCircle(spot, landRadius, baseDamage * 0.85f, false, 9f);
            PlayFx(fxSlam, spot, 2.2f);
            PlaySound(SfxId.BossSlam, spot, 1f, 0.8f);
            ShakePlayers(spot, 60f, 0.7f);
            SetAct(DragonAct.Slam);
            yield return Wait(0.5f);
        }

        IEnumerator Fall()
        {
            SetAct(DragonAct.Crash);
            Vector3 from = transform.position;
            PlayFx(fxGlass, from + Vector3.up * bodyLift, 2.4f);
            PlaySound(SfxId.CrystalBreak, from + Vector3.up * bodyLift, 1f, 0.6f);
            PlaySound(SfxId.DragonRoar, from + Vector3.up * bodyLift, 1f, 0.75f);
            Vector3 point = OpenGround(Keep(from + Vector3.ClampMagnitude(TundraBossKit.Planar(flight), 16f)), 5f, 8f);
            float seconds = Mathf.Max(1.3f, CircleEscape(landRadius));
            TelegraphCircle(point, landRadius, seconds);
            float clock = 0f;
            while (clock < seconds && isAlive)
            {
                clock += Time.deltaTime;
                float t = Mathf.Clamp01(clock / seconds);
                Vector3 next = Vector3.Lerp(from, point, t * (1.6f - 0.6f * t));
                next.y = Mathf.Lerp(from.y, point.y, t * t) + Mathf.Sin(t * Mathf.PI) * 1.6f;
                transform.position = next;
                transform.Rotate(0f, 70f * Time.deltaTime, 0f);
                yield return null;
            }
            if (!isAlive) yield break;
            flying = false;
            flight = Vector3.zero;
            transform.position = point;
            strain.Value = 255;
            ImpactWorld(point, 6f, 1f);
            BreakCrystalsAt(point, 7f);
            DamageCircle(point, landRadius, baseDamage * 0.7f, true, 9f);
            PlayFx(fxSlam, point, 3f);
            PlayFx(fxGlass, point + Vector3.up * 3f, 2f);
            PlaySound(SfxId.BossSlam, point, 1f, 0.55f);
            ShakePlayers(point, 90f, 1f);
            SetAct(DragonAct.Downed);
            yield return Recover(downedTime, downedTime * 0.85f);
            if (!isAlive) yield break;
            fallen = false;
            strainValue = 0f;
            strain.Value = 0;
            diveReady = Mathf.Max(diveReady, Time.time + 14f);
            SetAct(DragonAct.Roar);
            yield return Wait(0.35f);
            Roar();
            yield return Wait(1.1f);
        }

        IEnumerator Song()
        {
            BeginMove(moveSong);
            Vector3 spot = OpenGround(Keep(transform.position + forward * 20f), 6f, 26f);
            float windup = Mathf.Max(2.2f, CircleEscape(spireRadius));
            SetAct(DragonAct.Roar);
            Roar();
            TelegraphCircle(spot, spireRadius, windup);
            yield return Turn(spot - transform.position, windup - 0.95f, 1.6f);
            if (!isAlive) yield break;
            SetAct(DragonAct.SlamWindup);
            yield return Wait(0.7f);
            SetAct(DragonAct.Slam);
            yield return Wait(0.25f);
            if (!isAlive) yield break;
            RaiseSpire(spot);
            yield return Wait(0.6f);
            yield return TakeOff(false);
            if (!isAlive) yield break;
            yield return Alight(spot);
            for (int wave = 0; wave < songWaves && isAlive && SpireStands(); wave++)
            {
                SetAct(DragonAct.Sing);
                PlaySound(SfxId.DragonRoar, transform.position + Vector3.up * 13f, 0.9f, 1.3f + 0.05f * wave);
                Stalactites(wave);
                Resonate(3 + wave / 2);
                yield return Perch(spot, 1.15f);
                if (!isAlive || !SpireStands()) break;
                SetAct(DragonAct.Cling);
                yield return Perch(spot, enraged && wave > 1 ? 1.5f : 1.9f);
            }
            songReady = Time.time + 46f;
            if (!isAlive) yield break;
            Vector3 outward = -forward;
            if (!SpireStands())
            {
                flight = outward * 5f;
                fallen = true;
                yield return Fall();
                yield break;
            }
            flight = outward * 13f + Vector3.up * 6f;
            BreakSpire();
            SetAct(DragonAct.Climb);
            float timer = 0f;
            while (timer < 0.8f && isAlive)
            {
                Steer(transform.position + outward * 12f + Vector3.up * 2f, 15f, 14f, Time.deltaTime);
                FaceDirection(outward, Time.deltaTime, 3.4f);
                timer += Time.deltaTime;
                yield return null;
            }
            Vector3 near = target != null ? target.transform.position : homePoint;
            yield return Touchdown(near + TundraBossKit.PlanarDirection(near, transform.position, forward) * 13f);
            if (isAlive && !flying) yield return Rest(2.4f, 1.8f);
        }

        IEnumerator Alight(Vector3 spot)
        {
            SetAct(DragonAct.Fly);
            loiterWay = Random.value < 0.5f ? -1 : 1;
            float timer = 0f;
            while (timer < 2.1f && isAlive && SpireStands())
            {
                Vector3 offset = TundraBossKit.Planar(transform.position - spot);
                Vector3 lead = TundraBossKit.Rotate(offset.sqrMagnitude > 1f ? offset.normalized : forward, loiterWay * 52f);
                Vector3 goal = spot + lead * Mathf.Lerp(15f, 9f, timer / 2.1f);
                goal.y = spot.y + perchHeight + 1f;
                Steer(goal, cruiseSpeed, 26f, Time.deltaTime);
                FaceDirection(flight, Time.deltaTime, 2.4f);
                timer += Time.deltaTime;
                yield return null;
            }
            Vector3 away = TundraBossKit.PlanarDirection(spot, transform.position, forward);
            perchAngle = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            Vector3 from = transform.position;
            Quaternion turned = transform.rotation;
            SetAct(DragonAct.Cling);
            timer = 0f;
            while (timer < 0.75f && isAlive)
            {
                timer += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, timer / 0.75f);
                PerchAt(spot, out Vector3 place, out Quaternion facing);
                transform.position = Vector3.Lerp(from, place, t);
                transform.rotation = Quaternion.Slerp(turned, facing, t);
                yield return null;
            }
            flight = Vector3.zero;
            PlayFx(fxErupt, transform.position + Vector3.up * bodyLift, 1f);
            PlaySound(SfxId.DragonCrystal, transform.position + Vector3.up * bodyLift, 1f, 0.7f);
            ShakePlayers(spot, 50f, 0.4f);
        }

        void PerchAt(Vector3 spot, out Vector3 place, out Quaternion facing)
        {
            Vector3 outward = Quaternion.Euler(0f, perchAngle, 0f) * Vector3.forward;
            place = spot + outward * perchReach + Vector3.up * (perchHeight - bodyLift);
            facing = Quaternion.LookRotation(-outward);
        }

        IEnumerator Perch(Vector3 spot, float seconds)
        {
            float timer = 0f;
            while (timer < seconds && isAlive && SpireStands())
            {
                PlayerAgent prey = target;
                if (prey != null)
                {
                    Vector3 way = TundraBossKit.PlanarDirection(spot, prey.transform.position, -forward);
                    perchAngle = Mathf.MoveTowardsAngle(perchAngle, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 34f * Time.deltaTime);
                }
                PerchAt(spot, out Vector3 place, out Quaternion facing);
                transform.position = place;
                transform.rotation = facing;
                timer += Time.deltaTime;
                yield return null;
            }
        }

        void Stalactites(int wave)
        {
            spots.Clear();
            IReadOnlyList<PlayerAgent> prey = Targets();
            float start = Random.Range(0f, 360f);
            for (int i = 0; i < prey.Count && spots.Count < 26; i++)
            {
                Vector3 at = TundraBossKit.Predict(prey[i], 0.3f, 2f);
                if (wave % 2 == 0)
                {
                    for (int k = 0; k < 7; k++) AddSpot(at + TundraBossKit.Rotate(Vector3.forward, start + k * 360f / 7f) * 5.6f, fallRadius);
                    continue;
                }
                AddSpot(at, fallRadius * 1.25f);
                for (int k = 0; k < 3; k++) AddSpot(at + TundraBossKit.Rotate(Vector3.forward, start + k * 120f) * Random.Range(7f, 11f), fallRadius);
            }
            for (int i = 0; i < spots.Count; i++)
            {
                var point = new Vector3(spots[i].x, spots[i].y, spots[i].z);
                float wide = spots[i].w;
                float delay = Mathf.Max(1.75f, CircleEscape(wide)) + (i % 7) * 0.04f;
                TelegraphShadow(point, wide, delay);
                TelegraphCircle(point, wide, delay, telegraphColor);
                float room = Roof(point) - point.y;
                StalactiteRpc(point, delay, room < 170f ? Mathf.Max(12f, room - 1f) : 44f);
                StartCoroutine(StalactiteHit(point, wide, delay, i));
            }
        }

        void AddSpot(Vector3 at, float wide)
        {
            Vector3 point = Keep(at);
            for (int i = 0; i < spots.Count; i++)
            {
                if (PlanarDistance(new Vector3(spots[i].x, 0f, spots[i].z), point) < 2.4f) return;
            }
            spots.Add(new Vector4(point.x, point.y, point.z, wide));
        }

        IEnumerator StalactiteHit(Vector3 point, float wide, float delay, int index)
        {
            yield return new WaitForSeconds(delay);
            if (!IsSpawned || !isAlive) yield break;
            DamageCircle(point, wide, baseDamage * fallDamage, true, 5f);
            ShakePlayers(point, 24f, 0.25f);
            if (index % 3 == 0) Plant(sproutKind, point, Random.Range(0f, 360f));
        }
    }
}
