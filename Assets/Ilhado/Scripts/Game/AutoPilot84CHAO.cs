using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot84CHAO
    {
        const float gateDrop = 0.1f;
        const float gateGap = 1.4f;
        const float roadLift = 0.02f;

        public static int Judge(AutoPilot pilot)
        {
            var faults = new List<string>();
            foreach (PoiSite site in Game.pois.siteList) if (site.piece.Length > 0) Gates(site, faults);
            Weeds(faults);
            foreach (string fault in faults) pilot.Note("  PROBLEMA " + fault);
            pilot.Note($"  CHAO emendas e mato: {faults.Count} problemas, {(TerrainGenerator.scatterTrace != null ? TerrainGenerator.scatterTrace.Count : 0)} plantas e pedras olhadas");
            return faults.Count;
        }

        static Vector3 Local(PoiSite site, Vector3 point) => Quaternion.Euler(0f, -site.yaw, 0f) * (point - site.info.position);

        static bool Tread(Vector2 point, out RaycastHit hit, out float above)
        {
            float ground = Game.terrain.GetHeight(point.x, point.y);
            above = 0f;
            bool found = Physics.Raycast(new Vector3(point.x, ground + 2.2f, point.y), Vector3.down, out hit, 3.4f, Layers.groundMask, QueryTriggerInteraction.Ignore);
            if (found) above = hit.point.y - ground;
            return found;
        }

        static float Wide(Vector2 center, Vector2 aside)
        {
            float width = 0f;
            for (int side = -1; side <= 1; side += 2)
            {
                for (float u = 0.25f; u <= 6f; u += 0.25f)
                {
                    Vector2 point = center + aside * (side * u);
                    if ((!Tread(point, out _, out float above) || above < roadLift) && !Game.terrain.Floored(point.x, point.y)) break;
                    width += 0.25f;
                }
            }
            return width;
        }

        static void Gates(PoiSite site, List<string> faults)
        {
            AbismoSet set = site.set;
            if (set == null || PoiPlanner.Spec(site.info.kind, Game.terrain.biome).road == 0) return;
            foreach (AbismoSet.Spot gate in set.gates)
            {
                float yaw = (site.yaw + gate.yaw) * Mathf.Deg2Rad;
                Vector3 foot3 = site.info.position + Quaternion.Euler(0f, site.yaw, 0f) * gate.position;
                var foot = new Vector2(foot3.x, foot3.z);
                var outward = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw));
                var aside = new Vector2(outward.y, -outward.x);
                string where = $"{site.info.name} [{site.piece}], portão em ({gate.position.x:0.0} {gate.position.z:0.0})";
                float gap = Game.terrain.roadMap == null ? 99f : Game.terrain.roadMap.Edge(foot.x + outward.x * 2f, foot.y + outward.y * 2f);
                if (gap > 0f)
                {
                    faults.Add($"EMENDA (15) {where}: nenhuma estrada chega nele (a mais perto a {Mathf.Min(gap, 99f):0.0} m)");
                    continue;
                }
                float last = float.NaN;
                float worst = 0f;
                float at = 0f;
                bool bare = false;
                for (float d = 5f; d >= -4f; d -= 0.25f)
                {
                    if (!Tread(foot + outward * d, out RaycastHit hit, out float above)) continue;
                    bare |= d < -0.4f && d > -2.6f && above < roadLift && !Game.terrain.Floored(foot.x + outward.x * d, foot.y + outward.y * d);
                    if (!float.IsNaN(last) && Mathf.Abs(hit.point.y - last) > worst)
                    {
                        worst = Mathf.Abs(hit.point.y - last);
                        at = d;
                    }
                    last = hit.point.y;
                }
                if (bare) faults.Add($"EMENDA (15) {where}: a estrada acaba e do lado de dentro não há piso");
                if (worst > gateDrop) faults.Add($"EMENDA (15) {where}: degrau de {worst:0.00} m a {at:0.0} m do portão");
                float outer = Wide(foot + outward * 1.5f, aside);
                float inner = Wide(foot - outward * 1.5f, aside);
                if (!bare && outer - inner > gateGap) faults.Add($"EMENDA (15) {where}: estrada com {outer:0.0} m e piso da peça com {inner:0.0} m");
            }
        }

        static void Weeds(List<string> faults)
        {
            TerrainGenerator terrain = Game.terrain;
            var found = new Dictionary<string, List<Vector3>>();
            if (TerrainGenerator.scatterTrace != null)
            {
                foreach (Vector4 plant in TerrainGenerator.scatterTrace)
                {
                    if (!Tread(new Vector2(plant.x, plant.z), out RaycastHit hit, out float above) || above < 0.04f || above > 1.2f || hit.normal.y < 0.7f || terrain.Grown(hit.collider.transform)) continue;
                    PoiSite site = Near(plant);
                    string key = "MATO NO PISO (17) " + (site != null ? site.info.name : "fora de lugar") + ", sobre " + hit.collider.name;
                    if (!found.TryGetValue(key, out List<Vector3> list)) found.Add(key, list = new List<Vector3>());
                    list.Add(site != null ? Local(site, plant) : (Vector3)plant);
                }
            }
            foreach (KeyValuePair<string, List<Vector3>> pair in found) faults.Add($"{pair.Key}: {pair.Value.Count} plantas ou pedras em cima do piso, por exemplo {string.Join(" ", pair.Value.Take(4).Select(one => $"({one.x:0.0} {one.y:0.0} {one.z:0.0})"))}");
            foreach (PoiSite site in Game.pois.siteList)
            {
                if (site.piece.Length == 0) continue;
                int open = 0;
                Vector3 sample = Vector3.zero;
                float reach = Mathf.Min(site.info.radius, 70f);
                for (float x = -reach; x <= reach; x += 0.75f)
                {
                    for (float z = -reach; z <= reach; z += 0.75f)
                    {
                        Vector2 point = site.center + new Vector2(x, z);
                        if (x * x + z * z > reach * reach || terrain.GetHeight(point.x, point.y) < terrain.seaLevel + 1f || terrain.Bare(point.x, point.y)) continue;
                        if (!Tread(point, out RaycastHit hit, out float above) || above < 0.03f || above > 0.14f || hit.normal.y < 0.9f) continue;
                        open++;
                        sample = Local(site, hit.point);
                    }
                }
                if (open > 6) faults.Add($"MATO NO PISO (17) {site.info.name} [{site.piece}]: {open * 0.56f:0} m2 de piso onde o capim ainda nasce, por exemplo ({sample.x:0.0} {sample.y:0.0} {sample.z:0.0})");
            }
        }

        static PoiSite Near(Vector3 point)
        {
            foreach (PoiSite site in Game.pois.siteList) if ((site.center - new Vector2(point.x, point.z)).magnitude < site.info.radius + 4f) return site;
            return null;
        }
    }
}
