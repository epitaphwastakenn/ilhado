using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FortalezaRuina : MonoBehaviour
    {
        const float nearest = 26f;
        const float farthest = 90f;
        const float farSight = 130f;
        const float heartRange = 13f;
        const float beatSeconds = 2.3f;
        const float knockRest = 3.5f;

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly string[] answers = { "Ninguém responde. Mas a madeira está quente.", "Lá dentro, alguma coisa bate devagar. Tum. Tum.", "Silêncio. Você jura que uma janela mexeu.", "A porta não abre. Alguém respira do outro lado." };

        public static FortalezaRuina current { get; private set; }

        readonly List<Renderer> veins = new List<Renderer>(48);
        readonly List<Renderer> windows = new List<Renderer>(4);
        Renderer[] eyes = new Renderer[0];
        Transform[] shutters = new Transform[0];
        MaterialPropertyBlock block;
        float peek;
        bool caught;
        float stirred = -1f;
        float beatClock;
        bool second;
        float answerAt = -1f;
        float knockedAt = -10f;
        int answer;
        float shownVeins = -1f;
        float shownEyes = -1f;
        float shownWindows = -1f;

        public static void Raise(FortalezaViva source, Vector3 spot, float yaw)
        {
            Clear();
            if (source == null || source.rig == null) return;
            var holder = new GameObject("RuinaAntiga");
            holder.SetActive(false);
            holder.transform.SetPositionAndRotation(spot, Quaternion.Euler(0f, yaw, 0f));
            Transform rig = Instantiate(source.rig, holder.transform);
            rig.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            FortalezaRuina ruin = holder.AddComponent<FortalezaRuina>();
            ruin.Settle(source, rig);
            current = ruin;
            holder.SetActive(true);
        }

        public static void Clear()
        {
            if (current == null) return;
            GameObject old = current.gameObject;
            current = null;
            old.SetActive(false);
            Destroy(old);
        }

        void Settle(FortalezaViva source, Transform rig)
        {
            foreach (FortalezaSino bell in rig.GetComponentsInChildren<FortalezaSino>(true)) DestroyImmediate(bell.gameObject);
            foreach (Collider shell in rig.GetComponentsInChildren<Collider>(true))
            {
                if (shell.gameObject.layer == Layers.vehicleHull) shell.gameObject.layer = Layers.world;
                else DestroyImmediate(shell);
            }
            foreach (Light lamp in rig.GetComponentsInChildren<Light>(true)) DestroyImmediate(lamp);
            Copy(source.mortar, source.rig, rig, veins);
            Copy(source.heartGlow, source.rig, rig, veins);
            Copy(source.boltGlow, source.rig, rig, veins);
            Copy(source.helmGlow, source.rig, rig, veins);
            Copy(source.windowsHigh, source.rig, rig, windows);
            Copy(source.windowsLow, source.rig, rig, windows);
            Copy(source.windowsLegs, source.rig, rig, windows);
            var seen = new List<Renderer>(4);
            Copy(source.eyes, source.rig, rig, seen);
            eyes = seen.ToArray();
            shutters = System.Array.ConvertAll(source.shutters, item => Twin(item, source.rig, rig));
            Transform gate = Twin(source.bridge, source.rig, rig);
            if (gate != null) gate.gameObject.AddComponent<FortalezaPorta>().ruin = this;
            Glow(0f, 0f, 0f);
        }

        static void Copy(Renderer[] source, Transform from, Transform to, List<Renderer> into)
        {
            for (int i = 0; i < source.Length; i++)
            {
                Transform twin = source[i] != null ? Twin(source[i].transform, from, to) : null;
                Renderer look = twin != null ? twin.GetComponent<Renderer>() : null;
                if (look != null) into.Add(look);
            }
        }

        static Transform Twin(Transform original, Transform from, Transform to)
        {
            if (original == null || original == from) return to;
            Transform parent = Twin(original.parent, from, to);
            int index = original.GetSiblingIndex();
            if (parent == null) return null;
            if (index < parent.childCount && parent.GetChild(index).name == original.name) return parent.GetChild(index);
            return parent.Find(original.name);
        }

        public void Stir()
        {
            stirred = Time.time;
            Vector3 face = transform.position + Vector3.up * 7f;
            BossFx.Sound(SfxId.CastleBell, face, 1f, 0.7f, 420f);
            BossFx.Sound(SfxId.StalactiteFall, face, 0.5f, 0.6f, 90f);
            BossFx.Shake(transform.position, 60f, 0.25f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            PlayerAgent local = Game.localPlayer;
            bool present = local != null && local.isAlive && local.cameraRig != null;
            float distance = present ? Vector3.Distance(local.transform.position, transform.position) : 999f;
            float since = stirred < 0f ? -1f : Time.time - stirred;
            if (distance > farSight && since < 0f && peek <= 0f) return;
            Spy(local, present, distance, dt);
            float beat = Heart(present && distance < heartRange, dt);
            if (answerAt > 0f && Time.time > answerAt)
            {
                answerAt = -1f;
                BossFx.Sound(SfxId.FortressStep, transform.position + Vector3.up * 3f, 0.4f, 0.45f, 30f);
                GameEvents.Notify(answers[answer++ % answers.Length], new Color(1f, 0.74f, 0.26f, 1f));
            }
            float awake = since < 0f ? 0f : since < 1.6f ? 1.4f * Mathf.Abs(Mathf.Sin(since * 9f)) : 0.75f + 0.2f * Mathf.Sin(Time.time * 7f) * Mathf.Sin(Time.time * 3.1f);
            float rattle = since >= 0f && since < 1.6f ? 9f * Mathf.Sin(since * 47f) * (1f - since / 1.6f) : 0f;
            for (int i = 0; i < shutters.Length; i++)
            {
                if (shutters[i] == null) continue;
                float side = i % 2 == 0 ? -1f : 1f;
                shutters[i].localRotation = Quaternion.Euler(0f, side * (Mathf.Max(i < 2 ? 0f : peek * 28f, since < 0f ? 0f : 34f * Mathf.Clamp01(since / 1.6f)) + Mathf.Abs(rattle)), 0f);
            }
            Glow(Mathf.Max(0.32f * beat, awake * 0.6f), Mathf.Max(peek * 1.5f, awake * 1.2f), awake * 1.2f);
        }

        void Spy(PlayerAgent local, bool present, float distance, float dt)
        {
            bool spying = false;
            if (present && distance > nearest && distance < farthest)
            {
                Vector3 way = transform.position + Vector3.up * 6f - local.eyePosition;
                float glance = Vector3.Angle(local.cameraRig.AimRay().direction, way);
                spying = glance > 24f && glance < 75f;
                if (glance <= 20f && peek > 0.3f && !caught)
                {
                    caught = true;
                    BossFx.Sound(SfxId.DoorClose, transform.position + Vector3.up * 6f, 0.5f, 0.7f, 95f);
                }
            }
            if (peek <= 0f) caught = false;
            peek = Mathf.MoveTowards(peek, spying ? 1f : 0f, dt * (spying ? 0.55f : 9f));
        }

        float Heart(bool close, float dt)
        {
            if (!close)
            {
                beatClock = 0f;
                second = false;
                return 0f;
            }
            beatClock += dt;
            if (beatClock > beatSeconds)
            {
                beatClock -= beatSeconds;
                second = false;
                Thud(0.3f);
            }
            else if (!second && beatClock > 0.3f)
            {
                second = true;
                Thud(0.2f);
            }
            return Mathf.Exp(-beatClock * 6f) + 0.7f * Mathf.Exp(-Mathf.Max(0f, beatClock - 0.3f) * 6f) * (beatClock > 0.3f ? 1f : 0f);
        }

        void Thud(float volume) => BossFx.Sound(SfxId.FortressStep, transform.position + Vector3.up * 3f, volume, 0.4f, 24f);

        void Glow(float vein, float eye, float window)
        {
            if (!BossFx.canRender) return;
            Paint(veins, vein, ref shownVeins);
            Paint(windows, window, ref shownWindows);
            if (Mathf.Abs(eye - shownEyes) < 0.02f) return;
            shownEyes = eye;
            for (int i = 0; i < eyes.Length; i++) Shine(eyes[i], eye);
        }

        void Paint(List<Renderer> group, float level, ref float shown)
        {
            if (Mathf.Abs(level - shown) < 0.02f) return;
            shown = level;
            for (int i = 0; i < group.Count; i++) Shine(group[i], level);
        }

        void Shine(Renderer look, float level)
        {
            if (look == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            float body = Mathf.Lerp(0.16f, 1f, Mathf.Clamp01(level));
            look.GetPropertyBlock(block);
            block.SetColor(emissionId, new Color(level, level, level, 1f));
            block.SetColor(baseColorId, new Color(body, body, body, 1f));
            look.SetPropertyBlock(block);
        }

        public bool answersDoor => Time.time - knockedAt >= knockRest;

        public void Knock()
        {
            if (!answersDoor) return;
            knockedAt = Time.time;
            answerAt = Time.time + 1.5f;
            BossFx.Sound(SfxId.HammerHit, transform.position + transform.forward * 7f + Vector3.up * 2f, 0.8f, 0.55f, 40f);
        }

        void OnDestroy()
        {
            if (current == this) current = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            current = null;
        }
    }
}
