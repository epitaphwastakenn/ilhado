using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static class AutoPilot80A_KIT
    {
        public static void Register()
        {
            AutoPilot.RegisterMode("kitVeu", (pilot, player, t) =>
            {
                if (t > 1.5f && pilot.Once("kitVeu")) pilot.StartCoroutine(Veil(pilot, player));
            });
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, key);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static IEnumerator Veil(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            yield return new WaitForSeconds(2f);
            if (Game.terrain == null || Game.terrain.shape == null || !Game.terrain.shape.TryCavernSite("veu", out CavernSite site))
            {
                pilot.Note("FALHA mundo sem o Véu");
                pilot.Leave();
                yield break;
            }
            Game.enemies.ServerKillAll(Vector3.zero, 3000f);
            Vector2 heart = site.center;
            Scan(pilot, heart);
            string hanging = Option("-kitPeca", string.Empty);
            if (hanging.Length > 0) yield return Hanging(pilot, player, hanging);
            string[] hours = Option("-kitHoras", "0.3,0.72").Split(',');
            float[] reaches = { 125f, 170f, 215f };
            foreach (string text in hours)
            {
                float hour = float.Parse(text, CultureInfo.InvariantCulture);
                AutoPilot6VEIC.CastleHour(hour);
                yield return new WaitForSeconds(2.5f);
                Vector3 sun = RenderSettings.sun != null ? RenderSettings.sun.transform.forward : Vector3.down;
                Vector2 away = new Vector2(sun.x, sun.z).sqrMagnitude > 0.0001f ? new Vector2(sun.x, sun.z).normalized : Vector2.right;
                pilot.Note($"hora {hour:0.00}: sol {sun.x:0.00} {sun.y:0.00} {sun.z:0.00}, sombra da coluna cairia na direção {away.x:0.00} {away.y:0.00}");
                for (int i = 0; i < reaches.Length; i++)
                {
                    Vector2 spot = heart + away * reaches[i];
                    Vector3 feet = Ground(spot);
                    Vector2 side = new Vector2(-away.y, away.x);
                    player.ServerTeleport(feet - new Vector3(side.x, 0f, side.y) * 6f, Mathf.Atan2(side.x, side.y) * Mathf.Rad2Deg);
                    yield return new WaitForSeconds(1.5f);
                    Vector3 eye = feet - new Vector3(side.x, 0f, side.y) * 6f + Vector3.up * 1.6f;
                    string tag = $"veu_h{Mathf.RoundToInt(hour * 100):000}_{i}";
                    pilot.DroneShot(tag + "_chao", eye, feet + new Vector3(side.x, 0f, side.y) * 8f, 75f, 990f);
                    yield return null;
                    pilot.DroneShot(tag + "_linha", feet + Vector3.up * 1.6f, Ground(spot - away * 40f) + Vector3.up * 1f, 75f, 990f);
                    yield return null;
                    pilot.DroneShot(tag + "_cima", feet + Vector3.up * 30f - new Vector3(away.x, 0f, away.y) * 20f, feet + new Vector3(away.x, 0f, away.y) * 15f, 80f, 990f);
                    yield return null;
                    pilot.Note($"{tag}: chão em {feet.x:0} {feet.y:0.0} {feet.z:0}, {reaches[i]:0} m do Véu");
                }
            }
            pilot.Note("OK vistas do Véu");
            pilot.Leave();
        }

        static IEnumerator Hanging(AutoPilot pilot, PlayerAgent player, string ids)
        {
            foreach (string id in ids.Split(','))
            {
                if (!AbismoPlaces.TryStand(id, out AbismoStand stand))
                {
                    pilot.Note("FALHA peça fora deste mundo: " + id);
                    continue;
                }
                Bounds box = new Bounds(stand.position, Vector3.zero);
                bool any = false;
                foreach (Renderer shown in stand.set.GetComponentsInChildren<Renderer>(true))
                {
                    if (any) box.Encapsulate(shown.bounds);
                    else box = shown.bounds;
                    any = true;
                }
                AutoPilot6VEIC.CastleHour(0.45f);
                yield return new WaitForSeconds(2f);
                Vector3 sun = RenderSettings.sun != null ? RenderSettings.sun.transform.forward : Vector3.down;
                float lift = box.center.y - Ground(new Vector2(box.center.x, box.center.z)).y;
                Vector3 fall = sun.y < -0.05f ? sun * (lift / -sun.y) : Vector3.down * lift;
                Vector3 feet = Ground(new Vector2(box.center.x + fall.x, box.center.z + fall.z));
                Vector2 away = new Vector2(sun.x, sun.z).sqrMagnitude > 0.0001f ? new Vector2(sun.x, sun.z).normalized : Vector2.right;
                Vector3 side = new Vector3(-away.y, 0f, away.x);
                pilot.Note($"{id}: caixa {box.size.x:0}x{box.size.y:0}x{box.size.z:0} a {lift:0} m do chão, sombra cairia em {feet.x:0} {feet.y:0.0} {feet.z:0}");
                player.ServerTeleport(feet - side * 6f, Mathf.Atan2(side.x, side.z) * Mathf.Rad2Deg);
                yield return new WaitForSeconds(2f);
                pilot.DroneShot($"sombra_{id}_chao", feet - side * 6f + Vector3.up * 1.6f, feet + side * 8f, 75f, 990f);
                yield return null;
                pilot.DroneShot($"sombra_{id}_cima", feet + Vector3.up * 35f - new Vector3(away.x, 0f, away.y) * 20f, feet, 80f, 990f);
                yield return null;
                pilot.DroneShot($"sombra_{id}_peca", feet - side * 6f + Vector3.up * 1.6f, box.center, 75f, 990f);
                yield return null;
            }
        }

        static Vector3 Ground(Vector2 spot)
        {
            float height = Mathf.Max(Game.terrain.GetHeight(spot.x, spot.y), Game.terrain.seaLevel);
            return new Vector3(spot.x, height, spot.y);
        }

        static void Scan(AutoPilot pilot, Vector2 heart)
        {
            var found = new List<string>();
            int total = 0;
            foreach (MeshRenderer shown in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
            {
                if (shown.shadowCastingMode == ShadowCastingMode.Off || !shown.enabled) continue;
                Bounds box = shown.bounds;
                Vector3 c = box.center;
                if (box.size.y > 400f || box.size.x > 400f) continue;
                float ground = Game.terrain.GetHeight(c.x, c.z);
                float roof = Game.terrain.hasCeiling ? Game.terrain.CeilingAt(c.x, c.z) : float.MaxValue;
                total++;
                bool high = box.min.y > Mathf.Max(ground, Game.terrain.seaLevel) + 18f;
                bool hanging = box.max.y > roof - 14f && box.min.y > Mathf.Max(ground, Game.terrain.seaLevel) + 6f;
                if (!high && !hanging) continue;
                Transform t = shown.transform;
                string path = t.name;
                for (Transform up = t.parent; up != null && path.Length < 140; up = up.parent) path = up.name + "/" + path;
                found.Add($"ALTO {path}: base {box.min.y - ground:0.0} m acima do chão, topo {roof - box.max.y:0.0} m do teto, tamanho {box.size.x:0.0}x{box.size.y:0.0}x{box.size.z:0.0}, a {Vector2.Distance(new Vector2(c.x, c.z), heart):0} m do Véu");
            }
            pilot.Note($"sombras: {total} malhas que fazem sombra, {found.Count} penduradas ou muito acima do chão");
            foreach (string line in found) pilot.Note(line);
        }
    }
}
