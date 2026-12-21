using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class CaveLighting : MonoBehaviour
    {
        readonly List<Renderer> targets = new List<Renderer>();
        readonly List<float> factors = new List<float>();
        readonly List<Vector3> openings = new List<Vector3>();
        readonly SphericalHarmonicsL2[] probes = new SphericalHarmonicsL2[1];
        MaterialPropertyBlock block;
        Color applied = new Color(-1f, -1f, -1f, 1f);

        public void Add(Renderer target, float factor, Vector3 opening)
        {
            if (target == null) return;
            target.lightProbeUsage = LightProbeUsage.CustomProvided;
            targets.Add(target);
            factors.Add(factor);
            openings.Add(opening.sqrMagnitude > 0.0001f ? opening.normalized : Vector3.up);
            Apply(targets.Count - 1, Ambient());
        }

        void LateUpdate()
        {
            Color ambient = Ambient();
            if (Mathf.Abs(ambient.r - applied.r) + Mathf.Abs(ambient.g - applied.g) + Mathf.Abs(ambient.b - applied.b) < 0.003f) return;
            applied = ambient;
            for (int i = 0; i < targets.Count; i++) Apply(i, ambient);
        }

        static Color Ambient()
        {
            Color ambient = Game.dayNight != null ? Game.dayNight.caveAmbient : RenderSettings.ambientEquatorColor;
            return QualitySettings.activeColorSpace == ColorSpace.Linear ? ambient.linear : ambient;
        }

        void Apply(int index, Color ambient)
        {
            Renderer target = targets[index];
            if (target == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            float factor = factors[index];
            var probe = new SphericalHarmonicsL2();
            probe.AddAmbientLight(ambient * (factor * 0.5f));
            probe.AddDirectionalLight(openings[index], ambient, factor * 0.95f);
            probe.AddDirectionalLight(Vector3.up, ambient, factor * 0.35f);
            probes[0] = probe;
            block.Clear();
            block.CopySHCoefficientArraysFrom(probes);
            target.SetPropertyBlock(block);
        }
    }
}
