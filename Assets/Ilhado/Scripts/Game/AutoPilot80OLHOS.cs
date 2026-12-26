using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80OLHOS
    {
        const float eyeHeight = 1.6f;

        [System.Serializable]
        sealed class Finding
        {
            public int id;
            public string classe;
            public int gravidade;
            public float[] p;
            public float[] olho;
            public float tamanho;
            public string texto;
        }

        [System.Serializable]
        sealed class View
        {
            public string nome;
            public float[] olho;
            public float[] alvo;
        }

        [System.Serializable]
        sealed class Report
        {
            public string peca;
            public Finding[] achados;
            public View[] vistas;
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("olhos", (pilot, player, t) =>
            {
                if (t > 1.5f && pilot.Once("olhos")) pilot.StartCoroutine(Run(pilot, player));
            });
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static Vector3 Point(float[] values, bool mirrored) => new Vector3(mirrored ? -values[0] : values[0], values[1], values[2]);

        static Transform Place(string piece, out bool mirrored)
        {
            mirrored = false;
            string id = piece.Substring(piece.LastIndexOf('/') + 1);
            if (AbismoPlaces.TryStand(id, out AbismoStand stand))
            {
                mirrored = stand.set.name.Contains(AbismoLibrary.mirrorSuffix);
                return stand.set.transform;
            }
            foreach (DeadzoneSet set in Object.FindObjectsByType<DeadzoneSet>(FindObjectsInactive.Exclude))
            {
                string name = set.name.Replace("(Clone)", string.Empty).Trim();
                if (name == id || name == "Zona_" + id) return set.transform;
            }
            return null;
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot6VEIC.CastleHour(Number(Option("-hora", "0.45")));
            string folder = Option("-olhosPasta", "Logs/detector");
            string parts = Option("-olhosPartes", "salas,achados");
            foreach (string piece in Option("-olhos", "capela").Split(','))
            {
                string path = Path.Combine(folder, piece + ".json");
                if (!File.Exists(path))
                {
                    pilot.Note("FALHA sem " + path);
                    continue;
                }
                var report = JsonUtility.FromJson<Report>(File.ReadAllText(path));
                if (report.achados == null) report.achados = new Finding[0];
                if (report.vistas == null) report.vistas = new View[0];
                Transform place = Place(report.peca, out bool mirrored);
                if (place == null)
                {
                    pilot.Note("FALHA peça fora deste mundo: " + report.peca);
                    continue;
                }
                player.ServerTeleport(place.position + Vector3.up * 30f, 0f);
                yield return new WaitForSeconds(3f);
                Game.enemies.ServerKillAll(Vector3.zero, 3000f);
                if (parts.Contains("salas")) yield return Rooms(pilot, player, piece, report, place, mirrored);
                if (parts.Contains("achados")) yield return Findings(pilot, player, piece, report, place, mirrored);
            }
            pilot.Leave();
        }

        static IEnumerator Rooms(AutoPilot pilot, PlayerAgent player, string piece, Report report, Transform place, bool mirrored)
        {
            string wanted = Option("-olhosSo", string.Empty);
            int taken = 0;
            Vector3 before = Vector3.positiveInfinity;
            foreach (View view in report.vistas)
            {
                if (wanted.Length > 0 && !view.nome.StartsWith(wanted)) continue;
                Vector3 eye = place.TransformPoint(Point(view.olho, mirrored));
                Vector3 look = place.TransformPoint(Point(view.alvo, mirrored));
                bool moved = (eye - before).sqrMagnitude > 0.01f;
                before = eye;
                yield return Shoot(pilot, player, piece + "_" + view.nome, eye, look, 74f, moved ? 1.1f : 0f, false);
                taken++;
            }
            pilot.Note($"OK {piece}: {taken} vistas de salas e fachadas");
        }

        static IEnumerator Findings(AutoPilot pilot, PlayerAgent player, string piece, Report report, Transform place, bool mirrored)
        {
            int limit = Mathf.RoundToInt(Number(Option("-olhosMax", "60")));
            int least = Mathf.RoundToInt(Number(Option("-olhosGrave", "3")));
            float near = Number(Option("-olhosPerto", "1.5"));
            string classes = Option("-olhosClasses", string.Empty);
            string ids = Option("-olhosIds", string.Empty);
            bool lit = Option("-olhosLuz", "1") == "1";
            var chosen = new List<Finding>();
            if (ids.Length > 0)
            {
                var set = new HashSet<string>(ids.Split(','));
                foreach (Finding finding in report.achados) if (set.Contains(finding.id.ToString())) chosen.Add(finding);
            }
            else
            {
                var queues = new Dictionary<string, Queue<Finding>>();
                foreach (Finding finding in report.achados)
                {
                    if (finding.gravidade < least || classes.Length > 0 && !classes.Contains(finding.classe)) continue;
                    if (!queues.TryGetValue(finding.classe, out Queue<Finding> queue)) queues.Add(finding.classe, queue = new Queue<Finding>());
                    queue.Enqueue(finding);
                }
                bool more = true;
                while (more && chosen.Count < limit)
                {
                    more = false;
                    foreach (Queue<Finding> queue in queues.Values)
                    {
                        if (queue.Count == 0 || chosen.Count >= limit) continue;
                        chosen.Add(queue.Dequeue());
                        more = true;
                    }
                }
            }
            foreach (Finding finding in chosen)
            {
                Vector3 target = place.TransformPoint(Point(finding.p, mirrored));
                Vector3 seen = finding.olho != null && finding.olho.Length == 3 ? place.TransformPoint(Point(finding.olho, mirrored)) : target + new Vector3(1f, 1f, 1f);
                Vector3 way = seen - target;
                float far = Mathf.Min(way.magnitude, Mathf.Max(near, Mathf.Min(finding.tamanho, 4f)));
                yield return Shoot(pilot, player, $"{piece}_{finding.classe}_{finding.id:0000}", target + way.normalized * far, target, 66f, 1.1f, lit);
                pilot.Note($"{piece} #{finding.id} {finding.classe} g{finding.gravidade}: {finding.texto}");
            }
            pilot.Note($"OK {piece}: {chosen.Count} achados fotografados de {report.achados.Length}");
        }

        static IEnumerator Shoot(AutoPilot pilot, PlayerAgent player, string name, Vector3 eye, Vector3 look, float width, float wait, bool lit)
        {
            Vector3 way = look - eye;
            if (wait > 0f)
            {
                player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                yield return new WaitForSeconds(wait);
            }
            GameObject lamp = null;
            if (lit)
            {
                lamp = new GameObject("LanternaDosOlhos");
                lamp.transform.position = eye;
                var light = lamp.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 9f;
                light.intensity = 2.2f;
                light.shadows = LightShadows.None;
            }
            pilot.DroneShot(name, eye, look, width, 990f);
            if (lamp != null) Object.Destroy(lamp);
            yield return null;
        }
    }
}
