using UnityEngine;

namespace Ilhado
{
    public enum WallFinish : byte
    {
        Plaster,
        Siding,
        Logs,
        Adobe,
        Stone,
        Metal,
        Planks,
        Concrete
    }

    public enum RoofKind : byte
    {
        Gable,
        Flat,
        Shed,
        Gambrel
    }

    public struct BuildingStyle
    {
        public WallFinish finish;
        public Swatch wall;
        public Swatch wallAlt;
        public Swatch inner;
        public Swatch trim;
        public Swatch roof;
        public Swatch roofAlt;
        public Swatch roofEdge;
        public Swatch soffit;
        public Swatch floor;
        public Swatch floorAlt;
        public Swatch foundation;
        public Swatch door;
        public Swatch shutter;
        public Swatch accent;
        public RoofKind roofKind;
        public float pitch;
        public bool snow;
        public bool shutters;
        public bool flowerBoxes;
        public bool chimney;
        public bool porch;
        public bool mullions;
        public bool vigas;
        public WallLining lining;
        public Swatch lower;
        public Swatch lowerAlt;
        public Swatch rail;
        public float liningFloor;
    }

    public static class PoiStyles
    {
        public static BuildingStyle House(PoiBuild b)
        {
            switch (b.biome)
            {
                case Biome.Tundra: return TundraHouse(b);
                case Biome.Desert: return DesertHouse(b);
                case Biome.Cavern: return CavernHouse(b, false);
                default: return IslandHouse(b);
            }
        }

        public static BuildingStyle IslandHouse(PoiBuild b)
        {
            bool wooden = b.Chance(0.3f);
            var style = new BuildingStyle
            {
                finish = wooden ? WallFinish.Siding : WallFinish.Plaster,
                wall = wooden ? b.Pick(Swatch.PlankLight, Swatch.PlasterSky, Swatch.PlasterMint, Swatch.PlasterCream) : b.Pick(Swatch.PlasterWhite, Swatch.PlasterCream, Swatch.PlasterPink, Swatch.PlasterSky, Swatch.PlasterMint, Swatch.PlasterOchre, Swatch.PlasterPeach),
                inner = b.Pick(Swatch.PlasterWhite, Swatch.PlasterCream, Swatch.Paper),
                trim = Swatch.White,
                roof = b.Pick(Swatch.RoofTile, Swatch.RoofTile, Swatch.RoofSlate, Swatch.RoofGreen, Swatch.RoofRed),
                floor = Swatch.PlankLight,
                floorAlt = Swatch.WoodLight,
                foundation = b.Pick(Swatch.StoneBlock, Swatch.Concrete),
                door = b.Pick(Swatch.WoodDark, Swatch.PaintGreen, Swatch.ClothBlue, Swatch.TimberRed),
                shutter = b.Pick(Swatch.PaintGreen, Swatch.ClothBlue, Swatch.TimberRed, Swatch.RoofSlate, Swatch.PlankLight),
                accent = Swatch.ClothRed,
                roofKind = RoofKind.Gable,
                pitch = b.Range(28f, 34f),
                shutters = b.Chance(0.75f),
                flowerBoxes = b.Chance(0.6f),
                chimney = b.Chance(0.3f),
                porch = b.Chance(0.5f),
                mullions = true
            };
            if (style.wall == Swatch.PlankLight) style.trim = Swatch.White;
            if (style.shutter == style.wall) style.shutter = Swatch.PaintGreen;
            style.wallAlt = style.wall;
            style.roofAlt = Darker(style.roof);
            style.roofEdge = Swatch.White;
            style.soffit = Swatch.PlankLight;
            return style;
        }

        public static BuildingStyle TundraHouse(PoiBuild b)
        {
            bool logs = b.Chance(0.35f);
            var style = new BuildingStyle
            {
                finish = logs ? WallFinish.Logs : WallFinish.Siding,
                wall = logs ? Swatch.LogLight : b.Pick(Swatch.TimberRed, Swatch.TimberRed, Swatch.PlankDark, Swatch.RoofSlate, Swatch.PlasterCream),
                inner = logs ? Swatch.LogLight : b.Pick(Swatch.PlankLight, Swatch.PlasterCream),
                trim = logs ? Swatch.WoodDark : Swatch.White,
                roof = b.Pick(Swatch.RoofSlate, Swatch.RoofShingle, Swatch.MetalPlateDark, Swatch.TimberRedDark),
                floor = Swatch.PlankDark,
                floorAlt = Swatch.WoodDark,
                foundation = Swatch.StoneBlockDark,
                door = b.Pick(Swatch.WoodDark, Swatch.TimberRedDark, Swatch.PaintGreen),
                shutter = Swatch.White,
                accent = Swatch.ClothRed,
                roofKind = RoofKind.Gable,
                pitch = b.Range(38f, 44f),
                snow = true,
                shutters = false,
                chimney = b.Chance(0.85f),
                porch = b.Chance(0.4f),
                mullions = true
            };
            style.wallAlt = logs ? Swatch.LogEnd : Darker(style.wall);
            style.roofAlt = Darker(style.roof);
            style.roofEdge = logs ? Swatch.WoodDark : Swatch.White;
            style.soffit = Swatch.PlankDark;
            return style;
        }

        public static BuildingStyle DesertHouse(PoiBuild b)
        {
            bool stone = b.Chance(0.25f);
            var style = new BuildingStyle
            {
                finish = stone ? WallFinish.Stone : WallFinish.Adobe,
                wall = stone ? Swatch.Sandstone : b.Pick(Swatch.AdobeLight, Swatch.AdobeLight, Swatch.AdobeDark, Swatch.PlasterWhite, Swatch.PlasterCream),
                inner = b.Pick(Swatch.PlasterCream, Swatch.AdobeLight, Swatch.PlasterWhite),
                trim = Swatch.WoodDark,
                floor = b.Pick(Swatch.Clay, Swatch.FloorTile),
                foundation = Swatch.AdobeDark,
                door = b.Pick(Swatch.WoodDark, Swatch.ClothBlue, Swatch.PaintGreen),
                shutter = b.Pick(Swatch.ClothBlue, Swatch.PaintGreen, Swatch.WoodLight),
                accent = b.Pick(Swatch.ClothRed, Swatch.ClothOrange, Swatch.ClothBlue),
                roofKind = RoofKind.Flat,
                vigas = true,
                porch = b.Chance(0.45f),
                shutters = b.Chance(0.4f),
                mullions = false
            };
            style.wallAlt = stone ? Swatch.SandstoneDark : Darker(style.wall);
            style.floorAlt = style.floor == Swatch.Clay ? Swatch.AdobeDark : Swatch.Marble;
            style.roof = style.wall;
            style.roofAlt = style.wallAlt;
            style.roofEdge = Swatch.WoodDark;
            style.soffit = Swatch.WoodLight;
            return style;
        }

        public static BuildingStyle CavernHouse(PoiBuild b, bool castle)
        {
            bool stone = castle || b.Chance(0.4f);
            var style = new BuildingStyle
            {
                finish = stone ? WallFinish.Stone : WallFinish.Plaster,
                wall = stone ? b.Pick(Swatch.CastleStone, Swatch.CastleStoneLight) : b.Pick(Swatch.PlasterCream, Swatch.PlasterWhite, Swatch.AdobeLight),
                wallAlt = Swatch.CastleStoneDark,
                inner = stone ? Swatch.CastleStoneLight : Swatch.PlasterCream,
                trim = Swatch.WoodDark,
                roof = castle ? Swatch.CastleRoof : b.Pick(Swatch.CastleRoof, Swatch.RoofShingleDark, Swatch.RoofSlateDark),
                floor = castle ? Swatch.CastleStone : Swatch.PlankDark,
                floorAlt = castle ? Swatch.CastleStoneDark : Swatch.WoodDark,
                foundation = Swatch.CastleStoneDark,
                door = Swatch.WoodDark,
                shutter = b.Pick(Swatch.WoodDark, Swatch.CastleRoof, Swatch.CastleBannerDark),
                accent = Swatch.CastleBanner,
                roofKind = RoofKind.Gable,
                pitch = b.Range(40f, 48f),
                shutters = !castle && b.Chance(0.6f),
                flowerBoxes = false,
                chimney = !castle && b.Chance(0.7f),
                porch = false,
                mullions = true
            };
            style.roofAlt = style.roof == Swatch.CastleRoof ? Swatch.CastleRoofDark : Darker(style.roof);
            style.roofEdge = Swatch.WoodDark;
            style.soffit = Swatch.PlankDark;
            return style;
        }

        public static BuildingStyle Civic(PoiBuild b, Swatch wall, Swatch trim, Swatch roof)
        {
            BuildingStyle style = House(b);
            style.finish = b.biome == Biome.Tundra ? WallFinish.Siding : b.biome == Biome.Desert ? WallFinish.Adobe : WallFinish.Plaster;
            style.wall = wall;
            style.wallAlt = Darker(wall);
            style.trim = trim;
            style.roof = roof;
            style.roofAlt = Darker(roof);
            style.inner = Swatch.PlasterWhite;
            style.floor = Swatch.FloorTile;
            style.floorAlt = Swatch.Concrete;
            style.shutters = false;
            style.flowerBoxes = false;
            style.chimney = false;
            style.porch = false;
            return style;
        }

        public static Swatch Darker(Swatch swatch)
        {
            switch (swatch)
            {
                case Swatch.RoofTile: return Swatch.RoofTileDark;
                case Swatch.RoofSlate: return Swatch.RoofSlateDark;
                case Swatch.RoofShingle: return Swatch.RoofShingleDark;
                case Swatch.RoofRed: return Swatch.RoofTileDark;
                case Swatch.RoofGreen: return Swatch.PaintGreen;
                case Swatch.RoofBlue: return Swatch.RoofSlateDark;
                case Swatch.TimberRed: return Swatch.TimberRedDark;
                case Swatch.TimberRedDark: return Swatch.TimberRedDark;
                case Swatch.PlankLight: return Swatch.PlankDark;
                case Swatch.PlankDark: return Swatch.WoodDark;
                case Swatch.LogLight: return Swatch.BarkLight;
                case Swatch.AdobeLight: return Swatch.AdobeDark;
                case Swatch.AdobeDark: return Swatch.Clay;
                case Swatch.Sandstone: return Swatch.SandstoneDark;
                case Swatch.StoneBlock: return Swatch.StoneBlockDark;
                case Swatch.MetalPlate: return Swatch.MetalPlateDark;
                case Swatch.MetalPlateDark: return Swatch.MetalDark;
                case Swatch.Concrete: return Swatch.ConcreteDark;
                case Swatch.PlasterWhite: return Swatch.PlasterCream;
                case Swatch.PlasterCream: return Swatch.PlasterOchre;
                case Swatch.Hay: return Swatch.HayDark;
                default: return swatch;
            }
        }

        public static Swatch Wood(PoiBuild b) => b.biome == Biome.Tundra || b.biome == Biome.Cavern ? Swatch.WoodDark : b.biome == Biome.Desert ? Swatch.WoodLight : Swatch.PlankLight;

        public static Swatch Cloth(PoiBuild b)
        {
            switch (b.biome)
            {
                case Biome.Tundra: return b.Pick(Swatch.ClothRed, Swatch.ClothWhite, Swatch.ClothGray, Swatch.Canvas);
                case Biome.Desert: return b.Pick(Swatch.ClothKhaki, Swatch.ClothOrange, Swatch.ClothRed, Swatch.Canvas);
                case Biome.Cavern: return b.Pick(Swatch.ClothKhaki, Swatch.Canvas, Swatch.ClothGray, Swatch.CastleBannerDark);
                default: return b.Pick(Swatch.Tarp, Swatch.ClothGreen, Swatch.ClothKhaki, Swatch.Canvas, Swatch.ClothBlue);
            }
        }

        public static Swatch Fabric(PoiBuild b) => b.Pick(Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothGreen, Swatch.ClothYellow, Swatch.ClothNavy, Swatch.ClothOrange, Swatch.Velvet);

        public static Swatch Goods(PoiBuild b) => b.Pick(Swatch.ClothRed, Swatch.ClothYellow, Swatch.ClothGreen, Swatch.ClothBlue, Swatch.Paper, Swatch.ClothOrange, Swatch.MetalLight, Swatch.Canvas);
    }
}
