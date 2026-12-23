using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(30)]
    [DisallowMultipleComponent]
    public class TowRope : MonoBehaviour
    {
        const float parkedLength = 0.42f;
        const float idleLength = 2.1f;
        const float strapDrop = 0.62f;

        public VehicleHeliCarga heli;
        public Transform hook;
        public Transform rope;
        public Transform[] straps = new Transform[0];

        Vector3 tip;
        Vector3 speed;
        float length = parkedLength;
        bool known;
        bool strapped = true;

        void LateUpdate()
        {
            if (heli == null || !heli.IsSpawned || heli.winch == null) return;
            float step = Mathf.Min(Time.deltaTime, 0.05f);
            Vector3 top = heli.winch.position;
            Vehicle cargo = heli.cargo;
            if (cargo != null) Carry(top, cargo);
            else Dangle(top, step);
            Lay(rope, top, tip);
            if (hook == null) return;
            Vector3 way = top - tip;
            Quaternion upright = way.sqrMagnitude > 0.0001f ? Quaternion.FromToRotation(Vector3.up, way.normalized) : Quaternion.identity;
            hook.SetPositionAndRotation(tip, upright * Quaternion.Euler(0f, heli.transform.eulerAngles.y, 0f));
        }

        void Carry(Vector3 top, Vehicle cargo)
        {
            Vector3 roof = cargo.roofPoint;
            Vector3 way = top - roof;
            float distance = way.magnitude;
            tip = roof + way * (distance > 0.01f ? Mathf.Min(1.9f, distance * 0.5f) / distance : 0f);
            speed = cargo.velocity;
            length = Vector3.Distance(top, tip);
            known = true;
            Vector3 grip = hook != null ? tip - hook.up * strapDrop : tip;
            Vector3 half = cargo.shape.extents;
            float wide = Mathf.Min(half.x * 0.86f, 1.5f);
            float along = Mathf.Min(half.z * 0.62f, 2.2f);
            for (int i = 0; i < straps.Length; i++)
            {
                Vector3 corner = cargo.shape.center + new Vector3((i & 1) == 0 ? -wide : wide, half.y - 0.06f, (i & 2) == 0 ? along : -along);
                Lay(straps[i], grip, cargo.transform.TransformPoint(corner));
            }
            Strap(true);
        }

        void Dangle(Vector3 top, float step)
        {
            Strap(false);
            float wanted = heli.isLandedShown ? parkedLength : idleLength;
            Vehicle target = heli.target;
            if (target != null) wanted = Mathf.Clamp(top.y - target.roofPoint.y - 1.1f, parkedLength, heli.longest);
            length = Mathf.MoveTowards(length, wanted, step * 7f);
            if (!known || (tip - top).sqrMagnitude > 900f)
            {
                known = true;
                tip = top + Vector3.down * length;
                speed = heli.velocity;
            }
            speed += Vector3.down * (9.81f * step);
            speed -= speed * Mathf.Clamp01(0.35f * step);
            speed = Vector3.Lerp(speed, heli.velocity + Vector3.Project(speed - heli.velocity, tip - top), 1f - Mathf.Exp(-1.3f * step));
            Vector3 next = tip + speed * step;
            Vector3 way = next - top;
            next = top + (way.sqrMagnitude > 0.0001f ? way.normalized : Vector3.down) * length;
            if (step > 0.0001f) speed = Vector3.ClampMagnitude((next - tip) / step, 70f);
            tip = next;
        }

        void Strap(bool on)
        {
            if (strapped == on) return;
            strapped = on;
            for (int i = 0; i < straps.Length; i++)
            {
                if (straps[i] != null) straps[i].gameObject.SetActive(on);
            }
        }

        static void Lay(Transform line, Vector3 from, Vector3 to)
        {
            if (line == null) return;
            Vector3 way = to - from;
            float reach = way.magnitude;
            line.SetPositionAndRotation(from, reach > 0.001f ? Quaternion.FromToRotation(Vector3.down, way / reach) : Quaternion.identity);
            line.localScale = new Vector3(1f, Mathf.Max(0.01f, reach), 1f);
        }
    }
}
