using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class HudProjection
    {
        static RectTransform knownSpace;
        static Canvas knownRoot;

        public static Camera LocalCamera()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null) return null;
            PlayerCameraRig rig = player.cameraRig;
            if (rig == null) return null;
            Camera camera = rig.worldCamera;
            return camera != null && camera.isActiveAndEnabled ? camera : null;
        }

        public static bool WorldToScreen(Camera camera, Vector3 world, out Vector2 screen)
        {
            screen = Vector2.zero;
            if (camera == null) return false;
            Vector3 point = camera.WorldToScreenPoint(world);
            if (point.z <= 0.05f) return false;
            float scale = 1f;
            RenderTexture target = camera.targetTexture;
            if (target != null)
            {
                PixelRenderer pixels = Game.pixels;
                if (pixels != null && pixels.target == target) scale = Mathf.Max(1, pixels.pixelScale);
                else scale = Mathf.Max(1, Screen.height) / (float)Mathf.Max(1, target.height);
            }
            screen = new Vector2(point.x * scale, point.y * scale);
            return true;
        }

        public static bool WorldToLocal(Camera camera, RectTransform space, Vector3 world, out Vector2 local)
        {
            local = Vector2.zero;
            if (!WorldToScreen(camera, world, out Vector2 screen)) return false;
            Canvas canvas = RootOf(space);
            Camera view = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(space, screen, view, out local);
        }

        static Canvas RootOf(RectTransform space)
        {
            if (knownSpace == space && knownRoot != null) return knownRoot;
            Canvas canvas = space.GetComponentInParent<Canvas>();
            knownSpace = space;
            knownRoot = canvas != null ? canvas.rootCanvas : null;
            return knownRoot;
        }

        public static float Heading(Camera camera, PlayerAgent player)
        {
            if (camera != null)
            {
                Vector3 forward = camera.transform.forward;
                if (forward.x * forward.x + forward.z * forward.z > 0.0001f) return Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
            }
            if (player != null && player.motor != null) return player.motor.yaw;
            return player != null ? player.transform.eulerAngles.y : 0f;
        }

        public static float Bearing(Vector3 from, Vector3 to)
        {
            return Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;
        }
    }
}
