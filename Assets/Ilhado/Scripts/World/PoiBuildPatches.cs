using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct PoiPatchPart
    {
        public int first;
        public int count;
        public Vector3 foot;
        public Quaternion facing;
        public Swatch tone;
        public CropKind crop;
        public BoxCollider solid;
    }

    public sealed class PoiPatch
    {
        public readonly MeshKit kit = new MeshKit { shared = true };
        public readonly List<PoiPatchPart> parts = new List<PoiPatchPart>();
        public bool heavy;
        public int id;
    }

    public sealed partial class PoiBuild
    {
        const float cropCell = 8f;

        public readonly List<PoiPatch> cropPatches = new List<PoiPatch>();
        public readonly List<PoiPatch> fencePatches = new List<PoiPatch>();
        public readonly List<Vector4> sown = new List<Vector4>();
        readonly Dictionary<Vector2Int, PoiPatch> cropCells = new Dictionary<Vector2Int, PoiPatch>();
        PoiPatch patch;
        PoiPatch fence;
        PoiPatchPart part;
        MeshKit beforePatch;

        public bool brittle => !recordAll && record == null && owner != null && poiIndex >= 0;

        void ClearPatches()
        {
            cropPatches.Clear();
            fencePatches.Clear();
            cropCells.Clear();
            sown.Clear();
            patch = null;
            fence = null;
            beforePatch = null;
        }

        CropKind sowing;

        public void BeginField(CropKind crop = CropKind.Corn)
        {
            sowing = crop;
            cropCells.Clear();
        }

        public void BeginCrop(Vector3 local, Swatch tone)
        {
            if (!brittle || patch != null) return;
            Vector3 world = World(local);
            var cell = new Vector2Int(Mathf.FloorToInt(world.x / cropCell), Mathf.FloorToInt(world.z / cropCell));
            if (!cropCells.TryGetValue(cell, out PoiPatch target))
            {
                cropCells[cell] = target = new PoiPatch();
                cropPatches.Add(target);
            }
            Open(target, new PoiPatchPart { foot = world, facing = frameRotation, tone = tone, crop = sowing });
        }

        public void EndCrop() => Close();

        public void BeginFence(bool heavy)
        {
            if (!brittle || poiIndex > 255 || fencePatches.Count > 7) return;
            fence = new PoiPatch { heavy = heavy, id = poiIndex * 8 + fencePatches.Count };
            fencePatches.Add(fence);
        }

        public void NextPanel(Vector3 from, Vector3 to, Quaternion facing, Swatch tone)
        {
            if (fence == null || fence.parts.Count > 126) return;
            Close();
            Open(fence, new PoiPatchPart { foot = World((from + to) * 0.5f), facing = frameRotation * facing, tone = tone });
        }

        public void EndPanel()
        {
            if (fence != null) Close();
        }

        public void EndFence()
        {
            Close();
            fence = null;
        }

        void Open(PoiPatch target, PoiPatchPart next)
        {
            patch = target;
            part = next;
            part.first = target.kit.vertexCount;
            target.kit.matrix = frame;
            beforePatch = kit;
            kit = target.kit;
        }

        void Close()
        {
            if (patch == null) return;
            part.count = kit.vertexCount - part.first;
            if (part.count > 0) patch.parts.Add(part);
            kit = beforePatch;
            patch = null;
            beforePatch = null;
        }

        void NotePanel(BoxCollider solid)
        {
            if (fence != null && patch == fence) part.solid = solid;
        }
    }
}
