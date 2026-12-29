using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class AbismoSpin : MonoBehaviour
    {
        public Vector3 axis = Vector3.up;
        public float speed = 12f;

        Quaternion rest;
        float turn;

        public float turned => turn;
        public float pace { get; set; } = 1f;

        public static int Attach(AbismoSet set, Transform root, AbismoSet.Spot spot, bool mirrored)
        {
            var pivot = new GameObject("Giro " + spot.kind) { layer = Layers.world };
            pivot.transform.SetParent(root, false);
            pivot.transform.localPosition = spot.position;
            var spin = pivot.AddComponent<AbismoSpin>();
            spin.axis = spot.size.y > 0.5f ? Quaternion.Euler(0f, spot.yaw, 0f) * Vector3.forward : Vector3.up;
            spin.speed = mirrored ? -spot.size.x : spot.size.x;
            int moved = 0;
            foreach (AbismoSet.Skin skin in set.skins)
            {
                if (skin.block != spot.kind) continue;
                skin.renderer.transform.SetParent(pivot.transform, true);
                moved++;
            }
            return moved;
        }

        void Awake()
        {
            rest = transform.localRotation;
            enabled = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
        }

        public void Hold(bool still)
        {
            enabled = !still;
            if (!still) return;
            turn = 0f;
            transform.localRotation = rest;
        }

        void Update()
        {
            turn = Mathf.Repeat(turn + speed * pace * Time.deltaTime, 360f);
            transform.localRotation = rest * Quaternion.AngleAxis(turn, axis);
        }
    }
}
