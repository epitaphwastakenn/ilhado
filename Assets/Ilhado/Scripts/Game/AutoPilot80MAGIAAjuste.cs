using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static class MagicTune
    {
        public static void Apply(string text)
        {
            MagicLibrary fx = MagicLibrary.instance;
            if (fx == null || string.IsNullOrEmpty(text)) return;
            var roots = new List<GameObject>();
            foreach (MagicSet set in fx.sets)
            {
                foreach (MagicGear gear in new[] { set.handView, set.handWorld, set.palmView, set.palmWorld }) if (gear != null) roots.Add(gear.gameObject);
            }
            foreach (Component part in new Component[] { fx.lumeTap, fx.lumeHeld, fx.orb, fx.quarrel, fx.shard, fx.stuckQuarrel, fx.meteor, fx.pit, fx.aim, fx.halo }) if (part != null) roots.Add(part.gameObject);
            roots.AddRange(new[] { fx.lumeHit, fx.lumeBurst, fx.lumeFlashView, fx.lumeFlashWorld, fx.quarrelHit, fx.quarrelBurst, fx.quarrelFlashView, fx.quarrelFlashWorld, fx.shardHit, fx.shardBounce, fx.shardFlashView, fx.shardFlashWorld, fx.meteor.blast, fx.pit.blast });
            foreach (string piece in text.Split(';'))
            {
                string[] sides = piece.Split('=');
                if (sides.Length == 2) Tune(roots, sides[0].Trim(), Numbers(sides[1]));
            }
        }

        static float[] Numbers(string text)
        {
            string[] words = text.Split(',');
            var values = new float[words.Length];
            for (int i = 0; i < words.Length; i++) float.TryParse(words[i], NumberStyles.Float, CultureInfo.InvariantCulture, out values[i]);
            return values;
        }

        static void Tune(List<GameObject> roots, string key, float[] value)
        {
            string[] words = key.Split('.');
            foreach (GameObject root in roots)
            {
                if (root == null || !root.name.StartsWith(words[0]) && words[0] != "*") continue;
                string what = words[words.Length - 1];
                string child = words.Length > 2 ? words[1] : null;
                if (what == "lampada" && root.TryGetComponent(out MagicGear gear)) gear.lampRange = new Vector2(value[0], value[1]);
                if (what == "brilho" && root.TryGetComponent(out MagicGear lit)) lit.glowRange = new Vector2(value[0], value[1]);
                if (what == "alfa" || what == "tamanho")
                {
                    foreach (ParticleSystem system in root.GetComponentsInChildren<ParticleSystem>(true))
                    {
                        if (child != null && system.name != child) continue;
                        ParticleSystem.MainModule main = system.main;
                        if (what == "tamanho") main.startSizeMultiplier *= value[0];
                        else
                        {
                            ParticleSystem.MinMaxGradient tint = main.startColor;
                            Color low = tint.colorMin;
                            Color high = tint.colorMax;
                            low.a *= value[0];
                            high.a *= value[0];
                            main.startColor = new ParticleSystem.MinMaxGradient(low, high);
                        }
                    }
                }
                if (what == "luz")
                {
                    foreach (Light light in root.GetComponentsInChildren<Light>(true)) light.intensity *= value[0];
                }
                if (words.Length < 3 || what != "cor" && what != "valor") continue;
                foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
                {
                    Material material = renderer.sharedMaterial;
                    if (material == null || !material.HasProperty(child)) continue;
                    if (what == "valor") material.SetFloat(child, value[0]);
                    else material.SetColor(child, new Color(value[0], value[1], value[2], 1f));
                }
            }
        }
    }
}
