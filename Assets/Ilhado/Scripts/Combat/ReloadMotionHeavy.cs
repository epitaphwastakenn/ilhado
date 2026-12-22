using System;
using UnityEngine;

namespace Ilhado
{
    public static partial class ReloadMotion
    {
        static void Belt(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            int box = Find(weapon, PartKind.Magazine);
            if (box < 0)
            {
                RifleMagazine(now);
                return;
            }
            int lid = Find(weapon, PartKind.Cover);
            int belt = Find(weapon, PartKind.Belt);
            int slide = Find(weapon, PartKind.Slide);
            WeaponPart crate = weapon.parts[box];
            bool rack = now.empty && slide >= 0;
            float k = rack ? 0.86f : 1f;
            Vector3 rest = lid >= 0 ? new Vector3(0.088f, -0.15f, 0.39f) : new Vector3(0.112f, -0.112f, 0.41f);
            Vector3 euler = lid >= 0 ? new Vector3(-7f, -19f, -17f) : new Vector3(-12f, -20f, -27f);
            float pose = Ease(0f, 0.08f, t) * (1f - Ease(0.9f, 1f, t));
            Hold(now, rest, euler, pose);
            float open = 0f;
            Vector3 latch = lid >= 0 ? weapon.parts[lid].grip : crate.grip;
            Quaternion swing = Quaternion.identity;
            float raise = 0.12f * k;
            float raised = 0.2f * k;
            float drop = 0.8f * k;
            float shut = 0.85f * k;
            if (lid >= 0)
            {
                float up = Smooth((t - raise) / (raised - raise));
                float down = Mathf.Clamp01((t - drop) / (shut - drop));
                open = up * (1f - down * down);
                swing = Quaternion.Euler(weapon.parts[lid].turn * open, 0f, 0f);
                Follow(frame, lid, swing, Vector3.zero);
                latch = Around(weapon.parts[lid], swing, latch);
            }
            BoxTimes box01 = TimesOf(lid >= 0);
            float grab = box01.grab * k;
            float pull = box01.pull * k;
            float free = box01.free * k;
            float gone = box01.gone * k;
            float back = box01.back * k;
            float offer = box01.offer * k;
            float seat = box01.seat * k;
            float pick = box01.pick * k;
            float laid = box01.laid * k;
            Vector3 pocket = ToGun(pouch + new Vector3(0f, -0.05f, 0f), rest, euler);
            Vector3 loose = crate.grip + crate.travel;
            Vector3 link = belt >= 0 ? weapon.parts[belt].grip : crate.grip;
            Vector3 dangle = belt >= 0 ? weapon.parts[belt].travel : Vector3.zero;
            Vector3 point;
            if (t < pull && lid < 0) point = crate.grip;
            else if (t < pull)
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(0.09f * k, latch),
                    new Stop(raised, latch),
                    new Stop((raised + grab) * 0.5f, new Vector3(-0.12f, 0.04f, Mathf.Lerp(latch.z, crate.grip.z, 0.5f)), 1f),
                    new Stop(grab, crate.grip),
                    new Stop(pull, crate.grip)
                };
                point = t < raised ? latch : Along(path, t);
            }
            else if (t < seat)
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(pull, crate.grip),
                    new Stop(free, loose, 0.9f),
                    new Stop(gone, pocket),
                    new Stop(back, pocket),
                    new Stop(offer - 0.012f * k, loose + crate.travel * 0.25f, 0.4f),
                    new Stop(offer, loose, 0.6f),
                    new Stop(seat, crate.grip, 0f, 1.5f)
                };
                point = Along(path, t);
            }
            else
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(seat, crate.grip),
                    new Stop(seat + 0.012f * k, crate.grip),
                    new Stop(pick, link + dangle),
                    new Stop(laid - 0.012f, link + new Vector3(0f, 0.03f, 0f), 0.4f),
                    new Stop(laid, link, 0f, 1f),
                    new Stop(laid + 0.012f, link),
                    new Stop(drop, lid >= 0 ? latch : link)
                };
                point = t < drop || lid < 0 ? Along(path, t) : latch;
            }
            frame.left.point = point;
            float onLid = Mathf.Max(1f - Ease(raised, grab, t), Ease(laid, drop, t));
            frame.left.up = Vector3.Lerp(new Vector3(0.15f, 1f, 0.1f), new Vector3(0.9f, 0.35f, 0f), lid >= 0 ? onLid : 0f);
            float settle = lid >= 0 ? shut + 0.01f : laid + 0.03f;
            frame.left.weight = Ease(0f, 0.09f * k, t) * (1f - Ease(settle, settle + (lid >= 0 ? 0.09f : 0.13f), t));
            if (lid >= 0)
            {
                frame.left.arc = new Vector3(-0.115f, 0.01f, 0f);
                frame.left.elbow = new Vector3(-0.09f, 0.03f, 0f) * onLid;
            }
            frame.left.stow = Window(free, gone, back, offer - 0.012f * k, t);
            bool boxOut = t > pull && t < seat;
            if (boxOut) Carry(frame, box, crate, point, Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(12f, 0f, 16f), Window(free, gone, back, offer - 0.02f, t)), -1);
            frame.parts[box].visible = t < gone || t > back;
            if (belt >= 0)
            {
                bool carried = t > back && t < laid;
                frame.parts[belt].visible = t < (now.empty ? 0f : pull) || t > back;
                if (carried)
                {
                    float lift = Ease(pick, laid - 0.01f, t);
                    Vector3 follow = frame.parts[box].shift;
                    Vector3 hang = Vector3.Lerp(dangle, Vector3.zero, lift) + new Vector3(0f, 0.03f, 0f) * Window(pick, laid - 0.03f, laid - 0.02f, laid, t);
                    frame.parts[belt].shift = follow + hang;
                    frame.parts[belt].turn = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(0f, 0f, 34f), 1f - lift);
                }
            }
            float drag = Window(pull, free, free, gone, t);
            frame.kick += new Vector3(-0.004f, -0.018f, 0.004f) * drag;
            frame.kickEuler += new Vector3(4f, 1.5f, -4f) * drag;
            if (lid >= 0)
            {
                Knock(now, raise, new Vector3(0f, 0.005f, 0f), new Vector3(-1.6f, 0f, 0f));
                Knock(now, raised, new Vector3(0f, -0.004f, 0.004f), new Vector3(1.6f, 0f, 0f), 0.03f, 0.09f);
                Knock(now, shut, new Vector3(0f, -0.014f, 0f), new Vector3(4.2f, 0f, -2f), 0.03f, 0.1f);
            }
            Knock(now, seat - 0.004f, new Vector3(0.002f, 0.016f, 0f), new Vector3(-3.6f, 1f, 4f));
            Knock(now, laid, new Vector3(0f, -0.006f, 0f), new Vector3(1.6f, 0f, -1f), 0.03f, 0.08f);
            if (rack) PullHandle(now, slide, shut + 0.012f);
        }

        struct BoxTimes
        {
            public float grab;
            public float pull;
            public float free;
            public float gone;
            public float back;
            public float offer;
            public float seat;
            public float pick;
            public float laid;
        }

        static BoxTimes TimesOf(bool lid)
        {
            if (lid) return new BoxTimes { grab = 0.26f, pull = 0.285f, free = 0.34f, gone = 0.41f, back = 0.455f, offer = 0.555f, seat = 0.6f, pick = 0.655f, laid = 0.73f };
            return new BoxTimes { grab = 0.1f, pull = 0.135f, free = 0.205f, gone = 0.3f, back = 0.39f, offer = 0.52f, seat = 0.58f, pick = 0.655f, laid = 0.755f };
        }

        static void PullHandle(in Moment now, int index, float start)
        {
            ReloadFrame frame = now.frame;
            WeaponPart slide = now.weapon.parts[index];
            float t = now.t;
            float touch = start + 0.035f;
            float drawn = touch + 0.035f;
            float release = drawn + 0.012f;
            float open = Smooth((t - touch) / (drawn - touch));
            if (t > release) open = 1f - Mathf.Clamp01((t - release) * now.length / 0.055f);
            frame.parts[index].shift = slide.travel * open;
            frame.right.point = slide.grip + slide.travel * (t < release ? open : 1f);
            frame.right.up = new Vector3(-0.35f, 1f, 0f);
            frame.right.weight = Ease(start - 0.02f, touch, t) * (1f - Ease(release, release + 0.05f, t));
            TurnOver(now, new Vector3(0.108f, -0.15f, 0.35f), new Vector3(-6f, -14f, 22f), Ease(start - 0.03f, touch, t));
            float strain = Window(touch, drawn, release, release + 0.01f, t);
            frame.kick += new Vector3(0f, 0.002f, -0.014f) * strain;
            frame.kickEuler += new Vector3(-3f, 3f, 0f) * strain;
            Knock(now, release, new Vector3(0f, 0f, 0.014f), new Vector3(3.5f, 0f, -1.5f), 0.03f, 0.09f);
        }

        static void Tank(in Moment now)
        {
            RifleMagazine(now);
            WeaponPart tank = MagazineOf(now.weapon, out int index);
            if (index < 0) return;
            float t = now.t;
            float loosen = Ease(0.13f, 0.18f, t) * (t < 0.45f ? 1f : 0f);
            float fasten = t >= 0.45f ? 1f - Ease(0.6f, 0.72f, t) : 0f;
            Vector3 size = tank.mesh.bounds.size;
            Vector3 spin = size.z > size.y && size.z > size.x ? Vector3.forward : size.y > size.x ? Vector3.up : Vector3.right;
            Quaternion twist = Quaternion.AngleAxis(48f * Mathf.Max(loosen, fasten), spin);
            ReloadPart pose = now.frame.parts[index];
            Vector3 arm = tank.grip - tank.pivot;
            Quaternion turned = pose.turn * twist;
            now.frame.parts[index].shift = pose.shift + pose.turn * arm - turned * arm;
            now.frame.parts[index].turn = turned;
        }

        static void Rockets(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            int tubes = 0;
            while (tubes < ReloadFrame.capacity && Find(weapon, PartKind.Round, tubes) >= 0) tubes++;
            if (tubes == 0)
            {
                RifleMagazine(now);
                return;
            }
            int loads = Mathf.Clamp(now.rounds, 1, tubes);
            int kept = tubes - loads;
            bool front = weapon.parts[Find(weapon, PartKind.Round)].travel.z > 0f;
            Vector3 rest = front ? new Vector3(0.3f, -0.135f, 0.47f) : new Vector3(0.07f, -0.13f, 0.34f);
            Vector3 euler = front ? new Vector3(-6f, -74f, -5f) : new Vector3(5f, -30f, -10f);
            float pose = Ease(0f, 0.12f, t) * (1f - Ease(0.88f, 1f, t));
            Hold(now, rest, euler, pose);
            const float first = 0.13f;
            const float last = 0.86f;
            float span = (last - first) / loads;
            Vector3 pocket = ToGun(pouch, rest, euler);
            float local = (t - first) / span;
            int current = Mathf.Clamp(Mathf.FloorToInt(local), 0, loads - 1);
            float u = Mathf.Clamp01(local - current);
            for (int i = 0; i < tubes; i++) frame.parts[Find(weapon, PartKind.Round, i)].visible = i < kept || i < kept + current;
            int index = Find(weapon, PartKind.Round, kept + current);
            WeaponPart rocket = weapon.parts[index];
            Vector3 ready = rocket.grip + rocket.travel;
            ReadOnlySpan<Stop> path = stackalloc Stop[]
            {
                new Stop(0f, pocket),
                new Stop(0.12f, pocket),
                new Stop(0.48f, ready + rocket.travel * 0.12f, 0.4f),
                new Stop(0.55f, ready, 0.6f),
                new Stop(0.78f, rocket.grip, 0f, 1.1f),
                new Stop(0.84f, rocket.grip),
                new Stop(1f, current == loads - 1 ? ready : pocket)
            };
            Vector3 point = t < last ? Along(path, u) : ready;
            frame.left.point = point;
            frame.left.up = Vector3.Lerp(Vector3.up, new Vector3(0.6f, 0.5f, 0.5f), Window(0.12f, 0.45f, 0.86f, 1f, u));
            frame.left.weight = Ease(0.01f, first, t) * (1f - Ease(last - 0.01f, 0.97f, t));
            frame.left.stow = t < first ? Ease(0.03f, first, t) : t < last ? Mathf.Max(1f - Ease(0.14f, 0.46f, u), current == loads - 1 ? 0f : Ease(0.88f, 1f, u)) : 0f;
            if (t >= first && t < last)
            {
                frame.parts[index].visible = u > 0.1f;
                if (u < 0.78f) Carry(frame, index, rocket, point, Quaternion.Slerp(Quaternion.Euler(-24f, 34f, 0f), Quaternion.identity, Ease(0.26f, 0.53f, u)), -1);
                float push = Window(0.55f, 0.74f, 0.8f, 0.96f, u);
                frame.kick += -rocket.travel.normalized * (0.008f * push);
                frame.kickEuler += new Vector3(1.5f, 1f, 0f) * push;
            }
            else frame.parts[index].visible = t >= last;
            Knock(now, first + span * (current + 0.77f), -rocket.travel.normalized * 0.01f, new Vector3(2.4f, 0f, 1f), 0.03f, 0.1f);
        }
    }
}
