using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80CIDADELA
    {
        const float eyeHeight = 1.6f;

        public static void Register()
        {
            AutoPilot83FOTO.Boot();
            AbismoPreview.Boot();
            AutoPilot.RegisterMode("cidadelaAlbum", (pilot, player, t) => { if (t > 1.5f && pilot.Once("cidadela")) pilot.StartCoroutine(Prove(pilot, player)); });
            AutoPilot.RegisterMode("cidadelaSobe", (pilot, player, t) => { if (t > 1.5f && pilot.Once("cidadela")) pilot.StartCoroutine(Prove(pilot, player)); });
            AutoPilot.RegisterMode("cidadelaAnda", (pilot, player, t) => { if (t > 1.5f && pilot.Once("cidadela")) pilot.StartCoroutine(Prove(pilot, player)); });
            AutoPilot.RegisterMode("cidadelaCaixa", (pilot, player, t) => { if (t > 1.5f && pilot.Once("cidadela")) pilot.StartCoroutine(Prove(pilot, player)); });
        }

        static string PathOf(Transform item)
        {
            string path = item.name;
            for (Transform up = item.parent; up != null; up = up.parent) path = up.name + "/" + path;
            return path;
        }

        static bool HitsMesh(MeshRenderer renderer, Ray ray, out float distance)
        {
            distance = float.MaxValue;
            if (!renderer.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null || !filter.sharedMesh.isReadable) return false;
            Mesh mesh = filter.sharedMesh;
            Matrix4x4 toLocal = renderer.transform.worldToLocalMatrix;
            Vector3 origin = toLocal.MultiplyPoint3x4(ray.origin);
            Vector3 way = toLocal.MultiplyVector(ray.direction);
            Vector3[] points = mesh.vertices;
            int[] corners = mesh.triangles;
            bool found = false;
            for (int i = 0; i + 2 < corners.Length; i += 3)
            {
                Vector3 a = points[corners[i]], b = points[corners[i + 1]], c = points[corners[i + 2]];
                Vector3 ab = b - a, ac = c - a, p = Vector3.Cross(way, ac);
                float det = Vector3.Dot(ab, p);
                if (Mathf.Abs(det) < 1e-9f) continue;
                Vector3 s = origin - a;
                float u = Vector3.Dot(s, p) / det;
                if (u < 0f || u > 1f) continue;
                Vector3 q = Vector3.Cross(s, ab);
                float v = Vector3.Dot(way, q) / det;
                if (v < 0f || u + v > 1f) continue;
                float t = Vector3.Dot(ac, q) / det;
                if (t <= 0f) continue;
                float world = renderer.transform.localToWorldMatrix.MultiplyVector(way * t).magnitude;
                if (world < distance) distance = world;
                found = true;
            }
            return found;
        }

        static IEnumerator Box(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            SetPhase(Number(Option("-hora", "0.45")));
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            bool mirrored = stand.set != null && stand.set.name.Contains(AbismoLibrary.mirrorSuffix);
            pilot.Note($"peça {stand.set?.name} espelhada={mirrored}");
            Transform own = stand.set != null ? stand.set.transform : null;
            foreach (string[] view in Lines("-cidadelaVistas"))
            {
                float sign = mirrored ? -1f : 1f;
                Vector3 eye = stand.World(new Vector3(sign * Number(view[1]), Number(view[2]), Number(view[3])));
                Vector3 look = stand.World(new Vector3(sign * Number(view[4]), Number(view[5]), Number(view[6])));
                float fov = Number(view[7]);
                Vector3 way = look - eye;
                player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                yield return new WaitForSeconds(1.5f);
                pilot.DroneShot(view[0] + "_0", eye, look, fov, 990f);
                yield return null;
                var probe = new GameObject("Sonda").AddComponent<Camera>();
                probe.enabled = false;
                probe.aspect = 16f / 9f;
                probe.fieldOfView = fov;
                probe.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(way));
                var all = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                for (int k = 8; k + 1 < view.Length; k += 2)
                {
                    Ray ray = probe.ViewportPointToRay(new Vector3(Number(view[k]), 1f - Number(view[k + 1]), 0f));
                    var lines = new List<(float, string)>();
                    foreach (Renderer item in all)
                    {
                        if (!item.bounds.IntersectRay(ray, out float near) || near > 40f) continue;
                        string exact = "caixa";
                        float at = near;
                        if (item is MeshRenderer mesh)
                        {
                            if (HitsMesh(mesh, ray, out float hit)) { exact = "MALHA"; at = hit; }
                            else if (mesh.TryGetComponent(out MeshFilter f) && f.sharedMesh != null && f.sharedMesh.isReadable) continue;
                        }
                        string materials = string.Empty;
                        foreach (Material m in item.sharedMaterials) materials += (m != null ? m.name : "-") + ",";
                        bool mine = own != null && item.transform.IsChildOf(own);
                        string meshName = item.TryGetComponent(out MeshFilter mf) && mf.sharedMesh != null ? $"{mf.sharedMesh.name} lods={mf.sharedMesh.lodCount} legivel={mf.sharedMesh.isReadable}" : item.GetType().Name;
                        if (exact != "MALHA" && near < 0f) continue;
                        lines.Add((at, $"{exact} {at:0.00} m {(item.enabled ? "aceso" : "apagado")} {(mine ? "CIDADELA" : "fora")} {PathOf(item.transform)} [{materials}] {meshName} camada={item.gameObject.layer} b={item.bounds.center} t={item.bounds.size}"));
                    }
                    lines.Sort((x, y) => x.Item1.CompareTo(y.Item1));
                    pilot.Note($"{view[0]} ponto {view[k]},{view[k + 1]}: {lines.Count} no raio");
                    for (int i = 0; i < lines.Count && i < 30; i++) pilot.Note("   " + lines[i].Item2);
                    foreach (RaycastHit hit in Physics.RaycastAll(ray, 40f, ~0, QueryTriggerInteraction.Collide)) pilot.Note($"   colisor {hit.distance:0.00} m {PathOf(hit.collider.transform)}");
                }
                Object.Destroy(probe.gameObject);
                var hidden = new List<Renderer>();
                void Hide(System.Func<Renderer, bool> pick)
                {
                    foreach (Renderer item in all) if (item != null && item.enabled && pick(item)) { item.enabled = false; hidden.Add(item); }
                }
                void Show()
                {
                    foreach (Renderer item in hidden) if (item != null) item.enabled = true;
                    hidden.Clear();
                }
                Hide(item => own == null || !item.transform.IsChildOf(own));
                pilot.DroneShot(view[0] + "_1soCidadela", eye, look, fov, 990f);
                Show();
                Hide(item => !(item is MeshRenderer));
                pilot.DroneShot(view[0] + "_2semParticulas", eye, look, fov, 990f);
                Show();
                Hide(item => own != null && item.transform.IsChildOf(own));
                pilot.DroneShot(view[0] + "_3semCidadela", eye, look, fov, 990f);
                Show();
                yield return null;
            }
        }

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static List<string[]> Lines(string flag)
        {
            var lines = new List<string[]>();
            string path = Option(flag, string.Empty);
            if (!File.Exists(path)) return lines;
            string wanted = Option("-cidadelaSo", string.Empty);
            foreach (string line in File.ReadAllLines(path))
            {
                string[] fields = line.Split(';');
                if (fields.Length < 4) continue;
                if (wanted.Length > 0 && !System.Array.Exists(wanted.Split(','), start => fields[0].StartsWith(start))) continue;
                lines.Add(fields);
            }
            return lines;
        }

        static bool Place(AutoPilot pilot, out AbismoStand stand)
        {
            string id = Option("-cidadelaPeca", "cidadela");
            if (AbismoPlaces.TryStand(id, out stand)) return true;
            pilot.Note("FALHA peça sem lugar: " + id);
            pilot.Leave();
            return false;
        }

        static void SetPhase(float phase)
        {
            WorldState world = Game.world;
            var anchor = typeof(WorldState).GetField("cycleAnchor", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)?.GetValue(world) as Unity.Netcode.NetworkVariable<double>;
            if (anchor == null) return;
            float wanted = phase < 1f ? world.dayLength.Value * phase : world.dayLength.Value + world.nightLength.Value * (phase - 1f);
            anchor.Value += world.cycleTime - wanted;
        }

        static bool Asked(string flag) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), flag) >= 0;

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            foreach (string note in AbismoPreview.notes) pilot.Note(note);
            if (!Place(pilot, out AbismoStand stand)) yield break;
            if (Asked("-cidadelaAlbum")) yield return Album(pilot, player, stand);
            if (Asked("-cidadelaSobe")) yield return Rise(pilot, player, stand);
            if (Asked("-cidadelaAnda")) yield return Walk(pilot, player, stand);
            if (Asked("-cidadelaCaixa")) yield return Box(pilot, player, stand);
            pilot.Leave();
        }

        static Vector3 Spot(AbismoStand stand, string x, string y, string z)
        {
            bool ground = y.StartsWith("t");
            Vector3 world = stand.World(new Vector3(Number(x), ground ? 0f : Number(y), Number(z)));
            if (ground) world.y = Game.terrain.GetHeight(world.x, world.z) + Number(y.Substring(1));
            return world;
        }

        static IEnumerator Album(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            SetPhase(Number(Option("-hora", "0.45")));
            float far = Number(Option("-cidadelaLonge", "990"));
            List<string[]> views = Lines("-cidadelaVistas");
            if (Asked("-cidadelaVazia")) Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            if (Asked("-cidadelaPortas")) pilot.Note($"portas abertas: {OpenDoors(stand.position, 140f)}");
            foreach (string[] view in views)
            {
                Vector3 eye = Spot(stand, view[1], view[2], view[3]);
                Vector3 look = Spot(stand, view[4], view[5], view[6]);
                Vector3 way = look - eye;
                player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                yield return new WaitForSeconds(1.3f);
                if (Asked("-cidadelaVazia"))
                    foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                        foreach (Renderer item in enemy.GetComponentsInChildren<Renderer>()) item.enabled = false;
                pilot.DroneShot(view[0], eye, look, Number(view[7]), far);
                yield return null;
            }
            pilot.Note("OK álbum " + views.Count);
        }

        static int OpenDoors(Vector3 center, float radius)
        {
            WorldDoors doors = WorldDoors.instance;
            if (doors == null || Game.pois == null) return 0;
            int opened = 0;
            for (int i = 0; i < Game.pois.doorways.Count; i++)
            {
                WorldDoor door = Game.pois.DoorAt(i);
                if (door == null || !doors.Has(i) || (door.doorway.position - center).sqrMagnitude > radius * radius) continue;
                if (doors.states[i] == WorldDoors.closed) doors.states[i] = WorldDoors.opened;
                opened++;
            }
            return opened;
        }

        static IEnumerator Rise(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            foreach (string[] jump in Lines("-cidadelaSaltos"))
            {
                Vector3 foot = stand.World(new Vector3(Number(jump[1]), Number(jump[2]), Number(jump[3])));
                Vector3 goal = stand.World(new Vector3(Number(jump[4]), Number(jump[5]), Number(jump[6])));
                player.ServerTeleport(foot + Vector3.up * 0.6f, 0f);
                float top = foot.y;
                float still = 0f;
                for (float t = 0f; t < 16f && still < 0.6f; t += Time.deltaTime)
                {
                    still = player.transform.position.y > top + 0.02f ? 0f : still + Time.deltaTime;
                    top = Mathf.Max(top, player.transform.position.y);
                    yield return null;
                }
                pilot.Shot("alto_" + jump[0]);
                yield return null;
                float near = float.MaxValue;
                for (float t = 0f; t < 9f; t += Time.deltaTime)
                {
                    Vector3 gap = goal - player.transform.position;
                    float flat = new Vector2(gap.x, gap.z).magnitude;
                    near = Mathf.Min(near, flat);
                    if (flat < 0.8f && Mathf.Abs(gap.y) < 1.2f || t > 1.5f && player.motor.isGrounded) break;
                    player.motor.Face(Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg, 0f);
                    GameInput.simulatedMove = flat < 0.5f ? Vector2.zero : new Vector2(0f, 1f);
                    GameInput.simulatedSprint = true;
                    yield return null;
                }
                GameInput.simulatedMove = Vector2.zero;
                GameInput.simulatedSprint = false;
                yield return new WaitForSeconds(0.6f);
                Vector3 landed = stand.Local(player.transform.position);
                float error = Mathf.Abs(player.transform.position.y - goal.y);
                pilot.Note($"{(error < 1.6f ? "OK" : "FALHA")} salto {jump[0]}: subiu {top - foot.y:0.0} m, pousou em ({landed.x:0.0}, {landed.y:0.0}, {landed.z:0.0}), alvo a {near:0.0} m, altura pedida {goal.y - stand.position.y:0.0}, vida {player.vitals.health.Value:0}");
                pilot.Shot("pouso_" + jump[0]);
                yield return null;
            }
        }

        static IEnumerator Walk(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            foreach (string[] route in Lines("-cidadelaRotas"))
            {
                var points = new List<Vector3>();
                for (int i = 1; i + 2 < route.Length; i += 3) points.Add(stand.World(new Vector3(Number(route[i]), Number(route[i + 1]), Number(route[i + 2]))));
                player.ServerTeleport(points[0] + Vector3.up * 0.15f, 0f);
                yield return new WaitForSeconds(0.8f);
                bool stuck = false;
                float began = Time.time;
                for (int i = 1; i < points.Count && !stuck; i++)
                {
                    float still = 0f;
                    float best = float.MaxValue;
                    while (true)
                    {
                        Vector3 gap = points[i] - player.transform.position;
                        float flat = new Vector2(gap.x, gap.z).magnitude;
                        if (flat < 0.55f && Mathf.Abs(gap.y) < 1.4f) break;
                        if (flat < best - 0.05f)
                        {
                            best = flat;
                            still = 0f;
                        }
                        still += Time.deltaTime;
                        if (still > 3f)
                        {
                            stuck = true;
                            Vector3 local = stand.Local(player.transform.position);
                            pilot.Note($"FALHA rota {route[0]}: parou em ({local.x:0.0}, {local.y:0.0}, {local.z:0.0}) indo ao ponto {i} {stand.Local(points[i])}");
                            pilot.Shot("parou_" + route[0]);
                            break;
                        }
                        player.motor.Face(Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg, 4f);
                        GameInput.simulatedMove = new Vector2(0f, 1f);
                        GameInput.simulatedSprint = false;
                        yield return null;
                    }
                }
                GameInput.simulatedMove = Vector2.zero;
                if (!stuck) pilot.Note($"OK rota {route[0]}: {points.Count} pontos em {Time.time - began:0} s, chegou a {stand.Local(player.transform.position).y:0.0} m");
            }
        }
    }
}
