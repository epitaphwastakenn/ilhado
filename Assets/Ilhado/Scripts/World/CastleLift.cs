using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-120)]
    [NoAutoStaticsCleanup]
    public class CastleLift : MonoBehaviour
    {
        const float speed = 1.9f;
        const float bed = 0.14f;
        const float headroom = 2f;
        const float shoveSpeed = 3.2f;

        public static readonly List<CastleLift> all = new List<CastleLift>();

        public float halfWidth = 1.15f;
        public float halfDepth = 1.1f;

        float top;
        float bottom;
        float pause;
        float travel;
        float level;
        float step;
        SoundLoop motor;
        Rigidbody body;

        public float floorLevel => level;
        public float topLevel => top;
        public float bottomLevel => bottom;
        public bool isMoving => Mathf.Abs(step) > 0.0002f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => all.Clear();

        void OnEnable() => all.Add(this);

        void OnDisable() => all.Remove(this);

        public static CastleLift Raise(Transform cage, float depth, float wait)
        {
            var lift = cage.gameObject.AddComponent<CastleLift>();
            Vector3 foot = cage.position;
            lift.top = foot.y;
            lift.bottom = Mathf.Max(foot.y - depth - 4f, Game.terrain.GetHeight(foot.x, foot.z) + bed);
            lift.pause = Mathf.Max(3f, wait);
            lift.travel = Mathf.Max(4f, (lift.top - lift.bottom) / speed);
            lift.level = lift.top;
            lift.body = cage.gameObject.AddComponent<Rigidbody>();
            lift.body.isKinematic = true;
            lift.body.interpolation = RigidbodyInterpolation.None;
            return lift;
        }

        public static bool Owns(Collider solid) => all.Count > 0 && solid.attachedRigidbody != null && solid.GetComponentInParent<CastleLift>() != null;

        public float LevelAt(double time)
        {
            double cycle = (travel + pause) * 2d;
            float phase = (float)(time - System.Math.Floor(time / cycle) * cycle);
            float down = Mathf.Clamp01((phase - pause) / travel) - Mathf.Clamp01((phase - pause * 2f - travel) / travel);
            return Mathf.Lerp(top, bottom, Mathf.SmoothStep(0f, 1f, down));
        }

        void Update()
        {
            float wanted = LevelAt(WaterSurface.clock);
            step = Mathf.Clamp(wanted - level, -0.5f, 0.5f);
            level = wanted;
            if (!isMoving && Mathf.Abs(transform.position.y - level) < 0.0005f)
            {
                if (motor != null) motor.Set(false, 0.7f, 1f);
                return;
            }
            Vector3 place = transform.position;
            place.y = level;
            transform.position = place;
            body.position = place;
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            if (motor == null)
            {
                motor = SoundLoop.Attach(transform, SfxId.LiftMotor, 44f, 0.7f);
                motor.fadeIn = 0.5f;
                motor.fadeOut = 0.7f;
            }
            motor.Set(isMoving, 0.7f, step > 0f ? 1.06f : 0.96f);
        }

        bool Inside(Vector3 feet, float margin, out Vector3 local)
        {
            local = Quaternion.Inverse(transform.rotation) * (feet - transform.position);
            return Mathf.Abs(local.x) < halfWidth + margin && Mathf.Abs(local.z) < halfDepth + margin;
        }

        public static Vector3 Ride(Vector3 feet, bool grounded, float dt)
        {
            for (int i = 0; i < all.Count; i++)
            {
                CastleLift lift = all[i];
                if (!lift.Inside(feet, 0.05f, out Vector3 local)) continue;
                float rise = feet.y - (lift.level - lift.step);
                if (grounded && rise > -0.35f && rise < 0.45f) return Vector3.up * lift.step;
                if (lift.step < 0f && rise < -0.35f && rise > -headroom - 0.6f) return lift.transform.forward * ((local.z >= 0f ? shoveSpeed : -shoveSpeed) * dt);
            }
            return Vector3.zero;
        }
    }
}
