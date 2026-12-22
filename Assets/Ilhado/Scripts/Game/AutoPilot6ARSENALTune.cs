using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static class ArsenalTune
    {
        public static int Apply(string path, PlayerAgent player)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path) || ArsenalLibrary.instance == null) return 0;
            int done = 0;
            foreach (string raw in File.ReadAllLines(path))
            {
                string[] words = raw.Split(new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries);
                if (words.Length < 3 || words[0].StartsWith("#")) continue;
                int count = Do(words, player);
                if (count == 0) Debug.LogWarning("[Ajuste] nada com " + raw);
                done += count;
            }
            return done;
        }

        static float F(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static int Do(string[] words, PlayerAgent player)
        {
            switch (words[0])
            {
                case "mat": return Materials(words);
                case "arma": return Set(Game.items.Find(words[1]).weapon, words, 2);
                case "vista": return Set(player.cameraRig.GetComponentInChildren<ViewModel>(true), words, 1);
                case "peca": return Pieces(words);
                case "luz": return Lights(words);
                case "fx": return Particles(words);
                default: return 0;
            }
        }

        static bool Under(Transform at, string name)
        {
            for (; at != null; at = at.parent) if (at.name.StartsWith(name)) return true;
            return false;
        }

        static int Materials(string[] words)
        {
            int count = 0;
            foreach (Material material in Resources.FindObjectsOfTypeAll<Material>())
            {
                if (material.name != words[1] || !material.HasProperty(words[2])) continue;
                if (words.Length == 4) material.SetFloat(words[2], F(words[3]));
                else material.SetVector(words[2], new Vector4(F(words[3]), F(words[4]), F(words[5]), words.Length > 6 ? F(words[6]) : 1f));
                count++;
            }
            return count;
        }

        static int Pieces(string[] words)
        {
            int count = 0;
            foreach (MonoBehaviour piece in Resources.FindObjectsOfTypeAll<MonoBehaviour>())
            {
                if (piece != null && piece.name.StartsWith(words[1]) && piece.GetType().Assembly == typeof(ArsenalTune).Assembly) count += Set(piece, words, 2);
            }
            return count;
        }

        static int Lights(string[] words)
        {
            int count = 0;
            foreach (Light light in Resources.FindObjectsOfTypeAll<Light>())
            {
                if (!Under(light.transform, words[1])) continue;
                light.range = F(words[2]);
                count++;
            }
            return count;
        }

        static int Set(object target, string[] words, int at)
        {
            FieldInfo field = target != null ? target.GetType().GetField(words[at], BindingFlags.Public | BindingFlags.Instance) : null;
            if (field == null) return 0;
            var v = new List<float>();
            for (int i = at + 1; i < words.Length; i++) v.Add(F(words[i]));
            if (field.FieldType == typeof(float)) field.SetValue(target, v[0]);
            else if (field.FieldType == typeof(int)) field.SetValue(target, (int)v[0]);
            else if (field.FieldType == typeof(Vector2)) field.SetValue(target, new Vector2(v[0], v[1]));
            else if (field.FieldType == typeof(Vector3)) field.SetValue(target, new Vector3(v[0], v[1], v[2]));
            else if (field.FieldType == typeof(Color)) field.SetValue(target, new Color(v[0], v[1], v[2], v.Count > 3 ? v[3] : 1f));
            else return 0;
            return 1;
        }

        static int Particles(string[] words)
        {
            int count = 0;
            float a = F(words[4]);
            float b = words.Length > 5 ? F(words[5]) : a;
            foreach (ParticleSystem system in Resources.FindObjectsOfTypeAll<ParticleSystem>())
            {
                if (system.name != words[2] || !Under(system.transform, words[1])) continue;
                ParticleSystem.MainModule main = system.main;
                ParticleSystem.EmissionModule emission = system.emission;
                ParticleSystem.ShapeModule shape = system.shape;
                switch (words[3])
                {
                    case "ritmo": emission.rateOverTime = a; break;
                    case "metro": emission.rateOverDistance = a; break;
                    case "limite": main.maxParticles = (int)a; break;
                    case "conta": emission.SetBurst(0, new ParticleSystem.Burst(0f, (short)a)); break;
                    case "vida": main.startLifetime = new ParticleSystem.MinMaxCurve(a, b); break;
                    case "veloz": main.startSpeed = new ParticleSystem.MinMaxCurve(a, b); break;
                    case "angulo": shape.angle = a; break;
                    case "raio": shape.radius = a; break;
                    case "longo": shape.length = a; break;
                    case "estica": system.GetComponent<ParticleSystemRenderer>().lengthScale = a; break;
                    case "tamanho":
                        float aspect = main.startSize3D ? main.startSizeY.constantMax / Mathf.Max(0.0001f, main.startSizeX.constantMax) : 1f;
                        if (main.startSize3D)
                        {
                            main.startSizeX = new ParticleSystem.MinMaxCurve(a, b);
                            main.startSizeY = new ParticleSystem.MinMaxCurve(a * aspect, b * aspect);
                            main.startSizeZ = new ParticleSystem.MinMaxCurve(a, b);
                        }
                        else main.startSize = new ParticleSystem.MinMaxCurve(a, b);
                        break;
                    case "cor":
                        var first = new Color(a, b, F(words[6]), F(words[7]));
                        main.startColor = words.Length > 11 ? new ParticleSystem.MinMaxGradient(first, new Color(F(words[8]), F(words[9]), F(words[10]), F(words[11]))) : new ParticleSystem.MinMaxGradient(first);
                        break;
                    case "cresce":
                        var keys = new Keyframe[(words.Length - 4) / 2];
                        for (int i = 0; i < keys.Length; i++) keys[i] = new Keyframe(F(words[4 + i * 2]), F(words[5 + i * 2]));
                        ParticleSystem.SizeOverLifetimeModule growth = system.sizeOverLifetime;
                        growth.enabled = true;
                        growth.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(keys));
                        break;
                    default: continue;
                }
                count++;
            }
            return count;
        }
    }
}
