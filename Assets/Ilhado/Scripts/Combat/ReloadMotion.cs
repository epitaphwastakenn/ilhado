using System;
using UnityEngine;

namespace Ilhado
{
    public struct ReloadHand
    {
        public Vector3 point;
        public Vector3 up;
        public Vector3 arc;
        public Vector3 elbow;
        public float weight;
        public float stow;

        public Vector3 From(Vector3 rest, int side = -1)
        {
            Vector3 bulge = arc;
            if (bulge == Vector3.zero) bulge.x = side * 0.1f * Mathf.Clamp01((Mathf.Abs(point.y - rest.y) - 0.11f) / 0.08f);
            return Vector3.Lerp(rest, point, weight) + bulge * (4f * weight * (1f - weight));
        }
    }

    public struct ReloadPart
    {
        public Vector3 shift;
        public Quaternion turn;
        public float squash;
        public bool visible;
        public int hand;
    }

    public sealed class ReloadFrame
    {
        public const int capacity = 8;

        public Vector3 position;
        public Vector3 euler;
        public Vector3 kick;
        public Vector3 kickEuler;
        public float pose;
        public float bolt;
        public ReloadHand left;
        public ReloadHand right;
        public readonly ReloadPart[] parts = new ReloadPart[capacity];

        public void Copy(ReloadFrame other)
        {
            position = other.position;
            euler = other.euler;
            kick = other.kick;
            kickEuler = other.kickEuler;
            pose = other.pose;
            bolt = other.bolt;
            left = other.left;
            right = other.right;
            Array.Copy(other.parts, parts, capacity);
        }

        public static void Place(in WeaponPart part, in ReloadPart pose, out Vector3 position, out Quaternion rotation, out Vector3 scale)
        {
            rotation = pose.turn;
            scale = new Vector3(1f, 1f, pose.squash);
            position = part.pivot + pose.shift - pose.turn * new Vector3(part.pivot.x, part.pivot.y, part.pivot.z * pose.squash);
        }
    }

    public struct ReloadMark
    {
        public float time;
        public SfxId sound;
        public float volume;
        public float pitch;

        public ReloadMark(float time, SfxId sound, float volume = 0.8f, float pitch = 1f)
        {
            this.time = time;
            this.sound = sound;
            this.volume = volume;
            this.pitch = pitch;
        }
    }

    public static partial class ReloadMotion
    {
        readonly struct Stop
        {
            public readonly float time;
            public readonly Vector3 point;
            public readonly float flow;
            public readonly float hit;

            public Stop(float time, Vector3 point, float flow = 0f, float hit = 0f)
            {
                this.time = time;
                this.point = point;
                this.flow = flow;
                this.hit = hit;
            }
        }

        struct Moment
        {
            public WeaponDefinition weapon;
            public float t;
            public float length;
            public int rounds;
            public bool empty;
            public ReloadFrame frame;
            public ReloadPace pace;
            public float whole;
            public float clock;
            public float scale;
            public int start;

            public float Since(float mark) => (t - mark) * length;

            public float At(float seconds) => seconds / whole;
        }

        public const int maxMarks = 32;
        public const float settleTime = 0.16f;

        static readonly Vector3 pouch = new Vector3(-0.17f, -0.47f, 0.25f);
        static readonly Vector3 nearPouch = new Vector3(-0.1f, -0.36f, 0.33f);
        static readonly Vector3 belt = new Vector3(0.25f, -0.44f, 0.25f);
        static readonly Vector3 leftElbow = new Vector3(-0.3f, -0.44f, 0.03f);
        static readonly Vector3 rightElbow = new Vector3(0.36f, -0.43f, -0.02f);

        public static void Rest(WeaponDefinition weapon, int ammo, ReloadFrame frame)
        {
            frame.position = Vector3.zero;
            frame.euler = Vector3.zero;
            frame.kick = Vector3.zero;
            frame.kickEuler = Vector3.zero;
            frame.pose = 0f;
            frame.bolt = 0f;
            frame.left = default;
            frame.right = default;
            for (int i = 0; i < ReloadFrame.capacity; i++) frame.parts[i] = new ReloadPart { turn = Quaternion.identity, squash = 1f };
            if (weapon == null || weapon.parts == null) return;
            int count = Mathf.Min(weapon.parts.Length, ReloadFrame.capacity);
            for (int i = 0; i < count; i++) frame.parts[i].visible = !weapon.parts[i].loose;
            if (weapon.reloadStyle == ReloadStyle.Rockets)
            {
                for (int i = 0, tube = 0; i < count; i++)
                {
                    if (weapon.parts[i].kind == PartKind.Round) frame.parts[i].visible = tube++ < ammo;
                }
            }
            if (weapon.reloadStyle == ReloadStyle.Pour) RestCharge(weapon, ammo, frame);
            if (ammo <= 0) Spend(weapon, frame);
        }

        static void Spend(WeaponDefinition weapon, ReloadFrame frame)
        {
            if (weapon.reloadStyle == ReloadStyle.Crank) SpendCrank(weapon, frame);
            int slide = Find(weapon, PartKind.Slide);
            if (weapon.reloadStyle == ReloadStyle.Bow)
            {
                int arrow = Find(weapon, PartKind.Round);
                if (slide >= 0) frame.parts[slide].squash = slackCord;
                if (arrow >= 0) frame.parts[arrow].visible = false;
                return;
            }
            if (weapon.reloadStyle == ReloadStyle.TopLoad && slide >= 0) frame.parts[slide].shift = weapon.parts[slide].travel;
            if (weapon.reloadStyle == ReloadStyle.Belt)
            {
                int belt = Find(weapon, PartKind.Belt);
                if (belt >= 0) frame.parts[belt].visible = false;
            }
            if (weapon.reloadStyle != ReloadStyle.Magazine) return;
            if (slide >= 0 && weapon.weaponClass == WeaponClass.Pistol) frame.parts[slide].shift = weapon.parts[slide].travel;
            int bolt = Find(weapon, PartKind.Bolt);
            if (bolt >= 0) frame.parts[bolt].squash = OpenBolt(weapon.parts[bolt]);
        }

        static float OpenBolt(in WeaponPart part) => Mathf.Clamp01(1f - Mathf.Abs(part.travel.z) / Mathf.Max(0.001f, part.turn));

        public static int Find(WeaponDefinition weapon, PartKind kind, int skip = 0)
        {
            if (weapon == null || weapon.parts == null) return -1;
            int count = Mathf.Min(weapon.parts.Length, ReloadFrame.capacity);
            for (int i = 0; i < count; i++)
            {
                if (weapon.parts[i].kind != kind) continue;
                if (skip-- == 0) return i;
            }
            return -1;
        }

        public static void Sample(WeaponDefinition weapon, in ReloadOrder order, float progress, ReloadFrame frame)
        {
            Rest(weapon, order.start, frame);
            if (weapon == null || progress <= 0f) return;
            var now = new Moment { weapon = weapon, t = Mathf.Clamp01(progress), length = Mathf.Max(0.2f, order.length), rounds = Mathf.Max(1, (int)order.rounds), empty = order.empty, frame = frame, start = order.start };
            if (ReloadPace.Singles(weapon))
            {
                now.pace = ReloadPace.Of(weapon, order.capacity);
                now.whole = now.pace.Total(now.rounds, now.empty);
                now.clock = now.t * now.whole;
                now.scale = now.length / now.whole;
            }
            switch (weapon.reloadStyle)
            {
                case ReloadStyle.Cylinder:
                    Cylinder(now);
                    break;
                case ReloadStyle.Break:
                    Break(now);
                    break;
                case ReloadStyle.Shells:
                    Shells(now);
                    break;
                case ReloadStyle.TopLoad:
                    TopLoad(now);
                    break;
                case ReloadStyle.Bow:
                    Bow(now);
                    break;
                case ReloadStyle.Belt:
                    Belt(now);
                    break;
                case ReloadStyle.Tank:
                    Tank(now);
                    break;
                case ReloadStyle.Rockets:
                    Rockets(now);
                    break;
                case ReloadStyle.Crank:
                    Crank(now);
                    break;
                case ReloadStyle.Pour:
                    Pour(now);
                    break;
                case ReloadStyle.None:
                    break;
                default:
                    Magazine(now);
                    break;
            }
            Drift(now);
        }

        public static void Settle(ReloadFrame from, float progress, ReloadFrame frame)
        {
            float gone = Smooth(progress);
            float kept = 1f - gone;
            frame.position += from.position * kept;
            frame.euler += from.euler * kept;
            frame.kick += from.kick * kept;
            frame.kickEuler += from.kickEuler * kept;
            frame.pose = Mathf.Max(frame.pose, from.pose * kept);
            frame.bolt = from.bolt > 0f ? Mathf.Lerp(from.bolt, 1f, gone) : 0f;
            frame.left = Release(from.left, frame.left, kept);
            frame.right = Release(from.right, frame.right, kept);
            for (int i = 0; i < ReloadFrame.capacity; i++)
            {
                ReloadPart old = from.parts[i];
                ReloadPart rest = frame.parts[i];
                bool carried = old.hand != 0 || !rest.visible;
                if (carried || !old.visible || old.shift.sqrMagnitude > 0.02f)
                {
                    if (!carried || !old.visible || progress > 0.3f) continue;
                    frame.parts[i] = old;
                    continue;
                }
                rest.shift = Vector3.Lerp(old.shift, rest.shift, gone);
                rest.turn = Quaternion.Slerp(old.turn, rest.turn, gone);
                rest.squash = Mathf.Lerp(old.squash, rest.squash, gone);
                frame.parts[i] = rest;
            }
        }

        static ReloadHand Release(in ReloadHand old, in ReloadHand rest, float kept)
        {
            if (rest.weight > 0f || old.weight <= 0f) return rest;
            ReloadHand hand = old;
            hand.weight = old.weight * kept;
            hand.stow = old.stow * kept;
            hand.elbow = old.elbow * kept;
            return hand;
        }

        public static SfxId ShutSound(WeaponDefinition weapon, out float pitch)
        {
            pitch = weapon.reloadStyle == ReloadStyle.Break ? 0.8f : 1f;
            switch (weapon.reloadStyle)
            {
                case ReloadStyle.Break:
                case ReloadStyle.Cylinder: return SfxId.CylinderClose;
                case ReloadStyle.TopLoad: return SfxId.BoltClose;
                default: return SfxId.GunFoley;
            }
        }

        static void Drift(in Moment now)
        {
            float s = now.t * now.length;
            float amount = now.frame.pose;
            now.frame.kick += new Vector3(0.0018f * Mathf.Sin(s * 2.9f + 0.6f), 0.0026f * Mathf.Sin(s * 4.1f), 0f) * amount;
            now.frame.kickEuler += new Vector3(0.7f * Mathf.Sin(s * 3.7f + 1.1f), 0.8f * Mathf.Sin(s * 2.3f), 1.1f * Mathf.Sin(s * 3.1f + 2f)) * amount;
        }

        public static Quaternion ArmTurn(Vector3 position, Quaternion rotation, Vector3 point, Vector3 up, int side, Vector3 swing = default)
        {
            Vector3 hand = position + rotation * point;
            Vector3 elbow = (side < 0 ? leftElbow : rightElbow) + swing;
            Vector3 forearm = CharacterLook.viewElbow;
            forearm.x *= side;
            Quaternion drawn = Quaternion.LookRotation(forearm, Vector3.up);
            Quaternion wanted = Quaternion.LookRotation(elbow - hand, rotation * up);
            return Quaternion.Inverse(rotation) * wanted * Quaternion.Inverse(drawn);
        }

        public static Quaternion Steady(Vector3 position, Quaternion rotation, Quaternion rest, float pose)
        {
            if (pose <= 0f) return rest;
            return Quaternion.Slerp(rest, ArmTurn(position, rotation, Vector3.zero, rest * Vector3.up, 1), pose * 0.8f);
        }

        static Vector3 Along(ReadOnlySpan<Stop> path, float t)
        {
            int last = path.Length - 1;
            if (t <= path[0].time) return path[0].point;
            if (t >= path[last].time) return path[last].point;
            int i = 0;
            while (i < last - 1 && t >= path[i + 1].time) i++;
            Stop a = path[i];
            Stop b = path[i + 1];
            float span = Mathf.Max(0.0001f, b.time - a.time);
            Vector3 straight = (b.point - a.point) / span;
            Vector3 leave = Tangent(path, i) * a.flow;
            Vector3 arrive = Tangent(path, i + 1) * b.flow + straight * b.hit;
            float u = (t - a.time) / span;
            float u2 = u * u;
            float u3 = u2 * u;
            return a.point * (2f * u3 - 3f * u2 + 1f) + leave * (span * (u3 - 2f * u2 + u)) + b.point * (3f * u2 - 2f * u3) + arrive * (span * (u3 - u2));
        }

        static Vector3 Tangent(ReadOnlySpan<Stop> path, int i)
        {
            if (i <= 0 || i >= path.Length - 1) return Vector3.zero;
            return (path[i + 1].point - path[i - 1].point) / Mathf.Max(0.0001f, path[i + 1].time - path[i - 1].time);
        }

        static float Ease(float from, float to, float t) => Smooth((t - from) / Mathf.Max(0.0001f, to - from));

        static float Window(float a, float b, float c, float d, float t) => Ease(a, b, t) * (1f - Ease(c, d, t));

        static float Knock(float seconds, float attack, float fade)
        {
            if (seconds <= 0f) return 0f;
            if (seconds < attack) return Smooth(seconds / attack);
            float s = seconds - attack;
            return Mathf.Exp(-s / fade) * Mathf.Cos(s * 1.9f / fade);
        }

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        static Vector3 ToGun(Vector3 view, Vector3 position, Vector3 euler) => Quaternion.Inverse(Quaternion.Euler(euler)) * (view - position);

        static void Hold(in Moment now, Vector3 position, Vector3 euler, float pose)
        {
            now.frame.pose = pose;
            now.frame.position = (position - now.weapon.hipPosition) * pose;
            now.frame.euler = euler * pose;
        }

        static void TurnOver(in Moment now, Vector3 position, Vector3 euler, float amount)
        {
            float pose = now.frame.pose;
            now.frame.position = Vector3.Lerp(now.frame.position, (position - now.weapon.hipPosition) * pose, amount);
            now.frame.euler = Vector3.Lerp(now.frame.euler, euler * pose, amount);
        }

        static void Knock(in Moment now, float mark, Vector3 shift, Vector3 euler, float attack = 0.045f, float fade = 0.11f)
        {
            float amount = Knock(now.Since(mark), attack, fade);
            now.frame.kick += shift * amount;
            now.frame.kickEuler += euler * amount;
        }
    }
}
