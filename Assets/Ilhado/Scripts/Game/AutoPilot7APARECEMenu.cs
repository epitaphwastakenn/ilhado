using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7APARECE
    {
        [DefaultExecutionOrder(1900)]
        sealed class MenuJudge : MonoBehaviour
        {
            VultoMenu shown;
            int removed = -1;
            int removedMost;
            int placed = -1;
            int most;
            int seen;
            bool ended;
            bool placedNow;

            void Start() => StartCoroutine(Run());

            void Hear(string text, VultoMenu menu)
            {
                shown = menu;
                if (text == "posto")
                {
                    placedNow = true;
                    Say($"posto a {Vector3.Distance(menu.mouth, Eye().transform.position):0} m");
                    return;
                }
                removed = judge.Differ(menu.figure, out removedMost);
                judge.Keep("z_saiu");
                ended = true;
            }

            IEnumerator Run()
            {
                while (AutoPilot71MENU.busy) yield return null;
                Time.captureFramerate = 30;
                VultoMenu.traced = Hear;
                judge = new GameObject("[Juiz]").AddComponent<Judge>();
                judge.title = "menu";
                float limit = Time.realtimeSinceStartup + 150f;
                int frame = 0;
                bool startled = false;
                float staring = 0f;
                while (!ended && Time.realtimeSinceStartup < limit)
                {
                    yield return null;
                    if (Time.frameCount % 300 == 0 && frame == 0 && Time.frameCount < 1900) Say(VultoDirector.current.GetComponent<VultoMenu>().story);
                    if (shown == null || shown.figure == null) continue;
                    frame++;
                    if (shown.phase == "Staring") staring += Time.deltaTime;
                    if (!startled && staring > 5f && !Has("-vultoPaciente"))
                    {
                        startled = true;
                        Vector3 port = Eye().WorldToViewportPoint(shown.mouth + Vector3.up * 9f);
                        Check(shown.Near(new Vector2(port.x + 0.02f, port.y)) && !shown.Near(new Vector2(port.x - 0.3f, port.y)), "mouse perto dele conta, longe nao");
                        shown.Startle();
                    }
                }
                Say($"MENU posto {placed} px, maximo {most} px, visto em {seen} medidas, encarou {staring:0.0} s, saiu com {removed} px (forca {removedMost})");
                Check(ended && placed == 0 && removed == 0 && most > 20, "menu: entra e sai sem pixel visivel e fica visivel no meio");
                Say("VULTO total OK=" + passed + " FALHA=" + failed);
                Application.Quit();
            }

            void LateUpdate()
            {
                if (shown == null || shown.figure == null || ended) return;
                if (!placedNow && Time.frameCount % 5 != 0) return;
                int count = judge.Differ(shown.figure, out int _);
                if (placedNow) placed = count;
                placedNow = false;
                most = Mathf.Max(most, count);
                if (count > 0) seen++;
                if (Time.frameCount % 15 == 0) judge.Keep($"m_{Time.frameCount:00000}_{shown.phase}");
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void MenuBoot()
        {
            if (!Has("-vultoMenuProva")) return;
            VultoMenu.invited = true;
            new GameObject("[MenuProva]").AddComponent<MenuJudge>();
        }
    }
}
