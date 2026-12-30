using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado.EditorTools
{
    [NoAutoStaticsCleanup]
    public static partial class WeaponBuilder
    {
        const string attachFolder = meshFolder + "/Acessorios";
        const string attachPrefabs = AssetPaths.root + "/Prefabs/Acessorios";
        const string attachLibraryPath = AssetPaths.root + "/Resources/" + AttachmentLibrary.resourcePath + ".asset";

        static readonly List<BareGun> bareGuns = new List<BareGun>();
        static readonly Color reticleRed = new Color(1f, 0.09f, 0.05f, 1f);

        static void KeepBare(string id, WeaponModel model)
        {
            if (!WeaponMounts.TryGet(id, out WeaponMount mount) || mount.bridge) return;
            if (model.sightRanges.Count == 0 && !model.parts.Exists(part => part.sightRanges.Count > 0)) return;
            var parts = new Mesh[model.parts.Count];
            for (int i = 0; i < parts.Length; i++)
            {
                ModelPart part = model.parts[i];
                if (part.sightRanges.Count > 0) parts[i] = BuildKit.SaveMesh(WithoutSights(part.kit, part.sightRanges), attachFolder + "/" + id + "_nua" + i + ".asset");
            }
            KeepBare(id, BuildKit.SaveMesh(WithoutSights(model.kit, model.sightRanges), attachFolder + "/" + id + "_nua.asset"), parts);
        }

        static void KeepBare(string id, Mesh body, Mesh[] parts)
        {
            var gun = new BareGun { id = id, body = body, parts = parts };
            WeaponModel irons = WeaponModels.BackupIrons(id);
            if (irons != null)
            {
                gun.irons = BuildKit.SaveMesh(irons.kit, attachFolder + "/" + id + "_miras.asset");
                gun.ironHeight = irons.sightHeight;
            }
            bareGuns.RemoveAll(known => known.id == id);
            bareGuns.Add(gun);
        }

        static Mesh WithoutSights(MeshKit kit, List<Vector2Int> sights)
        {
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var paints = new List<Vector2>();
            var order = new List<int>();
            kit.CopyTo(points, normals, paints, order);
            var kept = new List<int>(order.Count);
            for (int i = 0; i < order.Count; i += 3)
            {
                int corner = order[i];
                if (sights.Exists(range => corner >= range.x && corner < range.y)) continue;
                kept.Add(order[i]);
                kept.Add(order[i + 1]);
                kept.Add(order[i + 2]);
            }
            var renumbered = new Dictionary<int, int>();
            var used = new List<int>();
            for (int i = 0; i < kept.Count; i++)
            {
                if (!renumbered.TryGetValue(kept[i], out int index))
                {
                    index = used.Count;
                    renumbered[kept[i]] = index;
                    used.Add(kept[i]);
                }
                kept[i] = index;
            }
            var mesh = new Mesh { indexFormat = used.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(used.ConvertAll(i => points[i]));
            mesh.SetNormals(used.ConvertAll(i => normals[i]));
            mesh.SetUVs(0, used.ConvertAll(i => paints[i]));
            mesh.SetTriangles(kept, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        static Mesh AttachMesh(BlenderModel model, string name, params string[] parts) => BuildKit.SaveMesh(Gather(model, Matrix4x4.identity, parts), attachFolder + "/" + name + ".asset");

        static void BuildAttachments(Material lit)
        {
            BlenderModel model = BlenderModel.Load("ATTACH/acessorios");
            var library = ScriptableObject.CreateInstance<AttachmentLibrary>();
            Mesh barrel = AttachMesh(model, "Cano", "Cano");
            Mesh shortBarrel = AttachMesh(model, "CanoCurto", "CanoCurto");
            Mesh leg = AttachMesh(model, "Perna", "Perna");
            Mesh folded = FoldedLegs(model);
            Mesh grenadier = AttachMesh(model, "LancaGranadas", "LancaGranadas");
            Mesh shortGrenadier = AttachMesh(model, "LancaCurto", "LancaCurto");
            Mesh rest = AttachMesh(model, "Bipe", "Bipe");
            Mesh pointer = AttachMesh(model, "Laser", "Laser");
            library.models = new[]
            {
                new AttachmentModel { id = "mira_holografica", mesh = AttachMesh(model, "Holografica", "Holografica"), view = SightGear("Holografica", new Vector3(0f, 0.0385f, 0.012f), new Vector2(0.046f, 0.04f), 0f), sightHeight = 0.0385f },
                new AttachmentModel { id = "mira_2x", mesh = AttachMesh(model, "Dobro", "Dobro"), view = SightGear("Dobro", new Vector3(0f, 0.04f, -0.018f), new Vector2(0.0376f, 0.0376f), 1f), sightHeight = 0.04f },
                new AttachmentModel { id = "luneta", mesh = AttachMesh(model, "Luneta", "Luneta"), sightHeight = 0.044f, eyepiece = -0.116f, tip = new Vector3(0f, 0.044f, 0.19f) },
                new AttachmentModel { id = "supressor", mesh = AttachMesh(model, "Supressor", "Supressor"), tip = new Vector3(0f, 0f, 0.16f) },
                new AttachmentModel { id = "freio_de_boca", mesh = AttachMesh(model, "Freio", "Freio"), tip = new Vector3(0f, 0f, 0.066f) },
                new AttachmentModel { id = "compensador", mesh = AttachMesh(model, "Compensador", "Compensador"), tip = new Vector3(0f, 0f, 0.056f) },
                new AttachmentModel { id = "quebra_chamas", mesh = AttachMesh(model, "QuebraChamas", "QuebraChamas"), tip = new Vector3(0f, 0f, 0.06f) },
                new AttachmentModel { id = "lanca_granadas", mesh = grenadier, folded = barrel, view = LauncherGear("LancaGranadas", barrel, lit, true, new Vector3(0f, -0.036f, 0.086f)), world = LauncherGear("LancaGranadas", barrel, lit, false, new Vector3(0f, -0.036f, 0.086f)), hold = new Vector3(-0.012f, -0.071f, 0.012f) },
                new AttachmentModel { id = AttachmentLibrary.compactLauncher, mesh = shortGrenadier, folded = shortBarrel, view = LauncherGear("LancaCurto", shortBarrel, lit, true, new Vector3(0f, -0.034f, 0.064f)), world = LauncherGear("LancaCurto", shortBarrel, lit, false, new Vector3(0f, -0.034f, 0.064f)), hold = new Vector3(-0.012f, -0.069f, 0f) },
                new AttachmentModel { id = "empunhadura_vertical", mesh = AttachMesh(model, "Vertical", "Vertical"), hold = new Vector3(0f, -0.056f, -0.002f) },
                new AttachmentModel { id = "bipe", mesh = rest, folded = folded, view = BipodGear(leg, lit, true), world = BipodGear(leg, lit, false) },
                new AttachmentModel { id = "empunhadura_angular", mesh = AttachMesh(model, "Angular", "Angular"), hold = new Vector3(-0.004f, -0.05f, 0.006f) },
                new AttachmentModel { id = "mira_laser", mesh = pointer, view = LaserGear(true), world = LaserGear(false) }
            };
            library.models = library.models.Concat(BuildCrystal(lit)).ToArray();
            library.bare = bareGuns.ToArray();
            library.rail = AttachMesh(model, "Trilho", "Trilho");
            library.longRail = AttachMesh(model, "TrilhoLongo", "TrilhoLongo");
            library.bridge = AttachMesh(model, "Ponte", "Ponte");
            library.laserDot = LaserPrefab();
            BuildKit.EnsureParentFolder(attachLibraryPath);
            library.name = AttachmentLibrary.resourcePath;
            BuildKit.SaveAsset(library, attachLibraryPath);
            BuildAttachmentItems(model);
        }

        static Mesh FoldedLegs(BlenderModel model)
        {
            var kit = new MeshKit();
            for (int side = -1; side <= 1; side += 2)
            {
                kit.matrix = Matrix4x4.TRS(LegPivot(side), Quaternion.Euler(LegFolded(side)), Vector3.one);
                model.Part("Perna").AddTo(kit, Vector3.zero);
            }
            kit.matrix = Matrix4x4.identity;
            return BuildKit.SaveMesh(kit, attachFolder + "/PernasDobradas.asset");
        }

        static Vector3 LegPivot(int side) => new Vector3(side * 0.017f, -0.018f, 0f);

        static Vector3 LegFolded(int side) => new Vector3(-90f, 0f, side * 2f);

        static Vector3 LegOpen(int side) => new Vector3(-6f, 0f, side * 22f);

        static AttachmentGear GearShell(string name, bool view, out int layer)
        {
            layer = view ? Layers.viewModel : 0;
            return BuildKit.NewObject(name + (view ? "Olho" : "Mundo"), null, layer).AddComponent<AttachmentGear>();
        }

        static AttachmentGear KeepGear(AttachmentGear gear)
        {
            GameObject root = gear.gameObject;
            gear.renderers = root.GetComponentsInChildren<Renderer>(true);
            BuildKit.SetLayerRecursively(root, root.layer);
            return BuildKit.SavePrefab(root, attachPrefabs + "/" + root.name + ".prefab").GetComponent<AttachmentGear>();
        }

        static Renderer GearMesh(Transform parent, string name, Mesh mesh, Material material, bool view, int layer)
        {
            MeshRenderer renderer = BuildKit.AddMesh(BuildKit.NewObject(name, parent, layer), mesh, material, !view);
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return renderer;
        }

        static AttachmentGear SightGear(string name, Vector3 center, Vector2 size, float style)
        {
            AttachmentGear gear = GearShell(name, true, out int layer);
            Shader shader = Shader.Find("Ilhado/SightGlass");
            if (shader == null) throw new InvalidOperationException("[Builder] Shader \"Ilhado/SightGlass\" não encontrado");
            var material = new Material(shader);
            material.SetFloat("_Style", style);
            material.SetColor("_Color", reticleRed);
            material.SetVector("_Window", new Vector4(size.x * 0.5f, size.y * 0.5f, 0f, 0f));
            Material saved = BuildKit.SaveAsset(material, AssetPaths.root + "/Materials/Acessorios/Vidro" + name + ".mat");
            Transform pane = GearMesh(gear.transform, "Vidro", WeaponFxMaterials.QuadMesh(), saved, true, layer).transform;
            pane.localPosition = center;
            pane.localScale = new Vector3(size.x, size.y, 1f);
            return KeepGear(gear);
        }

        static AttachmentGear LauncherGear(string name, Mesh barrel, Material lit, bool view, Vector3 mouth)
        {
            AttachmentGear gear = GearShell(name, view, out int layer);
            gear.tube = GearMesh(gear.transform, "Cano", barrel, lit, view, layer).transform;
            gear.mouth = BuildKit.NewObject("Boca", gear.tube, layer).transform;
            gear.mouth.localPosition = mouth;
            return KeepGear(gear);
        }

        static AttachmentGear BipodGear(Mesh leg, Material lit, bool view)
        {
            AttachmentGear gear = GearShell("Bipe", view, out int layer);
            gear.legs = new Transform[2];
            gear.foldedEulers = new Vector3[2];
            gear.openEulers = new Vector3[2];
            for (int i = 0; i < 2; i++)
            {
                int side = i * 2 - 1;
                gear.legs[i] = GearMesh(gear.transform, "Perna" + i, leg, lit, view, layer).transform;
                gear.legs[i].localPosition = LegPivot(side);
                gear.foldedEulers[i] = LegFolded(side);
                gear.openEulers[i] = LegOpen(side);
            }
            return KeepGear(gear);
        }

        static AttachmentGear LaserGear(bool view)
        {
            AttachmentGear gear = GearShell("Laser", view, out int layer);
            gear.emitter = BuildKit.NewObject("Emissor", gear.transform, layer).transform;
            gear.emitter.localPosition = new Vector3(-0.008f, 0.0005f, 0.038f);
            return KeepGear(gear);
        }

        static LaserDot LaserPrefab()
        {
            GameObject root = BuildKit.NewObject("PontoLaser");
            var laser = root.AddComponent<LaserDot>();
            Material dotMaterial = LaserMaterial("PontoLaser", 0f, 2.6f);
            Material beamMaterial = LaserMaterial("FeixeLaser", 1f, 1.3f);
            laser.dot = GearMesh(root.transform, "Ponto", WeaponFxMaterials.QuadMesh(), dotMaterial, true, 0).transform;
            LineRenderer beam = BuildKit.NewObject("Feixe", root.transform).AddComponent<LineRenderer>();
            beam.sharedMaterial = beamMaterial;
            beam.useWorldSpace = true;
            beam.positionCount = 2;
            beam.widthMultiplier = 0.0045f;
            beam.textureMode = LineTextureMode.Stretch;
            beam.shadowCastingMode = ShadowCastingMode.Off;
            beam.receiveShadows = false;
            beam.lightProbeUsage = LightProbeUsage.Off;
            beam.reflectionProbeUsage = ReflectionProbeUsage.Off;
            laser.beam = beam;
            return BuildKit.SavePrefab(root, attachPrefabs + "/PontoLaser.prefab").GetComponent<LaserDot>();
        }

        static Material LaserMaterial(string name, float beam, float gain)
        {
            Shader shader = Shader.Find("Ilhado/LaserGlow");
            if (shader == null) throw new InvalidOperationException("[Builder] Shader \"Ilhado/LaserGlow\" não encontrado");
            var material = new Material(shader);
            material.SetFloat("_Beam", beam);
            material.SetFloat("_Gain", gain);
            material.SetColor("_Color", reticleRed);
            return BuildKit.SaveAsset(material, AssetPaths.root + "/Materials/Acessorios/" + name + ".mat");
        }

        static void BuildAttachmentItems(BlenderModel model)
        {
            var side = new Vector3(14f, -118f, 0f);
            var front = new Vector3(16f, -148f, 0f);
            Attachment(new ItemInfo("mira_holografica", "Mira Holográfica", "Um anel vermelho limpo que acompanha o tiro. Mira mais rápido e deixa ver tudo em volta.", Rarity.Rare, Vector2Int.one, 420) { iconEuler = front }, model, "Holografica");
            Attachment(new ItemInfo("mira_2x", "Mira 2x", "Tubo curto com lente de aumento. Boa para meia distância, sem tapar a vista como a luneta.", Rarity.Rare, Vector2Int.one, 560) { iconEuler = side }, model, "Dobro");
            Attachment(new ItemInfo("luneta", "Luneta", "Luneta de precisão de 2x a 8x. Encaixa nos rifles e pode sair de um rifle que já veio com ela.", Rarity.Epic, new Vector2Int(2, 1), 900) { iconEuler = side }, model, "Luneta");
            Attachment(new ItemInfo("supressor", "Supressor", "Abafa o tiro e esconde o clarão: pouca gente vai saber de onde veio. O alcance cai um pouco.", Rarity.Epic, new Vector2Int(2, 1), 950) { iconEuler = side }, model, "Supressor");
            Attachment(new ItemInfo("freio_de_boca", "Freio de Boca", "Joga os gases para os lados e segura a subida da arma. Em troca, o tiro faz mais barulho.", Rarity.Rare, Vector2Int.one, 480) { iconEuler = side }, model, "Freio");
            Attachment(new ItemInfo("compensador", "Compensador", "Segura a arma no lugar: ela quase não puxa para os lados numa rajada.", Rarity.Rare, Vector2Int.one, 480) { iconEuler = side }, model, "Compensador");
            Attachment(new ItemInfo("quebra_chamas", "Quebra-Chamas", "Apaga o clarão na ponta do cano. À noite, isso salva vidas.", Rarity.Uncommon, Vector2Int.one, 260) { iconEuler = side }, model, "QuebraChamas");
            Attachment(new ItemInfo("lanca_granadas", "Lança-Granadas Acoplado", "Vai embaixo de qualquer arma de fogo, até do revólver. Dispara as granadas da sua mochila, e elas explodem ao encostar em qualquer coisa.", Rarity.Legendary, new Vector2Int(2, 1), 2400) { iconEuler = side }, model, "LancaGranadas", "Cano");
            Attachment(new ItemInfo("empunhadura_vertical", "Empunhadura Vertical", "Um punho a mais na frente da arma. A rajada sobe menos.", Rarity.Uncommon, Vector2Int.one, 300) { iconEuler = side }, model, "Vertical");
            Attachment(new ItemInfo("empunhadura_angular", "Empunhadura Angular", "A mão da frente fica mais natural e a mira sobe bem mais rápido.", Rarity.Uncommon, Vector2Int.one, 300) { iconEuler = side }, model, "Angular");
            Attachment(new ItemInfo("bipe", "Bipé", "Deite ou apoie a arma num parapeito: as pernas abrem sozinhas e o coice quase some.", Rarity.Rare, new Vector2Int(1, 2), 420) { iconEuler = new Vector3(8f, -128f, 0f) }, OpenBipod(model));
            Attachment(new ItemInfo("mira_laser", "Mira Laser", "Um ponto vermelho mostra para onde a arma aponta, e o tiro sem mirar fica bem mais preciso. Os outros também veem o ponto.", Rarity.Rare, Vector2Int.one, 380) { iconEuler = new Vector3(14f, 128f, 0f) }, model, "Laser");
        }

        static MeshKit OpenBipod(BlenderModel model)
        {
            MeshKit kit = Gather(model, Matrix4x4.identity, "Bipe");
            for (int side = -1; side <= 1; side += 2)
            {
                kit.matrix = Matrix4x4.TRS(LegPivot(side), Quaternion.Euler(LegOpen(side)), Vector3.one);
                model.Part("Perna").AddTo(kit, Vector3.zero);
            }
            kit.matrix = Matrix4x4.identity;
            return kit;
        }

        static void Attachment(ItemInfo info, BlenderModel model, params string[] parts) => Attachment(info, Gather(model, Matrix4x4.identity, parts));

        static void Attachment(ItemInfo info, MeshKit kit)
        {
            ItemDefinition item = NewItem(info, ItemCategory.Attachment);
            item.mesh = BuildKit.SaveMesh(kit, attachFolder + "/Item_" + info.id + ".asset");
            SaveItem(item);
        }
    }
}
