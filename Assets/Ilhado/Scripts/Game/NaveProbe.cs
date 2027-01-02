using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(500)]
    public class NaveProbe : MonoBehaviour
    {
        public VehicleBoat boat;
        public PlayerAgent rider;
        public float jump;
        public float lift;
        public float slip;
        public int samples;
        public int rough;
        public int slips;
        public float jumpFrame;

        Vector3 place;
        Vector3 pace;
        Vector3 seat;

        public static NaveProbe Begin(VehicleBoat boat, PlayerAgent rider)
        {
            var probe = new GameObject("Sonda").AddComponent<NaveProbe>();
            probe.boat = boat;
            probe.rider = rider;
            return probe;
        }

        void LateUpdate()
        {
            if (boat == null || Time.deltaTime <= 0f) return;
            Vector3 next = (boat.transform.position - place) / Time.deltaTime;
            if (samples > 2)
            {
                float leap = (next - pace).magnitude;
                if (leap > jump) jumpFrame = Time.deltaTime;
                jump = Mathf.Max(jump, leap);
                if (leap > 1.5f) rough++;
            }
            place = boat.transform.position;
            pace = next;
            samples++;
            if (rider == null || rider.model == null) return;
            Vector3 local = boat.transform.InverseTransformPoint(rider.model.transform.position);
            if (samples > 2)
            {
                lift = Mathf.Max(lift, Mathf.Abs(local.y - seat.y));
                slip = Mathf.Max(slip, (local - seat).magnitude);
                if ((local - seat).magnitude > 0.2f) slips++;
            }
            seat = local;
        }
    }
}
