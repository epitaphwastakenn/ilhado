using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class HollowOrder
    {
        const float interval = 0.12f;
        const float gather = 13f;
        const float storey = 2.6f;
        const float turnRate = 46f;
        const float marchSpeed = 1.45f;
        const float forget = 3f;
        const int rowLimit = 5;

        public sealed class Line
        {
            public PlayerAgent target;
            public readonly List<EnemyBehaviourHollow> shields = new List<EnemyBehaviourHollow>(8);
            public readonly List<EnemyBehaviourHollow> spears = new List<EnemyBehaviourHollow>(8);
            public EnemyBehaviourHollow captain;
            public Vector3 anchor;
            public Vector3 front = Vector3.forward;
            public Vector3 middle;
            public float gap = 6f;
            public float strikeAt;
            public float shotAt;
            public float seen;
            public bool formed;
            public bool fresh;
            public int size => shields.Count + spears.Count;
        }

        static readonly List<EnemyBehaviourHollow> members = new List<EnemyBehaviourHollow>(64);
        static readonly List<Line> lines = new List<Line>(8);
        static readonly Stack<Line> spare = new Stack<Line>(8);
        static float ticked = -1f;

        public static IReadOnlyList<Line> active => lines;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()
        {
            members.Clear();
            lines.Clear();
            spare.Clear();
            ticked = -1f;
        }

        public static void Join(EnemyBehaviourHollow member)
        {
            if (!members.Contains(member)) members.Add(member);
        }

        public static void Leave(EnemyBehaviourHollow member) => members.Remove(member);

        public static void Tick()
        {
            float now = Time.time;
            if (now < ticked) ticked = now - interval;
            float elapsed = now - ticked;
            if (elapsed < interval) return;
            ticked = now;
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                Line line = lines[i];
                line.shields.Clear();
                line.spears.Clear();
                line.captain = null;
                if (line.target != null && line.target.IsSpawned && line.target.isAlive && now - line.seen < forget) continue;
                lines.RemoveAt(i);
                line.target = null;
                spare.Push(line);
            }
            for (int i = members.Count - 1; i >= 0; i--)
            {
                EnemyBehaviourHollow member = members[i];
                if (member == null)
                {
                    members.RemoveAt(i);
                    continue;
                }
                member.line = null;
                member.hasSlot = false;
                if (member.fights) Enlist(member, now);
            }
            for (int i = 0; i < lines.Count; i++) Arrange(lines[i], Mathf.Min(elapsed, 0.4f));
        }

        static void Enlist(EnemyBehaviourHollow member, float now)
        {
            PlayerAgent target = member.foe;
            Vector3 position = member.transform.position;
            Line line = null;
            for (int i = 0; i < lines.Count && line == null; i++)
            {
                Line other = lines[i];
                if (other.target != target) continue;
                if (other.fresh || other.size == 0 && other.captain == null || Near(other.middle, position)) line = other;
            }
            if (line == null)
            {
                line = spare.Count > 0 ? spare.Pop() : new Line();
                line.target = target;
                line.fresh = true;
                line.formed = false;
                line.strikeAt = now + 0.35f;
                line.shotAt = now;
                line.middle = position;
                lines.Add(line);
            }
            line.seen = now;
            member.line = line;
            switch (member.rank)
            {
                case HollowRank.Shield: line.shields.Add(member); break;
                case HollowRank.Spear: line.spears.Add(member); break;
                case HollowRank.Captain: line.captain = member; break;
            }
        }

        static bool Near(Vector3 a, Vector3 b)
        {
            Vector3 offset = a - b;
            return Mathf.Abs(offset.y) < storey && offset.x * offset.x + offset.z * offset.z < gather * gather;
        }

        static void Arrange(Line line, float dt)
        {
            int count = line.size;
            if (count == 0)
            {
                line.formed = false;
                return;
            }
            Vector3 sum = Vector3.zero;
            for (int i = 0; i < line.shields.Count; i++) sum += line.shields[i].transform.position;
            for (int i = 0; i < line.spears.Count; i++) sum += line.spears[i].transform.position;
            line.middle = sum / count;
            Vector3 prey = line.target.transform.position;
            Vector3 way = Flat(prey - line.middle);
            float distance = way.magnitude;
            way = distance > 0.05f ? way / distance : line.front;
            bool holds = count >= 2 && line.shields.Count > 0 || line.spears.Count >= 2;
            if (!holds || distance > 15f)
            {
                line.formed = false;
                line.fresh = false;
                return;
            }
            if (!line.formed || line.fresh)
            {
                line.front = way;
                line.gap = Mathf.Clamp(distance, 2.4f, 9f);
            }
            line.formed = true;
            line.fresh = false;
            float hurry = line.captain != null ? 1.3f : 1f;
            line.front = Vector3.RotateTowards(line.front, way, turnRate * hurry * Mathf.Deg2Rad * dt, 0f);
            line.gap = Mathf.MoveTowards(Mathf.Min(line.gap, distance + 1.2f), 2.15f, marchSpeed * hurry * dt);
            Vector3 right = new Vector3(line.front.z, 0f, -line.front.x);
            line.anchor = Ground(prey - line.front * line.gap, line.middle.y);
            List<EnemyBehaviourHollow> first = line.shields.Count > 0 ? line.shields : line.spears;
            List<EnemyBehaviourHollow> second = line.shields.Count > 0 ? line.spears : null;
            Sort(first, line.anchor, right);
            if (second != null) Sort(second, line.anchor, right);
            float spacing = line.shields.Count > 0 ? 0.98f : 1.25f;
            float half = spacing * (Mathf.Min(first.Count, rowLimit) - 1) * 0.5f + 0.45f;
            float roomLeft = Room(line.anchor, -right, half + 1.2f);
            float roomRight = Room(line.anchor, right, half + 1.2f);
            float shift = roomLeft < half ? half - roomLeft : roomRight < half ? roomRight - half : 0f;
            int row = Mathf.Clamp(Mathf.FloorToInt((Mathf.Min(roomLeft, half) + Mathf.Min(roomRight, half) - 0.9f + Mathf.Abs(shift) * 0.5f) / spacing + 1.01f), 1, rowLimit);
            Vector3 center = line.anchor + right * Mathf.Clamp(shift, -1.2f, 1.2f);
            for (int i = 0; i < first.Count; i++)
            {
                int rank = i / row;
                int inRow = Mathf.Min(row, first.Count - rank * row);
                first[i].TakeSlot(Ground(center + right * ((i % row - (inRow - 1) * 0.5f) * spacing) - line.front * (rank * 1.25f), line.anchor.y), line.front, rank == 0);
            }
            int ranks = (first.Count + row - 1) / row;
            for (int i = 0; second != null && i < second.Count; i++)
            {
                int rank = i / row;
                int inRow = Mathf.Min(row, second.Count - rank * row);
                float offset = (i % row - (inRow - 1) * 0.5f) * 1.12f + ((inRow + Mathf.Min(row, first.Count)) % 2 == 0 ? spacing * 0.5f : 0f);
                second[i].TakeSlot(Ground(center + right * offset - line.front * (ranks * 1.2f + rank * 1.2f), line.anchor.y), line.front, rank == 0);
            }
            if (line.captain == null) return;
            line.captain.TakeSlot(Ground(center - line.front * (ranks * 1.2f + (second != null && second.Count > 0 ? 2.8f : 1.9f)), line.anchor.y), line.front, false);
        }

        static float Room(Vector3 from, Vector3 way, float reach)
        {
            if (Physics.SphereCast(from + Vector3.up * 1f, 0.28f, way, out RaycastHit hit, reach, Layers.groundMask, QueryTriggerInteraction.Ignore)) reach = hit.distance;
            for (float at = 0.9f; at < reach; at += 0.9f)
            {
                Vector3 spot = from + way * at + Vector3.up * 1.1f;
                if (!Physics.Raycast(spot, Vector3.down, out RaycastHit floor, 2.4f, Layers.groundMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(floor.point.y - from.y) > 1.1f) return Mathf.Max(0f, at - 0.9f);
            }
            return reach;
        }

        static Vector3 Ground(Vector3 point, float level)
        {
            Vector3 top = new Vector3(point.x, Mathf.Max(point.y, level) + 1.4f, point.z);
            if (Physics.Raycast(top, Vector3.down, out RaycastHit hit, 5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return hit.point;
            return new Vector3(point.x, level, point.z);
        }

        static void Sort(List<EnemyBehaviourHollow> list, Vector3 center, Vector3 right)
        {
            for (int i = 0; i < list.Count; i++) list[i].aside = Vector3.Dot(list[i].transform.position - center, right);
            for (int i = 1; i < list.Count; i++)
            {
                EnemyBehaviourHollow member = list[i];
                int k = i - 1;
                while (k >= 0 && list[k].aside > member.aside)
                {
                    list[k + 1] = list[k];
                    k--;
                }
                list[k + 1] = member;
            }
        }

        public static bool Claim(EnemyBehaviourHollow member, float hold)
        {
            Line line = member.line;
            if (line == null) return true;
            float now = Time.time;
            if (now < line.strikeAt) return false;
            int busy = 0;
            for (int i = 0; i < line.shields.Count; i++) if (line.shields[i] != member && line.shields[i].striking) busy++;
            for (int i = 0; i < line.spears.Count; i++) if (line.spears[i] != member && line.spears[i].striking) busy++;
            if (line.captain != null && line.captain != member && line.captain.striking) busy++;
            if (busy >= (line.size >= 4 ? 2 : 1)) return false;
            line.strikeAt = now + hold;
            return true;
        }

        public static bool ClaimShot(PlayerAgent target, float hold)
        {
            float now = Time.time;
            for (int i = 0; i < members.Count; i++)
            {
                EnemyBehaviourHollow member = members[i];
                if (member != null && member.rank == HollowRank.Bow && member.foe == target && now - member.shotAt < hold) return false;
            }
            return true;
        }

        public static int Allies(Vector3 center, float radius, EnemyBehaviourHollow except, List<EnemyBehaviourHollow> found)
        {
            found?.Clear();
            int count = 0;
            for (int i = 0; i < members.Count; i++)
            {
                EnemyBehaviourHollow member = members[i];
                if (member == null || member == except || !member.stands || member.rank == HollowRank.Captain) continue;
                Vector3 offset = member.transform.position - center;
                if (offset.sqrMagnitude > radius * radius) continue;
                count++;
                found?.Add(member);
            }
            return count;
        }

        static Vector3 Flat(Vector3 value) => new Vector3(value.x, 0f, value.z);
    }
}
