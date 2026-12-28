using System.Collections;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80NADIR
    {
        const float eyeHeight = 1.6f;

        [System.Serializable]
        sealed class View
        {
            public string nome;
            public float[] olho;
            public float[] alvo;
            public float campo;
        }

        [System.Serializable]
        sealed class Piece
        {
            public string peca;
            public View[] vistas;
        }

        [System.Serializable]
        sealed class Book
        {
            public Piece[] pecas;
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("nadirOlhos", (pilot, player, t) =>
            {
                if (t > 1.5f && pilot.Once("nadirOlhos")) pilot.StartCoroutine(Run(pilot, player));
            });
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static Transform Place(string piece)
        {
            string id = piece.Substring(piece.LastIndexOf('/') + 1);
            foreach (DeadzoneSet set in Object.FindObjectsByType<DeadzoneSet>(FindObjectsInactive.Exclude))
            {
                string name = set.name.Replace("(Clone)", string.Empty).Trim();
                if (name == id || name == "Zona_" + id) return set.transform;
            }
            return null;
        }

        static int OpenDoors(Vector3 around, float reach)
        {
            WorldDoors doors = WorldDoors.instance;
            if (doors == null || Game.pois == null) return 0;
            int opened = 0;
            for (int i = 0; i < Game.pois.doorways.Count; i++)
            {
                WorldDoor door = Game.pois.DoorAt(i);
                if (door == null || door.id < 0 || door.id >= doors.states.Count) continue;
                if ((door.doorway.position - around).sqrMagnitude > reach * reach) continue;
                if (doors.states[door.id] == WorldDoors.closed) doors.states[door.id] = WorldDoors.opened;
                opened++;
            }
            return opened;
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot6VEIC.CastleHour(Number(Option("-hora", "0.45")));
            string path = Option("-nadirVistas", "Logs/vistas.json");
            string[] wanted = Option("-nadirSo", string.Empty).Split(',').Where(w => w.Length > 0).ToArray();
            bool open = Option("-nadirAbre", "1") == "1";
            bool lit = Option("-nadirLuz", "0") == "1";
            if (!File.Exists(path))
            {
                pilot.Note("FALHA sem " + path);
                pilot.Leave();
                yield break;
            }
            var book = JsonUtility.FromJson<Book>(File.ReadAllText(path));
            foreach (Piece piece in book.pecas)
            {
                Transform place = Place(piece.peca);
                string tag = piece.peca.Substring(piece.peca.LastIndexOf('/') + 1);
                if (place == null)
                {
                    pilot.Note("FALHA peça fora deste mundo: " + piece.peca);
                    continue;
                }
                if (wanted.Length > 0 && !piece.vistas.Any(v => wanted.Any(w => v.nome.StartsWith(w)))) continue;
                player.ServerTeleport(place.position + Vector3.up * 30f, 0f);
                yield return new WaitForSeconds(3f);
                Game.enemies.ServerKillAll(place.position, 3000f);
                int doors = open ? OpenDoors(place.position, 70f) : 0;
                yield return new WaitForSeconds(1f);
                int taken = 0;
                Vector3 before = Vector3.positiveInfinity;
                foreach (View view in piece.vistas)
                {
                    if (wanted.Length > 0 && !wanted.Any(w => view.nome.StartsWith(w))) continue;
                    Vector3 eye = place.TransformPoint(new Vector3(view.olho[0], view.olho[1], view.olho[2]));
                    Vector3 look = place.TransformPoint(new Vector3(view.alvo[0], view.alvo[1], view.alvo[2]));
                    Vector3 way = look - eye;
                    if ((eye - before).sqrMagnitude > 0.01f)
                    {
                        player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                        if (open) OpenDoors(eye, 20f);
                        Game.enemies.ServerKillAll(eye, 40f);
                        yield return new WaitForSeconds(1.1f);
                        Game.enemies.ServerKillAll(eye, 40f);
                    }
                    before = eye;
                    GameObject lamp = null;
                    if (lit)
                    {
                        lamp = new GameObject("LanternaNadir");
                        lamp.transform.position = eye;
                        var light = lamp.AddComponent<Light>();
                        light.type = LightType.Point;
                        light.range = 9f;
                        light.intensity = 1.6f;
                        light.shadows = LightShadows.None;
                    }
                    pilot.DroneShot(tag + "_" + view.nome, eye, look, view.campo > 1f ? view.campo : 62f, 990f);
                    if (lamp != null) Object.Destroy(lamp);
                    taken++;
                    yield return null;
                }
                pilot.Note($"OK {tag}: {taken} vistas, {doors} portas abertas");
            }
            pilot.Leave();
        }
    }
}
