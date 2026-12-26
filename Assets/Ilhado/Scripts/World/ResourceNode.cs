using UnityEngine;

namespace Ilhado
{
    public partial class ResourceNode : MonoBehaviour
    {
        enum Motion : byte
        {
            None,
            Wobble,
            Topple,
            Sink,
            Shrink,
            Regrow,
            Whirl
        }

        const float wobbleDuration = 0.35f;
        const float toppleDuration = 1.3f;
        const float sinkDuration = 1.1f;
        const float shrinkDuration = 0.45f;
        const float regrowDuration = 0.9f;

        public int nodeId;
        public ResourceKind kind;
        public float maxHealth = 100f;
        public string yieldItemId = "madeira";
        public int yieldPerHit = 4;
        public string bonusItemId;
        public float bonusChance;
        public Transform berries;
        public GameObject hitVfx;
        public GameObject depleteVfx;
        public float vfxHeight = 1f;
        public float girth;
        public bool soft;

        Collider[] colliders;
        Renderer[] renderers;
        Vector3 basePosition;
        Quaternion baseRotation;
        Vector3 baseScale = Vector3.one;
        Vector3 berriesScale = Vector3.one;
        Vector3 fallAxis = Vector3.right;
        Motion motion;
        float timer;
        bool initialized;
        bool fallLanded;
        bool shoved;
        float fallHeight;
        float fallDuration = toppleDuration;

        public bool isDepleted { get; private set; }
        public Vector3 center => (initialized ? basePosition : transform.position) + Vector3.up * vfxHeight;

        void Awake()
        {
            enabled = false;
        }

        public void Initialize()
        {
            if (initialized) return;
            initialized = true;
            colliders = GetComponentsInChildren<Collider>(true);
            renderers = GetComponentsInChildren<Renderer>(true);
            basePosition = transform.position;
            baseRotation = transform.rotation;
            baseScale = transform.localScale;
            if (berries != null) berriesScale = berries.localScale;
            float angle = (nodeId * 37 % 360) * Mathf.Deg2Rad;
            fallAxis = Vector3.Cross(Vector3.up, new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle))).normalized;
        }

        public void SetDepleted(bool depleted) => SetDepleted(depleted, false);

        public void SetDepleted(bool depleted, bool instant)
        {
            Initialize();
            if (isDepleted == depleted && !instant) return;
            isDepleted = depleted;
            if (kind == ResourceKind.Berry)
            {
                SetBerries(depleted, instant);
                return;
            }
            if (depleted)
            {
                SetColliders(false);
                if (instant)
                {
                    HideNow();
                    return;
                }
                if (fallVfx != null) Vfx.Spawn(fallVfx, center, Quaternion.identity);
                timer = 0f;
                fallLanded = false;
                if (kind == ResourceKind.Wood) MeasureFall();
                motion = kind == ResourceKind.Wood ? Motion.Topple : Motion.Shrink;
                if (kind != ResourceKind.Wood) Sfx.PlayAt(SfxId.RockBreak, center, 0.9f, Random.Range(0.94f, 1.06f));
                enabled = true;
                return;
            }
            Leaf();
            transform.SetPositionAndRotation(basePosition, baseRotation);
            SetRenderers(true);
            SetColliders(true);
            if (instant)
            {
                transform.localScale = baseScale;
                motion = Motion.None;
                enabled = false;
                return;
            }
            transform.localScale = baseScale * 0.15f;
            timer = 0f;
            motion = Motion.Regrow;
            enabled = true;
        }

        public void PrepareFell(Vector3 direction)
        {
            Initialize();
            var flat = new Vector3(direction.x, 0f, direction.z);
            if (flat.sqrMagnitude > 0.0001f) fallAxis = Vector3.Cross(Vector3.up, flat.normalized).normalized;
            if (!isDepleted || motion == Motion.Topple) shoved = true;
        }

        public void PlayFell(Vector3 direction)
        {
            bool toppling = isDepleted && motion == Motion.Topple && timer < 0.4f;
            if (isDepleted && !toppling) return;
            PrepareFell(direction);
            Sfx.PlayAt(SfxId.ChopWood, center, 1f, Random.Range(0.55f, 0.7f));
            var flat = new Vector3(direction.x, 0f, direction.z);
            if (hitVfx != null) Vfx.Spawn(hitVfx, center, flat.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(-flat.normalized) : Quaternion.identity);
            if (!toppling) SetDepleted(true);
            if (kind == ResourceKind.Wood && motion == Motion.Topple && Tornado.Near(basePosition, Tornado.core * 1.7f)) BeginWhirl();
        }

        void MeasureFall()
        {
            transform.SetPositionAndRotation(basePosition, baseRotation);
            transform.localScale = baseScale;
            float top = 0f;
            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null && renderers[i].enabled) top = Mathf.Max(top, renderers[i].bounds.max.y - basePosition.y);
                }
            }
            fallHeight = top > 0.5f ? top : 3.2f * baseScale.y;
            fallDuration = Mathf.Clamp(toppleDuration * Mathf.Sqrt(fallHeight / 6f), 1f, 2.4f);
        }

        public void PlayHit(Vector3 point, Vector3 direction)
        {
            Initialize();
            var flat = new Vector3(direction.x, 0f, direction.z);
            if (flat.sqrMagnitude > 0.0001f) fallAxis = Vector3.Cross(Vector3.up, flat.normalized).normalized;
            Vector3 at = point.sqrMagnitude > 0.0001f ? point : center;
            if (girth > 0f) at -= flat.normalized * (girth * baseScale.x);
            switch (kind)
            {
                case ResourceKind.Wood:
                    Sfx.PlayAt(SfxId.ChopWood, at, soft ? 0.8f : 1f, soft ? Random.Range(0.68f, 0.8f) : Random.Range(0.9f, 1.1f));
                    if (soft) Sfx.PlayAt(SfxId.FungusPuff, at, 0.28f, Random.Range(1.5f, 1.75f));
                    break;
                case ResourceKind.Berry:
                    Sfx.PlayAt(SfxId.Pickup, at, 0.8f, Random.Range(1f, 1.15f));
                    break;
                default:
                    Sfx.PlayAt(SfxId.MineRock, at, 1f, Random.Range(0.9f, 1.1f));
                    break;
            }
            if (hitVfx != null)
            {
                Quaternion facing = flat.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(-flat.normalized) : Quaternion.identity;
                Vfx.Spawn(hitVfx, at, facing);
            }
            if (isDepleted || motion != Motion.None) return;
            timer = 0f;
            motion = Motion.Wobble;
            enabled = true;
        }

        void Update()
        {
            timer += Time.deltaTime;
            switch (motion)
            {
                case Motion.Wobble:
                    UpdateWobble();
                    break;
                case Motion.Topple:
                    UpdateTopple();
                    break;
                case Motion.Sink:
                    UpdateSink();
                    break;
                case Motion.Shrink:
                    UpdateShrink();
                    break;
                case Motion.Regrow:
                    UpdateRegrow();
                    break;
                case Motion.Whirl:
                    UpdateWhirl();
                    break;
            }
            if (burnStage == BurnStage.Regrowing) UpdateRegrowth();
            if (motion == Motion.None && burnStage != BurnStage.Regrowing) enabled = false;
        }

        void UpdateWobble()
        {
            float t = Mathf.Clamp01(timer / wobbleDuration);
            float remaining = 1f - t;
            float shake = Mathf.Sin(t * Mathf.PI * 5f) * remaining;
            transform.rotation = Quaternion.AngleAxis(shake * (kind == ResourceKind.Wood ? 2.5f : 1.2f), fallAxis) * baseRotation;
            float squash = shake * (kind == ResourceKind.Berry ? 0.12f : 0.04f);
            transform.localScale = new Vector3(baseScale.x * (1f + squash), baseScale.y * (1f - squash), baseScale.z * (1f + squash));
            if (t < 1f) return;
            transform.rotation = baseRotation;
            transform.localScale = baseScale;
            motion = Motion.None;
        }

        void UpdateTopple()
        {
            float t = Mathf.Clamp01(timer / fallDuration);
            float eased = shoved ? 0.22f * t + 0.78f * t * t * t : t * t * t;
            transform.rotation = Quaternion.AngleAxis(88f * eased, fallAxis) * baseRotation;
            if (t < 1f) return;
            if (!fallLanded)
            {
                fallLanded = true;
                float reach = fallHeight > 0.5f ? fallHeight * 0.85f : 3.2f * baseScale.y;
                Vector3 tip = basePosition + transform.up * reach;
                Sfx.PlayAt(SfxId.TreeFall, tip, 1f, Mathf.Clamp(1.12f - reach * 0.02f, 0.8f, 1.08f));
                if (fallVfx != null) Vfx.Spawn(fallVfx, tip, Quaternion.identity, Mathf.Clamp(reach / 4.5f, 1f, 2.4f));
            }
            shoved = false;
            timer = 0f;
            motion = Motion.Sink;
        }

        void UpdateSink()
        {
            float t = Mathf.Clamp01(timer / sinkDuration);
            if (t < 0.35f) return;
            float u = (t - 0.35f) / 0.65f;
            transform.position = basePosition - Vector3.up * (u * u * 1.6f);
            transform.localScale = baseScale * (1f - u * 0.85f);
            if (t >= 1f) HideNow();
        }

        void UpdateShrink()
        {
            float t = Mathf.Clamp01(timer / shrinkDuration);
            transform.localScale = baseScale * (1f - t * t);
            if (t >= 1f) HideNow();
        }

        void UpdateRegrow()
        {
            float t = Mathf.Clamp01(timer / regrowDuration);
            float scale = Mathf.Lerp(0.15f, 1f, EaseOutBack(t));
            if (kind == ResourceKind.Berry)
            {
                if (berries != null) berries.localScale = berriesScale * Mathf.Max(0.01f, EaseOutBack(t));
            }
            else
            {
                transform.localScale = baseScale * scale;
            }
            if (t < 1f) return;
            if (kind == ResourceKind.Berry && berries != null) berries.localScale = berriesScale;
            else transform.localScale = baseScale;
            motion = Motion.None;
        }

        void SetBerries(bool depleted, bool instant)
        {
            if (berries == null) return;
            if (depleted)
            {
                if (!instant && depleteVfx != null) Vfx.Spawn(depleteVfx, berries.position + Vector3.up * 0.3f, Quaternion.identity);
                berries.localScale = berriesScale;
                berries.gameObject.SetActive(false);
                if (motion == Motion.Regrow) motion = Motion.None;
                return;
            }
            berries.gameObject.SetActive(true);
            if (instant)
            {
                berries.localScale = berriesScale;
                return;
            }
            berries.localScale = berriesScale * 0.01f;
            timer = 0f;
            motion = Motion.Regrow;
            enabled = true;
        }

        void HideNow()
        {
            SetRenderers(false);
            transform.SetPositionAndRotation(basePosition, baseRotation);
            transform.localScale = baseScale;
            motion = Motion.None;
            if (restorePending) RestoreGreen();
        }

        void SetColliders(bool active)
        {
            if (colliders == null) return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i] != null) colliders[i].enabled = active;
            }
        }

        void SetRenderers(bool active)
        {
            if (renderers == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null) renderers[i].enabled = active;
            }
        }

        static float EaseOutBack(float t)
        {
            const float overshoot = 1.70158f;
            float u = Mathf.Clamp01(t) - 1f;
            return 1f + (overshoot + 1f) * u * u * u + overshoot * u * u;
        }
    }
}
