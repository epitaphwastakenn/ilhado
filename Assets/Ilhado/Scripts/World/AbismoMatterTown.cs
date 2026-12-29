using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum MatterSkin : byte
    {
        None,
        Shell,
        Soft,
        Road
    }

    public static partial class AbismoMatter
    {
        const float rowLength = 0.5f;
        const float circle = Mathf.PI * 2f;
        const int turns = 65280;
        const int flatBit = 1;
        const int turnedBit = 2;

        static readonly Dictionary<Vector2, Family> townFamilies = TownFamilies();

        static Dictionary<Vector2, Family> TownFamilies()
        {
            var table = new Dictionary<Vector2, Family>();
            void Add(Family family, string names)
            {
                foreach (string name in names.Split(' ')) if (System.Enum.TryParse(name, out Swatch swatch)) table[Palette.Uv(swatch)] = family;
            }
            Add(Family.Stone, "CastleStone CastleStoneLight StoneBlock StoneDust Scree Sandstone SandstoneDark PaleRock RockLight RedRock RedRockDark");
            Add(Family.DarkStone, "CastleStoneDark StoneBlockDark BasaltLight Basalt BasaltDark TundraRock");
            Add(Family.Rock, "SlateDark RockMid RockDark SlateRock MossRock");
            Add(Family.Plaster, "PlasterWhite PlasterCream PlasterPink PlasterSky PlasterMint PlasterOchre PlasterPeach");
            Add(Family.Paper, "Paper White Flash");
            Add(Family.Adobe, "AdobeLight AdobeDark Clay");
            Add(Family.Wood, "WoodLight WoodDark PlankLight PlankDark DeadWood BarkDark RootDark GlacierBlue CharBlush CavernGrassTip BirchLeafGold MushroomCream");
            Add(Family.Log, "LogLight LogEnd BarkLight");
            Add(Family.Painted, "TimberRed TimberRedDark PaintGreen");
            Add(Family.ClayRoof, "RoofTile RoofTileDark RoofRed");
            Add(Family.SlateRoof, "RoofSlate RoofSlateDark RoofGreen RoofBlue CastleRoof CastleRoofDark");
            Add(Family.WoodRoof, "RoofShingle RoofShingleDark");
            Add(Family.Straw, "Hay HayDark Rope");
            Add(Family.Concrete, "Concrete ConcreteDark");
            Add(Family.Asphalt, "Asphalt");
            Add(Family.Metal, "MetalLight MetalDark MetalPlate MetalPlateDark SteelGrayLight SteelGrayDark HollowSteel HollowSteelDark Rust Brass BrassDark AgedGold AgedGoldDark");
            Add(Family.Brick, "Brick");
            Add(Family.Tile, "LabWhite Marble FloorTile");
            Add(Family.Snow, "Snow SnowMid SnowShadow");
            Add(Family.Cloth, "CastleBanner CastleBannerDark Velvet Canvas Tarp ClothWhite ClothGray ClothBlack ClothRed ClothBlue ClothNavy ClothGreen ClothOlive ClothKhaki ClothBrown ClothYellow ClothPink ClothOrange");
            return table;
        }

        static bool Rowed(Layer layer) => layer == Layer.ClayTile || layer == Layer.Slate;

        static Layer Paint(float small, float large) => small < 0.42f && large > 0.7f ? Layer.Painted : Layer.Plain;

        static Layer PickTown(Family family, bool shell, bool soft, bool flat, bool vault, bool roof, float tall, float small, float large)
        {
            bool sheet = shell && roof && small > 0.3f && large > 1.2f;
            switch (family)
            {
                case Family.Adobe:
                    if (vault || soft || small < 0.3f) return Layer.Block;
                    return flat && small < 1f ? Layer.Block : Layer.Adobe;
                case Family.Plaster: return !soft && small < 0.34f && large > 0.9f ? Layer.Painted : Layer.Plaster;
                case Family.Paper: return !soft && !flat && small > 1f && large > 1.6f ? Layer.Plaster : Paint(small, large);
                case Family.Painted: return sheet ? Layer.Slate : Layer.Painted;
                case Family.Log: return Layer.Log;
                case Family.ClayRoof: return sheet ? Layer.ClayTile : shell && !flat && small > 0.24f && large > 0.5f ? Layer.Brick : Layer.Block;
                case Family.SlateRoof: return sheet ? Layer.Slate : Layer.Painted;
                case Family.WoodRoof: return sheet ? Layer.Slate : small > 0.42f ? Layer.Planks : Layer.Grain;
                case Family.Wood: return small > 0.42f ? Layer.Planks : Layer.Grain;
                case Family.Asphalt: return Layer.Asphalt;
                case Family.Snow: return Layer.Snow;
                case Family.Metal: return sheet && large > 2f ? Layer.Zinc : Layer.Metal;
                case Family.Stone:
                case Family.DarkStone:
                    if (shell && flat && small > 0.9f && large > 1.4f) return Layer.Sidewalk;
                    break;
                case Family.Concrete:
                    if (shell && flat && small > 0.9f && small < 3.4f && large > 2.4f) return Layer.Sidewalk;
                    break;
            }
            return Pick(family, shell, soft, flat, vault, roof, tall, small, large);
        }

        static Layer PickRoad(Family family, Vector2 tone, float small)
        {
            if (family == Family.Asphalt || family == Family.Metal && tone == Palette.Uv(Swatch.MetalDark)) return Layer.Asphalt;
            return family == Family.Snow ? Layer.Snow : family == Family.Concrete && small > 0.9f ? Layer.Sidewalk : Layer.Plain;
        }

        public struct Stroke
        {
            public uint trait;
            public byte lean;
        }

        public static int Judge(Vector3[] points, Vector2[] tones, int[] sources, int first, int limit, MatterSkin skin, out Stroke stroke)
        {
            int count = Paired(points, tones, sources, first, limit) ? 6 : 3;
            Vector3 origin = points[sources[first]];
            Vector3 normal = Vector3.Cross(points[sources[first + 1]] - origin, points[sources[first + 2]] - origin);
            stroke = new Stroke { trait = 128u << 8, lean = 0 };
            float doubled = normal.magnitude;
            if (doubled < 1e-9f) return count;
            normal /= doubled;
            bool road = skin == MatterSkin.Road;
            bool shell = skin == MatterSkin.Shell;
            bool soft = skin == MatterSkin.Soft;
            bool flat = Mathf.Abs(normal.y) > 0.95f;
            Vector3 across = road ? Vector3.right : flat ? Level(points[sources[first]], points[sources[first + 1]], points[sources[first + 2]]) : Vector3.Cross(Vector3.up, normal).normalized;
            Vector3 along = flat ? Vector3.Cross(across, Vector3.up) : Vector3.Cross(normal, across);
            Vector2 low = Vector2.positiveInfinity;
            Vector2 high = Vector2.negativeInfinity;
            for (int c = 0; c < count; c++)
            {
                Vector3 corner = points[sources[first + c]];
                var spot = new Vector2(Vector3.Dot(corner, across), Vector3.Dot(corner, along));
                low = Vector2.Min(low, spot);
                high = Vector2.Max(high, spot);
            }
            Vector2 span = high - low;
            float small = Mathf.Min(span.x, span.y);
            float large = Mathf.Max(span.x, span.y);
            Vector2 paint = tones[sources[first]];
            townFamilies.TryGetValue(paint, out Family family);
            Layer layer = road ? PickRoad(family, paint, small) : PickTown(family, shell, soft, flat, !flat && (normal.y < -0.12f || normal.y > 0.3f), normal.y > 0.25f && !flat, span.y, small, large);
            bool turned = span.y > span.x * 1.15f && (layer == Layer.Grain || layer == Layer.Painted || layer == Layer.Log || layer == Layer.Planks);
            int tone = 128;
            if (Rowed(layer)) tone = Mathf.RoundToInt(Mathf.Repeat(low.y, rowLength) / rowLength * 255f);
            else if (!road && Loose(layer) && family != Family.Other && family != Family.Cloth)
            {
                float area = doubled;
                if (count == 6) area = 0.5f * (area + Vector3.Cross(points[sources[first + 4]] - points[sources[first + 3]], points[sources[first + 5]] - points[sources[first + 3]]).magnitude);
                if (Mathf.Abs(area - span.x * span.y) < 0.12f * span.x * span.y) tone = layer == Layer.Painted ? Mathf.RoundToInt(114f + Mix(low.x, low.y, Vector3.Dot(origin, normal)) * 28f) : Mathf.RoundToInt(92f + Mix(low.x, low.y, Vector3.Dot(origin, normal)) * 72f);
            }
            int dirt = family == Family.Other || road ? 0 : shell ? 63 : 27;
            int angle = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(across.z, across.x), circle) / circle * turns) % turns;
            stroke.lean = (byte)(sbyte)(angle % 255 - 127);
            stroke.trait = (uint)layer | (uint)tone << 8 | (uint)((flat ? flatBit : 0) | (turned ? turnedBit : 0) | dirt << 2) << 16 | (uint)(angle / 255) << 24;
            return count;
        }

        static Vector3 Level(Vector3 a, Vector3 b, Vector3 c)
        {
            Vector3 best = Vector3.right;
            float square = 2f;
            Consider(a, b, c, ref best, ref square);
            Consider(b, c, a, ref best, ref square);
            Consider(c, a, b, ref best, ref square);
            if (Mathf.Abs(best.x) < Mathf.Abs(best.z) - 0.001f) best = new Vector3(best.z, 0f, -best.x);
            return best.x < 0f ? -best : best;
        }

        static void Consider(Vector3 corner, Vector3 next, Vector3 other, ref Vector3 best, ref float square)
        {
            Vector3 a = next - corner;
            Vector3 b = other - corner;
            a.y = b.y = 0f;
            if (a.sqrMagnitude < 1e-6f || b.sqrMagnitude < 1e-6f) return;
            a.Normalize();
            float lean = Mathf.Abs(Vector3.Dot(a, b.normalized));
            if (lean >= square) return;
            square = lean;
            best = a;
        }

        static bool Paired(Vector3[] points, Vector2[] tones, int[] sources, int first, int limit)
        {
            if (first + 5 >= limit || tones[sources[first]] != tones[sources[first + 3]]) return false;
            int shared = 0;
            for (int a = 0; a < 3; a++)
            {
                for (int b = 3; b < 6; b++) if ((points[sources[first + a]] - points[sources[first + b]]).sqrMagnitude < 1e-8f) shared++;
            }
            if (shared != 2) return false;
            Vector3 one = Vector3.Cross(points[sources[first + 1]] - points[sources[first]], points[sources[first + 2]] - points[sources[first]]);
            Vector3 two = Vector3.Cross(points[sources[first + 4]] - points[sources[first + 3]], points[sources[first + 5]] - points[sources[first + 3]]);
            float size = one.magnitude * two.magnitude;
            return size > 1e-12f && Vector3.Dot(one, two) > 0.9995f * size;
        }
    }
}
