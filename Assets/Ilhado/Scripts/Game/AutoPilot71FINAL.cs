using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Profiling;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71FINAL
    {
        static AutoPilot pilot;
        static bool running;
        static bool roaming;
        static bool armed;
        static bool still;
        static int good;
        static int bad;
        static float heading;
        static float turnAt;
        static float actAt;
        static float diedAt;
        static int cratesOpened;
        static int itemsAsked;
        static int deaths;
        static readonly HashSet<ulong> seenCrates = new HashSet<ulong>();
        static readonly List<string> memory = new List<string>();

        internal static void Register()
        {
            pilot = null;
            running = roaming = armed = still = false;
            good = bad = cratesOpened = itemsAsked = deaths = 0;
            heading = turnAt = actAt = 0f;
            diedAt = -1f;
            seenCrates.Clear();
            memory.Clear();
            Mode("sessao71", () => Game.isServer ? Hosted() : Guested());
            AutoPilot.ShareMode("sessao71");
            Mode("sessao71So", Alone);
            Mode("final71Pista", Strips);
            Mode("final71Ordem", Order);
            Mode("final71Porta", Doors);
            AutoPilot.ShareMode("final71Porta");
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) =>
        {
            Bot(agent);
            if (t < 1.5f || running) return;
            running = true;
            pilot = current;
            pilot.Once("timeout");
            current.StartCoroutine(script());
        });

        static PlayerAgent me => Game.localPlayer;

        static WaitForSeconds Wait(float seconds) => new WaitForSeconds(seconds);

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            for (float until = Time.time + limit; Time.time < until && !ready();) yield return null;
        }

        static void Tell(string text)
        {
            pilot.Note(text);
            File.AppendAllText(Path.Combine(pilot.shotFolder, Game.isServer ? "sessao.txt" : "sessao_cliente.txt"), text + "\n");
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            Tell((condition ? "OK    " : "FALHA ") + text);
        }

        static PlayerAgent Friend()
        {
            foreach (PlayerAgent agent in Game.players) if (agent != null && agent != me && (!Game.isServer || agent.isIdentified)) return agent;
            return null;
        }

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);

        static void Mark(string label)
        {
            System.GC.Collect();
            string line = $"MEMORIA {label}: aos {Time.realtimeSinceStartup:0} s, nativa {Profiler.GetTotalAllocatedMemoryLong() / 1048576} MB, C# {System.GC.GetTotalMemory(true) / 1048576} MB, malhas {Resources.FindObjectsOfTypeAll<Mesh>().Length}, materiais {Resources.FindObjectsOfTypeAll<Material>().Length}, texturas {Resources.FindObjectsOfTypeAll<Texture>().Length}, objetos {Resources.FindObjectsOfTypeAll<GameObject>().Length}";
            memory.Add(line);
            Tell(line);
        }

        static void Same(string key, object value) => Tell("IGUAL " + key + "=" + value);

        static void Marks()
        {
            TerrainGenerator terrain = Game.terrain;
            AutoPilot71NATUREZA.Audit(pilot, terrain);
            Same("assentamento", AutoPilot71NATUREZA.settled.ToString("X8"));
            float ground = 0f;
            for (int i = 0; i < 6400; i++) ground += terrain.GetHeight((i % 80 - 40) * terrain.islandRadius / 42f, (i / 80 - 40) * terrain.islandRadius / 42f);
            Same("terreno", ground.ToString("0.00"));
            int pois = 17;
            foreach (PoiInfo poi in Game.pois.pois) pois = WorldNoise.Combine(pois, Mathf.RoundToInt(poi.position.x * 10f) * 31 + Mathf.RoundToInt(poi.position.z * 10f) + (int)poi.kind);
            Same("lugares", Game.pois.pois.Count + ":" + pois);
            int doors = 17;
            foreach (var door in Game.pois.doorways) doors = WorldNoise.Combine(doors, Mathf.RoundToInt(door.position.x * 20f) * 31 + Mathf.RoundToInt(door.position.z * 20f) + Mathf.RoundToInt(door.position.y * 20f) * 7);
            Same("portas", Game.pois.doorways.Count + ":" + doors);
            int walls = 0;
            long corners = 0;
            foreach (Collider wall in Object.FindObjectsByType<Collider>())
            {
                if (wall.isTrigger || wall.gameObject.layer != Layers.world || wall.GetComponentInParent<Unity.Netcode.NetworkObject>() != null || Flat(wall.transform.position - Deadzone.center).magnitude > Deadzone.radius) continue;
                walls++;
                if (wall is MeshCollider mesh && mesh.sharedMesh != null) corners += mesh.sharedMesh.vertexCount;
            }
            Same("zona", Deadzone.set.title + ":" + Deadzone.shelters.Count + ":" + Deadzone.set.crates.Length + ":" + Deadzone.set.doors.Length);
            Tell($"zona: {walls} colisores, {corners} vértices");
            Same("vagas", Game.pois.vehicleSpots.Count);
            Same("cofres", Game.pois.crateSpots.Count);
            Same("recursos", terrain.resourceNodes.Count(node => node != null));
        }

        static string Bag(PlayerAgent agent)
        {
            var found = new SortedDictionary<string, int>(System.StringComparer.Ordinal);
            void Add(ItemStack stack)
            {
                if (stack.isEmpty) return;
                string id = Game.items.Get(stack.item).id;
                found[id] = found.TryGetValue(id, out int have) ? have + stack.amount : stack.amount;
            }
            foreach (InventoryModel.Grid page in agent.inventory.model.pages) if (page != null) foreach (GridItem item in page.items) Add(item.stack);
            foreach (EquipSlot slot in System.Enum.GetValues(typeof(EquipSlot))) Add(agent.inventory.model.Equipped(slot));
            return string.Join(",", found.Select(pair => pair.Key + "x" + pair.Value));
        }

        static string[] Digest()
        {
            PlayerAgent player = me;
            var lines = new List<string>
            {
                "bolsa " + Bag(player),
                "mascara " + AutoPilot71MASCARA.LeftOf(player).ToString("0"),
                "pecas " + Game.building.count,
                "veiculos " + string.Join("|", Vehicle.all.Where(one => one.isRunnable).Select(one => one.kind + " " + Mathf.RoundToInt(one.transform.position.x) + " " + Mathf.RoundToInt(one.transform.position.z)).OrderBy(one => one, System.StringComparer.Ordinal)),
                "secretas " + string.Join(",", SecretVault.instance.doorList.Select(door => door.place.tone + (door.isOpen ? " aberta" : " fechada"))),
                "caixas " + Object.FindObjectsByType<LootCrate>().Count(crate => crate.isLooted),
                "lugar " + Mathf.RoundToInt(player.transform.position.x) + " " + Mathf.RoundToInt(player.transform.position.y) + " " + Mathf.RoundToInt(player.transform.position.z)
            };
            return lines.ToArray();
        }

        static string digestFile => Path.Combine(SaveFolders.root, "resumo.txt");

        static void Compare(string label)
        {
            string[] before = File.ReadAllLines(digestFile);
            string[] now = Digest();
            for (int i = 0; i < before.Length; i++) Check(before[i] == now[i], label + ": " + (before[i] == now[i] ? now[i] : "era '" + before[i] + "' e voltou '" + now[i] + "'"));
        }

        static void Bot(PlayerAgent player)
        {
            if (player == null || player.vitals == null) return;
            if (!player.isAlive)
            {
                GameInput.simulatedMove = Vector2.zero;
                if (diedAt < 0f)
                {
                    diedAt = Time.time;
                    deaths++;
                }
                if (Time.time - diedAt > 4f)
                {
                    player.RequestRespawnRpc(false);
                    diedAt = Time.time;
                }
                return;
            }
            diedAt = -1f;
            GameInput.simulatedAim = false;
            if (player.seat != null && player.seat.isSeated)
            {
                GameInput.simulatedMove = player.seat.isDriver && !still ? new Vector2(Mathf.Sin(Time.time * 0.5f) * 0.25f, 1f) : Vector2.zero;
                return;
            }
            if (approaching)
            {
                GameInput.simulatedMove = approach;
                return;
            }
            if (still || !roaming)
            {
                GameInput.simulatedMove = Vector2.zero;
                return;
            }
            Enemy enemy = Game.enemies != null ? Game.enemies.FindNearest(player.transform.position, 22f, null) : null;
            if (armed && enemy != null && !Physics.Linecast(player.eyePosition, enemy.transform.position + Vector3.up * enemy.height * 0.55f, Layers.worldMask, QueryTriggerInteraction.Ignore))
            {
                pilot.Fight(player);
                return;
            }
            if (Time.time > turnAt)
            {
                turnAt = Time.time + 1.6f;
                heading = Physics.Raycast(player.eyePosition, player.transform.forward, 2.5f, Layers.worldMask) ? heading + Random.Range(80f, 200f) : heading + Random.Range(-35f, 35f);
                player.motor.Face(heading, 0f);
            }
            GameInput.simulatedMove = new Vector2(0f, 1f);
            if (Time.time < actAt) return;
            actAt = Time.time + 0.6f;
            if (ContainerBase.current != null)
            {
                ContainerBase.current.RequestCloseRpc();
                return;
            }
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>())
            {
                if ((crate.transform.position - player.transform.position).sqrMagnitude > 12f || seenCrates.Contains(crate.NetworkObjectId) || !crate.CanInteract(player) || !crate.Sees(player)) continue;
                seenCrates.Add(crate.NetworkObjectId);
                cratesOpened++;
                crate.Interact(player);
                return;
            }
            GroundLoot loot = GroundLoot.instance;
            for (int i = 0; loot != null && i < loot.entries.Count; i++)
            {
                GroundLootEntry entry = loot.entries[i];
                if (entry.isEmpty || (entry.position - player.transform.position).sqrMagnitude > 14f || GroundLoot.Blocked(player, entry.position)) continue;
                itemsAsked++;
                loot.RequestPickup(i, entry.stack);
                return;
            }
        }

        static void Bring(PlayerAgent agent, Vector3 feet, float yaw)
        {
            if (agent != null) agent.ServerTeleport(feet + Vector3.up * 0.15f, yaw);
        }

        static bool Street(int index, out Vector3 feet)
        {
            PoiInfo town = Game.pois.pois.First(poi => poi.kind == PoiKind.Town);
            for (int i = index * 7; i < index * 7 + 60; i++)
            {
                Vector3 point = town.position + Quaternion.Euler(0f, i * 47f, 0f) * Vector3.forward * (6f + i * 3 % 34);
                if (!Physics.Raycast(point + Vector3.up * 60f, Vector3.down, out RaycastHit hit, 120f, Layers.groundMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(hit.point.y - Game.terrain.GetHeight(point.x, point.z)) > 0.5f) continue;
                feet = hit.point;
                return true;
            }
            feet = town.position;
            return false;
        }

        static bool Level(Vector3 point, out Vector3 feet)
        {
            TerrainGenerator terrain = Game.terrain;
            feet = new Vector3(point.x, terrain.GetHeight(point.x, point.z), point.z);
            if (feet.y < terrain.seaLevel + 1f || Flat(feet - Deadzone.center).magnitude < Deadzone.radius + 30f) return false;
            for (int i = 0; i < 12; i++)
            {
                Vector3 near = feet + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * (i % 2 == 0 ? 6f : 10f);
                if (Mathf.Abs(terrain.GetHeight(near.x, near.z) - feet.y) > 0.6f) return false;
            }
            return !Physics.CheckBox(feet + new Vector3(1.5f, 3f, 7f), new Vector3(5f, 2.4f, 7f), Quaternion.identity, Layers.worldMask | Layers.defaultMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
        }

        static Vector3 Home()
        {
            for (int i = 0; i < 200; i++) if (Level(Quaternion.Euler(0f, i * 53f, 0f) * Vector3.forward * (90f + i * 2f), out Vector3 feet)) return feet;
            return me.transform.position;
        }

        static void Kit(PlayerAgent agent)
        {
            foreach (string id in new[] { "camiseta", "calca_cargo", "colete_tatico", "mochila_militar", "fuzil_ak", "pistola" }) DebugCheats.Give(agent, id, 1);
            DebugCheats.Give(agent, "municao_762", 240);
            DebugCheats.Give(agent, "bandagem", 5);
            DebugCheats.Give(agent, "martelo", 1);
            DebugCheats.Give(agent, "madeira", 300);
        }

        static IEnumerator Census()
        {
            int last = -1;
            while (true)
            {
                yield return null;
                Unity.Netcode.NetworkManager net = Unity.Netcode.NetworkManager.Singleton;
                if (net == null || !net.IsListening) continue;
                int now = (int)net.ServerTime.Time;
                if (now % 10 != 0 || now == last) continue;
                last = now;
                int seal = 17;
                foreach (ulong id in net.SpawnManager.SpawnedObjects.Keys.OrderBy(id => id)) seal = WorldNoise.Combine(seal, (int)id);
                File.AppendAllText(Path.Combine(pilot.shotFolder, Game.isServer ? "rede.txt" : "rede_cliente.txt"), now + " " + net.SpawnManager.SpawnedObjects.Count + " " + seal.ToString("X8") + "\n");
            }
        }

        static IEnumerator Hosted()
        {
            pilot.StartCoroutine(Census());
            yield return Until(() => GroundLoot.instance != null && GroundLoot.instance.isPopulated && SecretVault.instance != null && SecretVault.instance.isRunning, 60f);
            Directory.CreateDirectory(SaveFolders.root);
            Marks();
            Mark("mundo pronto");
            bool again = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-loadWorld") >= 0;
            if (again) Compare("outro processo");
            yield return Until(() => Friend() != null, 120f);
            PlayerAgent guest = Friend();
            Check(guest != null, "convidado entrou");
            if (guest == null) yield break;
            yield return Wait(12f);
            if (again)
            {
                Tell("bolsa do convidado: " + Bag(guest));
                string file = Path.Combine(SaveFolders.root, "resumo_convidado.txt");
                Check(File.Exists(file) && File.ReadAllText(file) == Bag(guest), "convidado volta com a mesma bolsa");
            }
            PlayerAgent player = me;
            if (!again)
            {
                Kit(player);
                Kit(guest);
            }
            player.vitals.godMode = true;
            yield return Wait(1f);
            pilot.EquipAll(player);
            yield return Wait(1f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            armed = true;
            yield return Town(player, guest);
            yield return Drive(player, guest);
            yield return Camp(player, guest);
            yield return Zone(player, guest);
            yield return Boss(player, guest);
            still = true;
            Vector3 home = Home();
            Bring(player, home, 0f);
            Bring(guest, home + Vector3.right * 2f, 0f);
            yield return Wait(3f);
            Calm();
            yield return Wait(2f);
            Mark("fim da sessão");
            File.WriteAllText(Path.Combine(SaveFolders.root, "resumo_convidado.txt"), Bag(guest));
            Game.save.SaveWorld();
            File.WriteAllLines(digestFile, Digest());
            Tell($"mortes do anfitrião {deaths}, caixas {cratesOpened}, itens pedidos {itemsAsked}");
            End();
        }

        static void Calm()
        {
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned) enemy.ServerVanish();
        }

        static IEnumerator Town(PlayerAgent player, PlayerAgent guest)
        {
            int had = player.inventory.model.pages.Where(page => page != null).Sum(page => page.items.Count);
            int guestHad = guest.inventory.model.pages.Where(page => page != null).Sum(page => page.items.Count);
            guest.vitals.godMode = true;
            roaming = true;
            for (int i = 0; i < 3; i++)
            {
                List<GroundLootEntry> near = new List<GroundLootEntry>();
                PoiInfo town = Game.pois.pois.First(poi => poi.kind == PoiKind.Town);
                for (int k = 0; k < GroundLoot.instance.entries.Count; k++) if (!GroundLoot.instance.entries[k].isEmpty && Flat(GroundLoot.instance.entries[k].position - town.position).magnitude < town.radius) near.Add(GroundLoot.instance.entries[k]);
                if (near.Count > 1)
                {
                    Bring(player, near[Random.Range(0, near.Count)].position, 0f);
                    Bring(guest, near[Random.Range(0, near.Count)].position, 0f);
                }
                yield return Wait(12f);
            }
            roaming = false;
            guest.vitals.godMode = false;
            int now = player.inventory.model.pages.Where(page => page != null).Sum(page => page.items.Count);
            int guestNow = guest.inventory.model.pages.Where(page => page != null).Sum(page => page.items.Count);
            Check(now > had && guestNow > guestHad, $"cidade: saque do anfitrião {had} para {now}, do convidado {guestHad} para {guestNow}");
        }

        static IEnumerator Drive(PlayerAgent player, PlayerAgent guest)
        {
            var land = new[] { "carro", "picape", "jipe" };
            Vehicle car = Vehicle.all.FirstOrDefault(one => one.isRunnable && land.Contains(one.kind) && one.seats.Length > 1);
            Tell("veículos do mundo: " + string.Join(" ", Vehicle.all.Where(one => one.isRunnable).GroupBy(one => one.kind).Select(group => group.Key + "=" + group.Count())));
            if (car == null)
            {
                Check(false, "nenhum carro no mundo");
                yield break;
            }
            still = false;
            for (int i = 0; i < 90; i++)
            {
                if (!Level(Quaternion.Euler(0f, i * 71f, 0f) * Vector3.forward * (80f + i * 4f), out Vector3 open)) continue;
                car.ServerPlace(open + Vector3.up * 0.4f, Quaternion.identity, Vector3.zero);
                break;
            }
            yield return Wait(1f);
            Bring(player, car.transform.position + car.transform.right * -2.4f, 0f);
            Bring(guest, car.transform.position + car.transform.right * 2.4f, 0f);
            yield return Wait(1.5f);
            guest.seat.ServerEnter(car, 0);
            player.seat.ServerEnter(car, 1);
            yield return Wait(1.5f);
            Vector3 from = car.transform.position;
            float fastest = 0f;
            for (float until = Time.time + 14f; Time.time < until;)
            {
                fastest = Mathf.Max(fastest, car.speed);
                yield return null;
            }
            Check(Flat(car.transform.position - from).magnitude > 6f, $"convidado dirige {car.kind} com o anfitrião ao lado: {Flat(car.transform.position - from).magnitude:0} m, até {fastest:0.0} m/s, vida {car.health01:0.00}");
            if (guest.seat.isSeated) guest.seat.ServerLeave(car.CurrentPose());
            if (player.seat.isSeated) player.seat.ServerLeave(car.CurrentPose());
            yield return Wait(2.5f);
            Check(!guest.seat.isLinked && !player.seat.isLinked, "os dois saem e ficam fora");
        }

        static IEnumerator Camp(PlayerAgent player, PlayerAgent guest)
        {
            int before = Game.building.count;
            for (int i = 0; i < 90 && Game.building.count < before + 6; i++)
            {
                if (!Level(Quaternion.Euler(0f, i * 53f, 0f) * Vector3.forward * (90f + i * 4f), out Vector3 spot)) continue;
                Bring(player, spot, 0f);
                yield return Wait(1f);
                Bring(guest, player.transform.position - player.transform.forward * 3f, 0f);
                pilot.Raise(player);
            }
            yield return Wait(4f);
            Check(Game.building.count >= before + 6, $"base construída: {before} para {Game.building.count} peças");
        }

        static IEnumerator Zone(PlayerAgent player, PlayerAgent guest)
        {
            DeadzoneSet set = Deadzone.set;
            foreach (PlayerAgent agent in new[] { player, guest })
            {
                agent.inventory.ServerAdd(GasMask.Used(Game.items.IndexOf(Deadzone.maskId), agent == guest ? 0.07f : 0.9f));
                agent.inventory.ServerAdd(GasMask.Used(Game.items.IndexOf(Deadzone.maskId), 1f));
            }
            yield return Wait(0.5f);
            if (GasMask.TrySpare(player, out ItemLocation at)) player.inventory.RequestUseRpc(at);
            Vector3 gate = Deadzone.World(set.entries[0].position);
            Bring(player, gate, 0f);
            Bring(guest, gate + Vector3.right, 0f);
            yield return Wait(3f);
            float hostMask = AutoPilot71MASCARA.LeftOf(player);
            float guestMask = AutoPilot71MASCARA.LeftOf(guest);
            Check(hostMask > 0f && guestMask > 0f, $"os dois com máscara no rosto: {hostMask:0} s e {guestMask:0} s");
            int most = 0;
            DeadzoneHorde horde = null;
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) if (camp is DeadzoneHorde found) horde = found;
            roaming = true;
            for (int i = 0; i < 6; i++)
            {
                DeadzoneSet.Spot room = i % 2 == 0 ? set.dens[(i * 5 + 3) % set.dens.Length] : set.rooms[(i * 7 + 2) % set.rooms.Length];
                Bring(player, Deadzone.World(room.position), room.yaw);
                Bring(guest, Deadzone.World(room.position) + Quaternion.Euler(0f, room.yaw, 0f) * Vector3.right * 0.6f, room.yaw);
                yield return Wait(9f);
                most = Mathf.Max(most, horde.awakeCount);
            }
            roaming = false;
            Check(most > 0 && AutoPilot71MASCARA.LeftOf(guest) > 0f && !Mathf.Approximately(AutoPilot71MASCARA.LeftOf(guest), guestMask), $"dentro da zona: até {most} criaturas acordadas, limpas {horde.places.Count(seat => seat.cleared)}, arma {(player.weapon.heldItem != null ? player.weapon.heldItem.id : "nenhuma")} com {player.weapon.ammoInMagazine}, máscara do anfitrião {hostMask:0} para {AutoPilot71MASCARA.LeftOf(player):0} s, do convidado {guestMask:0} para {AutoPilot71MASCARA.LeftOf(guest):0} s");
            player.inventory.ServerAdd(GasMask.Used(Game.items.IndexOf(Deadzone.maskId), 1f));
            SecretVault vault = SecretVault.instance;
            SecretDoor door = vault.doorList.FirstOrDefault(one => !one.isOpen);
            if (door == null)
            {
                Tell("todas as portas de cartão já estavam abertas");
                yield break;
            }
            guest.vitals.godMode = true;
            still = true;
            yield return Until(() => guest.isAlive, 12f);
            DebugCheats.Give(guest, SecretVault.CardId(door.place.tone), 1);
            Vector3 front = door.transform.position + door.transform.forward * 1.6f;
            Bring(guest, front, door.transform.eulerAngles.y + 180f);
            Bring(player, front + door.transform.right * 0.8f, door.transform.eulerAngles.y + 180f);
            yield return Until(() => door.isOpen, 12f);
            Check(door.isOpen, $"convidado abre a porta {door.place.tone} com cartão");
            yield return Wait(5f);
            Bring(guest, door.transform.position - door.transform.forward * 2f, door.transform.eulerAngles.y + 180f);
            Bring(player, door.transform.position - door.transform.forward * 1.4f, door.transform.eulerAngles.y + 180f);
            still = false;
            roaming = true;
            yield return Wait(8f);
            roaming = false;
            guest.vitals.godMode = false;
        }

        static IEnumerator Boss(PlayerAgent player, PlayerAgent guest)
        {
            still = true;
            string id = Game.world.map.bosses[0];
            Vector3 site = Home();
            yield return Until(() => guest.isAlive, 12f);
            guest.vitals.godMode = true;
            Bring(guest, site, 0f);
            Bring(player, site + Vector3.back * 9f, 0f);
            yield return Wait(2f);
            BossBase boss = Game.bosses.ServerSpawnAdmin(id, site + Vector3.forward * 11f, guest);
            Vector3 last = guest.transform.position;
            float total = 0f;
            float worst = 0f;
            float touched = 0f;
            for (int i = 0; i < 26 && boss != null; i++)
            {
                yield return Wait(1f);
                float step = Flat(guest.transform.position - last).magnitude;
                last = guest.transform.position;
                total += step;
                worst = Mathf.Max(worst, step);
                if (Flat(boss.center - last).magnitude < boss.radius * 0.62f + 1.4f) touched += 1f;
                if (step < 0.05f && i % 4 == 3) Bring(guest, Vector3.MoveTowards(Flat(last), Flat(boss.center), 5f) + Vector3.up * Game.terrain.GetHeight(last.x, last.z), 0f);
            }
            Check(boss != null && worst > 0.05f && worst < 9f, $"chefe {id} de verdade contra o convidado parado: colado {touched:0} s, maior empurrão em 1 s {worst:0.0} m, soma {total:0.0} m");
            if (boss != null && boss.IsSpawned) boss.ServerVanish();
            guest.vitals.godMode = false;
            yield return Wait(1f);
        }

        static IEnumerator Guested()
        {
            pilot.StartCoroutine(Census());
            Marks();
            Mark("mundo pronto");
            still = false;
            pilot.StartCoroutine(GuestDoor());
            pilot.StartCoroutine(GuestMask());
            for (float until = Time.time + 8f; Time.time < until;) yield return null;
            Tell("bolsa ao entrar: " + Bag(me));
            for (int i = 0; i < 40 && !Bag(me).Contains("fuzil_ak"); i++) yield return Wait(0.5f);
            pilot.EquipAll(me);
            yield return Wait(1f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            armed = true;
            roaming = true;
            int structures = 0;
            float next = 0f;
            while (Game.session.state == SessionState.InGame && me != null)
            {
                structures = Mathf.Max(structures, Game.building.count);
                bool boss = false;
                foreach (BossBase one in BossBase.all) if (one != null && Flat(one.center - me.transform.position).magnitude < 50f) boss = true;
                still = boss;
                if (Time.time > next)
                {
                    next = Time.time + 60f;
                    Tell($"aos {Time.time:0} s: peças {Game.building.count}, inimigos {Game.enemies.active.Count}, veículos {Vehicle.all.Count}, caixas {cratesOpened}, itens pedidos {itemsAsked}, mortes {deaths}, máscara {AutoPilot71MASCARA.LeftOf(me):0} s");
                }
                yield return Wait(0.25f);
            }
            Tell($"fim: peças vistas {structures}, caixas {cratesOpened}, itens pedidos {itemsAsked}, mortes {deaths}");
            pilot.Leave();
        }

        static IEnumerator GuestDoor()
        {
            var tried = new HashSet<int>();
            while (true)
            {
                yield return Wait(0.1f);
                SecretVault vault = SecretVault.instance;
                if (vault == null || me == null || !me.isAlive) continue;
                foreach (SecretDoor door in vault.doorList)
                {
                    if (door.isOpen || tried.Contains(door.index) || Flat(door.transform.position - me.transform.position).magnitude > 2.4f || Mathf.Abs(door.transform.position.y - me.transform.position.y) > 2f) continue;
                    if (me.inventory.model.Count(Game.items.IndexOf(SecretVault.CardId(door.place.tone))) == 0) continue;
                    tried.Add(door.index);
                    roaming = false;
                    int presses = 0;
                    for (; presses < 4 && !door.isOpen; presses++)
                    {
                        door.GetComponentInChildren<SecretDoorUse>().Interact(me);
                        yield return Until(() => door.isOpen, 2f);
                    }
                    Tell($"porta {door.place.tone}: apertou {presses} vezes, cartões {me.inventory.model.Count(Game.items.IndexOf(SecretVault.CardId(door.place.tone)))}, vivo {me.isAlive}, a {(me.eyePosition - door.center).magnitude:0.0} m");
                    Check(door.isOpen, "convidado vê a porta " + door.place.tone + " aberta");
                    roaming = true;
                    yield return Wait(8f);
                    SecretPaper paper = Object.FindObjectsByType<SecretPaper>().OrderBy(one => (one.transform.position - me.transform.position).sqrMagnitude).FirstOrDefault();
                    if (paper == null) continue;
                    Game.ui.OpenPaper(paper.paperId, false);
                    yield return Wait(1f);
                    Check(Game.ui.paper.isOpen, "documento abre: " + paper.paperId);
                    Game.ui.CloseAll();
                }
            }
        }

        static IEnumerator GuestMask()
        {
            bool worn = false;
            while (true)
            {
                yield return Wait(0.5f);
                if (me == null || !me.isAlive || !Deadzone.Irradiates(me.transform.position)) continue;
                bool now = AutoPilot71MASCARA.TryMask(me, out _);
                if (worn && !now) Tell("a máscara do convidado quebrou no rosto");
                worn = now;
                if (now || !GasMask.TrySpare(me, out ItemLocation at)) continue;
                me.inventory.RequestUseRpc(at);
                yield return Wait(1f);
                worn = AutoPilot71MASCARA.TryMask(me, out _);
                Tell($"convidado veste a reserva: {AutoPilot71MASCARA.LeftOf(me):0} s");
            }
        }

        static IEnumerator Alone()
        {
            yield return Until(() => GroundLoot.instance != null && GroundLoot.instance.isPopulated, 60f);
            armed = true;
            Kit(me);
            yield return Wait(1f);
            pilot.EquipAll(me);
            yield return Wait(1f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            Directory.CreateDirectory(SaveFolders.root);
            string world = Game.save.currentWorldName;
            for (int round = 0; round < 4; round++)
            {
                me.vitals.godMode = true;
                yield return Until(() => GroundLoot.instance != null && GroundLoot.instance.isPopulated && SecretVault.instance != null && SecretVault.instance.isRunning, 60f);
                Vector3 home = Home();
                Bring(me, home, 0f);
                yield return Wait(5f);
                Mark("volta " + round + " ao entrar");
                roaming = true;
                int stop = 0;
                foreach (PoiKind kind in new[] { PoiKind.Town, PoiKind.DeadZone, PoiKind.BossArena, PoiKind.DeadZone, PoiKind.Town, PoiKind.Camp })
                {
                    pilot.TeleportNear(me, kind, -8f);
                    if (kind == PoiKind.DeadZone) Bring(me, Deadzone.World(Deadzone.set.dens[(round * 5 + stop * 3) % Deadzone.set.dens.Length].position), 0f);
                    stop++;
                    yield return Wait(20f);
                }
                roaming = false;
                Bring(me, home, 0f);
                yield return Wait(6f);
                Calm();
                yield return Wait(6f);
                Mark("volta " + round + " depois de andar");
                if (round == 3) break;
                Game.save.SaveWorld();
                File.WriteAllLines(digestFile, Digest());
                Game.session.Leave();
                yield return Until(() => Game.session.state == SessionState.Menu && Game.localPlayer == null, 40f);
                yield return Wait(4f);
                Mark("menu " + round);
                bool opened = false;
                for (int i = 0; i < 20 && !opened; i++)
                {
                    opened = Game.session.HostLoad(world);
                    yield return Wait(1f);
                }
                yield return Until(() => Game.localPlayer != null && Game.worldReady && Game.session.state == SessionState.InGame, 90f);
                Check(opened && Game.localPlayer != null, "volta " + round + ": reabre do menu");
                if (Game.localPlayer == null) break;
                yield return Until(() => SecretVault.instance != null && SecretVault.instance.isRunning, 30f);
                yield return Wait(1f);
                Compare("volta " + round);
            }
            End();
        }

        static void Fresh()
        {
            Check(Prefs.inSession, "teste sem gravar preferências");
            Check(Mathf.Approximately(GameSettings.ambienceVolume, 1f) && Mathf.Approximately(GameSettings.musicVolume, 0.5f) && Mathf.Approximately(GameSettings.masterVolume, 0.8f), $"som de fábrica: geral {GameSettings.masterVolume:0.00}, ambiente {GameSettings.ambienceVolume:0.00}, música {GameSettings.musicVolume:0.00}");
            Check(GameSettings.safeFlight && GameSettings.vehicleKeys && !GameSettings.leftHanded && !GameSettings.thirdPerson, $"pilotagem segura {GameSettings.safeFlight}, teclas do veículo {GameSettings.vehicleKeys}, canhoto {GameSettings.leftHanded}, terceira pessoa {GameSettings.thirdPerson}");
            GameSettings.sessionPlayerName = null;
            Check(GameSettings.playerName == "Sobrevivente", "apelido de fábrica: " + GameSettings.playerName);
            Tell($"sensibilidade {GameSettings.mouseSensitivity}, campo de visão {GameSettings.fieldOfView}, endereço '{GameSettings.lastAddress}', porta {GameSettings.lastPort}, servidores {RecentServers.List().Count}");
        }

        static void End()
        {
            Tell($"FINAL total: {good} OK, {bad} FALHA");
            pilot.Leave();
        }
    }
}
