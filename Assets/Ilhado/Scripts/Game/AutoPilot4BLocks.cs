using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4BLocks
    {
        const string code = "4821";

        static readonly MethodInfo toggle = typeof(Door).GetMethod("ToggleRpc", BindingFlags.Instance | BindingFlags.NonPublic);
        static int failures;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            failures = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register() => AutoPilot.RegisterMode("lockTest", Run);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-lockTest") < 0) return;
            var go = new GameObject("[LockGuest]");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<Guest>().StartCoroutine(GuestFlow());
        }

        sealed class Guest : MonoBehaviour
        {
        }

        static IEnumerator GuestFlow()
        {
            while (Game.localPlayer == null || !Game.worldReady || Game.session == null || Game.session.state != SessionState.InGame) yield return null;
            if (Game.isServer) yield break;
            yield return Wait(1f);
            AutoPilot pilot = Object.FindAnyObjectByType<AutoPilot>();
            pilot.enabled = false;
            GameInput.ClearSimulation();
            yield return ClientFlow(pilot, Game.localPlayer);
            pilot.enabled = true;
            pilot.Leave();
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 1.5f && pilot.Once("lockFlow")) pilot.StartCoroutine(HostFlow(pilot, player));
            if (t > 210f) pilot.Leave();
        }

        static void Expect(AutoPilot pilot, bool ok, string text)
        {
            if (!ok) failures++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static StructurePiece Spawn(PlayerAgent player, string id, Vector3 position, float yaw)
        {
            BuildPiece piece = Game.building.catalog.Find(id);
            var state = new StructureSave { pieceId = id, position = position, rotation = Quaternion.Euler(0f, yaw, 0f), health = piece.maxHealth, ownerName = player.displayName, groupId = player.groupId.Value };
            return Game.building.ServerSpawn(piece, state, true);
        }

        static void Stand(PlayerAgent player, StructurePiece piece)
        {
            Vector3 feet = piece.transform.position - piece.transform.forward * 1.5f + Vector3.up * 0.1f;
            player.motor.Teleport(feet, piece.transform.eulerAngles.y);
        }

        static void Toggle(Door door) => toggle.Invoke(door, new object[] { default(RpcParams) });

        static Door FindDoor(BuildTier tier, int order)
        {
            var doors = new List<StructurePiece>();
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece != null && piece.isAlive && piece.door != null && piece.tier == tier) doors.Add(piece);
            }
            doors.Sort((a, b) => a.NetworkObjectId.CompareTo(b.NetworkObjectId));
            return order < doors.Count ? doors[order].door : null;
        }

        static StructurePiece FindKind(PieceKind kind)
        {
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece != null && piece.isAlive && piece.kind == kind) return piece;
            }
            return null;
        }

        static int CountKind(PieceKind kind)
        {
            int total = 0;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece != null && piece.isAlive && piece.kind == kind) total++;
            }
            return total;
        }

        static PlayerAgent Other(PlayerAgent player)
        {
            foreach (PlayerAgent other in Game.players)
            {
                if (other != null && other != player) return other;
            }
            return null;
        }

        static IEnumerator HostFlow(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            AutoPilot4B.ChooseSite(pilot, player, 0);
            yield return Wait(1f);
            Vector3 origin = AutoPilot4B.At(0f, 0.3f, 0f);
            string[] ids = { "porta_madeira", "porta_madeira", "porta_madeira", "porta_pedra", "porta_metal" };
            for (int i = 0; i < ids.Length; i++)
            {
                Spawn(player, i == 3 ? "batente_pedra" : i == 4 ? "batente_metal" : "batente_madeira", origin + Vector3.right * (i * 3f), 0f);
                Spawn(player, ids[i], origin + Vector3.right * (i * 3f), 0f);
            }
            Vector3 hut = origin + Vector3.forward * 9f;
            Spawn(player, "fundacao_madeira", hut, 0f);
            Spawn(player, "parede_madeira", hut + Vector3.forward * BuildingSystem.halfCell, 0f);
            Spawn(player, "parede_madeira", hut + Vector3.right * BuildingSystem.halfCell, 90f);
            Door padlock = FindDoor(BuildTier.Wood, 1);
            Door keypad = FindDoor(BuildTier.Wood, 2);
            padlock.ServerInstallLock(DoorLockKind.Padlock, player);
            keypad.ServerInstallLock(DoorLockKind.Keypad, player);
            Stand(player, keypad.structure);
            yield return Wait(0.6f);
            keypad.RequestCodeRpc(BuildingSystem.ToFixed32(code));
            yield return Wait(0.5f);
            Expect(pilot, keypad.lockHasCode.Value, "anfitrião definiu o código do teclado");
            Game.ui.CloseAll();
            Game.groups.inviteReceived += (id, inviter) => Game.groups.RequestAcceptRpc(id);
            float limit = Time.realtimeSinceStartup + 120f;
            while (Other(player) == null && Time.realtimeSinceStartup < limit) yield return null;
            PlayerAgent guest = Other(player);
            Expect(pilot, guest != null, "visitante entrou depois das trancas prontas");
            if (guest == null) yield break;
            DebugCheats.Give(guest, "machado", 1);
            while (player.groupId.Value == 0 && Time.realtimeSinceStartup < limit) yield return null;
            Expect(pilot, player.groupId.Value != 0, "anfitrião no grupo " + player.groupId.Value);
            yield return Wait(9f);
            Stand(player, padlock.structure);
            yield return Wait(0.5f);
            padlock.RequestShareRpc(true);
            yield return Wait(4f);
            Door plain = FindDoor(BuildTier.Wood, 0);
            Stand(player, plain.structure);
            DebugCheats.Give(player, Door.padlockId, 1);
            yield return Wait(0.5f);
            bool found = FindItem(player, Door.padlockId, out ItemLocation from);
            string reason = "item não encontrado";
            Expect(pilot, found && Game.building.ServerPlaceLock(player, from, plain, out reason), "anfitrião instalou o cadeado do inventário na porta comum " + reason);
            Expect(pilot, !FindItem(player, Door.padlockId, out _), "o cadeado saiu do inventário");
            Game.ui.CloseAll();
            yield return Wait(5f);
            Door stone = FindDoor(BuildTier.Stone, 0);
            stone.ServerInstallLock(DoorLockKind.Padlock, guest);
            Expect(pilot, stone.IsAllowed(guest) && !stone.IsAllowed(player), "cadeado do visitante na porta de pedra do anfitrião só abre para o visitante");
            FindKind(PieceKind.Foundation).ServerDestroy(false);
            yield return Wait(6f);
            Expect(pilot, stone.isLocked && stone.IsLockOwner(player) && stone.IsAllowed(player), "visitante saiu do grupo: o cadeado dele passou para o dono da porta (" + stone.lockOwnerName + ")");
            Expect(pilot, guest == null || !stone.IsAllowed(guest), "visitante fora do grupo não abre mais a porta de pedra");
            padlock.RequestRemoveRpc();
            Stand(player, padlock.structure);
            yield return Wait(0.8f);
            padlock.RequestRemoveRpc();
            yield return Wait(0.6f);
            Expect(pilot, !padlock.isLocked && FindItem(player, Door.padlockId, out _), "dono retirou o cadeado e recebeu o item de volta");
            while (Other(player) != null && Time.realtimeSinceStartup < limit + 60f) yield return null;
            pilot.Note("FALHAS=" + failures);
            pilot.Leave();
        }

        static bool FindItem(PlayerAgent player, string id, out ItemLocation location)
        {
            ushort item = Game.items.IndexOf(Game.items.Find(id));
            for (InventoryPage page = InventoryPage.Hands; page <= InventoryPage.Backpack; page++)
            {
                InventoryModel.Grid grid = player.inventory.model.Page(page);
                for (int i = 0; grid != null && i < grid.items.Count; i++)
                {
                    if (grid.items[i].stack.item != item) continue;
                    location = ItemLocation.AtPage(page, grid.items[i].x, grid.items[i].y);
                    return true;
                }
            }
            location = default;
            return false;
        }

        static IEnumerator Try(PlayerAgent player, Door door, bool expected, string label, AutoPilot pilot)
        {
            Stand(player, door.structure);
            yield return Wait(0.8f);
            bool before = door.open.Value;
            Toggle(door);
            yield return Wait(0.9f);
            bool changed = door.open.Value != before;
            Expect(pilot, changed == expected && door.IsAllowed(player) == expected, label + (changed ? ": abriu" : ": não abriu"));
            if (!changed) yield break;
            Toggle(door);
            yield return Wait(0.6f);
        }

        static IEnumerator ClientFlow(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.realtimeSinceStartup + 40f;
            while (FindDoor(BuildTier.Metal, 0) == null && Time.realtimeSinceStartup < limit) yield return null;
            yield return Wait(1f);
            Door plain = FindDoor(BuildTier.Wood, 0);
            Door padlock = FindDoor(BuildTier.Wood, 1);
            Door keypad = FindDoor(BuildTier.Wood, 2);
            Door stone = FindDoor(BuildTier.Stone, 0);
            Door metal = FindDoor(BuildTier.Metal, 0);
            if (plain == null || padlock == null || keypad == null || stone == null || metal == null)
            {
                Expect(pilot, false, "visitante não recebeu as portas");
                yield break;
            }
            Expect(pilot, padlock.padlockModels[0].activeSelf && !padlock.keypadModels[0].activeSelf, "quem entra depois vê o cadeado na porta");
            Expect(pilot, keypad.keypadModels[0].activeSelf && keypad.lockHasCode.Value, "quem entra depois vê o teclado com código");
            yield return Try(player, plain, true, "sem grupo, porta de madeira sem tranca", pilot);
            yield return Try(player, stone, false, "sem grupo, porta de pedra", pilot);
            yield return Try(player, metal, false, "sem grupo, porta de metal", pilot);
            yield return Try(player, padlock, false, "sem grupo, porta de madeira com cadeado", pilot);
            yield return Try(player, keypad, false, "sem código, porta com teclado", pilot);
            keypad.Interact(player);
            yield return Wait(0.3f);
            Expect(pilot, Game.ui.doorLock.isOpen && Game.ui.doorLock.isTypingCode, "interagir na porta com teclado abre a tela do código");
            float health = player.vitals.health.Value;
            keypad.RequestEnterRpc(BuildingSystem.ToFixed32("0000"));
            yield return Wait(1f);
            Expect(pilot, !keypad.open.Value && player.vitals.health.Value < health - 1f, $"código errado: porta fechada, vida {health:0.0} -> {player.vitals.health.Value:0.0}");
            keypad.RequestEnterRpc(BuildingSystem.ToFixed32(code));
            yield return Wait(1f);
            Expect(pilot, keypad.open.Value && !Game.ui.doorLock.isOpen, "código certo abre a porta e fecha a tela");
            Toggle(keypad);
            yield return Wait(0.5f);
            yield return Try(player, keypad, true, "depois do código certo, a porta lembra do visitante", pilot);
            stone.RequestShareRpc(true);
            keypad.RequestCodeRpc(BuildingSystem.ToFixed32("1111"));
            keypad.RequestRemoveRpc();
            yield return Wait(0.8f);
            Expect(pilot, keypad.isLocked && keypad.IsAllowed(player), "visitante não consegue trocar o código nem retirar a tranca dos outros");
            Game.groups.RequestCreateGroupRpc();
            yield return Wait(0.8f);
            PlayerAgent host = Other(player);
            Game.groups.RequestInviteRpc(host.OwnerClientId);
            limit = Time.realtimeSinceStartup + 15f;
            while (host.groupId.Value != player.groupId.Value && Time.realtimeSinceStartup < limit) yield return null;
            yield return Wait(1f);
            yield return Try(player, stone, true, "no grupo, porta de pedra do anfitrião", pilot);
            yield return Try(player, metal, true, "no grupo, porta de metal do anfitrião", pilot);
            yield return Try(player, padlock, false, "no grupo, cadeado sem 'grupo pode abrir'", pilot);
            limit = Time.realtimeSinceStartup + 20f;
            while (!padlock.lockShared.Value && Time.realtimeSinceStartup < limit) yield return null;
            yield return Try(player, padlock, true, "no grupo, cadeado com 'grupo pode abrir'", pilot);
            limit = Time.realtimeSinceStartup + 20f;
            while (!plain.isLocked && Time.realtimeSinceStartup < limit) yield return null;
            Expect(pilot, plain.padlockModels[0].activeSelf, "cadeado instalado ao vivo aparece para o visitante");
            yield return Try(player, plain, false, "porta comum que ganhou cadeado", pilot);
            limit = Time.realtimeSinceStartup + 20f;
            while (CountKind(PieceKind.Foundation) > 0 && Time.realtimeSinceStartup < limit) yield return null;
            yield return Wait(2f);
            Expect(pilot, CountKind(PieceKind.Foundation) == 0 && CountKind(PieceKind.Wall) == 2, "fundação destruída no visitante, paredes em pé: " + CountKind(PieceKind.Wall));
            Game.groups.RequestLeaveRpc();
            yield return Wait(1.5f);
            yield return Try(player, stone, false, "fora do grupo de novo, porta de pedra com o cadeado que era dele", pilot);
            yield return Chop(pilot, player, "machado na parede de madeira de outro jogador", 2f);
            pilot.Note("FALHAS=" + failures);
        }

        static IEnumerator Chop(AutoPilot pilot, PlayerAgent player, string label, float expected)
        {
            StructurePiece wall = FindKind(PieceKind.Wall);
            Stand(player, wall);
            GameInput.SimulatePress(GameButton.Hotbar2);
            float until = Time.realtimeSinceStartup + 1.6f;
            while (Time.realtimeSinceStartup < until)
            {
                AutoPilot4B.LookAt(player, wall.transform.position + Vector3.up * 1.5f);
                yield return null;
            }
            float before = wall.health.Value;
            until = Time.realtimeSinceStartup + 0.2f;
            while (Time.realtimeSinceStartup < until)
            {
                GameInput.simulatedFire = true;
                yield return null;
            }
            GameInput.simulatedFire = false;
            yield return Wait(1.3f);
            string held = player.weapon.heldItem != null ? player.weapon.heldItem.id : "mãos vazias";
            Expect(pilot, Mathf.Abs(before - wall.health.Value - expected) < 0.001f, $"{label} ({held}): tirou {before - wall.health.Value:0.##}");
        }
    }
}
