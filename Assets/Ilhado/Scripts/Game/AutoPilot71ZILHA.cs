using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot71ZILHA
    {
        struct Shot
        {
            public string name;
            public Vector3 eye;
            public Vector3 aim;

            public Shot(string name, float x, float y, float z, float aimX, float aimY, float aimZ)
            {
                this.name = name;
                eye = new Vector3(x, y, z);
                aim = new Vector3(aimX, aimY, aimZ);
            }
        }

        static readonly Shot[] shots =
        {
            new Shot("a_chegando", 6f, 1.8f, 54f, 0f, 9f, 10f), new Shot("a_frente", -5f, 1.8f, 44f, 1f, 5f, 28f), new Shot("a_alto", 46f, 30f, 56f, 0f, 4f, 0f), new Shot("a_tras", -44f, 24f, -50f, 0f, 5f, 0f), new Shot("a_heliponto", -20f, 1.8f, 38f, -34f, 2f, 25f), new Shot("a_rampa", 52f, 2.2f, -1.5f, 38f, -1.5f, -1.5f),
            new Shot("b_saguao", 0.4f, 1.85f, 31f, 0f, 2.6f, 20f), new Shot("b_sonda", -12f, 1.9f, 11f, 4f, 3f, -4f), new Shot("b_sonda_cima", 12.6f, 6.1f, -9f, -4f, 3f, 4f), new Shot("b_controle", -11f, 6f, 15f, 4f, 4.5f, 6f),
            new Shot("c_poco_borda", 5.6f, 1.9f, 5.2f, -1f, -7f, -1f), new Shot("c_poco_escada", 0.6f, -2.7f, -5.7f, -1f, -6f, 6f), new Shot("c_poco_fundo", 3.4f, -6.9f, 3.6f, -2f, -3f, -3f), new Shot("c_poco_olha_cima", 2.2f, -7f, -2.4f, -0.5f, 6f, 0.6f),
            new Shot("h_topo", -6.6f, 1.85f, 6.8f, -2.5f, -0.6f, 4.8f), new Shot("h_patamar", -4.2f, 1.85f, 4.4f, -0.5f, -0.4f, 5.6f), new Shot("h_viga", 3.9f, 0.1f, 3.9f, 5.2f, -2f, -1f), new Shot("h_embaixo", 5.1f, -0.6f, -1.6f, 5.4f, -0.4f, 2.4f), new Shot("h_cruzamento", 11.5f, 1.85f, 18.85f, 18f, 1.4f, 18.6f), new Shot("h_cruzamento_b", 15.6f, 1.85f, 12f, 15.6f, 1.6f, 19f), new Shot("h_rocha", -8.4f, -13.1f, 12.1f, -14f, -12.4f, 9.6f), new Shot("h_rocha_b", -15.7f, -11.5f, 1.4f, -14.4f, -10.9f, -4f),
            new Shot("d_galeria", -18.6f, -6.95f, 12.7f, 0f, -7.4f, 12.7f), new Shot("d_galeria_sul", 18.6f, -6.95f, -12.7f, 0f, -7.4f, -12.7f), new Shot("d_cisterna", 21.4f, -6.9f, 13f, 33f, -8.8f, -4f), new Shot("d_cisterna_meio", 34f, -6.9f, 0f, 24f, -8.6f, 6f), new Shot("d_bombas", -21.6f, -6.9f, 10.6f, -34f, -7f, -6f), new Shot("d_bombas_cima", -21.4f, -2.7f, 12f, -32f, -7f, -4f),
            new Shot("e_azul", -14.4f, -2.7f, -27f, -13.6f, -2.8f, -34.5f), new Shot("e_azul_fim", -13f, -2.75f, -30f, -10f, -2.6f, -34.5f), new Shot("e_amarelo", -11.6f, -6.95f, 21.6f, -3f, -7.9f, 27f), new Shot("e_amarelo_barco", -4f, -6.95f, 22f, 0.6f, -8.2f, 28.6f),
            new Shot("f_antecamara", 3.2f, -13.5f, 14.6f, -0.4f, -14f, 9.2f), new Shot("f_camera", 12.8f, -13.5f, 16.4f, 7.4f, -14.2f, 10f), new Shot("f_rocha", -7.4f, -13.5f, 12.3f, -13f, -13.2f, 10f),
            new Shot("g_vermelha", 0.1f, -13.5f, 6.1f, 0f, -14.6f, -1.5f), new Shot("g_vermelha_vidro", 0.4f, -13.6f, 3.2f, -0.2f, -16f, 0f), new Shot("g_vermelha_baixo", 1.2f, -13.7f, 1.5f, 1.1f, -15.6f, 1.1f), new Shot("g_vermelha_cima", -4f, -13.6f, -3f, 1.4f, -11.6f, 1.4f), new Shot("g_vermelha_gravata", 3.3f, -13.55f, 5.3f, 2.1f, -14.75f, 3.6f), new Shot("g_vermelha_gravata_b", 0.6f, -13.5f, 6.2f, 2.5f, -14.5f, 3.6f)
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot71ZILHAPreto.Register();
            AutoPilot71ZILHARevisao.Register();
            AutoPilot.RegisterMode("marulhoFotos", (pilot, player, t) =>
            {
                if (t > 1f && pilot.Once("marulhoStart")) pilot.StartCoroutine(Photos(pilot, player));
            });
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-marulhoSo");
            string only = at >= 0 && at + 1 < args.Length ? args[at + 1] : string.Empty;
            player.vitals.godMode = true;
            Game.ui.hud.gameObject.SetActive(false);
            yield return new WaitForSeconds(1f);
            int count = 0;
            for (int i = 0; i < shots.Length; i++)
            {
                if (only.Length > 0 && !shots[i].name.StartsWith(only)) continue;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, shots[i].name, Deadzone.World(shots[i].eye), Deadzone.World(shots[i].aim), 1.2f);
                count++;
            }
            DeadzoneSet set = Deadzone.set;
            for (int i = 0; i < set.views.Length && (only.Length == 0 || only == "salas" || only.StartsWith("s_")); i++)
            {
                DeadzoneSet.Spot view = set.views[i];
                if (only.StartsWith("s_") && !("s_" + view.kind).StartsWith(only)) continue;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "s_" + view.kind + "_" + i.ToString("000"), Deadzone.World(view.position), Deadzone.World(view.position + Quaternion.Euler(0f, view.yaw, 0f) * Vector3.forward * 4f + Vector3.down * 0.5f), 0.5f);
                count++;
            }
            for (int i = 0; i < set.entries.Length && (only.Length == 0 || only == "entradas"); i++)
            {
                Vector3 door = Deadzone.World(set.entries[i].position);
                Vector3 way = Quaternion.Euler(0f, set.entries[i].yaw, 0f) * Vector3.forward;
                for (float t = 0f; t < 5f; t += Time.deltaTime)
                {
                    player.motor.Teleport(door + way * 1.5f + Vector3.up * 0.3f, set.entries[i].yaw + 180f);
                    yield return null;
                }
                int awake = 0;
                foreach (Enemy enemy in Object.FindObjectsByType<Enemy>(FindObjectsInactive.Exclude))
                {
                    Vector3 offset = enemy.transform.position - door;
                    offset.y *= 2.2f;
                    if (enemy.isAlive && offset.magnitude < 36f) awake++;
                }
                pilot.Note($"entrada {i}: {awake} criaturas acordadas");
            }
            pilot.Note($"{count} fotos da Perfuração Marulho");
            pilot.Leave();
        }
    }
}
