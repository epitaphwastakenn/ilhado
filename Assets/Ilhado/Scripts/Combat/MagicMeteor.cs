using UnityEngine;

namespace Ilhado
{
    public class MagicMeteor : MonoBehaviour, IPoolable
    {
        const float landed = 0.09f;
        const float glowSeconds = 1.25f;
        const float sinkSeconds = 0.55f;

        static readonly int strengthId = Shader.PropertyToID("_Strength");

        public MagicSigil ground;
        public Transform sky;
        public MagicSigil skyMark;
        public Transform rock;
        public Transform crown;
        public Renderer column;
        public TrailRenderer trail;
        public ParticleSystem[] birth = new ParticleSystem[0];
        public ParticleSystem[] falling = new ParticleSystem[0];
        public Light lamp;
        public GameObject blast;
        public Color tint = new Color(0.32f, 0.78f, 1f, 1f);
        public float radius = 4.2f;

        MaterialPropertyBlock block;
        Vector3 normal = Vector3.up;
        Vector3 axis;
        float height;
        float seconds;
        float age;
        float size = 1f;
        int stage;
        bool own;

        public void OnSpawned()
        {
            stage = -1;
            age = 0f;
            rock.gameObject.SetActive(false);
            crown.gameObject.SetActive(false);
            sky.gameObject.SetActive(false);
            column.enabled = false;
            lamp.enabled = false;
            trail.emitting = false;
            trail.Clear();
            ground.OnSpawned();
            skyMark.OnSpawned();
        }

        public void OnDespawned()
        {
            stage = -1;
            trail.emitting = false;
            trail.Clear();
            Play(birth, false);
            Play(falling, false);
        }

        public void Begin(Vector3 point, Vector3 surface, float rise, float duration, bool mine)
        {
            transform.SetPositionAndRotation(point, Quaternion.identity);
            normal = surface;
            height = rise;
            seconds = Mathf.Max(0.3f, duration);
            own = mine;
            age = 0f;
            stage = 0;
            size = Mathf.Lerp(0.55f, 1f, Mathf.InverseLerp(2.5f, 9f, height));
            axis = new Vector3(Random.Range(-0.12f, 0.12f), 1f, Random.Range(-0.12f, 0.12f)).normalized;
            ground.Place(point + Vector3.up * 0.05f, normal, radius);
            sky.gameObject.SetActive(true);
            sky.localPosition = Vector3.up * height;
            skyMark.Place(sky.position, Vector3.up, radius * 0.8f);
            crown.SetPositionAndRotation(point, Quaternion.FromToRotation(Vector3.up, Vector3.Slerp(Vector3.up, normal, 0.6f)) * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            rock.gameObject.SetActive(true);
            rock.localScale = Vector3.zero;
            column.enabled = true;
            column.transform.localScale = new Vector3(radius * 0.42f, height * 0.5f, radius * 0.42f);
            column.transform.localPosition = Vector3.up * (height * 0.5f);
            lamp.enabled = true;
            Play(birth, true);
            Step(0f);
        }

        void Update()
        {
            if (stage < 0) return;
            Step(Time.deltaTime);
        }

        void Step(float dt)
        {
            age += dt;
            float rise = seconds * MagicRules.fallRise;
            if (stage == 0 && age >= rise)
            {
                stage = 1;
                Play(falling, true);
                trail.Clear();
                trail.emitting = true;
                Sfx.PlayAt(SfxId.TomeFall, transform.position + Vector3.up * Mathf.Min(6f, height * 0.5f), 1f, Random.Range(0.95f, 1.05f));
            }
            if (stage == 1 && age >= seconds) Land();
            if (stage < 2) Approach(rise);
            else Settle();
        }

        void Approach(float rise)
        {
            float born = Mathf.Clamp01(age / rise);
            float drop = Mathf.Clamp01((age - rise) / Mathf.Max(0.05f, seconds - rise));
            float fall = Mathf.Pow(drop, 2.3f);
            float swell = Back(born);
            rock.localPosition = Vector3.up * Mathf.Max(0.4f, height * (1f - fall) - 0.7f * size * (1f - drop) * born);
            rock.localRotation = Quaternion.AngleAxis(age * 90f + fall * 420f, axis);
            rock.localScale = Vector3.one * (size * swell);
            float beat = 0.5f + 0.5f * Mathf.Sin(age * Mathf.Lerp(9f, 40f, age / seconds));
            float open = 1f - (1f - born) * (1f - born);
            ground.Hurry(1f + 7f * age / seconds);
            ground.Paint(tint, open, (0.7f + 0.5f * drop + 0.2f * beat) * Mathf.Clamp01(age * 9f), 0f);
            skyMark.Hurry(-4f);
            skyMark.Paint(tint, open, 0.9f * Mathf.Clamp01(age * 9f) * (1f - drop), drop * 0.7f);
            Column((0.2f + 0.5f * drop) * Mathf.Clamp01(age * 5f));
            lamp.transform.position = Vector3.Lerp(rock.position, transform.position + Vector3.up * 1.2f, 0.35f);
            lamp.intensity = Mathf.Lerp(1.2f, 5.5f, age / seconds);
            lamp.range = Mathf.Lerp(8f, 15f, age / seconds);
        }

        void Land()
        {
            stage = 2;
            age = 0f;
            rock.gameObject.SetActive(false);
            sky.gameObject.SetActive(false);
            trail.emitting = false;
            Play(birth, false);
            Play(falling, false);
            crown.gameObject.SetActive(true);
            crown.localScale = Vector3.zero;
            Vector3 point = transform.position;
            Vfx.Spawn(blast, point, Quaternion.FromToRotation(Vector3.up, Vector3.Slerp(Vector3.up, normal, 0.6f)));
            Sfx.PlayAt(SfxId.VoidBurst, point, 1f, Random.Range(1.2f, 1.3f));
            Sfx.PlayAt(SfxId.RockBreak, point, 1f, Random.Range(0.66f, 0.74f));
            Sfx.PlayAt(SfxId.GeodeHit, point, 1f, Random.Range(0.6f, 0.68f));
            ProjectileSystem.Rumble(point, radius * 1.6f, own ? 0.85f : 0.75f);
        }

        void Settle()
        {
            float grown = Mathf.Clamp01(age / landed);
            float sink = Mathf.Clamp01((age - glowSeconds) / sinkSeconds);
            float quiver = 1f + 0.16f * Mathf.Exp(-age * 11f) * Mathf.Cos(age * 46f);
            crown.localScale = new Vector3(1f - 0.25f * sink, Mathf.Lerp(0.2f, 1f, grown) * quiver * (1f - sink * sink), 1f - 0.25f * sink) * (radius / 4.2f * Mathf.Lerp(0.5f, 1f, grown));
            float fade = Mathf.Clamp01(1f - age / 0.7f);
            ground.Paint(tint, 1f, 1.5f * fade, 1f - fade);
            Column(1.4f * Mathf.Clamp01(1f - age / 0.22f));
            lamp.transform.position = transform.position + Vector3.up * 1.4f;
            float flash = Mathf.Exp(-age * 9f);
            lamp.range = Mathf.Lerp(10f, 19f, flash);
            lamp.intensity = Mathf.Lerp(2.2f * (1f - sink), 13f, flash);
            if (sink < 1f) return;
            stage = -1;
            Pools.Despawn(gameObject);
        }

        void Column(float strength)
        {
            bool shown = strength > 0.003f;
            if (column.enabled != shown) column.enabled = shown;
            if (!shown) return;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetFloat(strengthId, strength);
            column.SetPropertyBlock(block);
        }

        static float Back(float t)
        {
            t = Mathf.Clamp01(t) - 1f;
            return 1f + t * t * (2.4f * t + 1.4f);
        }

        static void Play(ParticleSystem[] systems, bool on)
        {
            for (int i = 0; i < systems.Length; i++)
            {
                if (on) systems[i].Play(false);
                else systems[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }
    }
}
