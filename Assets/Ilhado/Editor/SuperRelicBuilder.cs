using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class SuperRelicBuilder
    {
        public class Design
        {
            public string id;
            public string model;
            public string name;
            public string description;
            public Vector3 view;
            public string[] bosses;
            public ModEffect[] effects;
        }

        const string meshFolder = AssetPaths.meshes + "/Reliquias";
        const string materialPath = AssetPaths.materials + "/SuperReliquia.mat";
        const float glowStrength = 0.42f;
        const float orbitRadius = 0.62f;
        const float orbitScale = 0.42f;

        public static readonly Design[] designs =
        {
            new Design
            {
                id = "super_reliquia_ilha", model = "mare", name = "Coroa da Maré Viva", view = new Vector3(16f, -24f, 0f),
                description = "A gosma, a casca e a semente resolveram dividir a mesma coroa, e a bússola do galeão entrou de penetra. Ela pinga, belisca, floresce e cobra dívida. A ilha inteira se curva para quem usa, e a ilha inteira quer roubar.",
                bosses = new[] { "rei_gosma", "caranguejo_colossal", "arvore_ancia", "galeao_maldito" },
                effects = new[] { Stat(StatId.SplitShot, 2f), Stat(StatId.MagneticStrength, 4f), Stat(StatId.GooSlowPercent, 25f), Stat(StatId.DamageReductionPercent, 30f), Stat(StatId.ThornsPercent, 50f), Stat(StatId.MaxHealth, 40f), Stat(StatId.HealthRegen, 3.5f), Stat(StatId.SeedBulletChance, 80f), Stat(StatId.GatherPercent, 160f), Stat(StatId.GhostCannon, 48f), Stat(StatId.LootLuckPercent, 32f), Stat(StatId.CoinLuckPercent, 48f) }
            },
            new Design
            {
                id = "super_reliquia_tundra", model = "nevasca", name = "Coração da Nevasca", view = new Vector3(8f, -24f, 0f),
                description = "O coração do Yeti bate dentro do gelo do Golem, preso nas presas da lua do Alfa, com a galhada do Cervo acesa por cima. Quem carrega corre com o vento, congela o que ficar na frente e ainda ouve o próprio tiro duas vezes. Leve casaco mesmo assim.",
                bosses = new[] { "yeti_tita", "lobo_alfa", "golem_gelo", "cervo_boreal" },
                effects = new[] { Stat(StatId.DamagePercent, 25f), Stat(StatId.Pierce, 3f), Stat(StatId.ProjectileSpeedPercent, 45f), Stat(StatId.FrostSlowPercent, 45f), Stat(StatId.MaxHealth, 35f), Stat(StatId.LifeOnKill, 12f), Stat(StatId.MoveSpeedPercent, 30f), Stat(StatId.ExtraJumps, 1f), Stat(StatId.HungerReductionPercent, 40f), Stat(StatId.EchoShot, 24f), Stat(StatId.JumpHeightPercent, 28f), Stat(StatId.NoFallDamage, 1f) }
            },
            new Design
            {
                id = "super_reliquia_deserto", model = "sol", name = "Sol do Faraó", view = new Vector3(10f, -26f, 0f),
                description = "O olho vê, o motor ronca, o ferrão pinga e os dentes mastigam a areia. Quatro chefes em um altar que cabe na mochila. Esquenta, faz barulho e chama atenção de longe.",
                bosses = new[] { "escorpiao_imperador", "verme_areia", "mecha_bandido", "farao_lich" },
                effects = new[] { Stat(StatId.DamagePercent, 20f), Stat(StatId.FireRatePercent, 20f), Stat(StatId.AutoFire, 1f), Stat(StatId.MagazinePercent, 80f), Stat(StatId.ExplosionRadius, 2.5f), Stat(StatId.ExplosionDamagePercent, 50f), Stat(StatId.PoisonDps, 10f), Stat(StatId.Ricochet, 2f), Stat(StatId.ChainLightning, 2f), Stat(StatId.LifeOnHit, 5f), Stat(StatId.XRayRange, 35f), Stat(StatId.Glide, 1f) }
            },
            new Design
            {
                id = "super_reliquia_abismo", model = "diadema", name = "Diadema do Abismo", view = new Vector3(12f, -22f, 0f),
                description = "A coroa partida do Rei, o geodo do Dragão, o sino da Medusa e as torres da Fortaleza, tudo preso por um anel de lume. As janelinhas acendem sozinhas quando escurece. Tem gente jurando que mora alguém lá dentro.",
                bosses = new[] { "rei_oco", "dragao_geodo", "medusa_lume", "fortaleza_viva" },
                effects = new[] { Stat(StatId.HollowGuard, 40f), Stat(StatId.GeodeBurst, 45f), Stat(StatId.BellToll, 32f), Stat(StatId.HeadshotDamagePercent, 30f), Stat(StatId.MaxHealth, 32f), Stat(StatId.DamageReductionPercent, 12f), Stat(StatId.JellyFloat, 1f), Stat(StatId.ExtraJumps, 1f), Stat(StatId.JumpHeightPercent, 32f), Stat(StatId.NoFallDamage, 1f) }
            }
        };

        public static IEnumerable<string> Pieces()
        {
            foreach (Design design in designs)
            {
                foreach (string boss in design.bosses) yield return "reliquia_" + boss;
            }
        }

        public static void Run()
        {
            Build();
            ItemDatabaseBuilder.Run();
            CraftingBuilder.Run();
        }

        public static void Build()
        {
            BuildKit.EnsureFolder(BossBuilder.relicFolder);
            BuildKit.EnsureFolder(meshFolder);
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            var material = new Material(BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial)) { name = "SuperReliquia" };
            material.SetColor("_EmissionColor", new Color(glowStrength, glowStrength, glowStrength, 1f));
            material = BuildKit.SaveAsset(material, materialPath);
            foreach (Design design in designs) BuildItem(design, material, palette);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Builder] Super relíquias: {designs.Length}");
        }

        static ModEffect Stat(StatId stat, float value) => new ModEffect(stat, value);

        static void BuildItem(Design design, Material material, Texture2D palette)
        {
            var kit = new MeshKit();
            BlenderModel.Load("SUPER/" + design.model).AddTo(kit);
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.id = design.id;
            item.name = design.id;
            item.displayName = design.name;
            item.description = design.description;
            item.category = ItemCategory.Relic;
            item.rarity = Rarity.Relic;
            item.width = 2;
            item.height = 2;
            item.maxStack = 1;
            item.price = 5000 * design.bosses.Length;
            item.mesh = BuildKit.SaveMesh(kit, meshFolder + "/" + design.id + ".asset");
            item.wornMesh = BuildKit.SaveMesh(Orbit(design), meshFolder + "/" + design.id + "_orbita.asset");
            item.wornStyle = 1;
            item.material = material;
            item.iconEuler = design.view;
            item.effects = design.effects;
            item.icon = IconBuilder.RenderIcon(item.mesh, material, item.iconEuler, new Vector2Int(item.width, item.height), AssetPaths.icons + "/" + design.id + ".png", palette);
            BuildKit.SaveAsset(item, BossBuilder.relicFolder + "/" + design.id + ".asset");
        }

        static MeshKit Orbit(Design design)
        {
            var kit = new MeshKit();
            for (int i = 0; i < design.bosses.Length; i++)
            {
                Mesh piece = BossModels.Relic(design.bosses[i]).ToMesh("Peca");
                Quaternion around = Quaternion.Euler(0f, i * 360f / design.bosses.Length, 0f);
                kit.matrix = Matrix4x4.TRS(around * Vector3.forward * orbitRadius, around, Vector3.one * orbitScale);
                kit.Weave(piece.vertices, piece.normals, piece.uv, piece.triangles, -piece.bounds.center);
                Object.DestroyImmediate(piece);
            }
            kit.matrix = Matrix4x4.identity;
            return kit;
        }
    }
}
