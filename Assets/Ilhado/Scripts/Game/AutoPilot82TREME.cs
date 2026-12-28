using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public static class AutoPilot82TREME
    {
        const int width = 1600;
        const int height = 900;
        const float slide = 0.0025f;

        public static void Register() => AutoPilot.RegisterMode("oficinaTreme", (pilot, player, t) => { if (t > 1.5f && pilot.Once("oficinaTreme")) pilot.StartCoroutine(Tour(pilot, player)); });

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static IEnumerator Tour(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            foreach (string note in AbismoPreview.notes) pilot.Note(note);
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            string folder = Option("-oficinaVistas", ".");
            string only = Option("-oficinaSo", string.Empty);
            string output = Option("-shots", ".");
            var texture = new RenderTexture(width, height, 32, RenderTextureFormat.ARGB32);
            var image = new Texture2D(width, height, TextureFormat.RGBA32, false);
            foreach (string id in Option("-oficinaTreme", string.Empty).Split(','))
            {
                string path = Path.Combine(folder, id + "_vistas.txt");
                if (!File.Exists(path) || !AutoPilot81VISITA.Stand(pilot, id, out AbismoStand stand))
                {
                    pilot.Note("FALHA sem vistas ou sem lugar: " + id);
                    continue;
                }
                yield return new WaitForSeconds(0.5f);
                float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
                int views = 0;
                int spots = 0;
                foreach (string line in File.ReadAllLines(path))
                {
                    string[] view = line.Split(';');
                    if (view.Length < 8 || only.Length > 0 && !view[0].Contains(only)) continue;
                    Vector3 eye = stand.World(new Vector3(side * Number(view[1]), Number(view[2]), Number(view[3])));
                    Vector3 look = stand.World(new Vector3(side * Number(view[4]), Number(view[5]), Number(view[6])));
                    if (view[0].StartsWith("0")) eye.y = Mathf.Max(eye.y, Game.terrain.GetHeight(eye.x, eye.z) + 1.65f);
                    Vector3 way = look - eye;
                    player.ServerTeleport(eye - Vector3.up * 1.65f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                    yield return new WaitForSeconds(views == 0 ? 2f : 0.6f);
                    foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                        foreach (Renderer item in enemy.GetComponentsInChildren<Renderer>()) item.enabled = false;
                    Camera drone = Drone(player, Number(view[7]), texture);
                    float speed = Time.timeScale;
                    Time.timeScale = 0f;
                    yield return null;
                    Quaternion turn = Quaternion.LookRotation(way.sqrMagnitude > 0.01f ? way : Vector3.forward);
                    Vector3 step = turn * Vector3.right * slide;
                    drone.transform.SetPositionAndRotation(eye - step * 2f, turn);
                    for (int i = 0; i < 3; i++) drone.Render();
                    var frames = new Color32[5][];
                    for (int i = 0; i < frames.Length; i++)
                    {
                        drone.transform.position = eye + step * (i - 2);
                        yield return null;
                        drone.Render();
                        frames[i] = Read(texture, image);
                    }
                    drone.transform.position = eye;
                    List<string> found = Blinks(frames, drone, stand, side, out Color32[] marked);
                    Time.timeScale = speed;
                    Object.Destroy(drone.gameObject);
                    foreach (string spot in found) pilot.Note($"PISCA {id} {view[0]} {spot}");
                    if (found.Count > 0)
                    {
                        image.SetPixels32(marked);
                        File.WriteAllBytes(Path.Combine(output, id + "_" + view[0] + ".png"), image.EncodeToPNG());
                    }
                    for (int i = 0; i < frames.Length && Option("-tremeQuadros", string.Empty) == view[0]; i++)
                    {
                        image.SetPixels32(frames[i]);
                        File.WriteAllBytes(Path.Combine(output, id + "_" + view[0] + "_q" + i + ".png"), image.EncodeToPNG());
                    }
                    spots += found.Count;
                    views++;
                    yield return null;
                }
                pilot.Note($"OK treme {id}: {views} vistas, {spots} pontos que piscam");
            }
            pilot.Leave();
        }

        static Camera Drone(PlayerAgent player, float view, RenderTexture texture)
        {
            var holder = new GameObject("TremeCamera");
            var drone = holder.AddComponent<Camera>();
            Camera source = player.cameraRig != null ? player.cameraRig.worldCamera : Camera.main;
            if (source != null) drone.CopyFrom(source);
            drone.fieldOfView = view;
            drone.farClipPlane = 990f;
            drone.enabled = false;
            var data = holder.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;
            data.antialiasing = AntialiasingMode.None;
            drone.targetTexture = texture;
            return drone;
        }

        static Color32[] Read(RenderTexture texture, Texture2D image)
        {
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = texture;
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            RenderTexture.active = active;
            return image.GetPixels32();
        }

        static int Gap(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);

        static List<string> Blinks(Color32[][] frames, Camera drone, AbismoStand stand, float side, out Color32[] marked)
        {
            const int cell = 20;
            int across = width / cell;
            int down = height / cell;
            var count = new int[across * down];
            marked = (Color32[])frames[2].Clone();
            var blink = new bool[width * height];
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    int at = y * width + x;
                    int turns = 0;
                    for (int i = 1; i < frames.Length - 1; i++)
                    {
                        int before = Gap(frames[i - 1][at], frames[i][at]);
                        int after = Gap(frames[i][at], frames[i + 1][at]);
                        if (before > 36 && after > 36 && Gap(frames[i - 1][at], frames[i + 1][at]) < Mathf.Min(before, after) / 3) turns++;
                    }
                    blink[at] = turns > 0;
                }
            }
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    int at = y * width + x;
                    if (!blink[at]) continue;
                    int near = 0;
                    for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if (blink[at + i * width + j]) near++;
                    if (near < 6) continue;
                    count[y / cell * across + x / cell]++;
                    marked[at] = new Color32(255, 0, 255, 255);
                }
            }
            var spots = new List<string>();
            for (int i = 0; i < count.Length; i++)
            {
                if (count[i] < 14) continue;
                var screen = new Vector3((i % across + 0.5f) * cell, (i / across + 0.5f) * cell, 1f);
                Ray ray = drone.ScreenPointToRay(screen);
                bool hit = Physics.Raycast(ray, out RaycastHit wall, 300f);
                Vector3 local = hit ? stand.Local(wall.point) : Vector3.zero;
                string target = hit ? string.Format(CultureInfo.InvariantCulture, "({0:0.0} {1:0.0} {2:0.0}) a {3:0} m", local.x * side, local.y, local.z, wall.distance) : "(sem colisor)";
                spots.Add($"{count[i]} px em {i % across * cell},{height - i / across * cell} {target}");
            }
            return spots;
        }
    }
}
