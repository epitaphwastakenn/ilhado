using UnityEngine;

namespace Ilhado
{
    public class AbismoHum : MonoBehaviour
    {
        const float pause = 0.4f;

        SfxId sound;
        float reach;
        float volume;
        float timer;
        SoundLoop loop;

        public void Setup(SfxId id, float range, float level)
        {
            sound = id;
            reach = range;
            volume = level;
            enabled = SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = pause;
            bool near = Game.localPlayer != null && SoundSpace.Listen() && (SoundSpace.ear - transform.position).sqrMagnitude < reach * reach;
            if (loop == null)
            {
                if (!near) return;
                loop = SoundLoop.Attach(transform, sound, reach, volume);
                loop.fadeIn = 0.8f;
                loop.fadeOut = 0.8f;
            }
            loop.Set(near, volume, 1f);
        }
    }
}
