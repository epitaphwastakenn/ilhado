using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80CORPO
    {
        static IEnumerator Film(AutoPilot pilot, PlayerAgent player)
        {
            string wanted = Option("-armas", "machado,picareta,pe_de_cabra,facao,taco,martelo,faca,punhos,espada_longa");
            foreach (char eye in Option("-vista", "1"))
            {
                bool third = eye == '3';
                player.cameraRig.SetThirdPerson(third);
                if (third) player.cameraRig.thirdPersonOffset = new Vector3(1.1f, 0.3f, -2.1f);
                AutoPilotFilme film = AutoPilotFilme.Begin(pilot, third ? "corpo_3p" : "corpo_1p", 60);
                yield return film.Ready();
                film.clean = true;
                foreach (string id in wanted.Split(','))
                {
                    bool rock = id.StartsWith("picareta");
                    if (rock) Stand(player, ResourceKind.Stone, 1f);
                    else Stand(player, ResourceKind.Wood, 1.05f);
                    yield return new WaitForSeconds(0.35f);
                    yield return Take(player, id);
                    yield return new WaitForSeconds(0.55f);
                    bool art = player.weapon.act.art != null;
                    yield return Swing(player, art, 2.3f);
                    yield return new WaitForSeconds(0.5f);
                    Time.timeScale = 0.2f;
                    yield return Swing(player, art, art ? 0.95f : 1.1f);
                    Time.timeScale = 1f;
                    yield return new WaitForSeconds(0.35f);
                }
                film.End();
                pilot.Note($"OK filme {(third ? 3 : 1)} segundos={film.seconds:0.0}");
                yield return new WaitForSeconds(1f);
            }
        }

        static IEnumerator Swing(PlayerAgent player, bool art, float seconds)
        {
            float start = Time.time;
            bool pressed = false;
            while (Time.time - start < seconds)
            {
                bool press = art ? Mathf.Repeat(Time.time - start, 0.12f) < 0.05f : true;
                if (press && !pressed) GameInput.simulatedFireFrame = Time.frameCount;
                pressed = press;
                firing = press;
                yield return null;
            }
            firing = false;
        }
    }
}
