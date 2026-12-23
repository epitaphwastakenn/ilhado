using UnityEngine;

namespace Ilhado
{
    public class LaserDot : MonoBehaviour
    {
        const float lensGain = 6f;

        public Transform dot;
        public LineRenderer beam;
        public float dotSize = 0.03f;
        public float dotPerMetre = 0.0058f;
        public float beamReach = 14f;
        public float range = 130f;

        readonly RaycastHit[] hits = new RaycastHit[24];

        public void Aim(Vector3 from, Vector3 direction, Vector3 emitter, Transform shooter, Camera view)
        {
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            bool landed = Trace(from, direction, shooter, out Vector3 point, out Vector3 normal);
            if (dot.gameObject.activeSelf != landed) dot.gameObject.SetActive(landed);
            if (landed)
            {
                Vector3 toEye = view.transform.position - point;
                float away = toEye.magnitude;
                float size = dotSize + away * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) * dotPerMetre * lensGain;
                dot.SetPositionAndRotation(point + normal * 0.006f + toEye / Mathf.Max(0.01f, away) * Mathf.Min(size * 1.5f, away * 0.1f), Quaternion.LookRotation(-toEye));
                dot.localScale = Vector3.one * size;
            }
            Vector3 along = point - emitter;
            float length = Mathf.Min(along.magnitude, beamReach);
            beam.SetPosition(0, emitter);
            beam.SetPosition(1, emitter + along.normalized * length);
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
