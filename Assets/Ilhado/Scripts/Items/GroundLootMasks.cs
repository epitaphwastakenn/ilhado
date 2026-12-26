using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class GroundLoot
    {
        public const float militaryMaskChance = 0.2f;
        public const float policeMaskChance = 0.05f;
        public const int zoneMaskCount = 2;
        const int bodyParent = -2;
        const int minimumBarracks = 3;

        public sealed class MaskCache
        {
            public int poiIndex;
            public PoiKind kind;
            public string layout;
            public Vector3 center;
            public float reach;
            public float chance;
            public int count = 1;
            public float leftMin = 1f;
            public float leftMax = 1f;
            public double due;
            public readonly List<int> spots = new List<int>();
            public readonly List<Vector3> bodies = new List<Vector3>();
        }

        readonly List<MaskCache> maskCaches = new List<MaskCache>();
        readonly List<Vector3> freeBodies = new List<Vector3>();
        int[] cacheOf = new int[0];
        ushort maskItem;

        public IReadOnlyList<MaskCache> serverMaskCaches => maskCaches;

        void PlanMasks(bool restored)
        {
            maskCaches.Clear();
            maskItem = Game.items.IndexOf(Deadzone.maskId);
            cacheOf = new int[spots.Count];
            for (int i = 0; i < cacheOf.Length; i++) cacheOf[i] = -1;
            if (maskItem == 0) return;
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            for (int poi = 0; poi < sites.Count; poi++) PlanMasks(poi, sites[poi]);
            double now = Time.timeAsDouble;
            for (int i = 0; i < maskCaches.Count; i++)
            {
                if (restored) maskCaches[i].due = now + Random.Range(staleMinMinutes, staleMaxMinutes) * 60f;
                else ServerRollMasks(maskCaches[i]);
            }
        }

        void PlanMasks(int poi, PoiSite site)
        {
            PoiKind kind = site.info.kind;
            if (kind == PoiKind.BossArena) return;
            var barracks = new List<int>();
            var yard = new List<int>();
            var precinct = new List<int>();
            var rooms = new List<int>();
            for (int i = 0; i < spots.Count; i++)
            {
                if (spots[i].poiIndex != poi) continue;
                if (!spots[i].outdoor) rooms.Add(i);
                if (spots[i].tag == LootTag.Military) (spots[i].outdoor ? yard : barracks).Add(i);
                else if ((spots[i].tag == LootTag.Police || spots[i].tag == LootTag.Armory) && !spots[i].outdoor) precinct.Add(i);
            }
            var cache = new MaskCache { poiIndex = poi, kind = kind, layout = site.layout, center = site.info.position, reach = site.info.radius };
            if (kind == PoiKind.DeadZone)
            {
                cache.chance = 1f;
                cache.count = zoneMaskCount;
                cache.leftMin = 0.3f;
                cache.leftMax = 0.6f;
                cache.reach = Mathf.Max(cache.reach, Deadzone.radius);
                FindBodies(cache.bodies);
                cache.spots.AddRange(rooms);
            }
            else if (kind == PoiKind.Military || kind == PoiKind.Airfield || barracks.Count >= minimumBarracks)
            {
                cache.chance = militaryMaskChance;
                cache.spots.AddRange(barracks.Count >= minimumBarracks ? barracks : yard);
                if (barracks.Count > 0 && barracks.Count < minimumBarracks) cache.spots.AddRange(barracks);
            }
            else if (precinct.Count > 0)
            {
                cache.chance = policeMaskChance;
                cache.leftMin = 0.35f;
                cache.leftMax = 0.7f;
                cache.spots.AddRange(precinct);
            }
            if (cache.spots.Count == 0 && cache.bodies.Count == 0) return;
            for (int i = 0; i < cache.spots.Count; i++) cacheOf[cache.spots[i]] = maskCaches.Count;
            maskCaches.Add(cache);
        }

        static void FindBodies(List<Vector3> found)
        {
            IReadOnlyList<Deadzone.Shelter> places = Deadzone.shelters;
            for (int i = 0; i < places.Count; i++)
            {
                DeadzoneSet place = places[i].set;
                for (int k = 0; place != null && k < place.bodies.Length; k++) found.Add(places[i].World(place.bodies[k].position));
            }
        }

        void TickMasks(double now)
        {
            for (int i = 0; i < maskCaches.Count; i++)
            {
                MaskCache cache = maskCaches[i];
                if (cache.due > now) continue;
                if (PlayerNear(cache.center, cache.reach + quietRadius)) cache.due = now + 20.0;
                else ServerRollMasks(cache);
            }
        }

        public void ServerRollMasks(MaskCache cache)
        {
            if (!IsServer) return;
            double now = Time.timeAsDouble;
            for (int i = 0; i < cache.spots.Count; i++)
            {
                if (entries[cache.spots[i]].item == maskItem) ServerRoll(cache.spots[i], fillChance);
            }
            if (cache.kind == PoiKind.DeadZone) ClearChildren(bodyParent);
            freeBodies.Clear();
            freeBodies.AddRange(cache.bodies);
            for (int n = 0; n < cache.count; n++)
            {
                if (Random.value >= cache.chance) continue;
                ItemStack mask = GasMask.Used(maskItem, Random.Range(cache.leftMin, cache.leftMax));
                if (!LeaveOnBody(mask)) LeaveOnSpot(cache, mask);
            }
            cache.due = now + Random.Range(staleMinMinutes, staleMaxMinutes) * 60f;
        }

        bool LeaveOnBody(ItemStack mask)
        {
            if (freeBodies.Count == 0) return false;
            int slot = -1;
            for (int i = spots.Count; i < entries.Count && slot < 0; i++)
            {
                if (entries[i].isEmpty) slot = i;
            }
            if (slot < 0) return false;
            while (freeBodies.Count > 0)
            {
                int pick = Random.Range(0, freeBodies.Count);
                Vector3 body = freeBodies[pick];
                freeBodies.RemoveAt(pick);
                if (!BesideBody(body, out Vector3 spot)) continue;
                parents[slot] = bodyParent;
                entries[slot] = GroundLootEntry.At(spot, Random.Range(0f, 360f)).With(mask);
                return true;
            }
            return false;
        }

        static bool BesideBody(Vector3 body, out Vector3 spot)
        {
            const int solid = Layers.worldMask | Layers.defaultMask;
            spot = body;
            float start = Random.Range(0f, 360f);
            for (int k = 0; k < 24; k++)
            {
                float angle = (start + k * 45f) * Mathf.Deg2Rad;
                Vector3 point = body + new Vector3(Mathf.Sin(angle), 0f, Mathf.Cos(angle)) * (0.5f + k / 8 * 0.18f);
                if (!Physics.Raycast(point + Vector3.up * 0.55f, Vector3.down, out RaycastHit hit, 0.9f, solid, QueryTriggerInteraction.Ignore)) continue;
                if (hit.normal.y < 0.92f || Mathf.Abs(hit.point.y - body.y) > 0.22f) continue;
                if (Physics.CheckSphere(hit.point + Vector3.up * 0.22f, 0.17f, solid, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.Linecast(body + Vector3.up * 0.45f, hit.point + Vector3.up * 0.3f, solid, QueryTriggerInteraction.Ignore)) continue;
                spot = hit.point;
                return true;
            }
            return false;
        }

        void LeaveOnSpot(MaskCache cache, ItemStack mask)
        {
            if (cache.spots.Count == 0) return;
            int first = Random.Range(0, cache.spots.Count);
            int index = -1;
            for (int k = 0; k < cache.spots.Count && index < 0; k++)
            {
                int candidate = cache.spots[(first + k) % cache.spots.Count];
                if (entries[candidate].item != maskItem && !kept.Contains(candidate) && Fits(mask, spots[candidate]) && !Occupied(spots[candidate].position)) index = candidate;
            }
            if (index < 0) return;
            ClearChildren(index);
            SetStack(index, mask);
        }

        static bool Occupied(Vector3 position) => Physics.CheckSphere(position + Vector3.up * 0.3f, 0.5f, Layers.structureMask, QueryTriggerInteraction.Ignore);

        bool KeepsMask(int index) => entries[index].item == maskItem && maskItem != 0 && cacheOf[index] >= 0;

        void TouchMasks(int index)
        {
            int cache = index < cacheOf.Length ? cacheOf[index] : -1;
            if (cache < 0 && index < parents.Length && parents[index] == bodyParent) cache = maskCaches.FindIndex(item => item.kind == PoiKind.DeadZone);
            if (cache < 0 && index < spots.Count) cache = maskCaches.FindIndex(item => item.poiIndex == spots[index].poiIndex);
            if (cache >= 0) maskCaches[cache].due = Time.timeAsDouble + Random.Range(respawnMinMinutes, respawnMaxMinutes) * 60f;
        }

        public int CountMasks(MaskCache cache)
        {
            int count = 0;
            for (int i = 0; i < cache.spots.Count; i++)
            {
                if (entries[cache.spots[i]].item == maskItem) count++;
            }
            for (int i = spots.Count; cache.kind == PoiKind.DeadZone && i < entries.Count; i++)
            {
                if (parents[i] == bodyParent && entries[i].item == maskItem) count++;
            }
            return count;
        }
    }
}
