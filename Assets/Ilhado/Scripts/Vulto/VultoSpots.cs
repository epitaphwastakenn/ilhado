using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VultoSpots
    {
        const int bodyMask = Layers.defaultMask | Layers.worldMask | Layers.structureMask | Layers.vehicleHullMask | Layers.playerMask | Layers.enemyMask | Layers.bossMask;
        const float stride = 0.2f;
        const float homeQuiet = 12f;
        internal const float windowRecline = 34f;

        struct Run
        {
            public int from;
            public int to;
            public float peak;
            public int pixels;
        }

        readonly VultoViewer viewer;
        readonly VultoEye lens;
        readonly System.Random random = new System.Random();
        readonly List<Vector3> line = new List<Vector3>(96);
        readonly List<Vector3> back = new List<Vector3>(48);
        readonly List<Vector3> shape = new List<Vector3>(24);
        readonly List<BurnPlant> plants = new List<BurnPlant>(64);
        readonly List<Obstacle> obstacles = new List<Obstacle>(32);
        readonly Collider[] touched = new Collider[24];
        readonly float[] shares = new float[VultoEye.poseLimit];
        readonly int[] pixels = new int[VultoEye.poseLimit];
        int ticket;
        float nextAsk;
        Vector3 askedEye;

        public readonly VultoSpot found = new VultoSpot();
        public bool waiting { get; private set; }
        public bool success { get; private set; }
        public string refusal { get; private set; } = string.Empty;
        public Vector3? focus;
        public float rest;
        public bool homes = true;
        public bool bare;
        public float foresee;
        internal readonly int[] tally = new int[8];
        internal string story = string.Empty;
        internal bool telling;

        public VultoSpots(VultoViewer viewer, VultoEye lens)
        {
            this.viewer = viewer;
            this.lens = lens;
        }

        public IEnumerator Search(VultoKind kind)
        {
            success = false;
            waiting = false;
            refusal = "sem lugar";
            foresee = 0f;
            lens.recline = kind == VultoKind.Window ? windowRecline : 0f;
            switch (kind)
            {
                case VultoKind.Glimpse: return SearchGlimpse();
                case VultoKind.Window: return SearchWindow();
                case VultoKind.Lightning: return SearchLightning();
                case VultoKind.Scope: return SearchScope(null);
                case VultoKind.Balcony: return SearchBalcony();
                case VultoKind.Ridge: return SearchRidge();
                default: return SearchCave();
            }
        }

        public void Stop()
        {
            if (waiting) lens.Drop(ticket);
            waiting = false;
        }

        float Range(float low, float high) => low + (float)random.NextDouble() * (high - low);

        bool Chance(float share) => random.NextDouble() < share;

        static Vector3 Flat(Vector3 way) => new Vector3(way.x, 0f, way.z);

        static Vector3 Turn(float yaw) => Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;

        bool Ask(Vector3 aim, List<Vector3> feet, int first, int count, float reach) => Ask(aim, feet, first, count, reach, Foreseen(aim));

        bool Ask(Vector3 aim, List<Vector3> feet, int first, int count, float reach, Vector3 shift)
        {
            ticket = lens.Ask(viewer.view, aim, feet, first, count, 0f, null, reach, 1f, shift);
            waiting = ticket > 0;
            nextAsk = Time.time + rest;
            if (!waiting) refusal = "lente ocupada";
            return waiting;
        }

        bool Recheck(
            List<Vector3> feet,
            int first,
            int count,
            float margin,
            float reach,
            float aside = 0f,
            Vector3 run = default)
        {
            Vector3 aim = feet[first] + Vector3.up * 1.1f;
            Vector3 toward = Flat(aim - viewer.eye).normalized;
            Vector3 shift = run.sqrMagnitude > 0.01f ? Onfoot(run) : viewer.drift * 0.07f;
            ticket = lens.Ask(viewer.view, aim, feet, first, count, margin, null, reach, 1f, shift + Vector3.Cross(Vector3.up, toward) * aside);
            waiting = ticket > 0;
            return waiting;
        }

        Vector3 Foreseen(Vector3 aim)
        {
            if (foresee <= 0f) return Vector3.zero;
            Vector3 run = Flat(viewer.drift) * foresee;
            float room = Mathf.Max(0f, Flat(aim - viewer.eye).magnitude - 9f);
            return run.magnitude < 0.2f ? Vector3.zero : Onfoot(Vector3.ClampMagnitude(run, room));
        }

        Vector3 Dash(Vector3 goal, float stop)
        {
            Vector3 way = Flat(goal - viewer.eye);
            float distance = way.magnitude;
            return distance > stop + 0.5f ? way * ((distance - stop) / distance) : Vector3.zero;
        }

        Vector3 Onfoot(Vector3 run)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 there = viewer.eye + run;
            float tall = Mathf.Clamp(viewer.eye.y - terrain.SurfaceHeight(viewer.eye.x, viewer.eye.z), 1f, 2.4f);
            run.y = terrain.SurfaceHeight(there.x, there.z) + tall - viewer.eye.y;
            return run;
        }

        bool Unseen(int count)
        {
            Vector3 kept = askedEye;
            if (!Take()) return false;
            askedEye = kept;
            for (int i = 0; i < count; i++)
            {
                if (pixels[i] != 0) return false;
            }
            return true;
        }

        bool Resting()
        {
            waiting = Time.time < nextAsk;
            return waiting;
        }

        bool Pending() => !lens.Ready(ticket);

        bool Take()
        {
            waiting = false;
            return lens.Take(ticket, shares, pixels, out int _, out askedEye);
        }

        static bool Ground(Vector3 near, float above, float below, out RaycastHit hit) => Physics.Raycast(near + Vector3.up * above, Vector3.down, out hit, above + below, Layers.groundMask, QueryTriggerInteraction.Ignore);

        static bool Dry(Vector3 point)
        {
            TerrainGenerator terrain = Game.terrain;
            return point.y > terrain.seaLevel + 0.12f && !(terrain.shape.pondCount > 0 && terrain.shape.InPond(point.x, point.z, 0.3f));
        }

        static bool Fits(Vector3 feet) => !Physics.CheckCapsule(feet + Vector3.up * 0.66f, feet + Vector3.up * 1.5f, 0.26f, bodyMask, QueryTriggerInteraction.Ignore) && !Physics.CheckSphere(feet + Vector3.up * 1.97f, 0.4f, bodyMask, QueryTriggerInteraction.Ignore);

        static bool Trace(Vector3 from, Vector3 way, float length, float step, List<Vector3> into)
        {
            Vector3 last = from;
            for (float d = step; d <= length + 0.001f; d += step)
            {
                if (!Step(ref last, way * step)) return false;
                into.Add(last);
            }
            return true;
        }

        static bool Step(ref Vector3 last, Vector3 move)
        {
            if (!Ground(last + move, 0.75f, 0.85f, out RaycastHit hit)) return false;
            if (hit.normal.y < 0.62f || Mathf.Abs(hit.point.y - last.y) > move.magnitude * 1.05f + 0.06f || !Dry(hit.point) || !Fits(hit.point)) return false;
            last = hit.point;
            return true;
        }

        public static void Onward(Vector3 from, Vector3 way, float length, List<Vector3> into) => Trace(from, way, length, 0.2f, into);

        void Leading(Vector3 middle, Vector3 way, float half, float step)
        {
            back.Clear();
            line.Clear();
            Trace(middle, -way, half, step, back);
            for (int i = back.Count - 1; i >= 0; i--) line.Add(back[i]);
            line.Add(middle);
        }

        bool Homely(Vector3 point)
        {
            BuildingSystem building = Game.building;
            if (building == null) return false;
            building.QueryNearby(point, homeQuiet, built);
            bool any = built.Count > 0;
            built.Clear();
            return any;
        }

        bool Lonely(Vector3 point, float distance, bool withViewer)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || player == viewer.agent && !withViewer) continue;
                if ((player.transform.position - point).sqrMagnitude < distance * distance) return false;
            }
            if (Game.enemies == null) return true;
            IReadOnlyList<Enemy> active = Game.enemies.active;
            float near = Mathf.Min(distance, 7f);
            for (int i = 0; i < active.Count; i++)
            {
                if (active[i] != null && active[i].isAlive && (active[i].transform.position - point).sqrMagnitude < near * near) return false;
            }
            return true;
        }

        bool NextRun(ref int index, int count, out Run run)
        {
            run = default;
            while (index < count && pixels[index] <= 0) index++;
            if (index >= count) return false;
            run.from = index;
            while (index < count && pixels[index] != 0)
            {
                run.peak = Mathf.Max(run.peak, shares[index]);
                run.pixels = Mathf.Max(run.pixels, pixels[index]);
                index++;
            }
            run.to = index - 1;
            return true;
        }

        int Hidden(int from, int way, int count, int most)
        {
            int hidden = 0;
            for (int i = from; i >= 0 && i < count && hidden < most; i += way)
            {
                if (pixels[i] != 0) break;
                hidden++;
            }
            return hidden;
        }

        bool Crossing(int count, float least, float share, float fastest, int cover, float seconds)
        {
            int index = 0;
            float best = 0f;
            int bestFrom = 0;
            int bestTo = 0;
            int lead = 0;
            int tail = 0;
            while (NextRun(ref index, count, out Run run))
            {
                float length = (run.to - run.from + 1) * stride - 0.33f;
                tally[3]++;
                if (run.peak < share || run.pixels < least) continue;
                tally[4]++;
                if (length < 0.5f || length > fastest * 0.61f) continue;
                tally[5]++;
                int before = Hidden(run.from - 1, -1, count, 5);
                int after = Hidden(run.to + 1, 1, count, 5);
                if (before < 1 || after < cover || before < cover && after < 2 || run.peak <= best) continue;
                best = run.peak;
                bestFrom = run.from;
                bestTo = run.to;
                lead = before;
                tail = after;
            }
            if (best <= 0f) return false;
            bool reversed = tail >= cover && lead >= cover ? Chance(0.5f) : lead > tail;
            if (found.kind == VultoKind.Window) reversed = Vector3.Cross(line[bestTo] - line[bestFrom], viewer.eye - line[bestFrom]).y > 0f;
            int first = bestFrom - lead;
            int total = bestTo - bestFrom + 1 + lead + tail;
            found.Take(line, first, total, reversed);
            int entry = reversed ? tail : lead;
            found.seenFrom = found.Mark(entry);
            found.hiddenFrom = found.Mark(entry + bestTo - bestFrom + 1);
            found.speed = Mathf.Clamp((found.hiddenFrom - found.seenFrom - 0.33f) / seconds, 1.4f, fastest);
            found.share = best;
            found.eye = askedEye;
            found.born = Time.time;
            return true;
        }
    }
}
