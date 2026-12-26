using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class BellTollView : MonoBehaviour, IPoolable
    {
        public const string resourcePath = "SinoFantasma";
        const float showSeconds = 1.35f;
        const float waveSeconds = 0.42f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static GameObject prefab;
        static bool searched;
        static MaterialPropertyBlock block;

        public Transform bell;
        public Transform wave;
        public Renderer bellRenderer;
        public Renderer waveRenderer;
        public ParticleSystem burst;
        public ParticleSystem ready;
        public Color gold = new Color(1f, 0.8f, 0.34f, 1f);

        float age;
        bool own;
        bool cued;
        bool active;

        public static void Show(Vector3 point, bool mine)
        {
            Sfx.PlayAt(SfxId.RelicBell, point, 1f, 1f, 90f);
            BossFx.Shake(point, 14f, 0.22f);
            if (!BossFx.canRender) return;
            if (!searched)
            {
                searched = true;
                prefab = Resources.Load<GameObject>(resourcePath);
            }
            GameObject shown = Pools.Spawn(prefab, point, Quaternion.identity);
            BellTollView view = shown != null ? shown.GetComponent<BellTollView>() : null;
            if (view != null) view.Begin(mine);
        }

        public void OnSpawned()
        {
            active = false;
        }

        public void OnDespawned()
        {
            active = false;
            if (burst != null) burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (ready != null) ready.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        void Begin(bool mine)
        {
            own = mine;
            cued = false;
            age = 0f;
            active = true;
            bell.gameObject.SetActive(true);
            wave.gameObject.SetActive(true);
            if (burst != null) burst.Play(true);
            PlayerAgent local = Game.localPlayer;
            if (local != null)
            {
                Vector3 way = local.transform.position - transform.position;
                way.y = 0f;
                if (way.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(way);
            }
            Pose();
        }

        void Update()
        {
            if (!active) return;
            age += Time.deltaTime;
            if (age < showSeconds)
            {
                Pose();
                return;
            }
            if (bell.gameObject.activeSelf)
            {
                bell.gameObject.SetActive(false);
                wave.gameObject.SetActive(false);
            }
            if (!own)
            {
                End();
                return;
            }
            PlayerAgent local = Game.localPlayer;
            if (local == null || !local.isAlive || local.stats == null || !local.stats.Has(StatId.BellToll))
            {
                End();
                return;
            }
            if (!cued && age >= BellToll.rest)
            {
                cued = true;
                Sfx.Play(SfxId.RelicBell, 0.28f, 1.9f);
                if (ready != null) ready.Play(true);
            }
            if (cued) transform.position = local.transform.position + Vector3.up * 0.9f;
            if (age > BellToll.rest + 1.2f) End();
        }

        void Pose()
        {
            float grow = Mathf.Clamp01(age / 0.12f);
            float fade = 1f - Mathf.Clamp01((age - 0.45f) / (showSeconds - 0.45f));
            float swing = Mathf.Sin(age * 13f) * 34f * Mathf.Exp(-age * 2.1f);
            bell.localPosition = Vector3.up * (1.9f + 0.35f * age);
            bell.localRotation = Quaternion.Euler(0f, 0f, swing);
            bell.localScale = Vector3.one * (1f + 0.5f * (1f - grow)) * Mathf.Lerp(0.4f, 1f, grow);
            float spread = Mathf.Clamp01(age / waveSeconds);
            float eased = 1f - (1f - spread) * (1f - spread);
            wave.localScale = new Vector3(BellToll.reach * eased, 1f - 0.4f * eased, BellToll.reach * eased);
            Paint(bellRenderer, 0.62f * fade);
            Paint(waveRenderer, 0.9f * (1f - Mathf.Clamp01((age - waveSeconds * 0.6f) / 0.4f)));
        }

        void Paint(Renderer target, float alpha)
        {
            if (target == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            block.SetColor(baseColorId, new Color(gold.r, gold.g, gold.b, Mathf.Clamp01(alpha)));
            target.SetPropertyBlock(block);
        }

        void End()
        {
            active = false;
            Pools.Despawn(gameObject);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            prefab = null;
            searched = false;
            block = null;
        }
    }
}
