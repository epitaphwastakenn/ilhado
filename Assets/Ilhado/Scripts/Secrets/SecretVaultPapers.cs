using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public struct PlacedPaper : INetworkSerializeByMemcpy, IEquatable<PlacedPaper>
    {
        public int paper;
        public Vector3 position;
        public float yaw;

        public string id => paper >= 0 && paper < SecretPapers.all.Length ? SecretPapers.all[paper].id : string.Empty;

        public bool Equals(PlacedPaper other) => paper == other.paper && position == other.position && yaw == other.yaw;
    }

    public partial class SecretVault
    {
        [Serializable]
        class SavedPaper
        {
            public string id;
            public Vector3 position;
            public float yaw;
        }

        const int solidMask = Layers.worldMask | Layers.defaultMask;
        const int placeSteps = 5;
        const float smallestTop = 0.45f;
        const float paperGap = 30f;
        const float tightGap = 12f;
        const float nearestGap = 4f;
        const float prepareReach = 14f;

        [NonSerialized] public NetworkList<PlacedPaper> placed = new NetworkList<PlacedPaper>();

        readonly List<PlacedPaper> drawn = new List<PlacedPaper>();
        readonly List<GameObject> drawnViews = new List<GameObject>();
        SavedPaper[] savedPapers;
        bool papersDirty;

        void OnPlacedChanged(NetworkListEvent<PlacedPaper> change) => papersDirty = true;

        void ClearPaperViews()
        {
            for (int i = 0; i < drawnViews.Count; i++) if (drawnViews[i] != null) Destroy(drawnViews[i]);
            drawnViews.Clear();
            drawn.Clear();
            papersDirty = true;
        }

        void ShowPlaced()
        {
            if (!papersDirty || root == null || SecretLibrary.instance == null) return;
            papersDirty = false;
            for (int i = drawn.Count - 1; i >= 0; i--)
            {
                if (placed.IndexOf(drawn[i]) >= 0) continue;
                if (drawnViews[i] != null) Destroy(drawnViews[i]);
                drawnViews.RemoveAt(i);
                drawn.RemoveAt(i);
            }
            for (int i = 0; i < placed.Count; i++)
            {
                PlacedPaper paper = placed[i];
                if (drawn.Contains(paper)) continue;
                drawn.Add(paper);
                drawnViews.Add(Lay(SecretLibrary.instance, paper.id, paper.position, paper.yaw, false));
            }
        }

        void PrepareNear(Vector3 eye)
        {
            if (Game.ui == null || Game.ui.headless) return;
            for (int i = 0; i < drawn.Count; i++) if ((drawn[i].position - eye).sqrMagnitude < prepareReach * prepareReach) PaperSheet.Prepare(SecretPapers.Find(drawn[i].id));
            for (int i = 0; i < SecretSpots.papers.Count; i++) if ((SecretSpots.papers[i].position - eye).sqrMagnitude < prepareReach * prepareReach) PaperSheet.Prepare(SecretPapers.Find(SecretSpots.papers[i].tone));
        }

        void StartPapers(GroundLoot loot)
        {
            placed.Clear();
            bool known = savedPapers != null;
            for (int i = 0; known && loot.wasRestored && i < savedPapers.Length; i++)
            {
                SavedPaper saved = savedPapers[i];
                int paper = SecretPapers.IndexOf(saved.id);
                int spot = paper >= 0 && Belongs(SecretPapers.all[paper]) ? SpotAt(loot, saved.position) : -1;
                if (spot < 0) continue;
                loot.ServerKeep(spot);
                placed.Add(new PlacedPaper { paper = paper, position = saved.position, yaw = saved.yaw });
            }
            savedPapers = null;
            PlantPapers(loot, !known);
        }

        static int SpotAt(GroundLoot loot, Vector3 position)
        {
            int best = -1;
            float closest = 0.04f;
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                float distance = (loot.serverSpots[i].position - position).sqrMagnitude;
                if (distance >= closest) continue;
                closest = distance;
                best = i;
            }
            return best;
        }

        static bool Belongs(PaperInfo info) => info.place != null && Array.IndexOf(info.place.maps, Game.world.map.biome) >= 0 && (!info.place.zone || Deadzone.exists) && !SecretSpots.HasPaper(info.id);

        bool IsPlaced(int paper)
        {
            for (int i = 0; i < placed.Count; i++) if (placed[i].paper == paper) return true;
            return false;
        }

        void RenewPapers(GroundLoot loot)
        {
            for (int i = placed.Count - 1; i >= 0; i--)
            {
                PlacedPaper paper = placed[i];
                if (PlayerNear(paper.position, cityQuiet)) continue;
                int spot = SpotAt(loot, paper.position);
                PaperPlace place = SecretPapers.all[paper.paper].place;
                bool stays = place != null && place.chance >= 1f && spot >= 0 && !loot.IsBuiltOver(spot);
                if (stays) continue;
                loot.ServerRelease(spot);
                placed.RemoveAt(i);
            }
            PlantPapers(loot, true);
        }

        void PlantPapers(GroundLoot loot, bool draw)
        {
            for (int i = 0; i < SecretPapers.all.Length; i++)
            {
                PaperInfo info = SecretPapers.all[i];
                if (!Belongs(info) || IsPlaced(i)) continue;
                bool certain = info.place.chance >= 1f;
                if (!certain && (!draw || Random.value >= info.place.chance)) continue;
                if (!PlantPaper(loot, i, certain ? 0 : Random.Range(1, int.MaxValue))) Debug.LogWarning("[Segredos] Documento sem lugar neste mundo: " + info.id);
            }
        }

        static int Signature(string id)
        {
            int hash = 17;
            for (int i = 0; i < id.Length; i++) hash = WorldNoise.Combine(hash, id[i]);
            return hash;
        }

        bool PlantPaper(GroundLoot loot, int paper, int turn)
        {
            PaperInfo info = SecretPapers.all[paper];
            var random = new System.Random(WorldNoise.Combine(WorldNoise.Combine(Game.world.seed.Value, Signature(info.id)), turn));
            for (int round = 0; round < placeSteps * 2; round++)
            {
                int step = round / 2;
                bool raised = round % 2 == 0;
                choices.Clear();
                for (int i = 0; i < loot.serverSpots.Count; i++) if (loot.serverSpots[i].raised == raised && Suits(loot, i, info.place, step)) choices.Add(i);
                while (choices.Count > 0)
                {
                    int pick = random.Next(choices.Count);
                    int spot = choices[pick];
                    choices.RemoveAt(pick);
                    LootSpot place = loot.serverSpots[spot];
                    if (!Settle(ref place, out float height)) continue;
                    loot.ServerKeep(spot);
                    placed.Add(new PlacedPaper { paper = paper, position = new Vector3(place.position.x, height + 0.004f, place.position.z), yaw = place.yaw });
                    return true;
                }
            }
            return false;
        }

        bool Suits(GroundLoot loot, int index, PaperPlace place, int step)
        {
            LootSpot spot = loot.serverSpots[index];
            if (spot.raised && spot.space < smallestTop || spot.outdoor && (step == 0 || step >= 3)) return false;
            if (Deadzone.Contains(spot.position, 0f) != place.zone) return false;
            IReadOnlyList<PoiSite> sites = Game.pois.siteList;
            bool known = spot.poiIndex >= 0 && spot.poiIndex < sites.Count;
            bool named = place.sites.Length == 0 || known && Named(sites[spot.poiIndex].info.name, place.sites);
            bool kind = place.zone || place.kinds.Length == 0 || known && Array.IndexOf(place.kinds, sites[spot.poiIndex].info.kind) >= 0;
            bool tag = place.tags.Length == 0 || Array.IndexOf(place.tags, spot.tag) >= 0;
            bool fits = step switch
            {
                0 => named && kind && tag,
                1 => named && kind && tag,
                2 => named && kind,
                3 => tag,
                _ => true
            };
            if (!fits || loot.IsKept(index) || IsCard(loot.entries[index].item) || PlayerNear(spot.position, cityQuiet)) return false;
            float gap = step >= 3 ? nearestGap : place.zone || place.sites.Length > 0 ? tightGap : paperGap;
            for (int i = 0; i < placed.Count; i++) if ((placed[i].position - spot.position).sqrMagnitude < gap * gap) return false;
            for (int i = 0; i < SecretSpots.papers.Count; i++) if ((SecretSpots.papers[i].position - spot.position).sqrMagnitude < nearestGap * nearestGap) return false;
            for (int i = 0; i < doors.Count; i++) if (doors[i].IsInside(spot.position)) return false;
            return ((Vector3)bulletin.Value - spot.position).sqrMagnitude > 1f && !loot.IsBuiltOver(index);
        }

        static bool Named(string name, string[] wanted)
        {
            for (int i = 0; i < wanted.Length; i++) if (!string.IsNullOrEmpty(name) && name.IndexOf(wanted[i], StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        static bool Settle(ref LootSpot spot, out float height)
        {
            float start = spot.yaw;
            for (int i = 0; i < 4; i++)
            {
                spot.yaw = Mathf.Repeat(start + i / 2 * 90f + i % 2 * 180f, 360f);
                Vector3 reader = Quaternion.Euler(0f, spot.yaw, 0f) * Vector3.back;
                bool clear = !Physics.Raycast(spot.position + Vector3.up * 0.2f, reader, 0.8f, solidMask, QueryTriggerInteraction.Ignore) && !Physics.CheckSphere(spot.position + reader * 0.8f + Vector3.up * 0.6f, 0.2f, solidMask, QueryTriggerInteraction.Ignore);
                if (clear && Rests(spot, out height)) return true;
            }
            height = 0f;
            return false;
        }

        static bool Rests(LootSpot spot, out float height)
        {
            Quaternion facing = Quaternion.Euler(0f, spot.yaw, 0f);
            float low = float.MaxValue;
            height = float.MinValue;
            for (int i = 0; i < 5; i++)
            {
                Vector3 offset = i == 4 ? Vector3.zero : new Vector3(i % 2 == 0 ? -0.14f : 0.14f, 0f, i < 2 ? -0.18f : 0.18f);
                if (!Physics.Raycast(spot.position + facing * offset + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 0.3f, solidMask, QueryTriggerInteraction.Ignore)) return false;
                low = Mathf.Min(low, hit.point.y);
                height = Mathf.Max(height, hit.point.y);
            }
            if (height - low > 0.03f || Mathf.Abs(height - spot.position.y) > 0.08f) return false;
            return !Physics.CheckBox(new Vector3(spot.position.x, height + 0.14f, spot.position.z), new Vector3(0.14f, 0.08f, 0.18f), facing, solidMask | Layers.structureMask, QueryTriggerInteraction.Ignore);
        }

        SavedPaper[] CapturePapers()
        {
            var saved = new SavedPaper[placed.Count];
            for (int i = 0; i < saved.Length; i++) saved[i] = new SavedPaper { id = placed[i].id, position = placed[i].position, yaw = placed[i].yaw };
            return saved;
        }
    }
}
