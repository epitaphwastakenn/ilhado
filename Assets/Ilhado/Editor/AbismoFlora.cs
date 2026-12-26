using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class AbismoFlora
    {
        enum Sort
        {
            Tree,
            Solid,
            Stone,
            Metal,
            Berry,
            Sprig,
            Hang
        }

        struct Entry
        {
            public string id;
            public string title;
            public Sort sort;
            public float health;
            public bool crystal;
        }

        const string meshFolder = AssetPaths.meshes + "/AbismoFlora";
        const string prefabFolder = AssetPaths.localPrefabs + "/AbismoFlora";
        const string materialFolder = AssetPaths.materials + "/Fx";
        const string libraryPath = AssetPaths.root + "/Resources/" + AbismoFloraLibrary.resourcePath + ".asset";
        const float assumedLodBias = 2f;
        const float assumedViewSpan = 1.678f;
        const float farHandover = 210f;

        static readonly Dictionary<string, FloraPrefab> made = new Dictionary<string, FloraPrefab>();
        static readonly Dictionary<string, float> lengths = new Dictionary<string, float>();
        static Material flora;
        static Material crystal;
        static GameObject woodChips;
        static GameObject rockChips;
        static GameObject sparks;
        static GameObject spores;
        static GameObject motes;
        static GameObject dust;
        static GameObject berryPop;

        static readonly Entry[] entries =
        {
            Tree("guarda_a", "Cogumelo Guarda", 260f), Tree("guarda_b", "Cogumelo Guarda Antigo", 300f), Tree("guarda_c", "Cogumelo Guarda Menor", 180f),
            Tree("pagode_a", "Cogumelo Pagode", 260f), Tree("pagode_b", "Cogumelo Pagode Menor", 180f),
            Tree("sino_a", "Cogumelo Sino", 150f), Tree("sino_b", "Cogumelo Sino Alto", 170f),
            Tree("veu_a", "Cogumelo de Veu", 150f), Tree("veu_b", "Cogumelo de Veu Menor", 110f),
            Tree("trombeta_a", "Cogumelo Trombeta", 100f), Tree("trombeta_b", "Cogumelo Trombeta Alto", 120f),
            Tree("cacho_a", "Cogumelo Cacho", 100f), Tree("cacho_b", "Cogumelo Cacho Menor", 80f),
            Tree("jovem_a", "Cogumelo Jovem", 50f), Tree("jovem_b", "Cogumelo Jovem Azul", 60f), Tree("jovem_c", "Cogumelo Jovem Violeta", 45f),
            Tree("salgueiro_a", "Salgueiro de Lume", 130f), Tree("salgueiro_b", "Salgueiro de Lume Alto", 170f), Tree("salgueiro_c", "Salgueiro de Lume Jovem", 90f),
            Tree("candeia_a", "Arvore Candeia", 120f), Tree("candeia_b", "Arvore Candeia Alta", 160f), Tree("candeia_c", "Arvore Candeia Jovem", 80f),
            Tree("seca_a", "Arvore Seca do Abismo", 90f), Tree("seca_b", "Arvore Seca Alta do Abismo", 130f),
            Solid("mesa_a", "Cogumelo Mesa"), Solid("mesa_b", "Cogumelo Mesa Alto"), Solid("escada_a", "Cogumelo Escada"), Solid("tombado_a", "Cogumelo Tombado"), Solid("tombado_b", "Cogumelo Tombado Violeta"),
            Solid("bufa_a", "Bufa de Lume"), Solid("bufa_b", "Bufa de Lume Violeta"),
            Stone("pedra_a", "Pedra do Abismo"), Stone("pedra_b", "Pedra Achatada do Abismo"), Metal("metal_a", "Rocha com Metal do Abismo"), Metal("metal_b", "Rocha Alta com Metal do Abismo"),
            Solid("rochedo_a", "Rochedo do Abismo"), Solid("rochedo_b", "Rochedo Alto do Abismo"), Solid("rochedo_c", "Rochedo Largo do Abismo"), Solid("rochedo_d", "Agulha do Abismo"), Solid("laje_a", "Laje do Abismo"), Solid("laje_b", "Laje Grande do Abismo"),
            Solid("estalagmite_a", "Estalagmites"), Solid("estalagmite_b", "Estalagmites Altas"), Solid("estalagmite_c", "Estalagmites Baixas"), Solid("estalagmite_d", "Estalagmite Mestra"),
            Solid("coluna_a", "Coluna Caida"), Solid("coluna_b", "Coluna Quebrada"), Solid("ruina_a", "Arco em Ruina"), Solid("ruina_b", "Arco de Pedra"), Solid("marco_a", "Marco de Vela"), Solid("elmo_a", "Elmo de Pedra"),
            Solid("cranio_a", "Cranio Colossal"), Solid("costela_a", "Costelas Colossais"), Solid("costela_b", "Costelas Quebradas"), Solid("costela_c", "Costelas Menores"), Solid("vertebra_a", "Vertebra"), Solid("vertebra_b", "Vertebra Menor"),
            Solid("carrinho_a", "Carrinho de Mina"), Solid("carrinho_b", "Carrinho Tombado"), Solid("trilho_a", "Trilho"), Solid("trilho_b", "Trilho Quebrado"), Solid("escora_a", "Escora de Mina"), Solid("poste_a", "Poste com Lanterna"), Solid("caixas_a", "Caixas de Mina"), Solid("barris_a", "Barris de Mina"),
            Gem("cristal_m_ciano", "Cristais Azuis"), Gem("cristal_m_violeta", "Cristais Violeta"), Gem("cristal_m_rosa", "Cristais Rosa"), Gem("cristal_m_gelo", "Cristais Claros"),
            Gem("cristal_l_ciano", "Cristais Azuis Altos"), Gem("cristal_l_rosa", "Cristais Rosa Altos"),
            Gem("cristal_g_ciano", "Cristais Azuis Gigantes"), Gem("cristal_g_violeta", "Cristais Violeta Gigantes"), Gem("cristal_g_rosa", "Cristais Rosa Gigantes"), Gem("cristal_g_gelo", "Cristais Claros Gigantes"),
            Gem("geodo_g_rosa", "Geodo Rosa"), Gem("geodo_g_violeta", "Geodo Violeta"), Gem("geodo_g_ciano", "Geodo Azul"), Gem("geodo_p_rosa", "Geodo Pequeno Rosa"), Gem("geodo_p_violeta", "Geodo Pequeno Violeta"), Gem("geodo_p_ciano", "Geodo Pequeno Azul"),
            Gem("arco_rosa", "Arco de Cristal Rosa"), Gem("arco_violeta", "Arco de Cristal Violeta"),
            Sprig("cristal_p_ciano", "Lascas Azuis", true), Sprig("cristal_p_violeta", "Lascas Violeta", true), Sprig("cristal_p_rosa", "Lascas Rosa", true), Sprig("cristal_p_gelo", "Lascas Claras", true),
            Sprig("miudo_a", "Cogumelinhos Sino"), Sprig("miudo_b", "Cogumelinhos Verdes"), Sprig("miudo_c", "Cogumelinhos Taca"), Sprig("miudo_d", "Cogumelinhos Rasteiros"),
            Sprig("samambaia_a", "Samambaia de Lume"), Sprig("samambaia_b", "Samambaia de Lume Alta"), Sprig("samambaia_c", "Samambaia Violeta"),
            Sprig("musgo_a", "Musgo de Lume"), Sprig("musgo_b", "Musgo de Lume Largo"), Sprig("capim_a", "Capim de Lume"), Sprig("capim_b", "Capim de Lume Alto"), Sprig("junco_a", "Junco de Lume"), Sprig("junco_b", "Junco de Lume Alto"),
            Sprig("florsino_a", "Flor Sino Branca"), Sprig("florsino_b", "Flor Sino Dourada"), Sprig("florsino_c", "Flor Sino Violeta"), Sprig("cascalho_a", "Cascalho do Abismo"), Sprig("cascalho_b", "Cascalho Largo do Abismo"), Sprig("ossinhos_a", "Ossos Miudos"),
            Solid("ninfeia_a", "Vitoria de Lume"), Solid("ninfeia_b", "Vitoria de Lume em Flor"), Solid("ninfeia_c", "Vitoria de Lume Menor"),
            Hang("raiz_a", "Raizes Pendentes"), Hang("raiz_b", "Raizes Pendentes Longas"), Hang("raiz_c", "Raizes Pendentes Gigantes"), Hang("cortina_a", "Cortina de Folhas"), Hang("cortina_b", "Cortina de Folhas Longa"),
            Hang("orelha_a", "Orelhas de Pau"), Hang("orelha_b", "Orelhas de Pau Largas"), Hang("orelha_c", "Orelhas de Pau Gigantes"), HangGem("veio_ciano", "Veio Azul"), HangGem("veio_rosa", "Veio Rosa")
        };

        static Entry Tree(string id, string title, float health) => new Entry { id = id, title = title, sort = Sort.Tree, health = health };

        static Entry Solid(string id, string title) => new Entry { id = id, title = title, sort = Sort.Solid };

        static Entry Stone(string id, string title) => new Entry { id = id, title = title, sort = Sort.Stone, health = 120f };

        static Entry Metal(string id, string title) => new Entry { id = id, title = title, sort = Sort.Metal, health = 150f };

        static Entry Gem(string id, string title) => new Entry { id = id, title = title, sort = Sort.Solid, crystal = true };

        static Entry Sprig(string id, string title, bool crystal = false) => new Entry { id = id, title = title, sort = Sort.Sprig, crystal = crystal };

        static Entry Hang(string id, string title) => new Entry { id = id, title = title, sort = Sort.Hang };

        static Entry HangGem(string id, string title) => new Entry { id = id, title = title, sort = Sort.Hang, crystal = true };

        public static void Run()
        {
            made.Clear();
            lengths.Clear();
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(prefabFolder);
            BuildKit.EnsureFolder(AssetPaths.root + "/Resources");
            Materials(out Material halo, out Material mote, out Material moth);
            Bursts();
            var sprigs = new List<AbismoSprig>();
            var missing = new List<string>();
            foreach (Entry entry in entries)
            {
                AbismoSprigModel model = AbismoSprigModel.Load(entry.id);
                if (model == null) missing.Add(entry.id);
                else sprigs.Add(Build(entry, model));
            }
            AbismoSprigModel fruit = AbismoSprigModel.Load("amora_frutos");
            AbismoSprigModel bush = AbismoSprigModel.Load("amora_a");
            if (bush != null && fruit != null) sprigs.Add(BerryBush(bush, fruit));
            else missing.Add("amora_a");
            var library = ScriptableObject.CreateInstance<AbismoFloraLibrary>();
            library.name = AbismoFloraLibrary.resourcePath;
            library.flora = flora;
            library.crystal = crystal;
            library.halo = halo;
            library.mote = mote;
            library.moth = moth;
            library.quad = BuildKit.SaveMesh(Quad(), meshFolder + "/Quadro.asset");
            library.spores = spores;
            library.mothWings = BuildKit.SaveMesh(Wings(), meshFolder + "/Asas.asset");
            library.tufts = new[] { Tuft("TufoLumeFino", 5, 0.058f, 0.42f, 61, 0), Tuft("TufoLumeCheio", 7, 0.068f, 0.6f, 71, 0), Tuft("TufoLumePonto", 4, 0.058f, 0.44f, 83, 3) };
            library.sprigs = sprigs.ToArray();
            BuildKit.SaveAsset(library, libraryPath);
            AssetDatabase.SaveAssets();
            if (missing.Count > 0) Debug.LogWarning("[Builder] Flora do Abismo sem modelo: " + string.Join(", ", missing));
            Debug.Log($"[Builder] Flora do Abismo: {sprigs.Count} plantas, pedras e objetos");
        }

        public static FloraPrefab Of(string id)
        {
            if (made.TryGetValue(id, out FloraPrefab found)) return found;
            Debug.LogError("[Builder] Flora do Abismo ausente: " + id);
            return default;
        }

        static void Materials(out Material halo, out Material mote, out Material moth)
        {
            flora = Skin("Ilhado/CavernFlora", "FloraAbismo");
            crystal = Skin("Ilhado/CavernCrystal", "CristalAbismo");
            halo = Skin("Ilhado/LumeHalo", "HaloLume");
            mote = Skin("Ilhado/LumeMote", "VagaLume");
            moth = Skin("Ilhado/LumeMoth", "MariposaLume");
        }

        static Material Skin(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException($"[Builder] Shader \"{shaderName}\" não encontrado para {name}.mat");
            return BuildKit.SaveAsset(new Material(shader) { name = name, enableInstancing = true }, materialFolder + "/" + name + ".mat");
        }

        static float CullFraction(float size, float distance) => Mathf.Clamp(assumedLodBias * size / (assumedViewSpan * distance), 0.002f, 0.9f);

        static AbismoSprig Build(Entry entry, AbismoSprigModel model)
        {
            var shelf = new MeshShelf(meshFolder + "/" + entry.id + ".asset");
            Material skin = entry.crystal ? crystal : flora;
            Mesh near = shelf.Keep(model.parts["perto"]);
            Mesh middle = model.parts.TryGetValue("medio", out Mesh found) ? shelf.Keep(found) : near;
            Mesh far = model.parts.TryGetValue("longe", out found) ? shelf.Keep(found) : null;
            Mesh burnt = model.parts.TryGetValue("queimado", out found) ? shelf.Keep(found) : null;
            Mesh burntFar = model.parts.TryGetValue("queimadoLonge", out found) ? shelf.Keep(found) : null;
            var hulls = new List<Mesh>();
            foreach (Mesh hull in model.hulls) hulls.Add(shelf.Keep(hull));
            Mesh shell = shelf.Keep(model.shell);
            shelf.Close();
            SprigInfo info = model.info;
            Vector3 extent = near.bounds.size;
            float size = Mathf.Max(extent.x, Mathf.Max(extent.y, extent.z));
            bool grand = far != null && size > 3.4f && entry.sort != Sort.Sprig && entry.sort != Sort.Hang;
            GameObject root = BuildKit.NewObject(entry.title, null, Layers.world);
            MeshRenderer body = BuildKit.AddMesh(root, near, skin, entry.sort != Sort.Sprig && entry.sort != Sort.Hang);
            body.receiveShadows = true;
            if (entry.sort != Sort.Sprig)
            {
                GameObject farther = BuildKit.NewObject("LOD1", root.transform, Layers.world);
                MeshRenderer lower = BuildKit.AddMesh(farther, middle, skin, false);
                lower.receiveShadows = true;
                float swap = entry.sort == Sort.Hang ? 34f + size * 1.4f : 24f + size * 2.1f;
                float gone = grand ? farHandover : Mathf.Clamp(46f + size * 26f, 60f, farHandover);
                float last = CullFraction(size, gone);
                var group = root.AddComponent<LODGroup>();
                group.SetLODs(new[] { new LOD(Mathf.Max(last * 1.4f, CullFraction(size, swap)), new Renderer[] { body }), new LOD(last, new Renderer[] { lower }) });
                group.RecalculateBounds();
            }
            if (entry.sort != Sort.Sprig) Collide(root, hulls, shell);
            Glow(root, info);
            if (root.TryGetComponent(out LumeBody voice))
            {
                voice.hums = entry.crystal && size > 3.4f;
                voice.puffs = entry.id.StartsWith("bufa");
            }
            ResourceNode node = null;
            float middleHeight = Mathf.Clamp(info.altura * 0.4f, 0.5f, 6f);
            if (entry.sort == Sort.Tree) node = Node(root, ResourceKind.Wood, entry.health, "madeira", 6, woodChips, entry.id.StartsWith("salgueiro") || entry.id.StartsWith("candeia") ? motes : entry.id.StartsWith("seca") ? dust : spores, middleHeight);
            else if (entry.sort == Sort.Stone) node = Node(root, ResourceKind.Stone, entry.health, "pedra", 5, rockChips, dust, 0.5f);
            else if (entry.sort == Sort.Metal) node = Node(root, ResourceKind.Metal, entry.health, "metal", 3, sparks, dust, 0.6f);
            if (node != null)
            {
                node.burntMesh = burnt;
                node.burntFarMesh = burntFar;
                node.girth = Mathf.Max(0f, info.tronco * (entry.sort == Sort.Tree ? 1f : 0.8f) - 0.36f);
                node.soft = entry.sort == Sort.Tree && entry.title.StartsWith("Cogumelo");
            }
            return Keep(entry.id, root, new FloraInfo { trunk = info.tronco, crown = info.copa, height = info.altura }, near, middle, grand ? far : null, info);
        }

        static AbismoSprig BerryBush(AbismoSprigModel model, AbismoSprigModel fruit)
        {
            var shelf = new MeshShelf(meshFolder + "/amora_a.asset");
            Mesh near = shelf.Keep(model.parts["perto"]);
            Mesh berriesMesh = shelf.Keep(fruit.parts["perto"]);
            shelf.Close();
            GameObject root = BuildKit.NewObject("Arbusto de Amoras de Lume", null, Layers.world);
            MeshRenderer body = BuildKit.AddMesh(root, near, flora, true);
            GameObject berries = BuildKit.NewObject("Frutinhas", root.transform, Layers.world);
            MeshRenderer berryBody = BuildKit.AddMesh(berries, berriesMesh, flora, false);
            var group = root.AddComponent<LODGroup>();
            group.SetLODs(new[] { new LOD(CullFraction(1.9f, 170f), new Renderer[] { body, berryBody }) });
            group.RecalculateBounds();
            GameObject touch = BuildKit.NewObject("Interacao", root.transform, Layers.item);
            var trigger = touch.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.55f, 0f);
            trigger.radius = 1.05f;
            touch.AddComponent<BerryBush>();
            Glow(root, model.info);
            ResourceNode node = Node(root, ResourceKind.Berry, 30f, "frutinhas", 3, null, berryPop, 0.6f);
            node.berries = berries.transform;
            return Keep("amora_a", root, new FloraInfo { trunk = 0.55f, crown = 0.95f, height = 1f }, near, near, null, model.info);
        }

        static AbismoSprig Keep(string id, GameObject root, FloraInfo info, Mesh near, Mesh middle, Mesh far, SprigInfo source)
        {
            string title = root.name;
            GameObject prefab = BuildKit.SavePrefab(root, prefabFolder + "/" + title + ".prefab");
            made[id] = new FloraPrefab { prefab = prefab, info = info, far = far };
            lengths[id] = source.comprimento;
            return new AbismoSprig { id = id, prefab = prefab, near = near, middle = middle, far = far, trunk = info.trunk, crown = info.crown, height = info.height, length = source.comprimento, span = source.vao };
        }

        static void Collide(GameObject root, List<Mesh> hulls, Mesh shell)
        {
            if (shell != null)
            {
                var solid = root.AddComponent<MeshCollider>();
                solid.sharedMesh = shell;
                return;
            }
            foreach (Mesh hull in hulls)
            {
                var solid = root.AddComponent<MeshCollider>();
                solid.sharedMesh = null;
                solid.convex = true;
                solid.sharedMesh = hull;
            }
        }

        static void Glow(GameObject root, SprigInfo info)
        {
            if (info.luz.raio <= 0f && info.halos.Length == 0) return;
            var body = root.AddComponent<LumeBody>();
            body.pool = new LumeGlow { radius = info.luz.raio, power = info.luz.forca, tone = info.luz.tom };
            body.halos = new LumeGlow[info.halos.Length];
            for (int i = 0; i < body.halos.Length; i++)
            {
                SprigHalo halo = info.halos[i];
                body.halos[i] = new LumeGlow { point = new Vector3(halo.x, halo.y, halo.z), radius = halo.raio, power = halo.forca, tone = halo.tom };
            }
        }

        static ResourceNode Node(
            GameObject root,
            ResourceKind kind,
            float health,
            string item,
            int yield,
            GameObject hit,
            GameObject end,
            float height
        )
        {
            var node = root.AddComponent<ResourceNode>();
            node.kind = kind;
            node.maxHealth = health;
            node.yieldItemId = item;
            node.yieldPerHit = yield;
            node.hitVfx = hit;
            node.depleteVfx = end;
            node.vfxHeight = height;
            return node;
        }

        static void Bursts()
        {
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            Material ember = BuildKit.Load<Material>(AssetPaths.materials + "/Fx/FxEmberHot.mat");
            woodChips = Burst("LascasCogumelo", particle, 12, 0.7f, 3.4f, 0.13f, 1.4f, Swatch.FungusStem, Swatch.MushroomCream, false);
            rockChips = Burst("LascasPedraAbismo", particle, 12, 0.6f, 3.8f, 0.12f, 1.7f, Swatch.CavernRockLight, Swatch.CavernRockDark, false);
            sparks = Burst("FaiscasAbismo", particle, 14, 0.35f, 5.5f, 0.07f, 1f, Swatch.Flash, Swatch.Gold, false);
            dust = Burst("PoeiraAbismo", particle, 18, 0.9f, 2.4f, 0.36f, 0.15f, Swatch.CavernRockLight, Swatch.CavernRock, false);
            berryPop = Burst("AmorasPop", particle, 12, 0.55f, 3.2f, 0.12f, 1.4f, Swatch.GeodePink, Swatch.Berry, false);
            spores = Burst("EsporosLume", ember, 46, 2.6f, 2.6f, 0.11f, -0.04f, Swatch.FungusGlow, Swatch.LumeCyan, true);
            motes = Burst("FaguljasLume", ember, 40, 2.4f, 2.8f, 0.1f, 0.12f, Swatch.LumeCyan, Swatch.LumeWhite, true);
        }

        static GameObject Burst(
            string name,
            Material material,
            int count,
            float life,
            float speed,
            float size,
            float gravity,
            Swatch light,
            Swatch dark,
            bool glows
        )
        {
            GameObject root = BuildKit.NewObject(name);
            ParticleSystem system = BuildKit.AddBurstParticles(root, material, count, life, speed, size);
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient((Color)Palette.ColorOf(light), (Color)Palette.ColorOf(dark));
            main.gravityModifier = gravity;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = glows ? 0.9f : 0.25f;
            ParticleSystem.SizeOverLifetimeModule shrink = system.sizeOverLifetime;
            shrink.enabled = true;
            shrink.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
            if (glows)
            {
                ParticleSystem.NoiseModule noise = system.noise;
                noise.enabled = true;
                noise.strength = 0.7f;
                noise.frequency = 0.4f;
                noise.quality = ParticleSystemNoiseQuality.Low;
                ParticleSystem.LimitVelocityOverLifetimeModule drag = system.limitVelocityOverLifetime;
                drag.enabled = true;
                drag.drag = 1.6f;
                FxParticles.Restyle(system, new FxSpec { kind = FxKind.Glow, material = material, fade = FxParticles.Alpha((0f, 0f), (0.1f, 1f), (0.6f, 0.7f), (1f, 0f)), maxSize = 0.03f });
            }
            root.AddComponent<VfxPlayer>().lifetime = life + 0.3f;
            return BuildKit.SavePrefab(root, WorldPropBuilder.vfxFolder + "/" + name + ".prefab");
        }

        static Mesh Quad()
        {
            var mesh = new Mesh { name = "Quadro" };
            mesh.SetVertices(new[] { new Vector3(-1f, -1f, 0f), new Vector3(1f, -1f, 0f), new Vector3(1f, 1f, 0f), new Vector3(-1f, 1f, 0f) });
            mesh.SetNormals(new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back });
            mesh.SetUVs(0, new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up });
            mesh.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh Wings()
        {
            var points = new List<Vector3>();
            var uvs = new List<Vector2>();
            var order = new List<int>();
            for (int side = -1; side <= 1; side += 2)
            {
                int first = points.Count;
                points.AddRange(new[] { new Vector3(0f, 0f, 0.34f), new Vector3(side * 0.95f, 0f, 0.66f), new Vector3(side * 0.8f, 0f, -0.05f), new Vector3(0f, 0f, -0.16f), new Vector3(side * 0.62f, 0f, -0.62f) });
                uvs.AddRange(new[] { new Vector2(0.1f, 0f), new Vector2(1f, 0f), new Vector2(0.35f, 0f), new Vector2(0.1f, 0f), new Vector2(0.8f, 0f) });
                order.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3, first + 3, first + 2, first + 4 });
            }
            var normals = new Vector3[points.Count];
            for (int i = 0; i < normals.Length; i++) normals[i] = Vector3.up;
            var mesh = new Mesh { name = "Asas" };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(order, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh Tuft(string name, int blades, float width, float spread, int seed, int dots)
        {
            var random = new System.Random(seed);
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var order = new List<int>();
            for (int i = 0; i < blades; i++)
            {
                float angle = (i + (float)random.NextDouble() * 0.7f) / blades * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                var side = new Vector3(-way.z, 0f, way.x);
                float share = i == 0 ? 0.1f : 0.35f + 0.65f * (float)random.NextDouble();
                float height = Mathf.Lerp(1f, 0.5f, share) * (0.82f + 0.36f * (float)random.NextDouble());
                Vector3 foot = way * (spread * 0.4f * share);
                Vector3 middle = foot + way * (spread * 0.18f * share) + Vector3.up * (height * 0.6f);
                Vector3 bend = foot + way * (spread * 0.48f * share) + Vector3.up * (height * 0.88f);
                Vector3 tip = foot + way * (spread * 0.95f * share) + Vector3.up * (height * 1.04f);
                int first = points.Count;
                points.AddRange(new[] { foot - side * width, foot + side * width, middle + side * (width * 0.7f), middle - side * (width * 0.7f), bend + side * (width * 0.34f), bend - side * (width * 0.34f), tip });
                for (int k = 0; k < 7; k++)
                {
                    normals.Add(way);
                    uvs.Add(Vector2.zero);
                }
                order.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3, first + 3, first + 2, first + 4, first + 3, first + 4, first + 5, first + 5, first + 4, first + 6 });
            }
            Vector2 light = Palette.Uv(Swatch.LumeCyan);
            for (int i = 0; i < dots; i++)
            {
                float angle = i * 2.4f + 0.6f;
                var head = new Vector3(Mathf.Cos(angle) * 0.22f, 0.86f + i * 0.14f, Mathf.Sin(angle) * 0.22f);
                var beside = new Vector3(-Mathf.Sin(angle), 0f, Mathf.Cos(angle));
                int stem = points.Count;
                points.AddRange(new[] { new Vector3(head.x * 0.4f, 0f, head.z * 0.4f) - beside * 0.02f, new Vector3(head.x * 0.4f, 0f, head.z * 0.4f) + beside * 0.02f, head });
                for (int k = 0; k < 3; k++)
                {
                    normals.Add(Vector3.forward);
                    uvs.Add(Vector2.zero);
                }
                order.AddRange(new[] { stem, stem + 1, stem + 2 });
                const float round = 0.03f;
                int first = points.Count;
                points.AddRange(new[] { head + Vector3.down * round, head + new Vector3(round, round * 0.4f, 0f), head + new Vector3(-round * 0.5f, round * 0.4f, round * 0.87f), head + new Vector3(-round * 0.5f, round * 0.4f, -round * 0.87f), head + Vector3.up * (round * 1.9f) });
                for (int k = 0; k < 5; k++)
                {
                    normals.Add(Vector3.up);
                    uvs.Add(light);
                }
                order.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3, first, first + 3, first + 1, first + 4, first + 2, first + 1, first + 4, first + 3, first + 2, first + 4, first + 1, first + 3 });
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(order, 0);
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, meshFolder + "/" + name + ".asset");
        }
    }
}
