using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class MeshKit
    {
        public void CopyTo(List<Vector3> points, List<Vector3> directions, List<Vector2> paints, List<int> order)
        {
            int start = points.Count;
            points.AddRange(vertices);
            directions.AddRange(normals);
            paints.AddRange(uvs);
            for (int i = 0; i < indices.Count; i++) order.Add(start + indices[i]);
        }
    }
}
