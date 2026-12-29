using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class PoiLayouts
    {
        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            b.Frame(site.info.position, site.yaw);
            Driveways(b, site, owner);
            if (site.piece.Length > 0) return PoiAbismo.Raise(b, site, owner);
            if (b.biome == Biome.Cavern && PoiCavern.TrySteps(b, site, owner, out IEnumerator<LoadPause> cavern)) return cavern;
            switch (site.info.kind)
            {
                case PoiKind.Town: return PoiTown.Steps(b, site, owner);
                case PoiKind.Village: return PoiVillage.Steps(b, site, owner);
                case PoiKind.DeadZone: return PoiDeadZone.Steps(b, site, owner);
                case PoiKind.Military: return PoiMilitary.Steps(b, site, owner);
                case PoiKind.Airfield: return PoiAirfield.Steps(b, site, owner);
                case PoiKind.Farm: return PoiFarm.Steps(b, site, owner);
                default: return Whole(b, site, owner);
            }
        }

        static IEnumerator<LoadPause> Whole(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            Build(b, site, owner);
            yield break;
        }

        static void Build(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            switch (site.info.kind)
            {
                case PoiKind.Cabin:
                    Cabin(b, site, owner);
                    break;
                case PoiKind.FishingCamp:
                    PoiCamps.Fishing(b, site, owner);
                    break;
                case PoiKind.SurvivorCamp:
                    PoiCamps.Survivor(b, site, owner);
                    break;
                case PoiKind.Outpost:
                    Outpost(b, site, owner);
                    break;
                case PoiKind.GasStation:
                    GasStation(b, site, owner);
                    break;
                case PoiKind.Camp:
                    PoiCamps.Enemy(b, site, owner);
                    break;
                case PoiKind.Trader:
                    TraderOutpost(b, site, owner);
                    break;
                case PoiKind.BossArena:
                    PoiLandmarks.Arena(b, site, owner);
                    break;
                default:
                    PoiLandmarks.Landmark(b, site, owner);
                    break;
            }
        }

        static void Driveways(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            if (site.streets != null || owner.roadNetwork.lines.Count == 0) return;
            for (int i = 0; i < owner.roadNetwork.lines.Count; i++)
            {
                RoadLine line = owner.roadNetwork.lines[i];
                if (line.startSite != site.info.index || line.site >= 0) continue;
                for (int k = 0; k + 2 < line.points.Length && line.along[k] < line.startFlat; k += 2)
                {
                    Vector3 from = b.Local(new Vector3(line.points[k].x, 0f, line.points[k].y));
                    Vector3 to = b.Local(new Vector3(line.points[k + 2].x, 0f, line.points[k + 2].y));
                    Vector3 span = to - from;
                    b.Reserve((from + to) * 0.5f, new Vector2(line.WidthAt(line.along[k]) * 0.5f + 0.7f, new Vector2(span.x, span.z).magnitude * 0.5f), Mathf.Atan2(span.x, span.z) * Mathf.Rad2Deg);
                }
            }
        }

        public static bool OnDriveway(PoiGenerator owner, Vector3 world, float margin) => owner.roadNetwork.lines.Count > 0 && owner.roadNetwork.Near(world.x, world.z, margin);

        public static Vector3 At(PoiBuild b, PoiSite site, float x, float z)
        {
            Vector3 world = site.info.position + Quaternion.Euler(0f, site.yaw, 0f) * new Vector3(x, 0f, z);
            world.y = b.terrain.GetHeight(world.x, world.z);
            return world;
        }

        public static void Home(PoiBuild b, PoiSite site) => b.Frame(site.info.position, site.yaw);

        public static Vector3 Local(PoiBuild b, float x, float z) => new Vector3(x, b.GroundAt(x, z), z);

        public static BuildingResult Place(PoiBuild b, PoiSite site, Vector3 local, float localYaw, BuildingSpec spec)
        {
            var result = new BuildingResult();
            LoadRun.Finish(PlaceSteps(b, site, local, localYaw, spec, result));
            return result;
        }

        public static IEnumerator<LoadPause> PlaceSteps(PoiBuild b, PoiSite site, Vector3 local, float localYaw, BuildingSpec spec, BuildingResult result)
        {
            Home(b, site);
            float yaw = site.yaw + localYaw;
            Quaternion turn = Quaternion.Euler(0f, localYaw, 0f);
            Vector2 half = new Vector2(spec.width * 0.5f + 0.6f, spec.depth * 0.5f + 0.6f);
            Vector3 center = local;
            float extra = spec.kind == BuildingKind.Church ? 3.6f : 0f;
            if (extra > 0f) center += turn * new Vector3(0f, 0f, extra * 0.5f);
            b.Reserve(center, half + new Vector2(0f, extra * 0.5f + (spec.porch || spec.style.porch ? 1.2f : 0.4f)), localYaw);
            yield return LoadPause.Run(PoiBuildings.Steps(b, b.World(local), yaw, spec, result));
            Home(b, site);
        }

        static void Outpost(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            switch (site.layout)
            {
                case "torre":
                case "torre_vigia":
                    Lookout(b, site, owner);
                    break;
                case "mercado":
                case "posto_meridiano":
                    Market(b, site, owner);
                    break;
                default:
                    Sawmill(b, site, owner);
                    break;
            }
        }

        static void Sawmill(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            BuildingStyle style = PoiStyles.House(b);
            style.roof = b.biome == Biome.Desert ? Swatch.MetalPlate : style.roof;
            style.roofAlt = PoiStyles.Darker(style.roof);
            style.roofKind = RoofKind.Gable;
            style.pitch = 22f;
            var shed = new Vector3(0f, 0f, -6f);
            PoiStructures.OpenShed(b, shed, 0f, 12.6f, 6.6f, 3.4f, style);
            b.Reserve(shed, new Vector2(6.6f, 3.6f), 0f);
            PoiStructures.SawBench(b, shed + new Vector3(-3.2f, 0f, 0f), 90f);
            PoiStructures.LumberStack(b, shed + new Vector3(1.2f, 0f, -0.4f), 90f);
            PoiStructures.LumberStack(b, shed + new Vector3(4.5f, 0f, -0.4f), 90f);
            using (b.Group("Serragem", PartRole.Ground))
            {
                Vector3 dust = Local(b, -3.2f, -3.4f);
                b.Skip(1);
                PoiProps.Sawdust(new ItemFrame(b, dust, 0f), 0.9f, 0.3f, 0.7f, 5);
            }
            b.Crate(Local(b, 5.4f, -8.6f), 0f, false);
            for (int row = 0; row < 2; row++)
            {
                for (int i = 0; i < 3; i++)
                {
                    Vector3 pile = new Vector3(-8.5f + i * 5.6f + row * 1.2f, 0f, 4.4f + row * 5.6f);
                    if (b.TryReserve(pile, new Vector2(1.5f, 2.6f), 0f, 0.2f)) PoiStructures.LogStack(b, pile, 0f, b.Range(4.2f, 5f), 2 + ((i + row) % 2));
                }
            }
            Vector3 cart = new Vector3(10.6f, 0f, 3.6f);
            if (b.TryReserve(cart, new Vector2(1.1f, 2.6f), -25f, 0.2f)) PoiVehicles.Cart(b, cart, -25f, 0);
            Vector3 pile2 = new Vector3(-10.6f, 0f, -2.6f);
            if (b.TryReserve(pile2, new Vector2(0.5f, 0.95f), 90f, 0.2f)) PoiProps.WoodPile(b, pile2, 90f);
            Vector3 stump = new Vector3(8.6f, 0f, -1.2f);
            if (b.TryReserve(stump, new Vector2(0.4f, 0.4f), 0f, 0.2f)) PoiProps.Stump(b, stump, true);
            var office = new BuildingSpec { kind = BuildingKind.Cabin, width = 5.6f, depth = 4.6f, crates = 1, style = PoiStyles.House(b) };
            office.style.porch = false;
            office.style.chimney = b.biome == Biome.Tundra;
            if (b.biome == Biome.Tundra)
            {
                office.style.finish = WallFinish.Logs;
                office.style.wall = Swatch.LogLight;
                office.style.wallAlt = Swatch.LogEnd;
                office.style.inner = Swatch.LogLight;
                office.style.trim = Swatch.WoodDark;
            }
            Place(b, site, new Vector3(-12.6f, 0f, -11f), 90f, office);
            PoiProps.LampPost(b, new Vector3(7.4f, 0f, -1.4f), -60f, owner.lampPrefab);
        }

        static void Lookout(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            Swatch wood = b.biome == Biome.Desert ? Swatch.WoodLight : Swatch.WoodDark;
            Swatch roof = b.biome == Biome.Desert ? Swatch.ClothKhaki : b.biome == Biome.Tundra ? Swatch.RoofSlate : Swatch.RoofTile;
            PoiStructures.LookoutTower(b, Vector3.zero, 0f, 9.6f, wood, roof);
            b.Reserve(Vector3.zero, new Vector2(3.2f, 3.2f), 0f);
            float deck = PoiProps.Lowest(b, Vector3.zero, 0f, 2.9f, 2.9f) + 9.6f;
            b.Crate(new Vector3(1.0f, deck, -1.0f), 90f, true);
            Vector3 fire = new Vector3(6.4f, 0f, 4.2f);
            PoiProps.Campfire(b, fire, owner.campfirePrefab);
            b.ReserveRound(fire, 2.2f);
            PoiProps.Log(b, fire + new Vector3(1.6f, 0f, 0f), 0f, 1.6f);
            PoiProps.Log(b, fire + new Vector3(0f, 0f, -1.6f), 90f, 1.6f);
            Vector3 tent = new Vector3(-6.2f, 0f, 4.6f);
            if (b.TryReserve(tent, new Vector2(1.5f, 1.9f), 160f, 0.3f)) PoiProps.Tent(b, tent, 160f, 2.6f, PoiStyles.Cloth(b));
            Vector3 tent2 = new Vector3(-7.6f, 0f, -3.6f);
            if (b.TryReserve(tent2, new Vector2(1.5f, 1.9f), 70f, 0.3f)) PoiProps.Tent(b, tent2, 70f, 2.4f, PoiStyles.Cloth(b));
            PoiProps.Flag(b, new Vector3(4.2f, 0f, -5.2f), 7f, b.biome == Biome.Desert ? Swatch.ClothGreen : Swatch.ClothRed);
            b.ReserveRound(new Vector3(4.2f, 0f, -5.2f), 0.6f);
            Vector3 barrels = new Vector3(-4.6f, 0f, -5.6f);
            if (b.TryReserve(barrels, new Vector2(1.1f, 1.1f), 0f, 0.3f)) PoiProps.Barrels(b, barrels, 2);
            Vector3 table = new Vector3(7f, 0f, -2.2f);
            if (b.TryReserve(table, new Vector2(1.0f, 0.6f), 0f, 0.3f)) PoiFurniture.Table(b, PoiProps.Settle(b, table), 0f, 1.5f, 0.8f, Swatch.WoodLight, 2);
            Vector3 crate = new Vector3(8.4f, 0f, 6.6f);
            if (b.TryReserve(crate, new Vector2(0.55f, 0.45f), 0f, 0.2f)) b.Crate(Local(b, crate.x, crate.z), 200f, false);
            for (int k = 0; k < 3; k++)
            {
                float angle = (200f + k * 26f) * Mathf.Deg2Rad;
                Vector3 p0 = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * 11f;
                Vector3 p1 = new Vector3(Mathf.Sin(angle + 0.4f), 0f, Mathf.Cos(angle + 0.4f)) * 11f;
                if (b.IsFree((p0 + p1) * 0.5f, new Vector2(0.4f, 2.4f), 0f, 0f)) PoiProps.Sandbags(b, p0, p1, 3, b.biome == Biome.Tundra ? Swatch.ClothWhite : Swatch.ClothKhaki);
            }
        }

        static void Market(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            const int stalls = 8;
            for (int i = 0; i < stalls; i++)
            {
                float degrees = i * 360f / stalls + 22.5f;
                float angle = degrees * Mathf.Deg2Rad;
                Vector3 spot = new Vector3(Mathf.Sin(angle) * 8.6f, 0f, Mathf.Cos(angle) * 8.6f);
                float yaw = degrees + 180f;
                if (!b.TryReserve(spot, new Vector2(1.3f, 1.0f), yaw, 0.3f)) continue;
                PoiStructures.MarketStall(b, spot, yaw, b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothGreen, Swatch.ClothOrange, Swatch.ClothYellow), i % 3 == 1 ? 1 : 0);
                Vector3 crateSpot = new Vector3(spot.x * 1.3f, 0f, spot.z * 1.3f);
                if (i % 2 == 0 && b.TryReserve(crateSpot, new Vector2(0.55f, 0.45f), yaw, 0.2f)) b.Crate(Local(b, crateSpot.x, crateSpot.z), yaw, false);
            }
            switch (b.biome)
            {
                case Biome.Island:
                    PoiProps.Fountain(b, Vector3.zero);
                    break;
                default:
                    PoiProps.Well(b, Vector3.zero, b.biome == Biome.Desert ? Swatch.Sandstone : Swatch.StoneBlockDark, Swatch.PlankDark, b.biome == Biome.Tundra);
                    break;
            }
            b.ReserveRound(Vector3.zero, 2.4f);
            for (int k = 0; k < 2; k++)
            {
                Vector3 cart = new Vector3(k == 0 ? -14f : 13.5f, 0f, k == 0 ? 2.5f : -3.5f);
                if (b.TryReserve(cart, new Vector2(1.1f, 2.6f), k == 0 ? 80f : -100f, 0.2f)) PoiVehicles.Cart(b, cart, k == 0 ? 80f : -100f, k == 0 ? 2 : 1);
            }
            for (int k = 0; k < 2; k++)
            {
                Vector3 seat = new Vector3(k == 0 ? -3.6f : 3.6f, 0f, k == 0 ? -3.2f : 3.2f);
                if (b.TryReserve(seat, new Vector2(0.85f, 0.35f), k == 0 ? 45f : 225f, 0.2f)) PoiProps.Bench(b, Local(b, seat.x, seat.z), k == 0 ? 45f : 225f);
            }
            Vector3 barrels = new Vector3(12.6f, 0f, 6.6f);
            if (b.TryReserve(barrels, new Vector2(1.1f, 1.1f), 0f, 0.3f)) PoiProps.Barrels(b, barrels, 3);
            Vector3 stack = new Vector3(-12.6f, 0f, -7f);
            if (b.TryReserve(stack, new Vector2(1.1f, 0.6f), 30f, 0.3f)) PoiProps.CrateStack(b, stack, 30f, Swatch.PlankLight, 2);
            BuildingStyle style = PoiStyles.House(b);
            style.pitch = 20f;
            Vector3 shed = new Vector3(0f, 0f, -15f);
            if (b.TryReserve(shed, new Vector2(4.4f, 2.6f), 0f, 0.3f))
            {
                PoiStructures.OpenShed(b, shed, 0f, 8f, 4.4f, 2.9f, style);
                PoiProps.CrateStack(b, shed + new Vector3(-1.8f, 0f, -0.6f), 0f, Swatch.WoodLight, 2);
                PoiFurniture.Sack(b, Local(b, shed.x + 1.4f, shed.z - 0.8f), 20f);
                PoiFurniture.Sack(b, Local(b, shed.x + 2.2f, shed.z - 0.4f), -30f);
                b.Crate(Local(b, shed.x + 1.7f, shed.z + 1.0f), 180f, false);
            }
            for (int k = 0; k < 2; k++) PoiProps.LampPost(b, new Vector3(k == 0 ? -4.6f : 4.6f, 0f, k == 0 ? 4.4f : -4.4f), k == 0 ? 135f : -45f, owner.lampPrefab);
        }

        static void Cabin(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            BuildingStyle style = PoiStyles.House(b);
            if (b.biome == Biome.Tundra)
            {
                style.finish = WallFinish.Logs;
                style.wall = Swatch.LogLight;
                style.wallAlt = Swatch.LogEnd;
                style.inner = Swatch.LogLight;
                style.trim = Swatch.WoodDark;
                style.chimney = true;
            }
            else if (b.biome == Biome.Island)
            {
                style.finish = b.Chance(0.5f) ? WallFinish.Planks : WallFinish.Siding;
                style.wall = b.Pick(Swatch.PlankLight, Swatch.WoodLight);
                style.wallAlt = Swatch.WoodDark;
                style.inner = Swatch.PlankLight;
                style.trim = Swatch.WoodDark;
                style.roof = b.Pick(Swatch.RoofShingle, Swatch.MetalPlate, Swatch.RoofTile);
                style.roofAlt = PoiStyles.Darker(style.roof);
                style.chimney = false;
                style.porch = true;
                style.shutters = b.Chance(0.4f);
                style.flowerBoxes = false;
            }
            else
            {
                style.porch = true;
            }
            var spec = new BuildingSpec { kind = BuildingKind.Cabin, width = b.Range(6.0f, 6.8f), depth = b.Range(4.8f, 5.4f), crates = 1, style = style, porch = b.biome != Biome.Tundra };
            Place(b, site, Vector3.zero, 0f, spec);
            float hx = spec.width * 0.5f;
            float hz = spec.depth * 0.5f;
            Vector3 pile = new Vector3(hx + 1.4f, 0f, -hz * 0.2f);
            if (b.biome != Biome.Desert && b.TryReserve(pile, new Vector2(0.5f, 0.95f), 90f, 0.2f)) PoiProps.WoodPile(b, pile, 90f);
            Vector3 outhouse = new Vector3(-hx - 2.0f, 0f, -hz - 3.0f);
            if (b.TryReserve(outhouse, new Vector2(0.8f, 0.8f), 0f, 0.3f)) PoiProps.Outhouse(b, outhouse, 30f, b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.PlankDark, b.biome == Biome.Tundra ? Swatch.MetalPlateDark : Swatch.RoofShingle);
            Vector3 fire = new Vector3(hx + 2.8f, 0f, hz + 3.4f);
            if (b.TryReserve(fire, new Vector2(1.0f, 1.0f), 0f, 0.4f))
            {
                PoiProps.Campfire(b, fire, owner.campfirePrefab);
                PoiProps.Log(b, fire + new Vector3(-1.75f, 0f, 0f), 0f, 1.5f);
                PoiProps.Log(b, fire + new Vector3(0f, 0f, 1.75f), 90f, 1.5f);
                b.Reserve(fire, new Vector2(2.2f, 2.2f), 0f);
            }
            Vector3 stump = new Vector3(-hx - 1.4f, 0f, hz + 1.8f);
            if (b.TryReserve(stump, new Vector2(0.4f, 0.4f), 0f, 0.2f)) PoiProps.Stump(b, stump, b.biome != Biome.Desert);
            Vector3 shed = new Vector3(-hx - 3.4f, 0f, 0.4f);
            if (b.TryReserve(shed, new Vector2(1.5f, 1.3f), 0f, 0.3f))
            {
                var shedSpec = new BuildingSpec { kind = BuildingKind.Shed, width = 2.4f, depth = 2.8f, crates = 1, style = style };
                shedSpec.style.porch = false;
                shedSpec.style.chimney = false;
                shedSpec.style.shutters = false;
                Place(b, site, shed, -90f, shedSpec);
            }
            float fenceZ = hz + (spec.porch ? 4.6f : 3.2f);
            FenceKind fence = b.biome == Biome.Desert ? FenceKind.Adobe : FenceKind.Rail;
            Swatch fenceColor = b.biome == Biome.Desert ? Swatch.AdobeLight : Swatch.WoodLight;
            using (b.Group("Cerca", PartRole.Prop))
            {
                PoiProps.Fence(b, new Vector3(-hx - 1.6f, 0f, fenceZ), new Vector3(-1.2f, 0f, fenceZ), fence, fenceColor);
                PoiProps.Fence(b, new Vector3(1.2f, 0f, fenceZ), new Vector3(hx + 0.6f, 0f, fenceZ), fence, fenceColor);
            }
            if (b.biome == Biome.Tundra)
            {
                Vector3 snowman = new Vector3(-hx + 0.4f, 0f, hz + 2.2f);
                if (b.Chance(0.5f) && b.TryReserve(snowman, new Vector2(0.6f, 0.6f), 0f, 0.2f)) PoiProps.Snowman(b, snowman, 0f);
            }
            else
            {
                Vector3 table = new Vector3(hx + 2.6f, 0f, -hz - 2.4f);
                if (b.TryReserve(table, new Vector2(1.0f, 0.9f), 0f, 0.3f)) PoiProps.PicnicTable(b, table, 10f);
            }
            for (int k = 0; k < 3; k++)
            {
                float angle = b.Range(0f, Mathf.PI * 2f);
                Vector3 spot = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * b.Range(9f, site.info.radius - 2.5f);
                if (!b.TryReserve(spot, new Vector2(2.0f, 2.0f), 0f, 0.4f)) continue;
                PoiDecor.Tree(b, spot, b.Range(0.9f, 1.2f), PoiDecor.Native(b, b.Chance(0.3f)));
            }
        }

        static void GasStation(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            Swatch concrete = b.biome == Biome.Desert ? Swatch.AdobeLight : Swatch.Concrete;
            Swatch concreteDark = b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.ConcreteDark;
            var apron = new Vector3(0f, 0f, 5.5f);
            using (b.Group("Posto", PartRole.Floor))
            {
                PoiDecor.Pavement(b, apron, 0f, 22f, 14f, 0.12f, concrete, concreteDark, concreteDark, PavePattern.Checker, 2.75f);
                PoiStructures.FuelCanopy(b, apron + new Vector3(0f, 0f, 0.6f), 90f, 8.4f, 11f, owner.lampPrefab);
            }
            b.Reserve(apron, new Vector2(11f, 7f), 0f);
            BuildingStyle style = PoiStyles.Civic(b, b.Pick(Swatch.PlasterWhite, Swatch.PlasterCream), Swatch.ClothRed, b.biome == Biome.Desert ? Swatch.AdobeDark : Swatch.MetalPlateDark);
            style.roofKind = RoofKind.Flat;
            style.finish = b.biome == Biome.Desert ? WallFinish.Adobe : WallFinish.Plaster;
            style.vigas = false;
            style.snow = b.biome == Biome.Tundra;
            var spec = new BuildingSpec { kind = BuildingKind.Station, width = 9.4f, depth = 7f, crates = 2, style = style };
            Place(b, site, new Vector3(0f, 0f, -6.4f), 0f, spec);
            Vector3 wreck = new Vector3(-13.2f, 0f, 4f);
            if (b.TryReserve(wreck, new Vector2(1.1f, 2.4f), 15f, 0.3f)) PoiVehicles.Car(b, wreck, 15f, b.Pick(Swatch.ClothRed, Swatch.ClothYellow, Swatch.PlasterSky), true);
            Vector3 parked = new Vector3(8.2f, 0f, -6f);
            if (b.TryReserve(parked, new Vector2(1.1f, 2.4f), 0f, 0.3f)) PoiVehicles.Car(b, parked, 0f, b.Pick(Swatch.ClothBlue, Swatch.ClothWhite, Swatch.PaintGreen), b.Chance(0.5f));
            Vector3 dumpster = new Vector3(-8.6f, 0f, -8.8f);
            if (b.TryReserve(dumpster, new Vector2(1.1f, 0.7f), 0f, 0.3f)) PoiDecor.Dumpster(b, dumpster, 0f, Swatch.PaintGreen);
            Vector3 barrels = new Vector3(-12.4f, 0f, -4.6f);
            if (b.TryReserve(barrels, new Vector2(1.1f, 1.1f), 0f, 0.3f)) PoiProps.Barrels(b, barrels, 3);
            Vector3 tires = new Vector3(12.8f, 0f, -1.6f);
            if (b.TryReserve(tires, new Vector2(0.5f, 0.5f), 0f, 0.3f))
            {
                using (b.Group("Pneus", PartRole.Prop))
                {
                    Vector3 foot = Local(b, tires.x, tires.z);
                    PoiProps.TireStack(new ItemFrame(b, foot, 0f), 3);
                    b.Collide(foot + Vector3.up * 0.45f, new Vector3(0.84f, 0.9f, 0.84f));
                }
            }
            for (int side = -1; side <= 1; side += 2) PoiDecor.Bollard(b, new Vector3(side * 4.4f, 0f, -2.2f));
            for (int k = 0; k < 2; k++)
            {
                float angle = b.Range(0f, Mathf.PI * 2f);
                Vector3 spot = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * b.Range(15f, site.info.radius - 2.5f);
                if (!b.TryReserve(spot, new Vector2(2.0f, 2.0f), 0f, 0.4f)) continue;
                PoiDecor.Tree(b, spot, b.Range(0.9f, 1.2f), PoiDecor.Native(b, b.biome == Biome.Desert));
            }
        }

        static void TraderOutpost(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            BuildingStyle style = PoiStyles.House(b);
            style.porch = false;
            style.chimney = false;
            if (b.biome == Biome.Desert)
            {
                style.roofKind = RoofKind.Flat;
                style.vigas = true;
            }
            var shack = new BuildingSpec { kind = BuildingKind.Shop, width = 7.6f, depth = 5.6f, crates = 0, style = style };
            Place(b, site, new Vector3(0f, 0f, -6.6f), 0f, shack);
            owner.SetTraderSpot(b.World(new Vector3(0f, b.GroundAt(0f, 1.2f), 1.2f)), site.yaw);
            b.ReserveRound(new Vector3(0f, 0f, 1.2f), 1.2f);
            PoiProps.CrateStack(b, new Vector3(-5.8f, 0f, -1.6f), 0f, Swatch.PlankLight, 2);
            PoiProps.CrateStack(b, new Vector3(5.9f, 0f, -2.2f), 90f, Swatch.WoodLight, 1);
            PoiProps.Barrels(b, new Vector3(6.2f, 0f, 2.6f), 3);
            PoiProps.Bench(b, Local(b, -4.6f, 6f), 125f);
            PoiProps.Bench(b, Local(b, 4.6f, 6.4f), -125f);
            PoiProps.LampPost(b, new Vector3(-3.8f, 0f, 3.6f), 110f, owner.lampPrefab);
            PoiProps.LampPost(b, new Vector3(3.8f, 0f, 3.6f), -110f, owner.lampPrefab);
            PoiProps.Flag(b, new Vector3(0f, 0f, 9f), 6f, Swatch.ClothGreen);
            PoiVehicles.Cart(b, new Vector3(-8.4f, 0f, 2.5f), 10f, 2);
            b.Reserve(new Vector3(0f, 0f, 3f), new Vector2(9.5f, 7f), 0f);
            for (int k = 0; k < 4; k++)
            {
                float degrees = 130f + k * 33f;
                float angle = degrees * Mathf.Deg2Rad;
                Vector3 spot = new Vector3(Mathf.Sin(angle) * 14.5f, 0f, Mathf.Cos(angle) * 14.5f);
                if (!b.TryReserve(spot, new Vector2(1.3f, 1.0f), degrees + 180f, 0.3f)) continue;
                PoiStructures.MarketStall(b, spot, degrees + 180f, b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothGreen, Swatch.ClothOrange), k % 2);
            }
            for (int k = 0; k < 4; k++)
            {
                float angle = b.Range(0f, Mathf.PI * 2f);
                Vector3 spot = new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * b.Range(17f, 22f);
                if (!b.TryReserve(spot, new Vector2(2.0f, 2.0f), 0f, 0.4f)) continue;
                PoiDecor.Tree(b, spot, b.Range(0.9f, 1.2f), PoiDecor.Native(b, b.Chance(0.4f)));
            }
            float radius = owner.safeZoneRadius;
            for (int k = 0; k < 16; k++)
            {
                float angle = k * Mathf.PI * 2f / 16f;
                float x = Mathf.Sin(angle) * radius;
                float z = Mathf.Cos(angle) * radius;
                Vector3 world = b.World(new Vector3(x, 0f, z));
                if (!b.terrain.IsLand(world.x, world.z) || OnDriveway(owner, world, 0.9f)) continue;
                using (b.Group("Marco", PartRole.Prop))
                {
                    var post = new Vector3(x, b.GroundAt(x, z) - 0.15f, z);
                    PoiProps.Pennant(new ItemFrame(b, post, 0f), k);
                }
            }
        }
    }
}
