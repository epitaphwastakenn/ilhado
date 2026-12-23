using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        const string defenseMaterials = AssetPaths.root + "/Materials/Defesas";

        static readonly Swatch[] stateColors = { Swatch.Soot, Swatch.LightBladeGreen, Swatch.Fire, Swatch.LightBladeRed };

        sealed class DefenseKit
        {
            public string id;
            public BlenderModel model;
            public Dictionary<string, GameObject> rig = new Dictionary<string, GameObject>();
        }

        static void AddDefenses(List<BuildPiece> pieces, Context context)
        {
            BuildKit.EnsureFolder(defenseMaterials);
            pieces.Add(CreatePiece(WireSpec(context), context));
            pieces.Add(CreatePiece(TrapSpec(context), context));
            pieces.Add(CreatePiece(GeneratorSpec(context), context));
            BuildPiece sentry = CreatePiece(SentrySpec(context), context);
            ArmedIcon(sentry, context);
            pieces.Add(sentry);
        }

        static Spec DefenseSpec(
            DefenseKit kit,
            Context context,
            string name,
            string description,
            Vector2Int size,
            int stack,
            int price,
            float itemScale,
            Vector3 view,
            Bounds bounds,
            float health,
            BuildTier tier
        )
        {
            ItemDefinition item = PlaceableItem(context, new ItemInfo { id = kit.id, name = name, description = description, size = size, stack = stack, price = price, scale = itemScale, build = mesh => DefenseItem(mesh, kit.model, bounds.center) });
            item.iconEuler = view;
            EditorUtility.SetDirty(item);
            return new Spec
            {
                id = kit.id,
                displayName = name,
                description = description,
                kind = PieceKind.Placeable,
                group = BuildGroup.Defense,
                tier = tier,
                maxHealth = health,
                cost = Cost(item, 1),
                boundsCenter = bounds.center,
                boundsSize = bounds.size,
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                iconEuler = ViewToPose(view)
            };
        }

        static void Grasp(ItemDefinition item, float size, Vector3 grip, Vector3 hold)
        {
            item.gripSize = size;
            item.gripEuler = item.holdEuler;
            item.gripOffset = grip;
            item.holdOffset = hold;
            EditorUtility.SetDirty(item);
        }

        static void DefenseItem(MeshKit kit, BlenderModel model, Vector3 middle)
        {
            foreach (BlenderPart part in model.parts)
            {
                if (part.points.Length == 0) continue;
                bool blank = part.name.StartsWith("Luz") || part.name.StartsWith("Lente") || part.name == "Vidro";
                kit.Weave(part.points, part.normals, blank ? Dyed(part, Swatch.Soot) : part.uvs, part.triangles, part.pivot - middle);
            }
        }

        static Vector2[] Dyed(BlenderPart part, Swatch swatch)
        {
            var uvs = new Vector2[part.points.Length];
            for (int i = 0; i < uvs.Length; i++) uvs[i] = Palette.Uv(swatch);
            return uvs;
        }

        static Mesh DyedMesh(DefenseKit kit, string name, Swatch swatch)
        {
            BlenderPart part = kit.model.Part(name);
            Mesh mesh = part.ToMesh(kit.id + "_" + name.ToLowerInvariant() + "_" + swatch.ToString().ToLowerInvariant());
            mesh.SetUVs(0, Dyed(part, swatch));
            return BuildKit.SaveMesh(mesh, meshFolder + "/Defesa_" + mesh.name + ".asset");
        }

        static Mesh[] DyedMeshes(DefenseKit kit, string name, params Swatch[] swatches)
        {
            var meshes = new Mesh[swatches.Length];
            for (int i = 0; i < meshes.Length; i++) meshes[i] = DyedMesh(kit, name, swatches[i]);
            return meshes;
        }

        static GameObject DefensePart(Parts parts, DefenseKit kit, string name, Transform parent, Vector3 parentPivot, Material material, bool glows = false)
        {
            BlenderPart part = kit.model.Part(name);
            Mesh mesh = glows ? DyedMesh(kit, name, Swatch.Soot) : BuildKit.SaveMesh(part.ToMesh(kit.id + "_" + name.ToLowerInvariant()), meshFolder + "/Defesa_" + kit.id + "_" + name.ToLowerInvariant() + ".asset");
            GameObject made = AddPart(parts, parent, name, mesh, material);
            made.transform.localPosition = part.pivot - parentPivot;
            if (glows && !parts.ghost) Quiet(made);
            if (!parts.ghost) kit.rig[name] = made;
            return made;
        }

        static Transform Marker(DefenseKit kit, string name, Transform parent, Vector3 parentPivot)
        {
            Transform point = BuildKit.NewObject(name, parent, Layers.structure).transform;
            point.localPosition = kit.model.Part(name).pivot - parentPivot;
            return point;
        }

        static Material GlowLine(string name, Color color, float gain)
        {
            Shader shader = Shader.Find("Ilhado/LaserGlow");
            if (shader == null) throw new System.InvalidOperationException("[Builder] Shader \"Ilhado/LaserGlow\" não encontrado");
            var material = new Material(shader);
            material.SetFloat("_Beam", 1f);
            material.SetFloat("_Gain", gain);
            material.SetColor("_Color", color);
            return BuildKit.SaveAsset(material, defenseMaterials + "/" + name + ".mat");
        }

        static LineRenderer GlowBeam(string name, Transform parent, Material material, float width, int points)
        {
            LineRenderer line = BuildKit.NewObject(name, parent, Layers.structure).AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.positionCount = points;
            line.widthMultiplier = width;
            line.numCapVertices = 2;
            line.textureMode = LineTextureMode.Stretch;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.lightProbeUsage = LightProbeUsage.Off;
            line.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return line;
        }

        static void DefenseStore(GameObject root, string title, bool masculine, int width, int height)
        {
            var box = root.AddComponent<DefenseBox>();
            box.width = width;
            box.height = height;
            box.title = title;
            box.masculine = masculine;
        }

        static Spec WireSpec(Context context)
        {
            var kit = new DefenseKit { id = Defenses.wireId, model = BlenderModel.Load("DEFESAS/arame_farpado") };
            var top = new DefenseKit { id = "arame_farpado_muro", model = BlenderModel.Load("DEFESAS/arame_farpado_muro") };
            Spec spec = DefenseSpec(kit, context, "Arame Farpado", "Três metros de arame que prende e corta quem passar, até você. Vai no chão ou em cima de um muro, e um rolo emenda no outro.", new Vector2Int(3, 2), 5, 45, 0.24f, new Vector3(18f, 140f, 0f), new Bounds(new Vector3(0f, 0.45f, 0f), new Vector3(3f, 0.9f, 0.76f)), 220f, BuildTier.Wood);
            Transform tilt = null;
            GameObject ground = null;
            GameObject wall = null;
            Transform[] coils = null;
            void Shape(GameObject root)
            {
                var shape = root.AddComponent<WireShape>();
                shape.onGround = ground;
                shape.onWall = wall;
                shape.tilt = tilt;
                shape.coils = coils;
            }
            spec.visual = (parts, ctx) =>
            {
                int layer = parts.ghost ? ghostLayer : Layers.structure;
                tilt = BuildKit.NewObject("Inclinado", parts.visual, layer).transform;
                ground = BuildKit.NewObject("Chao", tilt, layer);
                wall = BuildKit.NewObject("Muro", tilt, layer);
                DefensePart(parts, kit, "Estacas", ground.transform, Vector3.zero, ctx.lit);
                GameObject low = DefensePart(parts, kit, "Rolo", ground.transform, Vector3.zero, ctx.lit);
                DefensePart(parts, top, "Suportes", wall.transform, Vector3.zero, ctx.lit);
                GameObject high = DefensePart(parts, top, "Rolo", wall.transform, Vector3.zero, ctx.lit);
                coils = new[] { low.transform, high.transform };
                wall.SetActive(false);
                if (parts.ghost) Shape(parts.visual.parent.gameObject);
            };
            spec.colliders = (root, parts) =>
            {
                for (int side = -1; side <= 1; side += 2) AddBox(ground, new Vector3(side * 0.98f, 0.45f, 0f), new Vector3(0.15f, 0.9f, 0.36f));
                AddBox(ground, new Vector3(0f, 0.45f, 0f), new Vector3(2.96f, 0.9f, 0.76f)).isTrigger = true;
                for (int side = -1; side <= 1; side++) AddBox(wall, new Vector3(side, 0.23f, 0f), new Vector3(0.07f, 0.46f, 0.24f));
                AddBox(wall, new Vector3(0f, 0.4f, 0f), new Vector3(2.96f, 0.8f, 0.66f)).isTrigger = true;
            };
            spec.components = (root, parts, ctx) =>
            {
                Shape(root);
                var wire = root.AddComponent<BarbedWire>();
                wire.shape = root.GetComponent<WireShape>();
                wire.groundArea = TriggerOf(ground);
                wire.wallArea = TriggerOf(wall);
            };
            return spec;
        }

        static BoxCollider TriggerOf(GameObject holder)
        {
            foreach (BoxCollider box in holder.GetComponents<BoxCollider>())
            {
                if (box.isTrigger) return box;
            }
            return null;
        }

        static Spec TrapSpec(Context context)
        {
            var kit = new DefenseKit { id = Defenses.trapId, model = BlenderModel.Load("DEFESAS/armadilha_escopeta") };
            Spec spec = DefenseSpec(kit, context, "Armadilha de Escopeta", "Dispara em bicho ou inimigo que cruzar os feixes vermelhos. Carregue com cartuchos 12. Não atira em você nem no seu grupo.", new Vector2Int(2, 2), 1, 260, 0.42f, new Vector3(16f, 146f, 0f), new Bounds(new Vector3(0f, 0.36f, 0.04f), new Vector3(0.46f, 0.72f, 0.7f)), 260f, BuildTier.Metal);
            Grasp(spec.item, 0.2f, new Vector3(0f, -0.01f, 0.075f), new Vector3(0f, -0.04f, 0.18f));
            spec.visual = (parts, ctx) =>
            {
                DefensePart(parts, kit, "Corpo", parts.visual, Vector3.zero, ctx.lit);
                DefensePart(parts, kit, "Canos", parts.visual, Vector3.zero, ctx.lit);
                DefensePart(parts, kit, "Lente", parts.visual, Vector3.zero, ctx.glow, true);
                for (int i = 0; i < 6; i++) DefensePart(parts, kit, "Cartucho" + i, parts.visual, Vector3.zero, ctx.lit);
            };
            spec.colliders = (root, parts) =>
            {
                AddBox(root, new Vector3(0f, 0.19f, -0.01f), new Vector3(0.46f, 0.38f, 0.5f));
                AddBox(root, new Vector3(0f, 0.54f, 0.02f), new Vector3(0.38f, 0.32f, 0.56f));
            };
            spec.components = (root, parts, ctx) =>
            {
                DefenseStore(root, "Armadilha de Escopeta", false, 3, 1);
                var trap = root.AddComponent<ShotgunTrap>();
                trap.muzzle = Marker(kit, "Boca", parts.visual, Vector3.zero);
                trap.barrels = kit.rig["Canos"].transform;
                trap.shells = new GameObject[6];
                for (int i = 0; i < 6; i++) trap.shells[i] = kit.rig["Cartucho" + i];
                trap.lens = kit.rig["Lente"].GetComponent<MeshFilter>();
                trap.lensMeshes = DyedMeshes(kit, "Lente", Swatch.Soot, Swatch.LightBladeRed);
                Material red = GlowLine("FeixeArmadilha", new Color(1f, 0.16f, 0.1f, 0.85f), 2.2f);
                trap.beams = new LineRenderer[3];
                for (int i = 0; i < 3; i++) trap.beams[i] = GlowBeam("Feixe" + i, parts.visual, red, 0.011f, 2);
            };
            return spec;
        }

        static Spec GeneratorSpec(Context context)
        {
            var kit = new DefenseKit { id = Defenses.generatorId, model = BlenderModel.Load("DEFESAS/gerador") };
            Spec spec = DefenseSpec(kit, context, "Gerador", "Dá energia para todas as sentinelas a até 20 metros. Abasteça com galões de gasolina: cada galão rende 20 minutos.", new Vector2Int(3, 2), 1, 420, 0.36f, new Vector3(18f, 148f, 0f), new Bounds(new Vector3(0f, 0.42f, 0f), new Vector3(0.9f, 0.84f, 0.62f)), 420f, BuildTier.Metal);
            Grasp(spec.item, 0.21f, new Vector3(0f, -0.045f, 0.105f), new Vector3(0f, -0.06f, 0.24f));
            GameObject engine = null;
            spec.visual = (parts, ctx) =>
            {
                engine = BuildKit.NewObject("Motor", parts.visual, parts.ghost ? ghostLayer : Layers.structure);
                DefensePart(parts, kit, "Corpo", engine.transform, Vector3.zero, ctx.lit);
                DefensePart(parts, kit, "Ponteiro", engine.transform, Vector3.zero, ctx.lit);
                DefensePart(parts, kit, "Luz", engine.transform, Vector3.zero, ctx.glow, true);
                DefensePart(parts, kit, "Vidro", engine.transform, Vector3.zero, ctx.glow, true);
            };
            spec.colliders = (root, parts) =>
            {
                AddBox(root, new Vector3(0f, 0.33f, 0f), new Vector3(0.86f, 0.66f, 0.6f));
                AddBox(root, new Vector3(0f, 0.7f, 0f), new Vector3(0.66f, 0.1f, 0.44f));
            };
            spec.components = (root, parts, ctx) =>
            {
                var generator = root.AddComponent<Generator>();
                generator.body = engine.transform;
                generator.needle = kit.rig["Ponteiro"].transform;
                generator.lamps = new[] { kit.rig["Luz"].GetComponent<MeshFilter>() };
                generator.lampMeshes = DyedMeshes(kit, "Luz", stateColors);
                generator.glass = kit.rig["Vidro"].GetComponent<MeshFilter>();
                generator.glassMeshes = DyedMeshes(kit, "Vidro", Swatch.MetalLight, Swatch.Flash);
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
                generator.smoke = Exhaust(pipe.gameObject, ctx);
                GameObject voice = BuildKit.NewObject("Som", parts.visual, Layers.structure);
                voice.transform.localPosition = new Vector3(0f, 0.35f, 0f);
                generator.voice = voice.AddComponent<SoundLoop>();
                generator.voice.sound = SfxId.GeneratorLoop;
                generator.voice.fadeIn = 0.9f;
                generator.voice.fadeOut = 0.35f;
                generator.linkTemplate = GlowBeam("Ligacao", parts.visual, GlowLine("LigacaoEnergia", new Color(1f, 0.74f, 0.2f, 0.9f), 1.8f), 0.045f, 14);
                generator.linkTemplate.gameObject.SetActive(false);
            };
            return spec;
        }

        static ParticleSystem Exhaust(GameObject holder, Context context)
        {
            ParticleSystem smoke = LoopParticles(holder, context.dust, 9f, 1.7f, 0.75f, 0.24f);
            ParticleSystem.MainModule main = smoke.main;
            main.playOnAwake = false;
            main.startColor = new Color(0.3f, 0.3f, 0.32f, 0.34f);
            main.gravityModifier = -0.03f;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            ParticleSystem.ShapeModule shape = smoke.shape;
            shape.angle = 11f;
            shape.radius = 0.012f;
            ParticleSystem.SizeOverLifetimeModule size = smoke.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.25f), new Keyframe(1f, 1.5f)));
            ParticleSystem.ColorOverLifetimeModule color = smoke.colorOverLifetime;
            color.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0f, 1f) });
            color.color = new ParticleSystem.MinMaxGradient(fade);
            return smoke;
        }

        static Spec SentrySpec(Context context)
        {
            var kit = new DefenseKit { id = Defenses.sentryId, model = BlenderModel.Load("DEFESAS/sentinela") };
            Spec spec = DefenseSpec(kit, context, "Sentinela", "Torreta que atira sozinha com qualquer arma de fogo que você puser nela, com os acessórios e tudo. Precisa de munição e de um gerador ligado a até 20 metros.", new Vector2Int(3, 3), 1, 900, 0.34f, new Vector3(14f, 146f, 0f), new Bounds(new Vector3(0f, 0.63f, 0f), new Vector3(0.84f, 1.26f, 0.84f)), 450f, BuildTier.Metal);
            Grasp(spec.item, 0.24f, new Vector3(0f, 0.03f, 0.01f), new Vector3(0f, 0.04f, 0.1f));
            Transform yaw = null;
            Transform pitch = null;
            Vector3 yawPivot = kit.model.Part("Giro").pivot;
            Vector3 pitchPivot = kit.model.Part("Olho").pivot;
            spec.visual = (parts, ctx) =>
            {
                int layer = parts.ghost ? ghostLayer : Layers.structure;
                DefensePart(parts, kit, "Tripe", parts.visual, Vector3.zero, ctx.lit);
                yaw = BuildKit.NewObject("Giro", parts.visual, layer).transform;
                yaw.localPosition = yawPivot;
                DefensePart(parts, kit, "Giro", yaw, yawPivot, ctx.lit);
                DefensePart(parts, kit, "Luz", yaw, yawPivot, ctx.glow, true);
                pitch = BuildKit.NewObject("Berco", yaw, layer).transform;
                pitch.localPosition = pitchPivot - yawPivot;
                DefensePart(parts, kit, "Olho", pitch, pitchPivot, ctx.lit);
                DefensePart(parts, kit, "Lente", pitch, pitchPivot, ctx.glow, true);
                DefensePart(parts, kit, "GarraE", pitch, pitchPivot, ctx.lit).transform.localPosition = new Vector3(0.016f, 0f, 0f);
                DefensePart(parts, kit, "GarraD", pitch, pitchPivot, ctx.lit).transform.localPosition = new Vector3(-0.016f, 0f, 0f);
            };
            spec.colliders = (root, parts) =>
            {
                AddBox(root, new Vector3(0f, 0.36f, 0f), new Vector3(0.56f, 0.72f, 0.56f));
                AddBox(root, new Vector3(0f, 0.98f, 0f), new Vector3(0.72f, 0.52f, 0.34f));
            };
            spec.components = (root, parts, ctx) =>
            {
                DefenseStore(root, "Sentinela", false, 6, 4);
                var sentry = root.AddComponent<Sentry>();
                sentry.yawPart = yaw;
                sentry.pitchPart = pitch;
                sentry.leftPad = kit.rig["GarraD"].transform;
                sentry.rightPad = kit.rig["GarraE"].transform;
                GameObject gun = BuildKit.NewObject("Arma", pitch, Layers.structure);
                sentry.gunHolder = gun.transform;
                sentry.gunRenderer = BuildKit.AddMesh(gun, null, ctx.lit);
                sentry.gunFilter = gun.GetComponent<MeshFilter>();
                sentry.gunRenderer.enabled = false;
                sentry.socket = Marker(kit, "Tomada", parts.visual, Vector3.zero);
                sentry.lamps = new[]
                {
                    new FurnitureSkin { filter = kit.rig["Luz"].GetComponent<MeshFilter>(), meshes = DyedMeshes(kit, "Luz", stateColors) },
                    new FurnitureSkin { filter = kit.rig["Lente"].GetComponent<MeshFilter>(), meshes = DyedMeshes(kit, "Lente", stateColors) }
                };
                GameObject voice = BuildKit.NewObject("Servo", yaw, Layers.structure);
                sentry.servo = voice.AddComponent<SoundLoop>();
                sentry.servo.sound = SfxId.TurretLoop;
                sentry.servo.range = 18f;
                sentry.servo.fadeIn = 0.08f;
                sentry.servo.fadeOut = 0.14f;
            };
            return spec;
        }

        static void ArmedIcon(BuildPiece piece, Context context)
        {
            ItemDefinition rifle = FindItem("fuzil_ak");
            if (rifle == null || rifle.mesh == null || piece.item == null) return;
            GameObject model = Object.Instantiate(piece.ghostPrefab);
            GameObject gun = BuildKit.NewObject("Arma", model.transform, ghostLayer);
            BuildKit.AddMesh(gun, rifle.mesh, context.lit);
            float height = rifle.weapon != null ? rifle.weapon.muzzleLocal.y : 0.045f;
            gun.transform.localPosition = new Vector3(0f, 1.12f - height, -0.06f);
            Sprite icon = RenderIcon(model, context.lit, ViewToPose(new Vector3(12f, 132f, 0f)), iconFolder + "/" + piece.id + ".png");
            Object.DestroyImmediate(model);
            if (icon == null) return;
            piece.icon = icon;
            piece.item.icon = icon;
            EditorUtility.SetDirty(piece.item);
        }
    }
}
