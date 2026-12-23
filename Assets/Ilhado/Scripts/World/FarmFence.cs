using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public sealed class FarmFence : MonoBehaviour
    {
        const int panelBits = 7;
        const int wayBits = 20;

        static readonly Dictionary<int, FarmFence> fences = new Dictionary<int, FarmFence>();
        static readonly Dictionary<Collider, int> panels = new Dictionary<Collider, int>();
        static readonly Collider[] touched = new Collider[64];

        readonly List<Vector3> points = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        PoiPatchPart[] parts = new PoiPatchPart[0];
        bool[] fallen = new bool[0];
        Mesh mesh;
        int id;

        public bool heavy { get; private set; }
        public static int count => fences.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            fences.Clear();
            panels.Clear();
        }

        public void Raise(Mesh source, PoiPatch patch)
        {
            mesh = source;
            id = patch.id;
            heavy = patch.heavy;
            parts = patch.parts.ToArray();
            fallen = new bool[parts.Length];
            fences[id] = this;
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].solid != null) panels[parts[i].solid] = id << panelBits | i;
            }
            if (VehicleSystem.instance != null) VehicleSystem.instance.ShowSmashed();
        }

        void OnDestroy()
        {
            for (int i = 0; i < parts.Length; i++)
            {
                if (!ReferenceEquals(parts[i].solid, null)) panels.Remove(parts[i].solid);
            }
            if (fences.TryGetValue(id, out FarmFence known) && known == this) fences.Remove(id);
        }

        public static int PanelOf(int packed) => packed & (1 << wayBits) - 1;

        public static int Pack(int panel, Vector3 way)
        {
            int sector = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 360f) / 22.5f) & 15;
            return sector << wayBits | panel;
        }

        public static int Touching(Vector3 center, Vector3 half, Quaternion rotation, List<int> found, bool strong)
        {
            found.Clear();
            if (panels.Count == 0) return 0;
            int hits = Physics.OverlapBoxNonAlloc(center, half, touched, rotation, Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits; i++)
            {
                if (touched[i] != null && panels.TryGetValue(touched[i], out int panel) && (strong || !IsHeavy(panel))) found.Add(panel);
                touched[i] = null;
            }
            return found.Count;
        }

        static bool IsHeavy(int panel) => fences.TryGetValue(panel >> panelBits, out FarmFence fence) && fence.heavy;

        public static bool TryPlace(int packed, out Vector3 place)
        {
            int panel = PanelOf(packed);
            place = Vector3.zero;
            if (!fences.TryGetValue(panel >> panelBits, out FarmFence fence)) return false;
            int index = panel & (1 << panelBits) - 1;
            if (index >= fence.parts.Length) return false;
            place = fence.parts[index].foot;
            return true;
        }

        public static bool Smash(int packed, bool loud)
        {
            int panel = PanelOf(packed);
            if (!fences.TryGetValue(panel >> panelBits, out FarmFence fence)) return false;
            return fence.Fell(panel & (1 << panelBits) - 1, Quaternion.Euler(0f, (packed >> wayBits) * 22.5f, 0f) * Vector3.forward, loud);
        }

        bool Fell(int index, Vector3 way, bool loud)
        {
            if (index >= parts.Length || fallen[index]) return false;
            fallen[index] = true;
            PoiPatchPart part = parts[index];
            if (part.solid != null) part.solid.enabled = false;
            if (points.Count == 0)
            {
                mesh.GetVertices(points);
                mesh.GetNormals(normals);
            }
            Vector3 across = part.facing * Vector3.right;
            float side = Vector3.Dot(across, way) >= 0f ? 1f : -1f;
            Vector3 axis = part.facing * Vector3.forward * -side;
            Quaternion drop = Quaternion.AngleAxis(82f + (index * 37 % 11), axis) * Quaternion.AngleAxis((index * 53 % 13 - 6) * 1.6f, Vector3.up);
            Vector3 base0 = part.foot + across * (side * 0.12f);
            TerrainGenerator terrain = Game.terrain;
            int end = Mathf.Min(points.Count, part.first + part.count);
            for (int i = part.first; i < end; i++)
            {
                Vector3 offset = points[i] - part.foot;
                if (heavy) offset = new Vector3(offset.x * 1.15f, offset.y * 0.16f, offset.z * 1.02f);
                else offset = drop * new Vector3(offset.x, Mathf.Max(offset.y, -0.02f), offset.z);
                Vector3 point = base0 + offset;
                if (!heavy && terrain != null && terrain.isGenerated) point.y = Mathf.Max(point.y - part.foot.y, 0.02f) + terrain.GetHeight(point.x, point.z);
                points[i] = point;
                if (!heavy) normals[i] = drop * normals[i];
            }
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.RecalculateBounds();
            if (!loud) return true;
            Vector3 heart = part.foot + Vector3.up * 0.5f;
            Sfx.PlayAt(heavy ? SfxId.RockBreak : SfxId.BuildBreak, heart, 0.9f, Random.Range(0.75f, 0.92f));
            if (!CombatLibrary.canRender) return true;
            Vector3 along = part.facing * Vector3.forward;
            for (int i = -1; i <= 1; i++) ShotFx.Impact(heavy ? ShotSurface.Stone : ShotSurface.Wood, heart + along * (i * 0.6f), (way + Vector3.up * 0.7f).normalized, 80f, null, false);
            return true;
        }
    }
}
