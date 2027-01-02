using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class GrassField
    {
        sealed class Patch
        {
            public int x;
            public int z;
            public int slot;
            public int version;
            public int count;
            public int blooms;
            public bool growing;
            public float born;
            public readonly int[] steps = new int[farSteps + 1];
            public Bounds bounds;
        }

        sealed class Work
        {
            public TerrainGenerator terrain;
            public Patch patch;
            public int season;
            public bool laid;
            public int count;
            public int side;
            public Tuft[] tufts;
            public float[] roofs;
            public bool[] blooms;
            public Vector4 glow;
            public Task task;
            public NativeArray<RaycastCommand> rays;
            public NativeArray<RaycastHit> hits;
            public JobHandle cast;
            public bool casting;
        }

        const float farSize = 32f;
        const int farSteps = 16;
        const int farWorks = 6;
        const int farBlades = 6;
        const int farThin = 4;
        const float farThinAway = 105f;
        const float farZoom = 1.9f;
        const float farFirst = 0.34f;
        const float farRise = 0.62f;
        const float farSky = 14f;
        const float farPause = 1.5f;
        const float bloomRank = 0.35f;
        const float bloomShare = 0.8f;
        const float bloomAway = 128f;

        static readonly int farId = Shader.PropertyToID("_GrassFar");
        static readonly int farShapeId = Shader.PropertyToID("_GrassFarShape");
        static readonly int plotsId = Shader.PropertyToID("_GrassPlots");
        static readonly int pageId = Shader.PropertyToID("_GrassPage");
        static readonly int tipDeadId = Shader.PropertyToID("_GrassTipDead");
        static readonly float[] farReaches = { 0f, 0f, 85f, 150f, 220f };
        static readonly float[] farSpacings = { 1f, 1.9f, 1.15f, 0.8f };

        public Vector2 farLook = new Vector2(1.1f, 0.6f);
        public Vector2 farHeights = new Vector2(0.2f, 0.36f);

        readonly Dictionary<long, Patch> patches = new Dictionary<long, Patch>();
        readonly Stack<Patch> farSpare = new Stack<Patch>();
        readonly List<Vector2Int> farOrder = new List<Vector2Int>();
        readonly List<Work> works = new List<Work>();
        readonly HashSet<long> farMown = new HashSet<long>();
        readonly Plot[] farPlot = new Plot[1];
        MaterialPropertyBlock farBlock;
        GraphicsBuffer farBuffer;
        GraphicsBuffer farPlots;
        Material farSkin;
        bool rigid;
        Mesh farShape;
        Mesh bloomShape;
        readonly List<Tuft> blooming = new List<Tuft>(256);
        readonly List<Patch> bloomed = new List<Patch>();
        float farReach;
        float farSpacing;
        float farSpan;
        float farMownAt;
        int farPage;
        int farCursor;
        int farX = int.MinValue;
        int farZ;
        int farVersion;
        int farLevel = -1;
        int season;

        public bool nearOnly;

        public int drawnFar { get; private set; }
        public int plantedFar => patches.Count;
        public int FarAt(Vector3 spot) => patches.TryGetValue(Key(Mathf.FloorToInt(spot.x / farSize), Mathf.FloorToInt(spot.z / farSize)), out Patch patch) ? patch.count : -1;
        public float farSpanNow => farReach * FarGain();

        void DropFar()
        {
            season++;
            for (int i = 0; i < works.Count; i++)
            {
                try
                {
                    works[i].task?.Wait();
                }
                catch (System.Exception)
                {
                }
                if (works[i].casting) works[i].cast.Complete();
                works[i].rays.Dispose();
                works[i].hits.Dispose();
            }
            works.Clear();
            patches.Clear();
            farSpare.Clear();
            farMown.Clear();
            farBuffer?.Dispose();
            farBuffer = null;
            farPlots?.Dispose();
            farPlots = null;
            farReach = 0f;
            farX = int.MinValue;
            drawnFar = 0;
        }

        void RestartFar()
        {
            DropFar();
            farLevel = GraphicsOptions.Look(GraphicsOptions.view);
            farReach = farReaches[Mathf.Clamp(farLevel, 0, farReaches.Length - 1)];
            if (level == 0 || farReach <= 0f) return;
            farSpacing = farSpacings[Mathf.Clamp(level, 0, farSpacings.Length - 1)];
            farVersion = 0;
            int side = Mathf.CeilToInt(farSize / farSpacing);
            farPage = side * side;
            farSpan = farReach + farSize * 0.75f;
            farOrder.Clear();
            int wide = Mathf.CeilToInt(farReach * farZoom / farSize) + 1;
            int close = 0;
            for (int dz = -wide; dz <= wide; dz++)
            {
                for (int dx = -wide; dx <= wide; dx++)
                {
                    float away = new Vector2(dx, dz).magnitude * farSize;
                    if (away > farReach * farZoom + farSize * 0.75f) continue;
                    farOrder.Add(new Vector2Int(dx, dz));
                    if (away <= farSpan) close++;
                }
            }
            farOrder.Sort((a, b) => a.sqrMagnitude.CompareTo(b.sqrMagnitude));
            int slots = close + 70;
            farBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, slots * farPage, stride);
            farPlots = new GraphicsBuffer(GraphicsBuffer.Target.Structured, slots, plotStride);
            farBlock.SetBuffer(tuftsId, farBuffer);
            farBlock.SetBuffer(plotsId, farPlots);
            farBlock.SetFloat(pageId, farPage);
            for (int i = slots - 1; i >= 0; i--) farSpare.Push(new Patch { slot = i });
            for (int i = 0; i < farWorks; i++) works.Add(new Work { tufts = new Tuft[farPage], roofs = new float[farPage], blooms = new bool[farPage], side = side, rays = new NativeArray<RaycastCommand>(farPage, Allocator.Persistent), hits = new NativeArray<RaycastHit>(farPage, Allocator.Persistent) });
            if (farSkin == null)
            {
                farSkin = new Material(library.tuft) { name = "GramaDeLonge" };
                farSkin.EnableKeyword("_GRASS_FAR");
            }
            if (farShape == null) farShape = FarTuft();
            if (bloomShape != null) Destroy(bloomShape);
            bloomShape = Bloom(biome == Biome.Cavern ? new[] { Swatch.LumeCyan, Swatch.LumeCyan, Swatch.LumeCyan } : new[] { Swatch.ClothYellow, Swatch.ClothPink, Swatch.White });
        }

        static Mesh FarTuft()
        {
            var random = new System.Random(137);
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var paints = new List<Vector2>();
            var corners = new List<int>();
            for (int n = 0; n < farBlades; n++)
            {
                int i = n * 5 % farBlades;
                float angle = i * 2.399963f;
                float apart = 1.7f * Mathf.Sqrt((i + 0.3f) / farBlades);
                var foot = new Vector3(Mathf.Cos(angle) * apart, -0.08f, Mathf.Sin(angle) * apart);
                float turn = (float)random.NextDouble() * Mathf.PI;
                var side = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * (0.29f + 0.12f * (float)random.NextDouble());
                float height = Mathf.Lerp(1f, 0.62f, apart / 1.7f) * (0.85f + 0.3f * (float)random.NextDouble());
                var tip = new Vector3(foot.x * 1.12f + side.z * 0.7f, height, foot.z * 1.12f - side.x * 0.7f);
                corners.Add(points.Count);
                corners.Add(points.Count + 1);
                corners.Add(points.Count + 2);
                points.Add(foot - side);
                points.Add(foot + side);
                points.Add(tip);
                for (int k = 0; k < 3; k++)
                {
                    normals.Add(new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)));
                    paints.Add(new Vector2(0f, n < farThin ? 0f : 1f));
                }
            }
            var mesh = new Mesh { name = "TufoDeLonge" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, paints);
            mesh.SetUVs(1, points);
            mesh.SetTriangles(corners, 0);
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            return mesh;
        }

        static Mesh Bloom(Swatch[] petals)
        {
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var paints = new List<Vector2>();
            var corners = new List<int>();
            for (int i = 0; i < petals.Length; i++)
            {
                float angle = i * 2.4f + 0.6f;
                var head = new Vector3(Mathf.Cos(angle) * (0.2f + i * 0.55f), 1.05f + i * 0.08f, Mathf.Sin(angle) * (0.2f + i * 0.55f));
                for (int k = 0; k < 6; k++)
                {
                    float turn = angle + (k % 3) * Mathf.PI * 2f / 3f + k / 3 * Mathf.PI / 3f;
                    corners.Add(points.Count);
                    points.Add(head + new Vector3(Mathf.Cos(turn) * 0.27f, 0.1f, Mathf.Sin(turn) * 0.27f));
                    normals.Add(Vector3.up);
                    paints.Add(Palette.Uv(petals[i]));
                }
            }
            var mesh = new Mesh { name = "FlorDeLonge" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, paints.ConvertAll(paint => new Vector2(paint.x, paint.y)));
            mesh.SetUVs(1, points);
            mesh.SetTriangles(corners, 0);
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            return mesh;
        }

        Mesh Lean(Mesh source, int rings)
        {
            if (!source.isReadable)
            {
                rigid = true;
                return source;
            }
            Vector3[] points = source.vertices;
            Vector2[] paints = source.uv;
            int[] corners = source.triangles;
            int blade = rings * 2 + 1;
            var lean = (Vector3[])points.Clone();
            var order = new List<int>();
            for (int i = 0; i < corners.Length;)
            {
                int first = corners[i];
                int length = blade * 3 - 6;
                bool whole = first + blade <= points.Length && i + length <= corners.Length && paints[first].x <= 0.0005f && corners[i + length - 1] == first + blade - 1;
                if (!whole)
                {
                    for (int k = 0; k < 3; k++) order.Add(corners[i + k]);
                    i += 3;
                    continue;
                }
                Vector3 middle = (points[first] + points[first + 1]) * 0.5f;
                Vector3 left = middle + (points[first] - middle) * 1.3f;
                Vector3 right = middle + (points[first + 1] - middle) * 1.3f;
                Vector3 tip = points[first + blade - 1];
                lean[first] = left;
                lean[first + 1] = right;
                for (int k = 2; k < blade - 1; k++)
                {
                    bool near = (points[first + k] - points[first]).sqrMagnitude < (points[first + k] - points[first + 1]).sqrMagnitude;
                    lean[first + k] = Vector3.Lerp(near ? left : right, tip, points[first + k].y / Mathf.Max(0.01f, tip.y));
                }
                order.Add(first);
                order.Add(first + 1);
                order.Add(first + blade - 1);
                i += length;
            }
            source.SetUVs(1, lean);
            var mesh = new Mesh { name = source.name + "Magro" };
            var slots = new Dictionary<int, int>();
            var spots = new List<Vector3>();
            var ways = new List<Vector3>();
            var tones = new List<Vector2>();
            var faces = new List<int>();
            Vector3[] normals = source.normals;
            for (int i = 0; i < order.Count; i++)
            {
                if (!slots.TryGetValue(order[i], out int at))
                {
                    slots[order[i]] = at = spots.Count;
                    spots.Add(lean[order[i]]);
                    ways.Add(normals[order[i]]);
                    tones.Add(paints[order[i]]);
                }
                faces.Add(at);
            }
            mesh.SetVertices(spots);
            mesh.SetNormals(ways);
            mesh.SetUVs(0, tones);
            mesh.SetUVs(1, spots);
            mesh.SetTriangles(faces, 0);
            mesh.RecalculateBounds();
            mesh.UploadMeshData(true);
            return mesh;
        }

        void Shape(Mesh[] source)
        {
            if (shapedFrom == source) return;
            shapedFrom = source;
            int rings = cavern != null && source == cavern.tufts ? 3 : 2;
            shapes = new Mesh[source.Length];
            thinShapes = new Mesh[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                shapes[i] = Instantiate(source[i]);
                thinShapes[i] = Lean(shapes[i], rings);
            }
        }

        void Update()
        {
            for (int i = 0; i < works.Count; i++)
            {
                Work work = works[i];
                if (work.task == null || work.casting || !work.task.IsCompleted) continue;
                if (work.task.IsFaulted || work.patch == null || work.season != season)
                {
                    if (work.patch != null) work.patch.growing = false;
                    work.task = null;
                    continue;
                }
                for (int k = 0; k < work.count; k++)
                {
                    Vector3 root = work.tufts[k].position;
                    float above = work.laid ? work.roofs[k] : root.y + farSky;
                    work.rays[k] = new RaycastCommand(new Vector3(root.x, above, root.z), Vector3.down, new QueryParameters(Layers.groundMask, false, QueryTriggerInteraction.Ignore), above - root.y - 0.015f);
                }
                work.hits.AsSpan().Clear();
                work.cast = RaycastCommand.ScheduleBatch(work.rays.GetSubArray(0, work.count), work.hits.GetSubArray(0, work.count), 64, 1);
                work.casting = true;
            }
            JobHandle.ScheduleBatchedJobs();
        }

        void TendFar(TerrainGenerator terrain, Vector3 eye)
        {
            if (farLevel != GraphicsOptions.Look(GraphicsOptions.view)) RestartFar();
            if (farReach <= 0f) return;
            Harvest();
            int x = Mathf.FloorToInt(eye.x / farSize);
            int z = Mathf.FloorToInt(eye.z / farSize);
            if (x != farX || z != farZ)
            {
                farX = x;
                farZ = z;
                farCursor = 0;
            }
            if (farMown.Count > 0 && Time.time >= farMownAt)
            {
                farMownAt = Time.time + farPause;
                foreach (long key in farMown) if (patches.TryGetValue(key, out Patch patch)) patch.version = -1;
                farMown.Clear();
                farCursor = 0;
            }
            bool settling = patches.Count < 60;
            while (farCursor < farOrder.Count)
            {
                Vector2Int step = farOrder[farCursor];
                if (step.sqrMagnitude * farSize * farSize > farSpan * farSpan) break;
                if (!Ask(terrain, farX + step.x, farZ + step.y, settling)) return;
                farCursor++;
            }
            float gain = FarGain();
            if (gain < 1.05f) return;
            float most = farReach * gain + farSize;
            for (int i = farCursor; i < farOrder.Count; i++)
            {
                Vector2Int step = farOrder[i];
                if (step.sqrMagnitude * farSize * farSize > most * most) return;
                var middle = new Vector3((farX + step.x + 0.5f) * farSize, eye.y, (farZ + step.y + 0.5f) * farSize);
                if (!InSight(new Bounds(middle, new Vector3(farSize, 120f, farSize)))) continue;
                if (!Ask(terrain, farX + step.x, farZ + step.y, false)) return;
            }
        }

        static float Zoom(Camera view) => Mathf.Clamp(Mathf.Tan(GameSettings.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(0.02f, Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad)), 1f, 8f);

        static float FarGain() => Mathf.Min(farZoom, Zoom(Game.pixels.sourceCamera));

        bool Ask(TerrainGenerator terrain, int x, int z, bool settling)
        {
            long key = Key(x, z);
            bool known = patches.TryGetValue(key, out Patch patch);
            if (known && (patch.version == farVersion || patch.growing)) return true;
            Work free = null;
            int busy = 0;
            for (int i = 0; i < works.Count; i++)
            {
                if (works[i].task == null) free = works[i];
                else busy++;
            }
            if (free == null || busy >= (settling ? farWorks : known ? 1 : 3)) return false;
            if (!known)
            {
                if (farSpare.Count == 0) RoomFar();
                if (farSpare.Count == 0) return false;
                patch = farSpare.Pop();
                patch.x = x;
                patch.z = z;
                patch.count = 0;
                patch.born = settling ? -100f : -1f;
                patches[key] = patch;
            }
            patch.version = farVersion;
            patch.growing = true;
            free.terrain = terrain;
            free.patch = patch;
            free.season = season;
            free.laid = terrain.EarthNear((x + 0.5f) * farSize, (z + 0.5f) * farSize, farSize);
            free.task = Task.Run(() => Grow(free));
            return true;
        }

        void RoomFar()
        {
            long farthest = 0;
            int distance = -1;
            foreach (KeyValuePair<long, Patch> pair in patches)
            {
                int dx = pair.Value.x - farX;
                int dz = pair.Value.z - farZ;
                if (pair.Value.growing || dx * dx + dz * dz <= distance) continue;
                distance = dx * dx + dz * dz;
                farthest = pair.Key;
            }
            if (distance < 0) return;
            farSpare.Push(patches[farthest]);
            patches.Remove(farthest);
        }

        void Grow(Work work)
        {
            TerrainGenerator terrain = work.terrain;
            int side = work.side;
            float cell = farSize / side;
            bool island = biome == Biome.Island;
            float floor = terrain.seaLevel + (island ? terrain.beachHeight * 0.8f : 0.5f);
            work.count = 0;
            work.glow = biome == Biome.Cavern ? GlowOf(terrain, (work.patch.x + 0.5f) * farSize, (work.patch.z + 0.5f) * farSize) : Vector4.zero;
            for (int j = 0; j < side; j++)
            {
                for (int i = 0; i < side; i++)
                {
                    int gx = work.patch.x * side + i;
                    int gz = work.patch.z * side + j;
                    float x = (gx + Unit(gx, gz, 21)) * cell;
                    float z = (gz + Unit(gx, gz, 22)) * cell;
                    float ground = terrain.GetHeight(x, z);
                    if (ground < floor) continue;
                    float patch = SeaLife.Noise(x * 0.13f, z * 0.13f, 83) * 0.62f + SeaLife.Noise(x * 0.42f, z * 0.42f, 97) * 0.38f;
                    float thick = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(clumping.x, clumping.y, patch));
                    float roll = Unit(gx, gz, 23);
                    if (roll >= Mathf.Lerp(clumping.z, 1f, thick) || !terrain.TryGroundColorAt(x, z, out Color color)) continue;
                    GroundStyle style = terrain.PaintAt(x, z);
                    bool dead = style == GroundStyle.DeadZone;
                    if (style != GroundStyle.None && style != GroundStyle.Yard && !dead) continue;
                    if (roll >= (dead ? terrain.DeadGrass(x, z, thick) : Lushness(color, biome, thick))) continue;
                    if (terrain.IsCaveFootprint(x, z) || terrain.Bare(x, z)) continue;
                    Vector3 normal = terrain.GetNormal(x, z);
                    if (normal.y < 0.8f) continue;
                    float size = Mathf.Lerp(farHeights.x, farHeights.y, Unit(gx, gz, 25)) * Mathf.Lerp(clumping.w, 1.24f, thick);
                    if (style == GroundStyle.Yard) size *= 0.62f;
                    if (dead) size *= 1.3f;
                    else if (biome == Biome.Cavern) size *= Mathf.Lerp(1.05f, 2.1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.42f, 0.74f, SeaLife.Noise(x * 0.047f, z * 0.047f, 131))));
                    else if (!island) size *= 0.9f;
                    work.tufts[work.count++] = new Tuft { position = new Vector3(x, ground - 0.035f, z), yaw = Unit(gx, gz, 26) * 6.28f + 8f * Mathf.Round(200f * (Blot(x * 0.21f + 3f, z * 0.21f + 3f) * 0.6f + Blot(x * 0.67f + 17f, z * 0.67f + 17f) * 0.4f)), size = dead ? -size : size, tone = Unit(gx, gz, 27), slope = new Vector2(-normal.x / normal.y, -normal.z / normal.y) };
                }
            }
            System.Array.Sort(work.tufts, 0, work.count, byRank);
            for (int k = 0; k < work.count; k++)
            {
                Tuft tuft = work.tufts[k];
                Vector3 root = tuft.position;
                work.blooms[k] = (island || biome == Biome.Cavern) && tuft.size > 0f && tuft.tone < bloomRank && Frac(tuft.tone * 91.7f) < bloomShare && Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(clumping.x, clumping.y, SeaLife.Noise(root.x * 0.13f, root.z * 0.13f, 83) * 0.62f + SeaLife.Noise(root.x * 0.42f, root.z * 0.42f, 97) * 0.38f)) >= 0.4f;
            }
            if (!work.laid) return;
            for (int k = 0; k < work.count; k++) work.roofs[k] = work.tufts[k].position.y + farSky * 2.5f;
        }

        sealed class ByRank : IComparer<Tuft>
        {
            public int Compare(Tuft a, Tuft b) => b.tone.CompareTo(a.tone);
        }

        static readonly ByRank byRank = new ByRank();

        void Harvest()
        {
            for (int i = 0; i < works.Count; i++)
            {
                Work work = works[i];
                if (!work.casting) continue;
                work.cast.Complete();
                work.casting = false;
                work.task = null;
                work.patch.growing = false;
                Lay(work);
            }
        }

        void Lay(Work work)
        {
            Patch patch = work.patch;
            float bottom = float.MaxValue;
            float top = float.MinValue;
            int kept = 0;
            blooming.Clear();
            for (int i = 0; i < patch.steps.Length; i++) patch.steps[i] = 0;
            for (int k = 0; k < work.count; k++)
            {
                Tuft tuft = work.tufts[k];
                RaycastHit hit = work.hits[k];
                if (hit.normal.sqrMagnitude > 0.1f && !work.terrain.IsSoil(hit.colliderEntityId))
                {
                    if (!work.laid || hit.normal.y < 0.8f || !work.terrain.IsEarth(hit.collider)) continue;
                    tuft.position.y = hit.point.y - 0.035f;
                    tuft.slope = new Vector2(-hit.normal.x / hit.normal.y, -hit.normal.z / hit.normal.y);
                }
                if (IsMown(tuft.position.x, tuft.position.z)) tuft.size *= mownSize;
                bottom = Mathf.Min(bottom, tuft.position.y);
                top = Mathf.Max(top, tuft.position.y);
                patch.steps[Mathf.Min(farSteps - 1, (int)(tuft.tone * farSteps))]++;
                work.tufts[kept++] = tuft;
                if (work.blooms[k] && tuft.size > 0.1f) blooming.Add(tuft);
            }
            for (int i = farSteps - 1; i >= 0; i--) patch.steps[i] += patch.steps[i + 1];
            patch.count = kept;
            patch.blooms = Mathf.Min(blooming.Count, farPage - kept);
            if (kept == 0) return;
            if (patch.born == -1f) patch.born = clock;
            blooming.CopyTo(0, work.tufts, kept, patch.blooms);
            farBuffer.SetData(work.tufts, 0, patch.slot * farPage, kept + patch.blooms);
            patch.bounds = new Bounds(new Vector3((patch.x + 0.5f) * farSize, (bottom + top) * 0.5f + 0.3f, (patch.z + 0.5f) * farSize), new Vector3(farSize + 2f, top - bottom + 1.6f, farSize + 2f));
            farPlot[0] = new Plot { glow = work.glow, born = new Vector4(patch.born, 0f, 0f, 0f) };
            farPlots.SetData(farPlot, 0, patch.slot, 1);
        }

        static float Frac(float value) => value - Mathf.Floor(value);

        static float Speck(float x, float z)
        {
            float a = Frac(x * 0.1031f);
            float b = Frac(z * 0.1031f);
            float shift = a * (b + 33.33f) + b * (a + 33.33f) + a * (a + 33.33f);
            return Frac((a + b + shift * 2f) * (a + shift));
        }

        static float Blot(float x, float z)
        {
            float cellX = Mathf.Floor(x);
            float cellZ = Mathf.Floor(z);
            float fx = x - cellX;
            float fz = z - cellZ;
            fx = fx * fx * (3f - 2f * fx);
            fz = fz * fz * (3f - 2f * fz);
            return Mathf.Lerp(Mathf.Lerp(Speck(cellX, cellZ), Speck(cellX + 1f, cellZ), fx), Mathf.Lerp(Speck(cellX, cellZ + 1f), Speck(cellX + 1f, cellZ + 1f), fx), fz);
        }

        void DrawFar(Vector3 eye)
        {
            drawnFar = 0;
            float span = farReach * FarGain();
            Shader.SetGlobalVector(farId, new Vector4(reach, span, 0f, clock));
            Push(7, farShapeId, new Vector4(farFirst, farRise, farLook.x, farLook.y));
            Push(8, tipDeadId, TipOf(true));
            if (farReach <= 0f || nearOnly) return;
            int first = commandCount;
            uint whole = farShape.GetIndexCount(0);
            bloomed.Clear();
            foreach (KeyValuePair<long, Patch> pair in patches)
            {
                Patch patch = pair.Value;
                if (patch.count == 0) continue;
                float away = Mathf.Sqrt(patch.bounds.SqrDistance(eye));
                if (away >= span || !InSight(patch.bounds)) continue;
                int step = Mathf.Clamp((int)((away / span - farFirst) / (1f - farFirst) * farSteps), 0, farSteps - 1);
                int count = patch.steps[step];
                if (count == 0) continue;
                Command(away > farThinAway ? farThin * 3 : whole, count, patch.slot * farPage);
                drawnFar += count;
                if (patch.blooms > 0 && away < bloomAway * FarGain()) bloomed.Add(patch);
            }
            Send(farSkin, farBlock, farShape, first);
            first = commandCount;
            whole = bloomShape.GetIndexCount(0);
            for (int i = 0; i < bloomed.Count; i++) Command(whole, bloomed[i].blooms, bloomed[i].slot * farPage + bloomed[i].count);
            Send(farSkin, farBlock, bloomShape, first);
        }
    }
}
