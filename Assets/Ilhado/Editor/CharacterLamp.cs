using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterLamp
    {
        const int sides = 18;

        public static void Build(MeshKit kit)
        {
            kit.shared = true;
            kit.matrix = Matrix4x4.TRS(new Vector3(-0.07f, 0f, 0f), Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            kit.Prism(new Vector3(0f, -0.034f, 0f), 0.034f, 0.0385f, 0.036f, sides, Swatch.EyeBlack);
            kit.Prism(new Vector3(0f, 0.002f, 0f), 0.0385f, 0.034f, 0.008f, sides, Swatch.EyeBlack);
            kit.Prism(new Vector3(0f, 0.0102f, 0f), 0.0285f, 0.022f, 0.0045f, sides, Swatch.Flash);
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * 0.043f, -0.014f, 0f), new Vector3(0.014f, 0.026f, 0.024f), Swatch.EyeBlack);
        }
    }
}
