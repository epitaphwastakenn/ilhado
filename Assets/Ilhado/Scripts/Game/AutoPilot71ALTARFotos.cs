using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71ALTAR
    {
        static IEnumerator Look(string name, Vector3 spot, Vector3 target, int pose, bool push)
        {
            Vector3 way = target - spot;
            float eye = pose == 2 ? 0.36f : pose == 1 ? 1.12f : 1.6f;
            player.motor.Teleport(spot + Vector3.up * 0.08f, Yaw(way));
            yield return null;
            GameInput.simulatedCrouch = pose == 1;
            yield return new WaitForSeconds(0.25f);
            if (pose == 2) GameInput.SimulatePress(GameButton.Prone);
            float climb = target.y - spot.y - eye;
            player.motor.AddRecoil(Mathf.Atan2(climb, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg, 0f);
            if (push) steer = Vector2.up;
            yield return new WaitForSeconds(pose == 2 ? 1.4f : 0.7f);
            pilot.Shot(name);
            steer = Vector2.zero;
            GameInput.simulatedCrouch = false;
            yield return null;
            bool stone = LensBuried(player.cameraRig.worldCamera.transform.position);
            Vector3 local = Quaternion.Inverse(altar.transform.rotation) * (player.transform.position - altar.transform.position);
            Tell($"{name}: pés em ({local.x:0.0} {local.y:0.0} {local.z:0.0}){(stone ? " CÂMERA DENTRO DA PEDRA" : string.Empty)}");
        }

        static IEnumerator View(bool third)
        {
            if (player.cameraRig.isThirdPerson != third) GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Photos()
        {
            string[] parts = Option("altarSo", "fora,perto,terceira,cima,noite,luta").Split(',');
            foreach (string which in Option("altarIndices", "0").Split(','))
            {
                int index = int.Parse(which);
                if (index >= ChallengeAltar.all.Count) continue;
                SetClock(false);
                yield return Visit(index);
                Describe(index);
                string tag = "a" + index + "_";
                yield return View(false);
                if (System.Array.IndexOf(parts, "fora") >= 0) yield return Around(tag);
                if (System.Array.IndexOf(parts, "perto") >= 0) yield return Close(tag);
                if (System.Array.IndexOf(parts, "terceira") >= 0) yield return Behind(tag);
                if (System.Array.IndexOf(parts, "cima") >= 0) yield return Above(tag);
                if (System.Array.IndexOf(parts, "noite") >= 0) yield return Dark(tag);
                if (System.Array.IndexOf(parts, "luta") >= 0) yield return Battle(tag);
            }
        }

        static void Lens(string name, Vector3 from, Vector3 to, float view)
        {
            from.y = Mathf.Max(from.y, Game.terrain.GetHeight(from.x, from.z) + 0.4f);
            pilot.DroneShot(name, from, to, view, 950f);
        }

        static IEnumerator Around(string tag)
        {
            Vector3 middle = altar.transform.position;
            for (int i = 0; i < 4; i++)
            {
                Vector3 from = Local(20f + i * 90f, 11f, 0f);
                from.y = Game.terrain.GetHeight(from.x, from.z) + 1.6f;
                Lens($"{tag}fora_{i}", from, middle + Vector3.up * 3.4f, 72f);
            }
            for (int i = 0; i < 4; i++)
            {
                Vector3 from = Local(60f + i * 90f, 7.2f, 0f);
                from.y = Game.terrain.GetHeight(from.x, from.z) + 0.9f;
                Lens($"{tag}base_{i}", from, Local(60f + i * 90f, 4.2f, 0.1f), 70f);
            }
            Lens(tag + "alto", Local(75f, 10f, 11f), middle + Vector3.up * 1.4f, 60f);
            Lens(tag + "longe", middle + Quaternion.Euler(0f, 40f, 0f) * -middle.normalized * 60f + Vector3.up * 5f, middle + Vector3.up * 7f, 50f);
            yield return null;
        }

        static IEnumerator Close(string tag)
        {
            Vector3 pillar = Local(0f, 3.85f, 0f);
            yield return Look(tag + "pe_dentro", Floor(Local(0f, 2.3f, 0f)), pillar + Vector3.up * 1.6f, 0, true);
            yield return Look(tag + "pe_lado", Floor(Local(28f, 4.2f, 0f)), pillar + Vector3.up * 1.6f, 0, true);
            yield return Look(tag + "pe_fora", Floor(Local(4f, 5.6f, 0f)), pillar + Vector3.up * 2.4f, 0, true);
            yield return Look(tag + "pe_sobe", Floor(Local(9f, 2.5f, 0f)), pillar + Vector3.up * 6f, 0, true);
            yield return Look(tag + "pe_pedestal", Floor(Local(60f, 2.2f, 0f)), altar.transform.position + Vector3.up * 1.5f, 0, true);
            yield return Look(tag + "agachado", Floor(Local(28f, 4.2f, 0f)), pillar + Vector3.up * 0.9f, 1, true);
            yield return Look(tag + "agachado_pedestal", Floor(Local(60f, 2.2f, 0f)), altar.transform.position + Vector3.up * 1.1f, 1, true);
            yield return Look(tag + "deitado", Floor(Local(20f, 3.4f, 0f)), pillar + Vector3.up * 0.6f, 2, true);
        }

        static IEnumerator Behind(string tag)
        {
            yield return View(true);
            for (int i = 0; i < 3; i++)
            {
                Vector3 spot = Floor(Local(i * 14f - 14f, 2.5f, 0f));
                Vector3 pillar = Local(0f, 3.85f, 0f);
                yield return Look($"{tag}terceira_{i}", spot, spot + (spot - pillar).normalized * 4f + Vector3.up * (1.2f + i * 0.5f), 0, false);
            }
            Vector3 outside = Floor(Local(0f, 5.4f, 0f));
            yield return Look(tag + "terceira_fora", outside, outside + (outside - altar.transform.position).normalized * 4f + Vector3.up * 1.6f, 0, false);
            yield return View(false);
        }

        static IEnumerator Above(string tag)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector3 over = i == 0 ? altar.transform.position + Vector3.up * 4f : Local(i == 1 ? 0f : 120f, i == 1 ? 1.8f : 3.4f, 11f);
                player.motor.Teleport(over, Yaw(altar.transform.position - over));
                yield return new WaitForSeconds(1.1f);
                player.motor.AddRecoil(-35f, 0f);
                yield return new WaitForSeconds(0.3f);
                pilot.Shot($"{tag}cima_{i}");
                yield return null;
            }
        }

        static IEnumerator Battle(string tag)
        {
            AltarSystem.instance.forcedRoll = 0.5f;
            player.motor.Teleport(Floor(Local(60f, 2.7f, 0f)) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.4f);
            AltarSystem.instance.ServerActivate(altar, player);
            yield return new WaitForSeconds(altar.summonTime * 0.8f);
            Lens(tag + "invoca", Local(80f, 15f, 5f), altar.transform.position + Vector3.up * 3f, 66f);
            yield return new WaitForSeconds(altar.summonTime * 0.2f + 1.2f);
            Lens(tag + "luta", Local(80f, 18f, 7f), altar.transform.position + Vector3.up * 3f, 66f);
            pilot.Shot(tag + "luta_jogador");
            yield return null;
            KillAll();
            yield return new WaitForSeconds(3.5f);
            Lens(tag + "apagado", Local(20f, 11f, 2f), altar.transform.position + Vector3.up * 3.4f, 72f);
        }

        static void KillAll()
        {
            for (int i = Game.enemies.active.Count - 1; i >= 0; i--)
            {
                Enemy enemy = i < Game.enemies.active.Count ? Game.enemies.active[i] : null;
                if (enemy != null && enemy.isAlive) enemy.ServerKill();
            }
        }

        static IEnumerator Dark(string tag)
        {
            SetClock(true);
            player.motor.Teleport(Floor(Local(80f, 13f, 0f)) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(4f);
            Vector3 from = Local(20f, 11f, 0f);
            from.y = Game.terrain.GetHeight(from.x, from.z) + 1.6f;
            Lens(tag + "noite", from, altar.transform.position + Vector3.up * 3.4f, 72f);
            SetClock(false);
            yield return new WaitForSeconds(1f);
        }
    }
}
