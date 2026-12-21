using UnityEngine;

namespace Ilhado.EditorTools
{
    public class WeaponModel
    {
        public readonly MeshKit kit = new MeshKit();
        public Vector3 muzzle;
        public float sightHeight;
        public float sightDistance = 0.22f;
        public MeshKit bolt;
        public Vector3 boltPivot;
        public float boltTravel;
    }

    public static partial class WeaponModels
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Quaternion R(float x, float y, float z) => Quaternion.Euler(x, y, z);

        static void Tube(MeshKit kit, Vector3 start, float radius, float length, Swatch swatch, int sides = 8)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(start, Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            kit.Prism(Vector3.zero, radius, radius, length, sides, swatch);
            kit.matrix = previous;
        }

        static void Cone(MeshKit kit, Vector3 start, float radius, float length, Swatch swatch, int sides = 8)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(start, Quaternion.Euler(90f, 0f, 0f), Vector3.one);
            kit.Prism(Vector3.zero, radius, 0f, length, sides, swatch);
            kit.matrix = previous;
        }

        static void Bar(MeshKit kit, Vector3 from, Vector3 to, Vector2 thickness, Swatch swatch)
        {
            Vector3 axis = to - from;
            float length = axis.magnitude;
            if (length < 0.0001f) return;
            Vector3 up = Mathf.Abs(Vector3.Dot(axis / length, Vector3.up)) > 0.98f ? Vector3.forward : Vector3.up;
            kit.Box((from + to) * 0.5f, Quaternion.LookRotation(axis / length, up), new Vector3(thickness.x, thickness.y, length), swatch);
        }

        public static MeshKit Knife()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0f, 0f), V(0.028f, 0.1f, 0.034f), Swatch.Rubber);
            kit.Box(V(0f, -0.056f, 0f), V(0.032f, 0.012f, 0.038f), Swatch.MetalDark);
            kit.Box(V(0f, 0.056f, 0.004f), V(0.036f, 0.01f, 0.054f), Swatch.MetalDark);
            kit.Box(V(0f, 0.13f, 0f), V(0.007f, 0.14f, 0.032f), Swatch.MetalLight);
            kit.Box(V(0f, 0.2f, -0.004f), R(45f, 0f, 0f), V(0.007f, 0.024f, 0.024f), Swatch.MetalLight);
            kit.Box(V(0.0037f, 0.12f, -0.006f), V(0.001f, 0.1f, 0.004f), Swatch.MetalDark);
            kit.Box(V(-0.0037f, 0.12f, -0.006f), V(0.001f, 0.1f, 0.004f), Swatch.MetalDark);
            for (int i = 0; i < 5; i++)
                kit.Box(V(0, -.047f + .021f * i, 0), R(0, 0, -8), V(.041f, .01f, .041f), i == 4 ? Swatch.MetalLight : Swatch.Leather);
            return kit;
        }

        public static MeshKit Machete()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0f, 0f), V(0.03f, 0.12f, 0.036f), Swatch.WoodDark);
            kit.Box(V(0.016f, -0.025f, 0f), V(0.003f, 0.009f, 0.009f), Swatch.Gold);
            kit.Box(V(0.016f, 0.025f, 0f), V(0.003f, 0.009f, 0.009f), Swatch.Gold);
            kit.Box(V(-0.016f, -0.025f, 0f), V(0.003f, 0.009f, 0.009f), Swatch.Gold);
            kit.Box(V(-0.016f, 0.025f, 0f), V(0.003f, 0.009f, 0.009f), Swatch.Gold);
            kit.Box(V(0f, 0.066f, 0.002f), V(0.012f, 0.012f, 0.054f), Swatch.MetalDark);
            kit.Box(V(0f, 0.27f, 0.008f), V(0.006f, 0.4f, 0.05f), Swatch.MetalLight);
            kit.Box(V(0f, 0.27f, -0.017f), V(0.007f, 0.4f, 0.006f), Swatch.MetalDark);
            kit.Box(V(0f, 0.45f, 0.018f), R(-12f, 0f, 0f), V(0.006f, 0.07f, 0.066f), Swatch.MetalLight);
            for (int i = 0; i < 5; i++)
                kit.Box(V(0, -.047f + .021f * i, 0), R(0, 0, -8), V(.041f, .01f, .041f), i == 4 ? Swatch.Red : Swatch.Leather);
            return kit;
        }

        public static MeshKit Axe()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.12f, 0f), V(0.034f, 0.6f, 0.034f), Swatch.WoodLight);
            kit.Box(V(0f, 0f, 0f), V(0.038f, 0.12f, 0.038f), Swatch.Leather);
            kit.Box(V(0f, 0.39f, 0.035f), V(0.032f, 0.09f, 0.11f), Swatch.MetalDark);
            kit.Box(V(0f, 0.39f, 0.1f), V(0.022f, 0.13f, 0.032f), Swatch.MetalLight);
            kit.Box(V(0f, 0.39f, -0.035f), V(0.036f, 0.06f, 0.032f), Swatch.MetalDark);
            for (int i = 0; i < 5; i++)
                kit.Box(V(0, -.047f + .021f * i, 0), R(0, 0, -8), V(.041f, .01f, .041f), i == 4 ? Swatch.ClothOrange : Swatch.Leather);
            return kit;
        }

        public static MeshKit Pickaxe()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.12f, 0f), V(0.034f, 0.6f, 0.034f), Swatch.WoodLight);
            kit.Box(V(0f, 0f, 0f), V(0.038f, 0.12f, 0.038f), Swatch.Leather);
            kit.Box(V(0f, 0.4f, 0f), V(0.032f, 0.044f, 0.08f), Swatch.MetalDark);
            Bar(kit, V(0f, 0.4f, 0.035f), V(0f, 0.36f, 0.2f), new Vector2(0.026f, 0.03f), Swatch.MetalDark);
            Bar(kit, V(0f, 0.36f, 0.195f), V(0f, 0.33f, 0.245f), new Vector2(0.016f, 0.016f), Swatch.MetalLight);
            Bar(kit, V(0f, 0.4f, -0.035f), V(0f, 0.37f, -0.18f), new Vector2(0.026f, 0.03f), Swatch.MetalDark);
            kit.Box(V(0f, 0.366f, -0.19f), V(0.042f, 0.022f, 0.022f), Swatch.MetalLight);
            for (int i = 0; i < 5; i++)
                kit.Box(V(0, -.047f + .021f * i, 0), R(0, 0, -8), V(.041f, .01f, .041f), i == 4 ? Swatch.ClothBlue : Swatch.Leather);
            return kit;
        }

        public static MeshKit Hammer()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.06f, 0f), V(0.03f, 0.3f, 0.03f), Swatch.WoodDark);
            kit.Box(V(0f, -0.02f, 0f), V(0.034f, 0.12f, 0.034f), Swatch.Rubber);
            kit.Box(V(0f, 0.22f, 0.01f), V(0.034f, 0.042f, 0.12f), Swatch.MetalDark);
            kit.Box(V(0f, 0.22f, 0.075f), V(0.038f, 0.038f, 0.014f), Swatch.MetalLight);
            kit.Box(V(0.007f, 0.206f, -0.07f), R(-30f, 0f, 0f), V(0.011f, 0.013f, 0.05f), Swatch.MetalDark);
            kit.Box(V(-0.007f, 0.206f, -0.07f), R(-30f, 0f, 0f), V(0.011f, 0.013f, 0.05f), Swatch.MetalDark);
            for (int i = 0; i < 5; i++)
                kit.Box(V(0, -.047f + .021f * i, 0), R(0, 0, -8), V(.041f, .01f, .041f), i == 4 ? Swatch.Gold : Swatch.Leather);
            return kit;
        }

        public static MeshKit Bat()
        {
            var kit = new MeshKit();
            kit.Prism(V(0f, -0.115f, 0f), 0.026f, 0.024f, 0.022f, 8, Swatch.WoodDark);
            kit.Prism(V(0f, -0.093f, 0f), 0.017f, 0.021f, 0.26f, 8, Swatch.WoodLight);
            kit.Prism(V(0f, -0.09f, 0f), 0.019f, 0.02f, 0.15f, 8, Swatch.ClothBlack);
            kit.Prism(V(0f, 0.167f, 0f), 0.021f, 0.038f, 0.42f, 8, Swatch.WoodLight);
            kit.Prism(V(0f, 0.587f, 0f), 0.038f, 0.03f, 0.03f, 8, Swatch.WoodLight);
            kit.Prism(V(0f, 0.3f, 0f), 0.0285f, 0.031f, 0.03f, 8, Swatch.Red);
            for (int i = 0; i < 5; i++)
                kit.Box(V(0, -.047f + .021f * i, 0), R(0, 0, -8), V(.041f, .01f, .041f), i == 4 ? Swatch.ClothWhite : Swatch.Leather);
            return kit;
        }

        public static MeshKit Grenade()
        {
            var kit = new MeshKit();
            kit.Prism(V(0f, -0.042f, 0f), 0.026f, 0.034f, 0.02f, 8, Swatch.ClothOlive);
            kit.Prism(V(0f, -0.022f, 0f), 0.034f, 0.034f, 0.044f, 8, Swatch.ClothOlive);
            kit.Prism(V(0f, 0.022f, 0f), 0.034f, 0.018f, 0.02f, 8, Swatch.ClothOlive);
            kit.Prism(V(0f, -0.002f, 0f), 0.0355f, 0.0355f, 0.006f, 8, Swatch.ClothGreen);
            kit.Box(V(0f, 0.05f, 0f), V(0.024f, 0.02f, 0.024f), Swatch.MetalDark);
            Bar(kit, V(0.013f, 0.056f, 0f), V(0.036f, -0.018f, 0f), new Vector2(0.014f, 0.005f), Swatch.MetalLight);
            kit.Box(V(-0.019f, 0.054f, 0f), V(0.005f, 0.022f, 0.022f), Swatch.Gold);
            kit.Prism(V(0,.017f,0), .036f,.036f,.006f,8,Swatch.ClothYellow);
            return kit;
        }

        public static MeshKit C4()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.025f, 0f), V(0.16f, 0.05f, 0.1f), Swatch.Paper);
            kit.Box(V(0.045f, 0.025f, 0f), V(0.02f, 0.053f, 0.103f), Swatch.ClothOlive);
            kit.Box(V(-0.045f, 0.025f, 0f), V(0.02f, 0.053f, 0.103f), Swatch.ClothOlive);
            kit.Box(V(0f, 0.059f, 0f), V(0.052f, 0.018f, 0.042f), Swatch.Black);
            kit.Box(V(0.032f, 0.062f, 0.016f), V(0.044f, 0.005f, 0.005f), Swatch.Red);
            kit.Box(V(0.032f, 0.062f, -0.016f), V(0.044f, 0.005f, 0.005f), Swatch.ClothBlue);
            kit.Box(V(-0.012f, 0.07f, 0f), V(0.009f, 0.006f, 0.009f), Swatch.Red);
            kit.Box(V(0.012f, 0.0685f, 0f), V(0.014f, 0.003f, 0.02f), Swatch.Neon);
            for (int i = -1; i <= 1; i++) kit.Box(V(i*.012f,.067f,.019f), V(.007f,.007f,.008f), Swatch.Red);
            return kit;
        }

        public static MeshKit Molotov()
        {
            var kit = new MeshKit();
            kit.Prism(V(0f, -0.08f, 0f), 0.034f, 0.036f, 0.12f, 8, Swatch.LeafDark);
            kit.Prism(V(0f, 0.04f, 0f), 0.036f, 0.014f, 0.03f, 8, Swatch.LeafDark);
            kit.Prism(V(0f, 0.07f, 0f), 0.013f, 0.013f, 0.05f, 6, Swatch.LeafDark);
            kit.Box(V(0f, -0.02f, 0.034f), V(0.044f, 0.05f, 0.006f), Swatch.Paper);
            kit.Box(V(0f, 0.13f, 0f), V(0.028f, 0.04f, 0.028f), Swatch.ClothKhaki);
            Bar(kit, V(0f, 0.13f, 0.01f), V(0.02f, 0.09f, 0.03f), new Vector2(0.022f, 0.006f), Swatch.ClothKhaki);
            kit.Box(V(0f, 0.155f, 0f), V(0.02f, 0.014f, 0.02f), Swatch.Fire);
            kit.Prism(V(0,-.054f,0), .037f,.038f,.053f,8,Swatch.ClothKhaki);
            kit.Prism(V(0,-.023f,0), .038f,.039f,.012f,8,Swatch.Red);
            return kit;
        }

        public static MeshKit AmmoBox(Swatch box, Swatch bullet, Swatch tip, float bulletLength)
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.022f, 0f), V(0.09f, 0.044f, 0.065f), box);
            kit.Box(V(0f, 0.045f, 0.028f), V(0.092f, 0.004f, 0.012f), Swatch.Paper);
            for (int row = 0; row < 2; row++)
            {
                for (int column = 0; column < 4; column++)
                {
                    var position = V(-0.03f + column * 0.02f, 0.044f, -0.012f + row * 0.02f);
                    kit.Prism(position, 0.007f, 0.007f, bulletLength, 6, bullet);
                    kit.Prism(position + Vector3.up * bulletLength, 0.007f, 0.002f, bulletLength * 0.5f, 6, tip);
                }
            }
            return kit;
        }

        public static MeshKit AmmoCan()
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.04f, 0f), V(0.12f, 0.08f, 0.06f), Swatch.ClothOlive);
            kit.Box(V(0f, 0.083f, 0f), V(0.124f, 0.008f, 0.064f), Swatch.MetalDark);
            kit.Box(V(0f, 0.092f, 0f), V(0.05f, 0.008f, 0.01f), Swatch.MetalDark);
            kit.Box(V(0f, 0.045f, 0.031f), V(0.1f, 0.016f, 0.002f), Swatch.Hazard);
            kit.Box(V(-0.035f, 0.06f, 0.0315f), V(0.03f, 0.014f, 0.002f), Swatch.Paper);
            return kit;
        }

        public static MeshKit Shells()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 4; i++)
            {
                Vector3 start = V(-0.039f + i * 0.026f, 0.012f, -0.035f);
                Tube(kit, start, 0.012f, 0.012f, Swatch.Gold);
                Tube(kit, start + Vector3.forward * 0.012f, 0.0115f, 0.058f, Swatch.Red);
            }
            return kit;
        }

        public static MeshKit Bolts()
        {
            var kit = new MeshKit();
            for (int i = 0; i < 3; i++)
            {
                float x = -0.016f + i * 0.016f;
                float lift = i == 1 ? 0.014f : 0.006f;
                kit.Box(V(x, lift, 0f), V(0.007f, 0.007f, 0.2f), Swatch.WoodLight);
                Cone(kit, V(x, lift, 0.1f), 0.007f, 0.026f, Swatch.MetalDark, 4);
                kit.Box(V(x, lift + 0.007f, -0.085f), V(0.002f, 0.012f, 0.03f), Swatch.Red);
            }
            kit.Box(V(0f, 0.008f, 0f), V(0.05f, 0.018f, 0.012f), Swatch.Leather);
            return kit;
        }

        public static MeshKit ModChip(Rarity rarity, string id)
        {
            var kit = new MeshKit();
            kit.Box(V(0f, 0.006f, 0f), V(0.1f, 0.012f, 0.1f), BoardColor(rarity));
            for (int i = 0; i < 5; i++) kit.Box(V(-0.032f + i * 0.016f, 0.0125f, -0.046f), V(0.009f, 0.002f, 0.008f), Swatch.Gold);
            kit.Box(V(0.044f, 0.0125f, 0.044f), V(0.006f, 0.002f, 0.006f), Swatch.Gold);
            kit.Box(V(0f, 0.016f, 0.006f), V(0.074f, 0.008f, 0.074f), Swatch.Black);
            Symbol(kit, id);
            return kit;
        }

        static Swatch BoardColor(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Uncommon: return Swatch.ClothGreen;
                case Rarity.Rare: return Swatch.ClothBlue;
                case Rarity.Epic: return Swatch.LichPurple;
                case Rarity.Legendary: return Swatch.Gold;
                case Rarity.Relic: return Swatch.Red;
                default: return Swatch.MetalLight;
            }
        }

        static void Symbol(MeshKit kit, string id)
        {
            const float y = 0.026f;
            var thin = new Vector2(0.008f, 0.008f);
            switch (id)
            {
                case "mod_balas_magneticas":
                    kit.Box(V(-0.018f, y, 0.004f), V(0.012f, 0.012f, 0.04f), Swatch.Red);
                    kit.Box(V(0.018f, y, 0.004f), V(0.012f, 0.012f, 0.04f), Swatch.Red);
                    kit.Box(V(0f, y, -0.02f), V(0.048f, 0.012f, 0.012f), Swatch.Red);
                    kit.Box(V(-0.018f, y, 0.028f), V(0.0125f, 0.0125f, 0.009f), Swatch.White);
                    kit.Box(V(0.018f, y, 0.028f), V(0.0125f, 0.0125f, 0.009f), Swatch.White);
                    break;
                case "mod_ricochete":
                    Bar(kit, V(-0.03f, y, -0.02f), V(-0.006f, y, 0.02f), thin, Swatch.Gold);
                    Bar(kit, V(-0.006f, y, 0.02f), V(0.014f, y, -0.014f), thin, Swatch.Gold);
                    Bar(kit, V(0.014f, y, -0.014f), V(0.03f, y, 0.02f), thin, Swatch.Gold);
                    kit.Box(V(0.03f, y, 0.024f), R(0f, 45f, 0f), V(0.015f, 0.008f, 0.015f), Swatch.Gold);
                    break;
                case "mod_perfurante":
                    Bar(kit, V(0f, y, -0.032f), V(0f, y, 0.022f), thin, Swatch.MetalLight);
                    kit.Box(V(0f, y, 0.026f), R(0f, 45f, 0f), V(0.02f, 0.008f, 0.02f), Swatch.MetalLight);
                    kit.Box(V(-0.017f, y, 0f), V(0.006f, 0.012f, 0.026f), Swatch.Red);
                    kit.Box(V(0.017f, y, 0f), V(0.006f, 0.012f, 0.026f), Swatch.Red);
                    break;
                case "mod_bala_explosiva":
                    kit.Blob(V(0f, 0.036f, 0.004f), V(0.019f, 0.019f, 0.019f), 1, 0f, 11, Swatch.Black);
                    Bar(kit, V(0.008f, 0.052f, 0.01f), V(0.016f, 0.062f, 0.016f), new Vector2(0.004f, 0.004f), Swatch.Dirt);
                    kit.Box(V(0.017f, 0.065f, 0.017f), V(0.009f, 0.009f, 0.009f), Swatch.Fire);
                    break;
                case "mod_chumbo_grosso":
                    kit.Blob(V(-0.014f, 0.03f, -0.008f), V(0.011f, 0.011f, 0.011f), 1, 0f, 3, Swatch.MetalDark);
                    kit.Blob(V(0.014f, 0.03f, -0.008f), V(0.011f, 0.011f, 0.011f), 1, 0f, 4, Swatch.MetalDark);
                    kit.Blob(V(0f, 0.03f, 0.016f), V(0.011f, 0.011f, 0.011f), 1, 0f, 5, Swatch.MetalDark);
                    break;
                case "mod_bumerangue":
                    Bar(kit, V(-0.028f, y, -0.012f), V(0f, y, 0.022f), new Vector2(0.012f, 0.008f), Swatch.WoodLight);
                    Bar(kit, V(0f, y, 0.022f), V(0.028f, y, -0.012f), new Vector2(0.012f, 0.008f), Swatch.WoodLight);
                    kit.Box(V(-0.028f, y, -0.012f), V(0.012f, 0.009f, 0.012f), Swatch.ClothRed);
                    kit.Box(V(0.028f, y, -0.012f), V(0.012f, 0.009f, 0.012f), Swatch.ClothRed);
                    break;
                case "mod_bala_semente":
                    kit.Blob(V(0f, 0.022f, 0.004f), V(0.026f, 0.007f, 0.026f), 1, 0f, 6, Swatch.Dirt);
                    kit.Box(V(0f, 0.035f, 0.004f), V(0.005f, 0.022f, 0.005f), Swatch.LeafDark);
                    kit.Box(V(-0.009f, 0.045f, 0.004f), R(0f, 0f, 30f), V(0.018f, 0.005f, 0.011f), Swatch.LeafLight);
                    kit.Box(V(0.009f, 0.045f, 0.004f), R(0f, 0f, -30f), V(0.018f, 0.005f, 0.011f), Swatch.LeafLight);
                    break;
                case "mod_recuo_foguete":
                    Tube(kit, V(0f, 0.03f, -0.02f), 0.01f, 0.034f, Swatch.White, 6);
                    Cone(kit, V(0f, 0.03f, 0.014f), 0.01f, 0.018f, Swatch.Red, 6);
                    kit.Box(V(0.012f, 0.03f, -0.016f), V(0.007f, 0.015f, 0.012f), Swatch.Red);
                    kit.Box(V(-0.012f, 0.03f, -0.016f), V(0.007f, 0.015f, 0.012f), Swatch.Red);
                    kit.Box(V(0f, 0.03f, -0.03f), V(0.011f, 0.011f, 0.014f), Swatch.Fire);
                    break;
                case "mod_bala_gosma":
                    kit.Blob(V(0f, 0.032f, 0.004f), V(0.02f, 0.016f, 0.02f), 1, 0f, 7, Swatch.SlimeLight);
                    kit.Prism(V(0f, 0.042f, 0.004f), 0.011f, 0f, 0.018f, 6, Swatch.SlimeLight);
                    kit.Box(V(0f, 0.021f, 0.004f), V(0.052f, 0.003f, 0.046f), Swatch.SlimeDark);
                    break;
                case "mod_bala_eletrica":
                    Bar(kit, V(0.012f, y, 0.032f), V(-0.008f, y, 0.006f), new Vector2(0.012f, 0.01f), Swatch.Electric);
                    Bar(kit, V(-0.01f, y, 0.005f), V(0.012f, y, 0.001f), new Vector2(0.012f, 0.01f), Swatch.Electric);
                    Bar(kit, V(0.01f, y, 0f), V(-0.01f, y, -0.03f), new Vector2(0.012f, 0.01f), Swatch.Electric);
                    for (int i = -1; i <= 1; i += 2) kit.Prism(V(i * 0.026f, 0.02f, 0.004f), 0.006f, 0.004f, 0.016f, 6, Swatch.WaterShallow);
                    break;
                case "mod_bala_fogo":
                    kit.Prism(V(0f, 0.021f, -0.014f), 0.017f, 0.017f, 0.012f, 8, Swatch.Gold);
                    kit.Blob(V(0f, 0.04f, -0.002f), V(0.018f, 0.018f, 0.018f), 1, 0f, 15, Swatch.Ember);
                    kit.Prism(V(0f, 0.045f, 0.004f), 0.015f, 0f, 0.03f, 6, Swatch.Fire);
                    kit.Prism(V(0.011f, 0.036f, -0.006f), 0.008f, 0f, 0.022f, 5, Swatch.Fire);
                    kit.Prism(V(-0.011f, 0.036f, 0.008f), 0.008f, 0f, 0.02f, 5, Swatch.Flash);
                    break;
                case "mod_bala_saltitante":
                    kit.Blob(V(0.01f, 0.042f, 0.012f), V(0.013f, 0.013f, 0.013f), 1, 0f, 8, Swatch.ClothPink);
                    kit.Box(V(-0.008f, 0.026f, -0.004f), V(0.007f, 0.007f, 0.007f), Swatch.White);
                    kit.Box(V(-0.02f, 0.032f, -0.014f), V(0.006f, 0.006f, 0.006f), Swatch.White);
                    kit.Box(V(-0.028f, 0.024f, -0.024f), V(0.005f, 0.005f, 0.005f), Swatch.White);
                    break;
                case "mod_tiro_duplo":
                    kit.Box(V(-0.012f, 0.03f, -0.006f), V(0.012f, 0.012f, 0.032f), Swatch.Gold);
                    kit.Box(V(0.012f, 0.03f, -0.006f), V(0.012f, 0.012f, 0.032f), Swatch.Gold);
                    Cone(kit, V(-0.012f, 0.03f, 0.01f), 0.0065f, 0.016f, Swatch.MetalLight, 6);
                    Cone(kit, V(0.012f, 0.03f, 0.01f), 0.0065f, 0.016f, Swatch.MetalLight, 6);
                    break;
                case "mod_pente_sortudo":
                    kit.Box(V(0.011f, 0.028f, 0.017f), R(0f, 45f, 0f), V(0.017f, 0.006f, 0.017f), Swatch.LeafMid);
                    kit.Box(V(-0.011f, 0.028f, 0.017f), R(0f, 45f, 0f), V(0.017f, 0.006f, 0.017f), Swatch.LeafMid);
                    kit.Box(V(0.011f, 0.028f, -0.005f), R(0f, 45f, 0f), V(0.017f, 0.006f, 0.017f), Swatch.LeafMid);
                    kit.Box(V(-0.011f, 0.028f, -0.005f), R(0f, 45f, 0f), V(0.017f, 0.006f, 0.017f), Swatch.LeafMid);
                    Bar(kit, V(0f, 0.027f, 0.006f), V(0.008f, 0.027f, -0.03f), new Vector2(0.004f, 0.004f), Swatch.LeafDark);
                    break;
                case "mod_vampiro":
                    kit.Blob(V(0f, 0.032f, 0.01f), V(0.015f, 0.013f, 0.015f), 1, 0f, 9, Swatch.Blood);
                    kit.Prism(V(0f, 0.04f, 0.01f), 0.01f, 0f, 0.017f, 6, Swatch.Blood);
                    kit.Box(V(-0.012f, 0.028f, -0.02f), R(0f, 0f, 12f), V(0.006f, 0.016f, 0.006f), Swatch.White);
                    kit.Box(V(0.012f, 0.028f, -0.02f), R(0f, 0f, -12f), V(0.006f, 0.016f, 0.006f), Swatch.White);
                    break;
                case "mod_gatilho_leve":
                    Bar(kit, V(0.012f, y, 0.03f), V(-0.006f, y, 0.002f), new Vector2(0.01f, 0.008f), Swatch.Electric);
                    Bar(kit, V(-0.006f, y, 0.002f), V(0.008f, y, 0.002f), new Vector2(0.01f, 0.008f), Swatch.Electric);
                    Bar(kit, V(0.008f, y, 0.002f), V(-0.012f, y, -0.03f), new Vector2(0.01f, 0.008f), Swatch.Electric);
                    break;
                case "mod_calibre":
                    kit.Prism(V(0f, 0.02f, 0.004f), 0.015f, 0.015f, 0.026f, 8, Swatch.Gold);
                    kit.Prism(V(0f, 0.046f, 0.004f), 0.015f, 0f, 0.024f, 8, Swatch.MetalLight);
                    break;
                case "mod_mira_firme":
                    kit.Box(V(0f, y, 0.026f), V(0.032f, 0.007f, 0.007f), Swatch.Red);
                    kit.Box(V(0f, y, -0.018f), V(0.032f, 0.007f, 0.007f), Swatch.Red);
                    kit.Box(V(0.022f, y, 0.004f), V(0.007f, 0.007f, 0.032f), Swatch.Red);
                    kit.Box(V(-0.022f, y, 0.004f), V(0.007f, 0.007f, 0.032f), Swatch.Red);
                    kit.Box(V(0f, 0.027f, 0.004f), V(0.007f, 0.008f, 0.007f), Swatch.White);
                    break;
                case "mod_botas_mola":
                    for (int i = 0; i < 4; i++) kit.Box(V(0f, 0.024f + i * 0.009f, 0.004f), R(0f, i * 25f, i % 2 == 0 ? 8f : -8f), V(0.03f, 0.004f, 0.03f), Swatch.MetalLight);
                    kit.Box(V(0f, 0.06f, 0.004f), V(0.036f, 0.008f, 0.03f), Swatch.ClothRed);
                    break;
                case "mod_pulo_duplo":
                    for (int i = 0; i < 2; i++)
                    {
                        float x = i == 0 ? -0.013f : 0.013f;
                        kit.Box(V(x, y, -0.01f), V(0.007f, 0.007f, 0.026f), Swatch.ClothBlue);
                        kit.Box(V(x, y, 0.008f), R(0f, 45f, 0f), V(0.016f, 0.007f, 0.016f), Swatch.ClothBlue);
                    }
                    break;
                case "mod_pes_ligeiros":
                    Bar(kit, V(-0.022f, y, -0.022f), V(0.022f, y, 0.024f), new Vector2(0.012f, 0.006f), Swatch.White);
                    for (int i = 0; i < 3; i++) Bar(kit, V(-0.012f + i * 0.012f, y, -0.012f + i * 0.012f), V(0.002f + i * 0.012f, y, -0.026f + i * 0.012f), new Vector2(0.006f, 0.005f), Swatch.Paper);
                    break;
                case "mod_estomago":
                    kit.Blob(V(0.006f, 0.032f, 0.01f), V(0.018f, 0.013f, 0.015f), 1, 0f, 10, Swatch.Meat);
                    Bar(kit, V(-0.004f, 0.028f, -0.002f), V(-0.022f, 0.028f, -0.022f), new Vector2(0.007f, 0.007f), Swatch.Bone);
                    kit.Box(V(-0.024f, 0.028f, -0.024f), V(0.012f, 0.01f, 0.012f), Swatch.Bone);
                    break;
                case "mod_sorte":
                    kit.Blob(V(0f, 0.03f, 0.01f), V(0.012f, 0.011f, 0.022f), 1, 0f, 12, Swatch.White);
                    kit.Box(V(0f, 0.027f, -0.02f), V(0.014f, 0.006f, 0.009f), Swatch.Gold);
                    kit.Box(V(0f, 0.025f, -0.03f), V(0.008f, 0.004f, 0.012f), Swatch.Gold);
                    break;
                case "mod_lenhador":
                    Bar(kit, V(-0.02f, y, -0.026f), V(0.012f, y, 0.02f), new Vector2(0.007f, 0.007f), Swatch.WoodLight);
                    kit.Box(V(0.012f, y, 0.022f), R(0f, 45f, 0f), V(0.022f, 0.009f, 0.012f), Swatch.MetalLight);
                    break;
                case "mod_espinhos":
                    kit.Prism(V(0f, 0.02f, 0.004f), 0.011f, 0.011f, 0.04f, 6, Swatch.Cactus);
                    kit.Box(V(0.014f, 0.036f, 0.004f), V(0.014f, 0.008f, 0.008f), Swatch.Cactus);
                    kit.Box(V(0.019f, 0.044f, 0.004f), V(0.008f, 0.016f, 0.008f), Swatch.Cactus);
                    kit.Box(V(-0.012f, 0.03f, 0.004f), V(0.008f, 0.002f, 0.002f), Swatch.White);
                    kit.Box(V(0f, 0.05f, 0.016f), V(0.002f, 0.002f, 0.008f), Swatch.White);
                    kit.Box(V(0f, 0.04f, -0.008f), V(0.002f, 0.002f, 0.008f), Swatch.White);
                    break;
                case "mod_coracao":
                    kit.Blob(V(-0.009f, 0.03f, 0.012f), V(0.013f, 0.009f, 0.013f), 1, 0f, 13, Swatch.Red);
                    kit.Blob(V(0.009f, 0.03f, 0.012f), V(0.013f, 0.009f, 0.013f), 1, 0f, 14, Swatch.Red);
                    kit.Box(V(0f, 0.03f, -0.004f), R(0f, 45f, 0f), V(0.022f, 0.016f, 0.022f), Swatch.Red);
                    break;
                default:
                    kit.Box(V(0f, y, 0.004f), V(0.03f, 0.01f, 0.03f), Swatch.Crystal);
                    break;
            }
        }
    }
}
