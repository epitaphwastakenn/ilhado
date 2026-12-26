using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80REGRAS
    {
        const string code = "4821";
        const string flowMark = "faca";

        static readonly FieldInfo leavesField = typeof(Door).GetField("leaves", BindingFlags.Instance | BindingFlags.NonPublic);
        static Vector3 origin;
        static float drift;
        static float lift;

        public static void Register()
        {
            AutoPilot.RegisterMode("rg80Portas", (pilot, player, t) => { if (t > 2f && pilot.Once("rg80Portas")) pilot.StartCoroutine(Doors(pilot, player)); });
            AutoPilot.RegisterMode("rg80PortasRede", (pilot, player, t) => { if (t > 2f && pilot.Once("rg80PortasRede")) pilot.StartCoroutine(Game.isHost ? DoorsHost(pilot, player) : DoorsGuest(pilot, player)); });
            AutoPilot.RegisterMode("rg80Saque", (pilot, player, t) => { if (t > 2f && pilot.Once("rg80Saque")) pilot.StartCoroutine(Loot(pilot)); });
            AutoPilot.RegisterMode("rg80Mochila", (pilot, player, t) => { if (t > 2f && pilot.Once("rg80Mochila")) pilot.StartCoroutine(Bag(pilot, player)); });
            AutoPilot.RegisterMode("rg80PortasFoto", (pilot, player, t) => { if (t > 2f && pilot.Once("rg80PortasFoto")) pilot.StartCoroutine(Film(pilot, player)); });
            AutoPilot.RegisterMode("rg80Tudo", (pilot, player, t) => { if (t > 2f && pilot.Once("rg80Tudo")) pilot.StartCoroutine(Whole(pilot, player)); });
            AutoPilot.ShareMode("rg80PortasRede");
        }

        static bool chained;

        static IEnumerator Whole(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            chained = true;
            Check(pilot, OrbitalSystem.instance.siegeDamage == 6000f && MoleSystem.instance.siegeDamage == 4950f, $"valores gravados: orbital {OrbitalSystem.instance.siegeDamage:0}, Toupeira {MoleSystem.instance.siegeDamage:0}, ataque aéreo {AirstrikeSystem.instance.siegeDamage:0}");
            yield return Magnet(pilot, player);
            yield return Bag(pilot, player);
            yield return Loot(pilot);
            yield return Film(pilot, player);
            yield return Doors(pilot, player);
            chained = false;
            pilot.Note("fim rg80Tudo");
            Finish(pilot);
        }

        static void Finish(AutoPilot pilot)
        {
            if (!chained) pilot.Leave();
        }

        static IEnumerator Magnet(AutoPilot pilot, PlayerAgent player)
        {
            ItemDefinition mod = Game.items.Find("mod_balas_magneticas");
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.3f);
            Check(pilot, InventoryText.Stats(mod).Contains("−33% de dano"), "sem relíquia a melhoria mostra a perda de dano");
            player.inventory.model.equipment[(int)EquipSlot.Relic] = Game.items.Create("reliquia_rei_gosma", 1);
            player.stats.Recalculate(player.inventory.model);
            Check(pilot, InventoryText.Stats(mod).Contains("graças à sua relíquia"), "com a relíquia do Rei Gosma: " + InventoryText.Stats(mod).Replace("\n", " | "));
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.3f);
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static Vector3 Flat(AutoPilot pilot)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 best = Vector3.zero;
            float least = float.MaxValue;
            for (float x = -420f; x <= 420f; x += 12f)
            {
                for (float z = -420f; z <= 420f; z += 12f)
                {
                    float low = float.MaxValue;
                    float high = float.MinValue;
                    for (int i = -1; i <= 3; i++)
                    {
                        for (int k = -1; k <= 1; k++)
                        {
                            float height = terrain.GetHeight(x + i * 4.5f, z + k * 5f);
                            low = Mathf.Min(low, height);
                            high = Mathf.Max(high, height);
                        }
                    }
                    if (low < 3f || high - low >= least || Game.pois.IsSafeZone(new Vector3(x, high, z))) continue;
                    if (Physics.CheckBox(new Vector3(x + 5f, high + 2.6f, z), new Vector3(9f, 2f, 6f), Quaternion.identity, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                    least = high - low;
                    best = new Vector3(x, high + 0.3f, z);
                }
            }
            pilot.Note($"terreno em {best:0.0}, desnível {least:0.00}, clareiras do mapa {terrain.buildingSites.Count}");
            return best;
        }

        static StructurePiece Raise(PlayerAgent player, string id, Vector3 position)
        {
            BuildPiece piece = Game.building.catalog.Find(id);
            var state = new StructureSave { pieceId = id, position = position, rotation = Quaternion.identity, health = piece.maxHealth, ownerName = player.displayName, groupId = player.groupId.Value };
            return Game.building.ServerSpawn(piece, state, true);
        }

        static Door Gate(PlayerAgent player, string tier, float x)
        {
            for (int k = -1; k <= 1; k++) Raise(player, "fundacao_" + tier, origin + new Vector3(x, 0f, k * 3f));
            Raise(player, "batente_" + tier, origin + new Vector3(x, 0f, 0f));
            return Raise(player, "porta_" + tier, origin + new Vector3(x, 0f, 0f)).door;
        }

        static IEnumerator Stand(PlayerAgent player, Vector3 feet, float yaw)
        {
            GameInput.simulatedMove = Vector2.zero;
            player.motor.Teleport(feet, yaw);
            yield return new WaitForSeconds(0.7f);
        }

        static IEnumerator Stay(PlayerAgent player, float seconds)
        {
            Vector3 from = player.transform.position;
            drift = 0f;
            lift = 0f;
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                Vector3 offset = player.transform.position - from;
                lift = Mathf.Max(lift, Mathf.Abs(offset.y));
                offset.y = 0f;
                drift = Mathf.Max(drift, offset.magnitude);
                yield return null;
            }
        }

        static IEnumerator Walk(PlayerAgent player, float yaw, float seconds)
        {
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                player.motor.Face(yaw, 0f);
                GameInput.simulatedMove = new Vector2(0f, 1f);
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Set(PlayerAgent player, Door door, bool open)
        {
            float limit = Time.time + 5f;
            while (door.isOpen != open && Time.time < limit)
            {
                door.Interact(player);
                yield return new WaitForSeconds(0.8f);
            }
            yield return new WaitForSeconds(0.5f);
        }

        static string Moved => $"andou {drift * 100f:0.0} cm, subiu {lift * 100f:0.0} cm";

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player, Door door, string label)
        {
            Vector3 at = door.transform.position;
            yield return Stand(player, at + new Vector3(0.05f, 0.1f, -0.5f), 0f);
            yield return Set(player, door, false);
            door.Interact(player);
            yield return Stay(player, 5f);
            Check(pilot, door.isOpen && drift < 0.02f && lift < 0.02f, $"{label}: a folha passa por quem abriu, no caminho dela por 5 s: {Moved}");
            yield return Set(player, door, false);
            yield return Stand(player, at + new Vector3(0.05f, 0.1f, -0.5f), 0f);
            door.Interact(player);
            yield return Walk(player, 0f, 0.9f);
            Vector3 end = player.transform.position - at;
            Check(pilot, door.isOpen && end.z > 1f && Mathf.Abs(end.x - 0.05f) < 0.1f, $"{label}: abriu e atravessou andando, sem desvio: {end.x:0.00}, {end.z:0.00}");
            yield return Stand(player, at + new Vector3(-0.72f, 0.1f, -0.62f), 0f);
            yield return Set(player, door, false);
            door.Interact(player);
            yield return Stay(player, 5f);
            Check(pilot, door.isOpen && door.isPassable && drift < 0.02f && lift < 0.02f, $"{label}: 5 s dentro da folha aberta, sem empurrão aos 3 s: {Moved}");
            yield return Walk(player, 90f, 0.5f);
            Check(pilot, !door.isPassable && player.transform.position.x - at.x > 0.1f, $"{label}: saiu de dentro andando e a folha voltou a ser sólida");
            yield return Stand(player, at + new Vector3(0.1f, 0.1f, -0.62f), 270f);
            yield return Walk(player, 270f, 0.8f);
            float stop = player.transform.position.x - at.x;
            Check(pilot, stop > -0.5f, $"{label}: depois disso a folha aberta segura quem anda contra ela: parou em {stop:0.00}");
            yield return Stand(player, at + new Vector3(0.05f, 0.1f, 0f), 0f);
            door.Interact(player);
            yield return Stay(player, 2f);
            Check(pilot, !door.isOpen && drift < 0.02f && lift < 0.02f, $"{label}: fechou parado no vão: {Moved}");
            yield return Walk(player, 180f, 0.6f);
            Check(pilot, !door.isPassable && player.transform.position.z - at.z < -0.4f, $"{label}: saiu do vão e a porta fechada ficou sólida");
            yield return Walk(player, 0f, 1f);
            Check(pilot, player.transform.position.z - at.z < -0.2f, $"{label}: porta fechada não deixa passar: parou em {player.transform.position.z - at.z:0.00}");
        }

        static IEnumerator Doors(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            origin = Flat(pilot);
            player.motor.Teleport(origin + new Vector3(-4f, 1f, -4f), 0f);
            yield return new WaitForSeconds(1.5f);
            Door plain = Gate(player, "madeira", 0f);
            Door padlock = Gate(player, "metal", 6f);
            Door keypad = Gate(player, "pedra", 12f);
            padlock.ServerInstallLock(DoorLockKind.Padlock, player);
            yield return new WaitForSeconds(1f);
            Vector3 at = plain.transform.position;
            object kept = leavesField.GetValue(plain);
            leavesField.SetValue(plain, new Collider[0]);
            yield return Stand(player, at + new Vector3(0.05f, 0.1f, -0.5f), 0f);
            plain.Interact(player);
            yield return Stay(player, 1.5f);
            Check(pilot, drift > 0.1f, $"controle, sem a passagem a folha empurra mesmo: {Moved}");
            leavesField.SetValue(plain, kept);
            yield return Set(player, plain, false);
            yield return Prove(pilot, player, plain, "madeira sem tranca");
            yield return Prove(pilot, player, padlock, "metal com cadeado do dono");
            yield return Stand(player, keypad.transform.position + new Vector3(0.05f, 0.1f, -0.5f), 0f);
            keypad.ServerInstallLock(DoorLockKind.Keypad, player);
            yield return new WaitForSeconds(0.5f);
            keypad.RequestCodeRpc(BuildingSystem.ToFixed32(code));
            yield return new WaitForSeconds(0.5f);
            Game.ui.CloseAll();
            keypad.RequestEnterRpc(BuildingSystem.ToFixed32(code));
            yield return Stay(player, 5f);
            Check(pilot, keypad.isOpen && drift < 0.02f, $"teclado: abriu pelo código parado no caminho: {Moved}");
            Game.ui.CloseAll();
            yield return World(pilot, player);
            pilot.Note("fim rg80Portas");
            Finish(pilot);
        }

        static IEnumerator World(AutoPilot pilot, PlayerAgent player)
        {
            int tried = 0;
            foreach (PoiDoorway way in Game.pois.doorways)
            {
                if (tried >= 3) break;
                WorldDoor door = Game.pois.DoorAt(way.id);
                if (door == null || door.isBroken || door.isOpen || way.airtight || door.leafCount != 1) continue;
                Vector3 hinge = door.Pivot(0).position;
                Transform panel = door.Box(0).transform;
                Vector3 closed = panel.position - hinge;
                closed.y = 0f;
                Vector3 swept = Vector3.zero;
                var corners = new List<Vector3>();
                door.SwayCorners(corners);
                foreach (Vector3 corner in corners) swept += corner / corners.Count;
                swept.y = way.position.y + 0.15f;
                yield return Stand(player, swept, 0f);
                if ((player.transform.position - swept).magnitude > 0.35f) continue;
                tried++;
                door.Interact(player);
                yield return Stay(player, 4.5f);
                Check(pilot, door.isOpen && drift < 0.03f, $"porta do mundo {way.id}: parado no caminho da folha: {Moved}");
                bool reaches = InteractSight.ServerReaches(player, door);
                door.Interact(player);
                yield return Stay(player, 1.5f);
                if (!reaches) pilot.Note($"porta do mundo {way.id}: desse ponto o anfitrião não aceita o alcance, então ela fica aberta");
                Check(pilot, door.isOpen != reaches && drift < 0.03f, $"porta do mundo {way.id}: fechando com alguém no caminho: {Moved}");
            }
            Check(pilot, tried > 0, tried + " portas do mundo testadas");
        }

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            origin = Flat(pilot);
            player.motor.Teleport(origin + new Vector3(-4f, 1f, -4f), 0f);
            yield return new WaitForSeconds(1.5f);
            Door door = Gate(player, "metal", 0f);
            yield return new WaitForSeconds(1f);
            if (!player.cameraRig.isThirdPerson) player.cameraRig.SetThirdPerson(true);
            Vector3 at = door.transform.position;
            yield return Stand(player, at + new Vector3(0.05f, 0.1f, -0.6f), 0f);
            Vector3 eye = at + new Vector3(-3.4f, 2.3f, -3.4f);
            Vector3 look = at + new Vector3(0f, 1f, -0.2f);
            Time.captureDeltaTime = 1f / 30f;
            pilot.DroneShot("porta_00", eye, look, 50f, 300f);
            door.Interact(player);
            for (int i = 1; i <= 44; i++)
            {
                if (i > 20)
                {
                    player.motor.Face(0f, 0f);
                    GameInput.simulatedMove = new Vector2(0f, 1f);
                }
                yield return null;
                if (i % 4 == 0) pilot.DroneShot("porta_" + i.ToString("00"), eye, look, 50f, 300f);
            }
            GameInput.simulatedMove = Vector2.zero;
            Time.captureDeltaTime = 0f;
            yield return new WaitForSeconds(2f);
            player.cameraRig.SetThirdPerson(false);
            foreach (StructurePiece piece in Game.building.structures.ToArray()) piece.ServerDestroy(false);
            yield return new WaitForSeconds(2f);
            Finish(pilot);
        }

        static PlayerAgent Other(PlayerAgent player) => Game.players.FirstOrDefault(found => found != null && found != player && found.IsSpawned);

        static Door Find(BuildTier tier) => Game.building.structures.Where(piece => piece != null && piece.isAlive && piece.door != null && piece.tier == tier).Select(piece => piece.door).FirstOrDefault();

        static IEnumerator DoorsHost(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            origin = Flat(pilot);
            player.motor.Teleport(origin + new Vector3(-4f, 1f, -4f), 0f);
            yield return new WaitForSeconds(1.5f);
            Door plain = Gate(player, "madeira", 0f);
            Door padlock = Gate(player, "metal", 6f);
            Door keypad = Gate(player, "pedra", 12f);
            yield return Stand(player, keypad.transform.position + new Vector3(0f, 0.1f, -1.5f), 0f);
            keypad.ServerInstallLock(DoorLockKind.Keypad, player);
            yield return new WaitForSeconds(0.5f);
            keypad.RequestCodeRpc(BuildingSystem.ToFixed32(code));
            yield return new WaitForSeconds(0.5f);
            Game.ui.CloseAll();
            yield return Stand(player, origin + new Vector3(-4f, 0.4f, -4f), 0f);
            float limit = Time.time + 90f;
            while (Other(player) == null && Time.time < limit) yield return null;
            PlayerAgent guest = Other(player);
            Check(pilot, guest != null, "visitante entrou");
            if (guest == null) yield break;
            while (!guest.isIdentified && Time.time < limit) yield return null;
            yield return new WaitForSeconds(1f);
            guest.vitals.godMode = true;
            padlock.ServerInstallLock(DoorLockKind.Padlock, guest);
            limit = Time.time + 150f;
            ushort mark = Game.items.IndexOf(flowMark);
            guest.inventory.ServerClear();
            Vector3 at = plain.transform.position;
            while (guest != null && !(keypad.isOpen && Vector3.Distance(guest.transform.position, at + new Vector3(0f, 0f, 1.4f)) < 0.6f) && Time.time < limit) yield return null;
            Check(pilot, guest != null && keypad.isOpen, "visitante terminou a parte dele");
            yield return new WaitForSeconds(1f);
            if (plain.isOpen)
            {
                plain.open.Value = false;
                yield return new WaitForSeconds(1.5f);
            }
            yield return Stand(player, at + new Vector3(0.05f, 0.1f, -0.5f), 0f);
            Physics.SyncTransforms();
            guest.inventory.ServerAdd(Game.items.Create(flowMark, 1));
            limit = Time.time + 15f;
            Vector3 from = player.transform.position;
            while (!plain.isOpen && Time.time < limit) yield return null;
            yield return Stay(player, 3f);
            Check(pilot, plain.isOpen && Vector3.Distance(from, player.transform.position) < 0.02f && drift < 0.02f, $"o visitante abriu e a folha passou pelo anfitrião: {Moved}");
            limit = Time.time + 15f;
            while (plain.isOpen && Time.time < limit) yield return null;
            yield return Stay(player, 2f);
            Check(pilot, !plain.isOpen && drift < 0.02f, $"o visitante fechou com o anfitrião no caminho: {Moved}");
            limit = Time.time + 60f;
            while (Other(player) != null && Time.time < limit) yield return null;
            pilot.Note("fim anfitrião");
            pilot.Leave();
        }

        static IEnumerator DoorsGuest(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            float limit = Time.time + 40f;
            while ((Find(BuildTier.Metal) == null || !Find(BuildTier.Metal).IsLockOwner(player)) && Time.time < limit) yield return null;
            Door plain = Find(BuildTier.Wood);
            Door padlock = Find(BuildTier.Metal);
            Door keypad = Find(BuildTier.Stone);
            Check(pilot, plain != null && padlock != null && keypad != null && padlock.IsLockOwner(player), "visitante recebeu as portas e é dono do cadeado");
            if (plain == null || padlock == null || keypad == null) yield break;
            yield return Prove(pilot, player, plain, "visitante, madeira sem tranca");
            yield return Prove(pilot, player, padlock, "visitante, cadeado dele");
            yield return Stand(player, keypad.transform.position + new Vector3(0.05f, 0.1f, -0.5f), 0f);
            keypad.RequestEnterRpc(BuildingSystem.ToFixed32(code));
            yield return Stay(player, 5f);
            Check(pilot, keypad.isOpen && drift < 0.02f, $"visitante, teclado: abriu pelo código parado no caminho por 5 s: {Moved}");
            Game.ui.CloseAll();
            yield return Stand(player, plain.transform.position + new Vector3(0f, 0.1f, 1.4f), 180f);
            ushort mark = Game.items.IndexOf(flowMark);
            limit = Time.time + 25f;
            while (player.inventory.model.Count(mark) == 0 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(0.5f);
            plain.Interact(player);
            yield return new WaitForSeconds(5f);
            plain.Interact(player);
            yield return new WaitForSeconds(4f);
            pilot.Note("fim visitante");
            pilot.Leave();
        }

        static IEnumerator Loot(AutoPilot pilot)
        {
            pilot.Once("timeout");
            string map = Game.world.map.id;
            string[] watched = { "c4", "radio_aereo", "toupeira", "canhao_orbital" };
            var share = new Dictionary<string, float[]>();
            foreach (string table in new[] { "crate_deadzone", "crate_core", "crate_secreto_azul", "crate_secreto_amarelo", "crate_secreto_vermelho" })
            {
                LootTable loot = Game.data.FindLoot(map + "_" + table);
                var stacks = new List<ItemStack>();
                var crates = new int[watched.Length];
                int guns = 0;
                for (int i = 0; i < 4000; i++)
                {
                    stacks.Clear();
                    loot.Roll(stacks, 0f);
                    for (int k = 0; k < watched.Length; k++) crates[k] += stacks.Any(stack => stack.definition.id == watched[k]) ? 1 : 0;
                    guns += stacks.Count(stack => stack.definition.weapon != null && stack.definition.weapon.isGun);
                }
                share[table] = crates.Select(count => count / 40f).ToArray();
                pilot.Note($"{map} {table}: " + string.Join(", ", watched.Select((id, k) => $"{id} {share[table][k]:0.0}%")) + $", {guns / 4000f:0.00} armas por cofre");
                yield return null;
            }
            float[] core = share["crate_core"];
            float[] blue = share["crate_secreto_azul"];
            float[] yellow = share["crate_secreto_amarelo"];
            float[] red = share["crate_secreto_vermelho"];
            Check(pilot, core[1] + core[2] + core[3] + share["crate_deadzone"][1] + share["crate_deadzone"][2] + share["crate_deadzone"][3] == 0f, "sem cartão não sai rádio, Toupeira nem orbital");
            Check(pilot, blue[1] + blue[2] + blue[3] == 0f && blue[0] > 38f, "azul: mais C4 e nenhum item de invasão grande");
            Check(pilot, yellow[3] == 0f && yellow[1] > 30f && yellow[2] > 18f && yellow[0] > 30f, "amarelo: C4, rádio e Toupeira, sem orbital");
            Check(pilot, red[3] > 35f && red[1] > 40f && red[2] > 30f, "vermelho: o único com orbital");
            Finish(pilot);
        }

        static IEnumerator Bag(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.3f);
            string[][] sets = { new string[0], new[] { "colete_tatico" }, new[] { "colete_tatico", "reliquia_caranguejo_colossal" }, Heaviest() };
            for (int i = 0; i < sets.Length; i++)
            {
                player.inventory.ServerClear();
                foreach (string id in sets[i]) player.inventory.model.equipment[(int)SlotOf(Game.items.Find(id))] = Game.items.Create(id, 1);
                player.stats.Recalculate(player.inventory.model);
                Game.ui.ShowTab(ScreenTab.Inventory);
                yield return new WaitForSeconds(0.8f);
                EquipmentView view = Object.FindAnyObjectByType<EquipmentView>();
                string shown = view != null ? view.armorText : "";
                float total = player.stats.Get(StatId.DamageReductionPercent);
                string wanted = Mathf.RoundToInt(player.vitals.shownArmor) + "%" + (total >= player.vitals.armorCap ? " máximo" : "");
                Check(pilot, shown == wanted, $"{string.Join("+", sets[i])}: soma {total:0.#}, barra {player.vitals.shownArmor:0.#}, inventário \"{shown}\"");
                if (view != null) pilot.Note(view.ArmorTip().Replace("\n", " | "));
                if (view != null) view.HoverArmor();
                yield return new WaitForSeconds(0.3f);
                pilot.Shot("mochila_" + i);
                yield return new WaitForSeconds(0.4f);
                Game.ui.CloseAll();
                yield return new WaitForSeconds(0.4f);
                pilot.Shot("barra_" + i);
                yield return new WaitForSeconds(0.3f);
            }
            Finish(pilot);
        }

        static string[] Heaviest()
        {
            var best = new Dictionary<EquipSlot, ItemDefinition>();
            foreach (ItemDefinition item in Game.items.items)
            {
                if (item == null || !item.isClothing) continue;
                EquipSlot slot = ItemRules.SlotFor(item.clothingSlot);
                if (!best.TryGetValue(slot, out ItemDefinition known) || item.armor > known.armor) best[slot] = item;
            }
            return best.Values.Select(item => item.id).Append("reliquia_caranguejo_colossal").ToArray();
        }

        static EquipSlot SlotOf(ItemDefinition item) => item.category == ItemCategory.Relic ? EquipSlot.Relic : ItemRules.SlotFor(item.clothingSlot);
    }
}
