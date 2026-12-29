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
                    lots.Add(new Lot { rule = rule, ordinal = k, set = set, wish = rule.wish, radius = radius, rank = radius + (rule.kind == PoiKind.BossArena ? 95f : coast ? 45f : radius > 88f ? 60f : !(set is null) && set.sloped ? 30f : 0f) });
                }
            }
            Order(lots);
            var known = new Dictionary<string, List<Spot>>();
            for (int i = 0; i < lots.Count; i++) lots[i].spots = Scout(lots[i], known);
            long scouted = watch.ElapsedMilliseconds;
            var plans = new List<(List<PoiSite> layout, int missing, float cost)>();
            int good = 0;
            for (int s = 0; s < stages.Length && good == 0; s++)
            {
                for (int turn = 0; turn < layoutsPerStage && good < goodLayouts; turn++)
                {
                    var random = new System.Random(WorldNoise.Combine(settings.seed, 52361 + s * 97 + turn));
                    List<PoiSite> layout = Arrange(lots, stages[s], turn, random, out int missing, out float cost);
                    if (missing == 0) good++;
                    else Order(lots);
                    plans.Add((layout, missing, cost));
                }
            }
            plans.Sort((a, b) => a.missing != b.missing ? a.missing.CompareTo(b.missing) : a.cost.CompareTo(b.cost));
            long fitted = watch.ElapsedMilliseconds;
            int tries = 0;
            int chosen = 0;
            int least = int.MaxValue;
            for (int k = 0; k < Mathf.Min(plans.Count, least >= 4 ? roadTries + 5 : roadTries) && least > 0; k++)
            {
                tries++;
                int faults = Connect(plans[k].layout) + plans[k].missing * 9;
                if (faults >= least) continue;
                least = faults;
                chosen = k;
            }
            if (chosen != tries - 1) Connect(plans[chosen].layout);
            missingLots = plans[chosen].missing;
            for (int i = 0; i < lots.Count; i++) if (!sites.Exists(site => site.rule == lots[i].rule && site.ordinal == lots[i].ordinal)) warnings.Add($"Sem espaço para {lots[i].rule.names[Mathf.Min(lots[i].ordinal, lots[i].rule.names.Length - 1)]} (raio {lots[i].radius:0}, {lots[i].spots.Count} pontos possíveis)");
            islandMilliseconds = watch.ElapsedMilliseconds;
            Debug.Log($"[Mundo] ilha arrumada: {scouted} ms procurando, {fitted - scouted} ms encaixando, {islandMilliseconds - fitted} ms em {tries} traçados de estrada");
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
                site.seed = WorldNoise.Combine(settings.seed, 7001 + i * 131 + (int)site.info.kind);
                sites.Add(site);
            }
            PlanNetwork();
            int faults = 0;
            for (int i = 0; i < sites.Count; i++)
            {
                if (sites[i].piece.Length == 0 || Roadless(sites[i])) continue;
                faults += sites[i].gates.Count == 0 ? sites[i].info.kind == PoiKind.Cabin ? 2 : 4 : Mathf.Max(0, Gates(sites[i]) - sites[i].gates.Count);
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
                for (float z = -limit; z <= limit; z += lotStep)
                {
                    for (float x = -limit; x <= limit; x += lotStep)
                    {
                        var point = new Vector2(x, z);
                        if (point.sqrMagnitude > limit * limit || Spec(lot.rule.kind, settings.biome).road > 0 && !OnNetwork(point)) continue;
                        if (lot.wish.sea > 0f && !SeaWithin(point, lot.wish.sea)) continue;
                        Probe probe;
                        if (!(built ? EvaluatePiece(lot.set, radius, point, 0f, pass, out probe) : Evaluate(lot.rule.kind, radius, point, relief * (1f + pass * 0.45f), pass, out probe))) continue;
                        float score = probe.score + (built ? 0f : Preference(lot.rule.kind, point) + Lowland(lot.rule.kind, probe.level));
                        if (built) score += Mathf.Max(0f, probe.relief - radius * 0.1f) * 1.4f;
                        var spot = new Spot { point = point, probe = probe, score = score };
                        if ((coast || built && lot.set.sloped) && Stuck(none, Raise(lot, spot, 0, still), false, true)) continue;
                        found.Add(spot);
                    }
                }
            }
            known[key] = found;
            return found;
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

        List<PoiSite> Arrange(List<Lot> lots, float strict, int turn, System.Random random, out int missing, out float cost)
        {
            var layout = new List<PoiSite>();
            missing = 0;
            cost = 0f;
            for (int i = 0; i < lots.Count; i++)
            {
                Lot lot = lots[i];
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
                    missing++;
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
                float score = lot.spots[s].score + (float)random.NextDouble() * (1.5f + turn * 1.3f) - lot.spots[s].probe.level * lot.wish.high;
                if (score - spreadBonus >= best || !Roomy(layout, lot, lot.spots[s].point, strict, ref score) || score >= best) continue;
                if (!(lot.set is null) && (lot.set.shores.Length > 0 || lot.set.sloped) && Stuck(layout, Raise(lot, lot.spots[s], 0, random), strict > 0.6f, strict < 0.35f)) continue;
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
            if (!(lot.set is null)) Fit(site, lot.set);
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
                if (gap < Mathf.Max(lot.radius < 24f ? strict < 0.1f ? 6f : strict < 0.4f ? 8f : 14f : strict < 0.1f ? 8f : strict < 0.4f ? 12f : 20f, Breath(kind, other.info.kind) * strict) || away < Apart(kind, other.info.kind) * strict) return false;
                nearest = Mathf.Min(nearest, gap);
                if (Shuts(other, point, lot.radius)) return false;
                if (lot.rule.fitted && other.rule.fitted && other.layout == lot.rule.layouts[0] && away < 280f * strict) return false;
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
