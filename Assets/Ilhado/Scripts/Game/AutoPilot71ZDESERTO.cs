using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot71ZDESERTO
    {
        [DefaultExecutionOrder(5000)]
        sealed class Torch : MonoBehaviour
        {
            public Transform eye;
            public Light beam;

            void LateUpdate()
            {
                if (beam != null && eye != null) beam.transform.SetPositionAndRotation(eye.position + eye.right * 0.18f - eye.up * 0.14f, eye.rotation);
            }
        }

        public static void Register()
        {
            AutoPilot.RegisterMode("meridianoVistas", (pilot, player, t) => { if (t > 1f && pilot.Once("meridianoVistas")) pilot.StartCoroutine(Views(pilot, player)); });
            AutoPilot.RegisterMode("meridianoRede", (pilot, player, t) => { if (t > 1f && pilot.Once("meridianoRede")) pilot.StartCoroutine(Share(pilot, player)); });
            AutoPilot.ShareMode("meridianoRede");
        }

        static void Check(AutoPilot pilot, bool ok, string text) => AutoPilot7ZONAS.Check(pilot, ok, text);

        static IEnumerator Views(AutoPilot pilot, PlayerAgent player)
        {
            yield return Shoot(pilot, player, AutoPilot7ZONAS.Argument("-meridianoVistas", string.Empty));
            pilot.Leave();
        }

        static IEnumerator Shoot(AutoPilot pilot, PlayerAgent player, string file)
        {
            player.vitals.godMode = true;
            Game.ui.hud.gameObject.SetActive(false);
            AutoPilot7ZONAS.SetClock(false, 0.36f);
            yield return new WaitForSeconds(1.5f);
            Torch torch = new GameObject("[Lanterna]").AddComponent<Torch>();
            torch.eye = player.cameraRig.worldCamera.transform;
            torch.beam = player.cameraRig.flashlight;
            int taken = 0;
            foreach (string line in File.ReadAllLines(file))
            {
                string[] parts = line.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1 && parts[0] == "abrir") for (int i = 0; i < SecretVault.instance.states.Count; i++) SecretVault.instance.states[i] = 1;
                if (parts.Length < 7) continue;
                var home = new Deadzone.Shelter { position = Deadzone.center, yaw = Deadzone.yaw };
                foreach (DeadzoneDistrict spot in Game.terrain.deadzoneDistricts) if (parts.Contains("em=" + spot.prefab.name.Substring(spot.prefab.name.LastIndexOf('_') + 1))) home = new Deadzone.Shelter { position = spot.position, yaw = spot.yaw };
                bool lit = parts.Contains("lanterna");
                if (player.flashlight.Value != lit) player.flashlight.Value = lit;
                Vector3 eye = home.World(Point(parts, 1));
                Vector3 aim = home.World(Point(parts, 4));
                if (parts.Contains("chao")) (eye, aim) = (AutoPilot7ZONAS.Above(eye, Number(parts[2])), AutoPilot7ZONAS.Above(aim, Number(parts[5])));
                yield return AutoPilot7ZONAS.Gaze(pilot, player, parts[0], eye, aim, taken == 0 ? 3f : 0.55f);
                taken++;
            }
            pilot.Note($"OK    vistas fotografadas: {taken}");
        }

        static Vector3 Point(string[] parts, int at) => new Vector3(Number(parts[at]), Number(parts[at + 1]), Number(parts[at + 2]));

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);

        static void Print(AutoPilot pilot, string name, IEnumerable<string> lines)
        {
            List<string> sorted = lines.ToList();
            sorted.Sort(string.CompareOrdinal);
            int mark = 17;
            foreach (string line in sorted) foreach (char letter in line) mark = mark * 31 + letter;
            pilot.Note($"IGUAL {name}: {sorted.Count} marca {mark}");
            File.WriteAllLines(Path.Combine(pilot.shotFolder, $"lista_{(Game.isServer ? "anfitriao" : "convidado")}_{name.Replace(' ', '_')}.txt"), sorted);
        }

        static string Place(Vector3 point) => Deadzone.Local(point).ToString("0.00", CultureInfo.InvariantCulture);

        static IEnumerator Share(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            bool host = Game.isServer;
            while (SecretVault.instance == null || SecretVault.instance.doorList.Count == 0) yield return null;
            if (host)
            {
                yield return Times(pilot, player);
                while (Game.players.Count < 2) yield return null;
                SecretVault.instance.states[1] = 1;
                WorldDoor[] leaves = Doors().ToArray();
                int[] picks = { 0, leaves.Length / 2, leaves.Length - 1 };
                foreach (int pick in picks)
                {
                    Vector3 way = leaves[pick].doorway.rotation * Vector3.forward;
                    player.ServerTeleport(leaves[pick].doorway.position + way * 1.2f + Vector3.up * 0.15f, 0f);
                    yield return new WaitForSeconds(0.6f);
                    WorldDoors.instance.ServerToggle(leaves[pick].id, player);
                }
                LootCrate[] near = Crates().OrderBy(crate => Place(crate.transform.position), System.StringComparer.Ordinal).ToArray();
                for (int i = 0; i < near.Length; i += 6) near[i].ServerOpen(player);
            }
            else yield return Follow(player);
            yield return new WaitForSeconds(host ? 22f : 12f);
            Print(pilot, "portas", Doors().Select(door => $"{door.id} {Place(door.doorway.position)} {door.doorway.airtight} {door.doorway.military} {door.state}"));
            Print(pilot, "portas especiais", SecretVault.instance.doorList.Select(door => $"{door.place.tone} {Place(door.transform.position)} {door.isOpen}"));
            Print(pilot, "caixas", Crates().Select(crate => $"{crate.tableId} {Place(crate.transform.position)} {crate.transform.eulerAngles.y:0.00} {crate.style} {crate.isLooted}"));
            Print(pilot, "documentos", SecretSpots.papers.Select(paper => $"{paper.tone} {Place(paper.position)} {paper.yaw:0}"));
            Print(pilot, "lugares de cartão", SecretSpots.cards.Select(card => $"{card.tone} {Place(card.position)}"));
            Print(pilot, "criaturas previstas", Deadzone.set.dens.Select(den => $"{den.kind} {den.position:0.00}"));
            pilot.Note("abertas: especiais " + string.Join(" ", SecretVault.instance.doorList.Where(door => door.isOpen).Select(door => door.place.tone)) + $", comuns {Doors().Count(door => door.isOpen)}, caixas {Crates().Count(crate => crate.isLooted)}");
            string file = AutoPilot7ZONAS.Argument("-meridianoFotos", string.Empty);
            string stairs = AutoPilot7ZONAS.Argument("-meridianoEscadas", string.Empty);
            if (host && stairs.Length > 0) yield return AutoPilot71ZDESERTOEscadas.Climb(pilot, player, stairs);
            if (host && file.Length > 0) yield return Shoot(pilot, player, file);
            else if (host) yield return new WaitForSeconds(8f);
            pilot.Leave();
        }

        static IEnumerator Follow(PlayerAgent player)
        {
            while (!SecretVault.instance.doorList[1].isOpen) yield return null;
            player.motor.Teleport(Deadzone.World(Deadzone.set.cleans[0].position) + Vector3.up * 0.15f, 0f);
        }

        static IEnumerable<WorldDoor> Doors() => Enumerable.Range(0, Game.pois.doorways.Count).Select(i => Game.pois.DoorAt(i)).Where(door => door != null && Deadzone.Contains(door.doorway.position, 0f));

        static IEnumerable<LootCrate> Crates() => Object.FindObjectsByType<LootCrate>(FindObjectsInactive.Exclude).Where(crate => Deadzone.Contains(crate.transform.position, 0f));

        static IEnumerator Times(AutoPilot pilot, PlayerAgent player)
        {
            DeadzoneSet set = Deadzone.set;
            EnemyNav nav = Game.enemies.nav;
            nav.opensWards = true;
            nav.Clear();
            player.ServerTeleport(Deadzone.World(set.cleans[0].position) + Vector3.up * 0.15f, 0f);
            yield return new WaitForSeconds(2f);
            Vector3 gate = Deadzone.World(set.entries[0].position);
            for (float until = Time.time + 60f; Time.time < until && (!nav.idle || !nav.Ready(gate, 0));) yield return null;
            var stops = new List<(string name, Vector3 point)>();
            foreach (DeadzoneSet.Spot spot in set.entries) stops.Add((spot.kind, spot.position));
            foreach (DeadzoneSet.Spot spot in set.cleans) stops.Add((spot.kind, spot.position));
            foreach (DeadzoneSet.Spot spot in set.doors) stops.Add((spot.kind, spot.position + Quaternion.Euler(0f, spot.yaw, 0f) * Vector3.forward));
            foreach (DeadzoneSet.Spot spot in set.crates) if (spot.kind.StartsWith("nucleo")) stops.Add((spot.kind, spot.position));
            var corners = new Vector3[256];
            var text = new StringBuilder();
            for (int a = 0; a < stops.Count; a++)
            {
                for (int b = Mathf.Max(a + 1, set.entries.Length); b < stops.Count; b++)
                {
                    NavRoute route = NavRoute.Busy;
                    int count = 0;
                    for (int attempt = 0; attempt < 14 && route == NavRoute.Busy; attempt++)
                    {
                        route = nav.FindRoute(Deadzone.World(stops[a].point), Deadzone.World(stops[b].point), 0, corners, out count);
                        yield return null;
                    }
                    float length = 0f;
                    for (int i = 1; i < count; i++) length += Vector3.Distance(corners[i - 1], corners[i]);
                    text.Append('\n').Append(stops[a].name).Append(" > ").Append(stops[b].name).Append(": ").Append(length.ToString("0")).Append(" m, ").Append((length / player.motor.walkSpeed).ToString("0")).Append(" s andando ").Append(route);
                }
            }
            nav.opensWards = false;
            nav.Clear();
            pilot.Note("caminhos" + text);
            foreach ((string name, Vector3 low, Vector3 high) in new[] { ("escada leste", new Vector3(9f, -10f, 3f), new Vector3(9f, -5f, 3f)), ("escada de carga", new Vector3(30.8f, -10f, 11f), new Vector3(27.7f, -5f, 9f)), ("escada norte", new Vector3(-11.4f, -10f, -35f), new Vector3(-11.4f, -5f, -35f)), ("rampa de serviço", new Vector3(18f, -15f, 7.4f), new Vector3(30.8f, -10f, 8f)), ("escada do cultivo", new Vector3(-17f, -10f, -13f), new Vector3(-19.2f, -12f, -21f)), ("gruta", new Vector3(-25f, -12f, -22.6f), new Vector3(-35.6f, -15f, -3f)), ("gruta e portal", new Vector3(-12f, -15f, -16.5f), new Vector3(-35.6f, -15f, -3f)) })
            {
                NavRoute route = NavRoute.Busy;
                int count = 0;
                for (float until = Time.time + 12f; Time.time < until && route != NavRoute.Complete;)
                {
                    route = nav.FindRoute(Deadzone.World(low), Deadzone.World(high), 0, corners, out count);
                    yield return null;
                }
                float length = 0f;
                int tight = 0;
                string where = string.Empty;
                for (int i = 1; i < count; i++)
                {
                    float leg = Vector3.Distance(corners[i - 1], corners[i]);
                    length += leg;
                    for (float along = 0f; along < leg; along += 0.25f)
                    {
                        Vector3 foot = Vector3.Lerp(corners[i - 1], corners[i], along / leg);
                        if (!Physics.CheckCapsule(foot + Vector3.up * 0.8f, foot + Vector3.up * 1.5f, 0.27f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                        tight++;
                        where = Place(foot);
                    }
                }
                Check(pilot, route == NavRoute.Complete && length < 60f && tight < 3, $"{name}: {length:0} m, {route}, pontos sem espaço para o corpo {tight} {where}");
            }
        }
    }
}
