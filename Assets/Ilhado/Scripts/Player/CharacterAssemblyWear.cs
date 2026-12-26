using UnityEngine;

namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        void AddBody(in CharacterWear wear, bool geared)
        {
            int start = vertexCount;
            int first = indexCount;
            Add(CharacterPartGroup.Body, 0);
            BodyCover cover = CharacterGarments.Cover(wear);
            if (!cover.any || CharacterGarments.IsCostume(wear, geared)) return;
            int kept = first;
            for (int i = first; i < indexCount; i += 3)
            {
                bool hidden = true;
                for (int k = 0; k < 3 && hidden; k++) hidden = CharacterGarments.Hides(cover, uvs[indices[i + k]], positions[indices[i + k]]);
                if (hidden) continue;
                indices[kept] = indices[i];
                indices[kept + 1] = indices[i + 1];
                indices[kept + 2] = indices[i + 2];
                kept += 3;
            }
            indexCount = kept;
            DropUnused(start, first);
        }

        void DropUnused(int start, int first)
        {
            int count = vertexCount - start;
            if (leaders.Length < count) leaders = new int[positions.Length];
            for (int i = 0; i < count; i++) leaders[i] = -1;
            for (int i = first; i < indexCount; i++) leaders[indices[i] - start] = 0;
            int next = start;
            for (int i = 0; i < count; i++)
            {
                if (leaders[i] < 0) continue;
                int from = start + i;
                leaders[i] = next;
                if (from != next)
                {
                    positions[next] = positions[from];
                    normals[next] = normals[from];
                    uvs[next] = uvs[from];
                    for (int k = 0; k < 4; k++)
                    {
                        bones[next * 4 + k] = bones[from * 4 + k];
                        weights[next * 4 + k] = weights[from * 4 + k];
                    }
                }
                next++;
            }
            for (int i = first; i < indexCount; i++) indices[i] = leaders[indices[i] - start];
            vertexCount = next;
        }

        void AddStraps(in CharacterWear wear)
        {
            int first = vertexCount;
            Add(CharacterPartGroup.Straps, wear.backpack * 2 + (wear.vest >= 0 || wear.cosmeticJacket > 0 ? 1 : 0));
            float lift = CharacterGarments.StrapLift(wear);
            if (lift <= 0f) return;
            float flank = wear.vest >= 0 ? 0.35f : 1f;
            for (int i = first; i < vertexCount; i++)
            {
                Vector3 p = positions[i];
                float across = p.x / 0.232f;
                float ahead = (p.z - 0.01f) / 0.158f;
                Vector3 away = new Vector3(across * Mathf.Abs(across) / 0.232f, 0f, ahead * Mathf.Abs(ahead) / 0.158f).normalized;
                Vector3 crest = (Vector3.up * 1.3f + away * 0.5f).normalized;
                float high = Ease(1.285f, 1.345f, p.y);
                positions[i] = p + Vector3.Slerp(away, crest, high) * (lift * Mathf.Lerp(flank, 1f, Mathf.Max(high, Mathf.Abs(away.z))));
            }
        }
    }
}
