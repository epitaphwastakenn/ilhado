using System.Collections;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot89GADO
    {
        static readonly string[] couples = { "vaca,bezerro", "cavalo,potro", "porco,leitao", "ovelha,ovelha,cordeiro", "galinha,galinha,galinha,galo,pintinho", "cavalo,cavalo,cavalo", "papagaio,papagaio" };

        static Vector2 wish;
        static bool dash;

        public static void Register()
        {
            AutoPilot.RegisterMode("gadoFotos", (pilot, player, t) => Drive(pilot, player, t, false));
            AutoPilot.RegisterMode("gadoMonta", (pilot, player, t) => Drive(pilot, player, t, true));
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, bool rideOnly)
        {
            GameInput.simulatedMove = wish;
            GameInput.simulatedSprint = dash;
            if (t > 1f && pilot.Once("gadoFotos")) pilot.StartCoroutine(Show(pilot, player, rideOnly));
        }

        static Vector3 At(Vector3 flat, float x, float z) => AutoPilot6BICHOS.Ground(flat + new Vector3(x, 0f, z));

        static void Put<T>(AnimalBehaviour animal, string field, T value)
        {
            FieldInfo found = typeof(AnimalBehaviour).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            if (found != null && found.GetValue(animal) is NetworkVariable<T> shown) shown.Value = value;
        }

        static void Clear()
        {
            for (int i = AnimalSystem.all.Count - 1; i >= 0; i--) if (AnimalSystem.all[i] != null && AnimalSystem.all[i].IsSpawned) AnimalSystem.all[i].NetworkObject.Despawn(true);
        }

        static void Look(AutoPilot pilot, string name, Vector3 target, Vector3 way, float distance, float view = 40f)
        {
            Vector3 eye = target + way.normalized * distance;
            eye.y = Mathf.Max(eye.y, Game.terrain.GetHeight(eye.x, eye.z) + 0.25f);
            pilot.DroneShot(name, eye, target, view, 500f);
        }

        static IEnumerator Group(AutoPilot pilot, Vector3 flat, string ids, int number, string suffix, bool far)
        {
            Clear();
            yield return null;
            string[] names = ids.Split(',');
            AnimalKind first = AnimalBook.Find(names[0]);
            float gap = Mathf.Max(0.55f, first.length * 0.75f);
            float tall = 0f;
            for (int i = 0; i < names.Length; i++)
            {
                AnimalBehaviour animal = AnimalSystem.ServerSpawn(names[i], At(flat, (i - (names.Length - 1) * 0.5f) * gap, 0f), 125f);
                if (animal == null)
                {
                    pilot.Note("FALHA sem " + names[i]);
                    continue;
                }
                animal.ServerStay(AnimalState.Idle, 60f);
                if (names[i] == names[0]) Put(animal, "coatShown", (byte)i);
                if (names[i] == "ovelha" && i == 1) Put(animal, "shornShown", true);
                tall = Mathf.Max(tall, animal.kind.height);
            }
            yield return new WaitForSeconds(1.3f);
            Vector3 middle = At(flat, 0f, 0f) + Vector3.up * tall * 0.5f;
            float size = gap * names.Length * 0.9f + tall;
            Look(pilot, "grupo" + number + suffix, middle, new Vector3(0.25f, 0.28f, -1f), size * 1.15f);
            if (suffix.Length > 0 && number == 1)
            {
                foreach (AnimalBehaviour animal in AnimalSystem.all) foreach (Renderer part in animal.GetComponentsInChildren<Renderer>()) part.material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
                yield return null;
                Look(pilot, "grupo1_semreflexo", middle, new Vector3(0.25f, 0.28f, -1f), size * 1.15f);
                foreach (AnimalBehaviour animal in AnimalSystem.all) foreach (Renderer part in animal.GetComponentsInChildren<Renderer>()) part.material.SetFloat("_Smoothness", 0f);
                yield return null;
                Look(pilot, "grupo1_fosco", middle, new Vector3(0.25f, 0.28f, -1f), size * 1.15f);
            }
            if (far) Look(pilot, "longe" + number + suffix, middle, new Vector3(0.1f, 0.12f, -1f), 15f, 60f);
        }

        static float Clear(Vector3 flat, float yaw)
        {
            Vector3 way = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            float free = 0f;
            for (float along = -6f; along < 60f; along += 1f)
            {
                Vector3 spot = AutoPilot6BICHOS.Ground(flat + way * along);
                if (!Game.terrain.IsLand(spot.x, spot.z) || Physics.CheckSphere(spot + Vector3.up * 1.6f, 1.2f, Layers.worldMask) || Game.pois.IsInsidePoi(spot, 3f)) break;
                free = along;
            }
            return free;
        }

        static IEnumerator Ride(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Clear();
            yield return null;
            float yaw = 0f;
            for (float turn = 0f; turn < 360f; turn += 10f) if (Clear(flat, turn) > Clear(flat, yaw)) yaw = turn;
            Vector3 start = AutoPilot6BICHOS.Ground(flat + Quaternion.Euler(0f, yaw, 0f) * Vector3.back * 5f);
            pilot.Note("livre " + Clear(flat, yaw) + " m");
            AnimalBehaviour horse = AnimalSystem.ServerSpawn("cavalo", start, yaw);
            if (horse == null) yield break;
            Put(horse, "coatShown", (byte)0);
            player.motor.Teleport(start + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * 1.6f + Vector3.up * 0.1f, yaw - 90f);
            horse.ServerTame(player);
            Put(horse, "traits", (byte)3);
            yield return new WaitForSeconds(0.6f);
            bool up = player.seat.ServerMount(horse);
            yield return new WaitForSeconds(1.2f);
            pilot.Note("montou=" + up + " " + player.seat.isMounted + " sela=" + horse.isSaddled);
            player.cameraRig.SetThirdPerson(true);
            player.motor.Face(yaw, 0f);
            yield return new WaitForSeconds(0.6f);
            Transform body = horse.transform;
            Vector3 Chest() => body.position + Vector3.up * 1.35f;
            Look(pilot, "sela_lado", Chest(), body.right, 3.6f);
            Look(pilot, "sela_frente", Chest(), body.forward + body.right * 0.55f + Vector3.up * 0.15f, 3.6f);
            Look(pilot, "sela_tras", Chest(), -body.forward - body.right * 0.6f + Vector3.up * 0.3f, 3.6f);
            Look(pilot, "sela_mao", Chest() + body.forward * 0.35f + Vector3.up * 0.3f, body.forward * 0.5f + body.right + Vector3.up * 0.5f, 1.5f);
            Look(pilot, "sela_pe", body.position + Vector3.up * 0.95f, body.right + body.forward * 0.3f, 1.5f);
            string[] names = { "passo", "trote", "galope" };
            for (int i = 0; i < 3; i++)
            {
                player.motor.Teleport(start + Vector3.up * 0.1f, yaw);
                player.motor.Face(yaw, 0f);
                wish = new Vector2(0f, i == 0 ? 0.28f : 1f);
                dash = i == 2;
                yield return new WaitForSeconds(i == 2 ? 1.3f : 2f);
                for (int shot = 0; shot < 4; shot++)
                {
                    yield return new WaitForEndOfFrame();
                    Look(pilot, names[i] + shot, Chest(), body.right + body.forward * (shot == 3 ? 0.8f : 0.1f), 4.2f);
                    yield return new WaitForSeconds(0.11f);
                }
                Vector3 speed = player.motor.velocity;
                pilot.Note(names[i] + " " + new Vector2(speed.x, speed.z).magnitude.ToString("F1") + " m/s clipe " + horse.GetComponent<BeastBody>().action);
            }
            wish = Vector2.zero;
            dash = false;
            yield return new WaitForSeconds(2.5f);
            player.seat.ServerDismount(Vector3.zero);
            yield return new WaitForSeconds(0.8f);
        }

        static IEnumerator Shoulder(AutoPilot pilot, PlayerAgent player, Vector3 flat)
        {
            Clear();
            yield return null;
            player.motor.Teleport(At(flat, 0f, 0f) + Vector3.up * 0.1f, 180f);
            player.inventory.ServerClear();
            AnimalBehaviour parrot = AnimalSystem.ServerSpawn("papagaio", At(flat, 1f, 0f), 0f);
            if (parrot == null) yield break;
            parrot.ServerTame(player);
            parrot.Settle(At(flat, 1f, 0f));
            yield return new WaitForSeconds(0.5f);
            pilot.Note("ombro=" + parrot.ServerAct(player) + " " + parrot.isPerched);
            yield return new WaitForSeconds(1.5f);
            Transform body = player.transform;
            Vector3 neck = body.position + Vector3.up * 1.55f;
            Look(pilot, "ombro_frente", neck, body.forward + body.right * 0.3f + Vector3.up * 0.15f, 1.6f);
            Look(pilot, "ombro_lado", neck, body.right, 1.6f);
            Look(pilot, "ombro_outro", neck, -body.right, 1.6f);
            Look(pilot, "ombro_tras", neck, -body.forward + Vector3.up * 0.3f, 1.6f);
        }

        static IEnumerator Lying(AutoPilot pilot, Vector3 flat)
        {
            foreach (string id in new[] { "cavalo", "galinha", "papagaio", "galo" })
            {
                Clear();
                yield return null;
                AnimalBehaviour animal = AnimalSystem.ServerSpawn(id, At(flat, 0f, 0f), 90f);
                if (animal == null) continue;
                animal.ServerStay(AnimalState.Idle, 1.2f);
                yield return new WaitForSeconds(1f);
                animal.ServerStay(AnimalState.Rest, 30f);
                float size = Mathf.Max(animal.kind.length, animal.kind.height);
                for (int i = 0; i < 4; i++)
                {
                    yield return new WaitForSeconds(i == 3 ? 1.2f : 0.25f);
                    Look(pilot, "deita_" + id + i, animal.transform.position + Vector3.up * animal.kind.height * 0.4f, new Vector3(0.3f, 0.25f, -1f), size * 1.5f + 0.3f);
                }
                animal.ServerStay(AnimalState.Graze, 30f);
                yield return new WaitForSeconds(1.5f);
                Look(pilot, "pasta_" + id, animal.transform.position + Vector3.up * animal.kind.height * 0.4f, new Vector3(0.3f, 0.25f, -1f), size * 1.5f + 0.3f);
            }
        }

        static IEnumerator Show(AutoPilot pilot, PlayerAgent player, bool rideOnly)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            AutoPilot6BICHOS.Quiet();
            AutoPilot6BICHOS.SetClock(false, 0.3f);
            AnimalSystem.directing = false;
            Vector3 flat = AutoPilot6BICHOS.FlatSpot(22f);
            player.motor.Teleport(At(flat, 0f, 34f) + Vector3.up * 0.1f, 180f);
            yield return new WaitForSeconds(4f);
            if (!rideOnly) for (int i = 0; i < couples.Length; i++) yield return Group(pilot, flat, couples[i], i, "", true);
            if (!rideOnly) yield return Lying(pilot, flat);
            yield return Ride(pilot, player, flat);
            yield return Shoulder(pilot, player, flat);
            if (rideOnly)
            {
                pilot.Leave();
                yield break;
            }
            player.motor.Teleport(At(flat, 0f, 34f) + Vector3.up * 0.1f, 180f);
            AutoPilot6BICHOS.SetClock(true, 0.4f);
            yield return new WaitForSeconds(3f);
            for (int i = 0; i < couples.Length; i++) yield return Group(pilot, flat, couples[i], i, "_noite", false);
            Clear();
            pilot.Leave();
        }
    }
}
