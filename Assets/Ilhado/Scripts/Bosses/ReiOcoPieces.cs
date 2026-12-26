using UnityEngine;

namespace Ilhado
{
    public partial class ReiOco
    {
        struct Piece
        {
            public Vector3 position;
            public Quaternion rotation;
            public HollowDeed deed;
            public Vector3 point;
            public Vector3 axis;
            public double from;
            public float lead;
            public ulong prey;
            public Vector3 startPosition;
            public Quaternion startRotation;
            public Vector3 heapPosition;
            public Quaternion heapRotation;
            public Vector3 rootPosition;
            public Quaternion rootRotation;
            public bool broken;
            public float brokenAge;
            public Vector3 brokenFrom;
            public Quaternion brokenTurn;
            public Vector3 brokenRest;
            public Quaternion brokenLie;
            public bool docked;
            public bool cried;
            public bool landed;
            public float landTime;
            public float glow;
            public float size;
            public Vector3 kick;
            public Vector3 kickSpeed;
            public Vector3 drift;
        }

        const float heapFall = 0.55f;
        const float riseFrom = 1.5f;
        const float riseStep = 0.16f;
        const float riseTime = 1.1f;
        const float dockTime = 0.7f;
        const float orbitTurn = 24f;
        const float introLead = 1.25f;
        const float deathGravity = 21f;

        static readonly int[] pieceOf = { 1, 1, 0, 0, 2, 3, 2, 3, 2, 3, 2, 3, 6, 4, 5, 4, 5, 4, 5 };
        static readonly int[] rootOf = { boneHelm, boneChest, boneHand, boneHand + 1, boneFoot, boneFoot + 1, boneSword };
        static readonly float[] introAt = { 3.7f, 2.05f, 2.75f, 3.1f, 0.95f, 1.35f, 5.15f };
        static readonly float[] deathAt = { 2.75f, 3.05f, 2.15f, 2.4f, 3.35f, 3.6f, 3.9f };
        static readonly float[] deathAngle = { 62f, 180f, 128f, 236f, 286f, 96f, 318f };
        static readonly float[] deathReach = { 3.3f, 3.2f, 4.2f, 4f, 4.3f, 5f, 5.2f };
        static readonly float[] orbitAngle = { 0f, 0f, 120f, 240f, 60f, 180f, 300f };
        const float deathCrownAhead = 7f;
        const float introCrownAt = 4.6f;
        const float introSwordFall = 0.7f;
        const float deathCrownAt = 5.4f;

        public float apartArmScale = 1.55f;
        public float apartBootScale = 1.2f;

        readonly Piece[] pieces = new Piece[pieceCount];
        readonly Vector3[] apartSpot = new Vector3[boneCount];
        readonly Quaternion[] apartTurn = new Quaternion[boneCount];
        readonly Vector3[] deathSpot = new Vector3[boneCount];
        readonly Quaternion[] deathTurn = new Quaternion[boneCount];
        Vector3 deathCrown;
        Quaternion deathCrownTurn;
        bool deathCrownSet;
        bool deathScattered;
        bool crownLanded;
        float crownClink;
        float deathClock;
        float courtBlend;
        int introDone;
        bool introLit;

        bool apart => courtStart.Value >= 0d && !pieces[pieceChest].docked;

        void WakePieces()
        {
            for (int i = 0; i < boneCount; i++) apartTurn[i] = Quaternion.identity;
            for (int side = 0; side < 2; side++)
            {
                Quaternion bend = Quaternion.Euler(-9f, 0f, 0f);
                Quaternion more = Quaternion.Euler(-22f, 0f, 0f);
                Vector3 elbow = new Vector3(0f, 2.08f, 0f);
                Vector3 joint = elbow + bend * new Vector3(0f, 2.3f, 0f);
                apartSpot[boneLower + side] = elbow;
                apartTurn[boneLower + side] = bend;
                apartSpot[boneUpper + side] = joint;
                apartTurn[boneUpper + side] = more;
                apartSpot[boneShoulder + side] = joint + more * new Vector3(0f, 0.3f, 0f);
                apartTurn[boneShoulder + side] = more;
                apartSpot[boneShin + side] = new Vector3(0f, 2.28f, 0f);
                apartSpot[boneThigh + side] = new Vector3(0f, 4.7f, -0.05f);
                apartTurn[boneThigh + side] = Quaternion.Euler(7f, 0f, 0f);
            }
            apartSpot[boneHips] = new Vector3(0f, -1.4f, 0f);
            apartSpot[boneCrown] = new Vector3(0f, 2.35f, 0.05f);
            for (int p = 0; p < pieceCount; p++)
            {
                pieces[p].rotation = pieces[p].rootRotation = pieces[p].heapRotation = Quaternion.identity;
                pieces[p].size = 1f;
            }
        }

        double Arrival(int p)
        {
            if (p >= pieceChest && p <= pieceBootRight && PieceHealth(p) <= 0f)
            {
                if (mendStart.Value < 0d) return double.MaxValue;
                int rank = 0;
                for (int k = 1; k < p; k++) rank += PieceHealth(k) <= 0f ? 1 : 0;
                return mendStart.Value + 2.1d + 0.55d * rank;
            }
            int order = p == pieceChest ? 0 : p == pieceBootLeft ? 1 : p == pieceBootRight ? 2 : p == pieceArmLeft ? 3 : p == pieceArmRight ? 4 : p == pieceCrown ? 5 : 6;
            if (fullStart.Value >= 0d) return fullStart.Value + 0.78d + 0.12d * order;
            return mendStart.Value >= 0d ? mendStart.Value + 0.8d + 0.17d * order : double.MaxValue;
        }

        void PlacePieces(float dt, bool dead)
        {
            for (int p = 0; p < pieceCount; p++)
            {
                pieces[p].rootPosition = worldSpot[rootOf[p]];
                pieces[p].rootRotation = worldTurn[rootOf[p]];
            }
            if (dead)
            {
                DeathPieces(dt);
                return;
            }
            if (isIntro)
            {
                IntroPieces();
                return;
            }
            introDone = pieceCount + 1;
            if (courtStart.Value < 0d)
            {
                if (courtBlend > 0f) RestoreSize();
                courtBlend = 0f;
                for (int p = 0; p < pieceCount; p++)
                {
                    ref Piece piece = ref pieces[p];
                    piece.deed = HollowDeed.None;
                    piece.broken = false;
                    piece.docked = false;
                    piece.landed = false;
                    piece.glow = 0f;
                    piece.position = piece.rootPosition;
                    piece.rotation = piece.rootRotation;
                }
                return;
            }
            double now = NetTime();
            float time = (float)(now - courtStart.Value);
            if (courtBlend <= 0f) ScatterHeap();
            courtBlend = Mathf.Min(1f, courtBlend + dt / 0.18f);
            for (int p = 0; p < pieceCount; p++) TickPiece(p, now, time, dt);
        }

        void RestoreSize()
        {
            for (int p = 0; p < pieceCount; p++) pieces[p].size = 1f;
            for (int i = 0; i < boneCount; i++)
            {
                if (bones[i] != null) bones[i].localScale = Vector3.one;
            }
        }

        void ScatterHeap()
        {
            for (int p = 0; p < pieceCount; p++)
            {
                ref Piece piece = ref pieces[p];
                float angle = transform.eulerAngles.y + (p * 137f + 20f);
                Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                Vector3 place = piece.rootPosition + way * (p == pieceChest ? 0.6f : p == pieceSword ? 0.2f : 1.7f + 0.5f * (p % 3));
                LieDown(p, place, angle, out piece.heapPosition, out piece.heapRotation);
                piece.landed = false;
                piece.docked = false;
                piece.broken = false;
                piece.size = 1f;
                piece.deed = HollowDeed.None;
                piece.startPosition = piece.rootPosition;
                piece.startRotation = piece.rootRotation;
            }
        }

        void LieDown(int p, Vector3 place, float yaw, out Vector3 position, out Quaternion rotation)
        {
            Vector3 floor = Ground(place);
            Quaternion heading = Quaternion.Euler(0f, yaw, 0f);
            switch (p)
            {
                case pieceCrown:
                    position = floor + Vector3.up * 0.55f;
                    rotation = heading * Quaternion.Euler(38f, 0f, 62f);
                    break;
                case pieceChest:
                    position = floor + Vector3.up * 1.15f;
                    rotation = heading * Quaternion.Euler(-74f, 0f, 8f);
                    break;
                case pieceArmLeft:
                case pieceArmRight:
                    position = floor + Vector3.up * (0.45f * pieces[p].size);
                    rotation = heading * Quaternion.Euler(80f, 0f, 0f);
                    break;
                case pieceBootLeft:
                    position = floor + Vector3.up * (0.92f * pieces[p].size);
                    rotation = heading * Quaternion.Euler(-93f, 0f, 0f);
                    break;
                case pieceBootRight:
                    position = floor + Vector3.up * (0.5f * pieces[p].size);
                    rotation = heading * Quaternion.Euler(4f, 0f, 86f);
                    break;
                default:
                    position = floor + Vector3.up * 0.2f;
                    rotation = heading * Quaternion.Euler(89f, 0f, 90f);
                    break;
            }
        }

        void TickPiece(int p, double now, float time, float dt)
        {
            ref Piece piece = ref pieces[p];
            double arrival = Arrival(p);
            Vector3 position;
            Quaternion rotation;
            float risen = riseFrom + riseStep * p;
            bool hurt = p >= pieceChest && p <= pieceBootRight && time > risen && PieceHealth(p) <= 0f;
            if (hurt && !piece.broken) Shatter(ref piece, p);
            if (piece.broken) FallBroken(ref piece, p, dt, out position, out rotation);
            else if (time < risen)
            {
                float fall = Mathf.Clamp01(time / heapFall);
                position = Vector3.Lerp(piece.startPosition, piece.heapPosition, fall);
                position.y = Mathf.Lerp(piece.startPosition.y, piece.heapPosition.y, fall * fall);
                rotation = Quaternion.Slerp(piece.startRotation, piece.heapRotation, fall * fall);
                if (fall >= 1f)
                {
                    float hop = Mathf.Clamp01((time - heapFall) / 0.32f);
                    position.y += Mathf.Sin(hop * Mathf.PI) * 0.35f * (1f - 0.12f * p);
                    Land(ref piece, p, position);
                    float wake = Mathf.Clamp01((time - risen + 0.35f) / 0.35f);
                    if (wake > 0f) position += new Vector3(Mathf.Sin(clock * 47f + p), 0.4f, Mathf.Cos(clock * 41f + p)) * (0.07f * wake);
                }
            }
            else
            {
                Float(ref piece, p, now, time, dt, out position, out rotation);
                float lift = Mathf.Clamp01((time - risen) / riseTime);
                piece.size = Mathf.Lerp(1f, FullSize(p), Mathf.SmoothStep(0f, 1f, lift));
                if (lift < 1f)
                {
                    float eased = Mathf.SmoothStep(0f, 1f, lift);
                    position = Vector3.Lerp(piece.heapPosition, position, eased) + Vector3.up * (Mathf.Sin(eased * Mathf.PI) * 1.6f);
                    rotation = Quaternion.Slerp(piece.heapRotation, rotation, eased);
                }
            }
            piece.glow = Mathf.MoveTowards(piece.glow, piece.broken || time < risen ? 0f : 1f, dt * 2.6f);
            float weight = courtBlend;
            if (now >= arrival)
            {
                if (!piece.docked) Dock(ref piece, p);
                weight = 0f;
                piece.glow = 0f;
            }
            else if (arrival - now < dockTime)
            {
                float pull = 1f - (float)((arrival - now) / dockTime);
                pull = pull * pull * pull;
                position = Vector3.Lerp(position, piece.rootPosition, pull) + Vector3.up * (Mathf.Sin(pull * Mathf.PI) * 1.2f);
                rotation = Quaternion.Slerp(rotation, piece.rootRotation, pull);
                weight = Mathf.Min(weight, 1f - pull * pull);
            }
            Settle(ref piece.kick, ref piece.kickSpeed, dt);
            position += piece.kick * weight;
            piece.drift = dt > 0f ? Vector3.Lerp(piece.drift, Vector3.ClampMagnitude((position - piece.position) / dt, 60f), 1f - Mathf.Exp(-8f * dt)) : piece.drift;
            piece.position = position;
            piece.rotation = rotation;
            SpreadPiece(p, position, rotation, weight);
        }

        float FullSize(int p) => p == pieceArmLeft || p == pieceArmRight ? apartArmScale : p == pieceBootLeft || p == pieceBootRight ? apartBootScale : 1f;

        void SpreadPiece(int p, Vector3 position, Quaternion rotation, float weight)
        {
            float scale = Mathf.Lerp(1f, pieces[p].size, weight);
            float hunting = p == pieceChest ? HuntShare() : 0f;
            for (int i = 0; i < boneCount; i++)
            {
                if (pieceOf[i] != p) continue;
                Vector3 local = apartSpot[i];
                Quaternion twist = apartTurn[i];
                if (i == boneHips && hunting > 0f)
                {
                    local = Vector3.Lerp(local, new Vector3(0f, 4.4f, -0.6f), hunting);
                    twist = Quaternion.Slerp(twist, Quaternion.Euler(24f, 0f, 0f), hunting);
                }
                worldSpot[i] = Vector3.Lerp(worldSpot[i], position + rotation * (local * scale), weight);
                worldTurn[i] = Quaternion.Slerp(worldTurn[i], rotation * twist, weight);
                if (bones[i] != null) bones[i].localScale = Vector3.one * scale;
            }
        }

        float HandCurl(int side, float rest)
        {
            ref Piece arm = ref pieces[pieceArmLeft + side];
            if (courtStart.Value < 0d || arm.docked || isDead) return rest;
            if (arm.deed == HollowDeed.Clap || arm.deed == HollowDeed.Slap) return 0.02f;
            return arm.broken || arm.glow <= 0f ? 0.5f : 0.3f + 0.16f * Mathf.Sin(clock * 1.9f + side * 2f);
        }

        float HuntShare()
        {
            ref Piece piece = ref pieces[pieceChest];
            if (piece.deed != HollowDeed.Hunt && piece.deed != HollowDeed.Swallow) return 0f;
            return piece.deed == HollowDeed.Swallow ? 1f : Mathf.SmoothStep(0f, 1f, (float)(NetTime() - piece.from) / 0.8f);
        }

        void Orbit(int p, float time, out Vector3 position, out Quaternion rotation)
        {
            Vector3 middle = Ground(transform.position);
            if (p == pieceCrown)
            {
                PlayerAgent focus = target;
                Vector3 look = focus != null ? focus.transform.position - middle : transform.forward;
                look.y = 0f;
                position = middle + new Vector3(Mathf.Sin(time * 0.7f) * 1.2f, 6.3f + Mathf.Sin(time * 1.4f) * 0.6f, Mathf.Cos(time * 0.55f) * 1.2f);
                rotation = Quaternion.LookRotation(look.sqrMagnitude > 0.1f ? look : Vector3.forward) * Quaternion.Euler(10f, 0f, Mathf.Sin(time * 1.1f) * 7f);
                return;
            }
            float angle = orbitAngle[p] + time * orbitTurn;
            float radius = 9.5f + Mathf.Sin(time * 0.8f + p * 2.1f) * 1.4f;
            Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Vector3 ahead = Vector3.Cross(Vector3.up, way);
            float bob = Mathf.Sin(time * 1.5f + p * 1.7f);
            Vector3 place = Ground(middle + way * radius);
            place.y = Mathf.Lerp(place.y, middle.y, 0.5f);
            switch (p)
            {
                case pieceChest:
                    position = place + Vector3.up * (4.2f + bob * 0.6f);
                    rotation = Quaternion.LookRotation(way + ahead * 0.5f) * Quaternion.Euler(6f + bob * 5f, 0f, bob * 6f);
                    break;
                case pieceArmLeft:
                case pieceArmRight:
                    position = place + Vector3.up * (3f + bob * 0.8f);
                    rotation = Quaternion.LookRotation(ahead, (Vector3.up * 1.6f - ahead * 0.8f - way * 0.5f).normalized) * Quaternion.Euler(0f, bob * 20f, 0f);
                    break;
                case pieceBootLeft:
                case pieceBootRight:
                    position = place + Vector3.up * (2f + Mathf.Abs(Mathf.Sin(time * 2.1f + p * 1.57f)) * 1.5f);
                    rotation = Quaternion.LookRotation(ahead) * Quaternion.Euler(Mathf.Sin(time * 2.1f + p * 1.57f) * 22f, 0f, 0f);
                    break;
                default:
                    position = place + Vector3.up * (10.4f + bob);
                    rotation = Quaternion.LookRotation(way, Vector3.down) * Quaternion.Euler(0f, time * 60f, 0f);
                    break;
            }
        }

        void Float(ref Piece piece, int p, double now, float time, float dt, out Vector3 position, out Quaternion rotation)
        {
            Orbit(p, time, out position, out rotation);
            if (piece.deed == HollowDeed.None) return;
            float age = (float)(now - piece.from);
            float left = piece.lead - age;
            float rest = piece.deed == HollowDeed.Swallow ? 1.6f : piece.deed == HollowDeed.Drop ? 0.42f : 0.3f;
            float home = 0.75f;
            if (left < -rest - home)
            {
                piece.deed = HollowDeed.None;
                return;
            }
            Pose(ref piece, p, age, left, out Vector3 place, out Quaternion facing);
            if (!piece.cried && left < 0.23f)
            {
                piece.cried = true;
                if (piece.deed == HollowDeed.Drop) BossFx.Sound(SfxId.KingBlade, piece.point + Vector3.up * 4f, 1f, 1.05f, 90f);
                else if (piece.deed == HollowDeed.Clap || piece.deed == HollowDeed.Slap) BossFx.Sound(SfxId.HollowSwing, place, 1f, 0.6f, 80f);
            }
            if (left < -rest)
            {
                float back = Mathf.SmoothStep(0f, 1f, (-left - rest) / home);
                position = Vector3.Lerp(place, position, back) + Vector3.up * (Mathf.Sin(back * Mathf.PI) * 1.8f);
                rotation = Quaternion.Slerp(facing, rotation, back);
                return;
            }
            float reach = Mathf.Clamp01(age / Mathf.Min(0.7f, piece.lead * 0.6f));
            float eased = Mathf.SmoothStep(0f, 1f, reach);
            position = Vector3.Lerp(piece.startPosition, place, eased);
            rotation = Quaternion.Slerp(piece.startRotation, facing, eased);
        }

        void Pose(ref Piece piece, int p, float age, float left, out Vector3 position, out Quaternion rotation)
        {
            float tremble = Mathf.Clamp01(1f - Mathf.Abs(left - 0.3f) * 3f) * 0.09f;
            Vector3 quiver = new Vector3(Mathf.Sin(clock * 53f + p), Mathf.Cos(clock * 61f + p), Mathf.Sin(clock * 47f)) * tremble;
            float strike = 1f - Mathf.Clamp01((left + 0.001f) / 0.15f);
            strike *= strike;
            float swell = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(1f - (left - 0.15f) / 0.5f)) * (1f - strike);
            switch (piece.deed)
            {
                case HollowDeed.Step:
                    position = piece.point + Vector3.up * (0.5f * apartBootScale + (4.2f + swell * 1.3f) * (1f - strike)) + quiver;
                    rotation = Quaternion.LookRotation(piece.axis) * Quaternion.Euler(-24f * (1f - strike) * (0.5f + 0.5f * swell), 0f, 0f);
                    return;
                case HollowDeed.Clap:
                    float side = p == pieceArmLeft ? -1f : 1f;
                    Vector3 outward = Vector3.Cross(piece.axis, Vector3.up);
                    position = piece.point + piece.axis * (side * Mathf.Lerp(7f + swell * 1.6f, 0.62f, strike)) - outward * (0.72f * apartArmScale) + Vector3.up * 2f + quiver;
                    rotation = Quaternion.LookRotation(piece.axis * -side, (Vector3.up * 0.28f - outward).normalized);
                    return;
                case HollowDeed.Slap:
                    Vector3 pointing = piece.axis;
                    position = piece.point - pointing * (0.9f * apartArmScale) + Vector3.up * (0.6f + (7f + swell * 1.6f) * (1f - strike)) + quiver;
                    rotation = Quaternion.LookRotation(Vector3.down, (-pointing + Vector3.up * Mathf.Lerp(0.8f, 0.24f, strike)).normalized);
                    return;
                case HollowDeed.Drop:
                    position = piece.point + Vector3.up * Mathf.Lerp(16f + swell * 1.6f, 6.6f, strike) + quiver;
                    rotation = Quaternion.LookRotation(piece.axis, Vector3.down) * Quaternion.Euler(0f, 220f * Mathf.Max(0f, left), 0f);
                    return;
                default:
                    Vector3 below = piece.point;
                    if (piece.deed == HollowDeed.Hunt)
                    {
                        PlayerAgent prey = Game.FindPlayer(piece.prey);
                        if (prey != null) piece.point = below = Vector3.Lerp(piece.point, prey.transform.position, 1f - Mathf.Exp(-4.2f * Time.deltaTime));
                        strike = 0f;
                        swell = 0f;
                    }
                    PlayerAgent local = target;
                    Vector3 look = local != null ? local.transform.position - transform.position : transform.forward;
                    look.y = 0f;
                    position = below + Vector3.up * (0.05f + (6.4f + swell * 1.5f + Mathf.Sin(clock * 3f) * 0.25f) * (1f - strike)) + quiver;
                    rotation = Quaternion.LookRotation(look.sqrMagnitude > 0.1f ? look : Vector3.forward) * Quaternion.Euler(Mathf.Sin(clock * 2.3f) * 6f * (1f - strike), 0f, Mathf.Cos(clock * 1.9f) * 6f * (1f - strike));
                    return;
            }
        }

        void Shatter(ref Piece piece, int p)
        {
            piece.broken = true;
            piece.brokenAge = 0f;
            piece.landed = false;
            piece.brokenFrom = piece.position;
            piece.brokenTurn = piece.rotation;
            Vector3 way = piece.position - transform.position;
            way.y = 0f;
            Vector3 place = piece.position + way.normalized * 1.6f;
            LieDown(p, place, piece.rotation.eulerAngles.y + 40f * p, out piece.brokenRest, out piece.brokenLie);
        }

        void FallBroken(ref Piece piece, int p, float dt, out Vector3 position, out Quaternion rotation)
        {
            piece.brokenAge += dt;
            Tumble(piece.brokenFrom, piece.brokenTurn, piece.brokenRest, piece.brokenLie, piece.brokenAge, out position, out rotation, out bool down);
            if (down) Land(ref piece, p, position);
        }

        void Tumble(Vector3 from, Quaternion fromTurn, Vector3 rest, Quaternion lie, float age, out Vector3 position, out Quaternion rotation, out bool down)
        {
            float drop = Mathf.Max(0.05f, from.y - rest.y);
            float seconds = Mathf.Sqrt(2f * drop / deathGravity);
            float k = Mathf.Clamp01(age / seconds);
            position = Vector3.Lerp(from, rest, k);
            position.y = from.y - drop * k * k;
            rotation = Quaternion.Slerp(fromTurn, lie, Mathf.Pow(k, 1.5f));
            down = k >= 1f;
            if (!down) return;
            float hop = (age - seconds) / Mathf.Clamp(seconds * 0.55f, 0.16f, 0.42f);
            if (hop < 1f)
            {
                position.y += Mathf.Sin(hop * Mathf.PI) * Mathf.Min(0.7f, drop * 0.1f);
                rotation = rotation * Quaternion.Euler(Mathf.Sin(hop * Mathf.PI) * 9f, 0f, Mathf.Sin(hop * Mathf.PI) * -7f);
            }
        }

        void Land(ref Piece piece, int p, Vector3 position)
        {
            if (piece.landed) return;
            piece.landed = true;
            Clang(position, 0.85f + 0.07f * p, 0.8f);
            Emit(fxStep, position, 0.8f);
            BossFx.Shake(position, 24f, 0.2f);
        }

        void Dock(ref Piece piece, int p)
        {
            piece.docked = true;
            piece.broken = false;
            piece.deed = HollowDeed.None;
            Jolt(0.55f);
            Clang(piece.rootPosition, 1f + 0.05f * p, 0.9f);
            Emit(fxSpark, piece.rootPosition, 1.6f);
            BossFx.Shake(transform.position, 26f, 0.14f);
        }

        void IntroPieces()
        {
            float time = introProgress * introDuration;
            for (int p = 0; p < pieceCount; p++)
            {
                ref Piece piece = ref pieces[p];
                float at = introAt[p];
                if (time >= at)
                {
                    if ((introDone & 1 << p) == 0)
                    {
                        introDone |= 1 << p;
                        Jolt(p == pieceSword ? 1f : 0.5f);
                        Clang(piece.rootPosition, 0.8f + 0.06f * p, 0.9f);
                        Emit(p == pieceSword ? fxSlam : fxSpark, p == pieceSword ? Ground(piece.rootPosition) : piece.rootPosition, p == pieceSword ? 1.2f : 1.5f);
                        BossFx.Shake(transform.position, 50f, p == pieceSword ? 0.5f : 0.22f);
                    }
                    piece.position = piece.rootPosition;
                    piece.rotation = piece.rootRotation;
                    SpreadPiece(p, piece.position, piece.rotation, 0f);
                    continue;
                }
                Vector3 position;
                Quaternion rotation;
                float pull = Mathf.Clamp01(1f - (at - time) / introLead);
                if (p == pieceSword)
                {
                    float fall = Mathf.Clamp01(1f - (at - time) / introSwordFall);
                    position = piece.rootPosition + Vector3.up * (SwordDrop() * (1f - fall * fall));
                    rotation = piece.rootRotation;
                    if (fall <= 0f) position += Vector3.up * 200f;
                }
                else
                {
                    float angle = p * 67f + 25f;
                    Vector3 place = transform.position + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (6.5f + p % 3 * 1.6f);
                    LieDown(p, place, angle * 1.7f, out Vector3 lie, out Quaternion lying);
                    float wake = Mathf.Clamp01(pull * 3f);
                    float eased = Mathf.Clamp01((pull - 0.2f) / 0.8f);
                    float drawn = eased * eased * (3f - 2f * eased);
                    drawn = Mathf.Lerp(drawn, eased * eased * eased, 0.6f);
                    position = Vector3.Lerp(lie, piece.rootPosition, drawn) + Vector3.up * (Mathf.Sin(eased * Mathf.PI) * 2.4f);
                    position += new Vector3(Mathf.Sin(clock * 44f + p), 0f, Mathf.Cos(clock * 39f + p)) * (0.08f * wake * (1f - eased));
                    rotation = Quaternion.Slerp(lying, piece.rootRotation, drawn);
                }
                piece.position = position;
                piece.rotation = rotation;
                SpreadPiece(p, position, rotation, 1f - Mathf.Clamp01((pull - 0.75f) / 0.25f));
            }
            float crown = Mathf.Clamp01((time - 3.3f) / (introCrownAt - 3.3f));
            if (crown < 1f)
            {
                float settle = 1f - (1f - crown) * (1f - crown);
                worldSpot[boneCrown] = transform.TransformPoint(spot[boneCrown]) + Vector3.up * Mathf.Lerp(crown > 0f ? 13f : 240f, 0f, settle);
                worldTurn[boneCrown] = Quaternion.Euler(0f, (1f - settle) * 420f, 0f) * transform.rotation * turn[boneCrown];
            }
            if (introLit || time < introCrownAt) return;
            introLit = true;
            Emit(fxIgnite, worldSpot[boneHelm] + Vector3.up * 0.9f, 1.8f);
            BossFx.Sound(SfxId.HollowCall, worldSpot[boneHelm], 1f, 0.7f, 200f);
        }

        float SwordDrop()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.hasCeiling) return 90f;
            return Mathf.Clamp(terrain.CeilingAt(transform.position.x, transform.position.z) - transform.position.y + 4f, 24f, 120f);
        }

        void BeginDeath()
        {
            deathClock = 0f;
            deathScattered = courtBlend > 0.5f && !pieces[pieceChest].docked;
            deathCrownSet = false;
            crownLanded = false;
            crownClink = 0f;
            for (int p = 0; p < pieceCount; p++) pieces[p].landed = false;
            for (int i = 0; i < boneCount; i++)
            {
                deathSpot[i] = bones[i] != null ? bones[i].position : transform.position;
                deathTurn[i] = bones[i] != null ? bones[i].rotation : Quaternion.identity;
            }
            for (int i = 0; i < solidParts.Length; i++) solidParts[i].SetActive(false);
            for (int i = 0; i < plateParts.Length; i++) plateParts[i].SetActive(false);
            if (heartPart != null) heartPart.SetActive(false);
        }

        void DeathPieces(float dt)
        {
            deathClock += dt;
            float gone = Mathf.Clamp01((deathClock - (deathDuration - 1.3f)) / 1.2f);
            for (int p = 0; p < pieceCount; p++)
            {
                float at = deathScattered ? 0.05f + 0.13f * p : deathAt[p];
                ref Piece piece = ref pieces[p];
                if (deathClock < at)
                {
                    if (!deathScattered) continue;
                    piece.brokenFrom = deathSpot[rootOf[p]];
                    piece.brokenTurn = deathTurn[rootOf[p]];
                }
                if (!piece.broken || piece.brokenAge < 0f || deathClock - dt < at)
                {
                    piece.broken = true;
                    piece.landed = false;
                    piece.brokenFrom = deathScattered ? deathSpot[rootOf[p]] : piece.rootPosition;
                    piece.brokenTurn = deathScattered ? deathTurn[rootOf[p]] : piece.rootRotation;
                    float angle = deathAngle[p] + transform.eulerAngles.y;
                    Vector3 place = deathScattered ? piece.brokenFrom : transform.position + Quaternion.Euler(0f, angle, 0f) * Vector3.forward * deathReach[p];
                    LieDown(p, place, angle + (p == pieceChest ? 0f : 70f), out piece.brokenRest, out piece.brokenLie);
                }
                Tumble(piece.brokenFrom, piece.brokenTurn, piece.brokenRest, piece.brokenLie, deathClock - at, out Vector3 position, out Quaternion rotation, out bool down);
                if (down) Land(ref piece, p, position);
                position.y -= gone * gone * 2.4f;
                piece.position = position;
                piece.rotation = rotation;
                piece.glow = 0f;
                SpreadPiece(p, position, rotation, Mathf.Clamp01((deathClock - at) / 0.25f));
            }
            DropCrown(dt, gone);
        }

        void DropCrown(float dt, float gone)
        {
            Vector3 stage = Ground(transform.position + transform.forward * deathCrownAhead);
            float from = deathScattered ? 0.05f : deathAt[pieceCrown];
            if (deathClock < from) return;
            if (!deathCrownSet)
            {
                deathCrownSet = true;
                deathCrown = deathScattered ? deathSpot[boneCrown] : transform.TransformPoint(spot[boneCrown]);
                deathCrownTurn = deathScattered ? deathTurn[boneCrown] : transform.rotation * turn[boneCrown];
            }
            float hang = Mathf.Clamp01((deathClock - from) / (deathCrownAt - from));
            Vector3 aloft = Vector3.Lerp(deathCrown, stage + Vector3.up * 7.2f, Mathf.SmoothStep(0f, 1f, hang)) + Vector3.up * (Mathf.Sin(deathClock * 2.2f) * 0.18f);
            Quaternion spinning = Quaternion.Euler(0f, 50f * (deathClock - from), 0f) * Quaternion.Slerp(deathCrownTurn, Quaternion.identity, hang);
            if (deathClock < deathCrownAt)
            {
                worldSpot[boneCrown] = aloft;
                worldTurn[boneCrown] = spinning;
                return;
            }
            float age = deathClock - deathCrownAt;
            float drop = 7.2f - 1f;
            float fall = Mathf.Sqrt(2f * drop / deathGravity);
            if (age < fall)
            {
                worldSpot[boneCrown] = stage + Vector3.up * (7.2f - 0.5f * deathGravity * age * age);
                worldTurn[boneCrown] = Quaternion.Euler(age / fall * 70f, 0f, 0f) * spinning;
                return;
            }
            if (!crownLanded)
            {
                crownLanded = true;
                crownClink = 0f;
                Clang(stage, 1.5f, 1f);
                Emit(fxSpark, stage + Vector3.up * 0.2f, 1.4f);
                BossFx.Shake(stage, 40f, 0.25f);
            }
            const float whirl = 2.1f;
            float k = Mathf.Clamp01((age - fall) / whirl);
            float tilt = Mathf.Lerp(72f, 0f, Mathf.Pow(k, 0.55f));
            float rate = Mathf.Lerp(420f, 1900f, k * k);
            crownClink += rate * dt;
            float yaw = 420f * (age - fall) + 700f * k * k * whirl * 0.5f;
            Quaternion lean = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(tilt, 0f, 0f);
            float lift = Mathf.Sin(tilt * Mathf.Deg2Rad) * 1.02f;
            worldSpot[boneCrown] = stage + Vector3.up * (lift + 0.02f - gone * gone * 1.6f);
            worldTurn[boneCrown] = lean * Quaternion.Euler(0f, -yaw * 0.86f, 0f);
            if (k < 1f && crownClink > 360f)
            {
                crownClink -= 360f;
                Clang(stage, 1.9f + 0.7f * k, 0.5f * (1f - k * 0.5f));
            }
        }
    }
}
