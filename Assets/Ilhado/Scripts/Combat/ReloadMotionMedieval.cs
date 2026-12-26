using System;
using UnityEngine;

namespace Ilhado
{
    public static partial class ReloadMotion
    {
        const float crankFrom = 0.17f;
        const float crankTo = 0.53f;
        const float latched = 0.55f;
        const float boltSeat = 0.865f;
        const float crankTurns = 2.5f;
        const float tipReach = 0.262f;
        const float halfCharge = 0.55f;
        const float recockFrom = 0.24f;
        const float recockTo = 0.52f;
        const float pourTurn = -138f;

        public static readonly Vector3 pourFingers = new Vector3(0.6f, 0.02f, 0.8f);

        public static bool ShowsEmpty(WeaponDefinition weapon) => weapon != null && weapon.reloadStyle is ReloadStyle.Bow or ReloadStyle.Crank or ReloadStyle.Pour;

        static void Tension(WeaponDefinition weapon, ReloadFrame frame, float drawn)
        {
            int cord = Find(weapon, PartKind.Slide);
            int claw = Find(weapon, PartKind.Pump);
            if (cord < 0) return;
            float slack = 1f - drawn;
            float ahead = 0f;
            for (int i = 0; i < 2; i++)
            {
                int limb = Find(weapon, PartKind.Spinner, i);
                if (limb < 0) continue;
                Follow(frame, limb, Quaternion.Euler(0f, weapon.parts[limb].turn * slack, 0f), Vector3.zero);
                ahead = Mathf.Sin(Mathf.Abs(weapon.parts[limb].turn) * slack * Mathf.Deg2Rad) * tipReach;
            }
            float squash = Mathf.Lerp(slackCord, 1f, drawn);
            frame.parts[cord].squash = squash;
            frame.parts[cord].shift = Vector3.forward * ahead;
            if (claw >= 0) frame.parts[claw].shift = Vector3.forward * (-weapon.parts[cord].travel.z * (1f - squash) + ahead);
        }

        static void SpendCrank(WeaponDefinition weapon, ReloadFrame frame)
        {
            Tension(weapon, frame, 0f);
            int bolt = Find(weapon, PartKind.Round);
            int claw = Find(weapon, PartKind.Pump);
            if (bolt >= 0) frame.parts[bolt].visible = false;
            if (claw >= 0) frame.parts[claw].shift = Vector3.zero;
        }

        static void Crank(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            int cord = Find(weapon, PartKind.Slide);
            int bolt = Find(weapon, PartKind.Round);
            int handle = Find(weapon, PartKind.Lever);
            int claw = Find(weapon, PartKind.Pump);
            var wound = new Vector3(0.075f, -0.135f, 0.37f);
            var woundTurn = new Vector3(-17f, 12f, -26f);
            var laid = new Vector3(0.07f, -0.142f, 0.36f);
            var laidTurn = new Vector3(7f, -9f, -12f);
            Hold(now, wound, woundTurn, Ease(0f, 0.12f, t) * (1f - Ease(0.88f, 1f, t)));
            TurnOver(now, laid, laidTurn, Ease(latched + 0.01f, 0.68f, t));
            if (cord < 0 || bolt < 0 || handle < 0) return;
            float u = Mathf.Clamp01((t - crankFrom) / (crankTo - crankFrom));
            float strokes = crankTurns * 2f;
            float drawn = Mathf.Clamp01(u + Mathf.Sin(u * Mathf.PI * 2f * strokes) * 0.55f / (Mathf.PI * 2f * strokes));
            Tension(weapon, frame, drawn);
            if (claw >= 0)
            {
                float reach = Ease(0.07f, 0.15f, t);
                frame.parts[claw].shift *= reach;
            }
            WeaponPart knob = weapon.parts[handle];
            float wind = Ease(0.07f, 0.15f, t) * -180f + drawn * crankTurns * 360f;
            Quaternion spin = Quaternion.Euler(wind, 0f, 0f);
            Follow(frame, handle, spin, Vector3.zero);
            Vector3 onKnob = Around(knob, spin, knob.grip);
            WeaponPart dart = weapon.parts[bolt];
            Vector3 pocket = ToGun(pouch, laid, laidTurn);
            Vector3 point = onKnob;
            if (t >= latched)
            {
                Vector3 offer = dart.grip + dart.travel;
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(latched, onKnob),
                    new Stop(0.635f, pocket),
                    new Stop(0.67f, pocket),
                    new Stop(0.775f, offer + new Vector3(-0.012f, 0.025f, 0.01f), 0.5f),
                    new Stop(0.81f, offer),
                    new Stop(boltSeat, dart.grip, 0f, 1.2f),
                    new Stop(0.885f, dart.grip),
                    new Stop(1f, dart.grip)
                };
                point = Along(path, t);
            }
            float loading = Ease(latched, 0.64f, t);
            frame.left.point = point;
            frame.left.up = Vector3.Lerp(new Vector3(1f, 0.12f, 0.1f), new Vector3(0.55f, 0.75f, 0.3f), loading);
            frame.left.weight = Ease(0.02f, 0.15f, t) * (1f - Ease(0.885f, 0.975f, t));
            frame.left.arc = new Vector3(-0.09f, 0.02f, 0f);
            frame.left.elbow = new Vector3(-0.12f, 0.14f, 0.05f) * (Ease(0.06f, 0.16f, t) * (1f - loading));
            frame.left.stow = Window(0.565f, 0.63f, 0.675f, 0.75f, t);
            bool shown = t > 0.655f;
            frame.parts[bolt].visible = shown;
            if (shown && t < boltSeat) Carry(frame, bolt, dart, point, Quaternion.Slerp(Quaternion.Euler(-30f, -62f, 0f), Quaternion.identity, Ease(0.685f, 0.795f, t)), -1);
            float strain = Window(0.16f, 0.22f, 0.5f, 0.55f, t);
            float heave = Mathf.Sin(u * Mathf.PI * 2f * strokes);
            frame.kick += new Vector3(0.0025f * heave, 0.0035f * Mathf.Abs(heave), -0.008f * drawn) * strain;
            frame.kickEuler += new Vector3(1.6f * heave - 3f * drawn, 0.8f * heave, 2.2f * heave) * strain;
            Knock(now, 0.15f, new Vector3(0f, -0.003f, 0.008f), new Vector3(1.5f, 0f, 0f), 0.02f, 0.06f);
            Knock(now, latched, new Vector3(0f, -0.007f, 0.012f), new Vector3(4f, 0f, 1.5f), 0.025f, 0.09f);
            Knock(now, boltSeat, new Vector3(0f, -0.005f, -0.006f), new Vector3(2.4f, 0f, -1.4f), 0.03f, 0.08f);
        }

        static void MarkCrank(ref MarkList list)
        {
            list.Add(0.15f, SfxId.BoltOpen, 0.7f, 1.1f);
            for (int i = 0; i < 3; i++) list.Add(Mathf.Lerp(crankFrom, crankTo, i / crankTurns), SfxId.CrossbowLoad, 0.85f, 0.94f + 0.07f * i);
            list.Add(latched, SfxId.BoltClose, 0.95f, 0.8f);
            list.Add(boltSeat, SfxId.ShellInsert, 0.85f, 0.86f);
        }

        static void RestCharge(WeaponDefinition weapon, int ammo, ReloadFrame frame)
        {
            int charge = Find(weapon, PartKind.Magazine);
            int hammer = Find(weapon, PartKind.Lever);
            if (charge >= 0)
            {
                frame.parts[charge].visible = ammo > 0;
                frame.parts[charge].squash = ammo > 1 ? 1f : halfCharge;
            }
            if (hammer >= 0 && ammo <= 0) Follow(frame, hammer, Quaternion.Euler(weapon.parts[hammer].turn, 0f, 0f), Vector3.zero);
        }

        static void Pour(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            ReloadPace pace = now.pace;
            float t = now.clock;
            float intro = pace.intro;
            float outro = now.empty ? pace.close : pace.calm;
            float loaded = pace.Begin(now.rounds);
            float finish = loaded + outro;
            int charge = Find(weapon, PartKind.Magazine);
            int fistful = Find(weapon, PartKind.Round);
            int hammer = Find(weapon, PartKind.Lever);
            var rest = new Vector3(0.045f, -0.565f, 0.53f);
            var euler = new Vector3(-104f, -5f, 4f);
            Hold(now, rest, euler, Ease(0f, intro * 0.95f, t) * (1f - Ease(loaded + outro * 0.3f, finish, t)));
            if (charge < 0 || fistful < 0) return;
            WeaponPart grain = weapon.parts[fistful];
            Vector3 pocket = ToGun(pouch, rest, euler);
            Vector3 mouth = grain.grip;
            Vector3 offer = mouth + grain.travel;
            int round = 0;
            while (round < now.rounds - 1 && t >= pace.End(round)) round++;
            float from = pace.Begin(round);
            float seat = pace.Seat(round);
            float to = pace.End(round);
            float span = to - from;
            Vector3 start = round == 0 ? pocket : mouth + grain.travel * 0.45f;
            Vector3 point;
            if (t < from) point = pocket;
            else
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(from, start),
                    new Stop(from + span * (round == 0 ? 0.08f : 0.3f), pocket),
                    new Stop(from + span * (round == 0 ? 0.16f : 0.38f), pocket),
                    new Stop(from + span * 0.7f, offer, 0.35f),
                    new Stop(seat, mouth + grain.travel * 0.45f, 0f, 0.8f),
                    new Stop(to, mouth + grain.travel * 0.45f)
                };
                point = Along(path, t);
            }
            float grab = from + span * (round == 0 ? 0.12f : 0.34f);
            float near = Ease(from + span * 0.42f, from + span * 0.7f, t);
            float tip = Ease(from + span * 0.66f, seat - span * 0.04f, t);
            float back = round == 0 ? 0f : 1f - Ease(from + span * 0.02f, from + span * 0.24f, t);
            float away = 1f - Mathf.Max(near, back);
            Vector3 palm = Quaternion.Inverse(Quaternion.Euler(euler)) * (Quaternion.AngleAxis(pourTurn * Mathf.Max(tip, back), pourFingers) * Vector3.up);
            frame.left.point = point;
            frame.left.up = palm;
            frame.left.weight = Ease(intro * 0.1f, intro, t) * (1f - Ease(loaded, loaded + outro * 0.45f, t));
            frame.left.stow = t < intro ? Ease(intro * 0.3f, intro, t) : t < loaded ? away : 0f;
            frame.left.elbow = new Vector3(-0.04f, 0.08f, 0.06f) * (1f - away);
            bool carries = t >= grab && t < seat;
            frame.parts[fistful].visible = carries;
            Vector3 heap = Vector3.Lerp(point + palm * 0.02f, mouth + Vector3.back * 0.02f, tip * tip);
            if (carries) Carry(frame, fistful, grain, heap, Quaternion.Euler(-70f * (1f - tip), 0f, 18f * near), -1);
            int before = now.start;
            float grown = before > 0 ? before > 1 ? 1f : halfCharge : 0f;
            for (int i = 0; i < now.rounds; i++)
            {
                float next = before + i + 1 > 1 ? 1f : halfCharge;
                grown = Mathf.Lerp(grown, next, Ease(pace.Seat(i) - 0.02f, pace.Seat(i) + 0.13f, t));
                Knock(now, pace.Seat(i) / now.whole, new Vector3(0f, -0.004f, -0.012f), new Vector3(-3.4f, 0f, 1.6f), 0.03f, 0.09f);
            }
            frame.parts[charge].visible = grown > 0.01f;
            frame.parts[charge].squash = Mathf.Max(0.02f, grown);
            if (hammer < 0) return;
            float cock = now.start > 0 ? 1f : Ease(loaded + outro * 0.36f, loaded + outro * 0.62f, t);
            Follow(frame, hammer, Quaternion.Euler(weapon.parts[hammer].turn * (1f - cock), 0f, 0f), Vector3.zero);
            if (now.start > 0) return;
            float tug = Window(loaded + outro * 0.3f, loaded + outro * 0.5f, loaded + outro * 0.62f, loaded + outro * 0.85f, t);
            frame.kick += new Vector3(-0.004f, 0.004f, -0.01f) * tug;
            frame.kickEuler += new Vector3(-4f, 0f, -6f) * tug;
        }

        static void Recock(WeaponDefinition weapon, float since, bool loaded, ReloadFrame frame)
        {
            int hammer = Find(weapon, PartKind.Lever);
            if (hammer < 0 || !loaded) return;
            float down = Mathf.Clamp01(since / 0.03f) * (1f - Ease(recockFrom, recockTo - 0.1f, since));
            Follow(frame, hammer, Quaternion.Euler(weapon.parts[hammer].turn * down, 0f, 0f), Vector3.zero);
            float tug = Window(recockFrom - 0.08f, recockFrom + 0.06f, recockTo - 0.12f, recockTo + 0.06f, since);
            frame.kick += new Vector3(-0.003f, 0.003f, -0.008f) * tug;
            frame.kickEuler += new Vector3(-3f, 0f, -5f) * tug;
        }
    }
}
