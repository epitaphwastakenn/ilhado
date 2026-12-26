using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class DragaoGeodo
    {
        const string moveSnatch = "bote";
        const float clawReach = 5.4f;

        static readonly Color captiveColor = new Color(1f, 0.55f, 0.86f, 1f);

        public float snatchRadius = 2.7f;
        public float snatchDamage = 0.35f;
        public float squeezeDamage = 0.13f;
        public float throwDamage = 0.55f;
        public float carryTime = 4.6f;
        public float freeShare = 0.45f;
        public Vector3 captivePoint = new Vector3(0f, 2.25f, 7.25f);

        public readonly NetworkVariable<ulong> captive = new NetworkVariable<ulong>();

        PlayerAgent held;
        PlayerAgent shownCaptive;
        ulong seenCaptive;
        float heldYaw;
        float snatchReady;

        public bool isCarrying => captive.Value != 0;
        public PlayerAgent carried => shownCaptive;

        bool CanSnatch(PlayerAgent player)
        {
            if (player == null || !player.IsSpawned || !player.isAlive || player.motor == null || player.vitals == null) return false;
            if (player.motor.isSeated || player.motor.isSwimming || player.motor.isTossed) return false;
            if (player.vitals.isProtected || player.vitals.godMode && !scripted) return false;
            Vector3 feet = player.transform.position;
            if (Game.pois != null && Game.pois.IsSafeZone(feet)) return false;
            if (Mathf.Abs(feet.y - GroundHeight(feet)) > 4f) return false;
            return !Physics.Raycast(feet + Vector3.up * 1.9f, Vector3.up, 15f, Layers.groundMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
        }

        PlayerAgent PickSnatched(Vector3 point)
        {
            PlayerAgent best = null;
            float nearest = snatchRadius + 0.15f;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || Mathf.Abs(player.transform.position.y - point.y) > 4f) continue;
                float away = PlanarDistance(player.transform.position, point);
                if (away >= nearest || !CanSnatch(player)) continue;
                nearest = away;
                best = player;
            }
            return best;
        }

        IEnumerator SnatchPass(PlayerAgent prey)
        {
            snatchReady = Time.time + (enraged ? 32f : 40f);
            Vector3 way = TundraBossKit.PlanarDirection(transform.position, prey.transform.position, forward);
            Vector3 start = prey.transform.position - way * 29f;
            start.y = Mathf.Max(CruiseLevel(start, way, cruiseHeight + 2f), GroundHeight(prey.transform.position) + cruiseHeight);
            SetAct(DragonAct.Fly);
            float timer = 0f;
            while (timer < 2.6f && isAlive && !fallen && (transform.position - start).sqrMagnitude > 20f)
            {
                Steer(start, cruiseSpeed * 1.4f, 32f, Time.deltaTime);
                FaceDirection(PlanarDistance(transform.position, start) > 12f ? flight : way, Time.deltaTime, 2.6f);
                timer += Time.deltaTime;
                yield return null;
            }
            if (!isAlive || fallen) yield break;
            SetAct(DragonAct.Aim);
            PlaySound(SfxId.DragonRoar, transform.position + Vector3.up * bodyLift, 1f, 1.45f);
            timer = 0f;
            while (timer < 0.65f && isAlive && !fallen)
            {
                Steer(start, 5f, 26f, Time.deltaTime);
                if (prey != null) FaceDirection(prey.transform.position - transform.position, Time.deltaTime, 3f);
                timer += Time.deltaTime;
                yield return null;
            }
            if (!isAlive || fallen || prey == null) yield break;
            Vector3 point = Keep(TundraBossKit.Predict(prey, 0.4f, 2.4f));
            way = TundraBossKit.PlanarDirection(transform.position, point, forward);
            Vector3 high = transform.position;
            Vector3 entry = point - way * clawReach;
            entry.y = Mathf.Max(point.y, GroundHeight(entry)) + 0.35f;
            float swoop = Mathf.Max(CircleEscape(snatchRadius) + 0.25f, 1.6f * PlanarDistance(high, entry) / diveSpeed);
            TelegraphShadow(point, snatchRadius * 1.5f, swoop);
            TelegraphCircle(point, snatchRadius, swoop, telegraphColor);
            SetAct(DragonAct.Snatch);
            PlaySound(SfxId.DragonWing, high + Vector3.up * bodyLift, 1f, 1.3f);
            float clock = 0f;
            while (clock < swoop && isAlive && !fallen)
            {
                clock += Time.deltaTime;
                float t = Mathf.Clamp01(clock / swoop);
                Vector3 next = Vector3.Lerp(high, entry, 0.3f * t + 0.7f * t * t);
                next.y = Mathf.Lerp(high.y, entry.y, t * t * (3f - 2f * t));
                flight = way * Mathf.Lerp(7f, diveSpeed * 0.9f, t) + Vector3.up * ((next.y - transform.position.y) / Mathf.Max(0.001f, Time.deltaTime));
                Glide(next);
                FaceDirection(way, Time.deltaTime, 3f);
                yield return null;
            }
            if (!isAlive || fallen) yield break;
            PlayerAgent taken = PickSnatched(point);
            TundraBossKit.CollectPlayers(point, snatchRadius, caught);
            for (int i = 0; i < caught.Count; i++)
            {
                if (caught[i] != taken) HitPlayer(caught[i], baseDamage * 0.7f, transform.position, 9f);
            }
            PlayFx(fxSlam, point, 1.2f, way);
            ShakePlayers(point, 40f, 0.5f);
            if (taken == null)
            {
                yield return Skid(point, way);
                yield break;
            }
            HitPlayer(taken, baseDamage * snatchDamage, transform.position, 0f);
            if (taken.isAlive) yield return Carry(taken, way);
        }

        IEnumerator Skid(Vector3 point, Vector3 way)
        {
            SetAct(DragonAct.Slam);
            PlaySound(SfxId.BossSlam, point, 1f, 0.75f);
            float speed = diveSpeed * 0.72f;
            float clock = 0f;
            float next = 0f;
            while (clock < 0.75f && isAlive)
            {
                float dt = Time.deltaTime;
                clock += dt;
                speed = Mathf.MoveTowards(speed, 0f, 30f * dt);
                Vector3 step = BurrowStep(transform.position, transform.position + way * (speed * dt));
                step = ClampToLeash(TundraBossKit.Bounded(step));
                step.y = Mathf.Lerp(transform.position.y, GroundHeight(step), 1f - Mathf.Exp(-14f * dt));
                transform.position = step;
                if (clock >= next)
                {
                    next += 0.17f;
                    PlayFx(fxSlam, Ground(step + way * 3f), 1.1f, way);
                    ShakePlayers(step, 32f, 0.3f);
                }
                yield return null;
            }
            if (!isAlive) yield break;
            flying = false;
            flight = Vector3.zero;
            SnapToSurface();
            BreakCrystalsAt(transform.position, 6f);
            for (int k = -1; k <= 1; k++) Plant(sproutKind, Keep(point + Vector3.Cross(Vector3.up, way) * (k * 1.9f)), Random.Range(0f, 360f));
            yield return Wait(0.25f);
            yield return Rest(2.8f, 2.1f);
        }

        IEnumerator Carry(PlayerAgent player, Vector3 way)
        {
            held = player;
            captive.Value = player.OwnerClientId + 1;
            strainValue = 0f;
            strain.Value = 0;
            SetAct(DragonAct.Carry);
            PlaySound(SfxId.DragonRoar, transform.position + Vector3.up * bodyLift, 1f, 1.1f);
            flight = way * diveSpeed * 0.55f + Vector3.up * 10f;
            loiterWay = Vector3.Cross(way, TundraBossKit.PlanarDirection(transform.position, homePoint, way)).y > 0f ? 1 : -1;
            float timer = 0f;
            float squeeze = 1.1f;
            while (timer < carryTime && isAlive && !fallen && StillHeld())
            {
                float dt = Time.deltaTime;
                timer += dt;
                if (timer < 0.9f)
                {
                    Vector3 goal = transform.position + way * 14f;
                    goal.y = CruiseLevel(transform.position, way, cruiseHeight + 1f);
                    Steer(goal, cruiseSpeed, 26f, dt);
                    FaceDirection(flight, dt, 1.4f);
                }
                else Loiter(homePoint, 17f, dt);
                if (timer >= squeeze && timer < carryTime - 0.9f)
                {
                    squeeze += 1.05f;
                    HitPlayer(held, baseDamage * squeezeDamage, transform.position, 0f);
                    PlaySound(SfxId.DragonCrystal, held.transform.position, 0.5f, 1.5f);
                }
                yield return null;
            }
            bool freed = fallen || !isAlive;
            if (!freed && StillHeld())
            {
                SetAct(DragonAct.Aim);
                PlaySound(SfxId.DragonRoar, transform.position + Vector3.up * bodyLift, 1f, 1.3f);
                timer = 0f;
                while (timer < 0.42f && isAlive && !fallen && StillHeld())
                {
                    Steer(transform.position + flight, 6f, 18f, Time.deltaTime);
                    timer += Time.deltaTime;
                    yield return null;
                }
                freed = fallen || !isAlive;
            }
            LetGo(freed);
        }

        bool StillHeld() => held != null && held.IsSpawned && held.isAlive && held.motor != null && !held.motor.isSeated && !held.motor.isTossed;

        void LetGo(bool freed)
        {
            if (!IsServer) return;
            PlayerAgent player = held;
            held = null;
            if (IsSpawned && captive.Value != 0) captive.Value = 0;
            if (player == null || !player.IsSpawned || !player.isAlive || player.motor == null) return;
            Vector3 along = TundraBossKit.Planar(flight);
            along = along.sqrMagnitude > 0.5f ? along.normalized : forward;
            Vector3 aside = Vector3.Cross(Vector3.up, along) * (Vector3.Dot(Vector3.Cross(Vector3.up, along), homePoint - player.transform.position) < 0f ? -5.5f : 5.5f);
            Vector3 hurl = freed ? along * 3f + aside + Vector3.up * 2f : ThrowWay(player.transform.position, along) * 12f + Vector3.up * 2f;
            if (!freed) HitPlayer(player, baseDamage * throwDamage, transform.position, 0f);
            if (!player.isAlive) return;
            player.motor.ServerSoftenLanding();
            player.motor.ServerToss(hurl);
        }

        Vector3 ThrowWay(Vector3 from, Vector3 along)
        {
            float level = GroundHeight(from);
            Vector3 home = TundraBossKit.PlanarDirection(from, homePoint, along);
            Vector3 best = home;
            float lowest = float.MaxValue;
            for (int k = 0; k < 12; k++)
            {
                Vector3 way = TundraBossKit.Rotate(home, k * 30f);
                Vector3 point = from + way * 13f;
                float ground = GroundHeight(point);
                float cost = Mathf.Abs(ground - level) + Vector3.Angle(way, along) * 0.02f + Vector3.Angle(way, home) * 0.02f;
                if (Game.terrain != null && Game.terrain.GetHeight(point.x, point.z) < Game.terrain.seaLevel + 0.3f) cost += 30f;
                if ((TundraBossKit.Bounded(point) - point).sqrMagnitude > 0.1f) cost += 40f;
                if (cost >= lowest) continue;
                lowest = cost;
                best = way;
            }
            return best;
        }

        void LateUpdate()
        {
            if (!IsSpawned || bodyRig == null) return;
            ulong now = captive.Value;
            if (now != seenCaptive)
            {
                seenCaptive = now;
                shownCaptive = now != 0 ? Find(now - 1) : null;
                heldYaw = transform.eulerAngles.y;
                if (shownCaptive != null) Announce(shownCaptive);
            }
            if (now == 0) return;
            if (shownCaptive == null) shownCaptive = Find(now - 1);
            if (shownCaptive == null || !shownCaptive.isAlive || shownCaptive.motor == null) return;
            float yaw = transform.eulerAngles.y;
            float turn = Mathf.DeltaAngle(heldYaw, yaw);
            heldYaw = yaw;
            Vector3 point = bodyRig.BonePoint(DragonRig.chest, captivePoint);
            if (shownCaptive.IsOwner) shownCaptive.motor.Hold(point, turn, bodyRig.BonePoint(DragonRig.chest, bodyRig.heartPoint));
            else if (!shownCaptive.motor.isTossed) shownCaptive.transform.position = point;
        }

        static PlayerAgent Find(ulong client)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player != null && player.IsSpawned && player.OwnerClientId == client) return player;
            }
            return null;
        }

        void Announce(PlayerAgent player)
        {
            if (Game.ui == null) return;
            if (player.IsOwner)
            {
                Game.ui.Notify("O dragão pegou você! Acerte o coração dele para se soltar.", captiveColor);
                if (player.cameraRig != null) player.cameraRig.AddShake(0.8f);
                return;
            }
            Game.ui.Notify("O dragão levou " + player.displayName + "! Derrube ele no ar.", captiveColor);
        }
    }
}
