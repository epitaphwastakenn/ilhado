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

        [Serializable]
        public struct Area
        {
            public string name;
            public Vector3 position;
            public float yaw;
            public Vector3 size;
            public bool open;
            public Renderer[] skins;
            public Renderer[] furniture;

            public float Outside(Vector3 local, float tall)
            {
                Vector3 offset = Quaternion.Euler(0f, -yaw, 0f) * (local - position);
                float x = Mathf.Max(0f, Mathf.Abs(offset.x) - size.x * 0.5f);
                float z = Mathf.Max(0f, Mathf.Abs(offset.z) - size.z * 0.5f);
                float y = Mathf.Max(0f, Mathf.Max(-offset.y, offset.y - size.y)) * tall;
                return Mathf.Sqrt(x * x + y * y + z * z);
            }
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
        public Spot[] bodies = new Spot[0];
        public Vector3 core;
        public MeshFilter[] earth = new MeshFilter[0];
        public Spot[] beams = new Spot[0];
        public Spot[] pits = new Spot[0];
        public Spot[] doors = new Spot[0];
        public Spot[] cards = new Spot[0];
        public Spot[] documents = new Spot[0];
        public Spot[] cleans = new Spot[0];
        public Spot[] secrets = new Spot[0];
        public Spot[] entries = new Spot[0];
        public Spot[] leaves = new Spot[0];
        public Spot[] hums = new Spot[0];
        public Area[] areas = new Area[0];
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

        public static bool Holds(Spot room, Vector3 local, float margin)
        {
            Vector3 offset = Quaternion.Euler(0f, -room.yaw, 0f) * (local - room.position);
            return Mathf.Abs(offset.x) <= room.size.x * 0.5f + margin && Mathf.Abs(offset.z) <= room.size.z * 0.5f + margin && offset.y >= -0.4f && offset.y <= room.size.y + margin;
        }

        public bool CleanAt(Vector3 local)
        {
            for (int i = 0; i < cleans.Length; i++) if (Holds(cleans[i], local, 0f)) return true;
            return false;
        }

        public bool SecretAt(Vector3 local)
        {
            for (int i = 0; i < secrets.Length; i++) if (Holds(secrets[i], local, 0.3f)) return true;
            return false;
        }

        public bool SealedAt(Vector3 local, float margin)
        {
            for (int i = 0; i < cleans.Length; i++) if (Holds(cleans[i], local, margin)) return true;
            for (int i = 0; i < secrets.Length; i++) if (Holds(secrets[i], local, margin)) return true;
            return false;
        }

        public string ToneOf(Vector3 local)
        {
            for (int i = 0; i < secrets.Length; i++) if (Holds(secrets[i], local, 0.3f)) return secrets[i].kind;
            string tone = string.Empty;
            float best = float.MaxValue;
            for (int i = 0; i < doors.Length; i++)
            {
                float distance = (doors[i].position - local).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                tone = doors[i].kind;
            }
            return tone;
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
