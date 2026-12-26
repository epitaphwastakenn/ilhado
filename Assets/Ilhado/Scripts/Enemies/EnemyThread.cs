using UnityEngine;

namespace Ilhado
{
    public class EnemyThread : MonoBehaviour
    {
        const int stops = 18;

        static readonly Vector3[] points = new Vector3[stops];

        public LineRenderer core;
        public LineRenderer haze;
        public ParticleSystem motes;
        public ParticleSystem balm;
        public float sag = 0.55f;
        public float width = 0.07f;

        float shown;
        float clock;
        Vector3 from;
        Vector3 to;
        float snap;

        public bool isShown => shown > 0.01f;

        public void Hide()
        {
            shown = 0f;
            snap = 0f;
            core.enabled = false;
            haze.enabled = false;
            Stop(motes);
            Stop(balm);
        }

        public void Drive(bool active, Vector3 start, Vector3 end, float girth, float dt)
        {
            clock += dt;
            if (active)
            {
                from = start;
                to = end;
                snap = 0f;
                shown = Mathf.MoveTowards(shown, 1f, dt * 2.6f);
            }
            else
            {
                if (shown <= 0f)
                {
                    if (core.enabled) Hide();
                    return;
                }
                snap += dt;
                from = Vector3.Lerp(from, start, 0.5f);
                shown = Mathf.MoveTowards(shown, 0f, dt * 4.5f);
            }
            bool visible = shown > 0.01f;
            core.enabled = visible;
            haze.enabled = visible;
            if (!visible)
            {
                Hide();
                return;
            }
            Draw();
            Flow(motes, active && shown > 0.7f);
            Flow(balm, active && shown > 0.9f);
            if (balm != null)
            {
                balm.transform.position = to + Vector3.down * (girth * 0.55f);
                ParticleSystem.ShapeModule shape = balm.shape;
                shape.radius = Mathf.Max(0.3f, girth * 0.75f);
            }
            if (motes == null) return;
            Vector3 way = to - from;
            motes.transform.SetPositionAndRotation(from, Quaternion.LookRotation(way.sqrMagnitude > 0.01f ? way : Vector3.up));
            ParticleSystem.MainModule main = motes.main;
            main.startSpeed = way.magnitude / Mathf.Max(0.05f, main.startLifetime.constantMax);
        }

        void Draw()
        {
            Vector3 way = to - from;
            float length = way.magnitude;
            Vector3 aside = Vector3.Cross(way, Vector3.up).normalized;
            float reach = Mathf.SmoothStep(0f, 1f, shown);
            float whip = snap > 0f ? Mathf.Exp(-snap * 5f) * Mathf.Sin(snap * 40f) * 0.8f : 0f;
            for (int i = 0; i < stops; i++)
            {
                float t = i / (float)(stops - 1);
                float along = snap > 0f ? t * reach : Mathf.Min(t, reach);
                float belly = 4f * t * (1f - t);
                float wave = Mathf.Sin(t * 13f - clock * 9f) * 0.055f + Mathf.Sin(t * 5f + clock * 3.1f) * 0.09f;
                points[i] = from + way * along + Vector3.down * (belly * Mathf.Min(sag, length * 0.07f)) + (aside * wave + Vector3.up * (wave * 0.6f + whip)) * belly;
            }
            core.SetPositions(points);
            haze.SetPositions(points);
            float pulse = 1f + 0.22f * Mathf.Sin(clock * 12f);
            core.widthMultiplier = width * pulse * Mathf.Lerp(0.3f, 1f, shown);
            haze.widthMultiplier = width * 4.2f * (2f - pulse) * shown;
        }

        static void Flow(ParticleSystem system, bool on)
        {
            if (system == null || system.isEmitting == on) return;
            if (on) system.Play(true);
            else system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        static void Stop(ParticleSystem system)
        {
            if (system != null && system.isEmitting) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
