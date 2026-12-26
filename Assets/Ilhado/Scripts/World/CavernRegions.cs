using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CavernRegions
    {
        const float again = 260f;
        const float settle = 1.2f;

        static readonly Dictionary<string, float> greeted = new Dictionary<string, float>();
        static string here = string.Empty;
        static string wanted = string.Empty;
        static float since;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Forget();

        public static void Forget()
        {
            greeted.Clear();
            here = string.Empty;
            wanted = string.Empty;
            since = 0f;
        }

        public static string At(Vector3 point)
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.hasCeiling) return string.Empty;
            TerrainShape shape = terrain.shape;
            float ground = terrain.GetHeight(point.x, point.z);
            if (point.y < ground + 34f)
            {
                if (shape.InChasm(point.x, point.z, 1f) && point.y < 24f && point.x * point.x + point.z * point.z > 270f * 270f) return "garganta";
                IReadOnlyList<CavernSite> sites = shape.cavernSites;
                for (int i = 0; i < sites.Count; i++)
                {
                    CavernSite site = sites[i];
                    if (site.id == "mercador" || site.id == "nadir") continue;
                    float reach = site.id == "veu" ? 158f : site.radius * (site.radius > 100f ? 0.86f : 1.1f);
                    float dx = point.x - site.center.x;
                    float dz = point.z - site.center.y;
                    if (dx * dx + dz * dz < reach * reach) return site.id;
                }
            }
            return string.Empty;
        }

        public static bool Greet(Vector3 point, float dt, out string title, out string detail, out Color color)
        {
            title = detail = string.Empty;
            color = Color.white;
            string now = At(point);
            if (now != wanted)
            {
                wanted = now;
                since = 0f;
                return false;
            }
            since += dt;
            if (since < settle || wanted == here) return false;
            here = wanted;
            if (here.Length == 0) return false;
            bool known = greeted.TryGetValue(here, out float last) && Time.time - last < again;
            greeted[here] = Time.time;
            return !known && Describe(here, out title, out detail, out color);
        }

        static bool Describe(string id, out string title, out string detail, out Color color)
        {
            switch (id)
            {
                case "veu":
                    title = "LAGO DO VÉU";
                    detail = "O cristal azul aparece de qualquer canto do mapa";
                    color = Palette.ColorOf(Swatch.LumeCyan);
                    return true;
                case "cidadela":
                    title = "CIDADELA OCA";
                    detail = "Castelo do rei, com guarda pesada e o melhor saque";
                    color = Palette.ColorOf(Swatch.AgedGold);
                    return true;
                case "geodo":
                    title = "CAMPOS DE GEODO";
                    detail = "Cristais por todo lado e o chão subindo em degraus";
                    color = Palette.ColorOf(Swatch.GeodePink);
                    return true;
                case "ponte":
                    title = "PONTE DAS SENTINELAS";
                    detail = "Castelo dos dois lados do vão. Dá para cruzar de carro";
                    color = Palette.ColorOf(Swatch.AgedGold);
                    return true;
                case "garganta":
                    title = "GARGANTA";
                    detail = "O riacho corre no fundo, entre paredes de pedra";
                    color = Palette.ColorOf(Swatch.LumeBlue);
                    return true;
                case "ferro":
                    title = "TERRAÇO DE FERRO";
                    detail = "Base militar da Meridiano, ainda com luz elétrica";
                    color = Palette.ColorOf(Swatch.HollowSteel);
                    return true;
                case "afundado":
                    title = "CASTELO AFUNDADO";
                    detail = "Metade do castelo ficou debaixo d'água";
                    color = Palette.ColorOf(Swatch.AquaShallow);
                    return true;
                case "bosque":
                    title = "BOSQUE FÚNGICO";
                    detail = "Cogumelos do tamanho de casas";
                    color = Palette.ColorOf(Swatch.FungusGlow);
                    return true;
                case "vila":
                    title = "VILA CANDEIA";
                    detail = "Casas de pedra, velas acesas e um comerciante";
                    color = Palette.ColorOf(Swatch.TorchGlow);
                    return true;
                case "arena":
                    title = "CÍRCULO DO JURAMENTO";
                    detail = "Arena dos chefes";
                    color = Palette.ColorOf(Swatch.LumeViolet);
                    return true;
                default:
                    title = detail = string.Empty;
                    color = Color.white;
                    return false;
            }
        }
    }
}
