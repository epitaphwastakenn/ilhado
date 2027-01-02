using UnityEngine;

namespace Ilhado
{
    public class SeaBird : MonoBehaviour
    {
        public Transform body;
        public Transform feet;
        public Transform folded;
        public Transform[] wings = new Transform[0];
        public Transform[] tips = new Transform[0];
        public bool glides;

        public Vector3 velocity { get; set; }
        public bool resting { get; set; }
        public bool floating { get; set; }
        public float effort { get; set; }

        float beat;
        float open = 1f;
        float bank;
        float lastYaw;
        float flap;

        public void Tick(float dt)
        {
            open = Mathf.MoveTowards(open, resting ? 0f : 1f, dt * 3.2f);
            float drive = resting ? 1f : Mathf.Clamp01(Mathf.Max(effort, velocity.y * 0.5f));
            flap = Mathf.MoveTowards(flap, Mathf.Clamp01(drive), dt * 2f);
            beat += dt * Mathf.Lerp(glides ? 3f : 5f, glides ? 8f : 15f, flap);
            float lift = Mathf.Sin(beat) * Mathf.Lerp(glides ? 1.5f : 4f, glides ? 26f : 36f, flap);
            float lag = Mathf.Sin(beat - 0.9f) * Mathf.Lerp(3f, glides ? 20f : 30f, flap);
            for (int i = 0; i < wings.Length; i++)
            {
                float side = i == 0 ? -1f : 1f;
                wings[i].localRotation = Quaternion.Euler(0f, side * (1f - open) * 62f, side * (lift + (glides ? 3f : 8f)));
                wings[i].localScale = Vector3.one * Mathf.Max(0.001f, Mathf.SmoothStep(0f, 1f, open));
                tips[i].localRotation = Quaternion.Euler(0f, 0f, side * (lag - (glides ? 6f : 14f)));
            }
            folded.localScale = Vector3.one * Mathf.Max(0.001f, Mathf.SmoothStep(0f, 1f, 1f - open * 1.4f));
            feet.localRotation = Quaternion.Euler(Mathf.Lerp(0f, 82f, open), 0f, 0f);
            feet.localScale = Vector3.one * (floating && resting ? 0.001f : 1f);
            float yaw = transform.eulerAngles.y;
            float rate = dt > 0f ? Mathf.DeltaAngle(lastYaw, yaw) / dt : 0f;
            lastYaw = yaw;
            bank = Mathf.Lerp(bank, resting ? 0f : Mathf.Clamp(-rate * 0.6f, -48f, 48f), 1f - Mathf.Exp(-4f * dt));
            float flat = new Vector2(velocity.x, velocity.z).magnitude;
            float pitch = resting ? 0f : Mathf.Clamp(-Mathf.Atan2(velocity.y, Mathf.Max(1f, flat)) * Mathf.Rad2Deg * 0.7f, -35f, 45f);
            body.localRotation = Quaternion.Slerp(body.localRotation, Quaternion.Euler(pitch, 0f, bank), 1f - Mathf.Exp(-8f * dt));
        }
    }
}
