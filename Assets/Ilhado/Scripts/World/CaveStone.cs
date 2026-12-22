using UnityEngine;

namespace Ilhado
{
    public static class CaveStone
    {
        public const float blockSize = 1.25f;

        static Vector3 Roll(int x, int y, int z)
        {
            unchecked
            {
                uint h = (uint)x * 0x85EBCA77u ^ (uint)y * 0x9E3779B1u ^ (uint)z * 0xC2B2AE3Du;
                h ^= h >> 15;
                h *= 0x2C1B3C6Du;
                h ^= h >> 12;
                h *= 0x297A2D39u;
                h ^= h >> 15;
                return new Vector3(h & 1023u, (h >> 10) & 1023u, (h >> 20) & 1023u) / 1023f;
            }
        }

        public static Vector3Int Cell(Vector3 point)
        {
            Vector3 p = point / blockSize;
            int bx = Mathf.FloorToInt(p.x - 0.5f);
            int by = Mathf.FloorToInt(p.y - 0.5f);
            int bz = Mathf.FloorToInt(p.z - 0.5f);
            float near = 100f;
            var best = new Vector3Int(bx, by, bz);
            for (int k = 0; k < 8; k++)
            {
                var cell = new Vector3Int(bx + (k & 1), by + ((k >> 1) & 1), bz + (k >> 2));
                float squared = (p - cell - Vector3.one * 0.22f - Roll(cell.x, cell.y, cell.z) * 0.56f).sqrMagnitude;
                if (squared >= near) continue;
                near = squared;
                best = cell;
            }
            return best;
        }

        public static float Relief(float x, float y, float z)
        {
            x /= blockSize;
            y /= blockSize;
            z /= blockSize;
            int bx = Mathf.FloorToInt(x - 0.5f);
            int by = Mathf.FloorToInt(y - 0.5f);
            int bz = Mathf.FloorToInt(z - 0.5f);
            float near = 100f;
            float next = 100f;
            float first = 0f;
            float second = 0f;
            for (int k = 0; k < 8; k++)
            {
                int cx = bx + (k & 1);
                int cy = by + ((k >> 1) & 1);
                int cz = bz + (k >> 2);
                Vector3 roll = Roll(cx, cy, cz);
                float dx = x - cx - 0.22f - 0.56f * roll.x;
                float dy = y - cy - 0.22f - 0.56f * roll.y;
                float dz = z - cz - 0.22f - 0.56f * roll.z;
                float squared = dx * dx + dy * dy + dz * dz;
                if (squared >= next) continue;
                Vector3 tilt = Roll(cx + 17, cy + 17, cz + 17);
                float height = tilt.y - 0.5f + 0.9f * (dx * (tilt.x - 0.5f) + dy * (tilt.y - 0.5f) + dz * (tilt.z - 0.5f));
                if (squared < near)
                {
                    next = near;
                    second = first;
                    near = squared;
                    first = height;
                }
                else
                {
                    next = squared;
                    second = height;
                }
            }
            float edge = Mathf.Clamp01((Mathf.Sqrt(next) - Mathf.Sqrt(near)) / 0.3f);
            edge = edge * edge * (3f - 2f * edge);
            return Mathf.Lerp((first + second) * 0.5f, first, edge);
        }
    }
}
