using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        public Vector3 beamThrust = new Vector3(-0.05f, -0.055f, 0.1f);
        public Vector3 beamTilt = new Vector3(24f, -7f, 3f);
        public Vector3 streamThrust = new Vector3(-0.012f, 0.006f, 0.03f);
        public Vector3 chargePull = new Vector3(0f, -0.004f, -0.05f);
        public Vector3 staffLean = new Vector3(0f, 0.79f, 0.61f);

        bool floats => weapon.heldWeapon != null && weapon.heldWeapon.action == WeaponAction.Beam;

        void HeavyPose(ref Vector3 position, ref Vector3 rotation)
        {
            WeaponDefinition held = weapon.heldWeapon;
            if (held == null || !held.isHeavy) return;
            float power = weapon.heavy01;
            if (power <= 0f && !floats) return;
            float ease = Smooth(power);
            float time = Time.time;
            switch (held.action)
            {
                case WeaponAction.Beam:
                    float drift = 1f - ease;
                    position += beamThrust * ease + new Vector3(Mathf.Sin(time * 0.9f) * 0.004f, Mathf.Sin(time * 1.4f) * 0.006f, 0f) * drift + Tremble(time, 0.0026f * ease);
                    rotation += beamTilt * ease + new Vector3(Mathf.Sin(time * 1.1f) * 1.1f, 0f, Mathf.Sin(time * 0.8f) * 1.4f) * drift;
                    break;
                case WeaponAction.Stream:
                    position += streamThrust * ease + Tremble(time, 0.0016f * ease);
                    rotation += new Vector3(-0.8f, 0f, 0f) * ease;
                    break;
                case WeaponAction.Spin:
                    position += Tremble(time, 0.0011f * power * power);
                    rotation += new Vector3(0f, 0f, Mathf.Sin(time * 58f) * 0.35f * power * power);
                    break;
                case WeaponAction.Charge:
                    position += chargePull * ease + Tremble(time, 0.0019f * power * power);
                    rotation += new Vector3(-1.2f, 0f, 1.6f) * ease;
                    break;
            }
        }

        static Vector3 Tremble(float time, float size) => new Vector3(Mathf.Sin(time * 71f), Mathf.Sin(time * 83f + 1.7f), Mathf.Sin(time * 59f + 0.6f) * 0.6f) * size;
    }
}
