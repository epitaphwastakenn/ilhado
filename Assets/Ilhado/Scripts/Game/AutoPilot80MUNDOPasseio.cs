using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80MUNDO
    {
        struct Take
        {
            public Vector3 from;
            public Vector3 to;
            public Vector3 lookFrom;
            public Vector3 lookTo;
            public float seconds;
        }

        static List<Take> Takes()
        {
            var takes = new List<Take>();
            void Add(Vector3 from, Vector3 to, Vector3 lookFrom, Vector3 lookTo, float seconds) => takes.Add(new Take { from = from, to = to, lookFrom = lookFrom, lookTo = lookTo, seconds = seconds });
            var veil = new Vector3(0f, 58f, 0f);
            Vector3 citadel = Heart("cidadela", 18f);
            Add(On(250f, 168f, 4f), On(262f, 172f, 9f), veil, veil + Vector3.up * 14f, 6.5f);
            Add(On(268f, 304f, 2f), On(268f, 296f, 2.4f), veil, veil, 5.5f);
            Add(On(332f, 292f, 64f), On(350f, 268f, 58f), citadel, citadel, 7f);
            Add(Heart("cidadela", 96f), Heart("cidadela", 78f), new Vector3(0f, 34f, 0f), new Vector3(0f, 26f, 0f), 6f);
            Add(On(99f, 560f, 5f), On(99.5f, 520f, 6f), Heart("ponte", -16f), Heart("ponte", -10f), 6f);
            Add(On(302f, 276f, 26f), On(314f, 262f, 22f), Heart("vila", 6f), Heart("vila", 6f), 7f);
            Add(On(203f, 204f, 11f), On(212f, 196f, 9f), Heart("afundado", 8f), Heart("afundado", 9f), 6.5f);
            Add(On(42f, 346f, 28f), On(48f, 340f, 24f), On(52f, 470f, 4f), On(56f, 470f, 6f), 6f);
            Add(On(147f, 292f, 40f), On(155f, 284f, 34f), Heart("nadir", 6f), Heart("nadir", 6f), 6.5f);
            Add(On(180f, 330f, 150f), On(192f, 322f, 128f), citadel, Vector3.up * 40f, 7.5f);
            return takes;
        }

        static IEnumerator Tour(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            SetPhase(0.45f);
            PlayerCameraRig rig = player.cameraRig;
            List<Take> takes = Takes();
            for (int i = 0; i < takes.Count; i++)
            {
                Place(rig, takes[i], 0f);
                yield return new WaitForSeconds(0.7f);
            }
            AutoPilotFilme film = AutoPilotFilme.Begin(pilot, "passeio", 60);
            film.clean = true;
            yield return film.Ready();
            for (int i = 0; i < takes.Count; i++)
            {
                Take take = takes[i];
                int total = Mathf.RoundToInt(take.seconds * 60f);
                int first = film.frameCount;
                pilot.Note($"plano {i} em {film.seconds:0.00}");
                while (film.frameCount - first < total)
                {
                    float share = (film.frameCount - first) / (float)total;
                    Place(rig, take, share);
                    yield return null;
                }
            }
            film.End();
            rig.held = false;
            yield return new WaitForSeconds(3f);
        }

        static void Place(PlayerCameraRig rig, Take take, float share)
        {
            Vector3 eye = Vector3.Lerp(take.from, take.to, share);
            rig.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(Vector3.Lerp(take.lookFrom, take.lookTo, share) - eye));
            rig.held = true;
        }
    }
}
