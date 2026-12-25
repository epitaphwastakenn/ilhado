using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot75COLISAO
    {
        public static void Register()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-colisao75") >= 0) PoiBuild.recordAll = true;
            AutoPilot.RegisterMode("colisao75", Run);
        }

        static void Run(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t < 2f || !pilot.Once("colisao75")) return;
            var known = new Dictionary<Vector3Int, List<Vector3>>();
            foreach (BoxCollider box in Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))
            {
                if (box.name != "Colisor") continue;
                Vector3Int key = Key(box.size * 0.5f);
                if (!known.TryGetValue(key, out List<Vector3> spots)) known[key] = spots = new List<Vector3>();
                spots.Add(box.transform.TransformPoint(box.center));
            }
            int total = 0;
            int bad = 0;
            int walls = 0;
            int hollow = 0;
            float worst = 0f;
            foreach (PoiRecord record in Game.pois.buildRecords)
            {
                int here = 0;
                int wrong = 0;
                int thin = 0;
                int open = 0;
                float far = 0f;
                foreach (PoiPart part in record.parts)
                {
                    if (part.role == PartRole.Structure && part.shape == PartShape.Box && part.half.y > 0.8f && Mathf.Min(part.half.x, part.half.z) < 0.25f && Mathf.Max(part.half.x, part.half.z) > 0.4f)
                    {
                        thin++;
                        if (Physics.CheckBox(part.center, Vector3.one * 0.03f, part.rotation, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                        open++;
                        pilot.Note($"      oca {record.GroupName(part.group)} de {record.GroupName(record.Root(part.group))}, tamanho {part.half * 2f}");
                    }
                    if (part.role != PartRole.Collider) continue;
                    here++;
                    float nearest = 99f;
                    if (known.TryGetValue(Key(part.half), out List<Vector3> spots)) foreach (Vector3 spot in spots) nearest = Mathf.Min(nearest, Vector3.Distance(spot, part.center));
                    if (nearest > 0.05f) wrong++;
                    far = Mathf.Max(far, nearest);
                }
                total += here;
                bad += wrong;
                walls += thin;
                hollow += open;
                worst = Mathf.Max(worst, far);
                pilot.Note($"   {record.name}: {wrong} de {here} fora do lugar, até {far:0.00} m; paredes ocas {open} de {thin}");
            }
            pilot.Note((bad == 0 ? "OK" : "FALHA") + $" colisão: {bad} de {total} fora do lugar, até {worst:0.00} m; paredes ocas {hollow} de {walls}");
            pilot.Leave();
        }

        static Vector3Int Key(Vector3 half) => Vector3Int.RoundToInt(half * 1000f);
    }
}
