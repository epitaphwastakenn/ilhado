using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        sealed class Lot
        {
            public PoiRule rule;
            public int ordinal;
            public AbismoSet set;
            public PieceCatalog.Place wish;
            public float radius;
            public float rank;
            public List<Spot> spots;
        }

        struct Spot
        {
            public Vector2 point;
            public Probe probe;
            public float score;
        }

        const float lotStep = 11f;
        const int enoughSpots = 160;
        const int layoutsPerStage = 6;
        const int goodLayouts = 4;
        const int roadTries = 3;
        const float spreadReach = 130f;
        const float spreadBonus = 4.5f;
        const float shoreCost = 26f;
        const float zoneSkirt = 22f;
        const float zoneSqueezed = 12f;
        const float dugLevel = 3.4f;
        const float squeezed = 4.5f;
        const float crestReach = 46f;
        const float moveLeast = 22f;
        const int snowLayouts = 10;
        const int barrenLayouts = 5;
        const int mostLaps = 48;
        const int lapsGood = 3;
        const int vital = 4;
        const int snowTries = 12;
        const int barrenTries = 4;
        const int mostMoves = 9;
        const int snowGood = 10;
        const float servedCost = 900f;
        const int packStarts = 2;
        const int packSteps = 260;
        const int packGuesses = 14;
        const float packRadius = 44f;
        const float heavyRadius = 66f;
        const int movesEach = 4;
        static readonly float[] stages = { 1f, 0.75f, 0.5f, 0.3f };

        public int missingLots { get; private set; }
        public long islandMilliseconds { get; private set; }

        void PlaceIsland(PoiRule[] rules)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var lots = new List<Lot>();
            for (int r = 0; r < rules.Length; r++)
            {
                PoiRule rule = rules[r];
                if (rule == null) continue;
                for (int k = 0; k < rule.count; k++)
                {
                    AbismoSet set = Chosen(rule, k);
                    float radius = rule.footprint > 0f ? rule.footprint : WideZone(rule.kind) ? DeadzoneGround.wideRadius : Spec(rule.kind, settings.biome).radius;
                    bool coast = !(set is null) && set.shores.Length > 0;
                    lots.Add(new Lot { rule = rule, ordinal = k, set = set, wish = rule.wish, radius = radius, rank = radius + (rule.kind == PoiKind.BossArena ? 95f : coast ? 45f : radius > 88f ? 60f : !(set is null) && set.sloped ? 30f : 0f) + rule.wish.first });
                }
            }
            Order(lots);
            var known = new Dictionary<string, List<Spot>>();
            for (int i = 0; i < lots.Count; i++) lots[i].spots = Scout(lots[i], known);
            long scouted = watch.ElapsedMilliseconds;
            var plans = new List<(List<PoiSite> layout, int missing, float cost)>();
            int good = 0;
            bool snowy = settings.biome == Biome.Tundra;
            int turns = snowy ? snowLayouts : layoutsPerStage;
            int wanted = snowy ? snowGood : goodLayouts;
            for (int s = 0; s < (snowy ? 1 : stages.Length) && good == 0; s++)
            {
                for (int turn = 0; turn < turns && good < wanted && (!snowy || good > 0 || turn < barrenLayouts); turn++)
                {
                    var random = new System.Random(WorldNoise.Combine(settings.seed, 52361 + s * 97 + turn));
                    List<PoiSite> layout = Arrange(lots, snowy ? Pack(lots, stages[s], turn, random, packStarts, out _) : null, stages[s], turn, random, out int missing, out float cost);
                    if (missing == 0) good++;
                    else Order(lots);
                    plans.Add((layout, missing, cost));
                }
            }
            for (int lap = 0; snowy && lap < mostLaps && good < lapsGood; lap++)
            {
                var random = new System.Random(WorldNoise.Combine(settings.seed, 90017 + lap * 911));
                Dictionary<Lot, Spot> packed = Pack(lots, 0.05f, lap % 6, random, 1, out bool whole);
                if (!whole && (good > 0 || lap % 8 != 7)) continue;
                Order(lots);
                List<PoiSite> layout = Arrange(lots, packed, 0.05f, lap % 6, random, out int missing, out float cost);
                if (missing == 0) good++;
                plans.Add((layout, missing, cost));
            }
            plans.Sort((a, b) => a.missing != b.missing ? a.missing.CompareTo(b.missing) : a.cost.CompareTo(b.cost));
            long fitted = watch.ElapsedMilliseconds;
            int tries = 0;
            int chosen = 0;
            int least = int.MaxValue;
            for (int k = 0; k < Mathf.Min(plans.Count, settings.biome == Biome.Tundra ? plans[0].missing > 0 ? barrenTries : snowTries : least >= 4 ? roadTries + 5 : roadTries) && least > 0; k++)
            {
                tries++;
                int faults = Connect(plans[k].layout) + plans[k].missing * 9;
                if (faults >= least) continue;
                least = faults;
                chosen = k;
            }
            if (chosen != tries - 1) Connect(plans[chosen].layout);
            if (snowy && least > plans[chosen].missing * 9) Mend(lots, plans[chosen].layout, least - plans[chosen].missing * 9);
            missingLots = plans[chosen].missing;
            for (int i = 0; i < lots.Count; i++) if (!sites.Exists(site => site.rule == lots[i].rule && site.ordinal == lots[i].ordinal)) warnings.Add($"Sem espaço para {lots[i].rule.names[Mathf.Min(lots[i].ordinal, lots[i].rule.names.Length - 1)]} (raio {lots[i].radius:0}, {lots[i].spots.Count} pontos possíveis)");
            islandMilliseconds = watch.ElapsedMilliseconds;
            Debug.Log($"[Mundo] ilha arrumada: {scouted} ms procurando, {fitted - scouted} ms encaixando, {islandMilliseconds - fitted} ms em {tries} traçados de estrada");
        }

        void Mend(List<Lot> lots, List<PoiSite> layout, int least)
        {
            var random = new System.Random(WorldNoise.Combine(settings.seed, 77153));
            var moved = new Dictionary<PoiRule, int>();
            for (int round = 0; round < mostMoves && least > 0; round++)
            {
                int bad = -1;
                for (int i = 0; i < sites.Count && bad < 0; i++)
                {
                    if (sites[i].piece.Length == 0 || Hurts(i) == 0) continue;
                    moved.TryGetValue(sites[i].rule, out int count);
                    if (count >= (sites[i].info.radius > heavyRadius ? 1 : movesEach)) continue;
                    moved[sites[i].rule] = count + 1;
                    bad = i;
                }
                if (bad < 0) break;
                PoiSite before = layout[bad];
                Lot lot = lots.Find(one => one.rule == before.rule);
                layout.RemoveAt(bad);
                float limit = float.MaxValue;
                int pick = -1;
                for (int s = 0; s < lot.spots.Count; s++)
                {
                    Vector2 point = lot.spots[s].point;
                    if ((point - before.center).sqrMagnitude < moveLeast * moveLeast) continue;
                    float score = lot.spots[s].score + (float)random.NextDouble() * 14f - lot.spots[s].probe.level * lot.wish.high - point.y * lot.wish.north;
                    if (score >= limit || !Roomy(layout, lot, point, 0.3f, ref score) || score >= limit) continue;
                    if (!Roadless(before) && !Served(point, lot.radius) || OnRoad(point, lot.radius, Roadless(before)) || (lot.set.shores.Length > 0 || lot.set.sloped || lot.spots[s].probe.lake) && Stuck(layout, Raise(lot, lot.spots[s], 0, random), false, true)) continue;
                    limit = score;
                    pick = s;
                }
                layout.Insert(bad, pick < 0 ? before : Raise(lot, lot.spots[pick], bad, random));
                if (pick < 0) continue;
                int faults = Connect(layout);
                if (faults < least)
                {
                    least = faults;
                    continue;
                }
                layout[bad] = before;
                Connect(layout);
            }
        }

        bool Served(Vector2 point, float radius)
        {
            int fine = 0;
            for (int k = 0; k < ringAngles.Length; k++)
            {
                int cell = CellOf(point + new Vector2(Mathf.Cos(ringAngles[k]), Mathf.Sin(ringAngles[k])) * (radius + 12f));
                if (cell >= 0 && (cellBlock[cell] & 7) == 0 && field[cell] < servedCost) fine++;
            }
            return fine >= 4;
        }

        bool OnRoad(Vector2 point, float radius, bool every)
        {
            for (int l = 0; l < network.lines.Count; l++)
            {
                RoadLine line = network.lines[l];
                if (line.site >= 0 || !every && line.kind == RoadClass.Track) continue;
                for (int k = 0; k < line.points.Length; k += 3) if ((line.points[k] - point).sqrMagnitude < radius * radius) return true;
            }
            return false;
        }

        int Hurts(int index)
        {
            PoiSite site = sites[index];
            if (!Roadless(site) && site.gates.Count < Gates(site)) return 1;
            float limit = site.info.radius - 1f;
            for (int l = 0; l < network.lines.Count; l++)
            {
                RoadLine line = network.lines[l];
                if (line.site >= 0 || line.startSite == index || line.endSite == index) continue;
                for (int k = 0; k < line.points.Length; k += 2) if ((line.points[k] - site.center).sqrMagnitude < limit * limit) return 1;
            }
            return 0;
        }

        int Connect(List<PoiSite> layout)
        {
            sites.Clear();
            roads.Clear();
            patches.Clear();
            warnings.Clear();
            BuildGrid();
            for (int i = 0; i < layout.Count; i++)
            {
                PoiSite site = layout[i];
                site.info.index = i;
                if (settings.biome == Biome.Tundra) site.yaw = site.raisedYaw;
                site.seed = WorldNoise.Combine(settings.seed, 7001 + i * 131 + (int)site.info.kind);
                sites.Add(site);
            }
            PlanNetwork();
            int faults = 0;
            for (int i = 0; i < sites.Count; i++)
            {
                if (sites[i].piece.Length == 0 || Roadless(sites[i])) continue;
                faults += sites[i].gates.Count == 0 ? sites[i].info.kind == PoiKind.Cabin ? 2 : 4 : Mathf.Max(0, Gates(sites[i]) - sites[i].gates.Count) * (settings.biome == Biome.Tundra ? 2 : 1);
            }
            for (int l = 0; l < network.lines.Count; l++) if (network.lines[l].site < 0 && Tramples(network.lines[l])) faults += 5;
            return faults;
        }

        bool Tramples(RoadLine line)
        {
            for (int i = 0; i < sites.Count; i++)
            {
                if (i == line.startSite || i == line.endSite) continue;
                float limit = sites[i].info.radius - 1f;
                for (int k = 0; k < line.points.Length; k += 2) if ((line.points[k] - sites[i].center).sqrMagnitude < limit * limit) return true;
            }
            return false;
        }

        List<Spot> Scout(Lot lot, Dictionary<string, List<Spot>> known)
        {
            bool built = !(lot.set is null);
            bool plain = built && lot.set.shores.Length == 0 && !lot.set.follows;
            string key = plain ? $"plano {Spec(lot.rule.kind, settings.biome).road > 0} {Mathf.CeilToInt(lot.radius / 3f)} {lot.wish.sea:0}" : built ? lot.set.label + " " + lot.wish.sea.ToString("0") : lot.rule.kind.ToString();
            bool lakeside = built && lot.wish.lake > 0f && lot.set.shores.Length == 0;
            float cut = built ? lot.wish.cut : 0f;
            if (lakeside || lot.wish.inland > 0f || cut > 0f) key += $" lago {lot.wish.lake:0} seco {lot.wish.inland:0} corte {cut:0.00}";
            if (known.TryGetValue(key, out List<Spot> found)) return found;
            found = new List<Spot>();
            float radius = plain ? Mathf.CeilToInt(lot.radius / 3f) * 3f : lot.radius;
            float relief = Spec(lot.rule.kind, settings.biome).relief;
            if (WideZone(lot.rule.kind)) relief = wideZoneRelief;
            float limit = islandRadius * 0.98f;
            int enough = enoughSpots;
            bool coast = built && lot.set.shores.Length > 0;
            var none = new List<PoiSite>();
            var still = new System.Random(1);
            for (int pass = built ? 3 : 0; pass < 4 && found.Count < enough || coast && pass < 7 && found.Count < 40 || built && !coast && pass < 6 && found.Count < (radius > 55f ? 700 : 60); pass++)
            {
                found.Clear();
                float stride = settings.biome == Biome.Tundra && radius > 88f ? lotStep * 0.6f : lotStep;
                for (float z = -limit; z <= limit; z += stride)
                {
                    for (float x = -limit; x <= limit; x += stride)
                    {
                        var point = new Vector2(x, z);
                        if (point.sqrMagnitude > limit * limit || Spec(lot.rule.kind, settings.biome).road > 0 && !OnNetwork(point)) continue;
                        if (lot.wish.sea > 0f && !SeaWithin(point, lot.wish.sea)) continue;
                        Vector2 ice = Vector2.zero;
                        if (lakeside && !IceNear(point, radius, lot.wish.lake, out ice)) continue;
                        Probe probe;
                        if (!(built ? EvaluatePiece(lot.set, radius, point, radius * cut, pass, out probe) : Evaluate(lot.rule.kind, radius, point, relief * (1f + pass * 0.45f), pass, out probe))) continue;
                        if (lakeside)
                        {
                            probe.lake = true;
                            probe.water = ice;
                        }
                        float score = probe.score + (built ? 0f : Preference(lot.rule.kind, point) + Lowland(lot.rule.kind, probe.level));
                        if (cut > 0f) score = probe.relief * 0.4f;
                        else if (built) score += Mathf.Max(0f, probe.relief - radius * 0.1f) * 1.4f;
                        if (built && !coast && settings.biome == Biome.Tundra && lot.set.pits.Length > 0 && probe.level < sea + dugLevel) score += shoreCost;
                        if (lot.wish.inland > 0f && Coastal(point, radius, lot.wish.inland)) score += shoreCost;
                        var spot = new Spot { point = point, probe = probe, score = score };
                        if ((coast || lakeside || built && lot.set.sloped) && Stuck(none, Raise(lot, spot, 0, still), false, true)) continue;
                        found.Add(spot);
                    }
                }
            }
            if (lot.wish.high > 1f && built) for (int i = 0; i < found.Count; i++) found[i] = Crested(found[i], radius);
            known[key] = found;
            return found;
        }

        Spot Crested(Spot spot, float radius)
        {
            float around = 0f;
            for (int k = 0; k < ringAngles.Length; k++) around += terrain.GetHeight(spot.point.x + Mathf.Cos(ringAngles[k]) * (radius + crestReach), spot.point.y + Mathf.Sin(ringAngles[k]) * (radius + crestReach));
            spot.score -= (spot.probe.level - around / ringAngles.Length) * 1.2f;
            return spot;
        }

        bool Coastal(Vector2 point, float radius, float wanted)
        {
            for (float reach = radius; reach <= radius + wanted; reach += 12f) if (SeaWithin(point, reach)) return true;
            return false;
        }

        bool IceNear(Vector2 point, float radius, float wanted, out Vector2 way)
        {
            way = Vector2.zero;
            TerrainShape shape = terrain.shape;
            if (shape == null || shape.pondCount == 0 || shape.PondEdgeDistance(point.x, point.y) > radius + wanted) return false;
            float best = float.MaxValue;
            for (int i = 0; i < shape.pondCount; i++)
            {
                TerrainPond pond = shape.Pond(i);
                float gap = Vector2.Distance(pond.center, point) - pond.radius;
                if (gap >= best) continue;
                best = gap;
                way = (pond.center - point).normalized;
            }
            return true;
        }

        bool SeaWithin(Vector2 point, float reach)
        {
            for (int k = 0; k < ringAngles.Length; k++)
            {
                var way = new Vector2(Mathf.Cos(ringAngles[k]), Mathf.Sin(ringAngles[k]));
                if (Wet(point + way * reach) && Wet(point + way * (reach + 14f)) && (terrain.shape == null || terrain.shape.pondCount == 0 || !terrain.shape.InPond(point.x + way.x * reach, point.y + way.y * reach, 4f))) return true;
            }
            return false;
        }

        static void Order(List<Lot> lots) => lots.Sort((a, b) => a.rank != b.rank ? b.rank.CompareTo(a.rank) : string.CompareOrdinal(a.rule.names[0], b.rule.names[0]));

        Dictionary<Lot, Spot> Pack(List<Lot> lots, float strict, int turn, System.Random random, int starts, out bool whole)
        {
            List<Lot> large = lots.FindAll(lot => lot.radius >= packRadius || lot.rule.kind == PoiKind.BossArena || !(lot.set is null) && lot.wish.lake > 0f && lot.set.shores.Length == 0);
            Dictionary<Lot, Spot> best = null;
            float least = float.MaxValue;
            for (int k = 0; k < starts; k++)
            {
                Dictionary<Lot, Spot> chosen = Juggle(large, strict, turn + k * 2, random, out float cost);
                if (cost >= least) continue;
                least = cost;
                best = chosen;
            }
            whole = best != null && best.Count == large.Count;
            return best;
        }

        Dictionary<Lot, Spot> Juggle(List<Lot> large, float strict, int turn, System.Random random, out float cost)
        {
            var chosen = new Dictionary<Lot, Spot>();
            var holders = new List<Lot>();
            var layout = new List<PoiSite>();
            var waiting = new List<Lot>(large);
            var alone = new List<PoiSite> { null };
            var clash = new List<int>();
            var fewest = new List<int>();
            for (int step = 0; step < packSteps && waiting.Count > 0; step++)
            {
                Lot lot = waiting[0];
                waiting.RemoveAt(0);
                if (lot.spots.Count == 0) continue;
                float tight = step < packSteps / 3 ? strict : 0.05f;
                int pick = Pick(layout, lot, tight, turn, random, out _);
                if (pick < 0)
                {
                    float lightest = float.MaxValue;
                    for (int t = 0; t < packGuesses; t++)
                    {
                        int guess = random.Next(lot.spots.Count);
                        PoiSite trial = Raise(lot, lot.spots[guess], 0, random);
                        float weight = lot.spots[guess].score * 0.4f - lot.spots[guess].probe.level * lot.wish.high * 0.4f;
                        clash.Clear();
                        for (int i = 0; i < layout.Count; i++)
                        {
                            alone[0] = layout[i];
                            float ignored = 0f;
                            if (Roomy(alone, lot, trial.center, 0.05f, ref ignored) && (lot.set is null || !FixedYaw(trial) || !Stuck(alone, trial, false, true))) continue;
                            clash.Add(i);
                            weight += layout[i].info.radius;
                        }
                        if (weight >= lightest) continue;
                        lightest = weight;
                        pick = guess;
                        fewest.Clear();
                        fewest.AddRange(clash);
                    }
                    for (int i = fewest.Count - 1; i >= 0; i--)
                    {
                        Lot evicted = holders[fewest[i]];
                        holders.RemoveAt(fewest[i]);
                        layout.RemoveAt(fewest[i]);
                        chosen.Remove(evicted);
                        waiting.Add(evicted);
                    }
                }
                chosen[lot] = lot.spots[pick];
                holders.Add(lot);
                layout.Add(Raise(lot, lot.spots[pick], layout.Count, random));
            }
            cost = 0f;
            for (int i = 0; i < waiting.Count; i++) cost += 1000f + waiting[i].radius * 10f;
            foreach (KeyValuePair<Lot, Spot> pair in chosen) cost += pair.Value.score - pair.Value.probe.level * pair.Key.wish.high;
            return chosen;
        }

        List<PoiSite> Arrange(List<Lot> lots, Dictionary<Lot, Spot> packed, float strict, int turn, System.Random random, out int missing, out float cost)
        {
            var layout = new List<PoiSite>();
            missing = 0;
            cost = 0f;
            for (int i = 0; packed != null && i < lots.Count; i++)
            {
                if (!packed.TryGetValue(lots[i], out Spot spot)) continue;
                cost += spot.score - spot.probe.level * lots[i].wish.high;
                layout.Add(Raise(lots[i], spot, layout.Count, random));
            }
            for (int i = 0; i < lots.Count; i++)
            {
                Lot lot = lots[i];
                if (packed != null && packed.ContainsKey(lot)) continue;
                int pick = Pick(layout, lot, strict, turn, random, out float best);
                if (pick < 0 && strict > 0.35f)
                {
                    pick = Pick(layout, lot, 0.3f, turn, random, out best);
                    best += 25f;
                }
                if (pick < 0)
                {
                    pick = Pick(layout, lot, 0.05f, turn, random, out best);
                    best += 70f;
                }

                if (pick < 0)
                {
                    missing += settings.biome == Biome.Tundra && (lot.radius >= heavyRadius || lot.wish.group != null) ? vital : 1;
                    cost += lot.radius;
                    lot.rank += 45f;
                    continue;
                }
                cost += best;
                layout.Add(Raise(lot, lot.spots[pick], layout.Count, random));
            }
            return layout;
        }

        int Pick(List<PoiSite> layout, Lot lot, float strict, int turn, System.Random random, out float best)
        {
            best = float.MaxValue;
            int pick = -1;
            for (int s = 0; s < lot.spots.Count; s++)
            {
                float score = lot.spots[s].score + (float)random.NextDouble() * (1.5f + turn * 1.3f) - lot.spots[s].probe.level * lot.wish.high - lot.spots[s].point.y * lot.wish.north;
                if (score - spreadBonus >= best || !Roomy(layout, lot, lot.spots[s].point, strict, ref score) || score >= best) continue;
                if (!(lot.set is null) && (lot.set.shores.Length > 0 || lot.set.sloped || lot.spots[s].probe.lake) && Stuck(layout, Raise(lot, lot.spots[s], 0, random), strict > 0.6f, strict < 0.35f)) continue;
                best = score;
                pick = s;
            }
            return pick;
        }

        PoiSite Raise(Lot lot, Spot spot, int index, System.Random random)
        {
            Probe probe = spot.probe;
            PoiKind kind = lot.rule.kind;
            var site = new PoiSite { rule = lot.rule, ordinal = lot.ordinal, level = probe.level, water = probe.water, shore = probe.shore, lake = probe.lake, frozen = probe.frozen };
            site.info = new PoiInfo { index = index, kind = kind, name = NameFor(lot.rule, lot.ordinal, kind), position = new Vector3(spot.point.x, probe.level, spot.point.y), radius = lot.radius };
            site.layout = lot.rule.layouts != null && lot.rule.layouts.Length > 0 ? lot.rule.layouts[lot.ordinal % lot.rule.layouts.Length] : string.Empty;
            site.yaw = Mathf.Atan2(-spot.point.x, -spot.point.y) * Mathf.Rad2Deg + ((float)random.NextDouble() * 2f - 1f) * 40f;
            if (kind == PoiKind.FishingCamp && probe.water.sqrMagnitude > 0.5f) site.yaw = Mathf.Atan2(probe.water.x, probe.water.y) * Mathf.Rad2Deg;
            site.theme = settings.themeCount > 0 ? lot.ordinal % settings.themeCount : 0;
            site.carved = lot.wish.cut > 0f ? probe.relief : 0f;
            site.beach = !(lot.set is null) && probe.lake;
            if (!(lot.set is null)) Fit(site, lot.set);
            site.raisedYaw = site.yaw;
            return site;
        }

        bool Roomy(List<PoiSite> layout, Lot lot, Vector2 point, float strict, ref float score)
        {
            PoiKind kind = lot.rule.kind;
            float nearest = spreadReach;
            for (int i = 0; i < layout.Count; i++)
            {
                PoiSite other = layout[i];
                float away = Vector2.Distance(other.center, point);
                float gap = away - other.info.radius - lot.radius;
                if (gap < Mathf.Max(lot.radius < 24f ? strict < 0.1f ? 6f : strict < 0.4f ? 8f : 14f : strict < 0.1f ? settings.biome == Biome.Tundra ? squeezed : 8f : strict < 0.4f ? 12f : 20f, Breath(kind, other.info.kind) * strict) || away < Apart(kind, other.info.kind) * strict) return false;
                if (settings.biome == Biome.Tundra && gap < (strict < 0.06f ? zoneSqueezed : zoneSkirt) && (kind == PoiKind.DeadZone || other.info.kind == PoiKind.DeadZone)) return false;
                nearest = Mathf.Min(nearest, gap);
                if (Shuts(other, point, lot.radius)) return false;
                if (lot.rule.fitted && other.rule.fitted && other.layout == lot.rule.layouts[0] && away < 280f * strict) return false;
                if (lot.wish.group != null && lot.wish.group == other.rule.wish.group && away < lot.wish.groupDistance * Mathf.Max(strict, 0.5f)) return false;
                if (lot.wish.apart == null && other.rule.wish.apart == null && lot.wish.beside == null) continue;
                if (lot.wish.apart == other.layout && other.layout.Length > 0 && away < lot.wish.apartDistance * strict) return false;
                if (other.rule.wish.apart != null && lot.rule.fitted && other.rule.wish.apart == lot.rule.layouts[0] && away < other.rule.wish.apartDistance * strict) return false;
                if (lot.wish.beside != null && lot.wish.beside == other.layout) score += Mathf.Max(0f, away - lot.wish.besideDistance) * 0.06f;
            }
            score -= nearest * (spreadBonus / spreadReach);
            return true;
        }

        static float Breath(PoiKind a, PoiKind b)
        {
            if (a == PoiKind.BossArena || b == PoiKind.BossArena)
            {
                PoiKind other = a == PoiKind.BossArena ? b : a;
                return KeepsOutOfArena(other) ? 120f : 60f;
            }
            if (a == PoiKind.DeadZone || b == PoiKind.DeadZone) return 48f;
            if (a == PoiKind.Trader && Hostile(b) || b == PoiKind.Trader && Hostile(a)) return 80f;
            if (Hostile(a) && Settled(b) || Settled(a) && Hostile(b)) return 48f;
            return Hub(a) || Hub(b) ? 30f : 22f;
        }

        static float Apart(PoiKind a, PoiKind b) => a == b ? a == PoiKind.Village ? 260f : a == PoiKind.Military ? 320f : a == PoiKind.Farm ? 210f : a == PoiKind.GasStation ? 300f : a == PoiKind.Camp ? 170f : a == PoiKind.FishingCamp ? 260f : 130f : 0f;
    }
}
