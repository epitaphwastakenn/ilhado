using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class AbismoBell : MonoBehaviour
    {
        const float glance = 1f;
        const float gap = 2.7f;
        const int nightStrokes = 5;
        const int dayStrokes = 2;

        float reach;
        float volume;
        float timer;
        int left;
        bool wasNight;
        bool ready;

        public void Setup(float range, float level)
        {
            reach = range;
            volume = level;
            enabled = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = glance;
            if (left > 0)
            {
                left--;
                timer = gap;
                Sfx.PlayAt(SfxId.CastleBell, transform.position, volume, wasNight ? 0.86f : 1f, reach);
                return;
            }
            if (Game.world == null || !Game.worldReady) return;
            bool night = Game.world.isNight;
            if (ready && night != wasNight) left = night ? nightStrokes : dayStrokes;
            ready = true;
            wasNight = night;
        }
    }
}
