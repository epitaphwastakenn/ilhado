using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class PoiInteriors
    {
        enum Hanging : byte
        {
            Clock,
            Notice,
            Map,
            Hooks,
            Poster,
            Utensils,
            Shelf,
            Extinguisher,
            Darts,
            Tack,
            Kitbags,
            Mirror,
            FirstAid,
            Banner,
            Menu,
            Trophy,
            Coils,
            Sconce
        }

        struct Opening
        {
            public int side;
            public float from;
            public float to;
            public float bottom;
            public float top;
            public bool door;
        }

        struct Taken
        {
            public int side;
            public float from;
            public float to;
            public float bottom;
            public float top;
        }

        static readonly List<Opening> openings = new List<Opening>();
        static readonly List<Taken> taken = new List<Taken>();
        static readonly List<Vector2> spans = new List<Vector2>();
        static readonly int[] hung = new int[System.Enum.GetValues(typeof(Hanging)).Length];

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static ShelfTheme ThemeOf(Layout l, BuildingSpec spec)
        {
            PoiBuild b = l.b;
            LootTag tag = PoiLoot.TagFor(b, l.room.kind, spec, b.site != null ? b.site.info.kind : PoiKind.Village);
            switch (tag)
            {
                case LootTag.Clothing: return ShelfTheme.Clothing;
                case LootTag.Tools:
                case LootTag.Garage: return ShelfTheme.Tools;
                case LootTag.Pharmacy: return ShelfTheme.Pharmacy;
                case LootTag.Kitchen: return ShelfTheme.Pantry;
                case LootTag.Market: return l.room.kind == RoomKind.Storage ? ShelfTheme.Storage : ShelfTheme.Market;
                default: return ShelfTheme.Storage;
            }
        }

        static void Dress(Layout l, BuildingSpec spec)
        {
            PoiBuild b = l.b;
            RoomPlan room = l.room;
            int seed = PoiGoods.Seed(b, new Vector3(room.center.x, l.floor, room.center.z)) + (int)room.kind * 131;
            GatherOpenings(l);
            taken.Clear();
            taken.AddRange(l.frames);
            using (b.Role(PartRole.Decor))
            {
                Skirting(l);
                bool home = room.kind == RoomKind.Living || room.kind == RoomKind.Bedroom || room.kind == RoomKind.Kitchen || room.kind == RoomKind.Studio;
                if (home && !spec.military) Curtains(l, seed);
                Pendants(l, seed);
                if (spec.kind == BuildingKind.Barn) ReservePosts(l);
                Hanging[] program = Hangings(room.kind, spec, seed);
                if (program == null) return;
                float perimeter = (room.width + room.depth) * 2f;
                int wanted = Mathf.Clamp(Mathf.RoundToInt(perimeter / (room.kind == RoomKind.Barracks || room.kind == RoomKind.Barn ? 2.6f : 3.4f)), 1, 12);
                int placed = 0;
                System.Array.Clear(hung, 0, hung.Length);
                for (int i = 0; i < wanted * 2 && placed < wanted; i++)
                {
                    Hanging kind = program[i % program.Length];
                    if (hung[(int)kind] >= Limit(kind) || !Hang(l, kind, spec, seed + i * 37)) continue;
                    hung[(int)kind]++;
                    placed++;
                }
            }
        }

        static int Limit(Hanging kind)
        {
            switch (kind)
            {
                case Hanging.Clock:
                case Hanging.Map:
                case Hanging.Darts:
                case Hanging.Mirror:
                case Hanging.Menu:
                case Hanging.FirstAid: return 1;
                case Hanging.Notice:
                case Hanging.Banner:
                case Hanging.Extinguisher:
                case Hanging.Utensils: return 2;
                default: return 12;
            }
        }

        static Hanging[] Hangings(RoomKind kind, BuildingSpec spec, int seed)
        {
            bool odd = (seed & 1) == 1;
            switch (kind)
            {
                case RoomKind.Studio: return new[] { Hanging.Hooks, Hanging.Shelf, Hanging.Trophy, Hanging.Utensils };
                case RoomKind.Living: return new[] { Hanging.Clock, Hanging.Shelf, Hanging.Sconce, odd ? Hanging.Mirror : Hanging.Trophy };
                case RoomKind.Kitchen: return new[] { Hanging.Utensils, Hanging.Clock, Hanging.Shelf };
                case RoomKind.Bedroom: return new[] { Hanging.Mirror, Hanging.Hooks, Hanging.Shelf };
                case RoomKind.Shop: return new[] { Hanging.Poster, Hanging.Poster, Hanging.Clock, Hanging.Extinguisher };
                case RoomKind.Storage: return new[] { Hanging.Extinguisher, Hanging.Notice, Hanging.Coils };
                case RoomKind.Bar: return new[] { Hanging.Menu, Hanging.Darts, Hanging.Sconce, Hanging.Trophy, Hanging.Sconce };
                case RoomKind.Office: return new[] { Hanging.Notice, Hanging.Clock, Hanging.Map, Hanging.Poster, Hanging.Extinguisher };
                case RoomKind.Ward: return new[] { Hanging.Poster, Hanging.FirstAid, Hanging.Clock, Hanging.Extinguisher };
                case RoomKind.Barracks: return new[] { Hanging.Kitbags, Hanging.Banner, Hanging.Kitbags, Hanging.Map, Hanging.Notice, Hanging.Kitbags, Hanging.Darts, Hanging.Extinguisher };
                case RoomKind.Command: return new[] { Hanging.Map, Hanging.Banner, Hanging.Notice, Hanging.Clock, Hanging.Extinguisher };
                case RoomKind.Barn: return new[] { Hanging.Tack, Hanging.Coils, Hanging.Hooks, Hanging.Tack, Hanging.Sconce };
                case RoomKind.Warehouse: return new[] { Hanging.Extinguisher, Hanging.Notice, Hanging.Coils, Hanging.Clock };
                case RoomKind.Hut: return new[] { Hanging.Trophy, Hanging.Coils, Hanging.Hooks };
                case RoomKind.Shed: return new[] { Hanging.Coils, Hanging.Tack };
                case RoomKind.Cells: return new[] { Hanging.Notice, Hanging.Clock, Hanging.Extinguisher };
                case RoomKind.Lobby: return new[] { Hanging.Notice, Hanging.Clock, Hanging.Poster, Hanging.Map, Hanging.Poster };
                case RoomKind.Lockers: return new[] { Hanging.Kitbags, Hanging.Clock, Hanging.Notice, Hanging.Kitbags };
                case RoomKind.Armory: return new[] { Hanging.Notice, Hanging.Extinguisher, Hanging.Kitbags };
                case RoomKind.Corridor: return new[] { Hanging.Poster, Hanging.Notice, Hanging.Extinguisher, Hanging.Poster, Hanging.Clock };
                case RoomKind.Garage: return new[] { Hanging.Coils, Hanging.Extinguisher, Hanging.Notice, Hanging.Coils };
                default: return null;
            }
        }

        static void GatherOpenings(Layout l)
        {
            openings.Clear();
            for (int side = 0; side < 4; side++)
            {
                if (Touches(l.plan, l.room, side))
                {
                    List<WallHole> holes = l.plan.Side(side);
                    for (int i = 0; i < holes.Count; i++) AddOpening(l, side, holes[i], 0f);
                }
                for (int p = 0; p < l.plan.partitions.Count; p++)
                {
                    PartitionPlan partition = l.plan.partitions[p];
                    if (!Borders(l.room, partition, side)) continue;
                    for (int i = 0; i < partition.holes.Count; i++) AddOpening(l, side, partition.holes[i], 0f);
                }
            }
        }

        static void AddOpening(Layout l, int side, WallHole hole, float lift)
        {
            float bottom = hole.bottom + lift;
            float top = hole.top + lift;
            if (top > l.floor + 0.5f && bottom > l.floor - 0.4f && hole.bottom >= l.floor - 0.2f)
            {
                bottom -= l.floor;
                top -= l.floor;
            }
            openings.Add(new Opening { side = side, from = hole.center - hole.width * 0.5f, to = hole.center + hole.width * 0.5f, bottom = hole.isDoor ? 0f : bottom, top = hole.isDoor ? Mathf.Max(2.2f, top) : top, door = hole.isDoor });
        }

        static void Cut(float from, float to)
        {
            for (int i = spans.Count - 1; i >= 0; i--)
            {
                Vector2 span = spans[i];
                if (to <= span.x || from >= span.y) continue;
                spans.RemoveAt(i);
                if (from - span.x > 0.05f) spans.Add(new Vector2(span.x, from));
                if (span.y - to > 0.05f) spans.Add(new Vector2(to, span.y));
            }
        }

        static void Spans(Layout l, int side, float bottom, float top, float reach)
        {
            RoomPlan room = l.room;
            spans.Clear();
            float min = side <= 1 ? room.x0 : room.z0;
            float max = side <= 1 ? room.x1 : room.z1;
            spans.Add(new Vector2(min + 0.09f, max - 0.09f));
            for (int i = 0; i < openings.Count; i++)
            {
                Opening opening = openings[i];
                if (opening.side != side || opening.top + 0.24f < bottom || opening.bottom - 0.24f > top) continue;
                Cut(opening.from - 0.17f, opening.to + 0.17f);
            }
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (l.placedHeights[i] < 0.05f || l.placedHeights[i] + 0.38f < bottom) continue;
                Rect p = l.placed[i];
                float away = side == 0 ? room.z1 - p.z1 : side == 1 ? p.z0 - room.z0 : side == 2 ? p.x0 - room.x0 : room.x1 - p.x1;
                if (away > reach) continue;
                Cut((side <= 1 ? p.x0 : p.z0) - 0.03f, (side <= 1 ? p.x1 : p.z1) + 0.03f);
            }
            for (int i = 0; i < l.swings.Count && bottom > 0.3f && bottom < 2.2f; i++)
            {
                Rect p = l.swings[i];
                float away = side == 0 ? room.z1 - p.z1 : side == 1 ? p.z0 - room.z0 : side == 2 ? p.x0 - room.x0 : room.x1 - p.x1;
                if (away < 0.24f) Cut((side <= 1 ? p.x0 : p.z0) - 0.03f, (side <= 1 ? p.x1 : p.z1) + 0.03f);
            }
            for (int i = 0; i < taken.Count; i++)
            {
                Taken used = taken[i];
                if (used.side != side || used.top < bottom || used.bottom > top) continue;
                Cut(used.from - 0.08f, used.to + 0.08f);
            }
        }

        static ItemFrame WallFrame(Layout l, int side, float along)
        {
            RoomPlan room = l.room;
            Vector3 foot = side == 0 ? V(along, l.floor, room.z1) : side == 1 ? V(along, l.floor, room.z0) : side == 2 ? V(room.x0, l.floor, along) : V(room.x1, l.floor, along);
            return new ItemFrame(l.b, foot, Yaw(side));
        }

        static void Skirting(Layout l)
        {
            RoomKind kind = l.room.kind;
            bool rough = kind == RoomKind.Barn || kind == RoomKind.Shed || kind == RoomKind.Hut;
            bool service = kind == RoomKind.Barracks || kind == RoomKind.Command || kind == RoomKind.Warehouse || kind == RoomKind.Cells || kind == RoomKind.Storage || kind == RoomKind.Armory || kind == RoomKind.Garage || kind == RoomKind.Lockers || kind == RoomKind.Corridor;
            Swatch inner = l.style.inner;
            bool wooden = inner == Swatch.LogLight || inner == Swatch.PlankLight;
            Swatch board = rough || wooden ? Swatch.WoodDark : service ? Swatch.MetalPlateDark : inner == Swatch.White || inner == Swatch.PlasterWhite ? Swatch.WoodDark : Swatch.White;
            float height = service ? 0.13f : 0.1f;
            for (int side = 0; side < 4; side++)
            {
                Spans(l, side, 0f, height, 0.05f);
                for (int i = 0; i < spans.Count; i++)
                {
                    float length = spans[i].y - spans[i].x;
                    if (length < 0.12f) continue;
                    ItemFrame f = WallFrame(l, side, (spans[i].x + spans[i].y) * 0.5f);
                    f.Faces(V(0f, height * 0.5f, 0.017f), V(length, height, 0.034f), board, PoiBuild.faceFront | PoiBuild.faceTop | PoiBuild.faceLeft | PoiBuild.faceRight);
                }
            }
        }

        static void Curtains(Layout l, int seed)
        {
            Swatch cloth = PoiGoods.Choose(seed, 3, Swatch.ClothRed, Swatch.ClothBlue, Swatch.PaintGreen, Swatch.PlasterCream, Swatch.ClothYellow, Swatch.ClothNavy);
            Swatch shade = PoiTones.Dark(cloth);
            for (int i = 0; i < openings.Count; i++)
            {
                Opening window = openings[i];
                if (window.door || window.to - window.from < 0.5f || window.bottom > 1.5f || window.top > 2.7f) continue;
                float from = window.from - 0.24f;
                float to = window.to + 0.24f;
                float min = window.side <= 1 ? l.room.x0 : l.room.z0;
                float max = window.side <= 1 ? l.room.x1 : l.room.z1;
                if (from < min + 0.04f || to > max - 0.04f || !Vacant(l, window.side, from, to, window.bottom - 0.1f) || Used(window.side, from, to, window.bottom, window.top + 0.2f)) continue;
                ItemFrame f = WallFrame(l, window.side, (from + to) * 0.5f);
                float half = (to - from) * 0.5f;
                using (f.Piece(cloth))
                {
                    f.Pipe(0.016f, 6, Swatch.WoodDark, true, stackalloc Vector3[] { V(-half, window.top + 0.13f, 0.09f), V(half, window.top + 0.13f, 0.09f) });
                    for (int side = -1; side <= 1; side += 2)
                    {
                        f.Ball(V(side * half, window.top + 0.13f, 0.09f), Vector3.one * 0.03f, 0, Swatch.Brass);
                        f.Box(V(side * (half - 0.06f), window.top + 0.13f, 0.045f), V(0.025f, 0.05f, 0.09f), Swatch.Brass);
                        float inner = side * (half - 0.27f);
                        float outer = side * (half - 0.02f);
                        f.Drape(V(Mathf.Min(inner, outer), window.top + 0.12f, 0.09f), V(Mathf.Max(inner, outer), window.top + 0.12f, 0.09f), window.top - window.bottom + 0.24f, 3, 0.035f, 0f, cloth, shade);
                        f.Block(V((inner + outer) * 0.5f, window.bottom + 0.34f, 0.1f), V(0.27f, 0.045f, 0.09f), 0.01f, Swatch.Brass);
                    }
                }
                taken.Add(new Taken { side = window.side, from = from, to = to, bottom = window.bottom - 0.2f, top = window.top + 0.3f });
            }
        }

        static bool Used(int side, float from, float to, float bottom, float top)
        {
            for (int i = 0; i < taken.Count; i++)
            {
                if (taken[i].side == side && taken[i].to > from && taken[i].from < to && taken[i].top > bottom && taken[i].bottom < top) return true;
            }
            return false;
        }

        static bool Vacant(Layout l, int side, float from, float to, float bottom)
        {
            RoomPlan room = l.room;
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (l.placedHeights[i] < bottom) continue;
                Rect p = l.placed[i];
                float away = side == 0 ? room.z1 - p.z1 : side == 1 ? p.z0 - room.z0 : side == 2 ? p.x0 - room.x0 : room.x1 - p.x1;
                if (away > 0.2f) continue;
                if ((side <= 1 ? p.x1 : p.z1) > from - 0.04f && (side <= 1 ? p.x0 : p.z0) < to + 0.04f) return false;
            }
            for (int i = 0; i < openings.Count; i++)
            {
                if (openings[i].side == side && openings[i].door && openings[i].to + 0.1f > from && openings[i].from - 0.1f < to) return false;
            }
            return true;
        }

        static void Pendants(Layout l, int seed)
        {
            RoomPlan room = l.room;
            if (room.kind == RoomKind.Vestibule || room.kind == RoomKind.Nave) return;
            bool big = room.width > 7f || room.depth > 7f;
            bool alongX = room.width >= room.depth;
            int count = big ? 2 : 1;
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0f : (i - 0.5f) * 0.5f;
                Vector3 spot = room.center + (alongX ? V(room.width * t, 0f, 0f) : V(0f, 0f, room.depth * t));
                float top = Ceiling(l, spot);
                if (top - l.floor < 2.45f) continue;
                float lamp = Mathf.Min(top - 0.3f, l.floor + (room.kind == RoomKind.Barn || room.kind == RoomKind.Warehouse ? 3f : 2.5f));
                var f = new ItemFrame(l.b, V(spot.x, lamp, spot.z), 0f);
                Pendant(f, top - lamp + 0.12f, room.kind, PoiGoods.Choose(seed, 9, Swatch.PaintGreen, Swatch.ClothRed, Swatch.ClothNavy, Swatch.PlasterCream, Swatch.BrassDark));
            }
        }

        static float Ceiling(Layout l, Vector3 spot)
        {
            BuildingPlan plan = l.plan;
            if (plan.flat || plan.roof.slope <= 0.01f) return plan.eaveY;
            return Underside(plan, plan.ridgeAlongZ ? spot.x : spot.z);
        }

        static void Pendant(ItemFrame f, float cord, RoomKind kind, Swatch shade)
        {
            bool plain = kind == RoomKind.Barracks || kind == RoomKind.Command || kind == RoomKind.Warehouse || kind == RoomKind.Storage || kind == RoomKind.Cells || kind == RoomKind.Ward || kind == RoomKind.Office || kind == RoomKind.Shop || kind >= RoomKind.Lobby;
            Swatch paint = plain ? Swatch.PaintGreen : kind == RoomKind.Barn || kind == RoomKind.Shed || kind == RoomKind.Hut ? Swatch.MetalDark : shade;
            using (f.Round(paint))
            {
                f.Pipe(0.009f, 4, Swatch.ClothBlack, false, stackalloc Vector3[] { V(0f, 0.12f, 0f), V(0f, cord, 0f) });
                if (paint == Swatch.MetalDark)
                {
                    f.Lathe(V(0f, -0.2f, 0f), 8, stackalloc Spin[] { new Spin(0f, 0f, Swatch.MetalDark), new Spin(0.09f, 0f, Swatch.MetalDark), new Spin(0.1f, 0.03f, Swatch.MetalPlateDark), new Spin(0.075f, 0.04f, Swatch.Flash), new Spin(0.085f, 0.18f, Swatch.PlasterCream), new Spin(0.12f, 0.19f, Swatch.MetalDark), new Spin(0.03f, 0.28f, Swatch.MetalPlateDark), new Spin(0.02f, 0.34f, Swatch.MetalDark) });
                    for (int i = 0; i < 4; i++) f.Box(PoiShapes.Yaw(i * 90f) * V(0f, -0.09f, 0.094f), PoiShapes.Yaw(i * 90f), V(0.014f, 0.16f, 0.014f), Swatch.MetalDark);
                    return;
                }
                f.Lathe(Vector3.zero, 12, stackalloc Spin[] { new Spin(0f, 0.045f, Swatch.White), new Spin(0.055f, 0.01f, Swatch.Flash), new Spin(0.06f, 0.05f, Swatch.PlasterCream), new Spin(0.23f, 0.004f, Swatch.PlasterCream), new Spin(0.25f, 0f, PoiTones.Dark(paint)), new Spin(0.25f, 0.014f, PoiTones.Light(paint)), new Spin(0.15f, 0.09f, paint), new Spin(0.06f, 0.12f, paint), new Spin(0.04f, 0.17f, Swatch.MetalDark), new Spin(0.02f, 0.18f, Swatch.MetalDark) });
            }
        }

        static Vector3 SizeOf(Hanging kind)
        {
            switch (kind)
            {
                case Hanging.Clock: return V(0.4f, 1.78f, 2.18f);
                case Hanging.Notice: return V(1.0f, 1.25f, 1.98f);
                case Hanging.Map: return V(1.3f, 1.15f, 2.05f);
                case Hanging.Hooks: return V(1.1f, 1.0f, 1.9f);
                case Hanging.Poster: return V(0.6f, 1.2f, 2.0f);
                case Hanging.Utensils: return V(0.9f, 1.25f, 1.85f);
                case Hanging.Shelf: return V(0.9f, 1.3f, 1.85f);
                case Hanging.Extinguisher: return V(0.36f, 0.6f, 1.55f);
                case Hanging.Darts: return V(0.64f, 1.35f, 2.0f);
                case Hanging.Tack: return V(1.2f, 0.85f, 1.95f);
                case Hanging.Kitbags: return V(1.7f, 0f, 1.95f);
                case Hanging.Mirror: return V(0.6f, 0.9f, 1.95f);
                case Hanging.FirstAid: return V(0.5f, 1.3f, 1.8f);
                case Hanging.Banner: return V(1.0f, 0.75f, 2.2f);
                case Hanging.Menu: return V(0.9f, 1.2f, 1.95f);
                case Hanging.Trophy: return V(0.9f, 1.45f, 2.05f);
                case Hanging.Coils: return V(1.0f, 1.05f, 1.95f);
                default: return V(0.34f, 1.6f, 2.15f);
            }
        }

        static bool Hang(Layout l, Hanging kind, BuildingSpec spec, int seed)
        {
            Vector3 size = SizeOf(kind);
            if (l.plan.eaveY - l.floor < size.z + 0.06f) return false;
            int first = Mathf.FloorToInt(PoiGoods.Pick(seed, 1) * 4f);
            for (int k = 0; k < 4; k++)
            {
                int side = (first + k) % 4;
                Spans(l, side, size.y, size.z, 0.32f);
                int best = -1;
                for (int i = 0; i < spans.Count; i++)
                {
                    if (spans[i].y - spans[i].x < size.x + 0.08f) continue;
                    if (best < 0 || spans[i].y - spans[i].x > spans[best].y - spans[best].x) best = i;
                }
                if (best < 0) continue;
                Vector2 span = spans[best];
                float slack = span.y - span.x - size.x;
                float at = span.x + size.x * 0.5f + (slack < 0.7f ? slack * 0.5f : 0.15f + PoiGoods.Pick(seed, 2) * (slack - 0.3f));
                taken.Add(new Taken { side = side, from = at - size.x * 0.5f, to = at + size.x * 0.5f, bottom = size.y, top = size.z });
                PoiHangings.Build(WallFrame(l, side, at), (int)kind, l.room.kind, ThemeOf(l, spec), seed);
                return true;
            }
            return false;
        }
    }
}
