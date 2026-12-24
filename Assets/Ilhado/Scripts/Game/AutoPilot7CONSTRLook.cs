using System;
using System.Collections;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7CONSTR
    {
        static void Clock(float share)
        {
            WorldState world = Game.world;
            float length = share <= 1f ? world.dayLength.Value * share : world.dayLength.Value + world.nightLength.Value * (share - 1f);
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - length;
        }

        static void Showcase(Vector3 at, string tier, int level)
        {
            void Put(string id, float x, float y, float z, float yaw) => Spawn(id + "_" + tier, at + new Vector3(x, y, z), yaw, level);
            for (int x = -1; x <= 1; x++)
            {
                for (int z = -1; z <= 1; z++)
                {
                    bool corner = x != 0 && z != 0;
                    float turn = x > 0 ? (z > 0 ? 0f : 90f) : z > 0 ? 270f : 180f;
                    Put(corner ? "fundacao_diagonal" : "fundacao", x * cell, 0f, z * cell, corner ? turn : 0f);
                    if (corner || x == 0 && z == 0 || z < 0) Put(corner ? "piso_diagonal" : "piso", x * cell, storey, z * cell, corner ? turn : 0f);
                    if (corner) Put("parede_diagonal", x * cell, 0f, z * cell, turn + 45f);
                }
            }
            Put("batente", 0f, 0f, -cell - half, 180f);
            Put("janela", cell + half, 0f, 0f, 90f);
            Put("parede", -cell - half, 0f, 0f, 270f);
            Put("meia_parede", 0f, 0f, cell + half, 0f);
            Put("meia_parede", 0f, rise, cell + half, 0f);
            Put("piso", -cell, storey, 0f, 0f);
            Put("rampa", cell, 0f, 0f, 0f);
            Put("rampa", 0f, -rise, -cell * 2f, 0f);
            Put("meia_parede", 0f, storey, -cell - half, 180f);
            Put("meia_parede", -cell - half, storey, 0f, 270f);
        }

        static void Barn(Vector3 at, string tier, int level)
        {
            void Put(string id, float x, float y, float z, float yaw) => Spawn(id + "_" + tier, at + new Vector3(x, y, z), yaw, level);
            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++)
                {
                    Put("fundacao", x * cell, 0f, z * cell, 0f);
                    Put("rampa", x * cell, storey, z * cell, x == 0 ? 90f : 270f);
                }
                Put(x == 0 ? "batente" : "janela", x * cell, 0f, -half, 180f);
                Put("parede", x * cell, 0f, cell + half, 0f);
            }
            for (int z = 0; z < 2; z++)
            {
                Put(z == 0 ? "janela" : "parede", -half, 0f, z * cell, 270f);
                Put("parede", cell + half, 0f, z * cell, 90f);
            }
        }

        static IEnumerator Look()
        {
            yield return Prepare();
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Clock(0.4f);
            string[] names = { "madeira", "pedra", "metal1", "metal2", "metal3" };
            for (int i = 0; i < names.Length; i++)
            {
                ClearAll();
                string tier = i < 2 ? names[i] : "metal";
                int level = Mathf.Max(0, i - 2);
                Showcase(site, tier, level);
                Barn(At(8.5f, 0f, -1f), tier, level);
                yield return Wait(1f);
                pilot.DroneShot(names[i] + "_a_frente", At(4f, 7f, -14.5f), At(4f, 1.4f, 0f), 55f, 400f);
                pilot.DroneShot(names[i] + "_b_tras", At(-8f, 6f, 9.5f), At(2f, 1.6f, 0.5f), 58f, 400f);
                pilot.DroneShot(names[i] + "_c_dentro", At(-0.6f, 1.7f, -3.6f), At(1.2f, 1.2f, 3f), 82f, 400f);
                pilot.DroneShot(names[i] + "_d_canto", At(0f, 1.7f, 0f), At(-3f, 1.4f, 3f), 72f, 400f);
                pilot.DroneShot(names[i] + "_e_teto", At(-1f, 1.3f, 0.6f), At(-3f, 3.2f, -3f), 80f, 400f);
                pilot.DroneShot(names[i] + "_f_rampa", At(3.4f, 1.6f, -8.6f), At(0f, 0f, -5.4f), 55f, 400f);
                pilot.DroneShot(names[i] + "_g_muro", At(2.4f, 5.2f, -7.4f), At(-0.4f, 3.7f, -4f), 55f, 400f);
                pilot.DroneShot(names[i] + "_h_telhado", At(4.2f, 7f, -6.5f), At(10f, 4f, 0.5f), 55f, 400f);
                pilot.DroneShot(names[i] + "_i_sotao", At(10f, 1.5f, -1.8f), At(9.6f, 3.2f, 1.4f), 82f, 400f);
                yield return null;
            }
            yield return Ghosts();
            yield return Night();
        }

        static IEnumerator Aim(Vector3 target)
        {
            for (int i = 0; i < 24; i++)
            {
                AutoPilot4B.LookAt(player, target);
                yield return null;
            }
        }

        static IEnumerator Ghost(string name, string id, Vector3 feet, Vector3 target, bool place = true)
        {
            player.ServerTeleport(feet, 0f);
            yield return Wait(0.35f);
            player.buildTool.Select(Game.building.catalog.IndexOf(id));
            yield return Aim(target);
            yield return Wait(0.1f);
            yield return Aim(target);
            pilot.Shot("previa_" + name);
            int before = Game.building.count;
            bool valid = player.buildTool.lastValid;
            string reason = player.buildTool.lastReason;
            if (place) player.buildTool.PlaceCurrent();
            yield return Wait(0.5f);
            Check("prévia e clique: " + name, valid && (!place || Game.building.count == before + 1), reason);
        }

        static IEnumerator Ghosts()
        {
            ClearAll();
            Supply("madeira", 400);
            Spawn("fundacao_madeira", site, 0f);
            Vector3 step = At(0f, 0.1f, -0.6f);
            yield return Ghost("fundacao_diagonal", "fundacao_diagonal_madeira", At(0f, 0.1f, 0f), At(2.3f, -0.3f, 0.7f));
            yield return Ghost("parede_diagonal", "parede_diagonal_madeira", At(-0.7f, 0.1f, -0.7f), At(cell, 0.6f, 0f));
            pilot.DroneShot("depois_parede_diagonal", At(-3f, 3.2f, -4.5f), At(1.5f, 1f, 0f), 55f, 300f);
            yield return Ghost("meia_parede", "meia_parede_madeira", step, At(0f, 0.1f, half - 0.1f));
            yield return Ghost("meia_parede_de_cima", "meia_parede_madeira", step, At(0f, 0.8f, half), false);
            Spawn("parede_madeira", At(-half, 0f, 0f), 90f);
            yield return Ghost("rampa_para_o_chao", "rampa_madeira", At(0f, 0.1f, 0.4f), At(0f, -0.4f, -2.6f));
            yield return Ghost("rampa_no_piso", "rampa_madeira", At(0f, 0.1f, -1.2f), At(0f, 0f, 0.4f), false);
            yield return Ghost("piso_diagonal", "piso_diagonal_madeira", At(-0.6f, 0.1f, 0f), At(cell - 0.7f, storey, 0f));
            pilot.DroneShot("depois_tudo", At(-4.5f, 4.6f, -7f), At(1f, 1f, 0f), 55f, 300f);
            Game.ui.OpenBuildMenu();
            yield return Wait(0.6f);
            pilot.Shot("menu_madeira");
            Game.ui.buildMenu.SelectTab(2);
            yield return Wait(0.4f);
            pilot.Shot("menu_metal");
            Game.ui.CloseAll();
            player.buildTool.Cancel();
        }

        static IEnumerator Night()
        {
            ClearAll();
            Hut("pedra");
            Showcase(At(12f, 0f, 0f), "madeira", 0);
            Clock(0.3f);
            yield return Wait(1f);
            pilot.DroneShot("luz_cabana_dia", At(-1f, 1.6f, -1f), At(1.2f, 1.6f, -1.2f), 95f, 200f);
            pilot.DroneShot("luz_cabana_dia_2", At(-1f, 1.6f, -1f), At(-1.2f, 1.8f, 1.2f), 95f, 200f);
        }

        static IEnumerator Together()
        {
            yield return Prepare();
            Showcase(site, "metal", 2);
            Spawn("meia_parede_madeira", At(0f, 0f, 0f), 0f);
            yield return Bashing();
            float limit = 150f;
            while (Game.players.Count(other => other.isIdentified) < 2 && limit > 0f)
            {
                limit -= 0.5f;
                yield return Wait(0.5f);
            }
            PlayerAgent guest = Game.players.FirstOrDefault(other => other != player && other.isIdentified);
            Check("convidado conectado", guest != null);
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            Vector3 field = At(0f, 0f, -20f);
            for (int i = 0; i < 400; i++)
            {
                float angle = i * 2.4f;
                float away = 18f + i * 0.2f;
                field = At(Mathf.Cos(angle) * away, 0f, Mathf.Sin(angle) * away);
                field.y = Game.terrain.GetHeight(field.x, field.z) + 0.45f;
                float steep = 0f;
                for (int k = 0; k < 8; k++) steep = Mathf.Max(steep, Mathf.Abs(Game.terrain.GetHeight(field.x + Mathf.Cos(k * Mathf.PI / 4f) * 4.5f, field.z + Mathf.Sin(k * Mathf.PI / 4f) * 4.5f) - field.y + 0.45f));
                if (steep < 0.4f && !Physics.CheckBox(field + Vector3.up * 1.7f, new Vector3(6f, 1f, 6f), Quaternion.identity, ~(Layers.structureMask | 1 << 2), QueryTriggerInteraction.Ignore)) break;
            }
            var state = new StructureSave { pieceId = "fundacao_madeira", position = field, ownerName = guest.displayName };
            Game.building.ServerSpawn(Piece("fundacao_madeira"), state, true);
            for (int i = 0; i < 6; i++)
            {
                if (Vector3.Distance(guest.transform.position, field) > 2.5f) guest.ServerTeleport(field + new Vector3(0f, 0.1f, -0.8f), 0f);
                yield return Wait(1.5f);
            }
            for (int i = 0; i < 4; i++) guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("madeira"), 100));
            int before = Game.building.count;
            limit = 80f;
            while (Game.building.count < before + 6 && limit > 0f)
            {
                limit -= 0.25f;
                yield return Wait(0.25f);
            }
            yield return Wait(1f);
            string[] mine = Game.building.structures.Where(piece => BuildingSystem.SameName(piece.ownerDisplayName, guest.displayName)).Select(piece => piece.pieceId).ToArray();
            Check("convidado constrói as cinco formas pela rede", mine.Length == 7, string.Join(", ", mine));
            yield return Wait(4f);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BootGuest()
        {
            string[] args = Environment.GetCommandLineArgs();
            BootSlantGuest(args);
            BootVisitor(args);
            int role = Array.IndexOf(args, "-autopilot");
            if (role < 0 || role + 1 >= args.Length || args[role + 1] != "client" || Array.IndexOf(args, "-constr7Mp") < 0) return;
            var holder = new GameObject("[ConstrConvidado]");
            UnityEngine.Object.DontDestroyOnLoad(holder);
            holder.AddComponent<ConstrGuest>();
        }

        [DefaultExecutionOrder(1000)]
        sealed class ConstrGuest : MonoBehaviour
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

            IEnumerator Act(AutoPilot owner, PlayerAgent local)
            {
                yield return new WaitForSecondsRealtime(5f);
                StructurePiece[] walls = Game.building.structures.Where(piece => piece.kind == PieceKind.HalfWall).ToArray();
                owner.Note($"quem chega depois vê {Game.building.count} peças, {walls.Length} meias paredes, {walls.Count(piece => piece.standsLow)} baixas, nível {walls.Max(piece => piece.shownLevel)}");
                StructurePiece home = null;
                yield return new WaitUntil(() => (home = Game.building.structures.FirstOrDefault(piece => piece.kind == PieceKind.Foundation && BuildingSystem.SameName(piece.ownerDisplayName, local.displayName))) != null);
                Vector3 at = home.transform.position;
                yield return new WaitUntil(() => Vector3.Distance(local.transform.position, at) < 3f);
                ushort wood = Game.items.IndexOf("madeira");
                yield return new WaitUntil(() => local.inventory.model != null && local.inventory.model.Count(wood) >= 300);
                yield return new WaitForSecondsRealtime(1f);
                yield return Put(owner, local, "fundacao_diagonal_madeira", at + new Vector3(2.3f, -0.3f, 0.7f));
                if (!Game.building.structures.Any(piece => piece.kind == PieceKind.DiagonalFoundation && BuildingSystem.SameName(piece.ownerDisplayName, local.displayName))) yield return Put(owner, local, "fundacao_diagonal_madeira", at + new Vector3(2.3f, -0.3f, 0.7f));
                yield return Put(owner, local, "parede_diagonal_madeira", at + new Vector3(cell, 0.6f, 0f));
                yield return Put(owner, local, "meia_parede_madeira", at + new Vector3(0f, 0.1f, half - 0.1f));
                yield return Put(owner, local, "meia_parede_madeira", at + new Vector3(0f, 0.8f, half));
                yield return Put(owner, local, "piso_diagonal_madeira", at + new Vector3(cell - 0.7f, storey, 0.4f));
                yield return Put(owner, local, "rampa_madeira", at + new Vector3(-2.3f, -0.4f, 0f));
            }

            IEnumerator Put(AutoPilot owner, PlayerAgent local, string id, Vector3 target)
            {
                local.buildTool.Select(Game.building.catalog.IndexOf(id));
                float until = Time.realtimeSinceStartup + 1.5f;
                while (Time.realtimeSinceStartup < until)
                {
                    AutoPilot4B.LookAt(local, target);
                    yield return null;
                }
                int before = Game.building.count;
                bool placed = local.buildTool.PlaceCurrent();
                string reason = local.buildTool.lastReason;
                yield return new WaitForSecondsRealtime(1f);
                owner.Note($"{id}: pediu={placed} {reason} peças {before} -> {Game.building.count}");
            }
        }
    }
}
