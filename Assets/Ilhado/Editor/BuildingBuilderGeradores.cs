using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        sealed class GeneratorDesign
        {
            public string id;
            public string name;
            public string description;
            public Vector2Int size = new Vector2Int(3, 2);
            public int price;
            public Rarity rarity;
            public float itemScale;
            public float health;
            public Bounds bounds;
            public Bounds[] solids;
            public float gripSize;
            public Vector3 grip;
            public Vector3 hold;
            public float tank = 60f;
            public float rate = 0.67f;
            public float range = 20f;
            public bool muffled;
            public SfxId voice = SfxId.GeneratorLoop;
            public float voiceVolume = 1f;
            public float voiceRange;
            public float smoke = 1f;
            public float lampRange = 9f;
        }

        static Bounds Zone(float x, float y, float z, float width, float height, float depth) => new Bounds(new Vector3(x, y, z), new Vector3(width, height, depth));

        static IEnumerable<GeneratorDesign> GeneratorDesigns()
        {
            yield return new GeneratorDesign
            {
                id = Defenses.generatorId,
                name = "Gerador",
                description = "Dá energia para todas as sentinelas a até 20 metros. O tanque leva 60 litros e dura uma hora e meia ligado. Abasteça com um galão de gasolina.",
                price = 420,
                itemScale = 0.36f,
                health = 420f,
                bounds = Zone(0f, 0.42f, 0f, 0.9f, 0.84f, 0.62f),
                solids = new[] { Zone(0f, 0.33f, 0f, 0.86f, 0.66f, 0.6f), Zone(0f, 0.7f, 0f, 0.66f, 0.1f, 0.44f) },
                gripSize = 0.21f,
                grip = new Vector3(0f, -0.045f, 0.105f),
                hold = new Vector3(0f, -0.06f, 0.24f)
            };
            yield return new GeneratorDesign
            {
                id = "gerador_silencioso",
                name = "Gerador Silencioso",
                description = "Um gerador dentro de uma caixa acústica, com um silenciador de arma no escapamento. Ninguém acreditou, mas funciona: só dá para ouvir a menos de 8 metros. Mesma energia e mesmo tanque do gerador comum.",
                price = 1300,
                rarity = Rarity.Epic,
                itemScale = 0.34f,
                health = 480f,
                bounds = Zone(-0.03f, 0.45f, 0f, 1f, 0.9f, 0.62f),
                solids = new[] { Zone(0f, 0.36f, 0f, 0.9f, 0.6f, 0.58f), Zone(-0.05f, 0.78f, -0.075f, 0.94f, 0.22f, 0.22f) },
                gripSize = 0.22f,
                grip = new Vector3(0f, -0.045f, 0.105f),
                hold = new Vector3(0f, -0.06f, 0.24f),
                muffled = true,
                voice = SfxId.GeneratorQuietLoop,
                voiceRange = 8f,
                smoke = 0.55f
            };
            yield return new GeneratorDesign
            {
                id = "gerador_industrial",
                name = "Gerador Industrial",
                description = "Quatro geradores viraram um só: tanque de 240 litros, energia para as sentinelas a até 40 metros e três horas ligado gastando como dois. Dá para ouvir de longe.",
                size = new Vector2Int(4, 3),
                price = 1700,
                rarity = Rarity.Rare,
                itemScale = 0.2f,
                health = 1500f,
                bounds = Zone(0f, 0.72f, 0f, 2.2f, 1.44f, 0.98f),
                solids = new[] { Zone(0f, 0.14f, 0f, 2.2f, 0.28f, 0.98f), Zone(0f, 0.8f, 0f, 2.1f, 1.06f, 0.86f) },
                gripSize = 0.26f,
                grip = new Vector3(0f, -0.045f, 0.12f),
                hold = new Vector3(0f, -0.06f, 0.26f),
                tank = 240f,
                rate = 1.34f,
                range = 40f,
                voice = SfxId.GeneratorBigLoop,
                smoke = 2.2f,
                lampRange = 12f
            };
            yield return new GeneratorDesign
            {
                id = "gerador_industrial_silencioso",
                name = "Gerador Industrial Silencioso",
                description = "O gerador industrial fechado em uma cabine acústica, com um silenciador do tamanho de um canhão amarrado no teto. Tanque de 240 litros, alcance de 40 metros e quase nenhum barulho.",
                size = new Vector2Int(4, 3),
                price = 2700,
                rarity = Rarity.Epic,
                itemScale = 0.2f,
                health = 1700f,
                bounds = Zone(0f, 0.8f, 0f, 2.24f, 1.6f, 0.98f),
                solids = new[] { Zone(0f, 0.57f, 0f, 2.16f, 1.14f, 0.96f), Zone(-0.14f, 1.38f, -0.08f, 2f, 0.4f, 0.4f) },
                gripSize = 0.26f,
                grip = new Vector3(0f, -0.045f, 0.12f),
                hold = new Vector3(0f, -0.06f, 0.26f),
                tank = 240f,
                rate = 1.34f,
                range = 40f,
                muffled = true,
                voice = SfxId.GeneratorQuietLoop,
                voiceVolume = 1f,
                voiceRange = 8f,
                smoke = 1.3f,
                lampRange = 12f
            };
        }

        static void Soften(Mesh mesh)
        {
            if (mesh == null || mesh.lodCount > 1) return;
            MeshLodUtility.GenerateMeshLods(mesh, MeshLodUtility.LodGenerationFlags.DiscardOddLevels, 4);
            EditorUtility.SetDirty(mesh);
        }

        static Spec GeneratorSpec(GeneratorDesign design, Context context)
        {
            var kit = new DefenseKit { id = design.id, model = BlenderModel.Load("DEFESAS/" + design.id) };
            Spec spec = DefenseSpec(kit, context, design.name, design.description, design.size, 1, design.price, design.itemScale, new Vector3(18f, 148f, 0f), design.bounds, design.health, BuildTier.Metal);
            spec.item.rarity = design.rarity;
            Soften(spec.item.mesh);
            Grasp(spec.item, design.gripSize, design.grip, design.hold);
            GameObject engine = null;
            spec.visual = (parts, ctx) =>
            {
                engine = BuildKit.NewObject("Motor", parts.visual, parts.ghost ? ghostLayer : Layers.structure);
                GameObject shell = DefensePart(parts, kit, "Corpo", engine.transform, Vector3.zero, ctx.lit);
                if (!parts.ghost) Soften(shell.GetComponent<MeshFilter>().sharedMesh);
                DefensePart(parts, kit, "Ponteiro", engine.transform, Vector3.zero, ctx.lit);
                if (kit.model.Has("Ventoinha")) DefensePart(parts, kit, "Ventoinha", engine.transform, Vector3.zero, ctx.lit);
                if (kit.model.Has("Tampa")) DefensePart(parts, kit, "Tampa", engine.transform, Vector3.zero, ctx.lit);
                DefensePart(parts, kit, "Luz", engine.transform, Vector3.zero, ctx.glow, true);
                DefensePart(parts, kit, "Vidro", engine.transform, Vector3.zero, ctx.glow, true);
            };
            spec.colliders = (root, parts) =>
            {
                foreach (Bounds solid in design.solids) AddBox(root, solid.center, solid.size);
            };
            spec.components = (root, parts, ctx) =>
            {
                var generator = root.AddComponent<Generator>();
                generator.tankLiters = design.tank;
                generator.litersPerMinute = design.rate;
                generator.powerRange = design.range;
                generator.muffled = design.muffled;
                generator.body = engine.transform;
                generator.needle = kit.rig["Ponteiro"].transform;
                generator.fan = kit.rig.TryGetValue("Ventoinha", out GameObject fan) ? fan.transform : null;
                generator.flap = kit.rig.TryGetValue("Tampa", out GameObject flap) ? flap.transform : null;
                generator.lamps = new[] { kit.rig["Luz"].GetComponent<MeshFilter>() };
                generator.lampMeshes = DyedMeshes(kit, "Luz", stateColors);
                generator.glass = kit.rig["Vidro"].GetComponent<MeshFilter>();
                generator.glassMeshes = DyedMeshes(kit, "Vidro", Swatch.MetalLight, Swatch.Flash);
                generator.lampRange = design.lampRange;
                GameObject holder = BuildKit.NewObject("Lampada", parts.visual, Layers.structure);
                holder.transform.localPosition = kit.model.Part("Clarao").pivot + new Vector3(0f, 0.02f, 0.06f);
                generator.lamp = holder.AddComponent<Light>();
                generator.lamp.type = LightType.Point;
                generator.lamp.color = new Color(1f, 0.93f, 0.78f, 1f);
                generator.lamp.range = generator.lampRange;
                generator.lamp.intensity = generator.lampIntensity;
                generator.lamp.shadows = LightShadows.None;
                generator.socket = Marker(kit, "Tomada", parts.visual, Vector3.zero);
                Transform pipe = Marker(kit, "Escape", parts.visual, Vector3.zero);
                generator.smoke = Exhaust(pipe, ctx, design);
                GameObject voice = BuildKit.NewObject("Som", parts.visual, Layers.structure);
                voice.transform.localPosition = new Vector3(0f, 0.35f, 0f);
                generator.voice = voice.AddComponent<SoundLoop>();
                generator.voice.sound = design.voice;
                generator.voice.range = design.voiceRange;
                generator.voice.fadeIn = 0.9f;
                generator.voice.fadeOut = 0.35f;
                generator.voiceVolume = design.voiceVolume;
                generator.linkTemplate = GlowBeam("Ligacao", parts.visual, GlowLine("LigacaoEnergia", new Color(1f, 0.74f, 0.2f, 0.9f), 1.8f), 0.045f, 14);
                generator.linkTemplate.gameObject.SetActive(false);
            };
            return spec;
        }

        static ParticleSystem Exhaust(Transform pipe, Context context, GeneratorDesign design)
        {
            float wide = Mathf.Sqrt(design.smoke);
            Color dark = design.muffled ? new Color(0.56f, 0.57f, 0.6f, 0.6f) : new Color(0.2f, 0.2f, 0.22f, 0.85f);
            Color light = design.muffled ? new Color(0.76f, 0.77f, 0.8f, 0.45f) : new Color(0.38f, 0.38f, 0.41f, 0.7f);
            return FxParticles.Add(pipe, new FxSpec
            {
                name = "Fumaca",
                kind = FxKind.Volume,
                material = context.dust,
                layer = Layers.structure,
                loop = true,
                rate = 9f * wide,
                limit = 40,
                life = new Vector2(0.9f, 1.9f),
                speed = new Vector2(0.5f, 1f) * wide,
                size = new Vector2(0.13f, 0.24f) * wide,
                turn = new Vector2(0f, 360f),
                spin = new Vector2(-40f, 40f),
                mirror = true,
                shape = ParticleSystemShapeType.Cone,
                angle = 8f,
                radius = 0.014f * wide,
                shapeTurn = design.muffled ? new Vector3(0f, -90f, 0f) : new Vector3(-90f, 0f, 0f),
                drag = 0.08f,
                dragSpeed = 0.5f,
                framePower = 0.6f,
                colorA = dark,
                colorB = light,
                fade = FxParticles.Alpha((0f, 0f), (0.08f, 0.8f), (0.45f, 0.42f), (1f, 0f)),
                grow = FxParticles.Curve((0f, 0.45f), (0.3f, 1.1f), (1f, 2.1f)),
                rise = new Vector2(0.25f, 0.6f)
            });
        }
    }
}
