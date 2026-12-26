using UnityEngine;

namespace Ilhado
{
    public sealed class MeleeSwing
    {
        public const float contactShare = 0.45f;
        public const float restShare = 0.09f;

        public byte step;
        public int serial;
        public float elapsed;
        public float hold;
        public float length = 0.5f;
        public float contact = 0.22f;
        public bool active;
        public bool landed;
        public bool chained;
        public MeleeSurface surface;

        public float progress => active ? Mathf.Clamp01(elapsed / length) : 0f;
        public float contact01 => contact / length;
        public bool strikes => elapsed >= contact;
        public bool struck => landed && elapsed >= contact;

        public static float Contact(float duration) => Mathf.Min(0.6f, duration * 0.9f) * contactShare;

        public static float Length(float duration) => Mathf.Max(duration - restShare, Contact(duration) + 0.14f);

        public void Begin(byte next, float contactTime, float wholeTime, bool goesOn)
        {
            step = next;
            serial++;
            elapsed = 0f;
            hold = 0f;
            contact = contactTime;
            length = wholeTime;
            active = true;
            landed = false;
            chained = goesOn;
            surface = MeleeSurface.None;
        }

        public void Land(MeleeSurface hit, float pause)
        {
            if (!active || landed) return;
            landed = true;
            surface = hit;
            hold = pause;
        }

        public void Stop()
        {
            active = false;
            landed = false;
            hold = 0f;
            surface = MeleeSurface.None;
        }

        public void Tick(float dt)
        {
            if (!active) return;
            if (hold > 0f && elapsed >= contact)
            {
                hold -= dt;
                return;
            }
            float before = elapsed;
            elapsed += dt;
            if (landed && before < contact && elapsed > contact) elapsed = contact;
            if (elapsed >= length) active = false;
        }
    }
}
