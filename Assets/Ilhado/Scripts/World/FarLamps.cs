using System.Runtime.InteropServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FarLamps
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Glow
        {
            public Vector4 seat;
            public Vector4 color;
            public Vector4 beam;
            public Vector4 mark;
        }

        internal const int unknown = 0;
        internal const int pool = 1;
        internal const int indoor = 2;
        internal const int roaming = 3;
        internal const int apart = 4;

        const int side = 1024;
        const int turns = 20;
        const int capacity = 2048;
        const float redrawPause = 0.2f;
        const float change = 0.1f;
        const float dimmest = 0.03f;
        const float poorest = 0.5f;
        const float poolLeast = 2.5f;
        const float lowestSeat = 0.6f;
        const float deadDark = 0.05f;
        const float indoorEnd = 100f;
        const float indoorStart = 76f;
        const float roamReach = 600f;
        const int indoorWalls = 5;

        static readonly int lampsId = Shader.PropertyToID("_FarLamps");
        static readonly int drawId = Shader.PropertyToID("_FarMap");
        static readonly int haloId = Shader.PropertyToID("_FarHalo");
        static readonly int haloFadeId = Shader.PropertyToID("_FarHaloFade");
        static readonly int mapId = Shader.PropertyToID("_LampMap");
        static readonly int areaId = Shader.PropertyToID("_LampMapArea");
        static readonly int fadeId = Shader.PropertyToID("_LampMapFade");
        static readonly int wallId = Shader.PropertyToID("_LampMapWall");

        static readonly Vector2[] swaps = { new Vector2(42f, 62f), new Vector2(46f, 68f), new Vector2(54f, 80f), new Vector2(68f, 100f), new Vector2(68f, 100f) };
        static readonly Glow[] glows = new Glow[capacity];

        static GraphicsBuffer buffer;
        static RenderTexture map;
        static Material material;
        static CommandBuffer commands;
        static TerrainGenerator terrain;
        static Vector4 halo = new Vector4(0.38f, 1.6f, 1.1f, 0.7f);
        static Vector4 wall = new Vector4(1.9f, 0.035f, 0f, 0f);
        static int still;
        static int moving;
        static int cursor;
        static bool dirty;
        static bool waiting;
        static float drawTime;

        public static bool suspended;
        public static Vector2 swap => swaps[GraphicsOptions.lamps.value];
        public static int count => still + moving;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            suspended = System.Array.IndexOf(args, "-semLuzLonge") >= 0;
            halo = Tuned(args, "-haloLonge", halo);
            wall = Tuned(args, "-paredeLonge", wall);
            buffer?.Release();
            buffer = null;
            if (map != null) map.Release();
            map = null;
            material = null;
            terrain = null;
            commands = null;
            still = moving = cursor = 0;
            dirty = false;
            Shader.SetGlobalVector(areaId, Vector4.zero);
        }

        static Vector4 Tuned(string[] args, string flag, Vector4 fallback)
        {
            int at = System.Array.IndexOf(args, flag);
            if (at < 0 || at + 1 >= args.Length) return fallback;
            string[] words = args[at + 1].Split(',');
            for (int i = 0; i < words.Length && i < 4; i++) fallback[i] = float.Parse(words[i], System.Globalization.CultureInfo.InvariantCulture);
            return fallback;
        }

        static bool wanted => !suspended && Game.terrain != null && Game.terrain.isGenerated && !Game.terrain.hasCeiling && Game.localPlayer != null;

        static void Forget()
        {
            terrain = null;
            still = moving = 0;
            Shader.SetGlobalVector(areaId, Vector4.zero);
            for (int i = 0; i < LampShade.known.Count; i++)
            {
                LampShade lamp = LampShade.known[i];
                if (lamp != null) lamp.Settle(unknown);
            }
        }

        static void Begin()
        {
            terrain = Game.terrain;
            dirty = waiting = true;
            if (buffer != null) return;
            buffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, capacity, Marshal.SizeOf<Glow>());
            map = new RenderTexture(side, side, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) { name = "LuzDeLonge", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            map.Create();
            material = new Material(Resources.Load<Shader>("FarLight")) { name = "LuzDeLonge" };
            material.SetBuffer(lampsId, buffer);
            commands = new CommandBuffer { name = "LuzDeLonge" };
        }

        internal static void Tick(LampDirector director, Camera view)
        {
            if (!wanted || !SystemInfo.supportsComputeShaders)
            {
                if (terrain != null) Forget();
                return;
            }
            if (terrain != Game.terrain)
            {
                if (terrain != null) Forget();
                Begin();
            }
            Visit(director);
            if (dirty && Time.unscaledTime >= drawTime) Redraw();
            Carry(view.transform.position);
            if (count == 0) return;
            Vector2 span = swap;
            material.SetVector(haloId, halo);
            material.SetVector(haloFadeId, new Vector4(span.x * 0.6f, span.y * 1.05f, 0f, 0f));
            Shader.SetGlobalVector(fadeId, span);
            Shader.SetGlobalVector(wallId, wall);
            var look = new RenderParams(material) { layer = Layers.world, worldBounds = new Bounds(Vector3.zero, Vector3.one * 4000f), shadowCastingMode = ShadowCastingMode.Off, receiveShadows = false };
            Graphics.RenderPrimitives(look, MeshTopology.Triangles, count * 6);
        }

        static void Visit(LampDirector director)
        {
            int total = LampShade.known.Count;
            int studies = waiting ? 6 : 1;
            bool left = false;
            for (int k = waiting ? Mathf.Min(total, 400) : total / turns + 1; k > 0 && total > 0; k--)
            {
                cursor = (cursor + 1) % total;
                LampShade lamp = LampShade.known[cursor];
                if (lamp == null)
                {
                    LampShade.known.RemoveAt(cursor);
                    dirty = true;
                    return;
                }
                float power = lamp.target != null ? lamp.outline : 0f;
                if (lamp.place == unknown && !lamp.roams && power > dimmest && studies > 0 && Classify(director, lamp)) studies--;
                if (lamp.place == unknown && !lamp.roams && power > dimmest) left = true;
                if (lamp.place != pool) continue;
                lamp.farPower = lamp.farPower <= 0f || power <= 0f ? power : Mathf.Lerp(lamp.farPower, power, 0.25f);
                if (Mathf.Abs(lamp.farPower - lamp.farDrawn) > change * Mathf.Max(lamp.farDrawn, lamp.farPower) && Mathf.Max(lamp.farDrawn, lamp.farPower) > dimmest) dirty = true;
            }
            waiting = left;
        }

        static bool Classify(LampDirector director, LampShade lamp)
        {
            Vector3 spot = lamp.target.transform.position;
            if (lamp.beacon || Deadzone.exists && Deadzone.DarknessAt(spot) > deadDark)
            {
                lamp.Settle(apart);
                return false;
            }
            director.Inspect(lamp);
            lamp.farSeat = spot;
            if (lamp.sheltered && lamp.around >= indoorWalls)
            {
                lamp.Settle(indoor);
                return true;
            }
            float ground = terrain.SurfaceHeight(spot.x, spot.z);
            if (Physics.Raycast(spot + Vector3.down * lowestSeat, Vector3.down, out RaycastHit hit, lamp.reach, Layers.groundMask, QueryTriggerInteraction.Ignore)) ground = Mathf.Max(ground, hit.point.y);
            lamp.farHeight = Mathf.Max(lowestSeat, spot.y - ground);
            lamp.Settle(pool);
            return true;
        }

        static Glow Draw(LampShade lamp, Vector3 spot, float power)
        {
            Light light = lamp.target;
            Color color = light.color.linear;
            Glow glow = default;
            glow.seat = new Vector4(spot.x, spot.y, spot.z, Mathf.Max(poolLeast, lamp.reach));
            glow.color = new Vector4(color.r * power, color.g * power, color.b * power, 1f);
            glow.mark = new Vector4(lamp.farHeight, 1f, Mathf.Clamp(0.24f + 0.1f * Mathf.Sqrt(power), 0.28f, 0.85f), lamp.place == roaming ? 1f : 0f);
            if (light.type != LightType.Spot) return glow;
            float outer = Mathf.Cos(light.spotAngle * 0.5f * Mathf.Deg2Rad);
            float inner = Mathf.Cos(light.innerSpotAngle * 0.5f * Mathf.Deg2Rad);
            float scale = 1f / Mathf.Max(0.001f, inner - outer);
            Vector3 course = light.transform.forward;
            glow.beam = new Vector4(course.x, course.y, course.z, scale);
            glow.mark.y = -outer * scale;
            return glow;
        }

        static void Redraw()
        {
            dirty = false;
            drawTime = Time.unscaledTime + redrawPause;
            still = 0;
            for (int i = 0; i < LampShade.known.Count && still < capacity - 64; i++)
            {
                LampShade lamp = LampShade.known[i];
                if (lamp == null || lamp.place != pool || lamp.target == null) continue;
                lamp.farDrawn = lamp.farPower;
                if (lamp.farPower <= dimmest) continue;
                glows[still++] = Draw(lamp, lamp.farSeat, lamp.farPower);
            }
            if (still > 0) buffer.SetData(glows, 0, 0, still);
            material.SetVector(drawId, new Vector4(-terrain.mapWorldSize * 0.5f, 1f / terrain.mapWorldSize, 0f, 0f));
            commands.Clear();
            commands.SetRenderTarget(map, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store);
            commands.ClearRenderTarget(false, true, Color.clear);
            if (still > 0) commands.DrawProcedural(Matrix4x4.identity, material, 1, MeshTopology.Triangles, still * 6);
            Graphics.ExecuteCommandBuffer(commands);
            Shader.SetGlobalTexture(mapId, map);
            Shader.SetGlobalVector(areaId, new Vector4(-terrain.mapWorldSize * 0.5f, 1f / terrain.mapWorldSize, 1f / side, still > 0 ? 1f : 0f));
        }

        static void Carry(Vector3 eye)
        {
            moving = 0;
            for (int i = 0; i < LampShade.roamers.Count && still + moving < capacity; i++)
            {
                LampShade lamp = LampShade.roamers[i];
                if (lamp == null || !lamp.isLit || lamp.strength < poorest) continue;
                Vector3 spot = lamp.target.transform.position;
                if (lamp.place != roaming) lamp.Settle(roaming);
                if (Deadzone.exists && Deadzone.DarknessAt(spot) > deadDark) continue;
                if ((spot - eye).sqrMagnitude > roamReach * roamReach) continue;
                glows[still + moving++] = Draw(lamp, spot, Mathf.Min(lamp.strength, 12f));
            }
            if (moving > 0) buffer.SetData(glows, still, still, moving);
        }

        internal static float PresenceOf(LampShade lamp)
        {
            if (lamp.place == pool && terrain != null && still > 0)
            {
                Vector2 span = swap;
                return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(span.x, span.y, lamp.distance));
            }
            return terrain != null && lamp.place != roaming && !lamp.beacon && lamp.steadyPower >= 0f ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(indoorStart, indoorEnd, lamp.distance)) : 1f;
        }
    }
}
