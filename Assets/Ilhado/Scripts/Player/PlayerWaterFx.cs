using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(70)]
    [RequireComponent(typeof(PlayerAgent))]
    public class PlayerWaterFx : MonoBehaviour
    {
        const float hearing = 45f;

        public float exhaleGap = 3.4f;
        public float bubbleRise = 1.5f;
        public float wadeStride = 0.55f;

        PlayerAgent agent;
        ParticleSystem bubbles;
        Vector3 lastPosition;
        bool tracked;
        bool wasSwimming;
        bool wasDiving;
        bool wasWading;
        float exhale = 1.2f;
        float wadeDistance;
        float lastStroke;
        float lastFall;
        float calm;

        void Awake()
        {
            agent = GetComponent<PlayerAgent>();
        }

        void LateUpdate()
        {
            PlayerMotor motor = agent.motor;
            if (!agent.IsSpawned || motor == null || !WaterSurface.isReady) return;
            float dt = Time.deltaTime;
            Vector3 position = transform.position;
            if (!tracked)
            {
                tracked = true;
                lastPosition = position;
                wasSwimming = motor.isSwimming;
            }
            Vector3 moved = position - lastPosition;
            lastPosition = position;
            if (moved.sqrMagnitude > 25f || dt <= 0f || !Near(position)) moved = Vector3.zero;
            float surface = WaterSurface.HeightAt(position);
            bool alive = agent.isAlive;
            bool swimming = motor.isSwimming;
            float pool = 0f;
            bool pooled = !swimming && Near(position) && WaterSpots.LevelAt(position, out pool) && pool > surface;
            if (pooled) surface = pool;
            bool diving = motor.isDiving && alive;
            calm -= dt;
            float fall = Mathf.Max(0f, -moved.y / Mathf.Max(dt, 0.001f));
            if (swimming && !wasSwimming) Enter(position, Mathf.Max(fall, lastFall));
            if (diving != wasDiving && swimming && calm <= 0f) Cross(position, diving);
            if (swimming && !diving) Stroke(motor, position, surface);
            else if (diving) Dive(motor, position, surface, dt);
            else if (position.y < surface - 0.05f)
            {
                if (pooled && !wasWading && Mathf.Max(fall, lastFall) > 2.6f) Plunge(position, surface, Mathf.Max(fall, lastFall));
                Wade(moved, position, surface);
            }
            wasWading = pooled && position.y < surface - 0.05f;
            lastFall = Mathf.Lerp(lastFall, fall, 1f - Mathf.Exp(-18f * dt));
            wasSwimming = swimming;
            wasDiving = diving;
        }

        void Enter(Vector3 position, float speed)
        {
            float power = Mathf.InverseLerp(1.5f, 15f, speed);
            if (speed < 2.2f) return;
            calm = 0.7f;
            WaterFx.Splash(position, power);
            Emit(position, Mathf.RoundToInt(Mathf.Lerp(6f, 40f, power)), 0.45f, 1.1f);
            Sound(power > 0.35f ? SfxId.SplashBig : SfxId.Splash, position, Mathf.Lerp(0.45f, 1f, power), 1.05f - power * 0.15f);
        }

        void Plunge(Vector3 position, float surface, float speed)
        {
            float power = Mathf.InverseLerp(2f, 14f, speed);
            WaterFx.SplashAt(new Vector3(position.x, surface, position.z), Mathf.Lerp(0.3f, 0.9f, power));
            Sound(power > 0.5f ? SfxId.SplashBig : SfxId.Splash, position, Mathf.Lerp(0.4f, 0.9f, power), 1f);
        }

        void Cross(Vector3 position, bool down)
        {
            calm = 0.6f;
            WaterFx.Splash(position, down ? 0.42f : 0.5f);
            Sound(down ? SfxId.DiveIn : SfxId.WaterExit, position, down ? 0.6f : 0.7f, 1f);
            if (down) Emit(position, 14, 0.35f, 0.7f);
        }

        void Stroke(PlayerMotor motor, Vector3 position, float surface)
        {
            float phase = motor.strokePhase;
            bool beat = lastStroke < 0.3f && phase >= 0.3f && phase < 0.75f;
            bool idle = lastStroke > phase;
            lastStroke = phase;
            var at = new Vector3(position.x, surface, position.z);
            if (beat && motor.swimEffort > 0.25f)
            {
                Vector3 ahead = Quaternion.Euler(0f, motor.yaw, 0f) * Vector3.forward;
                if (OwnEyes()) WaterRings.Add(at + ahead * 1.5f, 0.42f);
                else WaterFx.Splash(at + ahead * 0.35f, 0.1f + motor.swimEffort * 0.12f);
                Sound(SfxId.SwimStroke, position, 0.35f + motor.swimEffort * 0.35f, 1f);
                return;
            }
            if (idle) WaterRings.Add(at, OwnEyes() ? 0.22f : 0.4f);
        }

        void Dive(PlayerMotor motor, Vector3 position, float surface, float dt)
        {
            float phase = motor.strokePhase;
            if (lastStroke < 0.3f && phase >= 0.3f && phase < 0.75f && motor.swimEffort > 0.25f)
            {
                Sound(SfxId.DiveStroke, position, 0.3f + motor.swimEffort * 0.3f, 1f);
                Emit(position, 3, 0.4f, 0.5f);
            }
            lastStroke = phase;
            exhale -= dt * Mathf.Lerp(1f, 1.5f, motor.swimEffort);
            if (exhale > 0f) return;
            exhale = exhaleGap * Random.Range(0.8f, 1.2f);
            Emit(MouthPoint(motor), 11, 0.07f, 0.9f);
            Sound(SfxId.Bubbles, position, 0.5f, Random.Range(0.92f, 1.1f));
        }

        void Wade(Vector3 moved, Vector3 position, float surface)
        {
            float distance = new Vector2(moved.x, moved.z).magnitude;
            wadeDistance += distance;
            if (wadeDistance < wadeStride) return;
            wadeDistance = 0f;
            float speed = distance / Mathf.Max(Time.deltaTime, 0.001f);
            float strength = Mathf.InverseLerp(0.8f, 8f, speed);
            var at = new Vector3(position.x, surface, position.z);
            WaterRings.Add(at, 0.35f + strength * 0.7f);
            if (speed > 3.5f && surface - position.y > 0.15f) WaterFx.SplashAt(at, 0.12f + strength * 0.25f);
        }

        bool OwnEyes() => agent.IsOwner && agent.cameraRig != null && !agent.cameraRig.isThirdPerson;

        Vector3 MouthPoint(PlayerMotor motor)
        {
            Vector3 forward = Quaternion.Euler(motor.pitch, motor.yaw, 0f) * Vector3.forward;
            bool firstPerson = OwnEyes();
            return agent.eyePosition + forward * (firstPerson ? 0.34f : 0.18f) + Vector3.down * (firstPerson ? 0.24f : 0.1f);
        }

        void Emit(Vector3 position, int count, float spread, float size)
        {
            if (!CombatLibrary.canRender || !Near(position)) return;
            if (bubbles == null && !Prepare()) return;
            float surface = WaterSurface.HeightAt(position);
            for (int i = 0; i < count; i++)
            {
                Vector3 at = position + Random.insideUnitSphere * spread;
                at.y = Mathf.Min(at.y, surface - 0.08f);
                float speed = bubbleRise * Random.Range(0.75f, 1.25f);
                var bubble = new ParticleSystem.EmitParams { position = at, velocity = new Vector3(Random.Range(-0.25f, 0.25f), speed, Random.Range(-0.25f, 0.25f)) };
                bubble.startLifetime = Mathf.Clamp((surface - at.y) / speed, 0.15f, 9f);
                bubble.startSize = Random.Range(0.035f, 0.13f) * size;
                bubbles.Emit(bubble, 1);
            }
        }

        bool Prepare()
        {
            GameObject prefab = WaterFx.instance != null ? WaterFx.instance.bubbleStream : null;
            if (prefab == null) return false;
            GameObject clone = Instantiate(prefab, transform);
            clone.transform.localPosition = Vector3.zero;
            bubbles = clone.GetComponent<ParticleSystem>();
            return bubbles != null;
        }

        void Sound(SfxId id, Vector3 position, float volume, float pitch)
        {
            if (agent.IsOwner) Sfx.Play(id, volume, pitch);
            else if (Near(position)) Sfx.PlayAt(id, position + Vector3.up, volume * 0.8f, pitch);
        }

        static bool Near(Vector3 position)
        {
            PlayerAgent local = Game.localPlayer;
            return local == null || (local.transform.position - position).sqrMagnitude < hearing * hearing;
        }
    }
}
