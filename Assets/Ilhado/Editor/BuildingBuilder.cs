using System.Collections.Generic;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        const string meshFolder = AssetPaths.meshes + "/Building";
        const string itemMeshFolder = AssetPaths.meshes + "/Items";
        const string prefabFolder = AssetPaths.netPrefabs + "/Building";
        const string ghostFolder = AssetPaths.localPrefabs + "/Building/Ghosts";
        const string vfxFolder = AssetPaths.localPrefabs + "/Vfx/Building";
        const string iconFolder = AssetPaths.icons + "/Build";
        const string placeableFolder = AssetPaths.itemsFolder + "/Placeable";
        const int ghostLayer = 2;
        const int iconLayer = 31;
        const int iconSize = 128;
        const int stairSteps = 8;
        const float stairRun = 1.8f;
        const float stairInset = 1.35f;
        const float postHalf = 0.185f;
        const float bodyHalf = BuildingSystem.halfCell - 0.18f;
        const float bodyBottom = -0.035f;
        const float bodyTop = BuildingSystem.storeyHeight + bodyBottom;
        const float colliderBottom = -0.02f;
        const float colliderTop = BuildingSystem.storeyHeight + colliderBottom;
        const float postBottom = -0.03f;
        const float postTop = BuildingSystem.storeyHeight + postBottom;
        const float frameInset = 0.012f;
        const float ghostScale = 1.004f;

        static readonly BuildTier[] tiers = { BuildTier.Wood, BuildTier.Stone, BuildTier.Metal };

        class Context
        {
            public Material lit;
            public Material glow;
            public Material particle;
            public Material ghostValid;
            public Material ghostInvalid;
            public ItemDefinition wood;
            public ItemDefinition stone;
            public ItemDefinition metal;
            public Mesh chunk;
            public readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
            public readonly Dictionary<string, GameObject> vfx = new Dictionary<string, GameObject>();
        }

        class Parts
        {
            public Transform visual;
            public bool ghost;
            public Material material;
            public Transform hinge;
            public Transform flames;
            public readonly List<GameObject> posts = new List<GameObject>();
            public readonly List<Transform> stilts = new List<Transform>();
            public readonly List<Transform> cloth = new List<Transform>();
            public readonly List<Renderer> clothRenderers = new List<Renderer>();
        }

        class ItemInfo
        {
            public string id;
            public string name;
            public string description;
            public Vector2Int size = Vector2Int.one;
            public int stack = 1;
            public int price;
            public float scale = 0.4f;
            public System.Action<MeshKit> build;
        }

        class Spec
        {
            public string id;
            public string displayName;
            public string description;
            public PieceKind kind;
            public BuildTier tier;
            public float maxHealth;
            public Ingredient[] cost = new Ingredient[0];
            public Vector3 boundsCenter;
            public Vector3 boundsSize;
            public string debris;
            public string puff;
            public ItemDefinition item;
            public Vector3 iconEuler = new Vector3(24f, -36f, 0f);
            public System.Action<Parts, Context> visual;
            public System.Action<GameObject, Parts> colliders;
            public System.Action<GameObject, Parts, Context> components;
        }

        public static void Run()
        {
            Context context = LoadContext();
            foreach (string folder in new[] { meshFolder, itemMeshFolder, prefabFolder, ghostFolder, vfxFolder, iconFolder, placeableFolder }) BuildKit.EnsureFolder(folder);
            context.chunk = BuildKit.SaveMesh(ChunkKit(), meshFolder + "/lasca.asset");
            BuildVfx(context);
            var specs = new List<Spec>();
            foreach (BuildTier tier in tiers)
            {
                specs.Add(FoundationSpec(tier, context));
                specs.Add(WallSpec(tier, PieceKind.Wall, context));
                specs.Add(WallSpec(tier, PieceKind.Doorway, context));
                specs.Add(WallSpec(tier, PieceKind.Window, context));
                specs.Add(FloorSpec(tier, context));
                specs.Add(StairsSpec(tier, context));
                if (tier == BuildTier.Wood)
                {
                    specs.Add(DoorSpec(BuildTier.Wood, context));
                    specs.Add(CrateSpec(false, context));
                    specs.Add(BedSpec(context));
                    specs.Add(FlagSpec(context));
                    specs.Add(CampfireSpec(context));
                }
                if (tier == BuildTier.Stone) specs.Add(DoorSpec(BuildTier.Stone, context));
                if (tier == BuildTier.Metal)
                {
                    specs.Add(DoorSpec(BuildTier.Metal, context));
                    specs.Add(CrateSpec(true, context));
                }
            }
            AddStations(specs, context);
            var pieces = new List<BuildPiece>(specs.Count);
            foreach (Spec spec in specs) pieces.Add(CreatePiece(spec, context));
            pieces.Add(LockPiece(context, false));
            pieces.Add(LockPiece(context, true));
            BuildingSettle.Run(context.meshes);
            var catalog = ScriptableObject.CreateInstance<BuildCatalog>();
            catalog.pieces = pieces.ToArray();
            catalog.ghostValidMaterial = context.ghostValid;
            catalog.ghostInvalidMaterial = context.ghostInvalid;
            BuildKit.SaveAsset(catalog, AssetPaths.buildCatalog);
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Construção: " + pieces.Count + " peças no catálogo");
        }

        public static void Configure(BuildingSystem system)
        {
            if (system == null) return;
            system.fallbackCatalog = AssetDatabase.LoadAssetAtPath<BuildCatalog>(AssetPaths.buildCatalog);
            EditorUtility.SetDirty(system);
        }

        static Context LoadContext()
        {
            var context = new Context
            {
                lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial),
                glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial),
                particle = BuildKit.Load<Material>(AssetPaths.particleMaterial),
                ghostValid = BuildKit.Load<Material>(AssetPaths.ghostValidMaterial),
                ghostInvalid = BuildKit.Load<Material>(AssetPaths.ghostInvalidMaterial),
                wood = FindItem("madeira"),
                stone = FindItem("pedra"),
                metal = FindItem("metal")
            };
            return context;
        }

        static ItemDefinition FindItem(string id)
        {
            var direct = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetPaths.itemsFolder + "/Material/" + id + ".asset");
            if (direct != null && direct.id == id) return direct;
            if (AssetDatabase.IsValidFolder(AssetPaths.itemsFolder))
            {
                foreach (string guid in AssetDatabase.FindAssets("t:ItemDefinition", new[] { AssetPaths.itemsFolder }))
                {
                    var candidate = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                    if (candidate != null && candidate.id == id) return candidate;
                }
            }
            Debug.LogError("[Builder] Item de material não encontrado para os custos de construção: " + id);
            return null;
        }

        static BuildPiece CreatePiece(Spec spec, Context context)
        {
            GameObject prefab = BuildNetworkPrefab(spec, context);
            GameObject ghost = BuildGhostPrefab(spec, context);
            Sprite icon = RenderIcon(ghost, context.lit, spec.iconEuler, iconFolder + "/" + spec.id + ".png");
            if (spec.item != null && icon != null)
            {
                spec.item.icon = icon;
                EditorUtility.SetDirty(spec.item);
            }
            return new BuildPiece
            {
                id = spec.id,
                displayName = spec.displayName,
                description = spec.description,
                kind = spec.kind,
                tier = spec.tier,
                prefab = prefab,
                ghostPrefab = ghost,
                cost = spec.cost,
                maxHealth = spec.maxHealth,
                icon = icon,
                item = spec.item
            };
        }

        static GameObject BuildNetworkPrefab(Spec spec, Context context)
        {
            GameObject root = BuildKit.NewObject(spec.id, null, Layers.structure);
            GameObject visual = BuildKit.NewObject("Visual", root.transform, Layers.structure);
            var parts = new Parts { visual = visual.transform, ghost = false, material = context.lit };
            spec.visual(parts, context);
            spec.colliders(root, parts);
            root.AddComponent<NetworkObject>();
            var piece = root.AddComponent<StructurePiece>();
            piece.pieceId = spec.id;
            piece.kind = spec.kind;
            piece.tier = spec.tier;
            piece.maxHealth = spec.maxHealth;
            piece.boundsCenter = spec.boundsCenter;
            piece.boundsSize = spec.boundsSize;
            piece.visual = visual.transform;
            piece.stilts = parts.stilts.ToArray();
            piece.posts = parts.posts.ToArray();
            piece.debrisPrefab = Vfx(context, "destrocos_" + TierKey(spec.tier) + "_" + spec.debris);
            piece.placeFxPrefab = Vfx(context, spec.puff);
            piece.repairFxPrefab = Vfx(context, "reparo");
            if (spec.components != null) spec.components(root, parts, context);
            BuildKit.SetLayerRecursively(root, Layers.structure);
            piece.renderers = MeshRenderers(root);
            piece.colliders = root.GetComponentsInChildren<Collider>(true);
            return BuildKit.SavePrefab(root, prefabFolder + "/" + spec.id + ".prefab");
        }

        static GameObject BuildGhostPrefab(Spec spec, Context context)
        {
            GameObject root = BuildKit.NewObject(spec.id + "_fantasma", null, ghostLayer);
            GameObject visual = BuildKit.NewObject("Visual", root.transform, ghostLayer);
            visual.transform.localScale = Vector3.one * ghostScale;
            var parts = new Parts { visual = visual.transform, ghost = true, material = context.ghostValid };
            spec.visual(parts, context);
            var ghost = root.AddComponent<BuildGhost>();
            ghost.renderers = MeshRenderers(root);
            ghost.stilts = parts.stilts.ToArray();
            BuildKit.SetLayerRecursively(root, ghostLayer);
            return BuildKit.SavePrefab(root, ghostFolder + "/" + spec.id + ".prefab");
        }

        static Renderer[] MeshRenderers(GameObject root)
        {
            MeshRenderer[] found = root.GetComponentsInChildren<MeshRenderer>(true);
            var renderers = new Renderer[found.Length];
            for (int i = 0; i < found.Length; i++) renderers[i] = found[i];
            return renderers;
        }

        static GameObject Vfx(Context context, string key) => context.vfx.TryGetValue(key, out GameObject prefab) ? prefab : null;

        static GameObject AddPart(Parts parts, Transform parent, string name, Mesh mesh, Material material)
        {
            GameObject part = BuildKit.NewObject(name, parent, parts.ghost ? ghostLayer : Layers.structure);
            MeshRenderer renderer = BuildKit.AddMesh(part, mesh, parts.ghost ? parts.material : material, !parts.ghost);
            if (parts.ghost) renderer.receiveShadows = false;
            return part;
        }

        static BoxCollider AddBox(GameObject target, Vector3 center, Vector3 size)
        {
            var box = target.AddComponent<BoxCollider>();
            box.center = center;
            box.size = size;
            return box;
        }

        static Mesh CachedMesh(Context context, string name, System.Func<MeshKit> build)
        {
            if (context.meshes.TryGetValue(name, out Mesh mesh)) return mesh;
            mesh = BuildKit.SaveMesh(build(), meshFolder + "/" + name + ".asset");
            context.meshes[name] = mesh;
            return mesh;
        }

        static string TierKey(BuildTier tier)
        {
            switch (tier)
            {
                case BuildTier.Stone: return "pedra";
                case BuildTier.Metal: return "metal";
                default: return "madeira";
            }
        }

        static float TierHealth(BuildTier tier)
        {
            switch (tier)
            {
                case BuildTier.Stone: return 900f;
                case BuildTier.Metal: return 2500f;
                default: return 400f;
            }
        }

        static Ingredient[] TierCost(Context context, BuildTier tier, int wood, int stone, int metal)
        {
            switch (tier)
            {
                case BuildTier.Stone: return Cost(context.stone, stone);
                case BuildTier.Metal: return Cost(context.metal, metal);
                default: return Cost(context.wood, wood);
            }
        }

        static Ingredient[] Cost(ItemDefinition item, int amount)
        {
            if (item == null) return new Ingredient[0];
            return new[] { new Ingredient(item, amount) };
        }

        static Swatch Pick(System.Random random, params Swatch[] options) => options[random.Next(options.Length)];

        static float Range(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);

        static Spec FoundationSpec(BuildTier tier, Context context)
        {
            return new Spec
            {
                id = "fundacao_" + TierKey(tier),
                displayName = "Fundação de " + BuildText.TierName(tier),
                description = "Base de toda construção. Encaixa lado a lado e se nivela sozinha com estacas.",
                kind = PieceKind.Foundation,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 30, 40, 30),
                boundsCenter = new Vector3(0f, -BuildingSystem.foundationThickness * 0.5f, 0f),
                boundsSize = new Vector3(BuildingSystem.cellSize, BuildingSystem.foundationThickness, BuildingSystem.cellSize),
                debris = "laje",
                puff = "poeira_laje",
                iconEuler = new Vector3(32f, -36f, 0f),
                visual = (parts, ctx) => FoundationVisual(parts, ctx, tier),
                colliders = (root, parts) => AddBox(root, new Vector3(0f, -BuildingSystem.foundationThickness * 0.5f, 0f), new Vector3(BuildingSystem.cellSize, BuildingSystem.foundationThickness, BuildingSystem.cellSize))
            };
        }

        static Spec WallSpec(BuildTier tier, PieceKind kind, Context context)
        {
            string key = kind == PieceKind.Doorway ? "batente_" : kind == PieceKind.Window ? "janela_" : "parede_";
            string name = kind == PieceKind.Doorway ? "Batente de " : kind == PieceKind.Window ? "Janela de " : "Parede de ";
            string description = kind == PieceKind.Doorway ? "Parede com vão para uma porta." : kind == PieceKind.Window ? "Parede com janela para espiar e atirar." : "Parede sólida. Encaixa nas bordas de fundações e pisos ou em cima de outra parede.";
            return new Spec
            {
                id = key + TierKey(tier),
                displayName = name + BuildText.TierName(tier),
                description = description,
                kind = kind,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 20, 30, 22),
                boundsCenter = new Vector3(0f, BuildingSystem.wallHeight * 0.5f, 0f),
                boundsSize = new Vector3(BuildingSystem.cellSize, BuildingSystem.wallHeight, BuildingSystem.wallThickness),
                debris = "parede",
                puff = "poeira_linha",
                iconEuler = new Vector3(14f, -32f, 0f),
                visual = (parts, ctx) => WallVisual(parts, ctx, tier, kind),
                colliders = (root, parts) => WallColliders(root, kind)
            };
        }

        static Spec FloorSpec(BuildTier tier, Context context)
        {
            return new Spec
            {
                id = "piso_" + TierKey(tier),
                displayName = "Piso de " + BuildText.TierName(tier),
                description = "Piso e teto. Vai em cima das paredes para criar andares.",
                kind = PieceKind.Floor,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 20, 30, 22),
                boundsCenter = new Vector3(0f, -BuildingSystem.floorThickness * 0.5f, 0f),
                boundsSize = new Vector3(BuildingSystem.cellSize, BuildingSystem.floorThickness, BuildingSystem.cellSize),
                debris = "laje",
                puff = "poeira_laje",
                iconEuler = new Vector3(40f, -36f, 0f),
                visual = (parts, ctx) => AddPart(parts, parts.visual, "Corpo", CachedMesh(ctx, "piso_" + TierKey(tier), () => FloorKit(tier)), ctx.lit),
                colliders = (root, parts) => AddBox(root, new Vector3(0f, -BuildingSystem.floorThickness * 0.5f, 0f), new Vector3(BuildingSystem.cellSize, BuildingSystem.floorThickness, BuildingSystem.cellSize))
            };
        }

        static Spec StairsSpec(BuildTier tier, Context context)
        {
            return new Spec
            {
                id = "escada_" + TierKey(tier),
                displayName = "Escada de " + BuildText.TierName(tier),
                description = "Escada em U que sobe um andar inteiro dentro de uma célula.",
                kind = PieceKind.Stairs,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 25, 35, 25),
                boundsCenter = new Vector3(0f, BuildingSystem.storeyHeight * 0.5f, 0f),
                boundsSize = new Vector3(stairInset * 2f, BuildingSystem.storeyHeight, stairInset * 2f),
                debris = "bloco",
                puff = "poeira_laje",
                iconEuler = new Vector3(26f, 150f, 0f),
                visual = (parts, ctx) => AddPart(parts, parts.visual, "Corpo", CachedMesh(ctx, "escada_" + TierKey(tier), () => StairsKit(tier)), ctx.lit),
                colliders = (root, parts) => StairColliders(root, tier)
            };
        }

        static Spec DoorSpec(BuildTier tier, Context context)
        {
            string description = "Encaixa em um batente ou na entrada de uma casa. ";
            description += tier == BuildTier.Wood ? "Qualquer um abre: use um cadeado ou teclado para trancar." : "Só você e seu grupo conseguem abrir.";
            return new Spec
            {
                id = "porta_" + TierKey(tier),
                displayName = "Porta de " + BuildText.TierName(tier),
                description = description,
                kind = PieceKind.Door,
                tier = tier,
                maxHealth = tier == BuildTier.Metal ? 1600f : tier == BuildTier.Stone ? 700f : 300f,
                cost = TierCost(context, tier, 15, 25, 20),
                boundsCenter = new Vector3(0f, BuildingSystem.doorHeight * 0.5f, 0f),
                boundsSize = new Vector3(BuildingSystem.doorWidth, BuildingSystem.doorHeight, 0.12f),
                debris = "porta",
                puff = "poeira_linha",
                iconEuler = new Vector3(10f, -28f, 0f),
                visual = (parts, ctx) => DoorVisual(parts, ctx, tier),
                colliders = (root, parts) => AddBox(parts.hinge.gameObject, new Vector3(BuildingSystem.doorWidth * 0.5f, BuildingSystem.doorHeight * 0.5f - 0.01f, 0f), new Vector3(BuildingSystem.doorWidth - 0.04f, BuildingSystem.doorHeight - 0.04f, 0.08f)),
                components = DoorComponents
            };
        }

        static void DoorComponents(GameObject root, Parts parts, Context context)
        {
            var door = root.AddComponent<Door>();
            door.hinge = parts.hinge;
            door.shockFxPrefab = Vfx(context, "choque");
            GameObject anchor = BuildKit.NewObject("Tranca", parts.hinge, Layers.structure);
            anchor.transform.localPosition = new Vector3(BuildingSystem.doorWidth - 0.17f, 1.28f, 0f);
            door.lockAnchor = anchor.transform;
            door.padlockModels = new[] { LockModel(parts, anchor.transform, context, false) };
            door.keypadModels = new[] { LockModel(parts, anchor.transform, context, true) };
        }

        static GameObject LockModel(Parts parts, Transform parent, Context context, bool keypad)
        {
            string key = keypad ? Door.keypadId : Door.padlockId;
            GameObject holder = BuildKit.NewObject(key, parent, parts.ghost ? ghostLayer : Layers.structure);
            for (int face = 0; face < 2; face++)
            {
                GameObject side = AddPart(parts, holder.transform, "Lado" + face, CachedMesh(context, "tranca_" + key, () => SingleKit(kit => LockKit(kit, keypad))), context.lit);
                side.transform.localRotation = Quaternion.Euler(0f, face * 180f, 0f);
                if (!keypad) continue;
                GameObject light = AddPart(parts, side.transform, "Luz", CachedMesh(context, "tranca_teclado_luz", () => SingleKit(KeypadLightKit)), context.glow);
                light.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
            if (!parts.ghost) holder.SetActive(false);
            return holder;
        }

        static void LockKit(MeshKit kit, bool keypad)
        {
            if (keypad) KeypadKit(kit);
            else PadlockKit(kit);
        }

        static void PadlockKit(MeshKit kit)
        {
            kit.Box(new Vector3(0f, 0.05f, 0.055f), new Vector3(0.24f, 0.07f, 0.05f), Swatch.MetalDark);
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * 0.095f, 0.05f, 0.084f), new Vector3(0.026f, 0.026f, 0.012f), Swatch.MetalLight);
            kit.Box(new Vector3(0f, 0.05f, 0.09f), new Vector3(0.05f, 0.045f, 0.03f), Swatch.MetalPlateDark);
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * 0.042f, 0.022f, 0.118f), new Vector3(0.02f, 0.11f, 0.022f), Swatch.MetalLight);
            kit.Box(new Vector3(0f, 0.086f, 0.118f), new Vector3(0.104f, 0.022f, 0.024f), Swatch.MetalLight);
            kit.Box(new Vector3(0f, -0.075f, 0.118f), new Vector3(0.14f, 0.12f, 0.055f), Swatch.Gold);
            kit.Box(new Vector3(0f, -0.022f, 0.118f), new Vector3(0.152f, 0.02f, 0.063f), Swatch.MetalPlateDark);
            kit.Box(new Vector3(0f, -0.08f, 0.148f), new Vector3(0.03f, 0.04f, 0.012f), Swatch.Black);
        }

        static void KeypadKit(MeshKit kit)
        {
            kit.Box(new Vector3(0f, 0.02f, 0.06f), new Vector3(0.2f, 0.28f, 0.06f), Swatch.MetalPlateDark);
            kit.Box(new Vector3(0f, 0.02f, 0.094f), new Vector3(0.176f, 0.256f, 0.02f), Swatch.ConcreteDark);
            kit.Box(new Vector3(0f, 0.115f, 0.107f), new Vector3(0.14f, 0.045f, 0.02f), Swatch.Black);
            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 3; column++) kit.Box(new Vector3((column - 1) * 0.05f, 0.066f - row * 0.043f, 0.109f), new Vector3(0.038f, 0.032f, 0.02f), row == 3 && column != 1 ? column == 0 ? Swatch.Red : Swatch.ClothGreen : Swatch.White);
            }
            kit.Box(new Vector3(0f, 0.172f, 0.07f), new Vector3(0.05f, 0.026f, 0.04f), Swatch.MetalDark);
        }

        static void KeypadLightKit(MeshKit kit) => kit.Box(new Vector3(0.045f, 0.115f, 0.118f), new Vector3(0.024f, 0.018f, 0.01f), Swatch.Electric);

        static void LockItemKit(MeshKit kit, bool keypad)
        {
            Matrix4x4 frame = kit.matrix;
            kit.matrix = frame * Matrix4x4.Translate(new Vector3(0f, keypad ? 0.12f : 0.14f, -0.08f));
            LockKit(kit, keypad);
            if (keypad) KeypadLightKit(kit);
            kit.matrix = frame;
        }

        static BuildPiece LockPiece(Context context, bool keypad)
        {
            string id = keypad ? Door.keypadId : Door.padlockId;
            string name = keypad ? "Teclado Numérico" : "Cadeado";
            string description = keypad ? "Prenda em uma porta sua e escolha um código de 4 números. Seu grupo abre direto; código errado dá choque." : "Prenda em uma porta sua, até de madeira: só você abre. Segure o botão de interagir na porta para liberar o grupo.";
            ItemDefinition item = PlaceableItem(context, new ItemInfo { id = id, name = name, description = description, stack = 5, price = keypad ? 260 : 120, scale = 1.1f, build = kit => LockItemKit(kit, keypad) });
            GameObject root = BuildKit.NewObject(id + "_fantasma", null, ghostLayer);
            GameObject visual = BuildKit.NewObject("Visual", root.transform, ghostLayer);
            visual.transform.localScale = Vector3.one * (ghostScale + 0.03f);
            LockModel(new Parts { visual = visual.transform, ghost = true, material = context.ghostValid }, visual.transform, context, keypad);
            var ghost = root.AddComponent<BuildGhost>();
            ghost.renderers = MeshRenderers(root);
            BuildKit.SetLayerRecursively(root, ghostLayer);
            GameObject saved = BuildKit.SavePrefab(root, ghostFolder + "/" + id + ".prefab");
            Sprite icon = RenderIcon(saved, context.lit, new Vector3(14f, 152f, 0f), iconFolder + "/" + id + ".png");
            if (icon != null)
            {
                item.icon = icon;
                EditorUtility.SetDirty(item);
            }
            return new BuildPiece { id = id, displayName = name, description = description, kind = PieceKind.Lock, tier = BuildTier.Metal, ghostPrefab = saved, cost = Cost(item, 1), icon = icon, item = item };
        }

        static Spec CrateSpec(bool metal, Context context)
        {
            string id = metal ? "caixa_metal" : "caixa_madeira";
            string name = metal ? "Caixa de Metal" : "Caixa de Madeira";
            Vector3 size = metal ? new Vector3(1.4f, 0.9f, 0.8f) : new Vector3(1.2f, 0.75f, 0.75f);
            string description = metal ? "Baú reforçado com 48 espaços. Bem mais difícil de arrombar." : "Baú de madeira com 24 espaços. Só você e seu grupo podem abrir.";
            var info = new ItemInfo
            {
                id = id,
                name = name,
                description = description,
                size = metal ? new Vector2Int(3, 2) : new Vector2Int(2, 2),
                price = metal ? 350 : 120,
                scale = metal ? 0.38f : 0.42f,
                build = kit => CrateKit(kit, metal)
            };
            ItemDefinition item = PlaceableItem(context, info);
            return new Spec
            {
                id = id,
                displayName = name,
                description = description,
                kind = PieceKind.Placeable,
                tier = metal ? BuildTier.Metal : BuildTier.Wood,
                maxHealth = metal ? 1200f : 300f,
                cost = Cost(item, 1),
                boundsCenter = new Vector3(0f, size.y * 0.5f, 0f),
                boundsSize = size,
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                visual = (parts, ctx) => AddPart(parts, parts.visual, "Corpo", CachedMesh(ctx, id, () => SingleKit(kit => CrateKit(kit, metal))), ctx.lit),
                colliders = (root, parts) => AddBox(root, new Vector3(0f, size.y * 0.5f, 0f), size),
                components = (root, parts, ctx) =>
                {
                    var box = root.AddComponent<StorageBox>();
                    box.width = metal ? 8 : 6;
                    box.height = metal ? 6 : 4;
                    box.title = name;
                }
            };
        }

        static Spec BedSpec(Context context)
        {
            const string description = "Coloque na sua base e renasça nela quando morrer.";
            ItemDefinition item = PlaceableItem(context, new ItemInfo { id = "cama", name = "Cama", description = description, size = new Vector2Int(3, 2), price = 160, scale = 0.28f, build = BedKit });
            return new Spec
            {
                id = "cama",
                displayName = "Cama",
                description = description,
                kind = PieceKind.Placeable,
                tier = BuildTier.Wood,
                maxHealth = 200f,
                cost = Cost(item, 1),
                boundsCenter = new Vector3(0f, 0.43f, 0f),
                boundsSize = new Vector3(1f, 0.86f, 2.1f),
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                iconEuler = new Vector3(34f, -40f, 0f),
                visual = (parts, ctx) => AddPart(parts, parts.visual, "Corpo", CachedMesh(ctx, "cama", () => SingleKit(BedKit)), ctx.lit),
                colliders = (root, parts) => AddBox(root, new Vector3(0f, 0.3f, 0f), new Vector3(1f, 0.6f, 2.1f)),
                components = (root, parts, ctx) => root.AddComponent<Bed>().spawnOffset = new Vector3(0f, 0.55f, 0f)
            };
        }

        static Spec FlagSpec(Context context)
        {
            const string description = "Reivindica 32 m ao redor: só você e seu grupo podem construir nessa área.";
            ItemDefinition item = PlaceableItem(context, new ItemInfo { id = "bandeira", name = "Bandeira de Território", description = description, size = new Vector2Int(1, 3), price = 200, scale = 0.2f, build = FlagItemKit });
            return new Spec
            {
                id = "bandeira",
                displayName = "Bandeira de Território",
                description = description,
                kind = PieceKind.Placeable,
                tier = BuildTier.Wood,
                maxHealth = 600f,
                cost = Cost(item, 1),
                boundsCenter = new Vector3(0.45f, 1.8f, 0f),
                boundsSize = new Vector3(1.5f, 3.6f, 0.7f),
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                iconEuler = new Vector3(8f, -20f, 0f),
                visual = FlagVisual,
                colliders = (root, parts) =>
                {
                    AddBox(root, new Vector3(0f, 0.15f, 0f), new Vector3(0.7f, 0.3f, 0.7f));
                    AddBox(root, new Vector3(0f, 1.8f, 0f), new Vector3(0.14f, 3.5f, 0.14f));
                },
                components = (root, parts, ctx) =>
                {
                    var flag = root.AddComponent<ClaimFlag>();
                    flag.clothSegments = parts.cloth.ToArray();
                    flag.clothRenderers = parts.clothRenderers.ToArray();
                }
            };
        }

        static Spec CampfireSpec(Context context)
        {
            const string description = "Ilumina a noite e esquenta o acampamento.";
            ItemDefinition item = PlaceableItem(context, new ItemInfo { id = "fogueira", name = "Fogueira", description = description, size = new Vector2Int(2, 2), stack = 2, price = 60, scale = 0.5f, build = CampfireItemKit });
            return new Spec
            {
                id = "fogueira",
                displayName = "Fogueira",
                description = description,
                kind = PieceKind.Placeable,
                tier = BuildTier.Wood,
                maxHealth = 150f,
                cost = Cost(item, 1),
                boundsCenter = new Vector3(0f, 0.3f, 0f),
                boundsSize = new Vector3(1.3f, 0.6f, 1.3f),
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                iconEuler = new Vector3(30f, -30f, 0f),
                visual = CampfireVisual,
                colliders = (root, parts) => AddBox(root, new Vector3(0f, 0.17f, 0f), new Vector3(1.2f, 0.34f, 1.2f)),
                components = CampfireComponents
            };
        }

        static ItemDefinition PlaceableItem(Context context, ItemInfo info)
        {
            var kit = new MeshKit { matrix = Matrix4x4.Scale(Vector3.one * info.scale) };
            info.build(kit);
            Mesh mesh = BuildKit.SaveMesh(kit, itemMeshFolder + "/" + info.id + ".asset");
            string path = placeableFolder + "/" + info.id + ".asset";
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            var existing = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (existing != null) item.icon = existing.icon;
            item.name = info.id;
            item.id = info.id;
            item.displayName = info.name;
            item.description = info.description;
            item.category = ItemCategory.Placeable;
            item.rarity = Rarity.Common;
            item.width = info.size.x;
            item.height = info.size.y;
            item.maxStack = info.stack;
            item.price = info.price;
            item.mesh = mesh;
            item.material = context.lit;
            item.iconEuler = new Vector3(22f, -38f, 0f);
            item.holdOffset = new Vector3(0f, -0.06f, 0.1f);
            item.holdEuler = new Vector3(0f, 90f, 0f);
            item.placeKey = info.id;
            item.useTime = 0f;
            return BuildKit.SaveAsset(item, path);
        }

        static MeshKit SingleKit(System.Action<MeshKit> build)
        {
            var kit = new MeshKit();
            build(kit);
            return kit;
        }

        static MeshKit ChunkKit()
        {
            var kit = new MeshKit();
            kit.Blob(Vector3.zero, new Vector3(0.5f, 0.42f, 0.46f), 0, 0.25f, 5, Swatch.White);
            return kit;
        }

        static void FoundationVisual(Parts parts, Context context, BuildTier tier)
        {
            Mesh body = CachedMesh(context, "fundacao_" + TierKey(tier), () => FoundationKit(tier));
            AddPart(parts, parts.visual, "Corpo", body, context.lit);
            Mesh stilt = CachedMesh(context, "estaca_" + TierKey(tier), () => StiltKit(tier));
            float inset = BuildingSystem.halfCell - 0.32f;
            float width = StiltWidth(tier);
            for (int i = 0; i < 4; i++)
            {
                GameObject post = AddPart(parts, parts.visual, "Estaca" + i, stilt, context.lit);
                post.transform.localPosition = new Vector3(i % 2 == 0 ? -inset : inset, -BuildingSystem.foundationThickness, i < 2 ? -inset : inset);
                parts.stilts.Add(post.transform);
                if (!parts.ghost) AddBox(post, new Vector3(0f, -0.5f, 0f), new Vector3(width, 1f, width));
            }
        }

        static float StiltWidth(BuildTier tier)
        {
            switch (tier)
            {
                case BuildTier.Stone: return 0.42f;
                case BuildTier.Metal: return 0.24f;
                default: return 0.28f;
            }
        }

        static MeshKit StiltKit(BuildTier tier)
        {
            var kit = new MeshKit();
            float width = StiltWidth(tier);
            switch (tier)
            {
                case BuildTier.Stone:
                    kit.Box(new Vector3(0f, -0.5f, 0f), new Vector3(width, 1f, width), Swatch.StoneBlockDark);
                    kit.Box(new Vector3(0f, -0.5f, 0f), new Vector3(width + 0.02f, 0.9f, width - 0.12f), Swatch.StoneBlock);
                    kit.Box(new Vector3(0f, -0.5f, 0f), new Vector3(width - 0.12f, 0.8f, width + 0.02f), Swatch.StoneBlock);
                    break;
                case BuildTier.Metal:
                    kit.Box(new Vector3(0f, -0.5f, 0f), new Vector3(width, 1f, width * 0.35f), Swatch.MetalPlateDark);
                    kit.Box(new Vector3(0f, -0.5f, 0f), new Vector3(width * 0.3f, 0.9f, width), Swatch.MetalPlate);
                    break;
                default:
                    kit.Box(new Vector3(0f, -0.5f, 0f), new Vector3(width, 1f, width), Swatch.WoodDark);
                    kit.Box(new Vector3(0f, -0.5f, 0f), new Vector3(width + 0.015f, 0.9f, width * 0.5f), Swatch.BarkDark);
                    break;
            }
            return kit;
        }

        static MeshKit FoundationKit(BuildTier tier)
        {
            var kit = new MeshKit();
            float half = BuildingSystem.halfCell;
            float depth = BuildingSystem.foundationThickness;
            var random = new System.Random(101 + (int)tier * 17);
            switch (tier)
            {
                case BuildTier.Wood:
                    kit.Box(new Vector3(0f, -depth * 0.5f - 0.02f, 0f), new Vector3(half * 2f - 0.04f, depth - 0.04f, half * 2f - 0.04f), Swatch.PlankDark);
                    DeckBoards(kit, random, 0f, 0.05f);
                    Rim(kit, -0.165f, 0.22f, 0.07f, Swatch.WoodDark);
                    Rim(kit, -0.445f, 0.26f, 0.07f, Swatch.BarkDark);
                    break;
                case BuildTier.Stone:
                    kit.Box(new Vector3(0f, -depth * 0.5f - 0.02f, 0f), new Vector3(half * 2f - 0.04f, depth - 0.04f, half * 2f - 0.04f), Swatch.ConcreteDark);
                    Tiles(kit, random, 0f, 4);
                    for (int side = 0; side < 4; side++) SideBlocks(kit, random, side, -depth, -0.02f);
                    break;
                default:
                    kit.Box(new Vector3(0f, -depth * 0.5f - 0.02f, 0f), new Vector3(half * 2f - 0.04f, depth - 0.04f, half * 2f - 0.04f), Swatch.MetalPlateDark);
                    TopPlates(kit, random, 0f);
                    for (int side = 0; side < 4; side++) SidePlates(kit, random, side, -depth, -0.03f);
                    break;
            }
            return kit;
        }

        static MeshKit FloorKit(BuildTier tier)
        {
            var kit = new MeshKit();
            float half = BuildingSystem.halfCell;
            float depth = BuildingSystem.floorThickness;
            var random = new System.Random(303 + (int)tier * 23);
            switch (tier)
            {
                case BuildTier.Wood:
                    kit.Box(new Vector3(0f, -depth * 0.5f - 0.02f, 0f), new Vector3(half * 2f - 0.04f, depth - 0.04f, half * 2f - 0.04f), Swatch.PlankDark);
                    DeckBoards(kit, random, 0f, 0.045f);
                    Rim(kit, -0.12f, 0.15f, 0.06f, Swatch.WoodDark);
                    for (int i = -1; i <= 1; i++) kit.Box(new Vector3(i * 1f, -depth - 0.06f, 0f), new Vector3(0.12f, 0.12f, half * 2f - 0.1f), Swatch.WoodDark);
                    break;
                case BuildTier.Stone:
                    kit.Box(new Vector3(0f, -depth * 0.5f - 0.02f, 0f), new Vector3(half * 2f - 0.04f, depth - 0.04f, half * 2f - 0.04f), Swatch.ConcreteDark);
                    Tiles(kit, random, 0f, 4);
                    Rim(kit, -0.12f, 0.14f, 0.06f, Swatch.StoneBlockDark);
                    break;
                default:
                    kit.Box(new Vector3(0f, -depth * 0.5f - 0.02f, 0f), new Vector3(half * 2f - 0.04f, depth - 0.04f, half * 2f - 0.04f), Swatch.MetalPlateDark);
                    TopPlates(kit, random, 0f);
                    Rim(kit, -0.11f, 0.12f, 0.05f, Swatch.MetalPlate);
                    for (int i = -1; i <= 1; i += 2)
                    {
                        kit.Box(new Vector3(i * 0.75f, -depth - 0.07f, 0f), new Vector3(0.04f, 0.14f, half * 2f - 0.1f), Swatch.MetalPlateDark);
                        kit.Box(new Vector3(i * 0.75f, -depth - 0.13f, 0f), new Vector3(0.16f, 0.03f, half * 2f - 0.1f), Swatch.MetalPlateDark);
                    }
                    break;
            }
            return kit;
        }

        static void Rim(MeshKit kit, float y, float height, float thickness, Swatch swatch)
        {
            float half = BuildingSystem.halfCell;
            for (int side = 0; side < 4; side++)
            {
                Quaternion rotation = Quaternion.Euler(0f, side * 90f, 0f);
                kit.Box(rotation * new Vector3(0f, y, half - thickness * 0.5f), rotation, new Vector3((side % 2 == 0 ? half : half - thickness) * 2f, height, thickness), swatch);
            }
        }

        static void DeckBoards(MeshKit kit, System.Random random, float top, float thickness)
        {
            const int count = 10;
            float half = BuildingSystem.halfCell;
            float width = half * 2f / count;
            for (int i = 0; i < count; i++)
            {
                float z = -half + width * (i + 0.5f);
                float length = half * 2f - 0.02f - Range(random, 0f, 0.05f);
                float shift = Range(random, -0.006f, 0.006f);
                float lift = Range(random, -0.006f, 0f);
                kit.Box(new Vector3(shift, top - thickness * 0.5f + lift, z), new Vector3(length, thickness, width - 0.028f), Pick(random, Swatch.PlankLight, Swatch.PlankLight, Swatch.WoodLight));
            }
        }

        static void Tiles(MeshKit kit, System.Random random, float top, int count)
        {
            float half = BuildingSystem.halfCell;
            float size = half * 2f / count;
            for (int x = 0; x < count; x++)
            {
                for (int z = 0; z < count; z++)
                {
                    var center = new Vector3(-half + size * (x + 0.5f), top - 0.03f + Range(random, -0.006f, 0f), -half + size * (z + 0.5f));
                    kit.Box(center, new Vector3(size - 0.05f, 0.06f, size - 0.05f), Pick(random, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlockDark, Swatch.RockLight));
                }
            }
        }

        static void TopPlates(MeshKit kit, System.Random random, float top)
        {
            float half = BuildingSystem.halfCell;
            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++)
                {
                    var center = new Vector3(-half * 0.5f + x * half, top - 0.02f, -half * 0.5f + z * half);
                    kit.Box(center, new Vector3(half - 0.04f, 0.04f, half - 0.04f), Pick(random, Swatch.MetalPlate, Swatch.MetalPlate, Swatch.MetalLight));
                    for (int corner = 0; corner < 4; corner++)
                    {
                        var offset = new Vector3((corner % 2 == 0 ? -1f : 1f) * (half * 0.5f - 0.1f), 0.025f, (corner < 2 ? -1f : 1f) * (half * 0.5f - 0.1f));
                        kit.Box(center + offset, new Vector3(0.05f, 0.025f, 0.05f), Swatch.MetalPlateDark);
                    }
                    if (random.NextDouble() < 0.6) kit.Box(center + new Vector3(Range(random, -0.4f, 0.4f), 0.006f, Range(random, -0.4f, 0.4f)), new Vector3(Range(random, 0.2f, 0.5f), 0.04f, Range(random, 0.15f, 0.4f)), Swatch.Rust);
                }
            }
        }

        static void SideBlocks(MeshKit kit, System.Random random, int side, float bottom, float top)
        {
            float half = BuildingSystem.halfCell;
            Quaternion rotation = Quaternion.Euler(0f, side * 90f, 0f);
            const int rows = 2;
            float rowHeight = (top - bottom) / rows;
            for (int row = 0; row < rows; row++)
            {
                float y = bottom + rowHeight * (row + 0.5f);
                float cursor = -half - (row % 2 == 1 ? 0.3f : 0f);
                while (cursor < half - 0.02f)
                {
                    float length = Range(random, 0.5f, 0.9f);
                    float start = Mathf.Max(cursor, -half);
                    float end = Mathf.Min(cursor + length, half);
                    cursor += length;
                    if (end - start < 0.12f) continue;
                    float depth = Range(random, 0.06f, 0.09f);
                    var local = new Vector3((start + end) * 0.5f, y - side % 2 * 0.008f, half - depth * 0.5f);
                    kit.Box(rotation * local, rotation, new Vector3(end - start - 0.045f, rowHeight - 0.045f, depth), Pick(random, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlockDark, Swatch.RockMid));
                }
            }
        }

        static void SidePlates(MeshKit kit, System.Random random, int side, float bottom, float top)
        {
            float half = BuildingSystem.halfCell;
            Quaternion rotation = Quaternion.Euler(0f, side * 90f, 0f);
            float height = top - bottom;
            for (int i = 0; i < 2; i++)
            {
                var center = new Vector3(-half * 0.5f + i * half, bottom + height * 0.5f - side % 2 * 0.008f, half - 0.028f);
                kit.Box(rotation * center, rotation, new Vector3(half - 0.04f, height - 0.04f, 0.04f), Pick(random, Swatch.MetalPlate, Swatch.MetalPlate, Swatch.MetalLight));
                for (int corner = 0; corner < 4; corner++)
                {
                    var offset = new Vector3((corner % 2 == 0 ? -1f : 1f) * (half * 0.5f - 0.09f), (corner < 2 ? -1f : 1f) * (height * 0.5f - 0.08f), 0.018f);
                    kit.Box(rotation * (center + offset), rotation, new Vector3(0.045f, 0.045f, 0.02f), Swatch.MetalPlateDark);
                }
                if (random.NextDouble() < 0.5) kit.Box(rotation * (center + new Vector3(Range(random, -0.4f, 0.4f), Range(random, -0.1f, 0.1f), 0.012f)), rotation, new Vector3(Range(random, 0.2f, 0.45f), Range(random, 0.1f, 0.25f), 0.02f), Swatch.Rust);
            }
        }

        static void WallVisual(Parts parts, Context context, BuildTier tier, PieceKind kind)
        {
            string key = (kind == PieceKind.Doorway ? "batente_" : kind == PieceKind.Window ? "janela_" : "parede_") + TierKey(tier);
            AddPart(parts, parts.visual, "Corpo", CachedMesh(context, key, () => WallKit(tier, kind)), context.lit);
            for (int end = 0; end < 2; end++)
            {
                GameObject post = AddPart(parts, parts.visual, "Pilar" + end, CachedMesh(context, "pilar_" + TierKey(tier), () => PostKit(tier)), context.lit);
                post.transform.localPosition = new Vector3(end == 0 ? -BuildingSystem.halfCell : BuildingSystem.halfCell, 0f, 0f);
                parts.posts.Add(post);
            }
        }

        static MeshKit PostKit(BuildTier tier)
        {
            var kit = new MeshKit();
            float height = postTop - postBottom;
            float middle = (postTop + postBottom) * 0.5f;
            float width = postHalf * 2f;
            switch (tier)
            {
                case BuildTier.Stone:
                    kit.Box(new Vector3(0f, middle, 0f), new Vector3(width - 0.04f, height, width - 0.04f), Swatch.ConcreteDark);
                    const int blocks = 8;
                    float course = height / blocks;
                    for (int i = 0; i < blocks; i++) kit.Box(new Vector3(0f, postBottom + course * (i + 0.5f), 0f), new Vector3(width, course - 0.03f, width), i % 3 == 1 ? Swatch.StoneBlock : Swatch.StoneBlockDark);
                    break;
                case BuildTier.Metal:
                    kit.Box(new Vector3(0f, middle, 0f), new Vector3(width, height, width), Swatch.MetalPlateDark);
                    for (int i = 0; i < 3; i++) kit.Box(new Vector3(0f, postBottom + 0.12f + i * (height - 0.24f) * 0.5f, 0f), new Vector3(width + 0.03f, 0.09f, width + 0.03f), Swatch.MetalPlate);
                    break;
                default:
                    kit.Box(new Vector3(0f, middle, 0f), new Vector3(width, height, width), Swatch.WoodDark);
                    for (int i = 0; i < 2; i++) kit.Box(new Vector3(0f, postBottom + 0.3f + i * (height - 0.6f), 0f), new Vector3(width + 0.03f, 0.1f, width + 0.03f), Swatch.BarkDark);
                    break;
            }
            return kit;
        }

        static MeshKit WallKit(BuildTier tier, PieceKind kind)
        {
            var kit = new MeshKit();
            var random = new System.Random(505 + (int)tier * 31 + (int)kind * 7);
            float length = bodyHalf;
            float bottom = bodyBottom;
            float height = bodyTop - bodyBottom;
            float door = BuildingSystem.doorWidth * 0.5f;
            float window = BuildingSystem.windowWidth * 0.5f;
            switch (kind)
            {
                case PieceKind.Doorway:
                    Panel(kit, random, tier, new Rect(-length, bottom, length - door, height));
                    Panel(kit, random, tier, new Rect(door, bottom, length - door, height));
                    Panel(kit, random, tier, new Rect(-door, BuildingSystem.doorHeight, door * 2f, bodyTop - BuildingSystem.doorHeight));
                    OpeningFrame(kit, tier, new Rect(-door, 0f, door * 2f, BuildingSystem.doorHeight), false);
                    break;
                case PieceKind.Window:
                    Panel(kit, random, tier, new Rect(-length, bottom, length - window, height));
                    Panel(kit, random, tier, new Rect(window, bottom, length - window, height));
                    Panel(kit, random, tier, new Rect(-window, bottom, window * 2f, BuildingSystem.windowBottom - bottom));
                    Panel(kit, random, tier, new Rect(-window, BuildingSystem.windowTop, window * 2f, bodyTop - BuildingSystem.windowTop));
                    OpeningFrame(kit, tier, new Rect(-window, BuildingSystem.windowBottom, window * 2f, BuildingSystem.windowTop - BuildingSystem.windowBottom), true);
                    WindowBars(kit, tier);
                    break;
                default:
                    Panel(kit, random, tier, new Rect(-length, bottom, length * 2f, height));
                    break;
            }
            return kit;
        }

        static void Panel(MeshKit kit, System.Random random, BuildTier tier, Rect region)
        {
            if (region.width <= 0.01f || region.height <= 0.01f) return;
            switch (tier)
            {
                case BuildTier.Stone:
                    StonePanel(kit, random, region);
                    break;
                case BuildTier.Metal:
                    MetalPanel(kit, random, region);
                    break;
                default:
                    WoodPanel(kit, random, region);
                    break;
            }
            float thickness = BuildingSystem.wallThickness;
            Swatch trim = tier == BuildTier.Wood ? Swatch.WoodDark : tier == BuildTier.Stone ? Swatch.StoneBlockDark : Swatch.MetalPlateDark;
            if (region.yMax >= bodyTop - 0.001f) kit.Box(new Vector3(region.center.x, bodyTop - 0.075f, 0f), new Vector3(region.width, 0.15f, thickness + 0.04f), trim);
            if (region.yMin <= bodyBottom + 0.001f) kit.Box(new Vector3(region.center.x, bodyBottom + 0.07f, 0f), new Vector3(region.width, 0.14f, thickness + 0.04f), trim);
        }

        static void WoodPanel(MeshKit kit, System.Random random, Rect region)
        {
            float thickness = BuildingSystem.wallThickness;
            kit.Box(new Vector3(region.center.x, region.center.y, 0f), new Vector3(region.width, region.height - 0.02f, thickness * 0.78f), Swatch.PlankDark);
            int count = Mathf.Max(1, Mathf.RoundToInt(region.width / 0.34f));
            float plank = region.width / count;
            for (int i = 0; i < count; i++)
            {
                float x = region.xMin + plank * (i + 0.5f);
                float bottom = region.yMin + 0.006f;
                float top = region.yMax - Range(random, 0.006f, 0.02f);
                float depth = thickness + Range(random, -0.012f, 0.008f);
                kit.Box(new Vector3(x, (bottom + top) * 0.5f, Range(random, -0.004f, 0.004f)), new Vector3(plank - 0.034f, top - bottom, depth), Pick(random, Swatch.PlankLight, Swatch.PlankLight, Swatch.WoodLight));
            }
            if (region.height < 0.5f) return;
            int battens = region.height > 1.6f ? 2 : 1;
            for (int b = 0; b < battens; b++)
            {
                float y = battens == 1 ? region.center.y : region.yMin + region.height * (b == 0 ? 0.24f : 0.76f);
                for (int face = -1; face <= 1; face += 2) kit.Box(new Vector3(region.center.x, y, face * (thickness * 0.5f + 0.01f)), new Vector3(region.width - 0.04f, 0.15f, 0.036f), Swatch.WoodDark);
            }
        }

        static void StonePanel(MeshKit kit, System.Random random, Rect region)
        {
            float thickness = BuildingSystem.wallThickness;
            kit.Box(new Vector3(region.center.x, region.center.y, 0f), new Vector3(region.width, region.height - 0.02f, thickness * 0.86f), Swatch.Concrete);
            int rows = Mathf.Max(1, Mathf.RoundToInt(region.height / 0.375f));
            float course = region.height / rows;
            for (int row = 0; row < rows; row++)
            {
                float y = region.yMin + course * (row + 0.5f);
                float cursor = region.xMin - (row % 2 == 1 ? Range(random, 0.25f, 0.4f) : Range(random, 0f, 0.1f));
                while (cursor < region.xMax - 0.02f)
                {
                    float length = Range(random, 0.5f, 0.9f);
                    float start = Mathf.Max(cursor, region.xMin);
                    float end = Mathf.Min(cursor + length, region.xMax);
                    cursor += length;
                    if (end - start < 0.1f) continue;
                    float depth = thickness + Range(random, -0.01f, 0.024f);
                    kit.Box(new Vector3((start + end) * 0.5f, y, 0f), new Vector3(end - start - 0.045f, course - 0.045f, depth), Pick(random, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlockDark, Swatch.RockLight));
                }
            }
        }

        static void MetalPanel(MeshKit kit, System.Random random, Rect region)
        {
            float thickness = BuildingSystem.wallThickness;
            kit.Box(new Vector3(region.center.x, region.center.y, 0f), new Vector3(region.width, region.height - 0.02f, thickness * 0.8f), Swatch.MetalPlateDark);
            int columns = Mathf.Max(1, Mathf.RoundToInt(region.width / 1.65f));
            int rows = Mathf.Max(1, Mathf.RoundToInt(region.height / 1.5f));
            float cellWidth = region.width / columns;
            float cellHeight = region.height / rows;
            for (int c = 0; c < columns; c++)
            {
                for (int r = 0; r < rows; r++)
                {
                    var center = new Vector3(region.xMin + cellWidth * (c + 0.5f), region.yMin + cellHeight * (r + 0.5f), 0f);
                    kit.Box(center, new Vector3(cellWidth - 0.05f, cellHeight - 0.05f, thickness), Pick(random, Swatch.MetalPlate, Swatch.MetalPlate, Swatch.MetalPlate, Swatch.MetalLight));
                    if (cellWidth > 0.35f && cellHeight > 0.35f)
                    {
                        for (int corner = 0; corner < 4; corner++)
                        {
                            float dx = (corner % 2 == 0 ? -1f : 1f) * (cellWidth * 0.5f - 0.09f);
                            float dy = (corner < 2 ? -1f : 1f) * (cellHeight * 0.5f - 0.09f);
                            for (int face = -1; face <= 1; face += 2) kit.Box(center + new Vector3(dx, dy, face * (thickness * 0.5f + 0.008f)), new Vector3(0.045f, 0.045f, 0.018f), Swatch.MetalPlateDark);
                        }
                    }
                    if (random.NextDouble() < 0.45)
                    {
                        float face = random.NextDouble() < 0.5 ? -1f : 1f;
                        var patch = new Vector3(Range(random, -cellWidth * 0.3f, cellWidth * 0.3f), Range(random, -cellHeight * 0.3f, cellHeight * 0.3f), face * (thickness * 0.5f + 0.002f));
                        kit.Box(center + patch, new Vector3(Range(random, 0.15f, Mathf.Min(0.5f, cellWidth * 0.6f)), Range(random, 0.1f, Mathf.Min(0.35f, cellHeight * 0.5f)), 0.006f), Swatch.Rust);
                    }
                }
            }
            if (region.height > 1.5f)
            {
                for (int face = -1; face <= 1; face += 2) kit.Box(new Vector3(region.center.x, region.yMin + region.height * 0.5f, face * (thickness * 0.5f + 0.012f)), new Vector3(region.width - 0.06f, 0.1f, 0.034f), Swatch.MetalPlateDark);
            }
        }

        static void OpeningFrame(MeshKit kit, BuildTier tier, Rect opening, bool sill)
        {
            float thickness = BuildingSystem.wallThickness + 0.05f;
            Swatch trim = tier == BuildTier.Wood ? Swatch.WoodDark : tier == BuildTier.Stone ? Swatch.StoneBlockDark : Swatch.MetalPlateDark;
            float bottom = sill ? opening.yMin : bodyBottom + 0.01f;
            float jambTop = opening.yMax - frameInset;
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(opening.center.x + side * (opening.width * 0.5f + 0.034f), (bottom + jambTop) * 0.5f, 0f), new Vector3(0.068f + frameInset * 2f, jambTop - bottom, thickness), trim);
            kit.Box(new Vector3(opening.center.x, jambTop + 0.056f, 0f), new Vector3(opening.width + 0.16f, 0.112f, thickness + 0.012f), trim);
            if (sill) kit.Box(new Vector3(opening.center.x, opening.yMin - 0.024f, 0f), new Vector3(opening.width + 0.24f, 0.072f, thickness + 0.1f), trim);
            else kit.Box(new Vector3(opening.center.x, 0f, 0f), new Vector3(opening.width, 0.03f, thickness - 0.04f), trim);
        }

        static void WindowBars(MeshKit kit, BuildTier tier)
        {
            float bottom = BuildingSystem.windowBottom;
            float top = BuildingSystem.windowTop;
            float height = top - bottom;
            float middle = (top + bottom) * 0.5f;
            float half = BuildingSystem.windowWidth * 0.5f;
            switch (tier)
            {
                case BuildTier.Wood:
                    kit.Box(new Vector3(0f, middle, 0f), new Vector3(0.06f, height, 0.06f), Swatch.WoodDark);
                    kit.Box(new Vector3(0f, middle, 0f), new Vector3(half * 2f, 0.06f, 0.075f), Swatch.WoodDark);
                    break;
                case BuildTier.Stone:
                    for (int i = -1; i <= 1; i += 2) kit.Box(new Vector3(i * half * 0.34f, middle, 0f), new Vector3(0.035f, height, 0.035f), Swatch.MetalDark);
                    break;
                default:
                    for (int i = -1; i <= 1; i++) kit.Box(new Vector3(i * half * 0.5f, middle, 0f), new Vector3(0.04f, height, 0.04f), Swatch.MetalDark);
                    kit.Box(new Vector3(0f, middle, 0f), new Vector3(half * 2f, 0.04f, 0.052f), Swatch.MetalDark);
                    break;
            }
        }

        static void WallColliders(GameObject root, PieceKind kind)
        {
            float length = BuildingSystem.wallHalfLength;
            switch (kind)
            {
                case PieceKind.Doorway:
                    SideColliders(root, BuildingSystem.doorWidth * 0.5f);
                    WallBox(root, 0f, BuildingSystem.doorWidth, BuildingSystem.doorHeight, colliderTop);
                    break;
                case PieceKind.Window:
                    SideColliders(root, BuildingSystem.windowWidth * 0.5f);
                    WallBox(root, 0f, BuildingSystem.windowWidth, colliderBottom, BuildingSystem.windowBottom);
                    WallBox(root, 0f, BuildingSystem.windowWidth, BuildingSystem.windowTop, colliderTop);
                    break;
                default:
                    WallBox(root, 0f, length * 2f, colliderBottom, colliderTop);
                    break;
            }
        }

        static void SideColliders(GameObject root, float opening)
        {
            float length = BuildingSystem.wallHalfLength;
            float width = length - opening;
            for (int side = -1; side <= 1; side += 2) WallBox(root, side * (opening + width * 0.5f), width, colliderBottom, colliderTop);
        }

        static void WallBox(GameObject root, float x, float width, float bottom, float top) => AddBox(root, new Vector3(x, (bottom + top) * 0.5f, 0f), new Vector3(width, top - bottom, BuildingSystem.wallThickness));

        static float StairStepRise() => BuildingSystem.storeyHeight / (stairSteps * 2f);

        static float StairStepRun() => stairRun / stairSteps;

        static MeshKit StairsKit(BuildTier tier)
        {
            var kit = new MeshKit();
            var random = new System.Random(707 + (int)tier * 11);
            float rise = StairStepRise();
            float run = StairStepRun();
            float landing = BuildingSystem.storeyHeight * 0.5f;
            float landingStart = -stairInset + stairRun;
            float slope = Mathf.Atan2(landing, stairRun) * Mathf.Rad2Deg;
            float slopeLength = Mathf.Sqrt(landing * landing + stairRun * stairRun);
            for (int flight = 0; flight < 2; flight++)
            {
                float x = flight == 0 ? 0.7f : -0.7f;
                for (int i = 0; i < stairSteps; i++)
                {
                    float top = flight == 0 ? (i + 1) * rise : landing + (i + 1) * rise;
                    float z = flight == 0 ? -stairInset + run * (i + 0.5f) : landingStart - run * (i + 0.5f);
                    switch (tier)
                    {
                        case BuildTier.Stone:
                            float bottom = flight == 0 ? 0f : top - 0.42f;
                            kit.Box(new Vector3(x, (top + bottom) * 0.5f, z), new Vector3(1.3f, top - bottom, run), Pick(random, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlockDark));
                            break;
                        case BuildTier.Metal:
                            kit.Box(new Vector3(x, top - 0.025f, z), new Vector3(1.24f, 0.05f, run + 0.03f), Pick(random, Swatch.MetalPlate, Swatch.MetalLight));
                            kit.Box(new Vector3(x, top, z - run * 0.25f), new Vector3(1.1f, 0.014f, 0.03f), Swatch.MetalPlateDark);
                            break;
                        default:
                            kit.Box(new Vector3(x, top - 0.03f, z), new Vector3(1.26f, 0.06f, run + 0.035f), Pick(random, Swatch.PlankLight, Swatch.PlankLight, Swatch.WoodLight));
                            break;
                    }
                }
                Quaternion tilt = flight == 0 ? Quaternion.Euler(-slope, 0f, 0f) : Quaternion.Euler(-slope, 180f, 0f);
                float middle = flight == 0 ? landing * 0.5f : landing * 1.5f;
                Swatch stringer = tier == BuildTier.Wood ? Swatch.WoodDark : tier == BuildTier.Stone ? Swatch.StoneBlockDark : Swatch.MetalPlateDark;
                float stringerHeight = tier == BuildTier.Stone ? 0.3f : 0.22f;
                float stringerOffset = tier == BuildTier.Wood ? 0.6f : tier == BuildTier.Stone ? 0.58f : 0.59f;
                for (int side = -1; side <= 1; side += 2)
                {
                    var center = new Vector3(x + side * stringerOffset, middle - 0.16f, -stairInset + stairRun * 0.5f);
                    kit.Box(center, tilt, new Vector3(0.08f, stringerHeight, slopeLength + 0.08f), stringer);
                }
                if (tier == BuildTier.Metal)
                {
                    float outer = flight == 0 ? 1.315f : -1.315f;
                    var rail = new Vector3(outer, middle + 0.9f, -stairInset + stairRun * 0.5f);
                    kit.Box(rail, tilt, new Vector3(0.044f, 0.05f, slopeLength), Swatch.MetalDark);
                    for (int post = 0; post < 3; post++)
                    {
                        float t = post / 2f;
                        float z = flight == 0 ? -stairInset + 0.1f + t * (stairRun - 0.2f) : landingStart - 0.1f - t * (stairRun - 0.2f);
                        float y = (flight == 0 ? 0f : landing) + landing * (0.06f + t * 0.88f);
                        kit.Box(new Vector3(outer, y + 0.45f, z), new Vector3(0.04f, 0.9f, 0.04f), Swatch.MetalDark);
                    }
                }
            }
            float depth = stairInset - landingStart;
            float landingCenter = (landingStart + stairInset) * 0.5f;
            switch (tier)
            {
                case BuildTier.Stone:
                    kit.Box(new Vector3(0f, landing * 0.5f, landingCenter), new Vector3(stairInset * 2f, landing, depth), Swatch.StoneBlockDark);
                    for (int i = 0; i < 3; i++) kit.Box(new Vector3(-stairInset + stairInset * 2f / 3f * (i + 0.5f), landing - 0.025f, landingCenter), new Vector3(stairInset * 2f / 3f - 0.05f, 0.06f, depth - 0.05f), Pick(random, Swatch.StoneBlock, Swatch.RockLight));
                    kit.Box(new Vector3(-0.7f, landing * 0.5f - 0.02f, -stairInset + stairRun * 0.5f + 0.01f), new Vector3(1.27f, landing - 0.04f, stairRun), Swatch.StoneBlockDark);
                    break;
                case BuildTier.Metal:
                    kit.Box(new Vector3(0f, landing - 0.03f, landingCenter), new Vector3(stairInset * 2f, 0.06f, depth), Swatch.MetalPlate);
                    kit.Box(new Vector3(0f, landing - 0.1f, landingCenter), new Vector3(stairInset * 2f - 0.02f, 0.1f, 0.06f), Swatch.MetalPlateDark);
                    StairPosts(kit, Swatch.MetalDark, 0.08f);
                    break;
                default:
                    for (int i = 0; i < 4; i++) kit.Box(new Vector3(0f, landing - 0.03f, landingStart + depth / 4f * (i + 0.5f)), new Vector3(stairInset * 2f - Range(random, 0f, 0.04f), 0.06f, depth / 4f - 0.025f), Pick(random, Swatch.PlankLight, Swatch.WoodLight));
                    kit.Box(new Vector3(0f, landing - 0.12f, landingCenter), new Vector3(stairInset * 2f - 0.02f, 0.12f, depth - 0.1f), Swatch.WoodDark);
                    StairPosts(kit, Swatch.WoodDark, 0.12f);
                    break;
            }
            return kit;
        }

        static void StairPosts(MeshKit kit, Swatch swatch, float width)
        {
            float landing = BuildingSystem.storeyHeight * 0.5f;
            float top = BuildingSystem.storeyHeight;
            float landingStart = -stairInset + stairRun;
            for (int side = -1; side <= 1; side += 2)
            {
                kit.Box(new Vector3(side * (stairInset - width * 0.5f), landing * 0.5f - 0.02f, stairInset - width * 0.5f), new Vector3(width, landing - 0.04f, width), swatch);
                kit.Box(new Vector3(side * (stairInset - width * 0.5f), landing * 0.5f - 0.02f, landingStart + width * 0.5f), new Vector3(width, landing - 0.04f, width), swatch);
            }
            kit.Box(new Vector3(-stairInset + width * 0.5f, (top - 0.1f) * 0.5f, -stairInset + width * 0.5f), new Vector3(width, top - 0.1f, width), swatch);
            kit.Box(new Vector3(-0.08f, (top - 0.1f) * 0.5f, -stairInset + width * 0.5f), new Vector3(width, top - 0.1f, width), swatch);
        }

        static void StairColliders(GameObject root, BuildTier tier)
        {
            float landing = BuildingSystem.storeyHeight * 0.5f;
            float rise = StairStepRise();
            float slope = Mathf.Atan2(landing, stairRun) * Mathf.Rad2Deg;
            float slopeLength = Mathf.Sqrt(landing * landing + stairRun * stairRun);
            float center = -stairInset + stairRun * 0.5f;
            var rampA = BuildKit.NewObject("RampaA", root.transform, Layers.structure);
            rampA.transform.localPosition = new Vector3(0.7f, landing * 0.5f + rise * 0.5f, center);
            rampA.transform.localRotation = Quaternion.Euler(-slope, 0f, 0f);
            AddBox(rampA, new Vector3(0f, -0.06f, 0f), new Vector3(1.3f, 0.12f, slopeLength + 0.05f));
            var rampB = BuildKit.NewObject("RampaB", root.transform, Layers.structure);
            rampB.transform.localPosition = new Vector3(-0.7f, landing * 1.5f + rise * 0.5f, center);
            rampB.transform.localRotation = Quaternion.Euler(-slope, 180f, 0f);
            AddBox(rampB, new Vector3(0f, -0.06f, 0f), new Vector3(1.3f, 0.12f, slopeLength + 0.05f));
            float landingStart = -stairInset + stairRun;
            float depth = stairInset - landingStart;
            bool solid = tier == BuildTier.Stone;
            float landingHeight = solid ? landing : 0.2f;
            AddBox(root, new Vector3(0f, landing - landingHeight * 0.5f, (landingStart + stairInset) * 0.5f), new Vector3(stairInset * 2f, landingHeight, depth));
            if (solid) AddBox(root, new Vector3(-0.7f, landing * 0.5f, center), new Vector3(1.3f, landing, stairRun));
        }

        static void DoorVisual(Parts parts, Context context, BuildTier tier)
        {
            GameObject hinge = BuildKit.NewObject("Dobradica", parts.visual, parts.ghost ? ghostLayer : Layers.structure);
            hinge.transform.localPosition = new Vector3(-BuildingSystem.doorWidth * 0.5f, 0f, 0f);
            parts.hinge = hinge.transform;
            string key = "porta_" + TierKey(tier);
            AddPart(parts, hinge.transform, "Folha", CachedMesh(context, key, () => DoorKit(tier)), context.lit);
        }

        static MeshKit DoorKit(BuildTier tier)
        {
            var kit = new MeshKit();
            var random = new System.Random(909 + (int)tier);
            float width = BuildingSystem.doorWidth - 0.04f;
            float height = BuildingSystem.doorHeight - 0.04f;
            float x0 = 0.02f;
            var middle = new Vector3(x0 + width * 0.5f, 0.02f + height * 0.5f, 0f);
            if (tier == BuildTier.Stone)
            {
                StoneDoorKit(kit, random, x0, width, height);
                return kit;
            }
            if (tier == BuildTier.Metal)
            {
                kit.Box(middle, new Vector3(width, height, 0.07f), Swatch.MetalPlate);
                for (int face = -1; face <= 1; face += 2)
                {
                    float z = face * 0.042f;
                    kit.Box(new Vector3(middle.x, 0.06f, z), new Vector3(width, 0.08f, 0.016f), Swatch.MetalPlateDark);
                    kit.Box(new Vector3(middle.x, height - 0.02f, z), new Vector3(width, 0.08f, 0.016f), Swatch.MetalPlateDark);
                    kit.Box(new Vector3(x0 + 0.04f, middle.y, z), new Vector3(0.08f, height, 0.016f), Swatch.MetalPlateDark);
                    kit.Box(new Vector3(x0 + width - 0.04f, middle.y, z), new Vector3(0.08f, height, 0.016f), Swatch.MetalPlateDark);
                    kit.Box(new Vector3(middle.x, 0.75f, z), new Vector3(width - 0.1f, 0.09f, 0.016f), Swatch.MetalPlateDark);
                    kit.Box(new Vector3(middle.x, 1.45f, z), new Vector3(width - 0.1f, 0.09f, 0.016f), Swatch.MetalPlateDark);
                    for (int i = 0; i < 4; i++)
                    {
                        float rx = i % 2 == 0 ? x0 + 0.1f : x0 + width - 0.1f;
                        float ry = i < 2 ? 0.12f : height - 0.08f;
                        kit.Box(new Vector3(rx, ry, face * 0.052f), new Vector3(0.04f, 0.04f, 0.012f), Swatch.MetalDark);
                    }
                    kit.Box(new Vector3(x0 + width - 0.14f, 1.05f, face * 0.065f), new Vector3(0.05f, 0.2f, 0.05f), Swatch.MetalDark);
                    kit.Box(new Vector3(middle.x + Range(random, -0.3f, 0.3f), Range(random, 0.3f, 1.9f), face * 0.037f), new Vector3(Range(random, 0.15f, 0.35f), Range(random, 0.1f, 0.25f), 0.004f), Swatch.Rust);
                }
                kit.Box(new Vector3(middle.x, 1.66f, 0f), new Vector3(0.38f, 0.06f, 0.075f), Swatch.Black);
                return kit;
            }
            kit.Box(middle, new Vector3(width - 0.02f, height - 0.02f, 0.05f), Swatch.PlankDark);
            const int planks = 4;
            float plank = width / planks;
            for (int i = 0; i < planks; i++)
            {
                float top = 0.02f + height - Range(random, 0f, 0.02f);
                kit.Box(new Vector3(x0 + plank * (i + 0.5f), (0.02f + top) * 0.5f, 0f), new Vector3(plank - 0.026f, top - 0.02f, 0.07f), Pick(random, Swatch.PlankLight, Swatch.WoodLight));
            }
            for (int face = -1; face <= 1; face += 2)
            {
                kit.Box(new Vector3(middle.x, 0.45f, face * 0.055f), new Vector3(width - 0.06f, 0.14f, 0.04f), Swatch.WoodDark);
                kit.Box(new Vector3(middle.x, 1.75f, face * 0.055f), new Vector3(width - 0.06f, 0.14f, 0.04f), Swatch.WoodDark);
                kit.Box(new Vector3(x0 + width - 0.14f, 1.05f, face * 0.07f), new Vector3(0.05f, 0.17f, 0.05f), Swatch.MetalDark);
            }
            float braceAngle = Mathf.Atan2(1.2f, width - 0.2f) * Mathf.Rad2Deg;
            float braceLength = Mathf.Sqrt(1.2f * 1.2f + (width - 0.2f) * (width - 0.2f));
            kit.Box(new Vector3(middle.x, 1.1f, -0.055f), Quaternion.Euler(0f, 0f, braceAngle), new Vector3(braceLength, 0.12f, 0.035f), Swatch.WoodDark);
            kit.Box(new Vector3(0.24f, 0.45f, 0.08f), new Vector3(0.42f, 0.05f, 0.012f), Swatch.MetalDark);
            kit.Box(new Vector3(0.24f, 1.75f, 0.08f), new Vector3(0.42f, 0.05f, 0.012f), Swatch.MetalDark);
            return kit;
        }

        static void StoneDoorKit(MeshKit kit, System.Random random, float x0, float width, float height)
        {
            float center = x0 + width * 0.5f;
            kit.Box(new Vector3(center, 0.02f + height * 0.5f, 0f), new Vector3(width, height, 0.07f), Swatch.ConcreteDark);
            const int rows = 6;
            float course = height / rows;
            for (int row = 0; row < rows; row++)
            {
                float split = row % 2 == 0 ? 0.42f : 0.64f;
                float y = 0.02f + course * (row + 0.5f);
                kit.Box(new Vector3(x0 + width * split * 0.5f, y, 0f), new Vector3(width * split - 0.036f, course - 0.036f, 0.092f + Range(random, 0f, 0.01f)), Pick(random, Swatch.StoneBlock, Swatch.RockLight));
                kit.Box(new Vector3(x0 + width * (split + 1f) * 0.5f, y, 0f), new Vector3(width * (1f - split) - 0.036f, course - 0.036f, 0.092f + Range(random, 0f, 0.01f)), Pick(random, Swatch.StoneBlock, Swatch.StoneBlockDark));
            }
            for (int face = -1; face <= 1; face += 2)
            {
                kit.Box(new Vector3(center, 0.38f, face * 0.055f), new Vector3(width - 0.04f, 0.1f, 0.024f), Swatch.MetalPlateDark);
                kit.Box(new Vector3(center, 1.83f, face * 0.055f), new Vector3(width - 0.04f, 0.1f, 0.024f), Swatch.MetalPlateDark);
                kit.Box(new Vector3(x0 + width - 0.14f, 1.02f, face * 0.075f), new Vector3(0.06f, 0.2f, 0.06f), Swatch.MetalDark);
            }
        }

        static void CrateKit(MeshKit kit, bool metal)
        {
            var random = new System.Random(metal ? 1212 : 1111);
            if (metal)
            {
                var size = new Vector3(1.4f, 0.9f, 0.8f);
                kit.Box(new Vector3(0f, size.y * 0.5f, 0f), size - new Vector3(0.04f, 0.04f, 0.04f), Swatch.MetalPlateDark);
                kit.Box(new Vector3(0f, 0.36f, 0f), new Vector3(size.x - 0.1f, 0.62f, size.z), Swatch.MetalPlate);
                kit.Box(new Vector3(0f, 0.36f, 0f), new Vector3(size.x, 0.62f, size.z - 0.1f), Swatch.MetalPlate);
                kit.Box(new Vector3(0f, 0.8f, 0f), new Vector3(size.x - 0.02f, 0.16f, size.z - 0.02f), Swatch.MetalLight);
                kit.Box(new Vector3(0f, 0.705f, 0f), new Vector3(size.x + 0.01f, 0.03f, size.z + 0.01f), Swatch.MetalPlateDark);
                kit.Box(new Vector3(0f, 0.12f, size.z * 0.5f + 0.003f), new Vector3(size.x - 0.12f, 0.1f, 0.01f), Swatch.Hazard);
                for (int i = 0; i < 5; i++) kit.Box(new Vector3(-0.5f + i * 0.25f, 0.12f, size.z * 0.5f + 0.007f), Quaternion.Euler(0f, 0f, 40f), new Vector3(0.05f, 0.13f, 0.008f), Swatch.Black);
                kit.Box(new Vector3(0f, 0.6f, size.z * 0.5f + 0.02f), new Vector3(0.14f, 0.16f, 0.04f), Swatch.Gold);
                kit.Box(new Vector3(0f, 0.68f, size.z * 0.5f + 0.02f), new Vector3(0.08f, 0.06f, 0.02f), Swatch.MetalDark);
                for (int side = -1; side <= 1; side += 2)
                {
                    kit.Box(new Vector3(side * (size.x * 0.5f + 0.03f), 0.55f, 0f), new Vector3(0.04f, 0.05f, 0.36f), Swatch.MetalDark);
                    for (int corner = 0; corner < 2; corner++) kit.Box(new Vector3(side * (size.x * 0.5f - 0.08f), corner == 0 ? 0.1f : 0.62f, size.z * 0.5f + 0.006f), new Vector3(0.04f, 0.04f, 0.012f), Swatch.MetalDark);
                    kit.Box(new Vector3(side * Range(random, 0.2f, 0.5f), Range(random, 0.25f, 0.55f), -size.z * 0.5f - 0.003f), new Vector3(Range(random, 0.15f, 0.3f), Range(random, 0.08f, 0.2f), 0.008f), Swatch.Rust);
                }
                return;
            }
            var crate = new Vector3(1.2f, 0.75f, 0.75f);
            kit.Box(new Vector3(0f, crate.y * 0.5f, 0f), crate - new Vector3(0.05f, 0.05f, 0.05f), Swatch.PlankDark);
            for (int row = 0; row < 3; row++)
            {
                float y = 0.06f + row * 0.215f + 0.1f;
                kit.Box(new Vector3(Range(random, -0.01f, 0.01f), y, 0f), new Vector3(crate.x - 0.08f, 0.19f, crate.z - 0.01f), Pick(random, Swatch.PlankLight, Swatch.WoodLight));
                kit.Box(new Vector3(0f, y, Range(random, -0.01f, 0.01f)), new Vector3(crate.x - 0.01f, 0.19f, crate.z - 0.08f), Pick(random, Swatch.PlankLight, Swatch.WoodLight));
            }
            for (int i = 0; i < 3; i++) kit.Box(new Vector3(-0.38f + i * 0.38f, crate.y - 0.02f, 0f), new Vector3(0.35f, 0.04f, crate.z - 0.06f), Pick(random, Swatch.PlankLight, Swatch.WoodLight));
            const float beam = 0.07f;
            float edgeX = crate.x * 0.5f - beam * 0.5f;
            float edgeZ = crate.z * 0.5f - beam * 0.5f;
            for (int i = 0; i < 4; i++)
            {
                float sx = i % 2 == 0 ? -1f : 1f;
                float sz = i < 2 ? -1f : 1f;
                float y = i < 2 ? beam * 0.5f : crate.y - beam * 0.5f;
                float side = i % 2 == 0 ? -1f : 1f;
                kit.Box(new Vector3(sx * edgeX, crate.y * 0.5f, sz * edgeZ), new Vector3(beam + 0.01f, crate.y, beam + 0.01f), Swatch.WoodDark);
                kit.Box(new Vector3(0f, y, side * edgeZ), new Vector3(crate.x, beam, beam + 0.012f), Swatch.WoodDark);
                kit.Box(new Vector3(side * edgeX, y - 0.002f, 0f), new Vector3(beam + 0.012f, beam, crate.z), Swatch.WoodDark);
                kit.Box(new Vector3(sx * (crate.x * 0.5f - 0.05f), crate.y + 0.005f, sz * (crate.z * 0.5f - 0.05f)), new Vector3(0.12f, 0.02f, 0.12f), Swatch.MetalPlateDark);
            }
            kit.Box(new Vector3(0f, crate.y - 0.12f, crate.z * 0.5f + 0.012f), new Vector3(0.1f, 0.12f, 0.025f), Swatch.MetalDark);
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * (crate.x * 0.5f + 0.02f), 0.48f, 0f), new Vector3(0.03f, 0.05f, 0.28f), Swatch.Leather);
        }

        static void BedKit(MeshKit kit)
        {
            const float width = 1f;
            const float length = 2.1f;
            float half = length * 0.5f;
            for (int i = 0; i < 4; i++)
            {
                float x = (i % 2 == 0 ? -1f : 1f) * (width * 0.5f - 0.05f);
                float z = (i < 2 ? -1f : 1f) * (half - 0.05f);
                kit.Box(new Vector3(x, 0.15f, z), new Vector3(0.09f, 0.3f, 0.09f), Swatch.WoodDark);
            }
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * (width * 0.5f - 0.04f), 0.25f, 0f), new Vector3(0.07f, 0.14f, length - 0.08f), Swatch.WoodDark);
            kit.Box(new Vector3(0f, 0.22f, 0f), new Vector3(width - 0.12f, 0.06f, length - 0.12f), Swatch.PlankDark);
            kit.Box(new Vector3(0f, 0.43f, -half + 0.04f), new Vector3(width, 0.86f, 0.08f), Swatch.PlankDark);
            kit.Box(new Vector3(0f, 0.82f, -half + 0.04f), new Vector3(width + 0.04f, 0.08f, 0.12f), Swatch.WoodDark);
            kit.Box(new Vector3(0f, 0.3f, half - 0.04f), new Vector3(width, 0.6f, 0.08f), Swatch.PlankDark);
            kit.Box(new Vector3(0f, 0.36f, 0.02f), new Vector3(width - 0.1f, 0.2f, length - 0.2f), Swatch.ClothWhite);
            kit.Box(new Vector3(0f, 0.5f, -half + 0.34f), new Vector3(0.62f, 0.12f, 0.36f), Swatch.ClothWhite);
            kit.Box(new Vector3(0f, 0.475f, 0.28f), new Vector3(width - 0.06f, 0.05f, 1.36f), Swatch.ClothBlue);
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * (width * 0.5f - 0.025f), 0.39f, 0.28f), new Vector3(0.02f, 0.18f, 1.36f), Swatch.ClothBlue);
            kit.Box(new Vector3(0f, 0.51f, -0.38f), new Vector3(width - 0.04f, 0.04f, 0.16f), Swatch.ClothWhite);
            kit.Box(new Vector3(0.2f, 0.505f, 0.5f), new Vector3(0.28f, 0.006f, 0.5f), Swatch.ClothNavy);
        }

        static void FlagVisual(Parts parts, Context context)
        {
            AddPart(parts, parts.visual, "Mastro", CachedMesh(context, "bandeira", () => SingleKit(FlagPoleKit)), context.lit);
            Transform parent = parts.visual;
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                Mesh mesh = CachedMesh(context, "bandeira_pano" + i, () => SingleKit(kit => FlagClothKit(kit, index)));
                GameObject strip = AddPart(parts, parent, "Pano" + i, mesh, context.lit);
                strip.transform.localPosition = i == 0 ? new Vector3(0.05f, 3.02f, 0f) : new Vector3(0.44f, 0f, 0f);
                parts.cloth.Add(strip.transform);
                parts.clothRenderers.Add(strip.GetComponent<MeshRenderer>());
                parent = strip.transform;
            }
        }

        static void FlagPoleKit(MeshKit kit)
        {
            Matrix4x4 frame = kit.matrix;
            kit.Prism(new Vector3(0f, 0f, 0f), 0.34f, 0.28f, 0.08f, 7, Swatch.Dirt);
            kit.Blob(new Vector3(0.14f, 0.12f, 0.06f), new Vector3(0.17f, 0.12f, 0.15f), 1, 0.2f, 31, Swatch.RockMid);
            kit.Blob(new Vector3(-0.12f, 0.1f, 0.1f), new Vector3(0.14f, 0.1f, 0.13f), 1, 0.2f, 37, Swatch.RockDark);
            kit.Blob(new Vector3(0.02f, 0.11f, -0.15f), new Vector3(0.15f, 0.11f, 0.14f), 1, 0.2f, 41, Swatch.RockMid);
            kit.Prism(new Vector3(0f, 0.05f, 0f), 0.055f, 0.045f, 3.45f, 6, Swatch.WoodDark);
            kit.Blob(new Vector3(0f, 3.55f, 0f), new Vector3(0.08f, 0.08f, 0.08f), 1, 0f, 3, Swatch.Gold);
            kit.Box(new Vector3(0.06f, 1.25f, 0f), new Vector3(0.05f, 0.12f, 0.05f), Swatch.MetalDark);
            kit.matrix = frame * Matrix4x4.TRS(new Vector3(0.03f, 2.2f, 0f), Quaternion.Euler(0f, 0f, -4f), Vector3.one);
            kit.Box(new Vector3(0f, 0.4f, 0f), new Vector3(0.012f, 0.8f, 0.012f), Swatch.Paper);
            kit.matrix = frame;
        }

        static void FlagClothKit(MeshKit kit, int index)
        {
            const float width = 0.44f;
            const float height = 0.8f;
            float trim = index == 2 ? 0.06f : 0f;
            kit.Box(new Vector3(width * 0.5f - trim * 0.5f, 0f, 0f), new Vector3(width - trim, height - (index == 2 ? 0.06f : 0f), 0.025f), Swatch.White);
            if (index == 1)
            {
                for (int face = -1; face <= 1; face += 2)
                {
                    kit.Box(new Vector3(width * 0.5f, 0.02f, face * 0.014f), new Vector3(0.2f, 0.2f, 0.004f), Swatch.Black);
                    kit.Box(new Vector3(width * 0.5f, 0.02f, face * 0.016f), new Vector3(0.1f, 0.1f, 0.004f), Swatch.White);
                }
            }
            if (index == 2) kit.Box(new Vector3(width - 0.04f, 0.2f, 0f), new Vector3(0.08f, 0.3f, 0.025f), Swatch.White);
        }

        static void FlagItemKit(MeshKit kit)
        {
            Matrix4x4 frame = kit.matrix;
            FlagPoleKit(kit);
            for (int i = 0; i < 3; i++)
            {
                kit.matrix = frame * Matrix4x4.Translate(new Vector3(0.05f + i * 0.44f, 3.02f, 0f));
                FlagClothKit(kit, i);
            }
            kit.matrix = frame;
        }

        static void CampfireVisual(Parts parts, Context context)
        {
            AddPart(parts, parts.visual, "Corpo", CachedMesh(context, "fogueira", () => SingleKit(CampfireKit)), context.lit);
            GameObject flames = AddPart(parts, parts.visual, "Chamas", CachedMesh(context, "fogueira_chamas", () => SingleKit(FlameKit)), context.glow);
            flames.transform.localPosition = new Vector3(0f, 0.1f, 0f);
            flames.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            parts.flames = flames.transform;
        }

        static void CampfireKit(MeshKit kit)
        {
            Matrix4x4 frame = kit.matrix;
            var random = new System.Random(1515);
            kit.Prism(new Vector3(0f, 0f, 0f), 0.48f, 0.44f, 0.03f, 10, Swatch.Smoke);
            kit.Prism(new Vector3(0f, 0.01f, 0f), 0.3f, 0.26f, 0.03f, 8, Swatch.Black);
            const int stones = 9;
            for (int i = 0; i < stones; i++)
            {
                float angle = i * Mathf.PI * 2f / stones + Range(random, -0.1f, 0.1f);
                var position = new Vector3(Mathf.Cos(angle) * 0.55f, 0.08f, Mathf.Sin(angle) * 0.55f);
                kit.Blob(position, new Vector3(Range(random, 0.13f, 0.18f), Range(random, 0.09f, 0.13f), Range(random, 0.12f, 0.16f)), 1, 0.22f, 200 + i, Pick(random, Swatch.RockMid, Swatch.RockDark, Swatch.RockLight));
            }
            for (int i = 0; i < 4; i++)
            {
                float yaw = i * 90f + 20f;
                kit.matrix = frame * Matrix4x4.TRS(Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, 0.02f, -0.34f), Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(52f, 0f, 0f), Vector3.one);
                kit.Prism(Vector3.zero, 0.055f, 0.045f, 0.62f, 6, i % 2 == 0 ? Swatch.BarkDark : Swatch.BarkLight);
            }
            for (int i = 0; i < 3; i++)
            {
                float yaw = i * 120f;
                kit.matrix = frame * Matrix4x4.TRS(Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.16f, 0.05f, 0f), Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(0f, 0f, 90f), Vector3.one);
                kit.Prism(new Vector3(0f, -0.2f, 0f), 0.05f, 0.05f, 0.4f, 6, Swatch.WoodDark);
            }
            kit.matrix = frame;
            for (int i = 0; i < 5; i++) kit.Blob(new Vector3(Range(random, -0.15f, 0.15f), 0.05f, Range(random, -0.15f, 0.15f)), new Vector3(0.05f, 0.03f, 0.05f), 0, 0.2f, 300 + i, Swatch.Ember);
        }

        static void FlameKit(MeshKit kit)
        {
            Matrix4x4 frame = kit.matrix;
            kit.Prism(Vector3.zero, 0.24f, 0f, 0.55f, 6, Swatch.Fire);
            kit.matrix = frame * Matrix4x4.TRS(new Vector3(0.06f, 0f, 0.03f), Quaternion.Euler(0f, 30f, 8f), Vector3.one);
            kit.Prism(Vector3.zero, 0.16f, 0f, 0.72f, 5, Swatch.Ember);
            kit.matrix = frame * Matrix4x4.TRS(new Vector3(-0.07f, 0f, -0.04f), Quaternion.Euler(-6f, 60f, -10f), Vector3.one);
            kit.Prism(Vector3.zero, 0.13f, 0f, 0.5f, 5, Swatch.Fire);
            kit.matrix = frame;
            kit.Prism(new Vector3(0f, 0.02f, 0f), 0.1f, 0f, 0.42f, 5, Swatch.Flash);
        }

        static void CampfireItemKit(MeshKit kit)
        {
            Matrix4x4 frame = kit.matrix;
            CampfireKit(kit);
            kit.matrix = frame * Matrix4x4.Translate(new Vector3(0f, 0.1f, 0f));
            FlameKit(kit);
            kit.matrix = frame;
        }

        static void CampfireComponents(GameObject root, Parts parts, Context context)
        {
            var campfire = root.AddComponent<Campfire>();
            campfire.flames = parts.flames;
            GameObject lightObject = BuildKit.NewObject("Luz", parts.visual, Layers.structure);
            lightObject.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            var fireLight = lightObject.AddComponent<Light>();
            fireLight.type = LightType.Point;
            fireLight.color = new Color(1f, 0.62f, 0.3f, 1f);
            fireLight.range = 15f;
            fireLight.intensity = 7f;
            fireLight.shadows = LightShadows.None;
            campfire.fireLight = fireLight;
            campfire.baseIntensity = 7f;
            campfire.baseRange = 15f;
            GameObject soundObject = BuildKit.NewObject("Som", parts.visual, Layers.structure);
            soundObject.transform.localPosition = new Vector3(0f, 0.3f, 0f);
            var source = soundObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = true;
            source.volume = 0.38f;
            source.spatialBlend = 1f;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1.5f;
            source.maxDistance = 18f;
            source.dopplerLevel = 0f;
            campfire.crackleSource = source;
            GameObject fire = BuildKit.NewObject("Fogo", parts.visual, Layers.structure);
            fire.transform.localPosition = new Vector3(0f, 0.12f, 0f);
            ParticleSystem flames = LoopParticles(fire, context.particle, 16f, 0.75f, 1.1f, 0.3f);
            ParticleSystem.MainModule flameMain = flames.main;
            flameMain.startColor = new ParticleSystem.MinMaxGradient(Palette.ColorOf(Swatch.Flash), Palette.ColorOf(Swatch.Fire));
            ColorFade(flames, Palette.ColorOf(Swatch.Fire), Palette.ColorOf(Swatch.Ember));
            Shrink(flames, 1f);
            GameObject embers = BuildKit.NewObject("Brasas", parts.visual, Layers.structure);
            embers.transform.localPosition = new Vector3(0f, 0.2f, 0f);
            ParticleSystem sparks = LoopParticles(embers, context.particle, 5f, 1.6f, 1.6f, 0.05f);
            ParticleSystem.MainModule sparkMain = sparks.main;
            sparkMain.startColor = new ParticleSystem.MinMaxGradient(Palette.ColorOf(Swatch.Fire), Palette.ColorOf(Swatch.Ember));
            sparkMain.gravityModifier = -0.15f;
            ParticleSystem.ShapeModule sparkShape = sparks.shape;
            sparkShape.angle = 25f;
            Shrink(sparks, 1f);
            GameObject smoke = BuildKit.NewObject("Fumaca", parts.visual, Layers.structure);
            smoke.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            ParticleSystem plume = LoopParticles(smoke, context.particle, 3f, 2.8f, 0.7f, 0.32f);
            ParticleSystem.MainModule plumeMain = plume.main;
            plumeMain.startColor = new ParticleSystem.MinMaxGradient(Palette.ColorOf(Swatch.Smoke), Palette.ColorOf(Swatch.ConcreteDark));
            ParticleSystem.SizeOverLifetimeModule plumeSize = plume.sizeOverLifetime;
            plumeSize.enabled = true;
            plumeSize.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(0.7f, 1.4f), new Keyframe(1f, 0f)));
        }

        static ParticleSystem LoopParticles(GameObject target, Material material, float rate, float lifetime, float speed, float size)
        {
            var system = target.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = true;
            main.loop = true;
            main.duration = 2f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.6f, lifetime);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.5f, speed);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.6f, size);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.maxParticles = 80;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 8f;
            shape.radius = 0.2f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            var renderer = target.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return system;
        }

        static void ColorFade(ParticleSystem system, Color start, Color end)
        {
            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(start, 0.45f), new GradientColorKey(end, 1f) }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(gradient);
        }

        static void Shrink(ParticleSystem system, float hold)
        {
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, hold), new Keyframe(0.6f, hold * 0.85f), new Keyframe(1f, 0f)));
        }

        static void BuildVfx(Context context)
        {
            var shapes = new[] { "parede", "laje", "bloco", "pequeno", "porta" };
            var centers = new[] { new Vector3(0f, 1.5f, 0f), new Vector3(0f, -0.25f, 0f), new Vector3(0f, 1.5f, 0f), new Vector3(0f, 0.4f, 0f), new Vector3(0f, 1.1f, 0f) };
            var sizes = new[] { new Vector3(3f, 3f, 0.4f), new Vector3(3f, 0.5f, 3f), new Vector3(2.6f, 3f, 2.6f), new Vector3(1f, 0.8f, 1f), new Vector3(1.2f, 2.2f, 0.2f) };
            var counts = new[] { 42, 46, 52, 18, 22 };
            foreach (BuildTier tier in tiers)
            {
                for (int i = 0; i < shapes.Length; i++)
                {
                    string key = "destrocos_" + TierKey(tier) + "_" + shapes[i];
                    context.vfx[key] = DebrisPrefab(context, tier, key, centers[i], sizes[i], counts[i]);
                }
            }
            context.vfx["poeira_laje"] = PuffPrefab(context, "poeira_laje", new Vector3(3f, 0.1f, 3f), 22);
            context.vfx["poeira_linha"] = PuffPrefab(context, "poeira_linha", new Vector3(3.1f, 0.1f, 0.5f), 14);
            context.vfx["poeira_pequena"] = PuffPrefab(context, "poeira_pequena", new Vector3(1f, 0.1f, 1f), 9);
            context.vfx["reparo"] = SparkPrefab(context, "reparo", Swatch.Gold, Swatch.White, 12);
            context.vfx["choque"] = SparkPrefab(context, "choque", Swatch.Electric, Swatch.White, 26);
        }

        static void TierColors(BuildTier tier, out Color light, out Color dark)
        {
            switch (tier)
            {
                case BuildTier.Stone:
                    light = Palette.ColorOf(Swatch.StoneBlock);
                    dark = Palette.ColorOf(Swatch.StoneBlockDark);
                    break;
                case BuildTier.Metal:
                    light = Palette.ColorOf(Swatch.MetalPlate);
                    dark = Palette.ColorOf(Swatch.Rust);
                    break;
                default:
                    light = Palette.ColorOf(Swatch.PlankLight);
                    dark = Palette.ColorOf(Swatch.PlankDark);
                    break;
            }
        }

        static GameObject DebrisPrefab(Context context, BuildTier tier, string name, Vector3 center, Vector3 size, int count)
        {
            GameObject root = BuildKit.NewObject(name);
            root.AddComponent<VfxPlayer>().lifetime = 3.4f;
            TierColors(tier, out Color light, out Color dark);
            GameObject chunkObject = BuildKit.NewObject("Pedacos", root.transform);
            ParticleSystem chunks = BuildKit.AddBurstParticles(chunkObject, context.particle, count, 2.8f, 5f, 0.3f);
            ParticleSystem.MainModule main = chunks.main;
            main.startColor = new ParticleSystem.MinMaxGradient(light, dark);
            main.gravityModifier = 1.7f;
            main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.3f);
            main.startRotation3D = true;
            main.startRotationX = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startRotationY = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startRotationZ = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            ParticleSystem.ShapeModule shape = chunks.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.position = center;
            shape.scale = size;
            shape.randomDirectionAmount = 1f;
            ParticleSystem.RotationOverLifetimeModule spin = chunks.rotationOverLifetime;
            spin.enabled = true;
            spin.separateAxes = true;
            spin.x = new ParticleSystem.MinMaxCurve(-7f, 7f);
            spin.y = new ParticleSystem.MinMaxCurve(-7f, 7f);
            spin.z = new ParticleSystem.MinMaxCurve(-7f, 7f);
            ParticleSystem.CollisionModule collision = chunks.collision;
            collision.enabled = true;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision3D;
            collision.collidesWith = Layers.groundMask;
            collision.bounce = 0.3f;
            collision.dampen = 0.35f;
            collision.radiusScale = 0.6f;
            collision.quality = ParticleSystemCollisionQuality.Medium;
            Shrink(chunks, 1f);
            var chunkRenderer = chunkObject.GetComponent<ParticleSystemRenderer>();
            chunkRenderer.renderMode = ParticleSystemRenderMode.Mesh;
            chunkRenderer.mesh = context.chunk;
            GameObject dustObject = BuildKit.NewObject("Poeira", root.transform);
            ParticleSystem dust = BuildKit.AddBurstParticles(dustObject, context.particle, Mathf.Max(6, count / 3), 1.6f, 1.4f, 0.9f);
            ParticleSystem.MainModule dustMain = dust.main;
            dustMain.startColor = new ParticleSystem.MinMaxGradient(Palette.ColorOf(Swatch.Smoke), dark);
            dustMain.gravityModifier = -0.06f;
            ParticleSystem.ShapeModule dustShape = dust.shape;
            dustShape.shapeType = ParticleSystemShapeType.Box;
            dustShape.position = center;
            dustShape.scale = size;
            dustShape.randomDirectionAmount = 1f;
            ParticleSystem.SizeOverLifetimeModule dustSize = dust.sizeOverLifetime;
            dustSize.enabled = true;
            dustSize.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.4f, 1.2f), new Keyframe(1f, 0f)));
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static GameObject PuffPrefab(Context context, string name, Vector3 size, int count)
        {
            GameObject root = BuildKit.NewObject(name);
            root.AddComponent<VfxPlayer>().lifetime = 1.6f;
            ParticleSystem dust = BuildKit.AddBurstParticles(root, context.particle, count, 1f, 1.6f, 0.55f);
            ParticleSystem.MainModule main = dust.main;
            main.startColor = new ParticleSystem.MinMaxGradient(Palette.ColorOf(Swatch.Smoke), Palette.ColorOf(Swatch.Concrete));
            main.gravityModifier = -0.04f;
            ParticleSystem.ShapeModule shape = dust.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.position = new Vector3(0f, 0.08f, 0f);
            shape.scale = size;
            shape.randomDirectionAmount = 0.6f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            ParticleSystem.SizeOverLifetimeModule growth = dust.sizeOverLifetime;
            growth.enabled = true;
            growth.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(0.35f, 1.1f), new Keyframe(1f, 0f)));
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static GameObject SparkPrefab(Context context, string name, Swatch first, Swatch second, int count)
        {
            GameObject root = BuildKit.NewObject(name);
            root.AddComponent<VfxPlayer>().lifetime = 1.2f;
            ParticleSystem sparks = BuildKit.AddBurstParticles(root, context.particle, count, 0.7f, 3f, 0.08f);
            ParticleSystem.MainModule main = sparks.main;
            main.startColor = new ParticleSystem.MinMaxGradient(Palette.ColorOf(first), Palette.ColorOf(second));
            main.gravityModifier = 0.8f;
            ParticleSystem.ShapeModule shape = sparks.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;
            Shrink(sparks, 1f);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static Sprite RenderIcon(GameObject source, Material material, Vector3 euler, string path)
        {
            if (source == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return AssetDatabase.LoadAssetAtPath<Sprite>(path);
            GameObject instance = null;
            GameObject cameraObject = null;
            GameObject keyLight = null;
            GameObject fillLight = null;
            RenderTexture target = null;
            Texture2D texture = null;
            AmbientMode ambientMode = RenderSettings.ambientMode;
            Color ambientLight = RenderSettings.ambientLight;
            RenderTexture previous = RenderTexture.active;
            try
            {
                instance = Object.Instantiate(source);
                instance.transform.SetPositionAndRotation(new Vector3(0f, -4000f, 0f), Quaternion.Euler(euler));
                MeshRenderer[] renderers = instance.GetComponentsInChildren<MeshRenderer>(true);
                if (renderers.Length == 0) return null;
                foreach (MeshRenderer renderer in renderers)
                {
                    renderer.sharedMaterial = renderer.name == "Chamas" ? AssetDatabase.LoadAssetAtPath<Material>(AssetPaths.paletteGlowMaterial) : material;
                    renderer.gameObject.layer = iconLayer;
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                }
                Bounds bounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
                float radius = Mathf.Max(0.1f, bounds.extents.magnitude);
                RenderSettings.ambientMode = AmbientMode.Flat;
                RenderSettings.ambientLight = new Color(0.55f, 0.56f, 0.6f, 1f);
                cameraObject = new GameObject("IconeCamera");
                var camera = cameraObject.AddComponent<Camera>();
                camera.enabled = false;
                camera.orthographic = true;
                camera.orthographicSize = radius * 0.98f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
                camera.cullingMask = 1 << iconLayer;
                camera.nearClipPlane = 0.05f;
                camera.farClipPlane = radius * 6f;
                camera.allowHDR = false;
                camera.allowMSAA = false;
                camera.transform.SetPositionAndRotation(bounds.center - Vector3.forward * radius * 3f, Quaternion.identity);
                UniversalAdditionalCameraData data = camera.GetUniversalAdditionalCameraData();
                data.renderPostProcessing = false;
                data.antialiasing = AntialiasingMode.None;
                data.renderShadows = false;
                keyLight = IconLight("IconeLuz", new Vector3(42f, -32f, 0f), 1.15f);
                fillLight = IconLight("IconePreenchimento", new Vector3(-20f, 150f, 0f), 0.35f);
                target = new RenderTexture(iconSize, iconSize, 24, RenderTextureFormat.ARGB32) { antiAliasing = 1 };
                target.Create();
                camera.targetTexture = target;
                var request = new RenderPipeline.StandardRequest { destination = target };
                if (RenderPipeline.SupportsRenderRequest(camera, request)) RenderPipeline.SubmitRenderRequest(camera, request);
                else camera.Render();
                RenderTexture.active = target;
                texture = new Texture2D(iconSize, iconSize, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0f, 0f, iconSize, iconSize), 0, 0);
                texture.Apply(false, false);
                RenderTexture.active = previous;
                BuildKit.SavePng(texture, path, true, Vector4.zero);
                return AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning("[Builder] Ícone de construção não gerado (" + path + "): " + exception.Message);
                return AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderSettings.ambientMode = ambientMode;
                RenderSettings.ambientLight = ambientLight;
                if (instance != null) Object.DestroyImmediate(instance);
                if (cameraObject != null) Object.DestroyImmediate(cameraObject);
                if (keyLight != null) Object.DestroyImmediate(keyLight);
                if (fillLight != null) Object.DestroyImmediate(fillLight);
                if (target != null)
                {
                    target.Release();
                    Object.DestroyImmediate(target);
                }
                if (texture != null) Object.DestroyImmediate(texture);
            }
        }

        static GameObject IconLight(string name, Vector3 euler, float intensity)
        {
            var lightObject = new GameObject(name);
            lightObject.transform.rotation = Quaternion.Euler(euler);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = intensity;
            light.color = Color.white;
            light.shadows = LightShadows.None;
            light.cullingMask = 1 << iconLayer;
            return lightObject;
        }
    }
}
