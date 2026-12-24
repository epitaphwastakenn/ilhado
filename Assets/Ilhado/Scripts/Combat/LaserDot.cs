using UnityEngine;

namespace Ilhado
{
    public class LaserDot : MonoBehaviour
    {
        const float lensGain = 2.2f;
        const float ownGain = 4f;
        const float ownFrom = 35f;
        const float ownTo = 120f;
        const float othersFrom = 14f;
        const float othersTo = 60f;
        const float eyeNear = 0.8f;
        const float eyeFar = 2.6f;
        const float beamFrom = 6f;
        const float beamTo = 26f;
        const float rainLoss = 0.028f;

        static readonly int fadeId = Shader.PropertyToID("_Fade");

        public Transform dot;
        public LineRenderer beam;
        public float dotSize = 0.022f;
        public float dotPerMetre = 0.0058f;
        public float beamReach = 3f;
        public float range = 130f;

        readonly RaycastHit[] hits = new RaycastHit[24];
        MaterialPropertyBlock look;
        Renderer dotRenderer;

        public float dotStrength { get; private set; }
        public float beamStrength { get; private set; }

        public void Aim(Vector3 from, Vector3 direction, Vector3 emitter, Transform shooter, Camera view)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            bool own = Game.localPlayer != null && shooter == Game.localPlayer.transform;
            bool landed = Trace(from, direction, shooter, out Vector3 point, out Vector3 normal);
            Vector3 eye = view.transform.position;
            Vector3 toEye = eye - point;
            float away = toEye.magnitude;
            Vector3 along = point - emitter;
            float reach = along.magnitude;
            Vector3 way = along / Mathf.Max(0.001f, reach);
            float shooterAway = Vector3.Distance(eye, emitter);
            dotStrength = landed ? Clear(away, reach) * (own ? Fade(ownFrom, ownTo, away) : Fade(othersFrom, othersTo, Mathf.Max(away, shooterAway)) * (1f - Fade(eyeNear, eyeFar, away))) : 0f;
            bool shown = dotStrength > 0.01f;
            if (dot.gameObject.activeSelf != shown) dot.gameObject.SetActive(shown);
            if (shown)
            {
                float size = dotSize + away * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) * dotPerMetre * (own ? ownGain : lensGain);
                dot.SetPositionAndRotation(point + normal * 0.006f + toEye / Mathf.Max(0.01f, away) * Mathf.Min(size * 1.5f, away * 0.1f), Quaternion.LookRotation(-toEye));
                dot.localScale = Vector3.one * size;
                if (dotRenderer == null) dotRenderer = dot.GetComponent<Renderer>();
                Paint(dotRenderer, dotStrength);
            }
            float headOn = Vector3.Dot(way, (eye - emitter) / Mathf.Max(0.001f, shooterAway));
            beamStrength = Clear(shooterAway, 0f) * Fade(beamFrom, beamTo, shooterAway) * (own ? 1f : Fade(0.8f, 0.97f, headOn));
            bool lit = beamStrength > 0.01f;
            if (beam.enabled != lit) beam.enabled = lit;
            if (!lit) return;
            beam.SetPosition(0, emitter);
            beam.SetPosition(1, emitter + way * Mathf.Min(reach, beamReach));
            Paint(beam, beamStrength);
        }

        void Paint(Renderer target, float strength)
        {
            look ??= new MaterialPropertyBlock();
            look.SetFloat(fadeId, strength);
            target.SetPropertyBlock(look);
        }

        static float Fade(float from, float to, float value) => 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, value));

        static float Clear(float away, float reach)
        {
            float haze = RenderSettings.fog ? RenderSettings.fogDensity * away : 0f;
            float rain = Weather.isRaining ? Weather.intensity01 * Weather.exposure01 * rainLoss * (away + reach * 0.5f) : 0f;
            return Mathf.Exp(-haze * haze * 1.6f - rain);
        }

        public void Hide()
        {
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }

        bool Trace(Vector3 from, Vector3 direction, Transform shooter, out Vector3 point, out Vector3 normal)
        {
            int count = Physics.RaycastNonAlloc(from, direction, hits, range, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = range;
            normal = -direction;
            bool landed = false;
            for (int i = 0; i < count; i++)
            {
                Collider other = hits[i].collider;
                if (hits[i].distance >= best || other.transform.IsChildOf(shooter) || Vehicle.Carries(other, shooter)) continue;
                best = hits[i].distance;
                normal = hits[i].normal;
                landed = true;
            }
            point = from + direction * best;
            return landed;
        }
    }
}
