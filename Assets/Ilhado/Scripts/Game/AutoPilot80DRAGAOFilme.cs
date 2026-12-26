using System.Collections;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(4000)]
    public class AutoPilot80DRAGAOFilme : MonoBehaviour
    {
        public DragaoGeodo dragon;
        public PlayerAgent player;
        public string shot;
        public float clock;

        Vector3 focus;
        Vector3 eye;
        bool settled;

        public void Cut(string name)
        {
            shot = name;
            clock = 0f;
            settled = false;
        }

        void LateUpdate()
        {
            if (player == null || player.cameraRig == null || string.IsNullOrEmpty(shot)) return;
            clock += Time.deltaTime;
            Vector3 arena = Game.pois.bossArena;
            Vector3 middle = dragon != null ? dragon.bodyRig.bones[DragonRig.body].position : arena + Vector3.up * 6f;
            Vector3 head = dragon != null ? dragon.bodyRig.bones[DragonRig.head].position : middle;
            Vector3 man = player.transform.position;
            Vector3 wantEye;
            Vector3 wantFocus;
            float fov = 58f;
            float ease = 5f;
            switch (shot)
            {
                case "chegada":
                    wantEye = man + new Vector3(-2.4f, 1.1f, -3.2f);
                    wantFocus = Vector3.Lerp(middle, arena + Vector3.up * 7f, 0.35f);
                    fov = 72f;
                    ease = 9f;
                    break;
                case "rosto":
                    wantEye = head + dragon.transform.forward * 8.5f + dragon.transform.right * Mathf.Lerp(5f, 2.4f, clock / 4f) + Vector3.down * 1.6f;
                    wantFocus = head + dragon.transform.forward * 1.6f;
                    fov = 48f;
                    break;
                case "sopro":
                    wantEye = dragon.transform.position + Quaternion.Euler(0f, 62f + clock * 4f, 0f) * dragon.transform.forward * 27f + Vector3.up * 5.5f;
                    wantFocus = Vector3.Lerp(middle, man, 0.35f);
                    fov = 62f;
                    break;
                case "vendaval":
                    wantEye = man + (man - middle).normalized * 7f + Vector3.Cross(Vector3.up, dragon.transform.forward) * 4f;
                    wantEye.y = man.y + 1.4f;
                    wantFocus = middle + Vector3.up * 2.5f;
                    fov = 68f;
                    break;
                case "voo":
                    wantEye = man + new Vector3(4f, 2.2f, -6f);
                    wantFocus = middle;
                    fov = 60f;
                    ease = 7f;
                    break;
                case "canto":
                    Vector3 spire = dragon.spire.Value;
                    wantEye = spire + Quaternion.Euler(0f, 150f + clock * 7f, 0f) * Vector3.forward * 33f + Vector3.up * 5f;
                    wantFocus = spire + Vector3.up * 11f;
                    fov = 60f;
                    break;
                default:
                    wantEye = middle + Quaternion.Euler(0f, 200f + clock * 6f, 0f) * Vector3.forward * 25f;
                    wantEye.y = BossWorld.TerrainHeight(wantEye) + 3.5f;
                    wantFocus = middle;
                    break;
            }
            wantEye.y = Mathf.Max(wantEye.y, BossWorld.TerrainHeight(wantEye) + 0.9f);
            float blend = settled ? 1f - Mathf.Exp(-ease * Time.deltaTime) : 1f;
            settled = true;
            eye = Vector3.Lerp(eye, wantEye, blend);
            focus = Vector3.Lerp(focus, wantFocus, blend);
            Camera view = player.cameraRig.worldCamera;
            view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focus - eye));
            view.fieldOfView = fov;
        }

        public static IEnumerator Direct(AutoPilot pilot, PlayerAgent player, System.Func<DragaoGeodo> spawn)
        {
            player.vitals.godMode = true;
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.5f);
            var film = AutoPilotFilme.Begin(pilot, "dragao", 30);
            film.clean = true;
            yield return film.Ready();
            var director = new GameObject("DiretorDoDragao").AddComponent<AutoPilot80DRAGAOFilme>();
            director.player = player;
            DragaoGeodo dragon = spawn();
            director.dragon = dragon;
            if (dragon == null) yield break;
            director.Cut("chegada");
            while (dragon.introProgress < 0.7f) yield return null;
            director.Cut("rosto");
            while (dragon.isIntro) yield return null;
            yield return new WaitForSeconds(1.2f);
            yield return Act(dragon, director, "sopro", "sopro", 7f);
            yield return Act(dragon, director, "vendaval", "vendaval", 7f);
            yield return Act(dragon, director, "rasante", "voo", 21f);
            dragon.ServerSetHealth01(0.45f);
            dragon.forcedMove = "canto";
            director.Cut("volta");
            yield return new WaitForSeconds(3.6f);
            director.Cut("canto");
            float limit = Time.time + 19f;
            while (Time.time < limit && dragon.animState.Value != (byte)DragonAct.Downed) yield return null;
            dragon.ServerKill();
            director.Cut("volta");
            yield return new WaitForSeconds(8.2f);
            film.End();
            pilot.Leave();
        }

        static IEnumerator Act(DragaoGeodo dragon, AutoPilot80DRAGAOFilme director, string move, string shot, float seconds)
        {
            dragon.forcedMove = move;
            director.Cut(shot);
            float limit = Time.time + seconds;
            yield return new WaitForSeconds(2f);
            while (Time.time < limit && dragon.animState.Value != 0) yield return null;
        }
    }
}
