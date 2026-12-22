using System;
using UnityEngine;

namespace Ilhado
{
    public static partial class ReloadMotion
    {
        enum Rack
        {
            None,
            Release,
            Right,
            Left,
            Tap,
            Action
        }

        static Rack RackOf(WeaponDefinition weapon)
        {
            if (weapon.fireMode == FireMode.Bolt) return Rack.Action;
            if (Find(weapon, PartKind.Bolt) >= 0) return Rack.Tap;
            int slide = Find(weapon, PartKind.Slide);
            if (slide < 0) return Rack.None;
            if (weapon.weaponClass == WeaponClass.Pistol) return Rack.Release;
            return weapon.parts[slide].grip.x > 0f ? Rack.Right : Rack.Left;
        }

        static float Squeeze(Rack rack) => rack == Rack.None ? 1f : rack == Rack.Tap ? 0.86f : rack == Rack.Action ? 0.68f : 0.76f;

        static float TouchOf(Rack rack, float start) => start + (rack == Rack.Right ? 0.045f : 0.1f);

        static void Magazine(in Moment now)
        {
            if (now.weapon.weaponClass == WeaponClass.Pistol) PistolMagazine(now);
            else RifleMagazine(now);
        }

        static WeaponPart MagazineOf(WeaponDefinition weapon, out int index)
        {
            index = Find(weapon, PartKind.Magazine);
            if (index >= 0) return weapon.parts[index];
            float ahead = weapon.weaponClass == WeaponClass.Pistol ? -0.03f : 0.12f;
            return new WeaponPart { pivot = new Vector3(0f, 0f, ahead), grip = new Vector3(0f, -0.09f, ahead), travel = new Vector3(0f, -0.08f, 0f) };
        }

        static void ShowRounds(in Moment now, int magazine, bool full)
        {
            int rounds = Find(now.weapon, PartKind.Round);
            if (rounds < 0 || magazine < 0) return;
            ReloadPart pose = now.frame.parts[magazine];
            pose.visible = pose.visible && full;
            now.frame.parts[rounds] = pose;
            now.frame.parts[rounds].hand = 0;
            if (pose.hand != 0) Haul(now.frame, rounds, now.weapon.parts[rounds], now.weapon.parts[magazine].grip, now.weapon.parts[magazine].pivot + pose.shift + pose.turn * (now.weapon.parts[magazine].grip - now.weapon.parts[magazine].pivot), pose.turn, pose.hand);
        }

        static void Carry(ReloadFrame frame, int index, in WeaponPart part, Vector3 hand, Quaternion turn, int side)
        {
            if (index < 0) return;
            frame.parts[index].turn = turn;
            frame.parts[index].shift = hand - part.pivot - turn * (part.grip - part.pivot);
            frame.parts[index].hand = side;
        }

        static void RifleMagazine(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            Rack rack = now.empty ? RackOf(weapon) : Rack.None;
            float k = Squeeze(rack);
            float reach = 0.13f * k;
            float pull = 0.175f * k;
            float clear = 0.255f * k;
            float gone = 0.37f * k;
            float back = 0.45f * k;
            float align = 0.6f * k;
            float seat = 0.665f * k;
            float letGo = 0.73f * k;
            var position = new Vector3(0.104f, -0.086f, 0.385f);
            var euler = new Vector3(-13f, -10f, -36f);
            float pose = Ease(0f, 0.15f * k, t) * (1f - Ease(0.84f, 1f, t));
            Hold(now, position, euler, pose);
            WeaponPart mag = MagazineOf(weapon, out int index);
            Vector3 pocket = ToGun(pouch, position, euler);
            Quaternion rock = Quaternion.Euler(mag.turn, 0f, 0f);
            Vector3 arm = mag.grip - mag.pivot;
            Vector3 freed = mag.pivot + mag.travel + rock * arm;
            Quaternion loose = Quaternion.Euler(mag.turn + 14f, 0f, 26f);
            Vector3 point;
            Quaternion turn;
            if (t < clear)
            {
                float u = Mathf.Clamp01((t - pull) / (clear - pull));
                float swing = Smooth(u * 1.6f);
                turn = Quaternion.Slerp(Quaternion.identity, rock, swing);
                point = mag.pivot + mag.travel * (mag.turn != 0f ? Smooth((u - 0.35f) / 0.65f) : u * u) + turn * arm;
            }
            else if (t < back)
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[] { new Stop(pull, mag.grip), new Stop(clear, freed, 1f), new Stop(gone, pocket), new Stop(back, pocket) };
                point = Along(path, t);
                turn = Quaternion.Slerp(rock, loose, Ease(clear, gone, t));
            }
            else
            {
                Vector3 offer = freed + mag.travel * 0.22f + new Vector3(-0.012f, 0f, -0.012f);
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(gone, pocket),
                    new Stop(back, pocket),
                    new Stop(align - 0.02f * k, offer, 0.35f),
                    new Stop(align + 0.012f * k, freed, 0.6f),
                    new Stop(seat, mag.grip, 0f, 1.7f),
                    new Stop(1f, mag.grip)
                };
                point = Along(path, t);
                turn = Quaternion.Slerp(loose, rock, Ease(back, align - 0.02f * k, t));
                if (mag.turn != 0f)
                {
                    float u = Mathf.Clamp01((t - align - 0.012f * k) / (seat - align - 0.012f * k));
                    turn = Quaternion.Slerp(turn, Quaternion.identity, u * u);
                    if (u > 0f) point = mag.pivot + mag.travel * (1f - Smooth(u * 1.5f)) + turn * arm;
                }
                else turn = Quaternion.Slerp(turn, Quaternion.identity, Ease(align, seat, t));
            }
            frame.left.point = point;
            frame.left.up = turn * -mag.travel.normalized;
            frame.left.weight = Ease(0f, reach, t) * (1f - Ease(letGo, letGo + 0.17f * k, t));
            frame.left.stow = Window(clear, gone, back, align - 0.02f * k, t);
            if (index >= 0)
            {
                if (t >= pull && t <= seat) Carry(frame, index, mag, point, turn, -1);
                frame.parts[index].visible = t < gone || t > back;
                if (t > pull && t < seat) ShowRounds(now, index, t > back || !now.empty);
            }
            float drag = Window(pull, clear, clear, gone, t);
            frame.kick += new Vector3(-0.004f, -0.014f, 0.004f) * drag;
            frame.kickEuler += new Vector3(4.5f, 1.5f, -3f) * drag;
            float offering = Window(back, align, align + 0.02f * k, seat, t);
            frame.kick += new Vector3(-0.004f, -0.008f, 0f) * offering;
            frame.kickEuler += new Vector3(-2f, 0f, -5f) * offering;
            Knock(now, reach, new Vector3(0f, 0.003f, 0f), new Vector3(-1.4f, 0f, 1.2f));
            Knock(now, seat - 0.02f / now.length, new Vector3(0.002f, 0.017f, 0.002f), new Vector3(-5.5f, 1f, 5f));
            FinishRack(now, rack, letGo);
        }

        static void FinishRack(in Moment now, Rack rack, float start)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            if (rack == Rack.None) return;
            if (rack == Rack.Action)
            {
                const float last = 0.97f;
                float from = start + 0.02f;
                frame.bolt = Mathf.Clamp01((t - from) / (last - from));
                TurnOver(now, weapon.hipPosition + new Vector3(-0.13f, 0.015f, 0.14f), new Vector3(-9f, -12f, 46f), Ease(start - 0.06f, from + 0.05f, t));
                return;
            }
            if (rack == Rack.Tap)
            {
                int bolt = Find(weapon, PartKind.Bolt);
                WeaponPart part = weapon.parts[bolt];
                float tap = start + 0.1f;
                Vector3 away = part.grip + new Vector3(-0.07f, -0.012f, -0.012f);
                Vector3 seat = MagazineOf(weapon, out _).grip;
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(start, seat),
                    new Stop(tap - 0.035f, away, 0.4f),
                    new Stop(tap, part.grip, 0f, 1.6f),
                    new Stop(tap + 0.03f, part.grip)
                };
                if (t > start) frame.left.point = Along(path, t);
                frame.left.weight = Mathf.Max(frame.left.weight, Ease(0f, start * 0.2f, t) * (1f - Ease(tap + 0.03f, tap + 0.17f, t)));
                if (t > tap) frame.left.arc = new Vector3(-0.075f, -0.02f, 0f);
                if (t >= tap) frame.parts[bolt].squash = Mathf.Lerp(OpenBolt(part), 1f, (t - tap) * now.length / 0.05f);
                Knock(now, tap, new Vector3(0.007f, 0f, 0.012f), new Vector3(1.5f, 2.5f, 3f), 0.03f, 0.09f);
                return;
            }
            int index = Find(weapon, PartKind.Slide);
            WeaponPart slide = weapon.parts[index];
            float touch = TouchOf(rack, start);
            if (rack == Rack.Right) TurnOver(now, new Vector3(0.108f, -0.135f, 0.37f), new Vector3(-7f, -13f, 34f), Ease(start - 0.07f, touch, t));
            float drawn = touch + 0.075f;
            float release = drawn + 0.03f;
            float open = Mathf.Clamp01((t - touch) / (drawn - touch));
            open = open * open * (3f - 2f * open);
            if (t > release) open = 1f - Mathf.Clamp01((t - release) * now.length / 0.055f);
            frame.parts[index].shift = slide.travel * open;
            float held = t < release ? open : 1f;
            if (rack == Rack.Right)
            {
                frame.right.point = slide.grip + slide.travel * held + new Vector3(0.03f, 0.004f, 0f) * Ease(release, release + 0.05f, t);
                frame.right.up = new Vector3(-0.35f, 1f, 0f);
                frame.right.weight = Ease(touch - 0.115f, touch, t) * (1f - Ease(release, release + 0.12f, t));
            }
            else if (t > start)
            {
                Vector3 seat = MagazineOf(weapon, out _).grip;
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(start, seat),
                    new Stop(touch - 0.03f, slide.grip + new Vector3(-0.03f, 0.01f, 0.01f), 0.4f),
                    new Stop(touch, slide.grip)
                };
                frame.left.point = t < touch ? Along(path, t) : slide.grip + slide.travel * held + new Vector3(-0.03f, 0f, 0f) * Ease(release, release + 0.05f, t);
                frame.left.up = new Vector3(0f, 1f, 0.2f);
                frame.left.weight = 1f - Ease(release, release + 0.14f, t);
                frame.left.arc = new Vector3(-0.05f, -0.01f, 0f);
            }
            float strain = Window(touch, drawn, release, release + 0.02f, t);
            frame.kick += new Vector3(0f, 0.002f, -0.014f) * strain;
            frame.kickEuler += new Vector3(-3f, rack == Rack.Right ? 3f : -3f, 0f) * strain;
            Knock(now, release, new Vector3(0f, 0f, 0.014f), new Vector3(3.5f, 0f, -1.5f), 0.03f, 0.09f);
        }

        static void PistolMagazine(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            const float drop = 0.12f;
            const float gone = 0.24f;
            const float back = 0.34f;
            const float align = 0.52f;
            const float seat = 0.6f;
            float release = now.empty ? 0.74f : 2f;
            var position = new Vector3(0.066f, -0.026f, 0.4f);
            var euler = new Vector3(-24f, -14f, -34f);
            float pose = Ease(0f, 0.15f, t) * (1f - Ease(0.8f, 1f, t));
            Hold(now, position, euler, pose);
            WeaponPart mag = MagazineOf(weapon, out int index);
            Vector3 pocket = ToGun(pouch, position, euler);
            Vector3 freed = mag.grip + mag.travel;
            Quaternion loose = Quaternion.Euler(18f, 0f, 30f);
            Vector3 offer = freed + mag.travel * 0.3f + new Vector3(-0.016f, 0f, -0.006f);
            ReadOnlySpan<Stop> path = stackalloc Stop[]
            {
                new Stop(0f, pocket),
                new Stop(back, pocket),
                new Stop(align - 0.025f, offer, 0.35f),
                new Stop(align, freed, 0.6f),
                new Stop(seat, mag.grip, 0f, 1.8f),
                new Stop(1f, mag.grip)
            };
            Vector3 point = Along(path, t);
            Quaternion turn = Quaternion.Slerp(loose, Quaternion.identity, Ease(back, align, t));
            frame.left.point = point;
            frame.left.up = turn * -mag.travel.normalized;
            frame.left.weight = Ease(0.02f, gone, t) * (1f - Ease(0.67f, 0.86f, t));
            frame.left.stow = Window(0.05f, gone, back, align - 0.025f, t);
            if (index >= 0)
            {
                if (t < back)
                {
                    float fall = Mathf.Max(0f, now.Since(drop));
                    Vector3 slip = mag.travel.normalized * (fall * 0.55f + 4.2f * fall * fall);
                    frame.parts[index].shift = slip;
                    frame.parts[index].turn = Quaternion.Euler(Mathf.Clamp01((slip.magnitude - mag.travel.magnitude) * 6f) * 40f, 0f, 0f);
                    frame.parts[index].visible = slip.magnitude < 0.75f && t < back - 0.02f;
                }
                else if (t <= seat) Carry(frame, index, mag, point, turn, -1);
                if (t > drop && t < seat) ShowRounds(now, index, t > back || !now.empty);
            }
            int slide = Find(weapon, PartKind.Slide);
            if (slide >= 0 && now.empty && t > release) frame.parts[slide].shift = weapon.parts[slide].travel * (1f - Mathf.Clamp01(now.Since(release) / 0.045f));
            float offering = Window(back, align, align + 0.02f, seat, t);
            frame.kick += new Vector3(-0.004f, -0.006f, 0f) * offering;
            frame.kickEuler += new Vector3(-3f, 0f, -4f) * offering;
            Knock(now, drop, new Vector3(0f, 0.006f, 0f), new Vector3(-4f, 0f, 2f));
            Knock(now, seat - 0.02f / now.length, new Vector3(0.002f, 0.02f, 0f), new Vector3(-8f, 1f, 5f));
            Knock(now, release, new Vector3(0f, 0f, 0.012f), new Vector3(6f, 0f, -2f), 0.03f, 0.09f);
        }
    }
}
