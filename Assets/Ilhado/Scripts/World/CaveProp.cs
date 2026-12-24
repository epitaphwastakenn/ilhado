using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public enum CavePropKind : byte
    {
        Wood,
        Stone,
        Crystal,
        Pebble
    }

    public struct CavePropSpan
    {
        public Mesh mesh;
        public int start;
        public int count;
    }

    public sealed class CaveProp
    {
        const MeshUpdateFlags quick = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;

        public CavePropKind kind;
        public Bounds bounds;
        public Vector3 from;
        public Vector3 to;
        public Collider[] solids;
        public GameObject[] parts;
        public readonly List<CavePropSpan> spans = new List<CavePropSpan>();

        int[][] kept;
        int claims;

        public bool isBroken => kept != null;

        public bool Break()
        {
            claims++;
            if (isBroken) return false;
            kept = new int[spans.Count][];
            for (int i = 0; i < kept.Length; i++) kept[i] = Take(spans[i]);
            Set(false);
            return true;
        }

        public void Release() => claims = Mathf.Max(0, claims - 1);

        public bool TryMend(bool force)
        {
            if (!isBroken || claims > 0) return true;
            if (!force && Occupied()) return false;
            for (int i = 0; i < kept.Length; i++) Write(spans[i], kept[i]);
            kept = null;
            Set(true);
            return true;
        }

        bool Occupied() => Physics.CheckBox(bounds.center, bounds.extents + Vector3.one * 0.25f, Quaternion.identity, Layers.playerMask | Layers.structureMask | Layers.vehicleHullMask, QueryTriggerInteraction.Ignore);

        void Set(bool on)
        {
            for (int i = 0; i < solids.Length; i++)
            {
                if (solids[i] != null) solids[i].enabled = on;
            }
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] != null) parts[i].SetActive(on);
            }
        }

        static int[] Take(CavePropSpan span)
        {
            var order = new int[span.count];
            if (span.mesh == null) return order;
            using (Mesh.MeshDataArray data = Mesh.AcquireReadOnlyMeshData(span.mesh))
            {
                if (span.mesh.indexFormat == IndexFormat.UInt16)
                {
                    NativeArray<ushort> source = data[0].GetIndexData<ushort>();
                    for (int i = 0; i < order.Length; i++) order[i] = source[span.start + i];
                }
                else NativeArray<int>.Copy(data[0].GetIndexData<int>(), span.start, order, 0, order.Length);
            }
            Write(span, null);
            return order;
        }

        static void Write(CavePropSpan span, int[] order)
        {
            if (span.mesh == null) return;
            if (span.mesh.indexFormat == IndexFormat.UInt16)
            {
                var small = new ushort[span.count];
                for (int i = 0; order != null && i < small.Length; i++) small[i] = (ushort)order[i];
                span.mesh.SetIndexBufferData(small, 0, span.start, span.count, quick);
            }
            else span.mesh.SetIndexBufferData(order ?? new int[span.count], 0, span.start, span.count, quick);
        }
    }
}
