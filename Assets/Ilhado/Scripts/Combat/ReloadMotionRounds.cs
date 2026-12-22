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

        static void Cylinder(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            int drum = Find(weapon, PartKind.Cylinder);
            int caseA = Find(weapon, PartKind.Round);
            int caseB = Find(weapon, PartKind.Round, 1);
            int fresh = Find(weapon, PartKind.Round, 2);
            int loader = Find(weapon, PartKind.Magazine);
            if (drum < 0)
            {
                PistolMagazine(now);
                return;
            }
            WeaponPart part = weapon.parts[drum];
            var rest = new Vector3(0.062f, -0.052f, 0.4f);
            var show = new Vector3(7f, 4f, -10f);
            var dump = new Vector3(-58f, -20f, -10f);
            float pose = Ease(0f, 0.12f, t) * (1f - Ease(0.84f, 1f, t));
            float tip = Window(0.15f, 0.24f, 0.32f, 0.43f, t);
            Hold(now, rest + new Vector3(0.004f, 0.02f, -0.01f) * tip, Vector3.Lerp(show, dump, tip), pose);
            float open = Mathf.Clamp01((t - 0.09f) / 0.07f);
            open = open * open * (3f - 2f * open);
            float close = Mathf.Clamp01((t - 0.735f) / 0.055f);
            open *= 1f - close * close;
            Quaternion swing = Quaternion.Euler(0f, 0f, part.turn * open);
            Follow(frame, drum, swing, Vector3.zero);
            Vector3 fall = Gravity(dump);
            float thrown = now.Since(0.255f);
            if (t < 0.42f)
            {
                if (thrown <= 0f)
                {
                    Follow(frame, caseA, swing, Vector3.zero);
                    Follow(frame, caseB, swing, Vector3.zero);
                }
                else
                {
                    Tumble(frame, caseA, swing, new Vector3(0f, 0f, -0.036f), fall, thrown, 1f);
                    Tumble(frame, caseB, swing, new Vector3(0f, 0f, -0.036f), fall, thrown - 0.02f, -0.7f);
                }
            }
            else
            {
                bool seated = t >= 0.625f;
                if (caseA >= 0) frame.parts[caseA].visible = seated;
                if (caseB >= 0) frame.parts[caseB].visible = seated;
                Follow(frame, caseA, swing, Vector3.zero);
                Follow(frame, caseB, swing, Vector3.zero);
            }
            Vector3 hold = Around(part, swing, part.grip);
            Vector3 palm = loader >= 0 ? weapon.parts[loader].grip : part.grip + new Vector3(0f, 0f, -0.08f);
            Vector3 seat = Around(part, swing, palm);
            Vector3 back = swing * new Vector3(0f, 0f, -0.075f);
            Vector3 pocket = ToGun(pouch, rest, show);
            Vector3 rod = Around(part, swing, part.travel);
            Vector3 point;
            Vector3 up = Vector3.up;
            if (t < 0.36f)
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(0f, hold),
                    new Stop(0.17f, hold),
                    new Stop(0.235f, rod + swing * new Vector3(0f, 0f, 0.035f), 0.3f),
                    new Stop(0.262f, rod, 0f, 1.6f),
                    new Stop(0.29f, rod),
                    new Stop(0.38f, pocket)
                };
                point = Along(path, t);
                up = Vector3.Lerp(new Vector3(0.2f, 1f, 0f), new Vector3(0f, 0.6f, 1f), Window(0.17f, 0.24f, 0.3f, 0.36f, t));
            }
            else if (t < 0.68f)
            {
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(0.29f, rod),
                    new Stop(0.38f, pocket),
                    new Stop(0.43f, pocket),
                    new Stop(0.555f, seat + back + swing * new Vector3(-0.012f, 0f, -0.02f), 0.35f),
                    new Stop(0.575f, seat + back, 0.6f),
                    new Stop(0.62f, seat, 0f, 1.5f),
                    new Stop(0.645f, seat),
                    new Stop(0.69f, seat + back * 0.9f)
                };
                point = Along(path, t);
                up = Vector3.Lerp(Vector3.up, new Vector3(0.85f, 0.5f, 0.2f), Ease(0.44f, 0.55f, t));
            }
            else
            {
                Vector3 shove = Around(part, swing, part.grip + new Vector3(-0.006f, 0f, 0f));
                ReadOnlySpan<Stop> path = stackalloc Stop[]
                {
                    new Stop(0.645f, seat),
                    new Stop(0.69f, seat + back * 0.9f, 0.5f),
                    new Stop(0.73f, shove, 0.4f),
                    new Stop(0.8f, shove)
                };
                point = t < 0.735f ? Along(path, t) : shove;
                up = Vector3.up;
            }
            frame.left.point = point;
            frame.left.up = up;
            frame.left.weight = Ease(0f, 0.08f, t) * (1f - Ease(0.8f, 0.93f, t));
            frame.left.stow = Window(0.3f, 0.37f, 0.44f, 0.54f, t);
            bool carried = t > 0.42f && t < 0.62f;
            if (fresh >= 0)
            {
                frame.parts[fresh].visible = carried;
                if (carried) Haul(frame, fresh, weapon.parts[fresh], palm, point, swing, -1);
            }
            if (loader >= 0)
            {
                frame.parts[loader].visible = t > 0.42f && t < 0.7f;
                if (frame.parts[loader].visible) Haul(frame, loader, weapon.parts[loader], palm, point, swing, -1);
            }
            Knock(now, 0.1f, new Vector3(-0.003f, 0f, 0f), new Vector3(0f, -2f, 5f));
            Knock(now, 0.25f, new Vector3(0f, -0.008f, -0.01f), new Vector3(4f, 0f, 0f), 0.03f, 0.08f);
            Knock(now, 0.615f, new Vector3(0f, 0.002f, 0.01f), new Vector3(3f, 0f, 1f), 0.03f, 0.08f);
            Knock(now, 0.785f, new Vector3(0.012f, 0.004f, 0f), new Vector3(-3f, 5f, -9f), 0.03f, 0.1f);
        }

        static void Haul(ReloadFrame frame, int index, in WeaponPart part, Vector3 palm, Vector3 hand, Quaternion turn, int side)
        {
            frame.parts[index].turn = turn;
            frame.parts[index].shift = hand - part.pivot - turn * (palm - part.pivot);
            frame.parts[index].hand = side;
        }

        const float breechStart = 0.33f;
        const float breechEnd = 0.69f;

        static float BreechPush(int loads, int turn) => loads < 2 ? 0.596f : turn == 0 ? 0.535f : 0.645f;

        static void Break(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            int barrels = Find(weapon, PartKind.Barrels);
            if (barrels < 0)
            {
                RifleMagazine(now);
                return;
            }
            WeaponPart part = weapon.parts[barrels];
            int shells = 0;
            while (shells < 2 && Find(weapon, PartKind.Round, shells) >= 0) shells++;
            int loads = Mathf.Clamp(now.rounds, 1, Mathf.Max(1, shells));
            var rest = new Vector3(0.094f, -0.11f, 0.36f);
            var euler = new Vector3(-3f, -19f, -21f);
            float pose = Ease(0f, 0.14f, t) * (1f - Ease(0.84f, 1f, t));
            Hold(now, rest, euler, pose);
            const float shut = 0.8f;
            float open = Mathf.Clamp01((t - 0.09f) / 0.1f);
            open = open * open * (1f + 1.4f * (1f - open));
            float settle = Knock(now.Since(0.19f), 0.02f, 0.07f) * 0.05f;
            float close = Mathf.Clamp01((t - 0.735f) / (shut - 0.735f));
            Quaternion bend = Quaternion.Euler(part.turn * (open + settle) * (1f - close * close * close), 0f, 0f);
            Follow(frame, barrels, bend, Vector3.zero);
            Vector3 onForend = Around(part, bend, Forend(weapon));
            Vector3 fall = Gravity(euler);
            float arrival = BreechPush(loads, 0) - 0.05f;
            float near = Ease(breechStart + 0.018f, arrival, t) * (1f - Ease(BreechPush(loads, loads - 1) + 0.03f, breechEnd, t));
            Vector3 pocket = ToGun(pouch, rest, euler);
            Vector3 point = onForend;
            Vector3 up = bend * cradle;
            float stow = 0f;
            for (int i = 0; i < shells; i++)
            {
                int index = Find(weapon, PartKind.Round, i);
                WeaponPart shell = weapon.parts[index];
                bool renewed = i >= shells - loads;
                int turnOf = i - (shells - loads);
                float push = BreechPush(loads, turnOf);
                float begin = turnOf == 0 ? breechStart : BreechPush(loads, 0) + 0.015f;
                frame.parts[index].visible = t > 0.09f && t < shut;
                Follow(frame, index, bend, Vector3.zero);
                if (!renewed) continue;
                if (t < breechStart)
                {
                    float thrown = now.Since(0.2f + i * 0.012f);
                    if (thrown > 0f)
                    {
                        float free = Mathf.Max(0f, thrown - 0.05f);
                        Vector3 along = bend * Vector3.back;
                        frame.parts[index].shift = along * (Mathf.Min(thrown, 0.05f) * 1.5f + free * 0.32f) + Vector3.up * (free * 0.95f) + new Vector3((0.34f + 0.26f * i) * free, 0f, 0f) + fall * (4.9f * free * free);
                        frame.parts[index].turn = Quaternion.Euler(-free * 520f, free * 160f, 0f) * bend;
                        frame.parts[index].visible = free < 0.4f;
                    }
                    continue;
                }
                Vector3 hold = Around(part, bend, shell.grip);
                Vector3 back = bend * shell.travel;
                if (t >= begin && t < breechEnd)
                {
                    Vector3 ready = hold + back * 0.88f;
                    Vector3 aside = hold + back * 0.5f + new Vector3(-0.05f, -0.02f, 0f);
                    if (turnOf == 0)
                    {
                        ReadOnlySpan<Stop> path = stackalloc Stop[]
                        {
                            new Stop(breechStart, pocket),
                            new Stop(breechStart + 0.036f, pocket),
                            new Stop(arrival - 0.022f, ready + back * 0.08f + new Vector3(-0.022f, -0.012f, 0f), 0.35f),
                            new Stop(arrival, ready, 0.6f),
                            new Stop(push, hold, 0f, 1.4f),
                            new Stop(push + 0.015f, hold),
                            new Stop(breechEnd, loads == 1 ? aside : hold, 0.4f)
                        };
                        point = Along(path, t);
                    }
                    else
                    {
                        ReadOnlySpan<Stop> path = stackalloc Stop[]
                        {
                            new Stop(begin, Around(part, bend, weapon.parts[Find(weapon, PartKind.Round, i - 1)].grip)),
                            new Stop(Mathf.Lerp(begin, push, 0.5f), ready),
                            new Stop(push, hold, 0f, 1.4f),
                            new Stop(push + 0.015f, hold),
                            new Stop(breechEnd, aside, 0.4f)
                        };
                        point = Along(path, t);
                    }
                }
                frame.parts[index].visible = t > breechStart + 0.036f && t < shut;
                if (t < push)
                {
                    float presented = Ease(arrival - 0.07f, arrival + 0.004f, t);
                    float swapped = turnOf == 0 ? 1f : Ease(begin, Mathf.Lerp(begin, push, 0.55f), t);
                    frame.parts[index].turn = Quaternion.Slerp(Quaternion.Euler(-104f, 8f, 0f) * bend, bend, presented * Mathf.Lerp(0.26f, 1f, swapped));
                    Vector3 held = point - frame.parts[index].turn * (shell.grip - part.pivot);
                    Vector3 tucked = point + bend * new Vector3(0.016f, 0.044f, 0.002f) - frame.parts[index].turn * (shell.mesh.bounds.center - part.pivot);
                    frame.parts[index].shift = Vector3.Lerp(tucked, held, swapped) - part.pivot;
                    frame.parts[index].hand = -1;
                }
                Knock(now, push, new Vector3(0f, -0.003f, 0.005f), new Vector3(2f, 0f, 0f), 0.03f, 0.07f);
            }
            if (t >= breechStart && t < breechEnd)
            {
                up = Vector3.Lerp(bend * cradle, bend * new Vector3(0.62f, 0.8f, 0.06f), near);
                stow = 1f - Ease(breechStart + 0.036f, Mathf.Lerp(breechStart, arrival, 0.85f), t);
            }
            if (t < breechStart)
            {
                float leave = Ease(0.24f, breechStart, t);
                point = Vector3.Lerp(onForend, pocket, leave);
                stow = leave;
            }
            else if (t >= breechEnd)
            {
                WeaponPart last = weapon.parts[Mathf.Max(0, Find(weapon, PartKind.Round, Mathf.Max(0, shells - 1)))];
                Vector3 from = Around(part, bend, last.grip) + bend * last.travel * 0.5f + new Vector3(-0.05f, -0.02f, 0f);
                point = Vector3.Lerp(from, onForend, Ease(breechEnd, 0.745f, t));
            }
            frame.left.point = point;
            frame.left.up = up;
            frame.left.weight = Ease(0.05f, 0.1f, t) * (1f - Ease(0.84f, 0.96f, t));
            frame.left.elbow = new Vector3(-0.2f, 0.13f, 0.04f) * Window(breechStart, breechStart + 0.08f, 0.66f, 0.74f, t);
            frame.left.stow = stow;
            Knock(now, 0.19f, new Vector3(0f, -0.01f, 0f), new Vector3(4f, 0f, 0f), 0.03f, 0.1f);
            Knock(now, shut - 0.01f, new Vector3(0f, 0.014f, -0.004f), new Vector3(-6f, 0f, 2f), 0.03f, 0.1f);
        }

        struct ShellPlan
        {
            public float first;
            public float span;
            public float rack;
            public float end;
            public int loads;
            public bool works;
        }

        static ShellPlan PlanShells(int rounds, bool empty, int capacity)
        {
            int loads = Mathf.Max(1, rounds);
            float each = Mathf.Lerp(0.82f, 0.36f, Mathf.InverseLerp(1f, 6f, loads));
            bool works = empty || loads <= Mathf.Max(1, capacity / 3);
            float intro = 0.36f;
            float rack = works ? 0.52f : 0f;
            float outro = 0.34f;
            float total = intro + each * loads + rack + outro;
            return new ShellPlan { first = intro / total, span = each / total, rack = (intro + each * loads) / total, end = (total - outro) / total, loads = loads, works = works };
        }

        struct ShellBeat
        {
            public int index;
            public bool fresh;
            public bool more;
            public float start;
            public float ready;
            public float deep;
            public float held;
            public float end;
        }

        const float fetchBeat = 1f;
        const float pushBeat = 0.58f;
        const float againBeat = 0.46f;
        const float backBeat = 0.82f;
        const float calmBeat = 0.19f;
        const float knobBeat = 0.9f;
        const int fullPalm = 4;

        static float CountBeats(int loads, int palm, float lead)
        {
            int trips = (loads + palm - 1) / palm;
            return lead + trips * (fetchBeat + backBeat) + loads * pushBeat + (loads - trips) * againBeat;
        }

        static ShellBeat BeatOf(in ShellPlan plan, float length, float lead, float t, int wanted = -1)
        {
            float window = plan.span * plan.loads;
            int palm = 1;
            while (palm < Mathf.Min(fullPalm, plan.loads) && window * length < CountBeats(plan.loads, palm, lead) * calmBeat) palm++;
            float beat = window / CountBeats(plan.loads, palm, lead);
            var now = new ShellBeat { end = plan.first };
            for (int i = 0; i < plan.loads; i++)
            {
                now.index = i;
                now.fresh = i % palm == 0;
                now.more = i % palm < palm - 1 && i < plan.loads - 1;
                now.start = now.end;
                now.ready = now.start + ((now.fresh ? fetchBeat : againBeat) + (i == 0 ? lead : 0f)) * beat;
                now.deep = now.ready + pushBeat * 0.78f * beat;
                now.held = now.ready + pushBeat * beat;
                now.end = now.more ? now.held : now.held + backBeat * beat;
                if (wanted >= 0 ? i == wanted : t < now.end) break;
            }
            return now;
        }

        static float NearGate(in ShellBeat beat, float t)
        {
            float fetch = beat.ready - beat.start;
            float arrive = beat.fresh ? Ease(beat.start + fetch * 0.2f, beat.start + fetch * 0.8f, t) : 1f;
            return beat.more ? arrive : arrive * (1f - Ease(beat.held, beat.end, t));
        }

        static float Pressing(in ShellBeat beat, float t)
        {
            float press = Ease(beat.ready, beat.deep, t);
            if (!beat.more) press *= 1f - Ease(beat.held, Mathf.Lerp(beat.held, beat.end, 0.7f), t);
            return beat.fresh ? press : Mathf.Max(press, 1f - Ease(beat.start, beat.ready, t));
        }

        static Vector3 Feed(in ShellBeat beat, in WeaponPart shell, Vector3 origin, float dwell, Vector3 pocket, Vector3 exit, float t)
        {
            Vector3 ready = shell.grip + shell.travel;
            float fetch = beat.ready - beat.start;
            if (beat.more) exit = shell.grip;
            if (!beat.fresh)
            {
                ReadOnlySpan<Stop> again = stackalloc Stop[]
                {
                    new Stop(beat.start, shell.grip),
                    new Stop(beat.ready, ready + shell.travel * 0.55f),
                    new Stop(beat.deep, shell.grip, 0f, 1.1f),
                    new Stop(beat.held, shell.grip),
                    new Stop(beat.end, exit)
                };
                return Along(again, t);
            }
            ReadOnlySpan<Stop> path = stackalloc Stop[]
            {
                new Stop(beat.start, origin),
                new Stop(beat.start + fetch * dwell, pocket),
                new Stop(beat.ready - fetch * 0.12f, ready + shell.travel * 0.3f, 0.4f),
                new Stop(beat.ready, ready, 0.5f),
                new Stop(beat.deep, shell.grip, 0f, 1.1f),
                new Stop(beat.held, shell.grip),
                new Stop(beat.end, exit)
            };
            return Along(path, t);
        }

        static void CarryRound(
            ReloadFrame frame,
            int round,
            in WeaponPart shell,
            in ShellBeat beat,
            float dwell,
            Vector3 point,
            Quaternion tilted,
            Quaternion aligned,
            int side,
            float t)
        {
            float fetch = beat.ready - beat.start;
            float shown = beat.start + fetch * (beat.fresh ? dwell : 0.12f);
            bool carried = t > shown && t < beat.held;
            frame.parts[round].visible = carried;
            if (!carried) return;
            Quaternion turn = beat.fresh ? Quaternion.Slerp(tilted, aligned, Ease(Mathf.Lerp(shown, beat.ready, 0.25f), beat.ready, t)) : aligned;
            turn = Quaternion.Slerp(turn, Quaternion.identity, Ease(beat.ready, beat.deep, t));
            if (!beat.fresh) point += shell.travel.normalized * (0.045f * (1f - Ease(beat.start, Mathf.Lerp(beat.start, beat.ready, 0.7f), t)));
            Carry(frame, round, shell, point, turn, side);
        }

        static void Shells(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            ShellPlan plan = PlanShells(now.rounds, now.empty, weapon.magazineSize);
            int round = Find(weapon, PartKind.Round);
            int pump = Find(weapon, PartKind.Pump);
            int lever = Find(weapon, PartKind.Lever);
            int gate = Find(weapon, PartKind.Cover);
            int bolt = Find(weapon, PartKind.Bolt);
            bool below = lever < 0;
            var rest = below ? new Vector3(0.106f, -0.062f, 0.36f) : new Vector3(0.026f, -0.118f, 0.42f);
            var euler = below ? new Vector3(-12f, -22f, -50f) : new Vector3(-8f, 26f, 30f);
            float pose = Ease(0f, plan.first, t) * (1f - Ease(plan.end, 1f, t));
            Hold(now, rest, euler, pose);
            if (round < 0) return;
            WeaponPart shell = weapon.parts[round];
            Vector3 pocket = ToGun(below ? nearPouch : belt, rest, euler);
            const float dwell = 0.12f;
            ShellBeat beat = BeatOf(plan, now.length, 0f, t);
            bool last = beat.index == plan.loads - 1;
            Vector3 resting = shell.grip + shell.travel * 1.4f;
            float reach = plan.first + plan.span * plan.loads;
            Vector3 point = t < reach ? Feed(beat, shell, pocket, dwell, pocket, last ? resting : pocket, t) : resting;
            float near = NearGate(beat, t);
            var hand = new ReloadHand { point = point };
            hand.up = below ? Vector3.Lerp(new Vector3(0.2f, 1f, 0.3f), new Vector3(0.25f, 0.8f, 0.5f), near) : Vector3.Lerp(new Vector3(-0.3f, 1f, 0f), new Vector3(-0.75f, 0.6f, 0.25f), near);
            float leave = plan.works ? plan.rack + (plan.end - plan.rack) * 0.36f : Mathf.Lerp(reach, 1f, 0.6f);
            hand.weight = Ease(plan.first * 0.15f, plan.first, t) * (1f - Ease(reach, leave, t));
            hand.stow = t < plan.first ? Ease(plan.first * 0.3f, plan.first, t) : t < reach && !(last && t > beat.ready) ? 1f - near : 0f;
            if (!below) hand.elbow = new Vector3(0.16f, 0.09f, 0.04f) * near;
            if (below) frame.left = hand;
            else frame.right = hand;
            CarryRound(frame, round, shell, beat, dwell, point, Quaternion.Euler(-26f, below ? 24f : -34f, 0f), Quaternion.Euler(below ? -16f : 0f, 0f, 0f), below ? -1 : 1, t);
            float push = Pressing(beat, t);
            if (gate >= 0) frame.parts[gate].turn = Quaternion.Euler(0f, weapon.parts[gate].turn * Mathf.Clamp01(push * 1.6f), 0f);
            frame.kick += (below ? new Vector3(0.003f, 0.007f, 0.006f) : new Vector3(0.007f, 0f, 0.004f)) * push;
            frame.kickEuler += (below ? new Vector3(-1.5f, 1f, 3f) : new Vector3(0f, 2.4f, -1.5f)) * push;
            if (!plan.works) return;
            float stroke = plan.end - plan.rack;
            float from = plan.rack + stroke * 0.42f;
            float half = plan.rack + stroke * 0.66f;
            float done = plan.rack + stroke * 0.92f;
            float back = Mathf.Clamp01((t - from) / (half - from));
            float forth = Mathf.Clamp01((t - half - stroke * 0.03f) / (done - half - stroke * 0.03f));
            float amount = Smooth(back) * (1f - forth * forth);
            if (below)
            {
                TurnOver(now, new Vector3(0.112f, -0.13f, 0.35f), new Vector3(-9f, -12f, -14f), Ease(reach, from, t));
                if (pump >= 0) frame.parts[pump].shift = weapon.parts[pump].travel * amount;
                if (bolt >= 0) frame.parts[bolt].squash = Mathf.Lerp(1f, OpenBolt(weapon.parts[bolt]), amount);
                if (t > reach && pump >= 0)
                {
                    float settle = Ease(reach, from, t);
                    frame.left.point = Vector3.Lerp(resting, Forend(weapon), settle) + weapon.parts[pump].travel * amount;
                    frame.left.up = Vector3.Lerp(new Vector3(0.25f, 0.8f, 0.5f), cradle, settle);
                    frame.left.weight = 1f - Ease(done, Mathf.Lerp(done, 1f, 0.7f), t);
                }
            }
            else
            {
                Quaternion throwing = Quaternion.Euler(weapon.parts[lever].turn * amount, 0f, 0f);
                Follow(frame, lever, throwing, Vector3.zero);
                TurnOver(now, new Vector3(0.118f, -0.125f, 0.35f), new Vector3(-12f, -10f, -10f), Ease(reach, from, t));
                if (t >= leave)
                {
                    frame.right.point = Around(weapon.parts[lever], throwing, Vector3.zero);
                    frame.right.up = throwing * new Vector3(0f, 1f, -0.28f);
                    frame.right.weight = Window(leave, from, done, done + 0.03f, t);
                }
            }
            float strain = Window(from, half, half + 0.01f, done, t);
            frame.kick += new Vector3(0f, -0.004f, -0.012f) * strain;
            frame.kickEuler += new Vector3(below ? -2f : -6f, 0f, 0f) * strain;
            Knock(now, half, new Vector3(0f, 0f, -0.007f), new Vector3(-2f, 0f, 1f), 0.03f, 0.07f);
            Knock(now, done, new Vector3(0f, 0.004f, 0.012f), new Vector3(3f, 0f, -1.5f), 0.03f, 0.09f);
        }

        static void TopLoad(in Moment now)
        {
            if (LoadsClip(now.weapon)) ClipLoad(now);
            else HandLoad(now);
        }

        static ShellPlan PlanTop(int rounds)
        {
            int loads = Mathf.Max(1, rounds);
            float each = Mathf.Lerp(0.8f, 0.34f, Mathf.InverseLerp(1f, 5f, loads));
            float total = 0.62f + each * loads + 0.52f;
            return new ShellPlan { first = 0.62f / total, span = each / total, rack = (0.62f + each * loads) / total, end = 0.97f, loads = loads, works = true };
        }

        static void HandLoad(in Moment now)
        {
            ReloadFrame frame = now.frame;
            WeaponDefinition weapon = now.weapon;
            float t = now.t;
            ShellPlan plan = PlanTop(now.rounds);
            int round = Find(weapon, PartKind.Round);
            var rest = new Vector3(0.012f, -0.142f, 0.43f);
            var euler = new Vector3(-9f, 27f, 34f);
            float pose = Ease(0f, plan.first * 0.45f, t) * (1f - Ease(0.88f, 1f, t));
            Hold(now, rest, euler, pose);
            float openEnd = plan.first * 0.92f;
            if (t < openEnd) frame.bolt = Mathf.Lerp(0f, BoltMotion.opened, Mathf.InverseLerp(plan.first * 0.2f, openEnd, t));
            else if (t < plan.rack) frame.bolt = BoltMotion.opened + 0.02f;
            else frame.bolt = Mathf.Lerp(BoltMotion.pushed, 1f, Mathf.InverseLerp(plan.rack, plan.end, t));
            if (round < 0) return;
            WeaponPart shell = weapon.parts[round];
            Vector3 knob = BoltMotion.Knob(weapon, BoltMotion.opened) + new Vector3(0f, -0.055f, -0.03f);
            Vector3 pocket = ToGun(belt, rest, euler);
            ShellBeat beat = BeatOf(plan, now.length, knobBeat, t);
            if (t >= openEnd && t < plan.rack + 0.03f)
            {
                bool opening = beat.index == 0;
                float dwell = opening ? 0.52f : 0.12f;
                float near = opening ? Ease(Mathf.Lerp(beat.start, beat.ready, dwell), beat.ready, t) * (beat.more ? 1f : 1f - Ease(beat.held, beat.end, t)) : NearGate(beat, t);
                frame.right.point = Feed(beat, shell, opening ? knob : pocket, dwell, pocket, beat.index == plan.loads - 1 ? knob : pocket, t);
                frame.right.up = Vector3.Lerp(new Vector3(-0.4f, 1f, 0f), new Vector3(-1f, 0.5f, 0.1f), near);
                frame.right.weight = Ease(openEnd - 0.01f, plan.first, t) * (1f - Ease(plan.rack, plan.rack + 0.03f, t));
                frame.right.elbow = new Vector3(0.2f, 0.12f, 0.06f) * near;
                CarryRound(frame, round, shell, beat, dwell, frame.right.point, Quaternion.Euler(-10f, -30f, 0f), Quaternion.identity, 1, t);
                float push = Pressing(beat, t);
                frame.kick += new Vector3(-0.002f, -0.006f, 0f) * push;
                frame.kickEuler += new Vector3(1.2f, 0f, 2f) * push;
            }
        }

        static bool LoadsClip(WeaponDefinition weapon) => Find(weapon, PartKind.Magazine) >= 0 && Find(weapon, PartKind.Round) >= 0 && Find(weapon, PartKind.Slide) >= 0;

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
