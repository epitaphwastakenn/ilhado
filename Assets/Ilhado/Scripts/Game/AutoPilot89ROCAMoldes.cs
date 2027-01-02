using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public sealed class AutoPilot89ROCAMoldes : MonoBehaviour
    {
        string folder;

        public static void Begin()
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, "-rocaMoldes");
            if (at < 0 || at + 1 >= args.Length) return;
            var holder = new GameObject("RocaMoldes");
            DontDestroyOnLoad(holder);
            holder.AddComponent<AutoPilot89ROCAMoldes>().folder = args[at + 1];
        }

        void Update()
        {
            SessionManager session = FindAnyObjectByType<SessionManager>();
            if (session == null || session.worldStatePrefab == null || Game.items == null) return;
            enabled = false;
            if (session.worldStatePrefab.GetComponent<FarmSystem>() == null) session.worldStatePrefab.AddComponent<FarmSystem>();
            Material paint = Game.items.Find("cenoura").material;
            if (FarmLibrary.instance == null) FarmLibrary.Lend(Library(paint));
            var list = Game.items.items.ToList();
            foreach (string file in Directory.GetFiles(folder, "*.bytes").OrderBy(name => name, StringComparer.Ordinal))
            {
                string id = Path.GetFileNameWithoutExtension(file);
                if (id.StartsWith("planta_") || id == "terra" || id == "corvo" || id == "coelho" || Game.items.Find(id) != null) continue;
                CropPlant plant = CropBook.Find(id);
                var item = ScriptableObject.CreateInstance<ItemDefinition>();
                item.name = item.id = item.displayName = id;
                item.category = plant != null && plant.eaten ? ItemCategory.Food : ItemCategory.Material;
                item.maxStack = Array.IndexOf(CropBook.tools, id) >= 0 ? 1 : 20;
                item.price = 10;
                item.food = plant != null ? plant.food : 0f;
                item.material = paint;
                item.mesh = Join(Read(file));
                item.icon = Game.items.Find("cenoura").icon;
                list.Add(item);
            }
            Game.items.items = list.ToArray();
            Game.items.Rebuild();
        }

        FarmLibrary Library(Material paint)
        {
            var library = ScriptableObject.CreateInstance<FarmLibrary>();
            library.plant = library.glow = library.frameGood = library.frameBad = paint;
            library.crops = new Mesh[CropBook.all.Count * CropBook.stages];
            library.glows = new Mesh[library.crops.Length];
            for (int i = 0; i < CropBook.all.Count; i++)
            {
                Dictionary<string, Mesh> parts = Read(folder + "/planta_" + CropBook.all[i].id + ".bytes");
                for (int s = 0; s < CropBook.stages; s++)
                {
                    if (parts.TryGetValue("e" + s, out Mesh body)) library.crops[i * CropBook.stages + s] = body;
                    if (parts.TryGetValue("g" + s, out Mesh glow)) library.glows[i * CropBook.stages + s] = glow;
                }
            }
            Dictionary<string, Mesh> soil = Read(folder + "/terra.bytes");
            library.soilDry = soil["seca"];
            library.soilWet = soil["molhada"];
            library.frame = soil["moldura"];
            library.crow = Pest("corvo", paint);
            library.rabbit = Pest("coelho", paint);
            return library;
        }

        GameObject Pest(string file, Material paint)
        {
            var root = new GameObject(file);
            DontDestroyOnLoad(root);
            root.transform.position = Vector3.down * 900f;
            foreach (KeyValuePair<string, Mesh> part in Read(folder + "/" + file + ".bytes"))
            {
                var piece = new GameObject(part.Key);
                piece.transform.SetParent(root.transform, false);
                piece.transform.localPosition = pivots[part.Value];
                piece.AddComponent<MeshFilter>().sharedMesh = part.Value;
                piece.AddComponent<MeshRenderer>().sharedMaterial = paint;
            }
            return root;
        }

        static readonly Dictionary<Mesh, Vector3> pivots = new Dictionary<Mesh, Vector3>();

        static Mesh Join(Dictionary<string, Mesh> parts)
        {
            var mesh = new Mesh();
            mesh.CombineMeshes(parts.Values.Select(part => new CombineInstance { mesh = part, transform = Matrix4x4.Translate(pivots[part]) }).ToArray(), true, true);
            return mesh;
        }

        static Dictionary<string, Mesh> Read(string path)
        {
            var parts = new Dictionary<string, Mesh>();
            using (var file = new BinaryReader(File.OpenRead(path)))
            {
                file.ReadInt32();
                file.ReadInt32();
                int count = file.ReadInt32();
                for (int p = 0; p < count; p++)
                {
                    string name = Text(file);
                    Text(file);
                    var pivot = new Vector3(file.ReadSingle(), file.ReadSingle(), file.ReadSingle());
                    int points = file.ReadInt32();
                    int corners = file.ReadInt32();
                    int colors = file.ReadInt32();
                    file.ReadInt32();
                    var tones = new Vector2[colors];
                    for (int c = 0; c < colors; c++) tones[c] = Palette.Uv((Swatch)Enum.Parse(typeof(Swatch), Text(file)));
                    var spots = new Vector3[points];
                    var normals = new Vector3[points];
                    var uvs = new Vector2[points];
                    for (int i = 0; i < points; i++)
                    {
                        spots[i] = new Vector3(file.ReadSingle(), file.ReadSingle(), file.ReadSingle());
                        normals[i] = new Vector3(file.ReadSingle(), file.ReadSingle(), file.ReadSingle());
                        uvs[i] = tones[file.ReadInt32()];
                    }
                    var order = new int[corners];
                    for (int i = 0; i < corners; i++) order[i] = file.ReadInt32();
                    for (int i = 0; i + 2 < corners; i += 3)
                    {
                        Vector3 face = Vector3.Cross(spots[order[i + 1]] - spots[order[i]], spots[order[i + 2]] - spots[order[i]]);
                        if (Vector3.Dot(face, normals[order[i]] + normals[order[i + 1]] + normals[order[i + 2]]) < 0f) (order[i + 1], order[i + 2]) = (order[i + 2], order[i + 1]);
                    }
                    var mesh = new Mesh { name = name, vertices = spots, normals = normals, uv = uvs, triangles = order };
                    mesh.RecalculateBounds();
                    pivots[mesh] = pivot;
                    parts[name] = mesh;
                }
            }
            return parts;
        }

        static string Text(BinaryReader file) => Encoding.UTF8.GetString(file.ReadBytes(file.ReadInt32()));
    }
}
