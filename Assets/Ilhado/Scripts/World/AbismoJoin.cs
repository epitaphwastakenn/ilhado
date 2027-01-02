using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AbismoJoin
    {
        const float shellCell = 20f;
        const float detailCell = 11f;
        const int smallIndices = 65000;

        struct Key : System.IEquatable<Key>
        {
            public Material material;
            public ShadowCastingMode shadows;
            public float reach;
            public Vector3Int cell;

            public bool Equals(Key other) => material == other.material && shadows == other.shadows && reach == other.reach && cell == other.cell;

            public override bool Equals(object other) => other is Key key && Equals(key);

            public override int GetHashCode() => System.HashCode.Combine(material, shadows, reach, cell);
        }

        static readonly List<Mesh> made = new List<Mesh>();
        static readonly Dictionary<Key, List<MeshRenderer>> groups = new Dictionary<Key, List<MeshRenderer>>();

        const int shellAbove = 400;

        public static bool apart;

        static bool joining => !apart && SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null && !PoiBuild.recordAll;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Clear();

        public static void Clear()
        {
            groups.Clear();
            made.Clear();
        }

        public static void Add(Renderer skin, float reach)
        {
            if (joining && skin is MeshRenderer renderer && Joinable(renderer))
            {
                float size = reach > 0f ? detailCell : shellCell;
                var key = new Key { material = renderer.sharedMaterial, shadows = renderer.shadowCastingMode, reach = reach, cell = Vector3Int.FloorToInt(renderer.bounds.center / size) };
                if (!groups.TryGetValue(key, out List<MeshRenderer> members)) groups[key] = members = new List<MeshRenderer>();
                members.Add(renderer);
                return;
            }
            if (reach > 0f) AbismoReach.Add(skin, skin.bounds, reach);
        }

        static bool Joinable(MeshRenderer renderer)
        {
            if (!renderer.enabled || !renderer.gameObject.activeInHierarchy || !renderer.TryGetComponent(out MeshFilter filter)) return false;
            Mesh mesh = filter.sharedMesh;
            return mesh != null && mesh.isReadable && mesh.subMeshCount == 1 && mesh.lodCount < 2 && renderer.GetComponentInParent<AbismoSpin>() == null && renderer.GetComponentInParent<CastleMotion>() == null;
        }

        public static IEnumerator<LoadPause> Finish(Transform holder, List<Object> owned)
        {
            var joined = new HashSet<MeshRenderer>();
            var shells = new List<MeshRenderer>();
            var cuts = new Dictionary<Mesh, Task<MeshLevels.Cut>>();
            foreach (KeyValuePair<Key, List<MeshRenderer>> pair in groups)
            {
                Key key = pair.Key;
                List<MeshRenderer> members = pair.Value;
                MeshRenderer shown = members.Count > 1 ? Join(holder, key, members, owned) : members[0];
                if (members.Count > 1) joined.UnionWith(members);
                if (key.reach > 0f) AbismoReach.Add(shown, shown.bounds, key.reach);
                else
                {
                    Mesh mesh = shown.GetComponent<MeshFilter>().sharedMesh;
                    shells.Add(shown);
                    if (!VistaFade.former && mesh.isReadable && mesh.subMeshCount == 1 && mesh.GetIndexCount(0) > shellAbove * 3 && !cuts.ContainsKey(mesh))
                    {
                        Vector3[] spots = mesh.vertices;
                        int[] corners = mesh.triangles;
                        cuts[mesh] = Task.Run(() => MeshLevels.Drop(spots, corners, FarShapes.shellSizes));
                    }
                }
                yield return LoadPause.slice;
            }
            groups.Clear();
            foreach (KeyValuePair<Mesh, Task<MeshLevels.Cut>> pair in cuts)
            {
                if (!pair.Value.IsCompleted) yield return LoadPause.Wait(pair.Value);
                MeshLevels.Apply(pair.Key, pair.Value.GetAwaiter().GetResult());
                yield return LoadPause.slice;
            }
            foreach (MeshRenderer shell in shells) FarShapes.Add(shell, shell.GetComponent<MeshFilter>().sharedMesh, false);
            foreach (Mesh mesh in made) mesh.UploadMeshData(true);
            made.Clear();
            yield return LoadPause.Run(AbismoPack.Release(holder.parent, joined, owned));
        }

        static MeshRenderer Join(Transform holder, Key key, List<MeshRenderer> members, List<Object> owned)
        {
            var parts = new CombineInstance[members.Count];
            int count = 0;
            for (int i = 0; i < parts.Length; i++)
            {
                Mesh mesh = members[i].GetComponent<MeshFilter>().sharedMesh;
                parts[i] = new CombineInstance { mesh = mesh, transform = members[i].transform.localToWorldMatrix };
                count += mesh.vertexCount;
                members[i].enabled = false;
            }
            Mesh joined;
            if (System.Array.TrueForAll(parts, part => AbismoMatter.IsCompact(part.mesh))) joined = AbismoMatter.Merge("Conjunto", parts, count);
            else
            {
                joined = new Mesh { name = "Conjunto", indexFormat = count > smallIndices ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                joined.CombineMeshes(parts, true, true, false);
            }
            made.Add(joined);
            owned.Add(joined);
            var host = new GameObject("Conjunto " + key.material.name) { layer = Layers.world };
            host.transform.SetParent(holder, false);
            host.AddComponent<MeshFilter>().sharedMesh = joined;
            var shown = host.AddComponent<MeshRenderer>();
            MeshRenderer model = members[0];
            shown.sharedMaterial = key.material;
            shown.shadowCastingMode = key.shadows;
            shown.receiveShadows = model.receiveShadows;
            shown.lightProbeUsage = model.lightProbeUsage;
            shown.reflectionProbeUsage = model.reflectionProbeUsage;
            return shown;
        }
    }
}
