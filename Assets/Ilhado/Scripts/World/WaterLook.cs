using System;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct WaterSwell
    {
        public float length;
        public float heading;
        public float height;

        public WaterSwell(float length, float heading, float height)
        {
            this.length = length;
            this.heading = heading;
            this.height = height;
        }
    }

    [Serializable]
    public class WaterLook
    {
        public Biome biome;
        public Vector4 shallow;
        public Vector4 deep;
        public Vector4 absorb;
        public Vector4 murk;
        public Vector4 murkShape;
        public Vector4 freshShallow;
        public Vector4 freshDeep;
        public Vector4 freshMurk;
        public Vector4 foam;
        public Vector4 shine;
        public float ice;
        public float moonShine = 14f;
        public float surfPeriod = 4.7f;
        public float surfHeight = 0.72f;
        public float runUp = 0.3f;
        public WaterSwell[] swell = new WaterSwell[WaterSurface.swellCount];
    }
}
