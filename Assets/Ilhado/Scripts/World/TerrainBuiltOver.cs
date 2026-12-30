using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        const float builtMargin = 0.15f;
        const float builtReach = 2.35f;
        const float builtLift = 1.5f;
        const float builtDelay = 0.3f;
        const float dugReach = 1.9f;

        readonly Dictionary<List<CombineInstance>, GameObject> decorHolders = new Dictionary<List<CombineInstance>, GameObject>();
        readonly HashSet<int> builtCells = new HashSet<int>();
        readonly List<Vector3> builtSpots = new List<Vector3>();
        readonly List<StructurePiece> builtPieces = new List<StructurePiece>();
        readonly List<Vector3> dugSpots = new List<Vector3>();
        float builtTime;

        public void MarkBuiltOver(Vector3 position)
        {
            if (!isGenerated || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            builtSpots.Add(position);
            builtTime = Time.time + builtDelay;
            for (int i = 0; i < 4; i++) builtCells.Add(DecorCell(position.x + (i % 2 == 0 ? -builtReach : builtReach), position.z + (i < 2 ? -builtReach : builtReach)));
        }

        int DecorCell(float x, float z) => Mathf.Clamp(Mathf.FloorToInt((z - origin) / chunkSize), 0, chunkCount - 1) * chunkCount + Mathf.Clamp(Mathf.FloorToInt((x - origin) / chunkSize), 0, chunkCount - 1);

        public void ClearDecor(Vector3 position)
        {
            if (dugSpots.Contains(position)) return;
            dugSpots.Add(position);
            MarkBuiltOver(position);
            GrassField.Mow(position, Quaternion.identity, Vector2.one * 1.3f);
        }

        public void RefreshBuiltOver()
        {
            if (builtCells.Count == 0 || Time.time < builtTime) return;
            if (isGenerated && propsRoot != null)
            {
                for (int i = 0; sprigField != null && i < builtSpots.Count; i++) sprigField.Refresh(builtSpots[i], builtReach, IsBuiltOver);
                foreach (int cell in builtCells)
                {
                    for (int b = 0; b < buckets.Count; b++)
                    {
                        if (cell < buckets[b].chunks.Length) RefreshDecor(buckets[b], buckets[b].chunks[cell], false);
                        if (cell < buckets[b].loose.Length) RefreshDecor(buckets[b], buckets[b].loose[cell], true);
                    }
                }
            }
            builtCells.Clear();
            builtSpots.Clear();
        }

        void RefreshDecor(CombineBucket bucket, List<CombineInstance> instances, bool loose)
        {
            if (instances == null || !TouchesBuilt(instances)) return;
            if (decorHolders.TryGetValue(instances, out GameObject holder) && holder != null)
            {
                Mesh mesh = holder.GetComponent<MeshFilter>().sharedMesh;
                looseChunks.RemoveAll(chunk => chunk.holder == holder);
                covers.RemoveAll(cover => cover.group != null && cover.group.gameObject == holder);
                ownedAssets.Remove(mesh);
                Destroy(holder);
                Destroy(mesh);
            }
            decorHolders.Remove(instances);
            BuildCombined(bucket, instances, loose);
        }

        bool TouchesBuilt(List<CombineInstance> instances)
        {
            for (int k = 0; k < instances.Count; k++)
            {
                Matrix4x4 place = instances[k].transform;
                for (int i = 0; i < builtSpots.Count; i++)
                {
                    if (Mathf.Abs(place.m03 - builtSpots[i].x) < builtReach && Mathf.Abs(place.m23 - builtSpots[i].z) < builtReach) return true;
                }
            }
            return false;
        }

        bool IsBuiltOver(Matrix4x4 place)
        {
            for (int i = 0; i < dugSpots.Count; i++) if (Mathf.Abs(place.m03 - dugSpots[i].x) < dugReach && Mathf.Abs(place.m23 - dugSpots[i].z) < dugReach) return true;
            BuildingSystem building = Game.building;
            if (building == null || building.count == 0) return false;
            var position = new Vector3(place.m03, place.m13, place.m23);
            building.QueryNearby(position, builtReach, builtPieces);
            for (int i = 0; i < builtPieces.Count; i++)
            {
                StructurePiece piece = builtPieces[i];
                float lift = piece.transform.position.y - position.y;
                bool ramp = piece.kind == PieceKind.Ramp;
                if (!ramp && !BuildText.IsFoundation(piece.kind) || !BuildingSystem.Covers(piece, position, builtMargin)) continue;
                if (ramp) lift += BuildingSystem.RampHeight(piece, position);
                if (lift >= -0.4f && lift <= builtLift) return true;
            }
            return false;
        }
    }
}
