using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class PoiSite
    {
        public PoiInfo info;
        public PoiRule rule;
        public int ordinal;
        public float yaw;
        public float level;
        public int seed;
        public int theme;
        public string layout = string.Empty;
        public string cavern = string.Empty;
        public string piece = string.Empty;
        public AbismoSet set;
        public float[] gateYaws;
        public StreetPlan streets;
        public Vector2 water;
        public float shore;
        public bool lake;
        public bool frozen;
        public bool beach;
        public float carved;
        public float raisedYaw;
        public readonly List<Vector2> gates = new List<Vector2>();
        public float blend;

        public Vector2 forward => new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
        public Vector2 center => new Vector2(info.position.x, info.position.z);
    }

    public struct PoiKindSpec
    {
        public float radius;
        public float relief;
        public float flat;
        public float blend;
        public float paint;
        public GroundStyle style;
        public int priority;
        public int road;
        public bool critical;
    }

    public sealed partial class PoiPlanner
    {
        struct PoiSlot
        {
            public int rule;
            public int ordinal;
            public int priority;
        }

        struct Probe
        {
            public float relief;
            public float level;
            public float score;
            public Vector2 water;
            public float shore;
            public bool lake;
            public bool frozen;
        }

        public const float arenaKeepOut = 160f;
        const float wideZoneRelief = 22f;
        const float wideZonePond = 10f;
        const float snowZonePond = 24f;
        const float wideZoneLevel = 5.6f;
        static readonly float[] ringAngles = BuildRing(16);

        public readonly List<PoiSite> sites = new List<PoiSite>();
        public readonly List<RoadSegment> roads = new List<RoadSegment>();
        public readonly List<TerrainPatch> patches = new List<TerrainPatch>();
        public readonly List<string> warnings = new List<string>();

        public int fallbacks { get; private set; }

        IWorldHeights terrain;
        PoiPlanSettings settings;
        float islandRadius;
        float sea;
        float dry;

        public void Plan(PoiRule[] rules, PoiPlanSettings planSettings, IWorldHeights heights)
        {
            sites.Clear();
            roads.Clear();
            patches.Clear();
            warnings.Clear();
            fallbacks = 0;
            settings = planSettings;
            terrain = heights;
            network.Clear(settings.biome);
            network.pieced = Tidy();
            if (rules == null || heights == null) return;
            PoiRule[] extra = PoiCatalog.Extra(settings.biome, settings.generation);
            if (extra.Length > 0)
            {
                var all = new List<PoiRule>(rules);
                all.AddRange(extra);
                rules = all.ToArray();
            }
            rules = PieceCatalog.Refit(settings.biome, settings.generation, settings.seed, rules);
            islandRadius = terrain.islandRadius;
            sea = terrain.seaLevel;
            dry = sea + terrain.beachHeight * 0.7f + 0.3f;
            BuildGrid();
            var random = new System.Random(WorldNoise.Combine(settings.seed, settings.mapHash ^ 1540483477));
            ShuffleShapes();
            if (settings.biome == Biome.Cavern) PlaceCaverns();
            Survey("vazio", false);
            bool themed = PieceCatalog.Themed(settings.biome, settings.generation);
            if (themed)
            {
                PlaceIsland(rules);
                return;
            }
            var slots = new List<PoiSlot>();
            for (int r = 0; r < rules.Length && !themed; r++)
            {
                PoiRule rule = rules[r];
                if (rule == null) continue;
                for (int k = 0; k < rule.count; k++) slots.Add(new PoiSlot { rule = r, ordinal = k, priority = rule.fitted ? -Mathf.RoundToInt(rule.footprint) : Spec(rule.kind, settings.biome).priority });
            }
            slots.Sort((x, y) => x.priority != y.priority ? x.priority.CompareTo(y.priority) : x.rule != y.rule ? x.rule.CompareTo(y.rule) : x.ordinal.CompareTo(y.ordinal));
            for (int i = 0; i < slots.Count; i++) PlaceSite(rules[slots[i].rule], slots[i].ordinal, random);
            Survey("cheio", true);
            if (settings.biome == Biome.Cavern && !settings.sounding)
            {
                SeatSmall();
                SeatTrader();
            }
            NameShores();
            if (settings.generation >= 2)
            {
                PlanNetwork();
                return;
            }
            for (int i = 0; i < sites.Count; i++) PlaceGates(sites[i]);
            for (int i = 0; i < sites.Count; i++) AddTerrainPatches(sites[i]);
            PlanRoads();
            AddStreets();
        }

        public static PoiKindSpec Spec(PoiKind kind, Biome biome)
        {
            switch (kind)
            {
                case PoiKind.Town: return new PoiKindSpec { radius = 80f, relief = 9f, flat = 0.96f, blend = 14f, paint = 0f, style = GroundStyle.None, priority = 0, road = 2, critical = true };
                case PoiKind.BossArena: return new PoiKindSpec { radius = 32f, relief = 8f, flat = 1f, blend = 12f, paint = 0.97f, style = GroundStyle.Arena, priority = 1, critical = true };
                case PoiKind.Military: return new PoiKindSpec { radius = 46f, relief = 7f, flat = 0.98f, blend = 12f, paint = 0.8f, style = GroundStyle.Concrete, priority = 2, road = 2, critical = true };
                case PoiKind.Trader: return new PoiKindSpec { radius = 28f, relief = 6f, flat = 0.92f, blend = 9f, paint = 0.62f, style = GroundStyle.Yard, priority = 3, road = 2, critical = true };
                case PoiKind.Village: return new PoiKindSpec { radius = 48f, relief = 7f, flat = 0.94f, blend = 12f, paint = 0f, style = GroundStyle.None, priority = 4, road = 2, critical = true };
                case PoiKind.Landmark: return new PoiKindSpec { radius = biome == Biome.Desert ? 27f : 24f, relief = 9f, flat = 0.9f, blend = 9f, paint = biome == Biome.Desert ? 0.95f : 0.5f, style = GroundStyle.Yard, priority = 5, road = 2, critical = true };
                case PoiKind.Farm: return new PoiKindSpec { radius = 42f, relief = 7f, flat = 0.94f, blend = 12f, paint = 0.3f, style = GroundStyle.Yard, priority = 6, road = 2 };
                case PoiKind.Outpost: return new PoiKindSpec { radius = 24f, relief = 6f, flat = 0.9f, blend = 8f, paint = 0.55f, style = GroundStyle.Yard, priority = 7, road = 1 };
                case PoiKind.GasStation: return new PoiKindSpec { radius = 22f, relief = 5f, flat = 0.95f, blend = 9f, paint = 0f, style = GroundStyle.None, priority = 8, road = 2 };
                case PoiKind.FishingCamp: return new PoiKindSpec { radius = 22f, relief = 6f, flat = 0.6f, blend = 7f, paint = 0f, style = GroundStyle.None, priority = 9, road = 1 };
                case PoiKind.Camp: return new PoiKindSpec { radius = 22f, relief = 8f, flat = 0.78f, blend = 8f, paint = 0.6f, style = GroundStyle.Camp, priority = 10 };
                case PoiKind.DeadZone: return new PoiKindSpec { radius = DeadzoneGround.radius, relief = 13f, flat = DeadzoneGround.flat / DeadzoneGround.radius, blend = DeadzoneGround.blend, paint = 0f, style = GroundStyle.None, priority = 1, road = 2, critical = true };
                case PoiKind.Castle: return new PoiKindSpec { radius = 60f, relief = 12f, flat = 0.95f, blend = 12f, paint = 0.9f, style = GroundStyle.Plaza, priority = 0, road = 2, critical = true };
                case PoiKind.Airfield: return new PoiKindSpec { radius = PoiAirfield.radius, relief = 11f, flat = 0.97f, blend = 15f, paint = 0f, style = GroundStyle.None, priority = 1, road = 2, critical = true };
                case PoiKind.SurvivorCamp: return new PoiKindSpec { radius = 16f, relief = 6f, flat = 0.82f, blend = 7f, paint = 0.5f, style = GroundStyle.Camp, priority = 11 };
                default: return new PoiKindSpec { radius = biome == Biome.Desert ? 16f : 15f, relief = 5.5f, flat = 0.9f, blend = 7f, paint = 0.5f, style = GroundStyle.Yard, priority = 12, road = 1 };
            }
        }

        public static float FootprintRadius(PoiKind kind, Biome biome) => Spec(kind, biome).radius;

        public static bool Hostile(PoiKind kind) => kind == PoiKind.Camp || kind == PoiKind.Military || kind == PoiKind.DeadZone || kind == PoiKind.Airfield || kind == PoiKind.Castle;

        static bool Settled(PoiKind kind) => kind == PoiKind.Town || kind == PoiKind.Village || kind == PoiKind.Trader || kind == PoiKind.Farm || kind == PoiKind.FishingCamp || kind == PoiKind.SurvivorCamp || kind == PoiKind.GasStation;

        static bool KeepsOutOfArena(PoiKind kind) => kind == PoiKind.Town || kind == PoiKind.Village || kind == PoiKind.Trader || kind == PoiKind.Military || kind == PoiKind.Airfield;

        static float SameKindSpacing(PoiKind kind)
        {
            switch (kind)
            {
                case PoiKind.Village: return 230f;
                case PoiKind.Military: return 300f;
                case PoiKind.Farm: return 170f;
                case PoiKind.Camp: return 120f;
                case PoiKind.FishingCamp: return 150f;
                case PoiKind.SurvivorCamp: return 110f;
                case PoiKind.GasStation: return 220f;
                case PoiKind.Outpost: return 130f;
                case PoiKind.Cabin: return 80f;
                default: return 0f;
            }
        }

        float Required(PoiKind kind, float radius, PoiInfo other, float scale, int pass)
        {
            float gap = pass == 0 ? 16f : pass == 1 ? 12f : 8f;
            float required = radius + other.radius + gap;
            if (kind == other.kind) required = Mathf.Max(required, SameKindSpacing(kind) * scale);
            bool townish = kind == PoiKind.Town || kind == PoiKind.Village;
            bool otherTownish = other.kind == PoiKind.Town || other.kind == PoiKind.Village;
            if (townish && otherTownish) required = Mathf.Max(required, 240f * scale);
            if (Hostile(kind) && other.kind == PoiKind.Trader || kind == PoiKind.Trader && Hostile(other.kind)) required = Mathf.Max(required, (radius + other.radius + 90f) * scale);
            if (Hostile(kind) && Settled(other.kind) || Settled(kind) && Hostile(other.kind)) required = Mathf.Max(required, (radius + other.radius + 55f) * scale);
            if (kind == PoiKind.BossArena && KeepsOutOfArena(other.kind) || other.kind == PoiKind.BossArena && KeepsOutOfArena(kind)) required = Mathf.Max(required, arenaKeepOut + (kind == PoiKind.BossArena ? other.radius : radius));
            if (kind == PoiKind.DeadZone && KeepsOutOfArena(other.kind) || other.kind == PoiKind.DeadZone && KeepsOutOfArena(kind)) required = Mathf.Max(required, (radius + other.radius + (WideZone(PoiKind.DeadZone) ? 62f : 110f)) * scale);
            if (WideZone(kind) || WideZone(other.kind)) required = Mathf.Max(required, radius + other.radius + 28f);
            if (kind == PoiKind.DeadZone && other.kind == PoiKind.BossArena || kind == PoiKind.BossArena && other.kind == PoiKind.DeadZone) required = Mathf.Max(required, radius + other.radius + (WideZone(PoiKind.DeadZone) ? 60f : 95f));
            if (kind == PoiKind.Farm && other.kind == PoiKind.BossArena || kind == PoiKind.BossArena && other.kind == PoiKind.Farm) required = Mathf.Max(required, 130f);
            return required;
        }

        bool WideZone(PoiKind kind) => kind == PoiKind.DeadZone && settings.generation >= 3;

        void PlaceSite(PoiRule rule, int ordinal, System.Random random)
        {
            PoiKind kind = rule.kind;
            PoiKindSpec spec = Spec(kind, settings.biome);
            float radius = rule.footprint > 0f ? rule.footprint : spec.radius;
            if (WideZone(kind))
            {
                radius = DeadzoneGround.wideRadius;
                spec.relief = wideZoneRelief;
            }
            AbismoSet fitted = Chosen(rule, ordinal);
            bool built = !(fitted is null);
            int tries = built && fitted.shores.Length > 0 ? harbourTries : 420;
            bool found = false;
            Vector2 best = Vector2.zero;
            var bestProbe = new Probe();
            float bestScore = float.MaxValue;
            for (int pass = 0; pass < 4 && (!found || tries == harbourTries && bestScore >= shutGate * 2f); pass++)
            {
                float reliefLimit = spec.relief * (1f + pass * 0.45f);
                float scale = 1f - pass * 0.12f;
                float near = Mathf.Max(0f, rule.minReach * (1f - pass * 0.3f)) * islandRadius;
                float far = Mathf.Min(0.97f, rule.maxReach + pass * 0.05f) * islandRadius;
                far = Mathf.Max(near + 10f, far);
                for (int attempt = 0; attempt < tries; attempt++)
                {
                    float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                    float distance = Mathf.Sqrt(Mathf.Lerp(near * near, far * far, (float)random.NextDouble()));
                    float jitter = (float)random.NextDouble();
                    var point = new Vector2(Mathf.Cos(angle) * distance, Mathf.Sin(angle) * distance);
                    if (!Spaced(kind, radius, point, scale, pass)) continue;
                    if (pass < 3 && (built || NeedsNetwork(kind)) && !OnNetwork(point)) continue;
                    Probe probe;
                    if (!(built ? EvaluatePiece(fitted, radius, point, reliefLimit, pass, out probe) : Evaluate(kind, radius, point, reliefLimit, pass, out probe))) continue;
                    float score = probe.score + jitter * 1.5f + (built ? 0f : Spread(point, radius) + Preference(kind, point) + Lowland(kind, probe.level));
                    if (score >= bestScore) continue;
                    bestScore = score;
                    best = point;
                    bestProbe = probe;
                    found = true;
                }
            }
            if (!found && spec.critical && (!built || fitted.shores.Length == 0))
            {
                found = FallbackSite(kind, radius, out best, out bestProbe);
                if (found) fallbacks++;
            }
            if (!found && rule.spare != null)
            {
                warnings.Add("Sem terreno para a peça " + rule.layouts[0]);
                PlaceSite(rule.spare, 0, random);
                return;
            }
            if (!found)
            {
                warnings.Add("Sem espaço para " + kind + " #" + (ordinal + 1));
                return;
            }
            var site = new PoiSite { rule = rule, ordinal = ordinal, level = bestProbe.level, water = bestProbe.water, shore = bestProbe.shore, lake = bestProbe.lake, frozen = bestProbe.frozen };
            site.info = new PoiInfo { index = sites.Count, kind = kind, name = NameFor(rule, ordinal, kind), position = new Vector3(best.x, bestProbe.level, best.y), radius = radius };
            site.layout = rule.layouts != null && rule.layouts.Length > 0 ? rule.layouts[ordinal % rule.layouts.Length] : string.Empty;
            float inward = Mathf.Atan2(-best.x, -best.y) * Mathf.Rad2Deg;
            float swing = kind == PoiKind.Town || kind == PoiKind.Village ? 40f : kind == PoiKind.Military ? 15f : 30f;
            site.yaw = inward + ((float)random.NextDouble() * 2f - 1f) * swing;
            if (kind == PoiKind.FishingCamp && bestProbe.water.sqrMagnitude > 0.5f) site.yaw = Mathf.Atan2(bestProbe.water.x, bestProbe.water.y) * Mathf.Rad2Deg;
            site.seed = WorldNoise.Combine(settings.seed, 7001 + sites.Count * 131 + (int)kind);
            site.theme = settings.themeCount > 0 ? ordinal % settings.themeCount : 0;
            if (built) Fit(site, fitted);
            sites.Add(site);
        }

        bool Spaced(PoiKind kind, float radius, Vector2 point, float scale, int pass)
        {
            for (int i = 0; i < sites.Count; i++)
            {
                PoiInfo other = sites[i].info;
                float required = Required(kind, radius, other, scale, pass);
                if ((new Vector2(other.position.x, other.position.z) - point).sqrMagnitude < required * required || Shuts(sites[i], point, radius)) return false;
            }
            return true;
        }

        float Spread(Vector2 point, float radius)
        {
            float nearest = 320f;
            for (int i = 0; i < sites.Count; i++)
            {
                PoiInfo other = sites[i].info;
                float gap = Vector2.Distance(new Vector2(other.position.x, other.position.z), point) - other.radius - radius;
                nearest = Mathf.Min(nearest, gap);
            }
            return -Mathf.Clamp(nearest, 0f, 320f) * 0.035f;
        }

        float Preference(PoiKind kind, Vector2 point)
        {
            float reach = point.magnitude / Mathf.Max(1f, islandRadius);
            switch (kind)
            {
                case PoiKind.Town: return Mathf.Abs(reach - 0.3f) * 30f;
                case PoiKind.BossArena: return Mathf.Abs(reach - 0.25f) * 8f;
                case PoiKind.Military: return Mathf.Max(0f, 0.62f - reach) * 14f;
                case PoiKind.Trader: return reach * 4f;
                case PoiKind.DeadZone: return Mathf.Abs(reach - 0.62f) * 16f;
                case PoiKind.Airfield: return Mathf.Max(0f, 0.5f - reach) * 10f;
                case PoiKind.Farm: return Mathf.Clamp(Mathf.Abs(NearestTownish(point) - 190f) - 70f, 0f, 200f) * 0.05f + (settings.biome == Biome.Desert ? Mathf.Clamp(NearestPond(point) - 40f, 0f, 200f) * 0.05f : 0f);
                case PoiKind.GasStation: return Mathf.Clamp(RoadsideDistance(point) - 25f, 0f, 200f) * 0.06f;
                default: return 0f;
            }
        }

        float Lowland(PoiKind kind, float level)
        {
            bool settled = kind == PoiKind.Town || kind == PoiKind.Village || kind == PoiKind.Farm || kind == PoiKind.GasStation || kind == PoiKind.Trader;
            return settled ? Mathf.Max(0f, level - sea - 4f) * 0.12f : 0f;
        }

        float NearestPond(Vector2 point)
        {
            TerrainShape shape = terrain.shape;
            float best = 600f;
            if (shape == null) return best;
            for (int i = 0; i < shape.pondCount; i++)
            {
                TerrainPond pond = shape.Pond(i);
                best = Mathf.Min(best, Vector2.Distance(pond.center, point) - pond.radius);
            }
            return best;
        }

        float NearestTownish(Vector2 point)
        {
            float best = 600f;
            for (int i = 0; i < sites.Count; i++)
            {
                PoiKind kind = sites[i].info.kind;
                if (kind != PoiKind.Town && kind != PoiKind.Village) continue;
                best = Mathf.Min(best, Vector2.Distance(sites[i].center, point));
            }
            return best;
        }

        float RoadsideDistance(Vector2 point)
        {
            float best = 400f;
            for (int i = 0; i < sites.Count; i++)
            {
                if (!Major(sites[i].info.kind)) continue;
                for (int j = i + 1; j < sites.Count; j++)
                {
                    if (!Major(sites[j].info.kind)) continue;
                    Vector2 a = sites[i].center;
                    Vector2 c = sites[j].center;
                    float length = Vector2.Distance(a, c);
                    if (length > 520f || length < 1f) continue;
                    float t = Mathf.Clamp01(Vector2.Dot(point - a, c - a) / (length * length));
                    float distance = Vector2.Distance(point, a + (c - a) * t) - (t <= 0f ? sites[i].info.radius : t >= 1f ? sites[j].info.radius : 0f);
                    best = Mathf.Min(best, Mathf.Max(0f, distance));
                }
            }
            return best;
        }

        static bool Major(PoiKind kind) => kind == PoiKind.Town || kind == PoiKind.Village || kind == PoiKind.Military || kind == PoiKind.Trader;

        static bool NeedsNetwork(PoiKind kind) => kind == PoiKind.Town || kind == PoiKind.Village || kind == PoiKind.Trader || kind == PoiKind.Farm || kind == PoiKind.GasStation || kind == PoiKind.Military || kind == PoiKind.Outpost || kind == PoiKind.Airfield;

        void NameShores()
        {
            var fishing = new List<PoiSite>();
            for (int i = 0; i < sites.Count; i++)
            {
                if (sites[i].info.kind == PoiKind.FishingCamp) fishing.Add(sites[i]);
            }
            if (fishing.Count < 2) return;
            var names = new List<string>();
            for (int i = 0; i < fishing.Count; i++) names.Add(fishing[i].info.name);
            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < fishing.Count; i++)
                {
                    bool inland = fishing[i].lake || fishing[i].frozen;
                    if (inland != (pass == 0)) continue;
                    int pick = -1;
                    for (int n = 0; n < names.Count && pick < 0; n++)
                    {
                        if (InlandName(names[n]) == inland) pick = n;
                    }
                    if (pick < 0) pick = 0;
                    fishing[i].info.name = names[pick];
                    names.RemoveAt(pick);
                }
            }
        }

        static bool InlandName(string name) => name.Contains("Lag") || name.Contains("Gelo") || name.Contains("Oásis") || name.Contains("Lago");

        bool Evaluate(PoiKind kind, float radius, Vector2 center, float reliefLimit, int pass, out Probe probe)
        {
            probe = new Probe();
            TerrainShape shape = terrain.shape;
            if (kind == PoiKind.FishingCamp) return EvaluateShore(radius, center, reliefLimit, out probe);
            if (shape != null && shape.pondCount > 0 && shape.InPond(center.x, center.y, WideZone(kind) ? radius - (PieceCatalog.Themed(settings.biome, settings.generation) && settings.biome == Biome.Tundra ? snowZonePond : wideZonePond) : radius + 6f)) return false;
            if (shape != null && settings.biome == Biome.Cavern && shape.NearStream(center.x, center.y, radius + 9f)) return false;
            if (pass < 2 && shape != null && settings.biome == Biome.Desert && shape.InCanyon(center.x, center.y)) return false;
            if (shape != null)
            {
                shape.Sample(center.x, center.y, out TerrainTraits traits);
                if (traits.volcanic > 0.5f) return false;
            }
            bool coastal = kind == PoiKind.Landmark && settings.biome == Biome.Island;
            float minimum = float.MaxValue;
            float maximum = float.MinValue;
            float sum = 0f;
            int count = 0;
            for (int ring = 0; ring < 4; ring++)
            {
                float reach = radius * ring / 3f;
                int samples = ring == 0 ? 1 : ringAngles.Length;
                for (int k = 0; k < samples; k++)
                {
                    float angle = ringAngles[k] + ring * 0.11f;
                    float height = terrain.GetHeight(center.x + Mathf.Cos(angle) * reach, center.y + Mathf.Sin(angle) * reach);
                    if (height < dry && (!coastal || ring < 2)) return false;
                    if (height < sea + 0.2f) return false;
                    if (ring == 3 && coastal) continue;
                    minimum = Mathf.Min(minimum, height);
                    maximum = Mathf.Max(maximum, height);
                    sum += height;
                    count++;
                }
            }
            float relief = maximum - minimum;
            if (relief > reliefLimit) return false;
            int water = 0;
            float outer = radius + 8f;
            for (int k = 0; k < ringAngles.Length; k++)
            {
                float x = center.x + Mathf.Cos(ringAngles[k]) * outer;
                float z = center.y + Mathf.Sin(ringAngles[k]) * outer;
                if (terrain.GetHeight(x, z) < sea + 0.3f) water++;
            }
            if (water > 0 && !coastal) return false;
            if (coastal && water == 0 && pass < 2) return false;
            probe.relief = relief;
            probe.level = Mathf.Max(sum / count, dry + 0.3f);
            probe.score = relief * 0.9f;
            if (kind == PoiKind.DeadZone)
            {
                float raise = Mathf.Max(0f, sea + (WideZone(kind) ? wideZoneLevel : DeadzoneGround.minimumLevel) - probe.level);
                if (raise > 1.5f + pass * 2f) return false;
                probe.level += raise;
                probe.score += raise * 3f;
            }
            if (kind == PoiKind.Landmark && settings.biome == Biome.Tundra) probe.score = relief * 0.9f - probe.level * 0.08f;
            if (coastal) probe.score = relief * 0.5f - Mathf.Min(water, 6) * 1.5f;
            return true;
        }

        bool EvaluateShore(float radius, Vector2 center, float reliefLimit, out Probe probe)
        {
            probe = new Probe();
            float centerHeight = terrain.GetHeight(center.x, center.y);
            if (centerHeight < dry + 0.25f) return false;
            TerrainShape shape = terrain.shape;
            if (shape != null && shape.pondCount > 0 && shape.InPond(center.x, center.y, 3f)) return false;
            float bestShore = float.MaxValue;
            Vector2 bestDirection = Vector2.zero;
            bool bestFrozen = false;
            for (int k = 0; k < ringAngles.Length; k++)
            {
                var direction = new Vector2(Mathf.Cos(ringAngles[k]), Mathf.Sin(ringAngles[k]));
                float previous = centerHeight;
                for (float d = radius * 0.3f; d <= radius * 0.95f; d += 1.2f)
                {
                    Vector2 point = center + direction * d;
                    float height = terrain.GetHeight(point.x, point.y);
                    bool frozen = settings.biome == Biome.Tundra && shape != null && shape.pondCount > 0 && shape.InPond(point.x, point.y, 0f);
                    if (height < sea - 0.25f || frozen)
                    {
                        if (d < radius * 0.45f || d >= bestShore) break;
                        if (!frozen && previous > sea + 2.2f) break;
                        Vector2 deep = center + direction * (d + 9f);
                        bool open = frozen ? shape.InPond(deep.x, deep.y, 0f) : terrain.GetHeight(deep.x, deep.y) < sea - 0.5f;
                        if (!open) break;
                        bestShore = d;
                        bestDirection = direction;
                        bestFrozen = frozen;
                        break;
                    }
                    if (previous - height > 1.1f || height - previous > 1.1f) break;
                    previous = height;
                }
            }
            if (bestShore == float.MaxValue) return false;
            float minimum = float.MaxValue;
            float maximum = float.MinValue;
            float sum = 0f;
            int count = 0;
            for (int ring = 0; ring < 3; ring++)
            {
                float reach = radius * ring / 3f;
                int samples = ring == 0 ? 1 : ringAngles.Length;
                for (int k = 0; k < samples; k++)
                {
                    var direction = new Vector2(Mathf.Cos(ringAngles[k] + ring * 0.11f), Mathf.Sin(ringAngles[k] + ring * 0.11f));
                    if (ring > 0 && Vector2.Dot(direction, bestDirection) > 0.2f) continue;
                    float height = terrain.GetHeight(center.x + direction.x * reach, center.y + direction.y * reach);
                    if (height < dry) return false;
                    minimum = Mathf.Min(minimum, height);
                    maximum = Mathf.Max(maximum, height);
                    sum += height;
                    count++;
                }
            }
            float relief = maximum - minimum;
            if (relief > reliefLimit) return false;
            bool lake = shape != null && shape.pondCount > 0 && shape.InPond(center.x + bestDirection.x * (bestShore + 4f), center.y + bestDirection.y * (bestShore + 4f), 2f);
            probe.relief = relief;
            probe.level = Mathf.Max(sum / Mathf.Max(1, count), dry + 0.3f);
            probe.water = bestDirection;
            probe.shore = bestShore;
            probe.lake = lake;
            probe.frozen = bestFrozen;
            probe.score = relief * 0.8f + Mathf.Abs(bestShore - radius * 0.68f) * 0.3f - (lake ? 4f : 0f);
            return true;
        }

        bool FallbackSite(PoiKind kind, float radius, out Vector2 center, out Probe probe)
        {
            center = Vector2.zero;
            probe = new Probe();
            float bestRelief = float.MaxValue;
            float limit = islandRadius * 0.88f;
            for (float z = -limit; z <= limit; z += 8f)
            {
                for (float x = -limit; x <= limit; x += 8f)
                {
                    if (x * x + z * z > limit * limit) continue;
                    var candidate = new Vector2(x, z);
                    if (!Spaced(kind, radius, candidate, 0.6f, 3)) continue;
                    float minimum = float.MaxValue;
                    float maximum = float.MinValue;
                    float sum = 0f;
                    bool land = true;
                    for (int k = 0; k < ringAngles.Length && land; k++)
                    {
                        float height = terrain.GetHeight(x + Mathf.Cos(ringAngles[k]) * radius * 0.8f, z + Mathf.Sin(ringAngles[k]) * radius * 0.8f);
                        land = height > sea + 0.6f;
                        minimum = Mathf.Min(minimum, height);
                        maximum = Mathf.Max(maximum, height);
                        sum += height;
                    }
                    if (!land || maximum - minimum >= bestRelief) continue;
                    bestRelief = maximum - minimum;
                    center = candidate;
                    probe.relief = bestRelief;
                    probe.level = Mathf.Max(sum / ringAngles.Length, sea + terrain.beachHeight + 0.5f);
                }
            }
            return bestRelief < float.MaxValue;
        }

        void PlaceGates(PoiSite site)
        {
            site.gates.Clear();
            PoiKindSpec spec = Spec(site.info.kind, settings.biome);
            if (spec.road == 0) return;
            float radius = site.info.radius;
            if (site.info.kind == PoiKind.Town || site.info.kind == PoiKind.Village)
            {
                PlanStreets(site);
                return;
            }
            if (site.info.kind == PoiKind.FishingCamp)
            {
                Vector2 back = site.center - site.forward * (radius + 4f);
                if (GateValid(site, back)) site.gates.Add(back);
                return;
            }
            bool turnable = site.info.kind != PoiKind.Military;
            for (int turn = 0; turn < 8; turn++)
            {
                float yaw = site.yaw + (turn % 2 == 0 ? 1f : -1f) * ((turn + 1) / 2) * 45f;
                if (!turnable && turn > 0) break;
                var direction = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
                Vector2 gate = site.center + direction * (radius + 4f);
                if (!GateValid(site, gate)) continue;
                site.yaw = yaw;
                site.gates.Add(gate);
                return;
            }
        }

        bool GateValid(PoiSite site, Vector2 gate)
        {
            if (gate.magnitude > islandRadius * 0.98f) return false;
            if (terrain.GetHeight(gate.x, gate.y) < dry + 0.2f) return false;
            TerrainShape shape = terrain.shape;
            if (shape != null && shape.pondCount > 0 && shape.InPond(gate.x, gate.y, 3f)) return false;
            for (int i = 0; i < sites.Count; i++)
            {
                if (sites[i] == site) continue;
                float limit = sites[i].info.radius + 4f;
                if ((sites[i].center - gate).sqrMagnitude < limit * limit) return false;
            }
            return true;
        }

        void AddTerrainPatches(PoiSite site)
        {
            PoiInfo info = site.info;
            PoiKindSpec spec = Spec(info.kind, settings.biome);
            Vector2 center = site.center;
            if (site.cavern.Length > 0)
            {
                CavernPatches(site);
                return;
            }
            if (site.piece.Length > 0)
            {
                PiecePatches(site);
                return;
            }
            if (info.kind == PoiKind.FishingCamp)
            {
                Vector2 land = center - site.water * (info.radius * 0.18f);
                patches.Add(new TerrainPatch { center = land, flatRadius = Mathf.Min(info.radius * spec.flat, Mathf.Max(5f, site.shore - 3f)), blend = spec.blend, height = site.level, flatten = true, style = GroundStyle.None });
            }
            else
            {
                patches.Add(new TerrainPatch { center = center, flatRadius = WideZone(info.kind) ? DeadzoneGround.flat : info.radius * spec.flat, blend = Mathf.Max(spec.blend, site.blend), height = site.level - (settings.biome == Biome.Cavern && info.kind != PoiKind.DeadZone ? TerrainGenerator.pieceSettle : 0f), flatten = true, paintRadius = info.radius * spec.paint, style = spec.style });
            }
            if (info.kind == PoiKind.Airfield) PoiAirfield.Pave(site, patches);
            switch (info.kind)
            {
                case PoiKind.Village:
                case PoiKind.Town:
                    break;
                default:
                    if (site.gates.Count == 0 || settings.generation >= 2) break;
                    Vector2 gate = site.gates[0];
                    Vector2 inward = (center - gate).normalized;
                    float depth = Approach(info.kind, info.radius);
                    if (depth > 0f) roads.Add(new RoadSegment { start = gate, end = gate + inward * depth, width = spec.road == 2 ? 5.5f : 4f });
                    break;
            }
        }

        static float Approach(PoiKind kind, float radius)
        {
            switch (kind)
            {
                case PoiKind.Military: return radius - 30f;
                case PoiKind.Farm: return radius * 0.7f;
                case PoiKind.Trader: return radius - 2f;
                case PoiKind.Landmark: return radius * 0.45f;
                case PoiKind.DeadZone: return 9f;
                case PoiKind.Airfield: return 46f;
                case PoiKind.Outpost: return radius * 0.6f;
                case PoiKind.GasStation: return 6f;
                case PoiKind.FishingCamp: return radius * 0.55f;
                case PoiKind.Cabin: return radius * 0.45f;
                default: return 0f;
            }
        }

        static string NameFor(PoiRule rule, int ordinal, PoiKind kind)
        {
            if (rule.names != null && rule.names.Length > 0)
            {
                string name = rule.names[ordinal % rule.names.Length];
                if (!string.IsNullOrEmpty(name)) return ordinal >= rule.names.Length ? name + " " + (ordinal / rule.names.Length + 1) : name;
            }
            switch (kind)
            {
                case PoiKind.Town: return "Cidade";
                case PoiKind.Village: return "Vilarejo " + (ordinal + 1);
                case PoiKind.Farm: return "Fazenda " + (ordinal + 1);
                case PoiKind.Military: return "Base Militar";
                case PoiKind.Airfield: return "Base Aérea";
                case PoiKind.Camp: return "Acampamento " + (ordinal + 1);
                case PoiKind.SurvivorCamp: return "Abrigo " + (ordinal + 1);
                case PoiKind.FishingCamp: return "Pesqueiro " + (ordinal + 1);
                case PoiKind.GasStation: return "Posto " + (ordinal + 1);
                case PoiKind.Outpost: return "Posto Avançado " + (ordinal + 1);
                case PoiKind.Trader: return "Posto de Troca";
                case PoiKind.BossArena: return "Arena";
                case PoiKind.Castle: return "Castelo";
                case PoiKind.Landmark: return "Marco";
                default: return "Cabana " + (ordinal + 1);
            }
        }

        static float[] BuildRing(int count)
        {
            var angles = new float[count];
            for (int i = 0; i < count; i++) angles[i] = i * Mathf.PI * 2f / count;
            return angles;
        }
    }
}
