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
        static bool loose;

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
            if (pending.Count == 0) return;
            ArrangeKitchen(l);
            ArrangeLiving(l);
            for (int pass = 0; pass < 3 && Loosen(l); pass++) { }
            System.Random shared = l.b.random;
            int added = 0;
            for (int i = 0; i < pending.Count; i++)
            {
                Pending item = pending[i];
                int before = Tops(l);
                l.b.random = new Tape { draws = item.draws };
                item.build(Floor(l, item.spot.center), item.spot.yaw);
                int fresh = Tops(l) - before;
                if (fresh == 0) continue;
                l.b.owner.SortLootTops(before, item.tops + added);
                added += fresh;
            }
            l.b.random = shared;
            pending.Clear();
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
            float from = Start(spot);
            float to = Stop(spot);
            for (int i = 0; i < l.frames.Count; i++)
            {
                Taken frame = l.frames[i];
                if (frame.side == spot.side && frame.bottom < item.height && frame.to > from && frame.from < to) return false;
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

        static bool Covered(Layout l, Rect front, int self)
        {
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (i != self && l.placedHeights[i] > 0.45f && front.Overlaps(l.placed[i], -0.02f)) return true;
            }
            return false;
        }

        static bool InTheWay(Layout l, Rect rect, int self)
        {
            for (int i = 0; i < l.placed.Count; i++)
            {
                if (i == self || l.placedSides[i] < 0 || l.placedHeights[i] < 0.45f) continue;
                Rect other = l.placed[i];
                float deep = l.placedSides[i] <= 1 ? other.z1 - other.z0 : other.x1 - other.x0;
                if (deep > 0.9f) continue;
                Pending known = Known(i);
                if (known != null && !NeedsFront(known.item)) continue;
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
                bool tight = NeedsFront(item.item) && Covered(l, Front(item.spot.rect, item.spot.side), item.index) || InTheWay(l, item.spot.rect, item.index);
                if (!tight) continue;
                Spot was = item.spot;
                Lift(l, item);
                if (Closest(l, item, spot => Kept(l, item, spot) ? (Snapped(l, spot, spot.side, item.depth, item.gap) ? 0.01f : 0.6f) + new Vector2(spot.center.x - was.center.x, spot.center.z - was.center.z).magnitude : -1f, out Spot best))
                {
                    Settle(l, item, best);
                    moved = true;
                }
                else Settle(l, item, was);
            }
            return moved;
        }

        static bool Kept(Layout l, Pending item, Spot spot)
        {
            Pending partner = item.item == Item.Stove ? Waiting(Item.Counter) : item.item == Item.Counter ? Waiting(Item.Stove) : null;
            if (partner != null && Joined(item.spot, partner.spot) && !Joined(spot, partner.spot)) return false;
            Pending screen = Waiting(Item.Tv);
            if (item.item == Item.Sofa && screen != null) return Watching(spot, screen.spot);
            if (item.item == Item.Armchair && screen != null) return Seen(spot, screen.spot).z > 0.6f;
            Pending sofa = Waiting(Item.Sofa);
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
            Lift(l, counter);
            bool fits = KitchenRun(l, counter, stove, fridge, counterWas, fridgeWas);
            if (!fits)
            {
                loose = true;
                fits = KitchenRun(l, counter, stove, fridge, counterWas, fridgeWas);
                loose = false;
            }
            if (fits) return;
            Dump(l, "cozinha");
            Settle(l, counter, counterWas);
            Settle(l, stove, stoveWas);
            if (fridge != null) Settle(l, fridge, fridgeWas);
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
            Pending table = Waiting(Item.CoffeeTable);
            if (sofa != null && screen != null && !Watching(sofa.spot, screen.spot)) FaceScreen(l, sofa, screen, chair);
            if (chair != null && screen != null && Seen(chair.spot, screen.spot).z < 0.6f) TurnChair(l, chair, sofa, screen);
            if (table != null && sofa != null) TurnTable(l, table, sofa.spot.side >= 2 ? 90f : 0f);
        }

        static void FaceScreen(Layout l, Pending sofa, Pending screen, Pending chair)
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
            if (Closest(l, sofa, spot => Watching(spot, screenWas) ? Mathf.Abs(Seen(screenWas, spot).x) : -1f, out best)) Settle(l, sofa, best);
            else if (!Pair(l, sofa, screen, screenWas))
            {
                loose = true;
                bool paired = Pair(l, sofa, screen, screenWas);
                if (!paired && chair != null)
                {
                    Spot chairWas = chair.spot;
                    Lift(l, chair);
                    paired = Pair(l, sofa, screen, screenWas);
                    if (paired && Closest(l, chair, spot => 0.01f + (spot.center - chairWas.center).magnitude, out best)) Settle(l, chair, best);
                    else
                    {
                        paired = false;
                        Settle(l, chair, chairWas);
                        Settle(l, screen, screenWas);
                    }
                }
                loose = false;
                if (!paired) Settle(l, sofa, sofaWas);
                if (!paired) Dump(l, "sala");
            }
        }

        static void Dump(Layout l, string n)
        {
            var t = new System.Text.StringBuilder($"DUMP {n} {l.b.World(l.room.center)} sala {l.room.x0:0.00} {l.room.x1:0.00} {l.room.z0:0.00} {l.room.z1:0.00} |");
            foreach (Rect k in l.keepouts) t.Append($" K[{k.x0:0.0} {k.x1:0.0} {k.z0:0.0} {k.z1:0.0}]");
            foreach (Zone k in l.windows) t.Append($" W[{k.rect.x0:0.0} {k.rect.x1:0.0} {k.rect.z0:0.0} {k.rect.z1:0.0} h{k.maxHeight:0.00}]");
            for (int i = 0; i < l.placed.Count; i++) t.Append($" P{l.placedSides[i]}h{l.placedHeights[i]:0.00}[{l.placed[i].x0:0.0} {l.placed[i].x1:0.0} {l.placed[i].z0:0.0} {l.placed[i].z1:0.0}]");
            foreach (Taken k in l.frames) t.Append($" F{k.side}[{k.from:0.0} {k.to:0.0} b{k.bottom:0.00}]");
            Debug.Log(t.ToString());
        }

        static bool Pair(Layout l, Pending sofa, Pending screen, Spot screenWas)
        {
            Lift(l, sofa);
            Lift(l, screen);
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
            Settle(l, screen, screenWas);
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
            Spot spot = table.spot;
            float halfX = (yaw > 0f ? table.depth : table.width) * 0.5f;
            float halfZ = (yaw > 0f ? table.width : table.depth) * 0.5f;
            spot.yaw = yaw;
            spot.rect = new Rect(spot.center.x - halfX, spot.center.x + halfX, spot.center.z - halfZ, spot.center.z + halfZ);
            Spot was = table.spot;
            Lift(l, table);
            bool clear = Valid(l, spot, table.height, table.depth, 0f, true);
            for (int i = 0; i < l.placed.Count && clear; i++) clear = l.placedHeights[i] <= 0.05f || !spot.rect.Overlaps(l.placed[i], 0.35f);
            Settle(l, table, clear ? spot : was);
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
