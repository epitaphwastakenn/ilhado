using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BootVisitor()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int role = System.Array.IndexOf(args, "-autopilot");
            if (role < 0 || role + 1 >= args.Length || args[role + 1] != "client" || System.Array.IndexOf(args, "-luzVisita") < 0) return;
            var holder = new GameObject("[LuzVisita]");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<Visitor>();
        }

        static List<BaseLight> LampsByX()
        {
            var lamps = new List<BaseLight>();
            foreach (StructurePiece piece in Game.building.structures) if (piece.lamp != null && piece.pieceId == "tocha_chao") lamps.Add(piece.lamp);
            lamps.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            return lamps;
        }

        static BaseLight LampOf(string owner)
        {
            foreach (StructurePiece piece in Game.building.structures) if (piece.lamp != null && piece.isAlive && piece.pieceId == "tocha_parede" && BuildingSystem.SameName(piece.ownerDisplayName, owner)) return piece.lamp;
            return null;
        }

        [DefaultExecutionOrder(1000)]
        sealed class Visitor : MonoBehaviour
        {
            bool started;

            void Update()
            {
                GameInput.simulatedMove = Vector2.zero;
                PlayerAgent local = Game.localPlayer;
                AutoPilot owner = FindAnyObjectByType<AutoPilot>();
                if (started || local == null || owner == null || !Game.worldReady || Game.building == null) return;
                started = true;
                StartCoroutine(Act(owner, local));
            }

            static void Send(object target, string method, params object[] values) => target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).Invoke(target, values);

            static IEnumerator Act(AutoPilot owner, PlayerAgent local)
            {
                while (LampsByX().Count < 3) yield return null;
                yield return new WaitForSecondsRealtime(1f);
                List<BaseLight> lamps = LampsByX();
                owner.Note($"quem chega depois vê: {lamps[0].lit.Value} {lamps[1].lit.Value} {lamps[2].lit.Value} (esperado False True True), chama da apagada={lamps[0].litParts.activeSelf}");
                Vector3 site = lamps[1].transform.position - new Vector3(0f, 0f, 0.9f);
                ushort item = Game.items.IndexOf("tocha_parede");
                ItemLocation where = ItemLocation.none;
                while (!local.inventory.model.TryFind(item, out where, out _)) yield return null;
                BuildPiece piece = Game.data.buildCatalog.Find("tocha_parede");
                for (int attempt = 0; attempt < 5 && LampOf(local.displayName) == null; attempt++)
                {
                    local.motor.Teleport(site + new Vector3(0f, 0.05f, -0.6f), 0f);
                    yield return new WaitForSecondsRealtime(1f);
                    Vector3 eyes = local.eyePosition;
                    Vector3 target = site + new Vector3(0.8f, 1.6f, 1.5f);
                    bool snaps = Game.building.TrySnap(piece, new Ray(eyes, (target - eyes).normalized), 0f, out Vector3 position, out Quaternion rotation);
                    bool valid = Game.building.ValidatePlacement(piece, position, rotation, local, false, out string reason);
                    owner.Note($"convidado mira na parede: encaixa={snaps} vale={valid} {reason}");
                    if (snaps && valid) Send(local.buildTool, "PlaceItemRpc", where, position, rotation, default(RpcParams));
                    yield return new WaitForSecondsRealtime(1.5f);
                }
                BaseLight mine = LampOf(local.displayName);
                owner.Note($"tocha do convidado: existe={mine != null} acesa={mine != null && mine.lit.Value} aviso=\"{(mine != null ? mine.GetPrompt(local) : string.Empty)}\"");
                if (mine == null) yield break;
                mine.Interact(local);
                yield return new WaitForSecondsRealtime(1.2f);
                owner.Note($"depois do E na própria tocha: acesa={mine.lit.Value} (esperado False)");
                owner.Note($"tocha do dono da casa: pode={lamps[2].CanInteract(local)} aviso=\"{lamps[2].GetPrompt(local)}\"");
                Send(lamps[2], "SwitchRpc", false, default(RpcParams));
                yield return new WaitForSecondsRealtime(1.2f);
                owner.Note($"pedido forçado na tocha alheia: acesa={lamps[2].lit.Value} (esperado True)");
                local.motor.Teleport(site + new Vector3(0f, 0.6f, -14f), 0f);
                yield return new WaitForSecondsRealtime(1.2f);
                Send(mine, "SwitchRpc", true, default(RpcParams));
                yield return new WaitForSecondsRealtime(1.2f);
                owner.Note($"pedido de longe na própria tocha: acesa={mine.lit.Value} (esperado False)");
            }
        }

        static IEnumerator Visit()
        {
            AutoPilot5ST.FreezeEnemies();
            Game.world.pvp.Value = true;
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 5f) + 0.14f;
            Box(site, 3, 1, "madeira", false);
            yield return new WaitForSeconds(0.5f);
            for (int i = 0; i < 3; i++) Raise("tocha_chao", site + new Vector3(-3f + i * 3f, 0f, 0.9f), 0f);
            yield return new WaitForSeconds(0.3f);
            LampsByX()[0].lit.Value = false;
            PlayerAgent guest = null;
            for (float left = 90f; left > 0f && guest == null; left -= 0.5f)
            {
                foreach (PlayerAgent agent in Game.players) if (agent != player && agent.isIdentified) guest = agent;
                yield return new WaitForSeconds(0.5f);
            }
            if (guest == null)
            {
                Check(false, "convidado não entrou");
                yield break;
            }
            guest.vitals.godMode = true;
            guest.ServerTeleport(site + new Vector3(0f, 0.05f, -0.6f), 0f);
            yield return new WaitForSeconds(1f);
            guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("tocha_parede"), 1));
            for (float left = 50f; left > 0f && (LampOf(guest.displayName) == null || LampOf(guest.displayName).lit.Value); left -= 0.5f) yield return new WaitForSeconds(0.5f);
            BaseLight torch = LampOf(guest.displayName);
            Check(torch != null && !torch.lit.Value, $"convidado colocou e apagou a própria tocha: existe={torch != null} acesa={torch != null && torch.lit.Value}, item restante {guest.inventory.ServerCount(Game.items.IndexOf("tocha_parede"))}");
            yield return new WaitForSeconds(7f);
            List<BaseLight> lamps = LampsByX();
            Check(lamps[2].lit.Value && torch != null && !torch.lit.Value, $"servidor recusou a tocha alheia e o pedido de longe: {lamps[2].lit.Value} {torch != null && torch.lit.Value}");
            int off = 0;
            foreach (StructureSave save in Game.building.CaptureStructures()) if (save.lightOff && save.pieceId == "tocha_parede" && BuildingSystem.SameName(save.ownerName, guest.displayName)) off++;
            Check(off == 1, $"mundo salvo guarda a tocha do convidado apagada e no nome dele: {off}");
        }
    }
}
