using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoiTown
    {
        public const float streetHalf = 4f;
        public const float walk = 2.4f;
        public const float crossHalf = 3.5f;
        public const float crossWalk = 2.2f;
        public const float backHalf = 3f;
        public const float backWalk = 1.8f;
        public const float crossX = 58f;
        public const float streetLength = 74f;
        const float asphaltLift = 0.12f;
        const float walkLift = 0.28f;
        const float edge = streetHalf + walk;

        struct Plot
        {
            public Vector2 low;
            public Vector2 high;
        }

        static readonly List<Plot> asphalts = new List<Plot>();
        static readonly List<Plot> walks = new List<Plot>();
        static readonly List<Vector2> cuts = new List<Vector2>();
        static readonly List<Vector2> crossings = new List<Vector2>();
        static readonly List<float> stops = new List<float>();

        struct Look
        {
            public bool paved;
            public Swatch asphalt;
            public Swatch line;
            public Swatch walkA;
            public Swatch walkB;
            public Swatch curb;
            public Swatch plazaA;
            public Swatch plazaB;
            public PavePattern plaza;
        }

        static Look LookFor(Biome biome)
        {
            switch (biome)
            {
                case Biome.Tundra: return new Look { paved = true, asphalt = Swatch.Asphalt, line = Swatch.ClothYellow, walkA = Swatch.Concrete, walkB = Swatch.ConcreteDark, curb = Swatch.StoneBlockDark, plazaA = Swatch.StoneBlock, plazaB = Swatch.StoneBlockDark, plaza = PavePattern.Checker };
                case Biome.Desert: return new Look { paved = false, asphalt = Swatch.Asphalt, line = Swatch.White, walkA = Swatch.PlankLight, walkB = Swatch.PlankDark, curb = Swatch.WoodDark, plazaA = Swatch.AdobeLight, plazaB = Swatch.Clay, plaza = PavePattern.Checker };
                default: return new Look { paved = true, asphalt = Swatch.Asphalt, line = Swatch.White, walkA = Swatch.Concrete, walkB = Swatch.ConcreteDark, curb = Swatch.ConcreteDark, plazaA = Swatch.PlasterWhite, plazaB = Swatch.StoneBlockDark, plaza = PavePattern.Waves };
            }
        }

        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLots.Reset();
            PoiStreets.Begin();
            PoiLayouts.Home(b, site);
            StreetPlan plan = site.streets;
            Look look = LookFor(b.biome);
            float limit = site.info.radius - 3f;
            PoiStreets.Reserve(b, plan);
            Streets(b, plan, look);
            Caps(b, plan, look);
            yield return LoadPause.slice;
            yield return LoadPause.Run(Plaza(b, site, owner, plan, look));
            yield return LoadPause.slice;
            var stations = new LotTally();
            if (b.terrain.worldGeneration >= 2) yield return LoadPause.Run(Station(b, site, owner, plan, look, limit, stations));
            bool station = stations.count > 0;
            yield return LoadPause.slice;
            yield return LoadPause.Run(Tower(b, site, plan, limit));
            yield return LoadPause.slice;
            GasStation(b, site, owner, plan, limit);
            yield return LoadPause.slice;
            yield return LoadPause.Run(Market(b, site, plan, look, limit));
            yield return LoadPause.slice;
            yield return LoadPause.Run(Center(b, site, plan, limit, station));
            yield return LoadPause.slice;
            yield return LoadPause.Run(PoiStreets.Fill(b, site, plan, HouseLot, limit, int.MaxValue, new LotTally()));
            yield return LoadPause.Run(PoiStreets.Fill(b, site, plan, b.biome == Biome.Desert ? SmallHouseLot : NarrowLot, limit + 1.5f, 10, new LotTally()));
            Furniture(b, site, owner, plan);
            PoiLayouts.Home(b, site);
        }

        static bool AlongZ(StreetLine line) => Mathf.Abs(line.to.y - line.from.y) > Mathf.Abs(line.to.x - line.from.x);

        static float At(StreetLine line) => AlongZ(line) ? line.from.x : line.from.y;

        static float Low(StreetLine line) => AlongZ(line) ? Mathf.Min(line.from.y, line.to.y) : Mathf.Min(line.from.x, line.to.x);

        static float High(StreetLine line) => AlongZ(line) ? Mathf.Max(line.from.y, line.to.y) : Mathf.Max(line.from.x, line.to.x);

        static Plot Rect(bool alongZ, float across0, float across1, float along0, float along1)
        {
            float a = Mathf.Min(across0, across1);
            float c = Mathf.Max(across0, across1);
            return alongZ ? new Plot { low = new Vector2(a, along0), high = new Vector2(c, along1) } : new Plot { low = new Vector2(along0, a), high = new Vector2(along1, c) };
        }

        static void Cut(List<Plot> plots, bool alongZ, float across0, float across1)
        {
            float a = Mathf.Min(across0, across1);
            float c = Mathf.Max(across0, across1);
            for (int i = 0; i < plots.Count; i++)
            {
                float low = alongZ ? plots[i].low.x : plots[i].low.y;
                float high = alongZ ? plots[i].high.x : plots[i].high.y;
                if (low >= c - 0.01f || high <= a + 0.01f) continue;
                cuts.Add(alongZ ? new Vector2(plots[i].low.y, plots[i].high.y) : new Vector2(plots[i].low.x, plots[i].high.x));
            }
        }

        static bool Inside(List<Vector2> spans, float value)
        {
            for (int i = 0; i < spans.Count; i++)
            {
                if (value > spans[i].x && value < spans[i].y) return true;
            }
            return false;
        }

        static void Stops(float low, float high)
        {
            stops.Clear();
            stops.Add(low);
            stops.Add(high);
            for (int i = 0; i < cuts.Count; i++)
            {
                stops.Add(Mathf.Clamp(cuts[i].x, low, high));
                stops.Add(Mathf.Clamp(cuts[i].y, low, high));
            }
        }

        static void Streets(PoiBuild b, StreetPlan plan, Look look)
        {
            asphalts.Clear();
            walks.Clear();
            for (int i = 0; i < plan.lines.Count; i++)
            {
                StreetLine line = plan.lines[i];
                if (!line.paved) continue;
                bool alongZ = AlongZ(line);
                float at = At(line);
                float low = Low(line);
                float high = High(line);
                cuts.Clear();
                Cut(asphalts, alongZ, at - line.half, at + line.half);
                crossings.Clear();
                Stops(low, high);
                for (int j = 0; j < plan.lines.Count; j++)
                {
                    StreetLine other = plan.lines[j];
                    if (j == i || !other.paved || AlongZ(other) == alongZ) continue;
                    float cross = At(other);
                    if (Low(other) > at + line.half || High(other) < at - line.half || cross < low - 0.1f || cross > high + 0.1f) continue;
                    crossings.Add(new Vector2(cross - other.front, cross + other.front));
                    for (int side = -1; side <= 1; side += 2)
                    {
                        stops.Add(Mathf.Clamp(cross + side * other.front, low, high));
                        stops.Add(Mathf.Clamp(cross + side * (other.front + 2.4f), low, high));
                        stops.Add(Mathf.Clamp(cross + side * (other.front + 3.4f), low, high));
                    }
                }
                stops.Sort();
                for (int k = 0; k + 1 < stops.Count; k++)
                {
                    float s0 = stops[k];
                    float s1 = stops[k + 1];
                    float middle = (s0 + s1) * 0.5f;
                    if (s1 - s0 < 0.05f || Inside(cuts, middle)) continue;
                    StreetMark mark = Inside(crossings, middle) ? StreetMark.None : Inside(crossings, middle - 2.4f) || Inside(crossings, middle + 2.4f) ? StreetMark.Zebra : Inside(crossings, middle - 3.4f) || Inside(crossings, middle + 3.4f) ? StreetMark.None : StreetMark.Center;
                    if (mark == StreetMark.Zebra && s1 - s0 > 2.5f) mark = StreetMark.Center;
                    asphalts.Add(Rect(alongZ, at - line.half, at + line.half, s0, s1));
                    if (!look.paved) continue;
                    Vector3 from = alongZ ? new Vector3(at, 0f, s0) : new Vector3(s0, 0f, at);
                    Vector3 to = alongZ ? new Vector3(at, 0f, s1) : new Vector3(s1, 0f, at);
                    PoiDecor.Street(b, from, to, line.half * 2f, asphaltLift, look.asphalt, look.line, mark);
                }
            }
            for (int i = 0; i < plan.lines.Count; i++)
            {
                StreetLine line = plan.lines[i];
                if (!line.paved) continue;
                bool alongZ = AlongZ(line);
                for (int side = -1; side <= 1; side += 2)
                {
                    float across0 = At(line) + side * line.half;
                    float across1 = At(line) + side * line.front;
                    cuts.Clear();
                    Cut(asphalts, alongZ, across0, across1);
                    Cut(walks, alongZ, across0, across1);
                    Stops(Low(line), High(line));
                    stops.Sort();
                    float start = float.NaN;
                    for (int k = 0; k + 1 < stops.Count; k++)
                    {
                        if (stops[k + 1] - stops[k] < 0.02f) continue;
                        bool open = !Inside(cuts, (stops[k] + stops[k + 1]) * 0.5f);
                        if (open && float.IsNaN(start)) start = stops[k];
                        bool last = !NextOpen(k + 1);
                        if (!open || !last) continue;
                        Sidewalk(b, look, alongZ, (across0 + across1) * 0.5f, line.walk, start, stops[k + 1]);
                        walks.Add(Rect(alongZ, across0, across1, start, stops[k + 1]));
                        start = float.NaN;
                    }
                }
            }
        }

        static void Caps(PoiBuild b, StreetPlan plan, Look look)
        {
            if (!look.paved) return;
            for (int i = 0; i < plan.caps.Count; i++)
            {
                StreetCap cap = plan.caps[i];
                float yaw = Mathf.Atan2(cap.direction.x, cap.direction.y) * Mathf.Rad2Deg;
                Vector2 center = cap.point + cap.direction * (cap.walk * 0.5f);
                PoiDecor.Pavement(b, new Vector3(center.x, 0f, center.y), yaw, (cap.half + cap.walk) * 2f, cap.walk, walkLift, look.walkA, look.walkB, look.curb, PavePattern.Strips, 1.2f);
                Vector2 rail = cap.point + cap.direction * (cap.walk + 0.4f);
                RoadDressing.Barricade(b, new Vector3(rail.x, 0f, rail.y), yaw, cap.half * 2f);
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector2 post = cap.point + cap.direction * 0.45f + new Vector2(cap.direction.y, -cap.direction.x) * (side * (cap.half - 0.7f));
                    PoiDecor.Bollard(b, new Vector3(post.x, 0f, post.y));
                }
            }
        }

        static bool NextOpen(int index)
        {
            for (int k = index; k + 1 < stops.Count; k++)
            {
                if (stops[k + 1] - stops[k] < 0.02f) continue;
                return !Inside(cuts, (stops[k] + stops[k + 1]) * 0.5f);
            }
            return false;
        }

        static void Sidewalk(PoiBuild b, Look look, bool alongZ, float across, float width, float from, float to)
        {
            if (to - from < 0.3f) return;
            float middle = (from + to) * 0.5f;
            Vector3 center = alongZ ? new Vector3(across, 0f, middle) : new Vector3(middle, 0f, across);
            if (look.paved) PoiDecor.Pavement(b, center, alongZ ? 0f : 90f, width, to - from, walkLift, look.walkA, look.walkB, look.curb, PavePattern.Strips, 1.2f);
            else PoiDecor.Boardwalk(b, center, alongZ ? 0f : 90f, width, to - from, 0.2f);
        }

        static IEnumerator<LoadPause> Plaza(PoiBuild b, PoiSite site, PoiGenerator owner, StreetPlan plan, Look look)
        {
            const float half = 14f;
            const float deep = 24f;
            float m = plan.plaza;
            float z = plan.plazaZ;
            float toRoad = -m * 90f;
            var middle = new Vector3(m * (edge + deep * 0.5f), 0f, z);
            float back = edge + deep;
            PoiDecor.Pavement(b, middle, 0f, deep, half * 2f, walkLift, look.plazaA, look.plazaB, look.curb, look.plaza, 0.75f);
            PoiDecor.Pavement(b, new Vector3(m * (back + 3.3f), 0f, z), 0f, 6.6f, 7f, walkLift, look.plazaB, look.plazaA, look.curb, PavePattern.Checker, 0.7f);
            b.Reserve(middle, new Vector2(deep * 0.5f, half), 0f);
            b.Reserve(new Vector3(m * (back + 3.6f), 0f, z), new Vector2(3.6f, 3.5f), 0f);
            switch (b.Next(0, 3))
            {
                case 0:
                    PoiDecor.Statue(b, middle, toRoad);
                    break;
                case 1:
                    if (b.biome == Biome.Desert) PoiProps.Well(b, middle, Swatch.Sandstone, Swatch.WoodDark, false);
                    else PoiDecor.Bandstand(b, middle, toRoad, b.biome == Biome.Tundra ? Swatch.RoofSlate : Swatch.RoofTile, Swatch.White);
                    break;
                default:
                    PoiProps.Fountain(b, middle);
                    break;
            }
            for (int k = 0; k < 4; k++)
            {
                float angle = (45f + k * 90f) * Mathf.Deg2Rad;
                float sin = Mathf.Sin(angle);
                float cos = Mathf.Cos(angle);
                PoiDecor.Planter(b, middle + new Vector3(sin * 8.2f, 0f, cos * 9.2f), k * 90f, 2.6f, 1.4f, look.curb);
                PoiStreets.Seat(b, middle + new Vector3(sin * 6.2f, 0f, cos * 6.4f), Mathf.Atan2(-sin, -cos) * Mathf.Rad2Deg);
                float sx = Mathf.Sign(sin);
                float sz = Mathf.Sign(cos);
                Vector3 lamp = middle + new Vector3(sx * 10.4f, 0f, sz * 12f);
                PoiStreets.Lamp(b, lamp, Mathf.Atan2(middle.x - lamp.x, middle.z - lamp.z) * Mathf.Rad2Deg, owner.lampPrefab);
                PoiStreets.Taken(b, lamp, 0.5f);
                PoiDecor.Tree(b, middle + new Vector3(sx * 6.5f, 0f, sz * 11.8f), b.Range(0.9f, 1.1f), PoiDecor.Native(b, b.biome != Biome.Tundra && k % 2 == 0));
            }
            BuildingSpec church = ChurchSpec(b, 9.6f, 15f);
            church.plainAltar = true;
            church.crates = 2;
            yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, new Vector3(m * (back + 18.3f), 0f, z), toRoad, church, new BuildingResult()));
            PoiLayouts.Home(b, site);
            float grave = z + (b.Chance(0.5f) ? 1f : -1f) * 12.6f;
            if (!b.TryReserve(new Vector3(m * (back + 18.5f), 0f, grave), new Vector2(7f, 4.4f), 0f, 0.1f)) yield break;
            PoiChurch.Graveyard(b, PoiLayouts.Local(b, m * (back + 18.5f), grave), 13f, 8f, grave > z ? 180f : 0f);
        }

        public static BuildingSpec ChurchSpec(PoiBuild b, float width, float depth)
        {
            var spec = new BuildingSpec { kind = BuildingKind.Church, width = width, depth = depth, crates = 1 };
            switch (b.biome)
            {
                case Biome.Tundra:
                    spec.style = PoiStyles.Civic(b, Swatch.TimberRed, Swatch.White, Swatch.RoofSlate);
                    spec.style.finish = WallFinish.Siding;
                    spec.style.snow = true;
                    spec.style.floor = Swatch.PlankDark;
                    spec.style.floorAlt = Swatch.WoodDark;
                    spec.style.foundation = Swatch.StoneBlockDark;
                    break;
                case Biome.Desert:
                    spec.style = PoiStyles.Civic(b, Swatch.PlasterWhite, Swatch.WoodDark, Swatch.AdobeLight);
                    spec.style.finish = WallFinish.Adobe;
                    spec.style.roofKind = RoofKind.Flat;
                    spec.style.vigas = true;
                    spec.style.floor = Swatch.Clay;
                    spec.style.floorAlt = Swatch.AdobeDark;
                    spec.style.foundation = Swatch.AdobeDark;
                    break;
                default:
                    spec.style = PoiStyles.Civic(b, Swatch.PlasterWhite, Swatch.PlasterCream, Swatch.RoofTile);
                    spec.style.roofEdge = Swatch.PlasterCream;
                    spec.style.foundation = Swatch.StoneBlock;
                    spec.style.floor = Swatch.FloorTile;
                    spec.style.floorAlt = Swatch.Marble;
                    break;
            }
            spec.style.pitch = 40f;
            return spec;
        }

        public static TowerSpec TowerFor(PoiBuild b, bool tall)
        {
            var spec = new TowerSpec { width = tall ? b.Range(15.6f, 16.8f) : b.Range(10.4f, 11.6f), depth = tall ? b.Range(11.6f, 12.6f) : b.Range(10.4f, 11.2f), ground = b.Chance(0.5f) ? BuildingKind.Shop : BuildingKind.Bar, crates = tall ? 3 : 1, offices = tall ? 1 : 0 };
            switch (b.biome)
            {
                case Biome.Tundra:
                    spec.floors = tall ? b.Next(5, 7) : b.Next(2, 4);
                    spec.style = PoiStyles.Civic(b, tall ? Swatch.Brick : b.Pick(Swatch.Brick, Swatch.TimberRed, Swatch.RoofSlate), Swatch.White, Swatch.RoofSlate);
                    spec.style.finish = WallFinish.Plaster;
                    spec.style.wallAlt = spec.style.wall;
                    spec.style.snow = true;
                    spec.belt = Swatch.StoneBlock;
                    spec.panel = Swatch.MetalPlateDark;
                    spec.groundWall = Swatch.StoneBlockDark;
                    break;
                case Biome.Desert:
                    spec.floors = tall ? b.Next(4, 6) : b.Next(2, 4);
                    spec.style = PoiStyles.Civic(b, tall ? Swatch.PlasterCream : b.Pick(Swatch.AdobeLight, Swatch.PlasterPeach, Swatch.PlasterWhite), Swatch.WoodDark, Swatch.AdobeDark);
                    spec.style.vigas = false;
                    spec.belt = Swatch.Clay;
                    spec.panel = Swatch.WoodLight;
                    spec.groundWall = Swatch.AdobeDark;
                    break;
                default:
                    spec.floors = tall ? b.Next(5, 7) : b.Next(2, 4);
                    spec.style = PoiStyles.Civic(b, tall ? b.Pick(Swatch.PlasterSky, Swatch.PlasterPeach, Swatch.PlasterMint) : b.Pick(Swatch.PlasterPink, Swatch.PlasterOchre, Swatch.PlasterSky, Swatch.PlasterCream), Swatch.White, Swatch.RoofSlate);
                    spec.belt = Swatch.PlasterWhite;
                    spec.panel = b.Pick(Swatch.ClothBlue, Swatch.RoofTile, Swatch.PaintGreen);
                    spec.groundWall = Swatch.StoneBlock;
                    break;
            }
            spec.style.roofKind = RoofKind.Flat;
            spec.style.porch = false;
            spec.style.mullions = true;
            spec.style.floor = Swatch.PlankLight;
            spec.style.floorAlt = Swatch.WoodLight;
            spec.style.inner = tall ? Swatch.PlasterWhite : Swatch.PlasterCream;
            return spec;
        }

        static IEnumerator<LoadPause> PlaceTower(PoiBuild b, PoiSite site, StreetPlan plan, TowerSpec spec, Vector2 near, float setback, float limit, LotTally tally)
        {
            float half = spec.width * 0.5f + 0.9f;
            float depth = setback + spec.depth + 1.4f;
            if (!PoiStreets.Find(b, plan, half, depth, near, limit, out Vector3 front, out float yaw)) yield break;
            Vector3 center = PoiLots.At(front, yaw, 0f, -setback - spec.depth * 0.5f);
            var result = new BuildingResult();
            yield return LoadPause.Run(PoiTower.Steps(b, b.World(center), site.yaw + yaw, spec, result));
            PoiLayouts.Home(b, site);
            PoiLots.Claim(b, front, yaw, half, depth, result);
            tally.count++;
        }

        static IEnumerator<LoadPause> Tower(PoiBuild b, PoiSite site, StreetPlan plan, float limit)
        {
            float other = -plan.plaza;
            Vector2[] spots = { new Vector2(other * edge, plan.plazaZ + b.Range(-4f, 4f)), new Vector2(other * edge, plan.rowA + 17f), new Vector2(other * edge, plan.rowB - 17f), new Vector2(plan.plaza * edge, (plan.gasEnd < 0 ? plan.rowA : plan.rowB) - plan.gasEnd * 17f) };
            int pick = b.Next(0, spots.Length);
            TowerSpec spec = TowerFor(b, true);
            for (int k = 0; k < spots.Length; k++)
            {
                var tally = new LotTally();
                yield return LoadPause.Run(PlaceTower(b, site, plan, spec, spots[(pick + k) % spots.Length], 2.6f, limit, tally));
                if (tally.count > 0) yield break;
            }
        }

        static IEnumerator<LoadPause> Station(PoiBuild b, PoiSite site, PoiGenerator owner, StreetPlan plan, Look look, float limit, LotTally tally)
        {
            Vector4[] sizes = { new Vector4(18f, 13f, 7.4f, 1.2f), new Vector4(17f, 12.6f, 6.6f, 0.8f), new Vector4(16f, 12f, 5.8f, 0.7f), new Vector4(15f, 11.6f, 5.2f, 0.6f) };
            Vector2 near = new Vector2(-plan.plaza * edge, plan.plazaZ + b.Range(-8f, 8f));
            for (int k = 0; k < sizes.Length; k++)
            {
                LotSpec lot = CivicLot(b, BuildingKind.PoliceStation, sizes[k].x, sizes[k].y, b.biome == Biome.Tundra ? Swatch.PlasterCream : Swatch.PlasterWhite, Swatch.ClothNavy, Swatch.RoofSlate);
                lot.building.crates = 0;
                lot.building.style.roofKind = RoofKind.Flat;
                lot.building.style.vigas = false;
                lot.building.style.finish = b.biome == Biome.Desert ? WallFinish.Adobe : WallFinish.Plaster;
                lot.building.style.mullions = true;
                lot.building.style.soffit = Swatch.PlasterWhite;
                lot.building.style.floor = Swatch.FloorTile;
                lot.building.style.floorAlt = Swatch.Concrete;
                lot.building.style.foundation = b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.StoneBlockDark;
                lot.setback = sizes[k].z;
                lot.side = sizes[k].w;
                lot.back = 1.4f;
                yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, lot, near, limit, tally));
                if (tally.count == 0) continue;
                LotInfo info = PoiLots.lots[PoiLots.lots.Count - 1];
                Forecourt(b, owner, info, lot, look);
                yield break;
            }
            Debug.LogWarning("[Mundo] Sem espaço para a delegacia grande em " + site.info.name + ".");
        }

        static void Forecourt(PoiBuild b, PoiGenerator owner, LotInfo info, LotSpec lot, Look look)
        {
            float width = lot.building.width;
            float depth = lot.setback - 2.9f;
            Swatch slab = b.biome == Biome.Desert ? Swatch.AdobeLight : Swatch.Concrete;
            Swatch joint = b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.ConcreteDark;
            PoiDecor.Pavement(b, PoiLots.At(info.front, info.yaw, 0f, -depth * 0.5f), info.yaw, width, depth, 0.1f, slab, joint, joint, PavePattern.Checker, 2f);
            float bay = -width * 0.5f + 3.2f;
            PoiVehicles.Patrol(b, PoiLots.At(info.front, info.yaw, bay, -depth * 0.5f - 0.1f), info.yaw + 90f);
            PoiProps.Flag(b, PoiLots.At(info.front, info.yaw, 2.6f, -0.9f), 7.4f, Swatch.ClothBlue);
            for (int side = -1; side <= 1; side += 2) PoiStreets.Lamp(b, PoiLots.At(info.front, info.yaw, side * (width * 0.5f - 0.5f), -0.5f), info.yaw + 180f, owner.lampPrefab);
            for (int k = 0; k < 4; k++)
            {
                Vector3 post = PoiLots.At(info.front, info.yaw, -1.4f + k * 0.95f, -0.45f);
                if (k != 1 && k != 2) PoiDecor.Bollard(b, post);
            }
            PoiStreets.Taken(b, PoiLots.At(info.front, info.yaw, width * 0.5f - 3f, 1f), 4f);
        }

        static IEnumerator<LoadPause> Center(PoiBuild b, PoiSite site, StreetPlan plan, float limit, bool station)
        {
            var heart = new Vector2(0f, plan.plazaZ);
            var program = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7 };
            for (int i = program.Count - 1; i > 0; i--)
            {
                int j = b.Next(0, i + 1);
                (program[i], program[j]) = (program[j], program[i]);
            }
            for (int i = 0; i < program.Count; i++)
            {
                float spread = 8f + i * 4.5f;
                Vector2 near = heart + new Vector2(b.Range(-spread, spread), b.Range(-spread, spread));
                switch (program[i])
                {
                    case 0:
                        if (!station) yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, CivicLot(b, BuildingKind.Police, 10.4f, 8.2f, Swatch.PlasterWhite, Swatch.ClothNavy, Swatch.RoofSlate), near, limit));
                        break;
                    case 1:
                        yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, CivicLot(b, BuildingKind.Clinic, 10.6f, 8.4f, Swatch.PlasterWhite, Swatch.Red, Swatch.RoofSlate), near, limit));
                        break;
                    case 2:
                        yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, BarLot(b), near, limit));
                        break;
                    case 3:
                    case 4:
                        yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, ShopLot(b), near, limit));
                        break;
                    default:
                        yield return LoadPause.Run(PlaceTower(b, site, plan, TowerFor(b, false), near, 1.8f, limit, new LotTally()));
                        break;
                }
                yield return LoadPause.slice;
            }
        }

        public static LotSpec CivicLot(PoiBuild b, BuildingKind kind, float width, float depth, Swatch wall, Swatch trim, Swatch roof)
        {
            var spec = new BuildingSpec { kind = kind, width = width, depth = depth, crates = 2 };
            spec.style = PoiStyles.Civic(b, b.biome == Biome.Desert ? Swatch.AdobeLight : wall, trim, b.biome == Biome.Desert ? Swatch.AdobeDark : roof);
            if (b.biome == Biome.Desert)
            {
                spec.style.roofKind = RoofKind.Flat;
                spec.style.finish = WallFinish.Adobe;
            }
            if (b.biome == Biome.Tundra) spec.style.snow = true;
            return new LotSpec { building = spec, setback = 2.2f, side = 1.6f, back = 3f, yard = false };
        }

        public static LotSpec BarLot(PoiBuild b)
        {
            if (b.biome != Biome.Desert) return CivicLot(b, BuildingKind.Bar, 9.6f, 8.0f, PoiStyles.House(b).wall, Swatch.White, Swatch.RoofTile);
            var spec = new BuildingSpec { kind = BuildingKind.Bar, width = 10.4f, depth = 8.4f, crates = 2, porch = true };
            spec.style = PoiStyles.DesertHouse(b);
            spec.style.finish = WallFinish.Planks;
            spec.style.wall = Swatch.PlankLight;
            spec.style.wallAlt = Swatch.WoodLight;
            spec.style.floor = Swatch.PlankDark;
            spec.style.floorAlt = Swatch.WoodDark;
            return new LotSpec { building = spec, setback = 0.6f, side = 1.4f, back = 3f, yard = false };
        }

        public static LotSpec ShopLot(PoiBuild b)
        {
            var spec = new BuildingSpec { kind = BuildingKind.Shop, width = b.Range(8.4f, 9.8f), depth = b.Range(6.8f, 7.6f), crates = 2 };
            spec.style = PoiStyles.Civic(b, PoiStyles.House(b).wall, Swatch.White, b.biome == Biome.Desert ? Swatch.AdobeLight : b.Pick(Swatch.RoofSlate, Swatch.RoofTile, Swatch.RoofShingle));
            if (b.biome == Biome.Desert) spec.style.roofKind = RoofKind.Flat;
            if (b.biome == Biome.Tundra) spec.style.snow = true;
            return new LotSpec { building = spec, setback = 0.8f, side = 1.2f, back = 2.6f, yard = false };
        }

        public static LotSpec HouseLot(PoiBuild b)
        {
            BuildingStyle style = PoiStyles.House(b);
            bool big = b.Chance(0.45f);
            var spec = new BuildingSpec { kind = BuildingKind.House, width = big ? b.Range(8.8f, 10.2f) : b.Range(6.8f, 8.4f), depth = big ? b.Range(7.0f, 8.4f) : b.Range(5.8f, 7.0f), crates = b.Chance(0.55f) ? 2 : 1, style = style };
            float side = b.Range(2.2f, 3.6f);
            bool driveway = b.biome != Biome.Desert && b.Chance(0.35f);
            if (driveway) side = Mathf.Max(side, 3.6f);
            return new LotSpec { building = spec, setback = b.Range(3.4f, 5.2f), side = side, back = b.Range(4.6f, 7f), yard = true, fence = b.Chance(0.75f), driveway = driveway };
        }

        static LotSpec NarrowLot(PoiBuild b)
        {
            LotSpec lot = SmallHouseLot(b);
            if (b.Chance(0.3f)) lot.building.kind = BuildingKind.Shop;
            return lot;
        }

        public static LotSpec SmallHouseLot(PoiBuild b)
        {
            BuildingStyle style = PoiStyles.House(b);
            style.porch = false;
            var spec = new BuildingSpec { kind = BuildingKind.House, width = b.Range(6.2f, 7.4f), depth = b.Range(5.6f, 6.4f), crates = 1, style = style };
            return new LotSpec { building = spec, setback = b.Range(1.8f, 2.6f), side = b.Range(1.1f, 1.6f), back = 1.3f, yard = true, fence = false };
        }

        static IEnumerator<LoadPause> Market(PoiBuild b, PoiSite site, StreetPlan plan, Look look, float limit)
        {
            var spec = new BuildingSpec { kind = BuildingKind.Shop, width = 15f, depth = 11f, crates = 3 };
            spec.style = PoiStyles.Civic(b, b.biome == Biome.Desert ? Swatch.AdobeLight : Swatch.PlasterCream, Swatch.ClothRed, b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.MetalPlate);
            if (b.biome == Biome.Desert) spec.style.roofKind = RoofKind.Flat;
            if (b.biome == Biome.Tundra) spec.style.snow = true;
            var lot = new LotSpec { building = spec, setback = 14f, side = 1.5f, back = 1.6f, yard = false };
            var near = new Vector2((b.Chance(0.5f) ? 1f : -1f) * edge, -plan.gasEnd * 57f);
            var tally = new LotTally();
            yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, lot, near, limit, tally));
            if (tally.count == 0 || !look.paved) yield break;
            LotInfo info = PoiLots.lots[PoiLots.lots.Count - 1];
            Parking(b, info.front, info.yaw, 15f, lot.setback - 0.7f, look);
        }

        static void Parking(PoiBuild b, Vector3 front, float yaw, float width, float depth, Look look)
        {
            const float stall = 5f;
            int stalls = Mathf.FloorToInt(width / 2.6f);
            float pitch = width / stalls;
            Vector3 middle = PoiLots.At(front, yaw, 0f, -depth * 0.5f);
            float low = PoiDecor.RawLowest(b, middle, yaw, width * 0.5f, depth * 0.5f) - 0.14f;
            float top = PoiDecor.RawHighest(b, middle, yaw, width * 0.5f, depth * 0.5f) + asphaltLift;
            float bay = -depth * 0.5f + stall * 0.5f;
            using (b.Group("Estacionamento", PartRole.Ground))
            {
                var f = new ItemFrame(b, new Vector3(middle.x, top, middle.z), yaw);
                f.Faces(new Vector3(0f, (low - top) * 0.5f, 0f), new Vector3(width, top - low, depth), look.asphalt, PoiBuild.faceAll & ~PoiBuild.faceTop & ~PoiBuild.faceBottom);
                for (int i = 0; i < stalls; i++)
                {
                    float x = -width * 0.5f + (i + 0.5f) * pitch;
                    f.Faces(new Vector3(x - 0.07f, -0.05f, bay), new Vector3(pitch - 0.14f, 0.1f, stall), look.asphalt, PoiBuild.faceTop);
                    f.Faces(new Vector3(x + pitch * 0.5f - 0.07f, -0.05f, bay), new Vector3(0.14f, 0.1f, stall), i == stalls - 1 ? look.asphalt : look.line, PoiBuild.faceTop);
                }
                float aisle = depth - stall;
                f.Faces(new Vector3(0f, -0.05f, depth * 0.5f - aisle * 0.5f), new Vector3(width, 0.1f, aisle), look.asphalt, PoiBuild.faceTop);
                f.Solid(new Vector3(0f, (low - top) * 0.5f, 0f), new Vector3(width, top - low, depth));
            }
            b.AddSurface(middle, new Vector2(width * 0.5f, depth * 0.5f), yaw, top);
            for (int i = 0; i < stalls; i++)
            {
                float x = -width * 0.5f + (i + 0.5f) * pitch;
                if (!b.Chance(0.45f) || Mathf.Abs(x) < 2.8f) continue;
                PoiVehicles.Car(b, PoiLots.At(middle, yaw, x, bay + 0.3f), yaw + (b.Chance(0.5f) ? 180f : 0f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothWhite, Swatch.ClothYellow, Swatch.PlasterSky, Swatch.ClothBlack), b.Chance(0.3f));
            }
        }

        static void GasStation(PoiBuild b, PoiSite site, PoiGenerator owner, StreetPlan plan, float limit)
        {
            const float slab = 21f;
            var near = new Vector2((b.Chance(0.5f) ? 1f : -1f) * edge, plan.gasEnd * 57f);
            bool shop = true;
            if (!PoiStreets.Find(b, plan, 11f, slab + 8.6f, near, limit, out Vector3 front, out float yaw))
            {
                shop = false;
                if (!PoiStreets.Find(b, plan, 11f, slab, near, limit, out front, out yaw)) return;
            }
            Vector3 middle = PoiLots.At(front, yaw, 0f, -slab * 0.5f);
            using (b.Group("Posto", PartRole.Floor))
            {
                PoiDecor.Pavement(b, middle, yaw, 22f, slab, asphaltLift, Swatch.Concrete, Swatch.ConcreteDark, Swatch.ConcreteDark, PavePattern.Checker, 3f);
                PoiStructures.FuelCanopy(b, PoiLots.At(front, yaw, 0f, -8f), yaw + 90f, 8.6f, 10.4f, owner.lampPrefab);
            }
            BuildingResult result = null;
            if (shop)
            {
                var spec = new BuildingSpec { kind = BuildingKind.Station, width = 9f, depth = 7f, crates = 2 };
                spec.style = PoiStyles.Civic(b, Swatch.PlasterWhite, Swatch.ClothRed, b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.MetalPlateDark);
                spec.style.roofKind = RoofKind.Flat;
                spec.style.vigas = false;
                if (b.biome == Biome.Tundra) spec.style.snow = true;
                result = PoiLayouts.Place(b, site, PoiLots.At(front, yaw, 1f, -slab - 4.7f), yaw, spec);
            }
            PoiLayouts.Home(b, site);
            PoiLots.Claim(b, front, yaw, 11f, shop ? slab + 8.6f : slab, result);
            PoiStreets.Taken(b, PoiLots.At(front, yaw, -5f, 2f), 5.5f);
            PoiStreets.Taken(b, PoiLots.At(front, yaw, 5f, 2f), 5.5f);
        }

        static void Furniture(PoiBuild b, PoiSite site, PoiGenerator owner, StreetPlan plan)
        {
            PoiLayouts.Home(b, site);
            PoiStreets.Lamps(b, plan, 19f, owner.lampPrefab);
            PoiStreets.Cars(b, plan, 9);
            int hydrants = 0;
            int seats = 0;
            for (int attempt = 0; attempt < 90 && (hydrants < 5 || seats < 7); attempt++)
            {
                int i = b.Next(0, plan.lines.Count);
                StreetLine line = plan.lines[i];
                if (!line.paved) continue;
                float along = b.Range(3f, line.length - 3f);
                int side = b.Chance(0.5f) ? 1 : -1;
                bool hydrant = hydrants < 5 && attempt % 2 == 0;
                Vector3 spot = line.Point(along, hydrant ? line.half + 0.35f : line.front - 0.42f, side);
                if (!PoiStreets.ClearOfJunctions(plan, i, along, 1.2f) || !PoiStreets.ClearOfEntrances(b, spot, hydrant ? 0.5f : 1.3f) || !PoiStreets.ClearOfProps(b, spot, hydrant ? 1.2f : 2.4f)) continue;
                if (hydrant)
                {
                    if (b.biome != Biome.Desert) PoiDecor.Hydrant(b, spot);
                    hydrants++;
                    PoiStreets.Taken(b, spot, 0.4f);
                    continue;
                }
                PoiStreets.Seat(b, spot, line.FacingRoad(side));
                PoiStreets.Taken(b, spot, 1f);
                seats++;
                Vector3 can = line.Point(along + 1.35f, line.front - 0.42f, side);
                if (PoiStreets.ClearOfEntrances(b, can, 0.4f)) PoiProps.TrashCan(b, can);
            }
            if (b.biome != Biome.Desert) return;
            int rails = 0;
            for (int attempt = 0; attempt < 60 && rails < 6; attempt++)
            {
                int i = b.Next(0, plan.lines.Count);
                StreetLine line = plan.lines[i];
                if (!line.paved) continue;
                float along = b.Range(4f, line.length - 4f);
                int side = b.Chance(0.5f) ? 1 : -1;
                Vector3 spot = line.Point(along, line.half - 0.6f, side);
                if (!PoiStreets.ClearOfJunctions(plan, i, along, 2f) || !PoiStreets.ClearOfEntrances(b, spot, 1.4f) || !PoiStreets.ClearOfProps(b, spot, 1.6f)) continue;
                PoiDecor.HitchingRail(b, spot, line.yaw + 90f);
                PoiStreets.Taken(b, spot, 1.4f);
                rails++;
            }
            for (int attempt = 0; attempt < 40; attempt++)
            {
                var tower = new Vector3(b.Range(-60f, 60f), 0f, b.Range(-60f, 60f));
                if (new Vector2(tower.x, tower.z).magnitude > site.info.radius - 6f || !b.TryReserve(tower, new Vector2(2f, 2f), 0f, 0.3f)) continue;
                PoiStructures.WaterTower(b, tower, 6.2f);
                return;
            }
        }
    }
}
