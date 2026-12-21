using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        static float measured;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterPerf() => Mode("f5Perf", Perf);

        static IEnumerator Measure(string label, float seconds)
        {
            float begin = Time.realtimeSinceStartup;
            float last = begin;
            float worst = 0f;
            int frames = 0;
            while (Time.realtimeSinceStartup - begin < seconds)
            {
                yield return null;
                float now = Time.realtimeSinceStartup;
                worst = Mathf.Max(worst, now - last);
                last = now;
                frames++;
            }
            measured = frames / Mathf.Max(0.001f, Time.realtimeSinceStartup - begin);
            FireView view = FireView.current;
            string load = view != null ? $"{view.flameCount} chamas, {view.smokeCount} fumaças, {view.litLamps} luzes" : "sem tela";
            pilot.Note($"{label}: {measured:0} quadros por segundo ({1000f / Mathf.Max(0.1f, measured):0.00} ms), pior quadro {worst * 1000f:0.0} ms, {load}, {fires.FlamingGrounds(fires.clock)} focos e {fires.BurningTrees(fires.clock)} árvores");
        }

        static IEnumerator Perf()
        {
            SetClock(false, 0.4f);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            ResourceNode tree = Grove(0, out int _);
            Vector3 center = tree.transform.position;
            Vector3 near = OpenSide(center, 18f, 0f);
            yield return MovePlayer(near);
            yield return Face(center + Vector3.up * 3f);
            yield return new WaitForSeconds(3f);
            yield return Measure("sem fogo", 6f);
            float calm = measured;
            Vector3 yard = Grounded(near + (near - center).normalized * 10f + Vector3.Cross(Vector3.up, near - center).normalized * 14f);
            yield return Face(yard + Vector3.up * 2f);
            yield return new WaitForSeconds(0.5f);
            for (int i = 0; i < 3; i++)
            {
                Boom(yard + Vector3.up * 0.3f, 5f, i == 2 ? 650f : 120f);
                yield return Measure(i == 0 ? "primeira granada" : i == 1 ? "segunda granada" : "primeira C4", 2f);
                yield return new WaitForSeconds(1f);
            }
            yield return Face(center + Vector3.up * 3f);
            for (int i = 0; i < 14; i++)
            {
                Vector3 spot = Grounded(center + Quaternion.Euler(0f, i * 51f, 0f) * Vector3.forward * (3f + i * 1.7f));
                fires.ServerIgniteArea(spot + Vector3.up * 0.2f, 3.6f, (ulong)(5000 + i));
            }
            yield return new WaitForSeconds(8f);
            pilot.Shot("fogo_no_maximo");
            yield return new WaitForSeconds(0.5f);
            yield return Measure("fogo no máximo", 8f);
            float hot = measured;
            fires.ServerExtinguishAll();
            yield return new WaitForSeconds(9f);
            yield return Measure("depois do fogo", 5f);
            air.ServerLaunch(player.OwnerClientId, player.transform.position, center);
            yield return new WaitForSeconds(StrikePlan.firstImpact - 0.3f);
            yield return Measure("bombardeio", 4f);
            pilot.Note($"custo do fogo no máximo: {1000f / hot - 1000f / calm:0.00} ms por quadro; custo do bombardeio: {1000f / measured - 1000f / calm:0.00} ms por quadro");
            Check(hot > calm * 0.35f, "quadros com fogo no máximo dentro do aceitável");
        }
    }
}
