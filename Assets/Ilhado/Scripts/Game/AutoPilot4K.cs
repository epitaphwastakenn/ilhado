using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4K
    {
        static readonly string[] stationIds = { "bancada", "bancada_armas", "bigorna", "fogueira" };
        static readonly string[] stationPrompts = { "bancada de trabalho", "bancada de armas", "bigorna", "fogueira" };
        static readonly Vector3[] stationOffsets = { new Vector3(-1.5f, 0f, 2.6f), new Vector3(1.5f, 0f, 2.6f), new Vector3(-2.7f, 0f, 0.4f), new Vector3(2.6f, 0f, 0.4f) };
        static readonly float[] stationYaws = { 180f, 180f, 90f, -90f };
        static readonly List<StructurePiece> stations = new List<StructurePiece>();
        static Vector3 site;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            stations.Clear();
            site = Vector3.zero;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("kCraft", (pilot, player, t) => Begin(pilot, t, () => RunCraft(pilot, player)));
            AutoPilot.RegisterMode("kBind", (pilot, player, t) => Begin(pilot, t, () => RunBind(pilot, player)));
            AutoPilot.RegisterMode("kLoad", (pilot, player, t) => Begin(pilot, t, () => RunLoad(pilot, player)));
            AutoPilot.RegisterMode("kNet", (pilot, player, t) => Begin(pilot, t, () => RunHost(pilot, player)));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-kNet") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var watcher = new GameObject("[Cliente K]");
            Object.DontDestroyOnLoad(watcher);
            watcher.AddComponent<ClientWatch>();
        }

        class ClientWatch : MonoBehaviour
        {
            bool started;

            void Update()
            {
                if (started || Game.localPlayer == null || !Game.worldReady || Game.isServer) return;
                started = true;
                StartCoroutine(RunClient(Object.FindAnyObjectByType<AutoPilot>(), Game.localPlayer));
            }
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1f && pilot.Once("kStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Summary(AutoPilot pilot, string label) => pilot.Note($"resultado {label}: {passed} OK, {failed} falhas");

        static ushort Id(string item) => Game.items.IndexOf(item);

        static int Count(PlayerAgent player, string item) => player.inventory.model.Count(Id(item));

        static void Give(PlayerAgent player, string item, int amount) => DebugCheats.Give(player, item, amount);

        static void Prepare(PlayerAgent player)
        {
            player.vitals.godMode = true;
            GameSettings.thirdPerson = false;
        }

        static bool FindSite(PlayerAgent player, out Vector3 found)
        {
            Vector3 origin = player.transform.position;
            for (int ring = 0; ring < 40; ring++)
            {
                for (int step = 0; step < 12; step++)
                {
                    float angle = step * Mathf.PI / 6f;
                    Vector3 spot = origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (ring * 4f);
                    if (!Flat(ref spot)) continue;
                    player.motor.Teleport(spot + Vector3.up * 0.1f, 0f);
                    Physics.SyncTransforms();
                    if (!StationsFit(player, spot)) continue;
                    found = spot;
                    return true;
                }
            }
            found = origin;
            return false;
        }

        static bool StationsFit(PlayerAgent player, Vector3 spot)
        {
            for (int i = 0; i < stationIds.Length; i++)
            {
                BuildPiece piece = Game.data.buildCatalog.Find(stationIds[i]);
                if (piece == null) return false;
                if (!Game.building.ValidatePlacement(piece, Ground(spot + stationOffsets[i]), Quaternion.Euler(0f, stationYaws[i], 0f), player, false, out string reason)) return false;
            }
            return true;
        }

        static bool Flat(ref Vector3 spot)
        {
            if (!Game.terrain.IsLand(spot.x, spot.z)) return false;
            spot = Ground(spot);
            for (int i = 0; i < 16; i++)
            {
                float angle = i * Mathf.PI / 4f;
                Vector3 around = spot + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (i < 8 ? 4f : 8f);
                if (Mathf.Abs(Game.terrain.GetHeight(around.x, around.z) - spot.y) > (i < 8 ? 0.45f : 1.4f)) return false;
            }
            return true;
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static StructurePiece Place(PlayerAgent player, int index, out string reason)
        {
            reason = "sem o item";
            if (!player.inventory.model.TryFind(Id(stationIds[index]), out ItemLocation from, out ItemStack stack)) return null;
            int before = Game.building.count;
            if (!Game.building.ServerPlaceItem(player, from, Ground(site + stationOffsets[index]), Quaternion.Euler(0f, stationYaws[index], 0f), out reason)) return null;
            StructurePiece piece = Game.building.count > before ? Game.building.structures[Game.building.count - 1] : null;
            if (piece != null) stations.Add(piece);
            Physics.SyncTransforms();
            return piece;
        }

        static void PlaceAll(PlayerAgent player)
        {
            for (int i = 0; i < stationIds.Length; i++)
            {
                Give(player, stationIds[i], 1);
                Place(player, i, out string reason);
            }
        }

        static int Craft(PlayerAgent player, string recipeId)
        {
            CraftingDatabase crafting = Game.data.crafting;
            int index = crafting.IndexOf(recipeId);
            if (index < 0) return -1;
            ushort result = Game.items.IndexOf(crafting.Get(index).result);
            int before = player.inventory.model.Count(result);
            player.inventory.RequestCraftRpc((ushort)index, 1);
            return player.inventory.model.Count(result) - before;
        }

        static void Stand(PlayerAgent player, Vector3 position, Vector3 target)
        {
            Vector3 look = target - position;
            player.motor.Teleport(Ground(position) + Vector3.up * 0.05f, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
            Physics.SyncTransforms();
        }

        static void LookDown(PlayerAgent player, float degrees) => player.motor.AddRecoil(player.motor.pitch - degrees, 0f);

        static void LookDownAt(PlayerAgent player, Vector3 target)
        {
            Vector3 to = target - player.eyePosition;
            LookDown(player, Mathf.Atan2(-to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg);
        }

        static IEnumerator RunCraft(AutoPilot pilot, PlayerAgent player)
        {
            Prepare(player);
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.5f);
            if (!FindSite(player, out site))
            {
                Check(pilot, false, "nenhum lugar plano para as estações (ou peças fora do catálogo)");
                pilot.Leave();
                yield break;
            }
            player.motor.Teleport(site + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(1f);
            yield return Bootstrap(pilot, player);
            yield return Matrix(pilot, player);
            yield return Reach(pilot, player);
            yield return Screens(pilot, player);
            Summary(pilot, "kCraft");
            pilot.Leave();
        }

        static void CraftAndPlace(AutoPilot pilot, PlayerAgent player, int index, string label)
        {
            Check(pilot, Craft(player, stationIds[index]) == 1, stationIds[index] + " " + label);
            StructurePiece piece = Place(player, index, out string reason);
            Check(pilot, piece != null, stationIds[index] + " colocada no chão: " + (piece != null ? piece.displayName : reason));
        }

        static IEnumerator Bootstrap(AutoPilot pilot, PlayerAgent player)
        {
            Give(player, "madeira", 100);
            Give(player, "pedra", 60);
            Check(pilot, Craft(player, "picareta_pedra") == 0, "picareta sem bancada: recusada");
            CraftAndPlace(pilot, player, 0, "feita à mão só com madeira e pedra");
            yield return null;
            Check(pilot, Craft(player, "picareta_pedra") == 1, "picareta de pedra feita na bancada, sem metal");
            Check(pilot, Craft(player, "bigorna") == 0, "bigorna sem metal: recusada");
            ResourceNode ore = NearestOre(player.transform.position);
            if (ore != null)
            {
                Stand(player, ore.transform.position + Vector3.back * 1.6f, ore.transform.position);
                WeaponDefinition pickaxe = Game.items.Find("picareta_pedra").weapon;
                int hits = 0;
                while (hits < 12 && Game.resources.ServerHit(ore.nodeId, pickaxe, player)) hits++;
                Check(pilot, Count(player, "metal") > 0, $"minério com a picareta: {hits} golpes, {Count(player, "metal")} metal");
            }
            int missing = 60 - Count(player, "metal");
            if (missing > 0) Give(player, "metal", missing);
            Give(player, "madeira", 100);
            Give(player, "pedra", 40);
            Stand(player, site, site + Vector3.forward);
            yield return null;
            Check(pilot, Craft(player, "martelo") == 0, "martelo sem bigorna: recusado");
            CraftAndPlace(pilot, player, 1, "feita na bancada");
            CraftAndPlace(pilot, player, 2, "feita na bancada");
            CraftAndPlace(pilot, player, 3, "feita à mão");
            yield return null;
            Check(pilot, Craft(player, "martelo") == 1, "martelo feito na bigorna");
        }

        static ResourceNode NearestOre(Vector3 from)
        {
            ResourceNode best = null;
            float bestDistance = float.MaxValue;
            foreach (ResourceNode node in Object.FindObjectsByType<ResourceNode>())
            {
                if (node.kind != ResourceKind.Metal || node.isDepleted) continue;
                float distance = (node.transform.position - from).sqrMagnitude;
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = node;
            }
            return best;
        }

        static void NoteBlockers(AutoPilot pilot, PlayerAgent player)
        {
            for (int i = 0; i < stations.Count; i++)
            {
                Vector3 target = stations[i].GetComponent<CraftingStation>().workPosition;
                bool hidden = Physics.Linecast(player.eyePosition, target, out RaycastHit hit, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore);
                pilot.Note($"  {stations[i].name}: distância={Vector3.Distance(player.eyePosition, target):0.00} no caminho={(hidden ? hit.collider.name + " de " + hit.transform.root.name : "nada")}");
            }
        }

        static IEnumerator Matrix(AutoPilot pilot, PlayerAgent player)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                bool near = pass == 1;
                Stand(player, near ? site : site + Vector3.back * 14f, site + Vector3.forward);
                yield return new WaitForSeconds(0.3f);
                int mask = CraftingStation.ReachableMask(player, 0f);
                Check(pilot, mask == (near ? 31 : 1), $"estações ao alcance {(near ? "perto" : "longe")}: máscara {mask}");
                if (near && mask != 31) NoteBlockers(pilot, player);
                TryEveryRecipe(pilot, player, near);
            }
            player.inventory.ServerClear();
        }

        static void TryEveryRecipe(AutoPilot pilot, PlayerAgent player, bool near)
        {
            CraftingDatabase crafting = Game.data.crafting;
            InventoryModel model = player.inventory.model;
            int made = 0;
            int refused = 0;
            var wrong = new StringBuilder();
            for (int i = 0; i < crafting.count; i++)
            {
                CraftingRecipe recipe = crafting.Get(i);
                player.inventory.ServerClear();
                int given = 0;
                foreach (Ingredient ingredient in recipe.ingredients)
                {
                    model.Add(new ItemStack(Game.items.IndexOf(ingredient.item), ingredient.amount), false);
                    given += ingredient.amount;
                }
                int gained = Craft(player, recipe.id);
                int left = 0;
                foreach (Ingredient ingredient in recipe.ingredients) left += model.Count(Game.items.IndexOf(ingredient.item));
                bool success = gained == recipe.amount && left == 0;
                bool refusal = gained == 0 && left == given;
                if (success) made++;
                if (refusal) refused++;
                bool expected = near || recipe.station == CraftingStationKind.Hand;
                if (expected ? !success : !refusal) wrong.Append(' ').Append(recipe.id);
            }
            Check(pilot, wrong.Length == 0, $"{crafting.count} receitas {(near ? "perto" : "longe")}: {made} feitas, {refused} recusadas, erradas:{(wrong.Length == 0 ? " nenhuma" : wrong.ToString())}");
        }

        static IEnumerator Reach(AutoPilot pilot, PlayerAgent player)
        {
            StructurePiece bench = stations[0];
            Vector3 middle = bench.transform.position;
            Vector3 front = bench.transform.forward;
            Stand(player, middle + front * 3.7f, middle);
            Check(pilot, CraftingStation.IsReachable(CraftingStationKind.Bench, player, 0f), "bancada a 3,7 m: ao alcance");
            Stand(player, middle - front * 3.7f, middle);
            Check(pilot, CraftingStation.IsReachable(CraftingStationKind.Bench, player, 0f), "bancada a 3,7 m por trás: ao alcance");
            Stand(player, middle - front * 5.2f, middle);
            Check(pilot, !CraftingStation.IsReachable(CraftingStationKind.Bench, player, CraftingStation.serverTolerance), "bancada a 5,2 m: fora de alcance até com a folga do servidor");
            BuildPiece wall = Game.data.buildCatalog.Find("parede_madeira");
            StructurePiece blocker = Game.building.ServerSpawnFor(wall, Ground(middle - front * 1.4f) - Vector3.up * 0.2f, bench.transform.rotation, player);
            Stand(player, middle - front * 2.9f, middle);
            Check(pilot, blocker != null && !CraftingStation.IsReachable(CraftingStationKind.Bench, player, CraftingStation.serverTolerance), "bancada atrás de uma parede: fora de alcance");
            if (blocker != null) blocker.ServerDestroy(false);
            yield return new WaitForSeconds(0.8f);
            Physics.SyncTransforms();
            Check(pilot, CraftingStation.IsReachable(CraftingStationKind.Bench, player, 0f), "parede destruída: volta ao alcance");
            yield return WildCampfire(pilot, player);
        }

        static IEnumerator WildCampfire(AutoPilot pilot, PlayerAgent player)
        {
            CraftingStation wild = null;
            foreach (CraftingStation station in Object.FindObjectsByType<CraftingStation>())
            {
                if (station.kind == CraftingStationKind.Campfire && station.GetComponent<StructurePiece>() == null) wild = station;
            }
            if (wild == null)
            {
                pilot.Note("nenhuma fogueira de acampamento neste mapa/semente");
                yield break;
            }
            Vector3 fire = wild.transform.position;
            player.motor.Teleport(new Vector3(fire.x + 1.8f, fire.y + 0.2f, fire.z), -90f);
            Physics.SyncTransforms();
            yield return new WaitForSeconds(0.4f);
            player.inventory.model.Add(new ItemStack(Id("carne_crua"), 1), false);
            Check(pilot, Craft(player, "carne_assada") == 1, "carne assada numa fogueira do mapa");
            LookDownAt(player, fire + Vector3.up * 0.25f);
            yield return new WaitForSeconds(0.6f);
            string prompt = player.interactor.currentPrompt;
            Check(pilot, prompt != null && prompt.Contains("Cozinhar"), "aviso na fogueira do mapa: " + prompt);
            pilot.Shot("k06_fogueira_do_mapa");
        }

        static IEnumerator Screens(AutoPilot pilot, PlayerAgent player)
        {
            Game.ui.CloseAll();
            player.inventory.ServerClear();
            Give(player, "mochila_militar", 1);
            Give(player, "madeira", 60);
            Give(player, "pedra", 30);
            Give(player, "metal", 12);
            Give(player, "polvora", 6);
            Give(player, "pano", 9);
            for (int i = 0; i < stations.Count; i++)
            {
                Transform piece = stations[i].transform;
                Vector3 center = stations[i].center;
                pilot.DroneShot($"k1{i}_{stationIds[i]}_a", center + piece.forward * 2.1f + piece.right * 1.1f + Vector3.up * 0.9f, center, 50f, 300f);
                pilot.DroneShot($"k1{i}_{stationIds[i]}_b", center + piece.forward * 1.7f - piece.right * 1.5f + Vector3.up * 0.5f, center, 50f, 300f);
            }
            pilot.DroneShot("k15_estacoes", site + new Vector3(0f, 3.4f, -4.5f), site + new Vector3(0f, 0.6f, 1.8f), 60f, 300f);
            for (int i = 0; i < stations.Count; i++)
            {
                Transform piece = stations[i].transform;
                Stand(player, piece.position + piece.forward * 1.9f, piece.position);
                LookDown(player, i < 2 ? 20f : 34f);
                yield return new WaitForSeconds(0.7f);
                string prompt = player.interactor.currentPrompt;
                Check(pilot, prompt != null && prompt.StartsWith("[E]") && prompt.Contains(stationPrompts[i]), $"aviso ao olhar: {prompt}");
                pilot.Shot($"k2{i}_{stationIds[i]}_primeira_pessoa");
                GameInput.SimulatePress(GameButton.Interact);
                yield return new WaitForSeconds(0.6f);
                Check(pilot, Game.ui.inventory.isOpen, $"interagir com {stationIds[i]} abre a fabricação");
                if (i == 0) yield return ClickCraft(pilot, player);
                pilot.Shot($"k3{i}_{stationIds[i]}_tela");
                Game.ui.CloseAll();
                yield return new WaitForSeconds(0.3f);
            }
            Stand(player, site, site + Vector3.forward);
            yield return new WaitForSeconds(0.4f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("k40_tudo_perto");
            Game.ui.CloseAll();
            Stand(player, site + Vector3.back * 14f, site);
            yield return new WaitForSeconds(0.4f);
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("k41_tudo_longe");
            Scroll(0.6f);
            yield return null;
            pilot.Shot("k42_tudo_longe_meio");
            Game.ui.CloseAll();
        }

        static IEnumerator ClickCraft(AutoPilot pilot, PlayerAgent player)
        {
            int before = Count(player, "picareta_pedra");
            Button button = null;
            foreach (Button candidate in Object.FindObjectsByType<Button>())
            {
                if (candidate.name != "Fabricar" || !candidate.isActiveAndEnabled || !candidate.interactable) continue;
                if (button == null || candidate.transform.position.y > button.transform.position.y) button = candidate;
            }
            if (button != null) button.onClick.Invoke();
            yield return new WaitForSeconds(0.4f);
            Check(pilot, button != null && Count(player, "picareta_pedra") == before + 1, $"botão Fabricar na bancada: picareta {before} para {Count(player, "picareta_pedra")} | \"{Notice()}\"");
        }

        static void Scroll(float position)
        {
            foreach (ScrollRect scroll in Object.FindObjectsByType<ScrollRect>())
            {
                if (scroll.name == "Receitas") scroll.verticalNormalizedPosition = position;
            }
        }

        static ItemView ViewOf(string item)
        {
            foreach (ItemView view in Object.FindObjectsByType<ItemView>())
            {
                if (view.isActiveAndEnabled && view.screen != null && view.stack.item == Id(item) && view.location.area == InventoryArea.Page) return view;
            }
            return null;
        }

        static PointerEventData Pointer(ItemView view, PointerEventData.InputButton button)
        {
            Vector3 center = view.rectTransform.TransformPoint(view.rectTransform.rect.center);
            Vector2 position = RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(view), center);
            return new PointerEventData(EventSystem.current) { button = button, position = position, clickCount = 1 };
        }

        static string Notice()
        {
            foreach (TextMeshProUGUI label in Object.FindObjectsByType<TextMeshProUGUI>())
            {
                if (label.name == "Aviso" && label.enabled) return label.text;
            }
            return "";
        }

        static bool MenuOpen()
        {
            ContextMenu menu = Object.FindAnyObjectByType<ContextMenu>();
            return menu != null && menu.isOpen;
        }

        static bool OnKey(PlayerAgent player, string item, int key)
        {
            InventoryModel model = player.inventory.model;
            if (key == 1) return model.Equipped(EquipSlot.Primary).item == Id(item);
            if (key == 2) return model.Equipped(EquipSlot.Secondary).item == Id(item);
            return model.hotbar[key - 1] == Id(item);
        }

        static IEnumerator RightClickBind(AutoPilot pilot, PlayerAgent player, string item, int key, bool accept)
        {
            ItemView view = ViewOf(item);
            if (view == null)
            {
                Check(pilot, false, item + " não aparece no inventário");
                yield break;
            }
            ExecuteEvents.Execute(view.gameObject, Pointer(view, PointerEventData.InputButton.Right), ExecuteEvents.pointerClickHandler);
            yield return null;
            yield return null;
            bool opened = MenuOpen();
            if (pilot.Once("menu" + item)) pilot.Shot("k5_menu_" + item);
            GameInput.SimulatePress(GameButton.Hotbar1 + (key - 1));
            yield return new WaitForSeconds(0.45f);
            bool bound = OnKey(player, item, key);
            Check(pilot, opened && !MenuOpen() && bound == accept, $"botão direito em {item} e tecla {key}: {(bound ? "vinculado" : "recusado")} | \"{Notice()}\"");
        }

        static IEnumerator HoverBind(AutoPilot pilot, PlayerAgent player, string item, int key, bool expected)
        {
            ItemView view = ViewOf(item);
            if (view == null)
            {
                Check(pilot, false, item + " não aparece no inventário");
                yield break;
            }
            ExecuteEvents.Execute(view.gameObject, Pointer(view, PointerEventData.InputButton.Left), ExecuteEvents.pointerEnterHandler);
            yield return null;
            GameInput.SimulatePress(GameButton.Hotbar1 + (key - 1));
            yield return new WaitForSeconds(0.45f);
            bool bound = OnKey(player, item, key);
            Check(pilot, bound == expected, $"mouse sobre {item} e tecla {key}: {(bound ? "vinculado" : "liberado")}");
            view = ViewOf(item);
            if (view != null) ExecuteEvents.Execute(view.gameObject, Pointer(view, PointerEventData.InputButton.Left), ExecuteEvents.pointerExitHandler);
        }

        static IEnumerator BindCases(AutoPilot pilot, PlayerAgent player)
        {
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.6f);
            yield return RightClickBind(pilot, player, "rifle_alavanca", 3, false);
            yield return RightClickBind(pilot, player, "rifle_alavanca", 2, false);
            yield return RightClickBind(pilot, player, "rifle_alavanca", 1, true);
            yield return RightClickBind(pilot, player, "revolver", 1, false);
            yield return RightClickBind(pilot, player, "revolver", 4, false);
            yield return RightClickBind(pilot, player, "revolver", 2, true);
            yield return RightClickBind(pilot, player, "bandagem", 1, false);
            yield return RightClickBind(pilot, player, "bandagem", 5, true);
            yield return RightClickBind(pilot, player, "bandagem", 7, true);
            Check(pilot, !OnKey(player, "bandagem", 5), "bandagem saiu da tecla 5 ao ir para a 7");
            yield return RightClickBind(pilot, player, "machado", 4, true);
            yield return RightClickBind(pilot, player, "granada", 6, true);
            yield return RightClickBind(pilot, player, "madeira", 5, false);
            yield return RightClickBind(pilot, player, "agua", 9, true);
            yield return HoverBind(pilot, player, "agua", 8, true);
            yield return HoverBind(pilot, player, "agua", 8, false);
            yield return HoverBind(pilot, player, "agua", 8, true);
            pilot.Shot("k60_atalhos_inventario");
        }

        static string Bar(PlayerAgent player)
        {
            var text = new StringBuilder();
            for (int key = 1; key <= InventoryModel.hotbarSize; key++)
            {
                ItemDefinition item = Game.items.Get(player.inventory.model.hotbar[key - 1]);
                text.Append(key).Append('=').Append(item != null ? item.id : "-").Append(' ');
            }
            return text.ToString();
        }

        static IEnumerator RunBind(AutoPilot pilot, PlayerAgent player)
        {
            Prepare(player);
            player.inventory.ServerClear();
            GiveBindKit(player);
            yield return new WaitForSeconds(0.6f);
            yield return BindCases(pilot, player);
            yield return BindSurvives(pilot, player);
            if (FindSite(player, out site))
            {
                player.motor.Teleport(site + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.3f);
                PlaceAll(player);
            }
            yield return new WaitForSeconds(0.3f);
            pilot.Note("barra antes de salvar: " + Bar(player) + $"| estações={stations.Count}");
            SaveSystem saves = Object.FindAnyObjectByType<SaveSystem>();
            Check(pilot, saves != null && saves.SaveSilently(), "mundo salvo: " + (saves != null ? saves.currentWorldName : "-"));
            Summary(pilot, "kBind");
            pilot.Leave();
        }

        static IEnumerator BindSurvives(AutoPilot pilot, PlayerAgent player)
        {
            PlayerInventory inventory = player.inventory;
            InventoryModel model = inventory.model;
            ushort bandage = Id("bandagem");
            int before = model.Count(bandage);
            model.TryFind(bandage, out ItemLocation first, out ItemStack stack);
            bool moved = false;
            for (int x = 5; x >= 0 && !moved; x--)
            {
                inventory.RequestMoveRpc(first, ItemLocation.AtPage(InventoryPage.Backpack, x, 5), stack.amount);
                moved = !model.TryGet(first, out ItemStack still) || still.item != bandage;
            }
            Check(pilot, moved && model.Count(bandage) == before && model.TryResolveSlot(7, ItemLocation.none, out ItemLocation now, out ItemStack resolved) && resolved.item == bandage, "bandagem movida de lugar continua na tecla 7");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
            GameInput.SimulatePress(GameButton.Hotbar1 + 6);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, inventory.heldStack.item == bandage, "tecla 7 no jogo segura a bandagem");
            int used = 0;
            bool heldAlways = true;
            while (model.Count(bandage) > 1 && used < 50)
            {
                inventory.ServerTake(inventory.heldLocation, 1, out ItemStack taken);
                used++;
                yield return null;
                heldAlways &= inventory.heldStack.item == bandage;
            }
            Check(pilot, heldAlways && used == before - 1, $"gastou {used} de {before} bandagens passando de pilha em pilha sem perder a tecla");
            inventory.ServerTake(inventory.heldLocation, 1, out ItemStack last);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, inventory.heldStack.isEmpty && model.hotbar[6] == bandage, "acabou tudo: mão vazia e tecla 7 guardada");
            Give(player, "bandagem", 3);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, model.TryResolveSlot(7, ItemLocation.none, out ItemLocation again, out ItemStack more) && more.item == bandage, "achou mais bandagem: tecla 7 volta a funcionar");
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, inventory.heldStack.item == Id("rifle_alavanca"), "tecla 1 no jogo saca o rifle");
            pilot.Shot("k61_atalhos_jogo");
        }

        static void GiveBindKit(PlayerAgent player)
        {
            Give(player, "mochila_militar", 1);
            Give(player, "calca_cargo", 1);
            Give(player, "fuzil_ak", 1);
            Give(player, "pistola", 1);
            Give(player, "rifle_alavanca", 1);
            Give(player, "revolver", 1);
            Give(player, "bandagem", 12);
            Give(player, "granada", 2);
            Give(player, "machado", 1);
            Give(player, "agua", 1);
            Give(player, "madeira", 20);
        }

        static int FindStations(out Vector3 middle)
        {
            int found = 0;
            middle = Vector3.zero;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.GetComponent<CraftingStation>() == null) continue;
                found++;
                middle += piece.transform.position;
            }
            middle /= Mathf.Max(1, found);
            return found;
        }

        static IEnumerator RunLoad(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(2f);
            pilot.Note("barra depois de carregar: " + Bar(player));
            Check(pilot, OnKey(player, "rifle_alavanca", 1) && OnKey(player, "revolver", 2) && OnKey(player, "machado", 4) && OnKey(player, "granada", 6) && OnKey(player, "bandagem", 7) && OnKey(player, "agua", 8), "teclas iguais às salvas");
            int found = FindStations(out Vector3 middle);
            Check(pilot, found == 4, "estações carregadas do salvamento: " + found);
            player.motor.Teleport(Ground(middle) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.5f);
            int mask = CraftingStation.ReachableMask(player, 0f);
            Check(pilot, mask == 31, "todas funcionam depois de carregar: máscara " + mask);
            Summary(pilot, "kLoad");
            pilot.Leave();
        }

        static IEnumerator RunHost(AutoPilot pilot, PlayerAgent player)
        {
            Prepare(player);
            bool ready = FindSite(player, out site);
            player.motor.Teleport(site + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.5f);
            if (ready) PlaceAll(player);
            pilot.Note($"estações do anfitrião: {stations.Count} em {site}");
            while (Game.players.Count < 2) yield return new WaitForSeconds(0.5f);
            PlayerAgent guest = null;
            foreach (PlayerAgent candidate in Game.players)
            {
                if (candidate != player) guest = candidate;
            }
            yield return new WaitForSeconds(4f);
            guest.vitals.godMode = true;
            guest.inventory.ServerClear();
            GiveBindKit(guest);
            Give(guest, "metal", 20);
            Give(guest, "polvora", 10);
            Give(guest, "pano", 4);
            pilot.Note("kit entregue ao visitante");
            float end = Time.time + 60f;
            int ammo = 0;
            string bar = "";
            while (Time.time < end && Game.players.Count > 1)
            {
                if (guest == null || !guest.IsSpawned) break;
                ammo = Mathf.Max(ammo, Count(guest, "municao_9mm"));
                bar = Bar(guest);
                yield return new WaitForSeconds(0.25f);
            }
            Check(pilot, ammo == 10, "servidor: visitante fabricou munição na bancada do anfitrião: " + ammo);
            Check(pilot, bar.Contains("1=rifle_alavanca 2=revolver") && bar.Contains("4=machado") && bar.Contains("6=granada 7=bandagem 8=agua"), "servidor: teclas do visitante: " + bar);
            Summary(pilot, "kNet anfitrião");
            pilot.Leave();
        }

        static IEnumerator RunClient(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 30f;
            while (Time.time < limit && Count(player, "pano") < 4) yield return new WaitForSeconds(0.25f);
            pilot.enabled = false;
            GameInput.ClearSimulation();
            GameSettings.thirdPerson = false;
            Check(pilot, Count(player, "pano") >= 4, "cliente recebeu os materiais");
            int found = FindStations(out Vector3 middle);
            Check(pilot, found == 4, "cliente que entrou depois vê as estações: " + found);
            player.motor.Teleport(Ground(middle + Vector3.back * 25f) + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1.5f);
            Craft(player, "municao_9mm");
            Craft(player, "bandagem");
            yield return new WaitForSeconds(1.5f);
            Check(pilot, Count(player, "municao_9mm") == 0 && Count(player, "metal") == 20, "cliente longe: servidor recusou a munição e não gastou nada");
            Check(pilot, Count(player, "bandagem") == 13, "cliente longe: bandagem feita em qualquer lugar: " + Count(player, "bandagem"));
            player.motor.Teleport(Ground(middle) + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(1.5f);
            int mask = CraftingStation.ReachableMask(player, 0f);
            Check(pilot, mask == 31, "cliente perto: máscara " + mask);
            Craft(player, "municao_9mm");
            yield return new WaitForSeconds(1.5f);
            Check(pilot, Count(player, "municao_9mm") == 10 && Count(player, "metal") == 18, "cliente perto: 10 munições por 2 metais");
            yield return BindCases(pilot, player);
            pilot.Note("cliente: " + Bar(player));
            Summary(pilot, "kNet cliente");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(1f);
            pilot.enabled = true;
            pilot.Leave();
        }
    }
}
