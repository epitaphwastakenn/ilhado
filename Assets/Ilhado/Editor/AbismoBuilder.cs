using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class AbismoBuilder
    {
        const string draftPath = AssetPaths.localPrefabs + "/Abismo/_Corrente.prefab";
        const string smokePath = AssetPaths.localPrefabs + "/Abismo/_Fumaca.prefab";
        static readonly Biome[] maps = { Biome.Cavern, Biome.Island, Biome.Tundra, Biome.Desert };
        static string modelFolder;
        static string meshFolder;
        static string prefabFolder;
        static bool town;
        static readonly List<string> stale = new List<string>();
        const float blockSize = 20f;
        const float blockSpan = 34f;
        static readonly HashSet<string> visible = new HashSet<string> { "malha", "brilho", "vidro", "vitral", "cristal", "terra", "agua" };

        struct BlockKey
        {
            public string kind;
            public string block;
            public byte layer;
            public int x;
            public int z;
        }

        sealed class Block
        {
            public readonly List<Vector3> points = new List<Vector3>();
            public readonly List<Vector3> normals = new List<Vector3>();
            public readonly List<Vector2> uvs = new List<Vector2>();
            public readonly List<int> triangles = new List<int>();
        }

        static string recipe;
        static bool reuse;
        static int kept;

        public static void Run()
        {
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            BuildKit.EnsureFolder(AssetPaths.localPrefabs + "/Abismo");
            Material matter = AbismoMatterBuilder.Build();
            GameObject draft = Draft();
            ParticleSystem smoke = Smoke();
            stale.Clear();
            kept = 0;
            recipe = Recipe();
            reuse = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-semCache") < 0;
            foreach (Biome map in maps) Shelve(map, AbismoLibrary.FolderFor(map), AbismoLibrary.PathFor(map), draft, smoke, matter);
            Shelve(Biome.Island, AbismoLibrary.seaFolder, AbismoLibrary.seaPath, draft, smoke, matter);
            if (stale.Count > 0) AssetDatabase.DeleteAssets(stale.ToArray(), new List<string>());
            AssetDatabase.SaveAssets();
            Debug.Log($"[Builder] Lugares aproveitados sem refazer: {kept}");
        }

        static void Shelve(Biome map, string folder, string name, GameObject draft, ParticleSystem smoke, Material matter)
        {
            modelFolder = folder;
            town = map != Biome.Cavern;
            string shelf = town ? name : "Abismo";
            meshFolder = AssetPaths.meshes + "/" + shelf;
            prefabFolder = AssetPaths.localPrefabs + "/" + shelf;
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(prefabFolder);
            var library = ScriptableObject.CreateInstance<AbismoLibrary>();
            library.name = name;
            library.draft = draft;
            library.smoke = smoke;
            library.matter = matter;
            var pieces = new List<GameObject>();
            string source = BlenderModel.folder + "/" + modelFolder;
            string[] files = Directory.Exists(source) ? Directory.GetFiles(source, "*.bytes") : new string[0];
            System.Array.Sort(files, string.CompareOrdinal);
            foreach (string file in files)
            {
                string id = Path.GetFileNameWithoutExtension(file);
                GameObject piece = Attempt(id, false);
                if (piece == null) continue;
                pieces.Add(piece);
                GameObject twin = Twinned(id) ? Attempt(id, true) : null;
                if (twin != null) pieces.Add(twin);
            }
            library.pieces = pieces.ToArray();
            BuildKit.SaveAsset(library, AssetPaths.root + "/Resources/" + library.name + ".asset");
            Debug.Log($"[Builder] Peças de {modelFolder}: {pieces.Count} de {files.Length} peças prontas.");
        }

        static bool Twinned(string id) => !town && AbismoLibrary.HasTwin(id);

        static GameObject Attempt(string id, bool mirrored)
        {
            try
            {
                string saved = mirrored ? id + AbismoLibrary.mirrorSuffix : id;
                string prefab = prefabFolder + "/" + saved + ".prefab";
                string record = "Library/PecasProntas/" + Path.GetFileName(prefabFolder) + "/" + saved + ".txt";
                string mark = Mark(BlenderModel.folder + "/" + modelFolder + "/" + id + ".bytes");
                if (reuse && File.Exists(record) && File.ReadAllText(record) == mark && File.Exists(prefab) && Directory.Exists(meshFolder + "/" + saved))
                {
                    var ready = AssetDatabase.LoadAssetAtPath<GameObject>(prefab);
                    if (ready != null)
                    {
                        kept++;
                        return ready;
                    }
                }
                if (File.Exists(record)) File.Delete(record);
                GameObject piece = BuildPiece(id, mirrored);
                Directory.CreateDirectory(Path.GetDirectoryName(record));
                if (piece != null) File.WriteAllText(record, mark);
                return piece;
            }
            catch (System.Exception error)
            {
                Debug.LogException(error);
                Debug.LogError("[Builder] Abismo: a peça " + id + " falhou e ficou de fora.");
                return null;
            }
        }

        static string Mark(string file)
        {
            using (var mixer = System.Security.Cryptography.MD5.Create()) return System.BitConverter.ToString(mixer.ComputeHash(File.ReadAllBytes(file))) + recipe;
        }

        static string Recipe()
        {
            string[] heads = { "Abismo", "Piece", "PoiAbismo", "Blender", "BuildKit", "AssetPaths", "Palette", "Swatch" };
            string[] scripts = Directory.GetFiles(AssetPaths.root, "*.cs", SearchOption.AllDirectories);
            System.Array.Sort(scripts, string.CompareOrdinal);
            using (var mixer = System.Security.Cryptography.MD5.Create())
            {
                foreach (string script in scripts)
                {
                    string title = Path.GetFileName(script);
                    if (!System.Array.Exists(heads, head => title.StartsWith(head))) continue;
                    byte[] text = File.ReadAllBytes(script);
                    mixer.TransformBlock(text, 0, text.Length, null, 0);
                }
                mixer.TransformFinalBlock(new byte[0], 0, 0);
                return System.BitConverter.ToString(mixer.Hash);
            }
        }

        static GameObject BuildPiece(string id, bool mirrored)
        {
            BlenderModel model = BlenderModel.Load(modelFolder + "/" + id);
            if (mirrored) Mirror(model);
            string saved = mirrored ? id + AbismoLibrary.mirrorSuffix : id;
            string folder = meshFolder + "/" + saved;
            BuildKit.EnsureFolder(folder);
            GameObject root = BuildKit.NewObject(saved, null, Layers.world);
            var set = root.AddComponent<AbismoSet>();
            set.id = id;
            set.title = id;
            var spots = new Dictionary<string, List<AbismoSet.Spot>>();
            var blocks = new Dictionary<BlockKey, Block>();
            var solids = new List<BlenderPart>();
            var shells = new HashSet<string>();
            var named = new Dictionary<string, BlenderPart>();
            var earth = new List<MeshFilter>();
            var floors = new PieceFloors();
            Transform lamps = BuildKit.NewObject("Luzes", root.transform).transform;
            foreach (BlenderPart part in model.parts)
            {
                if (AbismoLibrary.Reversed(part.name, mirrored)) continue;
                string[] fields = part.name.Split(';');
                string kind = fields[0];
                if (part.triangles.Length > 0)
                {
                    string tag = fields.Length > 1 ? fields[1] : string.Empty;
                    floors.Add(kind, part.pivot, part.points, part.triangles, part.uvs);
                    if (kind == "relevo")
                    {
                        PieceFloors.Shape(set, part.pivot, part.points, part.triangles);
                        continue;
                    }
                    if (kind == "solido") solids.Add(part);
                    else if (kind == "colisao") AddShell(root, part, folder, "Colisao_" + tag);
                    else if (kind == "tampa" || kind == "mascara") AddLid(root, part, folder, kind == "tampa", tag);
                    else if (visible.Contains(kind))
                    {
                        named[tag] = part;
                        if (kind == "terra") earth.Add(Earth(root, part, folder, tag));
                        else Sort(blocks, kind, tag, part);
                    }
                    else Debug.LogWarning($"[Builder] Abismo {id}: malha de tipo desconhecido \"{part.name}\" ignorada.");
                    set.triangles += kind == "solido" || kind == "colisao" || kind == "tampa" || kind == "mascara" || tag.EndsWith(".longe") ? 0 : part.triangles.Length / 3;
                    for (int i = 0; i < part.points.Length; i++)
                    {
                        Vector3 point = part.points[i] + part.pivot;
                        set.reach = Mathf.Max(set.reach, new Vector2(point.x, point.z).magnitude);
                    }
                    continue;
                }
                if (kind == "casca") shells.Add(fields[1]);
                if (kind == "titulo") set.title = fields[1];
                if (kind == "distrito" && fields[1].Length > 0) set.title = fields[1];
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
            foreach (string shell in shells)
            {
                if (named.TryGetValue(shell, out BlenderPart part)) AddShell(root, part, folder, "Casca_" + shell);
                else Debug.LogWarning($"[Builder] Abismo {id}: casca sem malha \"{shell}\".");
            }
            AddSolids(root, solids, folder);
            AddBlocks(set, root.transform, blocks, folder, mirrored);
            foreach (AbismoSet.Spot spin in Take(spots, "gira")) if (AbismoSpin.Attach(set, root.transform, spin, mirrored) == 0) Debug.LogWarning($"[Builder] Abismo {id}: giro sem bloco \"{spin.kind}\".");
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
            set.label = saved;
            if (town) floors.Press(set);
            set.areas = System.Array.ConvertAll(Take(spots, "area"), spot => new AbismoSet.Area { name = spot.kind.TrimEnd('*'), position = spot.position, yaw = spot.yaw, size = spot.size, open = spot.kind.EndsWith("*") });
            Take(spots, "distrito");
            Take(spots, "espelho");
            foreach (string kind in spots.Keys) Debug.LogWarning($"[Builder] Abismo {id}: marcador desconhecido \"{kind}\" ({spots[kind].Count}).");
            Check(id, set);
            Debug.Log($"[Builder] Abismo {id}: {set.triangles} triângulos em {set.skins.Length} blocos, {solids.Count} sólidos, alcance {set.reach:0.0} m, {set.crates.Length} caixas, {set.rooms.Length} salas, {set.loots.Length} saques, {set.posts.Length} postos, {set.leaves.Length} portas, {set.torches.Length} tochas, {set.pieces.Length} peças dentro.");
            return BuildKit.SavePrefab(root, prefabFolder + "/" + saved + ".prefab");
        }

        static void Mirror(BlenderModel model)
        {
            foreach (BlenderPart part in model.parts)
            {
                part.pivot.x = -part.pivot.x;
                for (int i = 0; i < part.points.Length; i++) part.points[i].x = -part.points[i].x;
                for (int i = 0; i < part.normals.Length; i++) part.normals[i].x = -part.normals[i].x;
                for (int t = 0; t < part.triangles.Length; t += 3) (part.triangles[t + 1], part.triangles[t + 2]) = (part.triangles[t + 2], part.triangles[t + 1]);
            }
        }

        static void Check(string id, AbismoSet set)
        {
            foreach (AbismoSet.Spot room in set.rooms) if (!System.Enum.TryParse(room.kind, out LootTag _)) Debug.LogWarning($"[Builder] Abismo {id}: sala com etiqueta desconhecida \"{room.kind}\".");
            foreach (AbismoSet.Spot loot in set.loots) if (!System.Enum.TryParse(loot.kind, out LootTag _)) Debug.LogWarning($"[Builder] Abismo {id}: saque com etiqueta desconhecida \"{loot.kind}\".");
            foreach (AbismoSet.Spot hum in set.hums) if (!System.Enum.TryParse(hum.kind, out SfxId _)) Debug.LogWarning($"[Builder] Abismo {id}: som desconhecido \"{hum.kind}\".");
            foreach (AbismoSet.Spot crate in set.crates) if (PoiAbismo.TableOf(crate.kind) == null) Debug.LogWarning($"[Builder] Abismo {id}: caixa de tipo desconhecido \"{crate.kind}\".");
        }

        static void Sort(Dictionary<BlockKey, Block> blocks, string kind, string tag, BlenderPart part)
        {
            int dot = tag.IndexOf('.');
            string block = dot < 0 ? tag : tag.Substring(0, dot);
            string layerName = dot < 0 ? string.Empty : tag.Substring(dot + 1);
            byte layer = AbismoSet.LayerOf(layerName);
            Vector3 low = part.points[0];
            Vector3 high = low;
            foreach (Vector3 point in part.points)
            {
                low = Vector3.Min(low, point);
                high = Vector3.Max(high, point);
            }
            bool split = layer != AbismoSet.nearLayer && layer != AbismoSet.farLayer && (high.x - low.x > blockSpan || high.z - low.z > blockSpan);
            var remap = new Dictionary<(BlockKey, int), int>();
            for (int t = 0; t < part.triangles.Length; t += 3)
            {
                Vector3 center = (part.points[part.triangles[t]] + part.points[part.triangles[t + 1]] + part.points[part.triangles[t + 2]]) / 3f + part.pivot;
                var key = new BlockKey { kind = kind, block = block, layer = layer, x = split ? Mathf.RoundToInt(center.x / blockSize) : 0, z = split ? Mathf.RoundToInt(center.z / blockSize) : 0 };
                if (!blocks.TryGetValue(key, out Block target)) blocks.Add(key, target = new Block());
                for (int c = 0; c < 3; c++)
                {
                    int source = part.triangles[t + c];
                    if (!remap.TryGetValue((key, source), out int index))
                    {
                        index = target.points.Count;
                        remap.Add((key, source), index);
                        target.points.Add(part.points[source] + part.pivot);
                        target.normals.Add(part.normals[source]);
                        target.uvs.Add(part.uvs[source]);
                    }
                    target.triangles.Add(index);
                }
            }
        }

        static void AddBlocks(AbismoSet set, Transform root, Dictionary<BlockKey, Block> blocks, string folder, bool mirrored)
        {
            Material lit = AbismoMatterBuilder.Load();
            var glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            var pane = BuildKit.Load<Material>(AssetPaths.paletteGlassMaterial);
            var crystal = AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.materials + "/CristalDaZona.mat");
            Material stained = Stained(pane);
            Material water = PieceWater();
            var skins = new List<AbismoSet.Skin>();
            var woven = new List<Mesh>();
            var filters = new List<MeshFilter>();
            foreach (KeyValuePair<BlockKey, Block> pair in blocks)
            {
                BlockKey key = pair.Key;
                Block block = pair.Value;
                string name = $"{key.kind}_{key.block}{(key.layer == AbismoSet.detailLayer ? "_detalhe" : key.layer == AbismoSet.furnitureLayer ? "_moveis" : key.layer == AbismoSet.flameLayer ? "_chama" : key.layer == AbismoSet.duskLayer ? "_noite" : key.layer == AbismoSet.nearLayer ? "_perto" : key.layer == AbismoSet.farLayer ? "_longe" : string.Empty)}{(key.x != 0 || key.z != 0 ? $"_{key.x}_{key.z}" : string.Empty)}";
                var mesh = new Mesh { name = name, indexFormat = block.points.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                bool cloth = key.kind == "malha";
                var plans = new List<Vector2>();
                var traits = new List<Color32>();
                if (cloth) AbismoMatter.Weave(block.points, block.normals, block.uvs, block.triangles, AbismoSet.Solid(key.layer), key.layer == AbismoSet.furnitureLayer, mirrored, plans, traits, town, key.block.StartsWith("chao"));
                if (block.points.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
                mesh.SetVertices(block.points);
                mesh.SetNormals(block.normals);
                mesh.SetUVs(0, block.uvs);
                mesh.SetTriangles(block.triangles, 0);
                mesh.RecalculateBounds();
                Mesh saved = mesh;
                if (cloth) AbismoMatter.Paint(mesh, plans, traits);
                else saved = BuildKit.SaveMesh(mesh, folder + "/" + name + ".asset");
                Bounds room = saved.bounds;
                bool shining = key.kind == "brilho" || key.kind == "vidro" || key.kind == "vitral" || key.kind == "agua";
                bool casts = !shining && AbismoSet.Solid(key.layer);
                Material skin = key.kind == "brilho" ? glow : key.kind == "vidro" ? pane : key.kind == "vitral" ? stained : key.kind == "agua" ? water : key.kind == "cristal" && crystal != null ? crystal : lit;
                MeshRenderer shown = BuildKit.AddMesh(BuildKit.NewObject(name, root, Layers.world), saved, skin, casts);
                if (casts) shown.shadowCastingMode = ShadowCastingMode.TwoSided;
                skins.Add(new AbismoSet.Skin { renderer = shown, layer = key.layer, block = key.block, room = room });
                if (!cloth) continue;
                woven.Add(mesh);
                filters.Add(shown.GetComponent<MeshFilter>());
                filters[filters.Count - 1].sharedMesh = null;
                string old = folder + "/" + name + ".asset";
                if (File.Exists(old)) stale.Add(old);
            }
            set.skins = skins.ToArray();
            if (woven.Count == 0) return;
            string path = folder + "/Malhas.bytes";
            byte[] packed = AbismoMatter.Pack(woven, mirrored);
            if (!File.Exists(path) || !System.Linq.Enumerable.SequenceEqual(File.ReadAllBytes(path), packed)) File.WriteAllBytes(path, packed);
            AssetDatabase.ImportAsset(path);
            set.weave = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
            set.woven = filters.ToArray();
            foreach (Mesh mesh in woven) Object.DestroyImmediate(mesh);
        }

        static Material Stained(Material pane)
        {
            var material = new Material(pane) { name = "VitralAbismo" };
            material.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.55f));
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/VitralAbismo.mat");
        }

        static Material PieceWater()
        {
            var material = new Material(Shader.Find("Ilhado/PieceWater")) { name = "AguaDaPeca" };
            return BuildKit.SaveAsset(material, AssetPaths.materials + "/AguaDaPeca.mat");
        }

        static MeshFilter Earth(GameObject root, BlenderPart part, string folder, string tag)
        {
            GameObject piece = BuildKit.NewObject("terra " + tag, root.transform, Layers.world);
            piece.transform.localPosition = part.pivot;
            BuildKit.AddMesh(piece, BuildKit.SaveMesh(part.ToMesh("terra_" + tag), folder + "/terra_" + tag + ".asset"), BuildKit.Load<Material>(AssetPaths.paletteLitMaterial), true);
            return piece.GetComponent<MeshFilter>();
        }

        static void AddShell(GameObject root, BlenderPart part, string folder, string name)
        {
            var points = new Vector3[part.points.Length];
            for (int i = 0; i < points.Length; i++) points[i] = part.points[i] + part.pivot;
            var mesh = new Mesh { name = name, indexFormat = points.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetTriangles(part.triangles, 0);
            mesh.RecalculateBounds();
            GameObject host = BuildKit.NewObject(name, root.transform, Layers.world);
            host.AddComponent<MeshCollider>().sharedMesh = BuildKit.SaveMesh(mesh, folder + "/" + name + ".asset");
        }

        static void AddLid(GameObject root, BlenderPart part, string folder, bool shown, string tag)
        {
            string name = (shown ? "Tampa_" : "Mascara_") + tag;
            var points = new Vector3[part.points.Length];
            for (int i = 0; i < points.Length; i++) points[i] = part.points[i] + part.pivot;
            var mesh = new Mesh { name = name, indexFormat = points.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(points);
            mesh.SetTriangles(part.triangles, 0);
            mesh.RecalculateBounds();
            Mesh saved = BuildKit.SaveMesh(mesh, folder + "/" + name + ".asset");
            GameObject host = BuildKit.NewObject(name, root.transform, Layers.world);
            Material lid = WaterVfx.LidMaterial();
            if (shown)
            {
                BuildKit.AddMesh(host, saved, lid, false);
                return;
            }
            var hull = host.AddComponent<WaterHull>();
            hull.shape = saved;
            hull.lid = lid;
        }

        static void AddSolids(GameObject root, List<BlenderPart> parts, string folder)
        {
            if (parts.Count == 0) return;
            GameObject host = BuildKit.NewObject("Solidos", root.transform, Layers.world);
            string path = folder + "/Solidos.asset";
            if (AssetDatabase.LoadMainAssetAtPath(path) != null) AssetDatabase.DeleteAsset(path);
            bool created = false;
            foreach (BlenderPart part in parts)
            {
                if (IsBox(part, out Vector3 center, out Vector3 size))
                {
                    var box = host.AddComponent<BoxCollider>();
                    box.center = center;
                    box.size = size;
                    continue;
                }
                var points = new Vector3[part.points.Length];
                for (int i = 0; i < points.Length; i++) points[i] = part.points[i] + part.pivot;
                var mesh = new Mesh { name = "Solido" };
                mesh.SetVertices(points);
                mesh.SetTriangles(part.triangles, 0);
                mesh.RecalculateBounds();
                if (created) AssetDatabase.AddObjectToAsset(mesh, path);
                else AssetDatabase.CreateAsset(mesh, path);
                created = true;
                var body = host.AddComponent<MeshCollider>();
                body.convex = true;
                body.sharedMesh = mesh;
            }
        }

        static bool IsBox(BlenderPart part, out Vector3 center, out Vector3 size)
        {
            center = Vector3.zero;
            size = Vector3.zero;
            if (part.points.Length == 0) return false;
            Vector3 low = part.points[0];
            Vector3 high = low;
            foreach (Vector3 point in part.points)
            {
                low = Vector3.Min(low, point);
                high = Vector3.Max(high, point);
            }
            size = high - low;
            if (size.x < 0.005f || size.y < 0.005f || size.z < 0.005f) return false;
            int corners = 0;
            foreach (Vector3 point in part.points)
            {
                for (int axis = 0; axis < 3; axis++)
                {
                    if (Mathf.Abs(point[axis] - low[axis]) > 0.004f && Mathf.Abs(point[axis] - high[axis]) > 0.004f) return false;
                }
                int corner = 0;
                for (int axis = 0; axis < 3; axis++) if (Mathf.Abs(point[axis] - high[axis]) < 0.004f) corner |= 1 << axis;
                corners |= 1 << corner;
            }
            center = (low + high) * 0.5f + part.pivot;
            return corners == 255;
        }

        static void Lamp(Transform parent, AbismoSet.Spot spot)
        {
            GameObject host = BuildKit.NewObject("Luz " + spot.kind, parent);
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

        static ParticleSystem Smoke()
        {
            GameObject root = BuildKit.NewObject("Fumaca");
            Material drift = AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.materials + "/Fx/FxSmokeDrift.mat");
            FxParticles.Add(root.transform, new FxSpec { name = "Baforadas", kind = FxKind.Volume, material = drift != null ? drift : BuildKit.Load<Material>(AssetPaths.particleMaterial), loop = true, limit = 260, duration = 5f, life = new Vector2(4f, 6f), size = new Vector2(0.8f, 1.2f), turn = new Vector2(0f, 360f), mirror = true, spin = new Vector2(-12f, 12f), framePower = 0.9f, startFrame = new Vector2(0.1f, 0.3f), frameSpan = 0.6f, fade = FxParticles.Alpha((0f, 0f), (0.12f, 1f), (0.55f, 0.6f), (1f, 0f)), grow = FxParticles.Curve((0f, 0.55f), (0.35f, 1.5f), (1f, 3.1f)), noise = 0.16f, noiseScale = 0.3f, noiseSpeed = 0.2f, fireLight = 0.5f, maxSize = 1.2f });
            return BuildKit.SavePrefab(root, smokePath).GetComponentInChildren<ParticleSystem>(true);
        }

        static GameObject Draft()
        {
            GameObject root = BuildKit.NewObject("Corrente");
            root.AddComponent<CavernUpdraft>();
            GameObject host = BuildKit.NewObject("Lume", root.transform);
            var system = host.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.loop = true;
            main.playOnAwake = false;
            main.prewarm = true;
            main.duration = 6f;
            main.startLifetime = 4f;
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.2f);
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(Swatch.LumeWhite), (Color)Palette.ColorOf(Swatch.LumeCyan));
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 220;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 46f;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            shape.radius = 4f;
            shape.radiusThickness = 1f;
            ParticleSystem.VelocityOverLifetimeModule rise = system.velocityOverLifetime;
            rise.enabled = true;
            rise.space = ParticleSystemSimulationSpace.World;
            rise.x = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
            rise.z = new ParticleSystem.MinMaxCurve(-0.3f, 0.3f);
            rise.y = new ParticleSystem.MinMaxCurve(CavernUpdraft.speed * 0.6f, CavernUpdraft.speed);
            rise.orbitalX = new ParticleSystem.MinMaxCurve(0f, 0f);
            rise.orbitalY = new ParticleSystem.MinMaxCurve(0.35f, 0.8f);
            rise.orbitalZ = new ParticleSystem.MinMaxCurve(0f, 0f);
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.12f, 1f), new Keyframe(0.75f, 0.8f), new Keyframe(1f, 0f)));
            var renderer = host.GetComponent<ParticleSystemRenderer>();
            Material spark = AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.materials + "/Fx/FxEmberHot.mat");
            renderer.sharedMaterial = spark != null ? spark : BuildKit.Load<Material>(AssetPaths.particleMaterial);
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.velocityScale = 0.06f;
            renderer.lengthScale = 1.4f;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return BuildKit.SavePrefab(root, draftPath);
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static AbismoSet.Spot[] Take(Dictionary<string, List<AbismoSet.Spot>> spots, string kind)
        {
            if (!spots.TryGetValue(kind, out List<AbismoSet.Spot> list)) return new AbismoSet.Spot[0];
            spots.Remove(kind);
            return list.ToArray();
        }
    }
}
