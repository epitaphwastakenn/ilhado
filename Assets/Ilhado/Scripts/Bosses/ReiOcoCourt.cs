using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public enum HollowDeed : byte
    {
        None,
        Step,
        Clap,
        Slap,
        Drop,
        Hunt,
        Swallow
    }

    public partial class ReiOco
    {
        struct Cue
        {
            public float time;
            public HollowDeed kind;
            public byte piece;
        }

        struct Strike
        {
            public float time;
            public HollowDeed kind;
            public Vector3 point;
            public Vector3 axis;
        }

        public const byte pieceCrown = 0;
        public const byte pieceChest = 1;
        public const byte pieceArmLeft = 2;
        public const byte pieceArmRight = 3;
        public const byte pieceBootLeft = 4;
        public const byte pieceBootRight = 5;
        public const byte pieceSword = 6;
        public const byte pieceHeart = 7;
        public const int pieceCount = 7;

        const float stepRadius = 2.4f;
        const float dropRadius = 2.6f;
        const float slapRadius = 3f;
        const float clapWidth = 4.4f;
        const float clapReach = 4.8f;
        const float swallowRadius = 2.7f;
        const float courtRise = 3f;

        public float plateShare = 0.055f;
        public float courtSeconds = 19f;
        public float courtCooldown = 40f;
        public float mendWindow = 4f;
        public float mendPerPlate = 0.9f;
        public float captiveSeconds = 7f;
        public float struggleShare = 0.06f;
        public float stepDamage = 0.75f;
        public float clapDamage = 1f;
        public float dropDamage = 1.05f;
        public float swallowDamage = 1.2f;

        public NetworkVariable<double> fullStart = new NetworkVariable<double>(-1d);
        public NetworkVariable<byte> struggleState = new NetworkVariable<byte>(0);

        readonly float[] plateHealth = new float[pieceCount + 1];
        readonly List<Cue> cues = new List<Cue>(16);
        readonly List<Strike> strikes = new List<Strike>(16);
        float struggle;
        float swordAt;
        float danceAt;
        int danceTurn;
        Vector3 walker;
        int walked;
        int blastFrame = -1;
        float blastTaken;
        bool freed;

        public bool PieceAlive(byte piece)
        {
            if (!isAlive) return false;
            if (piece == pieceHeart) return captive.Value != DamageInfo.noClient;
            return piece < pieceCount && PieceHealth(piece) > 0f;
        }

        public float PieceHealth(int piece) => ((plateState.Value >> (piece * 8)) & 255ul) / 255f;

        void SyncPlates()
        {
            ulong packed = 0ul;
            float full = Mathf.Max(1f, maxHealthValue.Value * plateShare);
            for (int p = 1; p <= pieceBootRight; p++)
            {
                ulong share = plateHealth[p] <= 0f ? 0ul : (ulong)Mathf.Clamp(Mathf.CeilToInt(plateHealth[p] / full * 255f), 1, 255);
                packed |= share << (p * 8);
            }
            if (plateState.Value != packed) plateState.Value = packed;
        }

        int Standing()
        {
            int count = 0;
            for (int p = 1; p <= pieceBootRight; p++) count += plateHealth[p] > 0f ? 1 : 0;
            return count;
        }

        public void ServerPieceHit(byte piece, DamageInfo info)
        {
            if (!IsServer || !IsSpawned || !isAlive) return;
            if (invulnerable.Value || piece == pieceHeart || info.source == DamageSource.Debug)
            {
                ApplyDamage(info);
                return;
            }
            float amount = info.amount;
            if (float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f) return;
            if (inCourt && piece < pieceCount && plateHealth[piece] > 0f)
            {
                plateHealth[piece] = Mathf.Max(0f, plateHealth[piece] - amount);
                if (plateHealth[piece] <= 0f) BreakPiece(piece, info.point);
                SyncPlates();
            }
            if (info.source == DamageSource.Explosion)
            {
                if (blastFrame != Time.frameCount) blastTaken = 0f;
                blastFrame = Time.frameCount;
                info.amount = Mathf.Max(0f, amount - blastTaken);
                blastTaken = Mathf.Max(blastTaken, amount);
                if (info.amount <= 0f) return;
            }
            ApplyDamage(info);
        }

        void BreakPiece(byte piece, Vector3 point)
        {
            PlayFx(fxShatter, point, 1.8f);
            PlayFx(fxSnuff, point, 1.4f);
            PlaySound(SfxId.HollowFall, point, 1f, 0.85f);
            for (int i = cues.Count - 1; i >= 0; i--)
            {
                if (cues[i].piece == piece) cues.RemoveAt(i);
            }
        }

        IEnumerator Court()
        {
            BeginMove(moveCourt);
            Play(HollowAct.Collapse);
            Say(HollowLine.Empty);
            invulnerable.Value = true;
            yield return Wait(ClipSeconds(HollowAct.Collapse));
            if (!isAlive) yield break;
            burrowed = true;
            freed = false;
            float full = maxHealthValue.Value * plateShare;
            for (int p = 1; p <= pieceBootRight; p++) plateHealth[p] = full;
            SyncPlates();
            mendStart.Value = -1d;
            fullStart.Value = -1d;
            courtStart.Value = NetTime();
            Play(HollowAct.Court);
            yield return Wait(courtRise);
            if (!isAlive) yield break;
            invulnerable.Value = false;
            Roar();
            cues.Clear();
            strikes.Clear();
            swordAt = Time.time + 3.2f;
            danceAt = Time.time + 0.4f;
            danceTurn = Random.Range(0, 2);
            float until = Time.time + courtSeconds;
            while (isAlive && (Time.time < until && Standing() > 1 || strikes.Count > 0))
            {
                if (Time.time < until && Standing() > 1) Compose();
                TickCues();
                TickStrikes();
                yield return null;
            }
            if (!isAlive) yield break;
            cues.Clear();
            yield return Wait(0.5f);
            if (plateHealth[pieceChest] > 0f) yield return Swallow();
            if (isAlive) yield return Mend();
        }

        void Compose()
        {
            float now = Time.time;
            if (now >= swordAt)
            {
                int drops = Random.Range(2, 4);
                for (int k = 0; k < drops; k++) cues.Add(new Cue { time = now + 0.85f * k, kind = HollowDeed.Drop, piece = pieceSword });
                swordAt = now + 0.85f * drops + 4.4f;
            }
            if (now < danceAt) return;
            bool left = plateHealth[pieceBootLeft] > 0f;
            bool right = plateHealth[pieceBootRight] > 0f;
            bool hands = plateHealth[pieceArmLeft] > 0f || plateHealth[pieceArmRight] > 0f;
            bool march = left || right;
            bool clap = hands && (danceTurn % 2 == 0 || !march);
            danceTurn++;
            if (clap)
            {
                bool both = plateHealth[pieceArmLeft] > 0f && plateHealth[pieceArmRight] > 0f;
                byte lone = plateHealth[pieceArmLeft] > 0f ? pieceArmLeft : pieceArmRight;
                int count = both ? 2 : 3;
                for (int k = 0; k < count; k++) cues.Add(new Cue { time = now + (both ? 1.55f : 1.35f) * k, kind = both ? HollowDeed.Clap : HollowDeed.Slap, piece = both ? pieceArmLeft : lone });
                danceAt = now + (both ? 1.55f : 1.35f) * count + 1.1f;
                return;
            }
            if (!march)
            {
                danceAt = now + 0.5f;
                return;
            }
            const int steps = 6;
            bool pair = left && right;
            float pace = pair ? 0.6f : 1f;
            walked = 0;
            for (int k = 0; k < (pair ? steps : 4); k++) cues.Add(new Cue { time = now + pace * k, kind = HollowDeed.Step, piece = pair ? k % 2 == 0 ? pieceBootLeft : pieceBootRight : left ? pieceBootLeft : pieceBootRight });
            danceAt = now + pace * (pair ? steps : 4) + 1.5f;
        }

        void TickCues()
        {
            for (int i = 0; i < cues.Count; i++)
            {
                if (Time.time < cues[i].time) continue;
                Cue cue = cues[i];
                cues.RemoveAt(i--);
                PlayerAgent prey = target;
                if (prey == null || !prey.isAlive) prey = RandomTarget();
                if (prey == null) continue;
                Begin(cue, prey);
            }
        }

        void Begin(Cue cue, PlayerAgent prey)
        {
            Vector3 spot = TundraBossKit.Predict(prey, 0.45f, 3f);
            Vector3 middle = transform.position;
            float lead;
            switch (cue.kind)
            {
                case HollowDeed.Step:
                    lead = CircleEscape(stepRadius) + 0.05f;
                    if (walked == 0) walker = spot + TundraBossKit.Rotate(TundraBossKit.PlanarDirection(spot, middle, forward), Random.Range(-50f, 50f)) * 8f;
                    Vector3 way = TundraBossKit.PlanarDirection(walker, spot, forward);
                    walker += way * Mathf.Min(4.4f, PlanarDistance(walker, spot));
                    walked++;
                    Vector3 lane = Vector3.Cross(Vector3.up, way) * (cue.piece == pieceBootRight ? 1f : -1f);
                    Vector3 print = Keep(walker + lane * 1.1f);
                    TelegraphCircle(print, stepRadius, lead);
                    Send(cue, print, way, lead);
                    return;
                case HollowDeed.Clap:
                    lead = LineEscape(clapWidth) + 0.1f;
                    Vector3 point = Keep(spot);
                    Vector3 axis = Vector3.Cross(Vector3.up, TundraBossKit.PlanarDirection(middle, point, forward));
                    TelegraphLine(point - axis * clapReach, point + axis * clapReach, clapWidth, lead);
                    Send(cue, point, axis, lead);
                    return;
                case HollowDeed.Slap:
                    lead = CircleEscape(slapRadius) + 0.05f;
                    Vector3 slap = Keep(spot);
                    TelegraphCircle(slap, slapRadius, lead);
                    Send(cue, slap, TundraBossKit.PlanarDirection(middle, slap, forward), lead);
                    return;
                default:
                    lead = CircleEscape(dropRadius) + 0.05f;
                    Vector3 drop = Keep(Apart(spot + TundraBossKit.Rotate(Vector3.forward, Random.Range(0f, 360f)) * Random.Range(0f, 2.2f)));
                    TelegraphCircle(drop, dropRadius, lead);
                    Send(cue, drop, TundraBossKit.PlanarDirection(middle, drop, forward), lead);
                    return;
            }
        }

        Vector3 Apart(Vector3 point)
        {
            for (int i = 0; i < strikes.Count; i++)
            {
                Vector3 away = point - strikes[i].point;
                away.y = 0f;
                float keep = 5.6f;
                if (away.sqrMagnitude >= keep * keep) continue;
                point = strikes[i].point + (away.sqrMagnitude > 0.05f ? away.normalized : forward) * keep;
            }
            return point;
        }

        void Send(Cue cue, Vector3 point, Vector3 axis, float lead)
        {
            strikes.Add(new Strike { time = Time.time + lead, kind = cue.kind, point = point, axis = axis });
            DeedRpc(cue.piece, cue.kind, point, axis, NetTime(), lead, DamageInfo.noClient);
            if (cue.kind == HollowDeed.Clap) DeedRpc(pieceArmRight, cue.kind, point, axis, NetTime(), lead, DamageInfo.noClient);
        }

        void TickStrikes()
        {
            for (int i = 0; i < strikes.Count; i++)
            {
                if (Time.time < strikes[i].time) continue;
                Strike strike = strikes[i];
                strikes.RemoveAt(i--);
                switch (strike.kind)
                {
                    case HollowDeed.Step:
                        DamageCircle(strike.point, stepRadius, baseDamage * stepDamage, false, 6f);
                        PlayFx(fxStep, strike.point, 1.7f);
                        PlaySound(SfxId.KingStep, strike.point, 1f, 0.9f);
                        ShakePlayers(strike.point, 26f, 0.32f);
                        break;
                    case HollowDeed.Clap:
                        DamageLine(strike.point - strike.axis * clapReach, strike.point + strike.axis * clapReach, clapWidth, baseDamage * clapDamage, true, 5f);
                        PlayFx(fxFlare, strike.point + Vector3.up * 2f, 1.8f);
                        PlaySound(SfxId.HollowShield, strike.point + Vector3.up * 2f, 1f, 0.6f);
                        ShakePlayers(strike.point, 32f, 0.45f);
                        break;
                    case HollowDeed.Slap:
                        DamageCircle(strike.point, slapRadius, baseDamage * clapDamage, true, 7f);
                        PlayFx(fxSlam, strike.point, 1.4f);
                        PlaySound(SfxId.HollowShield, strike.point, 1f, 0.6f);
                        ShakePlayers(strike.point, 30f, 0.4f);
                        break;
                    default:
                        DamageCircle(strike.point, dropRadius, baseDamage * dropDamage, true, 7f);
                        PlayFx(fxSlam, strike.point, 1.2f);
                        PlaySound(SfxId.BossSlam, strike.point, 0.7f, 1.15f);
                        PlaySound(SfxId.HollowShield, strike.point, 0.9f, 0.8f);
                        ShakePlayers(strike.point, 30f, 0.4f);
                        break;
                }
                ImpactWorld(strike.point, 2.2f, 0.35f);
            }
        }

        IEnumerator Swallow()
        {
            PlayerAgent prey = target;
            if (!Wearable(prey)) prey = null;
            CollectTargets(nearby);
            int seen = 0;
            for (int i = 0; i < nearby.Count; i++)
            {
                if (Wearable(nearby[i]) && (prey == null || Random.Range(0, ++seen + 1) == 0)) prey = nearby[i];
            }
            nearby.Clear();
            if (prey == null) yield break;
            const float hunt = 2.1f;
            float lead = CircleEscape(swallowRadius) + 0.1f;
            DeedRpc(pieceChest, HollowDeed.Hunt, prey.transform.position, forward, NetTime(), hunt + lead, prey.OwnerClientId);
            PlaySound(SfxId.HollowCall, transform.position + Vector3.up * 6f, 1f, 0.7f);
            yield return Wait(hunt);
            if (!isAlive || plateHealth[pieceChest] <= 0f) yield break;
            Vector3 point = Keep(prey != null && prey.isAlive ? TundraBossKit.Predict(prey, 0.3f, 2f) : transform.position + forward * 8f);
            TelegraphCircle(point, swallowRadius, lead);
            DeedRpc(pieceChest, HollowDeed.Swallow, point, forward, NetTime(), lead, DamageInfo.noClient);
            float at = Time.time + lead;
            while (isAlive && Time.time < at)
            {
                if (plateHealth[pieceChest] <= 0f) yield break;
                yield return null;
            }
            if (!isAlive) yield break;
            ShakePlayers(point, 40f, 0.6f);
            PlayFx(fxSlam, point, 1.6f);
            PlaySound(SfxId.HollowFall, point, 1f, 0.6f);
            PlayerAgent caught = null;
            float nearest = swallowRadius + 0.2f;
            CollectTargets(nearby);
            for (int i = 0; i < nearby.Count; i++)
            {
                float away = PlanarDistance(nearby[i].transform.position, point);
                if (away >= nearest || !Wearable(nearby[i]) || Mathf.Abs(nearby[i].transform.position.y - point.y) > 5f) continue;
                nearest = away;
                caught = nearby[i];
            }
            nearby.Clear();
            if (caught == null)
            {
                yield return Wait(0.6f);
                yield break;
            }
            yield return Wear(caught);
        }

        bool Wearable(PlayerAgent player) => player != null && player.isAlive && IsValidTarget(player) && !player.vitals.godMode && !player.vitals.isProtected && player.motor != null && !player.motor.isSeated;

        IEnumerator Wear(PlayerAgent player)
        {
            struggle = 0f;
            struggleState.Value = 0;
            captive.Value = player.OwnerClientId;
            fullStart.Value = NetTime();
            player.motor.ServerGrip(NetworkObject, captiveSeconds + 3f);
            Play(HollowAct.Full);
            Say(HollowLine.Wear);
            WornRpc(ItemText.Fixed64(player.displayName));
            yield return Wait(1f);
            float goal = maxHealthValue.Value * struggleShare;
            float limit = Time.time + captiveSeconds;
            while (isAlive && Time.time < limit && struggle < goal && player != null && player.isAlive && !player.motor.isSeated)
            {
                byte share = (byte)Mathf.Clamp(Mathf.RoundToInt(struggle / goal * 255f), 0, 255);
                if (struggleState.Value != share) struggleState.Value = share;
                yield return null;
            }
            if (!isAlive) yield break;
            freed = struggle >= goal;
            Release(true);
            if (!freed && player != null && player.isAlive) HitPlayer(player, baseDamage * swallowDamage, transform.position, 0f);
            Vector3 chest = transform.position + Vector3.up * 7f;
            PlayFx(fxShatter, chest + forward * 1.4f, 2.4f);
            PlayFx(fxFlare, chest + forward * 1.4f, 2.6f);
            PlaySound(SfxId.HollowFall, chest, 1f, 0.75f);
            ShakePlayers(transform.position, 50f, 0.7f);
        }

        void Release(bool toss)
        {
            if (!IsServer || captive.Value == DamageInfo.noClient) return;
            PlayerAgent player = Game.FindPlayer(captive.Value);
            captive.Value = DamageInfo.noClient;
            if (player == null || !player.IsSpawned || player.motor == null) return;
            player.motor.ServerLetGo();
            if (player.isAlive) player.motor.ServerToss(forward * (toss ? 10f : 4f) + Vector3.up * (toss ? 6f : 1f));
        }

        IEnumerator Mend()
        {
            int broken = pieceBootRight - Standing();
            mendStart.Value = NetTime();
            Play(HollowAct.Mend);
            PlaySound(SfxId.HollowCall, transform.position + Vector3.up * 5f, 1f, 0.8f);
            float window = mendWindow + mendPerPlate * broken + (freed ? 1.5f : 0f);
            softUntil = Time.time + window;
            yield return Recover(window, window);
            if (!isAlive) yield break;
            burrowed = false;
            SnapToSurface();
            Play(HollowAct.Rise);
            Say(HollowLine.Again);
            yield return Wait(ClipSeconds(HollowAct.Rise));
            courtStart.Value = -1d;
            fullStart.Value = -1d;
            mendStart.Value = -1d;
            nextCourt = Time.time + courtCooldown;
            Play(HollowAct.Idle);
        }
    }
}
