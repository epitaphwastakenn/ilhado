using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterArms
    {
        const int sides = 16;
        const float cuffDistance = 0.085f;

        static readonly Vector3 forearmDirection = new Vector3(0.16f, -0.26f, -1f).normalized;
        static readonly Vector3 wrist = new Vector3(0.006f, -0.008f, -0.036f);

        public static Mesh Arm(float side, string name)
        {
            var sculpt = new Sculpt();
            Influence none = Influence.One(0);
            var rings = new List<int[]>();
            float[] fistZ = { 0.046f, 0.0428f, 0.0345f, 0.019f, 0f, -0.0175f, -0.0305f, -0.0395f };
            Vector2[] fistSize = { new Vector2(0.0245f, 0.029f), new Vector2(0.0318f, 0.038f), new Vector2(0.0372f, 0.0445f), new Vector2(0.0388f, 0.0465f), new Vector2(0.0388f, 0.0465f), new Vector2(0.0372f, 0.0435f), new Vector2(0.033f, 0.037f), new Vector2(0.0283f, 0.0293f) };
            float[] fistSquareness = { 5.2f, 5.2f, 5.2f, 5.2f, 5f, 4.4f, 3.2f, 2.5f };
            for (int i = 0; i < fistZ.Length; i++)
            {
                var spec = new RingSpec(Mirror(new Vector3(0.003f, 0f, fistZ[i]), side), Vector3.back, fistSize[i].x, fistSize[i].y, fistSquareness[i]);
                rings.Add(CharacterBody.Ring(sculpt, spec, sides, none, Vector3.up));
            }
            float[] distances = { 0.012f, 0.04f, cuffDistance, 0.16f, 0.27f, 0.38f, 0.44f };
            Vector2[] sizes = { new Vector2(0.0275f, 0.0265f), new Vector2(0.0295f, 0.028f), new Vector2(0.034f, 0.031f), new Vector2(0.0365f, 0.034f), new Vector2(0.0385f, 0.036f), new Vector2(0.04f, 0.0375f), new Vector2(0.0385f, 0.036f) };
            for (int i = 0; i < distances.Length; i++) rings.Add(CharacterBody.Ring(sculpt, ForearmRing(side, distances[i], sizes[i]), sides, none, Vector3.up));
            int[] previous = rings[0];
            sculpt.Cap(previous, Mirror(new Vector3(0.003f, 0f, 0.0465f), side), none, CharacterLook.skin);
            for (int i = 1; i < rings.Count; i++)
            {
                int forearmIndex = i - fistZ.Length;
                int slot = forearmIndex >= 3 ? CharacterLook.forearm : CharacterLook.skin;
                previous = sculpt.Bridge(previous, rings[i], slot);
            }
            Vector3 end = Mirror(wrist, side) + Mirror(forearmDirection, side) * 0.455f;
            sculpt.Cap(previous, end, none, CharacterLook.forearm);
            return sculpt.ToMesh(name, null, true, 55f);
        }

        public static Mesh Cuff(float side, string name)
        {
            var sculpt = new Sculpt();
            RingSpec spec = ForearmRing(side, cuffDistance, new Vector2(0.034f, 0.031f));
            Shapes.Band(sculpt, spec, Vector3.up, 0.002f, 0.007f, 0.014f, sides, Influence.One(0), CharacterLook.shirtTrim);
            return sculpt.ToMesh(name, null, true, 55f);
        }

        static RingSpec ForearmRing(float side, float distance, Vector2 size)
        {
            Vector3 direction = Mirror(forearmDirection, side);
            return new RingSpec(Mirror(wrist, side) + direction * distance, -direction, size.x, size.y, 2.3f);
        }

        static Vector3 Mirror(Vector3 value, float side) => new Vector3(value.x * side, value.y, value.z);
    }
}
