using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot6BASE
    {
        const float cell = BuildingSystem.cellSize;
        const float half = BuildingSystem.halfCell;
        const float storey = BuildingSystem.storeyHeight;
        const string neighbour = "Vizinho";

        static AutoPilot pilot;
        static PlayerAgent player;
        static Vector3 site;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pilot = null;
            player = null;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("base6", (owner, agent, t) => Begin(owner, agent, t, Rules));
            AutoPilot.RegisterMode("base6Caves", (owner, agent, t) => Begin(owner, agent, t, Caves));
            AutoPilot.RegisterMode("base6Mp", (owner, agent, t) => { if (Game.isServer) Begin(owner, agent, t, Together); });
            AutoPilot.RegisterMode("bandeira76", (owner, agent, t) => Begin(owner, agent, t, Banner));
            AutoPilot.RegisterMode("base6Look", (owner, agent, t) => Begin(owner, agent, t, Look));
        }

        static void Begin(AutoPilot owner, PlayerAgent agent, float t, Func<IEnumerator> routine)
        {
            if (t < 1.5f || Game.world == null || !owner.Once("base6")) return;
            pilot = owner;
            player = agent;
            player.vitals.godMode = true;
            pilot.StartCoroutine(Guard(routine()));
        }

        static IEnumerator Guard(IEnumerator routine)
        {
            yield return routine;
            pilot.Note($"TOTAL BASE: {passed} OK, {failed} FALHA");
            pilot.Leave();
        }

        static void Check(string label, bool ok, string detail = null)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + label + (string.IsNullOrEmpty(detail) ? string.Empty : ": " + detail));
        }

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static BuildPiece Piece(string id) => Game.building.catalog.Find(id);

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static StructurePiece Spawn(string id, Vector3 position, float yaw, string owner = null, int level = 0)
        {
            var state = new StructureSave { pieceId = id, position = position, rotation = Quaternion.Euler(0f, yaw, 0f), ownerName = owner ?? player.displayName, level = level };
            StructurePiece piece = Game.building.ServerSpawn(Piece(id), state, true);
            Physics.SyncTransforms();
            return piece;
        }

        static void ClearAll()
        {
            foreach (StructurePiece piece in Game.building.structures.ToList())
            {
                if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            }
            foreach (DeathBag bag in DeathBag.all.ToList())
            {
                if (bag != null && bag.IsSpawned) bag.NetworkObject.Despawn(true);
            }
            foreach (WorldItem item in WorldItem.all.ToList())
            {
                if (item != null && item.IsSpawned) item.NetworkObject.Despawn(true);
            }
            Physics.SyncTransforms();
        }

        static void Supply(string id, int amount)
        {
            ushort item = Game.items.IndexOf(id);
            int have = player.inventory.ServerCount(item);
            if (have > 0) player.inventory.ServerConsume(item, have);
            if (amount > 0) player.inventory.ServerAdd(new ItemStack(item, amount));
        }

        static int Count(string id) => player.inventory.ServerCount(Game.items.IndexOf(id));

        static void Blast(Vector3 point, Vector3 normal)
        {
            var template = new DamageInfo(0f, point, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.World, DamageInfo.noClient, 0);
            DamageSystem.Explode(point + normal * 0.185f, 3.5f, 130f, 650f, template);
        }

        static IEnumerator Rules()
        {
            site = AutoPilot4G.TestSite() + Vector3.up * 0.4f;
            AutoPilot5ST.FreezeEnemies();
            player.ServerTeleport(site + new Vector3(0f, 0.6f, -14f), 0f);
            foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar" }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            yield return Wait(0.8f);
            pilot.EquipAll(player);
            yield return Wait(1f);
            Charges();
            yield return Wait(0.6f);
            yield return Raid("metal");
            yield return Raid("pedra");
            yield return Slam();
            yield return Molotov();
            yield return Safes();
            yield return Griefing();
            yield return Beds();
            yield return Upgrades();
            yield return Trees();
            yield return Flags();
        }

        static void Charges()
        {
            var plan = new (string id, int level, int least, int most)[] { ("parede_madeira", 0, 1, 1), ("parede_pedra", 0, 3, 3), ("parede_metal", 0, 6, 6), ("parede_metal", 1, 9, 9), ("parede_metal", 2, 11, 12), ("porta_metal", 0, 6, 6), ("piso_pedra", 0, 3, 3) };
            for (int i = 0; i < plan.Length; i++)
            {
                (string id, int level, int least, int most) = plan[i];
                foreach (float yaw in new[] { 0f, 37f })
                {
                    StructurePiece piece = Spawn(id, site + new Vector3(i * 9f - 27f, 0f, 30f), yaw, null, level);
                    float full = piece.fullHealth;
                    bool floor = piece.kind == PieceKind.Floor;
                    Vector3 normal = floor ? Vector3.up : piece.transform.forward;
                    float depth = floor ? 0f : piece.kind == PieceKind.Door ? 0.04f : 0.15f;
                    Vector3 point = floor ? piece.transform.position : piece.transform.position + Vector3.up * 1.2f + normal * depth;
                    int used = 0;
                    while (piece.isAlive && used < 30)
                    {
                        Blast(point, normal);
                        used++;
                    }
                    Check($"{id} nível {level + 1} girada {yaw:0}: C4 para quebrar", used >= least && used <= most, $"{used} (vida {full:0})");
                }
            }
        }

        static void Room(string tier, Vector3 center, string owner = null, int level = 0)
        {
            Spawn("fundacao_" + tier, center, 0f, owner, level);
            Spawn("parede_" + tier, center + new Vector3(0f, 0f, half), 0f, owner, level);
            Spawn("parede_" + tier, center + new Vector3(half, 0f, 0f), 90f, owner, level);
            Spawn("parede_" + tier, center + new Vector3(-half, 0f, 0f), 90f, owner, level);
            Spawn("batente_" + tier, center + new Vector3(0f, 0f, -half), 0f, owner, level);
            Spawn("porta_" + tier, center + new Vector3(0f, 0f, -half), 0f, owner, level);
            Spawn("piso_" + tier, center + new Vector3(0f, storey, 0f), 0f, owner, level);
        }

        static IEnumerator Raid(string tier)
        {
            ClearAll();
            yield return Wait(0.2f);
            Room(tier, site);
            StructurePiece wall = Game.building.structures.First(piece => piece.kind == PieceKind.Wall && piece.transform.position.z > site.z + 1f);
            var inside = new List<StructurePiece> { Spawn("cama", site + new Vector3(-0.6f, 0f, 0.2f), 0f), Spawn("caixa_madeira", site + new Vector3(0.6f, 0f, 0.9f), 0f), Spawn("caixa_metal", site + new Vector3(0.6f, 0f, -0.6f), 90f) };
            int used = 0;
            bool spared = true;
            string detail = string.Empty;
            while (wall.isAlive && used < 20)
            {
                Blast(wall.transform.position + new Vector3(0f, 1f, 0.15f), Vector3.forward);
                used++;
                foreach (StructurePiece piece in inside)
                {
                    if (piece.health.Value >= piece.fullHealth) continue;
                    spared = false;
                    detail += $" {piece.pieceId}={piece.health.Value:0}/{piece.fullHealth:0} no C4 {used};";
                }
            }
            Check($"base de {tier}: cama e baús intactos até a parede cair", spared && !wall.isAlive, $"{used} C4{detail}");
            yield return Wait(0.6f);
            Blast(site + new Vector3(0f, 0.3f, half + 0.4f), Vector3.zero);
            Check($"base de {tier}: sem a parede, a explosão entra", inside.Any(piece => !piece.isAlive || piece.health.Value < piece.fullHealth), string.Join(" ", inside.Select(piece => $"{piece.pieceId}={piece.health.Value:0}")));
            yield return Wait(0.6f);
        }

        static IEnumerator Slam()
        {
            ClearAll();
            yield return Wait(0.2f);
            Room("pedra", site);
            StructurePiece wall = Game.building.structures.First(piece => piece.kind == PieceKind.Wall && piece.transform.position.z > site.z + 1f);
            StructurePiece bed = Spawn("cama", site + new Vector3(0f, 0f, 0.3f), 0f);
            var director = Object.FindAnyObjectByType<BossDirector>();
            BossBase boss = director != null ? director.ServerSpawnDebug("lobo_alfa", Ground(site + new Vector3(0f, 0f, 70f))) : null;
            yield return Wait(0.5f);
            if (boss == null)
            {
                Check("chefe para o teste da pancada", false);
                yield break;
            }
            for (int i = 0; i < 3; i++) boss.ImpactWorld(site + new Vector3(0f, -0.3f, half + 1.4f), 5f, 1f);
            Check("pancada de chefe do lado de fora: a parede apanha, a cama não", bed.health.Value >= bed.fullHealth && wall.health.Value < wall.fullHealth, $"cama {bed.health.Value:0}/{bed.fullHealth:0}, parede {wall.health.Value:0}/{wall.fullHealth:0}");
            boss.NetworkObject.Despawn(true);
            yield return Wait(0.3f);
        }

        static IEnumerator Molotov()
        {
            ClearAll();
            yield return Wait(0.2f);
            Room("pedra", site);
            StructurePiece chest = Spawn("caixa_madeira", site + new Vector3(0f, 0f, 1f), 0f);
            StructurePiece outside = Spawn("caixa_madeira", Ground(site + new Vector3(1.4f, 0f, 3.4f)), 0f);
            ItemDefinition item = Game.items.Find("molotov");
            GameObject instance = Object.Instantiate(item.spawnPrefab, site + new Vector3(0f, 1.2f, half + 0.6f), Quaternion.identity);
            instance.GetComponent<Explosive>().Arm(item.weapon, Game.items.IndexOf("molotov"), DamageInfo.noClient, new Vector3(0f, -2f, -3f));
            instance.GetComponent<NetworkObject>().Spawn(true);
            yield return Wait(5.5f);
            Check("molotov do lado de fora não queima o baú dentro da pedra", Mathf.Approximately(chest.health.Value, chest.fullHealth), $"{chest.health.Value:0}/{chest.fullHealth:0}");
            Check("molotov queima a caixa que está exposta", !outside.isAlive || outside.health.Value < outside.fullHealth - 1f, $"{outside.health.Value:0}/{outside.fullHealth:0}");
            yield return Wait(3f);
        }

        static List<ItemStack> Dropped(Vector3 around, float reach, out int bags, out float height)
        {
            var stacks = new List<ItemStack>();
            bags = 0;
            height = 0f;
            foreach (DeathBag bag in DeathBag.all)
            {
                if (Vector3.Distance(bag.transform.position, around) > reach) continue;
                bags++;
                height = Mathf.Max(height, bag.transform.position.y - around.y);
                stacks.AddRange(bag.EnsureGrid().items.Select(entry => entry.stack));
            }
            foreach (WorldItem item in WorldItem.all)
            {
                if (Vector3.Distance(item.transform.position, around) > reach) continue;
                height = Mathf.Max(height, item.transform.position.y - around.y);
                stacks.Add(item.stack.Value);
            }
            return stacks;
        }

        static IEnumerator Safes()
        {
            foreach (string id in new[] { "cofre_reforcado", "cofre_metal", "caixa_madeira" })
            {
                ClearAll();
                yield return Wait(0.3f);
                Vector3 spot = site + new Vector3(0f, 0f, 6f);
                Spawn("fundacao_pedra", spot, 0f);
                float tall = Game.building.TemplateOf(Piece(id)).boundsSize.y;
                var stack = new List<StructurePiece>();
                for (int i = 0; i < 3; i++)
                {
                    StructurePiece safe = Spawn(id, spot + Vector3.up * (tall * i), 0f);
                    safe.storage.ServerAdd(new ItemStack(Game.items.IndexOf("metal"), 40 + i));
                    safe.storage.ServerAdd(new ItemStack(Game.items.IndexOf("bandagem"), 2));
                    stack.Add(safe);
                }
                yield return Wait(0.3f);
                stack[0].ServerDestroy(false);
                yield return Wait(1.6f);
                List<ItemStack> found = Dropped(spot, 3f, out int bags, out float height);
                int metal = found.Where(entry => entry.item == Game.items.IndexOf("metal")).Sum(entry => entry.amount);
                int safes = found.Where(entry => entry.item == Game.items.IndexOf(id)).Sum(entry => entry.amount);
                Check($"três {id} empilhados, o de baixo quebra", metal == 123 && safes == 2 && bags == 1 && height < 0.2f && stack.All(safe => safe == null || !safe.isAlive), $"metal {metal}/123, itens de volta {safes}/2, mochilas {bags}, altura {height:0.00} m");
                var world = new WorldSave();
                DeathBag.CaptureAll(world);
                string json = JsonUtility.ToJson(world);
                ClearAll();
                yield return Wait(0.3f);
                DeathBag.RestoreAll(JsonUtility.FromJson<WorldSave>(json));
                yield return Wait(0.3f);
                found = Dropped(spot, 3f, out bags, out height);
                metal = found.Where(entry => entry.item == Game.items.IndexOf("metal")).Sum(entry => entry.amount);
                Check($"a mochila com {id} volta ao recarregar o mundo", metal == 123 && bags == 1 && height < 0.2f && found.Where(entry => entry.item == Game.items.IndexOf(id)).Sum(entry => entry.amount) == 2, $"metal {metal}/123, mochilas {bags}, altura {height:0.00} m");
            }
            ClearAll();
            yield return Wait(0.3f);
            Room("madeira", site);
            StructurePiece bed = Spawn("cama", site + new Vector3(0f, storey, 0f), 0f);
            StructurePiece box = Spawn("cofre_metal", site + new Vector3(0.9f, storey, 1f), 0f);
            box.storage.ServerAdd(new ItemStack(Game.items.IndexOf("metal"), 7));
            yield return Wait(0.2f);
            Game.building.structures.First(piece => piece.kind == PieceKind.Floor).ServerDestroy(false);
            yield return Wait(1.4f);
            List<ItemStack> fallen = Dropped(site, 3f, out _, out float top);
            bool complete = fallen.Any(entry => entry.item == Game.items.IndexOf("cama")) && fallen.Any(entry => entry.item == Game.items.IndexOf("cofre_metal")) && fallen.Any(entry => entry.item == Game.items.IndexOf("metal") && entry.amount == 7);
            Spawn("piso_madeira", site + new Vector3(0f, storey, 0f), 0f);
            DeathBag.ServerSpawn(site + new Vector3(0.4f, storey, 0.4f), new List<ItemStack> { new ItemStack(Game.items.IndexOf("pedra"), 9) }, neighbour);
            WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf("bandagem"), 3), site + new Vector3(-0.8f, storey, -0.5f));
            yield return Wait(0.4f);
            Dropped(site, 6f, out _, out float before);
            Game.building.structures.First(piece => piece.kind == PieceKind.Floor).ServerDestroy(false);
            yield return Wait(1.4f);
            List<ItemStack> loose = Dropped(site, 4f, out _, out float after);
            Check("mochila e item que estavam em cima do piso caem junto", before > 3f && after < 0.3f && loose.Any(entry => entry.item == Game.items.IndexOf("pedra") && entry.amount == 9) && loose.Any(entry => entry.item == Game.items.IndexOf("bandagem")), $"altura {before:0.00} -> {after:0.00} m");
            Check("o piso quebra: cama, cofre e conteúdo caem no andar de baixo", complete && top < 0.3f && !bed.isAlive, string.Join(" ", fallen.Select(entry => entry.definition.id + "x" + entry.amount)) + $" altura {top:0.00}");
        }

        static bool Allowed(string id, Vector3 position, float yaw, out string reason)
        {
            player.ServerTeleport(position + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0.1f, -3.4f), yaw);
            Physics.SyncTransforms();
            return Game.building.ValidatePlacement(Piece(id), position, Quaternion.Euler(0f, yaw, 0f), player, false, out reason);
        }

        static IEnumerator Griefing()
        {
            ClearAll();
            yield return Wait(0.3f);
            Game.world.pvp.Value = true;
            Spawn("fundacao_pedra", site, 0f, neighbour);
            Spawn("batente_pedra", site + new Vector3(0f, 0f, -half), 0f, neighbour);
            yield return Wait(0.2f);
            bool door = Allowed("porta_metal", site + new Vector3(0f, 0f, -half), 0f, out string doorReason);
            bool wall = Allowed("parede_madeira", site + new Vector3(half, 0f, 0f), 270f, out string wallReason);
            Check("PvP: ponho porta e parede na base do vizinho", door && wall, doorReason + " / " + wallReason);
            StructurePiece flag = Spawn("bandeira", site + new Vector3(0f, 0f, 0.8f), 0f, neighbour);
            yield return Wait(0.2f);
            door = Allowed("porta_metal", site + new Vector3(0f, 0f, -half), 0f, out doorReason);
            wall = Allowed("parede_madeira", site + new Vector3(half, 0f, 0f), 270f, out wallReason);
            Check("dentro do território dele: porta no batente vazio pode, parede não", door && !wall, doorReason + " / " + wallReason);
            StructurePiece mine = Spawn("porta_metal", site + new Vector3(0f, 0f, -half), 0f);
            yield return Wait(0.2f);
            Check("a porta que pus é minha e o vizinho não abre", BuildingSystem.SameName(mine.ownerDisplayName, player.displayName) && mine.door.IsAllowed(player));
            mine.ServerDestroy(false);
            flag.ServerDestroy(false);
            yield return Wait(0.6f);
            Game.world.pvp.Value = false;
            yield return Wait(0.2f);
            door = Allowed("porta_metal", site + new Vector3(0f, 0f, -half), 0f, out doorReason);
            wall = Allowed("parede_madeira", site + new Vector3(half, 0f, 0f), 270f, out wallReason);
            Check("sem PvP continua proibido mexer na base dos outros", !door && !wall, doorReason + " / " + wallReason);
            Game.world.pvp.Value = true;
        }

        static IEnumerator Beds()
        {
            ClearAll();
            yield return Wait(0.3f);
            bool coop = Game.world.coop.Value;
            Game.world.coop.Value = true;
            StructurePiece bed = Spawn("cama", site, 0f, neighbour);
            player.ServerTeleport(site + new Vector3(1.6f, 0.1f, 0f), 270f);
            yield return Wait(0.4f);
            bool can = bed.bed.CanInteract(player);
            string prompt = bed.bed.GetPrompt(player);
            bed.bed.SendMessage("AssignRpc", default(RpcParams), SendMessageOptions.DontRequireReceiver);
            yield return Wait(0.3f);
            Check("co-op: a cama do vizinho continua dele", !can && bed.bed.assignedName == neighbour, prompt);
            bed.bed.ServerSetAssigned("");
            yield return Wait(0.2f);
            Check("cama sem dono pode ser reivindicada", bed.bed.CanInteract(player), bed.bed.GetPrompt(player));
            Game.world.coop.Value = coop;
        }

        static IEnumerator Upgrades()
        {
            ClearAll();
            yield return Wait(0.3f);
            Supply("martelo", 1);
            yield return Wait(0.2f);
            for (byte slot = 1; slot <= 5 && (player.weapon.heldItem == null || player.weapon.heldItem.id != "martelo"); slot++)
            {
                player.inventory.RequestSelectRpc(slot);
                yield return Wait(0.25f);
            }
            Check("martelo na mão", player.weapon.heldItem != null && player.weapon.heldItem.id == "martelo");
            var totals = new (string id, int total)[] { ("parede_metal", 200), ("porta_metal", 150), ("fundacao_metal", 240), ("escada_metal", 220), ("piso_metal", 200) };
            foreach ((string id, int total) in totals)
            {
                Vector3 spot = site + Vector3.up * 0.2f;
                player.ServerTeleport(spot + new Vector3(0f, 0.1f, -3.2f), 0f);
                StructurePiece piece = Spawn(id, spot, 0f);
                yield return Wait(0.2f);
                Supply("metal", 400);
                int spent = Piece(id).cost[0].amount;
                piece.health.Value = piece.fullHealth * 0.5f;
                bool first = Game.building.ServerUpgrade(piece, player, out string firstReason);
                float middle = piece.health.Value;
                bool second = Game.building.ServerUpgrade(piece, player, out string secondReason);
                bool third = Game.building.ServerUpgrade(piece, player, out string thirdReason);
                spent += 400 - Count("metal");
                Check($"{id} até o nível 3 custa {total} no total", first && second && !third && spent == total && Mathf.Abs(middle - 2625f) < 1f && Mathf.Abs(piece.health.Value - 3500f) < 1f, $"gastou {spent}, metade da vida {middle:0} e {piece.health.Value:0} de {piece.fullHealth:0} ({firstReason}{secondReason}) terceira: {thirdReason}");
                piece.health.Value = piece.fullHealth;
                Supply("metal", 0);
                Game.building.ServerDemolish(piece, player, out string demolished);
                Check($"{id} demolida devolve metade", Mathf.Abs(Count("metal") - total / 2) <= 2, $"{Count("metal")} {demolished}");
                yield return Wait(0.6f);
            }
            StructurePiece stone = Spawn("parede_pedra", site, 0f);
            StructurePiece foreign = Spawn("parede_metal", site + new Vector3(3f, 0f, 0f), 0f, neighbour);
            Supply("metal", 400);
            yield return Wait(0.2f);
            bool wrongTier = Game.building.ServerUpgrade(stone, player, out string stoneReason);
            bool wrongOwner = Game.building.ServerUpgrade(foreign, player, out string foreignReason);
            Check("pedra e parede alheia não sobem de nível", !wrongTier && !wrongOwner && Count("metal") == 400, stoneReason + " / " + foreignReason);
            ClearAll();
            yield return Wait(0.2f);
            StructurePiece kept = Spawn("parede_metal", site, 0f, null, 2);
            kept.health.Value = 3500f;
            var world = new WorldSave { structures = Game.building.CaptureStructures() };
            world.structures.Add(new StructureSave { pieceId = "parede_madeira", position = site + new Vector3(6f, 0f, 0f), health = 400f, ownerName = neighbour });
            world.structures.Add(new StructureSave { pieceId = "parede_metal", position = site + new Vector3(9f, 0f, 0f), health = 1250f, ownerName = neighbour });
            world.structures.Add(new StructureSave { pieceId = "cofre_metal", position = site + new Vector3(12f, 0f, 0f), health = 3200f, ownerName = neighbour });
            string json = JsonUtility.ToJson(world).Replace("\"healthMax\":0.0", "\"semCampo\":0.0");
            ClearAll();
            yield return Wait(0.2f);
            Game.building.RestoreStructures(JsonUtility.FromJson<WorldSave>(json).structures);
            yield return Wait(0.2f);
            List<StructurePiece> back = Game.building.structures.OrderBy(piece => piece.transform.position.x).ToList();
            string state = string.Join("  ", back.Select(piece => $"{piece.pieceId} nv{piece.level.Value + 1} {piece.health.Value:0}/{piece.fullHealth:0}"));
            bool right = back.Count == 4 && back[0].level.Value == 2 && Mathf.Abs(back[0].health01 - 0.5f) < 0.01f && back[1].health01 > 0.999f && Mathf.Abs(back[2].health01 - 0.5f) < 0.01f && back[3].health01 > 0.999f;
            Check("save guarda o nível e a base antiga entra na mesma proporção de vida", right, state);
        }

        static ResourceNode Trunk(Vector3 around, HashSet<int> skip)
        {
            ResourceNode best = null;
            float distance = float.MaxValue;
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node == null || node.kind != ResourceKind.Wood || node.isDepleted || skip.Contains(node.nodeId) || Game.pois.IsSafeZone(node.transform.position)) continue;
                float away = (node.transform.position - around).sqrMagnitude;
                if (away >= distance || Vector3.Angle(Vector3.up, Slope(node.transform.position)) > 9f) continue;
                distance = away;
                best = node;
            }
            return best;
        }

        static Vector3 Slope(Vector3 at)
        {
            float x = Game.terrain.GetHeight(at.x + 1.5f, at.z) - Game.terrain.GetHeight(at.x - 1.5f, at.z);
            float z = Game.terrain.GetHeight(at.x, at.z + 1.5f) - Game.terrain.GetHeight(at.x, at.z - 1.5f);
            return new Vector3(-x, 3f, -z).normalized;
        }

        static IEnumerator Trees()
        {
            ClearAll();
            yield return Wait(0.2f);
            var used = new HashSet<int>();
            ResourceNode tree = Trunk(site, used);
            used.Add(tree.nodeId);
            foreach (ResourceNode near in Game.terrain.resourceNodes)
            {
                if (near != null && (near.transform.position - tree.transform.position).sqrMagnitude < 200f) used.Add(near.nodeId);
            }
            ResourceNode chopped = Trunk(site, used);
            var results = new List<string>();
            Vector3 center = Vector3.zero;
            foreach (ResourceNode node in new[] { tree, chopped })
            {
                Vector3 foot = node.transform.position;
                player.ServerTeleport(foot + new Vector3(0f, 0.6f, -3.6f), 0f);
                yield return Wait(0.3f);
                foreach (string id in new[] { "madeira", "pedra", "metal" }) Supply(id, 200);
                Vector3 aim = foot + new Vector3(0f, 0.05f, 0f);
                bool snapped = Game.building.TrySnap(Piece("fundacao_madeira"), new Ray(aim + new Vector3(0f, 1.5f, -0.9f), new Vector3(0f, -1.5f, 0.45f)), 0f, out center, out Quaternion turn);
                center = new Vector3(foot.x, center.y, foot.z);
                bool placed = Game.building.ServerBuild(Piece("fundacao_madeira"), center, turn, player, out string reason);
                results.Add($"fundação {snapped}/{placed} {reason}");
                for (int side = 0; side < 4; side++)
                {
                    Quaternion yaw = turn * Quaternion.Euler(0f, side * 90f, 0f);
                    bool wall = Game.building.ServerBuild(Piece("parede_madeira"), center + yaw * new Vector3(0f, 0f, half), yaw, player, out reason);
                    results.Add($"parede {wall} {reason}");
                }
                bool roof = Game.building.ServerBuild(Piece("piso_madeira"), center + Vector3.up * storey, turn, player, out reason);
                results.Add($"teto {roof} {reason}");
            }
            Check("construo com a árvore dentro", results.All(line => line.Contains("True")) && !tree.isDepleted, string.Join("; ", results.Where(line => line.Contains("False"))));
            pilot.DroneShot("arvore_dentro", tree.transform.position + new Vector3(-7f, 5f, -8f), tree.transform.position + Vector3.up * 1.5f, 55f, 400f);
            Game.resources.ServerFell(chopped.nodeId, Vector3.forward);
            yield return Wait(0.5f);
            string json = JsonUtility.ToJson(new WorldSave { structures = Game.building.CaptureStructures() });
            ClearAll();
            Game.resources.depletedNodes.Clear();
            yield return Wait(0.5f);
            bool grown = !chopped.isDepleted && !tree.isDepleted;
            Game.building.RestoreStructures(JsonUtility.FromJson<WorldSave>(json).structures);
            yield return Wait(0.6f);
            Check("ao recarregar, a árvore guardada fica e a cortada não volta", grown && !tree.isDepleted && chopped.isDepleted, $"guardada em pé={!tree.isDepleted} cortada em pé={!chopped.isDepleted}");
        }

        static IEnumerator Flags()
        {
            ClearAll();
            yield return Wait(0.3f);
            Room("madeira", site);
            player.ServerTeleport(site + new Vector3(0f, 0.1f, -0.9f), 0f);
            Supply("bandeira", 1);
            yield return Wait(0.3f);
            bool fits = Game.building.ValidatePlacement(Piece("bandeira"), site + new Vector3(-0.3f, 0f, 0.6f), Quaternion.identity, player, false, out string reason);
            Check("a bandeira cabe dentro da base com teto", fits, reason);
            StructurePiece flag = Spawn("bandeira", site + new Vector3(-0.3f, 0f, 0.6f), 0f, neighbour);
            yield return Wait(0.3f);
            bool inside = Game.building.CanBuildAt(site + new Vector3(31f, 40f, 0f), player);
            bool outside = Game.building.CanBuildAt(site + new Vector3(33f, 0f, 0f), player);
            Check("território de 32 m barra quem é de fora", !inside && outside && Game.building.ClaimAt(site) == flag.flag, flag.flag.GetPrompt(player));
            flag.ServerDestroy(false);
            yield return Wait(0.6f);
            Spawn("parede_madeira", site + new Vector3(0f, storey, half), 0f, neighbour);
            fits = Game.building.ValidatePlacement(Piece("bandeira"), site + new Vector3(-0.3f, 0f, 0.6f), Quaternion.identity, player, false, out reason);
            Check("uma parede de griefer não impede a minha bandeira", fits, reason);
        }
    }
}
