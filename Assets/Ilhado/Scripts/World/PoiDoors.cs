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
        public bool shelf;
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

        public static WorldDoor Build(PoiDoorway doorway, List<PoiDoorLeaf> leaves, Transform parent, Material material, bool woven, Dictionary<Vector4, Mesh> meshes, List<Object> owned)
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
                panel.AddComponent<MeshFilter>().sharedMesh = LeafMesh(leaf, woven, meshes, owned);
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
            VistaFade.Soften(group);
            return door;
        }

        static Mesh LeafMesh(PoiDoorLeaf leaf, bool woven, Dictionary<Vector4, Mesh> meshes, List<Object> owned)
        {
            var key = new Vector4(Mathf.Round(leaf.width * 1000f), Mathf.Round(leaf.height * 1000f), (float)leaf.swatch, (leaf.metal ? 1f : 0f) + (leaf.shelf ? 16f : 0f) + (leaf.strip ? 3f + Side(leaf) : 0f));
            if (meshes.TryGetValue(key, out Mesh mesh) && mesh != null) return mesh;
            var kit = new MeshKit();
            PoiDoorMeshes.Build(kit, leaf);
            if (leaf.strip) kit.Box(new Vector3(leaf.width * 0.5f + gap * 0.75f, 0f, -Side(leaf) * (thickness * 0.5f + 0.009f)), new Vector3(0.036f, leaf.height, 0.018f), leaf.swatch);
            kit.matter = MatterSkin.Soft;
            mesh = woven ? kit.Pack("Folha") : kit.ToMesh("Folha");
            meshes[key] = mesh;
            owned.Add(mesh);
            return mesh;
        }
    }
}
