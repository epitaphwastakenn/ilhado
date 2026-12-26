using UnityEngine;

namespace Ilhado
{
    public enum CastleMove : byte
    {
        Float,
        Sway,
        Spin,
        Slide,
        Bell
    }

    [DisallowMultipleComponent]
    public class CastleMotion : MonoBehaviour
    {
        const float nearReach = 95f;
        const float farPause = 0.25f;
        const float tollGap = 3.1f;
        const float ringing = 15f;

        CastleMove move;
        float amount;
        float period;
        float phase;
        float timer;
        bool close;
        int rung = -1;
        Vector3 rest;
        Quaternion pose;

        public static CastleMotion Bring(Transform target, CastleMove move, float amount, float period)
        {
            var motion = target.gameObject.AddComponent<CastleMotion>();
            Vector3 place = target.position;
            motion.move = move;
            motion.amount = amount;
            motion.period = Mathf.Max(0.5f, period);
            motion.rest = target.localPosition;
            motion.pose = target.localRotation;
            motion.phase = Mathf.Repeat(place.x * 1.71f + place.z * 2.37f, Mathf.PI * 2f);
            motion.enabled = SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null;
            return motion;
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer = farPause;
                close = Game.localPlayer != null && (Game.localPlayer.transform.position - transform.position).sqrMagnitude < nearReach * nearReach;
            }
            if (move == CastleMove.Bell) Toll();
            else if (close) Move();
        }

        void Move()
        {
            float turn = Mathf.PI * 2f / period;
            float time = (float)(WaterSurface.clock % 7200d) * turn + phase;
            switch (move)
            {
                case CastleMove.Float:
                    transform.localPosition = rest + Vector3.up * (Mathf.Sin(time) * 0.05f * amount + Mathf.Sin(time * 0.43f) * 0.03f * amount);
                    transform.localRotation = pose * Quaternion.Euler(Mathf.Sin(time * 0.83f + 0.7f) * 1.7f * amount, Mathf.Sin(time * 0.21f) * 2.4f * amount, Mathf.Sin(time * 0.61f) * 2.8f * amount);
                    break;
                case CastleMove.Sway:
                    transform.localRotation = pose * Quaternion.Euler(Mathf.Sin(time) * amount, Mathf.Sin(time * 0.37f) * amount * 1.6f, Mathf.Sin(time * 0.71f + 1.3f) * amount * 0.7f);
                    break;
                case CastleMove.Spin:
                    transform.localRotation = pose * Quaternion.AngleAxis(time * Mathf.Rad2Deg, Vector3.forward);
                    break;
                case CastleMove.Slide:
                    transform.localPosition = rest + Vector3.up * (Mathf.Sin(time) * amount);
                    break;
            }
        }

        void Toll()
        {
            float since = (float)((WaterSurface.clock + phase * 20d) % period);
            int count = since < ringing ? Mathf.FloorToInt(since / tollGap) : -1;
            float fade = Mathf.Clamp01(since / 1.2f) * Mathf.Clamp01((ringing + 7f - since) / 9f);
            if (close) transform.localRotation = pose * Quaternion.Euler(fade > 0f ? Mathf.Sin(since * Mathf.PI * 2f / tollGap) * amount * fade : 0f, 0f, 0f);
            if (count == rung) return;
            rung = count;
            if (count >= 0 && Game.worldReady) Sfx.PlayAt(SfxId.CastleBell, transform.position, Mathf.Lerp(1f, 0.6f, count / 4f), 1f);
        }
    }
}
