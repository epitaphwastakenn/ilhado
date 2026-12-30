using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class TreasureHint
    {
        const float pace = 0.8f;

        static readonly string[] winds = { "norte", "nordeste", "leste", "sudeste", "sul", "sudoeste", "oeste", "noroeste" };
        static readonly string[] masculine = { "Aeroporto", "Quartel", "Balneário", "Sítio", "Cine", "Posto", "Farol", "Rancho", "Ninho", "Covil", "Abrigo", "Ônibus", "Armazém", "Castelo", "Acampamento", "Trailer", "Barraco", "Refúgio", "Mirante", "Chalé", "Barracão", "Lamaçal", "Pesqueiro", "Circo", "Ateliê", "Parque" };
        static readonly string[] feminine = { "Base", "Vila", "Fazenda", "Serraria", "Torre", "Ponta", "Toca", "Gruta", "Cabana", "Casa", "Igreja", "Capela", "Casinha", "Barraca", "Choupana", "Prainha", "Enseada" };
        static readonly string[] signatures = { "Se achar, a metade é minha. Se eu estiver vivo.", "Não conte para o imediato. Ele já sabe demais.", "Enterrei sóbrio. Anotei nem tanto.", "Traga pá. E um amigo que corra menos que você.", "Voltaria para buscar, mas o navio afundou comigo.", "Quem cavar no lugar errado paga o buraco." };

        public static string Wind(Vector3 way)
        {
            float angle = Mathf.Repeat(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg + 22.5f, 360f);
            string wind = winds[Mathf.Clamp(Mathf.FloorToInt(angle / 45f), 0, 7)];
            return (wind == "norte" || wind == "sul" ? "ao " : "a ") + wind;
        }

        static string Of(string name)
        {
            string first = name.Split(' ')[0];
            if (System.Array.IndexOf(masculine, first) >= 0) return "do " + name;
            return System.Array.IndexOf(feminine, first) >= 0 ? "da " + name : "de " + name;
        }

        public static bool Landmark(Vector3 spot, out PoiInfo best)
        {
            best = default;
            float shortest = float.MaxValue;
            if (Game.pois == null) return false;
            for (int i = 0; i < Game.pois.pois.Count; i++)
            {
                PoiInfo poi = Game.pois.pois[i];
                if (string.IsNullOrEmpty(poi.name) || poi.kind == PoiKind.DeadZone || poi.kind == PoiKind.BossArena) continue;
                bool minor = poi.kind == PoiKind.Cabin || poi.kind == PoiKind.Camp || poi.kind == PoiKind.SurvivorCamp;
                float distance = BossBase.PlanarDistance(poi.position, spot) * (minor ? 1.9f : 1f);
                if (distance >= shortest) continue;
                shortest = distance;
                best = poi;
            }
            return shortest < float.MaxValue;
        }

        public static string Near(Vector3 spot) => Landmark(spot, out PoiInfo poi) ? Wind(spot - poi.position) + " " + Of(poi.name) : string.Empty;

        public static string Write(ushort id, Vector3 spot)
        {
            string text = "Quem enterrou esqueceu onde.";
            if (Landmark(spot, out PoiInfo poi))
            {
                int steps = Mathf.Max(10, Mathf.RoundToInt(BossBase.PlanarDistance(poi.position, spot) / pace / 10f) * 10);
                string wind = Wind(spot - poi.position);
                text = char.ToUpperInvariant(wind[0]) + wind.Substring(1) + " " + Of(poi.name) + ", uns " + steps + " passos.";
            }
            return text + "\n" + Scenery(spot) + "\n" + signatures[id % signatures.Length];
        }

        static string Scenery(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            float nearest = float.MaxValue;
            Vector3 sea = default;
            for (int i = 0; i < 16; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward;
                for (float away = 10f; away <= 170f; away += 10f)
                {
                    Vector3 point = spot + way * away;
                    if (terrain.GetHeight(point.x, point.z) > terrain.seaLevel - 0.5f) continue;
                    if (away < nearest)
                    {
                        nearest = away;
                        sea = way;
                    }
                    break;
                }
            }
            float around = 0f;
            for (int i = 0; i < 8; i++)
            {
                Vector3 point = spot + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 45f;
                around += terrain.GetHeight(point.x, point.z) / 8f;
            }
            float height = terrain.GetHeight(spot.x, spot.z);
            string place = height > around + 5f ? "No alto do morro" : height < around - 5f ? "Na baixada, entre os morros" : "No meio do limpo";
            if (nearest < 60f) return place + ", com o mar logo " + Wind(sea) + ".";
            if (nearest <= 170f) return place + ". Dá para ouvir o mar " + Wind(sea) + ".";
            return place + ", longe do mar.";
        }
    }
}
