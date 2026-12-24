using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot71PROPS
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("propsFotos", (pilot, player, t) =>
            {
                if (t > 1f && pilot.Once("propsStart")) pilot.StartCoroutine(Photos(pilot, player));
            });
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Game.ui.hud.gameObject.SetActive(false);
            AutoPilot7ZONAS.SetClock(false, 0.36f);
            yield return new WaitForSeconds(1f);
            var seen = new HashSet<string>();
            int shots = 0;
            foreach (DeadzoneSet set in Object.FindObjectsByType<DeadzoneSet>())
            {
                string name = set.name.Replace("(Clone)", string.Empty);
                if (!name.Contains("_l_") && !name.Contains("_b_") || !seen.Add(name)) continue;
                Vector3 spot = set.transform.position;
                float away = Mathf.Max(1.9f, set.flat * 1.15f + 1.1f);
                Vector3 eye = spot + set.transform.rotation * new Vector3(0.62f, 0f, 0.78f) * away;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, name, AutoPilot7ZONAS.Above(eye, 1.6f), spot + Vector3.up * Mathf.Min(0.9f, set.flat * 0.35f), 0.7f);
                shots++;
            }
            pilot.Note((shots >= 20 ? "OK    " : "FALHA ") + $"fotos de {shots} peças de entulho e cerca");
            pilot.Leave();
        }
    }
}
