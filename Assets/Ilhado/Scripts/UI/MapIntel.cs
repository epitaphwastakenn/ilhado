using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class MapIntel
    {
        static readonly Color familyColor = new Color(0.86f, 0.3f, 0.5f, 1f);

        public static bool TryGetBoss(out Vector3 position, out string name)
        {
            position = Vector3.zero;
            name = null;
            BossDirector director = Game.bosses;
            if (director == null) return false;
            var boss = director.activeBoss;
            if (boss == null) return false;
            position = boss.transform.position;
            name = boss.displayName;
            return true;
        }

        public static readonly Color altarColor = new Color(0.72f, 0.42f, 1f, 1f);
        public static readonly Color altarDimColor = new Color(0.42f, 0.38f, 0.5f, 1f);

        public static string AltarName(ChallengeAltar altar)
        {
            switch (altar.phase)
            {
                case AltarState.Cooling: return "Altar apagado";
                case AltarState.Idle: return "Altar: 3× " + altar.guardianName;
                default: return "Altar em desafio";
            }
        }

        static string PieceOf(PoiInfo poi)
        {
            if (Game.pois == null || poi.index < 0 || poi.index >= Game.pois.siteList.Count || Game.terrain == null || Game.terrain.biome != Biome.Tundra) return string.Empty;
            return Game.pois.siteList[poi.index].piece ?? string.Empty;
        }

        public static string KindName(PoiInfo poi)
        {
            string piece = PieceOf(poi);
            if (piece.StartsWith("retransmissor")) return "Antena retransmissora";
            switch (piece)
            {
                case "mansao": return "Mansão da Família";
                case "rede_aurora": return "Central de antenas";
                case "estacao_polar": return "Estação de pesquisa com pista";
                case "vale_branco": return "Estação de esqui";
                case "vila_geada": return "Vila de pescadores";
                case "mercado_neve": return "Mercado";
                case "serraria_neve": return "Serraria";
                case "torre_vigia_neve": return "Torre de vigia";
                default: return KindName(poi.kind);
            }
        }

        public static string KindGlyph(PoiInfo poi) => PieceOf(poi) == "mansao" ? KindGlyph(PoiKind.Castle) : KindGlyph(poi.kind);

        public static Color KindColor(PoiInfo poi) => PieceOf(poi) == "mansao" ? familyColor : KindColor(poi.kind);

        public static string KindName(PoiKind kind)
        {
            switch (kind)
            {
                case PoiKind.Town: return "Cidade";
                case PoiKind.Village: return "Vilarejo com igreja";
                case PoiKind.Farm: return "Fazenda";
                case PoiKind.FishingCamp: return "Acampamento de pesca";
                case PoiKind.SurvivorCamp: return "Acampamento de sobreviventes";
                case PoiKind.Outpost: return "Posto avançado";
                case PoiKind.GasStation: return "Posto de gasolina";
                case PoiKind.Cabin: return "Cabana";
                case PoiKind.Military: return "Base militar";
                case PoiKind.Airfield: return "Base aérea";
                case PoiKind.Camp: return "Acampamento inimigo";
                case PoiKind.Trader: return "Comerciante";
                case PoiKind.BossArena: return "Arena do chefe";
                case PoiKind.DeadZone: return "Zona Morta, exige máscara";
                case PoiKind.Castle: return "Castelo com guarnição";
                default: return "Marco";
            }
        }

        public static string KindGlyph(PoiKind kind)
        {
            switch (kind)
            {
                case PoiKind.Town: return "⌂";
                case PoiKind.Village: return "†";
                case PoiKind.Farm: return "♣";
                case PoiKind.FishingCamp: return "≈";
                case PoiKind.SurvivorCamp: return "∆";
                case PoiKind.Outpost: return "◘";
                case PoiKind.GasStation: return "≡";
                case PoiKind.Cabin: return "⌂";
                case PoiKind.Military: return "■";
                case PoiKind.Airfield: return "►";
                case PoiKind.Camp: return "▲";
                case PoiKind.Trader: return "$";
                case PoiKind.BossArena: return "!";
                case PoiKind.DeadZone: return "¤";
                case PoiKind.Castle: return "♜";
                default: return "♦";
            }
        }

        public static Color KindColor(PoiKind kind)
        {
            switch (kind)
            {
                case PoiKind.Town: return new Color(0.96f, 0.86f, 0.58f, 1f);
                case PoiKind.Village: return new Color(1f, 0.74f, 0.46f, 1f);
                case PoiKind.Farm: return new Color(0.74f, 0.86f, 0.36f, 1f);
                case PoiKind.FishingCamp: return new Color(0.32f, 0.88f, 0.84f, 1f);
                case PoiKind.SurvivorCamp: return new Color(0.56f, 0.84f, 0.48f, 1f);
                case PoiKind.Outpost: return new Color(0.84f, 0.72f, 0.96f, 1f);
                case PoiKind.GasStation: return new Color(1f, 0.48f, 0.6f, 1f);
                case PoiKind.Cabin: return new Color(0.78f, 0.64f, 0.46f, 1f);
                case PoiKind.Military: return new Color(0.92f, 0.36f, 0.3f, 1f);
                case PoiKind.Airfield: return new Color(0.62f, 0.72f, 1f, 1f);
                case PoiKind.Camp: return new Color(1f, 0.56f, 0.2f, 1f);
                case PoiKind.Trader: return InventoryUi.coinColor;
                case PoiKind.BossArena: return new Color(0.86f, 0.2f, 0.28f, 1f);
                case PoiKind.DeadZone: return new Color(0.72f, 0.95f, 0.28f, 1f);
                case PoiKind.Castle: return new Color(0.8f, 0.78f, 0.92f, 1f);
                default: return new Color(0.46f, 0.82f, 1f, 1f);
            }
        }

        public static float KindLabelZoom(PoiKind kind)
        {
            switch (kind)
            {
                case PoiKind.Cabin: return 2.2f;
                case PoiKind.Camp: return 1.6f;
                case PoiKind.SurvivorCamp: return 1.6f;
                case PoiKind.FishingCamp: return 1.4f;
                case PoiKind.Outpost: return 1.4f;
                case PoiKind.GasStation: return 1.4f;
                case PoiKind.Farm: return 1.2f;
                default: return 0f;
            }
        }
    }
}
