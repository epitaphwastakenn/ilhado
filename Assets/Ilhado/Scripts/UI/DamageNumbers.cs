using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Ilhado
{
    public class DamageNumbers : MonoBehaviour, IHudElement, IHudLayer
    {
        public int capacity = 40;
        public float lifetime = 0.85f;
        public float killLifetime = 1.2f;
        public float rise = 56f;
        public float popTime = 0.09f;
        public float mergeWindow = 0.12f;
        public float mergeDistance = 1.2f;
        public float fontSize = 26f;
        public float immuneWindow = 0.3f;
        public float immuneDistance = 2.5f;

        static readonly Color criticalColor = new Color(1f, 0.86f, 0.25f, 1f);
        static readonly Color structureColor = new Color(0.62f, 0.78f, 0.95f, 1f);
        static readonly Color killColor = new Color(1f, 0.32f, 0.28f, 1f);
        static readonly Color immuneColor = new Color(0.72f, 0.76f, 0.84f, 1f);

        class Number
        {
            public TextMeshProUGUI label;
            public RectTransform rect;
            public Vector3 world;
            public Vector2 offset;
            public float drift;
            public float age;
            public float life;
            public float amount;
            public float scale;
            public bool critical;
            public bool killed;
            public bool structure;
            public bool immune;
        }

        Hud hud;
        RectTransform space;
        readonly List<Number> alive = new List<Number>();
        readonly Stack<Number> free = new Stack<Number>();

        public int aliveCount => alive.Count;

        public bool isEmpty => alive.Count == 0;

        public void Build(Hud owner)
        {
            hud = owner;
            space = (RectTransform)transform;
            GameEvents.hitConfirmed += OnHitConfirmed;
        }

        void OnDestroy()
        {
            GameEvents.hitConfirmed -= OnHitConfirmed;
        }

        void OnHitConfirmed(HitConfirm hit)
        {
            if (hud == null || !hud.isVisible || hit.vehicle) return;
            if (hit.amount <= 0.01f)
            {
                if (!hit.killed) SpawnImmune(hit.point);
                return;
            }
            Spawn(hit.point, hit.amount, hit.critical, hit.killed, hit.structure);
        }

        public void SpawnImmune(Vector3 world)
        {
            float limit = immuneDistance * immuneDistance;
            for (int i = alive.Count - 1; i >= 0; i--)
            {
                Number existing = alive[i];
                if (!existing.immune || existing.age > immuneWindow || (existing.world - world).sqrMagnitude > limit) continue;
                existing.age = Mathf.Min(existing.age, popTime * 0.5f);
                return;
            }
            Number number = Acquire();
            number.world = world;
            number.offset = new Vector2(Random.Range(-10f, 10f), Random.Range(0f, 8f));
            number.drift = Random.Range(-8f, 8f);
            number.age = 0f;
            number.life = lifetime;
            number.amount = 0f;
            number.critical = false;
            number.killed = false;
            number.structure = false;
            number.immune = true;
            number.scale = 0.72f;
            number.label.color = immuneColor;
            number.label.SetText("IMUNE");
            number.rect.SetAsLastSibling();
            if (!number.label.gameObject.activeSelf) number.label.gameObject.SetActive(true);
            Place(number, HudProjection.LocalCamera());
        }

        public void Spawn(Vector3 world, float amount, bool critical, bool killed, bool structure)
        {
            if (TryMerge(world, amount, critical, killed, structure)) return;
            Number number = Acquire();
            number.world = world;
            number.offset = new Vector2(Random.Range(-14f, 14f), Random.Range(0f, 10f));
            number.drift = Random.Range(-18f, 18f);
            number.age = 0f;
            number.life = killed ? killLifetime : lifetime;
            number.amount = amount;
            number.critical = critical;
            number.killed = killed;
            number.structure = structure;
            number.immune = false;
            number.scale = killed ? 1.35f : critical ? 1.2f : structure ? 0.8f : 1f;
            number.label.color = killed ? killColor : critical ? criticalColor : structure ? structureColor : Color.white;
            number.label.SetText("{0:0}", Mathf.Max(1f, amount));
            number.rect.SetAsLastSibling();
            if (!number.label.gameObject.activeSelf) number.label.gameObject.SetActive(true);
            Place(number, HudProjection.LocalCamera());
        }

        public void Clear()
        {
            for (int i = alive.Count - 1; i >= 0; i--) Release(i);
        }

        bool TryMerge(Vector3 world, float amount, bool critical, bool killed, bool structure)
        {
            float limit = mergeDistance * mergeDistance;
            for (int i = alive.Count - 1; i >= 0; i--)
            {
                Number number = alive[i];
                if (number.immune || number.age > mergeWindow) continue;
                if (number.structure != structure || (number.world - world).sqrMagnitude > limit) continue;
                number.amount += amount;
                number.age = Mathf.Min(number.age, popTime * 0.5f);
                number.critical |= critical;
                if (killed && !number.killed)
                {
                    number.killed = true;
                    number.life = killLifetime;
                    number.scale = 1.35f;
                }
                number.label.color = number.killed ? killColor : number.critical ? criticalColor : structure ? structureColor : Color.white;
                number.label.SetText("{0:0}", Mathf.Max(1f, number.amount));
                return true;
            }
            return false;
        }

        Number Acquire()
        {
            Number number;
            if (alive.Count >= Mathf.Max(4, capacity))
            {
                number = alive[0];
                alive.RemoveAt(0);
            }
            else if (free.Count > 0)
            {
                number = free.Pop();
            }
            else
            {
                TextMeshProUGUI label = UiCoreStyle.OutlinedText(space, "Number", string.Empty, fontSize, Color.white, TextAlignmentOptions.Center);
                label.fontStyle = FontStyles.Bold;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                RectTransform rect = label.rectTransform;
                UiKit.Place(rect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(160f, 40f));
                number = new Number { label = label, rect = rect };
            }
            alive.Add(number);
            return number;
        }

        void Release(int index)
        {
            Number number = alive[index];
            alive.RemoveAt(index);
            if (number.label != null && number.label.gameObject.activeSelf) number.label.gameObject.SetActive(false);
            free.Push(number);
        }

        void Update()
        {
            if (alive.Count == 0) return;
            if (hud == null || !hud.isVisible)
            {
                Clear();
                return;
            }
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            Camera camera = HudProjection.LocalCamera();
            for (int i = alive.Count - 1; i >= 0; i--)
            {
                Number number = alive[i];
                number.age += dt;
                if (number.age >= number.life)
                {
                    Release(i);
                    continue;
                }
                Place(number, camera);
            }
        }

        void Place(Number number, Camera camera)
        {
            if (!HudProjection.WorldToLocal(camera, space, number.world, out Vector2 local))
            {
                number.label.canvasRenderer.SetAlpha(0f);
                return;
            }
            float u = Mathf.Clamp01(number.age / Mathf.Max(0.01f, number.life));
            float inverse = 1f - u;
            float eased = 1f - inverse * inverse * inverse;
            number.rect.anchoredPosition = local + number.offset + new Vector2(number.drift * u, rise * eased);
            float pop = number.age < popTime ? Mathf.Lerp(1.5f, 1f, number.age / popTime) : 1f;
            float scale = number.scale * pop;
            number.rect.localScale = new Vector3(scale, scale, 1f);
            float alpha = u < 0.6f ? 1f : 1f - (u - 0.6f) / 0.4f;
            number.label.canvasRenderer.SetAlpha(Mathf.Clamp01(alpha));
        }
    }
}
