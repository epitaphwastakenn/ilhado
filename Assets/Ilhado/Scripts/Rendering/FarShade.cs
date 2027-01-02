using System.Collections.Generic;
using Unity.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FarShade
    {
        const int side = 1024;
        const int strips = 8;
        const int steps = 24;
        const int batch = 512;
        const int ringCount = 8;
        const float lowest = -100f;
        const float span = 400f;
        const float empty = -1000f;
        const float groundGap = 1f;
        const float leastHeight = 0.8f;
        const float highest = 90f;
        const float longestShade = 70f;
        const float tallestShade = 26f;
        const float softness = 0.8f;
        const float crownShare = 0.86f;
        const float riseSeconds = 1.5f;
        const float buildPause = 2f;
        const float buildReach = 3f;
        const float standReach = 34f;
        const double loadBudget = 0.004;
        const double playBudget = 0.0005;

        static readonly int topsId = Shader.PropertyToID("_FarTops");
        static readonly int sweepId = Shader.PropertyToID("_FarSweep");
        static readonly int sunId = Shader.PropertyToID("_FarSun");
        static readonly int shadeId = Shader.PropertyToID("_FarShade");
        static readonly int areaId = Shader.PropertyToID("_FarShadeArea");

        static readonly Dictionary<Mesh, Vector2[]> outlines = new Dictionary<Mesh, Vector2[]>();

        static TerrainGenerator terrain;
        static FarForest forest;
        static IEnumerator<int> work;
        static Texture2D tops;
        static RenderTexture shown;
        static RenderTexture drawn;
        static Material material;
        static CommandBuffer commands;
        static float[] floor;
        static float[] wood;
        static float[] solid;
        static ushort[] cells;
        static bool[] asked;
        static bool[] built;
        static float origin;
        static float cell;
        static bool ready;
        static bool swept;
        static int strip;
        static int woodVersion;
        static int pieceCount;
        static int seenPieces;
        static float pieceTime;
        static float strength;
        static Vector3 heading;

        public static bool suspended;
        public static float share => strength;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            suspended = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-semSombraLonge") >= 0;
            outlines.Clear();
            Forget();
            material = null;
            commands = null;
            Shader.SetGlobalVector(areaId, Vector4.zero);
        }

        static void Forget()
        {
            work?.Dispose();
            work = null;
            terrain = null;
            forest = null;
            ready = swept = false;
            strip = 0;
            strength = 0f;
            pieceCount = seenPieces = 0;
            floor = wood = solid = null;
            cells = null;
            asked = built = null;
            if (tops != null) Object.Destroy(tops);
            if (shown != null) shown.Release();
            if (drawn != null) drawn.Release();
            tops = null;
            shown = drawn = null;
        }

        static bool wanted => !suspended && Game.terrain != null && Game.terrain.isGenerated && !Game.terrain.hasCeiling && Game.localPlayer != null && FarForest.current != null;

        public static void Tick(Light sun)
        {
            if (!wanted)
            {
                if (terrain == null) return;
                Forget();
                Shader.SetGlobalVector(areaId, Vector4.zero);
                return;
            }
            if (terrain != Game.terrain || forest != FarForest.current)
            {
                Forget();
                Begin();
            }
            Advance();
            if (!ready || sun == null) return;
            Sweep(-sun.transform.forward);
        }

        static void Begin()
        {
            if (material == null)
            {
                material = new Material(Resources.Load<Shader>("FarLight")) { name = "SombraDeLonge" };
                commands = new CommandBuffer { name = "SombraDeLonge" };
            }
            terrain = Game.terrain;
            forest = FarForest.current;
            cell = terrain.mapWorldSize / side;
            origin = -terrain.mapWorldSize * 0.5f;
            floor = new float[side * side];
            wood = new float[side * side];
            solid = new float[side * side];
            cells = new ushort[side * side];
            asked = new bool[side * side];
            built = new bool[side * side];
            tops = new Texture2D(side, side, TextureFormat.R16, false, true) { name = "TopoDoMundo", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            shown = Sheet();
            drawn = Sheet();
            work = Survey();
        }

        static RenderTexture Sheet()
        {
            var sheet = new RenderTexture(side, side, 0, RenderTextureFormat.RHalf, RenderTextureReadWrite.Linear) { name = "SombraDeLonge", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            sheet.Create();
            return sheet;
        }

        static void Advance()
        {
            if (work == null)
            {
                Watch();
                return;
            }
            bool loading = WorldLoader.instance != null && WorldLoader.instance.isOpening;
            double limit = Time.realtimeSinceStartupAsDouble + (loading ? loadBudget : playBudget);
            while (Time.realtimeSinceStartupAsDouble < limit)
            {
                if (!work.MoveNext())
                {
                    work = null;
                    return;
                }
                if (work.Current == 1) return;
            }
        }

        static void Watch()
        {
            if (forest.rebuildCount != woodVersion)
            {
                work = Regrow();
                return;
            }
            if (Game.building == null) return;
            int count = Game.building.structures.Count;
            if (count != seenPieces)
            {
                seenPieces = count;
                pieceTime = Time.time;
            }
            if (count == pieceCount || Time.time - pieceTime < buildPause) return;
            work = Rebuild();
        }

        static IEnumerator<int> Survey()
        {
            for (int i = 0; i < floor.Length; i++)
            {
                floor[i] = terrain.SurfaceHeight(origin + (i % side + 0.5f) * cell, origin + (i / side + 0.5f) * cell);
                wood[i] = empty;
                solid[i] = empty;
                Write(i);
                if ((i & 127) == 127) yield return 0;
            }
            IEnumerator<int> trees = Plant(wood);
            while (trees.MoveNext()) yield return 0;
            for (int i = 0; i < wood.Length; i++)
            {
                Write(i);
                if ((i & 2047) == 2047) yield return 0;
            }
            Upload();
            ready = true;
            yield return 1;
            if (Game.pois != null) foreach (PoiInfo poi in Game.pois.pois) Ask(poi.position, poi.radius);
            foreach (AbismoStand stand in AbismoPlaces.stands) Ask(stand.position, standReach);
            yield return 0;
            IEnumerator<int> rays = Cast();
            while (rays.MoveNext()) yield return rays.Current;
            Upload();
        }

        static IEnumerator<int> Regrow()
        {
            yield return 1;
            var fresh = new float[side * side];
            for (int i = 0; i < fresh.Length; i++)
            {
                fresh[i] = empty;
                if ((i & 4095) == 4095) yield return 0;
            }
            IEnumerator<int> trees = Plant(fresh);
            while (trees.MoveNext()) yield return 0;
            wood = fresh;
            for (int i = 0; i < wood.Length; i++)
            {
                Write(i);
                if ((i & 2047) == 2047) yield return 0;
            }
            Upload();
            yield return 1;
        }

        static IEnumerator<int> Rebuild()
        {
            pieceCount = seenPieces;
            for (int i = 0; i < built.Length; i++)
            {
                if (built[i])
                {
                    built[i] = false;
                    asked[i] = true;
                }
                if ((i & 4095) == 4095) yield return 0;
            }
            int count = Game.building.structures.Count;
            for (int i = 0; i < count && Game.building != null && i < Game.building.structures.Count; i++)
            {
                StructurePiece piece = Game.building.structures[i];
                if (piece != null) Ask(piece.center, buildReach, true);
                if ((i & 7) == 7) yield return 0;
            }
            IEnumerator<int> rays = Cast();
            while (rays.MoveNext()) yield return rays.Current;
            Upload();
            yield return 1;
        }

        static void Ask(Vector3 center, float radius, bool mark = false)
        {
            int left = Mathf.Max(0, Mathf.FloorToInt((center.x - radius - origin) / cell));
            int right = Mathf.Min(side - 1, Mathf.FloorToInt((center.x + radius - origin) / cell));
            int low = Mathf.Max(0, Mathf.FloorToInt((center.z - radius - origin) / cell));
            int high = Mathf.Min(side - 1, Mathf.FloorToInt((center.z + radius - origin) / cell));
            for (int z = low; z <= high; z++)
            {
                for (int x = left; x <= right; x++)
                {
                    asked[z * side + x] = true;
                    if (mark) built[z * side + x] = true;
                }
            }
        }

        static IEnumerator<int> Cast()
        {
            var spots = new int[batch];
            var query = new QueryParameters(Layers.worldMask | Layers.structureMask, false, QueryTriggerInteraction.Ignore, false);
            int next = 0;
            while (next < asked.Length)
            {
                int count = 0;
                while (next < asked.Length && count < batch)
                {
                    if (asked[next])
                    {
                        asked[next] = false;
                        spots[count++] = next;
                    }
                    next++;
                    if ((next & 8191) == 0) yield return 0;
                }
                if (count == 0) break;
                var rays = new NativeArray<RaycastCommand>(count, Allocator.TempJob);
                var hits = new NativeArray<RaycastHit>(count, Allocator.TempJob);
                for (int i = 0; i < count; i++)
                {
                    int at = spots[i];
                    rays[i] = new RaycastCommand(new Vector3(origin + (at % side + 0.5f) * cell, floor[at] + highest, origin + (at / side + 0.5f) * cell), Vector3.down, query, highest);
                }
                RaycastCommand.ScheduleBatch(rays, hits, 64).Complete();
                for (int i = 0; i < count; i++)
                {
                    int at = spots[i];
                    float top = hits[i].distance > 0f ? hits[i].point.y : empty;
                    solid[at] = top > floor[at] + leastHeight ? top : empty;
                    Write(at);
                }
                rays.Dispose();
                hits.Dispose();
                yield return 1;
            }
        }

        static IEnumerator<int> Plant(float[] into)
        {
            woodVersion = forest.rebuildCount;
            FarForest grown = forest;
            foreach ((Mesh mesh, Matrix4x4 matrix) in grown.Standing())
            {
                if (mesh == null) continue;
                Stamp(into, mesh, matrix);
                yield return 0;
            }
        }

        static Vector2[] OutlineOf(Mesh mesh)
        {
            if (outlines.TryGetValue(mesh, out Vector2[] found)) return found;
            var rings = new Vector2[ringCount];
            Vector3[] points = mesh.vertices;
            float wide = 0.1f;
            for (int i = 0; i < points.Length; i++) wide = Mathf.Max(wide, new Vector2(points[i].x, points[i].z).magnitude);
            for (int k = 0; k < ringCount; k++) rings[k] = new Vector2(wide * (k + 1) / ringCount, 0f);
            for (int i = 0; i < points.Length; i++)
            {
                int reach = Mathf.Min(ringCount - 1, Mathf.FloorToInt(new Vector2(points[i].x, points[i].z).magnitude / wide * ringCount));
                for (int k = 0; k <= reach; k++) rings[k].y = Mathf.Max(rings[k].y, points[i].y);
            }
            outlines[mesh] = rings;
            return rings;
        }

        static void Stamp(float[] into, Mesh mesh, in Matrix4x4 matrix)
        {
            Vector2[] rings = OutlineOf(mesh);
            float scale = new Vector2(matrix.m00, matrix.m20).magnitude;
            float tall = new Vector3(matrix.m01, matrix.m11, matrix.m21).magnitude;
            float wide = rings[ringCount - 1].x * scale * crownShare;
            int left = Mathf.Max(0, Mathf.FloorToInt((matrix.m03 - wide - origin) / cell));
            int right = Mathf.Min(side - 1, Mathf.FloorToInt((matrix.m03 + wide - origin) / cell));
            int low = Mathf.Max(0, Mathf.FloorToInt((matrix.m23 - wide - origin) / cell));
            int high = Mathf.Min(side - 1, Mathf.FloorToInt((matrix.m23 + wide - origin) / cell));
            for (int z = low; z <= high; z++)
            {
                float dz = origin + (z + 0.5f) * cell - matrix.m23;
                for (int x = left; x <= right; x++)
                {
                    float dx = origin + (x + 0.5f) * cell - matrix.m03;
                    int ring = Mathf.FloorToInt(Mathf.Sqrt(dx * dx + dz * dz) / wide * ringCount);
                    if (ring >= ringCount) continue;
                    int at = z * side + x;
                    into[at] = Mathf.Max(into[at], matrix.m13 + rings[ring].y * tall);
                }
            }
        }

        static void Write(int at) => cells[at] = (ushort)Mathf.Clamp((Mathf.Max(floor[at] - groundGap, Mathf.Max(wood[at], solid[at])) - lowest) / span * 65535f, 0f, 65535f);

        static void Upload()
        {
            tops.SetPixelData(cells, 0);
            tops.Apply(false, false);
        }

        static void Sweep(Vector3 toSun)
        {
            float flat = new Vector2(toSun.x, toSun.z).magnitude;
            bool jumped = !swept || Vector3.Angle(toSun, heading) > 6f;
            if (jumped || strip == 0)
            {
                if (jumped) strip = 0;
                heading = toSun;
            }
            float slope = heading.y / Mathf.Max(0.05f, new Vector2(heading.x, heading.z).magnitude);
            float begin = cell * 1.5f;
            float step = Mathf.Max(0.3f, Mathf.Min(longestShade, tallestShade / Mathf.Max(0.05f, slope)) - begin) / (steps - 1);
            Vector2 course = new Vector2(heading.x, heading.z).normalized;
            material.SetTexture(topsId, tops);
            material.SetVector(sweepId, new Vector4(1f / side, 1f / terrain.mapWorldSize, slope, 0f));
            material.SetVector(sunId, new Vector4(course.x, course.y, step, begin));
            commands.Clear();
            commands.SetRenderTarget(drawn, jumped ? RenderBufferLoadAction.DontCare : RenderBufferLoadAction.Load, RenderBufferStoreAction.Store);
            int rows = side / strips;
            commands.SetViewport(new Rect(0f, 0f, side, side));
            if (!jumped) commands.EnableScissorRect(new Rect(0f, strip * rows, side, rows));
            commands.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, 3);
            if (!jumped) commands.DisableScissorRect();
            Graphics.ExecuteCommandBuffer(commands);
            strip = jumped ? strips : strip + 1;
            if (strip >= strips)
            {
                strip = 0;
                swept = true;
                (shown, drawn) = (drawn, shown);
                Shader.SetGlobalTexture(shadeId, shown);
            }
            if (!swept) return;
            strength = Mathf.MoveTowards(strength, flat > 0.05f && toSun.y > 0.03f ? 1f : 0f, Time.deltaTime / riseSeconds);
            Shader.SetGlobalVector(areaId, new Vector4(origin, 1f / terrain.mapWorldSize, softness, strength));
        }
    }
}
