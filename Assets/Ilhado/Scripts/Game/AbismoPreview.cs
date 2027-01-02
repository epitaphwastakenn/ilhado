using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static class AbismoPreview
    {
        const float blockSize = 20f;
        const float blockSpan = 34f;

        sealed class Part
        {
            public string name;
            public Vector3 pivot;
            public Vector3[] points;
            public Vector3[] normals;
            public Vector2[] uvs;
            public int[] triangles;
        }

        sealed class Block
        {
            public string kind;
            public string name;
            public byte layer;
            public readonly List<Vector3> points = new List<Vector3>();
            public readonly List<Vector3> normals = new List<Vector3>();
            public readonly List<Vector2> uvs = new List<Vector2>();
            public readonly List<int> triangles = new List<int>();
        }

        static readonly List<string> report = new List<string>();
        static Material drawn;
        static bool town;
        static GameObject rack;
        static readonly List<GameObject> retired = new List<GameObject>();

        public static IReadOnlyList<string> notes => report;

        public static void Boot()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-abismoPrevia");
            if (at < 0 || at + 1 >= args.Length) return;
            var owner = Object.FindAnyObjectByType<PoiGenerator>(FindObjectsInactive.Include);
            string[] folders = args[at + 1].Split(',');
            if (owner == null || !System.Array.TrueForAll(folders, Directory.Exists))
            {
                report.Add("FALHA prévia: pasta ou gerador ausente");
                return;
            }
            int only = System.Array.IndexOf(args, "-abismoSo");
            string[] wanted = only >= 0 && only + 1 < args.Length ? args[only + 1].Split(',') : null;
            town = !folders[0].TrimEnd('/', '\\').EndsWith("ABISMO");
            var shelf = new GameObject("Peças de prévia");
            shelf.SetActive(false);
            Object.DontDestroyOnLoad(shelf);
            var pieces = new List<GameObject>();
            var files = new Dictionary<string, string>();
            foreach (string place in folders) foreach (string file in Directory.GetFiles(place, "*.bytes")) files[Path.GetFileNameWithoutExtension(file)] = file;
            foreach (KeyValuePair<string, string> entry in files)
            {
                string id = entry.Key;
                string file = entry.Value;
                if (wanted != null && System.Array.IndexOf(wanted, id) < 0) continue;
                float began = Time.realtimeSinceStartup;
                List<Part> parts = Read(file);
                pieces.Add(Build(id, id, parts, owner, shelf.transform, false));
                if (AbismoLibrary.HasTwin(id) || parts.Exists(part => part.name.StartsWith("espelho"))) pieces.Add(Build(id, id + AbismoLibrary.mirrorSuffix, Mirror(parts), owner, shelf.transform, true));
                report.Add($"prévia {id} lida do disco em {Time.realtimeSinceStartup - began:0.0} s");
            }
            AbismoLibrary.Add(pieces);
        }

        internal static GameObject Load(string file, string id, bool twin, PoiGenerator owner)
        {
            if (rack == null)
            {
                rack = new GameObject("Peças trocadas");
                rack.SetActive(false);
                Object.DontDestroyOnLoad(rack);
            }
            town = Path.GetFileName(Path.GetDirectoryName(file)) != "ABISMO";
            string label = twin ? id + AbismoLibrary.mirrorSuffix : id;
            Transform old = rack.transform.Find(label);
            List<Part> parts = Read(file);
            GameObject piece = Build(id, label, twin ? Mirror(parts) : parts, owner, rack.transform, twin);
            AbismoLibrary.Add(new[] { piece });
            if (old != null)
            {
                old.name = "velha";
                retired.Add(old.gameObject);
            }
            return piece;
        }

        internal static void Sweep(System.Predicate<string> used)
        {
            for (int i = retired.Count - 1; i >= 0; i--)
            {
                GameObject old = retired[i];
                if (used(old.GetComponent<AbismoSet>().id)) continue;
                foreach (MeshFilter filter in old.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(filter.sharedMesh);
                foreach (MeshCollider solid in old.GetComponentsInChildren<MeshCollider>(true)) Object.Destroy(solid.sharedMesh);
                Object.Destroy(old);
                retired.RemoveAt(i);
            }
        }

        static List<Part> Read(string path)
        {
            var parts = new List<Part>();
            using (var reader = new BinaryReader(new MemoryStream(File.ReadAllBytes(path))))
            {
                reader.ReadBytes(8);
                int count = reader.ReadInt32();
                for (int i = 0; i < count; i++) parts.Add(ReadPart(reader));
            }
            return parts;
        }

        static Part ReadPart(BinaryReader reader)
        {
            var part = new Part { name = Words(reader) };
            Words(reader);
            part.pivot = Point(reader);
            int pointCount = reader.ReadInt32();
            int cornerCount = reader.ReadInt32();
            int colorCount = reader.ReadInt32();
            int boneCount = reader.ReadInt32();
            var colors = new Vector2[colorCount];
            for (int i = 0; i < colorCount; i++) colors[i] = Palette.Uv((Swatch)System.Enum.Parse(typeof(Swatch), Words(reader)));
            for (int i = 0; i < boneCount; i++) Words(reader);
            part.points = new Vector3[pointCount];
            part.normals = new Vector3[pointCount];
            part.uvs = new Vector2[pointCount];
            for (int i = 0; i < pointCount; i++)
            {
                part.points[i] = Point(reader);
                part.normals[i] = Point(reader);
                part.uvs[i] = colors[reader.ReadInt32()];
            }
            part.triangles = new int[cornerCount];
            for (int i = 0; i < cornerCount; i++) part.triangles[i] = reader.ReadInt32();
            for (int i = 0; i + 2 < cornerCount; i += 3)
            {
                int a = part.triangles[i], b = part.triangles[i + 1], c = part.triangles[i + 2];
                if (Vector3.Dot(Vector3.Cross(part.points[b] - part.points[a], part.points[c] - part.points[a]), part.normals[a] + part.normals[b] + part.normals[c]) >= 0f) continue;
                part.triangles[i + 1] = c;
                part.triangles[i + 2] = b;
            }
            return part;
        }

        static Vector3 Point(BinaryReader reader) => new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

        static string Words(BinaryReader reader) => Encoding.UTF8.GetString(reader.ReadBytes(reader.ReadInt32()));

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static GameObject Child(string name, Transform parent)
        {
            var child = new GameObject(name) { layer = Layers.world };
            child.transform.SetParent(parent, false);
            return child;
        }

        static List<Part> Mirror(List<Part> parts)
        {
            foreach (Part part in parts)
            {
                part.pivot.x = -part.pivot.x;
                for (int i = 0; i < part.points.Length; i++) part.points[i].x = -part.points[i].x;
                for (int i = 0; i < part.normals.Length; i++) part.normals[i].x = -part.normals[i].x;
                for (int t = 0; t < part.triangles.Length; t += 3) (part.triangles[t + 1], part.triangles[t + 2]) = (part.triangles[t + 2], part.triangles[t + 1]);
            }
            return parts;
        }

        static GameObject Build(string id, string label, List<Part> parts, PoiGenerator owner, Transform shelf, bool mirrored)
        {
            GameObject root = Child(label, shelf);
            var set = root.AddComponent<AbismoSet>();
            set.id = id;
            set.title = id;
            var spots = new Dictionary<string, List<AbismoSet.Spot>>();
            var blocks = new Dictionary<string, Block>();
            var named = new Dictionary<string, Part>();
            var shells = new List<string>();
            var earth = new List<MeshFilter>();
            var floors = new PieceFloors();
            GameObject solids = Child("Solidos", root.transform);
            Transform lamps = Child("Luzes", root.transform).transform;
            foreach (Part part in parts)
            {
                if (AbismoLibrary.Reversed(part.name, mirrored)) continue;
                string[] fields = part.name.Split(';');
                string kind = fields[0];
                if (part.triangles.Length > 0)
                {
                    floors.Add(kind, part.pivot, part.points, part.triangles, part.uvs);
                    if (kind == "relevo")
                    {
                        PieceFloors.Shape(set, part.pivot, part.points, part.triangles);
                        continue;
                    }
                    if (kind == "solido") Solid(solids, part);
                    else if (kind == "colisao") Child("Colisao", root.transform).AddComponent<MeshCollider>().sharedMesh = Whole(part);
                    else if (kind == "tampa" || kind == "mascara") Lid(root.transform, part, kind == "tampa");
                    else if (kind == "terra") earth.Add(Earth(root.transform, part, owner));
                    else
                    {
                        named[fields[1]] = part;
                        Sort(blocks, kind, fields[1], part);
                    }
                    foreach (Vector3 point in part.points) set.reach = Mathf.Max(set.reach, new Vector2(point.x + part.pivot.x, point.z + part.pivot.z).magnitude);
                    if (kind != "solido" && kind != "colisao" && kind != "tampa" && kind != "mascara" && !part.name.EndsWith(".longe")) set.triangles += part.triangles.Length / 3;
                    continue;
                }
                if (kind == "casca") shells.Add(fields[1]);
                if (fields.Length < 7) continue;
                var spot = new AbismoSet.Spot { kind = fields[1], position = part.pivot, yaw = Number(fields[2]), size = new Vector3(Number(fields[3]), Number(fields[4]), Number(fields[5])) };
                if (mirrored && kind != "luz") spot.yaw = -spot.yaw;
                if (kind == "luz")
                {
                    Lamp(lamps, spot);
                    continue;
                }
                if (!spots.TryGetValue(kind, out List<AbismoSet.Spot> list)) spots[kind] = list = new List<AbismoSet.Spot>();
                list.Add(spot);
            }
            foreach (string shell in shells) if (named.TryGetValue(shell, out Part part)) Child("Casca", root.transform).AddComponent<MeshCollider>().sharedMesh = Whole(part);
            Skins(set, root.transform, blocks, owner, mirrored);
            foreach (AbismoSet.Spot spin in Take(spots, "gira")) AbismoSpin.Attach(set, root.transform, spin, mirrored);
            set.earth = earth.ToArray();
            set.crates = Take(spots, "caixa");
            set.rooms = Take(spots, "sala");
            set.loots = Take(spots, "saque");
            set.tops = Take(spots, "mesa");
            set.posts = Take(spots, "posto");
            set.leaves = Take(spots, "folha");
            set.torches = Take(spots, "tocha");
            set.fires = Take(spots, "fogo");
            set.traders = Take(spots, "vendedor");
            set.papers = Take(spots, "papel");
            set.drafts = Take(spots, "corrente");
            set.banners = Take(spots, "mastro");
            set.pieces = Take(spots, "peca");
            set.pits = Take(spots, "cova");
            set.solids = Take(spots, "tronco");
            set.marks = Take(spots, "marca");
            set.hums = Take(spots, "som");
            set.views = Take(spots, "vista");
            set.vehicles = Take(spots, "veiculo");
            set.pockets = Take(spots, "seco");
            set.lifts = Take(spots, "elevador");
            set.movers = Take(spots, "movel");
            set.smokes = Take(spots, "fumaca");
            set.returns = Take(spots, "volta");
            set.falls = Take(spots, "queda");
            set.basins = Take(spots, "tanque");
            set.wheels = Take(spots, "roda");
            set.seats = Take(spots, "sitio");
            set.shores = Take(spots, "mar");
            set.gates = Take(spots, "portao");
            set.beats = Take(spots, "ronda");
            set.strips = AbismoSet.Both(AbismoSet.Both(AbismoSet.Both(Take(spots, "pista"), Take(spots, "farol")), Take(spots, "cinema")), PieceHooks.Mark(Take(spots, "gancho")));
            set.pumps = Take(spots, "bomba");
            set.areas = System.Array.ConvertAll(Take(spots, "area"), spot => new AbismoSet.Area { name = spot.kind.TrimEnd('*'), position = spot.position, yaw = spot.yaw, size = spot.size, open = spot.kind.EndsWith("*") });
            if (town) floors.Press(set);
            return root;
        }

        static AbismoSet.Spot[] Take(Dictionary<string, List<AbismoSet.Spot>> spots, string kind) => spots.TryGetValue(kind, out List<AbismoSet.Spot> list) ? list.ToArray() : new AbismoSet.Spot[0];

        static void Sort(Dictionary<string, Block> blocks, string kind, string tag, Part part)
        {
            int dot = tag.IndexOf('.');
            string name = dot < 0 ? tag : tag.Substring(0, dot);
            string layerName = dot < 0 ? string.Empty : tag.Substring(dot + 1);
            byte layer = AbismoSet.LayerOf(layerName);
            var bounds = new Bounds(part.points[0], Vector3.zero);
            foreach (Vector3 point in part.points) bounds.Encapsulate(point);
            bool split = layer != AbismoSet.nearLayer && layer != AbismoSet.farLayer && (bounds.size.x > blockSpan || bounds.size.z > blockSpan);
            var remap = new Dictionary<(Block, int), int>();
            for (int t = 0; t < part.triangles.Length; t += 3)
            {
                Vector3 center = (part.points[part.triangles[t]] + part.points[part.triangles[t + 1]] + part.points[part.triangles[t + 2]]) / 3f + part.pivot;
                string key = split ? $"{kind};{tag};{Mathf.RoundToInt(center.x / blockSize)};{Mathf.RoundToInt(center.z / blockSize)}" : kind + ";" + tag;
                if (!blocks.TryGetValue(key, out Block target)) blocks.Add(key, target = new Block { kind = kind, name = name, layer = layer });
                for (int c = 0; c < 3; c++)
                {
                    int source = part.triangles[t + c];
                    if (!remap.TryGetValue((target, source), out int index))
                    {
                        index = target.points.Count;
                        remap.Add((target, source), index);
                        target.points.Add(part.points[source] + part.pivot);
                        target.normals.Add(part.normals[source]);
                        target.uvs.Add(part.uvs[source]);
                    }
                    target.triangles.Add(index);
                }
            }
        }

        static void Skins(AbismoSet set, Transform root, Dictionary<string, Block> blocks, PoiGenerator owner, bool mirrored)
        {
            Material crystal = System.Array.Find(Resources.FindObjectsOfTypeAll<Material>(), material => material.name == "CristalDaZona");
            Shader ripples = Shader.Find("Ilhado/PieceWater");
            Material water = ripples != null ? new Material(ripples) : owner.material;
            var stained = new Material(owner.glassMaterial);
            stained.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.55f));
            Material matter = Matter();
            var skins = new List<AbismoSet.Skin>();
            foreach (KeyValuePair<string, Block> pair in blocks)
            {
                Block block = pair.Value;
                var mesh = new Mesh { name = pair.Key, indexFormat = block.points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                bool woven = matter != null && block.kind == "malha";
                var plans = new List<Vector2>();
                var traits = new List<Color32>();
                if (woven) AbismoMatter.Weave(block.points, block.normals, block.uvs, block.triangles, AbismoSet.Solid(block.layer), block.layer == AbismoSet.furnitureLayer, mirrored, plans, traits, town, block.name.StartsWith("chao"));
                if (block.points.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
                mesh.SetVertices(block.points);
                mesh.SetNormals(block.normals);
                mesh.SetUVs(0, block.uvs);
                mesh.SetTriangles(block.triangles, 0);
                if (woven) AbismoMatter.Paint(mesh, plans, traits);
                mesh.RecalculateBounds();
                GameObject host = Child(pair.Key, root);
                host.AddComponent<MeshFilter>().sharedMesh = mesh;
                var shown = host.AddComponent<MeshRenderer>();
                bool shining = block.kind == "brilho" || block.kind == "vidro" || block.kind == "vitral" || block.kind == "agua";
                shown.sharedMaterial = block.kind == "brilho" ? owner.glowMaterial : block.kind == "vidro" ? owner.glassMaterial : block.kind == "vitral" ? stained : block.kind == "agua" ? water : block.kind == "cristal" && crystal != null ? crystal : woven ? matter : owner.material;
                shown.shadowCastingMode = !shining && AbismoSet.Solid(block.layer) ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off;
                skins.Add(new AbismoSet.Skin { renderer = shown, layer = block.layer, block = block.name, room = mesh.bounds });
            }
            set.skins = skins.ToArray();
        }

        static Material Matter()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            Material matter = AbismoLibrary.instance != null ? AbismoLibrary.instance.matter : null;
            if (matter == null || System.Array.IndexOf(args, "-materiaVelha") >= 0) return null;
            int at = System.Array.IndexOf(args, "-materiaPasta");
            if (at < 0 || at + 1 >= args.Length || drawn != null) return drawn != null ? drawn : matter;
            drawn = new Material(matter);
            Tune(drawn, args[at + 1]);
            return drawn;
        }

        public static void Tune(Material skin, string folder)
        {
            string[] files = Directory.GetFiles(folder, "*.png");
            System.Array.Sort(files, string.CompareOrdinal);
            Texture2DArray sheets = null;
            for (int i = 0; i < files.Length; i++)
            {
                var sheet = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
                sheet.LoadImage(File.ReadAllBytes(files[i]));
                if (sheets == null) sheets = new Texture2DArray(sheet.width, sheet.height, files.Length, TextureFormat.RGBA32, true, true) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
                sheets.SetPixels32(sheet.GetPixels32(), i);
                Object.Destroy(sheet);
            }
            sheets.Apply(true, true);
            skin.SetTexture("_Detail", sheets);
            string tuning = Path.Combine(folder, "ajuste.txt");
            if (File.Exists(tuning)) foreach (string line in File.ReadAllLines(tuning))
            {
                string[] fields = line.Split(' ');
                if (fields.Length == 2) skin.SetFloat(fields[0], Number(fields[1]));
                else if (fields.Length == 4) skin.SetColor(fields[0], new Color(Number(fields[1]), Number(fields[2]), Number(fields[3])));
            }
        }

        static Mesh Whole(Part part)
        {
            var points = new Vector3[part.points.Length];
            for (int i = 0; i < points.Length; i++) points[i] = part.points[i] + part.pivot;
            var mesh = new Mesh { name = part.name, indexFormat = points.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetNormals(part.normals);
            mesh.SetUVs(0, part.uvs);
            mesh.SetTriangles(part.triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Lid(Transform root, Part part, bool shown)
        {
            MeshRenderer model = WaterFx.instance != null && WaterFx.instance.boatLid != null ? WaterFx.instance.boatLid.GetComponentInChildren<MeshRenderer>(true) : null;
            if (model == null) return;
            GameObject host = Child(part.name, root);
            Mesh mesh = Whole(part);
            host.AddComponent<MeshFilter>().sharedMesh = mesh;
            if (shown)
            {
                host.AddComponent<MeshRenderer>().sharedMaterial = model.sharedMaterial;
                return;
            }
            var hull = host.AddComponent<WaterHull>();
            hull.shape = mesh;
            hull.lid = model.sharedMaterial;
        }

        static MeshFilter Earth(Transform root, Part part, PoiGenerator owner)
        {
            GameObject host = Child(part.name, root);
            host.AddComponent<MeshRenderer>().sharedMaterial = owner.material;
            var filter = host.AddComponent<MeshFilter>();
            filter.sharedMesh = Whole(part);
            return filter;
        }

        static void Solid(GameObject host, Part part)
        {
            var bounds = new Bounds(part.points[0], Vector3.zero);
            foreach (Vector3 point in part.points) bounds.Encapsulate(point);
            int corners = 0;
            bool square = Mathf.Min(bounds.size.x, bounds.size.y, bounds.size.z) > 0.005f;
            for (int i = 0; i < part.points.Length && square; i++)
            {
                int corner = 0;
                for (int axis = 0; axis < 3; axis++)
                {
                    float up = bounds.max[axis] - part.points[i][axis];
                    if (up < 0.004f) corner |= 1 << axis;
                    else if (part.points[i][axis] - bounds.min[axis] > 0.004f) square = false;
                }
                corners |= 1 << corner;
            }
            if (square && corners == 255)
            {
                var box = host.AddComponent<BoxCollider>();
                box.center = bounds.center + part.pivot;
                box.size = bounds.size;
                return;
            }
            var body = host.AddComponent<MeshCollider>();
            body.convex = true;
            body.sharedMesh = Whole(part);
        }

        static void Lamp(Transform parent, AbismoSet.Spot spot)
        {
            GameObject host = Child("Luz " + spot.kind, parent);
            host.transform.localPosition = spot.position;
            var light = host.AddComponent<Light>();
            light.type = LightType.Point;
            if (!System.Enum.TryParse(spot.kind, out Swatch swatch)) swatch = Swatch.TorchGlow;
            light.color = Palette.ColorOf(swatch);
            light.range = Mathf.Max(1f, spot.size.x);
            light.intensity = spot.size.y > 0.05f ? spot.size.y : 3f;
            light.shadows = LightShadows.None;
            var lamp = host.AddComponent<PoiLamp>();
            lamp.nightOnly = false;
            lamp.lamp = light;
            lamp.flicker = Mathf.Clamp01(spot.yaw * 0.01f);
        }
    }
}
