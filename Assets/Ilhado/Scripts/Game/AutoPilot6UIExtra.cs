using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Ilhado
{
    public static partial class AutoPilot6UI
    {
        class LoadingWatch : MonoBehaviour
        {
            float shownFor;

            void Update()
            {
                UiRoot ui = Game.ui;
                if (ui == null || ui.loading == null || !ui.loading.isOpen) return;
                shownFor += Time.unscaledDeltaTime;
                if (shownFor < 3f) return;
                var pilot = FindAnyObjectByType<AutoPilot>();
                if (pilot != null) pilot.Shot("x00_carregando");
                Destroy(gameObject);
            }
        }

        static void RegisterExtra()
        {
            if (!Has("-uiExtra")) return;
            GameInput.KeepBindingsInSession();
            AutoPilot.RegisterMode("uiExtra", (pilot, player, t) => { if (t > 1f && pilot.Once("uiExtra")) pilot.StartCoroutine(RunExtra(pilot, player)); });
            var watch = new GameObject("[Carregando UI]");
            Object.DontDestroyOnLoad(watch);
            watch.AddComponent<LoadingWatch>();
        }

        static Vector2 Middle(Component target) => RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(target), target.transform.TransformPoint(((RectTransform)target.transform).rect.center));

        static IEnumerator Hover(Component target)
        {
            InputSystem.QueueStateEvent(mouse, new MouseState { position = Middle(target) + new Vector2(6f, 0f) });
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = Middle(target) });
            yield return null;
        }

        static IEnumerator RightClick(Component target)
        {
            Vector2 at = Middle(target);
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at }.WithButton(MouseButton.Right));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            yield return null;
        }

        static ItemView ViewOf(string id)
        {
            foreach (ItemView view in Game.ui.inventory.GetComponentsInChildren<ItemView>())
            {
                ItemDefinition definition = view.stack.definition;
                if (definition != null && definition.id == id) return view;
            }
            return null;
        }

        static IEnumerator RunExtra(AutoPilot pilot, PlayerAgent player)
        {
            UiRoot ui = Game.ui;
            Hud hud = ui.hud;
            AddDevices();
            pilot.GiveKit(player);
            DebugCheats.Give(player, "mod_pes_ligeiros", 1);
            yield return new WaitForSeconds(0.8f);
            pilot.EquipAll(player);
            if (WeatherSystem.instance != null) WeatherSystem.instance.ServerBegin(WeatherKind.Rain, 1f, 160f, 40f);
            yield return new WaitForSeconds(1.2f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(1.2f);
            string[] gained = { "madeira", "pedra", "metal" };
            for (int i = 0; i < gained.Length; i++) GameEvents.RaiseResourceGained(Game.items.IndexOf(gained[i]), 12 * (i + 1), 120 * (i + 1), player.eyePosition + player.transform.forward * 3f + player.transform.right * (i - 1f));
            yield return Capture(pilot, "x01_ganhos", 0.3f);
            CheckOverlaps(pilot, "ganhos com arma e clima");
            hud.chat.AddLocal("Fulano: tô indo pro farol, alguém quer carona?", UiTheme.text);
            hud.chat.AddLocal("Beltrano: eu! me espera na ponte", UiTheme.text);
            hud.chat.Open();
            yield return Capture(pilot, "x02_chat", 0.6f);
            hud.chat.Cancel();
            yield return new WaitForSeconds(16f);
            pilot.Shot("x03_clima");
            CheckOverlaps(pilot, "clima no auge");
            yield return RunItems(pilot, ui);
            yield return RunContainer(pilot, player, ui);
            yield return RunDoor(pilot, player, ui);
            yield return RunCar(pilot, player);
            pilot.Note($"resultado uiExtra: {passed} OK, {failed} falhas");
            pilot.Leave();
        }

        static IEnumerator RunItems(AutoPilot pilot, UiRoot ui)
        {
            ui.OpenInventory();
            yield return new WaitForSeconds(0.9f);
            ItemView gun = ViewOf("fuzil_ak");
            if (gun != null)
            {
                yield return Hover(gun);
                yield return Capture(pilot, "x04_dica_arma", 0.8f);
                CheckTexts(pilot, ui.inventory, "dica da arma");
            }
            ItemView bandage = ViewOf("bandagem");
            if (bandage != null)
            {
                yield return RightClick(bandage);
                yield return Capture(pilot, "x05_menu_do_item", 0.5f);
                CheckTexts(pilot, ui.inventory, "menu do item");
                yield return Tap(Key.Escape);
            }
            ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator RunContainer(AutoPilot pilot, PlayerAgent player, UiRoot ui)
        {
            pilot.TeleportNear(player, PoiKind.Town, 12f);
            yield return new WaitForSeconds(3f);
            ContainerBase container = null;
            foreach (ContainerBase candidate in Object.FindObjectsByType<ContainerBase>())
            {
                if (!candidate.IsSpawned || !FindSpot(candidate.transform.position, out Vector3 spot)) continue;
                container = candidate;
                player.motor.Teleport(spot, Quaternion.LookRotation(candidate.transform.position - spot).eulerAngles.y);
                break;
            }
            if (container == null) yield break;
            yield return new WaitForSeconds(0.6f);
            container.Interact(player);
            yield return Capture(pilot, "x06_caixa", 1.4f);
            CheckTexts(pilot, ui.inventory, "caixa aberta");
            ui.CloseAll();
        }

        static IEnumerator RunCar(AutoPilot pilot, PlayerAgent player)
        {
            Vehicle car = Nearest<Vehicle>(player);
            if (car == null)
            {
                pilot.Note("sem veículo no mapa");
                yield break;
            }
            player.motor.Teleport(car.transform.position - car.transform.right * 2.4f + Vector3.up * 0.4f, car.transform.eulerAngles.y + 90f);
            yield return new WaitForSeconds(1.5f);
            player.seat.RequestEnterRpc(car.NetworkObjectId);
            yield return Capture(pilot, "x10_no_carro", 2f);
            CheckOverlaps(pilot, "dirigindo");
        }

        static bool FindSpot(Vector3 at, out Vector3 spot)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 side = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 1.3f;
                spot = at + side + Vector3.up * 0.1f;
                if (!Physics.CheckCapsule(spot + Vector3.up * 0.5f, spot + Vector3.up * 1.5f, 0.35f, ~0, QueryTriggerInteraction.Ignore) && Physics.Raycast(spot + Vector3.up * 0.5f, Vector3.down, 1f, Layers.groundMask)) return true;
            }
            spot = at;
            return false;
        }

        static IEnumerator RunDoor(AutoPilot pilot, PlayerAgent player, UiRoot ui)
        {
            pilot.GoToBuildSite(player);
            yield return new WaitForSeconds(1.5f);
            pilot.BuildTestBase(player);
            yield return new WaitForSeconds(1f);
            ui.OpenBuildMenu();
            yield return null;
            foreach (UnityEngine.UI.Button tab in ui.buildMenu.GetComponentsInChildren<UnityEngine.UI.Button>())
            {
                if (tab.GetComponentInChildren<TMPro.TextMeshProUGUI>().text == "Metal") tab.onClick.Invoke();
            }
            yield return Capture(pilot, "x07_construcao_metal", 0.5f);
            CheckTexts(pilot, ui.buildMenu, "construção de metal");
            ui.CloseAll();
            player.buildTool.Cancel();
            Door door = Nearest<Door>(player);
            if (door == null) yield break;
            Vector3 outside = door.transform.position + door.transform.forward * 2.2f;
            player.motor.Teleport(new Vector3(outside.x, player.transform.position.y + 0.1f, outside.z), Quaternion.LookRotation(-door.transform.forward).eulerAngles.y);
            door.ServerInstallLock(DoorLockKind.Keypad, player);
            yield return new WaitForSeconds(0.7f);
            ui.OpenDoorLock(door);
            yield return Capture(pilot, "x08_cadeado", 0.6f);
            CheckTexts(pilot, ui.doorLock, "cadeado");
            ui.CloseAll();
            StructurePiece piece = door.structure;
            if (piece != null) piece.ApplyDamage(new DamageInfo(120f, piece.transform.position, Vector3.forward, DamageSource.Explosion));
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return Capture(pilot, "x09_vida_da_porta", 1.4f);
        }
    }
}
