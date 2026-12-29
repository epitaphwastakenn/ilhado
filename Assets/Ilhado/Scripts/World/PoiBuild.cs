using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum CrateKind : byte
    {
        Normal,
        Military,
        Epic
    }

    [NoAutoStaticsCleanup]
    public sealed partial class PoiBuild
    {
        public readonly struct Scope : System.IDisposable
        {
            readonly PoiBuild build;
            readonly int group;
            readonly PartRole role;

            public Scope(PoiBuild build, int group, PartRole role)
            {
                this.build = build;
                this.group = group;
                this.role = role;
            }

            public void Dispose() => build.Restore(group, role);
        }

        public readonly struct PieceScope : System.IDisposable
        {
            readonly PoiBuild build;
            readonly PartShape shape;
            readonly Vector3 origin;
            readonly Quaternion rotation;
            readonly Swatch swatch;
            readonly int start;

            public PieceScope(PoiBuild build, PartShape shape, Vector3 origin, Quaternion rotation, Swatch swatch)
            {
                this.build = build;
                this.shape = shape;
                this.origin = origin;
                this.rotation = rotation;
                this.swatch = swatch;
                start = build.kit.triangleCount;
                build.pieceDepth++;
            }

            public void Dispose() => build.EndPiece(shape, origin, rotation, swatch, start);
        }

        public readonly struct FineScope : System.IDisposable
        {
            readonly PoiBuild build;
            readonly MeshKit previous;

            public FineScope(PoiBuild build, MeshKit previous)
            {
                this.build = build;
                this.previous = previous;
            }

            public void Dispose() => build.kit = previous;
        }

        struct Footprint
        {
            public Vector2 center;
            public Vector2 axis;
            public Vector2 half;
        }

        public struct Sill
        {
            public Vector2 low;
            public Vector2 high;
            public float top;
        }

        struct ColliderHost
        {
            public Quaternion rotation;
            public int layer;
            public GameObject host;
        }

        struct Surface
        {
            public Vector2 center;
            public Vector2 axis;
            public Vector2 half;
            public float top;
        }

        public const int faceRight = 1;
        public const int faceLeft = 2;
        public const int faceTop = 4;
        public const int faceBottom = 8;
        public const int faceFront = 16;
        public const int faceBack = 32;
        public const int faceAll = 63;

        public static bool recordAll;
        const float fineCell = 14f;
        const float fineSize = 7f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => recordAll = false;

        public struct Detail
        {
            public MeshKit kit;
            public Vector3 center;
            public float size;
        }

        readonly MeshKit main = new MeshKit { shared = true };
        public MeshKit kit { get; private set; }
        public readonly MeshKit glow = new MeshKit();
        public readonly MeshKit panes = new MeshKit();
        public readonly MeshKit stained = new MeshKit();
        public readonly MeshKit shadeless = new MeshKit { shared = true };
        public readonly List<Detail> details = new List<Detail>();
        int detailDepth;
        int pieceDepth;
        MeshKit fineInside;
        readonly Dictionary<Vector2Int, MeshKit> fineOutside = new Dictionary<Vector2Int, MeshKit>();
        public PoiGenerator owner;
        public TerrainGenerator terrain;
        public System.Random random;
        public Biome biome;
        public int poiIndex;
        public Transform root;
        public PoiRecord record;
        public PoiSite site;
        public bool guarded;
        public bool lootless;
        public int host = -1;

        public readonly List<Sill> sills = new List<Sill>();
        readonly List<Footprint> reserved = new List<Footprint>();
        readonly List<ColliderHost> hosts = new List<ColliderHost>();
        readonly List<Surface> surfaces = new List<Surface>();
        readonly Vector3[] corners = new Vector3[8];
        Matrix4x4 frame = Matrix4x4.identity;
        Quaternion frameRotation = Quaternion.identity;
        Vector3 frameOrigin;
        float frameYaw;
        int currentGroup = -1;
        PartRole currentRole = PartRole.Structure;

        public Vector3 origin => frameOrigin;
        public float yaw => frameYaw;
        public Quaternion rotation => frameRotation;
        public PartRole role => currentRole;
        public int group => currentGroup;
        public bool noting => record != null && pieceDepth == 0;

        public void Begin(PoiGenerator generator, TerrainGenerator world, int index, Biome worldBiome, int seed, Transform parent)
        {
            owner = generator;
            terrain = world;
            poiIndex = index;
            biome = worldBiome;
            random = new System.Random(seed);
            root = parent;
            main.Clear();
            glow.Clear();
            panes.Clear();
            stained.Clear();
            shadeless.Clear();
            kit = main;
            details.Clear();
            detailDepth = 0;
            pieceDepth = 0;
            fineInside = null;
            fineOutside.Clear();
            reserved.Clear();
            hosts.Clear();
            surfaces.Clear();
            ClearPatches();
            record = null;
            site = null;
            guarded = false;
            lootless = false;
            host = -1;
            sills.Clear();
            currentGroup = -1;
            currentRole = PartRole.Structure;
            frame = Matrix4x4.identity;
            frameRotation = Quaternion.identity;
            frameOrigin = Vector3.zero;
            frameYaw = 0f;
        }

        public static PoiBuild Sketch(MeshKit target, Biome worldBiome)
        {
            var sketch = new PoiBuild { random = new System.Random(1), biome = worldBiome };
            sketch.kit = target;
            return sketch;
        }

        public void Frame(Vector3 position, float angle)
        {
            frameOrigin = position;
            frameYaw = angle;
            frameRotation = Quaternion.Euler(0f, angle, 0f);
            frame = Matrix4x4.TRS(position, frameRotation, Vector3.one);
            main.matrix = frame;
            kit.matrix = frame;
            glow.matrix = frame;
            panes.matrix = frame;
            stained.matrix = frame;
            shadeless.matrix = frame;
        }

        public Vector3 World(Vector3 local) => frame.MultiplyPoint3x4(local);

        public Vector3 WorldDirection(Vector3 local) => frameRotation * local;

        public Vector3 Local(Vector3 world) => Quaternion.Inverse(frameRotation) * (world - frameOrigin);

        public float GroundAt(float localX, float localZ)
        {
            Vector3 point = World(new Vector3(localX, 0f, localZ));
            float height = terrain.GetHeight(point.x, point.z);
            for (int i = 0; i < surfaces.Count; i++)
            {
                Surface surface = surfaces[i];
                float dx = point.x - surface.center.x;
                float dz = point.z - surface.center.y;
                if (Mathf.Abs(dx * surface.axis.x + dz * surface.axis.y) > surface.half.x) continue;
                if (Mathf.Abs(-dx * surface.axis.y + dz * surface.axis.x) > surface.half.y) continue;
                height = Mathf.Max(height, surface.top);
            }
            return height - frameOrigin.y;
        }

        public float TerrainAt(float localX, float localZ)
        {
            Vector3 point = World(new Vector3(localX, 0f, localZ));
            return terrain.GetHeight(point.x, point.z) - frameOrigin.y;
        }

        public void AddSurface(Vector3 local, Vector2 half, float localYaw, float localTop)
        {
            Vector3 world = World(local);
            float angle = (frameYaw + localYaw) * Mathf.Deg2Rad;
            surfaces.Add(new Surface { center = new Vector2(world.x, world.z), axis = new Vector2(Mathf.Cos(angle), -Mathf.Sin(angle)), half = half, top = frameOrigin.y + localTop });
        }

        public bool Fits(Vector3 top, float radius)
        {
            for (int i = 0; i < sills.Count; i++)
            {
                if (top.y > sills[i].top && top.x + radius > sills[i].low.x && top.x - radius < sills[i].high.x && top.z + radius > sills[i].low.y && top.z - radius < sills[i].high.y) return false;
            }
            return true;
        }

        public Vector3 OnGround(float localX, float localZ) => new Vector3(localX, GroundAt(localX, localZ), localZ);

        public float seaAt => terrain.seaLevel - frameOrigin.y;

        public bool WaterAt(float localX, float localZ) => GroundAt(localX, localZ) < seaAt + 0.15f;

        public float Range(float min, float max) => min + (float)random.NextDouble() * (max - min);

        public int Next(int min, int max) => random.Next(min, max);

        public bool Chance(float probability) => random.NextDouble() < probability;

        public void Skip(int count)
        {
            for (int i = 0; i < count; i++) random.Next();
        }

        public Swatch Pick(params Swatch[] options) => options[random.Next(options.Length)];

        public Scope Group(string name, PartRole partRole) => Group(name, partRole, false);

        public Scope Group(string name, PartRole partRole, bool attached)
        {
            var scope = new Scope(this, currentGroup, currentRole);
            if (record != null)
            {
                int parent = currentGroup;
                currentGroup = record.groups.Count;
                record.groups.Add(new PoiGroup { name = name, role = partRole, attach = attached ? parent : -1 });
            }
            currentRole = partRole;
            return scope;
        }

        public Scope Group(string name, PartRole partRole, int attachTo)
        {
            var scope = new Scope(this, currentGroup, currentRole);
            if (record != null)
            {
                currentGroup = record.groups.Count;
                record.groups.Add(new PoiGroup { name = name, role = partRole, attach = attachTo });
            }
            currentRole = partRole;
            return scope;
        }

        public Scope Role(PartRole partRole)
        {
            var scope = new Scope(this, currentGroup, currentRole);
            currentRole = partRole;
            return scope;
        }

        void Restore(int previousGroup, PartRole previousRole)
        {
            currentGroup = previousGroup;
            currentRole = previousRole;
        }

        public void Box(Vector3 center, Vector3 size, Swatch swatch) => Box(center, Quaternion.identity, size, swatch);

        public void Box(Vector3 center, Quaternion rotation, Vector3 size, Swatch swatch)
        {
            int start = kit.triangleCount;
            kit.Box(center, rotation, size, swatch);
            Note(PartShape.Box, center, rotation, size * 0.5f, swatch, false, start);
        }

        public void Faces(Vector3 center, Quaternion rotation, Vector3 size, Swatch swatch, int mask) => Box6(center, rotation, size, mask, swatch, swatch, swatch, swatch, swatch, swatch);

        public void Box6(
            Vector3 center,
            Quaternion rotation,
            Vector3 size,
            int mask,
            Swatch right,
            Swatch left,
            Swatch top,
            Swatch bottom,
            Swatch front,
            Swatch back)
        {
            int start = kit.triangleCount;
            Vector3 half = size * 0.5f;
            for (int i = 0; i < 8; i++)
            {
                var local = new Vector3((i & 1) == 0 ? -half.x : half.x, (i & 2) == 0 ? -half.y : half.y, (i & 4) == 0 ? -half.z : half.z);
                corners[i] = center + rotation * local;
            }
            Vector3 x = rotation * Vector3.right;
            Vector3 y = rotation * Vector3.up;
            Vector3 z = rotation * Vector3.forward;
            if ((mask & faceRight) != 0) kit.QuadFacing(corners[1], corners[3], corners[7], corners[5], x, right);
            if ((mask & faceLeft) != 0) kit.QuadFacing(corners[0], corners[2], corners[6], corners[4], -x, left);
            if ((mask & faceTop) != 0) kit.QuadFacing(corners[2], corners[3], corners[7], corners[6], y, top);
            if ((mask & faceBottom) != 0) kit.QuadFacing(corners[0], corners[1], corners[5], corners[4], -y, bottom);
            if ((mask & faceFront) != 0) kit.QuadFacing(corners[4], corners[5], corners[7], corners[6], z, front);
            if ((mask & faceBack) != 0) kit.QuadFacing(corners[0], corners[1], corners[3], corners[2], -z, back);
            Note(PartShape.Box, center, rotation, half, front, false, start);
        }

        public void Solid(Vector3 center, Vector3 size, Swatch swatch)
        {
            Box(center, Quaternion.identity, size, swatch);
            Collide(center, size);
        }

        public void SolidRotated(Vector3 center, Quaternion rotation, Vector3 size, Swatch swatch)
        {
            Box(center, rotation, size, swatch);
            CollideRotated(center, rotation, size);
        }

        public void Collide(Vector3 center, Vector3 size) => CollideRotated(center, Quaternion.identity, size);

        public void CollideRotated(Vector3 center, Quaternion rotation, Vector3 size)
        {
            Quaternion world = frameRotation * rotation;
            GameObject host = HostFor(world, Layers.world);
            var box = host.AddComponent<BoxCollider>();
            box.center = Quaternion.Inverse(host.transform.rotation) * World(center);
            box.size = new Vector3(Mathf.Abs(size.x), Mathf.Abs(size.y), Mathf.Abs(size.z));
            NotePanel(box);
            if (record == null) return;
            record.parts.Add(new PoiPart { center = World(center), rotation = world, half = box.size * 0.5f, shape = PartShape.Box, role = PartRole.Collider, swatch = Swatch.Black, group = currentGroup, triangleStart = 0, triangleCount = 0 });
        }

        public void Barrier(Vector3 center, Quaternion rotation, Vector3 size)
        {
            Quaternion world = frameRotation * rotation;
            GameObject host = HostFor(world, Layers.pane);
            var box = host.AddComponent<BoxCollider>();
            box.center = Quaternion.Inverse(host.transform.rotation) * World(center);
            box.size = size;
        }

        static bool Alike(Quaternion a, Quaternion b)
        {
            float side = Quaternion.Dot(a, b) < 0f ? -1f : 1f;
            var gap = new Vector4(a.x - b.x * side, a.y - b.y * side, a.z - b.z * side, a.w - b.w * side);
            return gap.sqrMagnitude < 1e-10f;
        }

        GameObject HostFor(Quaternion world, int layer)
        {
            for (int i = 0; i < hosts.Count; i++)
            {
                if (hosts[i].layer == layer && Alike(hosts[i].rotation, world)) return hosts[i].host;
            }
            var host = new GameObject("Colisor");
            host.layer = layer;
            host.transform.SetParent(root, false);
            host.transform.SetPositionAndRotation(Vector3.zero, world);
            hosts.Add(new ColliderHost { rotation = world, layer = layer, host = host });
            return host;
        }

        public void BeginDetail()
        {
            detailDepth++;
            if (recordAll || detailDepth > 1) return;
            kit = new MeshKit { matrix = frame, shared = true };
            fineInside = new MeshKit { matrix = frame, shared = true };
        }

        public void EndDetail(Vector3 localCenter, float size)
        {
            detailDepth = Mathf.Max(0, detailDepth - 1);
            if (recordAll || detailDepth > 0 || kit == main) return;
            if (kit.vertexCount > 0) details.Add(new Detail { kit = kit, center = World(localCenter), size = size });
            if (fineInside.vertexCount > 0) details.Add(new Detail { kit = fineInside, center = World(localCenter), size = Mathf.Min(size, fineSize) });
            fineInside = null;
            kit = main;
        }

        public FineScope Shadeless()
        {
            var scope = new FineScope(this, kit);
            if (recordAll || kit != main) return scope;
            shadeless.matrix = kit.matrix;
            kit = shadeless;
            return scope;
        }

        public FineScope Fine(Vector3 local)
        {
            var scope = new FineScope(this, kit);
            if (recordAll) return scope;
            MeshKit target = fineInside;
            if (target == null)
            {
                Vector3 world = World(local);
                var cell = new Vector2Int(Mathf.FloorToInt(world.x / fineCell), Mathf.FloorToInt(world.z / fineCell));
                if (!fineOutside.TryGetValue(cell, out target)) fineOutside[cell] = target = new MeshKit { shared = true };
            }
            target.matrix = kit.matrix;
            kit = target;
            return scope;
        }

        public void FinishFine()
        {
            foreach (KeyValuePair<Vector2Int, MeshKit> pair in fineOutside)
            {
                if (pair.Value.vertexCount == 0) continue;
                float x = (pair.Key.x + 0.5f) * fineCell;
                float z = (pair.Key.y + 0.5f) * fineCell;
                details.Add(new Detail { kit = pair.Value, center = new Vector3(x, terrain.GetHeight(x, z) + 1f, z), size = fineSize });
            }
            fineOutside.Clear();
        }

        public PieceScope Piece(PartShape shape, Vector3 origin, Quaternion rotation, Swatch swatch) => new PieceScope(this, shape, origin, rotation, swatch);

        void EndPiece(PartShape shape, Vector3 origin, Quaternion rotation, Swatch swatch, int start)
        {
            pieceDepth = Mathf.Max(0, pieceDepth - 1);
            if (record == null || pieceDepth > 0 || kit.triangleCount <= start) return;
            Quaternion turn = shape == PartShape.Box ? rotation : Quaternion.identity;
            Bounds bounds = kit.Range(start, Matrix4x4.TRS(World(origin), frameRotation * turn, Vector3.one).inverse);
            Vector3 half = bounds.extents;
            if (shape == PartShape.Prism) half.x = half.z = Mathf.Max(half.x, half.z) * 0.98f;
            Note(shape, origin + turn * bounds.center, turn, half, swatch, false, start);
        }

        public void Glow(Vector3 center, Vector3 size, Swatch swatch) => Glow(center, Quaternion.identity, size, swatch);

        public void Glow(Vector3 center, Quaternion rotation, Vector3 size, Swatch swatch)
        {
            int start = glow.triangleCount;
            glow.Box(center, rotation, size, swatch);
            using (Role(PartRole.Light)) Note(PartShape.Box, center, rotation, size * 0.5f, swatch, true, start);
        }

        public void GlowCylinder(Vector3 bottom, float radius, float height, int sides, Swatch swatch)
        {
            int start = glow.triangleCount;
            glow.Prism(bottom, radius, radius, height, sides, swatch);
            using (Role(PartRole.Light)) Note(PartShape.Prism, bottom + Vector3.up * (height * 0.5f), Quaternion.identity, new Vector3(radius, height * 0.5f, radius), swatch, true, start);
        }

        public void Cylinder(Vector3 bottom, float radius, float height, int sides, Swatch swatch) => Frustum(bottom, radius, radius, height, sides, swatch);

        public void Frustum(Vector3 bottom, float bottomRadius, float topRadius, float height, int sides, Swatch swatch)
        {
            int start = kit.triangleCount;
            kit.Prism(bottom, bottomRadius, topRadius, height, sides, swatch);
            float radius = Mathf.Max(bottomRadius, topRadius);
            Note(PartShape.Prism, bottom + Vector3.up * (height * 0.5f), Quaternion.identity, new Vector3(radius, height * 0.5f, radius), swatch, false, start);
        }

        public void Rod(Vector3 from, Vector3 to, float radius, int sides, Swatch swatch) => Rod(from, to, radius, radius, sides, swatch, 0f);

        public void Rod(
            Vector3 from,
            Vector3 to,
            float radiusFrom,
            float radiusTo,
            int sides,
            Swatch swatch,
            float twist)
        {
            Vector3 axis = to - from;
            float length = axis.magnitude;
            if (length < 0.001f) return;
            axis /= length;
            Vector3 side = Mathf.Abs(axis.y) > 0.95f ? Vector3.right : Vector3.up;
            Vector3 u = Vector3.Cross(axis, side).normalized;
            Vector3 v = Vector3.Cross(axis, u);
            sides = Mathf.Max(3, sides);
            int start = kit.triangleCount;
            Vector3 middle = (from + to) * 0.5f;
            for (int i = 0; i < sides; i++)
            {
                float a0 = twist + i * Mathf.PI * 2f / sides;
                float a1 = twist + (i + 1) * Mathf.PI * 2f / sides;
                Vector3 d0 = u * Mathf.Cos(a0) + v * Mathf.Sin(a0);
                Vector3 d1 = u * Mathf.Cos(a1) + v * Mathf.Sin(a1);
                Vector3 p0 = from + d0 * radiusFrom;
                Vector3 p1 = from + d1 * radiusFrom;
                Vector3 q0 = to + d0 * radiusTo;
                Vector3 q1 = to + d1 * radiusTo;
                kit.QuadAround(p0, p1, q1, q0, middle, swatch);
                if (radiusFrom > 0.0001f) kit.TriangleFacing(from, p1, p0, -axis, swatch);
                if (radiusTo > 0.0001f) kit.TriangleFacing(to, q0, q1, axis, swatch);
            }
            float radius = Mathf.Max(radiusFrom, radiusTo);
            Note(PartShape.Box, middle, Quaternion.LookRotation(axis, Mathf.Abs(axis.y) > 0.95f ? Vector3.forward : Vector3.up), new Vector3(radius * 0.92f, radius * 0.92f, length * 0.5f), swatch, false, start);
        }

        public void Beam(Vector3 from, Vector3 to, float width, float height, Swatch swatch)
        {
            Vector3 delta = to - from;
            float length = delta.magnitude;
            if (length < 0.001f) return;
            Vector3 direction = delta / length;
            Quaternion rotation = Quaternion.LookRotation(direction, Mathf.Abs(direction.y) > 0.95f ? Vector3.forward : Vector3.up);
            Box((from + to) * 0.5f, rotation, new Vector3(width, height, length), swatch);
        }

        public void Blob(Vector3 center, Vector3 radii, float jitter, Swatch swatch)
        {
            int start = kit.triangleCount;
            kit.Blob(center, radii, 1, jitter, random.Next(), swatch);
            Note(PartShape.Blob, center, Quaternion.identity, radii * (1f + jitter), swatch, false, start);
        }

        public void Blob(Vector3 center, Vector3 radii, int detail, float jitter, Swatch swatch)
        {
            int start = kit.triangleCount;
            kit.Blob(center, radii, detail, jitter, random.Next(), swatch);
            Note(PartShape.Blob, center, Quaternion.identity, radii * (1f + jitter), swatch, false, start);
        }

        public void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 facing, Swatch swatch)
        {
            int start = kit.triangleCount;
            kit.TriangleFacing(a, b, c, facing, swatch);
            NotePlanar(a, b, c, c, swatch, start);
        }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 facing, Swatch swatch)
        {
            int start = kit.triangleCount;
            kit.QuadFacing(a, b, c, d, facing, swatch);
            NotePlanar(a, b, c, d, swatch, start);
        }

        public void Extrude(Vector3[] outline, int count, Vector3 depth, Swatch front, Swatch back, Swatch sides)
        {
            if (count < 3) return;
            int start = kit.triangleCount;
            Vector3 normal = Vector3.Cross(outline[1] - outline[0], outline[2] - outline[0]).normalized;
            if (Vector3.Dot(normal, depth) > 0f) normal = -normal;
            Vector3 center = Vector3.zero;
            for (int i = 0; i < count; i++) center += outline[i];
            center /= count;
            Vector3 middle = center + depth * 0.5f;
            for (int i = 1; i < count - 1; i++)
            {
                kit.TriangleFacing(outline[0], outline[i], outline[i + 1], normal, front);
                kit.TriangleFacing(outline[0] + depth, outline[i] + depth, outline[i + 1] + depth, -normal, back);
            }
            for (int i = 0; i < count; i++)
            {
                Vector3 a = outline[i];
                Vector3 b = outline[(i + 1) % count];
                kit.QuadAround(a, b, b + depth, a + depth, middle, sides);
            }
            NoteOutline(outline, count, depth, front, start);
        }

        public int triangleCursor => kit.triangleCount;

        public void NoteRange(int start, PartShape shape, Vector3 center, Quaternion rotation, Vector3 half, Swatch swatch) => Note(shape, center, rotation, half, swatch, false, start);

        public void Glass(Vector3 center, Quaternion rotation, Vector3 size, Swatch swatch)
        {
            Vector3 half = size * 0.5f;
            Vector3 right = rotation * Vector3.right * half.x;
            Vector3 up = rotation * Vector3.up * half.y;
            MeshKit target = swatch == Swatch.Stained ? stained : panes;
            target.QuadFacing(center - right - up, center + right - up, center + right + up, center - right + up, rotation * Vector3.forward, swatch);
            using (Role(PartRole.Glass)) Note(PartShape.Box, center, rotation, half, swatch, false, kit.triangleCount);
        }

        public int Doorway(Vector3 bottomCenter, Vector3 outward, float width, float height, bool interior)
        {
            return owner.AddDoorway(new PoiDoorway { poiIndex = poiIndex, position = World(bottomCenter), rotation = Quaternion.LookRotation(WorldDirection(outward), Vector3.up), width = width, height = height, military = guarded, interior = interior });
        }

        public void DoorLeaf(
            int doorway,
            Vector3 hinge,
            Vector3 along,
            Vector3 outward,
            float width,
            float height,
            Swatch swatch,
            float seal,
            bool strip)
        {
            owner.AddDoorLeaf(new PoiDoorLeaf { doorway = doorway, hinge = World(hinge), along = WorldDirection(along), outward = WorldDirection(outward), width = width, height = height, swatch = guarded ? Swatch.MetalPlateDark : swatch, metal = guarded, seal = seal, strip = strip });
        }

        public void Pillar(Vector3 bottom, float radius, float height, int sides, Swatch swatch)
        {
            Frustum(bottom, radius, radius, height, sides, swatch);
            Collide(bottom + Vector3.up * (height * 0.5f), new Vector3(radius * 1.6f, height, radius * 1.6f));
        }

        public void Obstacle(Vector3 local, float radius) => terrain.AddObstacle(World(local), radius);

        public void ObstacleLine(Vector3 from, Vector3 to, float radius)
        {
            float length = Vector3.Distance(from, to);
            int count = Mathf.Max(1, Mathf.CeilToInt(length / Mathf.Max(0.3f, radius * 1.4f)));
            for (int i = 0; i <= count; i++) Obstacle(Vector3.Lerp(from, to, i / (float)count), radius);
        }

        public void ObstacleBox(Vector3 center, float width, float depth)
        {
            float halfWidth = width * 0.5f;
            float halfDepth = depth * 0.5f;
            float radius = Mathf.Clamp(Mathf.Min(width, depth) * 0.35f, 0.5f, 1.6f);
            ObstacleLine(center + new Vector3(-halfWidth, 0f, -halfDepth), center + new Vector3(halfWidth, 0f, -halfDepth), radius);
            ObstacleLine(center + new Vector3(-halfWidth, 0f, halfDepth), center + new Vector3(halfWidth, 0f, halfDepth), radius);
            ObstacleLine(center + new Vector3(-halfWidth, 0f, -halfDepth), center + new Vector3(-halfWidth, 0f, halfDepth), radius);
            ObstacleLine(center + new Vector3(halfWidth, 0f, -halfDepth), center + new Vector3(halfWidth, 0f, halfDepth), radius);
        }

        public void Crate(Vector3 local, float localYaw, bool military) => Crate(local, localYaw, military ? CrateKind.Military : CrateKind.Normal);

        public void Crate(Vector3 local, float localYaw, CrateKind kind)
        {
            string table = kind == CrateKind.Epic ? "church" : null;
            owner.AddCrateSpot(poiIndex, World(local), frameYaw + localYaw, kind == CrateKind.Military, table);
            if (record == null) return;
            Vector3 size = CrateSize(kind == CrateKind.Military);
            Quaternion rotation = Quaternion.Euler(0f, localYaw, 0f);
            using (Group("Caixa", PartRole.Crate)) Note(PartShape.Box, local + Vector3.up * (size.y * 0.5f + 0.01f), rotation, size * 0.5f, Swatch.WoodLight, false, kit.triangleCount);
        }

        public void Crate(Vector3 local, float localYaw, string table)
        {
            owner.AddCrateSpot(poiIndex, World(local), frameYaw + localYaw, false, table);
            if (record == null) return;
            Vector3 size = CrateSize(false);
            using (Group("Caixa", PartRole.Crate)) Note(PartShape.Box, local + Vector3.up * (size.y * 0.5f + 0.01f), Quaternion.Euler(0f, localYaw, 0f), size * 0.5f, Swatch.WoodLight, false, kit.triangleCount);
        }

        public static Vector3 CrateSize(bool military) => military ? new Vector3(1.04f, 0.47f, 0.58f) : new Vector3(0.94f, 0.51f, 0.64f);

        public void Mark(Vector3 local, float width, float depth, Swatch swatch) => Mark(local, width, depth, 0f, swatch);

        public void Mark(Vector3 local, float width, float depth, float localYaw, Swatch swatch)
        {
            Vector3 point = World(local);
            owner.AddMark(new PoiMapMark { center = new Vector2(point.x, point.z), halfSize = new Vector2(width * 0.5f, depth * 0.5f), yaw = frameYaw + localYaw, color = Palette.ColorOf(swatch) });
        }

        public void MarkRound(Vector3 local, float radius, Swatch swatch)
        {
            Vector3 point = World(local);
            owner.AddMark(new PoiMapMark { center = new Vector2(point.x, point.z), halfSize = new Vector2(radius, radius), color = Palette.ColorOf(swatch), round = true });
        }

        public GameObject Place(GameObject prefab, Vector3 local, float localYaw)
        {
            if (prefab == null) return null;
            AbismoPack.Fill(prefab);
            GameObject instance = Object.Instantiate(prefab, World(local), frameRotation * Quaternion.Euler(0f, localYaw, 0f), root);
            instance.name = prefab.name;
            return instance;
        }

        public void RecordOpening(
            Vector3 localBottomCenter,
            Vector3 localOutward,
            float width,
            float bottom,
            float top,
            float thickness,
            OpeningKind kind,
            bool interior)
        {
            if (record == null) return;
            Vector3 world = World(localBottomCenter);
            record.openings.Add(new PoiOpeningRecord { center = world, outward = WorldDirection(localOutward).normalized, width = width, bottom = frameOrigin.y + bottom, top = frameOrigin.y + top, thickness = thickness, kind = kind, interior = interior, group = currentGroup });
        }

        public void Room(Vector3 localFloorCenter, Vector2 half, string name)
        {
            if (record == null) return;
            record.rooms.Add(new PoiRoomRecord { center = World(localFloorCenter), rotation = frameRotation, half = half, group = currentGroup, name = name });
        }

        public void Shell(Vector3 localFloorCenter, Vector2 half, float height)
        {
            if (record == null) return;
            record.shells.Add(new PoiShellRecord { center = World(localFloorCenter), rotation = frameRotation, half = half, top = frameOrigin.y + localFloorCenter.y + height, group = currentGroup });
        }

        public void Reserve(Vector3 local, Vector2 half, float localYaw)
        {
            Vector3 world = World(local);
            float angle = (frameYaw + localYaw) * Mathf.Deg2Rad;
            reserved.Add(new Footprint { center = new Vector2(world.x, world.z), axis = new Vector2(Mathf.Cos(angle), -Mathf.Sin(angle)), half = half });
        }

        public void ReserveRound(Vector3 local, float radius) => Reserve(local, new Vector2(radius, radius), 0f);

        public bool IsFree(Vector3 local, Vector2 half, float localYaw, float margin)
        {
            Vector3 world = World(local);
            float angle = (frameYaw + localYaw) * Mathf.Deg2Rad;
            var candidate = new Footprint { center = new Vector2(world.x, world.z), axis = new Vector2(Mathf.Cos(angle), -Mathf.Sin(angle)), half = half + new Vector2(margin, margin) };
            for (int i = 0; i < reserved.Count; i++)
            {
                if (Overlaps(candidate, reserved[i])) return false;
            }
            return true;
        }

        public bool IsFreeRound(Vector3 local, float radius, float margin) => IsFree(local, new Vector2(radius, radius), 0f, margin);

        public bool TryReserve(Vector3 local, Vector2 half, float localYaw, float margin)
        {
            if (!IsFree(local, half, localYaw, margin)) return false;
            Reserve(local, half, localYaw);
            return true;
        }

        static bool Overlaps(Footprint a, Footprint b)
        {
            Vector2 aY = new Vector2(-a.axis.y, a.axis.x);
            Vector2 bY = new Vector2(-b.axis.y, b.axis.x);
            Vector2 delta = b.center - a.center;
            return Separated(a.axis, delta, a, aY, b, bY) && Separated(aY, delta, a, aY, b, bY) && Separated(b.axis, delta, a, aY, b, bY) && Separated(bY, delta, a, aY, b, bY);
        }

        static bool Separated(Vector2 axis, Vector2 delta, Footprint a, Vector2 aY, Footprint b, Vector2 bY)
        {
            float distance = Mathf.Abs(Vector2.Dot(delta, axis));
            float reachA = a.half.x * Mathf.Abs(Vector2.Dot(a.axis, axis)) + a.half.y * Mathf.Abs(Vector2.Dot(aY, axis));
            float reachB = b.half.x * Mathf.Abs(Vector2.Dot(b.axis, axis)) + b.half.y * Mathf.Abs(Vector2.Dot(bY, axis));
            return distance < reachA + reachB;
        }

        void Note(
            PartShape shape,
            Vector3 center,
            Quaternion rotation,
            Vector3 half,
            Swatch swatch,
            bool lit,
            int start)
        {
            if (record == null || !lit && pieceDepth > 0) return;
            MeshKit target = lit ? glow : kit;
            record.parts.Add(new PoiPart { center = World(center), rotation = frameRotation * rotation, half = new Vector3(Mathf.Abs(half.x), Mathf.Abs(half.y), Mathf.Abs(half.z)), shape = shape, role = currentRole, swatch = swatch, glow = lit, group = currentGroup, triangleStart = start, triangleCount = target.triangleCount - start });
        }

        void NotePlanar(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Swatch swatch, int start)
        {
            if (record == null) return;
            Vector3 u = (b - a).normalized;
            Vector3 normal = Vector3.Cross(b - a, c - a).normalized;
            if (normal.sqrMagnitude < 0.5f) return;
            Vector3 v = Vector3.Cross(normal, u);
            Bounds2(a, b, c, d, u, v, out Vector2 min, out Vector2 max);
            Vector3 center = a + u * ((min.x + max.x) * 0.5f) + v * ((min.y + max.y) * 0.5f);
            Note(PartShape.Box, center, Quaternion.LookRotation(normal, v), new Vector3((max.x - min.x) * 0.5f, (max.y - min.y) * 0.5f, 0.01f), swatch, false, start);
        }

        void NoteOutline(Vector3[] outline, int count, Vector3 depth, Swatch swatch, int start)
        {
            if (record == null) return;
            Vector3 u = (outline[1] - outline[0]).normalized;
            Vector3 normal = Vector3.Cross(outline[1] - outline[0], outline[2] - outline[0]).normalized;
            Vector3 v = Vector3.Cross(normal, u);
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < count; i++)
            {
                Vector3 p = outline[i] - outline[0];
                var q = new Vector2(Vector3.Dot(p, u), Vector3.Dot(p, v));
                min = Vector2.Min(min, q);
                max = Vector2.Max(max, q);
            }
            float along = Vector3.Dot(depth, normal);
            Vector3 center = outline[0] + u * ((min.x + max.x) * 0.5f) + v * ((min.y + max.y) * 0.5f) + normal * (along * 0.5f);
            Note(PartShape.Box, center, Quaternion.LookRotation(normal, v), new Vector3((max.x - min.x) * 0.5f, (max.y - min.y) * 0.5f, Mathf.Abs(along) * 0.5f), swatch, false, start);
        }

        static void Bounds2(
            Vector3 a,
            Vector3 b,
            Vector3 c,
            Vector3 d,
            Vector3 u,
            Vector3 v,
            out Vector2 min,
            out Vector2 max)
        {
            min = new Vector2(float.MaxValue, float.MaxValue);
            max = new Vector2(float.MinValue, float.MinValue);
            Vector3[] points = { a, b, c, d };
            for (int i = 0; i < points.Length; i++)
            {
                Vector3 p = points[i] - a;
                var q = new Vector2(Vector3.Dot(p, u), Vector3.Dot(p, v));
                min = Vector2.Min(min, q);
                max = Vector2.Max(max, q);
            }
        }
    }
}
