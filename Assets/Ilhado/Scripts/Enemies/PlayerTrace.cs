using UnityEngine;

namespace Ilhado
{
    public sealed class PlayerTrace
    {
        public const float proneNoise = 5f;
        public const float crouchNoise = 10f;
        public const float walkNoise = 15f;
        public const float runNoise = 30f;
        public const float engineNoise = 45f;
        const float stillSpeed = 0.35f;
        const float flashSeconds = 1.2f;

        public readonly PlayerAgent player;
        Vector3 lastPosition;
        float airTime;
        bool started;

        public float speed { get; private set; }
        public Vector3 velocity { get; private set; }
        public float noise { get; private set; }
        public float lastShot { get; private set; } = -100f;
        public bool crouched { get; private set; }
        public bool prone { get; private set; }
        public bool running { get; private set; }
        public bool flashed => Time.time - lastShot < flashSeconds;
        public bool lit => player != null && player.flashlight.Value;

        public PlayerTrace(PlayerAgent player)
        {
            this.player = player;
        }

        public void MarkShot() => lastShot = Time.time;

        public void Tick(float dt)
        {
            if (dt <= 0f || player == null) return;
            Vector3 position = player.transform.position;
            if (!started || (position - lastPosition).sqrMagnitude > 36f)
            {
                started = true;
                lastPosition = position;
                velocity = Vector3.zero;
            }
            Vector3 raw = (position - lastPosition) / dt;
            lastPosition = position;
            velocity = Vector3.Lerp(velocity, raw, 1f - Mathf.Exp(-9f * dt));
            speed = new Vector2(velocity.x, velocity.z).magnitude;
            if (player.seat != null && player.seat.isSeated)
            {
                crouched = false;
                prone = false;
                running = false;
                airTime = 0f;
                noise = player.seat.vehicle.engineOn ? engineNoise : 0f;
                return;
            }
            byte flags = player.motor != null ? player.motor.moveFlags.Value : (byte)0;
            crouched = (flags & PlayerMotor.flagCrouching) != 0;
            prone = (flags & PlayerMotor.flagProne) != 0;
            bool swimming = (flags & PlayerMotor.flagSwimming) != 0;
            airTime = (flags & PlayerMotor.flagGrounded) != 0 || swimming ? 0f : airTime + dt;
            bool jumping = airTime > 0.2f && Mathf.Abs(velocity.y) > 1.2f;
            running = speed > stillSpeed && (flags & (PlayerMotor.flagSprinting | PlayerMotor.flagSliding)) != 0;
            if (running || jumping) noise = runNoise;
            else if (speed <= stillSpeed) noise = 0f;
            else noise = prone ? proneNoise : crouched ? crouchNoise : walkNoise;
            noise *= Weather.noiseScale;
        }
    }
}
