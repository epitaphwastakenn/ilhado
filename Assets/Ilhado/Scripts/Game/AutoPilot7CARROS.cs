using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot7CARROS
    {
        const float labHeight = 300f;

        static int passed;
        static int failed;
        static Vector2 move;
        static bool sink;
        static bool driving;
        static bool started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
            move = Vector2.zero;
            sink = false;
            driving = false;
            started = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("carrosBatida", (pilot, player, t) => Drive(pilot, player, t, Crashes));
            AutoPilot.RegisterMode("carrosAtropela", (pilot, player, t) => Drive(pilot, player, t, Bowling));
            AutoPilot.RegisterMode("carrosRede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? HostLock : GuestLock));
            AutoPilot.ShareMode("carrosRede");
            AutoPilot7CARROSMundo.Register();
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
            GameInput.simulatedCrouch = sink;
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void End(AutoPilot pilot)
        {
            pilot.Note("CARROS total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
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
            if (player.model != null)
            {
                player.model.SetHeadless(false);
                player.model.SetFirstPersonMode(false);
            }
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
            rig.enabled = true;
        }

        static IEnumerator Alive(PlayerAgent player)
        {
            player.vitals.godMode = false;
            if (player.isAlive && player.vitals.health.Value > 99f) yield break;
            if (!player.isAlive) Game.session.RespawnPlayer(player, false);
            yield return Until(() => player.isAlive, 3f);
            player.vitals.ServerReviveFull();
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Craft(PlayerAgent player, string kind, Vector3 position, Vector3 push, System.Action<Vehicle> done)
        {
            yield return Alive(player);
            Vehicle vehicle = VehicleSystem.instance.Spawn(kind, position, Quaternion.identity, Swatch.ClothRed);
            vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            yield return null;
            player.seat.ServerEnter(vehicle, 0);
            yield return Until(() => player.seat.isDriver, 2f);
            driving = true;
            vehicle.ServerPlace(position, Quaternion.identity, push);
            done(vehicle);
        }

        static IEnumerator Clean(Vehicle vehicle)
        {
            move = Vector2.zero;
            sink = false;
            yield return new WaitForSeconds(1.2f);
            if (vehicle != null && vehicle.IsSpawned) vehicle.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Crashes(AutoPilot pilot, PlayerAgent player)
        {
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f));
            GameObject wall = Slab("Morro", new Vector3(0f, labHeight + 30f, 60f), new Vector3(60f, 60f, 4f));
            Vehicle made = null;

            yield return Craft(player, "helicoptero", new Vector3(0f, labHeight + 25f, 10f), new Vector3(0f, 0f, 22f), vehicle => made = vehicle);
            var heli = (VehicleHeli)made;
            move = Vector2.up;
            yield return Until(() => heli.isWreck, 8f);
            Check(pilot, heli.isWreck && !player.isAlive, $"batida de frente explode e mata: destroço={heli.isWreck}, rotor quebrado={heli.rotorBroken.Value}, piloto vivo={player.isAlive}");
            yield return Shoot(pilot, player, "batida", heli.transform.position + new Vector3(-16f, 4f, -14f), heli.transform.position);
            yield return Clean(heli);
            Object.Destroy(wall);

            GameObject pole = Slab("Poste", new Vector3(6.4f, labHeight + 30f, 0f), new Vector3(1f, 60f, 1f));
            yield return Craft(player, "helicoptero", new Vector3(0f, labHeight + 28f, 0f), new Vector3(3f, 0f, 0f), vehicle => made = vehicle);
            heli = (VehicleHeli)made;
            move = Vector2.right;
            yield return Until(() => heli.rotorBroken.Value, 6f);
            float height = heli.transform.position.y - labHeight;
            Check(pilot, heli.rotorBroken.Value && heli.isRunnable && player.isAlive, $"só o rotor encosta: quebra a {height:0} m, vida {heli.health01 * 100f:0}%, piloto vivo={player.isAlive}");
            yield return new WaitForSeconds(0.25f);
            yield return Shoot(pilot, player, "rotor", heli.transform.position + new Vector3(-9f, 4f, -9f), heli.transform.position + Vector3.up * 2f);
            yield return new WaitForSeconds(0.6f);
            Check(pilot, heli.velocity.y < -3f && Mathf.Abs(heli.spin.y) > 1.5f, $"cai girando: descida {-heli.velocity.y:0.0} m/s, giro {heli.spin.y:0.0}");
            yield return Shoot(pilot, player, "queda", heli.transform.position + new Vector3(-9f, 3f, -9f), heli.transform.position + Vector3.up);
            float began = Time.time;
            yield return Until(() => heli.isWreck, 10f);
            Check(pilot, heli.isWreck && !player.isAlive, $"chega ao chão, explode e mata em {Time.time - began + 0.9f:0.0} s");
            yield return Clean(heli);
            Object.Destroy(pole);

            yield return Craft(player, "helicoptero", new Vector3(0f, labHeight + 9f, 0f), Vector3.zero, vehicle => made = vehicle);
            heli = (VehicleHeli)made;
            sink = true;
            yield return Until(() => heli.isLanded, 14f);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, heli.isLanded && heli.health01 > 0.99f && player.isAlive, $"pouso normal não machuca: toque {heli.touchdown:0.0} m/s, vida {heli.health01 * 100f:0}%");
            sink = false;
            heli.ServerPlace(new Vector3(0f, labHeight + 0.25f, 0f), Quaternion.identity, new Vector3(0f, -5.4f, 0f));
            yield return new WaitForSeconds(1f);
            Check(pilot, heli.isRunnable && heli.health01 < 0.9f && player.isAlive, $"pancada leve estraga: vida {heli.health01 * 100f:0}%");
            float before = heli.health01;
            heli.ServerBreakRotor(heli.transform.position + Vector3.up * 3f, Vector3.up);
            yield return new WaitForSeconds(0.6f);
            yield return Shoot(pilot, player, "rotor_chao", heli.transform.position + new Vector3(-7f, 5f, 7f), heli.transform.position + Vector3.up * 2f);
            heli.ServerRepair(1f);
            yield return null;
            Check(pilot, !heli.isRotorGone && heli.rotorShield.enabled, "kit de reparo devolve o rotor");
            yield return Clean(heli);

            GameObject block = Slab("Muro", new Vector3(0f, labHeight + 2f, 20f), new Vector3(20f, 4f, 1f));
            foreach (float pace in new[] { 9f, 22f })
            {
                yield return Alive(player);
                yield return new WaitForSeconds(5.2f);
                yield return Craft(player, "carro", new Vector3(0f, labHeight + 0.1f, 0f), new Vector3(0f, 0f, pace), vehicle => made = vehicle);
                move = Vector2.up;
                float life = player.vitals.health.Value;
                float fastest = 0f;
                float end = Time.time + 2.8f;
                made.health.OnValueChanged += (old, now) => pilot.Note($"lataria {old:0} -> {now:0} em z={made.transform.position.z:0.0}");
                while (Time.time < end)
                {
                    fastest = Mathf.Max(fastest, made.speed);
                    yield return null;
                }
                bool hard = pace > 15f;
                float hurt = life - player.vitals.health.Value;
                Check(pilot, made.isRunnable && player.isAlive && (hard ? made.health01 < 0.65f && hurt > 15f : made.health01 < 0.98f && hurt < 35f), $"carro no muro a {fastest:0} m/s: vida do carro {made.health01 * 100f:0}%, motorista perdeu {hurt:0}");
                yield return Clean(made);
            }
            End(pilot);
        }

        static IEnumerator Bowling(AutoPilot pilot, PlayerAgent player)
        {
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f));
            yield return Alive(player);
            foreach (float pace in new[] { 9f, 22f })
            {
                yield return Alive(player);
                player.ServerTeleport(new Vector3(0f, labHeight + 0.1f, 0f), 180f);
                yield return new WaitForSeconds(5.2f);
                Vehicle car = VehicleSystem.instance.Spawn("carro", new Vector3(0f, labHeight + 0.1f, -9f), Quaternion.identity, Swatch.ClothRed);
                car.ServerSetup(car.maxHealth, car.tankLiters);
                yield return null;
                car.ServerPlace(new Vector3(0f, labHeight + 0.1f, pace > 15f ? -9f : -3.6f), Quaternion.identity, new Vector3(0f, 0f, pace));
                float life = player.vitals.health.Value;
                yield return Until(() => player.motor.isTossed, 3f);
                bool flew = player.motor.isTossed;
                float began = Time.time;
                float highest = 0f;
                int shot = 0;
                while (player.motor.isTossed && Time.time - began < 12f)
                {
                    highest = Mathf.Max(highest, player.transform.position.y - labHeight);
                    float age = Time.time - began;
                    if (pace > 15f && shot < 6 && age > 0.12f + shot * 0.42f)
                    {
                        if (shot == 2) pilot.Shot("voo_camera_propria");
                        else yield return Shoot(pilot, player, "voo_" + shot, player.transform.position + new Vector3(-5.5f, 1.5f, 1f), player.transform.position + Vector3.up);
                        shot++;
                    }
                    yield return null;
                }
                float away = player.transform.position.z;
                Check(pilot, flew && player.isAlive && away > pace * 0.8f, $"jogador a {pace:0} m/s: voou {away:0.0} m, altura {highest:0.0} m, {Time.time - began:0.0} s até levantar, vida {life:0} -> {player.vitals.health.Value:0}");
                yield return new WaitForSeconds(0.4f);
                Check(pilot, player.motor.isGrounded && Mathf.Abs(player.model.rig.localPosition.y) < 0.01f && Quaternion.Angle(player.model.rig.localRotation, Quaternion.identity) < 1f, "ficou em pé de novo");
                car.NetworkObject.Despawn(true);
            }
            player.vitals.godMode = true;
            player.ServerTeleport(new Vector3(-9f, labHeight + 0.1f, 14f), 90f);
            var tried = new List<string>();
            foreach (GameObject prefab in Game.data.enemyPrefabs)
            {
                Enemy sample = prefab != null ? prefab.GetComponent<Enemy>() : null;
                if (sample == null || tried.Count >= 12) continue;
                tried.Add(sample.enemyId);
                Enemy victim = Game.enemies.ServerSpawn(sample.enemyId, new Vector3(0f, labHeight + 0.1f, 0f), 1f);
                if (victim == null) continue;
                yield return null;
                victim.Relocate(new Vector3(0f, labHeight + 0.1f, 0f));
                yield return new WaitForSeconds(0.6f);
                float life = victim.health.Value;
                Vector3 from = victim.transform.position;
                bool flew = victim.ServerToss(Vehicle.LaunchVelocity(Vector3.forward, 20f));
                yield return new WaitForSeconds(0.35f);
                bool photo = tried.Count % 5 == 1;
                if (photo) yield return Shoot(pilot, player, "bicho_" + sample.enemyId, victim.transform.position + new Vector3(-6f, 1.5f, 2f), victim.transform.position + Vector3.up * 0.6f);
                yield return Until(() => victim == null || !victim.isTossed, 9f);
                bool alive = victim != null && victim.isAlive;
                float away = alive ? Vector3.Distance(from, victim.transform.position) : 0f;
                Check(pilot, alive && !victim.isTossed, $"{sample.enemyId}: voou={flew} {away:0.0} m, vida {life:0} -> {(alive ? victim.health.Value : 0f):0}");
                if (victim != null && victim.IsSpawned) victim.NetworkObject.Despawn(true);
            }
            Enemy weak = Game.enemies.ServerSpawn(tried[0], new Vector3(40f, labHeight + 0.1f, 0f), 1f);
            weak.health.Value = 5f;
            Vehicle ram = VehicleSystem.instance.Spawn("picape", new Vector3(40f, labHeight + 0.1f, -9f), Quaternion.identity, Swatch.ClothRed);
            yield return null;
            weak.Relocate(new Vector3(40f, labHeight + 0.1f, -2f));
            ram.ServerPlace(new Vector3(40f, labHeight + 0.1f, -9f), Quaternion.identity, new Vector3(0f, 0f, 22f));
            yield return Until(() => weak.isTossed, 3f);
            bool thrown = weak.isTossed;
            yield return Until(() => !weak.isTossed, 9f);
            Check(pilot, thrown && weak.isAlive, $"atropelado com 5 de vida não morre: voou={thrown}, vida {weak.health.Value:0.0}, longe {weak.transform.position.z:0} m");
            End(pilot);
        }

        static PlayerAgent Guest(PlayerAgent host)
        {
            foreach (PlayerAgent one in Game.players) if (one != null && one != host && one.IsSpawned && one.isAlive && !string.IsNullOrEmpty(one.displayName) && !one.displayName.StartsWith("Jogador ")) return one;
            return null;
        }

        static IEnumerator Bring(AutoPilot pilot, PlayerAgent guest, Vector3 place, float yaw)
        {
            guest.ServerTeleport(place, yaw);
            float began = Time.time;
            yield return Until(() => Vector3.Distance(guest.transform.position, place) < 1.5f, 20f);
            pilot.Note($"convidado chegou em {Time.time - began:0.0} s");
            yield return new WaitForSeconds(1.5f);
        }

        static IEnumerator HostLock(AutoPilot pilot, PlayerAgent player)
        {
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f));
            player.vitals.godMode = true;
            yield return Until(() => Guest(player) != null, 90f);
            yield return new WaitForSeconds(5f);
            PlayerAgent guest = Guest(player);
            Vehicle car = VehicleSystem.instance.Spawn("carro", new Vector3(0f, labHeight + 0.1f, 0f), Quaternion.identity, Swatch.ClothRed);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            player.ServerTeleport(new Vector3(-1.9f, labHeight + 0.1f, 0.2f), 90f);
            yield return Bring(pilot, guest, new Vector3(1.9f, labHeight + 0.1f, 0.2f), 270f);
            car.AskLock();
            yield return Until(() => car.isLocked, 2f);
            Check(pilot, car.isLocked && car.IsAllowed(player) && !car.IsAllowed(guest), $"anfitrião tranca: dono {car.lockOwner.Value}");
            guest.seat.RequestEnterRpc(car.NetworkObjectId);
            var save = new VehicleSave();
            car.ServerCapture(save);
            Vehicle twin = VehicleSystem.instance.Spawn("carro", new Vector3(30f, labHeight + 0.1f, 0f), Quaternion.identity, Swatch.ClothRed);
            twin.ServerRestore(save);
            Check(pilot, twin.isLocked && twin.IsAllowed(player) && !twin.IsAllowed(guest), "tranca volta do save");
            yield return new WaitForSeconds(7f);
            Check(pilot, !guest.seat.isLinked, "convidado de fora não entra");
            AdminSystem.Ask(AdminAction.Unlock);
            yield return Until(() => !car.isLocked, 2f);
            Check(pilot, !car.isLocked, "painel de admin destranca");
            yield return Until(() => guest.seat.isDriver, 12f);
            Check(pilot, guest.seat.isDriver, "destrancado, convidado entra");
            yield return Until(() => car.isLocked, 8f);
            Check(pilot, car.isLocked && !car.IsAllowed(player) && car.IsAllowed(guest), "convidado tranca por dentro e vira dono");
            yield return Until(() => !guest.seat.isLinked, 10f);
            car.ServerPlace(new Vector3(60f, labHeight + 0.1f, -9f), Quaternion.identity, Vector3.zero);
            yield return Bring(pilot, guest, new Vector3(60f, labHeight + 0.1f, 0f), 180f);
            float life = guest.vitals.health.Value;
            if (!car.IsOwner) car.NetworkObject.RemoveOwnership();
            car.ServerPlace(new Vector3(60f, labHeight + 0.1f, -9f), Quaternion.identity, new Vector3(0f, 0f, 20f));
            for (float end = Time.time + 3f; Time.time < end && !guest.motor.isTossed;)
            {
                pilot.Note($"carro z={car.transform.position.z:0.0} {car.speed:0.0} m/s solto={!car.body.isKinematic}, convidado {guest.transform.position:0.0}");
                yield return new WaitForSeconds(0.15f);
            }
            bool thrown = guest.motor.isTossed;
            yield return Until(() => !guest.motor.isTossed, 10f);
            Check(pilot, thrown && guest.isAlive && guest.transform.position.z > 15f, $"convidado atropelado voa {guest.transform.position.z:0} m, vida {life:0} -> {guest.vitals.health.Value:0}");
            car.ServerCrash();
            yield return null;
            Check(pilot, !car.isLocked && car.isWreck, "destruído perde a tranca");
            yield return new WaitForSeconds(1f);
            End(pilot);
        }

        static IEnumerator GuestLock(AutoPilot pilot, PlayerAgent player)
        {
            Slab("Pista", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(420f, 1f, 420f));
            Vehicle car = null;
            yield return Until(() => (car = Near(player)) != null && car.isLocked, 120f);
            if (car == null) yield break;
            yield return new WaitForSeconds(1.5f);
            pilot.Note("aviso no carro trancado: " + car.GetPrompt(player));
            pilot.Shot("trancado");
            car.Interact(player);
            yield return new WaitForSeconds(2f);
            Check(pilot, !player.seat.isLinked && !car.IsAllowed(player), "carro trancado recusa");
            yield return Until(() => !car.isLocked, 20f);
            yield return new WaitForSeconds(0.5f);
            pilot.Note("aviso no carro aberto: " + car.GetPrompt(player));
            car.Interact(player);
            yield return Until(() => player.seat.isDriver, 3f);
            Check(pilot, player.seat.isDriver, "carro aberto aceita");
            yield return new WaitForSeconds(0.8f);
            GameInput.SimulatePress(GameButton.Reload);
            yield return Until(() => car.isLocked, 3f);
            Check(pilot, car.isLocked && car.IsAllowed(player), "tranca pela tecla de recarregar no volante");
            pilot.Note("teclas: " + car.ControlHints(true));
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("dentro_trancado");
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => player.motor.isTossed, 25f);
            for (int i = 0; i < 5 && player.motor.isTossed; i++)
            {
                pilot.Shot("arremesso_" + i);
                yield return new WaitForSeconds(0.45f);
            }
            pilot.Note("CARROS convidado OK=" + passed + " FALHA=" + failed);
        }

        static Vehicle Near(PlayerAgent player)
        {
            foreach (Vehicle vehicle in Vehicle.all) if (Vector3.Distance(vehicle.transform.position, player.transform.position) < 8f) return vehicle;
            return null;
        }
    }
}
