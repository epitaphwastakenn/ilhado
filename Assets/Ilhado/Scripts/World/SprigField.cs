using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(97)]
    [DisallowMultipleComponent]
    [NoAutoStaticsCleanup]
    public sealed class SprigField : MonoBehaviour
    {
        sealed class Kind
        {
            public Mesh near;
            public Mesh far;
            public Material material;
            public float reach;
            public float swap;
            public bool loose;
            public List<Matrix4x4>[] all;
            public Matrix4x4[][] shown;
            public MaterialPropertyBlock block;
            public Matrix4x4[] nearPack = new Matrix4x4[128];
            public Matrix4x4[] farPack = new Matrix4x4[128];
            public int nearCount;
            public int farCount;
        }

        const float cellSize = 20f;
        const int batch = 500;

        static readonly int fadeId = Shader.PropertyToID("_Fade");

        readonly List<Kind> kinds = new List<Kind>();
        readonly Plane[] planes = new Plane[6];
        TerrainGenerator terrain;
        float origin;
        int side;
        float[] bottoms;
        float[] tops;
        float longest;
        bool ready;

        public bool cullByView = true;

        public static SprigField current { get; private set; }
        public int planted { get; private set; }
        public int drawn { get; private set; }
        public int kindCount => kinds.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => current = null;

        public static SprigField Raise(TerrainGenerator owner, Transform parent)
        {
            var holder = new GameObject("Rasteiras") { layer = Layers.world };
            holder.transform.SetParent(parent, false);
            var field = holder.AddComponent<SprigField>();
            field.terrain = owner;
            field.origin = -owner.mapWorldSize * 0.5f;
            field.side = Mathf.CeilToInt(owner.mapWorldSize / cellSize);
            field.bottoms = new float[field.side * field.side];
            field.tops = new float[field.side * field.side];
            for (int i = 0; i < field.bottoms.Length; i++)
            {
                field.bottoms[i] = float.MaxValue;
                field.tops[i] = float.MinValue;
            }
            return field;
        }

        void Awake() => current = this;

        void OnDestroy()
        {
            if (current == this) current = null;
        }

        int Cell(float x, float z) => Mathf.Clamp(Mathf.FloorToInt((z - origin) / cellSize), 0, side - 1) * side + Mathf.Clamp(Mathf.FloorToInt((x - origin) / cellSize), 0, side - 1);

        public void Add(Mesh near, Mesh far, Material material, float reach, bool loose, Matrix4x4 place)
        {
            Kind kind = null;
            for (int i = 0; i < kinds.Count && kind == null; i++)
            {
                if (kinds[i].near == near && kinds[i].material == material && Mathf.Approximately(kinds[i].reach, reach)) kind = kinds[i];
            }
            if (kind == null)
            {
                kind = new Kind { near = near, far = far != null ? far : near, material = material, reach = reach, swap = Mathf.Min(reach * 0.42f, 26f), loose = loose, all = new List<Matrix4x4>[side * side], block = new MaterialPropertyBlock() };
                kind.block.SetVector(fadeId, new Vector4(reach * 0.8f, reach, 0f, 0f));
                kinds.Add(kind);
                longest = Mathf.Max(longest, reach);
            }
            int cell = Cell(place.m03, place.m23);
            if (kind.all[cell] == null) kind.all[cell] = new List<Matrix4x4>(8);
            kind.all[cell].Add(place);
            bottoms[cell] = Mathf.Min(bottoms[cell], place.m13);
            tops[cell] = Mathf.Max(tops[cell], place.m13);
            planted++;
        }

        public void Finish(System.Predicate<Matrix4x4> covered)
        {
            for (int k = 0; k < kinds.Count; k++)
            {
                Kind kind = kinds[k];
                kind.shown = new Matrix4x4[kind.all.Length][];
                for (int c = 0; c < kind.all.Length; c++)
                {
                    if (kind.all[c] != null) kind.shown[c] = covered != null ? kind.all[c].FindAll(place => !covered(place)).ToArray() : kind.all[c].ToArray();
                }
            }
            ready = true;
        }

        public void Refresh(Vector3 position, float reach, System.Predicate<Matrix4x4> covered)
        {
            if (!ready) return;
            int minX = Mathf.Clamp(Mathf.FloorToInt((position.x - reach - origin) / cellSize), 0, side - 1);
            int maxX = Mathf.Clamp(Mathf.FloorToInt((position.x + reach - origin) / cellSize), 0, side - 1);
            int minZ = Mathf.Clamp(Mathf.FloorToInt((position.z - reach - origin) / cellSize), 0, side - 1);
            int maxZ = Mathf.Clamp(Mathf.FloorToInt((position.z + reach - origin) / cellSize), 0, side - 1);
            for (int z = minZ; z <= maxZ; z++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    int cell = z * side + x;
                    for (int k = 0; k < kinds.Count; k++)
                    {
                        List<Matrix4x4> all = kinds[k].all[cell];
                        if (all != null) kinds[k].shown[cell] = all.FindAll(place => !covered(place)).ToArray();
                    }
                }
            }
        }

        void LateUpdate()
        {
            if (!ready || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || terrain == null || !terrain.isGenerated) return;
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : null;
            if (view == null) return;
            Pack(view);
            Draw();
        }

        void Pack(Camera view)
        {
            Vector3 eye = view.transform.position;
            GeometryUtility.CalculateFrustumPlanes(view, planes);
            for (int k = 0; k < kinds.Count; k++) kinds[k].nearCount = kinds[k].farCount = 0;
            int minX = Mathf.Clamp(Mathf.FloorToInt((eye.x - longest - origin) / cellSize), 0, side - 1);
            int maxX = Mathf.Clamp(Mathf.FloorToInt((eye.x + longest - origin) / cellSize), 0, side - 1);
            int minZ = Mathf.Clamp(Mathf.FloorToInt((eye.z - longest - origin) / cellSize), 0, side - 1);
            int maxZ = Mathf.Clamp(Mathf.FloorToInt((eye.z + longest - origin) / cellSize), 0, side - 1);
            float share = GraphicsOptions.grassShare;
            for (int z = minZ; z <= maxZ; z++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    int cell = z * side + x;
                    if (tops[cell] < bottoms[cell]) continue;
                    var middle = new Vector3(origin + (x + 0.5f) * cellSize, (bottoms[cell] + tops[cell]) * 0.5f + 0.8f, origin + (z + 0.5f) * cellSize);
                    var half = new Vector3(cellSize * 0.5f + 1.6f, (tops[cell] - bottoms[cell]) * 0.5f + 2f, cellSize * 0.5f + 1.6f);
                    float dx = Mathf.Max(0f, Mathf.Abs(eye.x - middle.x) - half.x);
                    float dy = Mathf.Max(0f, Mathf.Abs(eye.y - middle.y) - half.y);
                    float dz = Mathf.Max(0f, Mathf.Abs(eye.z - middle.z) - half.z);
                    float away = Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
                    if (away > longest || cullByView && !InSight(middle, half)) continue;
                    for (int k = 0; k < kinds.Count; k++)
                    {
                        Kind kind = kinds[k];
                        Matrix4x4[] places = kind.shown[cell];
                        if (places == null || places.Length == 0 || away > kind.reach) continue;
                        int count = kind.loose ? Mathf.CeilToInt(places.Length * share) : places.Length;
                        if (away < kind.swap) kind.nearCount = Copy(ref kind.nearPack, kind.nearCount, places, count);
                        else kind.farCount = Copy(ref kind.farPack, kind.farCount, places, count);
                    }
                }
            }
        }

        bool InSight(Vector3 center, Vector3 half)
        {
            for (int i = 0; i < 5; i++)
            {
                Vector3 normal = planes[i].normal;
                float room = Mathf.Abs(normal.x) * half.x + Mathf.Abs(normal.y) * half.y + Mathf.Abs(normal.z) * half.z;
                if (normal.x * center.x + normal.y * center.y + normal.z * center.z + planes[i].distance < -room) return false;
            }
            return true;
        }

        static int Copy(ref Matrix4x4[] target, int used, Matrix4x4[] places, int count)
        {
            if (used + count > target.Length) System.Array.Resize(ref target, Mathf.Max(target.Length * 2, used + count));
            System.Array.Copy(places, 0, target, used, count);
            return used + count;
        }

        void Draw()
        {
            int total = 0;
            for (int k = 0; k < kinds.Count; k++)
            {
                Kind kind = kinds[k];
                total += kind.nearCount + kind.farCount;
                var look = new RenderParams(kind.material) { layer = Layers.world, matProps = kind.block, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, lightProbeUsage = LightProbeUsage.Off, worldBounds = new Bounds(Vector3.zero, new Vector3(4000f, 1000f, 4000f)) };
                Send(look, kind.near, kind.nearPack, kind.nearCount);
                Send(look, kind.far, kind.farPack, kind.farCount);
            }
            drawn = total;
        }

        static void Send(in RenderParams look, Mesh mesh, Matrix4x4[] places, int count)
        {
            for (int start = 0; start < count; start += batch) Graphics.RenderMeshInstanced(look, mesh, 0, places, Mathf.Min(batch, count - start), start);
        }
    }
}
