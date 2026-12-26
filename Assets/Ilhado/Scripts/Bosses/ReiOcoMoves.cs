using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class ReiOco
    {
        const float releaseTime = 0.22f;
        const float catchHold = 0.5f;
        const float bladeReach = 3.4f;

        IEnumerator Throw(PlayerAgent prey, int times)
        {
            BeginMove(moveThrow);
            for (int n = 0; n < times && isAlive; n++)
            {
                if (prey == null || !prey.isAlive) prey = target;
                if (prey == null) break;
                float escape = LineEscape(laneWidth);
                float windup = Mathf.Max(n == 0 ? throwWindup : throwAgain, escape);
                float aiming = Mathf.Max(0f, windup - Mathf.Max(escape, 1.1f));
                PlayFor(HollowAct.ThrowWindup, windup);
                if (n == 0) Say(HollowLine.Blade, 0.4f);
                yield return Track(prey, aiming, 2.2f);
                if (!isAlive) yield break;
                Vector3 home = Ground(transform.position);
                Vector3 aim = TundraBossKit.PlanarDirection(home, TundraBossKit.Predict(prey, 0.35f, 3f), forward);
                Vector3 from = Ground(home + aim * 4f);
                Vector3 far = Keep(home + aim * laneLength);
                TelegraphLine(from, far, laneWidth, windup - aiming + releaseTime, telegraphColor, flightOut);
                yield return Turn(aim, windup - aiming, 2.6f);
                if (!isAlive) yield break;
                Play(HollowAct.Throw);
                yield return Wait(releaseTime);
                if (!isAlive) yield break;
                Vector3 second = ReturnAim(prey, home, aim);
                Vector3 back = Keep(home + second * laneLength);
                Vector3 mouth = Ground(home + second * 4f);
                TelegraphLine(back, mouth, laneWidth, flightOut + flightTurn, telegraphColor, flightBack);
                double start = NetTime();
                SwordRpc(from, far, back, mouth, start, new Vector3(flightOut, flightTurn, flightBack));
                handDamage = 0f;
                handHero = null;
                fumbled = false;
                handWatched = true;
                if (testFumble) fumbled = true;
                exposed.Value = true;
                struck.Clear();
                yield return Fly(from, far, back, mouth, second);
                handWatched = false;
                exposed.Value = false;
                if (!isAlive) yield break;
                if (fumbled)
                {
                    yield return Impaled();
                    yield break;
                }
                Play(HollowAct.Catch);
                ShakePlayers(transform.position, 40f, 0.3f);
                if (n + 1 < times) yield return Wait(catchHold);
            }
            if (!isAlive) yield break;
            yield return Wait(0.84f);
            ShakePlayers(transform.position + forward * 3f, 45f, 0.5f);
            PlayFx(fxSlam, Ground(transform.position + forward * 2.7f + transform.right * 2.6f), 1.2f);
            yield return Recover(2f, 1.5f);
        }

        Vector3 ReturnAim(PlayerAgent prey, Vector3 home, Vector3 aim)
        {
            Vector3 spot = prey != null && prey.isAlive ? TundraBossKit.Predict(prey, 0.5f, 3.5f) : home + aim * 10f;
            float angle = Vector3.SignedAngle(aim, TundraBossKit.PlanarDirection(home, spot, aim), Vector3.up);
            float side = Mathf.Abs(angle) < 1.5f ? Random.value < 0.5f ? -1f : 1f : Mathf.Sign(angle);
            return TundraBossKit.Rotate(aim, side * Mathf.Clamp(Mathf.Abs(angle), 11f, laneSpread));
        }

        IEnumerator Fly(Vector3 from, Vector3 far, Vector3 back, Vector3 mouth, Vector3 second)
        {
            float total = flightOut + flightTurn + flightBack;
            float elapsed = 0f;
            bool returning = false;
            float smash = 0f;
            Vector3 previous = from;
            while (elapsed < total && isAlive)
            {
                elapsed += Time.deltaTime;
                Vector3 now = Course(from, far, back, mouth, Mathf.Min(elapsed, total));
                if (!returning && elapsed > flightOut + flightTurn * 0.5f)
                {
                    returning = true;
                    struck.Clear();
                }
                if (elapsed < flightOut || elapsed > flightOut + flightTurn) SweepBlade(previous, now);
                smash -= Time.deltaTime;
                if (smash <= 0f)
                {
                    smash = 0.12f;
                    ImpactWorld(Ground(now), laneWidth * 0.5f, 0.28f);
                }
                previous = now;
                FaceDirection(elapsed > flightOut ? second : now - transform.position, Time.deltaTime, 0.7f);
                yield return null;
            }
        }

        public Vector3 Course(Vector3 from, Vector3 far, Vector3 back, Vector3 mouth, float time)
        {
            if (time < flightOut)
            {
                float t = time / flightOut;
                return Vector3.Lerp(from, far, 1f - Mathf.Pow(1f - t, 1.7f));
            }
            if (time < flightOut + flightTurn)
            {
                float t = (time - flightOut) / flightTurn;
                Vector3 outward = (far - from).normalized * 5f;
                Vector3 inward = (back - mouth).normalized * 5f;
                float u = 1f - t;
                return u * u * u * far + 3f * u * u * t * (far + outward) + 3f * u * t * t * (back + inward) + t * t * t * back;
            }
            float r = Mathf.Clamp01((time - flightOut - flightTurn) / flightBack);
            return Vector3.Lerp(back, mouth, Mathf.Pow(r, 1.35f));
        }

        void SweepBlade(Vector3 from, Vector3 to)
        {
            CollectTargets(nearby);
            Vector3 way = to - from;
            way.y = 0f;
            Vector3 reach = way.sqrMagnitude > 0.0001f ? way.normalized * bladeReach : Vector3.zero;
            for (int i = 0; i < nearby.Count; i++)
            {
                PlayerAgent player = nearby[i];
                if (struck.Contains(player)) continue;
                Vector3 feet = player.transform.position;
                if (feet.y > Mathf.Max(from.y, to.y) + 9.5f || feet.y < Mathf.Min(from.y, to.y) - 3f) continue;
                if (TundraBossKit.SegmentDistance(feet, from - reach, to + reach) > laneWidth * 0.5f + 0.35f) continue;
                struck.Add(player);
                if (HitPlayer(player, baseDamage * throwDamage, from, 9f)) PlayFx(fxSpark, feet + Vector3.up * 1.2f, 1f);
            }
            nearby.Clear();
        }

        public bool Advise(Vector3 feet, out Vector3 way, out bool duck)
        {
            way = Vector3.zero;
            float now = Time.time;
            duck = now > kneelAt - 0.75f && now < kneelAt + 0.12f && PlanarDistance(feet, transform.position) < kneelRadius + 1f;
            if (now > boardFall + pitSeconds || now < boardShown + reactionTime) return duck;
            Vector3 local = Quaternion.Euler(0f, -boardYaw, 0f) * (feet - boardCenter);
            float half = tileCount * tileSize * 0.5f;
            if (new Vector2(local.x, local.z).magnitude > half * 0.93f) return duck;
            float u = (local.x + half) / tileSize;
            float v = (local.z + half) / tileSize;
            float fu = u - Mathf.Floor(u);
            float fv = v - Mathf.Floor(v);
            bool falls = ((Mathf.FloorToInt(u) + Mathf.FloorToInt(v)) & 1) == boardParity;
            Vector3 step;
            if (falls) step = Mathf.Min(fu, 1f - fu) < Mathf.Min(fv, 1f - fv) ? new Vector3(fu < 0.5f ? -1f : 1f, 0f, 0f) : new Vector3(0f, 0f, fv < 0.5f ? -1f : 1f);
            else step = new Vector3(Mathf.Abs(fu - 0.5f) > 0.18f ? 0.5f - fu : 0f, 0f, Mathf.Abs(fv - 0.5f) > 0.18f ? 0.5f - fv : 0f);
            if (step.sqrMagnitude > 0.0001f) way = Quaternion.Euler(0f, boardYaw, 0f) * step.normalized;
            return true;
        }

        IEnumerator Impaled()
        {
            Play(HollowAct.Struck);
            Vector3 chest = transform.position + Vector3.up * 7f;
            PlayFx(fxShatter, chest + forward, 2.4f);
            PlaySound(SfxId.KingBlade, chest, 1f, 0.6f);
            PlaySound(SfxId.HollowFall, chest, 1f, 0.7f);
            ShakePlayers(transform.position, 70f, 0.8f);
            Say(HollowLine.Betrayed);
            GloatRpc(handHero != null ? ItemText.Fixed64(handHero.displayName) : default);
            var wound = new DamageInfo(maxHealthValue.Value * fumbleWound, chest, forward, DamageSource.Melee);
            if (handHero != null) wound = wound.WithAttacker(AttackerKind.Player, handHero.OwnerClientId, 0);
            base.ApplyDamage(wound);
            if (!isAlive) yield break;
            softUntil = Time.time + 4f;
            yield return Recover(4.05f, 4.05f);
            yield return Wait(0.9f);
        }

        IEnumerator Decree()
        {
            BeginMove(moveDecree);
            PlayFor(HollowAct.DecreeWindup, decreeWindup);
            Say(HollowLine.Decree, 0.5f);
            yield return WaitFacingTarget(decreeWindup, 0.8f);
            if (!isAlive) yield break;
            Play(HollowAct.Decree);
            yield return Wait(0.17f);
            if (!isAlive) yield break;
            Vector3 center = Ground(transform.position);
            float yaw = transform.eulerAngles.y;
            int falls = enraged ? decreeFallsEnraged : decreeFalls;
            float beat = enraged ? decreeBeatEnraged : decreeBeat;
            int parity = Random.Range(0, 2);
            PlayFx(fxSlam, Ground(center + forward * 2.7f), 1.8f);
            ShakePlayers(center, 60f, 0.7f);
            BoardRpc(center, yaw, NetTime(), (byte)falls, (byte)parity, new Vector2(decreeFirst, beat));
            float started = Time.time;
            boardCenter = center;
            boardYaw = yaw;
            for (int k = 0; k < falls && isAlive; k++)
            {
                float at = started + decreeFirst + beat * k;
                boardFall = at;
                boardParity = (parity + k) % 2;
                boardShown = k == 0 ? started + 0.45f : at - beat;
                while (isAlive && Time.time < at) yield return null;
                struck.Clear();
                ShakePlayers(center, 45f, 0.35f);
                float until = at + pitSeconds;
                while (isAlive && Time.time < until)
                {
                    DropPlayers(center, yaw, (parity + k) % 2);
                    yield return null;
                }
            }
            if (!isAlive) yield break;
            yield return Wait(0.15f);
            Play(HollowAct.DecreeEnd);
            yield return Recover(1.95f, 1.5f);
            if (!enraged) yield return Wait(0.5f);
        }

        void DropPlayers(Vector3 center, float yaw, int parity)
        {
            CollectTargets(nearby);
            Quaternion inverse = Quaternion.Euler(0f, -yaw, 0f);
            float half = tileCount * tileSize * 0.5f;
            for (int i = 0; i < nearby.Count; i++)
            {
                PlayerAgent player = nearby[i];
                if (struck.Contains(player)) continue;
                Vector3 feet = player.transform.position;
                Vector3 local = inverse * (feet - center);
                if (new Vector2(local.x, local.z).magnitude > half * 0.93f || Mathf.Abs(feet.y - Ground(feet).y) > 6f) continue;
                float u = (local.x + half) / tileSize;
                float v = (local.z + half) / tileSize;
                int column = Mathf.FloorToInt(u);
                int row = Mathf.FloorToInt(v);
                if (((column + row) & 1) != parity) continue;
                float edge = Mathf.Min(Mathf.Min(u - column, column + 1 - u), Mathf.Min(v - row, row + 1 - v)) * tileSize;
                if (edge < 0.3f || IsAirborne(player, 0.3f)) continue;
                struck.Add(player);
                if (!HitPlayer(player, baseDamage * decreeDamage, feet - Vector3.up, 0f)) continue;
                Vector3 middle = center + Quaternion.Euler(0f, yaw, 0f) * new Vector3((column + 0.5f) * tileSize - half, 0f, (row + 0.5f) * tileSize - half);
                Vector3 outward = TundraBossKit.PlanarDirection(middle, feet, forward);
                if (player.motor != null) player.motor.ServerKnock(outward * 6f + Vector3.up * 7f);
                PlayFx(fxFlare, feet, 1f);
            }
            nearby.Clear();
        }

        IEnumerator Chains(PlayerAgent prey)
        {
            if (prey == null) yield break;
            BeginMove(moveChain);
            float escape = LineEscape(chainWidth);
            float windup = Mathf.Max(chainWindup, escape);
            float aiming = Mathf.Max(0f, windup - Mathf.Max(escape, 1f));
            PlayFor(HollowAct.ChainWindup, windup);
            Say(HollowLine.Chain, 0.6f);
            yield return Track(prey, aiming, 2.4f);
            if (!isAlive) yield break;
            Vector3 home = Ground(transform.position);
            Vector3 aim = TundraBossKit.PlanarDirection(home, TundraBossKit.Predict(prey, 0.3f, 3f), forward);
            ends.Clear();
            ends.Add(Keep(home + aim * Mathf.Min(chainRange, PlanarDistance(home, prey.transform.position) + 7f)));
            if (enraged) AddChains(prey, home, aim);
            for (int i = 0; i < ends.Count; i++) TelegraphLine(Ground(home + TundraBossKit.PlanarDirection(home, ends[i], aim) * 3.5f), ends[i], chainWidth, windup - aiming + 0.1f);
            yield return Turn(aim, windup - aiming, 2.6f);
            if (!isAlive) yield break;
            Play(HollowAct.ChainCast);
            yield return Wait(0.1f);
            hooked.Clear();
            for (int i = 0; i < ends.Count && isAlive; i++) Hook(home, ends[i], i);
            ShakePlayers(home, 40f, 0.25f);
            yield return Wait(0.45f);
            if (!isAlive) yield break;
            Play(HollowAct.ChainPull);
            yield return Wait(0.2f);
            for (int i = 0; i < hooked.Count; i++)
            {
                PlayerAgent player = hooked[i];
                if (player == null || !player.isAlive || player.motor == null) continue;
                float spread = (i - (hooked.Count - 1) * 0.5f) * 16f;
                Vector3 spot = Ground(home + TundraBossKit.Rotate(aim, spread) * chainPullTo);
                player.motor.ServerReel(spot, chainPullSeconds);
            }
            if (hooked.Count > 0) PlaySound(SfxId.KingChain, home + Vector3.up * 5f, 1f, 1.1f);
            yield return Wait(0.5f);
            if (!isAlive) yield break;
            yield return Behead();
        }

        void AddChains(PlayerAgent prey, Vector3 home, Vector3 aim)
        {
            CollectTargets(nearby);
            for (int i = 0; i < nearby.Count && ends.Count < 3; i++)
            {
                PlayerAgent other = nearby[i];
                if (other == prey || other.motor != null && other.motor.isSeated) continue;
                float away = PlanarDistance(home, other.transform.position);
                if (away > chainNear * 0.7f && away < chainRange) ends.Add(Keep(home + TundraBossKit.PlanarDirection(home, other.transform.position, aim) * (away + 6f)));
            }
            nearby.Clear();
            float side = Random.value < 0.5f ? -1f : 1f;
            float length = PlanarDistance(home, ends[0]);
            for (int k = 1; ends.Count < 3; k++)
            {
                ends.Add(Keep(home + TundraBossKit.Rotate(aim, side * 24f) * length));
                side = -side;
            }
        }

        void Hook(Vector3 home, Vector3 end, int index)
        {
            Vector3 from = home + Vector3.up * 5f;
            CollectTargets(nearby);
            PlayerAgent caught = null;
            float nearest = float.MaxValue;
            for (int i = 0; i < nearby.Count; i++)
            {
                PlayerAgent player = nearby[i];
                if (hooked.Contains(player) || player.motor != null && player.motor.isSeated) continue;
                Vector3 feet = player.transform.position;
                float away = PlanarDistance(home, feet);
                if (away < 3f || TundraBossKit.SegmentDistance(feet, home, end) > chainWidth * 0.5f + 0.4f || Mathf.Abs(feet.y - Mathf.Lerp(home.y, end.y, away / Mathf.Max(1f, PlanarDistance(home, end)))) > 5f) continue;
                if (away >= nearest || !HasLineOfFire(from, player)) continue;
                nearest = away;
                caught = player;
            }
            nearby.Clear();
            bool landed = caught != null && HitPlayer(caught, baseDamage * chainDamage, home, 0f);
            if (landed) hooked.Add(caught);
            ChainRpc((byte)index, end + Vector3.up * 0.6f, landed ? caught.OwnerClientId : DamageInfo.noClient);
        }

        IEnumerator Behead()
        {
            float windup = Mathf.Max(enraged ? kneelWindupEnraged : kneelWindup, reactionTime + escapeMargin + 0.45f);
            PlayFor(HollowAct.KneelWindup, windup);
            Say(HollowLine.Kneel);
            Vector3 center = Ground(transform.position);
            KneelRpc(center, windup + 0.1f);
            kneelAt = Time.time + windup + 0.1f;
            yield return Turn(target != null ? target.transform.position - transform.position : forward, windup, 0.7f);
            if (!isAlive) yield break;
            Play(HollowAct.Kneel);
            yield return Wait(0.1f);
            CollectTargets(nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                PlayerAgent player = nearby[i];
                Vector3 feet = player.transform.position;
                float above = feet.y - Ground(feet).y;
                if (PlanarDistance(feet, center) > kneelRadius || Spared(player) || above > kneelHeight + 0.6f || Mathf.Abs(feet.y - center.y) > 6f) continue;
                if (HitPlayer(player, baseDamage * kneelDamage, center, 11f)) PlayFx(fxSpark, feet + Vector3.up * kneelHeight, 1.4f);
            }
            nearby.Clear();
            ImpactWorld(center + forward * 5f, 5f, 0.4f);
            ShakePlayers(center, 45f, 0.5f);
            yield return Wait(0.55f);
            if (!isAlive) yield break;
            yield return Wait(0.3f);
            Play(HollowAct.KneelEnd);
            yield return Recover(2f, 1.5f);
            if (!enraged) yield return Wait(0.4f);
        }
    }
}
