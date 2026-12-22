using System.Collections;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6BASE
    {
        static void AdoptCanvases()
        {
            Camera camera = Game.pixels != null ? Game.pixels.screenCamera : null;
            if (camera == null || camera.targetTexture == null) return;
            foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
            {
                if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5f;
            }
        }

        static void Clock(float share)
        {
            WorldState world = Game.world;
            float length = share <= 1f ? world.dayLength.Value * share : world.dayLength.Value + world.nightLength.Value * (share - 1f);
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - length;
        }

        static void House(Vector3 at, string tier, int level)
        {
            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++) Spawn("fundacao_" + tier, at + new Vector3(x * cell, 0f, z * cell), 0f, null, level);
            }
            for (int floor = 0; floor < 2; floor++)
            {
                Vector3 up = at + Vector3.up * (storey * floor);
                Spawn((floor == 0 ? "batente_" : "janela_") + tier, up + new Vector3(0f, 0f, -half), 180f, null, level);
                if (floor == 0) Spawn("porta_" + tier, up + new Vector3(0f, 0f, -half), 180f, null, level);
                Spawn((floor == 0 ? "janela_" : "parede_") + tier, up + new Vector3(cell, 0f, -half), 180f, null, level);
                Spawn("parede_" + tier, up + new Vector3(0f, 0f, cell + half), 0f, null, level);
                Spawn("janela_" + tier, up + new Vector3(cell, 0f, cell + half), 0f, null, level);
                for (int z = 0; z < 2; z++)
                {
                    Spawn("parede_" + tier, up + new Vector3(-half, 0f, z * cell), 270f, null, level);
                    Spawn((z == floor ? "parede_" : "janela_") + tier, up + new Vector3(cell + half, 0f, z * cell), 90f, null, level);
                }
                for (int x = 0; x < 2; x++)
                {
                    for (int z = 0; z < 2; z++)
                    {
                        if (floor == 0 && x == 1 && z == 1) continue;
                        Spawn("piso_" + tier, up + new Vector3(x * cell, storey, z * cell), 0f, null, level);
                    }
                }
            }
            Spawn("escada_" + tier, at + new Vector3(cell, 0f, cell), 90f, null, level);
        }

        static IEnumerator Look()
        {
            AutoPilot5ST.FreezeEnemies();
            site = AutoPilot4G.TestSite() + Vector3.up * 0.55f;
            foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar" }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            player.ServerTeleport(site + new Vector3(3f, 0.3f, -12f), 0f);
            yield return Wait(1f);
            pilot.EquipAll(player);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Clock(0.4f);
            Vector3 first = site + new Vector3(-10f, 0f, 0f);
            for (int level = 0; level < 3; level++) House(first + new Vector3(level * 9.5f, 0f, 0f), "metal", level);
            yield return Wait(1.2f);
            Vector3 middle = first + new Vector3(11f, 2.6f, 1f);
            pilot.DroneShot("n0_tres_niveis", middle + new Vector3(0f, 3.4f, -19f), middle, 55f, 500f);
            pilot.DroneShot("n0_tres_niveis_lado", middle + new Vector3(17f, 5f, -15f), middle + new Vector3(2f, -0.4f, 0f), 50f, 500f);
            for (int level = 0; level < 3; level++)
            {
                Vector3 at = first + new Vector3(level * 9.5f, 0f, 0f);
                string name = "n" + (level + 1);
                pilot.DroneShot(name + "_frente", at + new Vector3(-2.6f, 2.6f, -7.2f), at + new Vector3(1.6f, 2.5f, 0f), 55f, 400f);
                pilot.DroneShot(name + "_porta", at + new Vector3(0.7f, 1.7f, -4.2f), at + new Vector3(0.25f, 1.35f, -1.5f), 55f, 400f);
                pilot.DroneShot(name + "_parede", at + new Vector3(-4.6f, 1.8f, 1.2f), at + new Vector3(-1.5f, 1.55f, 0f), 58f, 400f);
                pilot.DroneShot(name + "_dentro", at + new Vector3(-0.9f, 1.75f, 3.9f), at + new Vector3(2.6f, 1.3f, 0.4f), 78f, 400f);
                pilot.DroneShot(name + "_escada", at + new Vector3(-0.8f, 1.75f, 0.6f), at + new Vector3(3.2f, 1.5f, 3.2f), 72f, 400f);
                pilot.DroneShot(name + "_canto", at + new Vector3(0.6f, 1.6f, 0.4f), at + new Vector3(-1.5f, 1.3f, -1.5f), 74f, 400f);
                pilot.DroneShot(name + "_telhado", at + new Vector3(-2.4f, 9.6f, -3.6f), at + new Vector3(1.6f, 6.3f, 1.6f), 55f, 400f);
                yield return null;
            }
            StructurePiece vault = Game.building.structures.First(piece => piece.kind == PieceKind.Door && piece.level.Value == 2);
            vault.door.ServerInstallLock(DoorLockKind.Keypad, player);
            StructurePiece riveted = Game.building.structures.First(piece => piece.kind == PieceKind.Door && piece.level.Value == 1);
            riveted.door.ServerInstallLock(DoorLockKind.Padlock, player);
            yield return Wait(0.8f);
            Game.ui.CloseAll();
            foreach (StructurePiece door in new[] { vault, riveted }) pilot.DroneShot("tranca_" + door.shownLevel, door.transform.position + new Vector3(-0.5f, 1.55f, -2f), door.transform.position + new Vector3(0f, 1.2f, 0f), 50f, 300f);
            vault.door.open.Value = true;
            riveted.door.open.Value = true;
            yield return Wait(1.2f);
            foreach (StructurePiece door in new[] { vault, riveted }) pilot.DroneShot("aberta_" + door.shownLevel, door.transform.position + new Vector3(-1.4f, 1.7f, -3.4f), door.transform.position + new Vector3(0f, 1.1f, 0f), 60f, 300f);
            Clock(1.4f);
            yield return Wait(1f);
            pilot.DroneShot("noite_tres_niveis", middle + new Vector3(0f, 3.4f, -19f), middle, 55f, 500f);
            Clock(0.4f);
            yield return Wait(0.6f);
            yield return Hammer(first);
            yield return Territory();
            yield return Broken(first);
            yield return Rubble(first + new Vector3(2f, 0f, -11f));
        }

        static IEnumerator Aim(Vector3 target)
        {
            for (int i = 0; i < 24; i++)
            {
                AutoPilot4B.LookAt(player, target);
                yield return null;
            }
        }

        static IEnumerator Hammer(Vector3 first)
        {
            Supply("martelo", 1);
            Supply("metal", 300);
            yield return Wait(0.3f);
            for (byte slot = 1; slot <= 5 && (player.weapon.heldItem == null || player.weapon.heldItem.id != "martelo"); slot++)
            {
                player.inventory.RequestSelectRpc(slot);
                yield return Wait(0.25f);
            }
            StructurePiece wall = Game.building.structures.First(piece => piece.kind == PieceKind.Wall && piece.level.Value == 0 && Mathf.Abs(piece.transform.position.x - (first.x - half)) < 0.2f && piece.transform.position.y < first.y + 1f);
            wall.health.Value = wall.fullHealth * 0.6f;
            Vector3 stand = wall.transform.position + new Vector3(-2.7f, 0f, 0.3f);
            stand.y = Game.terrain.GetHeight(stand.x, stand.z) + 0.05f;
            player.ServerTeleport(stand, 90f);
            yield return Wait(0.8f);
            yield return Aim(wall.transform.position + Vector3.up * 1.5f);
            yield return Wait(0.5f);
            AdoptCanvases();
            yield return Wait(0.2f);
            pilot.Shot("martelo_1_mira");
            for (int step = 0; step < 2; step++)
            {
                int metal = Count("metal");
                GameInput.simulatedAim = true;
                float swung = 0f;
                for (float t = 0f; t < 3f && wall.level.Value == step; t += Time.unscaledDeltaTime)
                {
                    if (swung < 0.4f && player.weapon.swingProgress01 >= 0.4f) pilot.Shot("martelo_" + (step + 2) + "_segurando");
                    swung = Mathf.Max(swung, player.weapon.swingProgress01);
                    yield return null;
                }
                Check("o martelo bate enquanto o botão está apertado", swung > 0.4f, swung.ToString("0.00"));
                yield return Wait(0.06f);
                pilot.Shot("martelo_" + (step + 2) + "_subiu");
                yield return Wait(0.25f);
                pilot.Shot("martelo_" + (step + 2) + "_depois");
                yield return Wait(0.5f);
                Check("segurar o botão direito com o martelo sobe para o nível " + (step + 2), wall.level.Value == step + 1 && metal - Count("metal") == BuildText.UpgradeCost(PieceKind.Wall, step), $"nível {wall.shownLevel}, gastou {metal - Count("metal")}");
                GameInput.simulatedAim = false;
                yield return Wait(0.5f);
            }
            pilot.Shot("martelo_4_maximo");
        }

        static IEnumerator Broken(Vector3 first)
        {
            for (int level = 0; level < 3; level++)
            {
                Vector3 at = first + new Vector3(level * 9.5f, 0f, 0f);
                foreach (StructurePiece piece in Game.building.structures.ToList())
                {
                    if (Mathf.Abs(piece.transform.position.x - at.x - half) > 4f) continue;
                    piece.health.Value = piece.fullHealth * 0.3f;
                }
            }
            yield return Wait(0.5f);
            Vector3 middle = first + new Vector3(11f, 2.6f, 1f);
            pilot.DroneShot("danificadas", middle + new Vector3(0f, 3.4f, -19f), middle, 55f, 500f);
            for (int level = 0; level < 3; level++)
            {
                Vector3 at = first + new Vector3(level * 9.5f, 0f, 0f);
                Game.building.structures.First(piece => piece.kind == PieceKind.Doorway && Mathf.Abs(piece.transform.position.x - at.x) < 0.5f).ServerDestroy(false);
            }
            yield return Wait(0.18f);
            pilot.DroneShot("quebrando", middle + new Vector3(0f, 1.4f, -15f), middle + Vector3.down, 55f, 500f);
            yield return Wait(1f);
            pilot.DroneShot("quebradas", middle + new Vector3(0f, 1.4f, -15f), middle + Vector3.down, 55f, 500f);
        }

        static IEnumerator Rubble(Vector3 row)
        {
            var kinds = new[] { ("parede_madeira", 0), ("parede_pedra", 0), ("parede_metal", 0), ("parede_metal", 1), ("parede_metal", 2) };
            var walls = kinds.Select((kind, index) => Spawn(kind.Item1, Ground(row + Vector3.right * (index * 4.2f)), 0f, null, kind.Item2)).ToList();
            yield return Wait(0.8f);
            Vector3 middle = Ground(row + Vector3.right * 8.4f) + Vector3.up * 1.7f;
            pilot.DroneShot("entulho_0", middle + new Vector3(0f, 0.9f, -12f), middle, 58f, 400f);
            foreach (StructurePiece wall in walls) wall.ServerDestroy(false);
            for (int i = 1; i <= 4; i++)
            {
                yield return Wait(i == 1 ? 0.12f : 0.35f);
                pilot.DroneShot("entulho_" + i, middle + new Vector3(0f, 0.9f, -12f), middle, 58f, 400f);
            }
        }

        static IEnumerator Territory()
        {
            player.inventory.RequestSelectRpc(0);
            StructurePiece flag = Spawn("bandeira", site + new Vector3(-9.4f, 0f, 2.6f), 200f);
            yield return Wait(0.6f);
            Vector3 pole = flag.transform.position;
            pilot.DroneShot("bandeira_dentro", pole + new Vector3(1.9f, 1.5f, -1.8f), pole + new Vector3(0f, 0.8f, 0f), 58f, 300f);
            Vector3 stand = pole + new Vector3(0.6f, 0.05f, -2f);
            player.ServerTeleport(stand, 0f);
            yield return Wait(0.7f);
            yield return Aim(pole + Vector3.up * 0.9f);
            yield return Wait(0.6f);
            AdoptCanvases();
            pilot.Shot("bandeira_aviso");
            pilot.DroneShot("territorio_alto", pole + new Vector3(0f, 42f, -46f), pole, 55f, 700f);
            Vector3 edge = Ground(pole + new Vector3(3f, 0f, -36f));
            player.ServerTeleport(edge + Vector3.up * 0.1f, 0f);
            yield return Wait(1.6f);
            yield return Aim(edge + new Vector3(0f, 0.9f, 12f));
            pilot.Shot("territorio_borda_fora");
            player.ServerTeleport(Ground(pole + new Vector3(3f, 0f, -29f)) + Vector3.up * 0.1f, 0f);
            yield return Wait(1f);
            pilot.Shot("territorio_entrou");
            flag.ownerName.Value = BuildingSystem.ToFixed32(neighbour);
            player.ServerTeleport(edge + Vector3.up * 0.1f, 0f);
            yield return Wait(1.6f);
            yield return Aim(edge + new Vector3(0f, 0.9f, 12f));
            pilot.Shot("territorio_alheio_fora");
            player.ServerTeleport(Ground(pole + new Vector3(3f, 0f, -27f)) + Vector3.up * 0.1f, 180f);
            yield return Wait(1.2f);
            pilot.Shot("territorio_alheio_dentro");
            flag.ownerName.Value = BuildingSystem.ToFixed32(player.displayName);
            yield return Wait(0.4f);
            Game.ui.CloseAll();
            GameInput.SimulatePress(GameButton.Map);
            yield return Wait(1.4f);
            AdoptCanvases();
            pilot.Shot("mapa_territorio");
            Game.ui.CloseAll();
        }
    }
}
