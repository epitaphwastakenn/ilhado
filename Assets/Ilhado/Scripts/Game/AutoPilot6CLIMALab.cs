using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public static partial class AutoPilot6CLIMA
    {
        const string labFlag = "-climaOficina";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void OpenLab()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), labFlag) < 0) return;
            var holder = new GameObject("[Oficina CLIMA]");
            UnityEngine.Object.DontDestroyOnLoad(holder);
            holder.AddComponent<Lab>();
        }

        [NoAutoStaticsCleanup]
        sealed class Lab : MonoBehaviour
        {
            const float idleLimit = 420f;
            const int photoWidth = 960;
            const int photoHeight = 540;

            static string folder;
            static string script;
            static bool withBody;
            DateTime seen;
            float idle;
            float pitch;

            public static void Write(string text)
            {
                if (folder != null) File.AppendAllText(Path.Combine(folder, "oficina.txt"), text + "\n");
            }

            IEnumerator Start()
            {
                script = Option(labFlag, null);
                withBody = false;
                folder = Path.GetDirectoryName(script);
                Directory.CreateDirectory(folder);
                Application.runInBackground = true;
                Application.targetFrameRate = 60;
                AudioListener.volume = 0f;
                Application.logMessageReceived += OnLog;
                Write("oficina aberta");
                while (Game.session == null || Game.ui == null) yield return null;
                yield return new WaitForSeconds(2f);
                yield return Open(int.Parse(Option("-map", "0")));
                while (true)
                {
                    DateTime stamp = File.Exists(script) ? File.GetLastWriteTimeUtc(script) : seen;
                    if (stamp == seen)
                    {
                        idle += Time.unscaledDeltaTime;
                        if (idle > idleLimit) Close("parada tempo demais");
                        yield return null;
                        continue;
                    }
                    seen = stamp;
                    idle = 0f;
                    yield return null;
                    string[] lines = File.ReadAllLines(script);
                    Write("--- roteiro " + stamp.ToString("HH:mm:ss"));
                    foreach (string line in lines)
                    {
                        if (line.Trim().Length == 0 || line.StartsWith("#")) continue;
                        yield return Run(line.Trim().Split(' '));
                    }
                    Write("--- fim " + stamp.ToString("HH:mm:ss"));
                }
            }

            static void OnLog(string message, string trace, LogType type)
            {
                if (type == LogType.Error || type == LogType.Exception) Write("ERRO " + message + "\n" + trace);
            }

            static IEnumerator Open(int map)
            {
                if (Game.session.state != SessionState.Menu)
                {
                    Game.session.Leave();
                    while (Game.session.state != SessionState.Menu) yield return null;
                    yield return new WaitForSeconds(1.5f);
                }
                WorldConfig config = WorldConfig.Default();
                config.worldName = "oficina-clima-" + map;
                config.mapIndex = map;
                config.seed = 7;
                Game.session.port = ushort.Parse(Option("-port", "21950"));
                Write("mundo " + map + " = " + Game.session.HostNew(config));
                float limit = Time.realtimeSinceStartup + 120f;
                while ((Game.localPlayer == null || !Game.worldReady || Game.session.state != SessionState.InGame) && Time.realtimeSinceStartup < limit) yield return null;
                yield return new WaitForSeconds(1.5f);
                player = Game.localPlayer;
                if (player == null) yield break;
                player.vitals.godMode = true;
                Write("no jogo, mapa " + map);
            }

            static float Number(string[] words, int index, float fallback) => words.Length > index && float.TryParse(words[index], NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : fallback;

            IEnumerator Run(string[] words)
            {
                switch (words[0])
                {
                    case "mapa": yield return Open((int)Number(words, 1, 0f)); break;
                    case "hora": SetClock(words[1]); break;
                    case "limpo": Force(WeatherKind.Clear, 0f); break;
                    case "clima":
                        if (WeatherPlan.TryParse(words[1], out WeatherKind kind)) Force(kind, Number(words, 2, 90f), Number(words, 3, 1f), Number(words, 4, 35f));
                        break;
                    case "espera": yield return new WaitForSeconds(Number(words, 1, 1f)); break;
                    case "lugar":
                        if (Seat(words[1], out Vector3 position, out float yaw))
                        {
                            player.motor.Teleport(position + Vector3.up * 0.25f, yaw + Number(words, 2, 0f));
                            OpenDoors(position);
                            pitch = Number(words, 3, 0f);
                        }
                        else Write("sem lugar " + words[1]);
                        break;
                    case "olhar":
                        player.motor.Teleport(player.transform.position, Number(words, 1, 0f));
                        pitch = Number(words, 2, 0f);
                        break;
                    case "terceira":
                        GameInput.SimulatePress(GameButton.Perspective);
                        withBody = !withBody;
                        break;
                    case "foto": Photo(words[1], pitch); break;
                    case "ajuste": Adjust(words[1]); break;
                    case "estado": Write($"{Weather.kind} {Weather.intensity01:0.00} exposto {Weather.exposure01:0.00} cobertura {WeatherLook.cover:0.00} aqui {WeatherLook.thick:0.00} neblina {RenderSettings.fogDensity:0.0000} dentro {Game.dayNight.indoor:0.00} tetos {(weather.look != null && weather.look.roofs != null ? weather.look.roofs.drawCount : -1)} posicao {player.transform.position}"); break;
                    case "prova":
                        good = 0;
                        bad = 0;
                        yield return Prove();
                        Write($"prova: {good} OK, {bad} FALHA");
                        break;
                    case "raio":
                        forced["-climaHoras"] = words.Length > 1 ? words[1] : "noite";
                        forced["-climaLugares"] = words.Length > 2 ? words[2] : "mata";
                        yield return Lightning();
                        break;
                    case "passagem":
                        forced["-climaTipos"] = words[1];
                        forced["-climaLugares"] = words.Length > 2 ? words[2] : "mirante";
                        forced["-climaHoras"] = words.Length > 3 ? words[3] : "dia";
                        forced["-climaPasso"] = words.Length > 4 ? words[4] : "4";
                        yield return Passage();
                        break;
                    case "atualiza":
                        Reload(words.Length > 1 ? words[1] : "Weather");
                        yield return null;
                        break;
                    case "pacote":
                        Swap(words[1]);
                        yield return null;
                        break;
                    case "construir": Leave(words.Length > 1 && words[1] == "tudo" ? 2 : 1); break;
                    case "recomecar": Leave(words.Length > 1 && words[1] == "tudo" ? 4 : 3); break;
                    case "sair": Close("pedido"); break;
                }
            }

            static void Reload(string prefix)
            {
                #if UNITY_EDITOR
                foreach (string pattern in new[] { "*.hlsl", "*.shader" })
                {
                    foreach (string root in new[] { "Assets/Ilhado/ShadersFx", "Assets/Ilhado/Shaders" })
                    {
                        foreach (string path in Directory.GetFiles(root, prefix + pattern)) UnityEditor.AssetDatabase.ImportAsset(path.Replace('\\', '/'), UnityEditor.ImportAssetOptions.ForceUpdate);
                    }
                }
                Write("shaders recarregados: " + prefix);
                #endif
            }

            static void Swap(string path)
            {
                AssetBundle bundle = AssetBundle.LoadFromFile(path);
                if (bundle == null || weather.look == null)
                {
                    Write("sem pacote " + path);
                    return;
                }
                var shaders = new Dictionary<string, Shader>();
                foreach (Shader shader in bundle.LoadAllAssets<Shader>()) shaders[shader.name] = shader;
                var materials = new List<Material> { weather.look.heightMaterial };
                foreach (MeshRenderer layer in weather.look.GetComponentsInChildren<MeshRenderer>(true)) materials.Add(layer.sharedMaterial);
                foreach (GameObject bolt in WeatherLibrary.instance.bolts) materials.Add(bolt.GetComponentInChildren<MeshRenderer>(true).sharedMaterial);
                int count = 0;
                foreach (Material material in materials)
                {
                    if (material == null || !shaders.TryGetValue(material.shader.name, out Shader fresh)) continue;
                    material.shader = fresh;
                    count++;
                }
                bundle.Unload(false);
                Write("shaders trocados: " + count);
            }

            static void Leave(int stage)
            {
                Write("fim do jogo, etapa " + stage);
                #if UNITY_EDITOR
                UnityEditor.SessionState.SetInt("climaConstruir", stage);
                UnityEditor.EditorApplication.isPlaying = false;
                #endif
            }

            static void Close(string reason)
            {
                Write("fechando: " + reason);
                #if UNITY_EDITOR
                UnityEditor.EditorApplication.Exit(0);
                #else
                Application.Quit();
                #endif
            }

            public static void Photo(string name) => Photo(name, 0f);

            static void Photo(string name, float pitch)
            {
                Camera source = Game.localPlayer != null ? Game.localPlayer.cameraRig.worldCamera : null;
                if (source == null) return;
                var holder = new GameObject("FotoCLIMA");
                var view = holder.AddComponent<Camera>();
                view.CopyFrom(source);
                view.cullingMask &= withBody ? ~Layers.viewModelMask : ~(Layers.viewModelMask | Layers.playerMask);
                view.transform.SetPositionAndRotation(source.transform.position, source.transform.rotation * Quaternion.Euler(pitch, 0f, 0f));
                view.fieldOfView = 70f;
                view.enabled = false;
                var data = holder.AddComponent<UniversalAdditionalCameraData>();
                data.renderPostProcessing = true;
                var texture = new RenderTexture(photoWidth, photoHeight, 24, RenderTextureFormat.ARGB32);
                var image = new Texture2D(photoWidth, photoHeight, TextureFormat.RGB24, false);
                RenderTexture active = RenderTexture.active;
                try
                {
                    view.targetTexture = texture;
                    view.Render();
                    RenderTexture.active = texture;
                    image.ReadPixels(new Rect(0f, 0f, photoWidth, photoHeight), 0, 0);
                    File.WriteAllBytes(Path.Combine(folder, name + ".png"), image.EncodeToPNG());
                    Write("foto " + name);
                }
                finally
                {
                    RenderTexture.active = active;
                    view.targetTexture = null;
                    texture.Release();
                    Destroy(texture);
                    Destroy(image);
                    Destroy(holder);
                }
            }
        }
    }
}
