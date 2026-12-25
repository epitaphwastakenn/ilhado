using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class CharacterSpecialHair
    {
        static void Gale(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.742f, 1.712f, 1.63f, 1.515f, 0.018f, CharacterLook.strandShade, CharacterLook.strandDeep);
            var solid = new Tones(CharacterLook.strandShade, CharacterLook.strandShade, CharacterLook.strand, CharacterLook.strandLight);
            Cut spike = grooved.Shape(0.86f, 0.24f, 1.35f).Tone(0.24f, 0.66f).Full(0.7f);
            Cut plume = grooved.Shape(0.62f, 0.45f, 1.6f).Tone(0.2f, 0.7f);
            for (int i = -2; i <= 2; i++) Feather(sculpt, 180f + i * 28f, 14f, 36f, i * 3f + 4f, 0.026f, 0.03f, 0.13f, 0.05f, natural, plume, Nape);
            for (int i = 0; i < 4; i++) Feather(sculpt, 180f + (i - 1.5f) * 33f, 46f, 46f, (i - 1.5f) * 6f + 5f, 0.05f, 0.075f, 0.165f, 0.065f, natural, plume, OnHead);
            for (int k = -1; k <= 1; k += 2)
            {
                Blade(sculpt, 0.1f, 0.05f, natural, plume, OnHead, On(k * 66f, 30f, 0.006f), On(k * 84f, 25f, 0.036f), On(k * 104f, 14f, 0.05f), On(k * 122f, 4f, 0.1f));
                Blade(sculpt, 0.12f, 0.055f, natural, plume, OnHead, On(k * 62f, 48f, 0.006f), On(k * 84f, 42f, 0.05f), On(k * 104f, 32f, 0.085f), On(k * 118f, 25f, 0.17f));
                Blade(sculpt, 0.085f, 0.045f, natural, plume, OnHead, On(k * 78f, 34f, 0.012f), On(k * 73f, 20f, 0.036f), On(k * 69f, 1f, 0.03f), On(k * 64f, -24f, 0.02f));
            }
            if (!underHat)
            {
                Spike(sculpt, 20f, 80f, new Vector3(0.07f, 2.17f, -0.1f), 0.2f, 0.1f, solid, spike, OnHead);
                Spike(sculpt, -72f, 66f, new Vector3(-0.21f, 2.1f, -0.14f), 0.19f, 0.095f, solid, spike, OnHead);
                Spike(sculpt, 75f, 64f, new Vector3(0.29f, 2.05f, -0.18f), 0.19f, 0.095f, solid, spike, OnHead);
                Spike(sculpt, -92f, 45f, new Vector3(-0.4f, 1.95f, -0.16f), 0.17f, 0.085f, solid, spike, OnHead);
                Spike(sculpt, 92f, 43f, new Vector3(0.43f, 1.87f, -0.2f), 0.17f, 0.085f, solid, spike, OnHead);
                Spike(sculpt, 180f, 72f, new Vector3(0.04f, 2.08f, -0.38f), 0.2f, 0.1f, solid, spike, OnHead);
                Spike(sculpt, -146f, 56f, new Vector3(-0.22f, 1.95f, -0.42f), 0.19f, 0.095f, solid, spike, OnHead);
                Spike(sculpt, 146f, 54f, new Vector3(0.27f, 1.89f, -0.43f), 0.19f, 0.095f, solid, spike, OnHead);
                Spike(sculpt, 180f, 42f, new Vector3(0.03f, 1.76f, -0.5f), 0.18f, 0.09f, solid, spike, OnHead);
            }
            Cut bang = grooved.Shape(0.7f, 0.42f, 1.6f).Tone(0.2f, 0.72f);
            Blade(sculpt, 0.13f, 0.055f, natural, bang, OnHead, On(20f, 72f, 0.02f), On(-16f, 56f, 0.055f), On(-34f, 34f, 0.058f), On(-45f, 11f, 0.044f), On(-52f, -2f, 0.05f));
            Blade(sculpt, 0.12f, 0.055f, natural, bang, OnHead, On(60f, 70f, 0.02f), On(50f, 52f, 0.05f), On(48f, 32f, 0.056f), On(51f, 11f, 0.046f), On(58f, -4f, 0.056f));
            Blade(sculpt, 0.12f, 0.055f, natural, bang, OnHead, On(50f, 72f, 0.02f), On(32f, 56f, 0.055f), On(24f, 36f, 0.06f), On(20f, 16f, 0.044f), On(24f, 4f, 0.034f));
            Blade(sculpt, 0.13f, 0.055f, natural, bang, OnHead, On(30f, 74f, 0.02f), On(8f, 58f, 0.06f), On(-4f, 36f, 0.066f), On(-9f, 12f, 0.048f), On(-7f, -6f, 0.03f));
            if (underHat) Flatten(sculpt);
        }

        static void Twins(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.742f, 1.712f, 1.63f, 1.52f, 0.014f, CharacterLook.strandShade, CharacterLook.strandDeep);
            float anchorYaw = underHat ? 120f : 102f;
            float anchorHeight = underHat ? -8f : 42f;
            float[] starts = { 46f, 28f, 80f, 9f, 116f, -10f, 150f, -18f, 179f, -14f, 179f, 12f, 179f, 38f, 178f, 66f };
            for (int k = -1; k <= 1; k += 2)
            {
                for (int i = 0; i < starts.Length; i += 2) Pull(sculpt, k * starts[i], starts[i + 1], k * anchorYaw, anchorHeight, 0.024f, 0.135f, 0.042f, i / 2);
            }
            if (underHat) Flatten(sculpt);
            Cut wave = grooved.Shape(0.42f, 0.5f, 1.9f).Tone(0.14f, 0.66f).Full(0.6f).Steps(2);
            for (int k = -1; k <= 1; k += 2)
            {
                Vector3 knot = On(k * anchorYaw, anchorHeight, 0.03f);
                for (int i = 0; i < 5; i++)
                {
                    float angle = (i * 72f + 12f) * Mathf.Deg2Rad;
                    var spread = new Vector3(k * Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                    float drop = 0.94f + 0.07f * (i * 2 % 5);
                    float flare = 0.045f + 0.016f * (i % 3);
                    if (underHat) Blade(sculpt, 0.13f, 0.06f, natural, wave, Tail, spread, new[] { knot, knot + new Vector3(k * 0.075f, -0.035f, -0.03f) + spread * 0.02f, new Vector3(k * 0.35f, 1.4f, -0.17f) + spread * 0.045f, new Vector3(k * 0.33f, 1.24f, -0.2f) + spread * 0.04f, new Vector3(k * 0.36f, 1.09f, -0.2f) + spread * 0.055f, new Vector3(k * (0.38f + flare), drop, -0.18f) + spread * 0.075f });
                    else Blade(sculpt, 0.15f, 0.068f, natural, wave, Tail, spread, new[] { knot, knot + new Vector3(k * 0.085f, 0.05f, -0.01f) + spread * 0.025f, new Vector3(k * 0.41f, 1.66f, -0.07f) + spread * 0.055f, new Vector3(k * 0.41f, 1.42f, -0.13f) + spread * 0.05f, new Vector3(k * 0.37f, 1.2f, -0.17f) + spread * 0.055f, new Vector3(k * (0.4f + flare), drop, -0.15f) + spread * 0.085f });
                }
                Core(sculpt, knot + new Vector3(k * 0.045f, 0.012f, -0.008f), 0.046f);
                Vector3 along = underHat ? new Vector3(k * 0.7f, -0.2f, -0.6f).normalized : new Vector3(k * 0.86f, 0.5f, 0f).normalized;
                Binding(sculpt, knot + along * 0.012f, along, 0.045f, 0.03f, CharacterLook.bowRoseShade, OnHead);
                Vector3 bowUp = underHat ? Vector3.up : new Vector3(-k * 0.5f, 0.86f, 0f);
                Bow(sculpt, knot + along * 0.02f + (underHat ? new Vector3(k * 0.03f, 0.02f, 0.03f) : new Vector3(k * 0.012f, 0.035f, 0.052f)), new Vector3(k * 0.62f, 0.2f, -0.55f).normalized, bowUp, underHat ? 0.1f : 0.17f, underHat ? 0.09f : 0.17f, CharacterLook.bowRose, CharacterLook.bowRoseShade, OnHead);
            }
            int first = sculpt.vertexCount;
            Fringe(sculpt, natural, 9f);
            Cut lockCut = grooved.Shape(0.6f, 0.5f, 2.2f).Tone(0.2f, 0.74f).Steps(2);
            for (int k = -1; k <= 1; k += 2) Blade(sculpt, 0.08f, 0.04f, natural, lockCut, OnHead, On(k * 64f, 42f, 0.012f), On(k * 64f, 18f, 0.036f), new Vector3(k * 0.262f, 1.56f, 0.128f), new Vector3(k * 0.256f, 1.46f, 0.138f), new Vector3(k * 0.238f, 1.385f, 0.15f));
            if (underHat) Flatten(sculpt, first);
        }

        static void Fringe(Sculpt sculpt, Tones tones, float height)
        {
            Cut blunt = leaf.Shape(0.62f, 0.62f, 3.6f).Tone(0.16f, 0.76f).Steps(2);
            float[] yaws = { -44f, 44f, -23f, 23f, 0f };
            for (int i = 0; i < yaws.Length; i++)
            {
                float yaw = yaws[i];
                Blade(sculpt, 0.105f, 0.045f, tones, blunt, OnHead, On(yaw * 0.35f, 74f, 0.012f), On(yaw * 0.8f, 52f, 0.044f), On(yaw, 30f, 0.052f), On(yaw * 1.04f, height - Mathf.Abs(yaw) * 0.1f, 0.034f));
            }
        }

        static void Ringlets(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.742f, 1.712f, 1.62f, 1.5f, 0.018f, CharacterLook.strandShade, CharacterLook.strandDeep);
            Cut smooth = grooved.Shape(0.6f, 0.5f, 2f).Tone(0.14f, 0.7f);
            for (int i = 0; i < 5; i++) Feather(sculpt, 180f + (i - 2f) * 34f, 66f, 78f, (i - 2f) * 3f, 0.03f, 0f, 0.19f, 0.05f, natural, smooth, Nape);
            for (int k = -1; k <= 1; k += 2)
            {
                Blade(sculpt, 0.15f, 0.055f, natural, smooth, OnHead, On(k * 6f, 68f, 0.012f), On(k * 40f, 52f, 0.04f), On(k * 70f, 32f, 0.044f), On(k * 86f, 10f, 0.04f), On(k * 92f, -8f, 0.03f));
                Blade(sculpt, 0.13f, 0.055f, natural, smooth, OnHead, On(k * 2f, 62f, 0.014f), On(k * 14f, 46f, 0.05f), On(k * 36f, 27f, 0.054f), On(k * 56f, 9f, 0.044f), On(k * 66f, -4f, 0.034f));
                Blade(sculpt, 0.07f, 0.035f, natural, leaf, OnHead, On(k * 4f, 52f, 0.014f), On(k * 9f, 36f, 0.04f), On(k * 20f, 20f, 0.036f), On(k * 27f, 12f, 0.05f));
            }
            if (underHat) Flatten(sculpt);
            for (int k = -1; k <= 1; k += 2)
            {
                Drill(sculpt, 0.054f, 0.015f, 5, k, natural, Chest, new Vector3(k * 0.24f, 1.64f, 0.118f), new Vector3(k * 0.282f, 1.52f, 0.128f), new Vector3(k * 0.262f, 1.31f, 0.165f));
                Drill(sculpt, 0.07f, 0.016f, 6, k, natural, Nape, new Vector3(k * 0.235f, 1.64f, -0.02f), new Vector3(k * 0.325f, 1.55f, -0.035f), new Vector3(k * 0.325f, 1.335f, -0.06f));
                Drill(sculpt, 0.07f, 0.016f, 7, k, natural, Resting, new Vector3(k * 0.17f, 1.6f, -0.18f), new Vector3(k * 0.22f, 1.46f, -0.255f), new Vector3(k * 0.21f, 1.16f, -0.255f));
            }
            Drill(sculpt, 0.076f, 0.016f, 7, 1f, natural, Resting, new Vector3(0f, 1.6f, -0.2f), new Vector3(0f, 1.46f, -0.285f), new Vector3(0f, 1.1f, -0.265f));
            if (underHat) return;
            Strip(sculpt, 0.036f, 0.036f, 0.016f, CharacterLook.satin, CharacterLook.satinShade, OnHead, Vector3.zero, On(-93f, 4f, 0.044f), On(-92f, 34f, 0.05f), On(-91f, 62f, 0.042f), On(-90f, 80f, 0.036f), On(90f, 80f, 0.036f), On(91f, 62f, 0.042f), On(92f, 34f, 0.05f), On(93f, 4f, 0.044f));
            Bow(sculpt, On(62f, 58f, 0.075f), new Vector3(0.72f, -0.66f, 0.1f).normalized, new Vector3(0.6f, 0.72f, 0f).normalized, 0.17f, 0f, CharacterLook.satin, CharacterLook.satinShade, OnHead);
        }

        static readonly Tones silvery = new Tones(CharacterLook.silverDeep, CharacterLook.silverShade, CharacterLook.silver, CharacterLook.silverLight);

        static void Silver(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.742f, 1.712f, 1.625f, 1.5f, 0.018f, CharacterLook.silverDeep, CharacterLook.silverDeep);
            Cut sweep = grooved.Shape(0.6f, 0.46f, 1.7f).Tone(0.16f, 0.62f);
            for (int i = -2; i <= 2; i++) Feather(sculpt, 180f + i * 29f, 14f, 48f, i * 3f - 4f, 0.028f, 0.04f, 0.14f, 0.05f, silvery, sweep, Nape);
            for (int i = 0; i < 4; i++) Feather(sculpt, 180f + (i - 1.5f) * 36f, 62f, 58f, (i - 1.5f) * 4f - 6f, 0.05f, 0.05f, 0.18f, 0.06f, silvery, sweep, OnHead);
            Blade(sculpt, 0.12f, 0.055f, silvery, sweep, Chest, On(-60f, 48f, 0.01f), On(-76f, 26f, 0.045f), new Vector3(-0.288f, 1.58f, 0.05f), new Vector3(-0.272f, 1.44f, 0.09f), new Vector3(-0.236f, 1.31f, 0.185f), new Vector3(-0.24f, 1.17f, 0.215f));
            Blade(sculpt, 0.12f, 0.045f, silvery, sweep, OnHead, On(36f, 46f, 0.006f), On(58f, 30f, 0.03f), On(82f, 18f, 0.032f), On(106f, 3f, 0.034f), On(122f, -8f, 0.05f));
            Blade(sculpt, 0.15f, 0.055f, silvery, sweep, OnHead, On(32f, 66f, 0.008f), On(60f, 48f, 0.044f), On(86f, 34f, 0.05f), On(110f, 20f, 0.05f), On(130f, 8f, 0.1f));
            Blade(sculpt, 0.13f, 0.052f, silvery, sweep, OnHead, On(30f, 64f, 0.012f), On(-14f, 58f, 0.05f), On(-46f, 38f, 0.056f), On(-62f, 10f, 0.044f), On(-66f, -18f, 0.036f), On(-62f, -36f, 0.032f));
            Blade(sculpt, 0.155f, 0.058f, silvery, sweep, OnHead, On(32f, 62f, 0.014f), On(2f, 54f, 0.06f), On(-26f, 34f, 0.066f), On(-41f, 6f, 0.05f), On(-43f, -22f, 0.038f), On(-35f, -42f, 0.034f));
            Blade(sculpt, 0.14f, 0.055f, silvery, sweep, OnHead, On(33f, 58f, 0.014f), On(12f, 45f, 0.06f), On(-6f, 24f, 0.062f), On(-19f, -2f, 0.046f), On(-22f, -20f, 0.036f), On(-15f, -34f, 0.034f));
            Blade(sculpt, 0.085f, 0.045f, silvery, sweep, OnHead, On(36f, 54f, 0.012f), On(24f, 38f, 0.046f), On(11f, 20f, 0.046f), On(7f, 5f, 0.034f));
            if (underHat) Flatten(sculpt);
            Pin(sculpt, 66f, underHat ? 9f : 31f, underHat ? 0.034f : 0.066f, 52f, 0.1f, 0.018f, CharacterLook.satinShade);
            Pin(sculpt, 66f, underHat ? 9f : 31f, underHat ? 0.038f : 0.07f, -38f, 0.1f, 0.018f, CharacterLook.satinShade);
            if (underHat) return;
            Cut spike = grooved.Shape(0.8f, 0.24f, 1.4f).Tone(0.26f, 0.66f).Full(0.7f);
            Spike(sculpt, 170f, 78f, new Vector3(-0.1f, 2.03f, -0.2f), 0.13f, 0.06f, silvery, spike, OnHead);
            Spike(sculpt, 120f, 66f, new Vector3(0.2f, 1.98f, -0.22f), 0.13f, 0.06f, silvery, spike, OnHead);
            Spike(sculpt, -110f, 62f, new Vector3(-0.29f, 1.92f, -0.18f), 0.13f, 0.06f, silvery, spike, OnHead);
        }

        static void Topknot(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.742f, 1.712f, 1.632f, 1.53f, 0.014f, CharacterLook.strandShade, CharacterLook.strandDeep);
            float toHeight = underHat ? -14f : 68f;
            float[] starts = { 58f, 24f, 82f, 8f, 106f, -6f, 130f, -14f, 156f, -18f };
            for (int k = -1; k <= 1; k += 2)
            {
                for (int i = 0; i < starts.Length; i += 2) Pull(sculpt, k * starts[i], starts[i + 1], 180f, toHeight, 0.022f, 0.14f, 0.042f, i / 2);
                Pull(sculpt, k * 26f, 34f, 180f, toHeight, 0.022f, 0.14f, 0.042f, 1);
            }
            Pull(sculpt, 180f, underHat ? 60f : -20f, 180f, toHeight, 0.022f, 0.13f, 0.042f, 1);
            Cut curtain = grooved.Shape(0.6f, 0.46f, 1.8f).Tone(0.14f, 0.72f);
            for (int k = -1; k <= 1; k += 2)
            {
                Blade(sculpt, 0.12f, 0.05f, natural, curtain, OnHead, On(k * 2f, 62f, 0.016f), On(k * 14f, 46f, 0.052f), On(k * 36f, 26f, 0.058f), On(k * 56f, 0f, 0.046f), On(k * 62f, -24f, 0.05f));
                Blade(sculpt, 0.07f, 0.038f, natural, curtain, OnHead, On(k * 1f, 56f, 0.014f), On(k * 7f, 40f, 0.044f), On(k * 19f, 22f, 0.042f), On(k * 31f, 6f, 0.04f));
            }
            if (underHat) Flatten(sculpt);
            for (int k = -1; k <= 1; k += 2) Blade(sculpt, 0.07f, 0.04f, natural, grooved.Shape(0.4f, 0.5f, 1.8f).Tone(0.16f, 0.74f).Full(0.6f), Chest, underHat ? On(k * 72f, 4f, 0.01f) : On(k * 72f, 24f, 0.014f), new Vector3(k * 0.274f, 1.56f, 0.095f), new Vector3(k * 0.262f, 1.42f, 0.13f), new Vector3(k * 0.228f, 1.3f, 0.2f), new Vector3(k * 0.225f, 1.16f, 0.222f));
            float size = underHat ? 0.082f : 0.122f;
            Vector3 up = underHat ? new Vector3(0f, 0.1f, -1f).normalized : new Vector3(0f, 1f, -0.32f).normalized;
            Vector3 heart = underHat ? new Vector3(0f, 1.525f, -0.306f) : On(180f, 72f, 0f) + up * 0.105f;
            Knot(sculpt, heart, up, size);
            Binding(sculpt, heart - up * size * 0.72f, up, size * 0.66f, 0.03f, CharacterLook.bowRed, OnHead);
            Vector3 left = underHat ? new Vector3(-0.19f, -0.05f, -0.01f) : new Vector3(-0.2f, -0.09f, 0.03f);
            Vector3 right = underHat ? new Vector3(0.21f, 0.06f, -0.02f) : new Vector3(0.27f, 0.17f, -0.02f);
            var mirror = new Vector3(-1f, 1f, 1f);
            var shift = new Vector3(0f, 0f, underHat ? -0.02f : 0.022f);
            Stick(sculpt, heart + left, heart + right, 0.0095f, CharacterLook.bowRedShade, CharacterLook.gold);
            Stick(sculpt, heart + Vector3.Scale(left, mirror) + shift, heart + Vector3.Scale(right, mirror) + shift, 0.0095f, CharacterLook.bowRedShade, CharacterLook.gold);
            Vector3 hook = heart + right - new Vector3(0.012f, 0.008f, 0f);
            Shapes.Tube(sculpt, new[] { hook, hook + Vector3.down * 0.035f, hook + Vector3.down * 0.07f }, new[] { 0.004f, 0.004f, 0.004f }, 4, OnHead(hook), CharacterLook.gold, true, true, Vector3.forward);
            Shapes.Blob(sculpt, hook + Vector3.down * 0.078f, Vector3.one * 0.015f, Quaternion.identity, 2f, 2f, 4, 7, OnHead(hook), CharacterLook.emerald);
            Blade(sculpt, 0.026f, 0.024f, new Tones(CharacterLook.bowRedShade, CharacterLook.bowRedShade, CharacterLook.bowRed, CharacterLook.bowRed), leaf.Shape(0.4f, 0.75f, 5f).Full(0.8f).Steps(1), OnHead, Vector3.forward, new[] { hook + Vector3.down * 0.088f, hook + Vector3.down * 0.112f, hook + Vector3.down * 0.136f, hook + Vector3.down * 0.16f });
        }

        static void Knot(Sculpt sculpt, Vector3 center, Vector3 up, float radius)
        {
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, up);
            int from = sculpt.vertexCount;
            Shapes.Blob(sculpt, center, new Vector3(radius * 0.9f, radius * 0.74f, radius * 0.9f), turn, 2f, 2f, 6, 10, OnHead(center), CharacterLook.strandDeep);
            Dye(sculpt, from, Turn(center), 0.5f);
            Cut coil = grooved.Shape(0.4f, 0.44f, 1.9f).Tone(0.2f, 0.72f).Steps(2);
            for (int i = 0; i < 5; i++)
            {
                var points = new Vector3[6];
                for (int j = 0; j < points.Length; j++)
                {
                    float t = j / 5f;
                    float angle = (i * 72f + t * 190f) * Mathf.Deg2Rad;
                    float polar = Mathf.Lerp(2.15f, 0.16f, t);
                    points[j] = center + turn * new Vector3(Mathf.Sin(polar) * Mathf.Cos(angle), Mathf.Cos(polar) * 0.84f, Mathf.Sin(polar) * Mathf.Sin(angle)) * radius;
                }
                Blade(sculpt, radius * 0.86f, radius * 0.36f, natural, coil, OnHead, Vector3.zero, points, center);
            }
        }

        static void Warrior(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.742f, 1.712f, 1.632f, 1.53f, 0.014f, CharacterLook.strandShade, CharacterLook.strandDeep);
            float toHeight = underHat ? -10f : 54f;
            float[] starts = { 24f, 34f, 48f, 27f, 74f, 12f, 100f, -4f, 126f, -13f, 154f, -18f };
            for (int k = -1; k <= 1; k += 2)
            {
                for (int i = 0; i < starts.Length; i += 2) Pull(sculpt, k * starts[i], starts[i + 1], 180f, toHeight, 0.024f, 0.14f, 0.044f, i / 2);
            }
            Pull(sculpt, 0f, 36f, 180f, toHeight, 0.024f, 0.14f, 0.044f, 1);
            Pull(sculpt, 180f, underHat ? 60f : -20f, 180f, toHeight, 0.022f, 0.13f, 0.042f, 1);
            Cut fang = grooved.Shape(0.5f, 0.42f, 1.5f).Tone(0.16f, 0.7f);
            Blade(sculpt, 0.095f, 0.05f, natural, fang, OnHead, On(12f, 58f, 0.012f), On(-4f, 46f, 0.058f), On(-14f, 24f, 0.062f), On(-16f, 2f, 0.045f), On(-9f, -12f, 0.034f));
            Blade(sculpt, 0.085f, 0.045f, natural, fang, OnHead, On(16f, 56f, 0.012f), On(24f, 42f, 0.052f), On(30f, 22f, 0.054f), On(30f, 6f, 0.05f));
            for (int k = -1; k <= 1; k += 2) Blade(sculpt, 0.09f, 0.048f, natural, fang, OnHead, On(k * 44f, 50f, 0.012f), On(k * 58f, 28f, 0.05f), new Vector3(k * 0.268f, 1.6f, 0.135f), new Vector3(k * 0.276f, 1.48f, 0.14f), new Vector3(k * 0.25f, 1.36f, 0.17f));
            if (underHat) Flatten(sculpt);
            Vector3 way = underHat ? new Vector3(0f, -0.25f, -1f).normalized : new Vector3(0f, 0.8f, -0.62f).normalized;
            Vector3 knot = On(180f, toHeight, 0.02f);
            for (int i = 0; i < 3; i++) Binding(sculpt, knot + way * (0.012f + i * 0.02f), way, 0.052f - Mathf.Abs(i - 1f) * 0.004f, 0.02f, i == 1 ? CharacterLook.bowRedShade : CharacterLook.bowRed, OnHead);
            Core(sculpt, knot + way * 0.07f, 0.05f);
            Cut crest = grooved.Shape(0.7f, 0.3f, 1.4f).Tone(0.24f, 0.66f).Full(0.7f);
            for (int k = -1; k <= 1 && !underHat; k += 2)
            {
                Spike(sculpt, 180f - k * 24f, 60f, new Vector3(k * 0.23f, 2.02f, -0.15f), 0.085f, 0.05f, natural, crest, OnHead);
                Spike(sculpt, 180f - k * 38f, 48f, new Vector3(k * 0.31f, 1.9f, -0.21f), 0.08f, 0.045f, natural, crest, OnHead);
            }
            Cut mane = grooved.Shape(0.36f, 0.5f, 1.7f).Tone(0.14f, 0.64f).Full(0.7f).Steps(2);
            Vector3 start = knot + way * 0.05f;
            Vector3[] spine = underHat
                ? new[] { start, start + new Vector3(0f, -0.03f, -0.075f), new Vector3(0f, 1.36f, -0.36f), new Vector3(0f, 1.18f, -0.325f), new Vector3(0f, 0.98f, -0.34f) }
                : new[] { start, start + way * 0.12f, new Vector3(0f, 1.92f, -0.42f), new Vector3(0f, 1.62f, -0.48f), new Vector3(0f, 1.36f, -0.425f), new Vector3(0f, 1.04f, -0.44f) };
            Vector2[] spread = underHat
                ? new[] { Vector2.zero, new Vector2(0.045f, 0.025f), new Vector2(0.105f, 0.04f), new Vector2(0.1f, 0.04f), new Vector2(0.15f, 0.04f) }
                : new[] { Vector2.zero, new Vector2(0.05f, 0.045f), new Vector2(0.15f, 0.055f), new Vector2(0.18f, 0.08f), new Vector2(0.15f, 0.065f), new Vector2(0.23f, 0.08f) };
            for (int i = 0; i < 7; i++) Lash(sculpt, 180f + i * 360f / 7f, i % 3 == 0 ? 0f : i % 3 == 1 ? 0.17f : 0.09f, spine, spread, underHat ? 0.13f : 0.155f, underHat ? 0.065f : 0.075f, mane, underHat ? LowMane : Mane);
            for (int k = -1; k <= 1; k += 2)
            {
                if (underHat) Strip(sculpt, 0.016f, 0.032f, 0.008f, CharacterLook.bowRed, CharacterLook.bowRedShade, LowMane, new Vector3(k, 0f, -0.6f), knot + way * 0.03f + new Vector3(k * 0.045f, 0f, 0f), knot + new Vector3(k * 0.12f, -0.03f, -0.05f), new Vector3(k * 0.15f, 1.38f, -0.31f), new Vector3(k * 0.16f, 1.24f, -0.3f));
                else Strip(sculpt, 0.018f, 0.036f, 0.008f, CharacterLook.bowRed, CharacterLook.bowRedShade, Mane, new Vector3(k, 0f, -0.6f), knot + way * 0.03f + new Vector3(k * 0.045f, 0f, 0f), knot + new Vector3(k * 0.15f, 0.03f, -0.07f), knot + new Vector3(k * 0.23f, -0.1f, -0.13f), knot + new Vector3(k * 0.24f, -0.28f, -0.15f), knot + new Vector3(k * 0.28f, -0.42f, -0.14f));
            }
        }

        static void Flame(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.74f, 1.712f, 1.64f, 1.56f, 0.005f, CharacterLook.strandDeep, CharacterLook.strandDeep);
            var outer = new Tones(CharacterLook.ember, CharacterLook.emberDeep, CharacterLook.ember, CharacterLook.flame);
            var middle = new Tones(CharacterLook.ember, CharacterLook.ember, CharacterLook.flame, CharacterLook.flameLight);
            var inner = new Tones(CharacterLook.flame, CharacterLook.flame, CharacterLook.flameLight, CharacterLook.flameTip);
            Cut tongue = grooved.Shape(0.7f, 0.3f, 1.35f).Tone(0.3f, 0.66f).Full(0.8f);
            Cut trail = grooved.Shape(0.6f, 0.36f, 1.4f).Tone(0.34f, 0.68f).Full(0.6f);
            for (int j = 0; j < 3 && !underHat; j++)
            {
                float height = 40f - j * 24f;
                float reach = 0.2f - j * 0.03f;
                float lick = j % 2 == 0 ? 1f : -1f;
                for (int k = -1; k <= 1; k += 2) Blade(sculpt, 0.14f, 0.065f, outer, trail, Nape, On(180f + k * 12f, height + 4f, -0.004f), On(180f + k * 18f, height - 8f, 0.055f), On(180f + k * 20f, height - 24f, reach * 0.48f), On(180f + k * (30f - lick * 3f), height - 38f, reach * 0.82f));
                Blade(sculpt, 0.15f, 0.075f, j == 1 ? inner : middle, trail, Nape, On(180f, height + 12f, -0.004f), On(180f - lick * 5f, height - 2f, 0.075f), On(180f + lick * 2f, height - 20f, reach * 0.64f), On(180f + lick * 9f, height - 34f, reach));
            }
            for (int i = 0; i < 5 && underHat; i++)
            {
                float yaw = 180f + (i - 2f) * 15f;
                Blade(sculpt, 0.12f, 0.055f, i == 2 ? inner : i % 2 == 1 ? middle : outer, trail, Nape, On(yaw, 8f, 0f), On(yaw, -4f, 0.022f), On(yaw + (i - 2f) * 2f, -18f, 0.045f), On(yaw + (i - 2f) * 4f, -36f + Mathf.Abs(i - 2f) * 5f, 0.1f));
            }
            for (int i = 0; i < 6 && !underHat; i++)
            {
                float t = i / 5f;
                float angle = Mathf.Lerp(31f, 128f, t);
                float height = 0.18f + 0.19f * Mathf.Sin(Mathf.Clamp01(t * 0.72f + 0.12f) * Mathf.PI);
                float lick = i % 2 == 0 ? 1f : -1f;
                for (int k = -1; k <= 1; k += 2) Lick(sculpt, angle + 6f, k * 17f, height * 0.66f, k * 0.075f, 0.12f, 0.075f, outer, tongue);
                Lick(sculpt, angle, lick * 3f, height, lick * 0.035f, 0.15f, 0.095f, i % 3 == 1 ? inner : middle, tongue);
            }
            if (!underHat) return;
            Cut bang = grooved.Shape(0.7f, 0.4f, 1.5f).Tone(0.36f, 0.7f);
            Blade(sculpt, 0.075f, 0.04f, outer, bang, OnHead, On(-24f, 26f, 0.004f), On(-20f, 17f, 0.018f), On(-20f, 7f, 0.026f), On(-26f, 0f, 0.034f));
            Blade(sculpt, 0.075f, 0.04f, outer, bang, OnHead, On(22f, 26f, 0.004f), On(20f, 17f, 0.018f), On(20f, 6f, 0.026f), On(27f, -2f, 0.034f));
            Blade(sculpt, 0.085f, 0.045f, middle, bang, OnHead, On(0f, 28f, 0.004f), On(-2f, 17f, 0.022f), On(0f, 4f, 0.03f), On(-7f, -7f, 0.036f));
            Flatten(sculpt);
        }

        static void Lick(
            Sculpt sculpt,
            float angle,
            float side,
            float height,
            float bend,
            float width,
            float thick,
            Tones tones,
            Cut cut
        )
        {
            float a = angle * Mathf.Deg2Rad;
            float s = side * Mathf.Deg2Rad;
            var way = new Vector3(Mathf.Sin(s), Mathf.Cos(s) * Mathf.Sin(a), Mathf.Cos(s) * Mathf.Cos(a));
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            float elevation = Mathf.Asin(way.y) * Mathf.Rad2Deg;
            CharacterHair.Surface(yaw, elevation, out Vector3 point, out Vector3 normal);
            Vector3 up = Vector3.Slerp(normal, angle < 100f ? new Vector3(way.x * 1.2f, 1f, -0.05f) : new Vector3(way.x * 1.2f, 0.55f, -1f), 0.5f).normalized;
            Vector3 back = Vector3.Cross(up, Vector3.right).normalized;
            if (back.z > 0f || angle > 150f && back.y > 0f) back = -back;
            var points = new[] { point - normal * 0.012f, point + up * height * 0.34f - back * height * 0.06f + Vector3.right * bend * 0.7f, point + up * height * 0.68f + back * height * 0.14f + Vector3.right * bend * 0.2f, point + up * height + back * height * 0.5f + Vector3.right * bend * 1.6f };
            Blade(sculpt, width, thick, tones, cut, OnHead, Vector3.right * (side == 0f ? 1f : Mathf.Sign(side)), points);
        }

        static void Cloud(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.735f, 1.705f, 1.62f, 1.51f, 0.02f, CharacterLook.strandShade, CharacterLook.strandDeep);
            float[] puffs =
            {
                -30f, 36f, 0.02f, 0.122f, 11f, 40f, 0.015f, 0.1f, 45f, 33f, 0.025f, 0.12f, -78f, 24f, 0.03f, 0.135f, 86f, 20f, 0.03f, 0.135f,
                -122f, 5f, 0.03f, 0.13f, 126f, 4f, 0.03f, 0.125f, 180f, 2f, 0.03f, 0.145f, -34f, 68f, 0.045f, 0.16f, 50f, 64f, 0.045f, 0.165f, -112f, 50f, 0.05f, 0.17f, 126f, 46f, 0.045f, 0.165f, 178f, 48f, 0.05f, 0.17f, 0f, 88f, 0.09f, 0.175f
            };
            if (underHat) puffs = new[]
            {
                74f, 2f, 0.012f, 0.046f, -74f, 2f, 0.012f, 0.046f, 104f, -6f, 0.02f, 0.066f, -104f, -6f, 0.02f, 0.066f, 130f, -11f, 0.022f, 0.072f, -130f, -11f, 0.022f, 0.072f, 156f, -15f, 0.022f, 0.074f, -156f, -15f, 0.022f, 0.074f, 180f, -12f, 0.02f, 0.078f,
                0f, 12f, 0.002f, 0.03f, 16f, 12f, 0.002f, 0.036f, -16f, 12f, 0.002f, 0.036f, 35f, 10.5f, 0.002f, 0.038f, -35f, 10.5f, 0.002f, 0.038f, 55f, 7f, 0.004f, 0.042f, -55f, 7f, 0.004f, 0.042f
            };
            if (underHat) Flatten(sculpt);
            for (int i = 0; i < puffs.Length; i += 4) Puff(sculpt, On(puffs[i], puffs[i + 1], puffs[i + 2]), puffs[i + 3], Mathf.InverseLerp(90f, -10f, puffs[i + 1]), natural, OnHead);
            Vector3 clip = On(underHat ? 46f : 40f, underHat ? 9f : 50f, underHat ? 0.056f : 0.2f);
            Star(sculpt, clip, Away(clip), underHat ? 0.042f : 0.075f, underHat ? 0.014f : 0.024f, -12f, CharacterLook.starEye, CharacterLook.pencil);
            if (underHat) return;
            int[] curled = { 0, 3, 4, 7, 8, 10, 12 };
            foreach (int index in curled) Swirl(sculpt, On(puffs[index * 4], puffs[index * 4 + 1], puffs[index * 4 + 2]), puffs[index * 4 + 3], index % 2 == 0 ? 1f : -1f);
        }

        static void Swirl(Sculpt sculpt, Vector3 center, float radius, float hand)
        {
            Vector3 facing = Vector3.Slerp(Away(center), Vector3.up, 0.12f).normalized;
            Quaternion turn = Quaternion.LookRotation(facing, Vector3.up);
            var points = new Vector3[8];
            for (int i = 0; i < points.Length; i++)
            {
                float t = i / (points.Length - 1f);
                float angle = hand * (t * 470f - 150f) * Mathf.Deg2Rad;
                float polar = Mathf.Lerp(1.12f, 0.12f, Mathf.Pow(t, 0.85f));
                points[i] = center + turn * new Vector3(Mathf.Sin(polar) * Mathf.Sin(angle), Mathf.Sin(polar) * Mathf.Cos(angle), Mathf.Cos(polar)) * radius * 0.985f;
            }
            Blade(sculpt, radius * 0.46f, radius * 0.24f, new Tones(CharacterLook.strandShade, CharacterLook.strand, CharacterLook.strandLight, CharacterLook.strandLight), leaf.Shape(0.25f, 0.45f, 2.2f).Tone(0.3f, 0.6f).Steps(2), OnHead, Vector3.zero, points, center);
        }

        static readonly Tones cherried = new Tones(CharacterLook.cherryDeep, CharacterLook.cherryShade, CharacterLook.cherry, CharacterLook.cherryLight);

        static void Split(Sculpt sculpt, bool underHat)
        {
            HeadShell.Build(sculpt, new ShellSpec
            {
                bottom = theta => HeadShell.Around(theta, 1.742f, 1.712f, 1.62f, 1.5f) + 0.012f * (Ridge(theta, 15f) - 0.5f),
                thickness = (theta, v) => 0.014f + 0.018f * CharacterBody.Smooth(0.3f, 1f, v) + 0.005f * Ridge(theta, 15f) * (1f - CharacterBody.Smooth(0.6f, 0.95f, v)),
                slotAt = (theta, v) => Mathf.Sin(theta) > 0f ? CharacterLook.strandShade : CharacterLook.cherryShade,
                slot = CharacterLook.strandShade,
                rimSlot = CharacterLook.strandDeep,
                columns = 30,
                rows = 6,
                influenceAt = Nape
            });
            Cut layer = grooved.Shape(0.6f, 0.48f, 1.7f).Tone(0.16f, 0.72f);
            for (int k = -1; k <= 1; k += 2)
            {
                Tones tones = k > 0 ? natural : cherried;
                for (int i = 0; i < 3; i++)
                {
                    float x = k * (0.045f + i * 0.085f);
                    float yaw = 180f - k * (11f + i * 25f);
                    Blade(sculpt, 0.125f, 0.05f, tones, layer, Resting, On(yaw, 8f, 0.004f), On(yaw, -12f, 0.03f), new Vector3(x * 1.05f, 1.42f, -0.262f + i * 0.02f), new Vector3(x * 1.12f, 1.31f, -0.25f + i * 0.012f), new Vector3(x * 1.45f, 1.2f + i * 0.03f, -0.3f));
                    Feather(sculpt, 180f - k * (15f + i * 34f), 62f, 62f, k * -3f, 0.052f, 0.065f, 0.17f, 0.06f, tones, layer, OnHead);
                }
                Blade(sculpt, 0.12f, 0.05f, tones, layer, Chest, On(k * 62f, 48f, 0.008f), On(k * 70f, 24f, 0.05f), new Vector3(k * 0.282f, 1.56f, 0.085f), new Vector3(k * 0.262f, 1.42f, 0.125f), new Vector3(k * 0.24f, 1.31f, 0.195f), new Vector3(k * 0.27f, 1.2f, 0.235f));
                Blade(sculpt, 0.12f, 0.052f, tones, layer, OnHead, On(k * 5f, 68f, 0.012f), On(k * 28f, 50f, 0.055f), On(k * 40f, 26f, 0.06f), On(k * 45f, 2f, 0.045f), On(k * 52f, -12f, 0.056f));
                Blade(sculpt, 0.1f, 0.05f, tones, layer, OnHead, On(k * 3f, 66f, 0.012f), On(k * 14f, 48f, 0.056f), On(k * 17f, 26f, 0.058f), On(k * 14f, 7f, 0.042f), On(k * 8f, -4f, 0.036f));
            }
            if (underHat) Flatten(sculpt);
            for (int i = 0; i < 2; i++) Pin(sculpt, -39f, underHat ? 8f : 25f, underHat ? 0.034f : 0.1f, i == 0 ? 48f : -48f, 0.092f, 0.018f, CharacterLook.satinShade);
            if (underHat) return;
            Cut horn = grooved.Shape(0.9f, 0.12f, 1.5f).Tone(0.3f, 0.62f).Full(0.9f);
            for (int k = -1; k <= 1; k += 2)
            {
                Tones tones = k > 0 ? natural : cherried;
                Blade(sculpt, 0.15f, 0.1f, tones, horn, OnHead, new Vector3(k * 0.3f, 0f, 1f), new[] { On(k * 62f, 56f, -0.01f), new Vector3(k * 0.225f, 1.925f, 0.035f), new Vector3(k * 0.27f, 2.01f, 0.02f), new Vector3(k * 0.225f, 2.13f, -0.02f) });
                Binding(sculpt, new Vector3(k * 0.212f, 1.905f, 0.036f), new Vector3(k * 0.45f, 0.86f, 0f), 0.064f, 0.03f, CharacterLook.satinShade, OnHead, 0.94f);
            }
        }

        static void Ribbons(Sculpt sculpt, bool underHat)
        {
            Skull(sculpt, 1.742f, 1.712f, 1.61f, 1.49f, 0.018f, CharacterLook.strandShade, CharacterLook.strandDeep);
            Cut wave = grooved.Shape(0.6f, 0.5f, 2f).Tone(0.1f, 0.74f).Steps(2);
            for (int i = -3; i <= 3; i++)
            {
                float yaw = 180f - i * 25f;
                float x = i * 0.076f;
                float edge = Mathf.Abs(i) / 3f;
                float ripple = i % 2 == 0 ? 0.026f : -0.026f;
                float step = i % 2 == 0 ? 0f : 0.024f;
                float low = 0.74f + 0.09f * (Mathf.Abs(i) % 2) + 0.05f * edge;
                Blade(sculpt, 0.145f, 0.062f, natural, wave, Resting, On(yaw, 52f, 0.004f), On(yaw, 16f, 0.034f + step), new Vector3(x * 1.08f, 1.45f, -0.27f + edge * 0.05f - step), new Vector3(x * 1.14f + ripple, 1.24f, -0.256f + edge * 0.025f - step), new Vector3(x * 1.2f - ripple, 1.02f, -0.244f + edge * 0.02f - step), new Vector3(x * 1.32f + ripple, low, -0.27f + edge * 0.02f - step));
            }
            for (int i = 0; i < 4; i++) Feather(sculpt, 180f + (i - 1.5f) * 36f, 74f, 82f, (i - 1.5f) * 2f, 0.052f, 0.02f, 0.19f, 0.055f, natural, grooved.Shape(0.5f, 0.55f, 1.8f).Tone(0.12f, 0.72f), Nape);
            Fringe(sculpt, natural, 10f);
            Cut lockCut = grooved.Shape(0.6f, 0.5f, 2f).Tone(0.16f, 0.76f).Steps(2);
            for (int k = -1; k <= 1; k += 2)
            {
                Blade(sculpt, 0.13f, 0.05f, natural, lockCut, Nape, On(k * 58f, 52f, 0.008f), On(k * 78f, 30f, 0.05f), On(k * 92f, 6f, 0.05f), new Vector3(k * 0.286f, 1.47f, -0.05f), new Vector3(k * 0.3f, 1.37f, -0.075f));
                Blade(sculpt, 0.085f, 0.048f, natural, lockCut, Chest, On(k * 62f, 42f, 0.012f), On(k * 65f, 18f, 0.044f), new Vector3(k * 0.276f, 1.54f, 0.12f), new Vector3(k * 0.26f, 1.4f, 0.14f), new Vector3(k * 0.222f, 1.27f, 0.21f), new Vector3(k * 0.205f, 1.1f, 0.222f), new Vector3(k * 0.225f, 0.96f, 0.215f));
            }
            if (underHat) Flatten(sculpt);
            for (int k = -1; k <= 1; k += 2)
            {
                var tie = new Vector3(k * 0.208f, 1.13f, 0.226f);
                Binding(sculpt, tie, Vector3.down, 0.036f, 0.024f, CharacterLook.bowSkyShade, Chest);
                Bow(sculpt, tie + new Vector3(0f, 0f, 0.036f), Vector3.right, Vector3.up, 0.085f, 0.1f, CharacterLook.beadC, CharacterLook.bowSkyShade, Chest);
            }
            Vector3 place = underHat ? new Vector3(0f, 1.52f, -0.305f) : On(180f, 40f, 0.085f);
            Bow(sculpt, place, Vector3.right, underHat ? Vector3.up : new Vector3(0f, 0.9f, 0.42f).normalized, underHat ? 0.2f : 0.29f, underHat ? 0.34f : 0.5f, CharacterLook.beadC, CharacterLook.bowSkyShade, underHat ? Nape : OnHead, Resting, underHat ? 0.02f : 0.085f);
        }
    }
}
