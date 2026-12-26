using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public enum VillageTrade : byte
    {
        Fishing,
        Church,
        Farming,
        Lumber,
        Market,
        Mining
    }

    public static class PoiVillage
    {
        struct Theme
        {
            public VillageTrade trade;
            public bool church;
            public Swatch[] walls;
            public Swatch[] roofs;
            public Swatch trim;
            public Swatch door;
            public WallFinish finish;
            public float fence;
            public float setback;
            public int houses;
            public Swatch paveA;
            public Swatch paveB;
            public PavePattern pattern;
        }

        public static VillageTrade TradeOf(Biome biome, int ordinal)
        {
            switch (biome)
            {
                case Biome.Tundra: return ordinal % 3 == 0 ? VillageTrade.Lumber : ordinal % 3 == 1 ? VillageTrade.Farming : VillageTrade.Church;
                case Biome.Desert: return ordinal % 3 == 0 ? VillageTrade.Market : ordinal % 3 == 1 ? VillageTrade.Mining : VillageTrade.Church;
                default: return ordinal % 3 == 0 ? VillageTrade.Fishing : ordinal % 3 == 1 ? VillageTrade.Church : VillageTrade.Farming;
            }
        }

        static Theme ThemeFor(Biome biome, VillageTrade trade)
        {
            switch (trade)
            {
                case VillageTrade.Fishing: return new Theme { trade = trade, walls = new[] { Swatch.PlasterSky, Swatch.PlasterMint, Swatch.White }, roofs = new[] { Swatch.RoofBlue, Swatch.RoofSlate }, trim = Swatch.White, door = Swatch.ClothBlue, finish = WallFinish.Siding, fence = 0.45f, setback = 3.2f, houses = 11, paveA = Swatch.PlankLight, paveB = Swatch.PlankDark, pattern = PavePattern.Planks };
                case VillageTrade.Lumber: return new Theme { trade = trade, walls = new[] { Swatch.LogLight }, roofs = new[] { Swatch.RoofShingle, Swatch.MetalPlateDark }, trim = Swatch.WoodDark, door = Swatch.PaintGreen, finish = WallFinish.Logs, fence = 0.35f, setback = 4.4f, houses = 9, paveA = Swatch.PlankDark, paveB = Swatch.WoodDark, pattern = PavePattern.Planks };
                case VillageTrade.Market: return new Theme { trade = trade, walls = new[] { Swatch.AdobeLight, Swatch.AdobeDark, Swatch.Clay }, roofs = new[] { Swatch.AdobeDark }, trim = Swatch.WoodDark, door = Swatch.ClothBlue, finish = WallFinish.Adobe, fence = 0.7f, setback = 3f, houses = 13, paveA = Swatch.Clay, paveB = Swatch.AdobeLight, pattern = PavePattern.Checker };
                case VillageTrade.Mining: return new Theme { trade = trade, church = true, walls = new[] { Swatch.PlankLight, Swatch.WoodLight, Swatch.PlankDark }, roofs = new[] { Swatch.WoodDark }, trim = Swatch.WoodDark, door = Swatch.TimberRed, finish = WallFinish.Planks, fence = 0.25f, setback = 2.8f, houses = 10, paveA = Swatch.PlankLight, paveB = Swatch.WoodLight, pattern = PavePattern.Planks };
                case VillageTrade.Farming:
                    if (biome == Biome.Tundra) return new Theme { trade = trade, church = true, walls = new[] { Swatch.TimberRed, Swatch.TimberRedDark }, roofs = new[] { Swatch.RoofSlate }, trim = Swatch.White, door = Swatch.WoodDark, finish = WallFinish.Siding, fence = 0.95f, setback = 5.4f, houses = 9, paveA = Swatch.Gravel, paveB = Swatch.StoneBlockDark, pattern = PavePattern.Checker };
                    return new Theme { trade = trade, church = true, walls = new[] { Swatch.PlasterOchre, Swatch.PlasterPeach, Swatch.PlasterPink }, roofs = new[] { Swatch.RoofGreen, Swatch.RoofShingle }, trim = Swatch.WoodDark, door = Swatch.PaintGreen, finish = WallFinish.Plaster, fence = 0.95f, setback = 5.4f, houses = 9, paveA = Swatch.Gravel, paveB = Swatch.StoneBlock, pattern = PavePattern.Checker };
                default:
                    if (biome == Biome.Tundra) return new Theme { trade = trade, church = true, walls = new[] { Swatch.PlasterCream, Swatch.PlasterMint, Swatch.PlasterSky }, roofs = new[] { Swatch.MetalPlateDark, Swatch.TimberRedDark }, trim = Swatch.White, door = Swatch.TimberRed, finish = WallFinish.Siding, fence = 0.7f, setback = 3.8f, houses = 11, paveA = Swatch.StoneBlock, paveB = Swatch.StoneBlockDark, pattern = PavePattern.Checker };
                    if (biome == Biome.Desert) return new Theme { trade = trade, church = true, walls = new[] { Swatch.PlasterWhite, Swatch.PlasterCream }, roofs = new[] { Swatch.PlasterWhite }, trim = Swatch.ClothBlue, door = Swatch.ClothBlue, finish = WallFinish.Adobe, fence = 0.8f, setback = 4f, houses = 11, paveA = Swatch.PlasterWhite, paveB = Swatch.Clay, pattern = PavePattern.Waves };
                    return new Theme { trade = trade, church = true, walls = new[] { Swatch.PlasterWhite, Swatch.PlasterCream }, roofs = new[] { Swatch.RoofTile, Swatch.RoofRed }, trim = Swatch.ClothBlue, door = Swatch.WoodDark, finish = WallFinish.Plaster, fence = 0.75f, setback = 4f, houses = 11, paveA = Swatch.PlasterWhite, paveB = Swatch.StoneBlockDark, pattern = PavePattern.Waves };
            }
        }

        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLots.Reset();
            PoiStreets.Begin();
            PoiLayouts.Home(b, site);
            StreetPlan plan = site.streets;
            float limit = site.info.radius - 3f;
            Theme theme = ThemeFor(b.biome, TradeOf(b.biome, site.ordinal));
            PoiStreets.Reserve(b, plan);
            Vector2 heart = Square(b, site, owner, plan, theme, limit);
            yield return LoadPause.slice;
            if (theme.church) yield return LoadPause.Run(Church(b, site, plan, theme, heart, limit));
            yield return LoadPause.slice;
            yield return LoadPause.Run(Works(b, site, plan, theme, heart, limit));
            yield return LoadPause.slice;
            LotSpec shop = PoiTown.ShopLot(b);
            shop.setback = 1.6f;
            shop.side = 2f;
            Dress(b, ref shop.building.style, theme);
            yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, shop, heart, limit));
            yield return LoadPause.slice;
            if (theme.trade == VillageTrade.Fishing || theme.trade == VillageTrade.Mining || theme.trade == VillageTrade.Lumber)
            {
                LotSpec bar = PoiTown.BarLot(b);
                Dress(b, ref bar.building.style, theme);
                yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, bar, heart, limit));
            }
            yield return LoadPause.slice;
            yield return LoadPause.Run(PoiStreets.Fill(b, site, plan, x => RuralHouse(x, theme), limit, theme.houses, new LotTally()));
            int missing = theme.houses + 2 - PoiLots.lots.Count;
            if (missing > 0)
            {
                var extra = new LotTally();
                yield return LoadPause.Run(PoiStreets.Fill(b, site, plan, x => SmallHouse(x, theme), limit + 1.5f, missing, extra));
                missing -= extra.count;
            }
            for (int k = 0; k < missing; k++) yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, SmallHouse(b, theme), new Vector2(b.Range(-30f, 30f), b.Range(-30f, 30f)), limit + 1.5f));
            PoiLayouts.Home(b, site);
            yield return LoadPause.slice;
            PoiStreets.Lamps(b, plan, 21f, owner.lampPrefab);
            Surroundings(b, site, plan, theme, limit);
        }

        static Vector2 Square(PoiBuild b, PoiSite site, PoiGenerator owner, StreetPlan plan, Theme theme, float limit)
        {
            if (!plan.hasFocus)
            {
                var half = new Vector2(b.Range(7.2f, 9.6f), b.Range(5.6f, 7.2f));
                var near = new Vector2(b.Range(-6f, 6f), b.Range(-10f, 10f));
                if (!PoiStreets.Find(b, plan, half.x, half.y * 2f, near, limit, out Vector3 front, out float yaw)) return Vector2.zero;
                Vector3 center = PoiLots.At(front, yaw, 0f, -half.y - 0.15f);
                plan.focus = new Vector2(center.x, center.z);
                plan.focusHalf = half;
                plan.focusYaw = yaw;
            }
            Vector3 middle = new Vector3(plan.focus.x, 0f, plan.focus.y);
            Vector2 area = plan.focusHalf;
            float turn = plan.focusYaw;
            Quaternion rotation = Quaternion.Euler(0f, turn, 0f);
            b.Reserve(middle, area, turn);
            var pave = new Vector2(Mathf.Min(area.x - 0.2f, 8.4f), Mathf.Min(area.y - 0.2f, 7.4f));
            if (theme.pattern == PavePattern.Planks) PoiDecor.Boardwalk(b, middle, turn, pave.x * 2f, pave.y * 2f, 0.16f);
            else PoiDecor.Pavement(b, middle, turn, pave.x * 2f, pave.y * 2f, 0.14f, theme.paveA, theme.paveB, theme.paveB, theme.pattern, 0.6f);
            PoiLayouts.Home(b, site);
            float ring = Landmark(b, middle, turn, theme, pave);
            for (int k = 0; k < 4; k++)
            {
                float sx = k % 2 == 0 ? -1f : 1f;
                float sz = k < 2 ? -1f : 1f;
                Vector3 corner = middle + rotation * new Vector3(sx * (pave.x - 0.7f), 0f, sz * (pave.y - 0.7f));
                Vector3 inward = middle - corner;
                float facing = Mathf.Atan2(inward.x, inward.z) * Mathf.Rad2Deg;
                if (k == 0 || k == 3)
                {
                    PoiStreets.Lamp(b, corner, facing, owner.lampPrefab);
                    PoiStreets.Taken(b, corner, 0.5f);
                    continue;
                }
                Vector3 seat = middle + rotation * new Vector3(sx * Mathf.Max(ring + 0.7f, pave.x * 0.62f), 0f, 0f);
                if (Mathf.Abs((Quaternion.Inverse(rotation) * (seat - middle)).x) + 0.5f > pave.x) continue;
                PoiStreets.Seat(b, seat, turn - sx * 90f);
            }
            return plan.focus;
        }

        static float Landmark(PoiBuild b, Vector3 middle, float yaw, Theme theme, Vector2 pave)
        {
            switch (theme.trade)
            {
                case VillageTrade.Fishing:
                    PoiVehicles.Boat(b, middle, yaw + 90f, b.Pick(Swatch.ClothRed, Swatch.ClothBlue), false);
                    return 2.6f;
                case VillageTrade.Lumber:
                    PoiProps.Totem(b, middle, yaw, Swatch.WoodLight, Swatch.TimberRed);
                    return 1.6f;
                case VillageTrade.Market:
                    {
                        Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
                        PoiProps.Well(b, middle, Swatch.Sandstone, Swatch.WoodDark, false);
                        for (int side = -1; side <= 1; side += 2)
                        {
                            Vector3 stall = middle + rotation * new Vector3(0f, 0f, side * (pave.y - 1.6f));
                            if (pave.y < 4.4f) break;
                            PoiStructures.MarketStall(b, stall, yaw + (side > 0 ? 180f : 0f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothOrange), b.Next(0, 2));
                        }
                        return 2.2f;
                    }
                case VillageTrade.Mining:
                    PoiStructures.WaterTower(b, middle, 6.6f);
                    return 2.4f;
                case VillageTrade.Farming:
                    if (b.biome == Biome.Tundra) PoiProps.Well(b, middle, Swatch.StoneBlockDark, Swatch.PlankDark, true);
                    else PoiProps.Fountain(b, middle);
                    return 2.8f;
                default:
                    if (b.biome == Biome.Tundra) PoiDecor.Statue(b, middle, yaw);
                    else if (b.biome == Biome.Desert) PoiProps.Fountain(b, middle);
                    else if (pave.x > 6f && pave.y > 5.2f) PoiDecor.Bandstand(b, middle, yaw, Swatch.RoofTile, Swatch.White);
                    else PoiDecor.Statue(b, middle, yaw);
                    return b.biome == Biome.Island ? 4f : 2.8f;
            }
        }

        static IEnumerator<LoadPause> Church(PoiBuild b, PoiSite site, StreetPlan plan, Theme theme, Vector2 heart, float limit)
        {
            BuildingSpec church = PoiTown.ChurchSpec(b, theme.trade == VillageTrade.Church ? b.Range(8.8f, 9.6f) : b.Range(8.2f, 8.6f), theme.trade == VillageTrade.Church ? b.Range(13f, 14.4f) : b.Range(11.4f, 12.2f));
            if (theme.trade == VillageTrade.Farming && b.biome == Biome.Tundra) church.style.wall = Swatch.PlasterCream;
            if (theme.trade == VillageTrade.Farming && b.biome == Biome.Tundra) church.style.wallAlt = Swatch.PlasterOchre;
            if (theme.trade == VillageTrade.Farming && b.biome == Biome.Island) church.style.wall = Swatch.PlasterOchre;
            if (theme.trade == VillageTrade.Mining) church.style.wall = Swatch.AdobeLight;
            church.crates = 1;
            var lot = new LotSpec { building = church, setback = 6.6f, side = 1.6f, back = 1.4f };
            var tally = new LotTally();
            yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, lot, heart, limit, tally));
            if (tally.count == 0)
            {
                lot.setback = 5.6f;
                lot.side = 0.9f;
                lot.back = 0.8f;
                lot.building.width = 8.2f;
                lot.building.depth = 11.2f;
                yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, lot, Vector2.zero, limit + 1.5f, tally));
                if (tally.count == 0) yield break;
            }
            IReadOnlyList<LotInfo> lots = PoiLots.lots;
            LotInfo info = lots[lots.Count - 1];
            for (int k = 0; k < 2; k++)
            {
                float side = (k == 0) == b.Chance(0.5f) ? 1f : -1f;
                Vector3 grave = PoiLots.At(info.front, info.yaw, side * (info.halfWidth + 4.4f), -info.depth * 0.62f);
                if (new Vector2(grave.x, grave.z).magnitude > limit - 5f) continue;
                if (!b.TryReserve(grave, new Vector2(3.9f, 5.1f), info.yaw, 0.2f)) continue;
                PoiChurch.Graveyard(b, PoiLayouts.Local(b, grave.x, grave.z), 6.6f, 9f, info.yaw);
                yield break;
            }
        }

        static IEnumerator<LoadPause> Works(PoiBuild b, PoiSite site, StreetPlan plan, Theme theme, Vector2 heart, float limit)
        {
            switch (theme.trade)
            {
                case VillageTrade.Farming:
                    {
                        var barn = new BuildingSpec { kind = BuildingKind.Barn, width = 9.6f, depth = 11.4f, crates = 1 };
                        barn.style = PoiStyles.Civic(b, b.biome == Biome.Tundra ? Swatch.PlankDark : Swatch.TimberRed, Swatch.White, Swatch.RoofSlate);
                        barn.style.finish = WallFinish.Planks;
                        barn.style.wallAlt = PoiStyles.Darker(barn.style.wall);
                        barn.style.snow = b.biome == Biome.Tundra;
                        barn.style.floor = Swatch.PlankDark;
                        barn.style.floorAlt = Swatch.WoodDark;
                        barn.style.pitch = 32f;
                        yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, new LotSpec { building = barn, setback = 4.4f, side = 1.6f, back = 1.4f }, -heart + new Vector2(b.Range(-20f, 20f), b.Range(-20f, 20f)), limit));
                        break;
                    }
                case VillageTrade.Lumber:
                    {
                        if (!PoiStreets.Find(b, plan, 7f, 14.6f, new Vector2(b.Range(-26f, 26f), b.Range(-26f, 26f)), limit, out Vector3 front, out float yaw)) break;
                        b.Reserve(PoiLots.At(front, yaw, 0f, -7.3f), new Vector2(7f, 7.3f), yaw);
                        BuildingStyle style = PoiStyles.House(b);
                        style.roof = Swatch.MetalPlateDark;
                        style.roofAlt = PoiStyles.Darker(style.roof);
                        style.roofKind = RoofKind.Gable;
                        style.pitch = 22f;
                        Vector3 shed = PoiLots.At(front, yaw, 0f, -10.6f);
                        PoiStructures.OpenShed(b, shed, yaw, 12f, 6f, 3.3f, style);
                        PoiStructures.SawBench(b, PoiLots.At(shed, yaw, -3f, 0f), yaw + 90f);
                        PoiStructures.LumberStack(b, PoiLots.At(shed, yaw, 1.6f, -0.3f), yaw + 90f);
                        PoiStructures.LogStack(b, PoiLots.At(front, yaw, -3.6f, -3.4f), yaw + 90f, 4.4f, 3);
                        PoiStructures.LogStack(b, PoiLots.At(front, yaw, 3.2f, -3.2f), yaw + 90f, 4.4f, 2);
                        PoiLots.Claim(b, front, yaw, 7f, 14.6f, null);
                        break;
                    }
                case VillageTrade.Fishing:
                    {
                        for (int k = 0; k < 2; k++)
                        {
                            var hut = new BuildingSpec { kind = BuildingKind.FishHut, width = b.Range(5.2f, 6f), depth = b.Range(4.2f, 4.8f), crates = 1, style = PoiStyles.House(b) };
                            Dress(b, ref hut.style, theme);
                            hut.style.finish = WallFinish.Planks;
                            hut.style.wall = Swatch.PlankLight;
                            hut.style.wallAlt = Swatch.WoodLight;
                            hut.style.chimney = false;
                            hut.style.porch = false;
                            hut.style.flowerBoxes = false;
                            yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, new LotSpec { building = hut, setback = 5.2f, side = 1.6f, back = 2f }, new Vector2(b.Range(-30f, 30f), b.Range(-30f, 30f)), limit));
                            IReadOnlyList<LotInfo> lots = PoiLots.lots;
                            if (lots.Count == 0) continue;
                            LotInfo info = lots[lots.Count - 1];
                            float side = info.building != null && info.building.doors.Count > 0 && (Quaternion.Inverse(Quaternion.Euler(0f, info.yaw, 0f)) * (b.Local(info.building.doors[0]) - info.front)).x > 0f ? -1f : 1f;
                            PoiStructures.FishRack(b, PoiLots.At(info.front, info.yaw, side * 2.2f, -1.7f), info.yaw);
                        }
                        break;
                    }
                case VillageTrade.Mining:
                    {
                        var store = new BuildingSpec { kind = BuildingKind.Storage, width = 9.4f, depth = 7.4f, crates = 2, style = PoiStyles.House(b) };
                        Dress(b, ref store.style, theme);
                        store.style.porch = false;
                        store.style.shutters = false;
                        yield return LoadPause.Run(PoiStreets.PlaceLot(b, site, plan, new LotSpec { building = store, setback = 3.4f, side = 1.4f, back = 1.6f }, new Vector2(b.Range(-24f, 24f), b.Range(-24f, 24f)), limit));
                        break;
                    }
            }
            PoiLayouts.Home(b, site);
        }

        static void Dress(PoiBuild b, ref BuildingStyle style, Theme theme)
        {
            style.finish = theme.finish;
            style.wall = b.Pick(theme.walls);
            style.wallAlt = theme.finish == WallFinish.Logs ? Swatch.LogEnd : PoiStyles.Darker(style.wall);
            style.trim = theme.trim;
            style.door = theme.door;
            if (theme.finish == WallFinish.Logs) style.inner = Swatch.LogLight;
            if (style.roofKind != RoofKind.Flat)
            {
                style.roof = b.Pick(theme.roofs);
                style.roofAlt = PoiStyles.Darker(style.roof);
                style.roofEdge = theme.trim;
            }
            else
            {
                style.roof = style.wall;
                style.roofAlt = style.wallAlt;
            }
            if (style.shutter == style.wall || style.shutter == theme.trim) style.shutter = theme.door == style.wall ? Swatch.PaintGreen : theme.door;
        }

        static LotSpec RuralHouse(PoiBuild b, Theme theme)
        {
            LotSpec lot = PoiTown.HouseLot(b);
            Dress(b, ref lot.building.style, theme);
            lot.side = Mathf.Max(lot.side, b.Range(2.4f, 4.2f));
            lot.setback = theme.setback + b.Range(-0.4f, 1.4f);
            lot.back = b.Range(4f, 7f);
            lot.fence = b.Chance(theme.fence);
            lot.driveway = false;
            if (theme.trade == VillageTrade.Lumber)
            {
                lot.building.style.chimney = true;
                if (b.Chance(0.6f))
                {
                    lot.building.kind = BuildingKind.Cabin;
                    lot.building.width = Mathf.Min(lot.building.width, 7.2f);
                    lot.building.depth = Mathf.Min(lot.building.depth, 6f);
                }
            }
            return lot;
        }

        static LotSpec SmallHouse(PoiBuild b, Theme theme)
        {
            LotSpec lot = PoiTown.SmallHouseLot(b);
            Dress(b, ref lot.building.style, theme);
            return lot;
        }

        static void Surroundings(PoiBuild b, PoiSite site, StreetPlan plan, Theme theme, float limit)
        {
            PoiLayouts.Home(b, site);
            float radius = site.info.radius;
            if (theme.trade == VillageTrade.Farming)
            {
                for (int k = 0; k < 2; k++)
                {
                    var half = new Vector2(b.Range(5f, 6.6f), b.Range(5f, 7f));
                    if (!Vacant(b, half, limit, out Vector3 field, out float turn)) continue;
                    PoiFarm.Field(b, field, turn, half.x * 2f - 1.4f, half.y * 2f - 1.4f, k == 0 ? CropKind.Wheat : b.biome == Biome.Tundra ? CropKind.Cabbage : CropKind.Corn);
                }
                if (Vacant(b, new Vector2(2.5f, 2.5f), limit, out Vector3 pump, out _)) PoiFarm.Windpump(b, pump);
            }
            int extras = b.Next(2, 4);
            for (int k = 0; k < extras; k++)
            {
                if (!Vacant(b, new Vector2(1.6f, 2.8f), limit, out Vector3 spot, out float turn)) break;
                switch (theme.trade)
                {
                    case VillageTrade.Fishing:
                        if (k % 2 == 0) PoiVehicles.Boat(b, spot, turn, b.Pick(Swatch.ClothBlue, Swatch.ClothRed, Swatch.PaintGreen), false);
                        else PoiStructures.FishRack(b, spot, turn + 90f);
                        break;
                    case VillageTrade.Lumber:
                        PoiStructures.LogStack(b, spot, turn, 4.4f, 2);
                        break;
                    case VillageTrade.Mining:
                        PoiVehicles.Cart(b, spot, turn, 1);
                        break;
                    default:
                        if (k % 2 == 0) PoiVehicles.Cart(b, spot, turn, b.Next(0, 3));
                        else if (b.biome == Biome.Desert) PoiProps.CrateStack(b, spot, turn, Swatch.PlankLight, 2);
                        else PoiProps.Haystack(b, spot);
                        break;
                }
            }
            int trees = 0;
            int wanted = theme.trade == VillageTrade.Lumber ? 12 : theme.trade == VillageTrade.Mining ? 4 : 8;
            for (int attempt = 0; attempt < 50 && trees < wanted; attempt++)
            {
                float angle = b.Range(0f, Mathf.PI * 2f);
                float distance = b.Range(radius * 0.3f, radius - 3f);
                Vector3 spot = new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
                if (!b.TryReserve(spot, new Vector2(2.0f, 2.0f), 0f, 0.4f)) continue;
                PoiDecor.Tree(b, spot, b.Range(0.9f, 1.3f), PoiDecor.Native(b, b.Chance(theme.trade == VillageTrade.Fishing ? 0.8f : 0.3f)));
                trees++;
            }
        }

        static bool Vacant(PoiBuild b, Vector2 half, float limit, out Vector3 spot, out float yaw)
        {
            for (int attempt = 0; attempt < 60; attempt++)
            {
                float angle = b.Range(0f, Mathf.PI * 2f);
                float distance = b.Range(8f, limit - half.magnitude);
                spot = new Vector3(Mathf.Sin(angle) * distance, 0f, Mathf.Cos(angle) * distance);
                yaw = b.Range(0f, 180f);
                if (b.TryReserve(spot, half, yaw, 0.35f)) return true;
            }
            spot = Vector3.zero;
            yaw = 0f;
            return false;
        }
    }
}
