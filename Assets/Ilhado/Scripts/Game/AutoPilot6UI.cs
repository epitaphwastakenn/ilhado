using System;
using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace Ilhado
{
    public partial class AutoPilot
    {
        public void Conclude(string reason) => Finish(reason);

        public void GoToBuildSite(PlayerAgent player) => TeleportToBuildSite(player);

        public void BuildTestBase(PlayerAgent player) => BuildBase(player);

        public void CallBoss(PlayerAgent player) => SpawnBoss(player);

        public void KillPlayer(PlayerAgent player) => KillLocal(player);
    }

    [NoAutoStaticsCleanup]
    public static partial class AutoPilot6UI
    {
        static int passed;
        static int failed;
        static Mouse mouse;
        static Keyboard keyboard;
        static Gamepad pad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
            mouse = null;
            keyboard = null;
            pad = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            if (!Has("-autopilot")) return;
            RegisterExtra();
            RegisterFinal();
            if (!Has("-uiMenu") && !Has("-uiGame")) return;
            GameInput.KeepBindingsInSession();
            AutoPilot.RegisterMode("uiGame", (pilot, player, t) => { if (t > 1f && pilot.Once("uiGame")) pilot.StartCoroutine(RunGame(pilot, player)); });
            if (!Has("-uiMenu")) return;
            var host = new GameObject("[Menu UI]");
            UnityEngine.Object.DontDestroyOnLoad(host);
            host.AddComponent<MenuTour>();
        }

        class MenuTour : MonoBehaviour
        {
            bool taken;

            void Update()
            {
                var pilot = FindAnyObjectByType<AutoPilot>();
                if (taken || pilot == null || Game.ui == null || Time.unscaledTime < 2f) return;
                bool drawn = SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
                if (drawn && (Game.pixels == null || Game.pixels.screenCamera == null || Game.pixels.screenCamera.targetTexture == null)) return;
                taken = true;
                pilot.enabled = false;
                StartCoroutine(RunMenu(pilot));
            }
        }

        static bool Has(string flag) => Array.IndexOf(Environment.GetCommandLineArgs(), flag) >= 0;

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void AddDevices()
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            mouse = InputSystem.AddDevice<Mouse>("TesteMouse");
            keyboard = InputSystem.AddDevice<Keyboard>("TesteTeclado");
        }

        static IEnumerator Tap(Key key)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(keyboard, new KeyboardState());
            yield return null;
            yield return null;
        }

        static IEnumerator Click(Component target)
        {
            if (target == null) yield break;
            Vector2 at = RectTransformUtility.WorldToScreenPoint(InventoryUi.EventCamera(target), target.transform.TransformPoint(((RectTransform)target.transform).rect.center));
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at }.WithButton(MouseButton.Left));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(mouse, new MouseState { position = at });
            yield return null;
            yield return null;
        }

        static GameInput.Binding Find(string label, int slot = 0, bool gamepad = false)
        {
            foreach (GameInput.Binding binding in GameInput.Bindings) if (binding.label == label && binding.slot == slot && binding.pad == gamepad) return binding;
            return null;
        }

        static Button SlotButton(string label, int slot)
        {
            foreach (OptionPage page in new[] { Game.ui.settings.PageOf(SettingsPage.Keys), Game.ui.settings.PageOf(SettingsPage.Pad) })
            {
                if (!page.isShown) continue;
                foreach (OptionRow row in page.rows)
                {
                    if (row.label.text != label) continue;
                    UiCoreStyle.Reveal(page.scroll, row.rect, 30f);
                    Canvas.ForceUpdateCanvases();
                    return row.control.Find("Key" + slot).GetComponent<Button>();
                }
            }
            return null;
        }

        static Button Named(Transform parent, string name)
        {
            foreach (Button button in parent.GetComponentsInChildren<Button>()) if (button.name == name) return button;
            return null;
        }

        static IEnumerator RunMenu(AutoPilot pilot)
        {
            UiRoot ui = Game.ui;
            AddDevices();
            ui.ShowMainMenu();
            yield return new WaitForSecondsRealtime(1.6f);
            pilot.Shot("m00_inicio");
            Named(ui.mainMenu.transform, "Host").onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("m01_hospedar");
            Named(ui.mainMenu.transform, "Join").onClick.Invoke();
            yield return new WaitForSecondsRealtime(0.6f);
            pilot.Shot("m02_entrar");
            ui.mainMenu.Back();
            yield return new WaitForSecondsRealtime(0.4f);
            ui.OpenSettings();
            foreach (SettingsPage page in new[] { SettingsPage.Game, SettingsPage.Video, SettingsPage.Sound, SettingsPage.Keys, SettingsPage.Pad })
            {
                ui.settings.ShowPage(page);
                yield return new WaitForSecondsRealtime(0.35f);
                pilot.Shot("m1" + (int)page + "_config_" + page);
            }
            ui.settings.PageOf(SettingsPage.Video).scroll.verticalNormalizedPosition = 0f;
            yield return TestKeys(pilot);
            ui.settings.Close();
            yield return new WaitForSecondsRealtime(0.4f);
            ui.Confirm("Apagar mundo?", "\"Ilha dos Amigos\" será apagado para sempre, com todas as bases e inventários.", "Apagar", null);
            yield return new WaitForSecondsRealtime(0.4f);
            pilot.Shot("m30_dialogo");
            ui.dialog.Close();
            ui.OpenCreator();
            yield return new WaitForSecondsRealtime(2.5f);
            pilot.Shot("m40_personagem");
            for (int i = 1; i < ui.creator.sections.Length; i++)
            {
                ui.creator.ShowSection(i);
                yield return new WaitForSecondsRealtime(1.2f);
                pilot.Shot("m4" + i + "_personagem");
            }
            ui.creator.Close();
            pilot.Note($"resultado uiMenu: {passed} OK, {failed} falhas");
            yield return null;
            pilot.Conclude("ok");
        }

        static IEnumerator TestKeys(AutoPilot pilot)
        {
            SettingsScreen settings = Game.ui.settings;
            settings.ShowPage(SettingsPage.Keys);
            yield return null;
            yield return Click(SlotButton("Interagir", 0));
            Check(pilot, settings.editingBindings, "clicar numa tecla começa a esperar outra");
            pilot.Shot("m20_esperando");
            yield return Tap(Key.E);
            Check(pilot, settings.keyEditor.isAsking && Find("Interagir").path == "<Keyboard>/f", "tecla ocupada pergunta antes: " + settings.keyEditor.askText);
            yield return new WaitForSecondsRealtime(0.2f);
            pilot.Shot("m21_ocupada");
            yield return Tap(Key.Escape);
            Check(pilot, !settings.keyEditor.isAsking && settings.isOpen && Find("Interagir").path == "<Keyboard>/f", "Esc cancela a pergunta sem fechar a tela");
            yield return Click(SlotButton("Interagir", 0));
            yield return Tap(Key.E);
            yield return Click(Named(settings.transform, "Accept"));
            Check(pilot, Find("Interagir").path == "<Keyboard>/e" && Find("Inclinar para a direita").path == "<Keyboard>/f" && !GameInput.RepairBindings(), $"trocar: interagir={Find("Interagir").display} inclinar={Find("Inclinar para a direita").display}");
            yield return new WaitForSecondsRealtime(0.15f);
            pilot.Shot("m22_trocada");
            yield return Click(SlotButton("Pular", 1));
            Mouse seen = mouse;
            Vector2 at = seen.position.ReadValue();
            InputSystem.QueueStateEvent(seen, new MouseState { position = at }.WithButton(MouseButton.Forward));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(seen, new MouseState { position = at });
            yield return null;
            yield return null;
            Check(pilot, Find("Pular", 1).path == "<Mouse>/forwardButton" && Find("Pular").path == "<Keyboard>/space", "segunda tecla vazia aceita botão do mouse: " + Find("Pular", 1).display);
            yield return Click(SlotButton("Lanterna", 1));
            yield return Click(SlotButton("Lanterna", 1));
            Check(pilot, settings.keyEditor.isAsking, "botão esquerdo do mouse já é Atirar e pergunta: " + settings.keyEditor.askText);
            yield return Click(Named(settings.transform, "Accept"));
            yield return new WaitForSecondsRealtime(0.2f);
            Check(pilot, !settings.editingBindings && Find("Lanterna", 1).path == "<Mouse>/leftButton" && Find("Atirar").isEmpty, "atribuir o botão esquerdo não reabre a espera");
            pilot.Shot("m23_mouse_esquerdo");
            yield return Click(SlotButton("Lanterna", 0));
            yield return Tap(Key.Delete);
            Check(pilot, Find("Lanterna").isEmpty && !Find("Lanterna", 1).isEmpty, "Delete deixa sem tecla");
            yield return Click(SlotButton("Mapa", 0));
            yield return Tap(Key.F5);
            Check(pilot, settings.editingBindings && Find("Mapa").path == "<Keyboard>/m", "F5 é recusada e continua esperando");
            yield return Tap(Key.Enter);
            Check(pilot, settings.keyEditor.isAsking && settings.keyEditor.askText.Contains("Chat"), "Enter pode ser escolhida e avisa o conflito: " + settings.keyEditor.askText);
            yield return Tap(Key.Escape);
            string kept = Find("Interagir").path + Find("Lanterna", 1).path + Find("Lanterna").path;
            GameInput.ReloadBindings();
            yield return null;
            Check(pilot, kept == Find("Interagir").path + Find("Lanterna", 1).path + Find("Lanterna").path, "teclas voltam iguais ao reabrir o jogo");
            settings.ShowPage(SettingsPage.Keys);
            yield return null;
            Transform line = SlotButton("Interagir", 0).transform.parent;
            yield return Click(Named(line, "Reset"));
            Check(pilot, settings.keyEditor.isAsking, "restaurar uma tecla ocupada também pergunta");
            yield return Click(Named(settings.transform, "Accept"));
            Check(pilot, !Find("Interagir").changed && !Find("Inclinar para a direita").changed, "restaurar uma ação devolve a tecla da outra");
            pad = InputSystem.AddDevice<Gamepad>("TesteControle");
            settings.ShowPage(SettingsPage.Pad);
            yield return new WaitForSecondsRealtime(0.3f);
            pilot.Shot("m24_controle");
            yield return Click(SlotButton("Largar ou demolir", 0));
            yield return PadTap(GamepadButton.LeftStick);
            Check(pilot, settings.keyEditor.isAsking, "botão do controle ocupado pergunta: " + settings.keyEditor.askText);
            yield return Click(Named(settings.transform, "Accept"));
            Check(pilot, Find("Largar ou demolir", 0, true).path == "<Gamepad>/leftStickPress" && Find("Correr", 0, true).isEmpty, "largar agora existe no controle: " + Find("Largar ou demolir", 0, true).display);
            yield return PadTap(GamepadButton.South);
            Check(pilot, GameInput.usingPad && GameInput.KeyLabel(GameButton.Reload) == "X", "textos mostram o botão do controle: " + GameInput.KeyLabel(GameButton.Reload));
            GameInput.ResetBindings();
            InputSystem.RemoveDevice(pad);
            yield return Tap(Key.K);
            Check(pilot, !GameInput.usingPad && GameInput.KeyLabel(GameButton.Reload) == "R", "textos voltam para o teclado");
            settings.ShowPage(SettingsPage.Keys);
            settings.PageOf(SettingsPage.Keys).scroll.verticalNormalizedPosition = 0f;
            yield return new WaitForSecondsRealtime(0.3f);
            pilot.Shot("m25_teclas_fim");
        }

        static IEnumerator PadTap(GamepadButton button)
        {
            InputSystem.QueueStateEvent(pad, new GamepadState().WithButton(button));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(pad, new GamepadState());
            yield return null;
            yield return null;
        }
    }
}
