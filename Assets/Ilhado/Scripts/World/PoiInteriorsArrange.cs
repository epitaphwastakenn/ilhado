using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class PoiInteriors
    {
        const float sideGap = 0.045f;
        const float frontRoom = 0.55f;
        const float dropped = 9999f;
        const int tightPocket = 4;
        const int loosePocket = 10;

        sealed class Pending
        {
            public Item item;
            public Spot spot;
            public int index;
            public int tops;
            public float width;
            public float depth;
            public float height;
            public double[] draws;
            public Action<Vector3, float> build;
            public float gap => item == Item.Plant || item == Item.Lamp ? 0.04f : 0f;
        }

        struct Stand
        {
            public Vector3 at;
            public float yaw;
            public Swatch wood;
            public int index;
        }

        struct BedPlace
        {
            public int index;
            public Rect body;
        }

        sealed class Tape : System.Random
        {
            public double[] draws;
            int at;

            protected override double Sample() => at < draws.Length ? draws[at++] : 0.5;

            public override double NextDouble() => Sample();

            public override int Next() => (int)(Sample() * int.MaxValue);

            public override int Next(int max) => (int)(Sample() * max);

            public override int Next(int min, int max) => min + (int)(Sample() * (max - min));
        }

        static readonly List<Pending> pending = new List<Pending>();
        static readonly List<Stand> stands = new List<Stand>();
        static readonly List<BedPlace> beds = new List<BedPlace>();
        static readonly List<Rect> hidden = new List<Rect>();
        static bool loose;
        static bool careless;
        static int pocket = tightPocket;
        static float fitted;

        sealed class Recorder : System.Random
        {
            public System.Random source;
            public readonly List<double> draws = new List<double>();

            protected override double Sample()
            {
                double value = source.NextDouble();
                draws.Add(value);
                return value;
            }

            public override double NextDouble() => Sample();

            public override int Next() => (int)(Sample() * int.MaxValue);

            public override int Next(int max) => (int)(Sample() * max);

            public override int Next(int min, int max) => min + (int)(Sample() * (max - min));
        }

        static void WallRolled(Layout l, Item item, Vector3 size, Action roll, Action<Vector3, float> build)
        {
            if (!FindWall(l, size.x, size.z, size.y, 0f, Mode.Wall, -1, out Spot spot)) return;
            Later(l, item, spot, size, 0, build);
            System.Random shared = l.b.random;
            var recorder = new Recorder { source = shared };
            l.b.random = recorder;
            roll();
            l.b.random = shared;
            pending[pending.Count - 1].draws = recorder.draws.ToArray();
        }

        static void Later(Layout l, Item item, Spot spot, Vector3 size, int draws, Action<Vector3, float> build)
        {
            Commit(l, spot, size.y);
            var tape = new double[draws];
            for (int i = 0; i < draws; i++) tape[i] = l.b.random.NextDouble();
            pending.Add(new Pending { item = item, spot = spot, index = l.placed.Count - 1, tops = Tops(l), width = size.x, depth = size.z, height = size.y, draws = tape, build = build });
        }

        static void WallLater(Layout l, Item item, Vector3 size, int draws, Mode mode, Action<Vector3, float> build)
        {
            if (FindWall(l, size.x, size.z, size.y, 0f, mode, -1, out Spot spot)) Later(l, item, spot, size, draws, build);
        }

        static int Tops(Layout l) => l.b.owner != null ? l.b.owner.lootTops.Count : 0;

        static Pending Waiting(Item item)
        {
            for (int i = 0; i < pending.Count; i++)
            {
                if (pending[i].item == item) return pending[i];
            }
            return null;
        }

        static void Arrange(Layout l)
        {
            if (pending.Count > 0) Settling(l);
            for (int i = 0; i < stands.Count; i++) PoiFurniture.Nightstand(l.b, stands[i].at, stands[i].yaw, stands[i].wood);
            stands.Clear();
        }

        static Rect Narrow(Spot spot, float width)
        {
            float half = width * 0.5f;
            return spot.side <= 1 ? new Rect(spot.center.x - half, spot.center.x + half, spot.rect.z0, spot.rect.z1) : new Rect(spot.rect.x0, spot.rect.x1, spot.center.z - half, spot.center.z + half);
        }

        static void SplitBeds(Layout l)
        {
            for (int i = 0; i < beds.Count; i++) Reserve(l, beds[i].body, 0.88f);
            for (int i = 0; i < stands.Count; i++)
            {
                Stand stand = stands[i];
                bool turned = Mathf.Abs(Mathf.Sin(stand.yaw * Mathf.Deg2Rad)) > 0.5f;
                float x = turned ? 0.2f : 0.22f;
                float z = turned ? 0.22f : 0.2f;
                stand.index = l.placed.Count;
                stands[i] = stand;
                Reserve(l, new Rect(stand.at.x - x, stand.at.x + x, stand.at.z - z, stand.at.z + z), 0.56f);
            }
            l.baseReady = false;
        }

        static void Reserve(Layout l, Rect rect, float height)
        {
            l.placed.Add(rect);
            l.placedSides.Add(-1);
            l.placedHeights.Add(height);
        }

        static void JoinBeds(Layout l)
        {
            int kept = stands.Count;
            for (int i = stands.Count - 1; i >= 0; i--)
            {
                if (!InTheWay(l, l.placed[stands[i].index], stands[i].index)) continue;
                l.placed[stands[i].index] = new Rect(dropped, dropped, dropped, dropped);
                stands.RemoveAt(i);
            }
            for (int i = 0; i < beds.Count && stands.Count < kept; i++) l.placedHeights[beds[i].index] = 0.1f;
        }

        static bool Whole(int index)
        {
            for (int i = 0; i < beds.Count; i++)
            {
                if (beds[i].index == index) return true;
            }
            return false;
        }

        static void Settling(Layout l)
        {
            hidden.Clear();
            for (int i = 0; i < l.placed.Count; i++)
            {
                hidden.Add(l.placed[i]);
                if (l.placedHeights[i] < 0.05f) l.placed[i] = new Rect(dropped, dropped, dropped, dropped);
            }
            SplitBeds(l);
            ArrangeKitchen(l);
            ArrangeLiving(l);
            for (int pass = 0; pass < 3 && Loosen(l); pass++) { }
            for (int i = 0; i < pending.Count; i++)
            {
                Pending item = pending[i];
                if (item.spot.side < 0 || !Tight(l, item)) continue;
                Spot was = item.spot;
                Reshuffle(l, 2, 3, () => Refit(l, item, was), item);
            }
            for (int i = 0; i < pending.Count; i++) Relieve(l, pending[i]);
            Thin(l);
            Pending table = Waiting(Item.CoffeeTable);
            Pending sofa = Waiting(Item.Sofa);
            if (table != null && sofa != null) TurnTable(l, table, sofa.spot.side >= 2 ? 90f : 0f);
            JoinBeds(l);
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (l.placedHeights[i] < 0.05f) l.placed[i] = hidden[i];
            }
            System.Random shared = l.b.random;
            int added = 0;
            for (int i = 0; i < pending.Count; i++)
            {
                Pending item = pending[i];
                int before = Tops(l);
                l.b.random = new Tape { draws = item.draws };
                fitted = item.width;
                item.build(Floor(l, item.spot.center), item.spot.yaw);
                int fresh = Tops(l) - before;
                if (fresh == 0) continue;
                l.b.owner.SortLootTops(before, item.tops + added);
                added += fresh;
            }
            l.b.random = shared;
            pending.Clear();
        }

        static bool Optional(Item item) => item == Item.Plant || item == Item.Lamp || item == Item.Armchair;

        static void Thin(Layout l)
        {
            Pending sofa = Waiting(Item.Sofa);
            Pending screen = Waiting(Item.Tv);
            if (sofa != null && screen != null && !Watching(sofa.spot, screen.spot))
            {
                Lift(l, screen);
                pending.Remove(screen);
                screen = null;
            }
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                Pending item = pending[i];
                if (item.item != Item.Plant && item.item != Item.Lamp || !InTheWay(l, item.spot.rect, item.index)) continue;
                Lift(l, item);
                pending.RemoveAt(i);
            }
            Pending chair = Waiting(Item.Armchair);
            if (chair == null) return;
            bool hides = screen != null && Front(screen.spot.rect, screen.spot.side).Overlaps(chair.spot.rect, -0.02f);
            if (!hides && !Covered(l, Front(chair.spot.rect, chair.spot.side), chair.index)) return;
            Lift(l, chair);
            pending.Remove(chair);
        }

        static void Lift(Layout l, Pending item)
        {
            l.placed[item.index] = new Rect(dropped, dropped, dropped, dropped);
            l.placedSides[item.index] = -1;
            l.baseReady = false;
        }

        static void Settle(Layout l, Pending item, Spot spot)
        {
            item.spot = spot;
            l.placed[item.index] = spot.rect;
            l.placedSides[item.index] = spot.side;
            l.baseReady = false;
        }

        static bool Roomy(Layout l, Pending item, Spot spot)
        {
            if (!Valid(l, spot, item.height, item.depth, item.gap, true)) return false;
            if (!loose && (NeedsFront(item.item) && Covered(l, Front(spot.rect, spot.side), item.index) || InTheWay(l, spot.rect, item.index))) return false;
            if (loose && !careless && InTheWay(l, spot.rect, item.index, true)) return false;
            float top = item.height + (item.item == Item.Tv ? 0.36f : 0.04f);
            for (int i = 0; i < l.frames.Count; i++)
            {
                Taken frame = l.frames[i];
                if (frame.bottom < top && Band(l.room, frame.side, frame.from, frame.to, 0.1f).Overlaps(spot.rect, 0f)) return false;
            }
            return Open(l, spot.rect, item.height);
        }

        static bool NeedsFront(Item item) => item != Item.Plant && item != Item.Lamp && item != Item.Barrel && item != Item.Sacks && item != Item.CoffeeTable;

        static Rect Front(Rect rect, int side)
        {
            float trim = (side <= 1 ? rect.x1 - rect.x0 : rect.z1 - rect.z0) * 0.18f;
            switch (side)
            {
                case 0: return new Rect(rect.x0 + trim, rect.x1 - trim, rect.z0 - frontRoom, rect.z0);
                case 1: return new Rect(rect.x0 + trim, rect.x1 - trim, rect.z1, rect.z1 + frontRoom);
                case 2: return new Rect(rect.x1, rect.x1 + frontRoom, rect.z0 + trim, rect.z1 - trim);
                default: return new Rect(rect.x0 - frontRoom, rect.x0, rect.z0 + trim, rect.z1 - trim);
            }
        }

        static bool Covered(Layout l, Rect front, int self, float least = 0.45f)
        {
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (i != self && l.placedHeights[i] > least && front.Overlaps(l.placed[i], -0.02f) && !Whole(i)) return true;
            }
            return false;
        }

        static bool InTheWay(Layout l, Rect rect, int self, bool vital = false)
        {
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (i == self || l.placedSides[i] < 0 || l.placedHeights[i] < 0.45f) continue;
                Rect other = l.placed[i];
                float deep = l.placedSides[i] <= 1 ? other.z1 - other.z0 : other.x1 - other.x0;
                if (deep > 0.9f) continue;
                Pending known = Known(i);
                if (known != null && (!NeedsFront(known.item) || vital && known.item != Item.Tv && known.item != Item.Stove && known.item != Item.Fridge)) continue;
                if (Front(other, l.placedSides[i]).Overlaps(rect, -0.02f)) return true;
            }
            return false;
        }

        static Pending Known(int index)
        {
            for (int i = 0; i < pending.Count; i++)
            {
                if (pending[i].index == index) return pending[i];
            }
            return null;
        }

        static bool Loosen(Layout l)
        {
            bool moved = false;
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                Pending item = pending[i];
                if (item.spot.side < 0) continue;
                if (!Tight(l, item)) continue;
                Spot was = item.spot;
                Lift(l, item);
                if (Refit(l, item, was)) moved = true;
                else Settle(l, item, was);
            }
            return moved;
        }

        static void Relieve(Layout l, Pending item)
        {
            if (item.spot.side < 0 || !Tight(l, item)) return;
            Spot was = item.spot;
            float full = item.width;
            bool counter = item.item == Item.Counter && (InTheWay(l, was.rect, item.index) || Covered(l, Front(was.rect, was.side), item.index, 0.65f));
            float least = counter ? 1.15f : item.item == Item.Shelf || item.item == Item.Bookshelf || item.item == Item.Cupboard ? 0.75f : full;
            for (; item.width > least; item.width -= counter ? 0.2f : 0.1f)
            {
                if (Shift(l, item, was)) return;
            }
            item.width = full;
            pocket = loosePocket;
            Shift(l, item, was);
            pocket = tightPocket;
        }

        static bool Shift(Layout l, Pending item, Spot was)
        {
            Lift(l, item);
            if (Refit(l, item, was)) return true;
            Settle(l, item, was);
            return Reshuffle(l, 2, 3, () => Refit(l, item, was), item);
        }

        static bool Tight(Layout l, Pending item) => NeedsFront(item.item) && Covered(l, Front(item.spot.rect, item.spot.side), item.index) || InTheWay(l, item.spot.rect, item.index);

        static bool Refit(Layout l, Pending item, Spot was)
        {
            if (!Closest(l, item, spot => Kept(l, item, spot) ? (Snapped(l, spot, spot.side, item.depth, item.gap) ? 0.01f : 0.6f) + new Vector2(spot.center.x - was.center.x, spot.center.z - was.center.z).magnitude : -1f, out Spot best)) return false;
            Settle(l, item, best);
            return true;
        }

        static bool Kept(Layout l, Pending item, Spot spot)
        {
            Pending partner = item.item == Item.Stove ? Waiting(Item.Counter) : item.item == Item.Counter ? Waiting(Item.Stove) : null;
            if (partner != null && Joined(item.spot, partner.spot) && !Joined(spot, partner.spot)) return false;
            Pending screen = Waiting(Item.Tv);
            if (item.item == Item.Sofa && screen != null) return Watching(spot, screen.spot);
            Pending sofa = Waiting(Item.Sofa);
            if (item.item == Item.Armchair && screen != null) return Seen(spot, screen.spot).z > 0.6f || sofa != null && Seen(spot, sofa.spot).z > 1.2f;
            return item.item != Item.Tv || sofa == null || Watching(sofa.spot, spot);
        }

        static Spot Slot(Layout l, Pending item, int side, float along) => Against(l.room, side, along, item.width, item.depth, item.gap);

        static float Start(Spot spot) => spot.side <= 1 ? spot.rect.x0 : spot.rect.z0;

        static float Stop(Spot spot) => spot.side <= 1 ? spot.rect.x1 : spot.rect.z1;

        static float Middle(Spot spot) => (Start(spot) + Stop(spot)) * 0.5f;

        static bool Beside(Layout l, Pending item, Spot anchor, out Spot result)
        {
            result = Slot(l, item, anchor.side, Start(anchor) - sideGap - item.width);
            if (Roomy(l, item, result)) return true;
            result = Slot(l, item, anchor.side, Stop(anchor) + sideGap);
            return Roomy(l, item, result);
        }

        static bool Joined(Spot a, Spot b) => a.side == b.side && Mathf.Max(Start(a) - Stop(b), Start(b) - Stop(a)) < 0.16f;

        static void ArrangeKitchen(Layout l)
        {
            Pending counter = Waiting(Item.Counter);
            Pending stove = Waiting(Item.Stove);
            Pending fridge = Waiting(Item.Fridge);
            if (counter == null || stove == null || Joined(counter.spot, stove.spot)) return;
            Spot counterWas = counter.spot;
            Spot stoveWas = stove.spot;
            Spot fridgeWas = fridge != null ? fridge.spot : default;
            Lift(l, stove);
            if (Beside(l, stove, counter.spot, out Spot spot))
            {
                Settle(l, stove, spot);
                return;
            }
            if (fridge != null) Lift(l, fridge);
            if (Beside(l, stove, counter.spot, out spot))
            {
                Settle(l, stove, spot);
                if (fridge == null || PlaceFridge(l, fridge, counter, stove, fridgeWas)) return;
                Lift(l, stove);
            }
            Settle(l, stove, stoveWas);
            if (fridge != null) Settle(l, fridge, fridgeWas);
            float full = counter.width;
            for (; counter.width > 0.95f; counter.width -= 0.2f)
            {
                for (int pass = 0; pass < 2; pass++)
                {
                    pocket = pass == 0 ? tightPocket : loosePocket;
                    bool done = Reshuffle(l, 0, 5, () => KitchenRun(l, counter, stove, fridge, counterWas, fridgeWas), counter, stove, fridge);
                    pocket = tightPocket;
                    if (done) return;
                }
            }
            counter.width = full;
        }

        static bool Reshuffle(Layout l, int from, int to, Func<bool> find, params Pending[] main)
        {
            var was = new Spot[pending.Count];
            for (int i = 0; i < was.Length; i++) was[i] = pending[i].spot;
            for (int pass = from; pass < to; pass++)
            {
                loose = pass == 1 || pass >= 3;
                careless = pass >= 4;
                for (int i = 0; i < was.Length; i++)
                {
                    if (pass >= 2 || Array.IndexOf(main, pending[i]) >= 0) Lift(l, pending[i]);
                }
                bool done = find();
                for (int i = 0; i < was.Length && done && pass >= 2; i++)
                {
                    if (Array.IndexOf(main, pending[i]) < 0) done = Return(l, pending[i], was[i]) || pass == 5 && Optional(pending[i].item);
                }
                loose = false;
                careless = false;
                if (done)
                {
                    pending.RemoveAll(item => l.placedSides[item.index] < 0 && Optional(item.item));
                    return true;
                }
                for (int i = 0; i < was.Length; i++) Settle(l, pending[i], was[i]);
            }
            return false;
        }

        static bool Return(Layout l, Pending item, Spot was)
        {
            if (was.side < 0)
            {
                Settle(l, item, was);
                return Free(l, item, was) || InFront(l, item);
            }
            if (Kept(l, item, was) && Roomy(l, item, was))
            {
                Settle(l, item, was);
                return true;
            }
            if (!Closest(l, item, spot => Kept(l, item, spot) ? 0.01f + (spot.center - was.center).magnitude : -1f, out Spot best)) return false;
            Settle(l, item, best);
            return true;
        }

        static bool Free(Layout l, Pending item, Spot spot, float margin = 0.35f)
        {
            Rect kept = l.placed[item.index];
            Lift(l, item);
            bool clear = Valid(l, spot, item.height, item.depth, 0f, true);
            for (int i = 0; i < l.placed.Count && clear; i++) clear = l.placedHeights[i] <= 0.05f || !spot.rect.Overlaps(l.placed[i], margin);
            l.placed[item.index] = kept;
            return clear;
        }

        static bool InFront(Layout l, Pending table)
        {
            Pending sofa = Waiting(Item.Sofa);
            if (sofa == null || sofa.spot.side < 0) return false;
            Vector3 front = Quaternion.Euler(0f, sofa.spot.yaw, 0f) * Vector3.forward;
            Vector3 across = new Vector3(front.z, 0f, -front.x);
            for (int pass = 0; pass < 4; pass++)
            {
                for (int slide = 0; slide <= pass * 5; slide++)
                {
                    for (float reach = 0.4f; reach < 0.9f; reach += 0.1f)
                    {
                        float aside = (slide % 2 == 0 ? 0.1f : -0.1f) * ((slide + 1) / 2);
                        Spot spot = Flat(table, sofa.spot.center + front * ((sofa.depth + table.depth) * 0.5f + reach) + across * aside, sofa.spot.side >= 2 ? 90f : 0f);
                        if (!Free(l, table, spot, pass < 2 ? 0.35f : pass == 2 ? 0.2f : 0.15f)) continue;
                        Settle(l, table, spot);
                        return true;
                    }
                }
            }
            return false;
        }

        static Spot Flat(Pending table, Vector3 center, float yaw)
        {
            float halfX = (yaw > 0f ? table.depth : table.width) * 0.5f;
            float halfZ = (yaw > 0f ? table.width : table.depth) * 0.5f;
            return new Spot { side = -1, yaw = yaw, center = center, rect = new Rect(center.x - halfX, center.x + halfX, center.z - halfZ, center.z + halfZ) };
        }

        static bool KitchenRun(Layout l, Pending counter, Pending stove, Pending fridge, Spot counterWas, Spot fridgeWas)
        {
            for (int k = 0; k < 4; k++)
            {
                int side = (counterWas.side + k) % 4;
                float min = side <= 1 ? l.room.x0 : l.room.z0;
                float max = (side <= 1 ? l.room.x1 : l.room.z1) - counter.width;
                int steps = Mathf.FloorToInt((max - min) / 0.1f);
                for (int i = 0; i <= steps; i++)
                {
                    float along = i % 2 == 0 ? min + i / 2 * 0.1f : max - i / 2 * 0.1f;
                    Spot spot = Slot(l, counter, side, along);
                    if (!Roomy(l, counter, spot)) continue;
                    Settle(l, counter, spot);
                    if (Beside(l, stove, spot, out Spot next))
                    {
                        Settle(l, stove, next);
                        if (fridge == null || PlaceFridge(l, fridge, counter, stove, fridgeWas)) return true;
                        Lift(l, stove);
                    }
                    Lift(l, counter);
                }
            }
            return false;
        }

        static bool PlaceFridge(Layout l, Pending fridge, Pending counter, Pending stove, Spot was)
        {
            if (Roomy(l, fridge, was) || Beside(l, fridge, counter.spot, out was) || Beside(l, fridge, stove.spot, out was) || Anywhere(l, fridge, out was))
            {
                Settle(l, fridge, was);
                return true;
            }
            return false;
        }

        static bool Anywhere(Layout l, Pending item, out Spot result)
        {
            for (int side = 0; side < 4; side++)
            {
                float min = side <= 1 ? l.room.x0 : l.room.z0;
                float max = (side <= 1 ? l.room.x1 : l.room.z1) - item.width;
                int steps = Mathf.FloorToInt((max - min) / 0.1f);
                for (int i = 0; i <= steps; i++)
                {
                    result = Slot(l, item, side, i % 2 == 0 ? min + i / 2 * 0.1f : max - i / 2 * 0.1f);
                    if (Roomy(l, item, result)) return true;
                }
            }
            result = default;
            return false;
        }

        static Vector3 Seen(Spot from, Spot to) => Quaternion.Inverse(Quaternion.Euler(0f, from.yaw, 0f)) * (to.center - from.center);

        static bool Watching(Spot sofa, Spot screen)
        {
            Vector3 there = Seen(sofa, screen);
            Vector3 back = Seen(screen, sofa);
            return there.z > 0.9f && back.z > 0.4f && Mathf.Abs(there.x) < Mathf.Max(1f, there.z) && Mathf.Abs(back.x) < Mathf.Max(1f, back.z);
        }

        static void ArrangeLiving(Layout l)
        {
            Pending sofa = Waiting(Item.Sofa);
            Pending screen = Waiting(Item.Tv);
            Pending chair = Waiting(Item.Armchair);
            if (sofa != null && screen != null && !Watching(sofa.spot, screen.spot)) FaceScreen(l, sofa, screen);
            if (chair != null && screen != null && Seen(chair.spot, screen.spot).z < 0.6f) TurnChair(l, chair, sofa, screen);
        }

        static void FaceScreen(Layout l, Pending sofa, Pending screen)
        {
            Spot screenWas = screen.spot;
            Spot sofaWas = sofa.spot;
            Lift(l, screen);
            if (Closest(l, screen, spot => Watching(sofaWas, spot) ? Mathf.Abs(Seen(sofaWas, spot).x) + (spot.side == Opposite(sofaWas.side) ? 0f : 1f) : -1f, out Spot best))
            {
                Settle(l, screen, best);
                return;
            }
            Settle(l, screen, screenWas);
            Lift(l, sofa);
            if (Closest(l, sofa, spot => Watching(spot, screenWas) ? Mathf.Abs(Seen(screenWas, spot).x) : -1f, out best))
            {
                Settle(l, sofa, best);
                return;
            }
            Settle(l, sofa, sofaWas);
            Reshuffle(l, 0, 6, () => Pair(l, sofa, screen), sofa, screen);
        }

        static bool Pair(Layout l, Pending sofa, Pending screen)
        {
            for (int side = 0; side < 4; side++)
            {
                float min = side <= 1 ? l.room.x0 : l.room.z0;
                float max = (side <= 1 ? l.room.x1 : l.room.z1) - sofa.width;
                for (float along = min; along <= max; along += 0.2f)
                {
                    Spot spot = Slot(l, sofa, side, along);
                    if (!Roomy(l, sofa, spot)) continue;
                    Settle(l, sofa, spot);
                    if (Closest(l, screen, other => Watching(spot, other) ? Mathf.Abs(Seen(spot, other).x) : -1f, out Spot best))
                    {
                        Settle(l, screen, best);
                        return true;
                    }
                    Lift(l, sofa);
                }
            }
            return false;
        }

        static void TurnChair(Layout l, Pending chair, Pending sofa, Pending screen)
        {
            Spot was = chair.spot;
            Vector3 near = sofa != null ? sofa.spot.center : l.room.center;
            Lift(l, chair);
            Func<Spot, float> score = spot => Seen(spot, screen.spot).z > 0.6f ? 0.1f + new Vector2(spot.center.x - near.x, spot.center.z - near.z).magnitude : -1f;
            Settle(l, chair, Closest(l, chair, score, out Spot best) ? best : was);
        }

        static void TurnTable(Layout l, Pending table, float yaw)
        {
            if (Mathf.Abs(Mathf.DeltaAngle(table.spot.yaw, yaw)) < 1f) return;
            Spot spot = Flat(table, table.spot.center, yaw);
            if (Free(l, table, spot) || Nudge(l, table, yaw, out spot)) Settle(l, table, spot);
            else InFront(l, table);
        }

        static bool Nudge(Layout l, Pending table, float yaw, out Spot result)
        {
            result = default;
            float least = float.MaxValue;
            for (int i = -4; i <= 4; i++)
            {
                for (int j = -4; j <= 4; j++)
                {
                    float far = i * i + j * j;
                    if (far >= least) continue;
                    Spot spot = Flat(table, table.spot.center + new Vector3(i * 0.1f, 0f, j * 0.1f), yaw);
                    if (!Free(l, table, spot, 0.12f)) continue;
                    least = far;
                    result = spot;
                }
            }
            return least < float.MaxValue;
        }

        static bool Closest(Layout l, Pending item, Func<Spot, float> score, out Spot result)
        {
            result = default;
            float least = float.MaxValue;
            for (int side = 0; side < 4; side++)
            {
                float min = side <= 1 ? l.room.x0 : l.room.z0;
                float max = (side <= 1 ? l.room.x1 : l.room.z1) - item.width;
                int steps = Mathf.FloorToInt((max - min) / 0.1f);
                for (int i = 0; i <= steps; i++)
                {
                    Spot spot = Slot(l, item, side, min + i * 0.1f);
                    float value = score(spot);
                    if (value < 0f || value >= least || !Roomy(l, item, spot)) continue;
                    least = value;
                    result = spot;
                }
            }
            return least < float.MaxValue;
        }
    }
}
