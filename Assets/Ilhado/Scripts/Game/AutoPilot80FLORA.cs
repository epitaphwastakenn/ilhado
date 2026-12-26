using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80FLORA
    {
        public static void Register()
        {
            AutoPilot.RegisterMode("flora80", (pilot, player, t) => { if (t > 1.5f && pilot.Once("flora80")) pilot.StartCoroutine(Gallery(pilot, player)); });
            AutoPilot.RegisterMode("floraAbismo", (pilot, player, t) => { if (t > 1.5f && pilot.Once("floraAbismo")) pilot.StartCoroutine(AutoPilot80FLORATour.Run(pilot, player)); });
        }

        internal static string Option(string name)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, name);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
        }

        internal static bool Asked(string name) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), name) >= 0;

        static IEnumerator Gallery(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            AbismoFloraLibrary library = AbismoFloraLibrary.instance;
            if (library == null)
            {
                pilot.Note("FALHA biblioteca da flora ausente");
                pilot.Leave();
                yield break;
            }
            player.vitals.godMode = true;
            TerrainGenerator terrain = Game.terrain;
            Vector3 stage = Stage(terrain);
            CavernLume lume = CavernLume.current != null ? CavernLume.current : CavernLume.Raise(terrain, terrain.propsRoot);
            string only = Option("-so");
            var rows = new List<List<AbismoSprig>>();
            string family = null;
            foreach (AbismoSprig sprig in library.sprigs)
            {
                if (only != null && !Wanted(sprig.id, only)) continue;
                string own = sprig.id.Substring(0, sprig.id.IndexOf('_'));
                if (own != family || rows[rows.Count - 1].Count >= 6) rows.Add(new List<AbismoSprig>());
                family = own;
                rows[rows.Count - 1].Add(sprig);
            }
            player.ServerTeleport(stage + new Vector3(0f, 0.2f, -40f), 0f);
            yield return new WaitForSeconds(2f);
            for (int r = 0; r < rows.Count; r++) yield return Row(pilot, terrain, lume, rows[r], stage);
            pilot.Note($"OK galeria: {library.sprigs.Length} modelos, {rows.Count} fotos, {lume.poolCount} poças, {lume.haloCount} halos");
            pilot.Leave();
        }

        static bool Wanted(string id, string list)
        {
            foreach (string part in list.Split(','))
            {
                if (part.Length > 0 && id.StartsWith(part)) return true;
            }
            return false;
        }

        static Vector3 Stage(TerrainGenerator terrain)
        {
            Vector3 best = Vector3.zero;
            float least = float.MaxValue;
            for (int i = 0; i < 4000; i++)
            {
                float angle = i * 2.39996f;
                float reach = 8f * Mathf.Sqrt(i);
                float x = Mathf.Cos(angle) * reach;
                float z = Mathf.Sin(angle) * reach;
                if (reach > terrain.islandRadius * 0.85f || !terrain.IsLand(x, z)) continue;
                float height = terrain.GetHeight(x, z);
                if (height < 2.5f) continue;
                float rough = 0f;
                for (int k = 0; k < 16; k++) rough += Mathf.Abs(terrain.GetHeight(x + Mathf.Cos(k * 0.785f) * (k < 8 ? 14f : 28f), z + Mathf.Sin(k * 0.785f) * (k < 8 ? 14f : 28f)) - height);
                rough += terrain.ForestAt(x, z) * 30f;
                if (rough >= least) continue;
                least = rough;
                best = new Vector3(x, height, z);
            }
            return best;
        }

        static IEnumerator Row(AutoPilot pilot, TerrainGenerator terrain, CavernLume lume, List<AbismoSprig> row, Vector3 stage)
        {
            var made = new List<GameObject>();
            float width = 0f;
            float tall = 0f;
            foreach (AbismoSprig sprig in row)
            {
                width += Mathf.Max(sprig.crown, 0.4f) * 2f + 1.2f;
                tall = Mathf.Max(tall, sprig.near.bounds.max.y);
            }
            float at = -width * 0.5f;
            var names = new StringBuilder();
            foreach (AbismoSprig sprig in row)
            {
                float half = Mathf.Max(sprig.crown, 0.4f);
                at += half + 0.6f;
                var place = new Vector3(stage.x + at, 0f, stage.z);
                bool hangs = sprig.near.bounds.min.y < -2.4f && sprig.near.bounds.max.y < 1.5f;
                place.y = terrain.GetHeight(place.x, place.z) + (hangs ? -sprig.near.bounds.min.y + 0.4f : 0f);
                GameObject one = Object.Instantiate(sprig.prefab, place, Quaternion.Euler(0f, 180f, 0f));
                made.Add(one);
                if (one.TryGetComponent(out LumeBody body)) lume.Add(body, one.transform.localToWorldMatrix, null);
                names.Append(sprig.id).Append(' ');
                at += half + 0.6f;
                if (hangs) tall = Mathf.Max(tall, place.y - stage.y);
            }
            yield return null;
            yield return new WaitForSeconds(0.6f);
            const float view = 38f;
            float away = Mathf.Max(width * 0.5f / 1.6f, tall * 0.62f) / Mathf.Tan(view * 0.5f * Mathf.Deg2Rad) + 1.5f;
            Vector3 eye = stage + new Vector3(0f, Mathf.Max(1.6f, tall * 0.42f), -away);
            eye.y = Mathf.Max(eye.y, terrain.GetHeight(eye.x, eye.z) + 1.2f);
            string file = "g_" + row[0].id;
            yield return new WaitForEndOfFrame();
            pilot.DroneShot(file, eye, stage + new Vector3(0f, tall * 0.42f, 0f), view, 900f);
            pilot.Note("foto " + file + ": " + names);
            foreach (GameObject one in made) Object.Destroy(one);
            lume.Clear();
            yield return null;
        }
    }
}
