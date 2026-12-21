using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class ItemModels
    {
        public static MeshKit Build(string id)
        {
            switch (id)
            {
                case "coin": return Coin();
                case "madeira": return Wood();
                case "pedra": return Stone();
                case "metal": return Scrap();
                case "pano": return Cloth();
                case "polvora": return Gunpowder();
                case "corda": return Rope();
                case "frutinhas": return Berries();
                case "carne_crua": return RawMeat();
                case "carne_assada": return CookedMeat();
                case "enlatado": return CannedFood();
                case "barra_cereal": return CerealBar();
                case "peixe": return Fish();
                case "agua": return WaterBottle();
                case "refrigerante": return Soda();
                case "cantil": return Canteen();
                case "bandagem": return Bandage();
                case "kit_medico": return Medkit();
                case "analgesico": return Painkillers();
                case "camiseta": return Tee();
                case "jaqueta": return Jacket();
                case "moletom": return Hoodie();
                case "calca_jeans": return Jeans();
                case "bermuda": return Shorts();
                case "calca_cargo": return Cargo();
                case "colete_tatico": return TacticalVest();
                case "colete_policia": return PoliceVest();
                case "mochila_pequena": return SmallBackpack();
                case "mochila_militar": return MilitaryBackpack();
                case "mochila_viagem": return HikingBackpack();
                case "bone": return Cap();
                case "gorro": return Beanie();
                case "capacete": return Helmet();
                case "chapeu_cowboy": return CowboyHat();
                case "ushanka": return Ushanka();
                case "oculos_sol": return Sunglasses();
                case "bandana": return Bandana();
                case "mascara_gas": return GasMask();
                case "radio_aereo": return WeaponModels.FieldRadio().Shift(new Vector3(0f, 0.126f, 0f));
                default: return Parcel();
            }
        }

        public static MeshKit Coin()
        {
            var kit = new MeshKit();
            CoinDisc(kit, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f));
            CoinDisc(kit, new Vector3(0.008f, 0.016f, 0.006f), Quaternion.Euler(0f, 17f, 0f));
            CoinDisc(kit, new Vector3(-0.006f, 0.032f, 0.01f), Quaternion.Euler(0f, 34f, 0f));
            CoinDisc(kit, new Vector3(0.004f, 0.048f, -0.004f), Quaternion.Euler(0f, 8f, 0f));
            CoinDisc(kit, new Vector3(0.082f, 0.052f, 0.02f), Quaternion.Euler(0f, -20f, -74f));
            return kit;
        }

        public static MeshKit Wood()
        {
            var kit = new MeshKit();
            Log(kit, new Vector3(0f, 0.056f, -0.06f), 0f, 0.44f, 0.056f);
            Log(kit, new Vector3(0.02f, 0.056f, 0.06f), 5f, 0.42f, 0.056f);
            Log(kit, new Vector3(-0.01f, 0.152f, 0f), -6f, 0.46f, 0.054f);
            for (int i = -1; i <= 1; i += 2)
            {
                float x = 0.13f * i;
                kit.Box(new Vector3(x, 0.215f, 0f), new Vector3(0.026f, 0.014f, 0.08f), Swatch.ClothKhaki);
                kit.Box(new Vector3(x, 0.13f, -0.118f), Quaternion.Euler(-24f, 0f, 0f), new Vector3(0.026f, 0.2f, 0.014f), Swatch.ClothKhaki);
                kit.Box(new Vector3(x, 0.13f, 0.118f), Quaternion.Euler(24f, 0f, 0f), new Vector3(0.026f, 0.2f, 0.014f), Swatch.ClothKhaki);
            }
            return kit;
        }

        public static MeshKit Stone()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.105f, 0f), new Vector3(0.155f, 0.11f, 0.13f), 1, 0.17f, 7, RockPaint);
            kit.Blob(new Vector3(0.13f, 0.05f, 0.07f), new Vector3(0.075f, 0.055f, 0.07f), 0, 0.2f, 13, RockPaint);
            kit.Blob(new Vector3(-0.12f, 0.035f, -0.08f), new Vector3(0.05f, 0.04f, 0.05f), 0, 0.2f, 21, RockPaint);
            return kit;
        }

        public static MeshKit Scrap()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(-0.07f, 0.03f, 0.03f), Quaternion.Euler(0f, 18f, 16f), new Vector3(0.2f, 0.012f, 0.17f), Swatch.MetalPlate);
            kit.Box(new Vector3(0.04f, 0.022f, 0.06f), Quaternion.Euler(0f, 18f, -12f), new Vector3(0.12f, 0.012f, 0.17f), Swatch.MetalPlateDark);
            for (int i = 0; i < 4; i++) kit.Box(new Vector3(-0.13f + i * 0.045f, 0.052f + i * 0.012f, 0.0f + i * 0.015f), Quaternion.Euler(0f, 18f, 16f), new Vector3(0.012f, 0.008f, 0.012f), Swatch.MetalLight);
            Cylinder(kit, new Vector3(-0.17f, 0.024f, -0.07f), Quaternion.Euler(0f, -12f, -90f), new Vector2(0.024f, 0.26f), 7, Swatch.Rust);
            Cylinder(kit, new Vector3(-0.172f, 0.024f, -0.07f), Quaternion.Euler(0f, -12f, -90f), new Vector2(0.03f, 0.03f), 7, Swatch.MetalDark);
            Cylinder(kit, new Vector3(0.062f, 0.024f, -0.124f), Quaternion.Euler(0f, -12f, -90f), new Vector2(0.03f, 0.03f), 7, Swatch.MetalDark);
            Gear(kit, new Vector3(0.11f, 0.075f, -0.02f), Quaternion.Euler(-72f, -35f, 0f), 0.068f, 0.022f, Swatch.MetalDark);
            kit.Box(new Vector3(0.15f, 0.012f, 0.1f), Quaternion.Euler(0f, 40f, 0f), new Vector3(0.05f, 0.024f, 0.03f), Swatch.Rust);
            return kit;
        }

        public static MeshKit Cloth()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.013f, 0f), new Vector3(0.24f, 0.026f, 0.18f), Swatch.ClothWhite);
            kit.Box(new Vector3(0.006f, 0.038f, -0.004f), Quaternion.Euler(0f, 5f, 0f), new Vector3(0.23f, 0.024f, 0.172f), Swatch.ClothGray);
            kit.Box(new Vector3(-0.004f, 0.062f, 0.004f), Quaternion.Euler(0f, -4f, 0f), new Vector3(0.22f, 0.024f, 0.168f), Swatch.ClothBlue);
            kit.Box(new Vector3(0.002f, 0.062f, 0.004f), Quaternion.Euler(0f, -4f, 0f), new Vector3(0.222f, 0.008f, 0.04f), Swatch.ClothNavy);
            kit.Box(new Vector3(0.11f, 0.08f, 0.05f), Quaternion.Euler(0f, 30f, 14f), new Vector3(0.07f, 0.012f, 0.05f), Swatch.ClothWhite);
            return kit;
        }

        public static MeshKit Gunpowder()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.105f, 0f), new Vector3(0.105f, 0.105f, 0.095f), 1, 0.06f, 5, direction => direction.y < -0.7f ? Swatch.DryBush : Swatch.ClothKhaki);
            kit.Prism(new Vector3(0f, 0.19f, 0f), 0.042f, 0.034f, 0.035f, 8, Swatch.ClothBrown);
            kit.Blob(new Vector3(0f, 0.245f, 0f), new Vector3(0.05f, 0.035f, 0.05f), 0, 0.2f, 9, Swatch.ClothKhaki);
            kit.Box(new Vector3(0f, 0.11f, -0.1f), Quaternion.Euler(-8f, 0f, 0f), new Vector3(0.08f, 0.07f, 0.008f), Swatch.Hazard);
            kit.Box(new Vector3(0f, 0.112f, -0.105f), Quaternion.Euler(-8f, 0f, 0f), new Vector3(0.028f, 0.028f, 0.006f), Swatch.Black);
            kit.Blob(new Vector3(0.1f, 0.006f, -0.06f), new Vector3(0.065f, 0.01f, 0.05f), 0, 0.15f, 3, Swatch.Black);
            kit.Blob(new Vector3(0.16f, 0.004f, -0.1f), new Vector3(0.025f, 0.008f, 0.02f), 0, 0.15f, 4, Swatch.Black);
            return kit;
        }

        public static MeshKit Rope()
        {
            var kit = new MeshKit();
            for (int ring = 0; ring < 3; ring++)
            {
                float radius = 0.1f - ring * 0.006f;
                float y = 0.016f + ring * 0.03f;
                const int segments = 14;
                for (int i = 0; i < segments; i++)
                {
                    float angle = (i + ring * 0.5f) * Mathf.PI * 2f / segments;
                    var position = new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius);
                    Quaternion rotation = Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);
                    kit.Box(position, rotation, new Vector3(0.032f, 0.03f, 0.05f), (i + ring) % 2 == 0 ? Swatch.ClothKhaki : Swatch.Leather);
                }
            }
            Rod(kit, new Vector3(0.1f, 0.075f, 0f), new Vector3(0.19f, 0.016f, -0.06f), new Vector2(0.03f, 0.03f), Swatch.ClothKhaki);
            Rod(kit, new Vector3(0.19f, 0.016f, -0.06f), new Vector3(0.25f, 0.016f, -0.04f), new Vector2(0.03f, 0.03f), Swatch.Leather);
            return kit;
        }

        public static MeshKit Berries()
        {
            var kit = new MeshKit();
            var positions = new[]
            {
                new Vector3(0f, 0.03f, 0f),
                new Vector3(0.05f, 0.028f, 0.02f),
                new Vector3(-0.045f, 0.028f, 0.025f),
                new Vector3(0.01f, 0.03f, -0.05f),
                new Vector3(-0.03f, 0.028f, -0.035f),
                new Vector3(0.04f, 0.028f, -0.035f),
                new Vector3(0.005f, 0.075f, -0.005f),
                new Vector3(-0.02f, 0.07f, 0.025f),
                new Vector3(0.03f, 0.07f, 0.01f)
            };
            for (int i = 0; i < positions.Length; i++) kit.Blob(positions[i], Vector3.one * 0.034f, 1, 0.06f, 30 + i, i % 3 == 0 ? Swatch.Red : Swatch.Berry);
            for (int i = 0; i < positions.Length; i++) kit.Box(positions[i] + new Vector3(-0.012f, 0.026f, -0.012f), new Vector3(0.01f, 0.006f, 0.01f), Swatch.EyeWhite);
            kit.Box(new Vector3(0.01f, 0.108f, 0f), Quaternion.Euler(10f, 20f, 0f), new Vector3(0.006f, 0.03f, 0.006f), Swatch.WoodDark);
            kit.Box(new Vector3(0.035f, 0.118f, 0.01f), Quaternion.Euler(-10f, 30f, -28f), new Vector3(0.06f, 0.006f, 0.035f), Swatch.LeafMid);
            kit.Box(new Vector3(-0.025f, 0.115f, -0.01f), Quaternion.Euler(12f, -40f, 24f), new Vector3(0.055f, 0.006f, 0.032f), Swatch.BushGreen);
            return kit;
        }

        public static MeshKit RawMeat()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.032f, 0f), new Vector3(0.14f, 0.034f, 0.095f), 1, 0.08f, 17, direction => direction.y < -0.5f ? Swatch.Blood : Swatch.Meat);
            kit.Box(new Vector3(-0.02f, 0.062f, 0.02f), Quaternion.Euler(0f, 25f, 0f), new Vector3(0.1f, 0.008f, 0.012f), Swatch.ClothWhite);
            kit.Box(new Vector3(0.04f, 0.06f, -0.025f), Quaternion.Euler(0f, -15f, 0f), new Vector3(0.07f, 0.008f, 0.01f), Swatch.ClothWhite);
            kit.Blob(new Vector3(-0.12f, 0.035f, 0f), new Vector3(0.03f, 0.03f, 0.05f), 0, 0.1f, 5, Swatch.Bone);
            return kit;
        }

        public static MeshKit CookedMeat()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(-0.03f, 0.06f, 0f), new Vector3(0.09f, 0.06f, 0.07f), 1, 0.08f, 11, direction => direction.y > 0.55f ? Swatch.BruteDark : Swatch.WoodLight);
            kit.Blob(new Vector3(-0.05f, 0.105f, 0.02f), new Vector3(0.025f, 0.012f, 0.02f), 0, 0.1f, 2, Swatch.BarkDark);
            kit.Blob(new Vector3(0.0f, 0.1f, -0.035f), new Vector3(0.02f, 0.01f, 0.018f), 0, 0.1f, 3, Swatch.BarkDark);
            Rod(kit, new Vector3(0.05f, 0.05f, 0f), new Vector3(0.17f, 0.03f, 0f), new Vector2(0.026f, 0.026f), Swatch.Bone);
            kit.Blob(new Vector3(0.18f, 0.032f, 0.016f), new Vector3(0.022f, 0.02f, 0.02f), 0, 0.1f, 7, Swatch.Bone);
            kit.Blob(new Vector3(0.18f, 0.03f, -0.016f), new Vector3(0.022f, 0.02f, 0.02f), 0, 0.1f, 8, Swatch.Bone);
            return kit;
        }

        public static MeshKit CannedFood()
        {
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.046f, 0.046f, 0.006f, 14, Swatch.MetalLight);
            kit.Prism(new Vector3(0f, 0.006f, 0f), 0.044f, 0.044f, 0.1f, 14, Swatch.MetalLight);
            kit.Prism(new Vector3(0f, 0.02f, 0f), 0.0455f, 0.0455f, 0.072f, 14, Swatch.ClothRed);
            kit.Prism(new Vector3(0f, 0.045f, 0f), 0.046f, 0.046f, 0.02f, 14, Swatch.ClothWhite);
            kit.Prism(new Vector3(0f, 0.106f, 0f), 0.046f, 0.046f, 0.006f, 14, Swatch.MetalLight);
            kit.Prism(new Vector3(0f, 0.108f, 0f), 0.038f, 0.038f, 0.006f, 14, Swatch.MetalDark);
            kit.Box(new Vector3(0.012f, 0.116f, 0f), new Vector3(0.026f, 0.004f, 0.014f), Swatch.MetalLight);
            kit.Prism(new Vector3(0f, 0.052f, -0.044f), 0.012f, 0.012f, 0.006f, 8, Swatch.Gold);
            return kit;
        }

        public static MeshKit CerealBar()
        {
            var kit = new MeshKit();
            kit.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 15f, 0f), Vector3.one);
            kit.Box(new Vector3(0f, 0.014f, 0f), new Vector3(0.15f, 0.028f, 0.05f), Swatch.ClothOrange);
            kit.Box(new Vector3(0f, 0.0285f, 0f), new Vector3(0.07f, 0.003f, 0.051f), Swatch.ClothBrown);
            kit.Box(new Vector3(-0.02f, 0.0295f, -0.008f), new Vector3(0.02f, 0.003f, 0.02f), Swatch.ClothYellow);
            kit.Box(new Vector3(0.083f, 0.014f, 0f), new Vector3(0.016f, 0.012f, 0.055f), Swatch.ClothWhite);
            kit.Box(new Vector3(-0.083f, 0.014f, 0f), new Vector3(0.016f, 0.012f, 0.055f), Swatch.ClothWhite);
            kit.matrix = Matrix4x4.identity;
            return kit;
        }

        public static MeshKit Fish()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.036f, 0f), new Vector3(0.17f, 0.036f, 0.065f), 1, 0.04f, 3, direction => direction.z > 0.35f ? Swatch.WaterDeep : direction.z < -0.55f ? Swatch.EyeWhite : Swatch.RockLight);
            kit.matrix = Matrix4x4.TRS(new Vector3(-0.19f, 0.032f, 0f), Quaternion.Euler(90f, 0f, 0f), new Vector3(1.6f, 0.25f, 1f));
            kit.Prism(Vector3.zero, 0.06f, 0f, 0.001f, 3, Swatch.WaterDeep);
            kit.matrix = Matrix4x4.identity;
            kit.Box(new Vector3(-0.2f, 0.032f, 0f), Quaternion.Euler(0f, 0f, 0f), new Vector3(0.07f, 0.01f, 0.1f), Swatch.WaterDeep);
            kit.Box(new Vector3(-0.235f, 0.032f, 0.035f), Quaternion.Euler(0f, 35f, 0f), new Vector3(0.06f, 0.008f, 0.03f), Swatch.WaterDeep);
            kit.Box(new Vector3(-0.235f, 0.032f, -0.035f), Quaternion.Euler(0f, -35f, 0f), new Vector3(0.06f, 0.008f, 0.03f), Swatch.WaterDeep);
            kit.Box(new Vector3(0f, 0.034f, 0.07f), Quaternion.Euler(0f, 0f, 0f), new Vector3(0.12f, 0.008f, 0.04f), Swatch.WaterDeep);
            kit.Box(new Vector3(0.115f, 0.068f, -0.02f), new Vector3(0.026f, 0.008f, 0.026f), Swatch.EyeWhite);
            kit.Box(new Vector3(0.118f, 0.072f, -0.02f), new Vector3(0.014f, 0.006f, 0.014f), Swatch.EyeBlack);
            kit.Box(new Vector3(0.165f, 0.04f, 0f), new Vector3(0.012f, 0.006f, 0.03f), Swatch.EyeBlack);
            kit.Box(new Vector3(0.07f, 0.07f, 0f), Quaternion.Euler(0f, 0f, 10f), new Vector3(0.012f, 0.004f, 0.11f), Swatch.WaterShallow);
            return kit;
        }

        public static MeshKit WaterBottle()
        {
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.038f, 0.04f, 0.012f, 10, Swatch.WaterShallow);
            kit.Prism(new Vector3(0f, 0.012f, 0f), 0.04f, 0.04f, 0.17f, 10, Swatch.Glass);
            kit.Prism(new Vector3(0f, 0.06f, 0f), 0.0415f, 0.0415f, 0.065f, 10, Swatch.ClothBlue);
            kit.Prism(new Vector3(0f, 0.085f, 0f), 0.042f, 0.042f, 0.014f, 10, Swatch.ClothWhite);
            kit.Prism(new Vector3(0f, 0.182f, 0f), 0.04f, 0.019f, 0.042f, 10, Swatch.Glass);
            kit.Prism(new Vector3(0f, 0.224f, 0f), 0.018f, 0.018f, 0.014f, 10, Swatch.Glass);
            kit.Prism(new Vector3(0f, 0.236f, 0f), 0.021f, 0.021f, 0.026f, 10, Swatch.ClothBlue);
            return kit;
        }

        public static MeshKit Soda()
        {
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.028f, 0.034f, 0.008f, 14, Swatch.MetalLight);
            kit.Prism(new Vector3(0f, 0.008f, 0f), 0.034f, 0.034f, 0.104f, 14, Swatch.ClothRed);
            kit.Prism(new Vector3(0f, 0.045f, 0f), 0.0345f, 0.0345f, 0.018f, 14, Swatch.ClothWhite);
            kit.Prism(new Vector3(0f, 0.07f, 0f), 0.0345f, 0.0345f, 0.006f, 14, Swatch.ClothWhite);
            kit.Prism(new Vector3(0f, 0.112f, 0f), 0.034f, 0.026f, 0.01f, 14, Swatch.MetalLight);
            kit.Prism(new Vector3(0f, 0.122f, 0f), 0.026f, 0.026f, 0.003f, 14, Swatch.MetalLight);
            kit.Box(new Vector3(0.008f, 0.126f, 0f), Quaternion.Euler(0f, 0f, 8f), new Vector3(0.022f, 0.003f, 0.012f), Swatch.MetalDark);
            return kit;
        }

        public static MeshKit Canteen()
        {
            var kit = new MeshKit();
            Cylinder(kit, new Vector3(0f, 0.125f, -0.035f), Quaternion.Euler(90f, 0f, 0f), new Vector2(0.115f, 0.07f), 14, Swatch.ClothOlive);
            Cylinder(kit, new Vector3(0f, 0.125f, -0.04f), Quaternion.Euler(90f, 0f, 0f), new Vector2(0.09f, 0.008f), 14, Swatch.DryBush);
            kit.Prism(new Vector3(0f, 0.236f, 0f), 0.026f, 0.026f, 0.03f, 10, Swatch.MetalLight);
            kit.Prism(new Vector3(0f, 0.266f, 0f), 0.03f, 0.03f, 0.026f, 10, Swatch.MetalDark);
            Rod(kit, new Vector3(-0.11f, 0.12f, 0f), new Vector3(-0.07f, 0.3f, 0f), new Vector2(0.03f, 0.012f), Swatch.Leather);
            Rod(kit, new Vector3(0.11f, 0.12f, 0f), new Vector3(0.07f, 0.3f, 0f), new Vector2(0.03f, 0.012f), Swatch.Leather);
            Rod(kit, new Vector3(-0.07f, 0.3f, 0f), new Vector3(0.07f, 0.3f, 0f), new Vector2(0.012f, 0.03f), Swatch.Leather);
            kit.Box(new Vector3(0f, 0.1f, -0.074f), new Vector3(0.05f, 0.05f, 0.006f), Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.1f, -0.078f), new Vector3(0.02f, 0.02f, 0.004f), Swatch.Gold);
            return kit;
        }

        public static MeshKit Bandage()
        {
            var kit = new MeshKit();
            Cylinder(kit, new Vector3(-0.04f, 0.034f, 0f), Quaternion.Euler(0f, 0f, -90f), new Vector2(0.034f, 0.08f), 12, Swatch.ClothWhite);
            Cylinder(kit, new Vector3(-0.0415f, 0.034f, 0f), Quaternion.Euler(0f, 0f, -90f), new Vector2(0.014f, 0.083f), 8, Swatch.ClothGray);
            kit.Box(new Vector3(0f, 0.004f, -0.065f), Quaternion.Euler(0f, 0f, 0f), new Vector3(0.075f, 0.006f, 0.08f), Swatch.ClothWhite);
            kit.Box(new Vector3(0f, 0.008f, -0.075f), new Vector3(0.03f, 0.004f, 0.01f), Swatch.Red);
            kit.Box(new Vector3(0f, 0.008f, -0.075f), new Vector3(0.01f, 0.004f, 0.03f), Swatch.Red);
            return kit;
        }

        public static MeshKit Medkit()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.055f, 0f), new Vector3(0.3f, 0.11f, 0.22f), Swatch.ClothWhite);
            kit.Box(new Vector3(0f, 0.07f, 0f), new Vector3(0.304f, 0.012f, 0.224f), Swatch.Blood);
            kit.Box(new Vector3(0f, 0.111f, 0f), new Vector3(0.12f, 0.006f, 0.04f), Swatch.Red);
            kit.Box(new Vector3(0f, 0.111f, 0f), new Vector3(0.04f, 0.006f, 0.12f), Swatch.Red);
            kit.Box(new Vector3(0f, 0.055f, -0.111f), new Vector3(0.09f, 0.03f, 0.004f), Swatch.Red);
            kit.Box(new Vector3(0f, 0.055f, -0.111f), new Vector3(0.03f, 0.09f, 0.005f), Swatch.Red);
            kit.Box(new Vector3(-0.1f, 0.07f, -0.113f), new Vector3(0.03f, 0.03f, 0.006f), Swatch.MetalLight);
            kit.Box(new Vector3(0.1f, 0.07f, -0.113f), new Vector3(0.03f, 0.03f, 0.006f), Swatch.MetalLight);
            kit.Box(new Vector3(0f, 0.132f, 0f), new Vector3(0.1f, 0.012f, 0.025f), Swatch.MetalDark);
            kit.Box(new Vector3(-0.05f, 0.12f, 0f), new Vector3(0.012f, 0.02f, 0.025f), Swatch.MetalDark);
            kit.Box(new Vector3(0.05f, 0.12f, 0f), new Vector3(0.012f, 0.02f, 0.025f), Swatch.MetalDark);
            return kit;
        }

        public static MeshKit Painkillers()
        {
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.028f, 0.028f, 0.068f, 12, Swatch.ClothOrange);
            kit.Prism(new Vector3(0f, 0.014f, 0f), 0.0287f, 0.0287f, 0.036f, 12, Swatch.ClothWhite);
            kit.Box(new Vector3(0f, 0.032f, -0.028f), new Vector3(0.02f, 0.006f, 0.004f), Swatch.Red);
            kit.Prism(new Vector3(0f, 0.068f, 0f), 0.031f, 0.031f, 0.022f, 12, Swatch.ClothWhite);
            Capsule(kit, new Vector3(0.06f, 0.008f, -0.02f), 25f);
            Capsule(kit, new Vector3(0.05f, 0.008f, 0.03f), -40f);
            return kit;
        }

        public static MeshKit Tee()
        {
            var kit = FoldedTop(Swatch.ClothYellow, Swatch.ClothGreen, 0.34f, 0.3f);
            kit.Prism(new Vector3(0f, 0.072f, -0.02f), 0.028f, 0.028f, 0.003f, 10, Swatch.ClothBlue);
            kit.Box(new Vector3(0f, 0.0755f, -0.02f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.018f, 0.002f, 0.018f), Swatch.ClothWhite);
            kit.Box(new Vector3(0f, 0.071f, -0.085f), new Vector3(0.3f, 0.004f, 0.012f), Swatch.ClothGreen);
            return kit;
        }

        public static MeshKit Jacket()
        {
            var kit = FoldedTop(Swatch.Leather, Swatch.ClothBrown, 0.36f, 0.32f);
            kit.Box(new Vector3(0f, 0.073f, -0.02f), new Vector3(0.012f, 0.004f, 0.26f), Swatch.MetalLight);
            kit.Box(new Vector3(-0.08f, 0.073f, -0.03f), new Vector3(0.07f, 0.006f, 0.06f), Swatch.ClothBrown);
            kit.Box(new Vector3(0.08f, 0.073f, -0.03f), new Vector3(0.07f, 0.006f, 0.06f), Swatch.ClothBrown);
            kit.Box(new Vector3(-0.08f, 0.077f, -0.012f), new Vector3(0.072f, 0.004f, 0.02f), Swatch.Leather);
            kit.Box(new Vector3(0.08f, 0.077f, -0.012f), new Vector3(0.072f, 0.004f, 0.02f), Swatch.Leather);
            kit.Box(new Vector3(-0.07f, 0.082f, 0.115f), Quaternion.Euler(0f, -30f, 0f), new Vector3(0.09f, 0.01f, 0.05f), Swatch.ClothBrown);
            kit.Box(new Vector3(0.07f, 0.082f, 0.115f), Quaternion.Euler(0f, 30f, 0f), new Vector3(0.09f, 0.01f, 0.05f), Swatch.ClothBrown);
            return kit;
        }

        public static MeshKit Hoodie()
        {
            var kit = FoldedTop(Swatch.ClothGray, Swatch.RockMid, 0.35f, 0.31f);
            kit.Blob(new Vector3(0f, 0.08f, 0.1f), new Vector3(0.1f, 0.03f, 0.06f), 1, 0.05f, 4, direction => direction.y < -0.3f ? Swatch.RockMid : Swatch.ClothGray);
            kit.Box(new Vector3(0f, 0.073f, -0.07f), new Vector3(0.18f, 0.006f, 0.08f), Swatch.RockMid);
            kit.Box(new Vector3(0f, 0.076f, -0.04f), new Vector3(0.16f, 0.004f, 0.012f), Swatch.ClothGray);
            Rod(kit, new Vector3(-0.025f, 0.075f, 0.05f), new Vector3(-0.03f, 0.075f, -0.03f), new Vector2(0.006f, 0.004f), Swatch.ClothWhite);
            Rod(kit, new Vector3(0.025f, 0.075f, 0.05f), new Vector3(0.032f, 0.075f, -0.025f), new Vector2(0.006f, 0.004f), Swatch.ClothWhite);
            kit.Box(new Vector3(-0.03f, 0.075f, -0.034f), new Vector3(0.009f, 0.007f, 0.012f), Swatch.Black);
            kit.Box(new Vector3(0.032f, 0.075f, -0.03f), new Vector3(0.009f, 0.007f, 0.012f), Swatch.Black);
            return kit;
        }

        public static MeshKit Jeans()
        {
            var kit = FoldedPants(Swatch.Denim, Swatch.ClothNavy, 0.3f, 0.34f, 0.07f);
            kit.Box(new Vector3(0f, 0.074f, 0.145f), new Vector3(0.018f, 0.006f, 0.018f), Swatch.Gold);
            kit.Box(new Vector3(0.09f, 0.072f, 0.1f), new Vector3(0.05f, 0.004f, 0.035f), Swatch.Leather);
            for (int i = -1; i <= 1; i++) kit.Box(new Vector3(i * 0.09f, 0.074f, 0.152f), new Vector3(0.012f, 0.008f, 0.03f), Swatch.ClothNavy);
            kit.Box(new Vector3(-0.07f, 0.071f, -0.05f), new Vector3(0.08f, 0.003f, 0.004f), Swatch.ClothYellow);
            kit.Box(new Vector3(0.07f, 0.071f, -0.05f), new Vector3(0.08f, 0.003f, 0.004f), Swatch.ClothYellow);
            return kit;
        }

        public static MeshKit Shorts()
        {
            var kit = FoldedPants(Swatch.ClothBlue, Swatch.ClothNavy, 0.28f, 0.22f, 0.06f);
            kit.Box(new Vector3(-0.126f, 0.062f, -0.025f), new Vector3(0.01f, 0.004f, 0.14f), Swatch.ClothWhite);
            kit.Box(new Vector3(0.126f, 0.062f, -0.025f), new Vector3(0.01f, 0.004f, 0.14f), Swatch.ClothWhite);
            var spots = new[] { new Vector3(-0.06f, 0.0625f, -0.03f), new Vector3(0.05f, 0.0625f, 0.02f), new Vector3(0.0f, 0.0625f, -0.07f), new Vector3(-0.08f, 0.0625f, 0.04f), new Vector3(0.08f, 0.0625f, -0.06f) };
            for (int i = 0; i < spots.Length; i++) kit.Box(spots[i], Quaternion.Euler(0f, 45f, 0f), new Vector3(0.022f, 0.003f, 0.022f), i % 2 == 0 ? Swatch.ClothYellow : Swatch.ClothOrange);
            Rod(kit, new Vector3(-0.015f, 0.066f, 0.1f), new Vector3(-0.03f, 0.066f, 0.04f), new Vector2(0.006f, 0.004f), Swatch.ClothWhite);
            Rod(kit, new Vector3(0.015f, 0.066f, 0.1f), new Vector3(0.035f, 0.066f, 0.045f), new Vector2(0.006f, 0.004f), Swatch.ClothWhite);
            return kit;
        }

        public static MeshKit Cargo()
        {
            var kit = FoldedPants(Swatch.ClothKhaki, Swatch.ClothBrown, 0.32f, 0.34f, 0.075f);
            kit.Box(new Vector3(-0.105f, 0.084f, -0.03f), new Vector3(0.085f, 0.02f, 0.11f), Swatch.ClothKhaki);
            kit.Box(new Vector3(0.105f, 0.084f, -0.03f), new Vector3(0.085f, 0.02f, 0.11f), Swatch.ClothKhaki);
            kit.Box(new Vector3(-0.105f, 0.096f, 0.012f), new Vector3(0.088f, 0.006f, 0.035f), Swatch.ClothBrown);
            kit.Box(new Vector3(0.105f, 0.096f, 0.012f), new Vector3(0.088f, 0.006f, 0.035f), Swatch.ClothBrown);
            kit.Box(new Vector3(0f, 0.082f, 0.15f), new Vector3(0.33f, 0.012f, 0.026f), Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.086f, 0.15f), new Vector3(0.04f, 0.012f, 0.03f), Swatch.MetalLight);
            return kit;
        }

        public static MeshKit TacticalVest()
        {
            var kit = new MeshKit();
            VestBody(kit, Swatch.ClothOlive, Swatch.ClothBlack);
            for (int i = -1; i <= 1; i++)
            {
                float x = i * 0.085f;
                kit.Box(new Vector3(x, 0.075f, -0.07f), new Vector3(0.07f, 0.04f, 0.12f), Swatch.ClothOlive);
                kit.Box(new Vector3(x, 0.098f, -0.035f), new Vector3(0.074f, 0.008f, 0.05f), Swatch.DryBush);
                kit.Box(new Vector3(x, 0.1f, -0.05f), new Vector3(0.02f, 0.006f, 0.014f), Swatch.ClothBlack);
            }
            kit.Box(new Vector3(0f, 0.06f, 0.06f), new Vector3(0.12f, 0.006f, 0.06f), Swatch.ClothBlack);
            kit.Box(new Vector3(0.03f, 0.064f, 0.06f), new Vector3(0.035f, 0.004f, 0.035f), Swatch.ClothRed);
            return kit;
        }

        public static MeshKit PoliceVest()
        {
            var kit = new MeshKit();
            VestBody(kit, Swatch.ClothNavy, Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.062f, -0.02f), new Vector3(0.315f, 0.006f, 0.06f), Swatch.ClothYellow);
            kit.Box(new Vector3(0f, 0.066f, -0.02f), new Vector3(0.22f, 0.004f, 0.016f), Swatch.ClothWhite);
            kit.Box(new Vector3(-0.08f, 0.066f, 0.08f), new Vector3(0.035f, 0.006f, 0.04f), Swatch.Gold);
            kit.Box(new Vector3(-0.08f, 0.07f, 0.08f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.018f, 0.004f, 0.018f), Swatch.ClothYellow);
            kit.Box(new Vector3(-0.08f, 0.072f, -0.12f), new Vector3(0.08f, 0.024f, 0.07f), Swatch.ClothBlack);
            kit.Box(new Vector3(0.08f, 0.072f, -0.12f), new Vector3(0.08f, 0.024f, 0.07f), Swatch.ClothBlack);
            return kit;
        }

        public static MeshKit SmallBackpack()
        {
            var kit = new MeshKit();
            Pack(kit, new Vector3(0.3f, 0.3f, 0.15f), Swatch.ClothRed, Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.11f, -0.095f), new Vector3(0.22f, 0.14f, 0.05f), Swatch.ClothRed);
            kit.Box(new Vector3(0f, 0.17f, -0.121f), new Vector3(0.2f, 0.008f, 0.004f), Swatch.MetalLight);
            kit.Box(new Vector3(0.09f, 0.165f, -0.124f), new Vector3(0.012f, 0.025f, 0.006f), Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.09f, -0.121f), new Vector3(0.12f, 0.05f, 0.004f), Swatch.ClothYellow);
            return kit;
        }

        public static MeshKit MilitaryBackpack()
        {
            var kit = new MeshKit();
            Pack(kit, new Vector3(0.38f, 0.4f, 0.22f), Swatch.ClothOlive, Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.15f, -0.125f), new Vector3(0.24f, 0.18f, 0.05f), Swatch.ClothOlive);
            kit.Box(new Vector3(0f, 0.235f, -0.128f), new Vector3(0.25f, 0.025f, 0.058f), Swatch.DryBush);
            for (int i = -1; i <= 1; i += 2)
            {
                kit.Box(new Vector3(i * 0.06f, 0.15f, -0.153f), new Vector3(0.025f, 0.2f, 0.006f), Swatch.ClothBlack);
                kit.Box(new Vector3(i * 0.215f, 0.14f, 0f), new Vector3(0.06f, 0.16f, 0.13f), Swatch.ClothOlive);
                kit.Box(new Vector3(i * 0.215f, 0.215f, 0f), new Vector3(0.064f, 0.02f, 0.134f), Swatch.DryBush);
            }
            for (int i = 0; i < 3; i++) kit.Box(new Vector3(0f, 0.08f + i * 0.04f, -0.152f), new Vector3(0.2f, 0.008f, 0.004f), Swatch.ClothBlack);
            Cylinder(kit, new Vector3(-0.2f, 0.47f, 0.01f), Quaternion.Euler(0f, 0f, -90f), new Vector2(0.06f, 0.4f), 10, Swatch.Tarp);
            kit.Box(new Vector3(-0.12f, 0.47f, 0.01f), new Vector3(0.02f, 0.125f, 0.125f), Swatch.ClothBlack);
            kit.Box(new Vector3(0.12f, 0.47f, 0.01f), new Vector3(0.02f, 0.125f, 0.125f), Swatch.ClothBlack);
            return kit;
        }

        public static MeshKit HikingBackpack()
        {
            var kit = new MeshKit();
            Cylinder(kit, new Vector3(-0.18f, 0.08f, 0f), Quaternion.Euler(0f, 0f, -90f), new Vector2(0.08f, 0.36f), 12, Swatch.ClothNavy);
            kit.Box(new Vector3(-0.1f, 0.08f, 0f), new Vector3(0.022f, 0.165f, 0.165f), Swatch.ClothBlack);
            kit.Box(new Vector3(0.1f, 0.08f, 0f), new Vector3(0.022f, 0.165f, 0.165f), Swatch.ClothBlack);
            kit.matrix = Matrix4x4.TRS(new Vector3(0f, 0.15f, 0f), Quaternion.identity, Vector3.one);
            Pack(kit, new Vector3(0.32f, 0.46f, 0.21f), Swatch.ClothOrange, Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.5f, -0.01f), new Vector3(0.33f, 0.06f, 0.225f), Swatch.ClothNavy);
            kit.Box(new Vector3(0f, 0.2f, -0.12f), new Vector3(0.2f, 0.2f, 0.04f), Swatch.ClothOrange);
            for (int i = 0; i < 2; i++) kit.Box(new Vector3(0f, 0.16f + i * 0.13f, -0.143f), new Vector3(0.3f, 0.016f, 0.006f), Swatch.ClothBlack);
            kit.Prism(new Vector3(0.19f, 0.05f, 0.02f), 0.032f, 0.032f, 0.15f, 8, Swatch.Glass);
            kit.Prism(new Vector3(0.19f, 0.2f, 0.02f), 0.02f, 0.02f, 0.02f, 8, Swatch.ClothBlue);
            kit.Box(new Vector3(-0.13f, 0.24f, 0.115f), new Vector3(0.014f, 0.5f, 0.014f), Swatch.MetalDark);
            kit.Box(new Vector3(0.13f, 0.24f, 0.115f), new Vector3(0.014f, 0.5f, 0.014f), Swatch.MetalDark);
            kit.matrix = Matrix4x4.identity;
            return kit;
        }

        public static MeshKit Cap()
        {
            var kit = new MeshKit();
            Dome(kit, Vector3.zero, 0.095f, 0.085f, Swatch.ClothBlue);
            kit.Box(new Vector3(0f, 0.045f, -0.072f), Quaternion.Euler(-35f, 0f, 0f), new Vector3(0.1f, 0.065f, 0.012f), Swatch.ClothWhite);
            kit.Box(new Vector3(0f, 0.008f, -0.13f), Quaternion.Euler(-6f, 0f, 0f), new Vector3(0.16f, 0.01f, 0.1f), Swatch.ClothBlue);
            kit.Box(new Vector3(0f, 0.002f, -0.13f), Quaternion.Euler(-6f, 0f, 0f), new Vector3(0.155f, 0.004f, 0.095f), Swatch.ClothGray);
            kit.Prism(new Vector3(0f, 0.083f, 0f), 0.012f, 0.008f, 0.008f, 8, Swatch.ClothBlue);
            return kit;
        }

        public static MeshKit Beanie()
        {
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.094f, 0.094f, 0.045f, 14, Swatch.ClothNavy);
            for (int i = 0; i < 14; i++)
            {
                float angle = (i + 0.5f) * Mathf.PI * 2f / 14f;
                kit.Box(new Vector3(Mathf.Cos(angle) * 0.095f, 0.0225f, Mathf.Sin(angle) * 0.095f), Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f), new Vector3(0.006f, 0.042f, 0.012f), Swatch.ClothBlue);
            }
            Dome(kit, new Vector3(0f, 0.045f, 0f), 0.088f, 0.09f, Swatch.ClothNavy);
            kit.Blob(new Vector3(0f, 0.15f, 0f), new Vector3(0.04f, 0.035f, 0.04f), 1, 0.15f, 12, Swatch.ClothWhite);
            return kit;
        }

        public static MeshKit Helmet()
        {
            var kit = new MeshKit();
            kit.Prism(Vector3.zero, 0.17f, 0.15f, 0.025f, 16, Swatch.ClothOlive);
            Dome(kit, new Vector3(0f, 0.025f, 0f), 0.15f, 0.13f, Swatch.ClothOlive);
            kit.Prism(new Vector3(0f, 0.06f, 0f), 0.143f, 0.138f, 0.03f, 16, Swatch.ClothBlack);
            kit.Box(new Vector3(-0.05f, 0.08f, -0.13f), Quaternion.Euler(-28f, -20f, 0f), new Vector3(0.06f, 0.04f, 0.02f), Swatch.MetalDark);
            kit.Box(new Vector3(0.05f, 0.08f, -0.13f), Quaternion.Euler(-28f, 20f, 0f), new Vector3(0.06f, 0.04f, 0.02f), Swatch.MetalDark);
            kit.Box(new Vector3(-0.05f, 0.08f, -0.142f), Quaternion.Euler(-28f, -20f, 0f), new Vector3(0.045f, 0.028f, 0.006f), Swatch.Glass);
            kit.Box(new Vector3(0.05f, 0.08f, -0.142f), Quaternion.Euler(-28f, 20f, 0f), new Vector3(0.045f, 0.028f, 0.006f), Swatch.Glass);
            Rod(kit, new Vector3(-0.14f, 0.03f, 0f), new Vector3(-0.1f, 0.004f, -0.1f), new Vector2(0.014f, 0.006f), Swatch.Leather);
            Rod(kit, new Vector3(0.14f, 0.03f, 0f), new Vector3(0.1f, 0.004f, -0.1f), new Vector2(0.014f, 0.006f), Swatch.Leather);
            return kit;
        }

        public static MeshKit CowboyHat()
        {
            var kit = new MeshKit();
            kit.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1.1f, 1f, 0.85f));
            kit.Prism(Vector3.zero, 0.2f, 0.2f, 0.012f, 16, Swatch.Leather);
            kit.matrix = Matrix4x4.identity;
            kit.Box(new Vector3(-0.21f, 0.03f, 0f), Quaternion.Euler(0f, 0f, -38f), new Vector3(0.07f, 0.012f, 0.24f), Swatch.Leather);
            kit.Box(new Vector3(0.21f, 0.03f, 0f), Quaternion.Euler(0f, 0f, 38f), new Vector3(0.07f, 0.012f, 0.24f), Swatch.Leather);
            kit.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1f, 1f, 0.82f));
            kit.Prism(new Vector3(0f, 0.012f, 0f), 0.1f, 0.088f, 0.11f, 12, Swatch.Leather);
            kit.Prism(new Vector3(0f, 0.012f, 0f), 0.103f, 0.1f, 0.026f, 12, Swatch.ClothBlack);
            kit.matrix = Matrix4x4.identity;
            kit.Box(new Vector3(0f, 0.124f, 0f), new Vector3(0.06f, 0.02f, 0.13f), Swatch.ClothBrown);
            kit.Box(new Vector3(0f, 0.025f, -0.084f), new Vector3(0.026f, 0.02f, 0.006f), Swatch.Gold);
            return kit;
        }

        public static MeshKit Ushanka()
        {
            var kit = new MeshKit();
            Dome(kit, new Vector3(0f, 0.03f, 0f), 0.1f, 0.1f, Swatch.ClothBrown);
            kit.Prism(Vector3.zero, 0.118f, 0.114f, 0.05f, 14, Swatch.Bone);
            kit.Box(new Vector3(-0.125f, 0.01f, 0.01f), Quaternion.Euler(0f, 0f, 70f), new Vector3(0.1f, 0.03f, 0.1f), Swatch.Bone);
            kit.Box(new Vector3(0.125f, 0.01f, 0.01f), Quaternion.Euler(0f, 0f, -70f), new Vector3(0.1f, 0.03f, 0.1f), Swatch.Bone);
            kit.Box(new Vector3(0f, 0.085f, -0.11f), Quaternion.Euler(-15f, 0f, 0f), new Vector3(0.16f, 0.07f, 0.03f), Swatch.Bone);
            kit.Box(new Vector3(0f, 0.09f, -0.127f), Quaternion.Euler(-15f, 0f, 45f), new Vector3(0.03f, 0.03f, 0.008f), Swatch.ClothRed);
            kit.Box(new Vector3(0f, 0.09f, -0.128f), Quaternion.Euler(-15f, 0f, 0f), new Vector3(0.014f, 0.014f, 0.008f), Swatch.Gold);
            return kit;
        }

        public static MeshKit Sunglasses()
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 0.04f;
                Cylinder(kit, new Vector3(x, 0.035f, -0.003f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(0.032f, 0.006f), 10, Swatch.Gold);
                Cylinder(kit, new Vector3(x, 0.035f, -0.006f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(0.028f, 0.006f), 10, Swatch.Black);
                Rod(kit, new Vector3(side * 0.072f, 0.05f, 0f), new Vector3(side * 0.076f, 0.004f, 0.13f), new Vector2(0.006f, 0.006f), Swatch.Gold);
            }
            kit.Box(new Vector3(0f, 0.058f, -0.003f), new Vector3(0.05f, 0.005f, 0.005f), Swatch.Gold);
            kit.Box(new Vector3(0f, 0.045f, -0.003f), new Vector3(0.02f, 0.004f, 0.004f), Swatch.Gold);
            return kit;
        }

        public static MeshKit Bandana()
        {
            var kit = new MeshKit();
            kit.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0f, 90f, 0f), new Vector3(1f, 1f, 1.2f));
            kit.Prism(Vector3.zero, 0.15f, 0.15f, 0.012f, 3, Swatch.ClothRed);
            kit.Prism(new Vector3(0f, 0.012f, 0f), 0.13f, 0.12f, 0.012f, 3, Swatch.ClothRed);
            kit.matrix = Matrix4x4.identity;
            var dots = new[] { new Vector3(0f, 0.025f, 0f), new Vector3(0.05f, 0.025f, 0.03f), new Vector3(-0.05f, 0.025f, 0.03f), new Vector3(0.02f, 0.025f, -0.05f), new Vector3(-0.025f, 0.025f, 0.08f), new Vector3(0.03f, 0.025f, 0.1f), new Vector3(-0.07f, 0.0135f, -0.04f), new Vector3(0.08f, 0.0135f, -0.04f) };
            for (int i = 0; i < dots.Length; i++) kit.Box(dots[i], Quaternion.Euler(0f, 45f, 0f), new Vector3(0.016f, 0.003f, 0.016f), Swatch.ClothWhite);
            kit.Blob(new Vector3(0f, 0.03f, -0.11f), new Vector3(0.035f, 0.025f, 0.03f), 0, 0.1f, 3, Swatch.ClothRed);
            return kit;
        }

        public static MeshKit GasMask()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.085f, 0.01f), new Vector3(0.105f, 0.09f, 0.065f), 1, 0.05f, 9, direction => direction.z > 0.55f ? Swatch.ClothBlack : Swatch.ClothOlive);
            for (int side = -1; side <= 1; side += 2)
            {
                Cylinder(kit, new Vector3(side * 0.045f, 0.112f, -0.036f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(0.037f, 0.016f), 10, Swatch.ClothBlack);
                Cylinder(kit, new Vector3(side * 0.045f, 0.112f, -0.044f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(0.03f, 0.012f), 10, Swatch.Glass);
                Rod(kit, new Vector3(side * 0.1f, 0.1f, 0.02f), new Vector3(side * 0.09f, 0.15f, 0.09f), new Vector2(0.02f, 0.006f), Swatch.ClothBlack);
            }
            kit.Box(new Vector3(0f, 0.07f, -0.06f), new Vector3(0.05f, 0.03f, 0.03f), Swatch.ClothBlack);
            Cylinder(kit, new Vector3(0f, 0.045f, -0.06f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(0.042f, 0.065f), 12, Swatch.MetalLight);
            Cylinder(kit, new Vector3(0f, 0.045f, -0.09f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(0.0425f, 0.014f), 12, Swatch.ClothYellow);
            Cylinder(kit, new Vector3(0f, 0.045f, -0.123f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(0.045f, 0.012f), 12, Swatch.MetalDark);
            Cylinder(kit, new Vector3(0f, 0.045f, -0.13f), Quaternion.Euler(-90f, 0f, 0f), new Vector2(0.02f, 0.003f), 8, Swatch.Black);
            return kit;
        }

        public static MeshKit Parcel()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.07f, 0f), new Vector3(0.22f, 0.14f, 0.18f), Swatch.Clay);
            kit.Box(new Vector3(0f, 0.141f, 0f), new Vector3(0.05f, 0.003f, 0.182f), Swatch.Paper);
            kit.Box(new Vector3(0f, 0.07f, -0.091f), new Vector3(0.05f, 0.14f, 0.003f), Swatch.Paper);
            return kit;
        }

        public static MeshKit CrateBody(bool military)
        {
            var kit = new MeshKit();
            if (military)
            {
                kit.Box(new Vector3(0f, 0.23f, 0f), new Vector3(1f, 0.46f, 0.54f), Swatch.ClothOlive);
                foreach (float x in new[] { -0.48f, 0.48f })
                {
                    kit.Box(new Vector3(x, 0.23f, -0.25f), new Vector3(0.06f, 0.47f, 0.06f), Swatch.MetalDark);
                    kit.Box(new Vector3(x, 0.23f, 0.25f), new Vector3(0.06f, 0.47f, 0.06f), Swatch.MetalDark);
                    kit.Box(new Vector3(x * 1.04f, 0.27f, 0f), new Vector3(0.04f, 0.05f, 0.2f), Swatch.MetalDark);
                }
                kit.Box(new Vector3(0f, 0.02f, 0f), new Vector3(1.02f, 0.04f, 0.56f), Swatch.MetalDark);
                kit.Box(new Vector3(0f, 0.3f, -0.272f), new Vector3(0.5f, 0.06f, 0.006f), Swatch.Hazard);
                kit.Box(new Vector3(-0.08f, 0.3f, -0.276f), new Vector3(0.05f, 0.06f, 0.004f), Swatch.ClothBlack);
                kit.Box(new Vector3(0.08f, 0.3f, -0.276f), new Vector3(0.05f, 0.06f, 0.004f), Swatch.ClothBlack);
                kit.Box(new Vector3(-0.3f, 0.42f, -0.275f), new Vector3(0.08f, 0.06f, 0.02f), Swatch.MetalLight);
                kit.Box(new Vector3(0.3f, 0.42f, -0.275f), new Vector3(0.08f, 0.06f, 0.02f), Swatch.MetalLight);
                kit.Box(new Vector3(0f, 0.461f, 0f), new Vector3(0.9f, 0.004f, 0.44f), Swatch.MetalPlateDark);
                kit.Box(new Vector3(-0.2f, 0.463f, 0.02f), Quaternion.Euler(0f, 20f, 0f), new Vector3(0.3f, 0.004f, 0.16f), Swatch.DryBush);
                return kit;
            }
            kit.Box(new Vector3(0f, 0.25f, 0f), new Vector3(0.9f, 0.5f, 0.6f), Swatch.PlankLight);
            kit.Box(new Vector3(0f, 0.501f, 0f), new Vector3(0.8f, 0.004f, 0.5f), Swatch.WoodDark);
            kit.Blob(new Vector3(-0.22f, 0.5f, 0.08f), new Vector3(0.16f, 0.025f, 0.12f), 0, 0.3f, 5, Swatch.DryBush);
            kit.Blob(new Vector3(0.2f, 0.5f, -0.1f), new Vector3(0.14f, 0.022f, 0.1f), 0, 0.3f, 6, Swatch.DryBush);
            for (int i = 1; i < 4; i++)
            {
                float y = i * 0.125f;
                kit.Box(new Vector3(0f, y, 0f), new Vector3(0.904f, 0.012f, 0.604f), Swatch.PlankDark);
            }
            foreach (float x in new[] { -0.43f, 0.43f })
            {
                foreach (float z in new[] { -0.28f, 0.28f }) kit.Box(new Vector3(x, 0.25f, z), new Vector3(0.07f, 0.505f, 0.07f), Swatch.WoodDark);
            }
            kit.Box(new Vector3(0f, 0.25f, -0.302f), Quaternion.Euler(0f, 0f, 29f), new Vector3(0.92f, 0.06f, 0.012f), Swatch.WoodDark);
            kit.Box(new Vector3(0f, 0.25f, 0.302f), Quaternion.Euler(0f, 0f, -29f), new Vector3(0.92f, 0.06f, 0.012f), Swatch.WoodDark);
            Rod(kit, new Vector3(-0.47f, 0.33f, -0.1f), new Vector3(-0.47f, 0.33f, 0.1f), new Vector2(0.025f, 0.025f), Swatch.ClothKhaki);
            Rod(kit, new Vector3(0.47f, 0.33f, -0.1f), new Vector3(0.47f, 0.33f, 0.1f), new Vector2(0.025f, 0.025f), Swatch.ClothKhaki);
            return kit;
        }

        public static MeshKit CrateLid(bool military)
        {
            var kit = new MeshKit();
            if (military)
            {
                kit.Box(new Vector3(0f, 0.03f, -0.275f), new Vector3(1.02f, 0.06f, 0.56f), Swatch.ClothOlive);
                kit.Box(new Vector3(0f, 0.064f, -0.275f), new Vector3(0.86f, 0.012f, 0.42f), Swatch.ClothOlive);
                kit.Box(new Vector3(-0.28f, 0.072f, -0.275f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.07f, 0.004f, 0.07f), Swatch.ClothWhite);
                for (int i = 0; i < 3; i++) kit.Box(new Vector3(0.05f + i * 0.09f, 0.072f, -0.275f), new Vector3(0.06f, 0.004f, 0.022f), Swatch.ClothBlack);
                kit.Box(new Vector3(0f, 0.035f, -0.553f), new Vector3(0.1f, 0.04f, 0.012f), Swatch.MetalLight);
                kit.Box(new Vector3(-0.3f, 0.02f, -0.556f), new Vector3(0.08f, 0.05f, 0.02f), Swatch.MetalLight);
                kit.Box(new Vector3(0.3f, 0.02f, -0.556f), new Vector3(0.08f, 0.05f, 0.02f), Swatch.MetalLight);
                return kit;
            }
            kit.Box(new Vector3(0f, 0.035f, -0.31f), new Vector3(0.94f, 0.07f, 0.62f), Swatch.PlankDark);
            for (int i = 0; i < 4; i++) kit.Box(new Vector3(0f, 0.071f, -0.08f - i * 0.155f), new Vector3(0.9f, 0.004f, 0.012f), Swatch.WoodDark);
            kit.Box(new Vector3(0f, 0.04f, -0.623f), new Vector3(0.12f, 0.05f, 0.012f), Swatch.MetalDark);
            return kit;
        }

        public static MeshKit DuffelBag()
        {
            var kit = new MeshKit();
            Cylinder(kit, new Vector3(-0.36f, 0.17f, 0f), Quaternion.Euler(0f, 0f, -90f), new Vector2(0.17f, 0.72f), 12, Swatch.ClothOlive);
            Cylinder(kit, new Vector3(-0.37f, 0.17f, 0f), Quaternion.Euler(0f, 0f, -90f), new Vector2(0.15f, 0.02f), 12, Swatch.ClothBlack);
            Cylinder(kit, new Vector3(0.35f, 0.17f, 0f), Quaternion.Euler(0f, 0f, -90f), new Vector2(0.15f, 0.02f), 12, Swatch.ClothBlack);
            kit.Box(new Vector3(0f, 0.341f, 0f), new Vector3(0.6f, 0.008f, 0.02f), Swatch.MetalLight);
            Cylinder(kit, new Vector3(-0.08f, 0.17f, 0f), Quaternion.Euler(0f, 0f, -90f), new Vector2(0.175f, 0.07f), 12, Swatch.ClothRed);
            kit.Blob(new Vector3(-0.045f, 0.35f, -0.03f), new Vector3(0.05f, 0.03f, 0.04f), 0, 0.1f, 4, Swatch.ClothRed);
            Rod(kit, new Vector3(-0.045f, 0.34f, -0.04f), new Vector3(0.02f, 0.25f, -0.16f), new Vector2(0.04f, 0.01f), Swatch.ClothRed);
            Rod(kit, new Vector3(-0.045f, 0.34f, -0.02f), new Vector3(-0.12f, 0.24f, -0.16f), new Vector2(0.04f, 0.01f), Swatch.ClothRed);
            Rod(kit, new Vector3(0.12f, 0.33f, -0.03f), new Vector3(0.2f, 0.4f, -0.03f), new Vector2(0.03f, 0.012f), Swatch.ClothBlack);
            Rod(kit, new Vector3(0.2f, 0.4f, -0.03f), new Vector3(0.28f, 0.33f, -0.03f), new Vector2(0.03f, 0.012f), Swatch.ClothBlack);
            return kit;
        }

        static MeshKit FoldedTop(Swatch body, Swatch trim, float width, float depth)
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.018f, 0f), new Vector3(width, 0.036f, depth), body);
            kit.Box(new Vector3(0f, 0.052f, -0.006f), new Vector3(width - 0.03f, 0.032f, depth - 0.02f), body);
            kit.Box(new Vector3(0f, 0.052f, depth * 0.5f - 0.016f), new Vector3(width - 0.03f, 0.03f, 0.008f), trim);
            kit.Box(new Vector3(0f, 0.069f, depth * 0.5f - 0.03f), new Vector3(0.11f, 0.005f, 0.024f), trim);
            kit.Box(new Vector3(-0.035f, 0.069f, depth * 0.5f - 0.055f), Quaternion.Euler(0f, 35f, 0f), new Vector3(0.06f, 0.005f, 0.012f), trim);
            kit.Box(new Vector3(0.035f, 0.069f, depth * 0.5f - 0.055f), Quaternion.Euler(0f, -35f, 0f), new Vector3(0.06f, 0.005f, 0.012f), trim);
            kit.Box(new Vector3(-width * 0.5f + 0.035f, 0.07f, depth * 0.5f - 0.07f), Quaternion.Euler(0f, -25f, 0f), new Vector3(0.06f, 0.008f, 0.1f), body);
            kit.Box(new Vector3(width * 0.5f - 0.035f, 0.07f, depth * 0.5f - 0.07f), Quaternion.Euler(0f, 25f, 0f), new Vector3(0.06f, 0.008f, 0.1f), body);
            kit.Box(new Vector3(-width * 0.5f + 0.05f, 0.075f, depth * 0.5f - 0.115f), Quaternion.Euler(0f, -25f, 0f), new Vector3(0.062f, 0.004f, 0.014f), trim);
            kit.Box(new Vector3(width * 0.5f - 0.05f, 0.075f, depth * 0.5f - 0.115f), Quaternion.Euler(0f, 25f, 0f), new Vector3(0.062f, 0.004f, 0.014f), trim);
            kit.Box(new Vector3(0f, 0.069f, -depth * 0.5f + 0.03f), new Vector3(width - 0.04f, 0.003f, 0.006f), trim);
            return kit;
        }

        static MeshKit FoldedPants(Swatch body, Swatch trim, float width, float depth, float thickness)
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, thickness * 0.25f, 0f), new Vector3(width, thickness * 0.5f, depth), body);
            kit.Box(new Vector3(0f, thickness * 0.7f, -0.008f), new Vector3(width - 0.02f, thickness * 0.4f, depth - 0.02f), body);
            kit.Box(new Vector3(0f, thickness * 0.72f, depth * 0.5f - 0.024f), new Vector3(width - 0.01f, thickness * 0.46f, 0.032f), trim);
            kit.Box(new Vector3(0f, thickness * 0.915f, -0.03f), new Vector3(0.004f, 0.003f, depth - 0.1f), trim);
            kit.Box(new Vector3(0f, thickness * 0.915f, -depth * 0.5f + 0.02f), new Vector3(width - 0.03f, 0.003f, 0.008f), trim);
            return kit;
        }

        static void VestBody(MeshKit kit, Swatch body, Swatch straps)
        {
            kit.Box(new Vector3(0f, 0.03f, 0f), new Vector3(0.32f, 0.06f, 0.34f), body);
            kit.Box(new Vector3(-0.1f, 0.045f, 0.2f), new Vector3(0.06f, 0.03f, 0.1f), body);
            kit.Box(new Vector3(0.1f, 0.045f, 0.2f), new Vector3(0.06f, 0.03f, 0.1f), body);
            kit.Box(new Vector3(-0.1f, 0.062f, 0.21f), new Vector3(0.04f, 0.006f, 0.08f), straps);
            kit.Box(new Vector3(0.1f, 0.062f, 0.21f), new Vector3(0.04f, 0.006f, 0.08f), straps);
            kit.Box(new Vector3(0f, 0.04f, 0.165f), new Vector3(0.1f, 0.04f, 0.02f), straps);
            for (int i = 0; i < 2; i++) kit.Box(new Vector3(0f, 0.0615f, 0.02f + i * 0.03f), new Vector3(0.3f, 0.004f, 0.01f), straps);
            kit.Box(new Vector3(-0.165f, 0.03f, -0.02f), new Vector3(0.02f, 0.04f, 0.2f), straps);
            kit.Box(new Vector3(0.165f, 0.03f, -0.02f), new Vector3(0.02f, 0.04f, 0.2f), straps);
        }

        static void Pack(MeshKit kit, Vector3 size, Swatch body, Swatch straps)
        {
            float bodyHeight = size.y - size.z * 0.5f;
            kit.Box(new Vector3(0f, bodyHeight * 0.5f, 0f), new Vector3(size.x, bodyHeight, size.z), body);
            Cylinder(kit, new Vector3(-size.x * 0.5f, bodyHeight, 0f), Quaternion.Euler(0f, 0f, -90f), new Vector2(size.z * 0.5f, size.x), 10, body);
            kit.Box(new Vector3(-size.x * 0.3f, size.y * 0.5f, size.z * 0.5f + 0.012f), new Vector3(0.04f, size.y * 0.8f, 0.024f), straps);
            kit.Box(new Vector3(size.x * 0.3f, size.y * 0.5f, size.z * 0.5f + 0.012f), new Vector3(0.04f, size.y * 0.8f, 0.024f), straps);
            kit.Box(new Vector3(0f, size.y + 0.012f, 0.02f), new Vector3(0.07f, 0.02f, 0.02f), straps);
            kit.Box(new Vector3(0f, 0.008f, 0f), new Vector3(size.x + 0.006f, 0.016f, size.z + 0.006f), straps);
        }

        static void Dome(MeshKit kit, Vector3 baseCenter, float radius, float height, Swatch swatch)
        {
            const int rings = 4;
            const int sides = 14;
            float previousRadius = radius;
            float previousHeight = 0f;
            for (int i = 1; i <= rings; i++)
            {
                float angle = i / (float)rings * Mathf.PI * 0.5f;
                float ringRadius = Mathf.Cos(angle) * radius;
                float ringHeight = Mathf.Sin(angle) * height;
                kit.Prism(baseCenter + Vector3.up * previousHeight, previousRadius, ringRadius, ringHeight - previousHeight, sides, swatch);
                previousRadius = ringRadius;
                previousHeight = ringHeight;
            }
        }

        static void Log(MeshKit kit, Vector3 center, float yaw, float length, float radius)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(0f, 0f, -90f);
            Vector3 axis = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            Cylinder(kit, center - axis * (length * 0.5f), rotation, new Vector2(radius, length), 7, Swatch.BarkLight);
            Cylinder(kit, center - axis * (length * 0.5f + 0.004f), rotation, new Vector2(radius * 0.8f, 0.006f), 7, Swatch.PlankLight);
            Cylinder(kit, center + axis * (length * 0.5f - 0.002f), rotation, new Vector2(radius * 0.8f, 0.006f), 7, Swatch.PlankLight);
            Cylinder(kit, center + axis * (length * 0.5f + 0.002f), rotation, new Vector2(radius * 0.3f, 0.004f), 7, Swatch.WoodDark);
            Cylinder(kit, center - axis * (length * 0.5f + 0.006f), rotation, new Vector2(radius * 0.3f, 0.004f), 7, Swatch.WoodDark);
        }

        static void CoinDisc(MeshKit kit, Vector3 position, Quaternion rotation)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = Matrix4x4.TRS(position, rotation, Vector3.one);
            kit.Prism(Vector3.zero, 0.05f, 0.05f, 0.014f, 14, Swatch.Coin);
            kit.Prism(new Vector3(0f, 0.014f, 0f), 0.038f, 0.036f, 0.003f, 14, Swatch.Gold);
            kit.Box(new Vector3(0f, 0.0175f, 0f), Quaternion.Euler(0f, 45f, 0f), new Vector3(0.02f, 0.003f, 0.02f), Swatch.Coin);
            kit.matrix = previous;
        }

        static void Gear(MeshKit kit, Vector3 center, Quaternion rotation, float radius, float thickness, Swatch swatch)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = Matrix4x4.TRS(center, rotation, Vector3.one);
            kit.Prism(new Vector3(0f, -thickness * 0.5f, 0f), radius, radius, thickness, 10, swatch);
            for (int i = 0; i < 10; i++)
            {
                float angle = i * Mathf.PI * 2f / 10f;
                kit.Box(new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (radius + 0.008f), Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f), new Vector3(0.018f, thickness, 0.016f), swatch);
            }
            kit.Prism(new Vector3(0f, thickness * 0.5f, 0f), radius * 0.35f, radius * 0.35f, 0.002f, 8, Swatch.Black);
            kit.matrix = previous;
        }

        static void Capsule(MeshKit kit, Vector3 center, float yaw)
        {
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            kit.Box(center + rotation * new Vector3(-0.008f, 0f, 0f), rotation, new Vector3(0.016f, 0.012f, 0.012f), Swatch.Red);
            kit.Box(center + rotation * new Vector3(0.008f, 0f, 0f), rotation, new Vector3(0.016f, 0.012f, 0.012f), Swatch.ClothWhite);
        }

        static void Cylinder(MeshKit kit, Vector3 start, Quaternion rotation, Vector2 shape, int sides, Swatch swatch)
        {
            Matrix4x4 previous = kit.matrix;
            kit.matrix = previous * Matrix4x4.TRS(start, rotation, Vector3.one);
            kit.Prism(Vector3.zero, shape.x, shape.x, shape.y, sides, swatch);
            kit.matrix = previous;
        }

        static void Rod(MeshKit kit, Vector3 from, Vector3 to, Vector2 thickness, Swatch swatch)
        {
            Vector3 axis = to - from;
            float length = axis.magnitude;
            if (length < 0.0001f) return;
            Vector3 up = Mathf.Abs(Vector3.Dot(axis / length, Vector3.up)) > 0.95f ? Vector3.forward : Vector3.up;
            kit.Box((from + to) * 0.5f, Quaternion.LookRotation(axis / length, up), new Vector3(thickness.x, thickness.y, length), swatch);
        }

        static Swatch RockPaint(Vector3 direction) => direction.y > 0.45f ? Swatch.RockLight : direction.y < -0.4f ? Swatch.RockDark : Swatch.RockMid;
    }
}
