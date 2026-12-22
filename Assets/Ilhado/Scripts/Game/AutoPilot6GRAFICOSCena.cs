using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6GRAFICOS
    {
        static bool Asked(string name)
        {
            string wanted = Arg("-cenas", "itens,carro,base,pessoa,ajustes,prova");
            return System.Array.IndexOf(wanted.Split(','), name) >= 0;
        }

        static void Aim(Vector3 eye, Vector3 target)
        {
            tripod.vista = new Vista { name = "cena", eye = eye, forward = (target - eye).normalized };
            tripod.active = true;
        }

        static Vector3 OnGround(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static IEnumerator<float> Scene(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            tripod = new GameObject("[Tripe]").AddComponent<Tripod>();
            tripod.pilot = pilot;
            string label = pilot.mapNumber + "_cena_";
            if (!Meadow(out Vector3 field)) yield break;
            SetClock(false, 0.4f, 1);
            player.motor.Teleport(field + Vector3.up * 0.1f, 0f);
            yield return 5f;
            GrassField grass = Object.FindAnyObjectByType<GrassField>();
            if (Asked("itens"))
            {
                Vector3 middle = OnGround(field + Vector3.forward * 5f);
                Aim(middle + new Vector3(0f, 1.62f, -2.8f), middle);
                yield return 1f;
                tripod.pending = label + "itens_antes";
                yield return 0.4f;
                int before = grass != null ? grass.replanted : 0;
                string[] ids = { "bandagem", "pedra", "corda", "metal", "kit_medico", "fuzil_ak", "pano", "machado", "carne_crua" };
                for (int i = 0; i < ids.Length; i++)
                {
                    ItemDefinition item = Game.items.Find(ids[i]);
                    if (item == null) continue;
                    WorldItem.ServerSpawn(new ItemStack(Game.items.IndexOf(item), 1), OnGround(middle + new Vector3((i % 3 - 1) * 1.15f, 0f, (i / 3 - 1) * 1.15f)) + Vector3.up * 0.2f);
                }
                yield return 2f;
                tripod.pending = label + "itens";
                yield return 0.4f;
                Aim(middle + new Vector3(0f, 0.55f, -3.4f), middle + Vector3.up * 0.15f);
                yield return 0.6f;
                tripod.pending = label + "itens_baixo";
                yield return 0.4f;
                pilot.Note($"itens no capim: quadras replantadas {(grass != null ? grass.replanted - before : 0)}");
                float settled = grass != null ? grass.replanted : 0;
                yield return 2f;
                Prove(pilot, grass == null || grass.replanted == settled, $"com tudo parado nada replanta ({(grass != null ? grass.replanted - settled : 0)})");
            }
            if (Asked("carro") && VehicleSystem.instance != null)
            {
                Vector3 spot = OnGround(field + new Vector3(7f, 0f, 3f));
                Vector3 up = Game.terrain.GetNormal(spot.x, spot.z);
                Vehicle car = VehicleSystem.instance.Spawn("carro", spot + Vector3.up * 0.3f, Quaternion.LookRotation(Vector3.ProjectOnPlane(new Vector3(0.4f, 0f, 1f), up), up), Swatch.ClothRed);
                yield return 4f;
                if (car != null)
                {
                    Vector3 middle = car.transform.position;
                    Aim(middle + car.transform.right * -4.4f + Vector3.up * 1.1f - car.transform.forward * 2f, middle + Vector3.up * 0.5f);
                    yield return 0.8f;
                    tripod.pending = label + "carro";
                    yield return 0.4f;
                    Aim(car.transform.TransformPoint(new Vector3(-0.4f, 1.25f, -0.1f)), car.transform.TransformPoint(new Vector3(0.1f, 0.35f, 1f)));
                    yield return 0.8f;
                    tripod.pending = label + "carro_dentro";
                    yield return 0.4f;
                }
                else pilot.Note("sem carro nesta build");
            }
            if (Asked("base"))
            {
                Vector3 corner = OnGround(field + new Vector3(-8f, 0f, 5f));
                corner.y += 0.3f;
                const float cell = BuildingSystem.cellSize;
                for (int i = 0; i < 4; i++) Put("fundacao_madeira", corner + new Vector3(i % 2 * cell, 0f, i / 2 * cell), 0f, player);
                float floor = BuildingSystem.floorThickness;
                for (int i = 0; i < 2; i++)
                {
                    Put("parede_madeira", corner + new Vector3(i * cell, 0f, cell * 1.5f), 0f, player);
                    Put("parede_madeira", corner + new Vector3(-cell * 0.5f, 0f, i * cell), 90f, player);
                }
                yield return 3f;
                Vector3 middle = corner + new Vector3(cell * 0.5f, 0f, cell * 0.5f);
                Aim(middle + new Vector3(3.6f, 2f, -5.6f), middle + Vector3.up * 0.2f);
                yield return 0.8f;
                tripod.pending = label + "base";
                yield return 0.4f;
                Aim(middle + new Vector3(2.4f, 1.6f, -2.2f), middle + new Vector3(-1f, floor, 1f));
                yield return 0.8f;
                tripod.pending = label + "base_dentro";
                yield return 0.4f;
            }
            if (Asked("pessoa"))
            {
                tripod.active = false;
                player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("fuzil_ak"), 1));
                player.motor.Teleport(field + Vector3.up * 0.1f, 35f);
                yield return 1.5f;
                GameInput.SimulatePress(GameButton.Hotbar1);
                yield return 2f;
                Measure(pilot, player, "em pe");
                tripod.pending = label + "primeira";
                yield return 0.4f;
                player.cameraRig.SetThirdPerson(true);
                yield return 1.5f;
                tripod.pending = label + "terceira";
                yield return 0.4f;
                GameInput.SimulatePress(GameButton.Prone);
                yield return 2f;
                tripod.pending = label + "deitado";
                yield return 0.4f;
                Vector3 body = player.transform.position;
                Aim(body + new Vector3(2.6f, 0.75f, 2.2f), body + Vector3.up * 0.2f);
                yield return 0.8f;
                tripod.pending = label + "deitado_fora";
                yield return 0.4f;
                tripod.active = false;
                player.cameraRig.SetThirdPerson(false);
                yield return 1.2f;
                Measure(pilot, player, "deitado");
                tripod.pending = label + "deitado_primeira";
                yield return 0.4f;
                GameInput.SimulatePress(GameButton.Prone);
                yield return 1f;
            }
            if (Asked("ajustes") && Game.ui != null)
            {
                tripod.active = false;
                Game.ui.OpenSettings();
                yield return 0.6f;
                var page = Object.FindAnyObjectByType<SettingsScreen>();
                if (page != null) page.ShowPage(SettingsPage.Video);
                yield return 0.8f;
                tripod.pending = label + "ajustes";
                yield return 0.4f;
                GraphicsOptions.water.Set(0);
                yield return 0.8f;
                tripod.pending = label + "ajustes_meu";
                yield return 0.4f;
                GraphicsOptions.Select(GraphicsPreset.High);
            }
            if (Asked("prova"))
            {
                tripod.active = false;
                IEnumerator<float> proof = Proof(pilot, player);
                while (proof.MoveNext()) yield return proof.Current;
            }
            yield return 0.5f;
        }

        static void Measure(AutoPilot pilot, PlayerAgent player, string pose)
        {
            Vector3 feet = player.transform.position;
            Vector3 view = player.cameraRig.worldCamera.transform.position;
            float solid = Physics.Raycast(feet + Vector3.up * 6f, Vector3.down, out RaycastHit hit, 20f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point.y : float.NaN;
            float slope = Vector3.Angle(Vector3.up, Game.terrain.GetNormal(feet.x, feet.z));
            pilot.Note($"{pose}: pes {feet.y - Game.terrain.GetHeight(feet.x, feet.z):0.00} m do relevo e {feet.y - solid:0.00} m do colisor, camera {view.y - Game.terrain.GetHeight(view.x, view.z):0.00} m acima do chao, ladeira {slope:0} graus, deitado={player.motor.isProne}");
        }

        static void Put(string id, Vector3 position, float yaw, PlayerAgent player)
        {
            BuildPiece piece = Game.building.catalog.Find(id);
            if (piece != null) Game.building.ServerSpawnFor(piece, position, Quaternion.Euler(0f, yaw, 0f), player);
        }
    }
}
