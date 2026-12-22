using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Ilhado
{
    public static partial class AutoPilot6BASE
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BootGuest()
        {
            string[] args = Environment.GetCommandLineArgs();
            int role = Array.IndexOf(args, "-autopilot");
            if (role < 0 || role + 1 >= args.Length || args[role + 1] != "client" || Array.IndexOf(args, "-base6Mp") < 0) return;
            var holder = new GameObject("[BaseConvidado]");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<BaseGuest>();
        }

        static void Call(object target, string method, params object[] values)
        {
            MethodInfo found = target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            found.Invoke(target, values);
        }

        [DefaultExecutionOrder(1000)]
        sealed class BaseGuest : MonoBehaviour
        {
            bool started;

            void Update()
            {
                PlayerAgent local = Game.localPlayer;
                AutoPilot owner = FindAnyObjectByType<AutoPilot>();
                if (started || local == null || owner == null || !Game.worldReady) return;
                started = true;
                StartCoroutine(Act(owner, local));
            }

            static StructurePiece Named(Func<StructurePiece, bool> match) => Game.building.structures.FirstOrDefault(match);

            IEnumerator Act(AutoPilot owner, PlayerAgent local)
            {
                int notices = 0;
                string lastNotice = string.Empty;
                GameEvents.notified += (text, color) =>
                {
                    if (!text.Contains("erritório")) return;
                    notices++;
                    lastNotice = text;
                };
                yield return new WaitForSecondsRealtime(6f);
                StructurePiece late = Named(piece => piece.kind == PieceKind.Window && piece.tier == BuildTier.Metal);
                string shown = late != null ? string.Join(",", late.levelParts.Zip(late.partLevels, (part, level) => part.activeSelf ? level + 1 : 0).Where(level => level > 0)) : "sem peça";
                owner.Note($"quem chega depois vê: nível {(late != null ? late.shownLevel : 0)}, vida {(late != null ? late.health.Value : 0f):0}/{(late != null ? late.fullHealth : 0f):0}, visuais ativos [{shown}]");
                StructurePiece wall = null;
                yield return new WaitUntil(() => local.weapon.heldItem != null && local.weapon.heldItem.id == "martelo" && (wall = Named(piece => piece.kind == PieceKind.Wall && BuildingSystem.SameName(piece.ownerDisplayName, local.displayName))) != null);
                for (int step = 0; step < 2; step++)
                {
                    for (int i = 0; i < 300 && !local.buildTool.canUpgrade; i++)
                    {
                        AutoPilot4B.LookAt(local, wall.transform.position + Vector3.up * 1.4f);
                        yield return null;
                    }
                    owner.Note($"mirando na parede: pode={local.buildTool.canUpgrade} {local.buildTool.upgradeReason}");
                    Call(local.buildTool, "UpgradeRpc", new NetworkObjectReference(wall.NetworkObject), default(RpcParams));
                    yield return new WaitForSecondsRealtime(1.2f);
                    owner.Note($"depois do pedido: nível {wall.shownLevel}, vida {wall.health.Value:0}/{wall.fullHealth:0}");
                }
                StructurePiece bed = Named(piece => piece.bed != null);
                owner.Note($"cama: \"{bed.bed.GetPrompt(local)}\" pode={bed.bed.CanInteract(local)}");
                Call(bed.bed, "AssignRpc", default(RpcParams));
                yield return new WaitForSecondsRealtime(0.6f);
                StructurePiece doorway = Named(piece => piece.kind == PieceKind.Doorway);
                Vector3 front = doorway.transform.position - doorway.transform.forward * 2.4f;
                front.y += 0.1f;
                local.motor.Teleport(front, doorway.transform.eulerAngles.y);
                yield return new WaitForSecondsRealtime(1.2f);
                Call(local.buildTool, "PlaceRpc", Game.building.catalog.IndexOf("porta_metal"), doorway.transform.position, doorway.transform.rotation, default(RpcParams));
                yield return new WaitForSecondsRealtime(0.8f);
                Call(local.buildTool, "PlaceRpc", Game.building.catalog.IndexOf("parede_madeira"), doorway.transform.position + Vector3.up * storey, doorway.transform.rotation, default(RpcParams));
                yield return new WaitForSecondsRealtime(0.8f);
                owner.Note($"avisos de território: {notices}, último \"{lastNotice}\"");
            }
        }

        static IEnumerator Together()
        {
            AutoPilot5ST.FreezeEnemies();
            site = AutoPilot4G.TestSite() + Vector3.up * 0.4f;
            Game.world.pvp.Value = true;
            Spawn("fundacao_metal", site, 0f, null, 2);
            Spawn("janela_metal", site + new Vector3(0f, 0f, half), 0f, null, 2);
            StructurePiece doorway = Spawn("batente_metal", site + new Vector3(0f, 0f, -half), 0f, null, 1);
            StructurePiece bed = Spawn("cama", site + new Vector3(0.6f, 0f, 0.2f), 0f);
            Spawn("bandeira", site + new Vector3(-0.7f, 0f, 0.6f), 0f);
            float limit = 150f;
            while (Game.players.Count(other => other.isIdentified) < 2 && limit > 0f)
            {
                limit -= 0.5f;
                yield return Wait(0.5f);
            }
            yield return Wait(2f);
            PlayerAgent guest = Game.players.FirstOrDefault(other => other != player && other.isIdentified);
            Check("cliente conectado", guest != null, guest != null ? guest.displayName : string.Empty);
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            Vector3 field = Ground(site + new Vector3(0f, 0f, -48f));
            StructurePiece wall = Spawn("parede_metal", field + Vector3.up * 0.1f, 0f, guest.displayName);
            guest.ServerTeleport(Ground(field + new Vector3(0f, 0f, -2.4f)) + Vector3.up * 0.1f, 0f);
            yield return Wait(1.5f);
            guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("martelo"), 1));
            guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("metal"), 100));
            guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("metal"), 100));
            yield return Wait(0.5f);
            for (int slot = 1; slot <= 5 && (guest.weapon.heldItem == null || guest.weapon.heldItem.id != "martelo"); slot++)
            {
                guest.inventory.ServerSelect((byte)slot);
                yield return Wait(0.3f);
            }
            Check("martelo na mão do cliente", guest.weapon.heldItem != null && guest.weapon.heldItem.id == "martelo");
            limit = 60f;
            while (wall.level.Value < 2 && limit > 0f)
            {
                limit -= 0.25f;
                yield return Wait(0.25f);
            }
            int left = guest.inventory.ServerCount(Game.items.IndexOf("metal"));
            Check("cliente sobe a parede dele até o nível 3", wall.level.Value == 2 && left == 200 - 178, $"nível {wall.shownLevel}, metal restante {left}");
            guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("madeira"), 100));
            guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("metal"), 60));
            limit = 40f;
            while (!Game.building.structures.Any(piece => piece.kind == PieceKind.Door) && limit > 0f)
            {
                limit -= 0.25f;
                yield return Wait(0.25f);
            }
            yield return Wait(4f);
            Check("cliente não toma a minha cama", BuildingSystem.SameName(bed.bed.assignedName, player.displayName), bed.bed.assignedName);
            StructurePiece door = Game.building.structures.FirstOrDefault(piece => piece.kind == PieceKind.Door);
            Check("cliente põe a porta dele no meu batente, dentro do meu território", door != null && BuildingSystem.SameName(door.ownerDisplayName, guest.displayName) && !door.door.IsAllowed(player), door != null ? door.ownerDisplayName : "sem porta");
            Check("mas não põe parede no meu território", Game.building.structures.Count(piece => piece.kind == PieceKind.Wall) == 1 && doorway.isAlive);
            yield return Wait(2f);
        }
    }
}
