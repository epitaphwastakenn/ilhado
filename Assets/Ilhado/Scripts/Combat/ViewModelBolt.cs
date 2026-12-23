using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        public Transform bolt;
        public MeshFilter boltFilter;
        public MeshRenderer boltRenderer;
        public Vector3 boltOffset = new Vector3(-0.17f, 0.005f, 0.2f);
        public Vector3 boltTilt = new Vector3(-9f, -12f, 50f);
        public Vector3 boltJolt = new Vector3(0f, 0.004f, -0.016f);
        public Vector3 boltHand = new Vector3(0f, -0.055f, -0.03f);
        public Vector3 boltHandEuler = new Vector3(-12f, -18f, 35f);

        public Vector3 cannonHipEuler = new Vector3(-2f, -8f, 0f);
        public Vector3 cannonAimEuler = new Vector3(-1.5f, -6f, 0f);
        public Vector3 cannonArmEuler = new Vector3(-14.7f, 9.1f, 0f);

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        MaterialPropertyBlock glowBlock;
        bool glowing;

        bool holdsGun => mode == HoldMode.Gun || mode == HoldMode.Pistol || mode == HoldMode.Cannon;

        void SteadySight(float adsEase)
        {
            WeaponDefinition held = weapon.heldWeapon;
            if (adsEase <= 0f || held == null || floats || mode != HoldMode.Gun && mode != HoldMode.Pistol) return;
            var tip = new Vector3(0f, -held.adsPosition.y, held.sightZoom > 0f ? held.sightDepth : held.muzzleLocal.z);
            Vector3 seen = transform.localPosition + transform.localRotation * tip;
            transform.localPosition -= new Vector3(seen.x, seen.y, 0f) * (adsEase * adsEase);
        }

        void GlowCannon()
        {
            if (weaponRenderer == null) return;
            if (mode != HoldMode.Cannon)
            {
                if (glowBlock != null && glowing) weaponRenderer.SetPropertyBlock(null);
                glowing = false;
                return;
            }
            if (glowBlock == null) glowBlock = new MaterialPropertyBlock();
            glowing = true;
            float charge = weapon.charge01;
            float beat = 1f + 0.25f * charge * Mathf.Sin(Time.time * (14f + 26f * charge));
            glowBlock.SetColor(emissionId, Color.white * ((0.7f + 1.5f * charge) * beat * (1f - 0.7f * weapon.vent01)));
            weaponRenderer.SetPropertyBlock(glowBlock);
        }

        void ChargePose(out Vector3 position, out Vector3 rotation)
        {
            float charge = weapon.charge01;
            float vent = Smooth(weapon.vent01 * 2.4f);
            float tremble = charge * charge * 0.0022f;
            position = new Vector3(Mathf.Sin(Time.time * 71f) * tremble, Mathf.Sin(Time.time * 83f) * tremble, -0.035f * Smooth(charge)) + new Vector3(0.02f, -0.075f, -0.02f) * vent;
            rotation = new Vector3(17f * vent - 2.5f * Smooth(charge), 0f, 3f * Smooth(charge) + 8f * vent);
        }

        void SetBoltMesh(WeaponDefinition held)
        {
            if (boltFilter == null) return;
            boltFilter.sharedMesh = mode == HoldMode.Gun && held != null ? held.boltMesh : null;
            bolt.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        void BoltPose(out Vector3 position, out Vector3 rotation)
        {
            float t = showsReload ? reload.bolt : weapon.boltProgress01;
            float pose = showsReload ? 0f : BoltMotion.Pose(t);
            float jolt = t > 0f ? BoltMotion.Jolt(t) : 0f;
            position = boltOffset * pose + boltJolt * jolt;
            rotation = boltTilt * pose + new Vector3(-2.2f, 0f, 1.6f) * jolt;
        }

        void PoseBolt()
        {
            WeaponDefinition held = weapon.heldWeapon;
            if (mode != HoldMode.Gun || held == null || held.fireMode != FireMode.Bolt) return;
            float t = showsReload ? reload.bolt : weapon.boltProgress01;
            if (bolt != null && boltFilter.sharedMesh != null)
            {
                BoltMotion.Place(held, t, out Vector3 position, out Quaternion rotation);
                bolt.SetLocalPositionAndRotation(position, rotation);
            }
            if (rightArm == null) return;
            float hand = BoltMotion.Hand(t);
            rightArm.localPosition = Vector3.Lerp(Vector3.zero, BoltMotion.Knob(held, t) + boltHand, hand);
            rightArm.localRotation = Quaternion.Slerp(SteadyGrip(), Quaternion.Inverse(transform.localRotation) * Quaternion.Euler(boltHandEuler), hand);
        }
    }
}
