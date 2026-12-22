using UnityEngine;

namespace Ilhado
{
    public class CaveLighting : MonoBehaviour
    {
        static readonly int caveAmbientId = Shader.PropertyToID("_CaveAmbient");

        void Awake() => LateUpdate();

        void LateUpdate()
        {
            Color ambient = Game.dayNight != null ? Game.dayNight.caveAmbient : RenderSettings.ambientEquatorColor;
            Shader.SetGlobalVector(caveAmbientId, QualitySettings.activeColorSpace == ColorSpace.Linear ? ambient.linear : ambient);
        }
    }
}
