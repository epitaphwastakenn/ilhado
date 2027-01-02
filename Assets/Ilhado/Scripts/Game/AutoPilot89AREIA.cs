using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot89AREIA
    {
        static readonly (string id, AnimalState state, float wait, float side)[] desert =
        {
            ("camelo", AnimalState.Idle, 1.5f, 60f), ("camelo", AnimalState.Roam, 1.5f, 90f), ("camelo", AnimalState.Graze, 2f, 60f), ("camelo", AnimalState.Rest, 1.2f, 70f), ("camelo", AnimalState.Rest, 4f, 70f), ("camelinho", AnimalState.Idle, 1.5f, 50f),
            ("suricato", AnimalState.Watch, 2.5f, 40f), ("suricato", AnimalState.Alert, 0.6f, 40f), ("feneco", AnimalState.Alert, 0.8f, 40f), ("feneco", AnimalState.Graze, 1.5f, 60f), ("orix", AnimalState.Idle, 1.5f, 50f), ("orix", AnimalState.Graze, 2f, 60f), ("orix", AnimalState.Warn, 0.9f, 70f), ("hiena", AnimalState.Idle, 1.5f, 50f), ("hiena", AnimalState.Alert, 0.9f, 40f),
            ("cascavel", AnimalState.Idle, 2f, 50f), ("cascavel", AnimalState.Warn, 2f, 25f), ("cascavel", AnimalState.Warn, 2.4f, 90f), ("abutre", AnimalState.Perch, 2f, 40f), ("abutre", AnimalState.Graze, 2f, 60f), ("lagarto_sol", AnimalState.Idle, 1.2f, 40f), ("lagarto_sol", AnimalState.Rest, 2f, 60f)
        };
        static readonly (string id, AnimalState state, float wait, float side)[] cave =
        {
            ("axolote_lume", AnimalState.Idle, 1.5f, 30f), ("axolote_lume", AnimalState.Curious, 1f, 30f), ("axolote_lume", AnimalState.Roam, 1.5f, 80f), ("axolote_lume", AnimalState.Rest, 2f, 50f), ("besouro_geodo", AnimalState.Idle, 1.5f, 40f), ("besouro_geodo", AnimalState.Roam, 2f, 80f), ("besouro_geodo", AnimalState.Curious, 0.9f, 110f), ("besouro_geodo", AnimalState.Rest, 2f, 40f),
            ("caracol_musgo", AnimalState.Idle, 1.5f, 40f), ("caracol_musgo", AnimalState.Roam, 2f, 90f), ("caracol_musgo", AnimalState.Graze, 2f, 60f), ("caracol_musgo", AnimalState.Curious, 1.2f, 50f)
        };

        public static void Register() => AutoPilot.RegisterMode("areiaFotos", (pilot, player, t) => { if (t > 1f && pilot.Once("areiaStart")) pilot.StartCoroutine(Run(pilot, player)); });

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot6BICHOS.Quiet();
            AnimalSystem.directing = false;
            AutoPilot6BICHOS.SetClock(false, 0.3f);
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(14f);
            player.ServerTeleport(AutoPilot6BICHOS.Ground(flat + Vector3.back * 34f) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(5f);
            bool sand = pilot.mapNumber == 2;
            int number = 0;
            foreach ((string id, AnimalState state, float wait, float side) in sand ? desert : cave)
            {
                AnimalBehaviour animal = AnimalSystem.ServerSpawn(id, flat, 90f);
                if (animal == null) { pilot.Note("FALHA nao nasce: " + id); continue; }
                yield return new WaitForSeconds(0.5f);
                animal.ServerStay(state, 30f);
                yield return new WaitForSeconds(wait);
                Shoot(pilot, $"{number++:00}_{id}_{state}", animal, side, 1.35f);
                yield return new WaitForSeconds(0.25f);
                if (animal.IsSpawned) animal.NetworkObject.Despawn(true);
                yield return null;
            }
            if (sand) yield return Meet(pilot, player, flat);
            if (sand) yield return Ride(pilot, player, flat);
            pilot.Leave();
        }

        static void Shoot(AutoPilot pilot, string label, AnimalBehaviour animal, float side, float gap)
        {
            float size = Mathf.Max(animal.kind.length, animal.kind.height);
            Vector3 middle = animal.transform.position + Vector3.up * (animal.kind.height * 0.55f);
            Vector3 eye = middle + animal.transform.rotation * Quaternion.Euler(0f, side, 0f) * new Vector3(0f, 0.3f, 1f) * (size * gap + 0.35f);
            pilot.DroneShot(label, eye, middle, 45f, 500f);
        }

        static IEnumerator Meet(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            foreach ((string id, float gap, float side) in new[] { ("cascavel", 3.4f, 35f), ("orix", 6f, 60f) })
            {
                player.ServerTeleport(AutoPilot6BICHOS.Ground(flat + Vector3.back * gap) + Vector3.up * 0.1f, 0f);
                AnimalBehaviour animal = AnimalSystem.ServerSpawn(id, flat, 180f);
                for (int i = 0; i < 4; i++)
                {
                    yield return new WaitForSeconds(i == 0 ? 0.8f : 1.2f);
                    if (animal == null || !animal.IsSpawned) break;
                    Shoot(pilot, $"80_{id}_perto{i}_{animal.state}", animal, side, id == "cascavel" ? 0.8f : 1.2f);
                }
                if (animal != null && animal.IsSpawned) animal.NetworkObject.Despawn(true);
            }
        }

        static IEnumerator Ride(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            AnimalBehaviour camel = AnimalSystem.ServerSpawn("camelo", flat, 90f);
            yield return new WaitForSeconds(0.5f);
            player.ServerTeleport(camel.transform.position + Vector3.forward * 1.4f, 180f);
            yield return new WaitForSeconds(0.6f);
            camel.ServerTame(player);
            camel.traits.Value |= 2;
            yield return new WaitForSeconds(0.4f);
            pilot.Note("montou no camelo: " + camel.ServerMount(player));
            yield return new WaitForSeconds(0.5f);
            if (player.cameraRig != null && !player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1.5f);
            Shoot(pilot, "90_montado_lado", camel, 90f, 1.3f);
            yield return new WaitForSeconds(0.3f);
            Shoot(pilot, "91_montado_frente", camel, 30f, 1.3f);
            yield return new WaitForSeconds(0.3f);
            Shoot(pilot, "92_montado_tras", camel, 205f, 1.3f);
            yield return new WaitForSeconds(0.3f);
        }
    }
}
