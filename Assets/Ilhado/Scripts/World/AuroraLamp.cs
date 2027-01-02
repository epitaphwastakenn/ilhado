using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public sealed class AuroraLamp : MonoBehaviour
    {
        const float settle = 0.35f;

        GameObject body;
        int relay;
        float delay;
        float since = -1f;

        public bool isLit => body != null && body.activeSelf;

        public static AuroraLamp Raise(PieceHooks.Hook hook, int relay)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || Game.pois == null) return null;
            int kind = Mathf.RoundToInt(hook.size.x);
            GameObject prefab = kind == 1 ? Game.pois.lampPrefab : Game.pois.blinkPrefab;
            if (prefab == null) return null;
            var holder = new GameObject("Aurora Luz");
            holder.transform.SetPositionAndRotation(hook.position, Quaternion.Euler(0f, hook.yaw, 0f));
            AuroraLamp lamp = holder.AddComponent<AuroraLamp>();
            lamp.relay = relay;
            lamp.delay = Mathf.Abs(hook.position.x * 0.37f + hook.position.y * 0.23f + hook.position.z * 0.71f) % 1.6f;
            lamp.body = Instantiate(prefab, holder.transform);
            lamp.body.SetActive(false);
            if (kind >= 2) lamp.Glow(kind == 2 ? 16f : 3.6f, hook.size.y > 0f ? hook.size.y : kind == 2 ? 6f : 0.45f);
            return lamp;
        }

        void Glow(float range, float strength)
        {
            if (!body.TryGetComponent(out PoiLamp lamp)) return;
            lamp.blinkInterval = 0f;
            lamp.nightOnly = false;
            if (lamp.glow != null) lamp.glow.gameObject.SetActive(false);
            if (lamp.lamp == null) return;
            lamp.lamp.color = AuroraNet.tint;
            lamp.lamp.range = range;
            lamp.lamp.intensity = strength;
        }

        void Update()
        {
            AuroraNet net = AuroraNet.instance;
            bool wanted = net != null && (net.isOn || relay >= 0 && net.IsAligned(relay));
            if (wanted == body.activeSelf)
            {
                since = -1f;
                return;
            }
            if (since < 0f) since = Time.time;
            if (Time.time - since < (wanted ? delay : settle)) return;
            body.SetActive(wanted);
            since = -1f;
        }
    }
}
