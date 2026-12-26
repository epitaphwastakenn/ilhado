using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public partial class DayNightCycle
    {
        void ApplyCavern(DayNightColors colors)
        {
            CavernMood mood = CavernSky.Look(nightBlend);
            Vector3 eye = CavernSky.Eye();
            float dark = 1f - Mathf.Pow(1f - nightBlend, 1.8f);
            moonlight = 1f;
            if (sun != null)
            {
                sun.transform.rotation = Quaternion.LookRotation(-CavernMood.ToLight(eye));
                Shine(mood.sun, mood.sunPower, mood.shadow);
            }
            Color region = CavernSky.Region(eye);
            Color sky = mood.sky * region;
            Color equator = mood.equator * region;
            Color ground = mood.ground * region;
            caveAmbient = sky * 0.25f + equator * 0.5f + ground * 0.25f;
            float room = Mathf.Lerp(1f, Mathf.Lerp(indoorDayAmbient, indoorNightAmbient, nightBlend) + 0.12f, indoor * (1f - caveDarkness));
            float dim = Mathf.Lerp(1f, caveAmbientFloor, caveDarkness) * room;
            sky *= dim;
            equator *= dim;
            ground *= dim;
            if (Differs(RenderSettings.ambientSkyColor, sky)) RenderSettings.ambientSkyColor = sky;
            if (Differs(RenderSettings.ambientEquatorColor, equator)) RenderSettings.ambientEquatorColor = equator;
            if (Differs(RenderSettings.ambientGroundColor, ground)) RenderSettings.ambientGroundColor = ground;
            if (caveVolume != null) caveVolume.weight = caveDarkness;
            if (Differs(RenderSettings.fogColor, mood.fog)) RenderSettings.fogColor = mood.fog;
            RenderSettings.fogDensity = mood.fogDensity;
            TintNight(dark);
            if (skyInstance != null)
            {
                Dye(skyTintId, colors.nightSkyTint);
                Dye(groundColorId, Color.black);
                if (skyInstance.GetFloat(exposureId) != 0.01f) skyInstance.SetFloat(exposureId, 0.01f);
            }
            CavernSky.Push(nightBlend, UniversalRenderPipeline.asset != null ? UniversalRenderPipeline.asset.shadowDistance : 120f);
            WeatherLook.Apply(this, colors);
        }
    }
}
