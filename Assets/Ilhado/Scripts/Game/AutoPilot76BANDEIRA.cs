using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6BASE
    {
        static IEnumerator Banner()
        {
            ClearAll();
            yield return Wait(0.5f);
            var heard = new List<string>();
            System.Action<string, Color> listen = (text, color) => heard.Add(text);
            GameEvents.notified += listen;
            foreach (string owner in new[] { neighbour, null })
            {
                StructurePiece piece = Spawn("bandeira", site, 0f, owner);
                yield return Wait(0.5f);
                float radius = piece.flag.radius;
                heard.Clear();
                int most = 0;
                foreach (float away in new[] { radius + 6f, radius + 1f, radius - 3f, 6f, radius + 6f })
                {
                    player.ServerTeleport(Ground(site + Vector3.right * away) + Vector3.up * 0.3f, 270f);
                    yield return Wait(1.6f);
                    most = Mathf.Max(most, Object.FindObjectsByType<GroundCircle>().Count(circle => circle.isActiveAndEnabled && Vector3.Distance(circle.transform.position, piece.transform.position) < 3f));
                }
                int notices = heard.Count(text => text.Contains("erritório"));
                if (owner != null) Check("base do vizinho: sem círculo e sem aviso", most == 0 && notices == 0, most + " círculos, " + notices + " avisos");
                else Check("minha base: círculo aparece, sem aviso", most > 0 && notices == 0, most + " círculos, " + notices + " avisos");
                piece.ServerDestroy(false);
                yield return Wait(0.8f);
            }
            GameEvents.notified -= listen;
        }
    }
}
