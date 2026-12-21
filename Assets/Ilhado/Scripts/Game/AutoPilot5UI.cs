using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot5UI
    {
        static readonly string[] clothes =
        {
            "camiseta", "jaqueta", "moletom", "calca_jeans", "bermuda", "calca_cargo", "colete_tatico", "colete_policia",
            "mochila_pequena", "mochila_militar", "mochila_viagem", "bone", "capacete", "chapeu_cowboy", "oculos_sol", "mascara_gas"
        };
        static readonly string[] goods =
        {
            "madeira", "pedra", "metal", "pano", "municao_9mm", "bandagem", "agua", "granada", "machado", "fuzil_ak", "pistola", "rifle_alavanca", "coin", "polvora"
        };
        static readonly Dictionary<int, int> tally = new Dictionary<int, int>();
        static readonly List<RaycastResult> hits = new List<RaycastResult>();
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            tally.Clear();
            hits.Clear();
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("uiSwap", (pilot, player, t) => Begin(pilot, t, () => RunSwap(pilot, player)));
            AutoPilot.RegisterMode("uiScreen", (pilot, player, t) => Begin(pilot, t, () => RunScreen(pilot, player)));
            AutoPilot.RegisterMode("uiBoth", (pilot, player, t) => Begin(pilot, t, () => RunBoth(pilot, player)));
            AutoPilot.RegisterMode("uiLook", (pilot, player, t) => Begin(pilot, t, () => RunLook(pilot, player)));
            AutoPilot.RegisterMode("uiNet", (pilot, player, t) => Begin(pilot, t, () => RunHost(pilot, player)));
            string[] args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-uiNet") < 0 || System.Array.IndexOf(args, "client") < 0) return;
            var watcher = new GameObject("[Cliente UI]");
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
            if (t > 1f && pilot.Once("uiStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Summary(AutoPilot pilot, string label) => pilot.Note($"resultado {label}: {passed} OK, {failed} falhas");

        static ushort Id(string item) => Game.items.IndexOf(item);

        static ItemStack Stack(string item, int amount, int data = 0) => new ItemStack(Id(item), amount, data);

        static int Count(PlayerAgent player, string item) => player.inventory.model.Count(Id(item));

        static void Count(ItemStack stack, int sign)
        {
            if (stack.isEmpty) return;
            int key = stack.item | stack.data << 16;
            tally.TryGetValue(key, out int have);
            tally[key] = have + stack.amount * sign;
        }

        static void CountModel(InventoryModel model, int sign)
        {
            foreach (ItemStack stack in model.equipment) Count(stack, sign);
            foreach (InventoryModel.Grid page in model.pages) CountGrid(page, sign);
        }

        static void CountGrid(InventoryModel.Grid grid, int sign)
        {
            foreach (GridItem item in grid.items) Count(item.stack, sign);
        }

        static void CountWorld(int sign)
        {
            foreach (PlayerAgent other in Game.players) CountModel(other.inventory.model, sign);
            foreach (WorldItem item in WorldItem.all) Count(item.stack.Value, sign);
        }

        static bool Balanced()
        {
            foreach (KeyValuePair<int, int> pair in tally)
            {
                if (pair.Value != 0) return false;
            }
            return true;
        }

        static int OnGround(string item)
        {
            int total = 0;
            foreach (WorldItem dropped in WorldItem.all)
            {
                if (dropped.stack.Value.item == Id(item)) total += dropped.stack.Value.amount;
            }
            return total;
        }

        static Vector2 ScreenPoint(RectTransform rect)
        {
            return RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(rect), rect.TransformPoint(rect.rect.center));
        }

        static Vector2 CellPoint(GridView grid, float x, float y)
        {
            Vector3 world = grid.rectTransform.TransformPoint(new Vector3(x * InventoryUi.pitch, -y * InventoryUi.pitch, 0f));
            return RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(grid), world);
        }

        static GameObject Hit(Vector2 position, out PointerEventData pointer)
        {
            pointer = new PointerEventData(EventSystem.current) { position = position, button = PointerEventData.InputButton.Left, clickCount = 1 };
            hits.Clear();
            EventSystem.current.RaycastAll(pointer, hits);
            if (hits.Count == 0) return null;
            pointer.pointerCurrentRaycast = hits[0];
            pointer.pointerPressRaycast = hits[0];
            return hits[0].gameObject;
        }

        static bool Click(RectTransform target, PointerEventData.InputButton button = PointerEventData.InputButton.Left, int clicks = 1)
        {
            if (target == null) return false;
            GameObject hit = Hit(ScreenPoint(target), out PointerEventData pointer);
            pointer.button = button;
            pointer.clickCount = clicks;
            GameObject handler = hit != null ? ExecuteEvents.GetEventHandler<IPointerClickHandler>(hit) : null;
            if (handler == null) return false;
            ExecuteEvents.Execute(handler, pointer, ExecuteEvents.pointerClickHandler);
            return true;
        }

        static bool Press(string label)
        {
            foreach (UnityEngine.UI.Button button in Object.FindObjectsByType<UnityEngine.UI.Button>())
            {
                TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>();
                if (!button.isActiveAndEnabled || text == null || !text.text.StartsWith(label)) continue;
                return Click((RectTransform)button.transform);
            }
            return false;
        }

        static void Hover(ItemView view)
        {
            if (view == null) return;
            Hit(ScreenPoint(view.rectTransform), out PointerEventData pointer);
            ExecuteEvents.Execute(view.gameObject, pointer, ExecuteEvents.pointerEnterHandler);
        }

        static IEnumerator Drag(ItemView view, Vector2 target, AutoPilot pilot, string shot)
        {
            if (view == null) yield break;
            Vector2 start = ScreenPoint(view.rectTransform);
            GameObject hit = Hit(start, out PointerEventData pointer);
            GameObject handler = hit != null ? ExecuteEvents.GetEventHandler<IBeginDragHandler>(hit) : null;
            if (handler == null) yield break;
            pointer.pressPosition = start;
            ExecuteEvents.Execute(handler, pointer, ExecuteEvents.beginDragHandler);
            for (int i = 1; i <= 6; i++)
            {
                Hit(Vector2.Lerp(start, target, i / 6f), out PointerEventData move);
                ExecuteEvents.Execute(handler, move, ExecuteEvents.dragHandler);
                yield return null;
            }
            if (shot != null) pilot.Shot(shot);
            Hit(target, out PointerEventData end);
            ExecuteEvents.Execute(handler, end, ExecuteEvents.endDragHandler);
            yield return new WaitForSeconds(0.35f);
        }

        static ItemView Item(string id, InventoryArea area)
        {
            foreach (ItemView view in Object.FindObjectsByType<ItemView>())
            {
                if (view.isActiveAndEnabled && view.screen != null && view.stack.item == Id(id) && view.location.area == area) return view;
            }
            return null;
        }

        static RectTransform Box(ItemView view) => view != null ? view.rectTransform : null;

        static GridView GridOf(InventoryArea area, InventoryPage page = InventoryPage.Hands)
        {
            foreach (GridView view in Object.FindObjectsByType<GridView>())
            {
                if (view.isActiveAndEnabled && view.area == area && (area != InventoryArea.Page || view.page == page)) return view;
            }
            return null;
        }

        static InventorySlot SlotOf(EquipSlot slot)
        {
            foreach (InventorySlot view in Object.FindObjectsByType<InventorySlot>())
            {
                if (!view.isHotbar && view.slot == slot && view.isActiveAndEnabled) return view;
            }
            return null;
        }

        static string Notice()
        {
            foreach (TextMeshProUGUI label in Object.FindObjectsByType<TextMeshProUGUI>())
            {
                if (label.name == "Aviso" && label.isActiveAndEnabled) return label.text;
            }
            return "";
        }

        static void Dress(PlayerAgent player)
        {
            player.inventory.ServerClear();
            foreach (string id in new[] { "jaqueta", "calca_cargo", "colete_tatico", "mochila_viagem", "capacete", "oculos_sol", "fuzil_ak", "pistola", "mod_pes_ligeiros", "mod_balas_magneticas" })
            {
                if (Game.items.Find(id) != null) DebugCheats.Give(player, id, 1);
            }
            DebugCheats.Give(player, "rifle_alavanca", 1);
            DebugCheats.Give(player, "municao_9mm", 74);
            DebugCheats.Give(player, "municao_762", 130);
            DebugCheats.Give(player, "madeira", 85);
            DebugCheats.Give(player, "metal", 24);
            DebugCheats.Give(player, "bandagem", 5);
            DebugCheats.Give(player, "agua", 2);
            DebugCheats.Give(player, "granada", 3);
            DebugCheats.Give(player, "machado", 1);
            DebugCheats.Give(player, "picareta", 1);
            DebugCheats.Give(player, "coin", 1240);
        }

        static void Scatter(PlayerAgent player, params string[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
            {
                float angle = (i + 0.5f) / ids.Length * 200f - 100f;
                Vector3 side = Quaternion.Euler(0f, player.transform.eulerAngles.y + angle, 0f) * Vector3.forward * (1.3f + i % 2 * 0.8f);
                WeaponDefinition weapon = Game.items.Find(ids[i]).weapon;
                WorldItem.ServerSpawn(Stack(ids[i], 1, weapon != null ? weapon.magazineSize : 0), player.transform.position + side + Vector3.up * 0.4f);
            }
        }

        static ContainerBase NearestCrate(PlayerAgent player)
        {
            ContainerBase found = null;
            float best = float.MaxValue;
            foreach (LootCrate crate in Object.FindObjectsByType<LootCrate>())
            {
                float distance = (crate.transform.position - player.transform.position).sqrMagnitude;
                if (!crate.IsSpawned || distance >= best || !AutoPilot5ST.TryStand(crate, out _)) continue;
                best = distance;
                found = crate;
            }
            return found;
        }

        static void StandBy(PlayerAgent player, ContainerBase crate)
        {
            AutoPilot5ST.TryStand((LootCrate)crate, out Vector3 feet);
            player.motor.Teleport(feet + Vector3.up * 0.05f, AutoPilot5ST.Yaw(crate.transform.position - feet));
            Physics.SyncTransforms();
        }

        static Vector2Int FreeCell(GridView grid)
        {
            grid.data.TryFindSpot(1, 2, out int x, out int y, out bool rotated);
            return new Vector2Int(x, y);
        }

        static int StacksOf(PlayerAgent player, string item)
        {
            int count = 0;
            foreach (InventoryModel.Grid page in player.inventory.model.pages)
            {
                foreach (GridItem entry in page.items)
                {
                    if (entry.stack.item == Id(item)) count++;
                }
            }
            return count;
        }

        static string Shape(PlayerAgent player)
        {
            var text = new StringBuilder();
            foreach (InventoryModel.Grid page in player.inventory.model.pages) text.Append(page.width).Append('x').Append(page.height).Append('/').Append(page.items.Count).Append(' ');
            return text.ToString();
        }
    }
}
