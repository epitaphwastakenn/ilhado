using UnityEngine;

namespace Ilhado
{
    public partial class TerrainGenerator
    {
        public struct SeatStyle
        {
            public float follow;
            public bool shear;
            public bool surface;
            public float sink;
        }

        public struct Seating
        {
            public bool fits;
            public Vector3 position;
            public Quaternion rotation;
            public Vector3 scale;
            public Vector2 slope;

            public Matrix4x4 matrix
            {
                get
                {
                    Matrix4x4 place = Matrix4x4.TRS(Vector3.zero, rotation, scale);
                    for (int c = 0; c < 3; c++) place[1, c] += slope.x * place[0, c] + slope.y * place[2, c];
                    place.m03 = position.x;
                    place.m13 = position.y;
                    place.m23 = position.z;
                    return place;
                }
            }
        }

        const float steepestSeat = 1.1f;
        const float seatEmbed = 0.03f;
        const float stemEmbedShare = 0.2f;
        const float bodyEmbed = 0.04f;
        const float bodyEmbedLimit = 2.5f;
        const float seatSpread = 0.4f;
        const float seatSpreadBase = 0.15f;

        static SeatStyle StanceOf(ScatterRule rule, SeatKind kind)
        {
            if (rule.combine) return new SeatStyle { follow = 1f, shear = kind == SeatKind.Stems || rule.sway, sink = rule.sink };
            return new SeatStyle { follow = rule.alignToNormal ? 1f : kind == SeatKind.Stems ? 0f : rule.tilt > 0f ? 0.3f : 0.7f, sink = rule.sink };
        }

        float SeatHeight(float x, float z, bool surface) => surface && surfaceHeights != null ? RawSurface(x, z) : GetHeight(x, z);

        Vector2 SlopeUnder(ScatterSeat seat, float x, float z, float yaw, Vector3 scale, bool surface)
        {
            float radians = yaw * Mathf.Deg2Rad;
            float cos = Mathf.Cos(radians);
            float sin = Mathf.Sin(radians);
            float sumX = 0f;
            float sumZ = 0f;
            float sumH = 0f;
            float xx = 0f;
            float zz = 0f;
            float xz = 0f;
            float xh = 0f;
            float zh = 0f;
            int count = seat.probes.Length;
            for (int i = 0; i < count; i++)
            {
                float px = seat.probes[i].x * scale.x;
                float pz = seat.probes[i].z * scale.z;
                float ox = px * cos + pz * sin;
                float oz = pz * cos - px * sin;
                float height = SeatHeight(x + ox, z + oz, surface);
                sumX += ox;
                sumZ += oz;
                sumH += height;
                xx += ox * ox;
                zz += oz * oz;
                xz += ox * oz;
                xh += ox * height;
                zh += oz * height;
            }
            float share = 1f / Mathf.Max(1, count);
            xx -= sumX * sumX * share;
            zz -= sumZ * sumZ * share;
            xz -= sumX * sumZ * share;
            xh -= sumX * sumH * share;
            zh -= sumZ * sumH * share;
            float determinant = xx * zz - xz * xz;
            if (count < 4 || determinant < 1e-5f)
            {
                Vector3 normal = GetNormal(x, z);
                return Vector2.ClampMagnitude(new Vector2(-normal.x / normal.y, -normal.z / normal.y), steepestSeat);
            }
            return Vector2.ClampMagnitude(new Vector2((xh * zz - zh * xz) / determinant, (zh * xx - xh * xz) / determinant), steepestSeat);
        }

        public Seating Settle(ScatterSeat seat, float x, float z, float yaw, Vector3 scale, SeatStyle style)
        {
            Vector2 slope = SlopeUnder(seat, x, z, yaw, scale, style.surface) * style.follow;
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            var seating = new Seating { scale = scale, slope = style.shear ? slope : Vector2.zero, rotation = style.shear ? turn : Quaternion.FromToRotation(Vector3.up, new Vector3(-slope.x, 1f, -slope.y).normalized) * turn };
            float lowest = float.MaxValue;
            float highest = float.MinValue;
            for (int i = 0; i < seat.contacts.Length; i++)
            {
                Vector3 offset = seating.rotation * Vector3.Scale(seat.contacts[i], scale);
                float level = SeatHeight(x + offset.x, z + offset.z, style.surface) - offset.y - seating.slope.x * offset.x - seating.slope.y * offset.z;
                lowest = Mathf.Min(lowest, level);
                highest = Mathf.Max(highest, level);
            }
            if (seat.contacts.Length == 0) lowest = SeatHeight(x, z, style.surface);
            highest = Mathf.Max(highest, SeatHeight(x, z, style.surface));
            float tall = seat.height * scale.y;
            bool body = seat.kind == SeatKind.Body;
            seating.fits = !body || highest - lowest < tall * seatSpread + seatSpreadBase;
            float embed = body ? seatEmbed + bodyEmbed * Mathf.Min(bodyEmbedLimit, tall) + style.sink * 0.5f * scale.y : Mathf.Min(seatEmbed + style.sink, tall * stemEmbedShare);
            seating.position = new Vector3(x, lowest - embed, z);
            return seating;
        }
    }
}
