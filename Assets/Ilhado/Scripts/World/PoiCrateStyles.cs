using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum CrateStyle : byte
    {
        Wood,
        Military,
        Medical,
        Police,
        Tools,
        Fridge,
        Kitchen,
        Wardrobe,
        Dresser,
        Market,
        Register,
        Old,
        Altar,
        Office,
        Cooler,
        Hazmat,
        Containment,
        Sealed
    }

    public static class PoiCrateStyles
    {
        const int solidMask = Layers.worldMask | Layers.defaultMask;
        const int wallMask = solidMask | (1 << Layers.pane);
        const float lowHeight = 0.78f;
        const string nobleTable = "crate_nobre";
        const string familyTable = "crate_familia";
        const string castleTable = "crate_castelo";
        const string mineTable = "crate_mina";
        const string villageTable = "crate_vila";

        public static CrateStyle Choose(PoiGenerator pois, PoiCrateSpot spot, IReadOnlyList<PoiSite> sites)
        {
            if (spot.table == nobleTable) return CrateStyle.Altar;
            if (spot.table == DenLoot.hoard || DenLoot.IsVault(spot.table)) return CrateStyle.Altar;
            if (spot.table == familyTable) return CrateStyle.Wood;
            if (spot.table == castleTable || spot.table == DenLoot.chest) return CrateStyle.Old;
            if (spot.table == mineTable) return CrateStyle.Wood;
            PoiKind kind = sites[spot.poiIndex].info.kind;
            if (spot.military || kind == PoiKind.Military || kind == PoiKind.Airfield) return CrateStyle.Military;
            if (spot.table == PoiDeadZone.coreTable) return CrateStyle.Containment;
            if (spot.table != null && spot.table.StartsWith(PoiDeadZone.secretTable)) return CrateStyle.Sealed;
            if (spot.table == PoiDeadZone.caseTable || spot.table == PoiDeadZone.districtTable) return CrateStyle.Hazmat;
            if (spot.table == "church") return CrateStyle.Altar;
            if (pois.plannedMap != null && pois.plannedMap.id == CavernMap.id) return ChooseCavern(pois, spot, sites, kind);
            return ChooseCommon(pois, spot, sites, kind);
        }

        static CrateStyle ChooseCavern(PoiGenerator pois, PoiCrateSpot spot, IReadOnlyList<PoiSite> sites, PoiKind kind)
        {
            CrateStyle style = ChooseCommon(pois, spot, sites, kind);
            bool armed = style == CrateStyle.Military || style == CrateStyle.Police;
            if (spot.table == villageTable) return armed || style == CrateStyle.Old ? CrateStyle.Wood : style;
            if (spot.table != null || style != CrateStyle.Wood) return style;
            if (kind == PoiKind.Castle || kind == PoiKind.BossArena) return CrateStyle.Old;
            LootTag tag = PoiLootSpots.CrateTag(pois, spot, out bool outside);
            return !outside && (tag == LootTag.Armory || tag == LootTag.Police) ? CrateStyle.Military : style;
        }

        public static string TitleOf(PoiCrateSpot spot) => spot.table == nobleTable ? "Baú nobre" : spot.table == castleTable ? "Baú do castelo" : spot.table == familyTable ? "Caixa da Família" : spot.table == DenLoot.vaultGold ? "Ouro dos Bellacorte" : spot.table == DenLoot.vaultArms ? "Coleção dos Bellacorte" : spot.table == DenLoot.hoard ? "Tesouro da gruta" : spot.table == DenLoot.chest ? "Baú esquecido" : null;

        static CrateStyle ChooseCommon(PoiGenerator pois, PoiCrateSpot spot, IReadOnlyList<PoiSite> sites, PoiKind kind)
        {
            bool themed = InTown(pois, spot, sites) && TryTag(spot.table, out _);
            if (!themed && PoiLoot.IsCave(spot, sites)) return CrateStyle.Old;
            LootTag tag = PoiLootSpots.CrateTag(pois, spot, out bool outside);
            if (themed)
            {
                TryTag(spot.table, out tag);
                outside = false;
            }
            CrateStyle low = LowStyle(tag, kind, outside);
            if (outside) return low;
            if (TryTall(tag, PoiLoot.Hash(spot.position), out CrateStyle tall, out float height) && Fits(pois, spot, height)) return tall;
            bool squat = low == CrateStyle.Wood || low == CrateStyle.Old || low == CrateStyle.Market || low == CrateStyle.Cooler;
            return squat || Fits(pois, spot, lowHeight) ? low : CrateStyle.Wood;
        }

        static bool InTown(PoiGenerator pois, PoiCrateSpot spot, IReadOnlyList<PoiSite> sites)
        {
            if (pois.plannedMap != null && pois.plannedMap.id == CavernMap.id) return false;
            return pois.hasLoose || spot.poiIndex >= 0 && spot.poiIndex < sites.Count && !string.IsNullOrEmpty(sites[spot.poiIndex].piece);
        }

        static bool TryTag(string table, out LootTag tag)
        {
            tag = LootTag.General;
            switch (table)
            {
                case "crate_market": tag = LootTag.Market; return true;
                case "crate_clothing": tag = LootTag.Clothing; return true;
                case "crate_pharmacy": tag = LootTag.Pharmacy; return true;
                case "crate_police": tag = LootTag.Police; return true;
                case "crate_tools": tag = LootTag.Tools; return true;
                case "crate_armory": tag = LootTag.Armory; return true;
                default: return false;
            }
        }

        static CrateStyle LowStyle(LootTag tag, PoiKind kind, bool outside)
        {
            switch (tag)
            {
                case LootTag.Fishing: return CrateStyle.Cooler;
                case LootTag.Market:
                case LootTag.Bar: return CrateStyle.Market;
                case LootTag.Church:
                case LootTag.Hunting: return CrateStyle.Old;
            }
            if (outside) return kind == PoiKind.Landmark || kind == PoiKind.BossArena ? CrateStyle.Old : CrateStyle.Wood;
            switch (tag)
            {
                case LootTag.Armory:
                case LootTag.Military: return CrateStyle.Military;
                case LootTag.Pharmacy:
                case LootTag.Bathroom: return CrateStyle.Medical;
                case LootTag.Kitchen: return CrateStyle.Kitchen;
                case LootTag.Clothing:
                case LootTag.Bedroom:
                case LootTag.Living: return CrateStyle.Dresser;
                case LootTag.Police:
                case LootTag.Office: return CrateStyle.Office;
                case LootTag.Tools:
                case LootTag.Garage: return CrateStyle.Tools;
                default: return CrateStyle.Wood;
            }
        }

        static bool TryTall(LootTag tag, int hash, out CrateStyle style, out float height)
        {
            style = CrateStyle.Wood;
            height = 1.82f;
            switch (tag)
            {
                case LootTag.Kitchen:
                case LootTag.Bar:
                    style = CrateStyle.Fridge;
                    return true;
                case LootTag.Bedroom:
                case LootTag.Clothing:
                    style = CrateStyle.Wardrobe;
                    height = 2.02f;
                    return true;
                case LootTag.Police:
                case LootTag.Armory:
                    style = CrateStyle.Police;
                    height = 1.92f;
                    return true;
                case LootTag.Market:
                    style = CrateStyle.Register;
                    height = 1.2f;
                    return (hash & 1) == 0;
                default: return false;
            }
        }

        static bool Fits(PoiGenerator pois, PoiCrateSpot spot, float height)
        {
            Quaternion rotation = Quaternion.Euler(0f, spot.yaw, 0f);
            Vector3 back = rotation * Vector3.forward;
            Vector3 side = rotation * Vector3.right;
            const float bottom = 0.12f;
            var half = new Vector3(0.45f, (height - bottom) * 0.5f, 0.29f);
            if (Physics.CheckBox(spot.position + Vector3.up * ((bottom + height) * 0.5f), half, rotation, solidMask, QueryTriggerInteraction.Ignore)) return false;
            for (float y = 0.5f; y < height + 0.3f; y += 0.35f)
            {
                for (int s = -1; s <= 1; s++)
                {
                    Vector3 from = spot.position + side * (s * 0.42f) + Vector3.up * Mathf.Min(y, height - 0.05f);
                    if (!Physics.Raycast(from, back, out RaycastHit hit, 0.75f, wallMask, QueryTriggerInteraction.Ignore) || hit.collider.gameObject.layer == Layers.pane) return false;
                }
            }
            for (int i = 0; i < pois.wallArt.Count; i++)
            {
                Vector3 delta = pois.wallArt[i] - spot.position;
                if (delta.y > 0f && delta.y < height + 0.4f && Mathf.Abs(Vector3.Dot(delta, side)) < 0.95f && Mathf.Abs(Vector3.Dot(delta, back)) < 0.6f) return false;
            }
            return true;
        }
    }
}
