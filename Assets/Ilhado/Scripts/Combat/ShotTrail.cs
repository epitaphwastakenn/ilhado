using UnityEngine;

namespace Ilhado
{
    public class ShotTrail : MonoBehaviour
    {
        public ParticleSystem[] systems = new ParticleSystem[0];
        public float[] density = new float[0];
        public Vector2 speed = new Vector2(0.2f, 1.2f);
        public float spread = 0.03f;
        public float farthest = 70f;
        public float nearest = 2f;
        public int maxPerSegment = 34;

        public void Trace(Vector3 from, Vector3 to)
        {
            PlayerAgent player = Game.localPlayer;
            Camera view = player != null && player.cameraRig != null ? player.cameraRig.worldCamera : null;
            if (view == null) return;
            Vector3 along = to - from;
            float length = along.magnitude;
            if (length < 0.02f) return;
            Vector3 direction = along / length;
            Vector3 eye = view.transform.position;
            float middle = Vector3.Dot(eye - from, direction);
            float begin = Mathf.Max(0f, middle - farthest);
            float end = Mathf.Min(length, middle + farthest);
            if (end <= begin) return;
            for (int s = 0; s < systems.Length; s++)
            {
                float wanted = (end - begin) * density[s];
                int count = Mathf.Min(maxPerSegment, Mathf.FloorToInt(wanted) + (Random.value < wanted - Mathf.Floor(wanted) ? 1 : 0));
                for (int i = 0; i < count; i++)
                {
                    Vector3 point = from + direction * Random.Range(begin, end) + Random.insideUnitSphere * spread;
                    if ((point - eye).sqrMagnitude < nearest * nearest) continue;
                    var emit = new ParticleSystem.EmitParams { position = point };
                    emit.velocity = Random.onUnitSphere * Random.Range(speed.x, speed.y) + direction * 0.6f;
                    systems[s].Emit(emit, 1);
                }
            }
        }
    }
}
