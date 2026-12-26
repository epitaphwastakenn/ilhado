using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class ArsenalVfx
    {
        const string magicPrefabs = WeaponVfx.vfxFolder + "/Magia";
        const string magicLibraryPath = AssetPaths.root + "/Resources/" + MagicLibrary.resourcePath + ".asset";
        const float meteorReach = 4.2f;
        const float auraShare = 0.32f;

        static readonly Color lume = new Color(0.3f, 0.78f, 1f, 1f);
        static readonly Color lumeDeep = new Color(0.1f, 0.42f, 1f, 1f);
        static readonly Color lumePale = new Color(0.8f, 0.97f, 1f, 1f);
        static readonly Color lumeLamp = new Color(0.56f, 0.88f, 1f, 1f);
        static readonly Color abyssLamp = new Color(0.74f, 0.6f, 1f, 1f);
        static readonly Color abyss = new Color(0.5f, 0.24f, 1f, 1f);
        static readonly Color abyssPale = new Color(0.86f, 0.72f, 1f, 1f);
        static readonly Color rose = new Color(1f, 0.38f, 0.8f, 1f);
        static readonly Color rosePale = new Color(1f, 0.82f, 0.96f, 1f);

        static Material candle;
        static Material lumeGem;
        static Material greatGem;
        static Material roseGem;
        static Material sigilBox;
        static Material sigilFlat;
        static Material holeView;
        static Material holeWorld;
        static Material swirlView;
        static Material swirlWorld;
        static Material shaft;
        static Material ribbonGlow;
        static Mesh cube;
        static Mesh plate;
        static Mesh annulus;
        static Mesh tube;

        public static Material CandleMaterial() => Lamps("Candeia", 0.42f, 1f, Swatch.LumeWhite, Swatch.LumeCyan, Swatch.LumeBlue, Swatch.LumeTeal, Swatch.LumeViolet, Swatch.GeodePink, Swatch.BorealPink);

        static Material GemOf(string name, Color deep, Color glow, Color rim, float scale)
        {
            Material material = Create("Ilhado/FxGem");
            material.SetColor("_Deep", deep);
            material.SetColor("_Glow", glow);
            material.SetColor("_Rim", rim);
            material.SetFloat("_Scale", scale);
            material.SetFloat("_Speed", 0.42f);
            return Keep(material, name);
        }

        static Material Sigil(string name, bool flat)
        {
            Material material = Create("Ilhado/FxSigil");
            material.SetFloat("_Flat", flat ? 1f : 0f);
            material.SetFloat("_Cull", (float)(flat ? CullMode.Off : CullMode.Front));
            material.SetFloat("_ZTest", (float)(flat ? CompareFunction.LessEqual : CompareFunction.Always));
            material.SetFloat("_Boost", 2.1f);
            material.SetFloat("_Pool", flat ? 0.3f : 0.5f);
            return Keep(material, name);
        }

        static Material Hole(string name, bool view)
        {
            Material material = Create("Ilhado/FxVoid");
            material.SetFloat("_Bend", view ? 0f : 0.55f);
            material.SetFloat("_Softness", view ? 0f : 0.3f);
            material.SetFloat("_Cull", (float)(view ? CullMode.Back : CullMode.Front));
            material.SetFloat("_ZTest", (float)(view ? CompareFunction.LessEqual : CompareFunction.Always));
            return Keep(material, name);
        }

        static Material Swirl(string name, bool view)
        {
            Material material = Create("Ilhado/FxSwirl");
            material.SetFloat("_Softness", view ? 0f : 0.3f);
            return Keep(material, name);
        }

        static Mesh Built(string name, Vector3[] points, Vector3[] normals, Vector2[] uvs, int[] order)
        {
            var mesh = new Mesh { vertices = points, normals = normals, uv = uvs, triangles = order };
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, WeaponFxMaterials.meshFolder + "/" + name + ".asset");
        }

        static Mesh Cube()
        {
            var points = new Vector3[8];
            for (int i = 0; i < 8; i++) points[i] = new Vector3((i & 1) - 0.5f, (i >> 1 & 1) - 0.5f, (i >> 2 & 1) - 0.5f);
            int[] order = { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 };
            var normals = new Vector3[8];
            for (int i = 0; i < 8; i++) normals[i] = points[i].normalized;
            return Built("CaixaDeEfeito", points, normals, new Vector2[8], order);
        }

        static Mesh Plate()
        {
            Vector3[] points = { new Vector3(-0.5f, 0f, -0.5f), new Vector3(0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f) };
            Vector3[] normals = { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            return Built("ChapaDeEfeito", points, normals, new Vector2[4], new[] { 0, 2, 1, 1, 2, 3 });
        }

        static Mesh Annulus()
        {
            const int sides = 64;
            const int rings = 4;
            var points = new Vector3[(sides + 1) * rings];
            var normals = new Vector3[points.Length];
            var uvs = new Vector2[points.Length];
            var order = new int[sides * (rings - 1) * 6];
            int at = 0;
            for (int j = 0; j < rings; j++)
            {
                float out01 = j / (rings - 1f);
                float radius = Mathf.Lerp(1.14f, 2.9f, out01);
                for (int i = 0; i <= sides; i++)
                {
                    float angle = i * Mathf.PI * 2f / sides;
                    int k = j * (sides + 1) + i;
                    points[k] = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                    normals[k] = Vector3.up;
                    uvs[k] = new Vector2(i / (float)sides, out01);
                    if (j == 0 || i == 0) continue;
                    int a = k - sides - 2;
                    order[at++] = a;
                    order[at++] = k - 1;
                    order[at++] = a + 1;
                    order[at++] = a + 1;
                    order[at++] = k - 1;
                    order[at++] = k;
                }
            }
            return Built("DiscoDoVazio", points, normals, uvs, order);
        }

        static Mesh Tube()
        {
            const int sides = 28;
            var points = new Vector3[(sides + 1) * 2];
            var normals = new Vector3[points.Length];
            var uvs = new Vector2[points.Length];
            var order = new int[sides * 6];
            for (int i = 0; i <= sides; i++)
            {
                float angle = i * Mathf.PI * 2f / sides;
                var out01 = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                points[i * 2] = out01 - Vector3.up;
                points[i * 2 + 1] = out01 + Vector3.up;
                normals[i * 2] = out01;
                normals[i * 2 + 1] = out01;
                uvs[i * 2] = new Vector2(i / (float)sides, 0f);
                uvs[i * 2 + 1] = new Vector2(i / (float)sides, 1f);
                if (i == sides) break;
                int k = i * 6;
                order[k] = i * 2;
                order[k + 1] = i * 2 + 1;
                order[k + 2] = i * 2 + 2;
                order[k + 3] = i * 2 + 2;
                order[k + 4] = i * 2 + 1;
                order[k + 5] = i * 2 + 3;
            }
            return Built("ColunaDeLuz", points, normals, uvs, order);
        }

        public static void RunMagia()
        {
            if (FireMaterials.flame == null) FireMaterials.Run();
            if (ring == null) ring = Ring();
            candle = CandleMaterial();
            lumeGem = GemOf("PedraDeLume", new Color(0.012f, 0.075f, 0.16f, 1f), new Color(0.1f, 0.56f, 1.12f, 1f), new Color(0.7f, 1.6f, 2.2f, 1f), 30f);
            greatGem = GemOf("PedraDaQueda", new Color(0.012f, 0.08f, 0.18f, 1f), new Color(0.14f, 0.72f, 1.45f, 1f), new Color(0.8f, 1.9f, 2.6f, 1f), 2.6f);
            roseGem = GemOf("PedraRosa", new Color(0.15f, 0.018f, 0.13f, 1f), new Color(1.3f, 0.24f, 0.95f, 1f), new Color(2f, 1f, 1.8f, 1f), 30f);
            sigilBox = Sigil("SigiloNoChao", false);
            sigilFlat = Sigil("SigiloNoAr", true);
            holeView = Hole("VazioOlho", true);
            holeWorld = Hole("VazioMundo", false);
            swirlView = Swirl("EspiralOlho", true);
            swirlWorld = Swirl("EspiralMundo", false);
            shaft = Keep(Create("Ilhado/FxShaft"), "ColunaDeLume");
            ribbonGlow = WeaponFxMaterials.TracerGlow();
            cube = Cube();
            plate = Plate();
            annulus = Annulus();
            tube = Tube();
            BlenderModel shots = BlenderModel.Load("MAGIA/projeteis");
            var library = ScriptableObject.CreateInstance<MagicLibrary>();
            library.name = MagicLibrary.resourcePath;
            library.sets = new[]
            {
                new MagicSet { kind = MagicKind.Lume, handView = StaffGear(true), handWorld = StaffGear(false) },
                new MagicSet { kind = MagicKind.Fall, handView = TomeHand(), palmView = TomeGear(true), palmWorld = TomeGear(false) },
                new MagicSet { kind = MagicKind.Void, handView = SceptreGear(true), handWorld = SceptreGear(false), palmView = OrbGear(true), palmWorld = OrbGear(false) }
            };
            library.lumeTap = LumeBolt(shots, "LumeCurto", 0.8f, 0.17f, 1.7f);
            library.lumeHeld = LumeBolt(shots, "LumeLongo", 1.35f, 0.3f, 3f);
            library.orb = VoidBolt();
            library.quarrel = QuarrelBolt(shots);
            library.shard = ShardBolt(shots);
            library.lumeHit = LumeHit(shots, "LumeBate", 1f);
            library.lumeBurst = LumeHit(shots, "LumeEstoura", 1.75f);
            library.lumeFlashView = CastFlash("LumeSopraOlho", true, lume, lumePale, 1f);
            library.lumeFlashWorld = CastFlash("LumeSopraMundo", false, lume, lumePale, 1f);
            library.quarrelHit = QuarrelHit(shots);
            library.quarrelBurst = QuarrelBurst(shots);
            library.quarrelFlashView = BowFlash(true);
            library.quarrelFlashWorld = BowFlash(false);
            library.shardHit = ShardHit(shots, "EstilhacoBate", 1f, true);
            library.shardBounce = ShardHit(shots, "EstilhacoQuica", 0.6f, false);
            library.shardFlashView = ShardFlash(shots, true);
            library.shardFlashWorld = ShardFlash(shots, false);
            library.stuckQuarrel = StuckQuarrel(shots);
            library.meteor = Meteor(shots);
            library.pit = Pit();
            library.aim = SigilOn(null, "MiraDaQueda", false);
            library.halo = Halo();
            BuildKit.SaveAsset(library, magicLibraryPath);
        }

        static GameObject SaveMagic(GameObject root)
        {
            BuildKit.SetLayerRecursively(root, root.layer);
            return BuildKit.SavePrefab(root, magicPrefabs + "/" + root.name + ".prefab");
        }

        static T MagicRoot<T>(string name, bool view, float tilt, out int layer) where T : MagicGear
        {
            layer = view ? Layers.viewModel : 0;
            GameObject root = BuildKit.NewObject(name + (view ? "Olho" : "Mundo"), null, layer);
            root.transform.localRotation = Quaternion.Euler(-tilt, 0f, 0f);
            return root.AddComponent<T>();
        }

        static Renderer Fixed(Transform parent, string name, Mesh mesh, Material material, Vector3 position, bool view, int layer)
        {
            Renderer renderer = Solid(parent, name, mesh, material, view, layer);
            renderer.transform.localPosition = position;
            return renderer;
        }

        static Transform Holder(Transform parent, string name, Vector3 position, int layer)
        {
            Transform holder = BuildKit.NewObject(name, parent, layer).transform;
            holder.localPosition = position;
            return holder;
        }

        static ParticleSystem Aura(Transform parent, Vector3 position, float size, Color color, float alpha, int layer)
        {
            color.a = alpha * auraShare;
            return FxParticles.Add(parent, new FxSpec { name = "Aura", kind = FxKind.Glow, material = FireMaterials.ember, position = position, loop = true, world = false, rate = 5f, life = new Vector2(0.55f, 0.75f), size = new Vector2(0.85f, 1.1f) * size, turn = new Vector2(0f, 360f), radius = 0.0001f, colorA = color, colorB = color, fade = Fade((0f, 0f), (0.4f, 1f), (1f, 0f)), layer = layer });
        }

        static ParticleSystem Motes(Transform parent, Vector3 position, float radius, float rate, Vector2 size, Vector2 rise, Color a, Color b, int layer, bool world = false)
        {
            return FxParticles.Add(parent, new FxSpec { name = "Poeira", kind = FxKind.Glow, material = FireMaterials.ember, position = position, loop = true, world = world, rate = rate, life = new Vector2(0.9f, 2.1f), size = size, radius = radius, rise = rise, noise = radius * 0.9f, noiseScale = 1.4f, colorA = a, colorB = b, fade = Fade((0f, 0f), (0.2f, 1f), (0.65f, 0.7f), (1f, 0f)), layer = layer });
        }

        static ParticleSystem Inflow(Transform parent, Vector3 position, float radius, float rate, Vector2 size, Color a, Color b, int layer)
        {
            float pace = radius / 0.3f;
            return FxParticles.Add(parent, new FxSpec { name = "Puxa", kind = FxKind.Glow, material = FireMaterials.spark, position = position, loop = true, world = false, rate = rate, life = new Vector2(0.24f, 0.32f), speed = new Vector2(-pace, -pace * 0.86f), size = size, radius = radius, thickness = 0.12f, stretch = true, lengthScale = 2.6f, velocityScale = 0.05f, colorA = a, colorB = b, fade = Fade((0f, 0f), (0.3f, 1f), (0.85f, 0.9f), (1f, 0f)), layer = layer });
        }

        static ParticleSystem Shower(Transform parent, Vector3 position, int count, Vector2 speed, Vector2 size, Color a, Color b, int layer)
        {
            return FxParticles.Add(parent, new FxSpec { name = "Solta", kind = FxKind.Glow, material = FireMaterials.spark, position = position, world = false, count = count, life = new Vector2(0.14f, 0.36f), speed = speed, size = size, radius = 0.012f, stretch = true, lengthScale = 3f, velocityScale = 0.045f, gravity = 0.05f, colorA = a, colorB = b, fade = Fade((0f, 1f), (0.5f, 0.8f), (1f, 0f)), layer = layer });
        }

        static MagicGear StaffGear(bool view)
        {
            BlenderModel model = BlenderModel.Load("MAGIA/cajado_lume");
            BlenderModel shots = BlenderModel.Load("MAGIA/projeteis");
            var gear = MagicRoot<MagicStaffGear>("CajadoLume", view, WeaponBuilder.staffTilt, out int layer);
            Transform root = gear.transform;
            Vector3 heart = model.Part("Cristal").pivot;
            Renderer crystal = Fixed(root, "Cristal", PieceMesh(model, "Cristal", "LumeCristal"), lumeGem, heart, view, layer);
            Renderer shards = Fixed(root, "Lascas", PieceMesh(model, "Lascas", "LumeLascas"), lumeGem, heart, view, layer);
            Renderer outer = Fixed(root, "Aro1", PieceMesh(model, "Aro1", "LumeAroFora"), candle, heart, view, layer);
            Renderer inner = Fixed(root, "Aro2", PieceMesh(model, "Aro2", "LumeAroDentro"), candle, heart, view, layer);
            Renderer band = Fixed(root, "Fita", PieceMesh(model, "Fita", "LumeFita"), candle, model.Part("Fita").pivot, view, layer);
            gear.crystal = crystal.transform;
            gear.shards = shards.transform;
            gear.outerRing = outer.transform;
            gear.innerRing = inner.transform;
            gear.ribbon = band.transform;
            gear.orbs = new Transform[MagicRules.maxOrbs];
            Mesh chip = PieceMesh(shots, "Lasca", "LumeLasca");
            for (int i = 0; i < gear.orbs.Length; i++)
            {
                Transform orb = Holder(root, "Orbe" + i, heart, layer);
                Renderer grain = Fixed(orb, "Grao", chip, lumeGem, Vector3.zero, view, layer);
                grain.transform.localScale = Vector3.one * 0.44f;
                ParticleSystem halo = Aura(orb, Vector3.zero, 0.075f, lume, 0.7f, layer);
                ParticleSystem.MainModule main = halo.main;
                main.playOnAwake = true;
                main.prewarm = true;
                orb.gameObject.SetActive(false);
                gear.orbs[i] = orb;
            }
            gear.glows = new[] { crystal, shards };
            gear.lit = new[] { outer };
            gear.glowRange = new Vector2(0.35f, 1.2f);
            gear.lamp = Lamp(root, layer, heart + new Vector3(0f, 0.03f, -0.03f), lumeLamp, view ? 1.5f : 6.5f, 1f);
            gear.lampRange = view ? new Vector2(0.012f, 0.06f) : new Vector2(0.18f, 0.85f);
            gear.resting = new[] { Aura(root, heart, 0.24f, lume, 0.2f, layer), Motes(root, heart, 0.055f, 9f, new Vector2(0.003f, 0.0075f), new Vector2(0.01f, 0.06f), lume, lumePale, layer) };
            gear.gathering = new[] { Aura(root, heart, 0.34f, lume, 0.34f, layer), Inflow(root, heart, 0.17f, 46f, new Vector2(0.003f, 0.007f), lume, lumePale, layer) };
            gear.casting = new[] { Shower(root, heart, 20, new Vector2(0.3f, 1.5f), new Vector2(0.0035f, 0.008f), lume, Color.white, layer) };
            return SaveMagic(gear.gameObject).GetComponent<MagicGear>();
        }

        static MagicGear TomeHand()
        {
            BlenderModel model = BlenderModel.Load("MAGIA/grimorio_queda");
            var gear = MagicRoot<MagicHandGear>("GrimorioMao", true, 0f, out int layer);
            Transform seal = Holder(gear.transform, "Selo", new Vector3(0f, 0.034f, 0.012f), layer);
            Renderer runes = Fixed(seal, "Runas", PieceMesh(model, "Runas", "GrimorioRunas"), candle, Vector3.zero, true, layer);
            Renderer star = Fixed(seal, "Estrela", PieceMesh(model, "Estrela", "GrimorioEstrela"), candle, new Vector3(0f, 0.006f, 0f), true, layer);
            runes.transform.localScale = Vector3.one * 0.86f;
            star.transform.localScale = Vector3.one * 0.86f;
            gear.seal = seal;
            gear.lit = new[] { runes, star };
            gear.glowRange = new Vector2(0.6f, 1.7f);
            gear.lamp = Lamp(gear.transform, layer, new Vector3(0f, 0.05f, 0.02f), lumeLamp, 0.8f, 0f);
            gear.lampRange = new Vector2(0f, 0.014f);
            gear.gathering = new[] { Motes(gear.transform, new Vector3(0f, 0.03f, 0.02f), 0.05f, 26f, new Vector2(0.002f, 0.0055f), new Vector2(0.02f, 0.09f), lume, lumePale, layer) };
            gear.casting = new[] { Shower(gear.transform, new Vector3(0f, 0.03f, 0.03f), 16, new Vector2(0.3f, 1.2f), new Vector2(0.003f, 0.006f), lume, Color.white, layer) };
            return SaveMagic(gear.gameObject).GetComponent<MagicGear>();
        }

        static MagicGear TomeGear(bool view)
        {
            BlenderModel model = BlenderModel.Load("MAGIA/grimorio_queda");
            var gear = MagicRoot<MagicTomeGear>("Grimorio", view, 0f, out int layer);
            Transform root = gear.transform;
            Renderer spine = Fixed(root, "Lombada", PieceMesh(model, "Lombada", "GrimorioLombada"), candle, Vector3.zero, view, layer);
            gear.coverLeft = Holder(root, "Esquerda", model.Part("CapaE").pivot, layer);
            gear.coverRight = Holder(root, "Direita", model.Part("CapaD").pivot, layer);
            Renderer faceLeft = Fixed(gear.coverLeft, "Capa", PieceMesh(model, "CapaE", "GrimorioCapaE"), candle, Vector3.zero, view, layer);
            Renderer pageLeft = Fixed(gear.coverLeft, "Bloco", PieceMesh(model, "BlocoE", "GrimorioBlocoE"), candle, Vector3.zero, view, layer);
            Renderer faceRight = Fixed(gear.coverRight, "Capa", PieceMesh(model, "CapaD", "GrimorioCapaD"), candle, Vector3.zero, view, layer);
            Renderer pageRight = Fixed(gear.coverRight, "Bloco", PieceMesh(model, "BlocoD", "GrimorioBlocoD"), candle, Vector3.zero, view, layer);
            Renderer mark = Fixed(root, "Marcador", PieceMesh(model, "Marcador", "GrimorioMarcador"), candle, model.Part("Marcador").pivot, view, layer);
            gear.mark = mark.transform;
            gear.sheet = PieceMesh(model, "Folha", "GrimorioFolha");
            gear.leaves = new MeshFilter[3];
            var glowing = new Renderer[9];
            for (int i = 0; i < gear.leaves.Length; i++)
            {
                Renderer leaf = Fixed(root, "Folha" + i, gear.sheet, candle, Vector3.zero, view, layer);
                gear.leaves[i] = leaf.GetComponent<MeshFilter>();
                glowing[6 + i] = leaf;
            }
            Renderer runes = Fixed(root, "Runas", PieceMesh(model, "Runas", "GrimorioRunas"), candle, new Vector3(0f, 0.06f, 0f), view, layer);
            Renderer star = Fixed(root, "Estrela", PieceMesh(model, "Estrela", "GrimorioEstrela"), candle, new Vector3(0f, 0.05f, 0f), view, layer);
            Renderer mini = Fixed(root, "Miniatura", PieceMesh(model, "Miniatura", "GrimorioMiniatura"), lumeGem, new Vector3(0.08f, 0.084f, 0.004f), view, layer);
            gear.runes = runes.transform;
            gear.star = star.transform;
            gear.mini = mini.transform;
            gear.glows = new[] { mini };
            glowing[0] = spine;
            glowing[1] = faceLeft;
            glowing[2] = pageLeft;
            glowing[3] = faceRight;
            glowing[4] = pageRight;
            glowing[5] = runes;
            gear.lit = glowing;
            gear.glowRange = new Vector2(0.4f, 1.2f);
            gear.lamp = Lamp(root, layer, new Vector3(0.03f, 0.1f, 0f), lumeLamp, view ? 0.9f : 4.5f, 1f);
            gear.lampRange = view ? new Vector2(0.0025f, 0.013f) : new Vector2(0.045f, 0.28f);
            ParticleSystem rising = FxParticles.Add(root, new FxSpec { name = "Letras", kind = FxKind.Glow, material = FireMaterials.ember, position = new Vector3(0f, 0.03f, 0f), loop = true, world = false, rate = 8f, life = new Vector2(1.1f, 2.2f), size = new Vector2(0.0022f, 0.0055f), shape = ParticleSystemShapeType.Box, shapeScale = new Vector3(0.27f, 0.004f, 0.18f), rise = new Vector2(0.015f, 0.05f), noise = 0.03f, noiseScale = 3f, colorA = lume, colorB = lumePale, fade = Fade((0f, 0f), (0.2f, 0.9f), (0.7f, 0.6f), (1f, 0f)), layer = layer });
            gear.resting = new[] { rising, Aura(mini.transform, Vector3.zero, 0.1f, lume, 0.26f, layer) };
            ParticleSystem storm = FxParticles.Add(root, new FxSpec { name = "Vento", kind = FxKind.Glow, material = FireMaterials.spark, position = new Vector3(0f, 0.05f, 0f), loop = true, world = false, rate = 44f, life = new Vector2(0.3f, 0.6f), speed = new Vector2(0.05f, 0.12f), size = new Vector2(0.0025f, 0.005f), shape = ParticleSystemShapeType.Circle, radius = 0.1f, thickness = 0.25f, shapeTurn = new Vector3(90f, 0f, 0f), rise = new Vector2(0.1f, 0.3f), stretch = true, lengthScale = 2.4f, velocityScale = 0.06f, colorA = lume, colorB = Color.white, fade = Fade((0f, 0f), (0.25f, 1f), (1f, 0f)), layer = layer });
            gear.gathering = new[] { storm };
            gear.casting = new[] { Shower(root, new Vector3(0f, 0.05f, 0f), 22, new Vector2(0.25f, 1.1f), new Vector2(0.003f, 0.0065f), lume, Color.white, layer) };
            ParticleSystem crash = FxParticles.Add(root, new FxSpec { name = "Queda", kind = FxKind.Glow, material = ring, position = new Vector3(0.08f, 0.034f, 0.004f), world = false, count = 2, life = new Vector2(0.26f, 0.36f), size = new Vector2(0.09f, 0.14f), radius = 0.0001f, colorA = lume, colorB = lumePale, grow = Curve((0f, 0.08f), (0.4f, 0.75f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)), layer = layer });
            ParticleSystem chips = FxParticles.Add(root, new FxSpec { name = "Farelo", kind = FxKind.Glow, material = FireMaterials.spark, position = new Vector3(0.08f, 0.036f, 0.004f), world = false, count = 18, life = new Vector2(0.2f, 0.45f), speed = new Vector2(0.2f, 0.75f), size = new Vector2(0.0025f, 0.005f), shape = ParticleSystemShapeType.Cone, angle = 62f, radius = 0.01f, shapeTurn = new Vector3(-90f, 0f, 0f), gravity = 0.16f, stretch = true, lengthScale = 2f, velocityScale = 0.05f, colorA = lume, colorB = Color.white, fade = Fade((0f, 1f), (0.6f, 0.9f), (1f, 0f)), layer = layer });
            gear.landing = new[] { crash, chips };
            gear.audible = view;
            return SaveMagic(gear.gameObject).GetComponent<MagicGear>();
        }

        static Renderer HoleOn(Transform parent, bool view, int layer)
        {
            Renderer lens = Fixed(parent, "Lente", cube, view ? holeView : holeWorld, Vector3.zero, true, layer);
            lens.receiveShadows = false;
            return lens;
        }

        static Renderer DiscOn(Transform parent, bool view, int layer)
        {
            Renderer disc = Fixed(parent, "Disco", annulus, view ? swirlView : swirlWorld, Vector3.zero, true, layer);
            disc.receiveShadows = false;
            return disc;
        }

        static MagicGear SceptreGear(bool view)
        {
            BlenderModel model = BlenderModel.Load("MAGIA/cetro_vazio");
            var gear = MagicRoot<MagicHandGear>("CetroVazio", view, WeaponBuilder.staffTilt, out int layer);
            Transform root = gear.transform;
            Vector3 heart = model.Part("Nucleo").pivot;
            Transform core = Holder(root, "Nucleo", heart, layer);
            Renderer lens = HoleOn(core, view, layer);
            lens.transform.localScale = Vector3.one * 0.092f;
            Renderer band = Fixed(root, "Anel", PieceMesh(model, "Anel", "CetroAnel"), candle, heart, view, layer);
            gear.core = core;
            gear.ring = band.transform;
            gear.lit = new[] { band };
            gear.glowRange = new Vector2(0.45f, 1.4f);
            gear.lamp = Lamp(root, layer, heart + new Vector3(0f, 0.04f, -0.02f), abyssLamp, view ? 1.1f : 4.5f, 1f);
            gear.lampRange = view ? new Vector2(0.006f, 0.03f) : new Vector2(0.04f, 0.2f);
            gear.resting = new[] { Motes(root, heart, 0.045f, 6f, new Vector2(0.0025f, 0.006f), new Vector2(0.005f, 0.04f), abyss, abyssPale, layer) };
            gear.gathering = new[] { Inflow(root, heart, 0.12f, 34f, new Vector2(0.0025f, 0.0055f), abyss, abyssPale, layer) };
            gear.casting = new[] { Shower(root, heart, 12, new Vector2(0.2f, 0.9f), new Vector2(0.003f, 0.006f), abyss, abyssPale, layer) };
            return SaveMagic(gear.gameObject).GetComponent<MagicGear>();
        }

        static MagicGear OrbGear(bool view)
        {
            BlenderModel model = BlenderModel.Load("MAGIA/cetro_vazio");
            var gear = MagicRoot<MagicOrbGear>("EsferaVazio", view, 0f, out int layer);
            Transform root = gear.transform;
            Transform orb = Holder(root, "Esfera", new Vector3(0f, view ? 0.096f : 0f, view ? 0.014f : 0f), layer);
            Renderer lens = HoleOn(orb, view, layer);
            Renderer disc = DiscOn(orb, view, layer);
            Renderer bits = Fixed(orb, "Fragmentos", PieceMesh(model, "Fragmentos", "VazioFragmentos"), candle, Vector3.zero, view, layer);
            gear.size = view ? 0.036f : 0.062f;
            bits.transform.localScale = Vector3.one * (view ? 0.82f : 1.35f);
            Transform hub = Holder(orb, "Pedras", Vector3.zero, layer);
            bits.transform.SetParent(hub, false);
            gear.orb = orb;
            gear.lens = lens.transform;
            gear.lensRenderer = lens;
            gear.disc = disc.transform;
            gear.discRenderer = disc;
            gear.bits = hub;
            gear.lamp = Lamp(orb, layer, new Vector3(0f, 0.02f, -0.03f), abyssLamp, view ? 0.9f : 6f, 1f);
            gear.lampRange = view ? new Vector2(0.003f, 0.013f) : new Vector2(0.04f, 0.24f);
            float s = view ? 1f : 1.7f;
            gear.resting = new[] { Aura(orb, Vector3.zero, 0.23f * s, abyss, 0.26f, layer), Motes(orb, Vector3.zero, 0.07f * s, 10f, new Vector2(0.0022f, 0.0055f) * s, new Vector2(-0.01f, 0.03f), abyss, abyssPale, layer), Inflow(orb, Vector3.zero, 0.11f * s, 9f, new Vector2(0.002f, 0.004f) * s, abyss, abyssPale, layer) };
            gear.gathering = new[] { Inflow(orb, Vector3.zero, 0.19f * s, 70f, new Vector2(0.0025f, 0.006f) * s, abyss, Color.white, layer) };
            gear.casting = new[] { Shower(orb, Vector3.zero, 24, new Vector2(0.4f, 1.6f) * s, new Vector2(0.003f, 0.007f) * s, abyss, Color.white, layer) };
            return SaveMagic(gear.gameObject).GetComponent<MagicGear>();
        }

        static TrailRenderer Wake(Transform parent, float seconds, float width, Color color, float gap = 0.12f)
        {
            var trail = BuildKit.NewObject("Rastro", parent).AddComponent<TrailRenderer>();
            trail.sharedMaterial = ribbonGlow;
            trail.time = seconds;
            trail.minVertexDistance = gap;
            trail.widthMultiplier = width;
            trail.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.35f, 0.55f), new Keyframe(1f, 0f));
            trail.startColor = color;
            trail.endColor = new Color(color.r, color.g, color.b, 0f);
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.numCapVertices = 2;
            trail.emitting = false;
            return trail;
        }

        static PlasmaBolt BoltRoot(string name, out Transform core)
        {
            GameObject root = BuildKit.NewObject(name);
            var bolt = root.AddComponent<PlasmaBolt>();
            core = BuildKit.NewObject("Eixo", root.transform).transform;
            bolt.core = core;
            return bolt;
        }

        static PlasmaBolt SaveBolt(PlasmaBolt bolt) => SaveMagic(bolt.gameObject).GetComponent<PlasmaBolt>();

        static PlasmaBolt LumeBolt(BlenderModel shots, string name, float scale, float wake, float light)
        {
            PlasmaBolt bolt = BoltRoot(name, out Transform core);
            Renderer dart = Fixed(core, "Dardo", PieceMesh(shots, "Dardo", "LumeDardo"), lumeGem, Vector3.zero, true, 0);
            dart.transform.localScale = Vector3.one * scale;
            ParticleSystem halo = Aura(bolt.transform, Vector3.zero, 0.52f * scale, lume, 0.62f, 0);
            ParticleSystem.EmissionModule often = halo.emission;
            often.rateOverTime = 14f;
            ParticleSystem.MainModule quick = halo.main;
            quick.startLifetime = new ParticleSystem.MinMaxCurve(0.14f, 0.2f);
            ParticleSystem dust = FxParticles.Add(bolt.transform, new FxSpec { name = "Farelo", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 26f, ratePerMeter = 2.4f, limit = 160, life = new Vector2(0.25f, 0.7f), speed = new Vector2(0.1f, 0.7f), size = new Vector2(0.018f, 0.05f) * scale, radius = 0.045f * scale, noise = 0.4f, noiseScale = 1.2f, colorA = lume, colorB = lumePale, fade = Fade((0f, 1f), (0.5f, 0.7f), (1f, 0f)), maxSize = 0.05f });
            bolt.systems = new[] { halo, dust };
            bolt.trail = Wake(bolt.transform, wake, 0.12f * scale, lume);
            bolt.glow = Lamp(bolt.transform, 0, Vector3.zero, lume, 4.5f + 2.5f * scale, light);
            bolt.glowIntensity = light;
            bolt.spin = 540f;
            bolt.throb = 0.08f;
            return SaveBolt(bolt);
        }

        static PlasmaBolt VoidBolt()
        {
            PlasmaBolt bolt = BoltRoot("EsferaLancada", out Transform core);
            Renderer lens = HoleOn(core, false, 0);
            lens.transform.localScale = Vector3.one * 1.04f;
            Renderer disc = DiscOn(core, false, 0);
            disc.transform.localScale = Vector3.one * 0.26f;
            disc.transform.localRotation = Quaternion.Euler(64f, 0f, 18f);
            ParticleSystem halo = Aura(bolt.transform, Vector3.zero, 1.7f, abyss, 0.32f, 0);
            ParticleSystem dust = FxParticles.Add(bolt.transform, new FxSpec { name = "Farelo", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 40f, limit = 120, life = new Vector2(0.4f, 1f), speed = new Vector2(-0.5f, 0.1f), size = new Vector2(0.02f, 0.06f), radius = 0.45f, thickness = 0.3f, noise = 0.6f, noiseScale = 0.9f, colorA = abyss, colorB = abyssPale, fade = Fade((0f, 0f), (0.2f, 1f), (0.6f, 0.7f), (1f, 0f)), maxSize = 0.04f });
            bolt.systems = new[] { halo, dust, Inflow(bolt.transform, Vector3.zero, 1f, 40f, new Vector2(0.02f, 0.045f), abyss, abyssPale, 0) };
            bolt.trail = Wake(bolt.transform, 0.42f, 0.42f, abyss, 0.2f);
            bolt.glow = Lamp(bolt.transform, 0, Vector3.zero, abyss, 9f, 3f);
            bolt.glowIntensity = 3f;
            bolt.spin = 210f;
            bolt.throb = 0.04f;
            bolt.throbSpeed = 16f;
            return SaveBolt(bolt);
        }

        static PlasmaBolt QuarrelBolt(BlenderModel shots)
        {
            PlasmaBolt bolt = BoltRoot("ViroteVoando", out Transform core);
            Fixed(core, "Virote", PieceMesh(shots, "VirotePreso", "ViroteHaste"), candle, Vector3.zero, false, 0);
            ParticleSystem tip = Aura(bolt.transform, new Vector3(0f, 0f, -0.05f), 0.24f, lume, 0.5f, 0);
            bolt.systems = new[] { tip };
            bolt.trail = Wake(bolt.transform, 0.16f, 0.055f, new Color(0.5f, 0.88f, 1f, 0.8f), 0.3f);
            bolt.glow = Lamp(bolt.transform, 0, Vector3.zero, lume, 4f, 1f);
            bolt.glowIntensity = 1f;
            bolt.spin = 260f;
            bolt.throb = 0f;
            return SaveBolt(bolt);
        }

        static PlasmaBolt ShardBolt(BlenderModel shots)
        {
            PlasmaBolt bolt = BoltRoot("EstilhacoVoando", out Transform core);
            Renderer shard = Fixed(core, "Estilhaco", PieceMesh(shots, "Estilhaco", "GeodoEstilhaco"), roseGem, Vector3.zero, true, 0);
            shard.transform.localScale = Vector3.one * 1.15f;
            bolt.trail = Wake(bolt.transform, 0.075f, 0.036f, new Color(1f, 0.46f, 0.84f, 0.85f), 0.3f);
            bolt.spin = 1500f;
            bolt.throb = 0f;
            return SaveBolt(bolt);
        }

        static ParticleSystem Chips(Transform at, Mesh mesh, Material material, int count, Vector2 speed, Vector2 size, Vector2 life, float angle, float radius)
        {
            return FxParticles.Add(at, new FxSpec { name = "Lascas", kind = FxKind.Chunk, material = material, mesh = mesh, count = count, life = life, speed = speed, size = size, shape = ParticleSystemShapeType.Cone, angle = angle, radius = radius, gravity = 1.5f, spin = new Vector2(-620f, 620f), grow = Curve((0f, 1f), (0.75f, 1f), (1f, 0f)), collide = true, bounce = 0.42f });
        }

        static GameObject LumeHit(BlenderModel shots, string name, float s)
        {
            GameObject root = Burst(name, 1.4f, 0);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 2, life = new Vector2(0.08f, 0.15f), size = new Vector2(0.7f, 1.05f) * s, turn = new Vector2(0f, 360f), radius = 0.01f, position = new Vector3(0f, 0f, 0.08f), colorA = new Color(0.3f, 0.75f, 1f, 0.75f), colorB = new Color(0.85f, 0.98f, 1f, 0.7f), fade = Fade((0f, 1f), (1f, 0f)) });
            Flat(FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, count = 1, life = new Vector2(0.24f, 0.3f), size = new Vector2(1.1f, 1.35f) * s, world = false, radius = 0.001f, position = new Vector3(0f, 0f, 0.04f), colorA = new Color(0.32f, 0.8f, 1f, 0.75f), colorB = new Color(0.7f, 0.95f, 1f, 0.6f), grow = Curve((0f, 0.06f), (0.4f, 0.75f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)) }));
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = Mathf.RoundToInt(16 * s), life = new Vector2(0.18f, 0.5f), speed = new Vector2(2f, 7.5f) * Mathf.Sqrt(s), size = new Vector2(0.014f, 0.034f), shape = ParticleSystemShapeType.Cone, angle = 62f, radius = 0.03f, gravity = 0.9f, colorA = lume, colorB = Color.white, stretch = true, lengthScale = 2.4f, velocityScale = 0.035f, fade = Fade((0f, 1f), (0.6f, 0.9f), (1f, 0f)), collide = true, bounce = 0.4f, maxSize = 0.08f });
            FxParticles.Add(at, new FxSpec { name = "Motas", kind = FxKind.Glow, material = FireMaterials.ember, count = Mathf.RoundToInt(12 * s), life = new Vector2(0.5f, 1.2f), speed = new Vector2(0.2f, 1.1f), size = new Vector2(0.018f, 0.046f), radius = 0.1f * s, rise = new Vector2(0.1f, 0.6f), noise = 0.6f, noiseScale = 0.9f, drag = 0.1f, colorA = lume, colorB = lumePale, fade = Fade((0f, 1f), (0.5f, 0.8f), (1f, 0f)), maxSize = 0.04f });
            Chips(at, PieceMesh(shots, "Lasca", "LumeLasca"), lumeGem, Mathf.RoundToInt(5 * s), new Vector2(1.4f, 4.2f), new Vector2(0.45f, 0.95f), new Vector2(0.45f, 0.9f), 55f, 0.04f);
            WeaponVfx.FlashLight(at, 4.5f + 2f * s, 3.4f * s, lume, 0.22f);
            return SaveMagic(root);
        }

        static GameObject CastFlash(string name, bool view, Color color, Color pale, float strength)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 2.7f;
            GameObject root = Burst(name, 0.8f, layer);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, world = false, count = 1, life = new Vector2(0.08f, 0.12f), size = new Vector2(0.17f, 0.22f) * s, turn = new Vector2(0f, 360f), radius = 0.001f, colorA = new Color(color.r, color.g, color.b, 0.6f * strength), colorB = new Color(pale.r, pale.g, pale.b, 0.5f * strength), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            Flat(FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, world = false, count = 1, life = new Vector2(0.18f, 0.24f), size = new Vector2(0.2f, 0.26f) * s, radius = 0.001f, colorA = new Color(color.r, color.g, color.b, 0.6f), colorB = new Color(pale.r, pale.g, pale.b, 0.45f), grow = Curve((0f, 0.12f), (0.4f, 0.75f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)), layer = layer }));
            FxParticles.Add(at, new FxSpec { name = "Fios", kind = FxKind.Glow, material = FireMaterials.spark, world = false, count = 12, life = new Vector2(0.09f, 0.22f), speed = new Vector2(0.5f, 2f) * s, size = new Vector2(0.004f, 0.009f) * s, shape = ParticleSystemShapeType.Cone, angle = 30f, radius = 0.02f * s, colorA = color, colorB = Color.white, stretch = true, lengthScale = 3f, velocityScale = 0.04f, fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            WeaponVfx.FlashLight(at, 7f, 2.6f * strength, color, 0.16f);
            return SaveMagic(root);
        }

        static GameObject BowFlash(bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 3.6f;
            GameObject root = Burst(view ? "BestaSoltaOlho" : "BestaSoltaMundo", 0.9f, layer);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Brilho", kind = FxKind.Glow, material = FireMaterials.flash, world = false, count = 1, life = new Vector2(0.06f, 0.09f), size = new Vector2(0.09f, 0.12f) * s, turn = new Vector2(0f, 360f), radius = 0.001f, colorA = new Color(0.4f, 0.85f, 1f, 0.5f), colorB = new Color(0.85f, 0.98f, 1f, 0.4f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Farelo", kind = FxKind.Glow, material = FireMaterials.ember, count = 12, life = new Vector2(0.25f, 0.6f), speed = new Vector2(0.2f, 1f) * s, size = new Vector2(0.003f, 0.0065f) * s, shape = ParticleSystemShapeType.Cone, angle = 34f, radius = 0.02f * s, gravity = 0.2f, drag = 0.08f, colorA = lume, colorB = lumePale, fade = Fade((0f, 1f), (0.5f, 0.8f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Poeira", kind = FxKind.Glow, material = FireMaterials.vapor, count = 6, life = new Vector2(0.25f, 0.5f), speed = new Vector2(0.1f, 0.4f) * s, size = new Vector2(0.025f, 0.05f) * s, turn = new Vector2(0f, 360f), radius = 0.02f * s, position = new Vector3(0f, 0f, -0.1f * s), colorA = new Color(0.75f, 0.85f, 0.95f, 0.22f), colorB = new Color(0.9f, 0.95f, 1f, 0.16f), grow = Curve((0f, 0.5f), (1f, 2.2f)), fade = Fade((0f, 0.8f), (1f, 0f)), layer = layer });
            return SaveMagic(root);
        }

        static GameObject QuarrelHit(BlenderModel shots)
        {
            GameObject root = Burst("ViroteCrava", 1f, 0);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = 14, life = new Vector2(0.12f, 0.36f), speed = new Vector2(2f, 6f), size = new Vector2(0.012f, 0.028f), shape = ParticleSystemShapeType.Cone, angle = 55f, radius = 0.02f, gravity = 1.2f, colorA = lume, colorB = Color.white, stretch = true, lengthScale = 2f, velocityScale = 0.03f, fade = Fade((0f, 1f), (1f, 0f)), collide = true, maxSize = 0.07f });
            Chips(at, PieceMesh(shots, "Lasca", "LumeLasca"), lumeGem, 3, new Vector2(1f, 3f), new Vector2(0.35f, 0.7f), new Vector2(0.4f, 0.8f), 50f, 0.03f);
            WeaponVfx.FlashLight(at, 4f, 1.8f, lume, 0.12f);
            return SaveMagic(root);
        }

        static GameObject QuarrelBurst(BlenderModel shots)
        {
            GameObject root = Burst("ViroteAbre", 2f, 0);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 2, life = new Vector2(0.14f, 0.24f), size = new Vector2(2.4f, 3.2f), turn = new Vector2(0f, 360f), radius = 0.02f, colorA = new Color(0.4f, 0.82f, 1f, 0.7f), colorB = new Color(0.9f, 0.99f, 1f, 0.7f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Bolha", kind = FxKind.Glow, material = ring, count = 2, life = new Vector2(0.4f, 0.55f), size = new Vector2(4.8f, 6.2f), radius = 0.001f, colorA = new Color(0.35f, 0.82f, 1f, 0.6f), colorB = new Color(0.75f, 0.97f, 1f, 0.4f), grow = Curve((0f, 0.04f), (0.35f, 0.74f), (1f, 1f)), fade = Fade((0f, 1f), (0.35f, 0.55f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Luz", kind = FxKind.Glow, material = FireMaterials.vapor, count = 12, life = new Vector2(0.45f, 0.9f), speed = new Vector2(0.6f, 2.4f), size = new Vector2(0.7f, 1.3f), turn = new Vector2(0f, 360f), radius = 0.35f, drag = 0.14f, dragSpeed = 0.3f, colorA = new Color(0.3f, 0.75f, 1f, 0.55f), colorB = new Color(0.65f, 0.95f, 1f, 0.45f), grow = Curve((0f, 0.4f), (0.3f, 1f), (1f, 1.5f)), fade = Fade((0f, 0f), (0.12f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Motas", kind = FxKind.Glow, material = FireMaterials.ember, count = 40, life = new Vector2(0.8f, 1.9f), speed = new Vector2(0.8f, 4.4f), size = new Vector2(0.024f, 0.064f), radius = 0.2f, rise = new Vector2(0.1f, 0.8f), noise = 0.9f, noiseScale = 0.7f, drag = 0.12f, dragSpeed = 0.4f, colorA = lume, colorB = lumePale, fade = Fade((0f, 1f), (0.5f, 0.85f), (1f, 0f)), maxSize = 0.035f });
            Chips(at, PieceMesh(shots, "Lasca", "LumeLasca"), lumeGem, 10, new Vector2(2f, 6.5f), new Vector2(0.5f, 1.2f), new Vector2(0.6f, 1.2f), 180f, 0.08f);
            FxParticles.Add(at, new FxSpec { name = "Distorce", kind = FxKind.Glow, material = FireMaterials.shock, count = 1, life = new Vector2(0.3f, 0.3f), size = new Vector2(6f, 6f), radius = 0.001f, grow = Curve((0f, 0.05f), (0.5f, 0.8f), (1f, 1f)), fade = Fade((0f, 0.8f), (0.6f, 0.4f), (1f, 0f)) });
            WeaponVfx.FlashLight(at, 13f, 7.5f, new Color(0.45f, 0.85f, 1f, 1f), 0.5f);
            return SaveMagic(root);
        }

        static StuckBolt StuckQuarrel(BlenderModel shots)
        {
            GameObject root = BuildKit.NewObject("ViroteCravado");
            GameObject shaftObject = BuildKit.NewObject("Haste", root.transform);
            BuildKit.AddMesh(shaftObject, PieceMesh(shots, "VirotePreso", "ViroteHaste"), candle, true);
            var bolt = root.AddComponent<StuckBolt>();
            bolt.shaft = shaftObject.transform;
            bolt.lifetime = MagicRules.quarrelFuse + 0.06f;
            bolt.shrinkSeconds = 0.05f;
            bolt.quiverSeconds = 0.3f;
            bolt.quiverDegrees = 4f;
            FxParticles.Add(shaftObject.transform, new FxSpec { name = "Acorda", kind = FxKind.Glow, material = FireMaterials.ember, position = new Vector3(0f, 0f, -0.1f), loop = true, play = true, world = false, rate = 22f, life = new Vector2(0.16f, 0.24f), size = new Vector2(0.35f, 0.75f), radius = 0.0001f, turn = new Vector2(0f, 360f), colorA = new Color(0.3f, 0.78f, 1f, 0.5f), colorB = new Color(0.7f, 0.96f, 1f, 0.6f), fade = Fade((0f, 0f), (0.4f, 1f), (1f, 0f)) });
            FxParticles.Add(shaftObject.transform, new FxSpec { name = "Puxa", kind = FxKind.Glow, material = FireMaterials.spark, position = new Vector3(0f, 0f, -0.1f), loop = true, play = true, world = false, rate = 60f, life = new Vector2(0.2f, 0.3f), speed = new Vector2(-4f, -3f), size = new Vector2(0.012f, 0.028f), radius = 0.95f, thickness = 0.15f, stretch = true, lengthScale = 2.2f, velocityScale = 0.03f, colorA = lume, colorB = Color.white, fade = Fade((0f, 0f), (0.3f, 1f), (1f, 0f)) });
            Lamp(shaftObject.transform, 0, new Vector3(0f, 0.05f, -0.3f), lume, 5f, 2f);
            return SaveMagic(root).GetComponent<StuckBolt>();
        }

        static GameObject ShardHit(BlenderModel shots, string name, float s, bool sticks)
        {
            GameObject root = Burst(name, 0.8f, 0);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 1, life = new Vector2(0.05f, 0.09f), size = new Vector2(0.26f, 0.4f) * s, turn = new Vector2(0f, 360f), radius = 0.001f, position = new Vector3(0f, 0f, 0.04f), colorA = new Color(1f, 0.42f, 0.82f, 0.6f), colorB = new Color(1f, 0.85f, 0.97f, 0.55f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Faiscas", kind = FxKind.Glow, material = FireMaterials.spark, count = Mathf.RoundToInt(8 * s), life = new Vector2(0.12f, 0.32f), speed = new Vector2(1.6f, 5.5f), size = new Vector2(0.01f, 0.022f), shape = ParticleSystemShapeType.Cone, angle = 58f, radius = 0.02f, gravity = 1.1f, colorA = rose, colorB = Color.white, stretch = true, lengthScale = 2f, velocityScale = 0.03f, fade = Fade((0f, 1f), (1f, 0f)), maxSize = 0.06f });
            if (sticks) Chips(at, PieceMesh(shots, "LascaRosa", "GeodoLasca"), roseGem, 2, new Vector2(1f, 3f), new Vector2(0.28f, 0.6f), new Vector2(0.35f, 0.7f), 60f, 0.02f);
            return SaveMagic(root);
        }

        static GameObject ShardFlash(BlenderModel shots, bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            float s = view ? 1f : 4.4f;
            GameObject root = Burst(view ? "ArcabuzDisparoOlho" : "ArcabuzDisparoMundo", 1.4f, layer);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, world = false, count = 2, life = new Vector2(0.05f, 0.09f), size = new Vector2(0.28f, 0.4f) * s, turn = new Vector2(0f, 360f), radius = 0.001f, colorA = new Color(1f, 0.42f, 0.8f, 0.75f), colorB = new Color(1f, 0.88f, 0.98f, 0.7f), fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Jatos", kind = FxKind.Glow, material = FireMaterials.spark, world = false, count = 30, life = new Vector2(0.07f, 0.24f), speed = new Vector2(1f, 4f) * s, size = new Vector2(0.006f, 0.014f) * s, shape = ParticleSystemShapeType.Cone, angle = 34f, radius = 0.045f * s, colorA = rose, colorB = Color.white, stretch = true, lengthScale = 3.4f, velocityScale = 0.035f, fade = Fade((0f, 1f), (1f, 0f)), layer = layer });
            Flat(FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, world = false, count = 1, life = new Vector2(0.16f, 0.2f), size = new Vector2(0.3f, 0.36f) * s, radius = 0.001f, position = new Vector3(0f, 0f, 0.02f), colorA = new Color(1f, 0.5f, 0.85f, 0.6f), colorB = new Color(1f, 0.85f, 0.97f, 0.5f), grow = Curve((0f, 0.2f), (0.4f, 0.78f), (1f, 1f)), fade = Fade((0f, 1f), (0.4f, 0.6f), (1f, 0f)), layer = layer }));
            FxParticles.Add(at, new FxSpec { name = "Po", kind = FxKind.Glow, material = FireMaterials.ember, count = 26, life = new Vector2(0.35f, 0.9f), speed = new Vector2(0.3f, 1.7f) * s, size = new Vector2(0.004f, 0.0095f) * s, shape = ParticleSystemShapeType.Cone, angle = 40f, radius = 0.04f * s, drag = 0.09f, dragSpeed = 0.2f, rise = new Vector2(-0.05f, 0.12f), colorA = rose, colorB = rosePale, fade = Fade((0f, 1f), (0.5f, 0.8f), (1f, 0f)), layer = layer });
            FxParticles.Add(at, new FxSpec { name = "Bruma", kind = FxKind.Glow, material = FireMaterials.vapor, count = 10, life = new Vector2(0.4f, 0.8f), speed = new Vector2(0.2f, 0.9f) * s, size = new Vector2(0.05f, 0.09f) * s, turn = new Vector2(0f, 360f), shape = ParticleSystemShapeType.Cone, angle = 30f, radius = 0.03f * s, drag = 0.1f, dragSpeed = 0.15f, colorA = new Color(0.95f, 0.55f, 0.85f, 0.4f), colorB = new Color(0.8f, 0.6f, 1f, 0.3f), grow = Curve((0f, 0.5f), (1f, 2.6f)), fade = Fade((0f, 0.9f), (1f, 0f)), layer = layer });
            WeaponVfx.FlashLight(at, 12f, 5.5f, new Color(1f, 0.5f, 0.86f, 1f), 0.13f);
            return SaveMagic(root);
        }

        static MagicSigil SigilOn(Transform parent, string name, bool flat)
        {
            GameObject root = BuildKit.NewObject(name, parent);
            Renderer body = Fixed(root.transform, "Desenho", flat ? plate : cube, flat ? sigilFlat : sigilBox, Vector3.zero, true, 0);
            body.receiveShadows = false;
            var sigil = root.AddComponent<MagicSigil>();
            sigil.body = body;
            return parent != null ? sigil : SaveMagic(root).GetComponent<MagicSigil>();
        }

        static Light Halo()
        {
            GameObject root = BuildKit.NewObject("LuzDeQuemSegura");
            var light = root.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = lume;
            light.range = 9f;
            light.intensity = 1f;
            light.shadows = LightShadows.None;
            light.enabled = false;
            return SaveMagic(root).GetComponent<Light>();
        }

        static MagicMeteor Meteor(BlenderModel shots)
        {
            GameObject root = BuildKit.NewObject("QuedaDoTeto");
            Transform at = root.transform;
            var meteor = root.AddComponent<MagicMeteor>();
            meteor.radius = meteorReach;
            meteor.ground = SigilOn(at, "SigiloChao", false);
            meteor.sky = Holder(at, "Alto", Vector3.zero, 0);
            meteor.skyMark = SigilOn(meteor.sky, "SigiloAlto", true);
            meteor.rock = Holder(at, "Cristal", Vector3.zero, 0);
            Fixed(meteor.rock, "Pedra", PieceMesh(shots, "Meteoro", "QuedaCristal"), greatGem, Vector3.zero, false, 0);
            Fixed(meteor.rock, "Crosta", PieceMesh(shots, "MeteoroPedra", "QuedaCrosta"), candle, Vector3.zero, false, 0);
            meteor.crown = Holder(at, "Broto", Vector3.zero, 0);
            Renderer sprout = Fixed(meteor.crown, "Cristais", PieceMesh(shots, "Broto", "QuedaBroto"), greatGem, Vector3.zero, false, 0);
            sprout.transform.localScale = new Vector3(1.75f, 2.15f, 1.75f);
            meteor.column = Fixed(at, "Coluna", tube, shaft, Vector3.zero, true, 0);
            meteor.trail = Wake(meteor.rock, 0.3f, 1.5f, new Color(0.35f, 0.8f, 1f, 0.75f), 0.25f);
            meteor.trail.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            ParticleSystem gather = FxParticles.Add(meteor.sky, new FxSpec { name = "Junta", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, rate = 90f, life = new Vector2(0.3f, 0.5f), speed = new Vector2(-6.4f, -5f), size = new Vector2(0.03f, 0.075f), radius = 2.8f, thickness = 0.2f, stretch = true, lengthScale = 2.4f, velocityScale = 0.03f, colorA = lume, colorB = Color.white, fade = Fade((0f, 0f), (0.3f, 1f), (1f, 0f)) });
            ParticleSystem crumbs = Chips(meteor.sky, PieceMesh(shots, "Lasca", "LumeLasca"), lumeGem, 0, new Vector2(0.2f, 1.2f), new Vector2(0.6f, 1.6f), new Vector2(0.8f, 1.6f), 180f, 1.6f);
            ParticleSystem.EmissionModule falls = crumbs.emission;
            falls.rateOverTime = 18f;
            ParticleSystem.MainModule loose = crumbs.main;
            loose.loop = true;
            loose.maxParticles = 40;
            ParticleSystem halo = Aura(meteor.rock, Vector3.zero, 4.4f, lume, 0.3f, 0);
            meteor.birth = new[] { gather, crumbs, halo };
            ParticleSystem shed = FxParticles.Add(meteor.rock, new FxSpec { name = "Solta", kind = FxKind.Glow, material = FireMaterials.ember, loop = true, rate = 90f, ratePerMeter = 3f, limit = 260, life = new Vector2(0.4f, 1.1f), speed = new Vector2(0.3f, 1.6f), size = new Vector2(0.04f, 0.12f), radius = 0.55f, noise = 0.7f, noiseScale = 0.7f, colorA = lume, colorB = lumePale, fade = Fade((0f, 1f), (0.5f, 0.75f), (1f, 0f)), maxSize = 0.05f });
            meteor.falling = new[] { shed };
            meteor.lamp = Lamp(at, 0, Vector3.zero, new Color(0.42f, 0.82f, 1f, 1f), 12f, 4f);
            meteor.blast = MeteorBlast(shots);
            return SaveMagic(root).GetComponent<MagicMeteor>();
        }

        static GameObject MeteorBlast(BlenderModel shots)
        {
            GameObject root = Burst("QuedaBate", 3.2f, 0);
            Transform at = root.transform;
            var upright = new Vector3(-90f, 0f, 0f);
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 2, life = new Vector2(0.12f, 0.22f), size = new Vector2(5f, 6.8f), turn = new Vector2(0f, 360f), radius = 0.05f, position = new Vector3(0f, 1f, 0f), colorA = new Color(0.36f, 0.8f, 1f, 0.75f), colorB = new Color(0.9f, 0.99f, 1f, 0.75f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, count = 2, life = new Vector2(0.38f, 0.56f), size = new Vector2(8.6f, 11.6f), flat = true, radius = 0.001f, position = new Vector3(0f, 0.16f, 0f), colorA = new Color(0.34f, 0.8f, 1f, 0.8f), colorB = new Color(0.78f, 0.97f, 1f, 0.6f), grow = Curve((0f, 0.05f), (0.35f, 0.74f), (1f, 1f)), fade = Fade((0f, 1f), (0.35f, 0.6f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Distorce", kind = FxKind.Glow, material = FireMaterials.shock, count = 1, life = new Vector2(0.36f, 0.36f), size = new Vector2(10f, 10f), radius = 0.001f, position = new Vector3(0f, 0.8f, 0f), grow = Curve((0f, 0.05f), (0.5f, 0.8f), (1f, 1f)), fade = Fade((0f, 1f), (0.6f, 0.5f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Jorro", kind = FxKind.Glow, material = FireMaterials.spark, count = 56, life = new Vector2(0.35f, 1f), speed = new Vector2(5f, 17f), size = new Vector2(0.04f, 0.1f), shape = ParticleSystemShapeType.Cone, angle = 52f, radius = 0.7f, shapeTurn = upright, gravity = 1.6f, colorA = lume, colorB = Color.white, stretch = true, lengthScale = 2.6f, velocityScale = 0.035f, fade = Fade((0f, 1f), (0.6f, 0.9f), (1f, 0f)), collide = true, bounce = 0.35f, maxSize = 0.12f });
            FxParticles.Add(at, new FxSpec { name = "Lascas", kind = FxKind.Chunk, material = greatGem, mesh = PieceMesh(shots, "Lasca", "LumeLasca"), count = 26, life = new Vector2(1.1f, 2.4f), speed = new Vector2(3f, 10f), size = new Vector2(1.4f, 4.2f), shape = ParticleSystemShapeType.Cone, angle = 50f, radius = 0.8f, shapeTurn = upright, gravity = 1.7f, spin = new Vector2(-520f, 520f), grow = Curve((0f, 1f), (0.8f, 1f), (1f, 0f)), collide = true, bounce = 0.36f });
            FxParticles.Add(at, new FxSpec { name = "Poeira", kind = FxKind.Volume, material = FireMaterials.dust, count = 16, life = new Vector2(0.9f, 2f), speed = new Vector2(3f, 7.5f), size = new Vector2(1.3f, 2.2f), turn = new Vector2(0f, 360f), mirror = true, shape = ParticleSystemShapeType.Circle, radius = 0.8f, shapeTurn = upright, position = new Vector3(0f, 0.35f, 0f), drag = 0.16f, dragSpeed = 0.5f, rise = new Vector2(0.2f, 0.9f), colorA = new Color(0.36f, 0.42f, 0.5f, 1f), colorB = new Color(0.52f, 0.6f, 0.68f, 1f), fade = Fade((0f, 0f), (0.08f, 0.66f), (0.5f, 0.4f), (1f, 0f)), grow = Curve((0f, 0.4f), (0.4f, 1.2f), (1f, 1.9f)), fudge = 3f });
            FxParticles.Add(at, new FxSpec { name = "Bruma", kind = FxKind.Glow, material = FireMaterials.vapor, count = 14, life = new Vector2(0.7f, 1.5f), speed = new Vector2(0.8f, 3f), size = new Vector2(1.6f, 2.8f), turn = new Vector2(0f, 360f), radius = 0.9f, position = new Vector3(0f, 0.7f, 0f), drag = 0.12f, dragSpeed = 0.3f, rise = new Vector2(0.1f, 0.7f), colorA = new Color(0.26f, 0.7f, 1f, 0.5f), colorB = new Color(0.5f, 0.9f, 1f, 0.4f), grow = Curve((0f, 0.4f), (0.3f, 1f), (1f, 1.6f)), fade = Fade((0f, 0f), (0.1f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Motas", kind = FxKind.Glow, material = FireMaterials.ember, count = 70, life = new Vector2(1.2f, 2.9f), speed = new Vector2(0.5f, 5f), size = new Vector2(0.03f, 0.085f), radius = 1.4f, position = new Vector3(0f, 0.6f, 0f), rise = new Vector2(0.2f, 1.6f), noise = 1.1f, noiseScale = 0.5f, drag = 0.1f, dragSpeed = 0.5f, colorA = lume, colorB = lumePale, fade = Fade((0f, 1f), (0.5f, 0.85f), (1f, 0f)), maxSize = 0.03f });
            return SaveMagic(root);
        }

        static MagicPit Pit()
        {
            BlenderModel model = BlenderModel.Load("MAGIA/cetro_vazio");
            GameObject root = BuildKit.NewObject("PocoDoVazio");
            Transform at = root.transform;
            var pit = root.AddComponent<MagicPit>();
            pit.size = 0.95f;
            Renderer lens = HoleOn(at, false, 0);
            Transform tilt = Holder(at, "Eixo", Vector3.zero, 0);
            tilt.localRotation = Quaternion.Euler(16f, 0f, 9f);
            Renderer disc = DiscOn(tilt, false, 0);
            Transform hub = Holder(at, "Pedras", Vector3.zero, 0);
            for (int i = 0; i < 2; i++)
            {
                Renderer rocks = Fixed(hub, "Volta" + i, PieceMesh(model, "Fragmentos", "VazioFragmentos"), candle, Vector3.zero, false, 0);
                rocks.transform.localScale = Vector3.one * (i == 0 ? 21f : 32f);
                rocks.transform.localRotation = Quaternion.Euler(i == 0 ? 14f : -20f, i * 71f, i == 0 ? -10f : 12f);
            }
            pit.lens = lens.transform;
            pit.lensRenderer = lens;
            pit.disc = disc.transform;
            pit.discRenderer = disc;
            pit.debris = hub;
            pit.ground = SigilOn(at, "SigiloChao", false);
            ParticleSystem streaks = FxParticles.Add(at, new FxSpec { name = "Riscos", kind = FxKind.Glow, material = FireMaterials.spark, loop = true, rate = 130f, life = new Vector2(0.4f, 0.62f), speed = new Vector2(-10.5f, -7.5f), size = new Vector2(0.03f, 0.08f), radius = 5.4f, thickness = 0.3f, stretch = true, lengthScale = 2.6f, velocityScale = 0.05f, colorA = abyss, colorB = abyssPale, fade = Fade((0f, 0f), (0.35f, 1f), (0.9f, 1f), (1f, 0f)), maxSize = 0.12f });
            ParticleSystem dust = FxParticles.Add(at, new FxSpec { name = "Arrasta", kind = FxKind.Glow, material = FireMaterials.vapor, loop = true, rate = 26f, life = new Vector2(0.6f, 0.9f), speed = new Vector2(-6f, -4f), size = new Vector2(0.9f, 1.7f), turn = new Vector2(0f, 360f), shape = ParticleSystemShapeType.Circle, radius = 4.8f, thickness = 0.3f, shapeTurn = new Vector3(-90f, 0f, 0f), position = new Vector3(0f, -0.9f, 0f), rise = new Vector2(0.4f, 1.3f), colorA = new Color(0.4f, 0.24f, 0.75f, 0.35f), colorB = new Color(0.62f, 0.5f, 0.95f, 0.3f), grow = Curve((0f, 1.2f), (1f, 0.2f)), fade = Fade((0f, 0f), (0.3f, 1f), (0.8f, 0.8f), (1f, 0f)) });
            ParticleSystem halo = Aura(at, Vector3.zero, 6.4f, abyss, 0.26f, 0);
            pit.flow = new[] { streaks, dust, halo };
            pit.lamp = Lamp(at, 0, new Vector3(0f, 0.4f, 0f), new Color(0.62f, 0.4f, 1f, 1f), 15f, 3f);
            pit.voice = Voice(at, 0, SfxId.VoidPull, 1f, false);
            pit.voice.range = 50f;
            pit.blast = PitBlast();
            return SaveMagic(root).GetComponent<MagicPit>();
        }

        static GameObject PitBlast()
        {
            GameObject root = Burst("VazioFecha", 2.4f, 0);
            Transform at = root.transform;
            FxParticles.Add(at, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = FireMaterials.flash, count = 2, life = new Vector2(0.1f, 0.2f), size = new Vector2(4.4f, 6f), turn = new Vector2(0f, 360f), radius = 0.02f, colorA = new Color(0.6f, 0.34f, 1f, 0.8f), colorB = new Color(0.95f, 0.88f, 1f, 0.8f), fade = Fade((0f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Onda", kind = FxKind.Glow, material = ring, count = 2, life = new Vector2(0.34f, 0.5f), size = new Vector2(6.4f, 8.4f), radius = 0.001f, colorA = new Color(0.55f, 0.28f, 1f, 0.75f), colorB = new Color(0.9f, 0.76f, 1f, 0.55f), grow = Curve((0f, 0.04f), (0.35f, 0.75f), (1f, 1f)), fade = Fade((0f, 1f), (0.35f, 0.6f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Distorce", kind = FxKind.Glow, material = FireMaterials.shock, count = 1, life = new Vector2(0.4f, 0.4f), size = new Vector2(10f, 10f), radius = 0.001f, grow = Curve((0f, 0.05f), (0.5f, 0.8f), (1f, 1f)), fade = Fade((0f, 1f), (0.6f, 0.5f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Jorro", kind = FxKind.Glow, material = FireMaterials.spark, count = 60, life = new Vector2(0.25f, 0.8f), speed = new Vector2(5f, 18f), size = new Vector2(0.035f, 0.085f), radius = 0.2f, gravity = 0.5f, drag = 0.05f, colorA = abyss, colorB = Color.white, stretch = true, lengthScale = 2.8f, velocityScale = 0.035f, fade = Fade((0f, 1f), (0.6f, 0.9f), (1f, 0f)), maxSize = 0.12f });
            FxParticles.Add(at, new FxSpec { name = "Bruma", kind = FxKind.Glow, material = FireMaterials.vapor, count = 16, life = new Vector2(0.6f, 1.4f), speed = new Vector2(1f, 4.4f), size = new Vector2(1.2f, 2.3f), turn = new Vector2(0f, 360f), radius = 0.4f, drag = 0.14f, dragSpeed = 0.3f, colorA = new Color(0.45f, 0.2f, 1f, 0.5f), colorB = new Color(0.7f, 0.5f, 1f, 0.4f), grow = Curve((0f, 0.4f), (0.3f, 1f), (1f, 1.6f)), fade = Fade((0f, 0f), (0.1f, 1f), (1f, 0f)) });
            FxParticles.Add(at, new FxSpec { name = "Motas", kind = FxKind.Glow, material = FireMaterials.ember, count = 50, life = new Vector2(0.9f, 2.2f), speed = new Vector2(0.6f, 5f), size = new Vector2(0.026f, 0.07f), radius = 0.5f, rise = new Vector2(-0.2f, 0.7f), noise = 1f, noiseScale = 0.6f, drag = 0.1f, dragSpeed = 0.4f, colorA = abyss, colorB = abyssPale, fade = Fade((0f, 1f), (0.5f, 0.85f), (1f, 0f)), maxSize = 0.03f });
            WeaponVfx.FlashLight(at, 15f, 9f, new Color(0.66f, 0.42f, 1f, 1f), 0.34f);
            return SaveMagic(root);
        }
    }
}
