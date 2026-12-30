using System;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class WeaponBuilder
    {
        static readonly Quaternion crystalStand = Quaternion.Euler(-90f, 0f, 0f);

        static AttachmentModel[] BuildCrystal(Material lit)
        {
            BlenderModel model = BlenderModel.Load("ATTACH/cristal");
            Mesh claw = AttachMesh(model, "CristalGarra", "CristalGarra");
            Mesh whole = AttachMesh(model, "CristalPedra", "CristalPedra");
            Mesh ashen = AttachMesh(model, "CristalApagado", "CristalApagado", "CristalTrincaA", "CristalTrincaB");
            Mesh heart = Standing(model, "CristalPedra");
            Mesh ash = Standing(model, "CristalApagado");
            Mesh first = AttachMesh(model, "CristalTrincaA", "CristalTrincaA");
            Mesh second = AttachMesh(model, "CristalTrincaB", "CristalTrincaB");
            Material glass = CrystalMaterial();
            AttachmentGear view = CrystalPiece(heart, ash, first, second, glass, lit, true);
            AttachmentGear world = CrystalPiece(heart, ash, first, second, glass, lit, false);
            var tip = new Vector3(0f, 0f, 0.149f);
            Attachment(new ItemInfo(OverCrystal.itemId, "Cristal de Sobrecarga", "Um geodo vivo preso numa garra de ferro de mina. Vai onde iria o supressor e faz o contrário: o tiro chega antes do barulho. A Meridiano testou em três fuzis e devolveu dois. Gasta com o uso e se conserta com Estilhaço de Geodo.", Rarity.Epic, new Vector2Int(2, 1), 1500) { iconEuler = new Vector3(16f, -112f, 0f) }, model, "CristalGarra", "CristalPedra");
            return new[]
            {
                new AttachmentModel { id = OverCrystal.itemId, mesh = claw, folded = whole, view = view, world = world, tip = tip },
                new AttachmentModel { id = OverCrystal.deadId, mesh = claw, folded = ashen, view = view, world = world, tip = tip }
            };
        }

        static Mesh Standing(BlenderModel model, string part) => BuildKit.SaveMesh(Gather(model, Matrix4x4.Rotate(crystalStand), part), attachFolder + "/" + part + "EmPe.asset");

        static Material CrystalMaterial()
        {
            Shader shader = Shader.Find("Ilhado/LaminaCristal");
            if (shader == null) throw new InvalidOperationException("[Builder] Shader \"Ilhado/LaminaCristal\" não encontrado");
            var material = new Material(shader);
            material.SetTexture("_BaseMap", BuildKit.Load<Texture2D>(AssetPaths.paletteTexture));
            material.SetColor("_Vein", new Color(1.5f, 0.62f, 1.3f, 1f));
            material.SetColor("_Rim", new Color(1.5f, 0.85f, 1.45f, 1f));
            material.SetFloat("_Scale", 54f);
            material.SetFloat("_Speed", 0.55f);
            material.SetFloat("_Glow", 0.72f);
            material.SetFloat("_Body", 0.5f);
            material.SetVector("_Span", new Vector4(0.005f, 0.15f, 0f, 0f));
            return BuildKit.SaveAsset(material, AssetPaths.root + "/Materials/Acessorios/CristalSobrecarga.mat");
        }

        static AttachmentGear CrystalPiece(Mesh heart, Mesh ash, Mesh first, Mesh second, Material glass, Material lit, bool view)
        {
            int layer = view ? Layers.viewModel : 0;
            var gear = BuildKit.NewObject("Cristal" + (view ? "Olho" : "Mundo"), null, layer).AddComponent<CrystalGear>();
            gear.stoneRenderer = GearMesh(gear.transform, "Pedra", heart, glass, view, layer);
            gear.stoneRenderer.transform.localRotation = Quaternion.Inverse(crystalStand);
            gear.stone = gear.stoneRenderer.GetComponent<MeshFilter>();
            gear.heart = heart;
            gear.ash = ash;
            gear.cracks = new[] { GearMesh(gear.transform, "TrincaA", first, lit, view, layer), GearMesh(gear.transform, "TrincaB", second, lit, view, layer) };
            ArsenalVfx.CrystalSparkle(gear, view, layer);
            return KeepGear(gear);
        }
    }
}
