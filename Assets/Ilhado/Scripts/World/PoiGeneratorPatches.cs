using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class PoiGenerator
    {
        void FinishPatches(Transform parent)
        {
            Material paint = material != null ? material : terrain.terrainMaterial;
            for (int i = 0; i < build.cropPatches.Count; i++)
            {
                PoiPatch patch = build.cropPatches[i];
                if (patch.parts.Count > 0) ShowPatch(parent, patch, paint, "Lavoura").AddComponent<CropField>().Sow(lastPatch, patch.parts);
            }
            for (int i = 0; i < build.fencePatches.Count; i++)
            {
                PoiPatch patch = build.fencePatches[i];
                if (patch.parts.Count > 0) ShowPatch(parent, patch, paint, "Cerca").AddComponent<FarmFence>().Raise(lastPatch, patch);
            }
        }

        Mesh lastPatch;

        GameObject ShowPatch(Transform parent, PoiPatch patch, Material paint, string title)
        {
            lastPatch = patch.kit.ToMesh(title);
            lastPatch.MarkDynamic();
            ownedMeshes.Add(lastPatch);
            var holder = new GameObject(title) { layer = Layers.world };
            holder.transform.SetParent(parent, false);
            holder.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            holder.AddComponent<MeshFilter>().sharedMesh = lastPatch;
            var look = holder.AddComponent<MeshRenderer>();
            look.sharedMaterial = paint;
            look.shadowCastingMode = ShadowCastingMode.TwoSided;
            look.receiveShadows = true;
            return holder;
        }
    }
}
