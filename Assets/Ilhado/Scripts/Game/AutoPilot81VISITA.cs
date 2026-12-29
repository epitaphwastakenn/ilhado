using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot81VISITA
    {
        const float eyeHeight = 1.65f;

        static GameObject loose;

        public static void Register() => AutoPilot.RegisterMode("oficinaVisita", (pilot, player, t) => { if (t > 1.5f && pilot.Once("oficinaVisita")) pilot.StartCoroutine(Tour(pilot, player)); });

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        internal static bool Stand(AutoPilot pilot, string id, out AbismoStand stand)
        {
            if (AbismoPlaces.TryStand(id, out stand)) return true;
            GameObject prefab = AbismoLibrary.PieceFor(id);
            if (prefab == null) return false;
            AutoPilot80ALICERCE.Flat(Mathf.Clamp(prefab.GetComponent<AbismoSet>().reach * 0.8f, 5f, 60f), out Vector3 spot);
            Game.pois.BuildExtra("Visita " + id, spot, 77, b => LoadRun.Finish(PoiAbismo.Furnish(b, Game.pois, prefab, spot, 0f, 0)));
            pilot.Note(id + " solta em " + spot);
            if (loose != null) loose.SetActive(false);
            if (!AbismoPlaces.TryStand(id, out stand)) return false;
            loose = stand.set.gameObject;
            float reach = stand.set.reach + 4f;
            foreach (ResourceNode node in Object.FindObjectsByType<ResourceNode>(FindObjectsInactive.Exclude))
            {
                Vector3 away = node.transform.position - spot;
                away.y = 0f;
                if (away.sqrMagnitude < reach * reach) node.gameObject.SetActive(false);
            }
            foreach (MeshRenderer item in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
            {
                Vector3 away = item.bounds.center - spot;
                away.y = 0f;
                if (item.bounds.size.magnitude > 1.2f && item.bounds.size.magnitude < 40f && item.GetComponentInParent<WorldDoor>() == null && away.sqrMagnitude < reach * reach && !item.transform.IsChildOf(stand.set.transform)) item.enabled = false;
            }
            return true;
        }

        static IEnumerator Tour(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            foreach (string note in AbismoPreview.notes) pilot.Note(note);
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            string folder = Option("-oficinaVistas", ".");
            string only = Option("-oficinaSo", string.Empty);
            foreach (string id in Option("-oficinaVisita", string.Empty).Split(','))
            {
                string path = Path.Combine(folder, id + "_vistas.txt");
                if (!File.Exists(path) || !Stand(pilot, id, out AbismoStand stand))
                {
                    pilot.Note("FALHA sem vistas ou sem lugar: " + id);
                    continue;
                }
                yield return new WaitForSeconds(0.5f);
                float side = stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
                int shots = 0;
                foreach (string line in File.ReadAllLines(path))
                {
                    string[] view = line.Split(';');
                    if (view.Length < 8 || only.Length > 0 && !view[0].Contains(only)) continue;
                    if (Option("-hora", string.Empty).Length > 0) AutoPilot6VEIC.CastleHour(Number(Option("-hora", "0.45")));
                    Vector3 eye = stand.World(new Vector3(side * Number(view[1]), Number(view[2]), Number(view[3])));
                    Vector3 look = stand.World(new Vector3(side * Number(view[4]), Number(view[5]), Number(view[6])));
                    if (view[0].StartsWith("0")) eye.y = Mathf.Max(eye.y, Game.terrain.GetHeight(eye.x, eye.z) + eyeHeight);
                    Vector3 way = look - eye;
                    player.ServerTeleport(eye - Vector3.up * eyeHeight, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                    yield return new WaitForSeconds(shots == 0 ? 2f : 0.9f);
                    foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                        foreach (Renderer item in enemy.GetComponentsInChildren<Renderer>()) item.enabled = false;
                    pilot.DroneShot(id + "_" + view[0], eye, look, Number(view[7]), 990f);
                    shots++;
                    yield return null;
                }
                pilot.Note($"OK visita {id}: {shots} fotos");
            }
            pilot.Leave();
        }
    }
}
