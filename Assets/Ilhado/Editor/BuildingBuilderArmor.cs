using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        const string armorModel = "BASE/blindagem";

        sealed class Armor
        {
            public readonly BlenderModel model;
            public readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();

            public Armor(string path)
            {
                model = BlenderModel.Load(path);
            }
        }

        static Mesh ArmorMesh(Context context, string name)
        {
            if (context.armor == null) context.armor = new Armor(armorModel);
            if (context.armor.meshes.TryGetValue(name, out Mesh mesh)) return mesh;
            mesh = BuildKit.SaveMesh(SealArmor(context.armor.model.Part(name), name), meshFolder + "/" + name + ".asset");
            context.armor.meshes[name] = mesh;
            return mesh;
        }

        static GameObject LeveledPart(Parts parts, Transform parent, string name, Mesh first, string armor, Context context)
        {
            GameObject body = AddPart(parts, parent, name, first, context.lit);
            AddLevels(parts, parent, name, body, armor, context);
            return body;
        }

        static GameObject LeveledHolder(Parts parts, Transform parent, string name, Mesh first, string armor, Context context)
        {
            GameObject holder = BuildKit.NewObject(name, parent, Layers.structure);
            LeveledPart(parts, holder.transform, "Nivel1", first, armor, context);
            return holder;
        }

        static void AddLevels(Parts parts, Transform parent, string name, GameObject body, string armor, Context context)
        {
            if (parts.ghost) return;
            parts.levelParts.Add(body);
            parts.partLevels.Add(0);
            for (int level = 1; level <= StructurePiece.maxLevel; level++)
            {
                GameObject part = AddPart(parts, parent, name.StartsWith("Nivel") ? "Nivel" + (level + 1) : name + "Nivel" + (level + 1), ArmorMesh(context, armor + "_" + (level + 1)), context.lit);
                part.SetActive(false);
                parts.levelParts.Add(part);
                parts.partLevels.Add(level);
            }
        }

        static void BuildUpgradeVfx(Context context, string[] shapes, Vector3[] centers, Vector3[] sizes)
        {
            for (int i = 0; i < shapes.Length; i++)
            {
                for (int level = 1; level <= StructurePiece.maxLevel; level++)
                {
                    string key = LevelKey("melhoria_", shapes[i], level);
                    context.vfx[key] = UpgradePrefab(context, key, centers[i], sizes[i], level);
                }
            }
        }

        static void BuildArmorDebris(Context context, string[] shapes, Vector3[] centers, Vector3[] sizes, int[] counts)
        {
            for (int i = 0; i < shapes.Length; i++)
            {
                for (int level = 1; level <= StructurePiece.maxLevel; level++)
                {
                    string key = LevelKey("destrocos_blindagem_", shapes[i], level);
                    context.vfx[key] = DebrisPrefab(context, LevelRubble(context, level), key, centers[i], sizes[i], counts[i]);
                }
            }
        }

        static string LevelKey(string prefix, string shape, int level) => prefix + shape + "_" + (level + 1);

        static GameObject[] LevelFx(Context context, Spec spec, string prefix)
        {
            if (!StructurePiece.HasLevels(spec.kind, spec.tier)) return new GameObject[0];
            var effects = new GameObject[StructurePiece.maxLevel];
            for (int i = 0; i < effects.Length; i++) effects[i] = Vfx(context, LevelKey(prefix, spec.debris, i + 1));
            return effects;
        }

        static GameObject UpgradePrefab(Context context, string name, Vector3 center, Vector3 size, int level)
        {
            bool top = level == StructurePiece.maxLevel;
            float area = Mathf.Max(1f, size.x * Mathf.Max(size.y, size.z) / 4f);
            GameObject root = BuildKit.NewObject(name);
            root.AddComponent<VfxPlayer>().lifetime = 2.2f;
            FxParticles.Add(root.transform, SparkSpec(context, Mathf.RoundToInt((top ? 40f : 28f) * area), center, size * 1.04f, top ? 6.5f : 5f));
            Color glint = Palette.ColorOf(top ? Swatch.Gold : Swatch.Ice);
            FxParticles.Add(root.transform, new FxSpec { name = "Brilhos", kind = FxKind.Glow, material = context.glint, count = Mathf.RoundToInt((top ? 14f : 8f) * area), life = new Vector2(0.4f, 0.9f), speed = new Vector2(0.05f, 0.4f), size = new Vector2(0.025f, 0.06f), shape = ParticleSystemShapeType.Box, shapePosition = center, shapeScale = size * 1.1f, scatter = 1f, rise = new Vector2(0.05f, 0.35f), colorA = glint, colorB = Color.Lerp(glint, Color.white, 0.6f), grow = FxParticles.Curve((0f, 0f), (0.25f, 1f), (0.5f, 0.5f), (0.7f, 0.9f), (1f, 0f)), fudge = -4f });
            FxParticles.Add(root.transform, DustSpec(context, Mathf.RoundToInt(5f * area), center, size, new Vector2(0.5f, 0.9f), new Color(0.6f, 0.6f, 0.6f)));
            Vector3 facing = size.y < 1f ? Vector3.up : Vector3.forward;
            for (int side = -1; side <= 1; side += 2) WeaponVfx.FlashLight(root.transform, 4.5f, top ? 6f : 4.5f, Palette.ColorOf(top ? Swatch.HotSpark : Swatch.Ice), 0.45f).transform.localPosition = center + facing * (side * 0.95f);
            return BuildKit.SavePrefab(root, vfxFolder + "/" + name + ".prefab");
        }
    }
}
