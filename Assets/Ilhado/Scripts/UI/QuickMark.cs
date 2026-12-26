using UnityEngine;

namespace Ilhado
{
    public class QuickMark : MonoBehaviour
    {
        const float sight = 1000f;

        Hud hud;
        bool held;

        public void Build(Hud owner) => hud = owner;

        void LateUpdate()
        {
            PlayerAgent local = Game.localPlayer;
            bool playing = hud.isVisible && hud.showGameplay && local != null && local.isAlive && Game.worldReady;
            bool before = held;
            held = playing && MapMarks.instance != null && GameInput.markHeld;
            if (held || !before || !playing) return;
            if (TrySpot(local, out Vector3 spot)) MapMarks.instance?.Point(spot);
            else
            {
                GameEvents.Notify("Longe demais para marcar.", UiTheme.textDim);
                Sfx.Play(SfxId.UiError, 0.5f);
            }
        }

        static bool TrySpot(PlayerAgent local, out Vector3 point)
        {
            Ray ray = local.cameraRig.AimRay();
            point = local.cameraRig.AimPoint(sight);
            float level = Game.terrain.WaterLevelAt(point.x, point.z);
            if (ray.origin.y > level && point.y < level && ray.direction.y < -0.0001f) point = ray.origin + ray.direction * ((ray.origin.y - level) / -ray.direction.y);
            return Vector3.Distance(ray.origin, point) < sight - 1f;
        }
    }
}
