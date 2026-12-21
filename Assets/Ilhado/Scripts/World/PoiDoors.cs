using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public struct PoiDoorLeaf
    {
        public int doorway;
        public Vector3 hinge;
        public Vector3 along;
        public Vector3 outward;
        public float width;
        public float height;
        public Swatch swatch;
        public bool metal;
        public float seal;
        public bool strip;
    }

    [NoAutoStaticsCleanup]
    public static class PoiDoors
    {
        public const float thickness = 0.05f;
        public const float gap = 0.004f;
        public const float openAngle = 95f;
        public const float stopDepth = 0.03f;
        public const float stopWidth = 0.02f;
        const float cullHeight = 0.02f;

        public static float Side(PoiDoorLeaf leaf) => Vector3.Dot(Vector3.Cross(leaf.along, Vector3.up), leaf.outward) >= 0f ? 1f : -1f;

        public static Quaternion Closed(PoiDoorLeaf leaf) => Quaternion.LookRotation(Vector3.Cross(leaf.along, Vector3.up), Vector3.up);

        public static Quaternion Turned(PoiDoorLeaf leaf, float angle) => Closed(leaf) * Quaternion.Euler(0f, Side(leaf) * angle, 0f);

        public static Vector3 LeafCenter(PoiDoorLeaf leaf) => new Vector3(leaf.width * 0.5f, leaf.height * 0.5f, Side(leaf) * thickness * 0.5f);

        public static WorldDoor Build(PoiDoorway doorway, List<PoiDoorLeaf> leaves, Transform parent, Material material, Dictionary<Vector4, Mesh> meshes, List<Object> owned)
        {
            var root = new GameObject("Porta");
            root.layer = Layers.world;
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(doorway.position, doorway.rotation);
            var door = root.AddComponent<WorldDoor>();
            var renderers = new Renderer[leaves.Count];
            for (int i = 0; i < leaves.Count; i++)
            {
                PoiDoorLeaf leaf = leaves[i];
                var pivot = new GameObject("Dobradica");
                pivot.layer = Layers.world;
                pivot.transform.SetParent(root.transform, false);
                pivot.transform.SetPositionAndRotation(leaf.hinge, Closed(leaf));
                var panel = new GameObject("Folha");
                panel.layer = Layers.world;
                panel.transform.SetParent(pivot.transform, false);
                panel.transform.localPosition = LeafCenter(leaf);
                panel.AddComponent<MeshFilter>().sharedMesh = LeafMesh(leaf, meshes, owned);
                var renderer = panel.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = ShadowCastingMode.On;
                renderers[i] = renderer;
                var box = panel.AddComponent<BoxCollider>();
                box.center = new Vector3(leaf.seal * 0.5f, 0f, 0f);
                box.size = new Vector3(leaf.width + leaf.seal, leaf.height, thickness);
                door.AddLeaf(pivot.transform, box, renderer, Side(leaf) * openAngle);
            }
            door.Setup(doorway);
            var group = root.AddComponent<LODGroup>();
            group.localReferencePoint = Vector3.up * (doorway.height * 0.5f);
            group.size = doorway.height;
            group.SetLODs(new[] { new LOD(cullHeight, renderers) });
            return door;
        }

        static Mesh LeafMesh(PoiDoorLeaf leaf, Dictionary<Vector4, Mesh> meshes, List<Object> owned)
        {
            var key = new Vector4(Mathf.Round(leaf.width * 1000f), Mathf.Round(leaf.height * 1000f), (float)leaf.swatch, (leaf.metal ? 1f : 0f) + (leaf.strip ? 3f + Side(leaf) : 0f));
            if (meshes.TryGetValue(key, out Mesh mesh) && mesh != null) return mesh;
            var kit = new MeshKit();
            if (leaf.metal) Metal(kit, leaf.width, leaf.height, leaf.swatch);
            else Wood(kit, leaf.width, leaf.height, leaf.swatch);
            if (leaf.strip) kit.Box(new Vector3(leaf.width * 0.5f + gap * 0.75f, 0f, -Side(leaf) * (thickness * 0.5f + 0.009f)), new Vector3(0.036f, leaf.height, 0.018f), leaf.swatch);
            mesh = kit.ToMesh("Folha");
            meshes[key] = mesh;
            owned.Add(mesh);
            return mesh;
        }

        static void Wood(MeshKit kit, float width, float height, Swatch swatch)
        {
            Swatch panel = swatch == Swatch.WoodDark ? Swatch.WoodLight : PoiStyles.Darker(swatch);
            if (panel == swatch) panel = Swatch.WoodDark;
            kit.Box(Vector3.zero, new Vector3(width, height, thickness), swatch);
            float inset = width * 0.64f;
            for (int side = -1; side <= 1; side += 2)
            {
                float z = side * (thickness * 0.5f + 0.009f);
                kit.Box(new Vector3(0f, height * 0.23f, z), new Vector3(inset, height * 0.36f, 0.018f), panel);
                kit.Box(new Vector3(0f, -height * 0.24f, z), new Vector3(inset, height * 0.3f, 0.018f), panel);
                kit.Box(new Vector3(width * 0.41f, -height * 0.02f, side * (thickness * 0.5f + 0.004f)), new Vector3(0.07f, 0.17f, 0.008f), Swatch.MetalDark);
                kit.Box(new Vector3(width * 0.41f, -height * 0.02f, side * (thickness * 0.5f + 0.024f)), new Vector3(0.045f, 0.045f, 0.032f), Swatch.Gold);
            }
        }

        static void Metal(MeshKit kit, float width, float height, Swatch swatch)
        {
            Swatch rib = PoiStyles.Darker(swatch) == swatch ? Swatch.MetalDark : PoiStyles.Darker(swatch);
            kit.Box(Vector3.zero, new Vector3(width, height, thickness), swatch);
            for (int side = -1; side <= 1; side += 2)
            {
                float z = side * (thickness * 0.5f + 0.009f);
                for (int k = -1; k <= 1; k++) kit.Box(new Vector3(0f, k * height * 0.36f, z), new Vector3(width - 0.12f, 0.12f, 0.018f), rib);
                kit.Box(new Vector3(width * 0.4f, -height * 0.06f, side * (thickness * 0.5f + 0.02f)), new Vector3(0.06f, 0.24f, 0.04f), Swatch.ClothYellow);
            }
        }
    }
}
