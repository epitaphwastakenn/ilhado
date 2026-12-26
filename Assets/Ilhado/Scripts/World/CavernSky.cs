using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CavernSky
    {
        const int limit = 12;
        const float clockWrap = 5400f;

        static readonly int airId = Shader.PropertyToID("_CavernAir");
        static readonly int airShapeId = Shader.PropertyToID("_CavernAirShape");
        static readonly int hazeLowId = Shader.PropertyToID("_CavernHazeLow");
        static readonly int hazeHighId = Shader.PropertyToID("_CavernHazeHigh");
        static readonly int mistId = Shader.PropertyToID("_CavernMistTint");
        static readonly int spotsId = Shader.PropertyToID("_CavernGlowSpots");
        static readonly int tintsId = Shader.PropertyToID("_CavernGlowTints");
        static readonly int formsId = Shader.PropertyToID("_CavernGlowForms");
        static readonly int countId = Shader.PropertyToID("_CavernGlowCount");
        static readonly int lightId = Shader.PropertyToID("_CavernLight");
        static readonly int veilMoodId = Shader.PropertyToID("_CavernVeilMood");
        static readonly int veilBodyId = Shader.PropertyToID("_CavernVeilBody");
        static readonly int veilSizeId = Shader.PropertyToID("_CavernVeilSize");
        static readonly int starMoodId = Shader.PropertyToID("_CavernStarMood");
        static readonly int groundId = Shader.PropertyToID("_GroundCave");

        static readonly Vector4[] spots = new Vector4[limit];
        static readonly Vector4[] tints = new Vector4[limit];
        static readonly Vector4[] forms = new Vector4[limit];
        static readonly Vector4[] nearSpots = new Vector4[limit];
        static readonly Vector4[] nearForms = new Vector4[limit];
        static TerrainShape placed;
        static int count;
        static bool pushed;

        public static CavernMood mood { get; private set; } = CavernMood.high;
        public static bool active => Game.terrain != null && Game.terrain.hasCeiling;
        public static float clock => (float)(FireWind.Clock() % clockWrap);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            placed = null;
            count = 0;
            pushed = false;
            Rest();
        }

        static void Rest()
        {
            Shader.SetGlobalVector(airId, Vector4.zero);
            Shader.SetGlobalVector(groundId, Vector4.zero);
            Shader.SetGlobalVector(countId, Vector4.zero);
            Shader.SetGlobalVector(lightId, Vector4.zero);
        }

        public static void Leave()
        {
            if (!pushed) return;
            pushed = false;
            Rest();
        }

        public static CavernMood Look(float blend)
        {
            float t = Mathf.Clamp01(blend);
            mood = CavernMood.Blend(CavernMood.high, CavernMood.low, t * t * (3f - 2f * t));
            return mood;
        }

        public static Vector3 Eye()
        {
            Camera view = Game.pixels != null ? Game.pixels.sourceCamera : null;
            if (view != null) return view.transform.position;
            return Game.localPlayer != null ? Game.localPlayer.transform.position : new Vector3(200f, 10f, 0f);
        }

        public static Color Region(Vector3 eye)
        {
            var sum = new Vector3(1f, 1f, 1f);
            TerrainShape shape = Game.terrain.shape;
            sum = Vector3.Lerp(sum, new Vector3(0.9f, 1.12f, 0.96f), shape.FungusAt(eye.x, eye.z) * 0.8f);
            sum = Vector3.Lerp(sum, new Vector3(1.14f, 0.92f, 1.16f), shape.GeodeAt(eye.x, eye.z) * 0.8f);
            sum = Vector3.Lerp(sum, new Vector3(1.4f, 0.78f, 0.78f), shape.NadirAt(eye.x, eye.z) * 0.7f);
            return new Color(sum.x, sum.y, sum.z, 1f);
        }

        public static void Push(float night, float shadowReach)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !active) return;
            TerrainShape shape = Game.terrain.shape;
            if (placed != shape)
            {
                placed = shape;
                count = CavernMood.Place(shape, spots, forms);
            }
            pushed = true;
            CavernRoof.Push();
            float time = clock;
            float beat = 1f + 0.06f * Mathf.Sin(time * 0.42f) + 0.04f * Mathf.Sin(time * 0.97f + 1f);
            int shown = Gather(GraphicsOptions.Look(GraphicsOptions.sky));
            for (int i = 0; i < shown; i++) tints[i] = CavernMood.TintOf((int)nearForms[i].z, night, nearForms[i].z < 2f ? beat : 1f);
            CavernMood now = mood;
            Shader.SetGlobalVector(airId, new Vector4(1f, now.density, now.mistDensity, now.mistHeight));
            Shader.SetGlobalVector(airShapeId, new Vector4(now.clear, shape.seaLevel, now.patch, time));
            Shader.SetGlobalVector(hazeLowId, new Vector4(now.hazeLow.x, now.hazeLow.y, now.hazeLow.z, shape.seaLevel + now.hazeHeights.x));
            Shader.SetGlobalVector(hazeHighId, new Vector4(now.hazeHigh.x, now.hazeHigh.y, now.hazeHigh.z, shape.seaLevel + now.hazeHeights.y));
            Shader.SetGlobalVector(mistId, now.mist);
            Shader.SetGlobalVectorArray(spotsId, nearSpots);
            Shader.SetGlobalVectorArray(tintsId, tints);
            Shader.SetGlobalVectorArray(formsId, nearForms);
            Shader.SetGlobalVector(countId, new Vector4(shown, 1.6f, now.dust, now.shaft));
            Shader.SetGlobalVector(lightId, new Vector4(0f, shape.seaLevel + CavernMood.veilHeight, 0f, Mathf.Max(20f, shadowReach)));
            Shader.SetGlobalVector(veilMoodId, new Vector4(now.veil.x * beat, now.veil.y * beat, now.veil.z * beat, now.veil.w));
            Shader.SetGlobalVector(veilBodyId, now.mirror * beat);
            Shader.SetGlobalVector(veilSizeId, new Vector4(27f, 112f, 205f, 95f));
            Shader.SetGlobalVector(starMoodId, new Vector4(now.stars.x, now.stars.y, 0f, 0f));
            Shader.SetGlobalVector(groundId, new Vector4(1f, 0.72f, now.earth, 0f));
        }

        static int Gather(int level)
        {
            int most = level >= 2 ? count : Mathf.Min(count, level == 1 ? 6 : 4);
            for (int i = 0; i < count; i++)
            {
                nearSpots[i] = spots[i];
                nearForms[i] = forms[i];
            }
            if (most >= count) return count;
            Vector3 eye = Eye();
            for (int i = 2; i < most; i++)
            {
                int best = i;
                float least = float.MaxValue;
                for (int k = i; k < count; k++)
                {
                    float away = ((Vector3)nearSpots[k] - eye).sqrMagnitude;
                    if (away >= least) continue;
                    least = away;
                    best = k;
                }
                (nearSpots[i], nearSpots[best]) = (nearSpots[best], nearSpots[i]);
                (nearForms[i], nearForms[best]) = (nearForms[best], nearForms[i]);
            }
            return most;
        }

        public static Vector3 GlowOf(float night) => CavernMood.TintOf(0, night, 7f);
    }
}
