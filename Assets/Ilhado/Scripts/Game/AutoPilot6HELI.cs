using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6HELI
    {
        static int failures;
        static int checks;
        static Vector2 move;
        static bool rise;
        static bool sink;
        static bool boost;
        static bool active;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            failures = 0;
            checks = 0;
            Still();
            active = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("heliVoo", (pilot, player, t) => Drive(pilot, player, t, Flight));
            AutoPilot.RegisterMode("heliFotos", (pilot, player, t) => Drive(pilot, player, t, Photos));
            AutoPilot.RegisterMode("heliSolo", (pilot, player, t) => Drive(pilot, player, t, Solo));
            AutoPilot.RegisterMode("heliRede", (pilot, player, t) => Drive(pilot, player, t, Host));
            AutoPilot.RegisterMode("heliCerco", (pilot, player, t) => Drive(pilot, player, t, Siege));
            AutoPilot.RegisterMode("heliPouso", (pilot, player, t) => Drive(pilot, player, t, Alone));
            AutoPilot.RegisterMode("heliSalva", (pilot, player, t) => Drive(pilot, player, t, Stored));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-heliRede") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var guest = new GameObject("[HeliVisitante]");
            Object.DontDestroyOnLoad(guest);
            guest.AddComponent<Guest>();
        }

        [DefaultExecutionOrder(-200)]
        sealed class Guest : MonoBehaviour
        {
            bool started;

            void Update()
            {
                if (!started && Game.localPlayer != null && Game.worldReady && Game.localPlayer.motor.isPlaced)
                {
                    started = true;
                    StartCoroutine(Fly(Game.localPlayer));
                }
            }

            void LateUpdate()
            {
                if (!started) return;
                GameInput.simulatedMove = move;
                GameInput.simulatedRise = rise;
                GameInput.simulatedCrouch = sink;
            }

            IEnumerator Fly(PlayerAgent player)
            {
                VehicleHeli heli = null;
                yield return Until(() => (heli = Find()) != null && Vector3.Distance(heli.transform.position, player.transform.position) < 6f, 90f);
                if (heli == null) yield break;
                yield return new WaitForSeconds(1f);
                player.motor.Teleport(player.transform.position, heli.transform.eulerAngles.y - 90f);
                yield return new WaitForSeconds(0.6f);
                Debug.Log($"[heliRede] aviso do cliente: {(player.interactor != null ? player.interactor.currentPrompt : null) ?? "nenhum"}, vida do helicóptero {heli.health.Value:0}");
                for (int attempt = 0; attempt < 10 && !player.seat.isSeated; attempt++)
                {
                    heli.Interact(player);
                    yield return Until(() => player.seat.isSeated, 1.5f);
                }
                Debug.Log($"[heliRede] cliente sentado={player.seat.isSeated} piloto={player.seat.isDriver}");
                yield return Until(() => heli.spool > 0.99f && heli.seats[1].occupant != null, 14f);
                rise = true;
                yield return Until(() => heli.altitude > 18f, 12f);
                rise = false;
                float inland = Mathf.Atan2(-heli.transform.position.x, -heli.transform.position.z) * Mathf.Rad2Deg;
                TurnTo(player, inland, 14f);
                yield return new WaitForSeconds(2f);
                move = new Vector2(0f, 1f);
                yield return new WaitForSeconds(5f);
                Debug.Log($"[heliRede] cliente voando a {Flat(heli.velocity):0.0} m/s altura={heli.altitude:0.0}");
                TurnTo(player, inland + 180f, 14f);
                yield return new WaitForSeconds(4f);
                move = Vector2.zero;
                yield return new WaitForSeconds(4f);
                sink = true;
                yield return Until(() => heli == null || heli.isLanded, 25f);
                sink = false;
                if (heli == null) yield break;
                Debug.Log($"[heliRede] cliente pousou={heli.isLanded} toque={heli.touchdown:0.0} em {heli.transform.position:0} altura={heli.altitude:0.0} água={heli.overWater} guia={heli.landing} vida={heli.health.Value:0}");
                yield return Until(() => heli.seats[1].occupant == null, 10f);
                rise = true;
                yield return Until(() => heli.altitude > 20f, 12f);
                rise = false;
                move = new Vector2(0f, 1f);
                yield return new WaitForSeconds(2f);
                Debug.Log($"[heliRede] cliente cai da rede a {heli.altitude:0} m e {Flat(heli.velocity):0} m/s");
                Game.session.Leave();
            }
        }

        static PlayerAgent Other(PlayerAgent self)
        {
            for (int i = Game.players.Count - 1; i >= 0; i--)
            {
                PlayerAgent candidate = Game.players[i];
                if (candidate != null && candidate != self && candidate.IsSpawned && Connected(candidate.OwnerClientId)) return candidate;
            }
            return null;
        }

        static bool Connected(ulong client)
        {
            Unity.Netcode.NetworkManager manager = Unity.Netcode.NetworkManager.Singleton;
            if (manager == null || !manager.IsServer) return false;
            for (int i = 0; i < manager.ConnectedClientsIds.Count; i++)
            {
                if (manager.ConnectedClientsIds[i] == client) return true;
            }
            return false;
        }

        static int Count()
        {
            int count = 0;
            foreach (Vehicle vehicle in Vehicle.all) count += vehicle is VehicleHeli ? 1 : 0;
            return count;
        }

        static void Follow(VehicleHeli heli)
        {
            int blows = 0;
            heli.health.OnValueChanged += (before, after) =>
            {
                if (blows++ < 3 || before - after > 14f && blows < 200) Debug.Log($"[heliVida] {before:0} para {after:0}, no ar={!heli.isLandedShown}, gente={heli.hasPassengers}");
            };
        }

        static IEnumerator Siege(AutoPilot pilot, PlayerAgent player)
        {
            VehicleHeli heli = null;
            yield return Until(() => (heli = Find()) != null, 12f);
            heli.ServerSetup(heli.maxHealth, heli.tankLiters);
            Follow(heli);
            Transform craft = heli.transform;
            player.ServerTeleport(craft.position - craft.right * 2.3f + craft.forward * 0.6f + Vector3.up * 0.2f, craft.eulerAngles.y + 90f);
            for (int i = 0; i < 6 && heli != null; i++)
            {
                yield return new WaitForSeconds(10f);
                int near = 0;
                foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (Vector3.Distance(enemy.transform.position, craft.position) < 60f) near++;
                pilot.Note($"{(i + 1) * 10} s: vida {heli.health.Value:0}, inimigos a menos de 60 m {near}");
            }
            Expect(pilot, heli != null && heli.health01 > 0.4f, $"helicóptero parado aguenta um minuto de briga na base: {(heli != null ? heli.health.Value : 0f):0}");
            Close(pilot);
        }

        static IEnumerator Alone(AutoPilot pilot, PlayerAgent player)
        {
            AutoPilot5ST.FreezeEnemies();
            var fleet = new System.Collections.Generic.List<VehicleHeli>();
            var starts = new System.Collections.Generic.List<Vector3>();
            var landed = new float[24];
            float wide = Game.terrain.islandRadius * 0.8f;
            for (int i = 0; i < landed.Length; i++)
            {
                float angle = i * 2.39996f;
                float distance = wide * Mathf.Sqrt(i / (float)landed.Length);
                float x = Mathf.Cos(angle) * distance;
                float z = Mathf.Sin(angle) * distance;
                float ground = Mathf.Max(Game.terrain.GetHeight(x, z), Game.terrain.seaLevel);
                var heli = VehicleSystem.instance.Spawn("helicoptero", new Vector3(x, ground + 24f, z), Quaternion.Euler(0f, i * 40f, 0f), Swatch.ClothRed) as VehicleHeli;
                if (heli == null) continue;
                heli.ServerSetup(heli.maxHealth, heli.tankLiters);
                fleet.Add(heli);
                starts.Add(heli.transform.position);
            }
            float began = Time.time;
            int down = 0;
            while (Time.time - began < 90f && down < fleet.Count)
            {
                down = 0;
                for (int i = 0; i < fleet.Count; i++)
                {
                    if (fleet[i] == null || !fleet[i].isLanded) continue;
                    if (landed[i] <= 0f) landed[i] = Time.time - began;
                    down++;
                }
                yield return null;
            }
            for (int i = 0; i < fleet.Count; i++)
            {
                VehicleHeli heli = fleet[i];
                bool fine = heli != null && heli.isLanded && heli.health01 > 0.8f;
                Expect(pilot, fine, $"sozinho {i} de {starts[i]:0}: {(heli != null ? $"em {heli.transform.position:0} altura={heli.altitude:0.0} água={heli.overWater} vida={heli.health.Value:0} {heli.PadReport()}" : "sumiu")}, pousou aos {landed[i]:0.0} s");
            }
            Close(pilot);
        }

        static IEnumerator Stored(AutoPilot pilot, PlayerAgent player)
        {
            VehicleHeli heli = null;
            yield return Until(() => (heli = Find()) != null, 12f);
            if (heli == null || Game.terrain == null)
            {
                Expect(pilot, false, "helicóptero nasce no mapa");
                Close(pilot);
                yield break;
            }
            player.ServerTeleport(heli.transform.position + heli.transform.right * 3f, 0f);
            yield return new WaitForSeconds(2.5f);
            heli.ServerSetup(heli.maxHealth, heli.tankLiters);
            active = true;
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 10f);
            rise = true;
            yield return Until(() => heli.altitude > 26f, 14f);
            rise = false;
            yield return new WaitForSeconds(1f);
            Vector3 kept = heli.SavePosition();
            float gap = kept.y - Game.terrain.GetHeight(kept.x, kept.z);
            Expect(pilot, heli.altitude > 20f && Mathf.Abs(gap) < 0.4f, $"salvar a {heli.altitude:0} m guarda pousado: folga do chão={gap:0.00} a {Flat(kept - heli.transform.position):0} m");
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => !player.seat.isSeated, 3f);
            yield return null;
            Vector3 local = heli.transform.InverseTransformPoint(player.transform.position);
            Expect(pilot, !player.seat.isSeated && Mathf.Abs(local.x) > 1.3f && local.y < 1.6f, $"pula pela porta: lado={local.x:0.0} altura no casco={local.y:0.0}");
            string other = null;
            foreach (VehicleSpot spot in Game.pois.vehicleSpots)
            {
                if (spot.kind == "helicoptero" && spot.key != heli.spotKey) other = spot.key;
            }
            Vector3 high = heli.transform.position;
            high.y = Mathf.Max(high.y, Game.terrain.GetHeight(high.x, high.z) + 30f);
            var save = new WorldSave { vehiclesKnown = true };
            save.vehicles.Add(new VehicleSave { kind = "helicoptero", spot = other ?? heli.spotKey, position = high, rotation = Quaternion.identity, health = heli.maxHealth, fuel = 40f });
            yield return new WaitForSeconds(1f);
            VehicleSystem.instance.ServerPopulate(save);
            yield return null;
            yield return null;
            heli = Find();
            Expect(pilot, Count() == 1 && heli != null, $"recarregar com o heliponto trocado mantém um só: {Count()} (outro heliponto={(other != null ? "sim" : "não")})");
            if (heli != null)
            {
                float began = Time.time;
                yield return Until(() => heli.isLanded, 45f);
                Expect(pilot, heli.isLanded && heli.health.Value > heli.maxHealth * 0.95f, $"nascer a 30 m não cai: pousa em {Time.time - began:0}s toque={heli.touchdown:0.0} vida={heli.health.Value:0}");
            }
            Close(pilot);
        }

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            VehicleHeli heli = null;
            yield return Until(() => (heli = Find()) != null, 12f);
            Expect(pilot, heli != null, "helicóptero nasce no mapa");
            yield return Until(() => Other(player) != null && Other(player).isAlive, 60f);
            yield return new WaitForSeconds(6f);
            PlayerAgent other = Other(player);
            Expect(pilot, other != null, "cliente entrou");
            if (heli == null || other == null)
            {
                Close(pilot);
                yield break;
            }
            other.vitals.godMode = true;
            heli.ServerSetup(heli.maxHealth, heli.tankLiters);
            Follow(heli);
            Transform craft = heli.transform;
            player.ServerTeleport(craft.position - craft.right * 2.3f + craft.forward * 0.6f + Vector3.up * 0.2f, craft.eulerAngles.y + 90f);
            yield return new WaitForSeconds(2f);
            for (float left = 60f; left > 0f && !other.seat.isSeated; left -= 1f)
            {
                if (Vector3.Distance(other.transform.position, craft.position) > 4f) other.ServerTeleport(craft.position + craft.right * 2.2f + craft.forward * 0.6f + Vector3.up * 0.2f, craft.eulerAngles.y - 90f);
                yield return new WaitForSeconds(1f);
            }
            Expect(pilot, other.seat.isDriver && heli.OwnerClientId == other.OwnerClientId, "cliente assume o comando");
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => player.seat.isSeated, 4f);
            Expect(pilot, player.seat.isSeated && player.seat.index == 1, $"anfitrião entra de passageiro: banco={player.seat.index}");
            float highest = 0f;
            float fastest = 0f;
            float apart = 0f;
            float jerk = 0f;
            int samples = 0;
            Vector3 last = craft.position;
            Vector3 lastStep = Vector3.zero;
            float end = Time.time + 60f;
            bool flew = false;
            while (Time.time < end && !(flew && heli.isLandedShown))
            {
                yield return new WaitForEndOfFrame();
                flew |= !heli.isLandedShown;
                highest = Mathf.Max(highest, heli.altitude);
                fastest = Mathf.Max(fastest, Flat(heli.velocity));
                apart = Mathf.Max(apart, Vector3.Distance(player.transform.position + Vector3.up * PlayerSeat.hipDrop, player.seat.isSeated ? player.seat.place.anchor.position : player.transform.position + Vector3.up * PlayerSeat.hipDrop));
                Vector3 change = (craft.position - last) / Mathf.Max(0.001f, Time.deltaTime);
                if (heli.speed > 8f)
                {
                    jerk += (change - lastStep).magnitude;
                    samples++;
                }
                last = craft.position;
                lastStep = change;
            }
            Expect(pilot, flew && highest > 15f && fastest > 14f, $"anfitrião vê o voo: altura={highest:0} velocidade={fastest:0.0}");
            Expect(pilot, apart < 0.3f, $"passageiro fica no banco: folga={apart:0.00}");
            pilot.Note($"variação de velocidade por quadro no anfitrião: {(samples > 0 ? jerk / samples : 0f):0.00} m/s em {samples} quadros");
            for (int press = 0; press < 3 && player.seat.isSeated; press++)
            {
                GameInput.SimulatePress(GameButton.Interact);
                yield return Until(() => !player.seat.isSeated, 1f);
            }
            Expect(pilot, !player.seat.isSeated && player.isAlive, "passageiro desce");
            yield return Until(() => Other(player) == null, 40f);
            float height = heli != null ? heli.altitude : -1f;
            Expect(pilot, heli != null && heli.IsSpawned && heli.IsOwner, $"piloto caiu da rede: helicóptero volta para o servidor a {height:0} m");
            if (heli != null)
            {
                float began = Time.time;
                yield return new WaitForSeconds(0.5f);
                yield return Until(() => heli.isLanded, 45f);
                Expect(pilot, heli.isLanded && Tilt(heli) < 16f, $"pousa sozinho em {Time.time - began:0}s: toque={heli.touchdown:0.0} vida={heli.health.Value:0} em {heli.transform.position:0} altura={heli.altitude:0.0} água={heli.overWater} {heli.PadReport()}");
            }
            Close(pilot);
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            if (t < 1.5f) return;
            if (pilot.Once("heliInicio"))
            {
                if (player.vitals != null) player.vitals.godMode = true;
                pilot.StartCoroutine(routine(pilot, player));
            }
            if (!active) return;
            GameInput.simulatedMove = move;
            GameInput.simulatedRise = rise;
            GameInput.simulatedCrouch = sink;
            GameInput.simulatedSprint = boost;
        }

        static void Still()
        {
            move = Vector2.zero;
            rise = false;
            sink = false;
            boost = false;
        }

        static void Expect(AutoPilot pilot, bool ok, string text)
        {
            checks++;
            if (!ok) failures++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Close(AutoPilot pilot)
        {
            Still();
            pilot.Note($"TOTAL verificacoes={checks} FALHAS={failures}");
            pilot.Leave();
        }

        static VehicleHeli Find()
        {
            foreach (Vehicle vehicle in Vehicle.all)
            {
                if (vehicle is VehicleHeli heli) return heli;
            }
            return null;
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            float end = Time.time + limit;
            while (!ready() && Time.time < end) yield return null;
        }

        static float Flat(Vector3 value) => new Vector2(value.x, value.z).magnitude;

        static float Tilt(Vehicle vehicle) => Vector3.Angle(vehicle.transform.up, Vector3.up);

        static void TurnTo(PlayerAgent player, float yaw, float pitch)
        {
            player.motor.AddRecoil(player.motor.pitch - pitch, Mathf.DeltaAngle(player.motor.yaw, yaw));
        }

        static IEnumerator Board(AutoPilot pilot, PlayerAgent player, VehicleHeli heli)
        {
            Vector3 side = heli.transform.position + heli.transform.right * 2.1f + heli.transform.forward * 0.6f;
            if (Physics.Raycast(side + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) side = hit.point;
            player.ServerTeleport(side + Vector3.up * 0.08f, heli.transform.eulerAngles.y - 90f);
            Physics.SyncTransforms();
            yield return new WaitForSeconds(0.7f);
            string prompt = player.interactor != null ? player.interactor.currentPrompt : null;
            Expect(pilot, prompt != null, "aviso ao lado do helicóptero: " + (prompt ?? "nenhum"));
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => player.seat != null && player.seat.isSeated, 3f);
            Expect(pilot, player.seat != null && player.seat.isDriver, "entrou como piloto");
        }

        static IEnumerator Flight(AutoPilot pilot, PlayerAgent player)
        {
            VehicleHeli heli = null;
            yield return Until(() => (heli = Find()) != null, 12f);
            Expect(pilot, heli != null, "helicóptero nasce no mapa");
            if (heli == null)
            {
                Close(pilot);
                yield break;
            }
            player.ServerTeleport(heli.transform.position + heli.transform.right * 3f, 0f);
            yield return new WaitForSeconds(3f);
            pilot.Note($"heliponto {heli.transform.position:0.0} inclinação={Tilt(heli):0.0} parado={heli.isParked} vida={heli.health.Value:0} combustível={heli.fuel01:0.00}");
            Expect(pilot, heli.isParked && Tilt(heli) < 4f, "descansa parado e nivelado no heliponto");
            heli.ServerSetup(heli.maxHealth, heli.tankLiters);
            yield return Board(pilot, player, heli);
            active = true;
            float boarded = Time.time;
            yield return Until(() => heli.spool > 0.99f, 8f);
            pilot.Note($"motor pronto em {Time.time - boarded:0.0}s");
            Vector3 start = heli.transform.position;
            rise = true;
            float pressed = Time.time;
            yield return Until(() => !heli.isLanded, 6f);
            pilot.Note($"saiu do chão {Time.time - pressed:0.0}s depois de apertar");
            yield return Until(() => heli.transform.position.y > start.y + 14f, 10f);
            float drift = Flat(heli.transform.position - start);
            Expect(pilot, heli.transform.position.y > start.y + 13f && drift < 0.8f, $"sobe reto: altura={heli.transform.position.y - start.y:0.0} deriva={drift:0.00}");
            rise = false;
            yield return new WaitForSeconds(2f);
            Vector3 hold = heli.transform.position;
            float worst = 0f;
            float slide = 0f;
            float lean = 0f;
            for (float end = Time.time + 6f; Time.time < end;)
            {
                worst = Mathf.Max(worst, Mathf.Abs(heli.transform.position.y - hold.y));
                slide = Mathf.Max(slide, Flat(heli.transform.position - hold));
                lean = Mathf.Max(lean, Tilt(heli));
                yield return null;
            }
            Expect(pilot, worst < 0.35f && slide < 0.5f && lean < 3f, $"paira sozinho: altura±{worst:0.00} deriva={slide:0.00} inclinação={lean:0.0}");
            float inland = Mathf.Atan2(-heli.transform.position.x, -heli.transform.position.z) * Mathf.Rad2Deg;
            TurnTo(player, inland, 14f);
            yield return new WaitForSeconds(3f);
            Expect(pilot, Mathf.Abs(Mathf.DeltaAngle(heli.transform.eulerAngles.y, player.motor.yaw)) < 3f, $"aponta para onde o mouse olha: erro={Mathf.DeltaAngle(heli.transform.eulerAngles.y, player.motor.yaw):0.0}");
            move = new Vector2(0f, 1f);
            float top = 0f;
            float lowest = float.MaxValue;
            lean = 0f;
            float half = -1f;
            float began = Time.time;
            for (float end = Time.time + 9f; Time.time < end;)
            {
                float pace = Flat(heli.velocity);
                top = Mathf.Max(top, pace);
                if (half < 0f && pace > heli.cruiseSpeed * 0.8f) half = Time.time - began;
                lowest = Mathf.Min(lowest, heli.altitude);
                lean = Mathf.Max(lean, Tilt(heli));
                yield return null;
            }
            Expect(pilot, top > heli.cruiseSpeed * 0.92f && lean < heli.maxTilt + 6f && lowest > 1.5f, $"voa para a frente: velocidade={top:0.0} em 80%={half:0.0}s inclinação={lean:0} menor altura={lowest:0.0}");
            Vector3 release = heli.transform.position;
            move = Vector2.zero;
            began = Time.time;
            yield return Until(() => Flat(heli.velocity) < 0.6f, 12f);
            pilot.Note($"solta tudo: para em {Time.time - began:0.0}s e {Flat(heli.transform.position - release):0} m");
            yield return new WaitForSeconds(1.5f);
            Expect(pilot, Flat(heli.velocity) < 0.4f, $"volta a pairar: velocidade={Flat(heli.velocity):0.00}");
            boost = true;
            move = new Vector2(0f, 1f);
            TurnTo(player, player.motor.yaw + 170f, 14f);
            top = 0f;
            for (float end = Time.time + 8f; Time.time < end;)
            {
                top = Mathf.Max(top, Flat(heli.velocity));
                yield return null;
            }
            boost = false;
            Expect(pilot, top > heli.boostSpeed * 0.88f, $"acelera com Shift: {top:0.0}");
            TurnTo(player, player.motor.yaw + 90f, 14f);
            yield return new WaitForSeconds(3.2f);
            Vector3 course = heli.velocity;
            float slip = Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(course.x, course.z) * Mathf.Rad2Deg, heli.transform.eulerAngles.y));
            Expect(pilot, slip < 12f, $"curva de 90° com o nariz no rumo: derrapagem={slip:0.0}");
            Still();
            yield return Until(() => Flat(heli.velocity) < 0.5f, 10f);
            yield return Land(pilot, heli);
            float health = heli.health.Value;
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => !player.seat.isSeated, 3f);
            yield return new WaitForSeconds(0.5f);
            Expect(pilot, !player.seat.isSeated && player.isAlive && Vector3.Distance(player.transform.position, heli.transform.position) < 5f, $"saiu ao lado: {Vector3.Distance(player.transform.position, heli.transform.position):0.0} m");
            yield return Until(() => heli.isParked, 12f);
            Expect(pilot, heli.isParked, "desliga e estaciona sozinho");
            yield return Alone(pilot, player, heli);
            Close(pilot);
        }

        static IEnumerator Solo(AutoPilot pilot, PlayerAgent player)
        {
            VehicleHeli heli = null;
            yield return Until(() => (heli = Find()) != null, 12f);
            player.ServerTeleport(heli.transform.position + heli.transform.right * 3f, 0f);
            yield return new WaitForSeconds(2.5f);
            heli.ServerSetup(heli.maxHealth, heli.tankLiters);
            active = true;
            yield return Alone(pilot, player, heli);
            Close(pilot);
        }

        static IEnumerator Diary(AutoPilot pilot, VehicleHeli heli)
        {
            float last = heli.health.Value;
            int lines = 0;
            while (heli != null && heli.IsSpawned && lines < 25)
            {
                float now = heli.health.Value;
                if (now < last - 0.5f)
                {
                    lines++;
                    pilot.Note($"dano {last - now:0} (vida {now:0}) altura={heli.altitude:0.0} velocidade={heli.velocity:0.0} inclinação={Tilt(heli):0} em {heli.transform.position:0}");
                }
                last = now;
                yield return null;
            }
        }

        static IEnumerator Alone(AutoPilot pilot, PlayerAgent player, VehicleHeli heli)
        {
            float health = heli.health.Value;
            pilot.StartCoroutine(Diary(pilot, heli));
            float began;
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            rise = true;
            yield return Until(() => heli.altitude > 24f, 12f);
            rise = false;
            move = new Vector2(0f, 1f);
            yield return new WaitForSeconds(3f);
            move = Vector2.zero;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            Expect(pilot, player.seat.isSeated, "um toque só não joga o piloto para fora");
            GameInput.SimulatePress(GameButton.Interact);
            yield return Until(() => !player.seat.isSeated, 3f);
            Expect(pilot, !player.seat.isSeated && !heli.isLanded, $"piloto pulou a {heli.altitude:0} m");
            began = Time.time;
            yield return Until(() => heli.isLanded, 45f);
            Expect(pilot, heli.isLanded && heli.health.Value > health * 0.85f && Tilt(heli) < 16f, $"sem piloto pousa sozinho em {Time.time - began:0}s: toque={heli.touchdown:0.0} m/s inclinação={Tilt(heli):0.0} vida={heli.health.Value:0}");
            yield return Until(() => heli.isParked, 12f);
            yield return Board(pilot, player, heli);
            yield return Until(() => heli.spool > 0.99f, 8f);
            rise = true;
            yield return Until(() => heli.altitude > 30f, 12f);
            rise = false;
            yield return new WaitForSeconds(1f);
            heli.fuel.Value = 0f;
            began = Time.time;
            move = new Vector2(0f, 0.6f);
            yield return new WaitForSeconds(2f);
            float sinking = heli.velocity.y;
            yield return Until(() => heli.altitude < 8f, 15f);
            move = Vector2.zero;
            yield return Until(() => heli.isLanded, 25f);
            Expect(pilot, heli.isLanded && heli.touchdown < 3.4f, $"sem combustível plana e pousa: desce a {-sinking:0.0} m/s, toque={heli.touchdown:0.0} m/s em {Time.time - began:0}s vida={heli.health.Value:0}");
        }

        static IEnumerator Land(AutoPilot pilot, VehicleHeli heli)
        {
            VehicleHeli.FindPad(heli.transform.position, out Vector3 spot);
            pilot.Note($"pouso: altura={heli.altitude:0.0} chão livre a {Flat(spot - heli.transform.position):0.0} m");
            sink = true;
            float began = Time.time;
            yield return Until(() => heli.isLanded, 30f);
            sink = false;
            yield return new WaitForSeconds(1.2f);
            Expect(pilot, heli.isLanded, $"pousa segurando descer em {Time.time - began:0.0}s: toque={heli.touchdown:0.0} m/s inclinação={Tilt(heli):0.0}");
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            VehicleHeli heli = null;
            yield return Until(() => (heli = Find()) != null, 12f);
            if (heli == null)
            {
                pilot.Note("FALHA sem helicóptero");
                Close(pilot);
                yield break;
            }
            Transform craft = heli.transform;
            player.ServerTeleport(craft.position + craft.right * 4f + craft.forward * 3f, craft.eulerAngles.y - 130f);
            yield return new WaitForSeconds(3f);
            Vector3 At(float x, float y, float z) => craft.position + Quaternion.Euler(0f, craft.eulerAngles.y, 0f) * new Vector3(x, y, z);
            yield return new WaitForEndOfFrame();
            pilot.DroneShot("a_frente", At(5.4f, 2.6f, 6.4f), At(0f, 1.7f, -0.8f), 50f, 900f);
            pilot.DroneShot("b_lado", At(-9.5f, 2.6f, -1.2f), At(0f, 1.9f, -1.2f), 50f, 900f);
            pilot.DroneShot("c_tras", At(-5.4f, 4f, -8.4f), At(0f, 1.9f, -1.2f), 50f, 900f);
            pilot.DroneShot("d_base", At(16f, 14f, 18f), At(0f, 1f, 0f), 50f, 900f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("e_jogador");
            heli.ServerSetup(heli.maxHealth, heli.tankLiters);
            yield return Board(pilot, player, heli);
            active = true;
            yield return new WaitForSeconds(1.2f);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(3.4f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("f_cabine_chao");
            pilot.DroneShot("g_piloto", At(2.6f, 2.3f, 2.9f), At(0.2f, 1.6f, 0.5f), 45f, 900f);
            pilot.DroneShot("h_ligado", At(6.4f, 1.8f, 6.2f), At(0f, 2.2f, -0.8f), 55f, 900f);
            GameInput.SimulatePress(GameButton.Perspective);
            rise = true;
            yield return Until(() => heli.altitude > 3f, 8f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("i_decola");
            yield return new WaitForEndOfFrame();
            pilot.DroneShot("j_poeira", At(9f, 2f, 9f), At(0f, 1f, 0f), 55f, 900f);
            yield return Until(() => heli.altitude > 11f, 8f);
            rise = false;
            yield return new WaitForSeconds(1f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("k_guia");
            rise = true;
            yield return Until(() => heli.altitude > 30f, 8f);
            rise = false;
            float inland = Mathf.Atan2(-craft.position.x, -craft.position.z) * Mathf.Rad2Deg;
            TurnTo(player, inland, 13f);
            move = new Vector2(0f, 1f);
            yield return new WaitForSeconds(4f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("l_voo");
            yield return new WaitForEndOfFrame();
            pilot.DroneShot("m_voo_lado", At(-11f, 1f, 5f), At(0f, 1.4f, -0.6f), 50f, 900f);
            TurnTo(player, player.motor.yaw + 70f, 13f);
            yield return new WaitForSeconds(0.9f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("n_curva");
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1.6f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("o_cabine_voo");
            GameInput.SimulatePress(GameButton.Perspective);
            Still();
            yield return Until(() => Flat(heli.velocity) < 0.6f, 10f);
            sink = true;
            yield return Until(() => heli.altitude < 7f, 14f);
            sink = false;
            TurnTo(player, player.motor.yaw, 38f);
            yield return new WaitForSeconds(1f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("p_guia_perto");
            sink = true;
            yield return Until(() => heli.altitude < 1.6f, 14f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("q_quase");
            yield return Until(() => heli.isLanded, 14f);
            sink = false;
            yield return new WaitForSeconds(0.6f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("r_pousado");
            if (Game.world != null) Game.world.SkipToNight();
            yield return new WaitForSeconds(2.5f);
            GameInput.SimulatePress(GameButton.Flashlight);
            rise = true;
            yield return Until(() => heli.altitude > 7f, 10f);
            rise = false;
            yield return new WaitForSeconds(1.2f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("s_noite");
            pilot.DroneShot("t_noite_fora", At(8f, 1f, 9f), At(0f, 1.4f, -0.5f), 52f, 900f);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1f);
            yield return new WaitForEndOfFrame();
            pilot.Shot("u_noite_cabine");
            GameInput.SimulatePress(GameButton.Perspective);
            sink = true;
            yield return Until(() => heli.isLanded, 14f);
            sink = false;
            heli.ServerSetup(heli.maxHealth * 0.24f, heli.tankLiters);
            yield return new WaitForSeconds(2.5f);
            pilot.DroneShot("v_fumaca", At(7f, 2.6f, 7f), At(0f, 2f, -0.6f), 55f, 900f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.5f);
            heli.ApplyDamage(new DamageInfo(9999f, heli.center, Vector3.up, DamageSource.Explosion));
            yield return new WaitForSeconds(0.25f);
            pilot.DroneShot("w_explode", At(12f, 4f, 12f), At(0f, 2f, 0f), 55f, 900f);
            yield return new WaitForSeconds(4f);
            pilot.DroneShot("x_carcaca", At(7f, 3f, 7f), At(0f, 1.4f, -0.6f), 55f, 900f);
            Close(pilot);
        }
    }
}
