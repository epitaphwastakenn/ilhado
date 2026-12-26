using UnityEngine;

namespace Ilhado
{
    public enum UndeadCloth : byte
    {
        Left,
        Right,
        Back,
        Front,
        Tie,
        Hair
    }

    [RequireComponent(typeof(EnemyAnimator))]
    public class UndeadBody : MonoBehaviour
    {
        const float eyeRest = 0.75f;
        const float eyeBlaze = 3.2f;
        const float slopeInterval = 0.35f;
        const float clothStiffness = 70f;
        const float clothDamping = 8.5f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly Color eyeSkin = new Color(0.42f, 0.6f, 0.3f);
        static readonly Color eyeCalm = new Color(0.5f, 1f, 0.32f);
        static readonly Color eyeLume = new Color(0.9f, 1.05f, 38f);
        static readonly Color gemCalm = new Color(0.95f, 0.95f, 0.95f);
        static readonly Color eyeFury = new Color(1.7f, 0.06f, 0.05f);
        static readonly Color eyeSinged = new Color(0.5f, 0.07f, 0.04f);
        static readonly Color[] tones = { Color.white, new Color(0.9f, 0.96f, 0.9f), new Color(1f, 0.95f, 0.89f), new Color(0.88f, 0.92f, 1f), new Color(0.84f, 0.84f, 0.82f), new Color(1f, 1f, 0.94f) };

        [System.Serializable]
        public class Skin
        {
            public string name;
            public int themes;
            public bool hooded;
            public Renderer[] renderers = new Renderer[0];

            public bool Fits(Biome biome) => themes == 0 || (themes & 1 << (int)biome) != 0;
        }

        [System.Serializable]
        public struct Cloth
        {
            public Transform bone;
            public UndeadCloth kind;
        }

        public Skin[] skins = new Skin[0];
        public Skin[] heads = new Skin[0];
        public Renderer[] growths = new Renderer[0];
        public Renderer[] eyes = new Renderer[0];
        public Cloth[] cloths = new Cloth[0];
        public Transform hips;
        public Transform torso;
        public Transform chest;
        public Transform head;
        public Transform jaw;
        public Transform armL;
        public Transform foreL;
        public Transform handL;
        public Transform gripL;
        public Transform armR;
        public Transform foreR;
        public Transform handR;
        public Transform gripR;
        public Transform legL;
        public Transform shinL;
        public Transform footL;
        public Transform legR;
        public Transform shinR;
        public Transform footR;
        public Transform[] sprouts = new Transform[0];
        public UndeadGait gait;
        public float fallTime = 0.6f;
        public float seat = 0.165f;
        public float palm;
        public Vector3 skull;
        public float variety = 0.05f;

        [System.NonSerialized] public UndeadPose current;
        [System.NonSerialized] public Transform weakSpot;
        public float seed { get; private set; }
        public float side { get; private set; } = 1f;
        public float hipHeight => hipsRest.y;
        public int wornSkin { get; private set; } = -1;
        public int wornHead { get; private set; } = -1;

        EnemyAnimator look;
        Enemy owner;
        Vector3 hipsRest;
        Vector3 bodyVelocity;
        Vector2[] clothTurn = new Vector2[0];
        Vector2[] clothSpeed = new Vector2[0];
        MaterialPropertyBlock block;
        Quaternion slope = Quaternion.identity;
        Quaternion slopeGoal = Quaternion.identity;
        float slopeTimer;
        float skin;
        float ankle;
        float size = 1f;
        float grown = -1f;
        float heat;
        float shownHeat = -1f;
        bool lume;
        bool[] gems = new bool[0];
        float strikeSide = 1f;
        int attack;
        bool winding;
        bool falling;
        bool fallsBack;
        bool laidDown;

        void Awake()
        {
            look = GetComponent<EnemyAnimator>();
            block = new MaterialPropertyBlock();
            hipsRest = hips.localPosition;
            CharacterController controller = GetComponent<CharacterController>();
            skin = controller != null ? controller.skinWidth : 0f;
            ankle = look.visual.InverseTransformPoint(footL.position).y;
            clothTurn = new Vector2[cloths.Length];
            clothSpeed = new Vector2[cloths.Length];
            gems = new bool[eyes.Length];
            for (int i = 0; i < gems.Length; i++) gems[i] = eyes[i] != null && eyes[i].name.StartsWith("brilho");
            current.ground = 1f;
        }

        public void Dress(Enemy enemy)
        {
            owner = enemy;
            int number = enemy.lookSeed;
            Biome biome = Deadzone.exists ? Deadzone.biome : Game.terrain != null ? Game.terrain.biome : Biome.Island;
            if (Game.world != null && Game.world.map != null) enemy.lootTableId = "enemy_" + Game.world.map.id;
            Wear(number, biome);
        }

        public void Wear(int number, Biome biome)
        {
            seed = number % 997 * 0.731f;
            side = (number / 7 & 1) == 0 ? 1f : -1f;
            lume = biome == Biome.Cavern;
            size = 1f + variety * ((number / 11 % 101) * 0.02f - 1f);
            look.poseScale = Vector3.one * size;
            falling = false;
            laidDown = false;
            slope = slopeGoal = Quaternion.identity;
            slopeTimer = 0f;
            attack = number / 13 % 5;
            for (int i = 0; i < clothTurn.Length; i++) clothTurn[i] = clothSpeed[i] = Vector2.zero;
            wornSkin = Pick(skins, number, biome);
            Skin worn = wornSkin >= 0 ? skins[wornSkin] : null;
            wornHead = worn != null && !worn.hooded ? Pick(heads, number / 97, biome) : -1;
            Skin face = wornHead >= 0 ? heads[wornHead] : null;
            for (int i = 0; i < skins.Length; i++) Reveal(skins[i].renderers, i == wornSkin);
            for (int i = 0; i < heads.Length; i++) Reveal(heads[i].renderers, i == wornHead);
            int count = (worn != null ? worn.renderers.Length : 0) + (face != null ? face.renderers.Length : 0) + growths.Length;
            var shown = new Renderer[count];
            int next = 0;
            if (worn != null) foreach (Renderer part in worn.renderers) shown[next++] = part;
            if (face != null) foreach (Renderer part in face.renderers) shown[next++] = part;
            foreach (Renderer part in growths) shown[next++] = part;
            look.renderers = shown;
            Color tone = tones[number / 211 % tones.Length];
            foreach (Renderer part in shown)
            {
                part.GetPropertyBlock(block);
                block.SetColor(baseColorId, System.Array.IndexOf(eyes, part) >= 0 ? eyeSkin : tone);
                part.SetPropertyBlock(block);
            }
            shownHeat = -1f;
            heat = 0f;
            grown = -1f;
            Grow(0f);
            Blaze(0f);
        }

        static int Pick(Skin[] choices, int number, Biome biome)
        {
            int fitting = 0;
            for (int i = 0; i < choices.Length; i++) if (choices[i].Fits(biome)) fitting++;
            if (fitting == 0) return choices.Length > 0 ? 0 : -1;
            int choice = number % fitting;
            for (int i = 0; i < choices.Length; i++) if (choices[i].Fits(biome) && choice-- == 0) return i;
            return 0;
        }

        static void Reveal(Renderer[] parts, bool shown)
        {
            foreach (Renderer part in parts) if (part.gameObject.activeSelf != shown) part.gameObject.SetActive(shown);
        }

        float Drift(float speed, float channel) => (Mathf.PerlinNoise(seed + channel * 7.3f, Time.time * speed) - 0.5f) * 2f;

        public UndeadPose Walk(float speed01, float anger)
        {
            float phase = look.gait * Mathf.PI;
            float weight = Mathf.Sqrt(Mathf.Clamp01(speed01));
            float swing = Mathf.Sin(phase) * weight;
            float pace = Mathf.Cos(phase) * weight;
            float late = Mathf.Sin(phase - 0.7f) * weight;
            float stomp = Mathf.Pow(Mathf.Abs(Mathf.Sin(phase)), 6f) * weight;
            float breath = Mathf.Sin(Time.time * 1.9f + seed);
            float rock = Mathf.Sin(Time.time * 0.83f + seed * 2f) * (1f - weight);
            float lean = gait.lean * (1f + anger * 0.3f) * (0.72f + 0.28f * weight);
            float loll = Drift(0.4f, 1f);
            float snap = Drift(2.6f, 2f);
            snap = snap > 0.45f ? (snap - 0.45f) * 46f : 0f;
            float limp = Mathf.Max(0f, -swing) * gait.drag;
            var p = new UndeadPose { ground = 1f };
            p.hips = new Vector3(lean * 0.3f + stomp * 2f, swing * gait.sway, -pace * gait.sway * 0.6f - limp * 7f - Drift(0.5f, 3f) * 2.5f + rock * 2f);
            p.torso = new Vector3(lean * 0.32f + breath + stomp * 2.5f, -swing * gait.sway * 0.7f, pace * gait.sway * 0.55f + limp * 5f + 3f - rock * 2f);
            p.chest = new Vector3(lean * 0.38f + breath * 1.6f + stomp * 3f, -swing * gait.sway * 1.1f + loll * 4f, 4f + limp * 4f);
            p.head = new Vector3(-lean * (0.5f + anger * 0.42f) + 14f * (1f - anger) + loll * 8f + stomp * 5f, Drift(0.3f, 4f) * 28f * (1f - anger * 0.75f) + snap, 17f * (1f - anger * 0.5f) + loll * 9f - late * 4f);
            p.jaw = new Vector3(9f + breath * 3f + anger * 15f + stomp * 5f, 0f, 5f);
            float kneeL = Mathf.Max(0f, pace) * gait.knee;
            float kneeR = Mathf.Max(0f, -pace) * gait.knee * (1f - gait.drag);
            p.legL = new Vector3(-swing * gait.reach - kneeL * 0.55f - 6f - p.hips.x, -5f, -2f - p.hips.z);
            p.shinL = new Vector3(12f + kneeL, 0f, 0f);
            p.legR = new Vector3(swing * gait.reach * (1f - gait.drag * 0.25f) - kneeR * 0.55f - 4f - p.hips.x, 5f + gait.drag * 24f, 2f - p.hips.z);
            p.shinR = new Vector3(8f + kneeR, 0f, 0f);
            p.footL = new Vector3(-(p.hips.x + p.legL.x + p.shinL.x) * 0.8f, 0f, 0f);
            p.footR = new Vector3(-(p.hips.x + p.legR.x + p.shinR.x) * 0.8f, 0f, 0f);
            float sweep = Mathf.Sin(Time.time * 2.3f + seed) * 7f;
            float grope = Drift(1.3f, 6f) * 12f;
            var hangL = new Vector3(-lean * 0.9f + late * 16f - 6f, 0f, -gait.armSpread);
            var hangR = new Vector3(-lean * 0.9f - late * 11f, 0f, gait.armSpread);
            var grabL = new Vector3(-lean * 0.3f - gait.reachL + sweep, 12f + grope, -gait.armSpread * 0.7f);
            var grabR = new Vector3(-lean * 0.3f - gait.reachR - sweep, -9f + grope, gait.armSpread * 0.7f);
            p.armL = Vector3.LerpUnclamped(hangL, grabL, anger);
            p.armR = Vector3.LerpUnclamped(hangR, grabR, anger);
            p.foreL = new Vector3(-14f - anger * (16f + sweep) - Mathf.Abs(late) * 8f, 0f, 0f);
            p.foreR = new Vector3(-26f - anger * (20f - sweep), 0f, 0f);
            p.handL = new Vector3(-18f * anger + 6f, 0f, -4f + grope * 0.5f);
            p.handR = new Vector3(-10f - 14f * anger, 0f, 12f);
            p.gripL = Mathf.Lerp(0.35f, -0.15f + grope * 0.03f, anger);
            p.gripR = Mathf.Lerp(0.6f, -0.1f - grope * 0.03f, anger);
            return side < 0f ? p.Mirrored() : p;
        }

        public void Swipe(ref UndeadPose p, float windup, float strike)
        {
            if (windup > 0f && !winding)
            {
                attack++;
                strikeSide = -strikeSide;
            }
            winding = windup > 0f;
            Blaze(windup > 0f ? 0.35f + windup * 1.5f : strike > 0.4f ? 1f : 0f);
            if (windup <= 0f && strike <= 0f) return;
            float w = 1f - (1f - windup) * (1f - windup) * (1f - windup);
            float hold = windup > 0.7f ? Mathf.Sin(Time.time * 55f) * 1.8f : 0f;
            float s = Mathf.Sin(Mathf.Clamp01(strike) * Mathf.PI * 0.5f);
            UndeadPose ready = p;
            UndeadPose blow = p;
            switch (attack % 3)
            {
                case 0:
                    Grab(ref ready, ref blow, hold);
                    break;
                case 1:
                    Hook(ref ready, ref blow, hold);
                    break;
                default:
                    Bite(ref ready, ref blow, hold);
                    break;
            }
            if (strikeSide < 0f)
            {
                ready = ready.Mirrored();
                blow = blow.Mirrored();
            }
            if (windup > 0f) p = UndeadPose.Mix(p, ready, w);
            if (strike > 0f) p = UndeadPose.Mix(p, blow, s);
        }

        void Lunge(ref UndeadPose p, float depth)
        {
            p.legL = new Vector3(-34f * depth - p.hips.x, -4f, -3f);
            p.shinL = new Vector3(40f * depth, 0f, 0f);
            p.footL = new Vector3(-(p.hips.x + p.legL.x + p.shinL.x), 0f, 0f);
            p.legR = new Vector3(26f * depth - p.hips.x, 8f, 3f);
            p.shinR = new Vector3(16f * depth, 0f, 0f);
            p.footR = new Vector3(-(p.hips.x + p.legR.x + p.shinR.x) * 0.5f, 0f, 0f);
        }

        void Grab(ref UndeadPose ready, ref UndeadPose blow, float hold)
        {
            ready.hips = new Vector3(-6f, 0f, 0f);
            ready.torso = new Vector3(-12f, 0f, 0f);
            ready.chest = new Vector3(-20f + hold, 0f, hold);
            ready.head = new Vector3(-8f, 0f, 10f + hold);
            ready.jaw = new Vector3(42f, 0f, 0f);
            ready.armL = new Vector3(-150f + hold, 0f, -34f);
            ready.armR = new Vector3(-162f - hold, 0f, 30f);
            ready.foreL = new Vector3(-42f, 0f, 0f);
            ready.foreR = new Vector3(-34f, 0f, 0f);
            ready.handL = ready.handR = new Vector3(-26f, 0f, 0f);
            ready.gripL = ready.gripR = -0.35f;
            Lunge(ref ready, 0.35f);
            blow.hips = new Vector3(16f, 0f, 0f);
            blow.torso = new Vector3(20f, 0f, 0f);
            blow.chest = new Vector3(24f, 0f, 0f);
            blow.head = new Vector3(-46f, 0f, 0f);
            blow.jaw = new Vector3(46f, 0f, 0f);
            blow.armL = new Vector3(-78f, 14f, 4f);
            blow.armR = new Vector3(-70f, -14f, -4f);
            blow.foreL = blow.foreR = new Vector3(-14f, 0f, 0f);
            blow.handL = blow.handR = new Vector3(22f, 0f, 0f);
            blow.gripL = blow.gripR = 1f;
            Lunge(ref blow, 1f);
        }

        void Hook(ref UndeadPose ready, ref UndeadPose blow, float hold)
        {
            ready.hips = new Vector3(2f, 14f, 0f);
            ready.torso = new Vector3(-4f, 24f, -6f);
            ready.chest = new Vector3(-10f + hold, 34f, -10f);
            ready.head = new Vector3(4f, -56f, 14f + hold);
            ready.jaw = new Vector3(34f, 0f, 0f);
            ready.armR = new Vector3(-104f + hold, 34f, 74f);
            ready.foreR = new Vector3(-66f, 0f, 0f);
            ready.handR = new Vector3(-30f, 0f, 0f);
            ready.gripR = -0.4f;
            ready.armL = new Vector3(-58f, 10f, -8f);
            ready.foreL = new Vector3(-30f, 0f, 0f);
            ready.gripL = -0.2f;
            Lunge(ref ready, 0.4f);
            blow.hips = new Vector3(12f, -16f, 0f);
            blow.torso = new Vector3(14f, -26f, 6f);
            blow.chest = new Vector3(18f, -38f, 10f);
            blow.head = new Vector3(-34f, 54f, 0f);
            blow.jaw = new Vector3(40f, 0f, 0f);
            blow.armR = new Vector3(-74f, -46f, 6f);
            blow.foreR = new Vector3(-10f, 0f, 0f);
            blow.handR = new Vector3(24f, 0f, 0f);
            blow.gripR = 0.9f;
            blow.armL = new Vector3(20f, 0f, -34f);
            blow.foreL = new Vector3(-34f, 0f, 0f);
            Lunge(ref blow, 1f);
        }

        void Bite(ref UndeadPose ready, ref UndeadPose blow, float hold)
        {
            ready.hips = new Vector3(20f, 0f, 0f);
            ready.torso = new Vector3(6f, 0f, 0f);
            ready.chest = new Vector3(-16f + hold, 0f, 0f);
            ready.head = new Vector3(-34f, 0f, 22f + hold);
            ready.jaw = new Vector3(52f, 0f, 0f);
            ready.armL = new Vector3(-88f, -16f, -30f);
            ready.armR = new Vector3(-88f, 16f, 30f);
            ready.foreL = ready.foreR = new Vector3(-58f, 0f, 0f);
            ready.handL = ready.handR = new Vector3(-20f, 0f, 0f);
            ready.gripL = ready.gripR = -0.3f;
            ready.legL = new Vector3(-74f, -4f, -8f);
            ready.shinL = new Vector3(76f, 0f, 0f);
            ready.footL = new Vector3(-22f, 0f, 0f);
            ready.legR = new Vector3(-34f, 6f, 8f);
            ready.shinR = new Vector3(64f, 0f, 0f);
            ready.footR = new Vector3(-40f, 0f, 0f);
            blow.hips = new Vector3(26f, 0f, 0f);
            blow.torso = new Vector3(20f, 0f, 0f);
            blow.chest = new Vector3(16f, 0f, 0f);
            blow.head = new Vector3(-44f, 0f, -14f);
            blow.jaw = new Vector3(6f, 0f, 0f);
            blow.armL = new Vector3(-104f, 22f, -10f);
            blow.armR = new Vector3(-104f, -22f, 10f);
            blow.foreL = blow.foreR = new Vector3(-28f, 0f, 0f);
            blow.gripL = blow.gripR = 1f;
            Lunge(ref blow, 1.15f);
        }

        public void Flinch(ref UndeadPose p)
        {
            float hurt = look.hurt01;
            if (hurt <= 0f) return;
            Vector3 push = transform.InverseTransformDirection(look.hitDirection);
            float back = push.sqrMagnitude > 0.01f ? -push.z : 1f;
            float across = push.sqrMagnitude > 0.01f ? push.x : side * 0.6f;
            p.torso.x -= 8f * hurt * back;
            p.torso.z -= 12f * hurt * across;
            p.chest.x -= 20f * hurt * back;
            p.chest.y += 22f * hurt * across;
            p.chest.z -= 12f * hurt * across;
            p.head.x -= 24f * hurt * back;
            p.head.z += 20f * hurt * across;
            p.jaw.x += 18f * hurt;
            p.armL.z -= 22f * hurt;
            p.armR.z += 22f * hurt;
            p.foreL.x -= 20f * hurt;
            p.foreR.x -= 20f * hurt;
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
            Write(dt);
        }

        public void Snap(in UndeadPose goal)
        {
            current = goal;
            Write(Time.deltaTime);
        }

        public void Fall(float dt)
        {
            if (!falling)
            {
                falling = true;
                fallsBack = Vector3.Dot(look.deathDirection, transform.forward) <= 0.05f;
                if (Mathf.Abs(current.tilt) > 45f) fallsBack = current.tilt < 0f;
                laidDown = Mathf.Abs(current.tilt) > 80f;
            }
            float age = look.deathSeconds;
            float t = Mathf.Clamp01(age / fallTime);
            UndeadPose down = UndeadPose.Lying(fallsBack, side, 0f);
            float rested = age - fallTime;
            float bounce = rested > 0f ? Mathf.Exp(-rested * 8f) * Mathf.Abs(Mathf.Sin(rested * 15f)) * 5f : 0f;
            float weight = t * t;
            down.gripL = down.gripR = 0.45f;
            down.foreL.x *= 0.3f;
            down.foreR.x *= 0.3f;
            UndeadPose p = UndeadPose.Mix(current, down, 1f - Mathf.Exp(-(3f + 10f * t) * dt));
            if (!laidDown)
            {
                p.tilt = down.tilt * weight - Mathf.Sign(down.tilt) * bounce;
                p.offset = Vector3.zero;
                float buckle = Mathf.Sin(t * Mathf.PI);
                p.legL.x = Mathf.Lerp(p.legL.x, -44f, 0.4f * buckle);
                p.shinL.x = Mathf.Lerp(p.shinL.x, 78f, 0.4f * buckle);
                p.legR.x = Mathf.Lerp(p.legR.x, -26f, 0.3f * buckle);
                p.shinR.x = Mathf.Lerp(p.shinR.x, 60f, 0.3f * buckle);
                float fling = Mathf.Sin(Mathf.Clamp01(t * 1.4f) * Mathf.PI) * (fallsBack ? 1f : 0.6f);
                p.armL.x = Mathf.Lerp(p.armL.x, -96f, 0.25f * fling);
                p.armR.x = Mathf.Lerp(p.armR.x, -84f, 0.25f * fling);
                p.head.x += (fallsBack ? 16f : -12f) * buckle * dt * 8f;
            }
            current = p;
            heat = Mathf.MoveTowards(heat, 0f, dt * 3f);
            Glow(eyeRest * Mathf.Clamp01(1f - (age - 0.25f) / 0.9f), 0f);
            Write(dt);
        }

        public void Grow(float amount)
        {
            float beat = amount > 0.01f ? 1f + Mathf.Sin(Time.time * 5f + seed) * 0.05f : 0f;
            bool shown = amount > 0.01f;
            if (shown != grown > 0.01f || grown < 0f) Reveal(growths, shown);
            for (int i = 0; i < sprouts.Length; i++)
            {
                Transform sprout = sprouts[i];
                if (sprout == null) continue;
                if (shown)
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
            grown = shown ? amount : 0f;
        }

        static float Overshoot(float t)
        {
            float u = t - 1f;
            return t <= 0f ? 0f : 1f + 2.70158f * u * u * u + 1.70158f * u * u;
        }

        public void Blaze(float amount)
        {
            heat = Mathf.MoveTowards(heat, Mathf.Clamp01(amount), Time.deltaTime * (amount > heat ? 14f : 6f));
            float flicker = heat > 0.05f ? 1f + Mathf.Sin(Time.time * 38f) * 0.12f * heat : 1f;
            Glow(Mathf.Lerp(eyeRest, eyeBlaze, heat) * flicker, heat);
        }

        public void Doze()
        {
            heat = 0f;
            Glow(0.03f, 0f);
        }

        void Glow(float strength, float hot)
        {
            float key = strength + hot * 10f;
            if (Mathf.Abs(key - shownHeat) < 0.03f) return;
            shownHeat = key;
            float burn = Mathf.Clamp01(hot * 2.5f);
            Color color = Color.Lerp(lume ? eyeLume : eyeCalm, eyeFury, burn) * strength;
            Color gem = lume ? Color.Lerp(gemCalm, eyeFury, burn) * Mathf.Max(strength, 0.35f) : color;
            for (int i = 0; i < eyes.Length; i++)
            {
                Renderer eye = eyes[i];
                if (!eye.gameObject.activeSelf) continue;
                eye.GetPropertyBlock(block);
                block.SetColor(emissionId, gems[i] ? gem : color);
                block.SetColor(baseColorId, Color.Lerp(eyeSkin, eyeSinged, burn));
                eye.SetPropertyBlock(block);
            }
        }

        void Write(float dt)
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
            if (gripL != null) gripL.localRotation = Quaternion.Euler(0f, 0f, current.gripL * 58f);
            if (gripR != null) gripR.localRotation = Quaternion.Euler(0f, 0f, current.gripR * -58f);
            Quaternion turn = Quaternion.Euler(current.tilt, 0f, current.roll);
            look.poseTilt = turn;
            float feet = Mathf.Min(HeightOf(footL, ankle), HeightOf(footR, ankle));
            float trunk = Mathf.Min(HeightOf(hips, seat), HeightOf(chest, seat));
            if (palm > 0f) trunk = Mathf.Min(trunk, Mathf.Min(HeightOf(handL, palm), HeightOf(handR, palm)));
            Lean(dt);
            look.poseTilt = slope * turn;
            look.poseOffset = slope * ((current.offset - Vector3.up * (Mathf.Min(feet, trunk) * current.ground)) * size) - Vector3.up * (skin * current.ground);
            if (cloths.Length > 0) Drape(Mathf.Min(dt, 0.05f));
            if (owner != null && skull != Vector3.zero && !look.isDead) Track();
        }

        void Track()
        {
            Vector3 center = transform.InverseTransformPoint(head.TransformPoint(skull));
            owner.headCenter = weakSpot != null ? transform.InverseTransformPoint(weakSpot.position) : center;
            if (owner.headHit is SphereCollider ball && (ball.center - center).sqrMagnitude > 0.0001f) ball.center = center;
        }

        void Lean(float dt)
        {
            float flat = Mathf.Clamp01((Mathf.Abs(current.tilt) - 30f) / 45f);
            if (flat <= 0f)
            {
                slope = Quaternion.identity;
                slopeTimer = 0f;
                return;
            }
            slopeTimer -= dt;
            if (slopeTimer <= 0f)
            {
                slopeTimer = slopeInterval;
                bool found = Physics.Raycast(transform.position + Vector3.up * 0.6f, Vector3.down, out RaycastHit hit, 2f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.6f;
                slopeGoal = found ? Quaternion.FromToRotation(Vector3.up, transform.InverseTransformDirection(hit.normal)) : Quaternion.identity;
            }
            slope = Quaternion.Slerp(Quaternion.identity, slopeGoal, flat);
        }

        void Drape(float dt)
        {
            Vector3 velocity = transform.InverseTransformDirection(look.planarVelocity);
            Vector3 jolt = dt > 0f ? Vector3.ClampMagnitude((velocity - bodyVelocity) / dt, 30f) : Vector3.zero;
            bodyVelocity = velocity;
            float upright = Mathf.Clamp01(1.4f - Mathf.Abs(current.tilt) / 50f);
            float pelvis = (current.tilt + current.hips.x) * upright;
            float bust = (current.tilt + current.hips.x + current.torso.x + current.chest.x) * upright;
            float wind = Drift(0.9f, 40f) * 3f;
            for (int i = 0; i < cloths.Length; i++)
            {
                var goal = new Vector2(wind - velocity.z * 2.2f, velocity.x * 2f);
                float low = -100f;
                float high = 100f;
                switch (cloths[i].kind)
                {
                    case UndeadCloth.Left:
                        goal += new Vector2(Mathf.Lerp(-pelvis, current.legL.x, 0.62f), -3f - Mathf.Abs(current.legL.x) * 0.1f);
                        low = -95f;
                        high = 60f;
                        break;
                    case UndeadCloth.Right:
                        goal += new Vector2(Mathf.Lerp(-pelvis, current.legR.x, 0.62f), 3f + Mathf.Abs(current.legR.x) * 0.1f);
                        low = -95f;
                        high = 60f;
                        break;
                    case UndeadCloth.Back:
                        low = Mathf.Max(current.legL.x, current.legR.x) * 0.8f - 4f;
                        goal.x -= pelvis;
                        high = 70f;
                        break;
                    case UndeadCloth.Front:
                        high = Mathf.Min(current.legL.x, current.legR.x) * 0.86f + 4f;
                        goal.x -= pelvis;
                        low = -100f;
                        break;
                    case UndeadCloth.Tie:
                        goal.x = goal.x * 1.6f - bust;
                        low = -95f;
                        high = 3f;
                        break;
                    default:
                        goal.x -= (bust + current.head.x) * 0.55f;
                        low = -34f;
                        high = 40f;
                        break;
                }
                goal.x = Mathf.Clamp(goal.x, Mathf.Min(low, high), Mathf.Max(low, high));
                clothSpeed[i] += ((goal - clothTurn[i]) * clothStiffness - clothSpeed[i] * clothDamping + new Vector2(jolt.z, -jolt.x) * 16f) * dt;
                clothTurn[i] += clothSpeed[i] * dt;
                float x = Mathf.Clamp(clothTurn[i].x, Mathf.Min(low, high), Mathf.Max(low, high));
                cloths[i].bone.localRotation = Quaternion.Euler(x, 0f, Mathf.Clamp(clothTurn[i].y, -28f, 28f));
            }
        }

        float HeightOf(Transform bone, float support) => (look.poseTilt * look.visual.InverseTransformPoint(bone.position)).y - support;
    }
}
