using UnityEngine;

namespace Ilhado
{
    public sealed class EnclosureProbe
    {
        const int roofRays = 7;
        const int wallRays = 8;
        const float roofReach = 14f;
        const float wallReach = 16f;
        const float interval = 0.3f;
        const float adaptation = 0.9f;

        readonly Vector3[] directions = new Vector3[roofRays + wallRays];
        float timer;

        public float indoor { get; private set; }
        public float target { get; private set; }
        public float roofCover { get; private set; }
        public float wallCover { get; private set; }

        public EnclosureProbe()
        {
            directions[0] = Vector3.up;
            for (int i = 1; i < roofRays; i++) directions[i] = Direction(i * 60f, 52f);
            for (int i = 0; i < wallRays; i++) directions[roofRays + i] = Direction(i * 45f + 11f, 6f);
        }

        public void Tick(Vector3 eye, bool active, float dt)
        {
            timer -= dt;
            if (!active)
            {
                target = 0f;
                timer = 0f;
            }
            else if (timer <= 0f)
            {
                timer = interval;
                Sample(eye);
            }
            indoor = Mathf.MoveTowards(indoor, target, dt * adaptation);
        }

        void Sample(Vector3 eye)
        {
            float roof = 0f;
            float walls = 0f;
            for (int i = 0; i < directions.Length; i++)
            {
                bool overhead = i < roofRays;
                if (!Physics.Raycast(eye, directions[i], overhead ? roofReach : wallReach, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (!overhead) walls += 1f;
                else roof += i == 0 ? 2f : 1f;
            }
            roofCover = roof / (roofRays + 1f);
            wallCover = walls / wallRays;
            target = TerrainShape.SmoothStep01((roofCover - 0.45f) / 0.35f) * TerrainShape.SmoothStep01((wallCover - 0.3f) / 0.35f);
        }

        static Vector3 Direction(float yaw, float elevation) => Quaternion.Euler(-elevation, yaw, 0f) * Vector3.forward;
    }
}
