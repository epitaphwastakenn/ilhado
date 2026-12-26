using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static class BossBuilderDragao
    {
        const string bossId = "dragao_geodo";
        const string meshFolder = AssetPaths.meshes + "/Bosses/Dragao";
        const string localFolder = AssetPaths.localPrefabs + "/Bosses/Dragao";
        const string netFolder = AssetPaths.netPrefabs + "/Bosses";
        const string materialFolder = AssetPaths.materials + "/Bosses";
        const string effectFolder = AssetPaths.materials + "/Fx";
        const int ribbonSteps = 48;
        const float eyeReach = 0.5f;

        static readonly Vector3 heartRest = new Vector3(0f, 4.85f, 4.35f);
        static readonly Vector3 eyeRest = new Vector3(0.98f, 7.23f, 14.4f);
        static readonly Color pink = new Color(0.96f, 0.42f, 0.82f, 1f);
        static readonly Color violet = new Color(0.55f, 0.34f, 1f, 1f);
        static readonly Color pale = new Color(1f, 0.84f, 0.98f, 1f);
        static readonly Color rock = new Color(0.27f, 0.33f, 0.42f, 1f);
        static readonly Color rockDark = new Color(0.16f, 0.2f, 0.28f, 1f);

        static Material hide;
        static Material glass;
        static Material shard;
        static Material chunk;
        static Material spark;
        static Material dust;
        static Mesh[] cacos;
        static Mesh piece;
        static Mesh clod;
        static BlenderModel model;

        public static void Run()
        {
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(localFolder);
            BuildKit.EnsureFolder(netFolder);
            BuildKit.EnsureFolder(materialFolder);
            model = BossShapes.Load(bossId);
            BuildMaterials();
            cacos = new[] { SaveProp("Caco0"), SaveProp("Caco1"), SaveProp("Caco2") };
            piece = SaveProp("Pedaco");
            clod = BuildKit.Load<Mesh>(AssetPaths.meshes + "/Fogo/Torrao.asset");
            BuildRelic();
            BuildLibrary();
            BuildBoss();
            AssetDatabase.SaveAssets();
            Debug.Log("[Builder] Dragão Geodo pronto.");
        }

        static void BuildMaterials()
        {
            hide = Create("Ilhado/GeodeHide", "DragaoCouro", material => { });
            glass = Create("Ilhado/GeodeGlass", "DragaoVidro", material => { });
            shard = Create("Ilhado/GeodeShard", "DragaoCaco", material => { });
            Texture2D palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            hide.SetTexture("_BaseMap", palette);
            glass.SetTexture("_BaseMap", palette);
            EditorUtility.SetDirty(hide);
            EditorUtility.SetDirty(glass);
            chunk = BuildKit.Load<Material>(BossPuffs.chunkPath);
            spark = Copy("FxEmberHot", "DragaoFaisca", material => material.SetFloat("_Intensity", 3.4f));
            dust = BuildKit.Load<Material>(effectFolder + "/FxDustLit.mat");
        }

        static Material Create(string shaderName, string name, System.Action<Material> tune)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader ausente: " + shaderName);
            var material = new Material(shader) { name = name };
            tune(material);
            return BuildKit.SaveAsset(material, materialFolder + "/" + name + ".mat");
        }

        static Material Copy(string source, string name, System.Action<Material> tune)
        {
            var material = new Material(BuildKit.Load<Material>(effectFolder + "/" + source + ".mat")) { name = name };
            tune(material);
            return BuildKit.SaveAsset(material, materialFolder + "/" + name + ".mat");
        }

        static Swatch SwatchAt(Vector2 uv) => (Swatch)(Mathf.FloorToInt((1f - uv.y) * Palette.rows) * Palette.columns + Mathf.FloorToInt(uv.x * Palette.columns));

        static float KindOf(Swatch swatch, Vector3 rest, bool body)
        {
            switch (swatch)
            {
                case Swatch.GeodePink:
                case Swatch.LumeWhite:
                    if (body && Vector3.Distance(rest, new Vector3(Mathf.Sign(rest.x) * eyeRest.x, eyeRest.y, eyeRest.z)) < eyeReach) return 4f;
                    if (body && Vector3.Distance(rest, heartRest) < 1.12f) return 3f;
                    return 1f;
                case Swatch.GeodePurple:
                case Swatch.LumeViolet:
                case Swatch.VeilBlue:
                case Swatch.BossReserved06:
                    return 1f;
                case Swatch.OldBone:
                case Swatch.AlienPale:
                case Swatch.AlienShellLight:
                    return 2f;
                default:
                    return 0f;
            }
        }

        static Mesh Marked(BlenderPart part, bool body, float heartScale = 0f)
        {
            Mesh mesh = part.ToMesh(part.name);
            var marks = new List<Vector4>(part.points.Length);
            for (int i = 0; i < part.points.Length; i++)
            {
                Vector3 rest = part.points[i] + part.pivot;
                float kind = KindOf(SwatchAt(part.uvs[i]), rest, body);
                if (heartScale > 0f && kind == 1f && SwatchAt(part.uvs[i]) == Swatch.LumeWhite && Vector3.Distance(rest, new Vector3(0f, 0.27f, 0f)) < heartScale) kind = 3f;
                marks.Add(new Vector4(rest.x, rest.y, rest.z, kind));
            }
            mesh.SetUVs(1, marks);
            return mesh;
        }

        static Mesh SaveProp(string name, float heartScale = 0f) => BuildKit.SaveMesh(Marked(model.Part(name), false, heartScale), meshFolder + "/" + name + ".asset");

        static Mesh Skinned(string name, bool panes)
        {
            BlenderPart part = model.Part(name);
            Mesh mesh = Marked(part, true);
            var poses = new Matrix4x4[part.bones.Length];
            for (int i = 0; i < poses.Length; i++) poses[i] = Matrix4x4.Translate(-model.Part(part.bones[i]).pivot);
            mesh.bindposes = poses;
            if (panes) MarkPanes(mesh, part);
            return BuildKit.SaveAsset(mesh, meshFolder + "/" + name + ".asset");
        }

        static void MarkPanes(Mesh mesh, BlenderPart part)
        {
            int count = part.points.Length;
            var owner = new int[count];
            for (int i = 0; i < count; i++) owner[i] = i;
            int Find(int i)
            {
                while (owner[i] != i) i = owner[i] = owner[owner[i]];
                return i;
            }
            var known = new Dictionary<Vector3Int, int>(count);
            for (int i = 0; i < count; i++)
            {
                Vector3Int key = Vector3Int.RoundToInt(part.points[i] * 400f);
                if (known.TryGetValue(key, out int other)) owner[Find(i)] = Find(other);
                else known[key] = i;
            }
            for (int i = 0; i < part.triangles.Length; i += 3)
            {
                owner[Find(part.triangles[i + 1])] = Find(part.triangles[i]);
                owner[Find(part.triangles[i + 2])] = Find(part.triangles[i]);
            }
            var marks = new List<Vector4>(count);
            var panes = new List<Vector4>(count);
            var groups = new float[6];
            for (int i = 0; i < count; i++)
            {
                Vector3 rest = part.points[i];
                float random = Mathf.Repeat(Mathf.Sin(Find(i) * 12.9898f) * 43758.547f, 1f);
                marks.Add(new Vector4(rest.x, rest.y, rest.z, random));
                System.Array.Clear(groups, 0, groups.Length);
                BoneWeight weight = part.weights[i];
                groups[GroupOf(part.bones[weight.boneIndex0])] += weight.weight0;
                groups[GroupOf(part.bones[weight.boneIndex1])] += weight.weight1;
                groups[GroupOf(part.bones[weight.boneIndex2])] += weight.weight2;
                groups[GroupOf(part.bones[weight.boneIndex3])] += weight.weight3;
                float first = 0f;
                float second = 0f;
                for (int k = 0; k < groups.Length; k++)
                {
                    if (groups[k] > first)
                    {
                        second = first;
                        first = groups[k];
                    }
                    else if (groups[k] > second) second = groups[k];
                }
                float away = Vector2.Distance(new Vector2(Mathf.Abs(rest.x), rest.z), new Vector2(8.9f, 2.8f));
                float reach = Vector2.Distance(new Vector2(Mathf.Abs(rest.x), rest.z), new Vector2(1.5f, 2.1f)) / 16.6f;
                panes.Add(new Vector4(4f * first * second * Mathf.SmoothStep(0f, 1f, away / 5f), Mathf.Clamp01(reach), 0f, 0f));
            }
            mesh.SetUVs(1, marks);
            mesh.SetUVs(2, panes);
        }

        static int GroupOf(string bone) => bone.StartsWith("Dedo") ? bone[4] - '0' : bone.StartsWith("Asa") ? 5 : 0;

        static void BuildRelic()
        {
            string id = "reliquia_" + bossId;
            string path = BossBuilder.relicFolder + "/" + id + ".asset";
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.id = id;
            item.name = id;
            item.displayName = "Coração de Geodo";
            item.description = "Arrancado do peito do Dragão Geodo, e ainda bate. Cada acerto seu crava um cristal no alvo; no quinto, todos estouram de uma vez e ferem quem estiver perto. Quem já teve asas também não se machuca ao cair.";
            item.category = ItemCategory.Relic;
            item.rarity = Rarity.Relic;
            item.width = 2;
            item.height = 2;
            item.maxStack = 1;
            item.price = 5000;
            item.mesh = SaveProp("Reliquia", 0.16f);
            item.material = hide;
            item.iconEuler = new Vector3(10f, 160f, 0f);
            item.effects = new[] { new ModEffect(StatId.GeodeBurst, 60f), new ModEffect(StatId.HeadshotDamagePercent, 35f), new ModEffect(StatId.NoFallDamage, 1f) };
            ItemDefinition existing = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (existing != null && item.icon == null) item.icon = existing.icon;
            BuildKit.SaveAsset(item, path);
        }

        static void BuildLibrary()
        {
            var library = ScriptableObject.CreateInstance<GeodeFx>();
            library.name = GeodeFx.resourcePath;
            library.spikes = new GameObject[3];
            for (int i = 0; i < library.spikes.Length; i++)
            {
                GameObject root = BuildKit.NewObject("GeodoCravado" + i);
                BuildKit.AddMesh(root, SaveProp("Cravo" + i), hide, false);
                library.spikes[i] = BuildKit.SavePrefab(root, localFolder + "/" + root.name + ".prefab");
            }
            library.plant = Effect("GeodoCrava", 0.6f, Glow("Faisca", 9, new Vector2(0.2f, 0.45f), new Vector2(1f, 4f), new Vector2(0.04f, 0.1f), pale, pink, spec => spec.radius = 0.08f), Shards("Lasca", 4, new Vector2(0.3f, 0.55f), new Vector2(1.5f, 4f), new Vector2(0.04f, 0.09f), pink, violet, spec =>
            {
                spec.radius = 0.08f;
                spec.gravity = 1.4f;
            }));
            library.burst = Flashing("GeodoEstoura", 1.2f, pink, 9f, 7f, 0.28f, Glow("Clarao", 40, new Vector2(0.25f, 0.55f), new Vector2(5f, 14f), new Vector2(0.08f, 0.22f), pale, pink, spec =>
            {
                spec.radius = 0.25f;
                spec.stretch = true;
                spec.velocityScale = 0.045f;
            }), Shards("Cacos", 24, new Vector2(0.5f, 0.95f), new Vector2(5f, 11f), new Vector2(0.09f, 0.26f), pale, violet, spec =>
            {
                spec.radius = 0.25f;
                spec.gravity = 1.5f;
            }), Mist("Bruma", 6, new Vector2(0.4f, 0.8f), new Vector2(2f, 5f), new Vector2(0.6f, 1.3f), new Color(0.86f, 0.6f, 0.9f), new Color(0.56f, 0.4f, 0.76f), 0.5f, spec => spec.radius = 0.3f));
            BuildKit.SaveAsset(library, BossBuilder.resourcesFolder + "/" + GeodeFx.resourcePath + ".asset");
        }

        static GameObject NewRoot()
        {
            GameObject root = BuildKit.NewObject("DragaoGeodo", null, Layers.boss);
            root.AddComponent<NetworkObject>();
            NetworkTransform sync = root.AddComponent<NetworkTransform>();
            sync.AuthorityMode = NetworkTransform.AuthorityModes.Server;
            sync.SyncPositionX = true;
            sync.SyncPositionY = true;
            sync.SyncPositionZ = true;
            sync.SyncRotAngleX = false;
            sync.SyncRotAngleY = true;
            sync.SyncRotAngleZ = false;
            sync.SyncScaleX = false;
            sync.SyncScaleY = false;
            sync.SyncScaleZ = false;
            sync.InLocalSpace = false;
            sync.Interpolate = true;
            sync.UseHalfFloatPrecision = false;
            sync.UseUnreliableDeltas = true;
            sync.PositionThreshold = 0.01f;
            sync.RotAngleThreshold = 0.3f;
            var body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
            return root;
        }

        static void BuildBoss()
        {
            GameObject root = NewRoot();
            DragaoGeodo dragon = root.AddComponent<DragaoGeodo>();
            DragonRig rigging = root.AddComponent<DragonRig>();
            Transform rig = BuildKit.NewObject("Rig", root.transform, Layers.boss).transform;
            Transform visual = BuildKit.NewObject("Visual", rig, Layers.boss).transform;
            BlenderPart skin = model.Part("Couro");
            var bones = new Transform[DragonRig.boneCount];
            var pivots = new Vector3[DragonRig.boneCount];
            if (skin.bones.Length != bones.Length || skin.bones[DragonRig.head] != "Cabeca" || skin.bones[DragonRig.tail] != "Cauda0" || skin.bones[DragonRig.sideStart] != "BracoE" || skin.bones[DragonRig.SideBone(1, 11)] != "Dedo1aD") throw new System.InvalidOperationException("[Builder] Dragão: a ordem dos ossos do modelo mudou.");
            for (int i = 0; i < bones.Length; i++)
            {
                pivots[i] = model.Part(skin.bones[i]).pivot;
                bones[i] = BuildKit.NewObject(skin.bones[i], visual, Layers.boss).transform;
                bones[i].localPosition = pivots[i];
            }
            rigging.bones = bones;
            rigging.pivots = pivots;
            rigging.frame = visual;
            rigging.mouth = BuildKit.NewObject("Boca", visual, Layers.boss).transform;
            rigging.heart = BuildKit.NewObject("CoracaoVivo", visual, Layers.boss).transform;
            rigging.mouth.localPosition = rigging.mouthPoint;
            rigging.heart.localPosition = rigging.heartPoint;
            dragon.bodyRig = rigging;
            dragon.hide = AddSkin("Couro", visual, Skinned("Couro", false), hide, bones);
            dragon.glass = AddSkin("Vidro", visual, Skinned("Vidro", true), glass, bones);
            Configure(dragon, rig, visual);
            Blocks(dragon, bones, pivots);
            Crystals(dragon);
            Persistent(dragon, rigging, bones, pivots);
            dragon.fx = new[] { FxSlam(), FxErupt(), FxShatter(), FxStep(), FxDeath(), FxGust(), FxBurst(), FxGlass(), Scar(), FxSplinter(), FxDrop() };
            dragon.deathFxIndex = -1;
            dragon.stalactitePrefab = Stalactite();
            dragon.roofDust = RoofDust();
            dragon.heartPrefab = LooseHeart();
            dragon.bloomPrefab = Bloom();
            BuildKit.SetLayerRecursively(root, Layers.boss);
            BuildKit.SavePrefab(root, netFolder + "/DragaoGeodo.prefab");
        }

        static void Configure(DragaoGeodo dragon, Transform rig, Transform visual)
        {
            dragon.bossId = bossId;
            dragon.displayName = "Dragão Geodo";
            dragon.relicItemId = "reliquia_" + bossId;
            dragon.chestTitle = "Baú do Dragão Geodo";
            dragon.rig = rig;
            dragon.visual = visual;
            dragon.baseHealth = 5400f;
            dragon.baseDamage = 30f;
            dragon.moveSpeed = 5.2f;
            dragon.turnSpeed = 78f;
            dragon.radius = 5f;
            dragon.height = 12f;
            dragon.aggroRange = 95f;
            dragon.leashRange = 150f;
            dragon.phaseTwoAt = 0.5f;
            dragon.contactPush = 8f;
            dragon.introDuration = 6f;
            dragon.deathDuration = 8.5f;
            dragon.headCenter = new Vector3(0f, 4.3f, 4.6f);
            dragon.headRadius = 1.65f;
            dragon.marchPace = 0.95f;
            dragon.roarSound = SfxId.DragonRoar;
            dragon.roarPitch = 1f;
            dragon.roarDuration = 1.9f;
            dragon.telegraphSound = SfxId.CrystalHum;
            dragon.telegraphPitch = 1.2f;
            dragon.telegraphColor = new Color(1f, 0.2f, 0.62f, 1f);
        }

        static SkinnedMeshRenderer AddSkin(string name, Transform parent, Mesh mesh, Material material, Transform[] bones)
        {
            var skin = BuildKit.NewObject(name, parent, Layers.boss).AddComponent<SkinnedMeshRenderer>();
            skin.sharedMesh = mesh;
            skin.sharedMaterial = material;
            skin.bones = bones;
            skin.rootBone = parent;
            skin.quality = SkinQuality.Bone4;
            skin.updateWhenOffscreen = false;
            skin.skinnedMotionVectors = false;
            skin.shadowCastingMode = ShadowCastingMode.On;
            skin.receiveShadows = true;
            skin.localBounds = new Bounds(new Vector3(0f, 7f, 0f), new Vector3(42f, 34f, 46f));
            return skin;
        }

        static Collider Box(Transform bone, Vector3 pivot, Vector3 center, Vector3 size)
        {
            var box = bone.gameObject.AddComponent<BoxCollider>();
            box.center = center - pivot;
            box.size = size;
            return box;
        }

        static void Capsule(Transform bone, Vector3 pivot, Vector3 from, Vector3 to, float radius)
        {
            GameObject holder = BuildKit.NewObject("Bloco", bone, Layers.boss);
            holder.transform.localPosition = (from + to) * 0.5f - pivot;
            holder.transform.localRotation = Quaternion.FromToRotation(Vector3.up, to - from);
            var capsule = holder.AddComponent<CapsuleCollider>();
            capsule.direction = 1;
            capsule.radius = radius;
            capsule.height = Vector3.Distance(from, to) + radius * 1.6f;
        }

        static void Blocks(DragaoGeodo dragon, Transform[] bones, Vector3[] pivots)
        {
            GameObject step = BuildKit.NewObject(DragaoGeodo.footprintName, dragon.transform, Layers.boss);
            var print = step.AddComponent<BoxCollider>();
            print.center = new Vector3(0f, 5f, 0f);
            print.size = new Vector3(4.8f, 5f, 9.4f);
            print.enabled = false;
            Box(bones[DragonRig.body], pivots[DragonRig.body], new Vector3(0f, 6f, -0.3f), new Vector3(4f, 3.8f, 2.6f));
            Box(bones[DragonRig.chest], pivots[DragonRig.chest], new Vector3(0f, 5.9f, 2.6f), new Vector3(4.6f, 4.9f, 4.4f));
            Box(bones[DragonRig.hips], pivots[DragonRig.hips], new Vector3(0f, 6f, -3.1f), new Vector3(4.2f, 3.6f, 3.8f));
            Capsule(bones[DragonRig.neck + 1], pivots[DragonRig.neck + 1], new Vector3(0f, 6.9f, 4.4f), new Vector3(0f, 6.9f, 7.4f), 1.25f);
            Capsule(bones[DragonRig.neck + 4], pivots[DragonRig.neck + 4], new Vector3(0f, 6.9f, 8.2f), new Vector3(0f, 6.9f, 11.6f), 1.05f);
            Box(bones[DragonRig.head], pivots[DragonRig.head], new Vector3(0f, 7f, 14.5f), new Vector3(2.7f, 2.3f, 4.4f));
            for (int i = 0; i < DragonRig.tailCount; i += 3)
            {
                float start = pivots[DragonRig.tail + i].z;
                Capsule(bones[DragonRig.tail + i + 1], pivots[DragonRig.tail + i + 1], new Vector3(0f, 6f, start), new Vector3(0f, 6f, start - 3.4f), Mathf.Lerp(1.15f, 0.6f, i / 9f));
            }
            for (int side = 0; side < 2; side++)
            {
                for (int k = 0; k < 2; k++)
                {
                    int upper = DragonRig.SideBone(side, k * 4);
                    Capsule(bones[upper], pivots[upper], pivots[upper], pivots[upper + 1], k == 0 ? 1.05f : 1.25f);
                    Capsule(bones[upper + 1], pivots[upper + 1], pivots[upper + 1], pivots[upper + 2], 0.72f);
                }
            }
            var walls = new List<Collider>();
            for (int side = 0; side < 2; side++)
            {
                float sign = side == 0 ? -1f : 1f;
                int fore = DragonRig.SideBone(side, 9);
                int finger = DragonRig.SideBone(side, 14);
                walls.Add(Box(bones[fore], pivots[fore], new Vector3(sign * 5.4f, 7.8f, -1.6f), new Vector3(6.6f, 0.4f, 8.6f)));
                walls.Add(Box(bones[finger], pivots[finger], new Vector3(sign * 12.6f, 7.8f, -2f), new Vector3(7.4f, 0.4f, 8.4f)));
            }
            foreach (Collider wall in walls) wall.enabled = false;
            dragon.wingBlocks = walls.ToArray();
        }

        static GeodeCrystal Crystal(string name, Mesh mesh, float glow, float halfWidth, float depth, System.Action<GameObject, List<Collider>> shape)
        {
            GameObject root = BuildKit.NewObject(name, null, Layers.boss);
            GameObject body = BuildKit.NewObject("Corpo", root.transform, Layers.boss);
            MeshRenderer renderer = BuildKit.AddMesh(body, mesh, hide);
            var blockers = new List<Collider>();
            shape(root, blockers);
            var crystal = root.AddComponent<GeodeCrystal>();
            crystal.body = body.transform;
            crystal.renderers = new Renderer[] { renderer };
            crystal.blockers = blockers.ToArray();
            crystal.restGlow = glow;
            crystal.halfWidth = halfWidth;
            crystal.depth = depth;
            return crystal;
        }

        static GeodeCrystal Save(GeodeCrystal crystal)
        {
            BuildKit.SetLayerRecursively(crystal.gameObject, Layers.boss);
            return BuildKit.SavePrefab(crystal.gameObject, localFolder + "/" + crystal.name + ".prefab").GetComponent<GeodeCrystal>();
        }

        static void Crystals(DragaoGeodo dragon)
        {
            var walls = new GeodeCrystal[3];
            for (int i = 0; i < walls.Length; i++)
            {
                walls[i] = Save(Crystal("DragaoParede" + i, SaveProp("Parede" + i), 0.85f, 1.7f, 0.7f, (root, blockers) =>
                {
                    var box = root.AddComponent<BoxCollider>();
                    box.center = new Vector3(0f, 1.35f, 0f);
                    box.size = new Vector3(3.3f, 2.7f, 1.15f);
                    blockers.Add(box);
                }));
            }
            dragon.wallPrefabs = walls;
            dragon.sproutPrefab = Save(Crystal("DragaoBroto", SaveProp("Broto"), 0.85f, 1f, 0.5f, (root, blockers) =>
            {
                var capsule = root.AddComponent<CapsuleCollider>();
                capsule.center = new Vector3(0f, 1.05f, 0f);
                capsule.radius = 0.75f;
                capsule.height = 2.3f;
                blockers.Add(capsule);
            }));
            GeodeCrystal spire = Crystal("DragaoObelisco", SaveProp("Obelisco"), 1.05f, 4.4f, 4f, (root, blockers) =>
            {
                var trunk = root.AddComponent<CapsuleCollider>();
                trunk.center = new Vector3(0f, 10f, 0f);
                trunk.radius = 2.5f;
                trunk.height = 21f;
                blockers.Add(trunk);
                var foot = root.AddComponent<CapsuleCollider>();
                foot.center = new Vector3(0f, 1f, 0f);
                foot.radius = 4f;
                foot.height = 9f;
                blockers.Add(foot);
            });
            spire.growTime = 0.75f;
            spire.lamp = Lamp(spire.transform, new Vector3(0f, 8f, 5f), pink, 30f, 0f);
            spire.lampPower = 5f;
            dragon.spirePrefab = Save(spire);
        }

        static Light Lamp(Transform parent, Vector3 position, Color color, float range, float intensity)
        {
            var lamp = BuildKit.NewObject("Luz", parent, Layers.boss).AddComponent<Light>();
            lamp.transform.localPosition = position;
            lamp.type = LightType.Point;
            lamp.color = color;
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.shadows = LightShadows.None;
            return lamp;
        }

        static Material Ribbon(string name, Color heartColor, Color bodyColor, Color aura, System.Action<Material> tune)
        {
            Material material = Create("Ilhado/FxBeam", name, made =>
            {
                made.SetColor("_Heart", heartColor);
                made.SetColor("_Body", bodyColor);
                made.SetColor("_Aura", aura);
                made.SetFloat("_Tail", 0f);
                made.SetFloat("_Curl", 1f);
                tune(made);
            });
            return material;
        }

        static Mesh RibbonMesh()
        {
            var points = new Vector3[(ribbonSteps + 1) * 2];
            var order = new int[ribbonSteps * 6];
            for (int i = 0; i <= ribbonSteps; i++)
            {
                float t = i / (float)ribbonSteps;
                points[i * 2] = new Vector3(t, -1f, 0f);
                points[i * 2 + 1] = new Vector3(t, 1f, 0f);
                if (i == ribbonSteps) break;
                int k = i * 6;
                order[k] = i * 2;
                order[k + 1] = i * 2 + 1;
                order[k + 2] = i * 2 + 2;
                order[k + 3] = i * 2 + 2;
                order[k + 4] = i * 2 + 1;
                order[k + 5] = i * 2 + 3;
            }
            var mesh = new Mesh { vertices = points, normals = new Vector3[points.Length], uv = new Vector2[points.Length], triangles = order };
            return BuildKit.SaveMesh(mesh, meshFolder + "/Fita.asset");
        }

        static void Persistent(DragaoGeodo dragon, DragonRig rigging, Transform[] bones, Vector3[] pivots)
        {
            Transform root = dragon.transform;
            Mesh ribbon = RibbonMesh();
            var ribbons = new List<Renderer>();
            Material core = Ribbon("DragaoSopro", new Color(9.5f, 7.4f, 9.2f), new Color(6.4f, 1.3f, 4.6f), new Color(1.1f, 0.12f, 1.3f), material =>
            {
                material.SetFloat("_Width", 1.55f);
                material.SetFloat("_Mouth", 0.3f);
                material.SetFloat("_Open", 7f);
                material.SetFloat("_Slim", 0.24f);
                material.SetFloat("_Flow", 34f);
            });
            Material swirl = Ribbon("DragaoSoproFio", new Color(6f, 3.6f, 6.6f), new Color(2.6f, 0.9f, 5.4f), new Color(0.5f, 0.1f, 1.4f), material =>
            {
                material.SetFloat("_Width", 0.34f);
                material.SetFloat("_Mouth", 0.35f);
                material.SetFloat("_Open", 6f);
                material.SetFloat("_Slim", 0.3f);
                material.SetFloat("_Swirl", 1.25f);
                material.SetFloat("_Twist", 0.13f);
                material.SetFloat("_Turn", 2.6f);
                material.SetFloat("_Flow", 40f);
            });
            Material other = Ribbon("DragaoSoproFio2", new Color(8f, 5.4f, 6.4f), new Color(5.6f, 1.2f, 3.4f), new Color(1f, 0.1f, 0.7f), material =>
            {
                material.SetFloat("_Width", 0.28f);
                material.SetFloat("_Mouth", 0.35f);
                material.SetFloat("_Open", 6f);
                material.SetFloat("_Slim", 0.3f);
                material.SetFloat("_Swirl", 1.5f);
                material.SetFloat("_Twist", 0.13f);
                material.SetFloat("_Turn", 2.6f);
                material.SetFloat("_Phase", 3.14f);
                material.SetFloat("_Flow", 40f);
            });
            foreach (Material material in new[] { core, swirl, other })
            {
                MeshRenderer renderer = BuildKit.AddMesh(BuildKit.NewObject(material.name, root, Layers.boss), ribbon, material, false);
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                renderer.enabled = false;
                ribbons.Add(renderer);
            }
            dragon.ribbons = ribbons.ToArray();
            dragon.heartLamp = Lamp(rigging.heart, new Vector3(0f, 0.2f, 1.6f), pink, 21f, 4f);
            dragon.mouthLamp = Lamp(rigging.mouth, new Vector3(0f, -0.4f, 1.2f), new Color(1f, 0.55f, 0.9f), 30f, 0f);
            dragon.inhale = FxParticles.Add(rigging.mouth, Glow("Aspira", 0, new Vector2(0.55f, 0.85f), new Vector2(-10f, -7f), new Vector2(0.1f, 0.26f), pale, violet, spec =>
            {
                spec.loop = true;
                spec.rate = 95f;
                spec.world = false;
                spec.shape = ParticleSystemShapeType.Sphere;
                spec.radius = 6.4f;
                spec.thickness = 0.15f;
                spec.stretch = true;
                spec.velocityScale = 0.07f;
                spec.fade = FxParticles.Alpha((0f, 0f), (0.35f, 1f), (0.9f, 1f), (1f, 0f));
            }));
            dragon.exhale = new[]
            {
                FxParticles.Add(root, Shards("SoproCacos", 0, new Vector2(0.4f, 0.62f), new Vector2(34f, 46f), new Vector2(0.14f, 0.42f), pink, violet, spec =>
                {
                    spec.loop = true;
                    spec.rate = 74f;
                    spec.shape = ParticleSystemShapeType.Cone;
                    spec.angle = 5.5f;
                    spec.radius = 0.35f;
                    spec.spin = new Vector2(-620f, 620f);
                })),
                FxParticles.Add(root, Glow("SoproFaiscas", 0, new Vector2(0.35f, 0.6f), new Vector2(32f, 52f), new Vector2(0.12f, 0.34f), pale, pink, spec =>
                {
                    spec.loop = true;
                    spec.rate = 150f;
                    spec.shape = ParticleSystemShapeType.Cone;
                    spec.angle = 7f;
                    spec.radius = 0.4f;
                    spec.stretch = true;
                    spec.velocityScale = 0.05f;
                })),
                FxParticles.Add(root, Mist("SoproNevoa", 0, new Vector2(0.6f, 1f), new Vector2(18f, 30f), new Vector2(1.6f, 3.2f), new Color(0.82f, 0.5f, 0.92f), new Color(0.5f, 0.34f, 0.8f), 0.5f, spec =>
                {
                    spec.loop = true;
                    spec.rate = 26f;
                    spec.shape = ParticleSystemShapeType.Cone;
                    spec.angle = 6f;
                    spec.radius = 0.4f;
                }))
            };
            dragon.breathHit = new[]
            {
                FxParticles.Add(root, Shards("SoproBate", 0, new Vector2(0.5f, 0.9f), new Vector2(6f, 13f), new Vector2(0.16f, 0.46f), pink, violet, spec =>
                {
                    spec.loop = true;
                    spec.rate = 62f;
                    spec.gravity = 1.7f;
                    spec.shape = ParticleSystemShapeType.Cone;
                    spec.angle = 62f;
                    spec.radius = 1.1f;
                    spec.shapeTurn = new Vector3(-90f, 0f, 0f);
                })),
                FxParticles.Add(root, Mist("SoproPoeira", 0, new Vector2(0.9f, 1.5f), new Vector2(3f, 7f), new Vector2(1.8f, 3.4f), new Color(0.7f, 0.52f, 0.84f), new Color(0.42f, 0.4f, 0.6f), 0.7f, spec =>
                {
                    spec.loop = true;
                    spec.rate = 24f;
                    spec.shape = ParticleSystemShapeType.Cone;
                    spec.angle = 70f;
                    spec.radius = 1.2f;
                    spec.shapeTurn = new Vector3(-90f, 0f, 0f);
                }))
            };
            dragon.gustFlow = new[]
            {
                FxParticles.Add(root, Shards("VendavalCacos", 58, new Vector2(0.95f, 1.25f), new Vector2(25f, 35f), new Vector2(0.4f, 1.05f), pink, violet, spec =>
                {
                    spec.duration = 0.3f;
                    spec.shape = ParticleSystemShapeType.Box;
                    spec.shapeScale = new Vector3(15f, 4.5f, 1f);
                    spec.shapePosition = new Vector3(0f, 0.6f, 0f);
                    spec.scatter = 0.14f;
                    spec.spin = new Vector2(-520f, 520f);
                    spec.mesh = cacos[1];
                })),
                FxParticles.Add(root, Glow("VendavalRiscos", 90, new Vector2(0.6f, 0.95f), new Vector2(30f, 44f), new Vector2(0.1f, 0.24f), new Color(0.86f, 0.8f, 1f), pink, spec =>
                {
                    spec.duration = 0.3f;
                    spec.shape = ParticleSystemShapeType.Box;
                    spec.shapeScale = new Vector3(17f, 6f, 1f);
                    spec.shapePosition = new Vector3(0f, 0.6f, 0f);
                    spec.scatter = 0.12f;
                    spec.stretch = true;
                    spec.lengthScale = 2f;
                    spec.velocityScale = 0.12f;
                })),
                FxParticles.Add(root, Mist("VendavalPo", 26, new Vector2(0.9f, 1.4f), new Vector2(18f, 28f), new Vector2(2f, 4.2f), new Color(0.62f, 0.6f, 0.76f), new Color(0.4f, 0.42f, 0.56f), 0.55f, spec =>
                {
                    spec.duration = 0.3f;
                    spec.shape = ParticleSystemShapeType.Box;
                    spec.shapeScale = new Vector3(16f, 1.4f, 1f);
                    spec.shapePosition = new Vector3(0f, -1.4f, 0f);
                    spec.scatter = 0.15f;
                }))
            };
            Spread(dragon.gustFlow, 22f);
            var tips = new ParticleSystem[2];
            for (int side = 0; side < 2; side++)
            {
                int bone = DragonRig.SideBone(side, 13);
                Vector3 tip = side == 0 ? new Vector3(-17.4f, 7.6f, -0.7f) : new Vector3(17.4f, 7.6f, -0.7f);
                tips[side] = FxParticles.Add(bones[bone], Glow("PontaDaAsa", 0, new Vector2(0.7f, 1.3f), Vector2.zero, new Vector2(0.16f, 0.42f), pale, violet, spec =>
                {
                    spec.position = tip - pivots[bone];
                    spec.loop = true;
                    spec.ratePerMeter = 1.7f;
                    spec.radius = 0.5f;
                    spec.limit = 160;
                    spec.gravity = 0.08f;
                }));
            }
            dragon.wingTips = tips;
            dragon.motes = FxParticles.Add(bones[DragonRig.body], Glow("Centelhas", 0, new Vector2(1.6f, 3f), new Vector2(0.1f, 0.5f), new Vector2(0.07f, 0.2f), pale, pink, spec =>
            {
                spec.loop = true;
                spec.play = true;
                spec.rate = 13f;
                spec.shape = ParticleSystemShapeType.Box;
                spec.shapeScale = new Vector3(4f, 3f, 12f);
                spec.rise = new Vector2(0.4f, 1.1f);
                spec.noise = 0.5f;
                spec.fade = FxParticles.Alpha((0f, 0f), (0.2f, 1f), (0.7f, 0.8f), (1f, 0f));
            }));
            dragon.glassRain = FxParticles.Add(bones[DragonRig.body], Shards("ChuvaDeVidro", 64, new Vector2(1.6f, 2.8f), new Vector2(1f, 5f), new Vector2(0.35f, 1f), violet, pink, spec =>
            {
                spec.position = new Vector3(0f, 1.6f, -1f);
                spec.shape = ParticleSystemShapeType.Box;
                spec.shapeScale = new Vector3(27f, 1f, 9f);
                spec.gravity = 1.1f;
                spec.scatter = 1f;
                spec.waves = 2;
                spec.waveGap = 0.35f;
                spec.mesh = cacos[2];
            }));
        }

        static void Spread(ParticleSystem[] systems, float side)
        {
            foreach (ParticleSystem system in systems)
            {
                ParticleSystem.VelocityOverLifetimeModule push = system.velocityOverLifetime;
                push.enabled = true;
                push.space = ParticleSystemSimulationSpace.Local;
                push.x = new ParticleSystem.MinMaxCurve(-side * 0.7f, side * 0.7f);
                push.y = new ParticleSystem.MinMaxCurve(-1.2f, 2.4f);
                push.z = new ParticleSystem.MinMaxCurve(0f, 0f);
            }
        }

        static FxSpec Glow(
            string name,
            int count,
            Vector2 life,
            Vector2 speed,
            Vector2 size,
            Color light,
            Color deep,
            System.Action<FxSpec> tune)
        {
            var spec = new FxSpec
            {
                name = name,
                kind = FxKind.Glow,
                material = spark,
                count = count,
                life = life,
                speed = speed,
                size = size,
                colorA = light,
                colorB = deep,
                layer = Layers.boss,
                fade = FxParticles.Alpha((0f, 1f), (0.55f, 0.85f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.8f), (0.4f, 0.75f), (1f, 0.15f)),
                fudge = -2f
            };
            tune(spec);
            return spec;
        }

        static FxSpec Shards(
            string name,
            int count,
            Vector2 life,
            Vector2 speed,
            Vector2 size,
            Color light,
            Color deep,
            System.Action<FxSpec> tune)
        {
            var spec = new FxSpec
            {
                name = name,
                kind = FxKind.Chunk,
                material = shard,
                mesh = cacos[0],
                count = count,
                life = life,
                speed = speed,
                size = size,
                colorA = light,
                colorB = deep,
                layer = Layers.boss,
                spin = new Vector2(-420f, 420f),
                fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.7f), (1f, 0.25f)),
                grow = FxParticles.Curve((0f, 0.7f), (0.12f, 1f), (0.75f, 0.9f), (1f, 0f))
            };
            tune(spec);
            return spec;
        }

        static FxSpec Rocks(string name, int count, Vector2 life, Vector2 speed, Vector2 size, System.Action<FxSpec> tune)
        {
            var spec = new FxSpec
            {
                name = name,
                kind = FxKind.Chunk,
                material = chunk,
                mesh = clod,
                count = count,
                life = life,
                speed = speed,
                size = size,
                colorA = rock,
                colorB = rockDark,
                layer = Layers.boss,
                gravity = 2.1f,
                collide = true,
                bounce = 0.22f,
                spin = new Vector2(-420f, 420f),
                shape = ParticleSystemShapeType.Cone,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                angle = 58f,
                radius = 1.4f,
                grow = FxParticles.Curve((0f, 0.6f), (0.8f, 0.6f), (1f, 0f))
            };
            tune(spec);
            return spec;
        }

        static FxSpec Mist(
            string name,
            int count,
            Vector2 life,
            Vector2 speed,
            Vector2 size,
            Color light,
            Color deep,
            float strength,
            System.Action<FxSpec> tune)
        {
            var spec = new FxSpec
            {
                name = name,
                kind = FxKind.Volume,
                material = dust,
                count = count,
                life = life,
                speed = speed,
                size = size,
                colorA = light,
                colorB = deep,
                layer = Layers.boss,
                mirror = true,
                turn = new Vector2(0f, 360f),
                spin = new Vector2(-24f, 24f),
                framePower = 0.74f,
                fade = FxParticles.Alpha((0f, 0f), (0.08f, 0.78f * strength), (0.4f, 0.5f * strength), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.6f), (0.22f, 1.4f), (1f, 2.5f)),
                drag = 0.07f,
                dragSpeed = 0.8f,
                fudge = 1.5f
            };
            tune(spec);
            return spec;
        }

        static void Upward(FxSpec spec, float angle, float radius, float gravity)
        {
            spec.shape = ParticleSystemShapeType.Cone;
            spec.shapeTurn = new Vector3(-90f, 0f, 0f);
            spec.angle = angle;
            spec.radius = radius;
            spec.gravity = gravity;
        }

        static void Ring(FxSpec spec, float radius)
        {
            spec.shape = ParticleSystemShapeType.Circle;
            spec.shapeTurn = new Vector3(-90f, 0f, 0f);
            spec.radius = radius;
            spec.thickness = 0f;
        }

        static GameObject Effect(string name, float lifetime, params FxSpec[] parts)
        {
            GameObject root = BuildKit.NewObject(name);
            foreach (FxSpec part in parts)
            {
                part.layer = 0;
                FxParticles.Add(root.transform, part);
            }
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, localFolder + "/" + name + ".prefab");
        }

        static GameObject Flashing(
            string name,
            float lifetime,
            Color color,
            float range,
            float power,
            float seconds,
            params FxSpec[] parts)
        {
            GameObject root = BuildKit.NewObject(name);
            foreach (FxSpec part in parts)
            {
                part.layer = 0;
                FxParticles.Add(root.transform, part);
            }
            Light lamp = Lamp(root.transform, Vector3.up * 1.5f, color, range, power);
            lamp.gameObject.layer = 0;
            lamp.enabled = false;
            var flash = lamp.gameObject.AddComponent<LightFlash>();
            flash.target = lamp;
            flash.lifetime = seconds;
            flash.peakIntensity = power;
            flash.baseRange = range;
            root.AddComponent<VfxPlayer>().lifetime = BossPuffs.Span(root, lifetime);
            return BuildKit.SavePrefab(root, localFolder + "/" + name + ".prefab");
        }

        static GameObject FxSlam() => Effect("DragaoImpacto", 1.8f, Rocks("Pedras", 24, new Vector2(0.8f, 1.5f), new Vector2(5f, 13f), new Vector2(0.35f, 1f), spec => { }), Shards("Cristais", 20, new Vector2(0.7f, 1.2f), new Vector2(6f, 14f), new Vector2(0.14f, 0.42f), pink, violet, spec => Upward(spec, 60f, 1.4f, 2f)), Mist("Poeira", 22, new Vector2(1.1f, 1.9f), new Vector2(6f, 13f), new Vector2(1.4f, 2.8f), new Color(0.56f, 0.58f, 0.68f), new Color(0.36f, 0.38f, 0.48f), 0.8f, spec => Ring(spec, 1.6f)));

        static GameObject FxErupt() => Flashing("DragaoErupcao", 1.5f, pink, 11f, 5f, 0.32f, Shards("Lascas", 26, new Vector2(0.6f, 1.1f), new Vector2(6f, 15f), new Vector2(0.12f, 0.4f), pale, violet, spec => Upward(spec, 34f, 1f, 2.1f)), Glow("Faiscas", 26, new Vector2(0.5f, 1f), new Vector2(4f, 13f), new Vector2(0.1f, 0.26f), pale, pink, spec => Upward(spec, 40f, 1.1f, 0.7f)), Rocks("Terra", 10, new Vector2(0.6f, 1.1f), new Vector2(4f, 9f), new Vector2(0.25f, 0.6f), spec => spec.radius = 1f), Mist("Bruma", 9, new Vector2(0.8f, 1.4f), new Vector2(2f, 5f), new Vector2(1.2f, 2.2f), new Color(0.72f, 0.54f, 0.84f), new Color(0.44f, 0.4f, 0.6f), 0.6f, spec => Upward(spec, 70f, 1.2f, 0f)));

        static GameObject FxShatter() => Effect("DragaoEstilhaca", 1.6f, Shards("Cacos", 30, new Vector2(0.8f, 1.5f), new Vector2(3f, 9f), new Vector2(0.2f, 0.62f), pink, violet, spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 0.8f;
            spec.gravity = 1.9f;
            spec.collide = true;
            spec.bounce = 0.35f;
        }), Glow("Po", 24, new Vector2(0.5f, 1.2f), new Vector2(1f, 6f), new Vector2(0.08f, 0.22f), pale, pink, spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 0.8f;
            spec.gravity = 0.5f;
        }), Mist("Bruma", 6, new Vector2(0.7f, 1.2f), new Vector2(1f, 3f), new Vector2(1f, 2f), new Color(0.78f, 0.6f, 0.9f), new Color(0.5f, 0.42f, 0.7f), 0.5f, spec => spec.radius = 0.7f));

        static GameObject FxStep() => Effect("DragaoPasso", 1f, Mist("Poeira", 8, new Vector2(0.8f, 1.3f), new Vector2(2f, 4.5f), new Vector2(0.9f, 1.7f), new Color(0.54f, 0.56f, 0.66f), new Color(0.36f, 0.38f, 0.48f), 0.6f, spec => Ring(spec, 0.7f)), Rocks("Pedras", 5, new Vector2(0.4f, 0.8f), new Vector2(2f, 5f), new Vector2(0.14f, 0.34f), spec => spec.radius = 0.6f), Glow("Brilho", 7, new Vector2(0.4f, 0.8f), new Vector2(1f, 3.5f), new Vector2(0.07f, 0.16f), pale, pink, spec => Upward(spec, 60f, 0.6f, 0.4f)));

        static GameObject FxDeath() => Flashing("DragaoMorte", 5.5f, new Color(1f, 0.7f, 0.95f), 34f, 16f, 0.9f, Shards("Cacos", 110, new Vector2(1.6f, 3.2f), new Vector2(5f, 17f), new Vector2(0.3f, 1.1f), pink, violet, spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 2.2f;
            spec.gravity = 1.5f;
            spec.collide = true;
            spec.bounce = 0.35f;
        }), Rocks("Pedras", 34, new Vector2(1.2f, 2.4f), new Vector2(5f, 13f), new Vector2(0.5f, 1.4f), spec => spec.radius = 2f), Glow("Estrelas", 150, new Vector2(2.4f, 5.4f), new Vector2(1f, 8f), new Vector2(0.1f, 0.3f), pale, pink, spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 3f;
            spec.drag = 0.06f;
            spec.dragSpeed = 0.5f;
            spec.rise = new Vector2(0.2f, 1.1f);
            spec.noise = 0.7f;
            spec.fade = FxParticles.Alpha((0f, 1f), (0.7f, 0.9f), (1f, 0f));
        }), Mist("Bruma", 14, new Vector2(1.2f, 2.2f), new Vector2(4f, 10f), new Vector2(1.1f, 2.2f), new Color(0.8f, 0.62f, 0.92f), new Color(0.5f, 0.44f, 0.72f), 0.42f, spec => spec.radius = 2f));

        static GameObject FxSplinter() => Effect("DragaoLasca", 2.6f, Shards("Cacos", 13, new Vector2(1.2f, 2.5f), new Vector2(3f, 10f), new Vector2(0.24f, 0.74f), pink, violet, spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 0.7f;
            spec.gravity = 1.6f;
            spec.collide = true;
            spec.bounce = 0.35f;
        }), Glow("Po", 10, new Vector2(0.8f, 1.9f), new Vector2(1f, 7f), new Vector2(0.09f, 0.24f), pale, pink, spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 0.7f;
            spec.gravity = 0.2f;
        }));

        static GameObject FxDrop() => Effect("DragaoGoteira", 1.6f, Rocks("Pedras", 8, new Vector2(0.7f, 1.3f), new Vector2(4f, 10f), new Vector2(0.28f, 0.8f), spec => spec.radius = 0.7f), Shards("Cacos", 14, new Vector2(0.6f, 1.2f), new Vector2(5f, 12f), new Vector2(0.14f, 0.46f), pink, violet, spec => Upward(spec, 58f, 0.7f, 2f)), Mist("Poeira", 8, new Vector2(0.9f, 1.5f), new Vector2(4f, 8f), new Vector2(1f, 1.9f), new Color(0.58f, 0.58f, 0.7f), new Color(0.38f, 0.4f, 0.5f), 0.6f, spec => Ring(spec, 0.8f)), Glow("Brilho", 9, new Vector2(0.4f, 0.8f), new Vector2(3f, 9f), new Vector2(0.09f, 0.2f), pale, pink, spec => Upward(spec, 60f, 0.7f, 0.6f)));

        static GameObject FxGust() => Effect("DragaoVento", 1.4f, Mist("Anel", 22, new Vector2(0.7f, 1.2f), new Vector2(9f, 15f), new Vector2(1f, 2.2f), new Color(0.6f, 0.62f, 0.74f), new Color(0.4f, 0.42f, 0.54f), 0.6f, spec => Ring(spec, 1.4f)), Glow("Riscos", 26, new Vector2(0.35f, 0.65f), new Vector2(12f, 22f), new Vector2(0.06f, 0.15f), new Color(0.86f, 0.82f, 1f), pink, spec =>
        {
            Ring(spec, 1.6f);
            spec.stretch = true;
            spec.velocityScale = 0.09f;
        }));

        static GameObject FxBurst() => Flashing("DragaoEstouro", 1.6f, pink, 13f, 9f, 0.35f, Glow("Clarao", 54, new Vector2(0.35f, 0.75f), new Vector2(7f, 19f), new Vector2(0.16f, 0.42f), pale, pink, spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 0.4f;
            spec.stretch = true;
            spec.velocityScale = 0.05f;
        }), Shards("Cacos", 34, new Vector2(0.6f, 1.1f), new Vector2(8f, 17f), new Vector2(0.16f, 0.5f), pale, violet, spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 0.4f;
            spec.gravity = 1.4f;
        }), Mist("Bruma", 10, new Vector2(0.7f, 1.2f), new Vector2(4f, 9f), new Vector2(1.2f, 2.4f), new Color(0.86f, 0.6f, 0.9f), new Color(0.56f, 0.4f, 0.76f), 0.6f, spec => spec.radius = 0.5f));

        static GameObject FxGlass() => Effect("DragaoVidroCai", 3f, Shards("Vidro", 74, new Vector2(1.5f, 2.8f), new Vector2(2f, 8f), new Vector2(0.4f, 1.2f), violet, pink, spec =>
        {
            spec.shape = ParticleSystemShapeType.Box;
            spec.shapeScale = new Vector3(9f, 0.6f, 4f);
            spec.scatter = 1f;
            spec.gravity = 1.2f;
            spec.collide = true;
            spec.bounce = 0.3f;
            spec.mesh = cacos[1];
        }), Glow("Brilho", 40, new Vector2(0.6f, 1.5f), new Vector2(1f, 7f), new Vector2(0.1f, 0.26f), pale, violet, spec =>
        {
            spec.shape = ParticleSystemShapeType.Box;
            spec.shapeScale = new Vector3(9f, 0.6f, 4f);
            spec.scatter = 1f;
            spec.gravity = 0.4f;
        }));

        static GameObject Stalactite()
        {
            GameObject root = BuildKit.NewObject("DragaoEstalactite");
            BuildKit.AddMesh(BuildKit.NewObject("Corpo", root.transform), SaveProp("Estalactite"), hide);
            FxParticles.Add(root.transform, Mist("Rastro", 0, new Vector2(0.6f, 1.1f), Vector2.zero, new Vector2(0.9f, 1.8f), new Color(0.56f, 0.56f, 0.68f), new Color(0.38f, 0.4f, 0.5f), 0.5f, spec =>
            {
                spec.layer = 0;
                spec.loop = true;
                spec.play = true;
                spec.ratePerMeter = 0.5f;
                spec.radius = 0.6f;
                spec.position = Vector3.up * 2.6f;
                spec.limit = 40;
            }));
            root.AddComponent<VfxPlayer>().lifetime = 6f;
            return BuildKit.SavePrefab(root, localFolder + "/DragaoEstalactite.prefab");
        }

        static GameObject Scar()
        {
            GameObject root = BuildKit.NewObject("DragaoSulco");
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            BuildKit.AddMesh(body, SaveProp("Sulco"), hide);
            root.AddComponent<GeodeScar>().body = body.transform;
            return BuildKit.SavePrefab(root, localFolder + "/DragaoSulco.prefab");
        }

        static GameObject Bloom()
        {
            GameObject root = BuildKit.NewObject("DragaoFlorDeCristal");
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            BuildKit.AddMesh(body, SaveProp("Broto"), hide, false);
            GeodeScar scar = root.AddComponent<GeodeScar>();
            scar.body = body.transform;
            scar.depth = 2.6f;
            scar.riseTime = 0.3f;
            scar.holdTime = 4.5f;
            scar.sinkTime = 1.4f;
            return BuildKit.SavePrefab(root, localFolder + "/DragaoFlorDeCristal.prefab");
        }

        static GameObject LooseHeart()
        {
            GameObject root = BuildKit.NewObject("DragaoCoracaoSolto");
            GameObject body = BuildKit.NewObject("Corpo", root.transform);
            body.transform.localPosition = Vector3.down * 0.27f;
            BuildKit.AddMesh(body, SaveProp("Reliquia", 0.16f), hide);
            Light lamp = Lamp(root.transform, Vector3.zero, pink, 15f, 6f);
            lamp.gameObject.layer = 0;
            FxParticles.Add(root.transform, Glow("Centelhas", 0, new Vector2(0.7f, 1.4f), new Vector2(0.4f, 1.6f), new Vector2(0.08f, 0.2f), pale, pink, spec =>
            {
                spec.layer = 0;
                spec.loop = true;
                spec.play = true;
                spec.rate = 34f;
                spec.radius = 0.6f;
            }));
            root.AddComponent<VfxPlayer>().lifetime = 8f;
            return BuildKit.SavePrefab(root, localFolder + "/DragaoCoracaoSolto.prefab");
        }

        static GameObject RoofDust() => Effect("DragaoTetoRacha", 3f, Mist("Poeira", 10, new Vector2(1.6f, 2.6f), new Vector2(0.4f, 1.6f), new Vector2(1.4f, 2.8f), new Color(0.56f, 0.58f, 0.68f), new Color(0.36f, 0.38f, 0.48f), 0.7f, spec =>
        {
            spec.radius = 1.2f;
            spec.gravity = 0.35f;
        }), Rocks("Pedrinhas", 12, new Vector2(1.4f, 2.4f), new Vector2(0.5f, 2f), new Vector2(0.12f, 0.36f), spec =>
        {
            spec.shape = ParticleSystemShapeType.Sphere;
            spec.radius = 1.2f;
            spec.collide = false;
            spec.gravity = 1f;
        }), Glow("Brilho", 14, new Vector2(1.2f, 2.2f), new Vector2(0.3f, 1.6f), new Vector2(0.08f, 0.2f), pale, pink, spec =>
        {
            spec.radius = 1.2f;
            spec.gravity = 0.6f;
        }));
    }
}
