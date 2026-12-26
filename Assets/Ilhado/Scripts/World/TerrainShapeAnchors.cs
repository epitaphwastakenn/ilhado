using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct TerrainAnchor
    {
        public Vector2 position;
        public Vector2 inward;
        public float coreHeight;
        public float coreDistance;
    }

    public sealed partial class TerrainShape
    {
        readonly List<TerrainAnchor> anchors = new List<TerrainAnchor>();

        public IReadOnlyList<TerrainAnchor> caveAnchors
        {
            get
            {
                if (biome == Biome.Cavern && anchors.Count == 0) CavernAnchors();
                return anchors;
            }
        }

        void BuildAnchors()
        {
            for (int r = 0; r < ridges.Count; r++)
            {
                Ridge ridge = ridges[r];
                Spine spine = ridge.spine;
                for (float along = spine.length * 0.15f; along <= spine.length * 0.85f; along += 70f)
                {
                    int index = IndexAt(spine, along);
                    if (ridge.crest[index] < 35f) continue;
                    Vector2 tangent = (spine.points[index + 1] - spine.points[index]).normalized;
                    var normal = new Vector2(-tangent.y, tangent.x);
                    float reach = ridge.width[index] * 0.6f;
                    AddAnchor(spine.points[index] + normal * reach, -normal, ridge.crest[index], reach);
                    AddAnchor(spine.points[index] - normal * reach, normal, ridge.crest[index], reach);
                }
            }
            for (int m = 0; m < massifs.Count; m++)
            {
                Massif massif = massifs[m];
                for (int k = 0; k < 8; k++)
                {
                    Vector2 direction = Polar(k * Mathf.PI * 0.25f + massif.phase, 1f);
                    float reach = massif.radius * 0.55f;
                    AddAnchor(massif.center + direction * reach, -direction, massif.height, reach);
                }
            }
            for (int p = 0; p < plateaus.Count; p++)
            {
                Plateau plateau = plateaus[p];
                if (plateau.height < 20f) continue;
                for (int k = 0; k < 8; k++)
                {
                    Vector2 direction = Polar(k * Mathf.PI * 0.25f + plateau.phase, 1f);
                    float reach = plateau.radius + plateau.cliffWidth + 4f;
                    AddAnchor(plateau.center + direction * reach, -direction, plateau.height, reach);
                }
            }
        }

        void AddAnchor(Vector2 position, Vector2 inward, float coreHeight, float coreDistance)
        {
            if (position.magnitude > islandRadius * 0.9f) return;
            anchors.Add(new TerrainAnchor { position = position, inward = inward.normalized, coreHeight = coreHeight, coreDistance = coreDistance });
        }

        static int IndexAt(Spine spine, float along)
        {
            for (int i = 0; i < spine.points.Length - 2; i++)
            {
                if (spine.along[i + 1] >= along) return i;
            }
            return spine.points.Length - 2;
        }
    }
}
