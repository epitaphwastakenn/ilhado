using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71ALTAR
    {
        static AutoPilot pilot;
        static PlayerAgent player;
        static bool running;
        static int good;
        static int bad;
        static ChallengeAltar altar;
        static Vector2 steer;
        static readonly List<Vector3[]> shells = new List<Vector3[]>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            pilot = null;
            player = null;
            altar = null;
            running = false;
            steer = Vector2.zero;
            good = 0;
            bad = 0;
            shells.Clear();
            Mode("altarFotos", Photos);
            Mode("altarCaminhada", Walk);
            Mode("altarGigantes", Giants);
            Mode("altarTudo", Everything);
        }

        static IEnumerator Everything()
        {
            Survey();
            yield return Photos();
            yield return Walk();
            yield return Giants();
        }

        static void Survey()
        {
            var trees = new List<Obstacle>();
            int crowded = 0;
            for (int i = 0; i < ChallengeAltar.all.Count; i++)
            {
                altar = ChallengeAltar.all[i];
                for (int k = 0; k < 3; k++)
                {
                    Game.terrain.QueryObstacles(altar.SpawnSpot(k), 1.6f, trees);
                    if (trees.Count > 0) crowded++;
                }
            }
            Check(ChallengeAltar.all.Count == AltarSystem.altarCount, $"{ChallengeAltar.all.Count} altares no mapa");
            Check(crowded == 0, $"{crowded} círculos de gigante com árvore ou pedra");
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) => Drive(current, agent, t, script));

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> script)
        {
            GameInput.simulatedMove = steer;
            if (t < 2f || running) return;
            running = true;
            pilot = current;
            player = agent;
            pilot.Once("timeout");
            current.StartCoroutine(Whole(script()));
        }

        static IEnumerator Whole(IEnumerator script)
        {
            player.vitals.godMode = true;
            Quiet();
            yield return script;
            pilot.Note($"ALTAR total: {good} OK, {bad} FALHA");
            yield return new WaitForSeconds(0.5f);
            pilot.Leave();
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            Tell((condition ? "OK " : "FALHA ") + text);
        }

        static void Tell(string text)
        {
            pilot.Note(text);
            System.IO.File.AppendAllText(System.IO.Path.Combine(pilot.shotFolder, "altar.txt"), text + "\n");
        }

        static string Option(string flag, string fallback)
        {
            string[] words = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(words, "-" + flag);
            return index >= 0 && index + 1 < words.Length ? words[index + 1] : fallback;
        }

        static void Quiet()
        {
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) camp.enabled = false;
            Game.enemies.roamerInterval = 100000f;
            Game.enemies.roamerFirstDelay = 100000f;
            IReadOnlyList<Enemy> all = Game.enemies.active;
            for (int i = all.Count - 1; i >= 0; i--) if (i < all.Count && all[i] != null && all[i].IsSpawned) all[i].NetworkObject.Despawn(true);
        }

        static void SetClock(bool night)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + 0.4f * world.nightLength.Value : 0.35f * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static float Yaw(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        static Vector3 Local(float degrees, float distance, float height) => altar.transform.position + altar.transform.rotation * Quaternion.Euler(0f, degrees, 0f) * Vector3.forward * distance + Vector3.up * height;

        static Vector3 Floor(Vector3 point)
        {
            if (Physics.Raycast(new Vector3(point.x, altar.transform.position.y + 1.7f, point.z), Vector3.down, out RaycastHit hit, 30f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return hit.point;
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static IEnumerator Visit(int index)
        {
            altar = ChallengeAltar.all[index];
            player.motor.Teleport(Floor(Local(60f, 9f, 0f)) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(1.2f);
            shells.Clear();
            foreach (GameObject stone in altar.stones)
            {
                if (stone == null || !stone.activeInHierarchy) continue;
                foreach (MeshFilter filter in stone.GetComponentsInChildren<MeshFilter>()) AddShell(filter);
            }
        }

        static void AddShell(MeshFilter filter)
        {
            Mesh mesh = filter.sharedMesh;
            if (mesh == null) return;
            if (!mesh.isReadable)
            {
                pilot.Note("malha fechada para leitura: " + mesh.name);
                return;
            }
            Vector3[] points = mesh.vertices;
            int[] triangles = mesh.triangles;
            var shell = new Vector3[triangles.Length];
            for (int i = 0; i < triangles.Length; i++) shell[i] = filter.transform.TransformPoint(points[triangles[i]]);
            shells.Add(shell);
        }

        static float Winding(Vector3 point)
        {
            double sum = 0d;
            for (int s = 0; s < shells.Count; s++)
            {
                Vector3[] shell = shells[s];
                for (int i = 0; i < shell.Length; i += 3)
                {
                    Vector3 a = shell[i] - point;
                    Vector3 b = shell[i + 1] - point;
                    Vector3 c = shell[i + 2] - point;
                    float la = a.magnitude;
                    float lb = b.magnitude;
                    float lc = c.magnitude;
                    float top = Vector3.Dot(a, Vector3.Cross(b, c));
                    float bottom = la * lb * lc + Vector3.Dot(a, b) * lc + Vector3.Dot(b, c) * la + Vector3.Dot(c, a) * lb;
                    sum += System.Math.Atan2(top, bottom) * 2d;
                }
            }
            return (float)(sum / (4d * System.Math.PI));
        }

        static bool Buried(Vector3 point) => Physics.CheckSphere(point, 0.95f, Layers.worldMask, QueryTriggerInteraction.Ignore) && Mathf.Abs(Winding(point)) > 0.5f;

        static bool LensBuried(Vector3 eye)
        {
            const float reach = 0.1f;
            if (Buried(eye)) return true;
            for (int i = 0; i < 6; i++) if (Buried(eye + Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * reach)) return true;
            return false;
        }
    }
}
