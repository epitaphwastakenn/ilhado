using System;
using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class DeadzoneSet : MonoBehaviour
    {
        [Serializable]
        public struct Spot
        {
            public string kind;
            public Vector3 position;
            public float yaw;
            public Vector3 size;
        }

        public Spot[] crates = new Spot[0];
        public Spot[] rooms = new Spot[0];
        public Spot[] dens = new Spot[0];
        public Spot[] lairs = new Spot[0];
        public Spot[] shades = new Spot[0];
        public Spot[] solids = new Spot[0];
        public Spot[] marks = new Spot[0];
        public Spot[] fires = new Spot[0];
        public Spot[] tops = new Spot[0];
        public Spot[] views = new Spot[0];
        public Vector3 core;
        public MeshFilter[] earth = new MeshFilter[0];
        public Spot[] beams = new Spot[0];
        public Spot[] pits = new Spot[0];
        public string title = string.Empty;
        public float flat;
        public int danger;
        public bool gate;
        public bool lean;
        public float depth;
        public float weight;
        public DeadzoneAtmosphere.Lamp[] lamps = new DeadzoneAtmosphere.Lamp[0];
        public Renderer[] pulses = new Renderer[0];
        public Renderer[] details = new Renderer[0];

        public float ReliefAt(float x, float z)
        {
            float depth = 0f;
            for (int i = 0; i < pits.Length; i++) depth = Mathf.Min(depth, DeadzoneGround.Pit(pits[i], x, z));
            return depth;
        }

        public float DarknessAt(Vector3 local)
        {
            float dark = 0f;
            for (int i = 0; i < shades.Length; i++)
            {
                Spot shade = shades[i];
                Vector3 offset = Quaternion.Euler(0f, -shade.yaw, 0f) * (local - shade.position);
                float x = Mathf.Abs(offset.x) - shade.size.x * 0.5f;
                float y = Mathf.Abs(offset.y) - shade.size.y * 0.5f;
                float z = Mathf.Abs(offset.z) - shade.size.z * 0.5f;
                float outside = Mathf.Max(x, Mathf.Max(y, z));
                if (outside >= 0f) continue;
                dark = Mathf.Max(dark, Mathf.SmoothStep(0f, 1f, -outside / 3.2f));
            }
            return dark;
        }
    }
}
