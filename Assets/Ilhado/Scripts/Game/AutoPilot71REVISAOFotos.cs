using System.Collections;
using Unity.Profiling;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71REVISAO
    {
        static IEnumerator Pictures()
        {
            Quiet();
            player.vitals.godMode = true;
            int before = pilot.shotFolder.Length;
            yield return AutoPilot71MASCARA.Scenes(pilot, player);
            yield return Flames();
            if (Game.terrain.biome != Biome.Island) yield return Drifts();
            Tell("fotos prontas " + before);
        }

        static IEnumerator Blaze(string name)
        {
            Fire.ServerIgniteTarget(player.vitals, 5f, 5f, DamageInfo.noClient);
            yield return Wait(0.9f);
            pilot.Shot("fogo_" + name + "_0");
            yield return Wait(0.35f);
            pilot.Shot("fogo_" + name + "_1");
            Tell($"fogo {name}: chamas {Game.ui.hud.burn.isLayerShown}, painel {Game.ui.hud.burn.isPanelShown}, mãos {FireView.current.handFlames}, visor {Game.ui.hud.hazard.isVisorShown}");
            yield return Wait(0.2f);
            FireSystem.instance.ServerExtinguishAll();
            yield return Wait(1.4f);
        }

        static IEnumerator Flames()
        {
            AutoPilot71MASCARA.Clock(false, 0.4f);
            yield return AutoPilot71MASCARA.Third(player, false);
            AutoPilot71MASCARA.FreeStand(24f, 88f, out Vector3 inside);
            player.motor.Teleport(inside, 0f);
            yield return AutoPilot71FOGO.Hold("fuzil_m4");
            yield return AutoPilot71MASCARA.Wear(player, 0.3f);
            yield return Wait(1f);
            yield return Blaze("mascara");
            GameSettings.sessionLeftHanded = true;
            yield return Wait(0.8f);
            yield return Blaze("canhoto");
            player.inventory.ServerSelect(0);
            yield return Wait(1f);
            yield return Blaze("canhoto_maos");
            GameSettings.sessionLeftHanded = null;
            yield return Wait(1f);
            yield return Blaze("maos");
            Vector3 field = AutoPilot71FOGO.Field(out float yaw);
            if (AutoPilot71FOGO.Room(out Vector3 room, out float turn))
            {
                player.motor.Teleport(room, turn);
                yield return Wait(3f);
                AutoPilot71FOGO.Aim(turn);
                yield return Blaze("dentro");
            }
            player.motor.Teleport(field, yaw);
            yield return AutoPilot71FOGO.Hold("rifle_caca");
            AutoPilot71FOGO.Aim(yaw, 0f);
            GameInput.simulatedAim = true;
            yield return Wait(1.2f);
            yield return Blaze("luneta");
            GameInput.simulatedAim = false;
            yield return AutoPilot71FOGO.Hold("fuzil_m4");
            AutoPilot71FOGO.Aim(yaw);
            Fire.ServerIgniteTarget(player.vitals, 5f, 5f, DamageInfo.noClient);
            yield return Wait(0.6f);
            steer = Vector2.up;
            GameInput.simulatedSprint = true;
            yield return Wait(0.7f);
            pilot.Shot("fogo_correndo_0");
            yield return Wait(0.3f);
            pilot.Shot("fogo_correndo_1");
            steer = Vector2.zero;
            GameInput.simulatedSprint = false;
            FireSystem.instance.ServerExtinguishAll();
            yield return Wait(1.4f);
        }

        static IEnumerator Drifts()
        {
            player.inventory.ServerClear();
            yield return null;
            ItemDefinition gun = Game.items.Find("fuzil_m4");
            uint extra = 0;
            foreach (string id in new[] { "mira_holografica", "supressor", "empunhadura_vertical", "mira_laser" }) extra = Attachments.Install(gun, extra, Attachments.Find(id));
            player.inventory.ServerAdd(Game.items.Create("fuzil_m4", 1, 30, extra));
            yield return Wait(0.3f);
            player.inventory.ServerSelect(1);
            yield return AutoPilot71NATUREZA.Snow(pilot, player, Game.terrain);
            if (player.motor.isProne) GameInput.SimulatePress(GameButton.Prone);
            yield return Wait(1.5f);
            Transform hand = player.avatar.model.handRight;
            Vector3 grip = hand.position;
            Vector3 side = player.transform.right;
            pilot.DroneShot("neve_arma_direita", grip + side * 1.3f + player.transform.forward * 0.6f + Vector3.up * 0.4f, grip + player.transform.forward * 0.3f, 45f, 300f);
            pilot.DroneShot("neve_arma_cima", grip + player.transform.forward * 1f + Vector3.up * 1.1f - side * 0.5f, grip + player.transform.forward * 0.25f, 45f, 300f);
            Tell($"arma na mão: {player.weapon.heldItem?.id}, extras {player.inventory.visuals.Value.heldExtra:X8}, neve {WeatherLook.dusting}");
            SceneryFeature feature = SceneryFeature.current;
            Shader silhouette = feature.silhouette;
            for (int pass = 0; pass < 2; pass++)
            {
                feature.silhouette = pass == 0 ? silhouette : null;
                yield return Wait(1f);
                ProfilerRecorder calls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 60);
                ProfilerRecorder thread = ProfilerRecorder.StartNew(ProfilerCategory.Render, "CPU Render Thread Frame Time", 60);
                ProfilerRecorder card = ProfilerRecorder.StartNew(ProfilerCategory.Render, "GPU Frame Time", 60);
                for (int i = 0; i < 60; i++) yield return null;
                Tell($"máscara da neve {(pass == 0 ? "ligada" : "desligada")}: {Mean(calls):0} desenhos, linha de desenho {Mean(thread) / 1e6:0.00} ms, placa {Mean(card) / 1e6:0.00} ms");
                calls.Dispose();
                thread.Dispose();
                card.Dispose();
            }
            feature.silhouette = silhouette;
        }

        static double Mean(ProfilerRecorder recorder)
        {
            if (!recorder.Valid || recorder.Count == 0) return -1d;
            double sum = 0d;
            for (int i = 0; i < recorder.Count; i++) sum += recorder.GetSample(i).Value;
            return sum / recorder.Count;
        }
    }
}
