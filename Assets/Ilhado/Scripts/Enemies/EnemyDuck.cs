using UnityEngine;

namespace Ilhado
{
    public partial class Enemy
    {
        const float tallBody = 1.72f;
        const float duckedHeight = 1.55f;
        const float duckReach = 0.55f;
        const float duckHold = 0.3f;

        float duckTimer;
        bool ducking;

        void Duck(Vector3 position, Vector3 step, float dt)
        {
            if (height <= tallBody || Game.terrain == null || !Game.terrain.hasCeiling) return;
            if (!ducking && Mathf.Abs(controller.height - height) > 0.02f) return;
            Vector3 way = Flat(step);
            Vector3 ahead = way.sqrMagnitude > 0.000001f ? way.normalized * duckReach : Vector3.zero;
            if (LowRoof(position) || LowRoof(position + ahead)) duckTimer = duckHold;
            else duckTimer -= dt;
            bool wanted = duckTimer > 0f;
            if (wanted == ducking) return;
            ducking = wanted;
            controller.height = ducking ? duckedHeight : height;
            controller.center = Vector3.up * (controller.height * 0.5f);
        }

        bool LowRoof(Vector3 foot) => Physics.Raycast(foot + Vector3.up * (duckedHeight * 0.6f), Vector3.up, height - duckedHeight * 0.6f + 0.14f, Layers.worldMask, QueryTriggerInteraction.Ignore);
    }
}
