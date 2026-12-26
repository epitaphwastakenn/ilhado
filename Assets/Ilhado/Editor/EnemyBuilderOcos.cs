using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const string hollowMeshes = meshFolder + "/Ocos";
        const string hollowMaterials = AssetPaths.materials + "/Fx";
        const string hollowMap = "abismo";

        static readonly Color hollowPale = new Color(0.82f, 0.98f, 1f, 1f);
        static readonly Color hollowCyan = new Color(0.36f, 0.86f, 1f, 1f);
        static readonly Color lumeBlue = new Color(0.16f, 0.46f, 1f, 1f);
        static readonly Color steelSpark = new Color(1f, 0.82f, 0.5f, 1f);
        static readonly string[] hollowPieces = { "quadril", "tronco", "peito", "ombreiraE", "ombreiraD", "bracoE", "bracoD", "antebracoE", "antebracoD", "maoE", "maoD", "coxaE", "coxaD", "canelaE", "canelaD", "peE", "peD", "cabeca", "arma", "escudo", "haste", "arco", "besta" };

        static Material hollowGlow;
        static Material hollowEdge;
        static Material hollowFade;
        static Material hollowFlame;
        static Material hollowTrail;
        static GameObject hollowHit;
        static GameObject hollowBurst;
        static GameObject hollowClang;
        static GameObject hollowSoul;
        static GameObject hollowBold;
        static GameObject hollowQuake;

        public static void RunOcos()
        {
            lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            eyeMaterial = BuildKit.Load<Material>(AssetPaths.eyeMaterial);
            flash = BuildKit.Load<Material>(AssetPaths.flashMaterial);
            particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            BuildKit.EnsureFolder(meshFolder);
            BuildKit.EnsureFolder(vfxFolder);
            BuildKit.EnsureFolder(enemyFolder);
            ScanItems();
            BuildSharedVfx();
            BuildOcos();
            AssetDatabase.SaveAssets();
        }

        static void BuildOcos()
        {
            BuildKit.EnsureFolder(hollowMeshes);
            HollowMaterials();
            HollowEffects();
            foreach (System.Action build in new System.Action[] { BuildArmaduraOca, BuildLanceiroOco, BuildArqueiroOco, BuildCapitaoOco })
            {
                try
                {
                    build();
                }
                catch (System.Exception error)
                {
                    Debug.LogException(error);
                }
            }
        }

        static Material HollowShader(string shaderName, string name)
        {
            Shader shader = Shader.Find(shaderName);
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader ausente: " + shaderName);
            return new Material(shader) { name = name };
        }

        static void HollowMaterials()
        {
            var shine = new Material(glow) { name = "OcoBrilho" };
            shine.SetColor("_BaseColor", new Color(0.06f, 0.06f, 0.06f, 1f));
            shine.SetColor("_EmissionColor", new Color(0.62f, 1.3f, 1.75f, 1f));
            hollowGlow = BuildKit.SaveAsset(shine, AssetPaths.materials + "/OcoBrilho.mat");
            var edge = new Material(glow) { name = "OcoFio" };
            edge.SetColor("_BaseColor", new Color(0.08f, 0.08f, 0.08f, 1f));
            edge.SetColor("_EmissionColor", new Color(0.85f, 1.5f, 1.9f, 1f));
            hollowEdge = BuildKit.SaveAsset(edge, AssetPaths.materials + "/OcoFio.mat");
            Material fade = HollowShader("Ilhado/LumeFade", "LumeFade");
            fade.SetTexture("_BaseMap", BuildKit.Load<Texture2D>(AssetPaths.paletteTexture));
            hollowFade = BuildKit.SaveAsset(fade, hollowMaterials + "/LumeFade.mat");
            Material flame = HollowShader("Ilhado/LumeFlame", "LumeFlame");
            flame.SetTexture("_Map", FxTextures.flame);
            flame.SetFloat("_GlowCover", 3.4f);
            flame.SetFloat("_GlowGain", 1.35f);
            flame.SetFloat("_Smoke", 0.05f);
            flame.SetFloat("_Softness", 0.03f);
            flame.SetFloat("_Ahead", 0f);
            flame.SetFloat("_NearFrom", 0.1f);
            flame.SetFloat("_NearTo", 0.35f);
            hollowFlame = BuildKit.SaveAsset(flame, hollowMaterials + "/LumeFlame.mat");
            var texture = new Texture2D(4, 32, TextureFormat.RGBA32, false);
            for (int y = 0; y < 32; y++)
            {
                float side = Mathf.Abs((y + 0.5f) / 16f - 1f);
                float value = Mathf.Pow(1f - side, 1.6f);
                for (int x = 0; x < 4; x++) texture.SetPixel(x, y, new Color(1f, 1f, 1f, value));
            }
            texture.Apply();
            const string path = "Assets/Ilhado/Art/Fx/OcoRastro.png";
            BuildKit.SavePng(texture, path, false, Vector4.zero);
            Object.DestroyImmediate(texture);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
            Material trail = HollowShader("Ilhado/FxGlow", "OcoRastro");
            trail.SetTexture("_Map", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            trail.SetFloat("_Intensity", 2.6f);
            trail.SetFloat("_Cover", 0.12f);
            trail.SetFloat("_Softness", 0f);
            hollowTrail = BuildKit.SaveAsset(trail, hollowMaterials + "/OcoRastro.mat");
        }

        static FxSpec LumeFlameSpec(string name, Vector2 size, Vector2 life, float rate, float radius)
        {
            return new FxSpec
            {
                name = name,
                kind = FxKind.Flame,
                material = hollowFlame,
                loop = true,
                rate = rate,
                life = life,
                size = size,
                aspect = 2f,
                mirror = true,
                shape = ParticleSystemShapeType.Circle,
                shapeTurn = new Vector3(-90f, 0f, 0f),
                radius = radius,
                frameRate = 30f,
                startFrame = new Vector2(0f, 1f),
                fade = FxParticles.Alpha((0f, 0f), (0.16f, 1f), (0.62f, 0.9f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.5f), (0.28f, 1f), (1f, 0.8f)),
                erode = FxParticles.Curve((0f, 0.04f), (0.5f, 0f), (1f, 0.25f)),
                upright = true,
                rooted = true,
                play = true
            };
        }

        static void LumeSparks(Transform parent, string name, int count, Vector2 speed, Vector2 size, float life, float radius, float gravity, Color a, Color b, float angle = 0f)
        {
            FxParticles.Add(parent, new FxSpec { name = name, kind = FxKind.Glow, material = AlienFx("FxSparkHot"), count = count, life = new Vector2(life * 0.45f, life), speed = speed, size = size, colorA = a, colorB = b, gravity = gravity, drag = 0.08f, dragSpeed = 1.5f, shape = angle > 0f ? ParticleSystemShapeType.Cone : ParticleSystemShapeType.Sphere, angle = angle, radius = radius, stretch = true, lengthScale = 2f, velocityScale = 0.045f, fade = FxParticles.Alpha((0f, 1f), (0.6f, 0.8f), (1f, 0f)), maxSize = 0.08f });
        }

        static void LumeMotes(Transform parent, string name, int count, float rate, Vector2 rise, Vector2 size, Vector2 life, float radius, float noise)
        {
            FxParticles.Add(parent, new FxSpec { name = name, kind = FxKind.Glow, material = AlienFx("FxEmberHot"), count = count, rate = rate, duration = 0.6f, life = life, speed = new Vector2(0.05f, 0.5f), size = size, colorA = hollowPale, colorB = hollowCyan, radius = radius, rise = rise, noise = noise, noiseScale = 0.8f, noiseSpeed = 0.7f, fade = FxParticles.Alpha((0f, 0f), (0.12f, 1f), (0.6f, 0.8f), (1f, 0f)), maxSize = 0.05f });
        }

        static void LumeRing(Transform parent, string name, float from, float to, float life, float alpha, Color tone, float delay = 0f)
        {
            FxParticles.Add(parent, new FxSpec { name = name, kind = FxKind.Glow, material = AlienFx("FxAnel"), count = 1, delay = delay, life = new Vector2(life, life), size = new Vector2(to, to), turn = new Vector2(0f, 360f), colorA = new Color(tone.r, tone.g, tone.b, alpha), colorB = new Color(tone.r, tone.g, tone.b, alpha), radius = 0.001f, flat = true, grow = FxParticles.Curve((0f, from / to), (0.35f, 0.75f), (1f, 1f)), fade = FxParticles.Alpha((0f, 0f), (0.08f, 1f), (0.55f, 0.7f), (1f, 0f)), maxSize = 4f });
        }

        static void LumeGlare(Transform parent, float size, float life, float alpha, Color tone)
        {
            FxParticles.Add(parent, new FxSpec { name = "Clarao", kind = FxKind.Glow, material = AlienFx("FxFlash"), count = 1, life = new Vector2(life, life), size = new Vector2(size, size), turn = new Vector2(0f, 360f), colorA = new Color(tone.r, tone.g, tone.b, alpha), colorB = new Color(tone.r, tone.g, tone.b, alpha), radius = 0.001f, fade = FxParticles.Alpha((0f, 1f), (0.3f, 0.7f), (1f, 0f)), maxSize = 1f });
        }

        static void LumeFlash(Transform parent, Vector3 position, float range, float peak, float seconds, Color tone)
        {
            GameObject lamp = BuildKit.NewObject("Luz", parent);
            lamp.transform.localPosition = position;
            var light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = tone;
            light.range = range;
            light.intensity = peak;
            light.shadows = LightShadows.None;
            var flash = lamp.AddComponent<LightFlash>();
            flash.target = light;
            flash.lifetime = seconds;
            flash.peakIntensity = peak;
            flash.baseRange = range;
        }

        static Light LumeLamp(Transform parent, Vector3 position, float range, float power)
        {
            GameObject holder = BuildKit.NewObject("LuzDoLume", parent, parent.gameObject.layer);
            holder.transform.localPosition = position;
            var light = holder.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = hollowCyan;
            light.range = range;
            light.intensity = power;
            light.shadows = LightShadows.None;
            return light;
        }

        static void HollowEffects()
        {
            GameObject hit = BuildKit.NewObject("OcoAcerto");
            LumeSparks(hit.transform, "Aco", 8, new Vector2(2f, 6f), new Vector2(0.018f, 0.04f), 0.32f, 0.03f, 1.2f, steelSpark, Color.white, 38f);
            LumeSparks(hit.transform, "Lume", 5, new Vector2(1f, 3f), new Vector2(0.025f, 0.05f), 0.4f, 0.05f, 0.1f, hollowPale, hollowCyan);
            LumeGlare(hit.transform, 0.35f, 0.08f, 0.7f, hollowPale);
            hollowHit = SaveVfx(hit, 0.6f);

            GameObject burst = BuildKit.NewObject("OcoDesmonta");
            LumeGlare(burst.transform, 2.1f, 0.2f, 0.9f, hollowCyan);
            LumeSparks(burst.transform, "Faiscas", 26, new Vector2(1.5f, 6.5f), new Vector2(0.03f, 0.075f), 0.8f, 0.25f, 0.6f, hollowPale, hollowCyan);
            LumeMotes(burst.transform, "Fagulhas", 14, 0f, new Vector2(0.3f, 1.4f), new Vector2(0.03f, 0.06f), new Vector2(0.8f, 1.9f), 0.4f, 0.8f);
            LumeFlash(burst.transform, Vector3.up * 0.2f, 7f, 3.4f, 0.3f, hollowCyan);
            hollowBurst = SaveVfx(burst, 1.9f);

            GameObject clang = BuildKit.NewObject("OcoEscudo");
            LumeGlare(clang.transform, 0.62f, 0.09f, 0.95f, steelSpark);
            LumeSparks(clang.transform, "Aco", 14, new Vector2(2.5f, 8f), new Vector2(0.018f, 0.045f), 0.4f, 0.03f, 1.6f, steelSpark, Color.white, 52f);
            hollowClang = SaveVfx(clang, 0.6f);

            GameObject soul = BuildKit.NewObject("OcoAlma");
            FxSpec wisp = LumeFlameSpec("Chama", new Vector2(0.22f, 0.34f), new Vector2(0.5f, 0.9f), 26f, 0.05f);
            wisp.loop = false;
            wisp.duration = 0.7f;
            wisp.rise = new Vector2(1.2f, 2.6f);
            wisp.world = true;
            FxParticles.Add(soul.transform, wisp);
            LumeMotes(soul.transform, "Fagulhas", 12, 20f, new Vector2(1f, 3.2f), new Vector2(0.03f, 0.07f), new Vector2(0.9f, 2.2f), 0.12f, 0.7f);
            LumeFlash(soul.transform, Vector3.up * 0.4f, 6f, 2.2f, 0.7f, hollowCyan);
            hollowSoul = SaveVfx(soul, 2.4f);

            GameObject bold = BuildKit.NewObject("OcoCoragem");
            LumeMotes(bold.transform, "Fagulhas", 16, 18f, new Vector2(0.8f, 2f), new Vector2(0.03f, 0.065f), new Vector2(0.6f, 1.3f), 0.45f, 0.4f);
            LumeGlare(bold.transform, 1.5f, 0.3f, 0.6f, hollowCyan);
            hollowBold = SaveVfx(bold, 1.4f);

            GameObject quake = Burst("OcoPancada", 0.8f, 20, 3.2f, 0.16f, Swatch.StoneDust, Swatch.CastleStoneDark, 1.1f, 78f, 0.6f);
            AddBits(quake, Swatch.CastleStone, Swatch.CastleStoneDark, 9, 0.09f, 3.4f);
            LumeRing(quake.transform, "Onda", 0.3f, 2.1f, 0.3f, 0.8f, hollowCyan);
            LumeFlash(quake.transform, Vector3.up * 0.3f, 6f, 2.4f, 0.22f, hollowCyan);
            hollowQuake = SaveVfx(quake, 0.9f);
        }

        static Dictionary<string, Transform> AddHollow(Enemy enemy, string file, float scale, string chest)
        {
            BlenderModel model = BlenderModel.Load("BICHOS/" + file);
            GameObject visual = BuildKit.NewObject("Visual", enemy.transform, Layers.enemy);
            visual.transform.localScale = Vector3.one * scale;
            var bones = new Dictionary<string, Transform>();
            var pivots = new Dictionary<string, Vector3>();
            var parents = new Dictionary<string, string>();
            var order = new List<Transform>();
            var low = new List<bool>();
            foreach (BlenderPart part in model.parts)
            {
                if (!part.name.StartsWith("osso;")) continue;
                string name = part.name.Substring(5);
                bool child = part.parent.StartsWith("osso;");
                string parent = child ? part.parent.Substring(5) : null;
                GameObject bone = BuildKit.NewObject(name, child ? bones[parent] : visual.transform, Layers.enemy);
                bone.transform.localPosition = part.pivot - (child ? pivots[parent] : Vector3.zero);
                bones[name] = bone.transform;
                pivots[name] = part.pivot;
                parents[name] = parent;
                order.Add(bone.transform);
                low.Add(name == "quadril" || name == "peE" || name == "peD" || name.StartsWith("coxa") || name.StartsWith("canela") || name.StartsWith("fralda") || name.StartsWith("tab"));
            }
            var body = enemy.gameObject.AddComponent<AlienBody>();
            body.motion = AssetDatabase.LoadAssetAtPath<TextAsset>(BlenderModel.folder + "/BICHOS/" + file + "_anima.bytes");
            if (body.motion == null) throw new FileNotFoundException("Animação ausente: " + file);
            body.bones = order.ToArray();
            body.lower = low.ToArray();
            body.hips = bones["quadril"];
            body.waist = bones["tronco"];
            body.idleClip = "vigilia";
            body.walkClip = "ronda";
            body.runClip = "correr";
            var gear = enemy.gameObject.AddComponent<HollowGear>();
            gear.fade = hollowFade;
            gear.skull = bones["cabeca"];
            gear.arm = bones.TryGetValue("escudo", out Transform arm) ? arm : null;
            var letters = new List<string>();
            var looks = new List<AlienBody.Look>();
            var suits = new List<HollowGear.Suit>();
            var shines = new List<Renderer>();
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length == 0) continue;
                string[] fields = part.name.Split(';');
                string kind = fields[0];
                int index = letters.IndexOf(fields[1]);
                if (index < 0)
                {
                    index = letters.Count;
                    letters.Add(fields[1]);
                    looks.Add(new AlienBody.Look { name = fields[1] });
                    suits.Add(new HollowGear.Suit());
                }
                bool bright = kind.StartsWith("brilho") || kind == "fio";
                Mesh mesh = HollowSkin(part, pivots, hollowMeshes + "/" + file + "_" + fields[1] + "_" + kind + ".asset");
                GameObject piece = BuildKit.NewObject(kind + " " + fields[1], visual.transform, Layers.enemy);
                var renderer = piece.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh = mesh;
                renderer.sharedMaterial = kind == "fio" ? hollowEdge : bright ? hollowGlow : lit;
                renderer.rootBone = visual.transform;
                renderer.bones = System.Array.ConvertAll(part.bones, bone => bones[bone]);
                renderer.quality = SkinQuality.Bone4;
                renderer.shadowCastingMode = bright ? ShadowCastingMode.Off : ShadowCastingMode.On;
                float girth = bones.ContainsKey("haste") ? 5f : 3.6f;
                renderer.localBounds = new Bounds(Vector3.up * 1.2f, new Vector3(girth, girth, girth));
                HollowGear.Suit suit = suits[index];
                switch (kind)
                {
                    case "fio": suit.edge = renderer; break;
                    case "escudo": suit.shield = renderer; MeasureBoard(suit, part, pivots["escudo"]); break;
                    case "escudoq": suit.cracked = renderer; break;
                    case "haste": suit.pole = renderer; break;
                    case "brilhohaste": suit.beacon = renderer; shines.Add(renderer); break;
                    case "brilho": shines.Add(renderer); break;
                }
                if (!bright) suit.plates = Add(suit.plates, renderer);
                looks[index].renderers = Add(looks[index].renderers, renderer);
            }
            for (int i = 0; i < letters.Count; i++)
            {
                suits[i].pieces = HollowPieces(model, letters[i], order, bones, pivots, parents);
                if (i > 0) foreach (Renderer part in looks[i].renderers) part.gameObject.SetActive(false);
            }
            body.looks = looks.ToArray();
            body.shines = shines.ToArray();
            gear.suits = suits.ToArray();
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.visual = visual.transform;
            animator.renderers = visual.GetComponentsInChildren<Renderer>(true);
            animator.ownDeath = true;
            FxSpec flame = LumeFlameSpec("ChamaDoElmo", new Vector2(0.15f, 0.22f), new Vector2(0.45f, 0.8f), 8f, 0.02f);
            flame.world = false;
            flame.limit = 12;
            flame.layer = Layers.enemy;
            gear.flame = FxParticles.Add(bones["chama"], flame);
            gear.flame.transform.localPosition = new Vector3(0f, -0.09f, 0.0f);
            body.gazeBones = new[] { bones["cabeca"] };
            body.gazeYaw = 50f;
            body.gazePitch = 28f;
            body.flinch = 7f;
            body.flinchBones = BonesOf(bones, "tronco", "cabeca");
            return bones;
        }

        static Mesh HollowSkin(BlenderPart part, Dictionary<string, Vector3> pivots, string path)
        {
            Mesh mesh = part.ToMesh(Path.GetFileNameWithoutExtension(path));
            mesh.bindposes = System.Array.ConvertAll(part.bones, bone => Matrix4x4.Translate(-pivots[bone]));
            try
            {
                MeshLodUtility.GenerateMeshLods(mesh, 3);
            }
            catch (System.Exception error)
            {
                Debug.LogWarning("[Builder] Sem versões simples de " + path + ": " + error.Message);
            }
            return BuildKit.SaveAsset(mesh, path);
        }

        static T[] Add<T>(T[] list, T item)
        {
            var result = new List<T>(list) { item };
            return result.ToArray();
        }

        static void MeasureBoard(HollowGear.Suit suit, BlenderPart part, Vector3 pivot)
        {
            Quaternion back = Quaternion.Inverse(Quaternion.Euler(0f, -90f, 0f));
            var bounds = new Bounds(back * (part.points[0] - pivot), Vector3.zero);
            foreach (Vector3 point in part.points) bounds.Encapsulate(back * (point - pivot));
            suit.boardCenter = new Vector3(bounds.center.x, bounds.center.y, 0.01f);
            suit.board = new Vector3(bounds.size.x * 0.94f, bounds.size.y * 0.95f, 0.13f);
        }

        static HollowGear.Piece[] HollowPieces(BlenderModel model, string letter, List<Transform> order, Dictionary<string, Transform> bones, Dictionary<string, Vector3> pivots, Dictionary<string, string> parents)
        {
            var found = new Dictionary<string, Bounds>();
            var amount = new Dictionary<string, int>();
            foreach (BlenderPart part in model.parts)
            {
                if (part.triangles.Length == 0) continue;
                string[] fields = part.name.Split(';');
                if (fields[1] != letter || fields[0] == "fio" || fields[0].StartsWith("brilho") || fields[0] == "escudoq") continue;
                for (int i = 0; i < part.points.Length; i++)
                {
                    BoneWeight weight = part.weights[i];
                    if (weight.weight0 < 0.5f) continue;
                    string owner = part.bones[weight.boneIndex0];
                    if (owner == "arcoC" || owner == "arcoB") owner = "arco";
                    if (owner == "ramoE" || owner == "ramoD" || owner == "virote") owner = "besta";
                    if (owner == "viseira") owner = "cabeca";
                    if (System.Array.IndexOf(hollowPieces, owner) < 0) continue;
                    Vector3 local = part.points[i] - pivots[owner];
                    if (found.TryGetValue(owner, out Bounds bounds)) bounds.Encapsulate(local);
                    else bounds = new Bounds(local, Vector3.zero);
                    found[owner] = bounds;
                    amount[owner] = amount.TryGetValue(owner, out int count) ? count + 1 : 1;
                }
            }
            var pieces = new List<HollowGear.Piece>();
            foreach (Transform bone in order)
            {
                if (!found.TryGetValue(bone.name, out Bounds bounds) || amount[bone.name] < 12) continue;
                pieces.Add(new HollowGear.Piece { bone = bone, center = bounds.center, half = Vector3.Max(bounds.extents, Vector3.one * 0.02f) });
            }
            return pieces.ToArray();
        }

        static void HollowBoard(Enemy enemy)
        {
            var gear = enemy.GetComponent<HollowGear>();
            GameObject holder = BuildKit.NewObject("Escudo", HitboxObject(enemy).transform, Layers.enemy);
            BoxCollider board = holder.AddComponent<BoxCollider>();
            board.center = gear.suits[0].boardCenter;
            board.size = gear.suits[0].board;
            gear.board = board;
        }

        static void HollowTrail(Enemy enemy, Transform weapon, float tip, float width, float seconds)
        {
            GameObject holder = BuildKit.NewObject("Rastro", weapon, Layers.enemy);
            holder.transform.localPosition = new Vector3(0f, 0f, tip);
            var trail = holder.AddComponent<TrailRenderer>();
            trail.sharedMaterial = hollowTrail;
            trail.time = seconds;
            trail.minVertexDistance = 0.05f;
            trail.widthMultiplier = width;
            trail.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.4f, 0.7f), new Keyframe(1f, 0.1f));
            trail.startColor = new Color(hollowPale.r, hollowPale.g, hollowPale.b, 0.95f);
            trail.endColor = new Color(lumeBlue.r, lumeBlue.g, lumeBlue.b, 0f);
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.emitting = false;
            enemy.GetComponent<HollowGear>().trail = trail;
        }

        static EnemyAnimator HollowLook(Enemy enemy, float pitch, float scale)
        {
            enemy.moveStyle = MoveStyle.Walk;
            EnemyAnimator animator = Look(enemy, 0f, 1f, 0f, scale);
            Sounds(animator, SfxId.HollowStep, pitch, 11f, SfxId.HollowSwing, SfxId.HollowFall);
            animator.aggroSound = SfxId.HollowStep;
            animator.idleVoice = false;
            Effects(enemy, hollowHit, hollowBurst);
            return animator;
        }

        static void HollowBody(Enemy enemy, float aggro, float turn, float knock, float corpse, float leash)
        {
            enemy.aggroRange = aggro;
            enemy.acceleration = 15f;
            enemy.turnSharpness = turn;
            enemy.knockbackScale = knock;
            enemy.jumpSpeed = 5.2f;
            enemy.corpseTime = corpse;
            enemy.leashRange = leash;
            enemy.headFraction = 0.96f;
            enemy.structureDamageMultiplier = 0.8f;
        }

        static T HollowMind<T>(Enemy enemy, float pitch) where T : EnemyBehaviourHollow
        {
            T mind = Behave<T>(enemy);
            mind.swipeClip = "corte";
            mind.swipeContact = 0.5f;
            mind.stepSound = SfxId.HollowStep;
            mind.stepPitch = pitch;
            mind.clangVfx = hollowClang;
            mind.soulVfx = hollowSoul;
            mind.boldVfx = hollowBold;
            mind.quakeVfx = hollowQuake;
            return mind;
        }

        static AlienBody.Chain[] HollowCloth(Dictionary<string, Transform> bones, params AlienBody.Chain[] more)
        {
            var chains = new List<AlienBody.Chain>();
            if (bones.ContainsKey("tabF1")) chains.Add(ChainOf(bones, 95f, 9f, 5f, 34f, "tabF1", "tabF2"));
            if (bones.ContainsKey("tabT1")) chains.Add(ChainOf(bones, 90f, 9f, 5f, 34f, "tabT1", "tabT2"));
            if (bones.ContainsKey("capa1")) chains.Add(ChainOf(bones, 60f, 7f, 6f, 46f, "capa1", "capa2", "capa3"));
            if (bones.ContainsKey("pluma1")) chains.Add(ChainOf(bones, 150f, 10f, 2f, 20f, "pluma1", "pluma2"));
            if (bones.ContainsKey("elo1")) chains.Add(ChainOf(bones, 50f, 5f, 9f, 60f, "elo1", "elo2"));
            chains.AddRange(more);
            return chains.ToArray();
        }

        static void BuildArmaduraOca()
        {
            Enemy enemy = NewEnemy("ArmaduraOca", 0.4f, 1.95f);
            Dictionary<string, Transform> bones = AddHollow(enemy, "armadura_oca", 1f, "peito");
            Body(enemy, "armadura_oca", "Armadura Oca", 165f, 3.7f, 20f);
            Melee(enemy, 2.1f, 0.65f, 1.3f, 2.5f, 3f);
            Reward(enemy, 8, 18, hollowMap, DropOf("metal", 2, 6, 0.4f), DropOf("bandagem", 1, 2, 0.16f), DropOf("pano", 1, 3, 0.25f), DropOf("espada_longa", 1, 1, 0.05f));
            enemy.headCenter = new Vector3(0f, 1.79f, 0.02f);
            enemy.headRadius = 0.2f;
            HollowBody(enemy, 27f, 4.4f, 0.32f, 5.2f, 42f);
            HollowLook(enemy, 0.92f, 1f);
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.5f;
            body.runSpeed = 3.7f;
            body.chains = HollowCloth(bones);
            var mind = HollowMind<EnemyBehaviourHollowKnight>(enemy, 1f);
            mind.blows = new[]
            {
                new HollowBlow { clip = "corte", seconds = 1.5f, aim = 0.38f, hit = new Vector2(0.475f, 0.565f), step = new Vector2(0.41f, 0.53f), stride = 0.75f, reach = 2.35f, arc = 58f, damage = 21f, push = 3.2f, range = new Vector2(0f, 2.35f), cone = 45f, weight = 1f, rest = 1f, guard = new Vector2(0.16f, 0.86f), next = 1, chain = 0.5f, shielded = true },
                new HollowBlow { clip = "reves", seconds = 1.3f, aim = 0.32f, hit = new Vector2(0.42f, 0.55f), step = new Vector2(0.36f, 0.5f), stride = 0.6f, reach = 2.35f, arc = 72f, damage = 18f, push = 4f, range = new Vector2(0f, 2.6f), cone = 70f, weight = 0f, rest = 1.35f, guard = new Vector2(0f, 0.8f), shielded = true },
                new HollowBlow { clip = "estocada", seconds = 1.2f, aim = 0.45f, hit = new Vector2(0.51f, 0.6f), step = new Vector2(0.46f, 0.56f), stride = 0.85f, reach = 2.75f, width = 0.26f, damage = 16f, push = 2.2f, range = new Vector2(1.2f, 2.75f), cone = 24f, weight = 0.9f, rest = 0.95f, guard = new Vector2(0.46f, 0.72f), shielded = true },
                new HollowBlow { clip = "escudada", seconds = 1.15f, aim = 0.43f, hit = new Vector2(0.49f, 0.6f), step = new Vector2(0.43f, 0.56f), stride = 1.2f, reach = 1.85f, arc = 48f, damage = 9f, push = 8.5f, lift = 2f, range = new Vector2(0f, 1.7f), cone = 42f, weight = 1.1f, rest = 0.7f, pause = 5f, guard = new Vector2(2f, 2f), next = 0, chain = 0.3f, shielded = true, plain = true },
                new HollowBlow { clip = "corte2", seconds = 1.45f, aim = 0.4f, hit = new Vector2(0.485f, 0.58f), step = new Vector2(0.42f, 0.55f), stride = 1f, reach = 2.55f, arc = 60f, damage = 26f, push = 4.5f, range = new Vector2(0f, 2.6f), cone = 45f, weight = 1f, rest = 0.85f, bare = true }
            };
            mind.shatterVfx = HollowShatter();
            AddHitCapsule(enemy, new Vector3(0f, 0.82f, 0f), 0.32f, 1.62f, 1);
            HollowBoard(enemy);
            HollowTrail(enemy, bones["arma"], 0.62f, 0.52f, 0.17f);
            SaveEnemy(enemy, "ArmaduraOca");
        }

        static GameObject HollowShatter()
        {
            GameObject root = Burst("OcoEstilhaco", 0.9f, 16, 4.5f, 0.12f, Swatch.PlankDark, Swatch.PlankLight, 1.7f, 66f, 0.3f);
            AddBits(root, Swatch.CastleBanner, Swatch.CastleBannerDark, 9, 0.11f, 4.6f);
            AddBits(root, Swatch.HollowSteel, Swatch.HollowSteelDark, 7, 0.08f, 5f);
            LumeSparks(root.transform, "Aco", 18, new Vector2(2f, 8f), new Vector2(0.02f, 0.05f), 0.5f, 0.2f, 1.6f, steelSpark, Color.white);
            LumeGlare(root.transform, 1.5f, 0.14f, 0.9f, steelSpark);
            return SaveVfx(root, 1.1f);
        }

        static void BuildLanceiroOco()
        {
            Enemy enemy = NewEnemy("LanceiroOco", 0.4f, 1.95f);
            Dictionary<string, Transform> bones = AddHollow(enemy, "lanceiro_oco", 1f, "peito");
            Body(enemy, "lanceiro_oco", "Lanceiro Oco", 140f, 3.5f, 23f);
            Melee(enemy, 2.4f, 0.75f, 1.5f, 2f, 4f);
            Reward(enemy, 8, 18, hollowMap, DropOf("madeira", 2, 6, 0.35f), DropOf("metal", 1, 4, 0.35f), DropOf("bandagem", 1, 2, 0.16f), DropOf("alabarda", 1, 1, 0.04f));
            enemy.headCenter = new Vector3(0f, 1.79f, 0.02f);
            enemy.headRadius = 0.2f;
            HollowBody(enemy, 27f, 4.6f, 0.4f, 5.2f, 42f);
            HollowLook(enemy, 1f, 1f);
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.5f;
            body.runSpeed = 3.5f;
            body.chains = HollowCloth(bones);
            var mind = HollowMind<EnemyBehaviourHollowPike>(enemy, 1.08f);
            mind.engageRange = 9f;
            mind.keepRange = new Vector2(2.5f, 3.1f);
            mind.swipeClip = "estocada";
            mind.bareClip = "";
            mind.blows = new[]
            {
                new HollowBlow { clip = "estocada", seconds = 1.5f, aim = 0.44f, hit = new Vector2(0.5f, 0.6f), step = new Vector2(0.45f, 0.55f), stride = 0.7f, reach = 3.55f, width = 0.24f, damage = 23f, push = 4f, range = new Vector2(1.6f, 3.6f), cone = 22f, weight = 1.2f, rest = 1.05f, sign = HollowSign.Lane },
                new HollowBlow { clip = "varrida", seconds = 1.75f, aim = 0.36f, hit = new Vector2(0.47f, 0.62f), step = new Vector2(0.42f, 0.56f), stride = 0.5f, reach = 2.9f, arc = 82f, damage = 19f, push = 6f, lift = 1.6f, range = new Vector2(0f, 2.7f), cone = 85f, weight = 0.75f, rest = 1.2f, pause = 4.5f, sign = HollowSign.Cone },
                new HollowBlow { clip = "talho", seconds = 2.6f, aim = 0.28f, hit = new Vector2(0.4f, 0.44f), step = new Vector2(0.34f, 0.4f), stride = 0.6f, ahead = 1.85f, reach = 1.3f, arc = 180f, damage = 32f, push = 5f, lift = 2.6f, range = new Vector2(1.4f, 2.9f), cone = 26f, weight = 0.7f, rest = 0.7f, pause = 9f, lonely = true, sign = HollowSign.Ring, quake = true },
                new HollowBlow { clip = "coronhada", seconds = 1f, aim = 0.34f, hit = new Vector2(0.44f, 0.56f), step = new Vector2(0.38f, 0.52f), stride = 0.4f, reach = 1.75f, arc = 52f, damage = 9f, push = 7.5f, lift = 1.8f, range = new Vector2(0f, 1.35f), cone = 60f, weight = 1.8f, rest = 0.5f, pause = 3f, plain = true }
            };
            AddHitCapsule(enemy, new Vector3(0f, 0.82f, 0f), 0.32f, 1.62f, 1);
            HollowTrail(enemy, bones["arma"], 1.72f, 0.6f, 0.17f);
            SaveEnemy(enemy, "LanceiroOco");
        }

        static GameObject HollowArrowPrefab(string name, float length, bool bolt)
        {
            GameObject root = BuildKit.NewObject(name);
            var kit = new MeshKit();
            var shine = new MeshKit();
            BossModels.Tapered(kit, new Vector3(0f, 0f, -length), Vector3.zero, new Vector2(bolt ? 0.011f : 0.0085f, bolt ? 0.011f : 0.0085f), 5, Swatch.GhostWood);
            for (int i = 0; i < 3; i++)
            {
                Vector3 outward = Quaternion.Euler(0f, 0f, i * 120f + 20f) * Vector3.up;
                Vector3 side = Vector3.Cross(outward, Vector3.forward);
                Vector3 a = new Vector3(0f, 0f, -length + 0.02f);
                Sheet(kit, Swatch.CastleBanner, Swatch.CastleBannerDark, side, a, a + outward * 0.045f + Vector3.forward * 0.03f, a + outward * 0.045f + Vector3.forward * 0.11f, a + Vector3.forward * 0.16f);
            }
            BossModels.Tapered(shine, new Vector3(0f, 0f, -0.03f), new Vector3(0f, 0f, 0.05f), new Vector2(0.008f, 0.032f), 4, Swatch.HollowGlow);
            BossModels.Tapered(shine, new Vector3(0f, 0f, 0.05f), new Vector3(0f, 0f, 0.17f), new Vector2(0.032f, 0.001f), 4, Swatch.LumeWhite);
            BuildKit.AddMesh(root, SaveMesh(kit, name), lit, false);
            GameObject tip = BuildKit.NewObject("Ponta", root.transform);
            BuildKit.AddMesh(tip, SaveMesh(shine, name + "_Brilho"), hollowEdge, false);
            GameObject streak = BuildKit.NewObject("Rastro", root.transform);
            var trail = streak.AddComponent<TrailRenderer>();
            trail.sharedMaterial = hollowTrail;
            trail.time = 0.34f;
            trail.minVertexDistance = 0.12f;
            trail.widthMultiplier = bolt ? 0.16f : 0.13f;
            trail.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.3f, 0.6f), new Keyframe(1f, 0f));
            trail.startColor = hollowPale;
            trail.endColor = new Color(lumeBlue.r, lumeBlue.g, lumeBlue.b, 0f);
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.receiveShadows = false;
            trail.emitting = false;
            GameObject hit = BuildKit.NewObject(name + "Acerto");
            LumeGlare(hit.transform, 0.5f, 0.1f, 0.9f, hollowPale);
            LumeSparks(hit.transform, "Lume", 12, new Vector2(1.5f, 5f), new Vector2(0.02f, 0.05f), 0.4f, 0.03f, 1f, hollowPale, hollowCyan, 48f);
            var arrow = root.AddComponent<HollowArrow>();
            arrow.trail = trail;
            arrow.hitVfx = SaveVfx(hit, 0.6f);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }

        static void BuildArqueiroOco()
        {
            Enemy enemy = NewEnemy("ArqueiroOco", 0.38f, 1.95f);
            Dictionary<string, Transform> bones = AddHollow(enemy, "arqueiro_oco", 1f, "peito");
            Body(enemy, "arqueiro_oco", "Arqueiro Oco", 90f, 3.4f, 9f);
            Melee(enemy, 1.7f, 0.5f, 1.3f, 1.5f, 6f);
            Reward(enemy, 7, 15, hollowMap, DropOf("madeira", 2, 5, 0.4f), DropOf("pano", 1, 3, 0.3f), DropOf("corda", 1, 2, 0.2f), DropOf("virote", 3, 8, 0.35f), DropOf("virote_lume", 1, 3, 0.15f));
            enemy.headCenter = new Vector3(0f, 1.79f, 0.02f);
            enemy.headRadius = 0.2f;
            HollowBody(enemy, 42f, 6f, 0.6f, 5.2f, 26f);
            HollowLook(enemy, 1.12f, 1f);
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.5f;
            body.runSpeed = 3.4f;
            body.gazeBones = BonesOf(bones, "tronco", "peito");
            body.gazeYaw = 34f;
            body.gazePitch = 48f;
            body.chains = HollowCloth(bones);
            var mind = HollowMind<EnemyBehaviourHollowArcher>(enemy, 1.2f);
            mind.swipeClip = "coronhada";
            mind.bareClip = "";
            mind.engageRange = 3f;
            mind.keepRange = new Vector2(1.2f, 1.6f);
            mind.blows = new[] { new HollowBlow { clip = "coronhada", seconds = 1f, aim = 0.36f, hit = new Vector2(0.44f, 0.56f), step = new Vector2(0.4f, 0.52f), stride = 0.35f, reach = 1.8f, arc = 55f, damage = 9f, push = 8f, lift = 2f, range = new Vector2(0f, 1.8f), cone = 60f, weight = 1f, rest = 0.6f, pause = 1.4f } };
            mind.bows = new[]
            {
                new EnemyBehaviourHollowArcher.Bow(),
                new EnemyBehaviourHollowArcher.Bow { idle = "b_vigilia", walk = "b_ronda", ready = "b_guarda", step = "b_passo", draw = "b_mira", loose = "b_solta", loft = "", lofted = "", drawTime = 1.15f, lockAt = 0.76f, looseTime = 2.6f, speed = 50f, gravity = 4.5f, damage = 25f, push = 4f, pause = new Vector2(0.5f, 1.1f), drawSound = SfxId.HollowStep, looseSound = SfxId.CrossbowShot }
            };
            mind.bowOfLook = new[] { 0, 0, 1 };
            mind.arrowPrefab = HollowArrowPrefab("FlechaOca", 0.8f, false);
            mind.boltPrefab = HollowArrowPrefab("ViroteOco", 0.42f, true);
            GameObject loose = BuildKit.NewObject("ArqueiroSolta");
            LumeGlare(loose.transform, 0.7f, 0.09f, 0.8f, hollowPale);
            LumeSparks(loose.transform, "Lume", 8, new Vector2(2f, 7f), new Vector2(0.02f, 0.045f), 0.26f, 0.03f, 0.2f, hollowPale, hollowCyan, 16f);
            mind.looseVfx = SaveVfx(loose, 0.5f);
            AddHitCapsule(enemy, new Vector3(0f, 0.82f, 0f), 0.3f, 1.62f, 1);
            SaveEnemy(enemy, "ArqueiroOco");
        }

        static void BuildCapitaoOco()
        {
            const float scale = 1.12f;
            Enemy enemy = NewEnemy("CapitaoOco", 0.42f, 2.25f);
            Dictionary<string, Transform> bones = AddHollow(enemy, "capitao_oco", scale, "peito");
            Body(enemy, "capitao_oco", "Capitão Oco", 480f, 3.6f, 27f);
            Melee(enemy, 2.5f, 0.65f, 1.3f, 2.5f, 4f);
            Reward(enemy, 45, 90, hollowMap, DropOf("kit_medico", 1, 2, 0.55f), DropOf("metal", 6, 14, 0.8f), DropOf("municao_762", 14, 30, 0.45f), DropOf("municao_556", 18, 36, 0.45f), DropOf("bandagem", 2, 3, 0.6f), DropOf("virote_lume", 2, 5, 0.4f), DropOf("sabre_sineiro", 1, 1, 0.06f), DropOf("lamina_juramento", 1, 1, 0.06f));
            enemy.headCenter = new Vector3(0f, 2f, 0.02f);
            enemy.headRadius = 0.225f;
            HollowBody(enemy, 32f, 4.2f, 0.14f, 8.2f, 46f);
            EnemyAnimator animator = HollowLook(enemy, 0.78f, 1.15f);
            animator.deathShake = 0.15f;
            AlienBody body = enemy.GetComponent<AlienBody>();
            body.walkSpeed = 1.6f;
            body.runSpeed = 3.6f;
            body.chains = HollowCloth(bones,
                ChainOf(bones, 46f, 6f, 6f, 44f, "capaE1", "capaE2", "capaE3", "capaE4"),
                ChainOf(bones, 46f, 6f, 6f, 44f, "capaD1", "capaD2", "capaD3", "capaD4"),
                ChainOf(bones, 34f, 5f, 7f, 40f, "pano1", "pano2", "pano3", "pano4"));
            var mind = HollowMind<EnemyBehaviourHollowCaptain>(enemy, 0.84f);
            mind.bareSwipe = "duelo1";
            mind.engageRange = 9f;
            mind.keepRange = new Vector2(2f, 2.7f);
            mind.dazeTime = 1.5f;
            mind.fadeFrom = 4.6f;
            mind.fadeSeconds = 2.4f;
            mind.blows = new[]
            {
                new HollowBlow { clip = "corte", seconds = 1.45f, aim = 0.4f, hit = new Vector2(0.485f, 0.58f), step = new Vector2(0.42f, 0.55f), stride = 0.9f, reach = 2.7f, arc = 60f, damage = 26f, push = 4f, range = new Vector2(0f, 2.7f), cone = 45f, weight = 1f, rest = 1f, next = 1, chain = 0.6f, shielded = true },
                new HollowBlow { clip = "reves", seconds = 1.25f, aim = 0.32f, hit = new Vector2(0.43f, 0.56f), step = new Vector2(0.37f, 0.51f), stride = 0.7f, reach = 2.7f, arc = 74f, damage = 23f, push = 5f, range = new Vector2(0f, 2.9f), cone = 70f, weight = 0f, rest = 1.25f, shielded = true },
                new HollowBlow { clip = "bate_haste", seconds = 1.65f, aim = 0.3f, hit = new Vector2(0.45f, 0.5f), step = new Vector2(2f, 2f), ahead = 0.2f, reach = 3f, arc = 180f, damage = 16f, push = 8.5f, lift = 2.6f, range = new Vector2(0f, 2.6f), cone = 180f, weight = 0.8f, rest = 0.9f, pause = 7f, shielded = true, sign = HollowSign.Ring, quake = true, plain = true },
                new HollowBlow { clip = "duelo1", seconds = 1.3f, aim = 0.4f, hit = new Vector2(0.46f, 0.58f), step = new Vector2(0.4f, 0.54f), stride = 1f, reach = 2.95f, arc = 78f, damage = 26f, push = 4f, range = new Vector2(0f, 3f), cone = 50f, weight = 1.2f, rest = 1f, next = 4, chain = 0.85f, bare = true },
                new HollowBlow { clip = "duelo2", seconds = 1.1f, aim = 0.3f, hit = new Vector2(0.42f, 0.56f), step = new Vector2(0.36f, 0.5f), stride = 0.9f, reach = 2.95f, arc = 74f, damage = 24f, push = 4f, range = new Vector2(0f, 3.3f), cone = 80f, weight = 0f, rest = 1f, next = 5, chain = 0.7f, bare = true },
                new HollowBlow { clip = "duelo3", seconds = 2.7f, aim = 0.26f, hit = new Vector2(0.37f, 0.41f), step = new Vector2(0.3f, 0.37f), stride = 1.1f, ahead = 1.8f, reach = 1.55f, arc = 180f, damage = 37f, push = 6f, lift = 3f, range = new Vector2(1f, 3.6f), cone = 30f, weight = 0.5f, rest = 0.6f, pause = 5f, bare = true, sign = HollowSign.Ring, quake = true },
                new HollowBlow { clip = "investida", seconds = 1.75f, aim = 0.4f, hit = new Vector2(0.46f, 0.66f), step = new Vector2(0.46f, 0.64f), stride = 4.4f, reach = 2.45f, width = 0.4f, damage = 30f, push = 7f, range = new Vector2(3.1f, 6.4f), cone = 22f, weight = 1.5f, rest = 1.1f, pause = 6f, bare = true, sign = HollowSign.Lane, signReach = 6f }
            };
            GameObject order = BuildKit.NewObject("CapitaoOrdem");
            LumeRing(order.transform, "Onda", 1f, 30f, 0.9f, 0.85f, hollowCyan);
            LumeRing(order.transform, "Onda2", 0.6f, 22f, 0.95f, 0.5f, hollowPale, 0.12f);
            LumeMotes(order.transform, "Fagulhas", 40, 30f, new Vector2(0.8f, 3f), new Vector2(0.04f, 0.09f), new Vector2(0.8f, 1.8f), 2.4f, 0.6f);
            LumeFlash(order.transform, Vector3.up * 2.4f, 16f, 5f, 0.7f, hollowCyan);
            mind.orderVfx = SaveVfx(order, 1.9f);
            GameObject plant = Burst("CapitaoFinca", 0.9f, 30, 5f, 0.24f, Swatch.StoneDust, Swatch.CastleStoneDark, 0.9f, 84f, 0.9f);
            AddBits(plant, Swatch.CastleStone, Swatch.CastleStoneDark, 14, 0.13f, 5f);
            LumeRing(plant.transform, "Onda", 0.8f, 9.4f, 0.42f, 0.9f, hollowCyan);
            LumeSparks(plant.transform, "Lume", 26, new Vector2(3f, 9f), new Vector2(0.03f, 0.07f), 0.5f, 0.4f, 0.6f, hollowPale, hollowCyan);
            LumeFlash(plant.transform, Vector3.up * 0.6f, 11f, 5f, 0.35f, hollowCyan);
            mind.plantVfx = SaveVfx(plant, 1.1f);
            mind.banners = new[] { HollowBannerPrefab("a"), HollowBannerPrefab("b") };
            mind.threads = new LineRenderer[5];
            for (int i = 0; i < mind.threads.Length; i++)
            {
                var thread = BuildKit.NewObject("Fio" + i, enemy.transform, Layers.enemy).AddComponent<LineRenderer>();
                thread.sharedMaterial = hollowTrail;
                thread.useWorldSpace = true;
                thread.positionCount = 9;
                thread.widthMultiplier = 0.09f;
                thread.startColor = hollowPale;
                thread.endColor = hollowCyan;
                thread.numCapVertices = 2;
                thread.shadowCastingMode = ShadowCastingMode.Off;
                thread.receiveShadows = false;
                thread.enabled = false;
                mind.threads[i] = thread;
            }
            AddHitCapsule(enemy, new Vector3(0f, 0.94f, 0f), 0.36f, 1.86f, 1);
            HollowTrail(enemy, bones["arma"], 0.76f, 0.7f, 0.19f);
            enemy.GetComponent<HollowGear>().lamp = LumeLamp(bones["haste"], new Vector3(0f, 0f, 2.2f), 7.5f, 1.5f);
            SaveEnemy(enemy, "CapitaoOco");
        }

        static GameObject HollowBannerPrefab(string letter)
        {
            BlenderModel model = BlenderModel.Load("BICHOS/capitao_oco");
            GameObject root = BuildKit.NewObject("EstandarteFincado" + letter.ToUpperInvariant());
            root.transform.localScale = Vector3.one * 1.12f;
            GameObject pole = BuildKit.NewObject("Mastro", root.transform);
            GameObject hold = BuildKit.NewObject("haste", pole.transform);
            hold.transform.localPosition = Vector3.up * 1.08f;
            hold.transform.localRotation = Quaternion.Euler(-90f, 180f, 0f);
            var pivots = new Dictionary<string, Vector3>();
            var bones = new Dictionary<string, Transform> { { "haste", hold.transform } };
            foreach (BlenderPart part in model.parts) if (part.name.StartsWith("osso;")) pivots[part.name.Substring(5)] = part.pivot;
            var cloth = new List<Transform>();
            string parent = "haste";
            foreach (string name in new[] { "pano1", "pano2", "pano3", "pano4" })
            {
                GameObject bone = BuildKit.NewObject(name, bones[parent]);
                bone.transform.localPosition = pivots[name] - pivots[parent];
                bones[name] = bone.transform;
                cloth.Add(bone.transform);
                parent = name;
            }
            var banner = root.AddComponent<HollowBanner>();
            var plates = new List<Renderer>();
            foreach (BlenderPart part in model.parts)
            {
                if (part.name != "haste;" + letter && part.name != "brilhohaste;" + letter) continue;
                bool bright = part.name.StartsWith("brilho");
                string path = hollowMeshes + "/capitao_oco_" + letter + "_" + (bright ? "brilhohaste" : "haste") + ".asset";
                Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                GameObject piece = BuildKit.NewObject(bright ? "Brilho" : "Pano", root.transform);
                var renderer = piece.AddComponent<SkinnedMeshRenderer>();
                renderer.sharedMesh = mesh;
                renderer.sharedMaterial = bright ? hollowGlow : lit;
                renderer.rootBone = root.transform;
                renderer.bones = System.Array.ConvertAll(part.bones, bone => bones.TryGetValue(bone, out Transform found) ? found : hold.transform);
                renderer.quality = SkinQuality.Bone2;
                renderer.shadowCastingMode = bright ? ShadowCastingMode.Off : ShadowCastingMode.On;
                renderer.localBounds = new Bounds(Vector3.up * 1.6f, new Vector3(2.4f, 4f, 2.4f));
                plates.Add(renderer);
            }
            banner.pole = pole.transform;
            banner.cloth = cloth.ToArray();
            banner.plates = plates.ToArray();
            banner.fade = hollowFade;
            banner.lamp = LumeLamp(pole.transform, Vector3.up * 3.1f, 8f, 2f);
            banner.motes = FxParticles.Add(pole.transform, new FxSpec { name = "Fagulhas", kind = FxKind.Glow, material = AlienFx("FxEmberHot"), loop = true, rate = 6f, life = new Vector2(0.9f, 2f), speed = new Vector2(0.05f, 0.3f), size = new Vector2(0.03f, 0.06f), colorA = hollowPale, colorB = hollowCyan, radius = 0.12f, position = Vector3.up * 3f, rise = new Vector2(0.3f, 1f), noise = 0.5f, noiseScale = 0.8f, noiseSpeed = 0.6f, fade = FxParticles.Alpha((0f, 0f), (0.2f, 1f), (1f, 0f)), maxSize = 0.04f });
            return BuildKit.SavePrefab(root, vfxFolder + "/" + root.name + ".prefab");
        }
    }
}
