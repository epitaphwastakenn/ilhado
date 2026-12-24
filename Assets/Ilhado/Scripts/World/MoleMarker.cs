using UnityEngine;

namespace Ilhado
{
    public class MoleMarker : MonoBehaviour
    {
        static readonly int colorId = Shader.PropertyToID("_Color");

        public Transform ring;
        public Transform entry;
        public Transform[] dashes = new Transform[0];
        public Renderer[] tinted = new Renderer[0];

        MaterialPropertyBlock block;

        public void Paint(Color color)
        {
            block ??= new MaterialPropertyBlock();
            for (int i = 0; i < tinted.Length; i++)
            {
                if (tinted[i] == null) continue;
                tinted[i].GetPropertyBlock(block);
                block.SetColor(colorId, color);
                tinted[i].SetPropertyBlock(block);
            }
        }
    }
}
