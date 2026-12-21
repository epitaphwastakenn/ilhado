using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot5STStorage
    {
        static readonly string[] ids = { "caixa_madeira", "caixa_metal", "armario_madeira", "armario_metal", "cofre_metal", "cofre_reforcado" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("stStorage", (pilot, player, t) => AutoPilot5ST.Begin(pilot, t, () => Storage(pilot, player, false)));
            AutoPilot.RegisterMode("stStorageKeep", (pilot, player, t) => AutoPilot5ST.Begin(pilot, t, () => Storage(pilot, player, true)));
            AutoPilot.RegisterMode("stStorageSaved", (pilot, player, t) => AutoPilot5ST.Begin(pilot, t, () => Saved(pilot)));
            AutoPilot.RegisterMode("stMp", (pilot, player, t) => AutoPilot5ST.Begin(pilot, t, () => Together(pilot, player)));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BootGuest()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int role = System.Array.IndexOf(args, "-autopilot");
            if (role < 0 || role + 1 >= args.Length || args[role + 1] != "client" || System.Array.IndexOf(args, "-stMp") < 0) return;
            var holder = new GameObject("[ArmazemConvidado]");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<Guest>();
        }

        [DefaultExecutionOrder(1000)]
        sealed class Guest : MonoBehaviour
        {
            float clock;
            float next = 1f;
            bool counted;
            string last = string.Empty;
            ContainerBase aimed;

            void Update()
            {
                PlayerAgent player = Game.localPlayer;
                if (player == null || !Game.worldReady) return;
                GameInput.simulatedMove = Vector2.zero;
                AutoPilot pilot = FindAnyObjectByType<AutoPilot>();
                clock += Time.unscaledDeltaTime;
                if (clock < next || pilot == null) return;
                next = clock + 0.4f;
                if (!counted)
                {
                    LootCrate[] crates = FindObjectsByType<LootCrate>();
                    if (crates.Length == 0) return;
                    counted = true;
                    pilot.Note($"chegou depois: caixas={crates.Length} abertas={crates.Count(crate => crate.opened.Value && crate.visual.isOpen && crate.visual.openness > 0.99f)} esvaziadas={crates.Count(crate => crate.emptied.Value && !crate.visual.isFilled)} modelos={crates.Select(crate => crate.style).Distinct().Count()}");
                }
                ContainerBase nearest = null;
                foreach (ContainerBase box in FindObjectsByType<ContainerBase>())
                {
                    if (box.IsSpawned && Vector3.Distance(box.transform.position, player.transform.position) < 3.2f && (nearest == null || Vector3.Distance(box.transform.position, player.transform.position) < Vector3.Distance(nearest.transform.position, player.transform.position))) nearest = box;
                }
                if (nearest == null) return;
                if (!nearest.isOpenLocally) Game.ui.CloseAll();
                AutoPilot5ST.Aim(player, nearest.transform.TransformPoint(nearest.sightBox.center));
                if (nearest != aimed)
                {
                    aimed = nearest;
                    return;
                }
                if (!nearest.isOpenLocally) nearest.RequestOpenRpc();
                string state = $"{nearest.displayTitle}: aviso={ReferenceEquals(player.interactor.current, nearest)} \"{player.interactor.currentPrompt}\" aberta={nearest.isOpenLocally} porta={nearest.visual != null && nearest.visual.isOpen} grade={nearest.width}x{nearest.height} itens={nearest.grid.items.Count}";
                if (state == last) return;
                last = state;
                pilot.Note(state);
            }
        }

        static BuildPiece Piece(string id) => Game.data.buildCatalog.Find(id);

        static ItemStack Stack(string id, int amount, int data = 0) => new ItemStack(Game.items.IndexOf(id), amount, data);

        static StructurePiece Spawn(string id, Vector3 position, float yaw, string owner)
        {
            var state = new StructureSave { pieceId = id, position = position, rotation = Quaternion.Euler(0f, yaw, 0f), health = Piece(id).maxHealth, ownerName = owner };
            StructurePiece piece = Game.building.ServerSpawn(Piece(id), state, true);
            Physics.SyncTransforms();
            return piece;
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static void Check(AutoPilot pilot, string label, bool ok, string detail = null) => AutoPilot5ST.Check(pilot, label, ok, detail);

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static bool Craft(PlayerAgent player, string id)
        {
            int index = Game.data.crafting.IndexOf(id);
            if (index < 0) return false;
            CraftingRecipe recipe = Game.data.crafting.Get(index);
            player.inventory.ServerClear();
            player.inventory.ServerAdd(Stack("mochila_militar", 1));
            if (player.inventory.model.TryFind(Game.items.IndexOf("mochila_militar"), out ItemLocation pack, out _)) player.inventory.RequestMoveRpc(pack, ItemLocation.AtEquip(EquipSlot.Backpack), 0);
            foreach (Ingredient ingredient in recipe.ingredients) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(ingredient.item), ingredient.amount));
            player.inventory.RequestCraftRpc((ushort)index, 1);
            return player.inventory.model.Count(Game.items.IndexOf(id)) == 1;
        }

        static string Describe(ContainerBase box)
        {
            var text = new StringBuilder();
            foreach (GridItem item in box.EnsureGrid().items.OrderBy(item => item.y * 100 + item.x)) text.Append(item.stack.definition.id).Append('x').Append(item.stack.amount).Append('/').Append(item.stack.data).Append('@').Append(item.x).Append(',').Append(item.y).Append(' ');
            return text.ToString().Trim();
        }

        static string Report()
        {
            var text = new StringBuilder();
            foreach (StructurePiece piece in Game.building.structures.Where(piece => piece.storage != null).OrderBy(piece => piece.pieceId)) text.Append(piece.pieceId).Append(' ').Append(piece.storage.width).Append('x').Append(piece.storage.height).Append(' ').Append(Mathf.RoundToInt(piece.health.Value)).Append(" [").Append(Describe(piece.storage)).AppendLine("]");
            return text.ToString();
        }

        static string SaveFile() => Path.Combine(Game.save.savesFolder, SaveSystem.FileStem(Game.save.currentWorldName) + "-armazem.txt");

        static IEnumerator Storage(AutoPilot pilot, PlayerAgent player, bool keep)
        {
            player.vitals.godMode = true;
            Vector3 site = Ground(AutoPilot4G.TestSite());
            player.ServerTeleport(site + Vector3.up * 0.1f, 0f);
            yield return Wait(1.5f);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            foreach (string station in new[] { "bancada", "bigorna" }) Spawn(station, Ground(site + new Vector3(station == "bancada" ? -2.2f : 2.2f, 0f, 1.2f)), 180f, player.displayName);
            yield return Wait(0.8f);
            var placed = new List<StructurePiece>();
            for (int i = 0; i < ids.Length; i++)
            {
                string id = ids[i];
                Check(pilot, "fabricar " + id, Craft(player, id));
                if (!player.inventory.model.TryFind(Game.items.IndexOf(id), out ItemLocation from, out _)) player.inventory.ServerAdd(Stack(id, 1));
                player.inventory.model.TryFind(Game.items.IndexOf(id), out from, out _);
                Vector3 spot = Ground(site + new Vector3(-5f + i * 2f, 0f, -3.2f));
                int before = Game.building.count;
                bool ok = Game.building.ServerPlaceItem(player, from, spot, Quaternion.identity, out string reason);
                StructurePiece piece = Game.building.count > before ? Game.building.structures[Game.building.count - 1] : null;
                Check(pilot, "colocar " + id, ok && piece != null && piece.pieceId == id && player.inventory.model.Count(Game.items.IndexOf(id)) == 0, reason);
                if (piece != null) placed.Add(piece);
                Physics.SyncTransforms();
            }
            yield return Wait(0.6f);
            foreach (StructurePiece piece in placed) pilot.Note($"{piece.pieceId}: espaços={piece.storage.width * piece.storage.height} vida={piece.maxHealth:0} C4 para quebrar={Mathf.CeilToInt(piece.maxHealth / 650f)}");
            for (int i = 0; i < placed.Count; i++)
            {
                StructurePiece piece = placed[i];
                StorageBox box = piece.storage;
                Vector3 front = Ground(piece.transform.position + piece.transform.forward * 1.7f);
                player.ServerTeleport(front + Vector3.up * 0.05f, 180f);
                yield return Wait(0.6f);
                AutoPilot5ST.Aim(player, piece.center);
                yield return Wait(0.35f);
                bool prompt = ReferenceEquals(player.interactor.current, box) && player.interactor.canInteract;
                string text = player.interactor.currentPrompt;
                pilot.Shot("s" + i + "_mira_" + piece.pieceId);
                GameInput.SimulatePress(GameButton.Interact);
                yield return Wait(0.5f);
                bool viewer = box.IsViewer(player.OwnerClientId) && box.isOpenLocally;
                player.inventory.ServerClear();
                player.inventory.ServerAdd(Stack("fuzil_ak", 1, 17));
                player.inventory.ServerAdd(Stack("municao_762", 23 + i));
                player.inventory.ServerAdd(Stack("bandagem", 2));
                foreach (string item in new[] { "fuzil_ak", "municao_762", "bandagem" })
                {
                    if (player.inventory.model.TryFind(Game.items.IndexOf(item), out ItemLocation at, out _)) player.inventory.RequestMoveRpc(at, ItemLocation.AnyInContainer(box), 0);
                }
                yield return Wait(1.1f);
                bool moved = box.EnsureGrid().items.Count == 3 && player.inventory.model.Count(Game.items.IndexOf("fuzil_ak")) == 0;
                bool opened = box.inUse.Value && box.visual.isOpen && box.visual.openness > 0.99f && box.visual.contents.All(content => content.activeInHierarchy);
                Check(pilot, piece.pieceId + " mira, abre, anima e guarda itens", prompt && viewer && moved && opened, $"aviso={prompt} \"{text}\" aberto={viewer} porta={opened} guardou={moved} {Describe(box)}");
                Vector3 eye = piece.center + piece.transform.forward * (1.3f + piece.boundsSize.y * 0.6f) + piece.transform.right * 1.1f + Vector3.up * 0.5f;
                pilot.DroneShot("s" + i + "_aberto_" + piece.pieceId, eye, piece.center, 58f, 400f);
                pilot.Shot("s" + i + "_tela_" + piece.pieceId);
                Game.ui.CloseAll();
                yield return Wait(1.4f);
                Check(pilot, piece.pieceId + " fecha", !box.IsViewer(player.OwnerClientId) && !box.inUse.Value && box.visual.openness < 0.01f && box.visual.contents.All(content => !content.activeInHierarchy));
            }
            if (!keep) yield return Walls(pilot, player, placed[4]);
            File.WriteAllText(SaveFile(), Report());
            Game.save.SaveWorld();
            pilot.Note("SALVO\n" + Report());
            if (keep)
            {
                AutoPilot5ST.Finish(pilot);
                yield break;
            }
            yield return Owners(pilot, player, site);
            yield return Breaking(pilot, player, placed);
            AutoPilot5ST.Finish(pilot);
        }

        static IEnumerator Walls(AutoPilot pilot, PlayerAgent player, StructurePiece safe)
        {
            StorageBox box = safe.storage;
            Vector3 front = Ground(safe.transform.position + safe.transform.forward * 1.9f);
            player.ServerTeleport(front + Vector3.up * 0.05f, 180f);
            yield return Wait(0.5f);
            AutoPilot5ST.Aim(player, safe.center);
            yield return Wait(0.2f);
            box.RequestOpenRpc();
            yield return Wait(0.3f);
            bool before = box.IsViewer(player.OwnerClientId);
            Vector3 middle = safe.transform.position + safe.transform.forward * 0.95f;
            middle.y = Mathf.Min(front.y, safe.transform.position.y) - 0.1f;
            StructurePiece wall = Spawn("parede_metal", middle, 0f, player.displayName);
            yield return Wait(0.3f);
            bool grace = box.IsViewer(player.OwnerClientId);
            yield return Wait(1.1f);
            Check(pilot, "parede no meio fecha o cofre aberto", before && grace && !box.IsViewer(player.OwnerClientId) && !box.isOpenLocally, $"antes={before} 0,3 s={grace} depois={box.IsViewer(player.OwnerClientId)}");
            Game.ui.CloseAll();
            yield return Wait(0.2f);
            AutoPilot5ST.Aim(player, safe.center);
            yield return Wait(0.3f);
            box.RequestOpenRpc();
            player.inventory.ServerClear();
            player.inventory.ServerAdd(Stack("pedra", 5));
            player.inventory.model.TryFind(Game.items.IndexOf("pedra"), out ItemLocation at, out _);
            int items = box.EnsureGrid().items.Count;
            player.inventory.RequestMoveRpc(at, ItemLocation.AnyInContainer(box), 0);
            yield return Wait(0.2f);
            bool blind = !ReferenceEquals(player.interactor.current, box) && !box.IsViewer(player.OwnerClientId) && box.EnsureGrid().items.Count == items;
            Check(pilot, "através da parede: sem aviso, servidor não abre nem aceita itens", blind, $"mirando={player.interactor.currentPrompt}");
            wall.ServerDestroy(true);
            yield return Wait(1f);
            AutoPilot5ST.Aim(player, safe.center);
            yield return Wait(0.3f);
            Check(pilot, "sem a parede o cofre volta a aparecer", ReferenceEquals(player.interactor.current, box));
        }

        static IEnumerator Owners(AutoPilot pilot, PlayerAgent player, Vector3 site)
        {
            Vector3 spot = Ground(site + new Vector3(0f, 0f, -7f));
            foreach (string id in new[] { "armario_madeira", "cofre_reforcado" })
            {
                StructurePiece piece = Spawn(id, spot, 0f, "Vizinho");
                player.ServerTeleport(Ground(spot + Vector3.forward * 1.8f) + Vector3.up * 0.05f, 180f);
                yield return Wait(0.6f);
                AutoPilot5ST.Aim(player, piece.center);
                yield return Wait(0.3f);
                string prompt = player.interactor.currentPrompt;
                piece.storage.RequestOpenRpc();
                yield return Wait(0.2f);
                Check(pilot, id + " de outro jogador não abre", !piece.storage.CanAccess(player) && !piece.storage.IsViewer(player.OwnerClientId) && prompt != null && prompt.EndsWith("(trancado)"), prompt);
                Check(pilot, id + " de outro jogador não pode ser recolhido", !Game.building.ServerDemolish(piece, player, out string reason), reason);
                piece.ServerDestroy(false);
                yield return Wait(0.7f);
            }
        }

        static IEnumerator Breaking(AutoPilot pilot, PlayerAgent player, List<StructurePiece> placed)
        {
            foreach (StructurePiece piece in placed)
            {
                player.ServerTeleport(Ground(piece.transform.position + piece.transform.forward * 1.8f) + Vector3.up * 0.05f, 180f);
                yield return Wait(0.4f);
                bool refused = !Game.building.ServerDemolish(piece, player, out string reason);
                List<ItemStack> kept = piece.storage.ServerTakeAll();
                player.inventory.ServerClear();
                string id = piece.pieceId;
                if (id.StartsWith("cofre") || id.StartsWith("caixa"))
                {
                    foreach (ItemStack stack in kept) piece.storage.ServerAdd(stack);
                    piece.ApplyDamage(new DamageInfo(200f, piece.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, 99, 0));
                    float bullets = piece.maxHealth - piece.health.Value;
                    int charges = 0;
                    while (piece.isAlive && charges < 40)
                    {
                        piece.ApplyDamage(new DamageInfo(650f, piece.center, Vector3.forward, DamageSource.Explosion).WithAttacker(AttackerKind.Player, 99, 0));
                        charges++;
                    }
                    yield return Wait(0.8f);
                    DeathBag bag = DeathBag.all.FirstOrDefault(found => Vector3.Distance(found.transform.position, player.transform.position) < 5f && !found.EnsureGrid().isEmpty);
                    int count = bag != null ? bag.EnsureGrid().items.Count : 0;
                    Check(pilot, id + " quebrado larga tudo numa mochila", refused && count == kept.Count, $"{charges} C4, dano de bala={bullets:0}, itens={count}/{kept.Count}");
                    if (bag != null) bag.ServerTakeAll();
                    continue;
                }
                bool taken = Game.building.ServerDemolish(piece, player, out string failure);
                yield return Wait(0.7f);
                Check(pilot, id + " cheio não recolhe, vazio volta para a mochila", refused && taken && player.inventory.model.Count(Game.items.IndexOf(id)) == 1, reason + " / " + failure);
            }
        }

        static IEnumerator Saved(AutoPilot pilot)
        {
            yield return Wait(1.5f);
            string expected = File.Exists(SaveFile()) ? File.ReadAllText(SaveFile()) : "sem arquivo";
            string loaded = Report();
            Check(pilot, "armários e cofres iguais depois de carregar", loaded.Length > 0 && loaded == expected, "\n" + loaded);
            AutoPilot5ST.Finish(pilot);
        }

        static float Nearest(Vector3 position)
        {
            float best = 999f;
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) best = Mathf.Min(best, Vector3.Distance(enemy.transform.position, position));
            return best;
        }

        static IEnumerator Together(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            List<LootCrate> crates = Object.FindObjectsByType<LootCrate>().Where(crate => crate.IsSpawned).ToList();
            crates[0].ServerOpen(player);
            crates[1].ServerOpen(player);
            crates[1].ServerTakeAll();
            float limit = 90f;
            while (Game.players.Count < 2 && limit > 0f)
            {
                limit -= 0.5f;
                yield return Wait(0.5f);
            }
            yield return Wait(14f);
            PlayerAgent guest = Game.players.FirstOrDefault(other => other != player);
            Check(pilot, "cliente conectado", guest != null);
            if (guest == null)
            {
                AutoPilot5ST.Finish(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            Vector3 site = Ground(AutoPilot4G.TestSite());
            AutoPilot5ST.FreezeEnemies();
            StructurePiece safe = Spawn("cofre_metal", site, 0f, guest.displayName);
            safe.storage.ServerAdd(Stack("bandagem", 3));
            guest.ServerTeleport(Ground(site + Vector3.forward * 1.8f) + Vector3.up * 0.05f, 180f);
            yield return Wait(2.5f);
            Check(pilot, "cliente abre o próprio cofre", safe.storage.IsViewer(guest.OwnerClientId) && safe.storage.inUse.Value);
            Vector3 middle = site + Vector3.forward * 1f + Vector3.down * 0.15f;
            Vector3 before = guest.transform.position;
            StructurePiece wall = Spawn("parede_pedra", middle, 0f, player.displayName);
            yield return Wait(0.4f);
            pilot.Note($"convidado antes da parede={before:0.00} depois={guest.transform.position:0.00} planejado={site + Vector3.forward * 1.8f:0.00} inimigo mais perto={Nearest(guest.transform.position):0.0} m");
            yield return Wait(1.6f);
            Check(pilot, "parede no meio fecha para o cliente e ele não reabre", !safe.storage.IsViewer(guest.OwnerClientId) && !safe.storage.inUse.Value, AutoPilot5ST.Explain(guest, safe.storage));
            wall.ServerDestroy(true);
            yield return Wait(1.5f);
            Check(pilot, "sem a parede o cliente volta a abrir", safe.storage.IsViewer(guest.OwnerClientId));
            safe.ServerDestroy(false);
            yield return Wait(1f);
            StructurePiece foreign = Spawn("armario_metal", site, 0f, player.displayName);
            yield return Wait(1.5f);
            Check(pilot, "cliente não abre o armário do anfitrião", !foreign.storage.IsViewer(guest.OwnerClientId));
            foreign.ServerDestroy(false);
            yield return AutoPilot5ST.VisitCrates(pilot, guest, crates);
            AutoPilot5ST.Finish(pilot);
        }
    }
}
