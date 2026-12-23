using UnityEngine;

namespace Ilhado
{
    public class VehicleFarm : VehicleCar
    {
        public GameObject beaconOn;
        public Light beaconLight;
        public float beaconRate = 1.5f;
        public float beaconPower = 3.2f;

        const float bellySpeed = 0.5f;
        const float bellySeconds = 1.6f;
        const float bellyHop = 4.2f;

        float bellyTime;

        protected virtual bool alerting => engineOn;

        protected override void Simulate()
        {
            base.Simulate();
            float push = isDriven && canRun ? input.move.y : 0f;
            bool stranded = Mathf.Abs(push) > 0.4f && groundedWheels < wheels.Length && !isTipped && !isTowed && body.linearVelocity.sqrMagnitude < bellySpeed * bellySpeed;
            bellyTime = stranded ? bellyTime + dt : Mathf.Max(0f, bellyTime - dt * 0.5f);
            if (bellyTime < bellySeconds) return;
            bellyTime = bellySeconds * 0.5f;
            Vector3 way = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized * Mathf.Sign(push);
            body.AddForce(Vector3.up * bellyHop + way * 1.8f, ForceMode.VelocityChange);
            Rattle(0.35f);
        }

        protected override void Animate(float step)
        {
            base.Animate(step);
            bool on = isRunnable && alerting && Near(160f);
            float beat = on ? Mathf.Repeat(Time.time * beaconRate + NetworkObjectId * 0.37f, 1f) : 1f;
            Reveal(beaconOn, beat < 0.55f);
            if (beaconLight == null) return;
            bool lit = beat < 0.55f && Near(60f);
            if (beaconLight.enabled != lit) beaconLight.enabled = lit;
            if (lit) beaconLight.intensity = beaconPower * Mathf.Sin(beat / 0.55f * Mathf.PI);
        }

        protected static void Reveal(GameObject part, bool visible)
        {
            if (part != null && part.activeSelf != visible) part.SetActive(visible);
        }
    }
}
