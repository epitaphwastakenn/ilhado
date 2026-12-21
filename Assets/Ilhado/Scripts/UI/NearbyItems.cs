using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class NearbyItems
    {
        public const int columns = 10;
        public const float radius = 3.2f;

        const float leaveRadius = 3.7f;
        const float hiddenTime = 0.7f;
        const float placeTime = 2.5f;

        class Entry
        {
            public ulong key;
            public GroundItemRef source;
            public ItemStack stack;
            public int x;
            public int y;
            public bool rotated;
            public bool placed;
            public bool seen;
        }

        struct Hidden
        {
            public ulong key;
            public float until;
        }

        struct Wish
        {
            public ushort item;
            public int x;
            public int y;
            public bool rotated;
            public float until;
        }

        readonly List<Entry> entries = new List<Entry>();
        readonly List<Entry> spare = new List<Entry>();
        readonly List<Entry> waiting = new List<Entry>();
        readonly List<Hidden> hidden = new List<Hidden>();
        readonly List<Wish> wishes = new List<Wish>();
        bool changed;

        public int count => entries.Count;

        public void Clear()
        {
            spare.AddRange(entries);
            entries.Clear();
            hidden.Clear();
            wishes.Clear();
        }

        public bool Scan(PlayerAgent player)
        {
            changed = false;
            for (int i = 0; i < entries.Count; i++) entries[i].seen = false;
            for (int i = hidden.Count - 1; i >= 0; i--)
            {
                if (Time.unscaledTime > hidden[i].until) hidden.RemoveAt(i);
            }
            if (player != null && player.isAlive)
            {
                ScanLoot(player);
                ScanDropped(player);
            }
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                if (entries[i].seen) continue;
                spare.Add(entries[i]);
                entries.RemoveAt(i);
                changed = true;
            }
            return changed;
        }

        void ScanLoot(PlayerAgent player)
        {
            GroundLoot loot = GroundLoot.instance;
            if (loot == null || !loot.IsSpawned) return;
            Vector3 feet = player.transform.position;
            int total = loot.entries.Count;
            for (int i = 0; i < total; i++)
            {
                GroundLootEntry entry = loot.entries[i];
                if (entry.isEmpty) continue;
                float distance = (entry.position - feet).sqrMagnitude;
                if (distance > leaveRadius * leaveRadius) continue;
                ulong key = (uint)i | (ulong)entry.item << 32;
                Consider(player, key, entry.position, distance, entry.stack, GroundItemRef.Loot(i, entry.item));
            }
        }

        void ScanDropped(PlayerAgent player)
        {
            Vector3 feet = player.transform.position;
            IReadOnlyList<WorldItem> items = WorldItem.all;
            for (int i = 0; i < items.Count; i++)
            {
                WorldItem item = items[i];
                if (item == null || !item.IsSpawned || item.stack.Value.isEmpty) continue;
                Vector3 position = item.transform.position;
                float distance = (position - feet).sqrMagnitude;
                if (distance > leaveRadius * leaveRadius) continue;
                Consider(player, 1ul << 63 | item.NetworkObjectId, position, distance, item.stack.Value, GroundItemRef.Dropped(item));
            }
        }

        void Consider(PlayerAgent player, ulong key, Vector3 position, float distance, ItemStack stack, GroundItemRef source)
        {
            Entry entry = Find(key);
            if (entry == null && distance > radius * radius) return;
            if (IsHidden(key) || GroundLoot.Blocked(player, position)) return;
            if (entry == null)
            {
                entry = Rent();
                entry.key = key;
                entry.placed = false;
                entries.Add(entry);
                changed = true;
            }
            else if (!entry.stack.Equals(stack))
            {
                changed = true;
            }
            entry.seen = true;
            entry.stack = stack;
            entry.source = source;
        }

        Entry Rent()
        {
            int last = spare.Count - 1;
            if (last < 0) return new Entry();
            Entry entry = spare[last];
            spare.RemoveAt(last);
            return entry;
        }

        Entry Find(ulong key)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].key == key) return entries[i];
            }
            return null;
        }

        bool IsHidden(ulong key)
        {
            for (int i = 0; i < hidden.Count; i++)
            {
                if (hidden[i].key == key) return true;
            }
            return false;
        }

        public void Fill(InventoryGridData target, int minimumRows)
        {
            int rows = Mathf.Max(1, minimumRows);
            waiting.Clear();
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].placed) rows = Mathf.Max(rows, entries[i].y + InventoryRules.Footprint(entries[i].stack, entries[i].rotated).y);
                else waiting.Add(entries[i]);
            }
            waiting.Sort(CompareSize);
            target.Reset(columns, rows);
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].placed) target.Add(entries[i].x, entries[i].y, entries[i].rotated, entries[i].stack);
            }
            for (int i = 0; i < waiting.Count; i++)
            {
                if (TryPlace(target, waiting[i])) continue;
                rows += Mathf.Max(2, InventoryRules.Footprint(waiting[i].stack, false).y);
                Regrow(target, rows);
                TryPlace(target, waiting[i]);
            }
        }

        void Regrow(InventoryGridData target, int rows)
        {
            target.Reset(columns, rows);
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].placed) target.Add(entries[i].x, entries[i].y, entries[i].rotated, entries[i].stack);
            }
        }

        bool TryPlace(InventoryGridData target, Entry entry)
        {
            Vector2Int size = InventoryRules.Footprint(entry.stack, false);
            int x = 0;
            int y = 0;
            bool rotated = false;
            if (!TakeWish(target, entry.stack, out x, out y, out rotated) && !target.TryFindSpot(size.x, size.y, out x, out y, out rotated)) return false;
            entry.x = x;
            entry.y = y;
            entry.rotated = rotated;
            entry.placed = true;
            target.Add(x, y, rotated, entry.stack);
            return true;
        }

        bool TakeWish(InventoryGridData target, ItemStack stack, out int x, out int y, out bool rotated)
        {
            x = 0;
            y = 0;
            rotated = false;
            for (int i = wishes.Count - 1; i >= 0; i--)
            {
                Wish wish = wishes[i];
                if (Time.unscaledTime > wish.until)
                {
                    wishes.RemoveAt(i);
                    continue;
                }
                if (wish.item != stack.item) continue;
                wishes.RemoveAt(i);
                Vector2Int size = InventoryRules.Footprint(stack, wish.rotated);
                if (!target.CanPlace(wish.x, wish.y, size.x, size.y, -1)) return false;
                x = wish.x;
                y = wish.y;
                rotated = wish.rotated;
                return true;
            }
            return false;
        }

        static int CompareSize(Entry a, Entry b)
        {
            Vector2Int sizeA = InventoryRules.Footprint(a.stack, false);
            Vector2Int sizeB = InventoryRules.Footprint(b.stack, false);
            int byArea = (sizeB.x * sizeB.y).CompareTo(sizeA.x * sizeA.y);
            return byArea != 0 ? byArea : a.key.CompareTo(b.key);
        }

        public bool TryGet(int x, int y, out GroundItemRef source, out ulong key)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                Entry entry = entries[i];
                if (!entry.placed || entry.x != x || entry.y != y) continue;
                source = entry.source;
                key = entry.key;
                return true;
            }
            source = default;
            key = 0;
            return false;
        }

        public void Hide(ulong key) => hidden.Add(new Hidden { key = key, until = Time.unscaledTime + hiddenTime });

        public void Show(ulong key)
        {
            for (int i = hidden.Count - 1; i >= 0; i--)
            {
                if (hidden[i].key == key) hidden.RemoveAt(i);
            }
        }

        public void WishFor(ushort item, int x, int y, bool rotated) => wishes.Add(new Wish { item = item, x = x, y = y, rotated = rotated, until = Time.unscaledTime + placeTime });

        public void Arrange(ulong key, int x, int y, bool rotated)
        {
            Entry entry = Find(key);
            if (entry == null) return;
            entry.x = x;
            entry.y = y;
            entry.rotated = rotated;
        }
    }
}
