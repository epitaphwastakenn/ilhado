using UnityEngine;

namespace Ilhado
{
    public static partial class PoiInteriors
    {
        const float beamDepth = 0.14f;

        static float Underside(BuildingPlan plan, float across)
        {
            float half = (plan.ridgeAlongZ ? plan.width : plan.depth) * 0.5f;
            across = Mathf.Clamp(Mathf.Abs(across), 0f, half);
            if (plan.roof.kneeAcross < 0.01f) return plan.eaveY + (half - across) * plan.roof.slope;
            if (across < plan.roof.kneeAcross) return plan.roof.kneeY + (plan.roof.kneeAcross - across) * plan.roof.slope;
            return plan.eaveY + (half - across) / Mathf.Max(0.01f, half - plan.roof.kneeAcross) * (plan.roof.kneeY - plan.eaveY);
        }

        static void Rafters(Layout l, BuildingSpec spec)
        {
            BuildingPlan plan = l.plan;
            if (plan.flat || plan.roof.ridgeY < plan.eaveY + 0.5f) return;
            PoiBuild b = l.b;
            bool steel = spec.kind == BuildingKind.Warehouse || spec.kind == BuildingKind.Storage || spec.kind == BuildingKind.Barracks;
            bool grand = spec.kind == BuildingKind.Barn || spec.kind == BuildingKind.Church || spec.kind == BuildingKind.Bar;
            Swatch wood = steel ? Swatch.MetalPlateDark : l.style.soffit == Swatch.PlankDark ? Swatch.RootDark : Swatch.WoodDark;
            float run = (plan.ridgeAlongZ ? plan.depth : plan.width) - plan.thickness * 2f;
            float inside = (plan.ridgeAlongZ ? plan.width : plan.depth) * 0.5f - plan.thickness;
            var f = new ItemFrame(b, Vector3.zero, plan.ridgeAlongZ ? 0f : 90f);
            int count = Mathf.Max(2, Mathf.RoundToInt(run / (steel ? 2.7f : grand ? 2.2f : 1.6f)));
            using (b.Group("Tesouras", PartRole.Decor, plan.group))
            {
                float ridge = plan.roof.ridgeY - 0.17f;
                using (f.Sub(V(0f, ridge, 0f)).Piece(wood)) f.Block(V(0f, ridge, 0f), V(0.12f, 0.18f, run - 0.02f), 0.02f, wood);
                for (int i = 0; i < count; i++)
                {
                    ItemFrame g = f.Sub(V(0f, 0f, (i + 0.5f - count * 0.5f) * run / count));
                    using (g.Sub(V(0f, plan.eaveY, 0f)).Piece(wood))
                    {
                        if (steel) SteelTruss(g, plan, inside);
                        else Truss(g, plan, inside, wood, grand || i % 2 == 0, grand);
                    }
                }
                if (spec.kind == BuildingKind.Barn) BarnFrame(l, f, run, inside, count, wood);
            }
        }

        static void Truss(ItemFrame f, BuildingPlan plan, float inside, Swatch wood, bool tie, bool grand)
        {
            float eave = plan.eaveY;
            float peak = plan.roof.ridgeY;
            float knee = plan.roof.kneeAcross;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 low = V(side * (inside - 0.01f), Underside(plan, inside - 0.01f), 0f);
                if (knee > 0.01f)
                {
                    Rafter(f, low, V(side * knee, plan.roof.kneeY, 0f), wood);
                    low = V(side * knee, plan.roof.kneeY, 0f);
                }
                Rafter(f, low, V(0f, peak, 0f), wood);
            }
            if (!tie) return;
            f.Block(V(0f, eave + 0.075f, 0f), V(inside * 2f - 0.02f, 0.13f, 0.11f), 0.016f, wood);
            if (knee > 0.01f)
            {
                f.Block(V(0f, plan.roof.kneeY - 0.14f, 0f), V(knee * 2f - 0.1f, 0.12f, 0.1f), 0.014f, wood);
                for (int side = -1; side <= 1; side += 2) f.Block(V(side * knee * 0.62f, (eave + plan.roof.kneeY) * 0.5f, 0f), V(0.1f, plan.roof.kneeY - eave - 0.3f, 0.09f), 0.012f, wood);
                return;
            }
            float height = peak - 0.26f - eave - 0.14f;
            if (height < 0.4f) return;
            f.Block(V(0f, eave + 0.14f + height * 0.5f, 0f), V(0.1f, height, 0.1f), 0.014f, wood);
            if (height < 0.8f) return;
            for (int side = -1; side <= 1; side += 2) f.Bar(V(side * 0.05f, eave + 0.22f, 0f), V(side * inside * 0.48f, Underside(plan, inside * 0.48f) - 0.13f, 0f), 0.08f, 0.09f, 0.012f, wood);
            if (!grand) return;
            f.Lathe(V(0f, eave - 0.06f, 0f), 8, stackalloc Spin[] { new Spin(0f, -0.1f, Swatch.WoodLight), new Spin(0.05f, -0.06f, Swatch.WoodLight), new Spin(0.08f, 0f, wood), new Spin(0.06f, 0.08f, wood) });
            for (int side = -1; side <= 1; side += 2) f.Bar(V(side * (inside - 0.03f), eave - 0.72f, 0f), V(side * (inside - 0.78f), eave + 0.03f, 0f), 0.09f, 0.1f, 0.014f, wood);
        }

        static void Rafter(ItemFrame f, Vector3 low, Vector3 high, Swatch wood)
        {
            Vector3 along = (high - low).normalized;
            var under = new Vector3(along.y, -along.x, 0f);
            if (under.y > 0f) under = -under;
            under *= beamDepth * 0.5f + 0.004f;
            f.Bar(low + under, high + under, 0.1f, beamDepth, 0.016f, wood);
        }

        static void SteelTruss(ItemFrame f, BuildingPlan plan, float inside)
        {
            const Swatch steel = Swatch.MetalPlateDark;
            const int panels = 8;
            float chord = plan.eaveY + 0.06f;
            for (int side = -1; side <= 1; side += 2) f.Bar(V(side * (inside - 0.01f), Underside(plan, inside) - 0.05f, 0f), V(0f, plan.roof.ridgeY - 0.05f, 0f), 0.07f, 0.08f, 0.01f, steel);
            f.Block(V(0f, chord, 0f), V(inside * 2f - 0.02f, 0.08f, 0.07f), 0.01f, steel);
            System.Span<Vector3> web = stackalloc Vector3[panels + 1];
            for (int i = 0; i <= panels; i++)
            {
                float x = Mathf.Lerp(-inside + 0.35f, inside - 0.35f, i / (float)panels);
                web[i] = V(x, i % 2 == 0 ? chord + 0.02f : Mathf.Max(chord + 0.05f, Underside(plan, x) - 0.08f), 0f);
            }
            f.Pipe(0.018f, 5, Swatch.MetalLight, true, web);
            f.Block(V(0f, (chord + plan.roof.ridgeY - 0.1f) * 0.5f, 0f), V(0.05f, plan.roof.ridgeY - 0.1f - chord, 0.05f), 0.01f, steel);
        }

        static void BarnFrame(Layout l, ItemFrame f, float run, float inside, int count, Swatch wood)
        {
            float eave = l.plan.eaveY;
            float floor = l.floor;
            GatherOpenings(l);
            using (f.Sub(V(0f, eave, 0f)).Piece(wood))
            {
                for (int side = -1; side <= 1; side += 2) f.Block(V(side * (inside - 0.07f), eave - 0.08f, 0f), V(0.13f, 0.16f, run - 0.02f), 0.02f, wood);
            }
            for (int i = 0; i < count; i++)
            {
                float z = (i + 0.5f - count * 0.5f) * run / count;
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * (inside - 0.075f);
                    float low = Clear(l, side < 0 ? 2 : 3, x, z, z);
                    if (eave - 0.3f - low < 0.4f) continue;
                    using (f.Sub(V(x, low, z)).Piece(wood))
                    {
                        f.Block(V(x, (low + eave - 0.15f) * 0.5f, z), V(0.14f, eave - 0.15f - low, 0.15f), 0.018f, wood);
                        f.Bar(V(side * (inside - 0.13f), eave - 0.95f, z), V(side * (inside - 0.98f), eave + 0.03f, z), 0.09f, 0.11f, 0.014f, wood);
                        if (low < floor + 0.01f) f.Block(V(x - side * 0.01f, floor + 0.09f, z), V(0.19f, 0.18f, 0.2f), 0.02f, Swatch.StoneBlock);
                    }
                }
            }
            for (int end = -1; end <= 1; end += 2)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    float x = side * inside * (end < 0 ? 0.86f : 0.52f);
                    float z = end * (run * 0.5f - 0.075f);
                    float low = Clear(l, end < 0 ? 1 : 0, x, x, z);
                    float top = Underside(l.plan, x) - 0.16f;
                    if (low > floor + 2.4f) continue;
                    using (f.Sub(V(x, low, z)).Piece(wood)) f.Block(V(x, (low + top) * 0.5f, z), V(0.15f, top - low, 0.14f), 0.018f, wood);
                }
            }
            Loft(f, eave, -run * 0.5f, inside, wood, PoiGoods.Seed(l.b, V(0f, floor, 0f)));
            Hoist(f, l.plan.roof.kneeY - 0.2f, floor + 2.55f, run * 0.24f);
            Litter(l, PoiGoods.Seed(l.b, V(1f, floor, 1f)));
        }

        static void ReservePosts(Layout l)
        {
            BuildingPlan plan = l.plan;
            if (plan.flat || !plan.ridgeAlongZ) return;
            float run = plan.depth - plan.thickness * 2f;
            float inside = plan.width * 0.5f - plan.thickness;
            int count = Mathf.Max(2, Mathf.RoundToInt(run / 2.2f));
            for (int i = 0; i < count; i++)
            {
                float z = (i + 0.5f - count * 0.5f) * run / count;
                for (int side = 2; side <= 3; side++) taken.Add(new Taken { side = side, from = z - 0.1f, to = z + 0.1f, bottom = 0.3f, top = 4f });
            }
            for (int side = -1; side <= 1; side += 2)
            {
                taken.Add(new Taken { side = 1, from = side * inside * 0.86f - 0.1f, to = side * inside * 0.86f + 0.1f, bottom = 0.3f, top = 4f });
                taken.Add(new Taken { side = 0, from = side * inside * 0.52f - 0.1f, to = side * inside * 0.52f + 0.1f, bottom = 0.3f, top = 4f });
            }
        }

        static float Clear(Layout l, int side, float x, float along, float z)
        {
            float low = l.floor;
            for (int i = 0; i < l.placed.Count; i++)
            {
                Rect p = l.placed[i];
                if (x < p.x0 - 0.2f || x > p.x1 + 0.2f || z < p.z0 - 0.2f || z > p.z1 + 0.2f) continue;
                low = Mathf.Max(low, l.floor + l.placedHeights[i] + 0.08f);
            }
            for (int i = 0; i < openings.Count; i++)
            {
                if (openings[i].side != side || along < openings[i].from - 0.24f || along > openings[i].to + 0.24f) continue;
                low = Mathf.Max(low, l.floor + openings[i].top + 0.16f);
            }
            return low;
        }

        static void Loft(ItemFrame f, float eave, float back, float inside, Swatch wood, int seed)
        {
            const float deep = 2.5f;
            float top = eave + 0.28f;
            float middle = back + deep * 0.5f;
            using (f.Sub(V(0f, top, middle)).Piece(Swatch.PlankLight))
            {
                for (int k = -1; k <= 1; k++) f.Block(V(k * inside * 0.66f, eave + 0.19f, middle), V(0.11f, 0.12f, deep), 0.014f, wood);
                int boards = Mathf.RoundToInt(deep / 0.25f);
                for (int i = 0; i < boards; i++) f.Block(V(0f, top - 0.02f, back + 0.02f + (i + 0.5f) * (deep - 0.02f) / boards), V(inside * 2f - 0.37f, 0.045f, deep / boards - 0.014f), 0.008f, i % 3 == 1 ? Swatch.LogLight : Swatch.PlankLight);
                f.Block(V(0f, eave + 0.2f, back + deep), V(inside * 2f - 0.3f, 0.17f, 0.05f), 0.012f, wood);
                for (int k = 0; k < 5; k++)
                {
                    float x = (k - 2) * (inside - 0.35f) * 0.5f;
                    f.Block(V(x, top + 0.42f, back + deep - 0.05f), V(0.08f, 0.88f, 0.08f), 0.012f, wood);
                }
                for (int k = 0; k < 2; k++) f.Block(V(0f, top + 0.44f + k * 0.4f, back + deep - 0.05f), V((inside - 0.31f) * 2f, 0.07f, 0.05f), 0.012f, k == 0 ? Swatch.WoodLight : wood);
            }
            for (int i = 0; i < 6; i++)
            {
                bool upper = i >= 4;
                float x = upper ? (i - 4.5f) * 1.3f - 0.9f : (i - 1.5f) * 1.22f;
                float turn = (PoiGoods.Pick(seed, i) - 0.5f) * 10f;
                PoiFurniture.Bale(f, V(x, top + (upper ? 0.48f : 0f), back + 0.62f + PoiGoods.Pick(seed, i + 9) * 0.24f), turn, seed + i * 7);
            }
            using (f.Sub(V(0f, top, back + 1.6f)).Piece(Swatch.Hay))
            {
                f.Staves(V(inside * 0.5f, top - 0.01f, back + 1.45f), PoiShapes.Yaw(PoiGoods.Pick(seed, 60) * 40f), 9, Swatch.Hay, Swatch.HayDark, stackalloc Spin[] { new Spin(0.78f, 0f, Swatch.HayDark), new Spin(0.7f, 0.12f, Swatch.Hay), new Spin(0.5f, 0.27f, Swatch.Hay), new Spin(0.24f, 0.4f, Swatch.DuneLight), new Spin(0f, 0.44f, Swatch.DuneLight) });
                for (int i = 0; i < 26; i++)
                {
                    float angle = i * 2.4f;
                    float ring = 0.5f + PoiGoods.Pick(seed, i + 30) * 0.55f;
                    PoiCrops.Straw(f, V(inside * 0.5f + Mathf.Cos(angle) * 0.8f * ring, top + 0.06f + (1f - ring) * 0.36f, back + 1.45f + Mathf.Sin(angle) * 0.62f * ring), V(Mathf.Cos(angle) * 0.13f, 0.05f, Mathf.Sin(angle) * 0.13f), 0.05f, i % 3 == 0 ? Swatch.DuneLight : i % 3 == 1 ? Swatch.Hay : Swatch.HayDark);
                }
            }
        }

        static void Hoist(ItemFrame f, float top, float low, float z)
        {
            using (f.Sub(V(0f, top, z)).Piece(Swatch.MetalDark))
            {
                f.Pipe(0.012f, 4, Swatch.MetalDark, false, stackalloc Vector3[] { V(0f, top + 0.05f, z), V(0f, top - 0.18f, z) });
                f.Lathe(V(-0.035f, top - 0.27f, z), PoiShapes.toRight, 10, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalPlateDark), new Spin(0.12f, 0f, Swatch.MetalPlateDark), new Spin(0.12f, 0.018f, Swatch.MetalPlateDark), new Spin(0.085f, 0.022f, Swatch.WoodLight), new Spin(0.085f, 0.048f, Swatch.WoodLight), new Spin(0.12f, 0.052f, Swatch.MetalPlateDark), new Spin(0.12f, 0.07f, Swatch.MetalPlateDark), new Spin(0f, 0.07f, Swatch.MetalDark) });
                f.Pipe(0.016f, 5, Swatch.Rope, false, stackalloc Vector3[] { V(0f, top - 0.27f, z - 0.09f), V(0f, low + 0.4f, z - 0.09f) });
                f.Pipe(0.016f, 5, Swatch.Rope, true, stackalloc Vector3[] { V(0f, top - 0.27f, z + 0.09f), V(0f, low + 0.16f, z + 0.09f) });
                f.Pipe(0.018f, 5, Swatch.MetalPlateDark, true, stackalloc Vector3[] { V(0f, low + 0.2f, z + 0.09f), V(0f, low + 0.08f, z + 0.09f), V(0f, low + 0.01f, z + 0.05f), V(0f, low + 0.02f, z - 0.02f), V(0f, low + 0.08f, z - 0.03f) });
                f.Lathe(V(0f, low + 0.18f, z + 0.09f), 6, stackalloc Spin[] { new Spin(0.03f, 0f, Swatch.Rope), new Spin(0.036f, 0.03f, Swatch.Rope), new Spin(0.02f, 0.08f, Swatch.Rope) });
            }
        }

        static void Litter(Layout l, int seed)
        {
            RoomPlan room = l.room;
            var f = new ItemFrame(l.b, V(0f, l.floor, 0f), 0f);
            using (f.Fine())
            {
                for (int i = 0; i < 90; i++)
                {
                    float x = Mathf.Lerp(room.x0 + 0.3f, room.x1 - 0.3f, PoiGoods.Pick(seed, i));
                    float z = Mathf.Lerp(room.z0 + 0.3f, room.z1 - 0.3f, PoiGoods.Pick(seed, i + 100));
                    float reach = i % 3 == 0 ? 0f : 0.35f;
                    x += (PoiGoods.Pick(seed, i / 3 + 300) - 0.5f) * reach;
                    z += (PoiGoods.Pick(seed, i / 3 + 400) - 0.5f) * reach;
                    var spot = new Rect(x - 0.2f, x + 0.2f, z - 0.2f, z + 0.2f);
                    bool busy = false;
                    for (int k = 0; k < l.swings.Count && !busy; k++) busy = spot.Overlaps(l.swings[k], 0f);
                    for (int k = 0; k < l.placed.Count && !busy; k++) busy = spot.Overlaps(l.placed[k], -0.1f);
                    if (!busy) f.Box(V(x, 0.012f, z), Quaternion.Euler(5f, PoiGoods.Pick(seed, i + 200) * 360f, 7f), V(0.16f + PoiGoods.Pick(seed, i + 500) * 0.12f, 0.007f, 0.011f), i % 3 == 0 ? Swatch.DuneLight : i % 3 == 1 ? Swatch.Hay : Swatch.HayDark);
                }
            }
        }

        static void Bunkhouse(Layout l)
        {
            for (int i = 0; i < l.placedHeights.Count; i++)
            {
                if (Mathf.Abs(l.placedHeights[i] - 1.6f) < 0.01f) return;
            }
            PoiBuild b = l.b;
            RoomPlan room = l.room;
            System.Random shared = b.random;
            b.random = new System.Random(PoiGoods.Seed(b, room.center));
            b.lootless = true;
            float slack = room.width - 0.6f - 1.02f;
            int bunks = Mathf.Clamp(Mathf.FloorToInt(slack / 2.05f) + 1, 1, 6);
            for (int i = 0; i < bunks; i++)
            {
                Spot spot = Against(room, 1, room.x0 + 0.3f + i * slack / Mathf.Max(1, bunks - 1), 1.02f, 2.6f, 0f);
                if (!Valid(l, spot, 1.58f, 2.6f, 0f, true)) continue;
                Commit(l, spot, 1.6f);
                var frame = new ItemFrame(b, Floor(l, spot.center), spot.yaw);
                PoiFurniture.BunkBed(b, frame.At(V(0f, 0f, -0.28f)), spot.yaw, i % 2 == 0 ? Swatch.ClothKhaki : Swatch.ClothOlive);
                PoiFurniture.Footlocker(b, frame.At(V(0f, 0f, 1.02f)), spot.yaw);
            }
            Swatch paint = b.biome == Biome.Desert ? Swatch.ClothKhaki : Swatch.ClothOlive;
            for (int i = 0; i < 3; i++) Stow(l, 2, room.z0 + 2.95f + i * 0.54f, V(0.5f, 1.9f, 0.5f), (s, y) => PoiFurniture.Locker(b, s, y, paint));
            Stow(l, 3, room.z0 + 3.0f, V(1.2f, 1.75f, 0.34f), (s, y) => PoiFurniture.WeaponRack(b, s, y));
            var table = new Rect(room.center.x - 0.9f, room.center.x + 0.9f, room.z1 - 2.75f, room.z1 - 1.05f);
            if (Valid(l, new Spot { rect = table, side = -1 }, 0.96f, 1.7f, 0f, true))
            {
                var spot = new Spot { rect = table, side = -1, center = V(room.center.x, 0f, (table.z0 + table.z1) * 0.5f) };
                Commit(l, spot, 0.96f);
                PoiFurniture.Table(b, Floor(l, spot.center), 0f, 1.7f, 0.8f, Swatch.WoodLight, 4);
            }
            b.lootless = false;
            b.random = shared;
        }

        static void Stow(Layout l, int side, float along, Vector3 size, System.Action<Vector3, float> build)
        {
            Spot spot = Against(l.room, side, along, size.x, size.z, 0f);
            if (!Valid(l, spot, size.y, size.z, 0f, true)) return;
            Commit(l, spot, size.y);
            build(Floor(l, spot.center), spot.yaw);
        }

        static void Commode(PoiBuild b, Vector3 foot, float yaw)
        {
            var f = new ItemFrame(b, foot, yaw);
            const Swatch steel = Swatch.MetalPlate;
            using (b.Group("Sanitario", PartRole.Furniture))
            {
                using (f.Piece(steel))
                {
                    f.Block(V(0f, 0.52f, 0.09f), V(0.4f, 1.02f, 0.18f), 0.02f, steel);
                    f.Loft(V(0f, 0f, 0.3f), Quaternion.identity, steel, steel, PoiShapes.capNone, stackalloc Hoop[] { new Hoop(0f, 0.13f, 0.14f, 0.05f, Swatch.MetalLight), new Hoop(0.16f, 0.12f, 0.13f, 0.05f, steel), new Hoop(0.36f, 0.185f, 0.21f, 0.08f, steel), new Hoop(0.4f, 0.2f, 0.225f, 0.09f, Swatch.RockLight), new Hoop(0.4f, 0.13f, 0.155f, 0.07f, Swatch.MetalLight), new Hoop(0.27f, 0.09f, 0.11f, 0.05f, Swatch.MetalPlateDark), new Hoop(0.27f, 0.01f, 0.01f, 0f, Swatch.WaterDeep) });
                    f.Loft(V(0f, 0.86f, 0.24f), Quaternion.identity, steel, steel, PoiShapes.capLow, stackalloc Hoop[] { new Hoop(0f, 0.12f, 0.1f, 0.04f, Swatch.MetalLight), new Hoop(0.14f, 0.19f, 0.15f, 0.06f, steel), new Hoop(0.17f, 0.2f, 0.16f, 0.06f, Swatch.RockLight), new Hoop(0.17f, 0.15f, 0.115f, 0.05f, Swatch.MetalLight), new Hoop(0.08f, 0.09f, 0.07f, 0.03f, Swatch.MetalPlateDark), new Hoop(0.08f, 0.01f, 0.01f, 0f, Swatch.Black) });
                    f.Pipe(0.014f, 6, Swatch.RockLight, true, stackalloc Vector3[] { V(0f, 1.02f, 0.11f), V(0f, 1.15f, 0.12f), V(0f, 1.17f, 0.18f), V(0f, 1.12f, 0.23f) });
                    for (int side = -1; side <= 1; side += 2) f.Lathe(V(side * 0.1f, 1.03f, 0.12f), 6, stackalloc Spin[] { new Spin(0.022f, 0f, Swatch.MetalLight), new Spin(0.016f, 0.03f, Swatch.RockLight), new Spin(0.024f, 0.036f, side < 0 ? Swatch.ClothRed : Swatch.ClothBlue), new Spin(0f, 0.05f, Swatch.RockLight) });
                    f.Lathe(V(0.13f, 0.62f, 0.18f), PoiShapes.toFront, 8, stackalloc Spin[] { new Spin(0.03f, 0f, Swatch.MetalLight), new Spin(0.026f, 0.014f, Swatch.RockLight), new Spin(0f, 0.018f, Swatch.RockLight) });
                }
                f.Solid(V(0f, 0.5f, 0.25f), V(0.4f, 1.0f, 0.5f));
            }
        }

        static void NaveDress(Layout l)
        {
            PoiBuild b = l.b;
            RoomPlan room = l.room;
            GatherOpenings(l);
            taken.Clear();
            taken.Add(new Taken { side = 1, from = room.x0, to = room.x1, bottom = 0f, top = 0.4f });
            for (int side = 2; side <= 3; side++) taken.Add(new Taken { side = side, from = room.z0, to = room.z0 + 2.56f, bottom = 0f, top = 0.4f });
            float eave = l.plan.eaveY;
            using (b.Role(PartRole.Decor))
            {
                Skirting(l);
                float low = l.floor + Mathf.Clamp(eave - l.floor - 1.1f, 2.7f, 3.4f);
                int lamps = Mathf.Max(1, Mathf.RoundToInt((room.depth - 4f) / 4.2f));
                for (int i = 0; i < lamps; i++) Chandelier(new ItemFrame(b, V(0f, low, room.z0 + 4.4f + (i + 0.5f - lamps * 0.5f) * 4.2f + (room.depth - 4.4f) * 0.5f), 0f), Ceiling(l, V(0f, 0f, 0f)) - low - (l.plan.flat ? 0f : 0.2f));
                int seed = PoiGoods.Seed(b, V(room.x0, l.floor, room.z0));
                for (int side = 2; side <= 3; side++)
                {
                    Spans(l, side, 1.35f, 2.05f, 0.1f);
                    int count = spans.Count;
                    for (int i = 0; i < count; i++)
                    {
                        Vector2 span = spans[i];
                        if (span.y - span.x < 0.6f || span.x < room.z0 + 2.4f) continue;
                        Station(WallFrame(l, side, (span.x + span.y) * 0.5f), seed + i + side * 10);
                    }
                }
            }
        }

        static void Chandelier(ItemFrame f, float cord)
        {
            const float reach = 0.52f;
            using (f.Round(Swatch.MetalDark))
            {
                f.Pipe(0.014f, 4, Swatch.MetalDark, false, stackalloc Vector3[] { V(0f, 0.5f, 0f), V(0f, cord, 0f) });
                f.Lathe(V(0f, 0.42f, 0f), 8, stackalloc Spin[] { new Spin(0f, -0.08f, Swatch.Brass), new Spin(0.04f, -0.03f, Swatch.Brass), new Spin(0.07f, 0.02f, Swatch.BrassDark), new Spin(0.03f, 0.08f, Swatch.Brass), new Spin(0.02f, 0.14f, Swatch.MetalDark) });
                f.Lathe(V(0f, 0f, 0f), 16, stackalloc Spin[] { new Spin(reach - 0.05f, 0f, Swatch.WoodDark), new Spin(reach, 0f, Swatch.RootDark), new Spin(reach + 0.012f, 0.02f, Swatch.MetalDark), new Spin(reach + 0.012f, 0.06f, Swatch.MetalDark), new Spin(reach, 0.08f, Swatch.WoodDark), new Spin(reach - 0.05f, 0.08f, Swatch.WoodLight), new Spin(reach - 0.05f, 0f, Swatch.RootDark) });
                for (int i = 0; i < 4; i++)
                {
                    Quaternion turn = PoiShapes.Yaw(i * 90f + 22.5f);
                    f.Pipe(0.01f, 4, Swatch.MetalDark, false, stackalloc Vector3[] { turn * V(0f, 0.08f, reach - 0.025f), V(0f, 0.44f, 0f) });
                }
                for (int i = 0; i < 8; i++)
                {
                    Vector3 spot = PoiShapes.Yaw(i * 45f) * V(0f, 0.08f, reach - 0.02f);
                    f.Lathe(spot, 7, stackalloc Spin[] { new Spin(0.045f, 0f, Swatch.BrassDark), new Spin(0.05f, 0.016f, Swatch.Brass), new Spin(0.024f, 0.018f, Swatch.Brass), new Spin(0.022f, 0.15f, Swatch.White), new Spin(0.016f, 0.155f, Swatch.PlasterCream), new Spin(0f, 0.15f, Swatch.PlasterCream) });
                    f.Lathe(spot + V(0f, 0.15f, 0f), 5, stackalloc Spin[] { new Spin(0f, 0f, Swatch.Fire), new Spin(0.016f, 0.02f, Swatch.Fire), new Spin(0.011f, 0.045f, Swatch.Flash), new Spin(0f, 0.075f, Swatch.Flash) });
                }
            }
        }

        static void Station(ItemFrame f, int seed)
        {
            using (f.Sub(V(0f, 1.7f, 0.02f)).Piece(Swatch.WoodDark))
            {
                f.Shape(V(0f, 1.7f, 0.02f), Quaternion.identity, 0.036f, 0.01f, Swatch.WoodDark, stackalloc Vector2[] { new Vector2(-0.19f, -0.27f), new Vector2(0.19f, -0.27f), new Vector2(0.19f, 0.16f), new Vector2(0.11f, 0.28f), new Vector2(0f, 0.33f), new Vector2(-0.11f, 0.28f), new Vector2(-0.19f, 0.16f) });
                f.Shape(V(0f, 1.7f, 0.042f), Quaternion.identity, 0.01f, 0f, Swatch.PlasterCream, stackalloc Vector2[] { new Vector2(-0.15f, -0.17f), new Vector2(0.15f, -0.17f), new Vector2(0.15f, 0.14f), new Vector2(0.08f, 0.24f), new Vector2(0f, 0.28f), new Vector2(-0.08f, 0.24f), new Vector2(-0.15f, 0.14f) });
                Swatch robe = PoiGoods.Choose(seed, 2, Swatch.ClothRed, Swatch.ClothBlue, Swatch.LichPurple);
                float lean = (PoiGoods.Pick(seed, 3) - 0.5f) * 0.08f;
                f.Box(V(0.03f, 1.76f, 0.053f), PoiShapes.Roll(18f), V(0.032f, 0.36f, 0.012f), Swatch.WoodLight);
                f.Box(V(0.05f, 1.83f, 0.055f), PoiShapes.Roll(18f), V(0.2f, 0.032f, 0.012f), Swatch.WoodLight);
                f.Shape(V(lean - 0.02f, 1.64f, 0.058f), Quaternion.identity, 0.016f, 0f, robe, stackalloc Vector2[] { new Vector2(-0.07f, -0.1f), new Vector2(0.06f, -0.1f), new Vector2(0.03f, 0.09f), new Vector2(-0.035f, 0.09f) });
                f.Ball(V(lean - 0.02f, 1.755f, 0.06f), V(0.028f, 0.032f, 0.014f), 0, Swatch.PlasterPeach);
                f.Block(V(0f, 1.48f, 0.042f), V(0.13f, 0.05f, 0.012f), 0.004f, Swatch.Brass);
            }
        }
    }
}
