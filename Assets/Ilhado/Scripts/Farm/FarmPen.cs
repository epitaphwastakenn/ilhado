using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class FarmPen
    {
        public readonly HashSet<long> cells = new HashSet<long>();
        public readonly List<Vector2> spots = new List<Vector2>();
        public int id;
        public Vector3 center;
        public bool closed = true;

        public float area => spots.Count * FarmFences.cellSize * FarmFences.cellSize;

        public bool Contains(Vector3 point) => cells.Contains(FarmFences.CellOf(point.x, point.z));

        public Vector3 RandomPoint()
        {
            Vector2 spot = spots[Random.Range(0, spots.Count)];
            return new Vector3(spot.x, Game.terrain != null ? Game.terrain.GroundHeight(spot.x, spot.y, center.y + 1f) : center.y, spot.y);
        }
    }
}
