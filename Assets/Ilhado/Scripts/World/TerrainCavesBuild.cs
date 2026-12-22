using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        public bool IsCaveCollider(Collider collider) => caveRoot != null && collider != null && collider.transform.IsChildOf(caveRoot.transform);
    }
}
