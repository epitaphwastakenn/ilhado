using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6BASE
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterCritic() => AutoPilot.RegisterMode("base6Crit", (owner, agent, t) => Begin(owner, agent, t, Critic));

        static IEnumerator Critic()
        {
            AutoPilot5ST.FreezeEnemies();
            site = AutoPilot4G.TestSite() + Vector3.up * 0.55f;
            foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar" }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            player.ServerTeleport(site + new Vector3(3f, 0.3f, -12f), 0f);
            yield return Wait(1f);
            pilot.EquipAll(player);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Clock(0.4f);
            House(site, "metal", 0);
            yield return Wait(1f);
            yield return Hammer(site);
            yield return Blows();
            yield return Douse();
            yield return Safes();
            yield return Rubble(site + new Vector3(-7f, 0f, -12f));
            yield return Tower();
            yield return Grief();
            yield return TreeHouse();
            yield return Den();
        }

        static IEnumerator Blows()
        {
            Supply("metal", 300);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(0.6f);
            StructurePiece wall = Game.building.structures.First(piece => piece.kind == PieceKind.Wall && piece.level.Value == 0 && Mathf.Abs(piece.transform.position.z - (site.z + cell + half)) < 0.2f && piece.transform.position.y < site.y + 1f);
            Vector3 stand = wall.transform.position + new Vector3(0f, 0f, 2.4f);
            stand.y = Game.terrain.GetHeight(stand.x, stand.z) + 0.05f;
            player.ServerTeleport(stand, 180f);
            yield return Wait(0.8f);
            yield return Aim(wall.transform.position + Vector3.up * 1.3f);
            GameInput.simulatedAim = true;
            for (int i = 0; i < 5; i++)
            {
                yield return Wait(0.15f);
                pilot.DroneShot("golpe_" + i, stand + new Vector3(2.6f, 1.7f, 0.9f), stand + new Vector3(0f, 1.1f, -1f), 50f, 300f);
            }
            yield return Wait(0.6f);
            GameInput.simulatedAim = false;
            Check("em terceira pessoa o martelo também sobe a parede", wall.level.Value == 1, "nível " + wall.shownLevel);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(0.5f);
        }

        static IEnumerator Douse()
        {
            StructurePiece wall = Game.building.structures.First(piece => piece.kind == PieceKind.Wall && piece.level.Value == 1);
            Vector3 place = wall.transform.position + wall.transform.forward * 0.17f + Vector3.up * 1.6f;
            StructurePiece torch = Spawn("tocha_parede", place, wall.transform.eulerAngles.y);
            yield return Wait(1.2f);
            Vector3 eye = place + wall.transform.forward * 1.6f + Vector3.up * 0.2f;
            pilot.DroneShot("tocha_acesa", eye, place, 50f, 200f);
            torch.lamp.lit.Value = false;
            yield return Wait(0.15f);
            pilot.DroneShot("tocha_apagando", eye, place, 50f, 200f);
            yield return Wait(0.3f);
            pilot.DroneShot("tocha_apagada", eye, place, 50f, 200f);
            torch.lamp.lit.Value = true;
            yield return Wait(1f);
            pilot.DroneShot("tocha_reacesa", eye, place, 50f, 200f);
        }

        static IEnumerator Tower()
        {
            Vector3 spot = Ground(site + new Vector3(-9f, 0f, -4f)) + Vector3.up * 0.3f;
            Spawn("fundacao_pedra", spot, 0f);
            float tall = Game.building.TemplateOf(Piece("cofre_reforcado")).boundsSize.y;
            var stack = new List<StructurePiece>();
            for (int i = 0; i < 3; i++)
            {
                StructurePiece safe = Spawn("cofre_reforcado", spot + Vector3.up * (tall * i), 180f);
                safe.storage.ServerAdd(new ItemStack(Game.items.IndexOf("metal"), 40));
                stack.Add(safe);
            }
            yield return Wait(0.6f);
            Vector3 eye = spot + new Vector3(2.4f, 2.1f, -4.4f);
            pilot.DroneShot("cofres_0", eye, spot + Vector3.up * 1.2f, 55f, 300f);
            stack[0].ServerDestroy(false);
            yield return Wait(0.3f);
            pilot.DroneShot("cofres_1", eye, spot + Vector3.up * 1.2f, 55f, 300f);
            yield return Wait(1.6f);
            pilot.DroneShot("cofres_2", eye, spot + Vector3.up * 0.6f, 55f, 300f);
        }

        static IEnumerator Grief()
        {
            Game.world.pvp.Value = true;
            Vector3 home = site + new Vector3(12f, 0f, 0f);
            Spawn("fundacao_madeira", home, 0f, neighbour);
            Spawn("parede_madeira", home + new Vector3(half, 0f, 0f), 90f, neighbour);
            Spawn("parede_madeira", home + new Vector3(-half, 0f, 0f), 270f, neighbour);
            Spawn("batente_madeira", home + new Vector3(0f, 0f, -half), 180f, neighbour);
            Spawn("piso_madeira", home + Vector3.up * storey, 0f, neighbour);
            Spawn("bandeira", home + new Vector3(0.7f, 0f, 0.7f), 0f, neighbour);
            foreach (string id in new[] { "madeira", "pedra", "metal" }) Supply(id, 200);
            Vector3 stand = home + new Vector3(0.3f, 0f, -half - 2.6f);
            stand.y = Game.terrain.GetHeight(stand.x, stand.z) + 0.05f;
            player.ServerTeleport(stand, 0f);
            yield return Wait(0.8f);
            player.buildTool.Select(Game.building.catalog.IndexOf("porta_metal"));
            yield return Aim(home + new Vector3(0f, 1.2f, -half));
            yield return Wait(0.3f);
            AdoptCanvases();
            pilot.Shot("porta_alheia_previa");
            player.buildTool.PlaceCurrent();
            yield return Wait(1f);
            pilot.Shot("porta_alheia_posta");
            player.buildTool.Select(Game.building.catalog.IndexOf("parede_madeira"));
            yield return Aim(home + new Vector3(0f, 4.4f, -half));
            yield return Wait(0.4f);
            pilot.Shot("parede_no_territorio");
            Check("porta minha no batente do vizinho", Game.building.structures.Any(piece => piece.kind == PieceKind.Door && piece.tier == BuildTier.Metal && Mathf.Abs(piece.transform.position.x - home.x) < 0.2f && BuildingSystem.SameName(piece.ownerDisplayName, player.displayName)));
            player.buildTool.Cancel();
        }

        static IEnumerator TreeHouse()
        {
            foreach (StructurePiece piece in Game.building.structures.Where(piece => piece.flag != null).ToList()) piece.ServerDestroy(false);
            yield return Wait(0.6f);
            ResourceNode tree = Trunk(site + new Vector3(0f, 0f, 25f), new HashSet<int>());
            Vector3 foot = tree.transform.position;
            player.ServerTeleport(foot + new Vector3(0f, 0.6f, -3.6f), 0f);
            yield return Wait(0.3f);
            foreach (string id in new[] { "madeira", "pedra", "metal" }) Supply(id, 200);
            Game.building.TrySnap(Piece("fundacao_madeira"), new Ray(foot + new Vector3(0f, 1.55f, -0.9f), new Vector3(0f, -1.5f, 0.45f)), 0f, out Vector3 center, out Quaternion turn);
            center = new Vector3(foot.x + 0.4f, center.y, foot.z + 0.3f);
            Game.building.ServerBuild(Piece("fundacao_madeira"), center, turn, player, out _);
            for (int side = 0; side < 4; side++)
            {
                Quaternion yaw = turn * Quaternion.Euler(0f, side * 90f, 0f);
                Game.building.ServerBuild(Piece(side == 2 ? "batente_madeira" : side == 1 ? "janela_madeira" : "parede_madeira"), center + yaw * new Vector3(0f, 0f, half), yaw, player, out _);
            }
            Game.building.ServerBuild(Piece("piso_madeira"), center + Vector3.up * storey, turn, player, out _);
            yield return Wait(1.2f);
            pilot.DroneShot("arvore_fora", foot + new Vector3(-6f, 4.4f, -7f), foot + Vector3.up * 2.4f, 58f, 400f);
            pilot.DroneShot("arvore_dentro", center + turn * new Vector3(1.15f, 1.7f, -1.15f), center + turn * new Vector3(-0.5f, 1.2f, 0.6f), 80f, 400f);
        }

        static IEnumerator Den()
        {
            foreach (int c in new[] { 1, 4 })
            {
                if (c >= Game.terrain.caves.Count) continue;
                CaveMouth mouth = Game.terrain.caves[c].mouths[0];
                var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
                Quaternion facing = Quaternion.LookRotation(outward, Vector3.up);
                Vector3 middle = mouth.position - outward * 0.6f;
                middle.y = Game.terrain.GetHeight(middle.x, middle.z);
                Vector3 eye = mouth.position + outward * 9f;
                eye.y = Mathf.Max(Game.terrain.SurfaceHeight(eye.x, eye.z), middle.y) + 2.2f;
                player.ServerTeleport(middle + outward * 3f + Vector3.up * 0.3f, facing.eulerAngles.y + 180f);
                yield return Wait(1.5f);
                pilot.DroneShot("boca_" + c + "_antes", eye, middle + Vector3.up * 1.8f, 62f, 400f);
                Lock(middle, facing, mouth, new List<string>());
                yield return Wait(1.2f);
                float open = Leak(middle, facing, mouth, out _);
                Check("boca " + c + " trancada", open <= 0.001f, $"vão {open * 100f:0}%");
                pilot.DroneShot("boca_" + c + "_trancada", eye, middle + Vector3.up * 1.8f, 62f, 400f);
                pilot.DroneShot("boca_" + c + "_dentro", middle - outward * 6f + Vector3.up * 1.8f, middle + Vector3.up * 1.6f, 70f, 400f);
            }
        }
    }
}
