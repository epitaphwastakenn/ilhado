using UnityEngine;

namespace Ilhado
{
    public class CaveLighting : MonoBehaviour
    {
        static readonly int caveAmbientId = Shader.PropertyToID("_CaveAmbient");

        Color shown;
        bool sent;

        void Awake() => LateUpdate();

        void LateUpdate()
        {
            Color ambient = Game.dayNight != null ? Game.dayNight.caveAmbient : RenderSettings.ambientEquatorColor;
            if (sent && ambient == shown) return;
            sent = true;
            shown = ambient;
            Shader.SetGlobalVector(caveAmbientId, QualitySettings.activeColorSpace == ColorSpace.Linear ? ambient.linear : ambient);
        }
    }
}
