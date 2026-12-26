using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float whirlPull = 8.6f;
        const float whirlTurn = 6.2f;
        const float whirlPause = 7f;

        bool whirling;
        float whirlAge;
        float whirlHold;
        float whirlSpread;
        float whirlRest;
        float windShelter = 1f;
        float windSense;

        public bool isWhirling => whirling;
        public float windExposure => windShelter;

        Vector3 WhirlStep(float dt)
        {
            if (!Tornado.isLive || detached || agent == null || agent.vitals == null || !agent.vitals.isAlive || agent.vitals.godMode && !isTossed)
            {
                whirling = false;
                return Vector3.zero;
            }
            Vector3 position = transform.position;
            if (isTossed)
            {
                if (!whirling && Time.time >= whirlRest && Tornado.Near(position, Tornado.core * 1.7f) && !spin.isDown)
                {
                    whirling = true;
                    whirlAge = 0f;
                    whirlSpread = Random.value;
                    whirlHold = Tornado.carrySeconds * Random.Range(0.85f, 1.3f);
                }
                if (whirling) RideWhirl(position, dt);
                return Vector3.zero;
            }
            whirling = false;
            float grip = Tornado.Grip(position);
            if (grip < 0.004f) return Vector3.zero;
            windSense -= dt;
            if (windSense <= 0f)
            {
                windSense = 0.3f;
                windShelter = Tornado.Exposure(position);
            }
            float hold = stance == PlayerStance.Prone ? 0.28f : stance == PlayerStance.Crouching ? 0.62f : 1f;
            if (localSwimming) hold = 0.5f;
            if (Time.time < whirlRest) hold *= 0.35f;
            Tornado.Compass(position, out Vector3 inward, out Vector3 around, out _);
            return (inward * whirlPull + around * whirlTurn) * (grip * hold * windShelter * dt);
        }

        void RideWhirl(Vector3 position, float dt)
        {
            whirlAge += dt;
            bool over = whirlAge >= whirlHold || !Tornado.Near(position, Tornado.core * 2.4f);
            if (spin.isDown)
            {
                whirling = false;
                whirlRest = Time.time + whirlPause;
                return;
            }
            Vector3 wanted = Tornado.Carry(position, over ? 1f : 0f, over ? 0f : 1f, whirlSpread);
            if (over)
            {
                horizontalVelocity = new Vector3(wanted.x, 0f, wanted.z);
                verticalVelocity = wanted.y;
                whirling = false;
                whirlRest = Time.time + whirlPause;
            }
            else
            {
                horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, new Vector3(wanted.x, 0f, wanted.z), 48f * dt);
                verticalVelocity = Mathf.MoveTowards(verticalVelocity, wanted.y, 70f * dt);
            }
            launched = true;
            localGrounded = false;
        }
    }
}
