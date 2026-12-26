using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct LotSpec
    {
        public BuildingSpec building;
        public float setback;
        public float side;
        public float back;
        public bool yard;
        public bool fence;
        public bool driveway;
    }

    public struct LotInfo
    {
        public Vector3 front;
        public float yaw;
        public float halfWidth;
        public float depth;
        public BuildingResult building;
        public bool hasDrive;
        public float driveX;
    }

    [NoAutoStaticsCleanup]
    public sealed class LotTally
    {
        public int count;
    }

    public static class PoiLots
    {
        static readonly List<LotInfo> built = new List<LotInfo>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => built.Clear();

        public static IReadOnlyList<LotInfo> lots => built;

        public static void Reset() => built.Clear();

        public static Vector3 At(Vector3 front, float yaw, float x, float z) => front + Quaternion.Euler(0f, yaw, 0f) * new Vector3(x, 0f, z);

        public static float Depth(LotSpec lot) => lot.setback + lot.building.depth + lot.back + Porch(lot);

        static float Porch(LotSpec lot) => lot.building.porch || lot.building.style.porch ? 2.3f : 0f;

        public static bool Fits(PoiBuild b, Vector3 front, float yaw, LotSpec lot, float limit)
        {
            return FitsBox(b, front, yaw, lot.building.width * 0.5f + lot.side, Depth(lot), limit);
        }

        public static bool FitsBox(PoiBuild b, Vector3 front, float yaw, float half, float depth, float limit)
        {
            Vector3 center = At(front, yaw, 0f, -depth * 0.5f - 0.1f);
            if (!b.IsFree(center, new Vector2(half - 0.05f, depth * 0.5f), yaw, 0f)) return false;
            for (int sx = -1; sx <= 1; sx += 2)
            {
                for (int k = 0; k <= 1; k++)
                {
                    Vector3 corner = At(front, yaw, sx * half, -depth * k);
                    if (new Vector2(corner.x, corner.z).magnitude > limit) return false;
                }
            }
            return true;
        }

        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, Vector3 front, float yaw, LotSpec lot)
        {
            float half = lot.building.width * 0.5f + lot.side;
            float depth = Depth(lot);
            float porch = Porch(lot);
            Vector3 center = At(front, yaw, 0f, -(lot.setback + porch + lot.building.depth * 0.5f));
            var result = new BuildingResult();
            yield return LoadPause.Run(PoiLayouts.PlaceSteps(b, site, center, yaw, lot.building, result));
            b.Reserve(At(front, yaw, 0f, -depth * 0.5f), new Vector2(half, depth * 0.5f), yaw);
            built.Add(new LotInfo { front = front, yaw = yaw, halfWidth = half, depth = depth, building = result, hasDrive = HasDrive(lot), driveX = half - lot.side * 0.5f });
            if (lot.yard) Yard(b, site, front, yaw, lot, result);
        }

        static bool HasDrive(LotSpec lot) => lot.yard && lot.driveway && lot.side > 3.2f;

        public static void Claim(PoiBuild b, Vector3 front, float yaw, float half, float depth, BuildingResult building)
        {
            b.Reserve(At(front, yaw, 0f, -depth * 0.5f), new Vector2(half, depth * 0.5f), yaw);
            built.Add(new LotInfo { front = front, yaw = yaw, halfWidth = half, depth = depth, building = building });
        }

        static LotSpec Compact(LotSpec lot)
        {
            lot.setback = Mathf.Min(lot.setback, 2.8f);
            lot.back = Mathf.Min(lot.back, 2.6f);
            lot.side = Mathf.Min(lot.side, 2.2f);
            lot.driveway = false;
            return lot;
        }

        public static IEnumerator<LoadPause> Frontage(
            PoiBuild b,
            PoiSite site,
            Vector3 from,
            Vector3 to,
            float yaw,
            System.Func<PoiBuild, LotSpec> choose,
            float limit,
            int maximum,
            LotTally tally)
        {
            Vector3 span = to - from;
            span.y = 0f;
            float length = span.magnitude;
            if (length < 6f) yield break;
            Vector3 direction = span / length;
            float cursor = 0f;
            int count = 0;
            int misses = 0;
            if (maximum <= 0) yield break;
            LotSpec lot = choose(b);
            while (cursor < length && misses < 60 && count < maximum)
            {
                float width = lot.building.width + lot.side * 2f;
                if (cursor + width > length)
                {
                    LotSpec tight = Compact(lot);
                    if (tight.side >= lot.side) break;
                    lot = tight;
                    continue;
                }
                Vector3 front = from + direction * (cursor + width * 0.5f);
                if (!Fits(b, front, yaw, lot, limit))
                {
                    LotSpec small = Compact(lot);
                    if (Fits(b, front, yaw, small, limit))
                    {
                        lot = small;
                        continue;
                    }
                    cursor += 1.5f;
                    misses++;
                    continue;
                }
                yield return LoadPause.Run(Steps(b, site, front, yaw, lot));
                count++;
                tally.count++;
                yield return LoadPause.slice;
                cursor += width;
                lot = choose(b);
            }
        }

        static void Yard(PoiBuild b, PoiSite site, Vector3 front, float yaw, LotSpec lot, BuildingResult result)
        {
            PoiLayouts.Home(b, site);
            float half = lot.building.width * 0.5f + lot.side;
            float depth = Depth(lot);
            float porch = Porch(lot);
            float houseFront = -(lot.setback + porch);
            float houseBack = houseFront - lot.building.depth;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            Quaternion back = Quaternion.Inverse(turn);
            float doorX = 0f;
            bool hasDoor = false;
            int doorIndex = -1;
            for (int i = 0; i < result.doors.Count; i++)
            {
                Vector3 normal = back * b.Local(b.World(Vector3.zero) + result.doorNormals[i]);
                if (Vector3.Dot(normal, Vector3.forward) < 0.7f) continue;
                Vector3 local = back * (b.Local(result.doors[i]) - front);
                doorX = local.x;
                hasDoor = true;
                doorIndex = i;
                break;
            }
            Swatch path = b.biome == Biome.Desert ? Swatch.AdobeDark : b.biome == Biome.Tundra ? Swatch.StoneBlockDark : Swatch.StoneBlock;
            if (hasDoor && lot.setback > 1.6f)
            {
                float porchDepth = b.biome == Biome.Desert ? 2.29f : 1.99f;
                float start = houseFront + (porch > 0f ? 2.75f : 0.9f);
                start = Mathf.Max(start, houseFront + StepReach(b, result, doorIndex, porch > 0f ? porchDepth : 0f, porch > 0f ? 0.06f : 0f) + 0.7f);
                using (b.Group("Caminho", PartRole.Ground))
                {
                    for (float z = start; z < -0.5f; z += 0.75f)
                    {
                        Vector3 stone = At(front, yaw, doorX + Mathf.Sin(z * 1.7f) * 0.06f, z - 0.3f);
                        float ground = b.GroundAt(stone.x, stone.z);
                        PoiFacade.PathStone(new ItemFrame(b, new Vector3(stone.x, ground + 0.02f, stone.z), turn), new Vector3(1.05f, 0.1f, 0.6f), path, PoiGoods.Seed(b, stone));
                    }
                }
            }
            if (lot.fence)
            {
                FenceKind kind = b.biome == Biome.Desert ? FenceKind.Adobe : b.biome == Biome.Tundra ? FenceKind.Rail : FenceKind.Picket;
                Swatch color = b.biome == Biome.Desert ? Swatch.AdobeLight : b.biome == Biome.Tundra ? Swatch.WoodDark : Swatch.White;
                float gap = 0.9f;
                float z = -0.25f;
                using (b.Group("Cerca do lote", PartRole.Prop))
                {
                    float left = -half + 0.2f;
                    float right = half - 0.2f;
                    float gateLeft = hasDoor ? doorX - gap : left;
                    float gateRight = hasDoor ? doorX + gap : left;
                    if (gateLeft - left > 0.6f) PoiProps.Fence(b, At(front, yaw, left, z), At(front, yaw, gateLeft, z), kind, color);
                    if (HasDrive(lot)) right = half - lot.side + 0.1f;
                    if (right - gateRight > 0.6f) PoiProps.Fence(b, At(front, yaw, gateRight, z), At(front, yaw, right, z), kind, color);
                    bool sides = b.Chance(0.65f);
                    if (sides && !lot.driveway)
                    {
                        for (int sx = -1; sx <= 1; sx += 2) PoiProps.Fence(b, At(front, yaw, sx * (half - 0.32f), z - 0.4f), At(front, yaw, sx * (half - 0.32f), -depth + 0.35f), kind, color);
                    }
                    if (sides) PoiProps.Fence(b, At(front, yaw, left, -depth + 0.35f), At(front, yaw, half - 0.2f, -depth + 0.35f), kind, color);
                }
                if (hasDoor && b.biome != Biome.Desert)
                {
                    Vector3 mailbox = At(front, yaw, doorX + gap + 0.35f, z + 0.45f);
                    PoiProps.Mailbox(b, mailbox, yaw);
                    PoiStreets.Taken(b, mailbox, -1.4f);
                }
            }
            float yardBack = -depth + 0.9f;
            float backRoom = houseBack - yardBack;
            if (backRoom > 2.6f)
            {
                float z = (houseBack + yardBack) * 0.5f;
                int features = b.Next(1, 3);
                float[] slots = { -half * 0.5f, half * 0.5f };
                for (int k = 0; k < features && k < slots.Length; k++)
                {
                    float treeZ = houseBack - 1.5f - 1.6f;
                    bool tree = treeZ - 1.6f > -depth + 0.5f && Mathf.Abs(slots[k]) + 1.6f < half - 0.45f;
                    BackFeature(b, At(front, yaw, slots[k], z), yaw, backRoom, half, tree ? At(front, yaw, slots[k], treeZ) : Vector3.zero, tree);
                }
            }
            float frontRoom = -(houseFront) - 0.6f;
            float sideRoom = lot.side - 0.2f;
            if (lot.driveway && sideRoom > 3.0f)
            {
                float x = half - lot.side * 0.5f;
                using (b.Group("Garagem", PartRole.Ground))
                {
                    for (int strip = -1; strip <= 1; strip += 2)
                    {
                        for (float z = -0.6f; z > houseFront - 3.5f; z -= 2.2f)
                        {
                            Vector3 slab = At(front, yaw, x + strip * 0.55f, z - 1.0f);
                            PoiFacade.PathStone(new ItemFrame(b, new Vector3(slab.x, b.GroundAt(slab.x, slab.z) + 0.02f, slab.z), turn), new Vector3(0.6f, 0.1f, 2.0f), Swatch.Concrete, PoiGoods.Seed(b, slab));
                        }
                    }
                }
                Vector3 car = At(front, yaw, x, houseFront - 0.6f);
                PoiVehicles.Car(b, car, yaw + (b.Chance(0.5f) ? 180f : 0f), b.Pick(Swatch.ClothRed, Swatch.ClothBlue, Swatch.ClothYellow, Swatch.ClothWhite, Swatch.PaintGreen, Swatch.PlasterSky, Swatch.ClothBlack), b.Chance(0.25f));
            }
            else if (b.Chance(0.7f))
            {
                float scale = b.Range(0.75f, 0.95f);
                float crown = 1.6f * scale;
                float houseHalf = lot.building.width * 0.5f + 0.5f;
                float x = (hasDoor && doorX < 0f ? 1f : -1f) * (houseHalf + crown + 1.0f);
                float z = houseFront + 0.6f;
                bool fits = Mathf.Abs(x) + crown < half - 0.45f && z + crown < -0.4f && Mathf.Abs(x - doorX) > 2.2f;
                if (fits) PoiDecor.Tree(b, At(front, yaw, x, z), scale, PoiDecor.Native(b, false));
            }
        }

        static float StepReach(PoiBuild b, BuildingResult result, int door, float offset, float lower)
        {
            if (door < 0) return offset;
            Vector3 outward = result.doorNormals[door];
            outward.y = 0f;
            outward.Normalize();
            Vector3 sill = result.doors[door] - outward * 0.6f;
            float lowest = float.MaxValue;
            for (int k = 0; k < 4; k++)
            {
                Vector3 probe = b.Local(sill + outward * (offset + 0.3f + k * 0.35f));
                lowest = Mathf.Min(lowest, b.GroundAt(probe.x, probe.z));
            }
            float drop = result.floorY - lower - lowest;
            if (drop < 0.12f) return offset;
            int count = Mathf.Max(1, Mathf.CeilToInt(drop / 0.2f) - 1);
            return offset + 0.09f + count * 0.3f;
        }

        static void BackFeature(PoiBuild b, Vector3 spot, float yaw, float room, float half, Vector3 treeSpot, bool tree)
        {
            int pick = b.Next(0, 6);
            if (pick == 5 && !tree) pick = 3;
            switch (pick)
            {
                case 0:
                    if (room > 3.4f)
                    {
                        PoiDecor.GardenBed(b, spot, yaw, Mathf.Min(3.2f, half - 0.6f), 1.4f);
                        return;
                    }
                    break;
                case 1:
                    PoiDecor.Clothesline(b, spot + Quaternion.Euler(0f, yaw, 0f) * new Vector3(-1.4f, 0f, 0f), spot + Quaternion.Euler(0f, yaw, 0f) * new Vector3(1.4f, 0f, 0f));
                    return;
                case 2:
                    if (b.biome == Biome.Tundra || b.Chance(0.4f))
                    {
                        PoiProps.WoodPile(b, spot, yaw);
                        return;
                    }
                    break;
                case 3:
                    PoiProps.Barrels(b, spot, b.Next(1, 3));
                    return;
                case 4:
                    if (room > 3.2f)
                    {
                        PoiProps.PicnicTable(b, spot, yaw + 90f);
                        return;
                    }
                    break;
            }
            if (tree) PoiDecor.Tree(b, treeSpot, b.Range(0.8f, 1.0f), PoiDecor.Native(b, b.Chance(0.3f)));
            else PoiProps.Barrels(b, spot, 1);
        }
    }
}
