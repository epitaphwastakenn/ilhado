using System;
using UnityEngine;

namespace Ilhado
{
    public static partial class ReloadMotion
    {
        static void Follow(ReloadFrame frame, int index, Quaternion turn, Vector3 local)
        {
            if (index < 0) return;
            frame.parts[index].turn = turn;
            frame.parts[index].shift = turn * local;
        }

        static Vector3 Around(in WeaponPart part, Quaternion turn, Vector3 point) => part.pivot + turn * (point - part.pivot);

        static Vector3 Gravity(Vector3 euler) => Quaternion.Inverse(Quaternion.Euler(euler)) * Vector3.down;

        static void Tumble(ReloadFrame frame, int index, Quaternion turn, Vector3 leave, Vector3 fall, float seconds, float spin)
        {
            if (index < 0) return;
            float slide = Mathf.Clamp01(seconds / 0.09f);
            float free = Mathf.Max(0f, seconds - 0.07f);
            frame.parts[index].turn = Quaternion.Euler(spin * free * 260f, spin * free * 90f, 0f) * turn;
            frame.parts[index].shift = turn * leave * slide + turn * leave.normalized * (free * 0.25f) + fall * (4.9f * free * free);
            frame.parts[index].visible = free < 0.34f;
        }

        static readonly Vector3 pinch = new Vector3(-0.053f, -0.024f, -0.026f);
        static readonly Vector3 pumpPinch = new Vector3(0f, -0.02f, 0f);
        static readonly Vector3 leverPinch = new Vector3(0.025f, -0.011f, -0.031f);
        static readonly Vector3 topPinch = new Vector3(0.038f, 0f, -0.012f);

        static WeaponPart Pinched(in WeaponPart shell, Vector3 offset)
        {
            WeaponPart seen = shell;
            seen.grip = shell.grip + offset;
            return seen;
        }

        static void Cylinder(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            int drum = Find(weapon, PartKind.Cylinder);
            if (drum < 0)
            {
                PistolMagazine(now);
                return;
            }
            float t = now.clock;
            ReloadPace pace = now.pace;
            float intro = pace.intro;
            float loaded = pace.Begin(now.rounds);
            float shutting = loaded + pace.close * 0.14f;
            float shut = loaded + pace.close * 0.52f;
            WeaponPart part = weapon.parts[drum];
            int single = -1;
            for (int i = 0; i < ReloadFrame.capacity && single < 0; i++)
            {
                int found = Find(weapon, PartKind.Round, i);
                if (found >= 0 && weapon.parts[found].loose) single = found;
            }
            int chambers = 0;
            for (int found = Find(weapon, PartKind.Round); found >= 0 && !weapon.parts[found].loose; found = Find(weapon, PartKind.Round, chambers)) chambers++;
            var rest = new Vector3(0.062f, -0.052f, 0.4f);
            var show = new Vector3(7f, 4f, -10f);
            var dump = new Vector3(-58f, -20f, -10f);
            float tip = Window(intro * 0.38f, intro * 0.54f, intro * 0.72f, intro, t);
            Hold(now, rest + new Vector3(0.004f, 0.02f, -0.01f) * tip, Vector3.Lerp(show, dump, tip), Ease(0f, intro * 0.3f, t) * (1f - Ease(shutting, loaded + pace.close, t)));
            float closing = Mathf.Clamp01((t - shutting) / (shut - shutting));
            float open = Smooth((t - intro * 0.2f) / (intro * 0.2f)) * (1f - closing * closing);
            Quaternion swing = Quaternion.Euler(0f, 0f, part.turn * open);
            Follow(frame, drum, swing, Vector3.zero);
            Vector3 fall = Gravity(dump);
            float dumped = intro * 0.58f;
            for (int i = 0; i < chambers; i++)
            {
                int chamber = Find(weapon, PartKind.Round, i);
                Follow(frame, chamber, swing, Vector3.zero);
                if (i < now.start || t < dumped) continue;
                bool filled = t >= shut;
                for (int round = 0; round < now.rounds && !filled; round++) filled = (now.start + round) % chambers == i && t >= pace.Seat(round);
                if (filled) continue;
                Tumble(frame, chamber, swing, new Vector3(0f, 0f, -0.036f), fall, (t - dumped) * now.scale - 0.012f * (i % 3), i % 2 == 0 ? 1f : -0.7f);
            }
            Vector3 hold = Around(part, swing, part.grip);
            Vector3 rod = Around(part, swing, part.travel);
            Vector3 pocket = ToGun(pouch, rest, show);
            Vector3 point = hold;
            Vector3 up = Vector3.up;
            float stow = 0f;
            if (t < intro || single < 0 || chambers == 0)
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(0f, hold),
                    new Stop(intro * 0.4f, hold),
                    new Stop(intro * 0.53f, rod + swing * new Vector3(0f, 0f, 0.035f), 0.3f),
                    new Stop(dumped, rod, 0f, 1.6f),
                    new Stop(intro * 0.64f, rod),
                    new Stop(intro, pocket)
                };
                point = Along(path, t);
                up = Vector3.Lerp(new Vector3(0.2f, 1f, 0f), new Vector3(0f, 0.6f, 1f), Window(intro * 0.4f, intro * 0.54f, intro * 0.66f, intro * 0.9f, t));
                stow = Ease(intro * 0.72f, intro, t);
            }
            else
            {
                RoundBeat beat = BeatAt(now, 0.13f);
                WeaponPart shell = weapon.parts[single];
                Vector3 palm = Quaternion.Inverse(swing) * pinch;
                WeaponPart seen = Chambered(now, part, shell, swing, beat.index, chambers);
                Vector3 origin = beat.first ? pocket : Chambered(now, part, shell, swing, beat.index - 1, chambers).grip;
                point = Feed(beat, seen, origin, pocket, t);
                float away = Away(beat, t);
                up = Vector3.Lerp(new Vector3(0.5f, 0.85f, 0.1f), Vector3.up, away);
                stow = away;
                if (t < beat.seat && ShowsRound(beat, t))
                {
                    Quaternion turn = beat.fresh ? Quaternion.Slerp(Quaternion.Euler(-40f, 24f, 0f) * swing, swing, Ease(Mathf.Lerp(beat.start, beat.ready, 0.6f), beat.ready, t)) : swing;
                    Vector3 slide = beat.fresh ? Vector3.zero : seen.travel.normalized * (0.03f * (1f - Ease(beat.start, Mathf.Lerp(beat.start, beat.ready, 0.8f), t)));
                    frame.parts[single].visible = true;
                    Haul(frame, single, shell, shell.grip + palm, point - slide, turn, -1);
                }
                if (t >= loaded)
                {
                    Vector3 shove = Around(part, swing, part.grip + new Vector3(-0.006f, 0f, 0f));
                    float reach = Ease(loaded, shutting, t);
                    point = Vector3.Lerp(seen.grip, shove, reach);
                    up = Vector3.Lerp(new Vector3(0.5f, 0.85f, 0.1f), Vector3.up, reach);
                }
                float push = Pressing(beat, t);
                frame.kick += new Vector3(0f, -0.001f, 0.005f) * push;
                frame.kickEuler += new Vector3(1.4f, 0f, 0.8f) * push;
            }
            frame.left.point = point;
            frame.left.up = up;
            frame.left.weight = Ease(0f, intro * 0.2f, t) * (1f - Ease(shut, loaded + pace.close * 0.92f, t));
            frame.left.stow = stow;
            Knock(now, now.At(intro * 0.24f), new Vector3(-0.003f, 0f, 0f), new Vector3(0f, -2f, 5f));
            Knock(now, now.At(dumped - 0.02f), new Vector3(0f, -0.008f, -0.01f), new Vector3(4f, 0f, 0f), 0.03f, 0.08f);
            Knock(now, now.At(shut), new Vector3(0.012f, 0.004f, 0f), new Vector3(-3f, 5f, -9f), 0.03f, 0.1f);
        }

        static WeaponPart Chambered(in Moment now, in WeaponPart drum, in WeaponPart shell, Quaternion swing, int round, int chambers)
        {
            Vector3 first = now.weapon.parts[Find(now.weapon, PartKind.Round)].mesh.bounds.center;
            Vector3 slot = now.weapon.parts[Find(now.weapon, PartKind.Round, (now.start + round) % chambers)].mesh.bounds.center - first;
            slot.z = 0f;
            WeaponPart seen = shell;
            seen.grip = Around(drum, swing, shell.grip + slot) + pinch;
            seen.travel = swing * shell.travel;
            return seen;
        }

        static void Haul(ReloadFrame frame, int index, in WeaponPart part, Vector3 palm, Vector3 hand, Quaternion turn, int side)
        {
            frame.parts[index].turn = turn;
            frame.parts[index].shift = hand - part.pivot - turn * (palm - part.pivot);
            frame.parts[index].hand = side;
        }

        static void Break(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            int barrels = Find(weapon, PartKind.Barrels);
            if (barrels < 0)
            {
                RifleMagazine(now);
                return;
            }
            float t = now.clock;
            ReloadPace pace = now.pace;
            float intro = pace.intro;
            float loaded = pace.Begin(now.rounds);
            float shutting = loaded + pace.close * 0.16f;
            float shut = loaded + pace.close * 0.5f;
            float opened = intro * 0.56f;
            WeaponPart part = weapon.parts[barrels];
            int shells = 0;
            while (shells < 2 && Find(weapon, PartKind.Round, shells) >= 0) shells++;
            var rest = new Vector3(0.094f, -0.11f, 0.36f);
            var euler = new Vector3(-3f, -19f, -21f);
            Hold(now, rest, euler, Ease(0f, intro * 0.55f, t) * (1f - Ease(shut, loaded + pace.close, t)));
            float open = Mathf.Clamp01((t - intro * 0.22f) / (opened - intro * 0.22f));
            open = open * open * (1f + 1.4f * (1f - open));
            float settle = Knock((t - opened) * now.scale, 0.02f, 0.07f) * 0.05f;
            float close = Mathf.Clamp01((t - shutting) / (shut - shutting));
            Quaternion bend = Quaternion.Euler(part.turn * (open + settle) * (1f - close * close * close), 0f, 0f);
            Follow(frame, barrels, bend, Vector3.zero);
            Vector3 onForend = Around(part, bend, Forend(weapon));
            Vector3 fall = Gravity(euler);
            Vector3 pocket = ToGun(pouch, rest, euler);
            float thrownAt = opened + intro * 0.03f;
            for (int i = 0; i < shells; i++)
            {
                int index = Find(weapon, PartKind.Round, i);
                Follow(frame, index, bend, Vector3.zero);
                frame.parts[index].visible = t > intro * 0.22f && t < shut;
                if (i < now.start || t < thrownAt) continue;
                bool filled = false;
                for (int round = 0; round < now.rounds && !filled; round++) filled = (now.start + round) % shells == i && t >= pace.Seat(round);
                if (filled) continue;
                float thrown = (t - thrownAt) * now.scale - i * 0.03f;
                if (thrown <= 0f) continue;
                float free = Mathf.Max(0f, thrown - 0.05f);
                frame.parts[index].shift = bend * Vector3.back * (Mathf.Min(thrown, 0.05f) * 1.5f + free * 0.32f) + Vector3.up * (free * 0.95f) + new Vector3((0.34f + 0.26f * i) * free, 0f, 0f) + fall * (4.9f * free * free);
                frame.parts[index].turn = Quaternion.Euler(-free * 520f, free * 160f, 0f) * bend;
                frame.parts[index].visible = free < 0.4f && t < shut;
            }
            Vector3 point = Vector3.Lerp(onForend, pocket, Ease(intro * 0.64f, intro, t));
            Vector3 up = bend * cradle;
            float stow = Ease(intro * 0.64f, intro, t);
            if (t >= intro && shells > 0)
            {
                RoundBeat beat = BeatAt(now, 0.16f);
                int index = Find(weapon, PartKind.Round, (now.start + beat.index) % shells);
                WeaponPart shell = weapon.parts[index];
                WeaponPart seen = Breech(part, shell, bend);
                Vector3 origin = beat.first ? pocket : Breech(part, weapon.parts[Find(weapon, PartKind.Round, (now.start + beat.index - 1) % shells)], bend).grip;
                float away = Away(beat, t);
                point = Feed(beat, seen, origin, pocket, t);
                up = Vector3.Lerp(bend * new Vector3(0.62f, 0.8f, 0.06f), bend * cradle, away);
                stow = away;
                if (t < beat.seat)
                {
                    frame.parts[index].visible = ShowsRound(beat, t);
                    if (frame.parts[index].visible)
                    {
                        Quaternion turn = Quaternion.Slerp(Quaternion.Euler(-104f, 8f, 0f) * bend, bend, Ease(Mathf.Lerp(beat.start, beat.ready, 0.55f), beat.ready, t));
                        Haul(frame, index, shell, shell.grip, point, turn, -1);
                    }
                }
                else if (t >= loaded)
                {
                    float back = Ease(loaded, loaded + pace.close * 0.34f, t);
                    point = Vector3.Lerp(seen.grip, onForend, back) + new Vector3(-0.05f, -0.01f, 0f) * (4f * back * (1f - back));
                    up = Vector3.Lerp(bend * new Vector3(0.62f, 0.8f, 0.06f), bend * cradle, back);
                }
                Knock(now, now.At(beat.seat), new Vector3(0f, -0.003f, 0.005f), new Vector3(2f, 0f, 0f), 0.03f, 0.07f);
            }
            frame.left.point = point;
            frame.left.up = up;
            frame.left.weight = Ease(intro * 0.18f, intro * 0.4f, t) * (1f - Ease(shut, loaded + pace.close * 0.92f, t));
            frame.left.elbow = new Vector3(-0.2f, 0.13f, 0.04f) * Window(intro, intro + 0.16f, loaded, loaded + pace.close * 0.34f, t);
            frame.left.stow = stow;
            Knock(now, now.At(opened), new Vector3(0f, -0.01f, 0f), new Vector3(4f, 0f, 0f), 0.03f, 0.1f);
            Knock(now, now.At(shut - 0.02f), new Vector3(0f, 0.014f, -0.004f), new Vector3(-6f, 0f, 2f), 0.03f, 0.1f);
        }

        static WeaponPart Breech(in WeaponPart barrels, in WeaponPart shell, Quaternion bend)
        {
            WeaponPart seen = shell;
            seen.grip = Around(barrels, bend, shell.grip);
            seen.travel = bend * shell.travel * 0.9f;
            return seen;
        }

        struct RoundBeat
        {
            public int index;
            public bool first;
            public bool fresh;
            public bool more;
            public float start;
            public float ready;
            public float seat;
            public float end;
        }

        static RoundBeat BeatAt(in Moment now, float longest)
        {
            ReloadPace pace = now.pace;
            int index = 0;
            while (index < now.rounds - 1 && now.clock >= pace.End(index)) index++;
            float start = pace.Begin(index);
            float seat = pace.Seat(index);
            return new RoundBeat
            {
                index = index,
                first = index == 0,
                fresh = index % pace.palm == 0,
                more = index < now.rounds - 1 && (index + 1) % pace.palm != 0,
                start = start,
                ready = seat - Mathf.Min(longest, (seat - start) * 0.34f),
                seat = seat,
                end = pace.End(index)
            };
        }

        static float Away(in RoundBeat beat, float t)
        {
            if (!beat.fresh || t >= beat.ready) return 0f;
            float fetch = beat.ready - beat.start;
            float back = 1f - Ease(beat.start + fetch * (beat.first ? 0.12f : 0.46f), beat.ready, t);
            return beat.first ? back : back * Ease(beat.start, beat.start + fetch * 0.38f, t);
        }

        static float Pressing(in RoundBeat beat, float t)
        {
            float press = Ease(beat.ready, beat.seat, t);
            if (!beat.more) return press * (1f - Ease(beat.end - 0.02f, beat.end + 0.05f, t));
            return beat.fresh ? press : Mathf.Max(press, 1f - Ease(beat.start, beat.ready, t));
        }

        static bool ShowsRound(in RoundBeat beat, float t) => t > beat.start + (beat.ready - beat.start) * (!beat.fresh ? 0.2f : beat.first ? 0.06f : 0.44f);

        static Vector3 Feed(in RoundBeat beat, in WeaponPart shell, Vector3 origin, Vector3 pocket, float t)
        {
            Vector3 ready = shell.grip + shell.travel;
            float fetch = beat.ready - beat.start;
            if (!beat.fresh)
            {
                ReadOnlySpan<Stop> again = stackalloc Stop[]
                {
                    new Stop(beat.start, origin),
                    new Stop(beat.ready, ready + shell.travel * 0.3f),
                    new Stop(beat.seat, shell.grip, 0f, 1.1f),
                    new Stop(beat.end, shell.grip)
                };
                return Along(again, t);
            }
            if (beat.first)
            {
                ReadOnlySpan<Stop> opening = stackalloc Stop[]
                {
                    new Stop(beat.start, origin),
                    new Stop(beat.start + fetch * 0.1f, pocket),
                    new Stop(beat.ready - fetch * 0.14f, ready + shell.travel * 0.25f, 0.4f),
                    new Stop(beat.ready, ready, 0.5f),
                    new Stop(beat.seat, shell.grip, 0f, 1.1f),
                    new Stop(beat.end, shell.grip)
                };
                return Along(opening, t);
            }
            ReadOnlySpan<Stop> path = stackalloc Stop[]
            {
                new Stop(beat.start, origin),
                new Stop(beat.start + fetch * 0.12f, origin + shell.travel * 0.4f, 0.8f),
                new Stop(beat.start + fetch * 0.42f, pocket),
                new Stop(beat.start + fetch * 0.48f, pocket),
                new Stop(beat.ready - fetch * 0.1f, ready + shell.travel * 0.25f, 0.4f),
                new Stop(beat.ready, ready, 0.5f),
                new Stop(beat.seat, shell.grip, 0f, 1.1f),
                new Stop(beat.end, shell.grip)
            };
            return Along(path, t);
        }

        static void CarryRound(ReloadFrame frame, int round, in WeaponPart shell, in RoundBeat beat, Vector3 point, Quaternion tilted, Quaternion aligned, int side, float t)
        {
            bool carried = t < beat.seat && ShowsRound(beat, t);
            frame.parts[round].visible = carried;
            if (!carried) return;
            Quaternion turn = beat.fresh ? Quaternion.Slerp(tilted, aligned, Ease(Mathf.Lerp(beat.start, beat.ready, 0.6f), beat.ready, t)) : aligned;
            turn = Quaternion.Slerp(turn, Quaternion.identity, Ease(beat.ready, beat.seat, t));
            if (!beat.fresh) point += shell.travel.normalized * (0.045f * (1f - Ease(beat.start, Mathf.Lerp(beat.start, beat.ready, 0.8f), t)));
            Carry(frame, round, shell, point, turn, side);
        }

        static void Shells(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.clock;
            ReloadPace pace = now.pace;
            float intro = pace.intro;
            float loaded = pace.Begin(now.rounds);
            bool works = now.empty;
            float outro = works ? pace.close : pace.calm;
            float finish = loaded + outro;
            int round = Find(weapon, PartKind.Round);
            int pump = Find(weapon, PartKind.Pump);
            int lever = Find(weapon, PartKind.Lever);
            int gate = Find(weapon, PartKind.Cover);
            int bolt = Find(weapon, PartKind.Bolt);
            bool below = lever < 0;
            var rest = below ? new Vector3(0.106f, -0.062f, 0.36f) : new Vector3(0.026f, -0.118f, 0.42f);
            var euler = below ? new Vector3(-12f, -22f, -50f) : new Vector3(-8f, 26f, 30f);
            Hold(now, rest, euler, Ease(0f, intro, t) * (1f - Ease(works ? loaded + outro * 0.58f : loaded, finish, t)));
            if (round < 0) return;
            WeaponPart shell = Pinched(weapon.parts[round], below ? pumpPinch : leverPinch);
            Vector3 pocket = ToGun(below ? nearPouch : belt, rest, euler);
            RoundBeat beat = BeatAt(now, 0.14f);
            Vector3 point = Feed(beat, shell, beat.first ? pocket : shell.grip, pocket, t);
            float away = t < intro ? 1f : Away(beat, t);
            float leave = loaded + outro * (works ? 0.2f : 0.8f);
            var hand = new ReloadHand { point = point };
            hand.up = below ? Vector3.Lerp(new Vector3(0.25f, 0.8f, 0.5f), new Vector3(0.2f, 1f, 0.3f), away) : Vector3.Lerp(new Vector3(-0.75f, 0.6f, 0.25f), new Vector3(-0.3f, 1f, 0f), away);
            hand.weight = Ease(intro * 0.15f, intro, t) * (1f - Ease(loaded, leave, t));
            hand.stow = t < intro ? Ease(intro * 0.3f, intro, t) : away;
            if (!below) hand.elbow = new Vector3(0.16f, 0.09f, 0.04f) * (1f - away);
            if (below) frame.left = hand;
            else frame.right = hand;
            CarryRound(frame, round, shell, beat, point, Quaternion.Euler(-26f, below ? 24f : -34f, 0f), Quaternion.Euler(below ? -16f : 0f, 0f, 0f), below ? -1 : 1, t);
            float push = Pressing(beat, t);
            if (gate >= 0) frame.parts[gate].turn = Quaternion.Euler(0f, weapon.parts[gate].turn * Mathf.Clamp01(push * 1.6f), 0f);
            frame.kick += (below ? new Vector3(0.003f, 0.007f, 0.006f) : new Vector3(0.007f, 0f, 0.004f)) * push;
            frame.kickEuler += (below ? new Vector3(-1.5f, 1f, 3f) : new Vector3(0f, 2.4f, -1.5f)) * push;
            if (!works) return;
            float from = loaded + outro * 0.24f;
            float half = loaded + outro * 0.42f;
            float done = loaded + outro * 0.66f;
            float back = Mathf.Clamp01((t - from) / (half - from));
            float forth = Mathf.Clamp01((t - half - outro * 0.02f) / (done - half - outro * 0.02f));
            float amount = Smooth(back) * (1f - forth * forth);
            if (below)
            {
                TurnOver(now, new Vector3(0.112f, -0.13f, 0.35f), new Vector3(-9f, -12f, -14f), Ease(loaded, from, t));
                if (pump >= 0) frame.parts[pump].shift = weapon.parts[pump].travel * amount;
                if (bolt >= 0) frame.parts[bolt].squash = Mathf.Lerp(1f, OpenBolt(weapon.parts[bolt]), amount);
                if (t > loaded && pump >= 0)
                {
                    float settle = Ease(loaded, from, t);
                    frame.left.point = Vector3.Lerp(shell.grip, Forend(weapon), settle) + weapon.parts[pump].travel * amount;
                    frame.left.up = Vector3.Lerp(new Vector3(0.25f, 0.8f, 0.5f), cradle, settle);
                    frame.left.weight = 1f - Ease(done, Mathf.Lerp(done, finish, 0.7f), t);
                }
            }
            else
            {
                Quaternion throwing = Quaternion.Euler(weapon.parts[lever].turn * amount, 0f, 0f);
                Follow(frame, lever, throwing, Vector3.zero);
                TurnOver(now, new Vector3(0.118f, -0.125f, 0.35f), new Vector3(-12f, -10f, -10f), Ease(loaded, from, t));
                if (t >= leave)
                {
                    frame.right.point = Around(weapon.parts[lever], throwing, Vector3.zero);
                    frame.right.up = throwing * new Vector3(0f, 1f, -0.28f);
                    frame.right.weight = Window(leave, from, done, done + outro * 0.1f, t);
                }
            }
            float strain = Window(from, half, half + 0.01f, done, t);
            frame.kick += new Vector3(0f, -0.004f, -0.012f) * strain;
            frame.kickEuler += new Vector3(below ? -2f : -6f, 0f, 0f) * strain;
            Knock(now, now.At(half), new Vector3(0f, 0f, -0.007f), new Vector3(-2f, 0f, 1f), 0.03f, 0.07f);
            Knock(now, now.At(done), new Vector3(0f, 0.004f, 0.012f), new Vector3(3f, 0f, -1.5f), 0.03f, 0.09f);
        }

        static void TopLoad(in Moment now)
        {
            if (LoadsClip(now.weapon)) ClipLoad(now);
            else HandLoad(now);
        }

        static void HandLoad(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.clock;
            ReloadPace pace = now.pace;
            float intro = pace.intro;
            float loaded = pace.Begin(now.rounds);
            float finish = loaded + pace.close;
            int round = Find(weapon, PartKind.Round);
            var rest = new Vector3(0.012f, -0.142f, 0.43f);
            var euler = new Vector3(-9f, 27f, 34f);
            Hold(now, rest, euler, Ease(0f, intro * 0.5f, t) * (1f - Ease(loaded + pace.close * 0.55f, finish, t)));
            float openEnd = intro * 0.92f;
            if (t < openEnd) frame.bolt = Mathf.Lerp(0f, BoltMotion.opened, Mathf.InverseLerp(intro * 0.1f, openEnd, t));
            else if (t < loaded) frame.bolt = BoltMotion.opened + 0.02f;
            else frame.bolt = Mathf.Lerp(BoltMotion.pushed, 1f, Mathf.InverseLerp(loaded + pace.close * 0.08f, finish, t));
            if (round < 0 || t < openEnd) return;
            WeaponPart shell = Pinched(weapon.parts[round], topPinch);
            Vector3 knob = BoltMotion.Knob(weapon, BoltMotion.opened) + new Vector3(0f, -0.055f, -0.03f);
            Vector3 pocket = ToGun(belt, rest, euler);
            RoundBeat beat = BeatAt(now, 0.14f);
            bool opening = beat.first;
            beat.first = false;
            float away = Away(beat, t);
            float near = opening ? Ease(Mathf.Lerp(beat.start, beat.ready, 0.48f), beat.ready, t) : 1f - away;
            float letGo = loaded + pace.close * 0.16f;
            frame.right.point = Feed(beat, shell, opening ? knob : shell.grip, pocket, t);
            frame.right.up = Vector3.Lerp(new Vector3(-0.4f, 1f, 0f), new Vector3(-1f, 0.5f, 0.1f), near);
            frame.right.weight = Ease(openEnd, intro, t) * (1f - Ease(loaded, letGo, t));
            frame.right.elbow = new Vector3(0.2f, 0.12f, 0.06f) * near;
            CarryRound(frame, round, shell, beat, frame.right.point, Quaternion.Euler(-10f, -30f, 0f), Quaternion.identity, 1, t);
            float push = Pressing(beat, t);
            frame.kick += new Vector3(-0.002f, -0.006f, 0f) * push;
            frame.kickEuler += new Vector3(1.2f, 0f, 2f) * push;
        }

        public static bool LoadsClip(WeaponDefinition weapon) => Find(weapon, PartKind.Magazine) >= 0 && Find(weapon, PartKind.Round) >= 0 && Find(weapon, PartKind.Slide) >= 0;

        static void ClipLoad(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            int strip = Find(weapon, PartKind.Magazine);
            int column = Find(weapon, PartKind.Round);
            int slide = Find(weapon, PartKind.Slide);
            WeaponPart clip = weapon.parts[strip];
            WeaponPart stack = weapon.parts[column];
            WeaponPart action = weapon.parts[slide];
            var rest = new Vector3(0.03f, -0.138f, 0.4f);
            var euler = new Vector3(-7f, 17f, 24f);
            float pose = Ease(0f, 0.14f, t) * (1f - Ease(0.86f, 1f, t));
            Hold(now, rest, euler, pose);
            const float shut = 0.82f;
            float back = now.empty ? 1f : Smooth((t - 0.13f) / 0.075f);
            float forward = Mathf.Clamp01(now.Since(shut) / 0.05f);
            frame.parts[slide].shift = action.travel * (back * (1f - forward));
            Vector3 pocket = ToGun(belt, rest, euler);
            Vector3 side = clip.grip;
            Vector3 top = stack.grip;
            Vector3 pressed = top + stack.travel * 0.62f;
            Vector3 handle = action.grip + action.travel;
            Vector3 open = now.empty ? pocket : handle;
            ReadOnlySpan<Stop> path = stackalloc Stop[]
            {
                new Stop(0.2f, open),
                new Stop(now.empty ? 0.25f : 0.29f, pocket),
                new Stop(0.415f, side + clip.travel + new Vector3(0.014f, 0.012f, 0f), 0.35f),
                new Stop(0.45f, side + clip.travel * 0.5f, 0.5f),
                new Stop(0.485f, side, 0f, 1.3f),
                new Stop(0.5f, side),
                new Stop(0.55f, top, 0.2f),
                new Stop(0.645f, pressed, 0f, 0.6f),
                new Stop(0.675f, pressed),
                new Stop(0.725f, side + new Vector3(0f, 0.014f, 0f), 0.3f),
                new Stop(0.765f, side + new Vector3(0.05f, 0.07f, -0.02f), 0.5f),
                new Stop(0.86f, pocket)
            };
            Vector3 point = t < 0.2f ? now.empty ? pocket : action.grip + action.travel * back : Along(path, t);
            frame.right.point = point;
            frame.right.up = Vector3.Lerp(Vector3.Lerp(new Vector3(-0.3f, 1f, 0f), new Vector3(-0.75f, 0.35f, 0.2f), Window(0.29f, 0.41f, 0.5f, 0.55f, t)), new Vector3(-0.8f, 0.4f, 0f), Ease(0.68f, 0.73f, t));
            frame.right.weight = Ease(0.02f, 0.125f, t) * (1f - Ease(0.8f, 0.94f, t));
            frame.right.elbow = new Vector3(0.24f, 0.21f, 0.13f) * Window(0.3f, 0.43f, 0.74f, 0.84f, t);
            Quaternion turn = Quaternion.Slerp(Quaternion.Euler(-20f, -24f, -18f), Quaternion.identity, Ease(0.3f, 0.44f, t));
            frame.parts[strip].visible = t > 0.26f && t < 0.86f;
            frame.parts[column].visible = t > 0.26f && t < 0.66f;
            if (t < 0.485f)
            {
                Haul(frame, strip, clip, clip.grip, point, turn, 1);
                Haul(frame, column, stack, clip.grip, point, turn, 1);
            }
            else if (t < 0.725f)
            {
                frame.parts[column].shift = stack.travel * Mathf.Clamp01((top.y - point.y) / Mathf.Max(0.001f, top.y - pressed.y)) * (t < 0.55f ? 0f : 1f);
            }
            else Haul(frame, strip, clip, clip.grip + new Vector3(0f, 0.014f, 0f), point, Quaternion.Euler(0f, 0f, -34f * Ease(0.725f, 0.82f, t)), 1);
            float strain = Window(0.55f, 0.63f, 0.645f, 0.7f, t);
            frame.kick += new Vector3(0f, -0.012f, 0f) * strain;
            frame.kickEuler += new Vector3(2.5f, 0f, 0f) * strain;
            Knock(now, 0.48f, new Vector3(0f, -0.006f, 0f), new Vector3(1.5f, 0f, -1f), 0.03f, 0.08f);
            Knock(now, shut + 0.02f, new Vector3(0f, 0.002f, 0.014f), new Vector3(3.5f, 0f, -2f), 0.03f, 0.09f);
        }

        static void Bow(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            int cord = Find(weapon, PartKind.Slide);
            int arrow = Find(weapon, PartKind.Round);
            var rest = new Vector3(0.056f, -0.134f, 0.35f);
            var euler = new Vector3(11f, -10f, -7f);
            float pose = Ease(0f, 0.13f, t) * (1f - Ease(0.84f, 1f, t));
            Hold(now, rest, euler, pose);
            if (cord < 0 || arrow < 0) return;
            WeaponPart line = weapon.parts[cord];
            WeaponPart dart = weapon.parts[arrow];
            float drawn = Mathf.Clamp01((t - 0.17f) / 0.2f);
            drawn = Mathf.Pow(drawn, 1.35f) * (2f - drawn) * 1f;
            drawn = Mathf.Clamp01(drawn);
            frame.parts[cord].squash = Mathf.Lerp(slackCord, 1f, drawn);
            Vector3 loose = line.grip;
            Vector3 nut = line.grip + line.travel;
            Vector3 pocket = ToGun(pouch, rest, euler);
            Vector3 point;
            if (t < 0.37f) point = Vector3.Lerp(loose, nut, drawn);
            else
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(0.37f, nut),
                    new Stop(0.41f, nut + new Vector3(-0.01f, 0.03f, 0f), 0.3f),
                    new Stop(0.5f, pocket),
                    new Stop(0.55f, pocket),
                    new Stop(0.69f, dart.grip + dart.travel, 0.4f),
                    new Stop(0.76f, dart.grip, 0f, 1.2f),
                    new Stop(0.79f, dart.grip),
                    new Stop(1f, dart.grip)
                };
                point = Along(path, t);
            }
            frame.left.point = point;
            frame.left.up = Vector3.Lerp(new Vector3(1f, 0.25f, 0f), new Vector3(0.6f, 0.7f, 0.3f), Ease(0.41f, 0.6f, t));
            frame.left.weight = Ease(0.01f, 0.15f, t) * (1f - Ease(0.8f, 0.95f, t));
            frame.left.arc = new Vector3(-0.11f, 0.01f, 0f);
            frame.left.elbow = new Vector3(-0.2f, 0.12f, 0.04f) * Window(0.06f, 0.16f, 0.8f, 0.92f, t);
            frame.left.stow = Window(0.42f, 0.5f, 0.56f, 0.68f, t);
            frame.parts[arrow].visible = t > 0.53f;
            if (t > 0.53f && t < 0.76f) Carry(frame, arrow, dart, point, Quaternion.Slerp(Quaternion.Euler(-34f, -58f, 0f), Quaternion.identity, Ease(0.575f, 0.695f, t)), -1);
            float strain = Window(0.17f, 0.33f, 0.36f, 0.42f, t);
            frame.kick += new Vector3(0f, 0.004f, -0.022f) * strain;
            frame.kickEuler += new Vector3(-7f, 0f, 1.5f) * strain;
            Knock(now, 0.365f, new Vector3(0f, -0.006f, 0.008f), new Vector3(3f, 0f, 0f), 0.03f, 0.08f);
            Knock(now, 0.755f, new Vector3(0f, -0.005f, 0f), new Vector3(2f, 0f, -1f), 0.03f, 0.08f);
        }

        const float slackCord = 0.05f;
    }
}
