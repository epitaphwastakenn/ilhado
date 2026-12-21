using UnityEngine;

namespace Ilhado
{
    public readonly struct ItemFrame
    {
        public readonly PoiBuild b;
        public readonly Vector3 origin;
        public readonly Quaternion rotation;

        public ItemFrame(PoiBuild b, Vector3 origin, float yaw)
        {
            this.b = b;
            this.origin = origin;
            rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        public ItemFrame(PoiBuild b, Vector3 origin, Quaternion rotation)
        {
            this.b = b;
            this.origin = origin;
            this.rotation = rotation;
        }

        public Vector3 At(Vector3 local) => origin + rotation * local;

        public ItemFrame Sub(Vector3 local) => new ItemFrame(b, At(local), rotation);

        public ItemFrame Sub(Vector3 local, Quaternion turn) => new ItemFrame(b, At(local), rotation * turn);

        public PoiBuild.PieceScope Piece(Swatch swatch) => b.Piece(PartShape.Box, origin, rotation, swatch);

        public PoiBuild.PieceScope Round(Swatch swatch) => b.Piece(PartShape.Prism, origin, rotation, swatch);

        public PoiBuild.FineScope Fine() => b.Fine(origin);

        public bool Fits(Vector3 top, float radius) => b.Fits(At(top), radius);

        public void Box(Vector3 center, Vector3 size, Swatch swatch) => b.Box(At(center), rotation, size, swatch);

        public void Box(Vector3 center, Quaternion turn, Vector3 size, Swatch swatch) => b.Box(At(center), rotation * turn, size, swatch);

        public void Faces(Vector3 center, Vector3 size, Swatch swatch, int mask) => b.Faces(At(center), rotation, size, swatch, mask);

        public void Cylinder(Vector3 bottom, float radius, float height, int sides, Swatch swatch) => b.Frustum(At(bottom), radius, radius, height, sides, swatch);

        public void Frustum(Vector3 bottom, float r0, float r1, float height, int sides, Swatch swatch) => b.Frustum(At(bottom), r0, r1, height, sides, swatch);

        public void Rod(Vector3 from, Vector3 to, float radius, Swatch swatch) => b.Rod(At(from), At(to), radius, radius, 6, swatch, 0f);

        public void Blob(Vector3 center, Vector3 radii, Swatch swatch) => b.Blob(At(center), radii, 0.15f, swatch);

        public void Glow(Vector3 center, Vector3 size, Swatch swatch) => b.Glow(At(center), rotation, size, swatch);

        public void Solid(Vector3 center, Vector3 size) => b.CollideRotated(At(center), rotation, size);

        public void Solid(Vector3 center, Quaternion turn, Vector3 size) => b.CollideRotated(At(center), rotation * turn, size);
    }
}
