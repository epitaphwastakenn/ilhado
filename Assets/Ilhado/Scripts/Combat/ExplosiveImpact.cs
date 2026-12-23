using UnityEngine;

namespace Ilhado
{
    public partial class Explosive
    {
        const float impactRadius = 0.06f;
        const float impactFuse = 12f;

        bool impact;
        Vector3 sweepFrom;
        Transform launcherRoot;
        RaycastHit[] impactHits;

        public void ArmImpact(Transform shooter)
        {
            impact = true;
            fuseTime = impactFuse;
            launcherRoot = shooter;
            impactHits = new RaycastHit[24];
        }

        void BeginImpact()
        {
            sweepFrom = transform.position;
            if (impact && body != null) body.detectCollisions = false;
        }

        bool Touches()
        {
            Vector3 travel = transform.position - sweepFrom;
            float distance = travel.magnitude;
            if (distance < 0.001f) return false;
            Vector3 direction = travel / distance;
            int count = Physics.SphereCastNonAlloc(sweepFrom, impactRadius, direction, impactHits, distance + impactRadius, Layers.shootMask, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                if (impactHits[i].distance < best && !Ignored(impactHits[i].collider)) best = impactHits[i].distance;
            }
            if (best == float.MaxValue)
            {
                sweepFrom = transform.position;
                return false;
            }
            transform.position = sweepFrom + direction * Mathf.Max(0f, best - impactRadius);
            return true;
        }

        bool Ignored(Collider other) => other.transform.IsChildOf(transform) || launcherRoot != null && (other.transform.IsChildOf(launcherRoot) || Vehicle.Carries(other, launcherRoot));
    }
}
