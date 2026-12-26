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
            AbismoPreview.Boot();
            AutoPilot.RegisterMode("cidadelaAlbum", (pilot, player, t) => { if (t > 1.5f && pilot.Once("cidadela")) pilot.StartCoroutine(Prove(pilot, player)); });
            AutoPilot.RegisterMode("cidadelaSobe", (pilot, player, t) => { if (t > 1.5f && pilot.Once("cidadela")) pilot.StartCoroutine(Prove(pilot, player)); });
            AutoPilot.RegisterMode("cidadelaAnda", (pilot, player, t) => { if (t > 1.5f && pilot.Once("cidadela")) pilot.StartCoroutine(Prove(pilot, player)); });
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
            pilot.Leave();
        }

        static IEnumerator Album(AutoPilot pilot, PlayerAgent player, AbismoStand stand)
        {
            SetPhase(Number(Option("-hora", "0.45")));
            float far = Number(Option("-cidadelaLonge", "990"));
            List<string[]> views = Lines("-cidadelaVistas");
            if (Asked("-cidadelaVazia")) Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            foreach (string[] view in views)
            {
                Vector3 eye = stand.World(new Vector3(Number(view[1]), Number(view[2]), Number(view[3])));
                Vector3 look = stand.World(new Vector3(Number(view[4]), Number(view[5]), Number(view[6])));
                Vector3 way = look - eye;
                player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                yield return new WaitForSeconds(1.3f);
                pilot.DroneShot(view[0], eye, look, Number(view[7]), far);
                yield return null;
            }
            pilot.Note("OK álbum " + views.Count);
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
