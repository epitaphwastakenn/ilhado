using System;
using UnityEngine;

namespace Ilhado
{
    public static partial class ReloadMotion
    {
        ref struct MarkList
        {
            public Span<ReloadMark> marks;
            public float length;
            public int count;

            public void Add(float contact, SfxId sound, float volume = 0.85f, float pitch = 1f)
            {
                if (count >= marks.Length) return;
                marks[count++] = new ReloadMark(Mathf.Clamp(contact - LeadOf(sound) / (length * pitch), 0.004f, 0.99f), sound, volume, pitch);
            }
        }

        static float LeadOf(SfxId sound)
        {
            switch (sound)
            {
                case SfxId.MagIn:
                case SfxId.ShellInsert: return 0.11f;
                case SfxId.SlideRack: return 0.215f;
                case SfxId.CylinderClose: return 0.096f;
                case SfxId.CoverOpen: return 0.255f;
                case SfxId.CoverClose: return 0.08f;
                case SfxId.RocketLoad: return 0.335f;
                case SfxId.BeltPull: return 0.3f;
                case SfxId.GunFoley: return 0.1f;
                case SfxId.BoltOpen: return 0.2f;
                case SfxId.BoltClose: return 0.115f;
                default: return 0.01f;
            }
        }

        public static int Marks(WeaponDefinition weapon, float length, int rounds, bool empty, Span<ReloadMark> marks)
        {
            if (weapon == null || weapon.reloadStyle == ReloadStyle.None) return 0;
            var list = new MarkList { marks = marks, length = Mathf.Max(0.2f, length) };
            list.Add(0.16f / list.length, SfxId.GunFoley, 0.9f);
            switch (weapon.reloadStyle)
            {
                case ReloadStyle.Cylinder:
                    if (Find(weapon, PartKind.Cylinder) >= 0) MarkCylinder(ref list);
                    else MarkPistol(empty, ref list);
                    break;
                case ReloadStyle.Break:
                    MarkBreak(weapon, rounds, ref list);
                    break;
                case ReloadStyle.Shells:
                    MarkShells(weapon, rounds, empty, ref list);
                    break;
                case ReloadStyle.TopLoad:
                    if (LoadsClip(weapon)) MarkClip(empty, ref list);
                    else MarkHandLoad(rounds, ref list);
                    break;
                case ReloadStyle.Bow:
                    MarkBow(ref list);
                    break;
                case ReloadStyle.Belt:
                    MarkBelt(weapon, empty, ref list);
                    break;
                case ReloadStyle.Rockets:
                    MarkRockets(weapon, rounds, ref list);
                    break;
                default:
                    if (weapon.weaponClass == WeaponClass.Pistol) MarkPistol(empty, ref list);
                    else MarkRifle(weapon, empty, ref list);
                    break;
            }
            list.Add(0.93f, SfxId.GunFoley, 0.75f, 0.94f);
            return list.count;
        }

        static void MarkRifle(WeaponDefinition weapon, bool empty, ref MarkList list)
        {
            Rack rack = empty ? RackOf(weapon) : Rack.None;
            float k = Squeeze(rack);
            float start = 0.73f * k;
            list.Add(0.18f * k, SfxId.MagOut);
            list.Add(0.665f * k, SfxId.MagIn, 0.95f);
            switch (rack)
            {
                case Rack.Tap:
                    list.Add(start + 0.1f + 0.045f / list.length, SfxId.BoltClose, 0.85f, 1.08f);
                    break;
                case Rack.Action:
                    float from = start + 0.02f;
                    float span = 0.97f - from;
                    list.Add(from + span * BoltMotion.opened, SfxId.BoltOpen);
                    list.Add(from + span * BoltMotion.closed, SfxId.BoltClose);
                    break;
                case Rack.Left:
                case Rack.Right:
                    list.Add(TouchOf(rack, start) + 0.105f + 0.05f / list.length, SfxId.SlideRack, 0.9f);
                    break;
            }
        }

        static void MarkPistol(bool empty, ref MarkList list)
        {
            list.Add(0.118f, SfxId.MagOut, 0.8f, 1.08f);
            list.Add(0.6f, SfxId.MagIn, 0.9f, 1.08f);
            if (empty) list.Add(0.74f + 0.04f / list.length, SfxId.BoltClose, 0.8f, 1.15f);
        }

        static void MarkCylinder(ref MarkList list)
        {
            list.Add(0.1f, SfxId.CylinderOpen, 0.85f);
            list.Add(0.262f + 0.2f / list.length, SfxId.ShellBrass, 0.75f, 0.95f);
            list.Add(0.62f, SfxId.ShellInsert, 0.9f, 0.92f);
            list.Add(0.79f, SfxId.CylinderClose, 0.95f);
        }

        static void MarkBreak(WeaponDefinition weapon, int rounds, ref MarkList list)
        {
            int loads = Mathf.Clamp(rounds, 1, Find(weapon, PartKind.Round, 1) >= 0 ? 2 : 1);
            list.Add(0.105f, SfxId.CylinderOpen, 0.9f, 0.82f);
            list.Add(0.2f + 0.42f / list.length, SfxId.ShellHull, 0.7f);
            for (int i = 0; i < loads; i++) list.Add(BreechPush(loads, i), SfxId.ShellInsert, 0.9f);
            list.Add(0.8f, SfxId.CylinderClose, 1f, 0.8f);
        }

        static void MarkShells(WeaponDefinition weapon, int rounds, bool empty, ref MarkList list)
        {
            ShellPlan plan = PlanShells(rounds, empty, weapon.magazineSize);
            for (int i = 0; i < plan.loads; i++) list.Add(BeatOf(plan, list.length, 0f, 0f, i).deep, SfxId.ShellInsert, 0.85f, 1f + 0.02f * (i % 3));
            if (plan.works) list.Add(plan.rack + (plan.end - plan.rack) * 0.46f, SfxId.BoltCycle);
        }

        static void MarkHandLoad(int rounds, ref MarkList list)
        {
            ShellPlan plan = PlanTop(rounds);
            list.Add(plan.first * 0.92f, SfxId.BoltOpen);
            for (int i = 0; i < plan.loads; i++) list.Add(BeatOf(plan, list.length, knobBeat, 0f, i).deep, SfxId.ShellInsert, 0.8f, 1.08f);
            list.Add(Mathf.Lerp(plan.rack, plan.end, 0.4f), SfxId.BoltClose);
        }

        static void MarkClip(bool empty, ref MarkList list)
        {
            if (!empty) list.Add(0.205f, SfxId.BoltOpen, 0.8f);
            list.Add(0.485f, SfxId.ShellInsert, 0.75f, 1.12f);
            list.Add(0.645f, SfxId.MagIn, 0.85f, 1.1f);
            list.Add(0.82f + 0.05f / list.length, SfxId.BoltClose, 0.9f);
        }

        static void MarkBow(ref MarkList list)
        {
            list.Add(0.37f, SfxId.BoltClose, 0.8f, 0.9f);
            list.Add(0.76f, SfxId.ShellInsert, 0.8f, 1.1f);
        }

        static void MarkBelt(WeaponDefinition weapon, bool empty, ref MarkList list)
        {
            bool rack = empty && Find(weapon, PartKind.Slide) >= 0;
            bool lid = Find(weapon, PartKind.Cover) >= 0;
            float k = rack ? 0.86f : 1f;
            BoxTimes times = TimesOf(lid);
            if (lid) list.Add(0.2f * k, SfxId.CoverOpen, 0.9f);
            list.Add(times.pull * k, SfxId.MagOut, 0.9f, 0.85f);
            list.Add(times.seat * k, SfxId.MagIn, 1f, 0.85f);
            if (Find(weapon, PartKind.Belt) >= 0) list.Add(times.laid * k, SfxId.BeltPull, 0.95f);
            if (lid) list.Add(0.85f * k, SfxId.CoverClose, 1f);
            if (rack) list.Add(0.85f * k + 0.094f + 0.05f / list.length, SfxId.SlideRack, 0.9f, 0.88f);
        }

        static void MarkRockets(WeaponDefinition weapon, int rounds, ref MarkList list)
        {
            int tubes = 0;
            while (tubes < ReloadFrame.capacity && Find(weapon, PartKind.Round, tubes) >= 0) tubes++;
            int loads = Mathf.Clamp(rounds, 1, Mathf.Max(1, tubes));
            float span = (0.86f - 0.13f) / loads;
            for (int i = 0; i < loads; i++) list.Add(0.13f + span * (i + 0.78f), SfxId.RocketLoad, 1f, 0.97f + 0.03f * i);
        }
    }
}
