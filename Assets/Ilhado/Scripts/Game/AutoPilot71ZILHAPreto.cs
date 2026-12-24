using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot71ZILHAPreto
    {
        const int wide = 160;
        const int tall = 90;
        const int blockLimit = 14;
        const byte darkest = 4;

        sealed class Stand : MonoBehaviour
        {
            [System.NonSerialized] public Vector3 eye;
            [System.NonSerialized] public Vector3 aim;

            void LateUpdate()
            {
                PlayerAgent player = Game.localPlayer;
                if (player != null && player.cameraRig != null && player.cameraRig.worldCamera != null) player.cameraRig.worldCamera.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(aim));
            }
        }

        static readonly bool[] dark = new bool[wide * tall];
        static RenderTexture small;
        static Texture2D copy;

        public static void Register()
        {
            small = null;
            copy = null;
            AutoPilot.RegisterMode("marulhoPreto", (pilot, player, t) =>
            {
                if (t > 1f && pilot.Once("pretoStart")) pilot.StartCoroutine(Hunt(pilot, player));
            });
        }

        static string Argument(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static int Blocks(RenderTexture source)
        {
            if (small == null)
            {
                small = new RenderTexture(wide, tall, 0, RenderTextureFormat.ARGB32) { filterMode = FilterMode.Point };
                copy = new Texture2D(wide, tall, TextureFormat.RGBA32, false);
            }
            FilterMode before = source.filterMode;
            source.filterMode = FilterMode.Point;
            Graphics.Blit(source, small);
            source.filterMode = before;
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = small;
            copy.ReadPixels(new Rect(0, 0, wide, tall), 0, 0, false);
            RenderTexture.active = active;
            Color32[] pixels = copy.GetPixels32();
            for (int i = 0; i < pixels.Length; i++) dark[i] = pixels[i].r <= darkest && pixels[i].g <= darkest && pixels[i].b <= darkest;
            int count = 0;
            for (int y = 1; y < tall - 1; y++)
            {
                for (int x = 1; x < wide - 1; x++)
                {
                    int i = y * wide + x;
                    if (dark[i] && dark[i - 1] && dark[i + 1] && dark[i - wide] && dark[i + wide]) count++;
                }
            }
            return count;
        }

        static int Again(Camera view)
        {
            view.Render();
            return Blocks(view.targetTexture);
        }

        static void Save(RenderTexture source, string path)
        {
            var image = new Texture2D(source.width, source.height, TextureFormat.RGB24, false);
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = source;
            image.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
            RenderTexture.active = active;
            File.WriteAllBytes(path, image.EncodeToPNG());
            Object.Destroy(image);
        }

        static string Describe(Renderer renderer)
        {
            string path = renderer.name;
            for (Transform up = renderer.transform.parent; up != null && path.Length < 90; up = up.parent) path = up.name + "/" + path;
            Material material = renderer.sharedMaterial;
            return $"{renderer.GetType().Name} {path} material={(material != null ? material.name : "-")} shader={(material != null && material.shader != null ? material.shader.name : "-")} caixa={renderer.bounds.center:0.0} {renderer.bounds.size:0.0}";
        }

        static string Blame(Camera view)
        {
            if (Again(view) < blockLimit) return "não repetiu no mesmo quadro";
            var suspects = new List<Renderer>();
            foreach (Renderer renderer in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude)) if (renderer.enabled && !renderer.forceRenderingOff) suspects.Add(renderer);
            foreach (Renderer renderer in suspects) renderer.forceRenderingOff = true;
            int without = Again(view);
            foreach (Renderer renderer in suspects) renderer.forceRenderingOff = false;
            if (without >= blockLimit) return "continua sem nenhum objeto: é efeito de tela";
            while (suspects.Count > 1)
            {
                int half = suspects.Count / 2;
                for (int i = 0; i < half; i++) suspects[i].forceRenderingOff = true;
                bool cured = Again(view) < blockLimit;
                for (int i = 0; i < half; i++) suspects[i].forceRenderingOff = false;
                if (cured) suspects.RemoveRange(half, suspects.Count - half);
                else suspects.RemoveRange(0, half);
            }
            suspects[0].forceRenderingOff = true;
            bool proven = Again(view) < blockLimit;
            suspects[0].forceRenderingOff = false;
            return (proven ? "CULPADO " : "duvida ") + Describe(suspects[0]);
        }

        static bool Muted(Renderer renderer, int phase)
        {
            Material material = renderer.sharedMaterial;
            string shader = material != null && material.shader != null ? material.shader.name : string.Empty;
            bool drops = shader == "Ilhado/DeepDrop";
            if (phase == 1) return drops;
            if (phase == 2) return renderer is ParticleSystemRenderer && !drops;
            if (phase == 3) return renderer is SkinnedMeshRenderer;
            if (phase == 4) return renderer.GetComponentInParent<Enemy>() != null;
            return phase == 5 && renderer is ParticleSystemRenderer;
        }

        static IEnumerator Compare(AutoPilot pilot, PlayerAgent player, float seconds)
        {
            string[] names = { "nada desligado", "só as gotas negras desligadas", "todas as partículas menos as gotas negras desligadas", "malhas com ossos desligadas", "criaturas desligadas", "todas as partículas desligadas" };
            string plan = Argument("-pretoFases", "012345");
            Stand stand = new GameObject("[Olho preto]").AddComponent<Stand>();
            Camera view = player.cameraRig.worldCamera;
            var end = new WaitForEndOfFrame();
            var off = new HashSet<Renderer>();
            var frames = new int[names.Length];
            var bad = new int[names.Length];
            int turns = 3;
            for (int round = 0; round < turns; round++)
            {
                foreach (char letter in plan)
                {
                    int phase = letter - '0';
                    int count = 0;
                    for (float t = 0f; t < seconds / (turns * plan.Length); t += Time.unscaledDeltaTime)
                    {
                        if (count++ % 15 == 0)
                        {
                            foreach (Renderer renderer in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
                            {
                                if (renderer.forceRenderingOff || !Muted(renderer, phase)) continue;
                                renderer.forceRenderingOff = true;
                                off.Add(renderer);
                            }
                        }
                        float turn = Time.unscaledTime * 0.55f;
                        Vector3 local = new Vector3(Mathf.Sin(turn) * 10.5f, 1.85f, Mathf.Cos(turn) * 10.5f);
                        stand.eye = Deadzone.World(local);
                        stand.aim = Quaternion.Euler(Mathf.Sin(Time.unscaledTime * 1.7f) * 34f - 6f, Time.unscaledTime * 97f, 0f) * Vector3.forward;
                        player.motor.Teleport(Deadzone.World(local + Vector3.up * -1.6f) - stand.aim.normalized * 4f, 0f);
                        yield return end;
                        if (count < 4 || view.targetTexture == null) continue;
                        frames[phase]++;
                        if (Blocks(view.targetTexture) >= 60) bad[phase]++;
                    }
                    foreach (Renderer renderer in off) if (renderer != null) renderer.forceRenderingOff = false;
                    off.Clear();
                }
            }
            foreach (int phase in plan.Select(letter => letter - '0')) pilot.Note($"COMPARA {names[phase]}: {bad[phase]} de {frames[phase]}");
            pilot.Leave();
        }

        static IEnumerator Hunt(AutoPilot pilot, PlayerAgent player)
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pretoCompara") >= 0)
            {
                player.vitals.godMode = true;
                Game.ui.hud.gameObject.SetActive(false);
                yield return Compare(pilot, player, float.Parse(Argument("-pretoSegundos", "150"), System.Globalization.CultureInfo.InvariantCulture));
                yield break;
            }
            float seconds = float.Parse(Argument("-pretoSegundos", "150"), System.Globalization.CultureInfo.InvariantCulture);
            string folder = Argument("-shots", ".");
            player.vitals.godMode = true;
            Game.ui.hud.gameObject.SetActive(false);
            Stand stand = new GameObject("[Olho preto]").AddComponent<Stand>();
            Vector3[] rings = { new Vector3(0f, 1.85f, 0f), new Vector3(0f, 1.85f, 26f), new Vector3(-11f, 1.85f, 26f), new Vector3(0f, 6.05f, 0f) };
            float[] radii = { 10.5f, 3.6f, 3.8f, 12.8f };
            var blamed = new Dictionary<string, int>();
            Camera view = player.cameraRig.worldCamera;
            var end = new WaitForEndOfFrame();
            DeadzoneSet set = Deadzone.set;
            bool central = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pretoCentro") >= 0;
            int stops = central ? 0 : set.views.Length;
            float each = seconds * (central ? 1f : 0.5f) / rings.Length;
            float brief = seconds * 0.5f / Mathf.Max(1, stops);
            int frames = 0;
            int bad = 0;
            int hunted = 0;
            int saved = 0;
            int raw = 0;
            var vast = new HashSet<string>();
            for (int s = 0; s < rings.Length + stops; s++)
            {
                bool ring = s < rings.Length;
                DeadzoneSet.Spot spot = ring ? default : set.views[s - rings.Length];
                int before = bad;
                int first = frames;
                for (float t = 0f; t < (ring ? each : brief); t += Time.unscaledDeltaTime)
                {
                    float turn = t * 0.55f;
                    Vector3 local = ring ? rings[s] + new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn)) * radii[s] : spot.position;
                    stand.eye = Deadzone.World(local);
                    stand.aim = ring ? Quaternion.Euler(Mathf.Sin(t * 1.7f) * 34f - 6f, t * 97f, 0f) * Vector3.forward : Deadzone.World(spot.position + Quaternion.Euler(Mathf.Sin(t * 9f) * 14f + 4f, spot.yaw + Mathf.Sin(t * 5f) * 45f, 0f) * Vector3.forward) - stand.eye;
                    player.motor.Teleport(Deadzone.World(local + Vector3.up * -1.6f) - stand.aim.normalized * 4f, 0f);
                    yield return end;
                    if (t < 0.25f || view.targetTexture == null) continue;
                    frames++;
                    if (frames % 40 == 0)
                    {
                        foreach (Renderer renderer in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
                        {
                            Vector3 size = renderer.bounds.size;
                            if (!renderer.enabled || !renderer.isVisible || renderer is MeshRenderer || size.x + size.y + size.z < 60f) continue;
                            if (vast.Add(renderer.name) && vast.Count < 30) pilot.Note("ENORME " + Describe(renderer));
                        }
                    }
                    int blocks = Blocks(view.targetTexture);
                    if (blocks < blockLimit) continue;
                    bad++;
                    if (raw < 24 && blocks >= 100)
                    {
                        Save(view.targetTexture, Path.Combine(folder, $"cru_{raw:00}.png"));
                        pilot.Note($"cru_{raw++:00} bloco {blocks} de novo {Again(view)} {Again(view)} {Again(view)} olho {local:0.0} mira {stand.aim:0.00} sol {RenderSettings.sun.transform.forward:0.00} luz {RenderSettings.sun.intensity:0.00}");
                    }
                    if (hunted >= 120) continue;
                    hunted++;
                    string blame = Blame(view);
                    string key = blame.Contains(" caixa=") ? blame.Substring(0, blame.IndexOf(" caixa=")) : blame;
                    if (!blamed.TryGetValue(key, out int times))
                    {
                        pilot.Note($"preto_{saved:00} lugar {(ring ? "volta " + s : spot.kind)} bloco {blocks}: {blame}");
                        Again(view);
                        Save(view.targetTexture, Path.Combine(folder, $"preto_{saved++:00}.png"));
                    }
                    blamed[key] = times + 1;
                }
                if (bad > before) pilot.Note($"lugar {(ring ? "volta " + s : spot.kind)}: {bad - before} de {frames - first}");
            }
            pilot.Note($"PRETO {bad} de {frames} quadros");
            foreach (KeyValuePair<string, int> pair in blamed) pilot.Note($"x{pair.Value} {pair.Key}");
            pilot.Leave();
        }
    }
}
