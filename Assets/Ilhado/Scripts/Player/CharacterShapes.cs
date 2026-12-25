using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static class CharacterShapes
    {
        const float bodyHeight = 1.86f;
        const float screenHeight = 1080f;
        const float middlePixels = 50f;
        const float roughPixels = 22f;
        const float calm = 1.18f;

        static readonly List<CharacterModel> models = new List<CharacterModel>(64);

        public static void Add(CharacterModel model) => models.Add(model);

        public static void Remove(CharacterModel model) => models.Remove(model);

        public static void Tick(Camera view)
        {
            Vector3 eye = view.transform.position;
            float span = bodyHeight * 0.5f * screenHeight / Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) * Mathf.Clamp(GraphicsOptions.viewBias * 0.5f, 0.75f, 1.5f);
            for (int i = models.Count - 1; i >= 0; i--)
            {
                CharacterModel model = models[i];
                if (model == null)
                {
                    models.RemoveAt(i);
                    continue;
                }
                float pixels = span / Mathf.Max(0.1f, Vector3.Distance(eye, model.transform.position));
                int level = model.shapeLevel;
                int finer = LevelFor(pixels);
                int coarser = LevelFor(pixels * calm);
                model.Shape(model.closeUp ? 0 : finer < level ? finer : Mathf.Max(coarser, level));
            }
        }

        static int LevelFor(float pixels) => pixels >= middlePixels ? 0 : pixels >= roughPixels ? 1 : 2;
    }
}
