using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class PoiPlanner
    {
        public const string innerTrader = "vendedor";
        const float gateDriveway = 10f;
        static readonly Vector3 firstStall = new Vector3(-12.097824f, -0.214f, 34.425354f);
        const float firstStallYaw = -166.5f;

        static bool ManyGates(PoiSite site) => site.streets != null || site.gateYaws != null || site.piece.Length > 0;

        void PlaceCaverns()
        {
            TerrainShape shape = terrain.shape;
            if (shape == null) return;
            IReadOnlyList<CavernSite> plan = shape.cavernSites;
            for (int i = 0; i < plan.Count; i++) PlaceCavern(shape, plan[i]);
        }

        void PlaceCavern(TerrainShape shape, CavernSite plan)
        {
            Vector2 center = plan.center;
            float radius = plan.radius;
            float level = plan.level;
            float yaw = plan.yaw;
            float[] gates = shape.CavernGates(plan.id);
            PoiKind kind = PoiKind.Landmark;
            switch (plan.id)
            {
                case "cidadela":
                case "ponte":
                case "afundado":
                    kind = PoiKind.Castle;
                    break;
                case "vila":
                    kind = PoiKind.Town;
                    break;
                case "ferro":
                    kind = PoiKind.Military;
                    break;
                case "nadir":
                    kind = PoiKind.DeadZone;
                    break;
                case "arena":
                    kind = PoiKind.BossArena;
                    break;
                case "mercador":
                    kind = PoiKind.Trader;
                    if (TraderInside(out Vector2 stall, out float stallYaw, out float stallLevel))
                    {
                        AddCavern(kind, plan.id, innerTrader, stall, 5f, stallLevel, stallYaw, null);
                        return;
                    }
                    break;
                case "geodo":
                    center = shape.PlanToWorld(52.5f, 502f);
                    radius = 26f;
                    break;
                case "bosque":
                    radius = 25f;
                    break;
                default:
                    radius = 26f;
                    break;
            }
            if (kind == PoiKind.Landmark)
            {
                gates = null;
                level = plan.id == "veu" ? sea + 3.4f : terrain.GetHeight(center.x, center.y);
                if (plan.id == "geodo") yaw = Mathf.Atan2(-center.x, -center.y) * Mathf.Rad2Deg;
            }
            AddCavern(kind, plan.id, plan.id, center, radius, level, yaw, gates != null && gates.Length > 0 ? gates : null);
        }

        void AddCavern(PoiKind kind, string id, string layout, Vector2 center, float radius, float level, float yaw, float[] gates)
        {
            var rule = new PoiRule { kind = kind, names = new[] { PoiCatalog.CavernName(id) }, layouts = new[] { layout } };
            var site = new PoiSite { rule = rule, level = level, yaw = yaw, layout = layout, cavern = id, gateYaws = gates };
            site.info = new PoiInfo { index = sites.Count, kind = kind, name = rule.names[0], position = new Vector3(center.x, level, center.y), radius = radius };
            site.seed = WorldNoise.Combine(settings.seed, 7001 + sites.Count * 131 + (int)kind);
            sites.Add(site);
        }

        bool TraderInside(out Vector2 center, out float yaw, out float level)
        {
            center = Vector2.zero;
            yaw = 0f;
            level = 0f;
            PoiSite town = sites.Find(site => site.cavern == "vila");
            AbismoSet set = town != null ? AbismoLibrary.ChooseSet(town.layout, town.seed, terrain.shape.cavernMirrored) : null;
            if (set is null || set.traders.Length == 0) return false;
            bool mirrored = terrain.shape.cavernMirrored;
            Vector3 stall = mirrored ? new Vector3(-firstStall.x, firstStall.y, firstStall.z) : firstStall;
            Vector3 place = town.info.position + Quaternion.Euler(0f, town.yaw, 0f) * stall;
            center = new Vector2(place.x, place.z);
            level = place.y;
            yaw = town.yaw + (mirrored ? -firstStallYaw : firstStallYaw);
            return true;
        }

        void SeatTrader()
        {
            PoiSite town = sites.Find(site => site.cavern == "vila");
            PoiSite shop = sites.Find(site => site.layout == innerTrader);
            AbismoSet set = town != null && shop != null ? AbismoLibrary.ChooseSet(town.layout, town.seed, terrain.shape.cavernMirrored) : null;
            if (set is null || set.traders.Length == 0) return;
            AbismoSet.Spot stall = set.traders[0];
            shop.info.position = town.info.position + Quaternion.Euler(0f, town.yaw, 0f) * stall.position;
            shop.level = shop.info.position.y;
            shop.yaw = town.yaw + stall.yaw;
        }

        void CavernPatches(PoiSite site)
        {
            Vector2 center = site.center;
            float radius = site.info.radius;
            switch (site.info.kind)
            {
                case PoiKind.Castle:
                    if (site.cavern == "ponte")
                    {
                        for (int side = -1; side <= 1; side += 2) patches.Add(new TerrainPatch { center = center + site.forward * (side * 43f), height = site.level, paintRadius = 17f, style = GroundStyle.Plaza });
                        break;
                    }
                    patches.Add(new TerrainPatch { center = center, height = site.level, paintRadius = radius * (site.cavern == "afundado" ? 0.62f : 0.9f), style = GroundStyle.Plaza });
                    break;
                case PoiKind.Town:
                    patches.Add(new TerrainPatch { center = center, height = site.level, paintRadius = radius * 0.5f, style = GroundStyle.Plaza });
                    break;
                case PoiKind.Military:
                    patches.Add(new TerrainPatch { center = center, height = site.level, paintRadius = radius * 0.72f, style = GroundStyle.Concrete });
                    break;
                case PoiKind.BossArena:
                    patches.Add(new TerrainPatch { center = center, flatRadius = radius, blend = 10f, height = site.level - TerrainGenerator.pieceSettle, flatten = true, paintRadius = radius * 0.9f, style = GroundStyle.Arena });
                    break;
                case PoiKind.Trader:
                    if (site.layout == innerTrader) break;
                    patches.Add(new TerrainPatch { center = center, flatRadius = radius, blend = 9f, height = site.level - TerrainGenerator.pieceSettle, flatten = true, paintRadius = radius * 0.66f, style = GroundStyle.Yard });
                    break;
                case PoiKind.DeadZone:
                    patches.Add(new TerrainPatch { center = center, flatRadius = WideZone(PoiKind.DeadZone) ? DeadzoneGround.flat : radius * 0.9f, blend = DeadzoneGround.blend, height = site.level, flatten = true });
                    break;
                default:
                    patches.Add(new TerrainPatch { center = center, flatRadius = site.cavern == "veu" ? 13f : radius * 0.82f, blend = 9f, height = site.level - TerrainGenerator.pieceSettle, flatten = true, paintRadius = 0f, style = GroundStyle.None });
                    break;
            }
        }

        void OpenGates(int index)
        {
            PoiSite site = sites[index];
            for (int g = 0; g < site.gateYaws.Length; g++)
            {
                var direction = new Vector2(Mathf.Sin(site.gateYaws[g] * Mathf.Deg2Rad), Mathf.Cos(site.gateYaws[g] * Mathf.Deg2Rad));
                AddPort(index, site.center + direction * (site.info.radius + 4f), direction, -1, true);
            }
        }

        void OpenRest()
        {
            for (int i = 0; i < sites.Count; i++)
            {
                PoiSite site = sites[i];
                bool built = site.piece.Length > 0;
                if (Roadless(site)) continue;
                if (!built && (site.gateYaws == null || site.gates.Count >= site.gateYaws.Length) || built && site.gates.Count >= Gates(site)) continue;
                ports.Clear();
                if (built) OpenPiece(i);
                else OpenGates(i);
                for (int p = 0; p < ports.Count; p++)
                {
                    Port port = ports[p];
                    if (site.gates.Exists(gate => (gate - port.point).sqrMagnitude < 4f)) continue;
                    bool joined = Join(port);
                    if (!joined && built)
                    {
                        jointTight = true;
                        joined = Join(port);
                        jointTight = false;
                    }
                    if (!joined) warnings.Add("Portão sem estrada em " + site.info.name);
                }
            }
        }

        bool Join(Port port)
        {
            forced = true;
            System.Array.Clear(cellPort, 0, cellPort.Length);
            ResetField();
            for (int l = 0; l < network.lines.Count; l++) SeedLine(l);
            Spread(false);
            forced = false;
            return field[port.cell] < float.MaxValue && Finish(port, Follow(port), RoadClass.Street, 6.5f) != null;
        }
    }
}
