using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static partial class AbismoMatter
    {
        enum Layer : byte { Plain, Ashlar, BigStone, Slab, Block, Plaster, Planks, Grain, Shingle, Rock, Concrete, Metal, Brick, Tile, Straw, Cloth, ClayTile, Slate, Asphalt, Sidewalk, Painted, Zinc, Adobe, Log, Snow }

        enum Family : byte { Other, Stone, DarkStone, Rock, Plaster, Wood, Roof, Straw, Concrete, Metal, Brick, Tile, Cloth, Vinyl, Adobe, Painted, ClayRoof, SlateRoof, WoodRoof, Asphalt, Log, Snow, Paper }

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

        const float stepRoom = 3f;

        static float Mix(float a, float b, float c)
        {
            float value = Mathf.Sin(Mathf.Round(a * 50f) * 12.9898f + Mathf.Round(b * 50f) * 78.233f + Mathf.Round(c * 50f) * 37.719f) * 43758.547f;
            return value - Mathf.Floor(value);
        }

        static Layer Pick(Family family, bool shell, bool soft, bool flat, bool vault, bool roof, float tall, float small, float large)
        {
            if (vault && (family == Family.Stone || family == Family.DarkStone || family == Family.Concrete || family == Family.Brick)) return Layer.Block;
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

        static bool Loose(Layer layer) => layer == Layer.Block || layer == Layer.Grain || layer == Layer.Cloth || layer == Layer.Plain || layer == Layer.Painted || layer == Layer.Log;

        public static void Weave(List<Vector3> points, List<Vector3> normals, List<Vector2> uvs, List<int> triangles, bool shell, bool soft, bool mirrored, List<Vector2> plans, List<Color32> traits, bool town = false, bool laid = false)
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
            var corner = new Vector3[6];
            Dictionary<int, List<Course>> floors = Survey(points, triangles, mirrored, out Dictionary<int, float> spread);
            var faces = new List<Face>();
            int count = 3;
            for (int t = 0; t < triangles.Count; t += count)
            {
                count = Paired(points, triangles, uvs, t) ? 6 : 3;
                for (int c = 0; c < count; c++)
                {
                    corner[c] = points[triangles[t + c]];
                    if (mirrored) corner[c].x = -corner[c].x;
                }
                Vector3 normal = Vector3.Cross(corner[1] - corner[0], corner[2] - corner[0]);
                if (mirrored) normal = -normal;
                if (normal.sqrMagnitude < 1e-14f) continue;
                normal.Normalize();
                bool flat = Mathf.Abs(normal.y) > 0.95f;
                bool step = flat && (!spread.TryGetValue(Storey(corner[0]), out float room) || room < stepRoom);
                Vector3 across = step ? Level(corner, out _) : flat ? Settle(floors, corner) : Vector3.Cross(Vector3.up, normal).normalized;
                Vector3 along = flat ? Vector3.Cross(across, Vector3.up) : Vector3.Cross(normal, across);
                Vector2 low = Vector2.positiveInfinity;
                Vector2 high = Vector2.negativeInfinity;
                for (int c = 0; c < count; c++)
                {
                    var spot = new Vector2(Vector3.Dot(corner[c], across), Vector3.Dot(corner[c], along));
                    low = Vector2.Min(low, spot);
                    high = Vector2.Max(high, spot);
                }
                Vector2 span = high - low;
                (town ? townFamilies : families).TryGetValue(uvs[triangles[t]], out Family family);
                bool vault = !flat && (normal.y < -0.12f || normal.y > 0.3f);
                bool roof = normal.y > 0.25f && !flat;
                float small = Mathf.Min(span.x, span.y);
                float large = Mathf.Max(span.x, span.y);
                Layer layer = town ? PickTown(family, shell, soft, flat, vault, roof, span.y, small, large) : Pick(family, shell, soft, flat, vault, roof, span.y, small, large);
                bool paved = laid && flat && family != Family.Other;
                if (paved)
                {
                    layer = Paving(family, layer);
                    across = family == Family.Wood ? Level(corner, out _) : Vector3.right;
                    along = Vector3.Cross(across, Vector3.up);
                }
                float area = Vector3.Cross(corner[1] - corner[0], corner[2] - corner[0]).magnitude;
                if (count == 6) area = 0.5f * (area + Vector3.Cross(corner[4] - corner[3], corner[5] - corner[3]).magnitude);
                var face = new Face { first = t, count = count, normal = normal, across = across, along = along, low = low, high = high, paint = uvs[triangles[t]], family = family, layer = layer, area = area, flat = flat, step = step, paved = paved, shift = new Vector2(Vector3.Dot(corner[0], normal), 0f) };
                if (!paved && span.y > span.x * 1.15f && (layer == Layer.Grain || layer == Layer.Painted || layer == Layer.Log || layer == Layer.Planks && !(flat && shell && !step))) Turn(ref face);
                faces.Add(face);
            }
            if (shell) UniteWalls(faces);
            UniteCurves(faces, points, triangles, mirrored);
            for (int f = 0; f < faces.Count; f++)
            {
                Face face = faces[f];
                int t = face.first;
                count = face.count;
                for (int c = 0; c < count; c++)
                {
                    corner[c] = points[triangles[t + c]];
                    if (mirrored) corner[c].x = -corner[c].x;
                }
                Vector3 normal = face.normal;
                Vector3 across = face.across;
                Vector3 along = face.along;
                Vector2 low = face.low;
                Vector2 span = face.high - face.low;
                Family family = face.family;
                Layer layer = face.layer;
                float luck = Mix(low.x, low.y, Vector3.Dot(corner[0], normal));
                float area = face.area;
                bool loose = Loose(layer) && !face.joined;
                bool square = Mathf.Abs(area - span.x * span.y) < 0.12f * span.x * span.y;
                byte tone = (byte)(!face.paved && loose && square && family != Family.Other && family != Family.Cloth ? Mathf.RoundToInt(92f + luck * 72f) : 128);
                Vector2 shift = Rowed(layer) ? new Vector2(0f, -low.y) : loose && square && !face.paved ? new Vector2(luck * 7f, luck * 131f % 4f) : face.joined ? face.shift : Vector2.zero;
                var key = (Vector3Int.RoundToInt(across * 200f), (byte)layer, loose ? tone : Rowed(layer) ? (byte)Mathf.RoundToInt(Mathf.Repeat(low.y, rowLength) * 400f) : (byte)0);
                if (face.joined && shift != Vector2.zero) key.Item1 += Vector3Int.RoundToInt(new Vector3(shift.x, shift.y, f) * 1000f);
                for (int c = 0; c < count; c++)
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
                    traits[index] = new Color32((byte)layer, tone, (byte)(town && family == Family.Other ? 0 : shell ? 255 : 110), 255);
                    triangles[t + c] = index;
                }
            }
        }

        static Layer Paving(Family family, Layer usual)
        {
            if (family == Family.Asphalt || family == Family.Snow || family == Family.Metal) return usual;
            return family == Family.Plaster || family == Family.Paper ? Layer.Plaster : family == Family.Wood ? Layer.Grain : Layer.Block;
        }

        static bool Paired(List<Vector3> points, List<int> triangles, List<Vector2> uvs, int t)
        {
            if (t + 5 >= triangles.Count || uvs[triangles[t]] != uvs[triangles[t + 3]]) return false;
            int shared = 0;
            for (int a = 0; a < 3; a++)
            {
                for (int b = 3; b < 6; b++)
                {
                    if ((points[triangles[t + a]] - points[triangles[t + b]]).sqrMagnitude < 1e-8f) shared++;
                }
            }
            if (shared != 2) return false;
            Vector3 first = Vector3.Cross(points[triangles[t + 1]] - points[triangles[t]], points[triangles[t + 2]] - points[triangles[t]]);
            Vector3 second = Vector3.Cross(points[triangles[t + 4]] - points[triangles[t + 3]], points[triangles[t + 5]] - points[triangles[t + 3]]);
            float size = first.magnitude * second.magnitude;
            return size > 1e-12f && Vector3.Dot(first, second) > 0.9995f * size;
        }

        struct Course
        {
            public int turn;
            public int count;
            public float area;
            public Vector3 across;
        }

        static int Turn(Vector3 across) => Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(across.z, across.x) * Mathf.Rad2Deg, 90f) / 2f) % 45;

        static int Storey(Vector3 point) => Mathf.RoundToInt(point.y * 20f);

        static Dictionary<int, List<Course>> Survey(List<Vector3> points, List<int> triangles, bool mirrored, out Dictionary<int, float> spread)
        {
            spread = new Dictionary<int, float>();
            var floors = new Dictionary<int, List<Course>>();
            var corner = new Vector3[3];
            for (int t = 0; t < triangles.Count; t += 3)
            {
                for (int c = 0; c < 3; c++)
                {
                    corner[c] = points[triangles[t + c]];
                    if (mirrored) corner[c].x = -corner[c].x;
                }
                Vector3 normal = Vector3.Cross(corner[1] - corner[0], corner[2] - corner[0]);
                float area = normal.magnitude;
                if (area < 0.02f || Mathf.Abs(normal.y) < 0.95f * area) continue;
                int storey = Storey(corner[0]);
                spread.TryGetValue(storey, out float before);
                spread[storey] = before + area * 0.5f;
                Vector3 across = Level(corner, out float lean);
                if (lean > 0.02f) continue;
                if (!floors.TryGetValue(storey, out List<Course> courses)) floors.Add(storey, courses = new List<Course>());
                int turn = Turn(across);
                int at = courses.FindIndex(course => course.turn == turn);
                if (at < 0) courses.Add(new Course { turn = turn, count = 1, area = area, across = across });
                else courses[at] = new Course { turn = turn, count = courses[at].count + 1, area = courses[at].area + area, across = courses[at].across };
            }
            return floors;
        }

        static Vector3 Settle(Dictionary<int, List<Course>> floors, Vector3[] corner)
        {
            Vector3 across = Level(corner, out float lean);
            if (!floors.TryGetValue(Storey(corner[0]), out List<Course> courses)) return Vector3.right;
            int turn = Turn(across);
            Course main = default;
            foreach (Course course in courses)
            {
                if (lean <= 0.02f && course.turn == turn && course.count > 1) return across;
                if (course.count > 1 && course.area > main.area) main = course;
            }
            return main.count > 1 ? main.across : Vector3.right;
        }

        static Vector3 Level(Vector3[] corner, out float square)
        {
            Vector3 best = Vector3.right;
            square = 2f;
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
            Compact(mesh, plans, traits);
        }

        internal struct Point
        {
            public Vector3 position;
            public uint normal;
            public Color32 trait;
            public uint paint;
            public Vector2 plan;
        }

        static readonly VertexAttributeDescriptor[] layout =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
            new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float16, 2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2)
        };

        const float placeGrain = 4096f;
        const float planGrain = 1024f;

        static Vector3 Snap(Vector3 point, float grain) => new Vector3(Mathf.Round(point.x * grain), Mathf.Round(point.y * grain), Mathf.Round(point.z * grain)) / grain;

        static uint Signed(float value) => (uint)(Mathf.RoundToInt(Mathf.Clamp(value, -1f, 1f) * 127f) & 0xff);

        static float Part(uint packed, int shift) => (sbyte)(byte)(packed >> shift) / 127f;

        public static bool IsCompact(Mesh mesh) => mesh.vertexBufferCount == 1 && mesh.GetVertexBufferStride(0) == 32 && mesh.GetVertexAttributeFormat(VertexAttribute.Normal) == VertexAttributeFormat.SNorm8 && mesh.HasVertexAttribute(VertexAttribute.TexCoord1);

        public static Mesh Merge(string name, CombineInstance[] parts, int count)
        {
            var points = new Point[count];
            int corners = 0;
            for (int i = 0; i < parts.Length; i++) corners += (int)parts[i].mesh.GetIndexCount(0);
            var triangles = new int[corners];
            int vertex = 0;
            int corner = 0;
            var low = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
            Vector3 high = -low;
            for (int p = 0; p < parts.Length; p++)
            {
                Matrix4x4 place = parts[p].transform;
                using (Mesh.MeshDataArray data = Mesh.AcquireReadOnlyMeshData(parts[p].mesh))
                {
                    Unity.Collections.NativeArray<Point> source = data[0].GetVertexData<Point>(0);
                    uint last = 0;
                    uint turned = 0;
                    for (int i = 0; i < source.Length; i++)
                    {
                        Point point = source[i];
                        if (i == 0 || point.normal != last)
                        {
                            last = point.normal;
                            Vector3 normal = place.MultiplyVector(new Vector3(Part(last, 0), Part(last, 8), Part(last, 16))).normalized;
                            turned = Signed(normal.x) | Signed(normal.y) << 8 | Signed(normal.z) << 16;
                        }
                        point.normal = turned;
                        point.position = place.MultiplyPoint3x4(point.position);
                        low = Vector3.Min(low, point.position);
                        high = Vector3.Max(high, point.position);
                        points[vertex + i] = point;
                    }
                    if (data[0].indexFormat == IndexFormat.UInt16)
                    {
                        Unity.Collections.NativeArray<ushort> order = data[0].GetIndexData<ushort>();
                        for (int i = 0; i < order.Length; i++) triangles[corner++] = vertex + order[i];
                    }
                    else
                    {
                        Unity.Collections.NativeArray<int> order = data[0].GetIndexData<int>();
                        for (int i = 0; i < order.Length; i++) triangles[corner++] = vertex + order[i];
                    }
                    vertex += source.Length;
                }
            }
            var bounds = new Bounds((low + high) * 0.5f, high - low);
            var mesh = new Mesh { name = name, indexFormat = count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertexBufferParams(count, layout);
            mesh.SetVertexBufferData(points, 0, 0, count);
            mesh.SetTriangles(triangles, 0, false);
            mesh.bounds = bounds;
            return mesh;
        }

        static void Compact(Mesh mesh, List<Vector2> plans, List<Color32> traits)
        {
            Vector3[] positions = mesh.vertices;
            Vector3[] normals = mesh.normals;
            Vector2[] uvs = mesh.uv;
            Bounds bounds = mesh.bounds;
            var points = new Point[positions.Length];
            for (int i = 0; i < points.Length; i++)
            {
                Vector3 normal = normals[i];
                points[i] = new Point { position = Snap(positions[i], placeGrain), normal = Signed(normal.x) | Signed(normal.y) << 8 | Signed(normal.z) << 16, trait = traits[i], paint = Mathf.FloatToHalf(uvs[i].x) | (uint)Mathf.FloatToHalf(uvs[i].y) << 16, plan = Snap(plans[i], planGrain) };
            }
            mesh.SetVertexBufferParams(points.Length, layout);
            mesh.SetVertexBufferData(points, 0, 0, points.Length);
            mesh.bounds = bounds;
        }
    }
}
