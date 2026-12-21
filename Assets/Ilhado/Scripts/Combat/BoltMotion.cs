using UnityEngine;

namespace Ilhado
{
    public static class BoltMotion
    {
        public const float handOn = 0.15f;
        public const float lifted = 0.27f;
        public const float opened = 0.45f;
        public const float eject = 0.42f;
        public const float pushed = 0.5f;
        public const float closed = 0.7f;
        public const float lowered = 0.83f;
        public const float aimAgain = 0.8f;
        public const float liftAngle = 62f;
        public const float defaultTravel = 0.075f;

        const float openStop = 0.165f;
        const float closeStop = 0.105f;

        public static float OpenSound(float length) => Mathf.Max(0f, opened * length - openStop);

        public static float CloseSound(float length) => Mathf.Max(0f, closed * length - closeStop);

        public static float Hand(float t) => Smooth(t / handOn) * (1f - Smooth((t - lowered) / (1f - lowered)));

        public static float Pose(float t) => Smooth(t / 0.17f) * (1f - Smooth((t - 0.82f) / 0.18f));

        public static float Lift(float t) => Smooth((t - handOn) / (lifted - handOn)) * (1f - Smooth((t - closed) / (lowered - closed)));

        public static float Pull(float t)
        {
            float back = Mathf.Clamp01((t - lifted) / (opened - lifted));
            float front = Mathf.Clamp01((t - pushed) / (closed - pushed));
            return back * back * (3f - 2f * back) * (1f - front * front * (3f - 2f * front));
        }

        public static float Jolt(float t)
        {
            float back = Mathf.Clamp01(1f - Mathf.Abs(t - opened) / 0.07f);
            float front = Mathf.Clamp01(1f - Mathf.Abs(t - closed) / 0.07f);
            return back - front;
        }

        public static void Place(WeaponDefinition weapon, float t, out Vector3 position, out Quaternion rotation)
        {
            rotation = Quaternion.Euler(0f, 0f, Lift(t) * liftAngle);
            Vector3 pivot = Pivot(weapon);
            position = pivot - rotation * pivot + Vector3.back * (Pull(t) * Travel(weapon));
        }

        public static Vector3 Knob(WeaponDefinition weapon, float t)
        {
            Place(weapon, t, out Vector3 position, out Quaternion rotation);
            return position + rotation * Grip(weapon);
        }

        static Vector3 Pivot(WeaponDefinition weapon) => weapon.boltMesh != null ? weapon.boltPivot : new Vector3(0f, weapon.muzzleLocal.y, 0f);

        static float Travel(WeaponDefinition weapon) => weapon.boltTravel > 0.001f ? weapon.boltTravel : defaultTravel;

        static Vector3 Grip(WeaponDefinition weapon) => weapon.boltMesh != null ? weapon.boltGrip : new Vector3(0.058f, weapon.muzzleLocal.y - 0.027f, -0.042f);

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }
    }
}
