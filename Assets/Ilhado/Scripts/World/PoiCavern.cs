using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class PoiCavern
    {
        const Swatch stone = Swatch.CastleStone;
        const Swatch stoneDark = Swatch.CastleStoneDark;
        const Swatch stoneLight = Swatch.CastleStoneLight;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public static bool TrySteps(PoiBuild b, PoiSite site, PoiGenerator owner, out IEnumerator<LoadPause> steps)
        {
            PoiLayouts.Home(b, site);
            GameObject[] variants = AbismoLibrary.Variants(site.layout);
            steps = variants.Length > 0 ? PoiAbismo.Steps(b, site, owner, variants) : null;
            if (steps == null && StandIn(b, site, owner)) steps = Ready();
            return steps != null;
        }

        static IEnumerator<LoadPause> Ready()
        {
            yield break;
        }

        static bool StandIn(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            switch (site.layout)
            {
                case PoiPlanner.innerTrader: return true;
                case "cidadela":
                    Citadel(b, site, owner);
                    return true;
                case "ponte":
                    Bridge(b, site, owner);
                    return true;
                case "afundado":
                    Castle(b, site, owner, 27f, 7f, true);
                    return true;
                case "vila":
                    Town(b, site, owner);
                    return true;
                case "veu":
                    Veil(b);
                    return true;
                case "geodo":
                    Geodes(b);
                    return true;
                case "bosque":
                    Grove(b, 9, 19f);
                    return true;
                case "aqueduto":
                    Aqueduct(b, site);
                    return true;
                case "necropole":
                    Graves(b, site);
                    return true;
                case "circulo":
                    Circle(b, 9, 10.5f, 3.6f);
                    return true;
                case "santuario":
                    Shrine(b, owner);
                    return true;
                default: return false;
            }
        }

        static void Post(PoiBuild b, string enemy, float x, float y, float z, float yaw, float leash = 26f) => AbismoPlaces.posts.Add(new AbismoPost { enemyId = enemy, position = b.World(V(x, y, z)), yaw = b.yaw + yaw, leash = leash, poi = b.poiIndex });

        static void Torch(PoiBuild b, PoiGenerator owner, Vector3 foot, float height)
        {
            b.Cylinder(foot, 0.07f, height, 6, Swatch.WoodDark);
            b.Cylinder(foot + Vector3.up * (height - 0.08f), 0.17f, 0.22f, 8, Swatch.MetalDark);
            if (owner.torchPrefab != null) b.Place(owner.torchPrefab, foot + Vector3.up * (height + 0.16f), 0f);
        }

        static void Wall(PoiBuild b, Vector3 from, Vector3 to, float height, float thick)
        {
            Vector3 span = to - from;
            float length = span.magnitude;
            if (length < 0.5f) return;
            Quaternion turn = Quaternion.LookRotation(span / length) * Quaternion.Euler(0f, -90f, 0f);
            Vector3 middle = (from + to) * 0.5f;
            using (b.Group("Muralha", PartRole.Structure))
            {
                b.SolidRotated(middle + Vector3.up * (height * 0.5f - 1f), turn, V(length, height + 2f, thick), stone);
                b.Box(middle + Vector3.up * 0.3f, turn, V(length, 1.6f, thick + 0.5f), stoneDark);
                b.Box(middle + Vector3.up * (height - 0.1f), turn, V(length, 0.3f, thick + 0.4f), stoneLight);
                int teeth = Mathf.Max(1, Mathf.RoundToInt(length / 2.6f));
                for (int i = 0; i < teeth; i++) b.SolidRotated(Vector3.Lerp(from, to, (i + 0.5f) / teeth) + Vector3.up * (height + 0.55f) + turn * V(0f, 0f, thick * 0.36f), turn, V(1.4f, 1.1f, 0.5f), stone);
            }
            b.ObstacleLine(from, to, thick * 0.5f);
        }

        static void Tower(PoiBuild b, Vector3 foot, float radius, float height, bool roof)
        {
            using (b.Group("Torre", PartRole.Structure))
            {
                b.Frustum(foot - Vector3.up * 2f, radius * 1.16f, radius, 4f, 10, stoneDark);
                b.Cylinder(foot + Vector3.up * 2f, radius, height - 2f, 10, stone);
                b.Frustum(foot + Vector3.up * height, radius, radius * 1.18f, 1f, 10, stoneLight);
                b.Collide(foot + Vector3.up * (height * 0.5f), V(radius * 1.72f, height + 2f, radius * 1.72f));
                if (roof) b.Frustum(foot + Vector3.up * (height + 1f), radius * 1.3f, 0.12f, radius * 2.3f, 10, Swatch.CastleRoof);
                else
                {
                    for (int i = 0; i < 8; i++)
                    {
                        float angle = i * Mathf.PI * 0.25f;
                        b.Box(foot + V(Mathf.Sin(angle) * radius * 1.05f, height + 1.5f, Mathf.Cos(angle) * radius * 1.05f), Quaternion.Euler(0f, i * 45f, 0f), V(1f, 1f, 0.5f), stone);
                    }
                }
                for (int i = 0; i < 3; i++)
                {
                    float angle = (i * 120f + 40f) * Mathf.Deg2Rad;
                    b.Glow(foot + V(Mathf.Sin(angle) * radius * 0.97f, height * 0.62f, Mathf.Cos(angle) * radius * 0.97f), Quaternion.Euler(0f, i * 120f + 40f, 0f), V(0.5f, 1.5f, 0.2f), Swatch.TorchGlow);
                }
            }
            b.Obstacle(foot, radius * 1.1f);
            b.MarkRound(foot, radius, stoneDark);
        }

        static void Castle(PoiBuild b, PoiSite site, PoiGenerator owner, float half, float height, bool ruined)
        {
            const float gate = 4.4f;
            Wall(b, V(-half, 0f, half), V(-gate, 0f, half), height, 2.2f);
            Wall(b, V(gate, 0f, half), V(half, 0f, half), height, 2.2f);
            Wall(b, V(half, 0f, half), V(half, 0f, -half), height, 2.2f);
            Wall(b, V(half, 0f, -half), V(ruined ? half * 0.3f : -half, 0f, -half), height, 2.2f);
            Wall(b, V(-half, 0f, ruined ? -half * 0.35f : -half), V(-half, 0f, half), height, 2.2f);
            for (int corner = 0; corner < 4; corner++) Tower(b, V(corner % 2 == 0 ? -half : half, 0f, corner < 2 ? half : -half), 3.6f, height + (ruined && corner == 2 ? -1f : 6f + corner), !(ruined && corner == 2));
            for (int side = -1; side <= 1; side += 2)
            {
                Tower(b, V(side * (gate + 2.4f), 0f, half + 0.6f), 2.6f, height + 4f, false);
                Torch(b, owner, V(side * (gate - 0.4f), 0f, half + 4f), 2.2f);
                Post(b, "lanceiro_oco", side * 3.2f, 0.1f, half + 2.6f, 0f, 22f);
            }
            b.SolidRotated(V(0f, height + 0.4f, half), Quaternion.identity, V(gate * 2f, 2.4f, 2.6f), stone);
            BuildingStyle style = PoiStyles.CavernHouse(b, true);
            var hall = new BuildingSpec { kind = BuildingKind.Church, width = 11f, depth = 18f, crates = 3, style = style };
            PoiLayouts.Place(b, site, V(0f, 0f, -half * 0.42f), 0f, hall);
            var guard = new BuildingSpec { kind = BuildingKind.House, width = 8f, depth = 6.4f, crates = 1, style = style };
            PoiLayouts.Place(b, site, V(-half * 0.6f, 0f, half * 0.35f), 90f, guard);
            PoiLayouts.Home(b, site);
            PoiProps.Well(b, V(half * 0.5f, 0f, half * 0.4f), stoneDark, Swatch.PlankDark, false);
            b.ReserveRound(V(half * 0.5f, 0f, half * 0.4f), 2.4f);
            for (int k = 0; k < 4; k++) Torch(b, owner, V(k % 2 == 0 ? -7.6f : 7.6f, 0f, k < 2 ? half * 0.1f : -half * 0.8f), 2.2f);
            b.Crate(V(half * 0.62f, 0f, -half * 0.55f), -90f, "crate_castelo");
            b.Crate(V(-half * 0.7f, 0f, -half * 0.1f), 90f, "crate_castelo");
            Post(b, "armadura_oca", 0f, 0.1f, half * 0.3f, 0f);
            Post(b, "armadura_oca", half * 0.4f, 0.1f, 0f, 90f);
            Post(b, "arqueiro_oco", -half * 0.45f, 0.1f, half * 0.75f, 0f);
            Post(b, "capitao_oco", 0f, 0.1f, -half * 0.05f, 0f, 32f);
        }

        static void Citadel(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            Castle(b, site, owner, 52f, 11f, false);
            using (b.Group("Torreão", PartRole.Structure))
            {
                Vector3 foot = V(0f, 0f, -36f);
                b.Solid(foot + Vector3.up * 17f, V(24f, 38f, 18f), stone);
                b.Box(foot + Vector3.up * 1f, V(25.4f, 4f, 19.4f), stoneDark);
                b.Box(foot + Vector3.up * 36.4f, V(25.6f, 1.2f, 19.6f), stoneLight);
                for (int i = 0; i < 9; i++) b.Glow(foot + V(-8f + i % 3 * 8f, 12f + i / 3 * 8f, 9.05f), V(1.2f, 3.4f, 0.12f), Swatch.TorchGlow);
                b.Extrude(new[] { foot + V(-12f, 37f, -9f), foot + V(12f, 37f, -9f), foot + V(0f, 52f, -9f) }, 3, V(0f, 0f, 18f), Swatch.CastleRoof, Swatch.CastleRoof, Swatch.CastleRoofDark);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                Tower(b, V(side * 17f, 0f, -36f), 5.2f, 46f, true);
                Tower(b, V(side * 34f, 0f, -20f), 4.2f, 28f, true);
            }
            b.Crate(V(9f, 0f, -20f), 0f, "crate_nobre");
            Post(b, "armadura_oca", -24f, 0.1f, 20f, 0f);
            Post(b, "arqueiro_oco", 24f, 0.1f, 30f, 0f);
            Post(b, "lanceiro_oco", -20f, 0.1f, -20f, 90f);
            Post(b, "armadura_oca", 26f, 0.1f, -12f, -90f);
        }

        static void Bridge(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            const float reach = 27f;
            using (b.Group("Ponte", PartRole.Structure))
            {
                b.Solid(V(0f, -0.45f, 0f), V(9.6f, 1f, reach * 2f), stoneDark);
                b.Box(V(0f, 0.03f, 0f), V(8f, 0.06f, reach * 2f), stone);
                for (int side = -1; side <= 1; side += 2)
                {
                    b.Solid(V(side * 4.5f, 0.6f, 0f), V(0.6f, 1.2f, reach * 2f), stone);
                    for (int i = 0; i < 9; i++) b.Box(V(side * 4.5f, 1.4f, (i - 4) * 5.6f), V(0.8f, 0.5f, 1.2f), stoneLight);
                    b.Solid(V(0f, -21f, side * 11f), V(7.4f, 41f, 4.4f), stone);
                    b.Box(V(0f, -39f, side * 11f), V(9f, 6f, 6.4f), stoneDark);
                }
            }
            b.Mark(Vector3.zero, 9.6f, reach * 2f, stoneDark);
            for (int end = -1; end <= 1; end += 2)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Tower(b, V(side * 9.4f, 0f, end * 33f), 4.4f, 17f, true);
                    Wall(b, V(side * 13f, 0f, end * 33f), V(side * 38f, 0f, end * 35f), 7f, 2f);
                    Torch(b, owner, V(side * 5.3f, 0f, end * 38f), 2.2f);
                }
                b.Solid(V(0f, 9.4f, end * 33f), V(11f, 3.4f, 3f), stone);
                Post(b, "lanceiro_oco", -2.6f, 0.1f, end * 40f, end > 0 ? 0f : 180f, 24f);
                Post(b, "armadura_oca", 2.6f, 0.1f, end * 40f, end > 0 ? 0f : 180f, 24f);
                Post(b, "arqueiro_oco", end * 20f, 0.1f, end * 41f, end > 0 ? 0f : 180f, 18f);
                b.Crate(V(end * 24f, 0f, end * 42f), end > 0 ? 180f : 0f, "crate_castelo");
            }
            Post(b, "capitao_oco", 0f, 0.1f, 18f, 0f, 34f);
            BuildingStyle style = PoiStyles.CavernHouse(b, true);
            for (int end = -1; end <= 1; end += 2)
            {
                var house = new BuildingSpec { kind = BuildingKind.House, width = 8.6f, depth = 6.4f, crates = 2, style = style };
                PoiLayouts.Place(b, site, V(end * -24f, 0f, end * 45f), end > 0 ? 0f : 180f, house);
            }
            PoiLayouts.Home(b, site);
        }

        static void Town(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            var chapel = new BuildingSpec { kind = BuildingKind.Church, width = 8.4f, depth = 14f, crates = 1, style = PoiStyles.CavernHouse(b, true) };
            PoiLayouts.Place(b, site, V(-27f, 0f, 0f), 90f, chapel);
            PoiLayouts.Home(b, site);
            PoiProps.Fountain(b, Vector3.zero);
            b.ReserveRound(Vector3.zero, 5f);
            for (int ring = 0; ring < 2; ring++)
            {
                int count = ring == 0 ? 7 : 12;
                float reach = ring == 0 ? 30f : 56f;
                for (int i = 0; i < count; i++)
                {
                    float degrees = (i + 0.5f) * 360f / count + ring * 9f;
                    if (Mathf.Abs(Mathf.DeltaAngle(degrees, 0f)) < 14f || Mathf.Abs(Mathf.DeltaAngle(degrees, 180f)) < 14f) continue;
                    float angle = degrees * Mathf.Deg2Rad;
                    Vector3 spot = V(Mathf.Sin(angle) * reach, 0f, Mathf.Cos(angle) * reach);
                    BuildingKind kind = i % 4 == 1 ? BuildingKind.Shop : i % 4 == 3 ? BuildingKind.Bar : BuildingKind.House;
                    var house = new BuildingSpec { kind = kind, width = b.Range(7.4f, 9.4f), depth = b.Range(6f, 7.2f), crates = 1, style = PoiStyles.CavernHouse(b, false) };
                    if (!b.IsFree(spot, new Vector2(house.width * 0.5f + 1f, house.depth * 0.5f + 1f), degrees + 180f, 0.6f)) continue;
                    PoiLayouts.Place(b, site, spot, degrees + 180f, house);
                    PoiLayouts.Home(b, site);
                }
            }
            for (int i = 0; i < 6; i++)
            {
                float degrees = i * 60f + 30f;
                float angle = degrees * Mathf.Deg2Rad;
                Vector3 stall = V(Mathf.Sin(angle) * 13f, 0f, Mathf.Cos(angle) * 13f);
                if (b.TryReserve(stall, new Vector2(1.3f, 1f), degrees + 180f, 0.3f)) PoiStructures.MarketStall(b, stall, degrees + 180f, b.Pick(Swatch.CastleBanner, Swatch.ClothBlue, Swatch.AgedGold), i % 2);
                Vector3 post = V(Mathf.Sin(angle + 0.5f) * 20f, 0f, Mathf.Cos(angle + 0.5f) * 20f);
                if (b.TryReserve(post, new Vector2(0.4f, 0.4f), 0f, 0.2f)) Torch(b, owner, post, 2.4f);
            }
        }

        static void Veil(PoiBuild b)
        {
            b.MarkRound(Vector3.zero, 13f, Swatch.LumeBlue);
            b.MarkRound(Vector3.zero, 7f, Swatch.LumeWhite);
            Vector2 toward = b.terrain.shape.PlanToWorld(300f, 100f).normalized;
            Vector3 behind = b.World(Vector3.zero) - new Vector3(toward.x, 0f, toward.y) * 21.6f;
            Vector3 local = Quaternion.Inverse(b.rotation) * (behind - b.origin);
            Vector3 spot = b.OnGround(local.x, local.z);
            b.Crate(spot, Mathf.Atan2(-local.x, -local.z) * Mathf.Rad2Deg, "crate_nobre");
            DrillColumn(b, b.terrain.CeilingAt(b.origin.x, b.origin.z) - b.origin.y);
        }

        static void DrillColumn(PoiBuild b, float roof)
        {
            const float x = 4.6f;
            const float z = -3.4f;
            const float link = 9.5f;
            using (b.Shadeless())
            using (b.Group("Coluna da sonda", PartRole.Structure))
            {
                float top = roof + 34f;
                for (int i = 0; i < 10; i++)
                {
                    float low = top - (i + 1) * link;
                    b.Cylinder(V(x, low, z), 1.25f, link - 0.9f, 10, i % 3 == 1 ? Swatch.MetalPlate : Swatch.MetalPlateDark);
                    b.Cylinder(V(x, low + link - 1.1f, z), 1.75f, 1.2f, 10, i % 2 == 0 ? Swatch.Rust : Swatch.MetalDark);
                    for (int k = 0; k < 4; k++) b.Box(V(x + Mathf.Cos(k * 1.5708f) * 1.8f, low + link - 0.5f, z + Mathf.Sin(k * 1.5708f) * 1.8f), Quaternion.Euler(0f, -k * 90f, 0f), V(0.35f, 0.7f, 0.5f), Swatch.MetalDark);
                }
                float tip = top - 10f * link;
                b.Cylinder(V(x, tip - 6f, z), 1.9f, 6f, 10, Swatch.MetalPlateDark);
                for (int k = 0; k < 4; k++) b.Box(V(x + Mathf.Cos(k * 1.5708f + 0.4f) * 2.1f, tip - 3f, z + Mathf.Sin(k * 1.5708f + 0.4f) * 2.1f), Quaternion.Euler(14f, -k * 90f - 23f, 0f), V(1.1f, 5.4f, 0.5f), Swatch.Rust);
                for (int k = 0; k < 3; k++)
                {
                    float angle = k * 2.0944f;
                    b.Rod(V(x + Mathf.Cos(angle) * 0.9f, tip - 6.2f, z + Mathf.Sin(angle) * 0.9f), V(x + Mathf.Cos(angle) * 1.9f, tip - 9.4f, z + Mathf.Sin(angle) * 1.9f), 1.3f, 0.5f, 7, Swatch.MetalDark, k);
                }
                b.Cylinder(V(x, roof - 9f, z), 4.2f, 0.4f, 14, Swatch.MetalPlateDark);
                for (int k = 0; k < 14; k++)
                {
                    float angle = k * Mathf.PI / 7f;
                    b.Rod(V(x + Mathf.Cos(angle) * 4.1f, roof - 8.6f, z + Mathf.Sin(angle) * 4.1f), V(x + Mathf.Cos(angle) * 4.1f, roof - 7.4f, z + Mathf.Sin(angle) * 4.1f), 0.07f, 0.07f, 4, Swatch.Rust, k);
                }
                float[] ropes = { 31f, 47f, 22f, 58f, 38f };
                for (int k = 0; k < ropes.Length; k++)
                {
                    float angle = k * 1.2566f + 0.5f;
                    float reach = 3.4f + k % 2 * 1.7f;
                    var from = V(x + Mathf.Cos(angle) * reach, roof + 6f, z + Mathf.Sin(angle) * reach);
                    b.Rod(from, from + V(Mathf.Cos(angle) * 1.4f, -ropes[k], Mathf.Sin(angle) * 1.4f), 0.13f, 0.1f, 5, Swatch.MetalDark, k + 9);
                }
                b.Glow(V(x, tip - 1.2f, z + 2.05f), Quaternion.identity, V(0.8f, 0.8f, 0.4f), Swatch.NadirRed);
                b.Glow(V(x, tip - 1.2f, z - 2.05f), Quaternion.identity, V(0.8f, 0.8f, 0.4f), Swatch.NadirRed);
                b.Glow(V(x + 2.05f, tip - 1.2f, z), Quaternion.identity, V(0.4f, 0.8f, 0.8f), Swatch.NadirRed);
                b.Glow(V(x - 2.05f, tip - 1.2f, z), Quaternion.identity, V(0.4f, 0.8f, 0.8f), Swatch.NadirRed);
            }
        }

        static void Geode(PoiBuild b, Vector3 foot, float size, float yaw)
        {
            Quaternion turn = Quaternion.Euler(-28f, yaw, 0f);
            for (int i = 0; i < 9; i++)
            {
                float angle = i * 40f * Mathf.Deg2Rad;
                Vector3 edge = turn * V(Mathf.Cos(angle) * size, Mathf.Sin(angle) * size, 0f);
                b.Blob(foot + Vector3.up * (size * 0.72f) + edge, Vector3.one * (size * 0.46f), 0.2f, i % 2 == 0 ? Swatch.CavernRockDark : Swatch.CavernRock);
            }
            for (int i = 0; i < 12; i++)
            {
                float angle = b.Range(0f, Mathf.PI * 2f);
                float reach = b.Range(0.1f, 0.72f) * size;
                Vector3 root = foot + Vector3.up * (size * 0.72f) + turn * V(Mathf.Cos(angle) * reach, Mathf.Sin(angle) * reach, -size * 0.3f);
                Vector3 tip = root + turn * V(Mathf.Cos(angle) * 0.2f, Mathf.Sin(angle) * 0.2f, 1f) * (size * b.Range(0.4f, 0.8f));
                b.Rod(root, tip, size * 0.13f, 0.03f, 6, i % 3 == 0 ? Swatch.GeodePink : Swatch.GeodePurple, i);
            }
            b.Collide(foot + Vector3.up * (size * 0.7f), V(size * 1.7f, size * 1.8f, size * 1.2f));
            b.Obstacle(foot, size);
        }

        static void Geodes(PoiBuild b)
        {
            using (b.Group("Geodos", PartRole.Structure))
            {
                for (int i = 0; i < 7; i++)
                {
                    float degrees = i * 360f / 7f + 22f;
                    float angle = degrees * Mathf.Deg2Rad;
                    float size = i % 3 == 0 ? 4.6f : 2.8f;
                    Geode(b, b.OnGround(Mathf.Sin(angle) * 15f, Mathf.Cos(angle) * 15f), size, degrees + 180f);
                }
            }
            b.Crate(b.OnGround(2f, -3f), 30f, "crate_mina");
        }

        static void Mushroom(PoiBuild b, Vector3 foot, float height, int seed)
        {
            float stem = height * 0.085f;
            b.Frustum(foot - Vector3.up * 0.6f, stem * 1.7f, stem, height * 0.32f, 8, Swatch.FungusStem);
            b.Frustum(foot + Vector3.up * (height * 0.32f - 0.6f), stem, stem * 0.86f, height * 0.5f, 8, Swatch.FungusStem);
            Vector3 cap = foot + Vector3.up * (height * 0.76f);
            float reach = height * 0.42f;
            Swatch main = seed % 3 == 0 ? Swatch.FungusCapDark : Swatch.FungusCap;
            b.Frustum(cap - Vector3.up * (height * 0.05f), reach * 0.82f, reach, height * 0.06f, 11, Swatch.FungusStem);
            b.Frustum(cap + Vector3.up * (height * 0.01f), reach, reach * 0.78f, height * 0.1f, 11, main);
            b.Frustum(cap + Vector3.up * (height * 0.11f), reach * 0.78f, reach * 0.3f, height * 0.11f, 11, main);
            for (int i = 0; i < 6; i++)
            {
                float angle = (i * 60f + seed * 17f) * Mathf.Deg2Rad;
                b.Glow(cap + V(Mathf.Sin(angle) * reach * 0.62f, -height * 0.055f, Mathf.Cos(angle) * reach * 0.62f), Quaternion.Euler(0f, i * 60f, 0f), V(reach * 0.2f, 0.12f, reach * 0.2f), Swatch.FungusGlow);
            }
            b.Collide(foot + Vector3.up * (height * 0.36f), V(stem * 1.9f, height * 0.78f, stem * 1.9f));
            b.Collide(cap + Vector3.up * (height * 0.06f), V(reach * 1.4f, height * 0.12f, reach * 1.4f));
            b.Obstacle(foot, stem * 1.7f);
        }

        static void Grove(PoiBuild b, int count, float ring)
        {
            using (b.Group("Cogumelos", PartRole.Structure))
            {
                for (int i = 0; i < count; i++)
                {
                    float angle = i * Mathf.PI * 2f / count + b.Range(-0.2f, 0.2f);
                    float reach = ring * b.Range(0.62f, 1f);
                    Mushroom(b, b.OnGround(Mathf.Sin(angle) * reach, Mathf.Cos(angle) * reach), b.Range(8f, 17f), i);
                }
            }
        }

        static void Aqueduct(PoiBuild b, PoiSite site)
        {
            using (b.Group("Aqueduto", PartRole.Structure))
            {
                for (int i = -2; i <= 2; i++)
                {
                    float x = i * 8f;
                    float height = i == 1 ? 5f : 11f;
                    Vector3 foot = b.OnGround(x, 0f);
                    b.Solid(foot + Vector3.up * (height * 0.5f - 1f), V(2.4f, height + 2f, 3f), stone);
                    b.Box(foot + Vector3.up * 0.4f, V(3f, 1.6f, 3.6f), stoneDark);
                    b.Obstacle(foot, 1.8f);
                    if (i == 1 || i == 2) continue;
                    b.Solid(V(x + 4f, 11.6f, 0f), V(8f, 1.4f, 3f), stone);
                    b.Box(V(x + 4f, 12.5f, 1.2f), V(8f, 0.7f, 0.5f), stoneLight);
                    b.Box(V(x + 4f, 12.5f, -1.2f), V(8f, 0.7f, 0.5f), stoneLight);
                }
            }
            b.Crate(b.OnGround(4f, 4f), 180f, "crate_castelo");
            b.Crate(b.OnGround(-9f, -5f), 0f, "crate_vila");
        }

        static void Graves(PoiBuild b, PoiSite site)
        {
            for (int row = 0; row < 3; row++)
            {
                for (int i = 0; i < 5; i++)
                {
                    Vector3 spot = b.OnGround(-10f + i * 5f, 6f - row * 6f);
                    if ((row * 5 + i) % 4 == 3) continue;
                    using (b.Group("Túmulo", PartRole.Prop)) PoiRelics.Grave(new ItemFrame(b, spot, 0f), (row + i) % 3, stoneDark, row * 5 + i);
                    b.Obstacle(spot, 0.7f);
                }
            }
            Vector3 tomb = b.OnGround(0f, -14f);
            using (b.Group("Jazigo", PartRole.Structure))
            {
                PoiRelics.Tomb(new ItemFrame(b, tomb, 0f), 3);
                b.Collide(tomb + Vector3.up * 1.5f, V(3.4f, 3f, 0.9f));
            }
            b.Obstacle(tomb, 1.8f);
            b.Crate(b.OnGround(4.6f, -12f), 180f, "crate_castelo");
            b.Crate(b.OnGround(-6f, -13f), 160f, "crate_castelo");
        }

        static void Circle(PoiBuild b, int count, float ring, float height)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = i * Mathf.PI * 2f / count;
                Vector3 foot = b.OnGround(Mathf.Sin(angle) * ring, Mathf.Cos(angle) * ring);
                using (b.Group("Menir", PartRole.Structure)) PoiRelics.MossStone(new ItemFrame(b, foot, angle * Mathf.Rad2Deg), height * (0.8f + 0.12f * (i % 4)), i % 5 == 4, i);
                b.Collide(foot + Vector3.up * (height * 0.45f), V(1.3f, height * 0.9f, 1.3f));
                b.Obstacle(foot, 1f);
            }
            b.GlowCylinder(b.OnGround(0f, 0f) + Vector3.up * 0.04f, 1.6f, 0.05f, 12, Swatch.LumeCyan);
            b.Crate(b.OnGround(3f, -3f), 40f, "crate_castelo");
        }

        static void Shrine(PoiBuild b, PoiGenerator owner)
        {
            Vector3 foot = b.OnGround(0f, -2f);
            using (b.Group("Santuário", PartRole.Structure))
            {
                PoiRelics.Shrine(new ItemFrame(b, foot, 0f), stone, stoneDark, Swatch.LumeCyan);
                b.Collide(foot + Vector3.up * 0.9f, V(2.4f, 1.8f, 1.4f));
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 pillar = b.OnGround(side * 4f, -4f);
                    b.Pillar(pillar - Vector3.up * 0.5f, 0.6f, side < 0 ? 5.6f : 3f, 8, stone);
                    b.Obstacle(pillar, 0.8f);
                    Torch(b, owner, b.OnGround(side * 2.6f, 1f), 1.6f);
                }
            }
            b.Obstacle(foot, 1.4f);
            b.Crate(b.OnGround(-2.6f, -5f), 20f, "crate_castelo");
        }
    }
}
