using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot71ZTUNDRA
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("zonaVistas", (pilot, player, t) => { if (t > 1f && pilot.Once("zonaVistas")) pilot.StartCoroutine(Tour(pilot, player)); });
            AutoPilot.RegisterMode("zonaHorda", (pilot, player, t) => { if (t > 1f && pilot.Once("zonaHorda")) pilot.StartCoroutine(Herd(pilot, player)); });
        }

        static IEnumerator Herd(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            DeadzoneHorde horde = null;
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) if (camp is DeadzoneHorde found) horde = found;
            AutoPilot7ZONAS.Check(pilot, horde != null && horde.seatCount > 0, $"criaturas previstas {(horde != null ? horde.seatCount : 0)}");
            if (horde == null) yield break;
            var tally = new Tally();
            pilot.StartCoroutine(Witness(tally, player, horde));
            foreach (DeadzoneSet.Spot door in Deadzone.set.entries)
            {
                yield return Away(player, horde);
                player.ServerTeleport(Deadzone.World(door.position) + Vector3.up * 0.15f, 0f);
                yield return new WaitForSeconds(12f);
                AutoPilot7ZONAS.Check(pilot, horde.awakeCount <= 12, $"entrada {door.kind}: {horde.awakeCount} acordadas");
            }
            foreach (DeadzoneDistrict place in Game.terrain.deadzoneDistricts)
            {
                Vector3 side = place.position - Deadzone.center;
                side.y = 0f;
                if (side.magnitude < 40f) continue;
                yield return Away(player, horde);
                Vector3 seen = place.position + side.normalized * 50f;
                seen.y = Game.terrain.SurfaceHeight(seen.x, seen.z);
                player.ServerTeleport(seen + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(5f);
                int awake = 0;
                int total = 0;
                foreach (DeadzoneHorde.Seat seat in horde.places)
                {
                    if ((seat.den - place.position).magnitude > 16f) continue;
                    total++;
                    if (seat.placed) awake++;
                }
                AutoPilot7ZONAS.Check(pilot, awake == total, $"{place.prefab.name} a 50 m: {awake} de {total} acordadas");
            }
            foreach ((string name, Vector3 from, Vector3 to) in new[] { ("salão das turbinas", new Vector3(22f, 0.2f, 20f), new Vector3(-36f, 0.2f, 20f)), ("corredor central", new Vector3(23f, 0.2f, 12.5f), new Vector3(-28f, 0.2f, 12.5f)), ("galeria", new Vector3(23f, 4.7f, 12.5f), new Vector3(-28f, 4.7f, 12.5f)) })
            {
                yield return Away(player, horde);
                Vector3 step = from;
                while (step.x > to.x)
                {
                    player.ServerTeleport(Deadzone.World(step) + Vector3.up * 0.1f, Deadzone.yaw - 90f);
                    yield return new WaitForSeconds(0.4f);
                    step.x -= 2f;
                }
                pilot.Note($"OK    andou {name}: {horde.awakeCount} acordadas no fim");
            }
            AutoPilot7ZONAS.Check(pilot, tally.popped == 0, $"criaturas que surgiram à vista: {tally.popped} de {tally.born}{tally.text}");
            pilot.Leave();
        }

        sealed class Tally
        {
            public int born;
            public int popped;
            public string text = string.Empty;
        }

        static IEnumerator Away(PlayerAgent player, DeadzoneHorde horde)
        {
            player.ServerTeleport(Deadzone.World(new Vector3(0f, 0f, Deadzone.radius + 100f)) + Vector3.up * 2f, 0f);
            for (float until = Time.time + 14f; Time.time < until && horde.awakeCount > 0;) yield return null;
        }

        static IEnumerator Witness(Tally tally, PlayerAgent player, DeadzoneHorde horde)
        {
            var known = new System.Collections.Generic.HashSet<Enemy>();
            Vector3 eye = player.eyePosition;
            while (true)
            {
                foreach (DeadzoneHorde.Seat seat in horde.places)
                {
                    if (!seat.placed || seat.enemy == null || !known.Add(seat.enemy)) continue;
                    tally.born++;
                    Vector3 head = seat.enemy.transform.position + Vector3.up * 1.6f;
                    float distance = Vector3.Distance(eye, head);
                    if (distance > (seat.outpost ? 40f : 90f) || Physics.Linecast(eye, head, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                    tally.popped++;
                    tally.text += $"; {seat.enemyId} a {distance:0} m em {Deadzone.Local(seat.den):0}";
                }
                eye = player.eyePosition;
                yield return null;
            }
        }

        [DefaultExecutionOrder(5000)]
        sealed class Torch : MonoBehaviour
        {
            public Transform eye;
            public Light beam;

            void LateUpdate()
            {
                if (eye == null || !beam.enabled) return;
                transform.SetPositionAndRotation(eye.position + eye.right * 0.18f - eye.up * 0.14f, eye.rotation);
                float reach = Physics.Raycast(eye.position, eye.forward, out RaycastHit hit, beam.range, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance : beam.range;
                beam.intensity = Mathf.Clamp(1.1f * reach * reach, 0.1f, 130f);
            }
        }

        static Torch Hold(PlayerAgent player)
        {
            Light copy = Object.Instantiate(player.cameraRig.flashlight);
            if (copy.TryGetComponent(out FlashlightBeam rule)) Object.Destroy(rule);
            Torch torch = copy.gameObject.AddComponent<Torch>();
            torch.eye = player.cameraRig.worldCamera.transform;
            torch.beam = copy;
            copy.enabled = false;
            return torch;
        }

        static IEnumerator Tour(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Game.ui.hud.gameObject.SetActive(false);
            string place = AutoPilot7ZONAS.Argument("-zonaLugar", string.Empty);
            AutoPilot7ZONAS.SetClock(AutoPilot7ZONAS.Argument("-zonaNoite", "0") == "1", 0.36f);
            yield return new WaitForSeconds(1.5f);
            Torch torch = Hold(player);
            var main = new Deadzone.Shelter { position = Deadzone.center, yaw = Deadzone.yaw };
            Deadzone.Shelter home = Find(place, main);
            int taken = 0;
            foreach (string line in File.ReadAllLines(AutoPilot7ZONAS.Argument("-zonaVistas", string.Empty)))
            {
                string[] parts = line.Split(' ', System.StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1 && parts[0] == "abrir") for (int i = 0; i < SecretVault.instance.states.Count; i++) SecretVault.instance.states[i] = 1;
                if (parts.Length == 2 && parts[0] == "em") home = Find(parts[1], main);
                if (parts.Length == 1 && parts[0] == "caixas") yield return Crates(pilot, player);
                if (parts.Length == 1 && parts[0] == "caminhos") yield return AutoPilot71ZONA.Reach(pilot, player);
                if (parts.Length == 1 && (parts[0] == "dia" || parts[0] == "noite")) AutoPilot7ZONAS.SetClock(parts[0] == "noite", 0.2f);
                if (parts.Length < 7) continue;
                torch.beam.enabled = parts.Length > 7 && parts[7] == "lanterna";
                yield return AutoPilot7ZONAS.Gaze(pilot, player, parts[0], Spot(home, parts, 1), Spot(home, parts, 4), taken == 0 ? 3f : 0.55f);
                taken++;
            }
            pilot.Note($"OK    vistas fotografadas: {taken}");
            pilot.Leave();
        }

        static Deadzone.Shelter Find(string place, Deadzone.Shelter main)
        {
            foreach (DeadzoneDistrict spot in Game.terrain.deadzoneDistricts) if (place.Length > 0 && spot.prefab.name.EndsWith(place)) return new Deadzone.Shelter { position = spot.position, yaw = spot.yaw };
            return main;
        }

        static IEnumerator Crates(AutoPilot pilot, PlayerAgent player)
        {
            int index = 0;
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>())
            {
                Vector3 at = crate.transform.position;
                if (!Deadzone.Contains(at, 0f)) continue;
                Vector3 front = -crate.transform.forward;
                float space = 2.4f;
                foreach (RaycastHit hit in Physics.RaycastAll(at + Vector3.up * 0.5f, front, 2.4f, Layers.worldMask | Layers.structureMask, QueryTriggerInteraction.Ignore)) if (hit.collider.GetComponentInParent<LootCrate>() == null) space = Mathf.Min(space, hit.distance);
                AutoPilot7ZONAS.Check(pilot, space > 1f, $"caixa {index} {crate.tableId} em {Deadzone.Local(at):0.0} virada {crate.transform.eulerAngles.y - Deadzone.yaw:0}: {space:0.0} m livres na frente");
                crate.ServerOpen(player);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, $"caixa{index:00}", at + front * Mathf.Max(0.6f, Mathf.Min(1.9f, space - 0.2f)) + Vector3.up * 1.6f, at + Vector3.up * 0.3f, 0.6f);
                index++;
            }
        }

        static Vector3 Spot(Deadzone.Shelter home, string[] parts, int at)
        {
            Vector3 point = home.World(new Vector3(Number(parts[at]), Number(parts[at + 1]), Number(parts[at + 2])));
            return parts[at + 1][0] == '+' ? AutoPilot7ZONAS.Above(point, Number(parts[at + 1])) : point;
        }

        static float Number(string text) => float.Parse(text, CultureInfo.InvariantCulture);
    }
}
