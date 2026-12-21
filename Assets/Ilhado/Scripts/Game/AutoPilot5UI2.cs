using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot5UI2
    {
        static readonly string[] stationIds = { "bancada", "bancada_armas", "bigorna", "fogueira" };
        static readonly Vector3[] stationOffsets = { new Vector3(-1.5f, 0f, 2.6f), new Vector3(1.5f, 0f, 2.6f), new Vector3(-2.7f, 0f, 0.4f), new Vector3(2.6f, 0f, 0.4f) };
        static readonly float[] stationYaws = { 180f, 180f, 90f, -90f };
        static readonly Vector2Int[] sizes = { new Vector2Int(1280, 720), new Vector2Int(1920, 1080), new Vector2Int(2560, 1440), new Vector2Int(1920, 1200), new Vector2Int(1280, 1024), new Vector2Int(2560, 1080) };
        static Vector3 site;
        static int passed;
        static int failed;

        static CraftingScreen crafting => Game.ui.inventory.crafting;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            site = Vector3.zero;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("ui2", (pilot, player, t) => Begin(pilot, t, () => RunLogic(pilot, player)));
            AutoPilot.RegisterMode("ui2Look", (pilot, player, t) => Begin(pilot, t, () => RunLook(pilot, player)));
            AutoPilot.RegisterMode("ui2Net", (pilot, player, t) => Begin(pilot, t, () => RunHost(pilot, player)));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-ui2Net") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var watcher = new GameObject("[Cliente UI2]");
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
            if (t > 1f && pilot.Once("ui2Start")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Summary(AutoPilot pilot, string label) => pilot.Note($"resultado {label}: {passed} OK, {failed} falhas");

        static int Count(PlayerAgent player, string item) => player.inventory.model.Count(Game.items.IndexOf(item));

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static bool FindSite(PlayerAgent player)
        {
            Vector3 origin = player.transform.position;
            for (int ring = 0; ring < 60; ring++)
            {
                for (int step = 0; step < 12; step++)
                {
                    float angle = step * Mathf.PI / 6f;
                    Vector3 spot = origin + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (ring * 4f);
                    if (!Flat(ref spot)) continue;
                    player.motor.Teleport(spot + Vector3.up * 0.1f, 0f);
                    Physics.SyncTransforms();
                    if (!Fits(player, spot)) continue;
                    site = spot;
                    return true;
                }
            }
            return false;
        }

        static bool Flat(ref Vector3 spot)
        {
            if (!Game.terrain.IsLand(spot.x, spot.z)) return false;
            spot = Ground(spot);
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI / 4f;
                Vector3 around = Ground(spot + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 4f);
                if (Mathf.Abs(around.y - spot.y) > 0.45f) return false;
            }
            return true;
        }

        static bool Fits(PlayerAgent player, Vector3 spot)
        {
            for (int i = 0; i < stationIds.Length; i++)
            {
                BuildPiece piece = Game.data.buildCatalog.Find(stationIds[i]);
                if (piece == null || !Game.building.ValidatePlacement(piece, Ground(spot + stationOffsets[i]), Quaternion.Euler(0f, stationYaws[i], 0f), player, false, out string reason)) return false;
            }
            return true;
        }

        static CraftingStation[] PlaceStations(PlayerAgent player)
        {
            var placed = new CraftingStation[stationIds.Length];
            for (int i = 0; i < stationIds.Length; i++)
            {
                BuildPiece piece = Game.data.buildCatalog.Find(stationIds[i]);
                StructurePiece built = Game.building.ServerSpawnFor(piece, Ground(site + stationOffsets[i]), Quaternion.Euler(0f, stationYaws[i], 0f), player);
                placed[i] = built != null ? built.GetComponent<CraftingStation>() : null;
            }
            Physics.SyncTransforms();
            return placed;
        }

        static void Stand(PlayerAgent player, Vector3 position)
        {
            player.motor.Teleport(Ground(position) + Vector3.up * 0.05f, 0f);
            Physics.SyncTransforms();
        }

        static void GiveKit(PlayerAgent player)
        {
            player.inventory.ServerClear();
            DebugCheats.Give(player, "mochila_viagem", 1);
            DebugCheats.Give(player, "madeira", 60);
            DebugCheats.Give(player, "pedra", 30);
            DebugCheats.Give(player, "metal", 23);
            DebugCheats.Give(player, "polvora", 9);
            DebugCheats.Give(player, "pano", 13);
        }

        static IEnumerator Prepare(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            GameSettings.thirdPerson = false;
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.5f);
            Check(pilot, FindSite(player), "lugar plano para as estações");
        }

        static void OpenByKey()
        {
            if (!Game.ui.inventory.isOpen) Game.ui.OpenInventory();
            Game.ui.inventory.ShowCrafting(true, null);
        }

        static IEnumerator RunLogic(AutoPilot pilot, PlayerAgent player)
        {
            yield return Prepare(pilot, player);
            CraftingStation[] stations = PlaceStations(player);
            Stand(player, site);
            GiveKit(player);
            yield return new WaitForSeconds(1f);
            float started = Time.realtimeSinceStartup;
            Game.ui.OpenInventory();
            float inventory = Time.realtimeSinceStartup;
            OpenByKey();
            pilot.Note($"primeira abertura: inventário {(inventory - started) * 1000f:0.0} ms, fabricação {(Time.realtimeSinceStartup - inventory) * 1000f:0.0} ms");
            crafting.ClearFilters();
            yield return null;
            yield return Opening(pilot, stations);
            yield return Filters(pilot);
            yield return Crafting(pilot, player);
            yield return Memory(pilot, stations);
            yield return Keyboard(pilot, player);
            yield return Distance(pilot, player);
            yield return Clicks(pilot, player);
            Cost(pilot);
            crafting.ClearFilters();
            Game.ui.CloseAll();
            Summary(pilot, "ui2");
            pilot.Leave();
        }

        static IEnumerator Opening(AutoPilot pilot, CraftingStation[] stations)
        {
            for (int i = 0; i < stations.Length; i++)
            {
                Game.ui.CloseAll();
                yield return null;
                Game.ui.OpenCrafting(stations[i]);
                yield return null;
                int wrong = 0;
                foreach (CraftingRow row in crafting.visibleRows) wrong += row.recipe.station == stations[i].kind ? 0 : 1;
                string name = CraftingStation.NameOf(stations[i].kind);
                Check(pilot, crafting.isShown && crafting.title == name && wrong == 0 && crafting.visibleRows.Count > 0, $"abrir pela estação: título \"{crafting.title}\", {crafting.visibleRows.Count} receitas, {wrong} de outra estação");
            }
            Game.ui.CloseAll();
            yield return null;
            Check(pilot, !crafting.isShown, "fechar o inventário fecha a fabricação");
            OpenByKey();
            yield return null;
            Check(pilot, crafting.shownStation == null && crafting.visibleRows.Count == Game.data.crafting.count, $"abrir pela tecla: {crafting.visibleRows.Count} de {Game.data.crafting.count} receitas");
        }

        static bool Ordered()
        {
            int state = 0;
            foreach (CraftingRow row in crafting.visibleRows)
            {
                if ((int)row.state < state) return false;
                state = (int)row.state;
            }
            return true;
        }

        static IEnumerator Filters(AutoPilot pilot)
        {
            Check(pilot, Ordered(), "o que dá para fazer vem primeiro");
            int sum = 0;
            int wrong = 0;
            string counts = "";
            for (int i = 1; i < CraftingGuide.categoryCount; i++)
            {
                crafting.PickCategory(i);
                foreach (CraftingRow row in crafting.visibleRows) wrong += (int)row.category == i ? 0 : 1;
                sum += crafting.visibleRows.Count;
                counts += $" {CraftingGuide.NameOf((CraftingCategory)i)}={crafting.visibleRows.Count}";
            }
            Check(pilot, sum == Game.data.crafting.count && wrong == 0, $"categorias somam {sum} de {Game.data.crafting.count}:{counts}");
            crafting.ClearFilters();
            crafting.ToggleReady();
            int bad = 0;
            foreach (CraftingRow row in crafting.visibleRows) bad += row.recipe.MaxCraftable(Game.localPlayer.inventory.model, Game.items) > 0 ? 0 : 1;
            int expected = 0;
            for (int i = 0; i < Game.data.crafting.count; i++) expected += Game.data.crafting.Get(i).MaxCraftable(Game.localPlayer.inventory.model, Game.items) > 0 ? 1 : 0;
            Check(pilot, bad == 0 && crafting.visibleRows.Count == expected, $"só o que posso fazer: {crafting.visibleRows.Count} de {expected}, {bad} erradas");
            crafting.ClearFilters();
            int plain = 0;
            foreach (string text in new[] { "municao", "MUNIÇÃO", "pólvora", "caixa", "xyz" })
            {
                crafting.SetSearch(text);
                pilot.Note($"  busca \"{text}\": {crafting.visibleRows.Count}");
                if (text == "municao") plain = crafting.visibleRows.Count;
                if (text == "MUNIÇÃO") Check(pilot, crafting.visibleRows.Count == plain && plain >= 8, "busca sem ligar para acento e maiúscula");
                if (text == "xyz") Check(pilot, crafting.visibleRows.Count == 0 && crafting.details.shown == null, "busca sem resultado: lista e detalhe vazios");
            }
            crafting.ClearFilters();
            Check(pilot, crafting.visibleRows.Count == Game.data.crafting.count && crafting.details.shown != null, "limpar filtros traz tudo de volta");
            yield return null;
        }

        static CraftingRow Pick(string recipeId)
        {
            foreach (CraftingRow row in crafting.visibleRows)
            {
                if (row.recipe.id != recipeId) continue;
                UiCoreStyle.Select(row);
                row.OnSelect(null);
                return row;
            }
            return null;
        }

        static Button AmountButton(int index)
        {
            foreach (Button button in crafting.GetComponentsInChildren<Button>(true))
            {
                if (button.name == "Quantidade" + index) return button;
            }
            return null;
        }

        static IEnumerator Crafting(AutoPilot pilot, PlayerAgent player)
        {
            int[] expected = { 1, 5, 3 };
            GiveKit(player);
            yield return null;
            CraftingRow row = Pick("municao_9mm");
            Check(pilot, row != null && row.craftable == 9 && row.state == CraftingState.Ready, $"munição 9mm: dá para fazer {(row != null ? row.craftable : -1)} (esperado 9)");
            for (int i = 0; i < 3; i++)
            {
                int before = Count(player, "municao_9mm");
                AmountButton(i).onClick.Invoke();
                yield return null;
                crafting.details.craft.onClick.Invoke();
                yield return new WaitForSeconds(0.2f);
                int gained = Count(player, "municao_9mm") - before;
                Check(pilot, gained == expected[i] * 10, $"quantidade {(i == 0 ? "1" : i == 1 ? "5" : "máx.")}: ganhou {gained} (esperado {expected[i] * 10})");
            }
            Check(pilot, crafting.selectedRow == row && row.state == CraftingState.NeedsMaterials && Count(player, "polvora") == 0, "acabou a pólvora: receita continua escolhida e vira \"faltam materiais\"");
            int stock = Count(player, "municao_9mm");
            crafting.details.craft.onClick.Invoke();
            yield return new WaitForSeconds(0.2f);
            Check(pilot, Count(player, "municao_9mm") == stock, "sem material o botão não fabrica");
            int wrong = 0;
            InventoryModel model = player.inventory.model;
            for (int i = 0; i < Game.data.crafting.count; i++)
            {
                CraftingRecipe recipe = Game.data.crafting.Get(i);
                player.inventory.ServerClear();
                foreach (Ingredient ingredient in recipe.ingredients) model.Add(new ItemStack(Game.items.IndexOf(ingredient.item), ingredient.amount), false);
                DebugCheats.Give(player, "bandana", 1);
                yield return null;
                yield return null;
                if (Pick(recipe.id) == null)
                {
                    wrong++;
                    continue;
                }
                ushort result = Game.items.IndexOf(recipe.result);
                int before = model.Count(result);
                AmountButton(0).onClick.Invoke();
                crafting.details.craft.onClick.Invoke();
                yield return null;
                if (model.Count(result) - before == recipe.amount) continue;
                wrong++;
                pilot.Note("  não fabricou pela tela: " + recipe.id);
            }
            Check(pilot, wrong == 0, $"{Game.data.crafting.count} receitas fabricadas pela tela, {wrong} erradas");
        }

        static IEnumerator Memory(AutoPilot pilot, CraftingStation[] stations)
        {
            crafting.PickCategory((int)CraftingCategory.Tools);
            crafting.ToggleNear();
            Game.ui.CloseAll();
            yield return null;
            Game.ui.OpenCrafting(stations[1]);
            yield return null;
            bool station = crafting.shownCategory == CraftingCategory.All && crafting.shownStation == CraftingStationKind.WeaponBench;
            Game.ui.CloseAll();
            yield return null;
            OpenByKey();
            yield return null;
            Check(pilot, station && crafting.shownCategory == CraftingCategory.Tools && crafting.shownStation == null, "lembra o último filtro, mesmo depois de abrir por uma estação");
            crafting.ClearFilters();
        }

        static IEnumerator Keyboard(AutoPilot pilot, PlayerAgent player)
        {
            GiveKit(player);
            yield return null;
            yield return null;
            UiCoreStyle.Select(crafting.visibleRows[0]);
            EventSystem system = EventSystem.current;
            int visited = 1;
            int hidden = 0;
            for (int i = 1; i < crafting.visibleRows.Count; i++)
            {
                Move(system, MoveDirection.Down);
                yield return null;
                if (crafting.selectedRow == crafting.visibleRows[i] && system.currentSelectedGameObject == crafting.visibleRows[i].gameObject) visited++;
                if (!Inside(crafting.selectedRow)) hidden++;
            }
            Check(pilot, visited == crafting.visibleRows.Count && hidden == 0, $"seta para baixo passa por {visited} de {crafting.visibleRows.Count} receitas, {hidden} fora da vista");
            Move(system, MoveDirection.Right);
            Check(pilot, system.currentSelectedGameObject == crafting.details.craft.gameObject, "direita vai para o botão Fabricar");
            Move(system, MoveDirection.Left);
            Check(pilot, system.currentSelectedGameObject == crafting.selectedRow.gameObject, "esquerda volta para a receita");
            Move(system, MoveDirection.Left);
            GameObject left = system.currentSelectedGameObject;
            Move(system, MoveDirection.Down);
            ExecuteEvents.Execute(system.currentSelectedGameObject, new BaseEventData(system), ExecuteEvents.submitHandler);
            Check(pilot, left != null && left.name == "Filtro" && crafting.shownCategory == CraftingCategory.Weapons, "categorias pelo teclado: " + crafting.shownCategory);
            crafting.StepCategory(1);
            Check(pilot, crafting.shownCategory == CraftingCategory.Tools, "Q/E e LB/RB trocam de categoria");
            crafting.ClearFilters();
            CraftingRow bandage = Pick("bandagem");
            int before = Count(player, "bandagem");
            ExecuteEvents.Execute(bandage.gameObject, new BaseEventData(system), ExecuteEvents.submitHandler);
            yield return new WaitForSeconds(0.2f);
            Check(pilot, Count(player, "bandagem") > before, "Enter na receita fabrica");
        }

        static void Move(EventSystem system, MoveDirection direction)
        {
            var data = new AxisEventData(system) { moveDir = direction };
            if (system.currentSelectedGameObject != null) ExecuteEvents.Execute(system.currentSelectedGameObject, data, ExecuteEvents.moveHandler);
        }

        static Rect ScreenRect(RectTransform rect)
        {
            var corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            Camera camera = InventoryUi.EventCamera(rect);
            Vector2 low = RectTransformUtility.WorldToScreenPoint(camera, corners[0]);
            Vector2 high = RectTransformUtility.WorldToScreenPoint(camera, corners[2]);
            return Rect.MinMaxRect(low.x, low.y, high.x, high.y);
        }

        static bool Inside(CraftingRow row)
        {
            Rect view = ScreenRect(crafting.list.viewport);
            Rect box = ScreenRect(row.rect);
            return box.yMin >= view.yMin - 1.5f && box.yMax <= view.yMax + 1.5f;
        }

        static IEnumerator Distance(AutoPilot pilot, PlayerAgent player)
        {
            GiveKit(player);
            Stand(player, site + Vector3.back * 14f);
            yield return new WaitForSeconds(0.6f);
            int before = Count(player, "municao_9mm");
            CraftingRow row = Pick("municao_9mm");
            crafting.details.craft.onClick.Invoke();
            yield return new WaitForSeconds(0.3f);
            Check(pilot, row.state == CraftingState.NeedsStation && Count(player, "municao_9mm") == before, "afastou da bancada com a tela aberta: receita avisa que falta a estação e não fabrica");
            crafting.ToggleNear();
            int wrong = 0;
            foreach (CraftingRow shown in crafting.visibleRows) wrong += shown.recipe.station == CraftingStationKind.Hand ? 0 : 1;
            Check(pilot, wrong == 0 && crafting.visibleRows.Count > 0, $"só estações por perto, longe de tudo: {crafting.visibleRows.Count} receitas à mão, {wrong} erradas");
            crafting.ClearFilters();
            Stand(player, site);
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Clicks(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.ui.headless) yield break;
            yield return new WaitForSeconds(0.3f);
            crafting.list.verticalNormalizedPosition = 1f;
            yield return null;
            var hits = new List<RaycastResult>();
            int good = 0;
            int tested = 0;
            foreach (CraftingRow row in crafting.visibleRows)
            {
                if (!row.isActiveAndEnabled || !Inside(row)) continue;
                Rect box = ScreenRect(row.rect);
                for (int i = 0; i < 12; i++)
                {
                    tested++;
                    var data = new PointerEventData(EventSystem.current) { position = new Vector2(Mathf.Lerp(box.xMin + 4f, box.xMax - 4f, i / 11f), box.center.y) };
                    hits.Clear();
                    EventSystem.current.RaycastAll(data, hits);
                    if (hits.Count > 0 && ExecuteEvents.GetEventHandler<IPointerDownHandler>(hits[0].gameObject) == row.gameObject) good++;
                }
            }
            Check(pilot, tested > 0 && good == tested, $"cliques na linha inteira: {good} de {tested} pontos acertam a receita");
        }

        static void Cost(AutoPilot pilot)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 20; i++) crafting.PickCategory(0);
            watch.Stop();
            pilot.Note($"trocar de filtro com {crafting.visibleRows.Count} receitas: {watch.Elapsed.TotalMilliseconds / 20.0:0.00} ms");
        }

        static IEnumerator RunLook(AutoPilot pilot, PlayerAgent player)
        {
            yield return Prepare(pilot, player);
            CraftingStation[] stations = PlaceStations(player);
            Stand(player, site);
            GiveKit(player);
            yield return new WaitForSeconds(11f);
            Camera screen = Game.pixels.screenCamera;
            RenderTexture original = screen.targetTexture;
            OpenByKey();
            crafting.ClearFilters();
            for (int i = 0; i < sizes.Length; i++)
            {
                RenderTexture target = Resize(screen, sizes[i]);
                yield return null;
                yield return null;
                yield return null;
                string label = sizes[i].x + "x" + sizes[i].y;
                Pick("municao_9mm");
                yield return null;
                Save(pilot, target, "u0_" + label);
                CheckLayout(pilot, label);
                if (i == 1) yield return Tour(pilot, player, stations, target);
                screen.targetTexture = original;
                target.Release();
                Object.Destroy(target);
            }
            yield return Frames(pilot);
            Game.ui.CloseAll();
            Summary(pilot, "ui2Look");
            pilot.Leave();
        }

        static RenderTexture Resize(Camera screen, Vector2Int size)
        {
            var target = new RenderTexture(size.x, size.y, 24, RenderTextureFormat.ARGB32);
            target.Create();
            screen.targetTexture = target;
            return target;
        }

        static IEnumerator Tour(AutoPilot pilot, PlayerAgent player, CraftingStation[] stations, RenderTexture target)
        {
            foreach (string id in new[] { "machado", "caixa_madeira", "mochila_pequena", "c4", "bancada", "carne_assada", "facao" })
            {
                Pick(id);
                yield return new WaitForSeconds(0.4f);
                Save(pilot, target, "u1_detalhe_" + id);
            }
            crafting.ClearFilters();
            crafting.PickCategory((int)CraftingCategory.Weapons);
            yield return new WaitForSeconds(0.2f);
            Save(pilot, target, "u2_armas");
            crafting.ClearFilters();
            crafting.SetSearch("corda");
            yield return new WaitForSeconds(0.2f);
            Save(pilot, target, "u3_busca");
            crafting.SetSearch("foguete");
            yield return new WaitForSeconds(0.2f);
            Save(pilot, target, "u4_vazio");
            crafting.ClearFilters();
            Pick("municao_9mm");
            yield return null;
            AmountButton(1).onClick.Invoke();
            crafting.details.craft.onClick.Invoke();
            yield return new WaitForSeconds(0.08f);
            Save(pilot, target, "u5_fabricou");
            GiveKit(player);
            for (int i = 0; i < stations.Length; i++)
            {
                Game.ui.CloseAll();
                yield return null;
                Game.ui.OpenCrafting(stations[i]);
                yield return new WaitForSeconds(0.3f);
                Save(pilot, target, "u6_" + stationIds[i]);
            }
            Game.ui.CloseAll();
            Stand(player, site + Vector3.back * 14f);
            yield return new WaitForSeconds(0.4f);
            OpenByKey();
            Pick("municao_9mm");
            yield return new WaitForSeconds(0.4f);
            Save(pilot, target, "u7_longe");
            CraftingRow row = Pick("martelo");
            CraftingRow.Cell cell = row.cells[1];
            var data = new PointerEventData(EventSystem.current) { position = ScreenRect(cell.rect).center };
            cell.rect.GetComponent<InventoryHover>().OnPointerEnter(data);
            Save(pilot, target, "u8_dica");
            cell.rect.GetComponent<InventoryHover>().OnPointerExit(data);
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.3f);
            crafting.ClearFilters();
            Save(pilot, target, "u9_sem_nada");
            GiveKit(player);
            Stand(player, site);
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            OpenByKey();
            yield return null;
        }

        static void Save(AutoPilot pilot, RenderTexture target, string name)
        {
            Canvas.ForceUpdateCanvases();
            foreach (Camera view in Camera.allCameras)
            {
                if (view.enabled && view.targetTexture != null && view != Game.pixels.screenCamera) view.Render();
            }
            Game.pixels.screenCamera.Render();
            RenderTexture active = RenderTexture.active;
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0f, 0f, target.width, target.height), 0, 0);
            RenderTexture.active = active;
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), image.EncodeToPNG());
            Object.Destroy(image);
        }

        static void CheckLayout(AutoPilot pilot, string label)
        {
            Canvas.ForceUpdateCanvases();
            var cut = new List<string>();
            foreach (TextMeshProUGUI text in crafting.GetComponentsInChildren<TextMeshProUGUI>())
            {
                if (!text.enabled || text.text.Length == 0) continue;
                text.ForceMeshUpdate();
                if (text.isTextTruncated || text.isTextOverflowing) cut.Add(text.name + "=" + text.GetParsedText());
            }
            pilot.Note($"  {label}: {cut.Count} textos cortados {string.Join(" | ", cut.GetRange(0, Mathf.Min(8, cut.Count)))}");
            Rect whole = ScreenRect((RectTransform)crafting.transform);
            int outside = 0;
            int columns = 0;
            float edge = whole.xMin;
            foreach (string name in new[] { "Filtros", "Lista", "Receita" })
            {
                var column = (RectTransform)crafting.transform.GetChild(0).Find(name);
                Rect box = ScreenRect(column);
                if (box.xMin >= edge - 1f && box.xMax <= whole.xMax + 1f && box.yMin >= whole.yMin - 1f && box.yMax <= whole.yMax + 1f) columns++;
                edge = box.xMax;
                if (name != "Filtros") continue;
                foreach (Button button in column.GetComponentsInChildren<Button>())
                {
                    Rect inner = ScreenRect((RectTransform)button.transform);
                    if (inner.yMin < box.yMin - 1f || inner.xMax > box.xMax + 1f) outside++;
                }
            }
            Check(pilot, columns == 3 && outside == 0 && cut.Count == 0, $"{label}: {columns} colunas dentro da tela sem se cobrir, {outside} filtros para fora, {cut.Count} textos cortados");
        }

        static IEnumerator Frames(AutoPilot pilot)
        {
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.5f);
            float closed = 0f;
            float open = 0f;
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1) OpenByKey();
                yield return new WaitForSeconds(0.5f);
                int first = Time.frameCount;
                float start = Time.realtimeSinceStartup;
                yield return new WaitForSeconds(2f);
                float rate = (Time.frameCount - first) / (Time.realtimeSinceStartup - start);
                if (pass == 0) closed = rate;
                else open = rate;
            }
            pilot.Note($"fps com a tela fechada {closed:0}, aberta {open:0}");
        }

        static IEnumerator RunHost(AutoPilot pilot, PlayerAgent player)
        {
            yield return Prepare(pilot, player);
            PlaceStations(player);
            Stand(player, site);
            while (Game.players.Count < 2) yield return new WaitForSeconds(0.5f);
            PlayerAgent guest = null;
            foreach (PlayerAgent candidate in Game.players)
            {
                if (candidate != player) guest = candidate;
            }
            yield return new WaitForSeconds(4f);
            guest.vitals.godMode = true;
            GiveKit(guest);
            int most = 0;
            float end = Time.time + 60f;
            while (Time.time < end && Game.players.Count > 1 && guest != null && guest.IsSpawned)
            {
                most = Mathf.Max(most, Count(guest, "municao_9mm"));
                yield return new WaitForSeconds(0.2f);
            }
            Check(pilot, most == 60, $"servidor: visitante ficou com {most} munições 9mm (esperado 60)");
            Summary(pilot, "ui2Net anfitrião");
            pilot.Leave();
        }

        static IEnumerator RunClient(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitUntil(() => player.motor.isPlaced);
            float limit = Time.time + 40f;
            while (Time.time < limit && Count(player, "pano") < 13) yield return new WaitForSeconds(0.25f);
            pilot.enabled = false;
            GameInput.ClearSimulation();
            Check(pilot, Count(player, "pano") >= 13, "cliente recebeu os materiais");
            CraftingStation bench = null;
            foreach (CraftingStation station in Object.FindObjectsByType<CraftingStation>())
            {
                if (station.kind == CraftingStationKind.WeaponBench && station.GetComponent<StructurePiece>() != null) bench = station;
            }
            Check(pilot, bench != null, "cliente que entrou depois vê a bancada de armas");
            if (bench != null)
            {
                player.motor.Teleport(Ground(bench.transform.position + bench.transform.forward * 1.8f) + Vector3.up * 0.2f, 0f);
                yield return new WaitForSeconds(1.5f);
                Game.ui.OpenCrafting(bench);
                yield return null;
                Pick("municao_9mm");
                for (int i = 0; i < 2; i++)
                {
                    AmountButton(i).onClick.Invoke();
                    float sent = Time.realtimeSinceStartup;
                    int before = Count(player, "municao_9mm");
                    crafting.details.craft.onClick.Invoke();
                    bool waited = crafting.details.waiting;
                    crafting.details.craft.onClick.Invoke();
                    while (Count(player, "municao_9mm") == before && Time.realtimeSinceStartup - sent < 3f) yield return null;
                    float took = Time.realtimeSinceStartup - sent;
                    yield return new WaitForSeconds(0.5f);
                    int gained = Count(player, "municao_9mm") - before;
                    Check(pilot, waited && gained == (i == 0 ? 10 : 50) && !crafting.details.waiting, $"cliente: clique duplo fabrica uma vez só, ganhou {gained} em {took * 1000f:0} ms, a {Vector3.Distance(player.transform.position, bench.transform.position):0.0} m da bancada, alcança={bench.CanReach(player, 0f)}");
                }
            }
            Summary(pilot, "ui2Net cliente");
            Game.ui.CloseAll();
            yield return new WaitForSeconds(1f);
            pilot.enabled = true;
            pilot.Leave();
        }
    }
}
