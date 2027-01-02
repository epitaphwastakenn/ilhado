using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoiFlora
    {
        sealed class Sprout
        {
            public Vector3[] points;
            public Vector3[] normals;
            public Vector2[] paints;
            public int[] order;
            public Bounds bounds;
        }

        const float farCull = 0.006f;

        static readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>();
        static readonly Dictionary<string, Mesh> distant = new Dictionary<string, Mesh>();
        static readonly Dictionary<string, Sprout> sprouts = new Dictionary<string, Sprout>();
        static MapDefinition known;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            prefabs.Clear();
            distant.Clear();
            sprouts.Clear();
            known = null;
        }

        static void Learn(PoiBuild b)
        {
            MapDefinition map = b.owner != null ? b.owner.plannedMap : null;
            if (map == known) return;
            ResetStatics();
            known = map;
            if (map == null || map.scatter == null) return;
            foreach (ScatterRule rule in map.scatter)
            {
                if (rule == null) continue;
                if (rule.prefab != null) prefabs[rule.prefab.name] = rule.prefab;
                if (rule.variants == null) continue;
                foreach (ScatterVariant variant in rule.variants)
                {
                    if (variant == null || variant.prefab == null) continue;
                    prefabs[variant.prefab.name] = variant.prefab;
                    if (variant.farMesh != null) distant[variant.prefab.name] = variant.farMesh;
                }
            }
        }

        public static bool Has(PoiBuild b, string name)
        {
            Learn(b);
            return prefabs.ContainsKey(name);
        }

        public static bool Tree(PoiBuild b, Vector3 foot, string name, float reach, float tallest, int seed)
        {
            Learn(b);
            if (!prefabs.TryGetValue(name, out GameObject prefab)) return false;
            var near = prefab.GetComponent<MeshFilter>();
            var group = prefab.GetComponent<LODGroup>();
            if (near == null || near.sharedMesh == null || group == null) return false;
            Bounds bounds = near.sharedMesh.bounds;
            float scale = Mathf.Min(reach / Mathf.Max(0.1f, Mathf.Max(bounds.extents.x, bounds.extents.z)), tallest / Mathf.Max(0.1f, bounds.max.y));
            var holder = new GameObject(name);
            holder.layer = Layers.world;
            holder.transform.SetParent(b.root, false);
            holder.transform.SetPositionAndRotation(b.World(foot) + Vector3.down * 0.06f, Quaternion.Euler(0f, PoiGoods.Pick(seed, 77) * 360f, 0f));
            holder.transform.localScale = Vector3.one * scale;
            LOD[] source = group.GetLODs();
            var levels = new List<LOD>();
            for (int i = 0; i < source.Length; i++)
            {
                if (source[i].renderers.Length == 0 || !(source[i].renderers[0] is MeshRenderer renderer)) continue;
                levels.Add(new LOD(source[i].screenRelativeTransitionHeight, new Renderer[] { Copy(holder.transform, renderer.GetComponent<MeshFilter>().sharedMesh, renderer.sharedMaterials, ShadowCastingMode.On) }));
            }
            if (levels.Count > 0 && distant.TryGetValue(name, out Mesh far)) levels.Add(new LOD(farCull, new Renderer[] { Copy(holder.transform, far, near.GetComponent<MeshRenderer>().sharedMaterials, ShadowCastingMode.Off) }));
            var lods = holder.AddComponent<LODGroup>();
            lods.localReferencePoint = group.localReferencePoint;
            lods.size = group.size;
            lods.SetLODs(levels.ToArray());
            VistaFade.Soften(lods);
            return true;
        }

        static Renderer Copy(Transform parent, Mesh mesh, Material[] materials, ShadowCastingMode shadows)
        {
            var level = new GameObject(mesh.name);
            level.layer = Layers.world;
            level.transform.SetParent(parent, false);
            level.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = level.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            renderer.shadowCastingMode = shadows;
            return renderer;
        }

        static Sprout Find(PoiBuild b, string name, bool light)
        {
            Learn(b);
            string key = light ? name + "#" : name;
            if (sprouts.TryGetValue(key, out Sprout sprout)) return sprout;
            if (prefabs.TryGetValue(name, out GameObject prefab))
            {
                var filter = prefab.GetComponentInChildren<MeshFilter>(true);
                var group = prefab.GetComponent<LODGroup>();
                if (light && group != null && group.GetLODs().Length > 1 && group.GetLODs()[1].renderers.Length > 0) filter = group.GetLODs()[1].renderers[0].GetComponent<MeshFilter>();
                Mesh mesh = filter != null ? filter.sharedMesh : null;
                if (mesh != null && mesh.isReadable) sprout = new Sprout { points = mesh.vertices, normals = mesh.normals, paints = Paints(mesh), order = mesh.triangles, bounds = mesh.bounds };
            }
            sprouts[key] = sprout;
            return sprout;
        }

        static Vector2[] Paints(Mesh mesh)
        {
            Vector2[] paints = mesh.uv;
            var coats = new List<Vector4>();
            mesh.GetUVs(1, coats);
            for (int i = 0; coats.Count == paints.Length && i + 2 < paints.Length; i += 3)
            {
                if ((coats[i].z + coats[i + 1].z + coats[i + 2].z) / 3f < 2.5f) continue;
                for (int k = 0; k < 3; k++) paints[i + k] = new Vector2(coats[i].x, coats[i].y);
            }
            return paints;
        }

        public static bool Plant(
            ItemFrame f,
            string name,
            Vector3 foot,
            float yaw,
            float scale,
            float stretch,
            bool light)
        {
            Sprout sprout = Find(f.b, name, light);
            if (sprout == null) return false;
            MeshKit kit = f.b.kit;
            int start = kit.triangleCount;
            Matrix4x4 local = Matrix4x4.TRS(foot, Quaternion.Euler(0f, yaw, 0f), new Vector3(scale, scale * stretch, scale));
            kit.Append(sprout.points, sprout.normals, sprout.paints, sprout.order, Matrix4x4.TRS(f.origin, f.rotation, Vector3.one) * local, Vector3.zero, Vector3.zero);
            if (f.b.noting) f.b.NoteRange(start, PartShape.Box, f.At(local.MultiplyPoint3x4(sprout.bounds.center)), f.rotation * local.rotation, Vector3.Scale(sprout.bounds.extents, local.lossyScale), Swatch.LeafMid);
            return true;
        }

        public static void Flower(ItemFrame f, Vector3 foot, float height, float radius, Swatch bloom, int seed)
        {
            float turn = PoiGoods.Pick(seed, 5) * 6.28f;
            Vector3 head = foot + new Vector3(Mathf.Cos(turn) * 0.04f, height, Mathf.Sin(turn) * 0.04f);
            Vector3 lean = (head - foot).normalized;
            f.Leg(foot, head, new Vector2(0.014f, 0.014f), new Vector2(0.01f, 0.01f), Swatch.LeafDark, PoiShapes.capNone);
            MeshKit kit = f.b.kit;
            for (int i = 0; i < 2; i++)
            {
                float angle = turn + i * 3f;
                Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Petal(f, foot + Vector3.up * (height * 0.16f), outward * 0.07f + Vector3.up * 0.05f, outward * 0.15f + Vector3.up * 0.02f, 0.028f, Swatch.LeafMid, Swatch.LeafDark);
            }
            const int petals = 5;
            for (int i = 0; i < petals; i++)
            {
                float angle = turn + i * Mathf.PI * 2f / petals;
                Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Petal(f, head, outward * (radius * 0.6f) + lean * (radius * 0.35f), outward * radius + lean * (radius * 0.3f), radius * 0.42f, bloom, PoiTones.Dark(bloom));
            }
            f.Ball(head + lean * (radius * 0.16f), Vector3.one * (radius * 0.27f), 0, bloom == Swatch.ClothYellow || bloom == Swatch.BlossomYellow ? Swatch.BrassDark : Swatch.ClothYellow);
        }

        static void Petal(
            ItemFrame f,
            Vector3 root,
            Vector3 middle,
            Vector3 tip,
            float width,
            Swatch top,
            Swatch under)
        {
            Vector3 side = Vector3.Cross(tip, Vector3.up).normalized * width;
            Vector3 up = f.rotation * Vector3.up;
            Vector3 a = f.At(root);
            Vector3 l = f.At(root + middle - side);
            Vector3 r = f.At(root + middle + side);
            Vector3 t = f.At(root + tip);
            MeshKit kit = f.b.kit;
            kit.TriangleFacing(a, l, r, up, top);
            kit.TriangleFacing(l, t, r, up, top);
            kit.TriangleFacing(a, l, r, -up, under);
            kit.TriangleFacing(l, t, r, -up, under);
        }

        public static void Tuft(
            ItemFrame f,
            Vector3 foot,
            float height,
            float spread,
            Swatch light,
            Swatch dark,
            int seed)
        {
            MeshKit kit = f.b.kit;
            for (int i = 0; i < 7; i++)
            {
                float angle = i * 0.9f + PoiGoods.Pick(seed, i) * 0.7f;
                Vector3 outward = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                Vector3 side = new Vector3(-outward.z, 0f, outward.x) * 0.016f;
                Vector3 root = foot + outward * (spread * 0.25f);
                Vector3 tip = foot + outward * spread + Vector3.up * (height * (0.7f + PoiGoods.Pick(seed, 20 + i) * 0.4f));
                kit.Triangle(f.At(root - side), f.At(root + side), f.At(tip), i % 2 == 0 ? light : dark);
                kit.Triangle(f.At(root + side), f.At(root - side), f.At(tip), dark);
            }
        }
    }
}
