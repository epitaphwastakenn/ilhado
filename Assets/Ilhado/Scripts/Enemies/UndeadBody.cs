using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(EnemyAnimator))]
    public class UndeadBody : MonoBehaviour
    {
        [System.Serializable]
        public class Skin
        {
            public Biome biome;
            public GameObject root;
            public Renderer[] renderers = new Renderer[0];
        }

        public Skin[] skins = new Skin[0];
        public Transform hips;
        public Transform torso;
        public Transform chest;
        public Transform head;
        public Transform jaw;
        public Transform armL;
        public Transform foreL;
        public Transform handL;
        public Transform armR;
        public Transform foreR;
        public Transform handR;
        public Transform legL;
        public Transform shinL;
        public Transform footL;
        public Transform legR;
        public Transform shinR;
        public Transform footR;
        public Transform[] sprouts = new Transform[0];
        public UndeadGait gait;
        public float fallTime = 0.6f;
        public float seat = 0.13f;

        [System.NonSerialized] public UndeadPose current;
        public float seed { get; private set; }
        public float side { get; private set; } = 1f;
        public float hipHeight => hipsRest.y;

        EnemyAnimator look;
        Vector3 hipsRest;
        float ankle;
        float grown = -1f;
        bool falling;
        bool fallsBack;
        bool laidDown;

        void Awake()
        {
            look = GetComponent<EnemyAnimator>();
            hipsRest = hips.localPosition;
            ankle = look.visual.InverseTransformPoint(footL.position).y;
            current.ground = 1f;
        }

        public void Dress(Enemy enemy)
        {
            int number = enemy.lookSeed;
            Biome biome = Deadzone.exists ? Deadzone.biome : Game.terrain != null ? Game.terrain.biome : Biome.Island;
            if (Game.world != null && Game.world.map != null) enemy.lootTableId = "enemy_" + Game.world.map.id;
            seed = number % 997 * 0.731f;
            side = (number / 7 & 1) == 0 ? 1f : -1f;
            falling = false;
            laidDown = false;
            int fitting = 0;
            for (int i = 0; i < skins.Length; i++) if (skins[i].biome == biome) fitting++;
            int choice = fitting > 0 ? number % fitting : -1;
            for (int i = 0; i < skins.Length; i++)
            {
                bool worn = skins[i].biome == biome && choice-- == 0;
                skins[i].root.SetActive(worn);
                if (worn) look.renderers = skins[i].renderers;
            }
        }

        float Drift(float speed, float channel) => (Mathf.PerlinNoise(seed + channel * 7.3f, Time.time * speed) - 0.5f) * 2f;

        public UndeadPose Walk(float speed01, float anger)
        {
            float phase = look.gait * Mathf.PI;
            float weight = Mathf.Sqrt(Mathf.Clamp01(speed01));
            float swing = Mathf.Sin(phase) * weight;
            float pace = Mathf.Cos(phase) * weight;
            float breath = Mathf.Sin(Time.time * 1.9f + seed);
            float lean = gait.lean * (1f + anger * 0.35f);
            float loll = Drift(0.4f, 1f);
            float snap = Drift(2.6f, 2f);
            snap = snap > 0.45f ? (snap - 0.45f) * 40f : 0f;
            var p = new UndeadPose { ground = 1f };
            p.hips = new Vector3(lean * 0.34f, swing * gait.sway, -pace * gait.sway * 0.55f - Drift(0.5f, 3f) * 2.5f);
            p.torso = new Vector3(lean * 0.34f + breath, -swing * gait.sway * 0.7f, pace * gait.sway * 0.5f + side * 3f);
            p.chest = new Vector3(lean * 0.32f + breath * 1.5f, -swing * gait.sway * 1.1f + loll * 4f, side * 4f);
            p.head = new Vector3(-lean * (0.55f + anger * 0.4f) + 12f * (1f - anger) + loll * 8f, Drift(0.3f, 4f) * 26f * (1f - anger * 0.7f) + snap, side * 15f * (1f - anger * 0.45f) + loll * 8f);
            p.jaw = new Vector3(8f + breath * 3f + anger * 14f, 0f, side * 5f);
            float kneeL = Mathf.Max(0f, pace) * gait.knee;
            float kneeR = Mathf.Max(0f, -pace) * gait.knee * (1f - gait.drag);
            p.legL = new Vector3(-swing * gait.reach - kneeL * 0.55f - 5f - p.hips.x, -4f, -2f - p.hips.z);
            p.shinL = new Vector3(10f + kneeL, 0f, 0f);
            p.legR = new Vector3(swing * gait.reach * (1f - gait.drag * 0.25f) - kneeR * 0.55f - 4f - p.hips.x, 4f + gait.drag * 22f, 2f - p.hips.z);
            p.shinR = new Vector3(8f + kneeR, 0f, 0f);
            p.footL = new Vector3(-(p.hips.x + p.legL.x + p.shinL.x) * 0.8f, 0f, 0f);
            p.footR = new Vector3(-(p.hips.x + p.legR.x + p.shinR.x) * 0.8f, 0f, 0f);
            float sweep = Mathf.Sin(Time.time * 2.3f + seed) * 7f;
            var hangL = new Vector3(-lean + swing * 13f, 0f, -gait.armSpread);
            var hangR = new Vector3(-lean - swing * 9f, 0f, gait.armSpread);
            var grabL = new Vector3(-lean * 0.3f - gait.reachL + sweep, 10f, -gait.armSpread * 0.8f);
            var grabR = new Vector3(-lean * 0.3f - gait.reachR - sweep, -8f, gait.armSpread * 0.8f);
            p.armL = Vector3.LerpUnclamped(hangL, grabL, anger);
            p.armR = Vector3.LerpUnclamped(hangR, grabR, anger);
            p.foreL = new Vector3(-10f - anger * (14f + sweep) - Mathf.Abs(swing) * 6f, 0f, 0f);
            p.foreR = new Vector3(-22f - anger * (20f - sweep), 0f, 0f);
            p.handL = new Vector3(-14f * anger, 0f, 0f);
            p.handR = new Vector3(-10f, 0f, 14f);
            return p;
        }

        public void Swipe(ref UndeadPose p, float windup, float strike)
        {
            if (windup > 0f)
            {
                float w = 1f - (1f - windup) * (1f - windup);
                p.armL = Vector3.Lerp(p.armL, new Vector3(-138f, 0f, -22f), w);
                p.armR = Vector3.Lerp(p.armR, new Vector3(-158f, 0f, 18f), w);
                p.foreL = Vector3.Lerp(p.foreL, new Vector3(-34f, 0f, 0f), w);
                p.foreR = Vector3.Lerp(p.foreR, new Vector3(-28f, 0f, 0f), w);
                p.torso.x -= 10f * w;
                p.chest.x -= 14f * w;
                p.chest.y += 12f * w * side;
                p.head.x -= 6f * w;
                p.jaw.x += 26f * w;
            }
            if (strike <= 0f) return;
            float s = Mathf.Sin(Mathf.Clamp01(strike) * Mathf.PI * 0.5f);
            p.armL = Vector3.Lerp(p.armL, new Vector3(-34f, 16f, 8f), s);
            p.armR = Vector3.Lerp(p.armR, new Vector3(-22f, -18f, -10f), s);
            p.hips.x += 8f * s;
            p.torso.x += 14f * s;
            p.chest.x += 18f * s;
            p.chest.y -= 16f * s * side;
            p.head.x -= 22f * s;
            p.jaw.x += 30f * s;
        }

        public void Flinch(ref UndeadPose p)
        {
            float hurt = look.hurt01;
            if (hurt <= 0f) return;
            p.chest.x -= 16f * hurt;
            p.chest.y += 14f * hurt * side;
            p.head.x -= 20f * hurt;
            p.head.z += 12f * hurt * side;
        }

        public UndeadPose Rise(in UndeadPose standing, bool faceUp, float t)
        {
            UndeadPose floor = UndeadPose.Lying(faceUp, side, hipHeight);
            UndeadPose prop = UndeadPose.Prop(faceUp, side, hipHeight);
            UndeadPose crouch = UndeadPose.Crouch(side);
            if (t < 0.42f) return UndeadPose.Mix(floor, prop, Ease(t / 0.42f));
            if (t < 0.74f) return UndeadPose.Mix(prop, crouch, Ease((t - 0.42f) / 0.32f));
            return UndeadPose.Mix(crouch, standing, Ease((t - 0.74f) / 0.26f));
        }

        static float Ease(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        public void Show(in UndeadPose goal, float sharpness, float dt)
        {
            current = UndeadPose.Mix(current, goal, 1f - Mathf.Exp(-sharpness * dt));
            Write();
        }

        public void Snap(in UndeadPose goal)
        {
            current = goal;
            Write();
        }

        public void Fall(float dt)
        {
            if (!falling)
            {
                falling = true;
                fallsBack = Vector3.Dot(look.deathDirection, transform.forward) <= 0.05f;
                if (Mathf.Abs(current.tilt) > 45f) fallsBack = current.tilt < 0f;
            }
            float age = look.deathSeconds;
            float t = Mathf.Clamp01(age / fallTime);
            UndeadPose down = UndeadPose.Lying(fallsBack, side, 0f);
            float rested = age - fallTime;
            float bounce = rested > 0f ? Mathf.Exp(-rested * 8f) * Mathf.Abs(Mathf.Sin(rested * 15f)) * 5f : 0f;
            float weight = t * t;
            bool laid = Mathf.Abs(current.tilt) > 80f && t < 0.5f || laidDown;
            laidDown = laid;
            UndeadPose p = UndeadPose.Mix(current, down, 1f - Mathf.Exp(-(4f + 8f * t) * dt));
            if (!laid)
            {
                p.tilt = down.tilt * weight - Mathf.Sign(down.tilt) * bounce;
                p.offset = Vector3.zero;
                float buckle = Mathf.Sin(t * Mathf.PI) * 34f;
                p.legL.x = Mathf.Lerp(p.legL.x, -buckle, 0.4f);
                p.shinL.x = Mathf.Lerp(p.shinL.x, buckle * 1.8f, 0.4f);
            }
            current = p;
            Write();
        }

        public void Grow(float amount)
        {
            float beat = amount > 0.01f ? 1f + Mathf.Sin(Time.time * 5f + seed) * 0.05f : 0f;
            for (int i = 0; i < sprouts.Length; i++)
            {
                Transform sprout = sprouts[i];
                if (sprout == null) continue;
                if (amount > 0.01f)
                {
                    float own = Mathf.Clamp01(amount * 1.5f - i * 0.18f);
                    sprout.localScale = Vector3.one * (Overshoot(own) * beat);
                    sprout.localRotation = Quaternion.Euler(Drift(1.1f, 10f + i) * 16f, Drift(0.9f, 20f + i) * 20f, Drift(1.3f, 30f + i) * 14f);
                }
                else if (grown != 0f)
                {
                    sprout.localScale = Vector3.zero;
                }
            }
            grown = amount > 0.01f ? amount : 0f;
        }

        static float Overshoot(float t)
        {
            float u = t - 1f;
            return t <= 0f ? 0f : 1f + 2.70158f * u * u * u + 1.70158f * u * u;
        }

        void Write()
        {
            hips.localRotation = Quaternion.Euler(current.hips);
            torso.localRotation = Quaternion.Euler(current.torso);
            chest.localRotation = Quaternion.Euler(current.chest);
            head.localRotation = Quaternion.Euler(current.head);
            jaw.localRotation = Quaternion.Euler(current.jaw);
            armL.localRotation = Quaternion.Euler(current.armL);
            foreL.localRotation = Quaternion.Euler(current.foreL);
            handL.localRotation = Quaternion.Euler(current.handL);
            armR.localRotation = Quaternion.Euler(current.armR);
            foreR.localRotation = Quaternion.Euler(current.foreR);
            handR.localRotation = Quaternion.Euler(current.handR);
            legL.localRotation = Quaternion.Euler(current.legL);
            shinL.localRotation = Quaternion.Euler(current.shinL);
            footL.localRotation = Quaternion.Euler(current.footL);
            legR.localRotation = Quaternion.Euler(current.legR);
            shinR.localRotation = Quaternion.Euler(current.shinR);
            footR.localRotation = Quaternion.Euler(current.footR);
            look.poseTilt = Quaternion.Euler(current.tilt, 0f, current.roll);
            float feet = Mathf.Min(HeightOf(footL, ankle), HeightOf(footR, ankle));
            float trunk = Mathf.Min(HeightOf(hips, seat), HeightOf(chest, seat));
            look.poseOffset = current.offset - Vector3.up * (Mathf.Min(feet, trunk) * current.ground);
        }

        float HeightOf(Transform bone, float support) => (look.poseTilt * look.visual.InverseTransformPoint(bone.position)).y - support;
    }
}
