using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        struct CavePlant
        {
            public Vector3 point;
            public Vector3 normal;
            public float roll;
        }

        static readonly string[] islandCavePlants = { "Samambaia", "Grama", "Samambaia Grande", "Samambaia", "Grama", "Arbusto", "Cogumelos" };
        static readonly string[] tundraCavePlants = { "Grama Congelada", "Grama Congelada", "Grama Congelada", "Arbusto Nevado" };
        static readonly string[] cavernCavePlants = { "Cogumelos", "Cogumelos Marrons", "Cogumelos" };
        static readonly string[] desertCavePlants = { "Capim Seco", "Capim Seco", "Arbusto Seco" };

        readonly List<CavePlant> cavePlants = new List<CavePlant>();

        void PlantPortal(CaveBuild build, CaveRim[] rim)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                float travelled = 0f;
                float next = 0.4f;
                for (int k = 0; k < rimRays / 2; k++)
                {
                    CaveRim spot = rim[(s * k + rimRays) % rimRays];
                    CaveRim ahead = rim[(s * (k + 1) + rimRays) % rimRays];
                    if (!spot.valid || !ahead.valid || spot.height < 0.3f) continue;
                    travelled += Vector3.Distance(spot.point, ahead.point);
                    if (travelled < next) continue;
                    next = travelled + Mathf.Lerp(0.45f, 1.5f, PortalRoll(spot.point, 51));
                    AddPlant(build, spot.point + spot.outward * Mathf.Lerp(1.5f, 3.6f, PortalRoll(spot.point, 52)), 53);
                    if (PortalRoll(spot.point, 54) < 0.5f) AddPlant(build, spot.point + spot.outward * Mathf.Lerp(2.6f, 5.6f, PortalRoll(spot.point, 55)), 56);
                }
            }
        }

        void AddPlant(CaveBuild build, Vector3 point, int salt)
        {
            point.x += (PortalRoll(point, salt + 100) - 0.5f) * 0.9f;
            point.z += (PortalRoll(point, salt + 101) - 0.5f) * 0.9f;
            point.y = RawSurface(point.x, point.z);
            for (int c = 0; c < build.collars.Count; c++)
            {
                if (build.collars[c].Solid(point.x, point.y + 0.1f, point.z) > -0.12f) return;
            }
            for (int b = 0; b < build.boulders.Count; b++)
            {
                Vector3 way = build.boulders[b].center - point;
                if (new Vector2(way.x, way.z).sqrMagnitude < build.boulders[b].radii.x * build.boulders[b].radii.x * 0.6f) return;
            }
            Vector3 normal = SmoothNormal(surfaceHeights, point.x, point.z, 0f);
            if (normal.y < 0.6f || SurfaceGap(build.layout, point) < 0.5f || WalkwayDistance(build.layout, point.x, point.z) < 0.6f) return;
            cavePlants.Add(new CavePlant { point = point, normal = normal, roll = PortalRoll(point, salt) });
        }

        void DressCaves()
        {
            string[] names = biome == Biome.Cavern ? cavernCavePlants : biome == Biome.Tundra ? tundraCavePlants : biome == Biome.Desert ? desertCavePlants : islandCavePlants;
            for (int p = 0; p < cavePlants.Count; p++)
            {
                CavePlant plant = cavePlants[p];
                ScatterRule rule = DecorRule(names[Mathf.Min(names.Length - 1, (int)(plant.roll * names.Length))]);
                if (rule == null) continue;
                PrepareVariants(rule);
                if (variantStates.Count == 0 || variantStates[0].combineMesh == null) continue;
                float scale = Mathf.Lerp(rule.minScale, rule.maxScale, PortalRoll(plant.point, 61));
                float turn = PortalRoll(plant.point, 62) * 360f;
                Vector3 size = rule.prefab.transform.localScale * scale;
                ScatterSeat seat = variantStates[0].seat;
                SeatStyle stance = variantStates[0].stance;
                stance.surface = true;
                Matrix4x4 place = seat != null ? Settle(seat, plant.point.x, plant.point.z, turn, size, stance).matrix : Matrix4x4.TRS(plant.point - plant.normal * 0.04f, Quaternion.Euler(0f, turn, 0f), size);
                AddCombined(variantStates[0], rule, place);
            }
            cavePlants.Clear();
        }

        ScatterRule DecorRule(string prefabName)
        {
            for (int r = 0; r < map.scatter.Length; r++)
            {
                ScatterRule rule = map.scatter[r];
                if (rule != null && rule.combine && rule.prefab != null && rule.prefab.name == prefabName) return rule;
            }
            return null;
        }

        void HangFromLip(CaveBuild build, CaveMesher mesher)
        {
            CaveRock rock = build.layout.rock;
            if (rock == CaveRock.RedRock) return;
            bool ice = rock != CaveRock.Basalt;
            for (int m = 0; m < build.layout.mouths.Count; m++)
            {
                CaveMouth mouth = build.layout.mouths[m];
                var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                var side = new Vector3(-outward.z, 0f, outward.x);
                float wide = mouth.halfWidth * 0.95f;
                float gap = ice ? 0.17f : 0.21f;
                int count = Mathf.CeilToInt(wide * 2f / gap);
                for (int i = 0; i <= count; i++)
                {
                    Vector3 column = mouth.position + side * (i * gap - wide);
                    if (!DripLine(mesher, column, outward, out float reach)) continue;
                    float bunch = CaveLayout.Value(i * gap * 1.3f, 8.1f, 0.4f, build.layout.seed + 71 + m);
                    float thick = Ramp(0.28f, 0.62f, bunch);
                    for (int row = 0; row < 3; row++)
                    {
                        if (PortalRoll(column, 81 + row) > thick * (row == 0 ? 0.92f : 0.4f)) continue;
                        float back = row == 0 ? Mathf.Lerp(-0.08f, 0.22f, PortalRoll(column, 91)) : Mathf.Lerp(0.3f, 1.1f, PortalRoll(column, 91 + row)) * row;
                        Vector3 at = column + outward * (reach - back) + side * ((PortalRoll(column, 95 + row) - 0.5f) * gap);
                        if (!CeilingAbove(mesher, ref at)) continue;
                        float room = at.y - GetHeight(at.x, at.z) - 2.1f;
                        float grown = PortalRoll(column, 87 + row);
                        float length = Mathf.Min(room, ice ? Mathf.Lerp(0.16f, 1.35f, grown * grown * thick) : Mathf.Lerp(0.45f, 2.3f, grown * thick));
                        if (length < 0.15f) continue;
                        if (ice) CaveShapes.Icicle(build.Easel(at + Vector3.down * length, Quaternion.identity), length + 0.22f, Mathf.Lerp(0.05f, 0.15f, length / 1.3f), grown < 0.35f ? Swatch.Ice : Swatch.GlacierIce, PoiGoods.Seed(at));
                        else CaveShapes.Vine(build.Easel(at + Vector3.up * 0.12f, Quaternion.Euler(0f, grown * 700f, 0f)), length + 0.12f, PoiGoods.Seed(at));
                    }
                }
            }
        }

        bool DripLine(CaveMesher mesher, Vector3 column, Vector3 outward, out float reach)
        {
            reach = 0f;
            float best = float.MaxValue;
            bool found = false;
            for (float along = -1.5f; along <= 6f; along += 0.25f)
            {
                Vector3 at = column + outward * along;
                if (!CeilingAbove(mesher, ref at))
                {
                    if (found) break;
                    continue;
                }
                found = true;
                float score = at.y - along * 0.3f;
                if (score >= best) continue;
                best = score;
                reach = along;
            }
            return found;
        }

        bool CeilingAbove(CaveMesher mesher, ref Vector3 point)
        {
            const float pace = 0.25f;
            point.y = GetHeight(point.x, point.z) + 1.7f;
            float last = mesher.Field(point);
            if (last >= 0f) return false;
            for (int k = 0; k < 30; k++)
            {
                point.y += pace;
                float here = mesher.Field(point);
                if (here >= 0f)
                {
                    point.y -= pace * here / (here - last);
                    return true;
                }
                last = here;
            }
            return false;
        }
    }
}
