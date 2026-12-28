using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AbismoMatter
    {
        enum Layer : byte { Plain, Ashlar, BigStone, Slab, Block, Plaster, Planks, Grain, Shingle, Rock, Concrete, Metal, Brick, Tile, Straw, Cloth }

        enum Family : byte { Other, Stone, DarkStone, Rock, Plaster, Wood, Roof, Straw, Concrete, Metal, Brick, Tile, Cloth, Vinyl }

        static readonly Dictionary<Vector2, Family> families = Families();

        static Dictionary<Vector2, Family> Families()
        {
            var table = new Dictionary<Vector2, Family>();
            void Add(Family family, string names)
            {
                foreach (string name in names.Split(' ')) if (System.Enum.TryParse(name, out Swatch swatch)) table[Palette.Uv(swatch)] = family;
            }
            Add(Family.Stone, "CastleStone CastleStoneLight StoneBlock StoneDust Scree Gravel Sandstone SandstoneDark PaleRock RockLight AdobeLight AdobeDark");
            Add(Family.DarkStone, "CastleStoneDark StoneBlockDark RockMid RockDark SlateRock BasaltLight Basalt BasaltDark MossRock CavernRockLight");
            Add(Family.Rock, "CavernRock CavernRockDark SlateDark CavernMossDark");
            Add(Family.Plaster, "PlasterWhite PlasterCream PlasterPink PlasterSky PlasterMint PlasterOchre PlasterPeach");
            Add(Family.Wood, "WoodLight WoodDark PlankLight PlankDark DeadWood TimberRed TimberRedDark LogLight BarkLight BarkDark RoofShingleDark RoofShingle");
            Add(Family.Roof, "CastleRoof CastleRoofDark RoofSlate RoofSlateDark RoofTile RoofTileDark RoofRed RoofBlue RoofGreen BossReserved05");
            Add(Family.Straw, "Hay HayDark DryBush Rope");
            Add(Family.Concrete, "Concrete ConcreteDark Asphalt");
            Add(Family.Metal, "MetalLight MetalDark MetalPlate MetalPlateDark SteelGrayLight SteelGrayDark HollowSteel HollowSteelDark Rust Brass BrassDark AgedGold AgedGoldDark");
            Add(Family.Brick, "Brick Clay");
            Add(Family.Tile, "LabWhite Marble");
            Add(Family.Vinyl, "FloorTile");
            Add(Family.Cloth, "CastleBanner CastleBannerDark Velvet Canvas Tarp ClothWhite ClothGray ClothBlack ClothRed ClothBlue ClothNavy ClothGreen ClothOlive ClothKhaki ClothBrown ClothYellow ClothPink ClothOrange");
            return table;
        }

        static float Mix(float a, float b, float c)
        {
            float value = Mathf.Sin(Mathf.Round(a * 50f) * 12.9898f + Mathf.Round(b * 50f) * 78.233f + Mathf.Round(c * 50f) * 37.719f) * 43758.547f;
            return value - Mathf.Floor(value);
        }

        static Layer Pick(Family family, bool shell, bool soft, bool flat, bool roof, float tall, float small, float large)
        {
            switch (family)
            {
                case Family.Vinyl when flat: return Layer.Plain;
                case Family.Vinyl:
                case Family.Stone:
                case Family.DarkStone:
                    if (!shell && (flat || soft || small < 0.45f || large < 1.9f) || (flat ? small < 0.45f : tall < 0.25f)) return Layer.Block;
                    return flat ? Layer.Slab : family == Family.DarkStone ? Layer.BigStone : Layer.Ashlar;
                case Family.Rock: return shell && large > 0.6f ? Layer.Rock : Layer.Block;
                case Family.Plaster: return Layer.Plaster;
                case Family.Wood: return shell && roof && small > 0.8f ? Layer.Shingle : small > 0.42f ? Layer.Planks : Layer.Grain;
                case Family.Roof: return soft ? Layer.Cloth : roof && small > 0.4f && large > 0.7f ? Layer.Shingle : Layer.Block;
                case Family.Straw: return Layer.Straw;
                case Family.Concrete: return shell && small > 0.6f ? Layer.Concrete : Layer.Block;
                case Family.Metal: return Layer.Metal;
                case Family.Brick: return large > 0.7f ? Layer.Brick : Layer.Block;
                case Family.Tile: return shell && !flat && small > 0.4f ? Layer.Tile : Layer.Plain;
                case Family.Cloth: return Layer.Cloth;
                default: return Layer.Plain;
            }
        }

        static bool Loose(Layer layer) => layer == Layer.Block || layer == Layer.Grain || layer == Layer.Cloth || layer == Layer.Plain;

        public static void Weave(List<Vector3> points, List<Vector3> normals, List<Vector2> uvs, List<int> triangles, bool shell, bool soft, bool mirrored, List<Vector2> plans, List<Color32> traits)
        {
            int sources = points.Count;
            var first = new int[sources];
            var keys = new List<(Vector3Int, byte, byte)>(sources);
            for (int i = 0; i < sources; i++)
            {
                first[i] = -1;
                plans.Add(Vector2.zero);
                traits.Add(new Color32(0, 128, 255, 255));
                keys.Add(default);
            }
            var twins = new Dictionary<(int, Vector3Int, byte, byte), int>();
            var corner = new Vector3[3];
            for (int t = 0; t < triangles.Count; t += 3)
            {
                for (int c = 0; c < 3; c++)
                {
                    corner[c] = points[triangles[t + c]];
                    if (mirrored) corner[c].x = -corner[c].x;
                }
                Vector3 normal = Vector3.Cross(corner[1] - corner[0], corner[2] - corner[0]);
                if (mirrored) normal = -normal;
                if (normal.sqrMagnitude < 1e-14f) continue;
                normal.Normalize();
                bool flat = Mathf.Abs(normal.y) > 0.95f;
                Vector3 across = flat ? Level(corner) : Vector3.Cross(Vector3.up, normal).normalized;
                Vector3 along = flat ? Vector3.Cross(across, Vector3.up) : Vector3.Cross(normal, across);
                Vector2 low = Vector2.positiveInfinity;
                Vector2 high = Vector2.negativeInfinity;
                for (int c = 0; c < 3; c++)
                {
                    var spot = new Vector2(Vector3.Dot(corner[c], across), Vector3.Dot(corner[c], along));
                    low = Vector2.Min(low, spot);
                    high = Vector2.Max(high, spot);
                }
                Vector2 span = high - low;
                families.TryGetValue(uvs[triangles[t]], out Family family);
                Layer layer = Pick(family, shell, soft, flat, normal.y > 0.25f && !flat, span.y, Mathf.Min(span.x, span.y), Mathf.Max(span.x, span.y));
                if (span.y > span.x * 1.15f && (layer == Layer.Grain || layer == Layer.Planks && !(flat && shell)))
                {
                    Vector3 held = across;
                    across = along;
                    along = -held;
                }
                float luck = Mix(low.x, low.y, Vector3.Dot(corner[0], normal));
                float area = Vector3.Cross(corner[1] - corner[0], corner[2] - corner[0]).magnitude;
                bool loose = Loose(layer);
                bool square = Mathf.Abs(area - span.x * span.y) < 0.12f * span.x * span.y;
                byte tone = (byte)(loose && square && family != Family.Other && family != Family.Cloth ? Mathf.RoundToInt(92f + luck * 72f) : 128);
                Vector2 shift = loose && square ? new Vector2(luck * 7f, luck * 131f % 4f) : Vector2.zero;
                var key = (Vector3Int.RoundToInt(across * 200f), (byte)layer, loose ? tone : (byte)0);
                for (int c = 0; c < 3; c++)
                {
                    int source = triangles[t + c];
                    int index = source;
                    if (first[source] < 0)
                    {
                        first[source] = source;
                        keys[source] = key;
                    }
                    else if (keys[source] != key && !twins.TryGetValue((source, key.Item1, key.Item2, key.Item3), out index))
                    {
                        index = points.Count;
                        twins.Add((source, key.Item1, key.Item2, key.Item3), index);
                        points.Add(points[source]);
                        normals.Add(normals[source]);
                        uvs.Add(uvs[source]);
                        plans.Add(default);
                        traits.Add(default);
                    }
                    else if (keys[source] == key) index = source;
                    plans[index] = new Vector2(Vector3.Dot(corner[c], across), Vector3.Dot(corner[c], along)) + shift;
                    traits[index] = new Color32((byte)layer, tone, (byte)(shell ? 255 : 110), 255);
                    triangles[t + c] = index;
                }
            }
        }

        static Vector3 Level(Vector3[] corner)
        {
            Vector3 best = Vector3.right;
            float square = 2f;
            for (int c = 0; c < 3; c++)
            {
                Vector3 a = corner[(c + 1) % 3] - corner[c];
                Vector3 b = corner[(c + 2) % 3] - corner[c];
                a.y = b.y = 0f;
                if (a.sqrMagnitude < 1e-6f || b.sqrMagnitude < 1e-6f) continue;
                float lean = Mathf.Abs(Vector3.Dot(a.normalized, b.normalized));
                if (lean >= square) continue;
                square = lean;
                best = a.normalized;
            }
            if (Mathf.Abs(best.x) < Mathf.Abs(best.z) - 0.001f) best = new Vector3(best.z, 0f, -best.x);
            return best.x < 0f ? -best : best;
        }

        public static void Paint(Mesh mesh, List<Vector2> plans, List<Color32> traits)
        {
            mesh.SetUVs(1, plans);
            mesh.SetColors(traits);
        }
    }
}
