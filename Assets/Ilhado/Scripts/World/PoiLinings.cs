using UnityEngine;

namespace Ilhado
{
    public enum WallLining : byte
    {
        None,
        Dado,
        Wainscot,
        Boards
    }

    public static class PoiLinings
    {
        const float lift = 0.004f;
        const float railHeight = 0.05f;
        const float boardPitch = 0.29f;
        const float boardGap = 0.016f;

        public static BuildingStyle Choose(PoiBuild b, BuildingStyle style, BuildingKind kind, bool military, float floor)
        {
            style.lining = WallLining.None;
            style.liningFloor = floor;
            if (style.finish == WallFinish.Logs) return Boards(style, Swatch.LogLight, Swatch.PlankLight);
            int seed = PoiGoods.Seed(b, Vector3.zero);
            switch (kind)
            {
                case BuildingKind.Barn:
                    style.inner = Swatch.WoodLight;
                    return Boards(style, Swatch.WoodLight, Swatch.BarkLight);
                case BuildingKind.Shed:
                case BuildingKind.FishHut:
                    style.inner = Swatch.PlankLight;
                    return Boards(style, Swatch.PlankLight, Swatch.LogLight);
                case BuildingKind.Warehouse:
                case BuildingKind.Storage:
                    return Dado(style, military ? Swatch.TundraMoss : Swatch.ConcreteDark, Swatch.ClothYellow);
                case BuildingKind.PoliceStation:
                case BuildingKind.Police:
                    return Dado(style, Swatch.Tarp, Swatch.White);
                case BuildingKind.Clinic:
                    return Dado(style, Swatch.PlasterMint, Swatch.White);
                case BuildingKind.Station:
                    return Dado(style, Swatch.PlasterPeach, Swatch.ClothRed);
                case BuildingKind.Barracks:
                    return Dado(style, Swatch.TundraMoss, Swatch.ClothOlive);
                case BuildingKind.Bunker:
                    return Dado(style, Swatch.ConcreteDark, Swatch.ClothYellow);
                case BuildingKind.Office:
                    return Dado(style, military ? Swatch.ClothKhaki : PoiGoods.Choose(seed, 3, Swatch.PlasterSky, Swatch.PlasterMint, Swatch.PlasterOchre), military ? Swatch.WoodDark : Swatch.White);
                case BuildingKind.Shop:
                    return Dado(style, PoiGoods.Choose(seed, 3, Swatch.PlasterPeach, Swatch.PlasterSky, Swatch.PlasterMint, Swatch.PlasterOchre), Swatch.White);
                case BuildingKind.Bar:
                    return Panelled(style, Swatch.WoodDark, Swatch.BarkLight, Swatch.WoodLight);
                case BuildingKind.Church:
                    return Dado(style, Swatch.FloorTile, Swatch.StoneDust);
            }
            float roll = PoiGoods.Pick(seed, 5);
            if (roll < 0.28f) return style;
            if (roll < 0.52f) return b.biome == Biome.Tundra ? Panelled(style, Swatch.WoodDark, Swatch.BarkLight, Swatch.LogLight) : Panelled(style, Swatch.WoodLight, Swatch.LogLight, Swatch.White);
            Swatch paint = PoiGoods.Choose(seed, 7, Swatch.PlasterPeach, Swatch.PlasterMint, Swatch.PlasterSky, Swatch.PlasterOchre, Swatch.PlasterPink, Swatch.FrozenGrass);
            return Dado(style, paint, style.inner == Swatch.PlankLight ? Swatch.WoodDark : Swatch.White);
        }

        static BuildingStyle Dado(BuildingStyle style, Swatch lower, Swatch rail)
        {
            style.lining = WallLining.Dado;
            style.lower = lower;
            style.lowerAlt = lower;
            style.rail = rail;
            return style;
        }

        static BuildingStyle Panelled(BuildingStyle style, Swatch lower, Swatch other, Swatch rail)
        {
            style.lining = WallLining.Wainscot;
            style.lower = lower;
            style.lowerAlt = other;
            style.rail = rail;
            return style;
        }

        static BuildingStyle Boards(BuildingStyle style, Swatch lower, Swatch other)
        {
            style.lining = WallLining.Boards;
            style.lower = lower;
            style.lowerAlt = other;
            style.rail = Swatch.WoodDark;
            return style;
        }

        public static Swatch Gable(BuildingStyle style, float y) => style.lining == WallLining.Boards && Mathf.RoundToInt(y * 2f) % 2 != 0 ? style.lowerAlt : style.inner;

        public static void Cover(PoiBuild b, WallSpec wall, BuildingStyle style, Vector2 along, Vector2 up)
        {
            float half = wall.thickness * 0.5f + lift;
            Side(b, wall, style, along, up, -half, -wall.outward);
            if (wall.interior) Side(b, wall, style, along, up, half, wall.outward);
        }

        static void Side(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            Vector2 along,
            Vector2 up,
            float w,
            Vector3 normal)
        {
            if (style.lining == WallLining.Boards)
            {
                Strips(b, wall, style, along, up, w, normal);
                return;
            }
            float line = style.liningFloor + (style.lining == WallLining.Wainscot ? 1.02f : 1.16f);
            if (up.x < line - 0.004f)
            {
                var low = new Vector2(up.x, Mathf.Min(up.y, line));
                if (style.lining == WallLining.Wainscot) Strips(b, wall, style, along, low, w, normal);
                else Sheet(b, wall, along, low, w, normal, style.lower);
            }
            var rail = new Vector2(Mathf.Max(up.x, line), Mathf.Min(up.y, line + railHeight));
            if (rail.y - rail.x > 0.004f) Sheet(b, wall, along, rail, w, normal, style.rail);
        }

        static void Strips(
            PoiBuild b,
            WallSpec wall,
            BuildingStyle style,
            Vector2 along,
            Vector2 up,
            float w,
            Vector3 normal)
        {
            Swatch gap = PoiTones.Dark(PoiTones.Dark(style.lower));
            for (int k = Mathf.FloorToInt(along.x / boardPitch); k * boardPitch < along.y; k++)
            {
                float start = k * boardPitch;
                Sheet(b, wall, new Vector2(Mathf.Max(along.x, start), Mathf.Min(along.y, start + boardPitch - boardGap)), up, w, normal, k % 3 == 1 ? style.lowerAlt : style.lower);
                Sheet(b, wall, new Vector2(Mathf.Max(along.x, start + boardPitch - boardGap), Mathf.Min(along.y, start + boardPitch)), up, w, normal, gap);
            }
        }

        static void Sheet(
            PoiBuild b,
            WallSpec wall,
            Vector2 along,
            Vector2 up,
            float w,
            Vector3 normal,
            Swatch swatch)
        {
            if (along.y - along.x < 0.002f || up.y - up.x < 0.002f) return;
            b.kit.QuadFacing(PoiWalls.Point(wall, along.x, up.x, w), PoiWalls.Point(wall, along.y, up.x, w), PoiWalls.Point(wall, along.y, up.y, w), PoiWalls.Point(wall, along.x, up.y, w), normal, swatch);
        }
    }
}
