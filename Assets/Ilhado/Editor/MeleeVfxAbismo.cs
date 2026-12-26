using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class ArsenalVfx
    {
        public static Material AbismoBladeMaterial() => Lamps("LaminasAbismo", 0.55f, 1f, Swatch.LumeWhite, Swatch.LumeCyan, Swatch.LumeBlue, Swatch.LumeViolet, Swatch.GeodePink, Swatch.HollowGlow, Swatch.TorchGlow, Swatch.VeilBlue);
    }

    public static partial class MeleeVfx
    {
        const string abismoPath = AssetPaths.root + "/Resources/" + AbismoBlades.resourcePath + ".asset";

        static readonly Color geodeLight = new Color(0.86f, 0.46f, 1f, 1f);
        static readonly Color oathLight = new Color(0.5f, 0.92f, 1f, 1f);
        static readonly Color bellLight = new Color(1f, 0.72f, 0.34f, 1f);
        static readonly Color lumeLight = new Color(0.36f, 0.82f, 1f, 1f);

        public static void RunAbismo()
        {
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            Material shine = ArsenalVfx.AbismoBladeMaterial();
            Material geode = Crystal("CristalGeodo", new Color(1.05f, 0.24f, 1.6f, 1f), new Color(0.95f, 0.42f, 1.5f, 1f), 15f, 0.3f, new Vector2(0.1f, 1.27f), 0.7f, 0.46f);
            Material spire = Crystal("CristalEspinho", new Color(1.05f, 0.24f, 1.6f, 1f), new Color(0.95f, 0.42f, 1.5f, 1f), 5f, 0.35f, new Vector2(0f, 1.25f), 0.78f, 0.46f);
            Material oath = Crystal("CristalJuramento", new Color(0.4f, 1.2f, 1.7f, 1f), new Color(0.6f, 1.5f, 1.9f, 1f), 18f, 0.5f, new Vector2(0.05f, 0.75f), 1.05f, 0.5f);
            Material chime = Crystal("CristalSino", new Color(1.7f, 0.75f, 0.2f, 1f), new Color(1.5f, 0.85f, 0.35f, 1f), 18f, 0.4f, new Vector2(0.06f, 0.56f), 1.25f, 0.5f);
            Material lume = Crystal("CristalLume", new Color(0.2f, 0.95f, 1.7f, 1f), new Color(0.35f, 1.2f, 2f, 1f), 11f, 0.42f, new Vector2(0.2f, 1.02f), 0.8f, 0.42f);
            var library = ScriptableObject.CreateInstance<AbismoBlades>();
            library.name = AbismoBlades.resourcePath;
            library.souls = new[] { GeodeSoul(geode), OathSoul(oath, shine), BellSoul(chime, shine), LumeSoul(lume, shine) };
            library.shield = OathShield(oath, shine);
            library.spire = Spire(spire, particle);
            library.toll = Toll();
            library.chime = Chime();
            library.flash = OathBurst();
            library.whirl = Whirl();
            library.wisp = Wisp(lume);
            library.hits = new[] { GeodeHit(geode), OathHit(), BellSpark(), LumeSpark() };
            library.trails = new[] { Trail("RastroGeodo", 1.7f, 1.35f, 0.66f, 9f, 1f, 0f, 0f), Trail("RastroJuramento", 2.3f, 0.75f, 0.55f, 22f, 0f, 0f, 0f), Trail("RastroSino", 1.8f, 1f, 0.68f, 13f, 0f, 0f, 0.8f), Trail("RastroLume", 1.7f, 1.2f, 0.62f, 10f, 0f, 0.8f, 0f) };
            BuildKit.SaveAsset(library, abismoPath);
        }

        static Material Trail(string name, float edge, float veil, float cover, float lines, float facet, float wisp, float beat)
        {
            Shader shader = Shader.Find("Ilhado/LaminaRastro");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader Ilhado/LaminaRastro ausente para " + name);
            var material = new Material(shader) { name = name };
            material.SetFloat("_Edge", edge);
            material.SetFloat("_Veil", veil);
            material.SetFloat("_Cover", cover);
            material.SetFloat("_Lines", lines);
            material.SetFloat("_Facet", facet);
            material.SetFloat("_Wisp", wisp);
            material.SetFloat("_Beat", beat);
            return BuildKit.SaveAsset(material, WeaponFxMaterials.folder + "/" + name + ".mat");
        }

        static Material Crystal(string name, Color vein, Color rim, float scale, float speed, Vector2 span, float glow, float body)
        {
            Shader shader = Shader.Find("Ilhado/LaminaCristal");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader Ilhado/LaminaCristal ausente para " + name);
            var material = new Material(shader) { name = name };
            material.SetTexture("_BaseMap", BuildKit.Load<Texture2D>(AssetPaths.paletteTexture));
            material.SetColor("_Vein", vein);
            material.SetColor("_Rim", rim);
            material.SetFloat("_Scale", scale);
            material.SetFloat("_Speed", speed);
            material.SetFloat("_Glow", glow);
            material.SetFloat("_Body", body);
            material.SetVector("_Span", new Vector4(span.x, span.y, 0f, 0f));
            return BuildKit.SaveAsset(material, WeaponFxMaterials.folder + "/" + name + ".mat");
        }

        static MeshRenderer Piece(Transform parent, BlenderPart part, Vector3 origin, Material material, string id, bool shadows = true)
        {
            GameObject host = BuildKit.NewObject(part.name, parent);
            host.transform.localPosition = part.pivot - origin;
            string name = id + "_" + part.name.ToLowerInvariant();
            return BuildKit.AddMesh(host, BuildKit.SaveMesh(part.ToMesh(name), WeaponBuilder.meshFolder + "/" + name + ".asset"), material, shadows);
        }

        static BladeCharm Hang(MeshRenderer piece, float length, float drag, float weight = 1f, float swing = 150f)
        {
            var charm = piece.gameObject.AddComponent<BladeCharm>();
            charm.length = length;
            charm.drag = drag;
            charm.weight = weight;
            charm.swing = swing;
            return charm;
        }

        static BladeSoul Soul(string label, BlenderModel model, string id, Material crystal, Color light, Vector3 lampAt, float range, float power)
        {
            GameObject root = Root("Alma" + label, 0f);
            var soul = root.AddComponent<BladeSoul>();
            soul.extends = false;
            soul.veins = new Renderer[] { Piece(root.transform, model.Part("Fio"), Vector3.zero, crystal, id) };
            soul.lamp = Lamp(root.transform, light, 0f, range, power);
            soul.lamp.transform.localPosition = lampAt;
            soul.brightness = power;
            return soul;
        }

        static ParticleSystem Drift(Transform parent, WeaponBurst burst, Vector3 box, float rate)
        {
            burst.loop = true;
            burst.count = 1;
            ParticleSystem system = WeaponVfx.Burst(parent, burst.material, burst);
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = box;
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = true;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = rate;
            return system;
        }

        static WeaponBurst Dust(string name, Swatch a, Swatch b, float rate, Vector2 size, float gravity) => new WeaponBurst { name = name, material = WeaponFxMaterials.Glow(), rate = rate, lifetime = new Vector2(0.5f, 1.1f), speed = new Vector2(0.02f, 0.14f), size = size, colorA = a, colorB = b, gravity = gravity, shapeRadius = 0.05f, fadeOut = true, maxSize = 0.03f };

        static WeaponBurst Splinters(string name, Material crystal, Mesh mesh, float rate, Vector2 size, Vector2 speed) => new WeaponBurst { name = name, material = crystal, mesh = mesh, tumble = true, rate = rate, lifetime = new Vector2(0.35f, 0.75f), speed = speed, size = size, colorA = Swatch.White, colorB = Swatch.White, gravity = 1.5f, shapeRadius = 0.05f };

        static Mesh Sliver(string name, Swatch a, Swatch b)
        {
            var kit = new MeshKit();
            const int sides = 5;
            for (int i = 0; i < sides; i++)
            {
                float from = i * Mathf.PI * 2f / sides;
                float to = (i + 1) * Mathf.PI * 2f / sides;
                var left = new Vector3(Mathf.Cos(from) * 0.2f, 0.12f, Mathf.Sin(from) * 0.2f);
                var right = new Vector3(Mathf.Cos(to) * 0.2f, 0.12f, Mathf.Sin(to) * 0.2f);
                kit.Triangle(left, new Vector3(0.03f, 0.62f, 0f), right, i % 2 == 0 ? a : b);
                kit.Triangle(left, right, new Vector3(0f, -0.4f, 0f), i % 2 == 0 ? b : a);
            }
            return BuildKit.SaveMesh(kit, WeaponFxMaterials.meshFolder + "/" + name + ".asset");
        }

        static BladeSoul GeodeSoul(Material crystal)
        {
            const string id = "montante_geodo";
            BlenderModel model = BlenderModel.Load("MELEE/" + id);
            BladeSoul soul = Soul("Geodo", model, id, crystal, geodeLight, new Vector3(0f, 0.62f, 0.12f), 5f, 0.9f);
            var veins = new List<Renderer>(soul.veins);
            soul.growths = new Transform[5];
            for (int i = 0; i < soul.growths.Length; i++)
            {
                MeshRenderer sprout = Piece(soul.transform, model.Part("Broto" + (i + 1)), Vector3.zero, crystal, id);
                sprout.transform.localScale = Vector3.zero;
                soul.growths[i] = sprout.transform;
                veins.Add(sprout);
            }
            soul.veins = veins.ToArray();
            soul.calm = 0.55f;
            soul.warmth = 1.15f;
            soul.breathPace = 1.3f;
            soul.motes = Drift(soul.transform, Dust("Poeira", Swatch.GeodePink, Swatch.LumeViolet, 7f, new Vector2(0.01f, 0.024f), -0.02f), new Vector3(0.05f, 0.9f, 0.16f), 7f);
            soul.motes.transform.localPosition = new Vector3(0f, 0.7f, 0.02f);
            soul.shedRate = 46f;
            soul.shed = Drift(soul.transform, Splinters("Lascas", crystal, Sliver("LascaGeodo", Swatch.GeodePink, Swatch.LumeViolet), 46f, new Vector2(0.03f, 0.075f), new Vector2(0.3f, 1.4f)), new Vector3(0.04f, 0.62f, 0.1f), 0f);
            soul.shed.transform.localPosition = new Vector3(0f, 0.9f, 0.05f);
            return Save(soul.gameObject, "AlmaGeodo").GetComponent<BladeSoul>();
        }

        static BladeSoul OathSoul(Material crystal, Material shine)
        {
            const string id = "lamina_juramento";
            BlenderModel model = BlenderModel.Load("MELEE/" + id);
            BladeSoul soul = Soul("Juramento", model, id, crystal, oathLight, new Vector3(0f, 0.3f, 0f), 4f, 0.7f);
            MeshRenderer ring = Piece(soul.transform, model.Part("Anel"), Vector3.zero, shine, id);
            MeshRenderer tail = Piece(ring.transform, model.Part("Fita"), model.Part("Anel").pivot, shine, id);
            soul.bodies = new Renderer[] { ring, tail };
            soul.charms = new[] { Hang(ring, 0.06f, 2.4f, 1f, 120f), Hang(tail, 0.17f, 3.4f, 0.7f, 130f) };
            soul.calm = 0.7f;
            soul.breathPace = 2.3f;
            soul.warmth = 0.9f;
            soul.shedRate = 70f;
            soul.shed = Drift(soul.transform, Dust("Fagulhas", Swatch.LumeWhite, Swatch.HollowGlow, 70f, new Vector2(0.012f, 0.03f), 0.05f), new Vector3(0.02f, 0.5f, 0.04f), 0f);
            soul.shed.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            return Save(soul.gameObject, "AlmaJuramento").GetComponent<BladeSoul>();
        }

        static BladeSoul BellSoul(Material crystal, Material shine)
        {
            const string id = "sabre_sineiro";
            BlenderModel model = BlenderModel.Load("MELEE/" + id);
            BladeSoul soul = Soul("Sineiro", model, id, crystal, bellLight, new Vector3(0f, 0.2f, 0f), 3.6f, 0.55f);
            var bodies = new List<Renderer>();
            var charms = new List<BladeCharm>();
            for (int i = 1; i <= 4; i++)
            {
                MeshRenderer bell = Piece(soul.transform, model.Part("Sino" + i), Vector3.zero, shine, id);
                bodies.Add(bell);
                charms.Add(Hang(bell, 0.075f - i * 0.009f, 1.5f, 1f, 160f));
            }
            MeshRenderer tassel = Piece(soul.transform, model.Part("Borla"), Vector3.zero, shine, id);
            bodies.Add(tassel);
            charms.Add(Hang(tassel, 0.12f, 2.8f, 0.9f, 150f));
            soul.bodies = bodies.ToArray();
            soul.charms = charms.ToArray();
            soul.calm = 0.6f;
            soul.warmth = 1.2f;
            soul.breathPace = 1.9f;
            soul.shedRate = 60f;
            soul.shed = Drift(soul.transform, Dust("Fagulhas", Swatch.TorchGlow, Swatch.Gold, 60f, new Vector2(0.01f, 0.026f), 0.25f), new Vector3(0.02f, 0.55f, 0.05f), 0f);
            soul.shed.transform.localPosition = new Vector3(0f, 0.5f, -0.03f);
            return Save(soul.gameObject, "AlmaSineiro").GetComponent<BladeSoul>();
        }

        static BladeSoul LumeSoul(Material crystal, Material shine)
        {
            const string id = "foice_lume";
            BlenderModel model = BlenderModel.Load("MELEE/" + id);
            BladeSoul soul = Soul("Lume", model, id, crystal, lumeLight, new Vector3(0f, 0.84f, 0.3f), 6.5f, 1.2f);
            BlenderPart cage = model.Part("Lanterna");
            MeshRenderer lamp = Piece(soul.transform, cage, Vector3.zero, shine, id);
            MeshRenderer flame = Piece(lamp.transform, model.Part("LanternaLuz"), cage.pivot, crystal, id, false);
            MeshRenderer cloth = Piece(soul.transform, model.Part("Fita"), Vector3.zero, shine, id);
            soul.bodies = new Renderer[] { lamp, cloth };
            soul.veins = new[] { soul.veins[0], flame };
            soul.charms = new[] { Hang(lamp, 0.16f, 1.3f, 1f, 125f), Hang(cloth, 0.2f, 3.6f, 0.65f, 120f) };
            soul.calm = 0.62f;
            soul.breathPace = 1.5f;
            soul.warmth = 0.8f;
            soul.motes = Drift(soul.transform, Dust("Fagulhas", Swatch.LumeCyan, Swatch.LumeWhite, 12f, new Vector2(0.012f, 0.03f), -0.05f), new Vector3(0.03f, 0.12f, 0.62f), 12f);
            soul.motes.transform.localPosition = new Vector3(0f, 0.9f, 0.32f);
            soul.shedRate = 120f;
            soul.shed = Drift(soul.transform, Dust("Rastro", Swatch.LumeCyan, Swatch.LumeBlue, 120f, new Vector2(0.018f, 0.05f), -0.04f), new Vector3(0.03f, 0.14f, 0.6f), 0f);
            soul.shed.transform.localPosition = new Vector3(0f, 0.84f, 0.4f);
            return Save(soul.gameObject, "AlmaLume").GetComponent<BladeSoul>();
        }

        static BladeShield OathShield(Material crystal, Material shine)
        {
            const string id = "lamina_juramento";
            BlenderModel model = BlenderModel.Load("MELEE/" + id);
            GameObject root = Root("EscudoJuramento", 0f);
            var shield = root.AddComponent<BladeShield>();
            GameObject board = BuildKit.NewObject("Tabua", root.transform);
            board.transform.localPosition = new Vector3(-0.072f, 0f, 0.052f);
            shield.body = Piece(board.transform, model.Part("Escudo"), Vector3.zero, shine, id);
            shield.slits = new Renderer[] { Piece(board.transform, model.Part("EscudoLuz"), Vector3.zero, crystal, id, false), Piece(board.transform, model.Part("EscudoLuzTras"), Vector3.zero, crystal, id, false) };
            shield.lamp = Lamp(board.transform, oathLight, 0f, 6f, 2.4f);
            shield.lamp.transform.localPosition = new Vector3(0f, 0f, 0.22f);
            shield.lamp.enabled = false;
            shield.lampPower = 2.4f;
            return Save(root, "EscudoJuramento").GetComponent<BladeShield>();
        }

        static GeodeSpire Spire(Material crystal, Material particle)
        {
            BlenderModel model = BlenderModel.Load("MELEE/efeitos_laminas");
            GameObject root = Root("Espinho", 0f);
            var spire = root.AddComponent<GeodeSpire>();
            var shapes = new List<Transform>();
            var skins = new List<Renderer>();
            foreach (string part in new[] { "EspinhoA", "EspinhoB", "EspinhoC" })
            {
                MeshRenderer skin = Piece(root.transform, model.Part(part), Vector3.zero, crystal, "geodo");
                shapes.Add(skin.transform);
                skins.Add(skin);
            }
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            spire.shapes = shapes.ToArray();
            spire.skins = skins.ToArray();
            spire.soils = new[] { Piece(root.transform, model.Part("TerraA"), Vector3.zero, lit, "geodo").transform, Piece(root.transform, model.Part("TerraB"), Vector3.zero, lit, "geodo").transform };
            Mesh sliver = Sliver("LascaGeodo", Swatch.GeodePink, Swatch.LumeViolet);
            WeaponBurst chips = Splinters("Lascas", crystal, sliver, 0f, new Vector2(0.06f, 0.14f), new Vector2(2.5f, 6f));
            chips.count = 9;
            chips.shape = ParticleSystemShapeType.Cone;
            chips.shapeAngle = 38f;
            chips.shapeRadius = 0.25f;
            chips.shapeRotation = new Vector3(-90f, 0f, 0f);
            var clouds = new WeaponBurst { name = "Dust", material = WeaponFxMaterials.Smoke(), haze = true, spin = true, count = 7, lifetime = new Vector2(0.4f, 0.8f), speed = new Vector2(1f, 2.6f), size = new Vector2(0.45f, 0.85f), colorA = Swatch.CavernRockLight, colorB = Swatch.StoneDust, gravity = -0.02f, shape = ParticleSystemShapeType.Circle, shapeRadius = 0.3f, shapeRotation = new Vector3(90f, 0f, 0f), hazeAlpha = 0.4f, grow = 1.8f, maxSize = 0.3f, position = new Vector3(0f, 0.15f, 0f) };
            WeaponBurst rays = Streaks(12, new Vector2(3f, 8f), new Vector2(0.016f, 0.03f), Swatch.GeodePink, Swatch.LumeWhite, 34f, new Vector2(0.16f, 0.36f));
            rays.shapeRotation = new Vector3(-90f, 0f, 0f);
            WeaponBurst glare = Flash(new Vector2(0.9f, 1.2f), Swatch.GeodePink, Swatch.LumeViolet, new Vector2(0.1f, 0.14f), 0.5f);
            glare.position = new Vector3(0f, 0.4f, 0f);
            spire.burst = new[] { WeaponVfx.Burst(root.transform, crystal, chips), WeaponVfx.Burst(root.transform, particle, clouds), WeaponVfx.Burst(root.transform, rays.material, rays), WeaponVfx.Burst(root.transform, glare.material, glare) };
            WeaponBurst wreck = Splinters("Estilhacos", crystal, sliver, 0f, new Vector2(0.07f, 0.2f), new Vector2(1.5f, 5f));
            wreck.count = 18;
            wreck.shapeRadius = 0.28f;
            wreck.position = new Vector3(0f, 0.55f, 0f);
            WeaponBurst sparkle = Dust("Brilho", Swatch.GeodePink, Swatch.LumeWhite, 0f, new Vector2(0.03f, 0.08f), 0.1f);
            sparkle.count = 16;
            sparkle.speed = new Vector2(0.4f, 1.8f);
            sparkle.shapeRadius = 0.35f;
            sparkle.position = new Vector3(0f, 0.6f, 0f);
            sparkle.maxSize = 0.06f;
            spire.shatter = new[] { WeaponVfx.Burst(root.transform, crystal, wreck), WeaponVfx.Burst(root.transform, sparkle.material, sparkle) };
            spire.lamp = Lamp(root.transform, geodeLight, 0.7f, 5.5f, 2.6f);
            spire.lamp.enabled = false;
            return Save(root, "Espinho").GetComponent<GeodeSpire>();
        }

        static Mesh Strip(string name, int sides, System.Func<float, (Vector3 low, Vector3 high, Color a, Color b)> row)
        {
            var points = new Vector3[(sides + 1) * 2];
            var colors = new Color[points.Length];
            var triangles = new int[sides * 6];
            for (int i = 0; i <= sides; i++)
            {
                (Vector3 low, Vector3 high, Color a, Color b) = row(i / (float)sides);
                points[i * 2] = low;
                points[i * 2 + 1] = high;
                colors[i * 2] = a;
                colors[i * 2 + 1] = b;
                if (i == sides) break;
                int at = i * 6;
                triangles[at] = i * 2;
                triangles[at + 1] = i * 2 + 1;
                triangles[at + 2] = i * 2 + 2;
                triangles[at + 3] = i * 2 + 1;
                triangles[at + 4] = i * 2 + 3;
                triangles[at + 5] = i * 2 + 2;
            }
            var mesh = new Mesh { name = name, vertices = points, colors = colors, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, WeaponFxMaterials.meshFolder + "/" + name + ".asset");
        }

        static Color Fade(float alpha) => new Color(1f, 1f, 1f, alpha);

        static Mesh Wall(string name, float low, float high, float lowAlpha, float highAlpha) => Strip(name, 56, k =>
        {
            float a = k * Mathf.PI * 2f;
            var out1 = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            return (out1 + Vector3.up * low, out1 + Vector3.up * high, Fade(lowAlpha), Fade(highAlpha));
        });

        static Mesh Plate(string name, float inner, float outer, float innerAlpha, float outerAlpha) => Strip(name, 56, k =>
        {
            float a = k * Mathf.PI * 2f;
            var out1 = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            return (out1 * inner, out1 * outer, Fade(innerAlpha), Fade(outerAlpha));
        });

        static Mesh Spiral(string name, int arms, float turns)
        {
            const int steps = 26;
            var combine = new List<CombineInstance>();
            for (int arm = 0; arm < arms; arm++)
            {
                var points = new Vector3[(steps + 1) * 2];
                var colors = new Color[points.Length];
                var triangles = new int[steps * 6];
                for (int i = 0; i <= steps; i++)
                {
                    float k = i / (float)steps;
                    float a = arm * Mathf.PI * 2f / arms + k * turns * Mathf.PI * 2f;
                    float reach = Mathf.Lerp(1f, 0.1f, Mathf.Pow(k, 0.8f));
                    var ray = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                    float wide = 0.055f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(k * 1.15f)) * (1f - k * 0.4f);
                    points[i * 2] = ray * (reach - wide);
                    points[i * 2 + 1] = ray * (reach + wide);
                    float alpha = Mathf.Sin(Mathf.PI * k);
                    colors[i * 2] = Fade(alpha);
                    colors[i * 2 + 1] = Fade(alpha * 0.25f);
                    if (i == steps) break;
                    int at = i * 6;
                    triangles[at] = i * 2;
                    triangles[at + 1] = i * 2 + 1;
                    triangles[at + 2] = i * 2 + 2;
                    triangles[at + 3] = i * 2 + 1;
                    triangles[at + 4] = i * 2 + 3;
                    triangles[at + 5] = i * 2 + 2;
                }
                combine.Add(new CombineInstance { mesh = new Mesh { vertices = points, colors = colors, triangles = triangles } });
            }
            var mesh = new Mesh { name = name };
            mesh.CombineMeshes(combine.ToArray(), true, false);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return BuildKit.SaveMesh(mesh, WeaponFxMaterials.meshFolder + "/" + name + ".asset");
        }

        static SwellPart Part(Transform parent, string name, Mesh mesh, Color color, Vector3 from, Vector3 to, float seconds, float lag = 0f, float ease = 3f)
        {
            GameObject host = BuildKit.NewObject(name, parent);
            MeshRenderer skin = BuildKit.AddMesh(host, mesh, WeaponFxMaterials.Additive(), false);
            skin.lightProbeUsage = LightProbeUsage.Off;
            skin.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return new SwellPart { shape = host.transform, skin = skin, seconds = seconds, lag = lag, from = from, to = to, ease = ease, color = color };
        }

        static Mesh Loose(string part)
        {
            BlenderPart found = BlenderModel.Load("MELEE/efeitos_laminas").Part(part);
            return BuildKit.SaveMesh(found.ToMesh(part), WeaponFxMaterials.meshFolder + "/" + part + ".asset");
        }

        static BladeSwell Toll()
        {
            GameObject root = Root("AnelSineiro", 0f);
            var swell = root.AddComponent<BladeSwell>();
            var gold = new Color(2.1f, 1.25f, 0.42f, 0.95f);
            Vector3 low = new Vector3(0.12f, 0.5f, 0.12f);
            SwellPart runes = Part(root.transform, "Runas", Loose("AnelRunas"), gold, new Vector3(0.12f, 0.4f, 0.12f), new Vector3(0.94f, 0.95f, 0.94f), 0.8f);
            runes.turn = 26f;
            runes.fade = 1.1f;
            runes.attack = 0.3f;
            Mesh thin = Wall("ParedeFina", -0.012f, 0.012f, 1f, 1f);
            Mesh veil = Wall("ParedeVeu", -0.2f, 0.02f, 0f, 0.55f);
            SwellPart top = Part(root.transform, "Fio", thin, gold, low, new Vector3(1f, 1f, 1f), 0.62f);
            top.attack = 0.2f;
            top.shape.localPosition = new Vector3(0f, 0.34f, 0f);
            SwellPart bottom = Part(root.transform, "FioBaixo", thin, gold, low, new Vector3(1f, 1f, 1f), 0.62f);
            bottom.attack = 0.2f;
            bottom.shape.localPosition = new Vector3(0f, -0.4f, 0f);
            SwellPart curtain = Part(root.transform, "Veu", veil, new Color(1.5f, 0.75f, 0.2f, 0.45f), low, new Vector3(1f, 1.3f, 1f), 0.55f);
            SwellPart floor = Part(root.transform, "Chao", Plate("PratoAnel", 0.72f, 1f, 0f, 0.8f), new Color(1.5f, 0.8f, 0.24f, 0.7f), new Vector3(0.1f, 1f, 0.1f), Vector3.one, 0.7f);
            floor.shape.localPosition = new Vector3(0f, -0.98f, 0f);
            SwellPart echo = Part(root.transform, "Eco", thin, new Color(1.7f, 1f, 0.36f, 0.6f), low, new Vector3(0.82f, 1f, 0.82f), 0.62f, 0.16f);
            SwellPart second = Part(root.transform, "EcoChao", Plate("PratoAnel", 0.72f, 1f, 0f, 0.8f), new Color(1.2f, 0.6f, 0.16f, 0.45f), new Vector3(0.1f, 1f, 0.1f), Vector3.one * 0.8f, 0.7f, 0.18f);
            second.shape.localPosition = new Vector3(0f, -0.98f, 0f);
            swell.parts = new[] { runes, top, bottom, curtain, floor, echo, second };
            WeaponBurst dust = Streaks(44, new Vector2(7f, 11f), new Vector2(0.016f, 0.03f), Swatch.TorchGlow, Swatch.Flash, 4f, new Vector2(0.2f, 0.38f));
            dust.shape = ParticleSystemShapeType.Circle;
            dust.shapeRotation = new Vector3(90f, 0f, 0f);
            dust.shapeRadius = 0.6f;
            dust.gravity = 0f;
            swell.systems = new[] { WeaponVfx.Burst(root.transform, dust.material, dust) };
            swell.lamp = Lamp(root.transform, bellLight, -0.7f, 9f, 2.4f);
            swell.lamp.enabled = false;
            swell.lampPower = 2.4f;
            swell.lampSeconds = 0.5f;
            swell.lifetime = 1f;
            return Save(root, "AnelSineiro").GetComponent<BladeSwell>();
        }

        static BladeSwell Chime()
        {
            GameObject root = Root("NotaSineiro", 0f);
            var swell = root.AddComponent<BladeSwell>();
            GameObject face = BuildKit.NewObject("Face", root.transform);
            face.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Mesh ring = Plate("PratoNota", 0.86f, 1f, 0.1f, 1f);
            SwellPart first = Part(face.transform, "Anel", ring, new Color(2f, 1.2f, 0.42f, 0.8f), Vector3.one * 0.08f, Vector3.one * 0.46f, 0.3f);
            SwellPart next = Part(face.transform, "Eco", ring, new Color(1.7f, 0.95f, 0.3f, 0.55f), Vector3.one * 0.06f, Vector3.one * 0.68f, 0.38f, 0.07f);
            swell.parts = new[] { first, next };
            swell.lifetime = 0.5f;
            return Save(root, "NotaSineiro").GetComponent<BladeSwell>();
        }

        static BladeSwell OathBurst()
        {
            GameObject root = Root("ClaraoJuramento", 0f);
            var swell = root.AddComponent<BladeSwell>();
            Mesh emblem = Loose("Emblema");
            SwellPart figure = Part(root.transform, "Veu", emblem, new Color(1.5f, 2.6f, 3f, 0.95f), Vector3.one * 0.7f, Vector3.one * 1.9f, 0.55f, 0f, 4f);
            figure.grows = false;
            figure.drift = new Vector3(0f, 0.3f, 0.5f);
            figure.fade = 1.3f;
            SwellPart ghost = Part(root.transform, "VeuEco", emblem, new Color(0.5f, 1.3f, 2f, 0.5f), Vector3.one * 0.9f, Vector3.one * 2.7f, 0.7f, 0.06f, 4f);
            ghost.grows = false;
            ghost.drift = new Vector3(0f, 0.5f, 0.9f);
            SwellPart ring = Part(root.transform, "Chao", Plate("PratoAnel", 0.72f, 1f, 0f, 0.8f), new Color(0.7f, 1.6f, 2.1f, 0.8f), new Vector3(0.08f, 1f, 0.08f), Vector3.one, 0.5f);
            ring.shape.localPosition = new Vector3(0f, -1.18f, 0f);
            SwellPart wall = Part(root.transform, "Onda", Wall("ParedeVeu", -0.2f, 0.02f, 0f, 0.55f), new Color(0.6f, 1.5f, 2f, 0.4f), new Vector3(0.08f, 1f, 0.08f), new Vector3(1f, 2f, 1f), 0.45f);
            swell.parts = new[] { figure, ghost, ring, wall };
            WeaponBurst rays = Streaks(34, new Vector2(6f, 15f), new Vector2(0.018f, 0.036f), Swatch.LumeWhite, Swatch.HollowGlow, 62f, new Vector2(0.16f, 0.4f));
            rays.gravity = 0f;
            WeaponBurst star = Flash(new Vector2(1.7f, 2f), Swatch.LumeWhite, Swatch.HollowGlow, new Vector2(0.13f, 0.17f), 0.7f);
            swell.systems = new[] { WeaponVfx.Burst(root.transform, rays.material, rays), WeaponVfx.Burst(root.transform, star.material, star) };
            swell.lamp = Lamp(root.transform, oathLight, 0.2f, 13f, 4.4f);
            swell.lamp.transform.localPosition = new Vector3(0f, 0.3f, 1f);
            swell.lamp.enabled = false;
            swell.lampPower = 4.4f;
            swell.lampSeconds = 0.6f;
            swell.lifetime = 1f;
            return Save(root, "ClaraoJuramento").GetComponent<BladeSwell>();
        }

        static BladeSwell Whirl()
        {
            GameObject root = Root("RedemoinhoLume", 0f);
            var swell = root.AddComponent<BladeSwell>();
            SwellPart arms = Part(root.transform, "Bracos", Spiral("EspiralLume", 6, 0.6f), new Color(0.6f, 1.7f, 2.3f, 0.9f), Vector3.one * 1.15f, Vector3.one * 0.3f, 0.95f, 0f, 1.6f);
            arms.peaks = true;
            arms.turn = -260f;
            SwellPart faint = Part(root.transform, "BracosAltos", Spiral("EspiralLume", 6, 0.6f), new Color(0.3f, 0.9f, 1.8f, 0.5f), new Vector3(1f, 1f, 1f), new Vector3(0.24f, 1f, 0.24f), 0.9f, 0.08f, 1.8f);
            faint.shape.localPosition = new Vector3(0f, 0.75f, 0f);
            faint.peaks = true;
            faint.turn = -330f;
            SwellPart ring = Part(root.transform, "Anel", Plate("PratoAnel", 0.72f, 1f, 0f, 0.8f), new Color(0.5f, 1.4f, 2f, 0.7f), Vector3.one * 1.1f, Vector3.one * 0.3f, 0.7f, 0f, 1.6f);
            ring.peaks = true;
            swell.parts = new[] { arms, faint, ring };
            WeaponBurst pull = Streaks(40, new Vector2(-7f, -4.5f), new Vector2(0.018f, 0.032f), Swatch.LumeCyan, Swatch.LumeWhite, 4f, new Vector2(0.4f, 0.62f));
            pull.shape = ParticleSystemShapeType.Circle;
            pull.shapeRotation = new Vector3(90f, 0f, 0f);
            pull.shapeRadius = 4f;
            pull.gravity = -0.06f;
            pull.position = new Vector3(0f, 0.5f, 0f);
            swell.systems = new[] { WeaponVfx.Burst(root.transform, pull.material, pull) };
            swell.lamp = Lamp(root.transform, lumeLight, 0.4f, 9f, 2.6f);
            swell.lamp.enabled = false;
            swell.lampPower = 2.6f;
            swell.lampSeconds = 0.9f;
            swell.lifetime = 1.2f;
            return Save(root, "RedemoinhoLume").GetComponent<BladeSwell>();
        }

        static LumeWisp Wisp(Material crystal)
        {
            GameObject root = Root("FioLume", 0f);
            var wisp = root.AddComponent<LumeWisp>();
            GameObject core = BuildKit.NewObject("Miolo", root.transform);
            GameObject gem = BuildKit.NewObject("Gota", core.transform);
            gem.transform.localScale = Vector3.one * 0.16f;
            BuildKit.AddMesh(gem, Sliver("LascaLume", Swatch.LumeWhite, Swatch.LumeCyan), crystal, false);
            wisp.core = core.transform;
            var tail = root.AddComponent<TrailRenderer>();
            tail.sharedMaterial = WeaponFxMaterials.BladeTrail();
            tail.time = 0.34f;
            tail.minVertexDistance = 0.05f;
            tail.widthCurve = new AnimationCurve(new Keyframe(0f, 0.11f), new Keyframe(1f, 0f));
            var tint = new Gradient();
            tint.SetKeys(new[] { new GradientColorKey(new Color(0.85f, 1f, 1f), 0f), new GradientColorKey(new Color(0.12f, 0.5f, 1f), 1f) }, new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0f, 1f) });
            tail.colorGradient = tint;
            tail.shadowCastingMode = ShadowCastingMode.Off;
            tail.receiveShadows = false;
            wisp.tail = tail;
            wisp.motes = Drift(root.transform, Dust("Fagulhas", Swatch.LumeCyan, Swatch.LumeWhite, 34f, new Vector2(0.02f, 0.05f), -0.03f), Vector3.one * 0.06f, 34f);
            wisp.lamp = Lamp(root.transform, lumeLight, 0f, 4f, 1.6f);
            return Save(root, "FioLume").GetComponent<LumeWisp>();
        }

        static GameObject GeodeHit(Material crystal)
        {
            GameObject root = Root("CorteGeodo", 1f);
            WeaponBurst chips = Splinters("Lascas", crystal, Sliver("LascaGeodo", Swatch.GeodePink, Swatch.LumeViolet), 0f, new Vector2(0.03f, 0.085f), new Vector2(2f, 6f));
            chips.count = 9;
            chips.shape = ParticleSystemShapeType.Cone;
            chips.shapeAngle = 52f;
            chips.shapeRadius = 0.04f;
            WeaponVfx.Burst(root.transform, crystal, chips);
            Add(root, Streaks(14, new Vector2(3f, 8f), new Vector2(0.012f, 0.022f), Swatch.GeodePink, Swatch.LumeWhite, 66f, new Vector2(0.1f, 0.28f)));
            Add(root, Flash(new Vector2(0.45f, 0.6f), Swatch.GeodePink, Swatch.LumeWhite, new Vector2(0.06f, 0.09f), 0.3f));
            WeaponVfx.FlashLight(root.transform, 5f, 4.5f, geodeLight, 0.14f);
            return Save(root, "CorteGeodo");
        }

        static GameObject OathHit()
        {
            GameObject root = Root("CorteJuramento", 0.8f);
            Add(root, Streaks(12, new Vector2(3f, 8f), new Vector2(0.012f, 0.022f), Swatch.LumeWhite, Swatch.HollowGlow, 60f, new Vector2(0.09f, 0.24f)));
            Add(root, Flash(new Vector2(0.34f, 0.44f), Swatch.LumeWhite, Swatch.HollowGlow, new Vector2(0.05f, 0.08f), 0.24f));
            WeaponVfx.FlashLight(root.transform, 4f, 3.4f, oathLight, 0.12f);
            return Save(root, "CorteJuramento");
        }

        static GameObject BellSpark()
        {
            GameObject root = Root("CorteSineiro", 0.8f);
            Add(root, Streaks(13, new Vector2(3f, 9f), new Vector2(0.01f, 0.02f), Swatch.TorchGlow, Swatch.Flash, 74f, new Vector2(0.12f, 0.32f)));
            Add(root, Flash(new Vector2(0.32f, 0.44f), Swatch.TorchGlow, Swatch.Flash, new Vector2(0.05f, 0.08f), 0.24f));
            WeaponVfx.FlashLight(root.transform, 4f, 3.6f, bellLight, 0.13f);
            return Save(root, "CorteSineiro");
        }

        static GameObject LumeSpark()
        {
            GameObject root = Root("CorteLume", 1.2f);
            Add(root, Streaks(14, new Vector2(3f, 8f), new Vector2(0.014f, 0.026f), Swatch.LumeCyan, Swatch.LumeWhite, 68f, new Vector2(0.12f, 0.3f)));
            Add(root, Flash(new Vector2(0.5f, 0.66f), Swatch.LumeCyan, Swatch.LumeWhite, new Vector2(0.06f, 0.1f), 0.32f));
            WeaponBurst motes = Dust("Fagulhas", Swatch.LumeCyan, Swatch.LumeBlue, 0f, new Vector2(0.02f, 0.05f), -0.12f);
            motes.count = 10;
            motes.speed = new Vector2(0.3f, 1.4f);
            motes.maxSize = 0.05f;
            Add(root, motes);
            WeaponVfx.FlashLight(root.transform, 5f, 4.2f, lumeLight, 0.16f);
            return Save(root, "CorteLume");
        }
    }
}
