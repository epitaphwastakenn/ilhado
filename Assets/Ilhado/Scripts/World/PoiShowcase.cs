using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class PoiExhibit
    {
        public string name;
        public float radius;
        public System.Action<PoiBuild> build;
    }

    public static class PoiShowcase
    {
        public static void Fill(List<PoiExhibit> list, Biome biome)
        {
            list.Add(new PoiExhibit { name = "casa_grande", radius = 11f, build = b => House(b, 10.2f, 7.4f, true) });
            list.Add(new PoiExhibit { name = "igreja", radius = 15f, build = Church });
            list.Add(new PoiExhibit { name = "celeiro", radius = 15f, build = Farm });
            list.Add(new PoiExhibit { name = "casa_media", radius = 9f, build = b => House(b, 8.2f, 6.4f, false) });
            list.Add(new PoiExhibit { name = "cabana", radius = 10f, build = Cabin });
            list.Add(new PoiExhibit { name = "loja", radius = 11f, build = Shop });
            list.Add(new PoiExhibit { name = "posto", radius = 13f, build = Station });
            list.Add(new PoiExhibit { name = "quartel", radius = 15f, build = Base });
            list.Add(new PoiExhibit { name = "mirante", radius = 11f, build = Lookout });
            list.Add(new PoiExhibit { name = "policia", radius = 10f, build = b => Civic(b, BuildingKind.Police) });
            list.Add(new PoiExhibit { name = "clinica", radius = 10f, build = b => Civic(b, BuildingKind.Clinic) });
            list.Add(new PoiExhibit { name = "galpao", radius = 12f, build = Warehouse });
            list.Add(new PoiExhibit { name = "acampamento", radius = 13f, build = Camp });
            list.Add(new PoiExhibit { name = "serraria", radius = 12f, build = Sawmill });
            list.Add(new PoiExhibit { name = "objetos", radius = 14f, build = Props });
            list.Add(new PoiExhibit { name = "predio", radius = 22f, build = b => PoiTower.Build(b, b.origin, 0f, PoiTown.TowerFor(b, true)) });
            list.Add(new PoiExhibit { name = "sobrado", radius = 14f, build = b => PoiTower.Build(b, b.origin, 0f, PoiTown.TowerFor(b, false)) });
            list.Add(new PoiExhibit { name = "casa_pequena", radius = 8f, build = b => House(b, 6.2f, 5.6f, false) });
        }

        static void Home(PoiBuild b, Vector3 origin) => b.Frame(origin, 0f);

        static void House(PoiBuild b, float width, float depth, bool porch)
        {
            Vector3 origin = b.origin;
            BuildingStyle style = PoiStyles.House(b);
            style.porch = porch || style.porch;
            PoiBuildings.Build(b, origin, 0f, new BuildingSpec { kind = BuildingKind.House, width = width, depth = depth, style = style, crates = 2, porch = porch });
            Home(b, origin);
            PoiProps.Mailbox(b, new Vector3(-width * 0.5f + 0.4f, 0f, depth * 0.5f + 4.2f), 0f);
            if (b.biome == Biome.Island) PoiProps.Fence(b, new Vector3(-width * 0.5f - 2f, 0f, depth * 0.5f + 5f), new Vector3(-1.4f, 0f, depth * 0.5f + 5f), FenceKind.Picket, Swatch.White);
            else if (b.biome == Biome.Tundra) PoiProps.WoodPile(b, new Vector3(width * 0.5f + 1.3f, 0f, 0f), 90f);
            else PoiProps.Barrels(b, new Vector3(width * 0.5f + 1.2f, 0f, -1f), 2);
        }

        static void Church(PoiBuild b)
        {
            Vector3 origin = b.origin;
            var spec = new BuildingSpec { kind = BuildingKind.Church, width = 7.6f, depth = 12.8f, crates = 2 };
            switch (b.biome)
            {
                case Biome.Tundra:
                    spec.style = PoiStyles.Civic(b, Swatch.TimberRed, Swatch.White, Swatch.RoofShingle);
                    spec.style.finish = WallFinish.Planks;
                    spec.style.wallAlt = Swatch.TimberRedDark;
                    spec.style.snow = true;
                    spec.style.pitch = 46f;
                    spec.style.floor = Swatch.PlankDark;
                    spec.style.floorAlt = Swatch.WoodDark;
                    spec.style.foundation = Swatch.StoneBlockDark;
                    break;
                case Biome.Desert:
                    spec.style = PoiStyles.Civic(b, Swatch.AdobeLight, Swatch.WoodDark, Swatch.AdobeDark);
                    spec.style.roofKind = RoofKind.Flat;
                    spec.style.vigas = true;
                    spec.style.floor = Swatch.Clay;
                    spec.style.floorAlt = Swatch.AdobeDark;
                    spec.style.foundation = Swatch.AdobeDark;
                    break;
                default:
                    spec.style = PoiStyles.Civic(b, Swatch.PlasterWhite, Swatch.PlasterCream, Swatch.RoofTile);
                    spec.style.roofEdge = Swatch.PlasterCream;
                    spec.style.pitch = 40f;
                    spec.style.foundation = Swatch.StoneBlock;
                    spec.style.floorAlt = Swatch.Marble;
                    break;
            }
            PoiBuildings.Build(b, origin + new Vector3(0f, 0f, -2.6f), 0f, spec);
            Home(b, origin);
            PoiChurch.Graveyard(b, new Vector3(9.6f, 0f, -3.0f), 5.6f, 9.0f, 0f);
        }

        static void Farm(PoiBuild b)
        {
            Vector3 origin = b.origin;
            BuildingStyle style = PoiStyles.House(b);
            style.finish = WallFinish.Planks;
            style.wall = b.biome == Biome.Desert ? Swatch.PlankLight : Swatch.TimberRed;
            style.wallAlt = b.biome == Biome.Desert ? Swatch.WoodLight : Swatch.TimberRedDark;
            style.trim = Swatch.White;
            style.roof = b.biome == Biome.Tundra ? Swatch.RoofSlate : Swatch.MetalPlateDark;
            style.roofAlt = PoiStyles.Darker(style.roof);
            style.roofKind = RoofKind.Gable;
            style.pitch = 30f;
            style.inner = Swatch.PlankLight;
            style.floor = Swatch.PlankDark;
            style.floorAlt = Swatch.WoodDark;
            style.shutters = false;
            style.flowerBoxes = false;
            PoiBuildings.Build(b, origin + new Vector3(-3.5f, 0f, -2f), 0f, new BuildingSpec { kind = BuildingKind.Barn, width = 9.0f, depth = 12.0f, style = style, crates = 2 });
            Home(b, origin);
            PoiStructures.Silo(b, new Vector3(4.6f, 0f, -6.4f), 1.9f, 8.5f, b.biome == Biome.Tundra ? Swatch.MetalPlate : Swatch.MetalLight);
            PoiVehicles.Cart(b, new Vector3(5.2f, 0f, 3.0f), 200f, 0);
            PoiProps.CropRows(b, new Vector3(-4f, 0f, 10.8f), 0f, 8f, 5.5f, b.biome == Biome.Desert ? 2 : 1);
            PoiProps.Fence(b, new Vector3(-8.6f, 0f, 7.6f), new Vector3(0.6f, 0f, 7.6f), FenceKind.Rail, Swatch.WoodLight);
            PoiProps.Fence(b, new Vector3(-8.6f, 0f, 7.6f), new Vector3(-8.6f, 0f, 14f), FenceKind.Rail, Swatch.WoodLight);
            PoiProps.Haystack(b, new Vector3(9.4f, 0f, -1.4f));
            PoiProps.Scarecrow(b, new Vector3(-3.6f, 0f, 11f), 0f);
            PoiVehicles.Tractor(b, new Vector3(7.2f, 0f, 9.2f), 140f, b.Pick(Swatch.ClothRed, Swatch.PaintGreen));
        }

        static void Cabin(PoiBuild b)
        {
            Vector3 origin = b.origin;
            BuildingStyle style = PoiStyles.House(b);
            if (b.biome == Biome.Tundra)
            {
                style.finish = WallFinish.Logs;
                style.wall = Swatch.LogLight;
                style.wallAlt = Swatch.LogEnd;
                style.inner = Swatch.LogLight;
                style.trim = Swatch.WoodDark;
                style.chimney = true;
            }
            else if (b.biome == Biome.Island)
            {
                style.finish = WallFinish.Planks;
                style.wall = Swatch.PlankLight;
                style.wallAlt = Swatch.WoodLight;
                style.trim = Swatch.WoodDark;
                style.roof = Swatch.RoofShingle;
                style.roofAlt = Swatch.RoofShingleDark;
                style.porch = true;
            }
            PoiBuildings.Build(b, origin, 0f, new BuildingSpec { kind = BuildingKind.Cabin, width = 6.4f, depth = 5.2f, style = style, crates = 1, porch = b.biome != Biome.Tundra });
            Home(b, origin);
            PoiProps.WoodPile(b, new Vector3(4.6f, 0f, -0.6f), 90f);
            PoiProps.Stump(b, new Vector3(-4.4f, 0f, 3.2f), true);
            PoiProps.Campfire(b, new Vector3(4.2f, 0f, 5.8f), b.owner.campfirePrefab);
            PoiProps.Log(b, new Vector3(2.5f, 0f, 5.8f), 0f, 1.5f);
            PoiProps.Outhouse(b, new Vector3(-5.2f, 0f, -4.6f), 20f, Swatch.PlankDark, Swatch.RoofShingle);
        }

        static void Shop(PoiBuild b)
        {
            Vector3 origin = b.origin;
            BuildingStyle style = PoiStyles.Civic(b, PoiStyles.House(b).wall, Swatch.White, b.biome == Biome.Desert ? Swatch.AdobeLight : Swatch.RoofSlate);
            if (b.biome == Biome.Desert) style.roofKind = RoofKind.Flat;
            PoiBuildings.Build(b, origin + new Vector3(0f, 0f, -1.5f), 0f, new BuildingSpec { kind = BuildingKind.Shop, width = 9.2f, depth = 7.4f, style = style, crates = 2 });
            Home(b, origin);
            PoiStructures.MarketStall(b, new Vector3(-6.6f, 0f, 5.4f), 160f, Swatch.ClothRed, 0);
            PoiProps.Bench(b, PoiProps.Settle(b, new Vector3(3.6f, 0f, 5.2f)), 180f);
            PoiProps.LampPost(b, new Vector3(5.8f, 0f, 4.4f), 0f, b.owner.lampPrefab);
            PoiProps.TrashCan(b, new Vector3(2.0f, 0f, 4.4f));
        }

        static void Station(PoiBuild b)
        {
            Vector3 origin = b.origin;
            BuildingStyle style = PoiStyles.Civic(b, Swatch.PlasterWhite, Swatch.ClothRed, Swatch.RoofSlate);
            if (b.biome == Biome.Desert) style.roofKind = RoofKind.Flat;
            PoiBuildings.Build(b, origin + new Vector3(0f, 0f, -6.2f), 0f, new BuildingSpec { kind = BuildingKind.Station, width = 8.0f, depth = 6.6f, style = style, crates = 2 });
            Home(b, origin);
            PoiStructures.FuelCanopy(b, new Vector3(0f, 0f, 4.4f), 90f, 7.6f, 8.4f, b.owner.lampPrefab);
            PoiVehicles.Car(b, new Vector3(-6.8f, 0f, 3.2f), 15f, Swatch.ClothBlue, false);
        }

        static void Base(PoiBuild b)
        {
            Vector3 origin = b.origin;
            bool desert = b.biome == Biome.Desert;
            bool tundra = b.biome == Biome.Tundra;
            var barracks = new BuildingSpec { kind = BuildingKind.Barracks, width = 12f, depth = 6.6f, crates = 2, military = true };
            barracks.style = PoiStyles.Civic(b, desert ? Swatch.Sandstone : tundra ? Swatch.TimberRed : Swatch.MetalPlate, Swatch.White, desert ? Swatch.SandstoneDark : Swatch.MetalPlateDark);
            barracks.style.finish = desert ? WallFinish.Adobe : tundra ? WallFinish.Siding : WallFinish.Metal;
            barracks.style.roofKind = desert ? RoofKind.Flat : RoofKind.Gable;
            barracks.style.pitch = 24f;
            barracks.style.snow = tundra;
            barracks.style.floor = Swatch.PlankDark;
            barracks.style.floorAlt = Swatch.WoodDark;
            PoiBuildings.Build(b, origin + new Vector3(-4.6f, 0f, -6.4f), 0f, barracks);
            Home(b, origin);
            var bunker = new BuildingSpec { kind = BuildingKind.Bunker, width = 8.4f, depth = 6.6f, crates = 2, military = true };
            bunker.style = PoiStyles.Civic(b, desert ? Swatch.SandstoneDark : Swatch.Concrete, Swatch.MetalDark, Swatch.ConcreteDark);
            bunker.style.finish = WallFinish.Concrete;
            bunker.style.roofKind = RoofKind.Flat;
            bunker.style.vigas = false;
            bunker.style.floor = Swatch.ConcreteDark;
            bunker.style.floorAlt = Swatch.Concrete;
            bunker.style.inner = Swatch.Concrete;
            PoiBuildings.Build(b, origin + new Vector3(-4.0f, 0f, 6.4f), 180f, bunker);
            Home(b, origin);
            PoiStructures.MilitaryTower(b, new Vector3(8.2f, 0f, -4.0f), 0f, desert ? Swatch.WoodDark : Swatch.WoodDark, desert ? Swatch.ClothKhaki : Swatch.ClothOlive, true, 90f);
            PoiProps.Sandbags(b, new Vector3(6.4f, 0f, 2.4f), new Vector3(10.4f, 0f, 2.4f), 3, tundra ? Swatch.ClothWhite : Swatch.ClothKhaki);
            PoiVehicles.Truck(b, new Vector3(8.6f, 0f, 8.0f), 170f, desert ? Swatch.ClothKhaki : Swatch.ClothOlive, true);
        }

        static void Lookout(PoiBuild b)
        {
            Swatch roof = b.biome == Biome.Desert ? Swatch.ClothKhaki : b.biome == Biome.Tundra ? Swatch.RoofSlate : Swatch.RoofTile;
            PoiStructures.LookoutTower(b, Vector3.zero, 0f, 7.2f, Swatch.WoodDark, roof);
            PoiProps.Tent(b, new Vector3(-6.2f, 0f, 3.4f), 150f, 2.6f, PoiStyles.Cloth(b));
            PoiProps.Campfire(b, new Vector3(5.6f, 0f, 3.6f), b.owner.campfirePrefab);
            PoiProps.Flag(b, new Vector3(4.6f, 0f, -5.4f), 6f, Swatch.ClothRed);
        }

        static void Civic(PoiBuild b, BuildingKind kind)
        {
            Vector3 origin = b.origin;
            Swatch wall = kind == BuildingKind.Police ? (b.biome == Biome.Desert ? Swatch.AdobeLight : Swatch.PlasterSky) : Swatch.PlasterWhite;
            BuildingStyle style = PoiStyles.Civic(b, wall, kind == BuildingKind.Police ? Swatch.ClothNavy : Swatch.ClothRed, b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.RoofSlate);
            if (b.biome == Biome.Desert) style.roofKind = RoofKind.Flat;
            PoiBuildings.Build(b, origin, 0f, new BuildingSpec { kind = kind, width = 9.0f, depth = 7.6f, style = style, crates = 2, military = kind == BuildingKind.Police });
            Home(b, origin);
            if (kind == BuildingKind.Police) PoiVehicles.Car(b, new Vector3(4.6f, 0f, 7.6f), 90f, Swatch.White, false);
            else PoiProps.Bench(b, PoiProps.Settle(b, new Vector3(-3.0f, 0f, 5.6f)), 180f);
        }

        static void Warehouse(PoiBuild b)
        {
            Vector3 origin = b.origin;
            BuildingStyle style = PoiStyles.Civic(b, b.biome == Biome.Desert ? Swatch.ClothKhaki : Swatch.RoofGreen, Swatch.MetalDark, Swatch.MetalPlate);
            style.finish = WallFinish.Metal;
            style.wallAlt = PoiStyles.Darker(style.wall);
            style.floor = Swatch.Concrete;
            style.floorAlt = Swatch.ConcreteDark;
            style.inner = Swatch.MetalPlate;
            style.roofKind = RoofKind.Gable;
            PoiBuildings.Build(b, origin, 0f, new BuildingSpec { kind = BuildingKind.Warehouse, width = 12f, depth = 9f, style = style, crates = 3 });
            Home(b, origin);
            PoiProps.CrateStack(b, new Vector3(7.8f, 0f, 2f), 90f, Swatch.PlankLight, 2);
            PoiProps.Barrels(b, new Vector3(-7.6f, 0f, 3f), 3);
        }

        static void Camp(PoiBuild b)
        {
            PoiProps.Campfire(b, Vector3.zero, b.owner.campfirePrefab);
            PoiProps.Log(b, new Vector3(0f, 0f, 2.4f), 90f, 1.6f);
            PoiProps.Log(b, new Vector3(-2.2f, 0f, -1.0f), 30f, 1.6f);
            PoiProps.Tent(b, new Vector3(-6.2f, 0f, 3.0f), 120f, 2.7f, PoiStyles.Cloth(b));
            PoiProps.Tent(b, new Vector3(5.8f, 0f, 4.0f), 220f, 2.4f, PoiStyles.Cloth(b));
            PoiProps.LeanTo(b, new Vector3(0.5f, 0f, -6.4f), 0f, b.biome == Biome.Tundra ? Swatch.PlankDark : Swatch.LeafDark);
            PoiProps.Totem(b, new Vector3(4.0f, 0f, -3.0f), 210f, Swatch.WoodLight, Swatch.ClothRed);
            PoiProps.BigTent(b, new Vector3(-7.4f, 0f, -6.0f), 45f, b.biome == Biome.Desert ? Swatch.ClothKhaki : Swatch.ClothOlive);
            Vector3 previous = Vector3.zero;
            for (int i = 0; i <= 8; i++)
            {
                float angle = (120f + i * 14f) * Mathf.Deg2Rad;
                Vector3 point = new Vector3(Mathf.Sin(angle) * 11f, 0f, Mathf.Cos(angle) * 11f);
                if (i > 0) PoiProps.Fence(b, previous, point, FenceKind.Palisade, Swatch.BarkDark);
                previous = point;
            }
            b.Crate(PoiProps.Settle(b, new Vector3(2.6f, 0f, 6.4f)), 200f, false);
        }

        static void Sawmill(PoiBuild b)
        {
            BuildingStyle style = PoiStyles.House(b);
            style.roof = Swatch.MetalPlate;
            style.roofAlt = Swatch.MetalPlateDark;
            style.roofKind = RoofKind.Gable;
            style.pitch = 22f;
            PoiStructures.OpenShed(b, new Vector3(0f, 0f, -2.5f), 0f, 9.0f, 5.6f, 3.2f, style);
            PoiStructures.SawBench(b, new Vector3(-1.5f, 0f, -2.5f), 90f);
            PoiStructures.LumberStack(b, new Vector3(2.4f, 0f, -2.6f), 90f);
            PoiStructures.LogStack(b, new Vector3(-4.0f, 0f, 5.0f), 0f, 4.0f, 3);
            PoiStructures.LogStack(b, new Vector3(2.0f, 0f, 5.0f), 0f, 4.0f, 2);
            PoiVehicles.Cart(b, new Vector3(7.4f, 0f, 1.4f), -30f, 0);
        }

        static void Props(PoiBuild b)
        {
            PoiVehicles.Car(b, new Vector3(-9f, 0f, -6f), 30f, Swatch.ClothRed, false);
            PoiVehicles.Car(b, new Vector3(-4f, 0f, -7f), -20f, Swatch.PlasterSky, true);
            PoiVehicles.Truck(b, new Vector3(3f, 0f, -7f), 90f, Swatch.ClothBlue, false);
            PoiVehicles.Cart(b, new Vector3(9.5f, 0f, -6f), 200f, 1);
            PoiProps.Well(b, new Vector3(-9f, 0f, 2f), b.biome == Biome.Desert ? Swatch.Sandstone : Swatch.StoneBlock, Swatch.RoofTile, b.biome == Biome.Tundra);
            PoiProps.Fountain(b, new Vector3(-3f, 0f, 2.5f));
            PoiProps.LampPost(b, new Vector3(1.6f, 0f, 1.4f), 0f, b.owner.lampPrefab);
            PoiProps.Bench(b, PoiProps.Settle(b, new Vector3(3.6f, 0f, 2.2f)), 180f);
            PoiProps.PicnicTable(b, new Vector3(7.6f, 0f, 2.4f), 15f);
            PoiProps.Barrels(b, new Vector3(-9.2f, 0f, 8.2f), 4);
            PoiProps.CrateStack(b, new Vector3(-4.6f, 0f, 8.6f), 15f, Swatch.PlankLight, 3);
            PoiStructures.Generator(b, new Vector3(0.4f, 0f, 8.4f), 0f);
            PoiStructures.FuelTank(b, new Vector3(5.2f, 0f, 9.2f), 90f, Swatch.ClothOlive);
            PoiProps.Flag(b, new Vector3(10.6f, 0f, 7.4f), 6f, Swatch.ClothBlue);
            if (b.biome == Biome.Tundra) PoiProps.Snowman(b, new Vector3(9.8f, 0f, 11.4f), 200f);
            if (b.biome == Biome.Desert) PoiStructures.WaterTower(b, new Vector3(9.4f, 0f, 11.8f), 4.6f);
            if (b.biome == Biome.Island) PoiStructures.FishRack(b, new Vector3(9.6f, 0f, 11.6f), 30f);
        }
    }
}
