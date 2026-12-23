using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        public static readonly float[] zoomSteps = { 2f, 2.5f, 3f, 3.5f, 4f, 5f, 6f, 7f, 8f };

        [NoAutoStaticsCleanup]
        static readonly Dictionary<string, int> chosenZoom = new Dictionary<string, int>();

        public float zoomCooldown = 0.045f;
        public float zoomSharpness = 20f;
        public float scrollGrace = 0.2f;

        float smoothZoom = 1f;
        float nextZoomTime;
        float lastScopeAim = -10f;

        public bool scopeView { get; private set; }
        public bool holdsScope => isGunHeld && heldWeapon.scoped;
        public int zoomIndex => holdsScope ? ZoomIndexOf(heldWeapon) : 0;
        public float scopeZoom => zoomSteps[zoomIndex];
        public bool holdsWheel => holdsScope && (isAiming || scopeView || Time.time < lastScopeAim + scrollGrace);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetZoom() => chosenZoom.Clear();

        int ZoomIndexOf(WeaponDefinition weapon) => heldItem != null && chosenZoom.TryGetValue(heldItem.id, out int index) ? index : NearestZoom(weapon.scopeZoom);

        static int NearestZoom(float zoom)
        {
            int best = 0;
            for (int i = 1; i < zoomSteps.Length; i++)
                if (Mathf.Abs(zoomSteps[i] - zoom) < Mathf.Abs(zoomSteps[best] - zoom)) best = i;
            return best;
        }

        void LatchScope(bool blocked, bool sprinting, bool drawn, float time)
        {
            bool wants = holdsScope && drawn && !blocked && !sprinting && !isReloading && GameInput.aimHeld;
            scopeView = wants && (scopeView || isScoped);
            if (wants) lastScopeAim = time;
            if (wants && time >= nextZoomTime) StepZoom(time);
        }

        void StepZoom(float time)
        {
            int step = GameInput.zoomStep;
            if (step == 0) return;
            nextZoomTime = time + zoomCooldown;
            int next = Mathf.Clamp(zoomIndex + step, 0, zoomSteps.Length - 1);
            if (scope != null) scope.ShowZoom();
            if (next == zoomIndex) return;
            chosenZoom[heldItem.id] = next;
            Sfx.Play(SfxId.UiMove, 0.4f, Mathf.Lerp(1.15f, 1.6f, next / (zoomSteps.Length - 1f)));
        }

        float AimFieldOfView(float ads)
        {
            if (!holdsScope)
            {
                smoothZoom = 1f;
                if (heldWeapon.sightZoom > 1f) return Mathf.Lerp(cachedFov, 2f * Mathf.Atan(HalfTangent(cachedFov) / heldWeapon.sightZoom) * Mathf.Rad2Deg, ads);
                return Mathf.Lerp(cachedFov, Mathf.Min(cachedFov, heldWeapon.adsFov), ads);
            }
            float target = scopeZoom;
            smoothZoom = aimBlend <= 0f ? target : Mathf.Exp(Mathf.Lerp(Mathf.Log(Mathf.Max(1f, smoothZoom)), Mathf.Log(target), 1f - Mathf.Exp(-zoomSharpness * Time.deltaTime)));
            float zoomed = 2f * Mathf.Atan(HalfTangent(cachedFov) / smoothZoom) * Mathf.Rad2Deg;
            return Mathf.Lerp(cachedFov, zoomed, ads);
        }

        static float HalfTangent(float fov) => Mathf.Tan(Mathf.Clamp(fov, 1f, 170f) * 0.5f * Mathf.Deg2Rad);

        void ZoomLook(float fov)
        {
            float share = cameraRig != null ? cameraRig.zoomShare : 1f;
            motor.lookScale = HalfTangent(Mathf.Lerp(cachedFov, fov, share)) / HalfTangent(cachedFov);
        }
    }
}
