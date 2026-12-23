using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        sealed class LampDesign
        {
            public string id;
            public string name;
            public string noun;
            public string description;
            public MountKind mount;
            public BuildGroup group;
            public BuildTier tier;
            public float health = 120f;
            public Vector2Int size = Vector2Int.one;
            public int stack = 5;
            public int price;
            public float itemScale = 0.6f;
            public Bounds bounds;
            public Bounds[] boxes;
            public Color color = new Color(1f, 0.845f, 0.68f, 1f);
            public float intensity;
            public float range;
            public float flicker = 0.1f;
            public float sway = 0.006f;
            public float swing;
            public float flame;
            public bool hearth;
            public bool castShadow = true;
            public Vector3 iconEuler = new Vector3(12f, 0f, 0f);
            public Vector3 itemEuler = new Vector3(14f, -34f, 0f);
            public Vector3 holdEuler = new Vector3(0f, 90f, 0f);
        }

        sealed class LampRig
        {
            public Light light;
            public GameObject lit;
            public GameObject dark;
            public ParticleSystem flame;
            public Transform swing;
        }

        static readonly Color torchColor = new Color(1f, 0.75f, 0.54f, 1f);

        static IEnumerable<LampDesign> LampDesigns()
        {
            yield return new LampDesign
            {
                id = "tocha_parede",
                name = "Tocha de Parede",
                noun = "a tocha",
                description = "Tocha com suporte de ferro. Prende em qualquer parede.",
                mount = MountKind.Wall,
                tier = BuildTier.Wood,
                stack = 10,
                price = 25,
                itemScale = 0.8f,
                size = new Vector2Int(1, 2),
                bounds = new Bounds(new Vector3(0f, 0.04f, 0.17f), new Vector3(0.22f, 0.52f, 0.34f)),
                boxes = new[] { new Bounds(new Vector3(0f, 0.02f, 0.12f), new Vector3(0.13f, 0.46f, 0.24f)) },
                color = torchColor,
                intensity = 2.45f,
                range = 9.5f,
                flicker = 0.24f,
                sway = 0.022f,
                flame = 0.4f,
                castShadow = false,
                iconEuler = new Vector3(0f, -38f, 0f)
            };
            yield return new LampDesign
            {
                id = "tocha_chao",
                name = "Tocha de Chão",
                noun = "a tocha",
                description = "Tocha alta com pés de madeira. Fica em pé em qualquer piso, dentro ou fora de casa.",
                tier = BuildTier.Wood,
                price = 35,
                itemScale = 0.42f,
                size = new Vector2Int(1, 3),
                bounds = new Bounds(new Vector3(0f, 0.74f, 0f), new Vector3(0.5f, 1.48f, 0.5f)),
                boxes = new[] { new Bounds(new Vector3(0f, 0.06f, 0f), new Vector3(0.42f, 0.12f, 0.42f)), new Bounds(new Vector3(0f, 0.76f, 0f), new Vector3(0.16f, 1.36f, 0.16f)) },
                color = torchColor,
                intensity = 3f,
                range = 11f,
                flicker = 0.24f,
                sway = 0.024f,
                flame = 0.5f,
                iconEuler = new Vector3(0f, -30f, 0f)
            };
            yield return new LampDesign
            {
                id = "lampiao_mesa",
                name = "Lampião de Mesa",
                noun = "o lampião",
                description = "Lampião a querosene. Vai no chão ou em cima de caixas, mesas e bancadas.",
                tier = BuildTier.Metal,
                price = 90,
                itemScale = 0.75f,
                size = new Vector2Int(1, 2),
                bounds = new Bounds(new Vector3(0f, 0.27f, 0f), new Vector3(0.28f, 0.54f, 0.26f)),
                boxes = new[] { new Bounds(new Vector3(0f, 0.21f, 0f), new Vector3(0.24f, 0.42f, 0.22f)) },
                intensity = 1.85f,
                range = 9f,
                castShadow = false
            };
            yield return new LampDesign
            {
                id = "lampiao_teto",
                name = "Lampião de Teto",
                noun = "o lampião",
                description = "Lampião de vidro preso por uma corrente. Vai no teto e clareia o cômodo inteiro.",
                mount = MountKind.Ceiling,
                tier = BuildTier.Metal,
                price = 130,
                itemScale = 0.46f,
                size = new Vector2Int(1, 2),
                bounds = new Bounds(new Vector3(0f, -0.4f, 0f), new Vector3(0.38f, 0.8f, 0.38f)),
                boxes = new[] { new Bounds(new Vector3(0f, -0.54f, 0f), new Vector3(0.3f, 0.46f, 0.3f)) },
                intensity = 3f,
                range = 11f,
                swing = 1.4f,
                castShadow = false,
                iconEuler = new Vector3(0f, -24f, 0f)
            };
            yield return new LampDesign
            {
                id = "poste_madeira",
                name = "Poste de Madeira",
                noun = "o lampião",
                description = "Poste com um lampião pendurado. Bom para o quintal, o portão e os caminhos.",
                tier = BuildTier.Wood,
                health = 250f,
                stack = 2,
                price = 160,
                itemScale = 0.24f,
                size = new Vector2Int(1, 3),
                bounds = new Bounds(new Vector3(0f, 1.34f, 0.3f), new Vector3(0.44f, 2.6f, 1.1f)),
                boxes = new[] { new Bounds(new Vector3(0f, 1.3f, 0f), new Vector3(0.17f, 2.6f, 0.17f)), new Bounds(new Vector3(0f, 2.34f, 0.44f), new Vector3(0.1f, 0.12f, 0.78f)) },
                intensity = 5f,
                range = 15f,
                swing = 2.2f,
                iconEuler = new Vector3(0f, -52f, 0f)
            };
            yield return new LampDesign
            {
                id = "braseiro",
                name = "Braseiro",
                noun = "o braseiro",
                description = "Bacia de ferro cheia de brasa. É a luz mais forte, para salões e pátios.",
                tier = BuildTier.Metal,
                health = 250f,
                stack = 2,
                price = 190,
                itemScale = 0.42f,
                size = new Vector2Int(2, 2),
                bounds = new Bounds(new Vector3(0f, 0.44f, 0f), new Vector3(0.88f, 0.88f, 0.88f)),
                boxes = new[] { new Bounds(new Vector3(0f, 0.4f, 0f), new Vector3(0.68f, 0.72f, 0.68f)) },
                color = new Color(1f, 0.715f, 0.49f, 1f),
                intensity = 5.8f,
                range = 15f,
                flicker = 0.28f,
                sway = 0.035f,
                flame = 0.74f,
                hearth = true,
                iconEuler = new Vector3(24f, 0f, 0f)
            };
        }

        public static void RefreshLamps()
        {
            FireBuilder.Run();
            Run();
            ItemDatabaseBuilder.Run();
            IconBuilder.Run();
            BuildTools.BuildWindows();
        }

        static void AddLamps(List<BuildPiece> pieces, Context context)
        {
            bool background = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;
            foreach (LampDesign design in LampDesigns()) pieces.Add(CreatePiece(LampSpec(design, context), context));
            ShaderUtil.allowAsyncCompilation = background;
        }

        static Spec LampSpec(LampDesign design, Context context)
        {
            BlenderModel model = BlenderModel.Load("LUZ/" + design.id);
            var meshes = new Dictionary<string, Mesh>();
            var rig = new LampRig();
            ItemDefinition item = PlaceableItem(context, new ItemInfo { id = design.id, name = design.name, description = design.description, size = design.size, stack = design.stack, price = design.price, scale = design.itemScale, build = kit => LampParts(kit, model, design.bounds.center, "Corpo", "Pendente", "Apagado") });
            item.holdEuler = design.holdEuler;
            item.iconEuler = design.itemEuler;
            EditorUtility.SetDirty(item);
            BuildKit.SaveMesh(SingleKit(kit => LampParts(kit, model, design.bounds.center, "Corpo", "Pendente", "Brilho", "Vidro", "Chamas")), itemMeshFolder + "/" + design.id + IconBuilder.iconMeshSuffix);
            return new Spec
            {
                id = design.id,
                displayName = design.name,
                description = design.description,
                kind = PieceKind.Placeable,
                mount = design.mount,
                group = design.group,
                tier = design.tier,
                maxHealth = design.health,
                cost = Cost(item, 1),
                boundsCenter = design.bounds.center,
                boundsSize = design.bounds.size,
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                iconEuler = design.iconEuler,
                visual = (parts, ctx) => LampVisual(parts, ctx, design, model, meshes, rig),
                colliders = (root, parts) =>
                {
                    foreach (Bounds box in design.boxes) AddBox(root, box.center, box.size);
                },
                components = (root, parts, ctx) => LampComponents(root, design, rig)
            };
        }

        static void LampParts(MeshKit kit, BlenderModel model, Vector3 middle, params string[] names)
        {
            foreach (string name in names)
            {
                if (!model.Has(name)) continue;
                BlenderPart part = model.Part(name);
                part.AddTo(kit, part.pivot - middle);
            }
        }

        static GameObject LampPart(Parts parts, Transform parent, string label, string part, Material material, LampDesign design, BlenderModel model, Dictionary<string, Mesh> meshes)
        {
            if (!meshes.TryGetValue(part, out Mesh mesh)) meshes[part] = mesh = BuildKit.SaveMesh(model.Part(part).ToMesh(part), meshFolder + "/" + design.id + "_" + part.ToLowerInvariant() + ".asset");
            GameObject made = AddPart(parts, parent, label, mesh, material);
            made.transform.position = model.Part(part).pivot;
            return made;
        }

        static void LampVisual(
            Parts parts,
            Context context,
            LampDesign design,
            BlenderModel model,
            Dictionary<string, Mesh> meshes,
            LampRig rig
        )
        {
            GameObject body = LampPart(parts, parts.visual, "Corpo", "Corpo", context.lit, design, model, meshes);
            Transform holder = parts.visual;
            if (model.Has("Pendente"))
            {
                holder = BuildKit.NewObject("Balanco", parts.visual, parts.ghost ? ghostLayer : Layers.structure).transform;
                holder.position = model.Part("Pendente").pivot;
                GameObject hung = LampPart(parts, holder, "Pendente", "Pendente", context.lit, design, model, meshes);
                if (!parts.ghost) hung.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
            if (parts.ghost)
            {
                LampPart(parts, holder, "Chamas", model.Has("Chamas") ? "Chamas" : model.Has("Vidro") ? "Vidro" : "Brilho", context.lit, design, model, meshes);
                return;
            }
            if (!design.castShadow) body.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            rig.swing = holder != parts.visual ? holder : null;
            rig.lit = BuildKit.NewObject("Aceso", holder, Layers.structure);
            foreach (string name in new[] { "Brilho", "Vidro" })
            {
                if (model.Has(name)) Quiet(LampPart(parts, rig.lit.transform, name, name, context.glow, design, model, meshes));
            }
            if (model.Has("Apagado"))
            {
                rig.dark = LampPart(parts, holder, "Apagado", "Apagado", context.lit, design, model, meshes);
                Quiet(rig.dark);
                rig.dark.SetActive(false);
            }
            if (design.flame > 0f) rig.flame = LampFlame(parts.visual, model.Part("Fogo").pivot, design);
            GameObject lightObject = BuildKit.NewObject("Luz", parts.visual, Layers.structure);
            lightObject.transform.localPosition = model.Part("Luz").pivot;
            rig.light = lightObject.AddComponent<Light>();
            rig.light.type = LightType.Point;
            rig.light.color = design.color;
            rig.light.range = design.range;
            rig.light.intensity = design.intensity;
            rig.light.shadows = LightShadows.None;
        }

        static void Quiet(GameObject part)
        {
            var renderer = part.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        static ParticleSystem LampFlame(Transform parent, Vector3 position, LampDesign design)
        {
            if (!design.hearth)
            {
                ParticleSystem torch = FireBuilder.TorchLoop(parent, position, design.flame, Layers.structure);
                torch.GetComponent<ParticleSystemRenderer>().sharedMaterial = FireMaterials.torch;
                return torch;
            }
            ParticleSystem flames = FireBuilder.FlameLoop(parent, position, design.flame, 1f, Layers.structure);
            Transform smoke = flames.transform.Find("Fumaca");
            if (smoke != null) Object.DestroyImmediate(smoke.gameObject);
            return flames;
        }

        static void LampComponents(GameObject root, LampDesign design, LampRig rig)
        {
            var light = root.AddComponent<BaseLight>();
            light.lamp = rig.light;
            light.litParts = rig.lit;
            light.darkParts = rig.dark;
            light.flame = rig.flame;
            light.swing = rig.swing;
            light.swingAngle = design.swing;
            light.noun = design.noun;
            light.intensity = design.intensity;
            light.range = design.range;
            light.flicker = design.flicker;
            light.flickerSpeed = design.flame > 0f ? 6f : 2.2f;
            light.sway = design.sway;
            if (design.flame <= 0f)
            {
                light.lightSound = SfxId.LampSwitch;
                light.dousePitch = 0.88f;
                return;
            }
            light.douseSound = SfxId.FlamerStop;
            light.dousePitch = 1.35f;
            GameObject voice = BuildKit.NewObject("Som", rig.light.transform.parent, Layers.structure);
            voice.transform.position = rig.flame.transform.position;
            light.voice = voice.AddComponent<SoundLoop>();
            light.voice.sound = SfxId.TorchLight;
            light.voice.volume = design.hearth ? 0.75f : 0.4f;
            light.voice.range = design.hearth ? 16f : 9f;
        }
    }
}
