using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        sealed class Port
        {
            public int index;
            public int site;
            public Vector2 point;
            public Vector2 outward;
            public int cell;
            public float launch;
            public float level;
            public int gate = -1;
            public bool main;
            public bool used;
        }

        const float highwayWidth = 8f;
        const float joinCost = 36f;
        const float jointGap = 26f;
        const float wideClimb = 5f;
        const float laneCost = 26f;

        public readonly RoadNetwork network = new RoadNetwork();
        public int spareLinks { get; private set; }

        readonly List<Port> ports = new List<Port>();
        readonly List<Vector2> trace = new List<Vector2>();
        readonly List<Vector2> shaped = new List<Vector2>();
        readonly List<Vector2> origins = new List<Vector2>();
        readonly List<bool> locked = new List<bool>();
        float[] field;
        int[] fieldFrom;
        int[] cellLine;
        float[] cellAlong;
        bool[] cellTight;
        byte[] cellNear;
        byte[] cellShore;
        byte[] cellHalo;
        int[] cellPort;
        bool[] hubReady;
        float[] travel;
        bool relaxed;
        bool spare;
        bool forced;
        float launchSlack = 1f;
        bool jointTight;

        static bool Hub(PoiKind kind) => kind == PoiKind.Town || kind == PoiKind.Village || kind == PoiKind.Military || kind == PoiKind.Trader || kind == PoiKind.Castle;

        static RoadClass BranchClass(PoiKind kind, int road)
        {
            switch (kind)
            {
                case PoiKind.GasStation: return RoadClass.Street;
                case PoiKind.Farm:
                case PoiKind.Landmark: return RoadClass.Track;
                default: return road >= 2 ? RoadClass.Street : RoadClass.Track;
            }
        }

        static float BranchWidth(PoiKind kind, RoadClass type)
        {
            if (type == RoadClass.Street) return 6.5f;
            return kind == PoiKind.Cabin || kind == PoiKind.FishingCamp ? 4f : 4.6f;
        }

        static bool StopsOutside(PoiSite site) => site.layout == "caravana" || site.layout == "circulo" || site.layout == "capela";

        static float Driveway(PoiKind kind, float radius, Biome biome)
        {
            float gate = radius + 4f;
            switch (kind)
            {
                case PoiKind.Military: return gate - 23f;
                case PoiKind.Trader: return gate - 13f;
                case PoiKind.Farm: return gate - 13f;
                case PoiKind.Landmark: return gate - (biome == Biome.Desert ? 20f : biome == Biome.Tundra ? 14.5f : 11.5f);
                case PoiKind.Outpost: return gate - 14.5f;
                case PoiKind.GasStation: return gate - 12.45f;
                case PoiKind.FishingCamp: return 6.5f;
                case PoiKind.Cabin: return gate - 10f;
                case PoiKind.DeadZone: return 9f;
                case PoiKind.Airfield: return gate - 41f;
                default: return radius * 0.45f;
            }
        }

        void PlanNetwork()
        {
            PrepareCells();
            for (int i = 0; i < sites.Count; i++)
            {
                sites[i].gates.Clear();
                if (sites[i].piece.Length > 0)
                {
                    FacePiece(sites[i]);
                    continue;
                }
                if (sites[i].info.kind != PoiKind.Town && sites[i].info.kind != PoiKind.Village || sites[i].gateYaws != null) continue;
                PlanStreets(sites[i]);
                Orient(sites[i]);
            }
            MarkLanes();
            PlanRoadsTwo();
            for (int i = 0; i < sites.Count; i++) AddTerrainPatches(sites[i]);
        }

        void PrepareCells()
        {
            int total = gridSize * gridSize;
            field = new float[total];
            fieldFrom = new int[total];
            cellLine = new int[total];
            cellAlong = new float[total];
            cellTight = new bool[total];
            cellNear = new byte[total];
            cellShore = new byte[total];
            cellHalo = new byte[total];
            cellPort = new int[total];
            hubReady = new bool[sites.Count];
            MarkSites();
            MarkLots();
            MarkShores();
            MarkHalos();
        }

        void MarkLots()
        {
            if (settings.sounding || settings.lots == null || !settings.lots.ready) return;
            for (int cell = 0; cell < cellBlock.Length; cell++) if (settings.lots.Meets(CellCenter(cell), 5f) || settings.lots.Undermined(CellCenter(cell), 5f)) cellBlock[cell] |= 2;
        }

        void Orient(PoiSite site)
        {
            ResetField();
            for (int k = 0; k < 48; k++)
            {
                float angle = k * Mathf.PI / 24f;
                int cell = CellOf(site.center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (site.info.radius + 9f));
                if (cell >= 0 && (cellBlock[cell] & 3) == 0) Seed(cell, 0f);
            }
            forced = true;
            Spread(true);
            forced = false;
            var wanted = new List<Vector3>();
            for (int i = 0; i < sites.Count; i++)
            {
                if (sites[i] == site || !Hub(sites[i].info.kind)) continue;
                int start = -1;
                for (int k = 0; k < 24; k++)
                {
                    float angle = k * Mathf.PI / 12f;
                    int cell = CellOf(sites[i].center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (sites[i].info.radius + 9f));
                    if (cell >= 0 && field[cell] < float.MaxValue && (start < 0 || field[cell] < field[start])) start = cell;
                }
                if (start < 0) continue;
                float cost = field[start];
                int guard = 0;
                Vector2 last = CellCenter(start);
                while (start >= 0 && guard++ < 4000)
                {
                    Vector2 point = CellCenter(start);
                    if (Vector2.Distance(point, site.center) > site.info.radius + 34f || guard == 1) last = point;
                    start = fieldFrom[start];
                }
                Vector2 toward = (last - site.center).normalized;
                wanted.Add(new Vector3(toward.x, toward.y, 100f / (cost + 60f)));
            }
            if (wanted.Count == 0) return;
            float before = site.yaw;
            float best = float.MinValue;
            float pick = before;
            for (int turn = 0; turn < 36; turn++)
            {
                site.yaw = before + turn * 10f;
                float score = 0f;
                int valid = 0;
                for (int g = 0; g < site.streets.gates.Count; g++)
                {
                    Vector2 gate = Outside(site, site.streets.gates[g]);
                    if (!GateValid(site, gate)) continue;
                    valid++;
                    if (Launch(gate, (gate - site.center).normalized, site.level, out float free) < 0) valid--;
                    else score += free * 0.012f;
                }
                for (int w = 0; w < wanted.Count; w++)
                {
                    float match = -1f;
                    for (int g = 0; g < site.streets.gates.Count; g++)
                    {
                        Vector2 gate = Outside(site, site.streets.gates[g]);
                        if (!GateValid(site, gate)) continue;
                        match = Mathf.Max(match, Vector2.Dot((gate - site.center).normalized, new Vector2(wanted[w].x, wanted[w].y)));
                    }
                    score += wanted[w].z * match;
                }
                score += valid * 0.35f;
                if (score <= best + 0.0001f) continue;
                best = score;
                pick = site.yaw;
            }
            site.yaw = pick;
            site.gates.Clear();
            for (int g = 0; g < site.streets.gates.Count; g++)
            {
                Vector2 gate = Outside(site, site.streets.gates[g]);
                if (GateValid(site, gate)) site.gates.Add(gate);
            }
        }

        void PlanRoadsTwo()
        {
            network.Clear(settings.biome);
            roadLines.Clear();
            ports.Clear();
            roadFailures = 0;
            roadLength = 0f;
            spareLinks = 0;
            for (int i = 0; i < sites.Count; i++)
            {
                if (Hub(sites[i].info.kind) && Spec(sites[i].info.kind, settings.biome).road > 0 && sites[i].layout != innerTrader) Open(i);
            }
            GrowTrunk();
            LinkSpares();
            FinishStreets();
            Branches();
            if (settings.biome == Biome.Cavern || settings.generation >= PieceCatalog.generation) OpenRest();
            network.Index();
            Publish();
        }

        void MarkShores()
        {
            for (int j = 1; j < gridSize - 1; j++)
            {
                for (int i = 1; i < gridSize - 1; i++)
                {
                    int cell = j * gridSize + i;
                    if ((cellBlock[cell] & 1) != 0) continue;
                    for (int dj = -1; dj <= 1; dj++)
                    {
                        for (int di = -1; di <= 1; di++)
                        {
                            if ((cellBlock[cell + dj * gridSize + di] & 1) != 0) cellShore[cell] = 1;
                        }
                    }
                }
            }
        }

        void MarkHalos()
        {
            for (int s = 0; s < sites.Count; s++)
            {
                PoiInfo info = sites[s].info;
                float keep = info.radius + (PieceCatalog.Themed(settings.biome, settings.generation) ? 5f : 8.5f);
                float reach = info.radius + (Hub(info.kind) ? 24f : 14f);
                int minI = Mathf.Max(0, Mathf.FloorToInt((info.position.x - reach - gridOrigin) / roadCell));
                int maxI = Mathf.Min(gridSize - 1, Mathf.FloorToInt((info.position.x + reach - gridOrigin) / roadCell));
                int minJ = Mathf.Max(0, Mathf.FloorToInt((info.position.z - reach - gridOrigin) / roadCell));
                int maxJ = Mathf.Min(gridSize - 1, Mathf.FloorToInt((info.position.z + reach - gridOrigin) / roadCell));
                for (int j = minJ; j <= maxJ; j++)
                {
                    for (int i = minI; i <= maxI; i++)
                    {
                        float x = gridOrigin + (i + 0.5f) * roadCell - info.position.x;
                        float z = gridOrigin + (j + 0.5f) * roadCell - info.position.z;
                        float distance = x * x + z * z;
                        if (distance < reach * reach) cellHalo[j * gridSize + i] = (byte)(Hub(info.kind) ? 2 : 1);
                        if (distance < keep * keep) cellBlock[j * gridSize + i] |= 2;
                    }
                }
            }
        }

        void Open(int index)
        {
            PoiSite site = sites[index];
            if (site.piece.Length > 0)
            {
                OpenPiece(index);
                return;
            }
            if (site.gateYaws != null)
            {
                OpenGates(index);
                return;
            }
            if (site.streets != null)
            {
                for (int g = 0; g < site.streets.gates.Count; g++)
                {
                    Vector2 gate = Outside(site, site.streets.gates[g]);
                    if (!GateValid(site, gate)) continue;
                    Vector2 outward = gate - site.center;
                    bool main = false;
                    for (int i = 0; i < site.streets.lines.Count; i++)
                    {
                        StreetLine line = site.streets.lines[i];
                        if (line.gate != g) continue;
                        outward = Outside(site, line.to) - Outside(site, line.from);
                        main = Mathf.Abs(line.direction.y) > 0.9f;
                    }
                    AddPort(index, gate, outward.normalized, g, main);
                }
                return;
            }
            for (int turn = 0; turn < 16; turn++)
            {
                float yaw = site.yaw + (turn % 2 == 0 ? 1f : -1f) * ((turn + 1) / 2) * 22.5f;
                var direction = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
                Vector2 gate = site.center + direction * (site.info.radius + 4f);
                if (GateValid(site, gate)) AddPort(index, gate, direction, -1, true);
            }
        }

        void AddPort(int site, Vector2 point, Vector2 outward, int gate, bool main) => AddPort(site, point, outward, gate, main, sites[site].level);

        void AddPort(int site, Vector2 point, Vector2 outward, int gate, bool main, float level)
        {
            int cell = Launch(point, outward, level, out float launch);
            if (cell < 0) return;
            ports.Add(new Port { index = ports.Count, site = site, point = point, outward = outward, cell = cell, launch = launch, level = level, gate = gate, main = main });
        }

        int Launch(Vector2 point, Vector2 outward, float height, out float reach)
        {
            float smoothReach = 0f;
            for (float d = 3f; d <= 24f; d += 3f)
            {
                Vector2 step = point + outward * d;
                int under = CellOf(step);
                if (under < 0 || cellLine[under] != 0 && launchSlack < 5f || Mathf.Abs(terrain.GetHeight(step.x, step.y) - height) > (1.6f + d * 0.22f) * launchSlack) break;
                smoothReach = d;
            }
            for (reach = 21f; reach >= 3f; reach -= 3f)
            {
                if (reach > smoothReach) continue;
                int cell = CellOf(point + outward * reach);
                if (cell >= 0 && (cellBlock[cell] & (launchSlack < 5f ? 7 : 3)) == 0 && cellLine[cell] == 0) return cell;
            }
            return -1;
        }

        float StepCost(int from, int to, float step, bool highway)
        {
            if ((cellBlock[to] & 3) != 0) return -1f;
            float grade = Mathf.Abs(cellHeight[to] - cellHeight[from]) / step;
            float steep = cellSteep[to];
            float slope = grade / (highway ? 0.05f : 0.065f);
            float cost = 1f + slope * slope * 0.5f + Mathf.Max(0f, steep - 0.08f) * (highway ? 16f : 11f);
            if (grade > gradeCap || steep > steepCap)
            {
                if (!forced) return -1f;
                cost += 20f + grade * 40f + steep * 20f;
            }
            if ((cellBlock[to] & 8) != 0) cost += laneCost;
            if (cellShore[to] != 0) cost += highway ? 5f : 2f;
            if (cellNear[to] != 0) cost *= cellNear[to] == 2 ? 3f : 1.7f;
            if (cellHalo[to] != 0) cost *= highway && cellHalo[to] == 2 ? 4f : 1.6f;
            return cost * step;
        }

        bool Slips(int cell, int di, int dj) => di != 0 && dj != 0 && (cellLine[cell + di] != 0 || cellLine[cell + dj * gridSize] != 0);

        float Bearing(Port port)
        {
            int cell = port.cell;
            for (int k = 0; k < 9 && fieldFrom[cell] >= 0; k++) cell = fieldFrom[cell];
            Vector2 toward = CellCenter(cell) - port.point;
            if (toward.sqrMagnitude < 9f) return 0f;
            return Mathf.Max(0f, 0.7f - Vector2.Dot(toward.normalized, port.outward));
        }

        void ResetField()
        {
            heap.Clear();
            for (int i = 0; i < field.Length; i++)
            {
                field[i] = float.MaxValue;
                fieldFrom[i] = -1;
            }
        }

        void Seed(int cell, float cost)
        {
            if (cost >= field[cell]) return;
            field[cell] = cost;
            fieldFrom[cell] = -1;
            Push(new HeapEntry { key = cost, cell = cell });
        }

        void SeedLine(int index)
        {
            for (int cell = 0; cell < cellLine.Length; cell++)
            {
                if (cellLine[cell] == index + 1 && (jointTight || !cellTight[cell])) Seed(cell, cellTight[cell] ? joinCost * 3f : joinCost);
            }
        }

        void Spread(bool highway)
        {
            while (heap.Count > 0)
            {
                HeapEntry current = Pop();
                int cell = current.cell;
                if (current.key > field[cell]) continue;
                int ci = cell % gridSize;
                int cj = cell / gridSize;
                for (int dj = -1; dj <= 1; dj++)
                {
                    for (int di = -1; di <= 1; di++)
                    {
                        if (di == 0 && dj == 0) continue;
                        int ni = ci + di;
                        int nj = cj + dj;
                        if (ni < 0 || nj < 0 || ni >= gridSize || nj >= gridSize) continue;
                        int next = nj * gridSize + ni;
                        if (cellLine[next] != 0 || Slips(cell, di, dj)) continue;
                        float step = StepCost(cell, next, di != 0 && dj != 0 ? roadCell * 1.4142f : roadCell, highway);
                        if (step < 0f) continue;
                        float candidate = field[cell] + step;
                        if (candidate >= field[next]) continue;
                        field[next] = candidate;
                        fieldFrom[next] = cell;
                        Push(new HeapEntry { key = candidate, cell = next });
                    }
                }
            }
        }

        void Activate(int site)
        {
            hubReady[site] = true;
            for (int i = 0; i < ports.Count; i++)
            {
                if (ports[i].site != site || ports[i].used || !ManyGates(sites[site])) continue;
                cellPort[ports[i].cell] = i + 1;
                Seed(ports[i].cell, 0f);
            }
        }

        int Root()
        {
            int best = -1;
            for (int i = 0; i < sites.Count; i++)
            {
                if (!Hub(sites[i].info.kind)) continue;
                bool any = false;
                for (int p = 0; p < ports.Count; p++) any |= ports[p].site == i && (sites[i].info.kind != PoiKind.Town || ZoneNear(ports[p].cell) == mainZone);
                if (!any) continue;
                if (sites[i].info.kind == PoiKind.Town) return i;
                if (best < 0 && ManyGates(sites[i])) best = i;
            }
            return best;
        }

        void GrowTrunk()
        {
            ResetField();
            int root = Root();
            if (root < 0) return;
            Activate(root);
            Spread(true);
            forced = false;
            while (true)
            {
                int pick = -1;
                float best = float.MaxValue;
                for (int i = 0; i < ports.Count; i++)
                {
                    if (hubReady[ports[i].site] || field[ports[i].cell] == float.MaxValue) continue;
                    float cost = field[ports[i].cell] + Bearing(ports[i]) * 170f;
                    if (cost >= best) continue;
                    best = cost;
                    pick = i;
                }
                if (pick < 0)
                {
                    bool missing = false;
                    for (int i = 0; i < ports.Count; i++) missing |= !hubReady[ports[i].site];
                    if (forced || !missing) break;
                    forced = true;
                    ResetField();
                    for (int i = 0; i < network.lines.Count; i++) SeedLine(i);
                    for (int i = 0; i < sites.Count; i++)
                    {
                        if (hubReady[i]) Activate(i);
                    }
                    Spread(true);
                    continue;
                }
                Port port = ports[pick];
                RoadLine line = LayField(port, true);
                if (line == null)
                {
                    field[port.cell] = float.MaxValue;
                    roadFailures++;
                    continue;
                }
                Activate(port.site);
                SeedLine(line.index);
                Spread(true);
            }
            forced = false;
            for (int i = 0; i < sites.Count; i++)
            {
                if (!Hub(sites[i].info.kind) || hubReady[i] || sites[i].layout == innerTrader) continue;
                roadFailures++;
                warnings.Add("Sem estrada até " + sites[i].info.name);
            }
        }

        RoadLine LayField(Port port, bool highway)
        {
            return Finish(port, Follow(port), highway ? RoadClass.Highway : RoadClass.Track, highwayWidth);
        }

        int Follow(Port port)
        {
            trace.Clear();
            int cell = port.cell;
            for (int guard = 0; cell >= 0 && guard < 4000; guard++)
            {
                trace.Add(CellCenter(cell));
                if (cellLine[cell] != 0 || cellPort[cell] != 0 && ports[cellPort[cell] - 1].site != port.site) return cell;
                int next = fieldFrom[cell];
                if (next < 0) return -1;
                int di = next % gridSize - cell % gridSize;
                int dj = next / gridSize - cell / gridSize;
                if (Slips(cell, di, dj))
                {
                    cell = cellLine[cell + di] != 0 ? cell + di : cell + dj * gridSize;
                    trace.Add(CellCenter(cell));
                    return cell;
                }
                cell = next;
            }
            return -1;
        }

        int NearestLine(Vector2 point)
        {
            int best = -1;
            float distance = 90f;
            for (int i = 0; i < network.lines.Count; i++)
            {
                if (network.lines[i].site >= 0) continue;
                float gap = network.lines[i].Nearest(point, out _);
                if (gap >= distance) continue;
                distance = gap;
                best = i;
            }
            return best;
        }

        RoadLine Finish(Port port, int goal, RoadClass type, float width)
        {
            Port other = goal >= 0 && cellPort[goal] != 0 && cellLine[goal] == 0 ? ports[cellPort[goal] - 1] : null;
            int main = other != null ? -1 : goal >= 0 && cellLine[goal] != 0 ? cellLine[goal] - 1 : NearestLine(trace[trace.Count - 1]);
            if (other == null && main < 0) return null;
            Settle(port);
            var line = new RoadLine { kind = type, width = width, startSite = port.site };
            var joint = new RoadJoint { main = -1 };
            bool crossed = false;
            for (int attempt = 0; attempt < 5; attempt++)
            {
                Head(port, line, out List<Vector2> head);
                List<Vector2> tail;
                line.endSite = -1;
                line.endWidth = 0f;
                line.endFlat = 0f;
                if (other != null)
                {
                    Settle(other);
                    Head(other, line, out tail);
                    line.endSite = other.site;
                    line.endLevel = sites[other.site].level;
                    line.endTip = line.startTip;
                    line.endWidth = line.startWidth;
                    line.endFlat = line.startFlat;
                    Head(port, line, out head);
                }
                else
                {
                    Trim(network.lines[main]);
                    Vector2 near = trace[Mathf.Max(0, trace.Count - 6)];
                    if (!FindJoint(main, near, trace[trace.Count - 1], type, attempt == 0 ? 24f : 11f, out joint, out tail)) return null;
                    line.endTip = RoadTip.Joint;
                }
                tail.Reverse();
                Shape(head, tail, type);
                line.points = shaped.ToArray();
                line.Measure();
                if (other == null) Unhook(port, line, main, ref joint);
                crossed = Crossed(line, other == null ? main : -1, out int hit, out float at);
                if (!crossed) break;
                main = hit;
                other = null;
                trace.Clear();
                for (int i = 0; i < line.points.Length && line.along[i] < Mathf.Max(at - 5f, 6f); i += 2) trace.Add(line.points[i]);
            }
            if (crossed && type != RoadClass.Highway) return null;
            if (spare && Tightest(line) < (sites[port.site].info.kind == PoiKind.Town ? 9f : 14f)) return null;
            network.Add(line);
            roadLines.Add(line.points);
            roadLength += line.length;
            port.used = true;
            cellPort[port.cell] = 0;
            if (other != null)
            {
                other.used = true;
                cellPort[other.cell] = 0;
            }
            else
            {
                joint.arm = line.index;
                network.Join(joint);
                if (type == RoadClass.Highway && Splice(network.joints.Count - 1)) return line;
                Tighten(joint.main);
            }
            Mark(line);
            return line;
        }

        void Trim(RoadLine road)
        {
            float reach = road.width * 0.5f + 13f;
            for (int i = 1; i + 1 < trace.Count; i++)
            {
                if (road.Nearest(trace[i], out _, reach) >= reach) continue;
                trace.RemoveRange(i + 1, trace.Count - i - 1);
                return;
            }
        }

        static float Tightest(RoadLine line)
        {
            float worst = float.MaxValue;
            for (float s = 6f; s < line.length - 6f; s += 2f)
            {
                float turn = Vector2.Angle(line.Direction(s - 4f), line.Direction(s + 4f)) * Mathf.Deg2Rad;
                if (turn > 0.001f) worst = Mathf.Min(worst, 8f / turn);
            }
            return worst;
        }

        bool Splice(int index)
        {
            RoadJoint joint = network.joints[index];
            RoadLine road = network.lines[joint.main];
            RoadLine arm = network.lines[joint.arm];
            if (settings.biome == Biome.Cavern || road.startSite < 0 || sites[road.startSite].streets != null || road.startTip != RoadTip.Compound && road.startTip != RoadTip.Yard) return false;
            float gate = road.startFlat;
            if (joint.along - gate > 95f || road.length - joint.along < 60f || arm.length < 60f) return false;
            for (int j = 0; j < road.joints.Count; j++)
            {
                if (road.joints[j] != index && network.joints[road.joints[j]].along < joint.along + 45f) return false;
            }
            Vector2 leaving = road.Direction(joint.along);
            Vector2 coming = arm.Direction(Mathf.Max(0f, arm.length - 34f));
            if (Vector2.Dot(leaving, coming) < 0.05f) return false;
            var path = new List<Vector2>();
            float cutArm = arm.length - Mathf.Min(30f, arm.length * 0.4f);
            float cutRoad = joint.along + 26f;
            for (int i = 0; i < arm.points.Length && arm.along[i] < cutArm; i++) path.Add(arm.points[i]);
            for (int i = 0; i < road.points.Length; i++)
            {
                if (road.along[i] > cutRoad) path.Add(road.points[i]);
            }
            Resample(path, origins, 6f);
            shaped.Clear();
            shaped.AddRange(origins);
            locked.Clear();
            float at = 0f;
            for (int i = 0; i < shaped.Count; i++)
            {
                if (i > 0) at += Vector2.Distance(shaped[i - 1], shaped[i]);
                locked.Add(at < cutArm - 45f || at > cutArm + 75f || i == 0 || i == shaped.Count - 1);
            }
            for (int round = 0; round < 60; round++)
            {
                for (int i = 1; i < shaped.Count - 1; i++)
                {
                    if (!locked[i]) shaped[i] = Vector2.Lerp(shaped[i], (shaped[i - 1] + shaped[i + 1]) * 0.5f, 0.5f);
                }
            }
            Relieve(32f);
            Round();
            Vector2[] through = shaped.ToArray();
            for (int i = 0; i < through.Length; i++)
            {
                int cell = CellOf(through[i]);
                if (cell < 0 || (cellBlock[cell] & 1) != 0 || Vector2.Distance(through[i], sites[road.startSite].center) < sites[road.startSite].info.radius + 9f) return false;
            }
            Vector2[] approach = road.points;
            float[] approachAlong = road.along;
            RoadTip tip = road.startTip;
            float startWidth = road.startWidth;
            float startFlat = road.startFlat;
            float startLevel = road.startLevel;
            int site = road.startSite;
            for (int cell = 0; cell < cellLine.Length; cell++)
            {
                if (cellLine[cell] == road.index + 1) cellLine[cell] = 0;
            }
            roadLength -= road.length + arm.length;
            road.points = through;
            road.startSite = arm.startSite;
            road.startTip = arm.startTip;
            road.startWidth = arm.startWidth;
            road.startFlat = arm.startFlat;
            road.startLevel = arm.startLevel;
            road.Measure();
            for (int j = 0; j < road.joints.Count; j++)
            {
                RoadJoint other = network.joints[road.joints[j]];
                if (road.joints[j] == index) continue;
                road.Nearest(other.point, out other.along);
                other.point = road.PointAt(other.along, out _);
                network.joints[road.joints[j]] = other;
            }
            road.joints.Remove(index);
            network.joints.RemoveAt(index);
            var head = new List<Vector2>();
            trace.Clear();
            for (int i = 0; i < approach.Length; i++)
            {
                if (approachAlong[i] <= gate + 2f) head.Add(approach[i]);
                else if (approachAlong[i] < joint.along) trace.Add(approach[i]);
            }
            Vector2 last = head[head.Count - 1];
            road.Nearest(last, out float closest);
            trace.Add(Vector2.Lerp(last, road.PointAt(closest, out _), 0.6f));
            if (!FindJoint(road.index, last, trace[trace.Count - 1], RoadClass.Highway, 24f, out joint, out List<Vector2> tail)) return false;
            for (int i = trace.Count - 1; i >= 0; i--)
            {
                if (Vector2.Distance(trace[i], joint.point) < 12f || road.Nearest(trace[i], out _) < 12f) trace.RemoveAt(i);
            }
            tail.Reverse();
            Shape(head, tail, RoadClass.Highway);
            arm.points = shaped.ToArray();
            arm.startSite = site;
            arm.startTip = tip;
            arm.startWidth = startWidth;
            arm.startFlat = startFlat;
            arm.startLevel = startLevel;
            arm.width = 7f;
            arm.Measure();
            roadLength += road.length + arm.length;
            joint.arm = arm.index;
            network.Join(joint);
            Mark(road);
            Mark(arm);
            return true;
        }

        bool Crossed(RoadLine line, int main, out int hit, out float at)
        {
            hit = -1;
            at = 0f;
            for (int k = 0; k + 1 < line.points.Length; k++)
            {
                Vector2 a = line.points[k];
                Vector2 r = line.points[k + 1] - a;
                for (int i = 0; i < network.lines.Count; i++)
                {
                    RoadLine other = network.lines[i];
                    if (other.site >= 0) continue;
                    for (int j = 0; j + 1 < other.points.Length; j++)
                    {
                        Vector2 b = other.points[j];
                        if ((b - a).sqrMagnitude > 64f) continue;
                        Vector2 q = other.points[j + 1] - b;
                        float cross = r.x * q.y - r.y * q.x;
                        if (Mathf.Abs(cross) < 0.00001f) continue;
                        Vector2 gap = b - a;
                        float t = (gap.x * q.y - gap.y * q.x) / cross;
                        float u = (gap.x * r.y - gap.y * r.x) / cross;
                        if (t < 0f || t > 1f || u < 0f || u > 1f) continue;
                        at = line.along[k] + r.magnitude * t;
                        if (i == main && line.length - at < 1.2f) continue;
                        hit = i;
                        return true;
                    }
                }
            }
            return false;
        }

        void Settle(Port port)
        {
            PoiSite site = sites[port.site];
            if (site.streets != null) return;
            if (site.gateYaws != null || site.piece.Length > 0)
            {
                if (!site.gates.Contains(port.point)) site.gates.Add(port.point);
                return;
            }
            if (site.info.kind != PoiKind.FishingCamp) site.yaw = Mathf.Atan2(port.outward.x, port.outward.y) * Mathf.Rad2Deg;
            site.gates.Clear();
            site.gates.Add(port.point);
            for (int i = ports.Count - 1; i >= 0; i--)
            {
                if (ports[i].site == port.site && ports[i] != port) ports[i].used = true;
            }
        }

        void Head(Port port, RoadLine line, out List<Vector2> points)
        {
            points = new List<Vector2>();
            PoiSite site = sites[port.site];
            line.startLevel = port.level;
            line.startFlat = 10f;
            if (site.piece.Length > 0)
            {
                PieceHead(site, port, line, points);
                return;
            }
            if (site.streets != null)
            {
                StreetLine street = StreetOf(site, port.gate);
                bool slab = street.half > 0f && site.info.kind == PoiKind.Town;
                Vector2 begin = slab ? Outside(site, street.from) : port.point;
                points.Add(begin);
                if (slab) points.Add(port.point);
                points.Add(port.point + port.outward * Mathf.Min(8f, port.launch));
                line.startWidth = TownExitWidth(site, port.gate);
                line.startTip = slab && settings.biome != Biome.Desert ? RoadTip.Slab : RoadTip.Flush;
                line.startFlat = slab ? 14f : 8f;
                return;
            }
            float depth = site.info.kind == PoiKind.Castle || site.info.kind == PoiKind.Town ? gateDriveway : !settings.sounding && StopsOutside(site) ? 3f : Driveway(site.info.kind, site.info.radius, settings.biome);
            points.Add(port.point - port.outward * depth);
            points.Add(port.point - port.outward * (depth * 0.5f));
            points.Add(port.point);
            points.Add(port.point + port.outward * Mathf.Min(site.info.kind == PoiKind.Military || site.info.kind == PoiKind.Trader ? 8f : 4f, port.launch));
            line.startFlat = depth + 1f;
            line.startTip = site.info.kind == PoiKind.Military || site.info.kind == PoiKind.Airfield ? RoadTip.Compound : site.info.kind == PoiKind.GasStation ? RoadTip.Pumps : RoadTip.Yard;
            line.startWidth = site.info.kind == PoiKind.Military || site.info.kind == PoiKind.Airfield ? 5.6f : site.info.kind == PoiKind.GasStation ? 11.5f : 0f;
        }

        static StreetLine StreetOf(PoiSite site, int gate)
        {
            for (int i = 0; i < site.streets.lines.Count; i++)
            {
                if (site.streets.lines[i].gate == gate) return site.streets.lines[i];
            }
            return default;
        }

        static float TownExitWidth(PoiSite site, int gate)
        {
            StreetLine exit = StreetOf(site, gate);
            if (site.info.kind != PoiKind.Town) return exit.half * 2f;
            for (int i = 0; i < site.streets.lines.Count; i++)
            {
                StreetLine line = site.streets.lines[i];
                if (line.paved && (Vector2.Distance(line.from, exit.from) < 0.6f || Vector2.Distance(line.to, exit.from) < 0.6f)) return line.half * 2f;
            }
            return exit.half * 2f;
        }

        static bool Cuts(RoadLine road, Vector2 from, Vector2 to, float along)
        {
            Vector2 r = to - from;
            for (int j = 0; j + 1 < road.points.Length; j++)
            {
                if (Mathf.Abs(road.along[j] - along) < 7f) continue;
                Vector2 q = road.points[j + 1] - road.points[j];
                float cross = r.x * q.y - r.y * q.x;
                if (Mathf.Abs(cross) < 0.00001f) continue;
                Vector2 gap = road.points[j] - from;
                float t = (gap.x * q.y - gap.y * q.x) / cross;
                float u = (gap.x * r.y - gap.y * r.x) / cross;
                if (t >= 0f && t <= 1f && u >= 0f && u <= 1f) return true;
            }
            return false;
        }

        bool FindJoint(
            int main,
            Vector2 from,
            Vector2 hint,
            RoadClass type,
            float keep,
            out RoadJoint joint,
            out List<Vector2> tail)
        {
            RoadLine road = network.lines[main];
            tail = new List<Vector2>();
            joint = new RoadJoint { main = main };
            road.Nearest(from, out float first);
            road.Nearest(hint, out float second);
            float ideal = Mathf.Lerp(first, second, 0.25f);
            float ends = Mathf.Min(keep, road.length * 0.42f);
            float bestScore = float.MaxValue;
            for (int k = 0; k <= 36 + road.joints.Count; k++)
            {
                float s = k > 36 ? network.joints[road.joints[k - 37]].along : ideal + (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 3f;
                if (k > 36 && Mathf.Abs(s - ideal) > 57f) continue;
                if (s < ends || s > road.length - ends) continue;
                float score = Mathf.Abs(s - ideal);
                Vector2 point = road.PointAt(s, out Vector2 tangent);
                var normal = new Vector2(tangent.y, -tangent.x);
                int side = Vector2.Dot(from - point, normal) >= 0f ? 1 : -1;
                bool clash = false;
                for (int j = 0; j < road.joints.Count && !clash; j++)
                {
                    RoadJoint other = network.joints[road.joints[j]];
                    float gap = Mathf.Abs(other.along - s);
                    if (other.side == side) clash = gap < (jointTight ? jointGap * 0.6f : jointGap);
                    else if (gap < (jointTight ? 9f : 18f) && gap > 0.01f) clash = true;
                }
                if (clash) continue;
                float bend = Vector2.Angle(road.Direction(Mathf.Max(0f, s - 9f)), road.Direction(Mathf.Min(road.length, s + 9f)));
                score += Mathf.Max(0f, bend - 6f) * 0.8f;
                Vector2 arm = normal * side;
                Vector2 toward = from - point;
                float lean = toward.sqrMagnitude > 1f ? Vector2.Angle(arm, toward) : 0f;
                score += Mathf.Max(0f, lean - 15f) * 0.7f;
                Vector2 front = point + arm * 16f;
                int cell = CellOf(front);
                if (cell < 0 || (cellBlock[cell] & 3) != 0) score += 60f;
                if (score >= bestScore) continue;
                if (Cuts(road, from, front, s)) score += 90f;
                if (score >= bestScore) continue;
                bestScore = score;
                joint.along = s;
                joint.side = side;
                joint.point = point;
                tail.Clear();
                tail.Add(point);
                tail.Add(point + arm * (road.width * 0.5f + (type == RoadClass.Track ? 2f : 4f)));
            }
            if (bestScore == float.MaxValue)
            {
                for (int j = 0; j < road.joints.Count; j++)
                {
                    RoadJoint other = network.joints[road.joints[j]];
                    Vector2 point = road.PointAt(other.along, out Vector2 tangent);
                    var normal = new Vector2(tangent.y, -tangent.x);
                    int side = Vector2.Dot(from - point, normal) >= 0f ? 1 : -1;
                    bool free = other.side != side;
                    for (int k = 0; k < road.joints.Count; k++) free &= network.joints[road.joints[k]].side != side || Mathf.Abs(network.joints[road.joints[k]].along - other.along) > jointGap;
                    float score = Mathf.Abs(other.along - ideal);
                    if (!free || score >= bestScore) continue;
                    bestScore = score;
                    Vector2 arm = normal * side;
                    joint.along = other.along;
                    joint.side = side;
                    joint.point = point;
                    tail.Clear();
                    tail.Add(point);
                    tail.Add(point + arm * (road.width * 0.5f + (type == RoadClass.Track ? 2f : 4f)));
                }
            }
            return bestScore < float.MaxValue;
        }

        void Shape(List<Vector2> head, List<Vector2> tail, RoadClass type)
        {
            bool highway = type != RoadClass.Track;
            Vector2 start = head[head.Count - 1];
            Vector2 finish = tail[0];
            points.Clear();
            points.Add(start);
            for (int i = 0; i < trace.Count; i++)
            {
                if ((trace[i] - start).magnitude < 9f || (trace[i] - finish).magnitude < 14f) continue;
                points.Add(trace[i]);
            }
            points.Add(finish);
            Pull(highway);
            smooth.Clear();
            smooth.AddRange(head);
            for (int i = 1; i < points.Count - 1; i++) smooth.Add(points[i]);
            smooth.AddRange(tail);
            float headLength = Span(head);
            float tailLength = Span(tail);
            Resample(smooth, origins, 6f);
            shaped.Clear();
            shaped.AddRange(origins);
            locked.Clear();
            float total = Span(origins);
            float at = 0f;
            for (int i = 0; i < origins.Count; i++)
            {
                if (i > 0) at += Vector2.Distance(origins[i - 1], origins[i]);
                locked.Add(at < headLength - 1f || at > total - tailLength - 1f);
            }
            int rounds = highway ? 130 : 60;
            float drift = highway ? 20f : 12f;
            for (int round = 0; round < rounds; round++)
            {
                for (int i = 1; i < shaped.Count - 1; i++)
                {
                    if (locked[i]) continue;
                    Vector2 middle = (shaped[i - 1] + shaped[i + 1]) * 0.5f;
                    Vector2 wanted = Vector2.Lerp(shaped[i], middle, 0.55f);
                    Vector2 offset = wanted - origins[i];
                    if (offset.sqrMagnitude > drift * drift) wanted = origins[i] + offset.normalized * drift;
                    if (Fits(shaped[i], wanted)) shaped[i] = wanted;
                }
            }
            Relieve(highway ? 26f : 11f);
            Round();
        }

        void Round()
        {
            origins.Clear();
            origins.AddRange(shaped);
            for (int pass = 0; pass < 2; pass++)
            {
                shaped.Clear();
                shaped.Add(origins[0]);
                for (int i = 0; i < origins.Count - 1; i++)
                {
                    if (i > 0) shaped.Add(Vector2.Lerp(origins[i], origins[i + 1], 0.25f));
                    if (i < origins.Count - 2) shaped.Add(Vector2.Lerp(origins[i], origins[i + 1], 0.75f));
                }
                shaped.Add(origins[origins.Count - 1]);
                origins.Clear();
                origins.AddRange(shaped);
            }
            Resample(origins, shaped, 2.5f);
        }

        void Relieve(float radius)
        {
            for (int round = 0; round < 400; round++)
            {
                bool any = false;
                for (int i = 1; i < shaped.Count - 1; i++)
                {
                    Vector2 before = shaped[i - 1];
                    Vector2 middle = shaped[i];
                    Vector2 after = shaped[i + 1];
                    float half = Vector2.Distance(before, after) * 0.5f;
                    float allowed = half * half / (2f * radius);
                    Vector2 bow = (before + after) * 0.5f - middle;
                    float size = bow.magnitude;
                    if (size <= allowed * 1.02f || size < 0.001f) continue;
                    float free = locked[i] ? 0f : 1f;
                    float freeBefore = locked[i - 1] ? 0f : 1f;
                    float freeAfter = locked[i + 1] ? 0f : 1f;
                    float total = free + (freeBefore + freeAfter) * 0.25f;
                    if (total <= 0f) continue;
                    Vector2 push = bow * ((size - allowed) / size / total * 0.8f);
                    any |= Nudge(i, push * free);
                    any |= Nudge(i - 1, push * (-0.5f * freeBefore));
                    any |= Nudge(i + 1, push * (-0.5f * freeAfter));
                }
                if (!any) return;
            }
        }

        bool Nudge(int index, Vector2 push)
        {
            if (push.sqrMagnitude < 0.000001f) return false;
            Vector2 wanted = shaped[index] + push;
            int cell = CellOf(wanted);
            int previous = CellOf(shaped[index]);
            if (cell < 0 || previous >= 0 && cell != previous && ((cellBlock[cell] & 3) != 0 && (cellBlock[previous] & 3) == 0 || cellLine[cell] != 0 && cellLine[previous] == 0)) return false;
            shaped[index] = wanted;
            return true;
        }

        bool Fits(Vector2 from, Vector2 to)
        {
            int cell = CellOf(to);
            if (cell < 0) return false;
            int previous = CellOf(from);
            if (cell == previous) return true;
            if ((cellBlock[cell] & 3) != 0 && (cellBlock[previous] & 3) == 0) return false;
            if (cellShore[cell] > cellShore[previous]) return false;
            return cellSteep[cell] < Mathf.Max(0.45f, cellSteep[previous] + 0.08f) && (cellLine[cell] == 0 || cellLine[previous] != 0);
        }

        static float Span(List<Vector2> list)
        {
            float sum = 0f;
            for (int i = 1; i < list.Count; i++) sum += Vector2.Distance(list[i - 1], list[i]);
            return sum;
        }

        static void Resample(List<Vector2> source, List<Vector2> target, float spacing)
        {
            target.Clear();
            float total = Span(source);
            int count = Mathf.Max(2, Mathf.RoundToInt(total / spacing));
            float gap = total / count;
            target.Add(source[0]);
            float carry = 0f;
            float next = gap;
            for (int i = 1; i < source.Count && target.Count < count; i++)
            {
                float length = Vector2.Distance(source[i - 1], source[i]);
                while (next <= carry + length + 0.0001f && target.Count < count)
                {
                    target.Add(Vector2.Lerp(source[i - 1], source[i], length > 0f ? (next - carry) / length : 0f));
                    next += gap;
                }
                carry += length;
            }
            target.Add(source[source.Count - 1]);
        }

        void Pull(bool highway)
        {
            if (points.Count < 3) return;
            smooth.Clear();
            smooth.Add(points[0]);
            int anchor = 0;
            while (anchor < points.Count - 1)
            {
                int next = anchor + 1;
                for (int j = Mathf.Min(points.Count - 1, anchor + (highway ? 22 : 9)); j > anchor + 1; j--)
                {
                    if (!Straight(points[anchor], points[j], highway)) continue;
                    next = j;
                    break;
                }
                smooth.Add(points[next]);
                anchor = next;
            }
            points.Clear();
            points.AddRange(smooth);
        }

        bool Straight(Vector2 from, Vector2 to, bool highway)
        {
            float length = Vector2.Distance(from, to);
            int samples = Mathf.Max(2, Mathf.CeilToInt(length / 4f));
            float start = terrain.GetHeight(from.x, from.y);
            float finish = terrain.GetHeight(to.x, to.y);
            float previous = start;
            for (int i = 1; i <= samples; i++)
            {
                float t = i / (float)samples;
                Vector2 point = Vector2.Lerp(from, to, t);
                int cell = CellOf(point);
                if (cell < 0) return false;
                bool inside = i > 1 && i < samples - 1;
                if (inside && ((cellBlock[cell] & 3) != 0 || cellSteep[cell] > 0.36f || cellShore[cell] != 0 || cellNear[cell] != 0)) return false;
                float height = terrain.GetHeight(point.x, point.y);
                if (Mathf.Abs(height - Mathf.Lerp(start, finish, t)) > (highway ? 2.4f : 1.8f)) return false;
                if (Mathf.Abs(height - previous) > length / samples * 0.26f) return false;
                previous = height;
            }
            return Mathf.Abs(finish - start) < length * (highway ? 0.1f : 0.13f);
        }

        void Mark(RoadLine line)
        {
            for (float s = 0f; s <= line.length; s += 1.5f)
            {
                Vector2 point = line.PointAt(s, out Vector2 tangent);
                var normal = new Vector2(tangent.y, -tangent.x);
                for (int k = -1; k <= 1; k++)
                {
                    int cell = CellOf(point + normal * (k * 2.6f));
                    if (cell < 0 || cellLine[cell] != 0 && (k != 0 || cellLine[cell] != line.index + 1)) continue;
                    cellLine[cell] = line.index + 1;
                    cellAlong[cell] = s;
                }
                for (int k = -6; k <= 6; k++)
                {
                    int beside = CellOf(point + normal * (k * 5.5f));
                    if (beside >= 0) cellNear[beside] = (byte)Mathf.Max(cellNear[beside], k >= -3 && k <= 3 ? 2 : 1);
                }
            }
            Tighten(line.index);
        }

        void Tighten(int index)
        {
            RoadLine line = network.lines[index];
            for (int cell = 0; cell < cellLine.Length; cell++)
            {
                if (cellLine[cell] != index + 1) continue;
                float s = cellAlong[cell];
                bool tight = s < 24f || line.length - s < 24f;
                for (int j = 0; j < line.joints.Count && !tight; j++) tight = Mathf.Abs(network.joints[line.joints[j]].along - s) < 14f;
                cellTight[cell] = tight;
            }
        }

        void LinkSpares()
        {
            for (int pass = 0; pass < 5; pass++)
            {
                for (int i = 0; i < ports.Count; i++)
                {
                    Port port = ports[i];
                    PoiSite site = sites[port.site];
                    if (port.used || !ManyGates(site) || !hubReady[port.site]) continue;
                    bool town = site.info.kind == PoiKind.Town;
                    if (town != (pass != 2) || town && port.main != (pass % 3 == 0)) continue;
                    if (town && !port.main && Facing(port)) continue;
                    relaxed = pass > 2;
                    if (relaxed && Exits(port.site) >= 3) continue;
                    Travel(port.site);
                    if (!SearchOut(port, town ? 2200f : 1200f, out int goal)) continue;
                    spare = true;
                    if (Finish(port, goal, RoadClass.Highway, highwayWidth) != null) spareLinks++;
                    spare = false;
                }
            }
        }

        int Exits(int site)
        {
            int count = 0;
            for (int i = 0; i < ports.Count; i++) count += ports[i].site == site && ports[i].used ? 1 : 0;
            return count;
        }

        bool Facing(Port port)
        {
            for (int i = 0; i < ports.Count; i++)
            {
                if (ports[i] != port && ports[i].used && ports[i].site == port.site && Vector2.Dot(ports[i].outward, port.outward) > 0.9f) return true;
            }
            return false;
        }

        bool Useful(Port port, int cell)
        {
            if (cellLine[cell] == 0) return cellPort[cell] != 0 && ports[cellPort[cell] - 1].site != port.site && !ports[cellPort[cell] - 1].used;
            if (cellTight[cell]) return false;
            RoadLine line = network.lines[cellLine[cell] - 1];
            bool town = sites[port.site].info.kind == PoiKind.Town;
            float path = gScore[cell] / 1.35f;
            return TravelTo(line, cellAlong[cell]) > (relaxed ? 70f : town ? 90f + path * 0.5f : 110f + path * 1.5f);
        }

        void Travel(int site)
        {
            int count = sites.Count + network.joints.Count;
            travel = new float[count];
            var done = new bool[count];
            for (int i = 0; i < count; i++) travel[i] = float.MaxValue;
            travel[site] = 0f;
            for (int step = 0; step < count; step++)
            {
                int best = -1;
                for (int i = 0; i < count; i++)
                {
                    if (!done[i] && travel[i] < float.MaxValue && (best < 0 || travel[i] < travel[best])) best = i;
                }
                if (best < 0) return;
                done[best] = true;
                for (int l = 0; l < network.lines.Count; l++)
                {
                    RoadLine line = network.lines[l];
                    if (line.site >= 0) continue;
                    float here = float.NaN;
                    if (line.startSite == best) here = 0f;
                    else if (line.endSite == best || best >= sites.Count && network.joints[best - sites.Count].arm == l) here = line.length;
                    else if (best >= sites.Count && network.joints[best - sites.Count].main == l) here = network.joints[best - sites.Count].along;
                    if (float.IsNaN(here)) continue;
                    if (line.startSite >= 0) Relax(line.startSite, travel[best] + here);
                    if (line.endSite >= 0) Relax(line.endSite, travel[best] + line.length - here);
                    for (int j = 0; j < line.joints.Count; j++) Relax(sites.Count + line.joints[j], travel[best] + Mathf.Abs(network.joints[line.joints[j]].along - here));
                    for (int j = 0; j < network.joints.Count; j++)
                    {
                        if (network.joints[j].arm == l) Relax(sites.Count + j, travel[best] + line.length - here);
                    }
                }
            }
        }

        void Relax(int node, float distance)
        {
            if (distance < travel[node]) travel[node] = distance;
        }

        float TravelTo(RoadLine line, float s)
        {
            float best = float.MaxValue;
            if (line.startSite >= 0) best = Mathf.Min(best, travel[line.startSite] + s);
            if (line.endSite >= 0) best = Mathf.Min(best, travel[line.endSite] + line.length - s);
            for (int j = 0; j < line.joints.Count; j++) best = Mathf.Min(best, travel[sites.Count + line.joints[j]] + Mathf.Abs(network.joints[line.joints[j]].along - s));
            for (int j = 0; j < network.joints.Count; j++)
            {
                if (network.joints[j].arm == line.index) best = Mathf.Min(best, travel[sites.Count + j] + line.length - s);
            }
            return best;
        }

        bool SearchOut(Port port, float limit, out int goal)
        {
            goal = -1;
            searchStamp++;
            heap.Clear();
            gScore[port.cell] = 0f;
            parent[port.cell] = -1;
            seen[port.cell] = searchStamp;
            Push(new HeapEntry { key = 0f, cell = port.cell });
            while (heap.Count > 0)
            {
                HeapEntry current = Pop();
                int cell = current.cell;
                if (closed[cell] == searchStamp) continue;
                closed[cell] = searchStamp;
                if (current.key > limit) return false;
                if (cell != port.cell && (cellLine[cell] != 0 || cellPort[cell] != 0))
                {
                    if (Useful(port, cell))
                    {
                        goal = cell;
                        trace.Clear();
                        for (int c = cell; c >= 0; c = parent[c]) trace.Add(CellCenter(c));
                        trace.Reverse();
                        return true;
                    }
                    if (cellLine[cell] != 0) continue;
                }
                int ci = cell % gridSize;
                int cj = cell / gridSize;
                for (int dj = -1; dj <= 1; dj++)
                {
                    for (int di = -1; di <= 1; di++)
                    {
                        if (di == 0 && dj == 0) continue;
                        int ni = ci + di;
                        int nj = cj + dj;
                        if (ni < 0 || nj < 0 || ni >= gridSize || nj >= gridSize) continue;
                        int next = nj * gridSize + ni;
                        if (closed[next] == searchStamp || Slips(cell, di, dj)) continue;
                        float step = StepCost(cell, next, di != 0 && dj != 0 ? roadCell * 1.4142f : roadCell, true);
                        if (step < 0f) continue;
                        float candidate = gScore[cell] + step;
                        if (seen[next] == searchStamp && candidate >= gScore[next]) continue;
                        seen[next] = searchStamp;
                        gScore[next] = candidate;
                        parent[next] = cell;
                        Push(new HeapEntry { key = candidate, cell = next });
                    }
                }
            }
            return false;
        }

        void Branches()
        {
            System.Array.Clear(cellPort, 0, cellPort.Length);
            ResetField();
            for (int i = 0; i < network.lines.Count; i++) SeedLine(i);
            Spread(false);
            ports.Clear();
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                PoiKindSpec spec = Spec(site.info.kind, settings.biome);
                if (Hub(site.info.kind) || spec.road == 0) continue;
                if (site.piece.Length > 0)
                {
                    OpenPiece(i);
                    continue;
                }
                if (site.gateYaws != null)
                {
                    OpenGates(i);
                    continue;
                }
                bool back = site.info.kind == PoiKind.FishingCamp;
                float facing = back ? site.yaw + 180f : site.yaw;
                for (int turn = 0; turn < (back ? 3 : 16); turn++)
                {
                    float yaw = facing + (turn % 2 == 0 ? 1f : -1f) * ((turn + 1) / 2) * 22.5f;
                    var direction = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
                    Vector2 gate = site.center + direction * (site.info.radius + 4f);
                    if (GateValid(site, gate)) AddPort(i, gate, direction, -1, true);
                }
            }
            var tried = new HashSet<Port>();
            while (true)
            {
                int pick = -1;
                float best = float.MaxValue;
                for (int i = 0; i < ports.Count; i++)
                {
                    PoiKind wanted = sites[ports[i].site].info.kind;
                    if (hubReady[ports[i].site] || ports[i].used || field[ports[i].cell] >= (wanted == PoiKind.Cabin || wanted == PoiKind.FishingCamp ? 1500f : 3200f)) continue;
                    float cost = field[ports[i].cell] + Bearing(ports[i]) * 45f;
                    if (cost >= best) continue;
                    best = cost;
                    pick = i;
                }
                if (pick < 0) break;
                Port port = ports[pick];
                PoiKind kind = sites[port.site].info.kind;
                RoadClass type = BranchClass(kind, Spec(kind, settings.biome).road);
                RoadLine line = Finish(port, Follow(port), type, BranchWidth(kind, type));
                if (line == null)
                {
                    if (settings.generation >= 3) Reopen(port, tried);
                    port.used = true;
                    continue;
                }
                hubReady[port.site] = true;
                SeedLine(line.index);
                Spread(false);
            }
            for (int i = 0; i < sites.Count; i++)
            {
                if ((sites[i].info.kind == PoiKind.Airfield || WideZone(sites[i].info.kind) || sites[i].piece.Length > 0 && !Roadless(sites[i])) && !Reached(i)) Insist(i);
                if (settings.biome == Biome.Tundra && sites[i].piece.Length > 0 && !FixedYaw(sites[i]) && !Roadless(sites[i]) && !Reached(i)) Swing(i);
            }
        }

        void Swing(int index)
        {
            PoiSite site = sites[index];
            float before = site.yaw;
            int told = warnings.Count;
            for (int turn = 1; turn < 12 && !Reached(index); turn++)
            {
                site.yaw = before + (turn % 2 == 0 ? -1f : 1f) * ((turn + 1) / 2) * 30f;
                ports.RemoveAll(port => port.site == index);
                Insist(index);
            }
            if (!Reached(index)) site.yaw = before;
            else warnings.RemoveRange(Mathf.Max(0, told - 1), warnings.Count - Mathf.Max(0, told - 1));
        }

        bool Reached(int site)
        {
            for (int i = 0; i < network.lines.Count; i++)
            {
                if (network.lines[i].startSite == site || network.lines[i].endSite == site) return true;
            }
            return false;
        }

        void Reopen(Port port, HashSet<Port> tried)
        {
            tried.Add(port);
            for (int i = 0; i < ports.Count; i++)
            {
                if (ports[i].site == port.site) ports[i].used = tried.Contains(ports[i]);
            }
        }

        void OpenWide(int index)
        {
            PoiSite site = sites[index];
            if (site.piece.Length > 0)
            {
                OpenPiece(index);
                return;
            }
            if (site.gateYaws != null)
            {
                OpenGates(index);
                return;
            }
            for (int turn = 0; turn < 16; turn++)
            {
                float yaw = site.yaw + turn * 22.5f;
                var direction = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
                Vector2 gate = site.center + direction * (site.info.radius + 4f);
                float height = terrain.GetHeight(gate.x, gate.y);
                if (GateValid(site, gate) && Mathf.Abs(height - site.level) < wideClimb) AddPort(index, gate, direction, -1, true, height);
            }
        }

        void FaceLevel(PoiSite site)
        {
            float best = float.MaxValue;
            float pick = site.yaw;
            for (int turn = 0; turn < 32; turn++)
            {
                float yaw = site.yaw + turn * 11.25f;
                var direction = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
                Vector2 gate = site.center + direction * (site.info.radius + 4f);
                if (!GateValid(site, gate)) continue;
                float gap = Mathf.Abs(terrain.GetHeight(gate.x, gate.y) - site.level);
                if (gap >= best) continue;
                best = gap;
                pick = yaw;
            }
            site.yaw = pick;
        }

        void Insist(int site)
        {
            PoiKind kind = sites[site].info.kind;
            RoadClass type = BranchClass(kind, Spec(kind, settings.biome).road);
            forced = true;
            ResetField();
            for (int i = 0; i < network.lines.Count; i++) SeedLine(i);
            Spread(false);
            for (int i = 0; i < ports.Count; i++) ports[i].used &= ports[i].site != site;
            if (WideZone(kind)) OpenWide(site);
            else if (sites[site].piece.Length > 0 && !ports.Exists(port => port.site == site)) OpenPiece(site);
            var tried = new HashSet<Port>();
            while (!Reached(site))
            {
                Port best = null;
                float least = float.MaxValue;
                for (int i = 0; i < ports.Count; i++)
                {
                    if (ports[i].site != site || ports[i].used || field[ports[i].cell] == float.MaxValue) continue;
                    float cost = field[ports[i].cell] + Bearing(ports[i]) * 45f;
                    if (cost >= least) continue;
                    least = cost;
                    best = ports[i];
                }
                if (best == null) break;
                RoadLine line = Finish(best, Follow(best), type, BranchWidth(kind, type));
                if (line == null) Reopen(best, tried);
                else hubReady[site] = true;
            }
            if (sites[site].piece.Length > 0 && !Reached(site) && !jointTight)
            {
                jointTight = true;
                Insist(site);
                jointTight = false;
                forced = false;
                return;
            }
            if (sites[site].piece.Length > 0 && !Reached(site))
            {
                var tells = new System.Text.StringBuilder();
                foreach (Port port in ports) if (port.site == site) tells.Append($" porta {port.gate} campo {(field[port.cell] == float.MaxValue ? -1f : field[port.cell]):0} usada {port.used} tentada {tried.Contains(port)} rastro {trace.Count} traçado {smooth.Count}");
                warnings.Add($"Peça sem estrada {sites[site].piece}:{tells} portões {Gates(sites[site])}");
            }
            if (WideZone(kind) && !Reached(site) && sites[site].gateYaws == null && sites[site].piece.Length == 0) FaceLevel(sites[site]);
            forced = false;
        }

        void Publish()
        {
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                if (line.site >= 0) continue;
                int count = Mathf.Max(1, Mathf.RoundToInt(line.length / 5f));
                Vector2 previous = line.points[0];
                for (int k = 1; k <= count; k++)
                {
                    float s = line.length * k / count;
                    Vector2 next = line.PointAt(s, out _);
                    roads.Add(new RoadSegment { start = previous, end = next, width = line.WidthAt(s) + (line.kind == RoadClass.Highway ? 1.6f : 0.8f) });
                    previous = next;
                }
            }
        }
    }
}
