using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class ItemModels
    {
        public static MeshKit Build(string id)
        {
            if (ClothItemModels.Has(id)) return ClothItemModels.Lying(id);
            if (CharacterGearModels.IsCastHat(id)) return CharacterGearModels.Item(id);
            switch (id)
            {
                case "coin": return Coin();
                case "madeira": return Wood();
                case "pedra": return Stone();
                case VolcanoDeposit.itemId: return Obsidian();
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
                case "mochila_pequena":
                case "mochila_militar":
                case "mochila_viagem":
                case "mochila_paraquedas":
                case "mochila_assalto":
                case "saco_ladrao":
                case "mochila_escolar":
                case "cesto_vime":
                case "bolsa_tiracolo":
                case "bone":
                case "gorro":
                case "capacete":
                case "chapeu_cowboy":
                case "ushanka":
                case "capacete_tatico":
                case "touca_ladrao":
                case "capacete_obra":
                case "chapeu_palha":
                case "boina":
                case "bandana_cabeca":
                case "capacete_moto":
                case "oculos_sol":
                case "oculos_aviador":
                case "oculos_taticos":
                case "oculos_redondos":
                case "bandana":
                case "balaclava":
                case "mascara_ladrao":
                case "mascara_solda": return CharacterGearModels.Item(id);
                case "mascara_gas": return Modeled("JOGADOR/mascara_gas");
                case "cartao_azul":
                case "cartao_amarelo":
                case "cartao_vermelho": return SecretBuilder.Card(id);
                case "radio_aereo": return WeaponModels.FieldRadio().Shift(new Vector3(0f, 0.126f, 0f));
                case FuelCan.smallId:
                case FuelCan.largeId:
                case "municao_20mm":
                case "missil_guiado":
                case "bomba_aerea":
                case Vehicle.kitItem: return VehicleItems.Model(id);
                case "maca":
                case "banana":
                case "coco":
                case "cenoura":
                case "milho":
                case "milho_assado":
                case "peixe_assado":
                case "cogumelo":
                case "cogumelo_assado":
                case "pao":
                case "chocolate":
                case "ensopado":
                case "suco": return Modeled("JOGADOR/" + id);
                case "municao_30mm":
                case "obus_tanque":
                case "missil_tatico": return Modeled("TERRA/" + id);
                case "canhao_orbital": return WeaponModels.OrbitalUplink().Shift(new Vector3(0f, 0.126f, 0f));
                case "toupeira": return Modeled("CAVERNA/toupeira");
                case SupplyDropSystem.itemId: return Modeled("CARGA/sinalizador");
                case TreasureSystem.itemId: return Modeled("TESOURO/mapa");
                case FishBook.rodId:
                case FishBook.bootId:
                case "sardinha":
                case "tilapia":
                case "truta":
                case "robalo":
                case "tucunare":
                case "salmao":
                case "baiacu":
                case "atum":
                case "bagre_cego":
                case "peixe_lume":
                case "peixe_ouro": return Modeled("PESCA/" + id);
                default: return Parcel();
            }
        }

        static MeshKit Modeled(string path)
        {
            var kit = new MeshKit();
            BlenderModel.Load(path).AddTo(kit);
            return kit;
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

        public static MeshKit Obsidian()
        {
            var kit = new MeshKit();
            kit.Blob(new Vector3(0f, 0.03f, 0f), new Vector3(0.13f, 0.045f, 0.11f), 1, 0.22f, 5, Swatch.Basalt);
            Shards(kit, new Vector3(0f, 0.02f, 0f), 1f, 5, 6);
            return kit;
        }

        public static void Shards(MeshKit kit, Vector3 root, float scale, int seed, int count)
        {
            var random = new System.Random(seed);
            float Next(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
            for (int i = 0; i < count; i++)
            {
                float turn = i * 360f / count + Next(-16f, 16f);
                Quaternion lean = Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(i == 0 ? 6f : Next(16f, 46f), 0f, 0f);
                float tall = (i == 0 ? 0.24f : Next(0.11f, 0.19f)) * scale;
                float wide = tall * Next(0.2f, 0.29f);
                Vector3 at = root + lean * new Vector3(0f, 0f, 0.012f * scale * i);
                Vector3 up = lean * Vector3.up;
                Vector3 side = lean * Vector3.right;
                Vector3 front = lean * Vector3.forward;
                Vector3 inside = at + up * (tall * 0.45f);
                var low = new Vector3[5];
                var high = new Vector3[5];
                for (int k = 0; k < 5; k++)
                {
                    float around = k * Mathf.PI * 0.4f + Next(-0.2f, 0.2f);
                    Vector3 away = side * Mathf.Cos(around) + front * (Mathf.Sin(around) * 0.66f);
                    low[k] = at + away * wide;
                    high[k] = at + away * (wide * Next(0.72f, 1f)) + up * (tall * Next(0.52f, 0.78f));
                }
                Vector3 tip = at + up * tall + side * (wide * Next(-0.4f, 0.4f));
                for (int k = 0; k < 5; k++)
                {
                    int next = (k + 1) % 5;
                    Swatch tone = k % 3 == 0 ? Swatch.SlateDark : k % 3 == 1 ? Swatch.BasaltDark : Swatch.RoofSlateDark;
                    kit.QuadAround(low[k], low[next], high[next], high[k], inside, tone);
                    kit.TriangleAround(high[k], high[next], tip, inside, k % 2 == 0 ? Swatch.SlateRock : Swatch.BasaltDark);
                }
            }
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

        public static MeshKit Parcel()
        {
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, 0.07f, 0f), new Vector3(0.22f, 0.14f, 0.18f), Swatch.Clay);
            kit.Box(new Vector3(0f, 0.141f, 0f), new Vector3(0.05f, 0.003f, 0.182f), Swatch.Paper);
            kit.Box(new Vector3(0f, 0.07f, -0.091f), new Vector3(0.05f, 0.14f, 0.003f), Swatch.Paper);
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
