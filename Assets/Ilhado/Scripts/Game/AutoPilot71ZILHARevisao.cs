using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot71ZILHARevisao
    {
        static readonly Vector3 middle = new Vector3(0f, -15.4f, 0f);

        public static void Register()
        {
            AutoPilot.RegisterMode("marulhoRevisao", (pilot, player, t) =>
            {
                if (t > 1f && pilot.Once("marulhoRevisao")) pilot.StartCoroutine(Run(pilot, player));
            });
            AutoPilot.RegisterMode("marulhoRede", (pilot, player, t) =>
            {
                if (t > 1f && pilot.Once("marulhoRede")) pilot.StartCoroutine(Same(pilot));
            });
            AutoPilot.ShareMode("marulhoRede");
        }

        static string Sum<T>() where T : Component
        {
            int count = 0;
            long sum = 0;
            foreach (T item in Object.FindObjectsByType<T>(FindObjectsInactive.Include))
            {
                Vector3 local = Quaternion.Euler(0f, -Deadzone.yaw, 0f) * (item.transform.position - Deadzone.center);
                if (new Vector2(local.x, local.z).magnitude > Deadzone.radius) continue;
                count++;
                sum += WorldNoise.Combine(WorldNoise.Combine(Mathf.RoundToInt(local.x * 5f), Mathf.RoundToInt(local.y * 5f)), WorldNoise.Combine(Mathf.RoundToInt(local.z * 5f), Mathf.RoundToInt(Mathf.Repeat(item.transform.eulerAngles.y + 1f, 360f) / 10f)));
            }
            return $"{typeof(T).Name} {count} soma {sum}";
        }

        static IEnumerator Same(AutoPilot pilot)
        {
            yield return new WaitForSeconds(12f);
            pilot.Note($"IGUAL servidor={Game.isServer} {Sum<SecretDoor>()}; {Sum<SecretPaper>()}; {Sum<LootCrate>()}; {Sum<WorldDoor>()}");
        }

        static string Argument(string name, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, name);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static IEnumerator Look(AutoPilot pilot, PlayerAgent player, string name, float x, float y, float z, float aimX, float aimY, float aimZ, float settle) => AutoPilot7ZONAS.Gaze(pilot, player, name, Deadzone.World(new Vector3(x, y, z)), Deadzone.World(new Vector3(aimX, aimY, aimZ)), settle);

        static IEnumerator Well(AutoPilot pilot, PlayerAgent player, string tag)
        {
            yield return Look(pilot, player, tag + "_1entra", 0.1f, -13.5f, 6.1f, 0f, -14.65f, -1.5f, 3f);
            yield return Look(pilot, player, tag + "_2beira", 0.4f, -13.5f, 4.6f, 0f, -16.2f, 0.6f, 1.2f);
            yield return Look(pilot, player, tag + "_3baixo", 1.3f, -13.75f, 1.3f, 1.1f, -16f, 0.9f, 1.2f);
            yield return Look(pilot, player, tag + "_4cima", -3.6f, -13.7f, -2.8f, 1.4f, -11.4f, 1.6f, 1.2f);
            yield return Look(pilot, player, tag + "_5gravata", 3.4f, -13.5f, 5.3f, 1.4f, -15.1f, 2.4f, 1.2f);
            yield return Look(pilot, player, tag + "_6racha", 0.75f, -14.35f, 0.55f, 0.1f, -15.42f, -0.2f, 1.2f);
            yield return Look(pilot, player, tag + "_7baus", 0.4f, -13.5f, 1.5f, -0.2f, -14.4f, -5.6f, 1.2f);
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            string only = Argument("-marulhoSo", string.Empty);
            player.vitals.godMode = true;
            Game.ui.hud.gameObject.SetActive(false);
            AutoPilot7ZONAS.SetClock(false, 0.4f);
            yield return new WaitForSeconds(1f);
            if (only.Length == 0 || only.Contains("poco"))
            {
                yield return Well(pilot, player, "p_dia");
                for (int i = 0; i < 9; i++)
                {
                    float angle = Mathf.Lerp(8f, 200f, i / 8f) * Mathf.Deg2Rad;
                    var eye = new Vector3(Mathf.Sin(angle) * 5.35f, -13.5f, Mathf.Cos(angle) * 5.35f);
                    Vector3 aim = middle + new Vector3(Mathf.Sin(angle + 0.7f), 0f, Mathf.Cos(angle + 0.7f)) * 1.6f;
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, "q_volta_" + i, Deadzone.World(eye), Deadzone.World(aim), 0.7f);
                }
                for (int i = 0; i < 6; i++) yield return Look(pilot, player, "r_passo_" + i, Mathf.Lerp(-1.6f, 1.6f, i / 5f), -13.75f, 1.4f, Mathf.Lerp(-1.6f, 1.6f, i / 5f), -16f, 0.4f, 0.15f);
                AutoPilot7ZONAS.SetClock(true, 0.5f);
                yield return new WaitForSeconds(1.5f);
                yield return Well(pilot, player, "p_noite");
                AutoPilot7ZONAS.SetClock(false, 0.4f);
                yield return new WaitForSeconds(1f);
            }
            if (only.Length == 0 || only.Contains("salas"))
            {
                yield return Look(pilot, player, "t_amarelo_a", -8.4f, -6.95f, 21.6f, -3f, -7.7f, 28f, 1.6f);
                yield return Look(pilot, player, "t_amarelo_b", -2.4f, -6.95f, 23.6f, 0f, -7.6f, 30.4f, 1f);
                yield return Look(pilot, player, "t_amarelo_c", -8.6f, -6.95f, 27.6f, -13f, -7.7f, 26f, 1f);
                yield return Look(pilot, player, "t_amarelo_d", -5.8f, -7f, 23.6f, -5.8f, -7.7f, 20.8f, 1f);
                yield return Look(pilot, player, "t_passarela_a", 2.6f, 6.05f, -13.6f, -4f, 5.2f, -13.7f, 1.6f);
                yield return Look(pilot, player, "t_passarela_b", -3.4f, 6.05f, -12.8f, 3.6f, 5f, -13.9f, 1f);
                yield return Look(pilot, player, "t_fundo_a", 15.4f, -13.55f, 15.4f, 14.4f, -14.4f, 21f, 1.6f);
                yield return Look(pilot, player, "t_fundo_b", 15.5f, -13.55f, 21.8f, 14.3f, -14.5f, 17f, 1f);
                yield return Look(pilot, player, "t_chuveiro_a", -3.5f, 1.85f, 13f, -7f, 0.9f, 16.6f, 1.6f);
                yield return Look(pilot, player, "t_chuveiro_b", -7.6f, 1.85f, 15f, -4.6f, 1.2f, 12.3f, 1f);
                yield return Look(pilot, player, "t_farmacia_a", -24.7f, 1.85f, 4.5f, -29f, 0.6f, 1.4f, 1.6f);
                yield return Look(pilot, player, "t_farmacia_b", -29.3f, 1.85f, 1.3f, -24.4f, 1f, 3.8f, 1f);
                yield return Look(pilot, player, "t_banheiro", 13f, 6.05f, 31f, 15.4f, 4.8f, 28.9f, 1.6f);
                yield return Look(pilot, player, "t_camara_fria", -21.4f, 1.8f, 28f, -24.4f, 1.6f, 31f, 1.6f);
                yield return Look(pilot, player, "u_ar_corr_o", -15.6f, 1.85f, 10f, -15.8f, 2.2f, 2.6f, 1.6f);
                yield return Look(pilot, player, "u_ar_corr_n", -9f, 1.85f, 19f, -14f, 2f, 17.6f, 1f);
                yield return Look(pilot, player, "u_ar_corr1_s", 14f, -2.75f, -10.2f, 23f, -2.6f, -10.8f, 1.2f);
                yield return Look(pilot, player, "u_ar_mapas", 13.5f, -2.75f, -18f, 20f, -2.4f, -15f, 1f);
                yield return Look(pilot, player, "u_ar_gal_n", 0f, -6.95f, 11.8f, 3.4f, -6.9f, 14.4f, 1.2f);
                yield return Look(pilot, player, "u_ar_camera", 8.6f, -13.5f, 13.4f, 8f, -13f, 17.6f, 1.2f);
                yield return Look(pilot, player, "u_escada_n", 15.2f, 1.85f, 21.9f, 12.3f, 2.1f, 21f, 1f);
                yield return Look(pilot, player, "u_fora_200", 30f, 8f, 200f, 0f, 14f, 0f, 2.5f);
            }
            if (only.Length == 0 || only.Contains("fora"))
            {
                yield return Look(pilot, player, "v_frente_a", 2f, 1.8f, 54f, -1f, 3f, 34f, 2.5f);
                yield return Look(pilot, player, "v_frente_b", 25f, 1.8f, 47f, -4f, 1.6f, 40f, 1f);
                yield return Look(pilot, player, "v_frente_c", -5f, 1.8f, 47.5f, -9f, 1.3f, 41f, 1f);
                yield return Look(pilot, player, "v_frente_d", -13f, 1.8f, 49.5f, -21f, 1.2f, 43f, 1f);
                yield return Look(pilot, player, "v_frente_alto", 30f, 20f, 78f, -2f, 0f, 38f, 1.5f);
                yield return Look(pilot, player, "v_oeste_a", -57f, 1.8f, 3f, -38f, 2f, 4f, 1.5f);
                yield return Look(pilot, player, "v_oeste_b", -53f, 1.8f, 15.4f, -48.9f, 1f, 10.4f, 1f);
                yield return Look(pilot, player, "v_sul_a", 12f, 1.8f, -57f, 13f, 2.4f, -32f, 1.5f);
                yield return Look(pilot, player, "v_sul_b", 28f, 1.8f, -47.6f, 21f, 1f, -40f, 1f);
                yield return Look(pilot, player, "v_leste_a", 57f, 1.8f, 11f, 38f, 2f, 10.5f, 1.5f);
                yield return Look(pilot, player, "v_leste_b", 56f, 1.8f, -4f, 40f, -0.4f, -1.4f, 1f);
                AutoPilot7ZONAS.SetClock(true, 0.5f);
                yield return new WaitForSeconds(1.5f);
                yield return Look(pilot, player, "v_noite_frente", 2f, 1.8f, 54f, -1f, 3f, 34f, 1.5f);
                AutoPilot7ZONAS.SetClock(false, 0.4f);
            }
            if (only.Length == 0 || only.Contains("lanterna"))
            {
                int holes = 0;
                for (int i = 0; i < 48; i++)
                {
                    for (int k = 1; k < 9; k++)
                    {
                        float turn = i * 7.5f * Mathf.Deg2Rad;
                        float lift = k * 10f * Mathf.Deg2Rad;
                        Vector3 from = Deadzone.World(new Vector3(0.3f, -12.9f, 0.3f));
                        Vector3 way = Deadzone.World(new Vector3(0.3f + Mathf.Sin(turn) * Mathf.Cos(lift), -12.9f + Mathf.Sin(lift), 0.3f + Mathf.Cos(turn) * Mathf.Cos(lift))) - from;
                        if (!Physics.Raycast(from, way, 7.4f, Layers.worldMask, QueryTriggerInteraction.Ignore)) holes++;
                    }
                }
                pilot.Note($"{(holes == 0 ? "OK" : "FALHA")} cúpula fechada: {holes} furos em 384 raios");
                AutoPilot7ZONAS.SetClock(true, 0.5f);
                player.flashlight.Value = true;
                yield return new WaitForSeconds(1.5f);
                yield return Look(pilot, player, "w_compressores", -7f, -2.75f, 12.6f, -16f, -3.2f, 16f, 1.6f);
                yield return Look(pilot, player, "w_ventilacao", -9f, -2.75f, -7.6f, -17f, -3f, 4f, 1.2f);
                yield return Look(pilot, player, "w_valvulas", -3f, -6.95f, -15.6f, -10f, -7.4f, -20.6f, 1.2f);
                yield return Look(pilot, player, "w_lama", -13f, 1.85f, -15.8f, -13f, 1.2f, -26f, 1.2f);
                yield return Look(pilot, player, "w_galeria", -18f, -6.95f, -12.7f, 0f, -7.4f, -12.7f, 1.2f);
                yield return Look(pilot, player, "w_dormitorio", -13f, 6.05f, 21f, -13f, 5f, 30f, 1.2f);
                yield return Look(pilot, player, "w_poco", 0.4f, -2.75f, -5.7f, -1f, -7f, 5f, 1.2f);
                yield return Look(pilot, player, "w_gruta", -8.4f, -13.1f, 12.1f, -14f, -12.4f, 9.6f, 1.2f);
                player.flashlight.Value = false;
                AutoPilot7ZONAS.SetClock(false, 0.4f);
            }
            if (only.Contains("todas"))
            {
                DeadzoneSet.Spot[] views = Deadzone.set.views;
                for (int i = 0; i < views.Length; i++) yield return AutoPilot7ZONAS.Gaze(pilot, player, "s_" + i.ToString("000") + "_" + views[i].kind, Deadzone.World(views[i].position), Deadzone.World(views[i].position + Quaternion.Euler(0f, views[i].yaw, 0f) * Vector3.forward * 4f + Vector3.down * 0.5f), 0.5f);
            }
            pilot.Note("fotos da revisão da ilha");
            pilot.Leave();
        }
    }
}
