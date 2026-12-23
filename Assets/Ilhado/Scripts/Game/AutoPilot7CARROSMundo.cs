using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot7CARROSMundo
    {
        const float labHeight = 300f;

        static int passed;
        static int failed;
        static Vector2 move;
        static bool boost;
        static bool sink;
        static bool driving;
        static bool started;
        static Keyboard keyboard;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
            Still();
            driving = false;
            started = false;
            keyboard = null;
        }

        internal static void Register()
        {
            AutoPilot.RegisterMode("carrosMundo", (pilot, player, t) => Drive(pilot, player, t, World));
            AutoPilot.RegisterMode("carrosVolta", (pilot, player, t) => Drive(pilot, player, t, Back));
            AutoPilot.RegisterMode("carrosGuia", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? HostFlight : GuestFlight));
            AutoPilot.ShareMode("carrosGuia");
        }

        static void Still()
        {
            move = Vector2.zero;
            boost = false;
            sink = false;
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            if (t < 2f) return;
            if (!started)
            {
                started = true;
                pilot.StartCoroutine(routine(pilot, player));
            }
            if (!driving) return;
            GameInput.simulatedMove = move;
            GameInput.simulatedSprint = boost;
            GameInput.simulatedCrouch = sink;
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float end = Time.time + limit;
            while (!ready() && Time.time < end) yield return null;
        }

        static GameObject Slab(string name, Vector3 center, Vector3 size)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.layer = Layers.world;
            box.transform.position = center;
            box.transform.localScale = size;
            if (Game.terrain != null && Game.terrain.terrainMaterial != null) box.GetComponent<Renderer>().sharedMaterial = Game.terrain.terrainMaterial;
            Physics.SyncTransforms();
            return box;
        }

        static IEnumerator Shoot(AutoPilot pilot, PlayerAgent player, string name, Vector3 from, Vector3 target)
        {
            PlayerCameraRig rig = player.cameraRig;
            rig.enabled = false;
            if (rig.viewModelCamera != null) rig.viewModelCamera.cullingMask = 0;
            rig.transform.SetPositionAndRotation(from, Quaternion.LookRotation(target - from));
            rig.worldCamera.transform.localRotation = Quaternion.identity;
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
            rig.enabled = true;
        }

        static IEnumerator Alive(PlayerAgent player)
        {
            player.vitals.godMode = false;
            if (!player.isAlive)
            {
                yield return new WaitForSeconds(1f);
                Game.session.RespawnPlayer(player, false);
            }
            yield return Until(() => player.isAlive, 3f);
            player.vitals.ServerReviveFull();
            yield return new WaitForSeconds(0.3f);
        }

        static Vehicle Make(string kind, Vector3 position, float yaw)
        {
            Vehicle vehicle = VehicleSystem.instance.Spawn(kind, position, Quaternion.Euler(0f, yaw, 0f), Swatch.ClothRed);
            vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            return vehicle;
        }

        static void TurnTo(PlayerAgent player, float yaw, float pitch) => player.motor.AddRecoil(player.motor.pitch - pitch, Mathf.DeltaAngle(player.motor.yaw, yaw));

        static bool Mountain(List<Vector4> used, float least, float most, out Vector3 start, out float yaw, out float slope)
        {
            TerrainGenerator terrain = Game.terrain;
            start = Vector3.zero;
            yaw = 0f;
            slope = 0f;
            for (int i = 0; i < 6000; i++)
            {
                Vector2 spot = Random.insideUnitCircle * (terrain.boundaryRadius * 0.85f);
                Vector3 normal = terrain.GetNormal(spot.x, spot.y);
                float steep = Mathf.Acos(Mathf.Clamp(normal.y, -1f, 1f)) * Mathf.Rad2Deg;
                if (steep < least || steep > most || !terrain.IsLand(spot.x, spot.y)) continue;
                Vector3 back = new Vector3(normal.x, 0f, normal.z).normalized;
                Vector3 from = new Vector3(spot.x, 0f, spot.y) + back * 85f;
                float level = terrain.GetHeight(spot.x, spot.y);
                float highest = -100f;
                for (int k = 1; k <= 8; k++) highest = Mathf.Max(highest, terrain.GetHeight(spot.x + back.x * k * 12f, spot.y + back.z * k * 12f));
                float beyond = terrain.GetHeight(spot.x - back.x * 12f, spot.y - back.z * 12f);
                if (highest > level - 8f || beyond < level + 6f) continue;
                bool near = false;
                foreach (Vector4 old in used) near |= (new Vector2(old.x, old.z) - spot).sqrMagnitude < 3600f;
                if (near) continue;
                used.Add(new Vector4(spot.x, 0f, spot.y, 0f));
                start = new Vector3(from.x, level, from.z);
                yaw = Mathf.Atan2(-back.x, -back.z) * Mathf.Rad2Deg;
                slope = steep;
                return true;
            }
            return false;
        }

        static IEnumerator World(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Note($"raio {Game.terrain.boundaryRadius:0}");
            var used = new List<Vector4>();
            Vector2[] slopes = { new Vector2(48f, 90f), new Vector2(48f, 90f), new Vector2(26f, 34f) };
            for (int i = 0; i < slopes.Length; i++)
            {
                yield return Alive(player);
                if (!Mountain(used, slopes[i].x, slopes[i].y, out Vector3 start, out float yaw, out float slope))
                {
                    pilot.Note($"sem morro de {slopes[i].x:0} a {slopes[i].y:0} graus");
                    continue;
                }
                var heli = (VehicleHeli)Make("helicoptero", start, yaw);
                yield return null;
                player.seat.ServerEnter(heli, 0);
                yield return Until(() => player.seat.isDriver, 2f);
                driving = true;
                heli.ServerPlace(start, Quaternion.Euler(0f, yaw, 0f), Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 20f);
                TurnTo(player, yaw, 8f);
                move = Vector2.up;
                boost = i == 1;
                float fastest = 0f;
                float closest = 99f;
                float end = Time.time + 9f;
                bool shown = false;
                while (Time.time < end && !heli.isWreck)
                {
                    fastest = Mathf.Max(fastest, heli.speed);
                    closest = Mathf.Min(closest, heli.altitude);
                    if (!shown && heli.rotorBroken.Value)
                    {
                        shown = true;
                        yield return Shoot(pilot, player, "morro_rotor_" + i, heli.transform.position - heli.transform.forward * 14f + Vector3.up * 7f, heli.transform.position);
                    }
                    yield return null;
                }
                bool wreck = heli.isWreck;
                bool gentle = slopes[i].y < 40f;
                Check(pilot, gentle ? !wreck : wreck && !player.isAlive, $"morro de {slope:0} graus a {fastest:0} m/s: explodiu={wreck}, rotor quebrado={heli.rotorBroken.Value}, vida {heli.health01 * 100f:0}%, piloto vivo={player.isAlive}, menor altura {closest:0.0}");
                if (wreck) yield return Shoot(pilot, player, "morro_" + i, heli.transform.position + new Vector3(-13f, 9f, -10f), heli.transform.position);
                Still();
                yield return new WaitForSeconds(1.5f);
                heli.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.5f);
            }
            yield return Water(pilot, player);
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f));
            yield return Cars(pilot, player);
            yield return Keys(pilot, player);
            Vehicle kept = Natural("carro");
            Vehicle bird = Natural("helicoptero");
            if (kept != null) kept.ServerRestore(new VehicleSave { locked = true, lockOwner = player.displayName });
            if (bird != null) ((VehicleHeli)bird).ServerBreakRotor(bird.transform.position + Vector3.up * 3f, Vector3.up);
            yield return new WaitForSeconds(1f);
            if (bird != null) yield return Shoot(pilot, player, "rotor_perto", bird.transform.position + bird.transform.rotation * new Vector3(3.5f, 4.2f, 5f), bird.transform.position + Vector3.up * 2.2f);
            pilot.Note($"para o save: trancado={kept != null && kept.isLocked}, sem rotor={bird != null}");
            pilot.Note("CARROS total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static Vehicle Natural(string kind)
        {
            foreach (Vehicle one in Vehicle.all) if (one.kind == kind && one.isRunnable && one.transform.position.y < labHeight - 50f) return one;
            return null;
        }

        static IEnumerator Back(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(3f);
            Vehicle kept = null;
            VehicleHeli bird = null;
            foreach (Vehicle one in Vehicle.all)
            {
                if (one.isLocked) kept = one;
                if (one is VehicleHeli heli && heli.isRotorGone) bird = heli;
            }
            Check(pilot, kept != null && kept.IsAllowed(player), $"tranca voltou do mundo salvo: {(kept != null ? kept.lockOwner.Value.ToString() : "nenhuma")}");
            Check(pilot, bird != null && !bird.canRun, "rotor quebrado voltou do mundo salvo");
            pilot.Leave();
        }

        static IEnumerator Water(AutoPilot pilot, PlayerAgent player)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 sea = Vector3.zero;
            for (float away = terrain.boundaryRadius * 0.6f; away < terrain.boundaryRadius - 30f; away += 5f)
            {
                sea = new Vector3(away, terrain.seaLevel + 45f, 0f);
                if (terrain.GetHeight(away, 0f) < terrain.seaLevel - 5f) break;
            }
            yield return Alive(player);
            var heli = (VehicleHeli)Make("helicoptero", sea, 0f);
            yield return null;
            player.seat.ServerEnter(heli, 0);
            yield return Until(() => player.seat.isDriver, 2f);
            heli.ServerPlace(sea, Quaternion.identity, Vector3.forward * 5f);
            yield return new WaitForSeconds(0.3f);
            heli.ServerBreakRotor(sea + Vector3.up * 3f, Vector3.up);
            yield return new WaitForSeconds(0.9f);
            pilot.Shot("queda_primeira_pessoa");
            yield return Until(() => heli.isWreck, 10f);
            Check(pilot, heli.isWreck && !player.isAlive, $"sem rotor cai no mar e mata: explodiu={heli.isWreck}, piloto vivo={player.isAlive}");
            yield return new WaitForSeconds(1f);
            heli.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Cars(AutoPilot pilot, PlayerAgent player)
        {
            yield return Alive(player);
            yield return new WaitForSeconds(5f);
            Vehicle hit = Make("picape", new Vector3(0f, labHeight + 0.1f, 22f), 90f);
            Vehicle car = Make("carro", new Vector3(0f, labHeight + 0.1f, 0f), 0f);
            yield return null;
            player.seat.ServerEnter(car, 0);
            yield return Until(() => player.seat.isDriver, 2f);
            car.ServerPlace(new Vector3(0f, labHeight + 0.1f, 0f), Quaternion.identity, new Vector3(0f, 0f, 21f));
            move = Vector2.up;
            yield return new WaitForSeconds(1.05f);
            yield return Shoot(pilot, player, "carro_contra_carro", new Vector3(-9f, labHeight + 4f, 14f), new Vector3(0f, labHeight + 1f, 20f));
            yield return new WaitForSeconds(1.2f);
            Still();
            Check(pilot, car.isRunnable && hit.isRunnable && car.health01 < 0.9f && hit.health01 < 0.95f && player.isAlive, $"carro contra carro a 21 m/s: {car.health01 * 100f:0}% e {hit.health01 * 100f:0}%, motorista {player.vitals.health.Value:0}, empurrou para {hit.transform.position.z:0.0}");
            player.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            car.NetworkObject.Despawn(true);
            hit.NetworkObject.Despawn(true);
        }

        static IEnumerator Press(Key key, float seconds)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return new WaitForSeconds(seconds);
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return new WaitForSeconds(0.7f);
        }

        static IEnumerator Keys(AutoPilot pilot, PlayerAgent player)
        {
            yield return Alive(player);
            driving = false;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>("TesteTeclado");
            Vehicle car = Make("carro", new Vector3(40f, labHeight + 0.1f, 0f), 0f);
            player.ServerTeleport(new Vector3(37.9f, labHeight + 0.1f, 0.2f), 90f);
            yield return new WaitForSeconds(1.5f);
            pilot.Note("aviso: " + player.interactor.currentPrompt);
            yield return Press(Key.F, 0.8f);
            Check(pilot, car.isLocked && !player.seat.isLinked, "segurar F por fora tranca sem entrar");
            pilot.Shot("segurou_trancou");
            yield return Press(Key.F, 0.12f);
            Check(pilot, player.seat.isDriver && car.isLocked, "toque curto em F entra no próprio carro trancado");
            yield return new WaitForSeconds(0.3f);
            pilot.Shot("dentro_trancado");
            yield return Press(Key.R, 0.1f);
            Check(pilot, !car.isLocked, "R no volante destranca");
            yield return Press(Key.F, 0.1f);
            Check(pilot, !player.seat.isLinked, "F sai do carro");
            InputSystem.RemoveDevice(keyboard);
        }

        static PlayerAgent Guest(PlayerAgent host)
        {
            foreach (PlayerAgent one in Game.players) if (one != null && one != host && one.IsSpawned) return one;
            return null;
        }

        static IEnumerator HostFlight(AutoPilot pilot, PlayerAgent player)
        {
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f));
            Slab("Morro", new Vector3(0f, labHeight + 30f, 75f), new Vector3(60f, 60f, 4f));
            player.vitals.godMode = true;
            player.ServerTeleport(new Vector3(-20f, labHeight + 0.1f, 0f), 90f);
            yield return Until(() => Guest(player) != null, 120f);
            PlayerAgent guest = Guest(player);
            float began = Time.time;
            pilot.Note("convidado apareceu");
            yield return Until(() => guest.isIdentified && !guest.displayName.StartsWith("Jogador "), 90f);
            pilot.Note($"nome do convidado chegou {Time.time - began:0.0} s depois");
            yield return new WaitForSeconds(6f);
            for (int i = 0; i < 4; i++)
            {
                Vector3 place = new Vector3(2.1f, labHeight + 0.1f, 0.2f + i);
                float asked = Time.time;
                guest.ServerTeleport(place, 270f);
                yield return Until(() => Vector3.Distance(guest.transform.position, place) < 0.5f, 25f);
                pilot.Note($"posição do convidado chegou em {Time.time - asked:0.00} s, ping {player.NetworkManager.NetworkConfig.NetworkTransport.GetCurrentRtt(guest.OwnerClientId)} ms, quadro {Time.smoothDeltaTime * 1000f:0} ms");
                yield return new WaitForSeconds(1f);
            }
            Vehicle car = Make("carro", new Vector3(0f, labHeight + 0.1f, 0f), 0f);
            player.ServerTeleport(new Vector3(-1.9f, labHeight + 0.1f, 0.2f), 90f);
            yield return new WaitForSeconds(1.5f);
            car.AskLock();
            yield return Until(() => car.isLocked, 2f);
            Check(pilot, car.isLocked && !car.IsAllowed(guest), "trancado para quem é de fora");
            Game.groups.RequestCreateGroupRpc();
            yield return new WaitForSeconds(0.5f);
            Game.groups.RequestInviteRpc(guest.OwnerClientId);
            yield return Until(() => guest.groupId.Value != 0 && guest.groupId.Value == player.groupId.Value, 15f);
            yield return new WaitForSeconds(2.5f);
            Check(pilot, car.IsAllowed(guest), $"entrou no grupo e já pode abrir: grupos {player.groupId.Value} e {guest.groupId.Value}, tranca {car.lockGroup.Value}");
            yield return Until(() => guest.seat.isDriver, 15f);
            Check(pilot, guest.seat.isDriver && car.isLocked, "amigo do grupo entra no trancado");
            Vector3 up = new Vector3(0f, labHeight + 25f, 0f);
            guest.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(1f);
            var heli = (VehicleHeli)Make("helicoptero", up, 0f);
            yield return null;
            heli.ServerPlace(up, Quaternion.identity, Vector3.zero);
            guest.seat.ServerEnter(heli, 0);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, heli.OwnerClientId == guest.OwnerClientId, "convidado pilota");
            yield return Until(() => heli.isWreck, 25f);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, heli.isWreck && !guest.isAlive, $"convidado bate no morro: explodiu={heli.isWreck}, rotor={heli.rotorBroken.Value}, vivo={guest.isAlive}, vida {heli.health01 * 100f:0}%");
            yield return new WaitForSeconds(1f);
            pilot.Note("CARROS total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static IEnumerator GuestFlight(AutoPilot pilot, PlayerAgent player)
        {
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f));
            Slab("Morro", new Vector3(0f, labHeight + 30f, 75f), new Vector3(60f, 60f, 4f));
            pilot.Note($"convidado pronto, nome {player.displayName}");
            float end = Time.time + 200f;
            while (Time.time < end && player.groupId.Value == 0)
            {
                foreach (int invite in new List<int>(Game.groups.pendingInvites)) Game.groups.AcceptInvite(invite);
                yield return new WaitForSeconds(0.5f);
            }
            Vehicle car = null;
            foreach (Vehicle one in Vehicle.all) if (Vector3.Distance(one.transform.position, player.transform.position) < 8f) car = one;
            yield return Until(() => car == null || car.IsAllowed(player), 10f);
            yield return new WaitForSeconds(3f);
            if (car != null) pilot.Note("aviso para o amigo: " + car.GetPrompt(player));
            if (car != null) car.Interact(player);
            yield return Until(() => player.seat.isDriver && player.seat.vehicle is VehicleHeli, 40f);
            if (!player.seat.isDriver) yield break;
            var heli = (VehicleHeli)player.seat.vehicle;
            driving = true;
            yield return new WaitForSeconds(1f);
            TurnTo(player, 0f, 8f);
            yield return Until(() => heli.spool > 0.95f, 8f);
            move = Vector2.up;
            yield return Until(() => heli.isRotorGone || heli.isWreck, 14f);
            pilot.Shot("convidado_bateu");
            yield return new WaitForSeconds(0.7f);
            pilot.Shot("convidado_depois");
            pilot.Note($"convidado: destroço={heli.isWreck}, rotor={heli.isRotorGone}, vivo={player.isAlive}");
        }
    }
}
