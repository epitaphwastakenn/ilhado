using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Ilhado
{
    public enum GameButton
    {
        Jump,
        Reload,
        Interact,
        Inventory,
        Map,
        Chat,
        Pause,
        Perspective,
        Build,
        Drop,
        Flashlight,
        Group,
        Rotate,
        Hotbar1,
        Hotbar2,
        Hotbar3,
        Hotbar4,
        Hotbar5,
        Hotbar6,
        Hotbar7,
        Hotbar8,
        Hotbar9,
        LeanLeft,
        LeanRight,
        Prone,
        Launcher,
        Mark,
        Whistle
    }

    [NoAutoStaticsCleanup]
    public static partial class GameInput
    {
        public const int hotbarCount = 9;
        public const int buttonCount = (int)GameButton.Whistle + 1;
        const string escapePath = "<Keyboard>/escape";

        static InputAction moveAction;
        static InputAction lookMouseAction;
        static InputAction lookStickAction;
        static InputAction scrollAction;
        static InputAction sprintAction;
        static InputAction crouchAction;
        static InputAction fireAction;
        static InputAction aimAction;
        static InputAction acceptAction;
        static InputAction declineAction;
        static InputAction[] buttonActions;
        static bool ready;
        static int simulatedPresses;
        static int simulatedHolds;
        static int interactSpentFrame = -1;

        public static Vector2 simulatedMove;
        public static bool simulatedFire;
        public static int simulatedFireFrame = -10;
        public static bool simulatedAim;
        public static bool simulatedSprint;
        public static bool simulatedCrouch;
        public static float simulatedLean;

        public static bool gameplayEnabled => !UiFocus.gameplayBlocked;

        public static Vector2 move { get { Ensure(); return gameplayEnabled ? Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>() + simulatedMove, 1f) : Vector2.zero; } }
        public static Vector2 lookDelta { get { Ensure(); return gameplayEnabled ? lookMouseAction.ReadValue<Vector2>() : Vector2.zero; } }
        public static Vector2 lookStick { get { Ensure(); return gameplayEnabled ? lookStickAction.ReadValue<Vector2>() : Vector2.zero; } }
        public static float scroll { get { Ensure(); return gameplayEnabled ? scrollAction.ReadValue<Vector2>().y : 0f; } }
        public static bool sprintHeld { get { Ensure(); return gameplayEnabled && (sprintAction.IsPressed() || simulatedSprint); } }
        public static bool crouchHeld { get { Ensure(); return gameplayEnabled && (crouchAction.IsPressed() || simulatedCrouch); } }
        public static float leanAxis { get { Ensure(); return gameplayEnabled ? Mathf.Clamp((RawHeld(GameButton.LeanRight) ? 1f : 0f) - (RawHeld(GameButton.LeanLeft) ? 1f : 0f) + simulatedLean, -1f, 1f) : 0f; } }
        public static bool fireHeld { get { Ensure(); return gameplayEnabled && (fireAction.IsPressed() || simulatedFire); } }
        public static bool firePressed { get { Ensure(); return gameplayEnabled && (fireAction.WasPressedThisFrame() || Time.frameCount - simulatedFireFrame is 0 or 1); } }
        public static bool aimHeld { get { Ensure(); return gameplayEnabled && (aimAction.IsPressed() || simulatedAim); } }

        public static bool jumpPressed => GameplayPressed(GameButton.Jump);
        public static bool reloadPressed => GameplayPressed(GameButton.Reload);
        public static bool interactPressed => Time.frameCount != interactSpentFrame && GameplayPressed(GameButton.Interact);
        public static bool perspectivePressed => GameplayPressed(GameButton.Perspective);
        public static bool buildPressed => GameplayPressed(GameButton.Build);
        public static bool dropPressed => GameplayPressed(GameButton.Drop);
        public static bool flashlightPressed => GameplayPressed(GameButton.Flashlight);
        public static bool rotatePressed => GameplayPressed(GameButton.Rotate);
        public static bool pronePressed => GameplayPressed(GameButton.Prone);
        public static bool launcherPressed => GameplayPressed(GameButton.Launcher);
        public static bool whistlePressed => GameplayPressed(GameButton.Whistle);
        public static bool markHeld => gameplayEnabled && RawHeld(GameButton.Mark);

        public static bool inventoryPressed => UiPressed(GameButton.Inventory);
        public static bool mapPressed => UiPressed(GameButton.Map);
        public static bool chatPressed => UiPressed(GameButton.Chat);
        public static bool groupPressed => UiPressed(GameButton.Group);
        public static bool pausePressed => RawPressed(GameButton.Pause);

        public static bool HotbarPressed(int index)
        {
            if (index < 0 || index >= hotbarCount) return false;
            return GameplayPressed(GameButton.Hotbar1 + index);
        }

        public static bool RawPressed(GameButton button)
        {
            Ensure();
            int bit = 1 << (int)button;
            if ((simulatedPresses & bit) != 0)
            {
                simulatedPresses &= ~bit;
                return true;
            }
            return buttonActions[(int)button].WasPressedThisFrame();
        }

        public static bool RawHeld(GameButton button)
        {
            Ensure();
            return (simulatedHolds & 1 << (int)button) != 0 || buttonActions[(int)button].IsPressed();
        }

        static bool GameplayPressed(GameButton button)
        {
            if (!gameplayEnabled) return false;
            return RawPressed(button);
        }

        static bool UiPressed(GameButton button)
        {
            if (UiFocus.typing) return false;
            return RawPressed(button);
        }

        public static bool acceptPressed { get { Ensure(); return InvitePressed(acceptAction); } }
        public static bool declinePressed { get { Ensure(); return InvitePressed(declineAction); } }
        public static string acceptLabel => LabelOf(acceptAction);
        public static string declineLabel => LabelOf(declineAction);

        static bool InvitePressed(InputAction action) => action.WasPressedThisFrame() && !UiFocus.captive && !(UiFocus.isActive && action.activeControl != null && action.activeControl.device is Gamepad);

        public static void SpendInteract() => interactSpentFrame = Time.frameCount;

        public static void SimulatePress(GameButton button) => simulatedPresses |= 1 << (int)button;

        public static void SimulateHold(GameButton button, bool held)
        {
            if (held) simulatedHolds |= 1 << (int)button;
            else simulatedHolds &= ~(1 << (int)button);
        }

        public static void ClearSimulation()
        {
            simulatedHolds = 0;
            simulatedMove = Vector2.zero;
            simulatedFire = false;
            simulatedFireFrame = -10;
            simulatedAim = false;
            simulatedSprint = false;
            simulatedCrouch = false;
            simulatedLean = 0f;
            simulatedRise = false;
            simulatedPresses = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            DisposeActions();
            ClearSimulation();
            interactSpentFrame = -1;
            sessionKeys = null;
            usingPad = false;
            nameCache.Clear();
        }

        static void DisposeActions()
        {
            if (!ready) return;
            bindings.Clear();
            ready = false;
            foreach (InputAction action in new[] { moveAction, lookMouseAction, lookStickAction, scrollAction, sprintAction, crouchAction, fireAction, aimAction, acceptAction, declineAction }) action.Dispose();
            foreach (InputAction action in buttonActions) action.Dispose();
        }

        static void Ensure()
        {
            if (ready && moveAction.enabled) return;
            DisposeActions();
            ready = true;
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            moveAction.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            moveAction.AddBinding("<Gamepad>/leftStick");
            moveAction.Enable();
            lookMouseAction = Value("LookMouse", "<Mouse>/delta");
            lookStickAction = Value("LookStick", "<Gamepad>/rightStick");
            scrollAction = Value("Scroll", "<Mouse>/scroll");
            sprintAction = Button("Sprint", "<Keyboard>/leftShift", "<Gamepad>/leftStickPress");
            crouchAction = Button("Crouch", "<Keyboard>/c", "<Keyboard>/leftCtrl", "<Gamepad>/buttonEast");
            fireAction = Button("Fire", "<Mouse>/leftButton", "<Gamepad>/rightTrigger");
            aimAction = Button("Aim", "<Mouse>/rightButton", "<Gamepad>/leftTrigger");
            acceptAction = Button("GroupAccept", "<Keyboard>/y", "<Gamepad>/dpad/right");
            declineAction = Button("GroupDecline", "<Keyboard>/n", "<Gamepad>/leftShoulder");
            buttonActions = new InputAction[buttonCount];
            buttonActions[(int)GameButton.Jump] = Button("Jump", "<Keyboard>/space", "<Gamepad>/buttonSouth");
            buttonActions[(int)GameButton.Reload] = Button("Reload", "<Keyboard>/r", "<Gamepad>/buttonWest");
            buttonActions[(int)GameButton.Interact] = Button("Interact", "<Keyboard>/f", "<Gamepad>/buttonNorth");
            buttonActions[(int)GameButton.Inventory] = Button("Inventory", "<Keyboard>/tab", "<Keyboard>/i", "<Gamepad>/select");
            buttonActions[(int)GameButton.Map] = Button("Map", "<Keyboard>/m", "<Gamepad>/dpad/up");
            buttonActions[(int)GameButton.Chat] = Button("Chat", "<Keyboard>/enter", "<Keyboard>/t", "<Keyboard>/numpadEnter");
            buttonActions[(int)GameButton.Pause] = Button("Pause", escapePath, "<Gamepad>/start");
            buttonActions[(int)GameButton.Perspective] = Button("Perspective", "<Keyboard>/v", "<Gamepad>/rightStickPress");
            buttonActions[(int)GameButton.Build] = Button("Build", "<Keyboard>/b", "<Gamepad>/dpad/down");
            buttonActions[(int)GameButton.Drop] = Button("Drop", "<Keyboard>/g");
            buttonActions[(int)GameButton.Flashlight] = Button("Flashlight", "<Keyboard>/l");
            buttonActions[(int)GameButton.Group] = Button("Group", "<Keyboard>/p");
            buttonActions[(int)GameButton.Rotate] = Button("Rotate", "<Keyboard>/q", "<Gamepad>/rightShoulder");
            for (int i = 0; i < hotbarCount; i++) buttonActions[(int)GameButton.Hotbar1 + i] = Button("Hotbar" + (i + 1), "<Keyboard>/" + (i + 1), "<Keyboard>/numpad" + (i + 1));
            buttonActions[(int)GameButton.LeanLeft] = Button("LeanLeft", "<Keyboard>/q");
            buttonActions[(int)GameButton.LeanRight] = Button("LeanRight", "<Keyboard>/e");
            buttonActions[(int)GameButton.Prone] = Button("Prone", "<Keyboard>/z", "<Gamepad>/dpad/left");
            buttonActions[(int)GameButton.Launcher] = Button("Launcher", "<Keyboard>/x", "<Mouse>/middleButton");
            buttonActions[(int)GameButton.Mark] = Button("Mark", "<Keyboard>/h");
            buttonActions[(int)GameButton.Whistle] = Button("Whistle", "<Keyboard>/j");
            LoadBindings();
        }

        static InputAction Value(string name, string binding)
        {
            var action = new InputAction(name, InputActionType.Value, binding);
            action.Enable();
            return action;
        }

        static InputAction Button(string name, params string[] bindings)
        {
            var action = new InputAction(name, InputActionType.Button);
            int keys = 0;
            int pads = 0;
            foreach (string binding in bindings)
            {
                action.AddBinding(binding);
                if (binding.StartsWith(padPrefix)) pads++;
                else if (binding != escapePath) keys++;
            }
            if (keys > 0 && keys < keySlots) action.AddBinding(string.Empty);
            if (pads == 0) action.AddBinding(string.Empty, groups: padSlot);
            action.Enable();
            return action;
        }
    }
}
