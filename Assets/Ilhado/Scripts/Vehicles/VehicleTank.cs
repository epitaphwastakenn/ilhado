using UnityEngine;

namespace Ilhado
{
    public class VehicleTank : VehicleCar
    {
        const float seenRange = 90f;

        public MeshFilter[] belts = new MeshFilter[0];
        public Mesh[] beltFrames = new Mesh[0];
        public Transform[] leftWheels = new Transform[0];
        public Transform[] rightWheels = new Transform[0];
        public float[] wheelSizes = new float[0];
        public TrailRenderer[] treads = new TrailRenderer[0];
        public float linkPitch = 0.224f;
        public float halfTrack = 1.36f;

        readonly float[] runs = new float[2];
        readonly int[] shown = { -1, -1 };
        SoundLoop clatter;

        public float LeftPace() => forwardSpeed + Vector3.Dot(spin, transform.up) * halfTrack;

        public float RightPace() => forwardSpeed - Vector3.Dot(spin, transform.up) * halfTrack;

        protected override void Animate(float step)
        {
            base.Animate(step);
            bool near = Near(seenRange);
            bool rolling = !motion.Value.Has(VehicleMotion.flagAir);
            for (int side = 0; side < 2; side++)
            {
                float pace = side == 0 ? LeftPace() : RightPace();
                if (Mathf.Abs(pace) < 0.03f) pace = 0f;
                runs[side] = Mathf.Repeat(runs[side] + pace * step, linkPitch * 1000f);
                if (!near) continue;
                Roll(side, side == 0 ? leftWheels : rightWheels);
                Belt(side);
            }
            for (int i = 0; i < treads.Length; i++)
            {
                bool marking = near && rolling && isRunnable && speed > 0.6f && OnSoil();
                if (treads[i] != null && treads[i].emitting != marking) treads[i].emitting = marking;
            }
            Clatter(near);
        }

        bool OnSoil()
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 position = transform.position;
            return terrain != null && terrain.isGenerated && position.y < terrain.GetHeight(position.x, position.z) + 0.45f && position.y > terrain.seaLevel - 0.1f;
        }

        void Roll(int side, Transform[] wheels)
        {
            for (int i = 0; i < wheels.Length; i++)
            {
                if (wheels[i] == null) continue;
                float size = i < wheelSizes.Length ? wheelSizes[i] : 0.4f;
                wheels[i].localRotation = Quaternion.Euler(Mathf.Repeat(runs[side] / Mathf.Max(0.05f, size) * Mathf.Rad2Deg, 360f), 0f, 0f);
            }
        }

        void Belt(int side)
        {
            if (side >= belts.Length || belts[side] == null || beltFrames.Length == 0) return;
            float phase = 1f - Mathf.Repeat(runs[side] / linkPitch, 1f);
            int frame = Mathf.FloorToInt(phase * beltFrames.Length) % beltFrames.Length;
            if (frame == shown[side]) return;
            shown[side] = frame;
            belts[side].sharedMesh = beltFrames[frame];
        }

        void Clatter(bool near)
        {
            if (!CombatLibrary.canRender || clatter == null && (!near || speed < 0.3f)) return;
            if (clatter == null) clatter = SoundLoop.Attach(transform, SfxId.TrackLoop, 120f);
            float pace = Mathf.Max(Mathf.Abs(LeftPace()), Mathf.Abs(RightPace()));
            float share = Mathf.Clamp01(pace / Mathf.Max(1f, topSpeed));
            clatter.Set(pace > 0.25f && isRunnable, Mathf.Lerp(0.25f, 0.85f, share), Mathf.Lerp(0.6f, 1.25f, share));
        }
    }
}
