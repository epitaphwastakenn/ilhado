using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class PoiMilitary
    {
        public const float half = 26f;
        const float height = 3.2f;

        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLayouts.Home(b, site);
            bool desert = b.biome == Biome.Desert;
            bool tundra = b.biome == Biome.Tundra;
            Swatch wall = desert ? Swatch.Sandstone : Swatch.Concrete;
            Swatch top = desert ? Swatch.SandstoneDark : Swatch.ConcreteDark;
            Swatch wood = desert ? Swatch.WoodDark : tundra ? Swatch.MetalPlateDark : Swatch.WoodDark;
            Swatch roof = desert ? Swatch.ClothKhaki : tundra ? Swatch.MetalPlateDark : Swatch.ClothOlive;
            Swatch cloth = desert ? Swatch.ClothKhaki : tundra ? Swatch.ClothWhite : Swatch.ClothOlive;
            using (b.Group("Muralha", PartRole.Structure))
            {
                PoiStructures.PerimeterWall(b, new Vector3(-half, 0f, half), new Vector3(-4.05f, 0f, half), height, wall, top, desert);
                PoiStructures.PerimeterWall(b, new Vector3(4.05f, 0f, half), new Vector3(half, 0f, half), height, wall, top, desert);
                PoiStructures.PerimeterWall(b, new Vector3(-half, 0f, -half), new Vector3(half, 0f, -half), height, wall, top, desert);
                PoiStructures.PerimeterWall(b, new Vector3(-half, 0f, -half), new Vector3(-half, 0f, half), height, wall, top, desert);
                PoiStructures.PerimeterWall(b, new Vector3(half, 0f, -half), new Vector3(half, 0f, half), height, wall, top, desert);
                Gate(b, wall, top);
            }
            b.Mark(new Vector3(0f, 0f, half), half * 2f, 0.9f, top);
            b.Mark(new Vector3(0f, 0f, -half), half * 2f, 0.9f, top);
            b.Mark(new Vector3(-half, 0f, 0f), 0.9f, half * 2f, top);
            b.Mark(new Vector3(half, 0f, 0f), 0.9f, half * 2f, top);
            yield return LoadPause.slice;
            for (int corner = 0; corner < 4; corner++)
            {
                float sx = corner % 2 == 0 ? -1f : 1f;
                float sz = corner < 2 ? 1f : -1f;
                var tower = new Vector3(sx * (half - 2.4f), 0f, sz * (half - 2.4f));
                float stair = sx < 0 ? 0f : 180f;
                PoiStructures.MilitaryTower(b, tower, 0f, wood, roof, corner == 0 || corner == 3, stair);
                b.Reserve(tower + new Vector3(-sx * 4.2f, 0f, sx * 0.84f), new Vector2(2.8f, 0.7f), 0f);
                b.Reserve(tower, new Vector2(1.9f, 1.9f), 0f);
            }
            yield return LoadPause.slice;
            var headquarters = new BuildingSpec { kind = BuildingKind.Office, width = 11f, depth = 8.4f, crates = 3, military = true };
            headquarters.style = PoiStyles.Civic(b, desert ? Swatch.Sandstone : tundra ? Swatch.PlasterCream : Swatch.PlasterWhite, desert ? Swatch.SandstoneDark : Swatch.ClothNavy, desert ? Swatch.SandstoneDark : Swatch.RoofSlate);
            if (desert)
            {
                headquarters.style.finish = WallFinish.Adobe;
                headquarters.style.roofKind = RoofKind.Flat;
            }
            headquarters.style.snow = tundra;
            yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, new Vector3(0f, 0f, -17f), 0f, headquarters, new BuildingResult()));
            yield return LoadPause.slice;
            var bunker = new BuildingSpec { kind = BuildingKind.Bunker, width = 8.4f, depth = 6.6f, crates = 2, military = true };
            bunker.style = PoiStyles.Civic(b, desert ? Swatch.SandstoneDark : Swatch.Concrete, Swatch.MetalDark, Swatch.ConcreteDark);
            bunker.style.finish = WallFinish.Concrete;
            bunker.style.roofKind = RoofKind.Flat;
            bunker.style.vigas = false;
            bunker.style.floor = Swatch.ConcreteDark;
            bunker.style.floorAlt = Swatch.Concrete;
            bunker.style.inner = Swatch.Concrete;
            bunker.style.foundation = Swatch.ConcreteDark;
            yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, new Vector3(-15.4f, 0f, -15.6f), 0f, bunker, new BuildingResult()));
            b.Reserve(new Vector3(-15.4f, 0f, -15.6f), new Vector2(6.4f, 5.4f), 0f);
            yield return LoadPause.slice;
            for (int side = -1; side <= 1; side += 2)
            {
                var barracks = new BuildingSpec { kind = BuildingKind.Barracks, width = 12f, depth = 6.8f, crates = 2, military = true };
                barracks.style = PoiStyles.Civic(b, desert ? Swatch.Sandstone : tundra ? Swatch.TimberRed : Swatch.MetalPlate, Swatch.White, desert ? Swatch.SandstoneDark : Swatch.MetalPlateDark);
                barracks.style.finish = desert ? WallFinish.Adobe : tundra ? WallFinish.Siding : WallFinish.Metal;
                barracks.style.roofKind = desert ? RoofKind.Flat : RoofKind.Gable;
                barracks.style.pitch = 24f;
                barracks.style.snow = tundra;
                barracks.style.floor = Swatch.PlankDark;
                barracks.style.floorAlt = Swatch.WoodDark;
                yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, new Vector3(side * 16.4f, 0f, 0.6f), side < 0 ? 90f : -90f, barracks, new BuildingResult()));
                yield return LoadPause.slice;
            }
            yield return LoadPause.slice;
            var garage = new BuildingSpec { kind = BuildingKind.Warehouse, width = 12.4f, depth = 9.6f, crates = 2, military = true };
            garage.style = PoiStyles.Civic(b, desert ? Swatch.SandstoneDark : Swatch.Concrete, Swatch.MetalPlateDark, desert ? Swatch.Sandstone : Swatch.MetalPlateDark);
            garage.style.finish = desert ? WallFinish.Adobe : WallFinish.Concrete;
            garage.style.roofAlt = garage.style.roof;
            garage.style.roofKind = desert ? RoofKind.Flat : RoofKind.Gable;
            garage.style.snow = tundra;
            garage.style.floor = Swatch.Concrete;
            garage.style.floorAlt = Swatch.ConcreteDark;
            yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, new Vector3(14.4f, 0f, -15.6f), 0f, garage, new BuildingResult()));
            PoiLayouts.Home(b, site);
            PoiStructures.Helipad(b, new Vector3(-13.4f, 0f, 13.8f), 0f, 9f);
            b.Reserve(new Vector3(-13.4f, 0f, 13.8f), new Vector2(4.8f, 4.8f), 0f);
            yield return LoadPause.slice;
            var heavy = new Vector3(15.2f, 0f, 13.4f);
            int draw = PoiGoods.Seed(b, heavy);
            bool outside = b.terrain.worldGeneration < 3 || PoiVehicles.ArmorFor(draw) == PoiVehicles.launcher;
            for (int k = 0; k < 2; k++)
            {
                var truck = new Vector3(10.2f + k * 4.2f, 0f, 13.2f);
                if (k == 1 && !outside && b.TryReserve(heavy, new Vector2(1.9f, 4.4f), 0f, 0.1f))
                {
                    PoiVehicles.Armor(b, heavy, 180f, cloth);
                    continue;
                }
                if (b.TryReserve(truck, new Vector2(1.3f, 3.4f), 0f, 0.3f)) PoiVehicles.Truck(b, truck, k == 0 ? 0f : 180f, cloth, true);
            }
            b.Crate(PoiLayouts.Local(b, 17.6f, 9.4f), 90f, true);
            for (int side = -1; side <= 1; side += 2)
            {
                PoiProps.Sandbags(b, new Vector3(side * 6.2f, 0f, half - 2.4f), new Vector3(side * 6.2f, 0f, half - 6.4f), 3, cloth);
                b.Reserve(new Vector3(side * 6.2f, 0f, half - 4.4f), new Vector2(0.4f, 2.1f), 0f);
                PoiProps.LampPost(b, new Vector3(side * 5.2f, 0f, half - 8.6f), side * -90f, owner.lampPrefab);
                b.ReserveRound(new Vector3(side * 5.2f, 0f, half - 8.6f), 0.5f);
            }
            yield return LoadPause.slice;
            PoiProps.Flag(b, new Vector3(0f, 0f, 2f), 9f, desert ? Swatch.ClothGreen : tundra ? Swatch.ClothRed : Swatch.ClothBlue);
            b.ReserveRound(new Vector3(0f, 0f, 2f), 0.6f);
            for (int k = 0; k < 6; k++)
            {
                float a0 = (k * 60f) * Mathf.Deg2Rad;
                float a1 = (k * 60f + 45f) * Mathf.Deg2Rad;
                if (k == 1) continue;
                PoiProps.Sandbags(b, new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0)) * 3.2f + new Vector3(0f, 0f, 2f), new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1)) * 3.2f + new Vector3(0f, 0f, 2f), 2, cloth);
            }
            b.ReserveRound(new Vector3(0f, 0f, 2f), 3.6f);
            yield return LoadPause.slice;
            Vector3 generator = new Vector3(-6.8f, 0f, -11.4f);
            if (b.TryReserve(generator, new Vector2(1.2f, 0.8f), 90f, 0.3f)) PoiStructures.Generator(b, generator, 90f);
            Vector3 barrels = new Vector3(21.6f, 0f, -8.4f);
            if (b.TryReserve(barrels, new Vector2(1.2f, 1.2f), 0f, 0.3f)) PoiProps.Barrels(b, barrels, 4);
            Vector3 stack = new Vector3(-21.4f, 0f, -8.6f);
            if (b.TryReserve(stack, new Vector2(1.1f, 0.6f), 90f, 0.3f)) PoiProps.CrateStack(b, stack, 90f, cloth, 2);
            Vector3 tank = new Vector3(-21.4f, 0f, 9.2f);
            if (b.TryReserve(tank, new Vector2(0.9f, 2.1f), 0f, 0.3f)) PoiStructures.FuelTank(b, tank, 0f, cloth);
            Vector3 tank2 = new Vector3(-21.4f, 0f, 3.6f);
            if (b.TryReserve(tank2, new Vector2(0.9f, 2.1f), 0f, 0.3f)) PoiStructures.FuelTank(b, tank2, 0f, cloth);
            Vector3 tent = new Vector3(0f, 0f, 12.6f);
            if (b.TryReserve(tent, new Vector2(2.3f, 3f), 90f, 0.3f)) PoiProps.BigTent(b, tent, 90f, cloth);
            if (b.terrain.worldGeneration < 3) PoiVehicles.ArmorOutside(b, new Vector3(-10f, 0f, half + 8f), 90f, cloth, PoiGoods.Seed(b, new Vector3(-10f, 0f, half + 8f)));
            else if (outside) PoiVehicles.ArmorOutside(b, new Vector3(-10f, 0f, half + 8f), 90f, cloth, draw);
            yield return LoadPause.slice;
            Special(b, desert, tundra, cloth);
            for (int k = 0; k < 3; k++)
            {
                Vector3 lamp = new Vector3(-8f + k * 8f, 0f, -6.4f);
                if (b.TryReserve(lamp, new Vector2(0.4f, 0.4f), 0f, 0.3f)) PoiProps.LampPost(b, lamp, 0f, owner.lampPrefab);
            }
        }

        static void Special(PoiBuild b, bool desert, bool tundra, Swatch cloth)
        {
            Vector3 spot = new Vector3(21.2f, 0f, 17.4f);
            if (!b.TryReserve(spot, new Vector2(2.2f, 2.2f), 0f, 0.2f))
            {
                spot = new Vector3(4.6f, 0f, -6.6f);
                if (!b.TryReserve(spot, new Vector2(2.2f, 2.2f), 0f, 0.2f)) return;
            }
            if (tundra)
            {
                using (b.Group("Radome", PartRole.Structure))
                {
                    Vector3 dome = PoiLayouts.Local(b, spot.x, spot.z);
                    b.Skip(1);
                    PoiRelics.Radome(new ItemFrame(b, dome, 200f));
                    b.Collide(dome + Vector3.up * 1.6f, new Vector3(3.2f, 3.2f, 3.2f));
                }
                b.Obstacle(spot, 2f);
                return;
            }
            if (desert)
            {
                for (int i = 0; i < 6; i++)
                {
                    float a0 = (i * 60f - 30f) * Mathf.Deg2Rad;
                    float a1 = (i * 60f + 20f) * Mathf.Deg2Rad;
                    if (i == 3) continue;
                    PoiProps.Sandbags(b, spot + new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0)) * 2.0f, spot + new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1)) * 2.0f, 3, Swatch.ClothKhaki);
                }
                using (b.Group("Canhao", PartRole.Prop))
                {
                    Vector3 gun = PoiLayouts.Local(b, spot.x, spot.z);
                    PoiRelics.Cannon(new ItemFrame(b, gun, 0f));
                }
                b.Obstacle(spot, 1.5f);
                return;
            }
            PoiStructures.RadarDish(b, spot, 200f);
        }

        static void Gate(PoiBuild b, Swatch wall, Swatch top)
        {
            using (b.Group("Portao", PartRole.Structure, true))
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 pillar = PoiLayouts.Local(b, side * 3.6f, half);
                    PoiRelics.GatePillar(new ItemFrame(b, pillar, 0f), height, wall, top);
                    b.Collide(pillar + Vector3.up * (height * 0.5f + 0.3f), new Vector3(0.9f, height + 0.6f, 0.9f));
                    Quaternion leaf = Quaternion.Euler(0f, side > 0 ? 80f : -80f, 0f);
                    Vector3 hinge = PoiLayouts.Local(b, side * 3.14f, half + 0.42f);
                    PoiRelics.GateLeaf(new ItemFrame(b, hinge, 0f), leaf, leaf * new Vector3(-side * 1.5f, 1.3f, 0f), side);
                    b.CollideRotated(hinge + leaf * new Vector3(-side * 1.5f, 1.3f, 0f), leaf, new Vector3(3.0f, 2.4f, 0.1f));
                }
            }
            PoiStructures.GuardBooth(b, new Vector3(6.6f, 0f, half + 2.6f), 180f, b.biome == Biome.Desert ? Swatch.Sandstone : Swatch.Concrete, Swatch.MetalPlateDark);
            if (b.terrain.worldGeneration >= 2) RoadDressing.RaisedGate(b, new Vector3(-3.5f, 0f, half + 4.4f), 0f, 5.6f);
            else PoiStructures.Barrier(b, new Vector3(-3.0f, 0f, half + 4.4f), 0f, 5.6f);
            b.Reserve(new Vector3(6.6f, 0f, half + 2.6f), new Vector2(1.3f, 1.3f), 0f);
            b.Reserve(new Vector3(0f, 0f, half + 2.4f), new Vector2(4.2f, 2.6f), 0f);
        }
    }
}
