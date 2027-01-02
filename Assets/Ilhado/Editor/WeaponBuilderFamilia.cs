using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class WeaponBuilder
    {
        static void BuildFamily(Dictionary<string, ItemDefinition> ammo)
        {
            Material polish = ArsenalVfx.FamilyMaterial();
            BuildDrum(ammo, polish);
            BuildSawed(ammo, polish);
            BuildChromed(ammo, polish);
        }

        static WeaponDefinition FamilyGun(string id, WeaponClass weaponClass, FireMode fireMode, ItemDefinition ammo, BlenderModel model, WeaponModel frame)
        {
            WeaponDefinition weapon = Arm(id, WeaponOrigin.None, weaponClass, fireMode, ammo, frame);
            if (model.Has("Miras")) KeepBare(id, BuildKit.SaveMesh(Gather(model, Matrix4x4.identity, "Corpo"), attachFolder + "/" + id + "_nua.asset"), new Mesh[0]);
            return weapon;
        }

        static void Loose(WeaponModel frame) => frame.parts[frame.parts.Count - 1].loose = true;

        static void Polish(ItemInfo info, WeaponDefinition weapon, Material polish)
        {
            ItemDefinition item = Gun(info, weapon);
            item.material = polish;
            EditorUtility.SetDirty(item);
        }

        static void BuildDrum(Dictionary<string, ItemDefinition> ammo, Material polish)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/" + MafiaRules.drumId);
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo", "Miras"), new Vector3(0f, 0.054f, 0.43f), 0.108f, 0.31f);
            Split(frame, model, PartKind.Magazine, "Tambor", new Vector3(-0.034f, -0.124f, 0.118f), new Vector3(-0.012f, -0.1f, 0f));
            Split(frame, model, PartKind.Round, "Balas", new Vector3(-0.034f, -0.124f, 0.118f), new Vector3(-0.012f, -0.1f, 0f));
            Loose(frame);
            Split(frame, model, PartKind.Slide, "Ferrolho", new Vector3(-0.012f, 0.098f, 0.066f), new Vector3(0f, 0f, -0.05f));
            frame.reloadStyle = ReloadStyle.Magazine;
            WeaponDefinition weapon = FamilyGun(MafiaRules.drumId, WeaponClass.Smg, FireMode.Auto, ammo["municao_45"], model, frame);
            Feed(weapon, 50, 3.4f, 11.5f);
            Ballistics(weapon, 17f, 245f, 150f, new Vector3(18f, 62f, 0.42f));
            Handling(weapon, new Vector4(2.7f, 0.6f, 1.2f, 3.4f), new Vector3(0.13f, 2f, 7f), new Vector3(60f, 0.2f, 0.64f));
            Presentation(weapon, SfxId.ShootSmg, new Color(1f, 0.74f, 0.36f, 1f), 1.7f, 0.04f);
            Recoil(weapon, Spray(0.95f, 0.42f, 0.34f, 0.5f, 1.4f, 0.06f), 0.28f, new Vector2(0.34f, 7f), 0.8f, 0.72f);
            Voice(weapon, GunVoice.Smg, 0.72f, 1.05f);
            Layer(weapon, GunVoice.Revolver, 0.86f, 0.26f);
            Pvp(weapon, 9.9f);
            weapon.hipPosition = new Vector3(0.165f, -0.185f, 0.3f);
            weapon.supportPoint = new Vector3(0f, -0.03f, 0.256f);
            weapon.supportUp = new Vector3(0f, 1f, 0.06f);
            Polish(new ItemInfo(MafiaRules.drumId, "Metralhadora de Tambor", "Cinquenta tiros num tambor redondo, nogueira encerada e filete dourado. O cano sobe sozinho, igual aos juros da Família. Rajada curta, por educação.", Rarity.Epic, new Vector2Int(4, 2), 1500), weapon, polish);
        }

        static void BuildSawed(Dictionary<string, ItemDefinition> ammo, Material polish)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/" + MafiaRules.sawedId);
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo"), new Vector3(0f, 0.046f, 0.348f), 0.092f, 0.33f);
            Split(frame, model, PartKind.Barrels, "Canos", Vector3.zero, Vector3.zero);
            frame.parts[0].turn = 44f;
            for (int i = 0; i < 2; i++)
            {
                Split(frame, model, PartKind.Round, "Cartucho" + (i + 1), new Vector3((i == 0 ? -0.0196f : 0.0196f) - 0.038f, 0.014f, 0.061f), new Vector3(0f, 0f, -0.066f));
                Loose(frame);
            }
            frame.reloadStyle = ReloadStyle.Break;
            WeaponDefinition weapon = FamilyGun(MafiaRules.sawedId, WeaponClass.Shotgun, FireMode.Semi, ammo["cartucho_12"], model, frame);
            Feed(weapon, 2, 2.1f, 5f);
            weapon.pellets = 12;
            Ballistics(weapon, 15f, 205f, 38f, new Vector3(5f, 17f, 0.1f));
            Handling(weapon, new Vector4(8.2f, 6.4f, 0.4f, 1.6f), new Vector3(1.2f, 2f, 4f), new Vector3(68f, 0.12f, 0.8f));
            Presentation(weapon, SfxId.ShootShotgun, new Color(1f, 0.82f, 0.5f, 1f), 1.3f, 0.05f);
            Recoil(weapon, Kicks(1.2f, 14f, -1.4f, 13.4f), 1.7f, new Vector2(0.58f, 5f), 0.92f, 0.88f);
            Voice(weapon, GunVoice.Shotgun, 0.8f, 1.2f);
            Pvp(weapon, 74f);
            Polish(new ItemInfo(MafiaRules.sawedId, "Escopeta Serrada", "Dois canos, dois cães e nenhuma paciência. A três passos encerra a conversa; a vinte, só avisa que você está ali.", Rarity.Rare, new Vector2Int(3, 1), 1050), weapon, polish);
        }

        static void BuildChromed(Dictionary<string, ItemDefinition> ammo, Material polish)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/" + MafiaRules.revolverId);
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo", "Miras"), new Vector3(0f, 0.057f, 0.336f), 0.099f, 0.33f);
            Split(frame, model, PartKind.Cylinder, "Tambor", new Vector3(-0.03f, 0.078f, 0.038f), new Vector3(-0.011f, 0.029f, 0.212f));
            frame.parts[0].turn = 98f;
            for (int i = 1; i <= 6; i++) Split(frame, model, PartKind.Round, "Bala" + i, Vector3.zero, Vector3.zero);
            Split(frame, model, PartKind.Round, "Avulsa", new Vector3(0.0095f, 0.05645f, 0f), new Vector3(0f, 0f, -0.052f));
            Loose(frame);
            frame.reloadStyle = ReloadStyle.Cylinder;
            WeaponDefinition weapon = FamilyGun(MafiaRules.revolverId, WeaponClass.Pistol, FireMode.Semi, ammo["municao_44"], model, frame);
            Feed(weapon, 6, 2.9f, 1.9f);
            Ballistics(weapon, 58f, 350f, 230f, new Vector3(45f, 150f, 0.65f));
            Handling(weapon, new Vector4(2.6f, 0.18f, 1.4f, 3.6f), new Vector3(1f, 2.6f, 5f), new Vector3(54f, 0.2f, 0.72f));
            Presentation(weapon, SfxId.ShootPistol, new Color(1f, 0.92f, 0.62f, 1f), 2.3f, 0.07f);
            Recoil(weapon, Kicks(0.6f, 8.2f, -0.8f, 7.8f, 0.5f, 8f), 1f, new Vector2(0.62f, 6.4f), 0.85f, 0.85f);
            Voice(weapon, GunVoice.Revolver, 0.84f, 1.1f);
            Layer(weapon, GunVoice.Hunting, 1.1f, 0.24f);
            Pvp(weapon, 21f);
            Polish(new ItemInfo(MafiaRules.revolverId, "Revólver Cromado", "Cano longo, cromo espelhado e cabo de madrepérola. Seis tiros. Quem carrega um desses não precisa pedir duas vezes, nem por favor.", Rarity.Epic, new Vector2Int(3, 1), 1450), weapon, polish);
        }

        static void BuildKnuckles()
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/" + MafiaRules.knuckleId);
            WeaponDefinition weapon = NewMelee(WeaponClass.Melee, 28f, 1.95f, 3.1f, 0.03f);
            weapon.gatherWood = 0.75f;
            weapon.gatherStone = 0.5f;
            weapon.pvpScale = 1.05f;
            weapon.viewMesh = Piece(model, "Direita", "soqueira_direita");
            weapon.worldMesh = Piece(model, "Esquerda", "soqueira_esquerda");
            var pair = new MeshKit { matrix = Matrix4x4.TRS(new Vector3(0.007f, 0.016f, 0f), Quaternion.Euler(0f, 0f, 14f), Vector3.one) };
            model.Part("Direita").AddTo(pair, Vector3.zero);
            pair.matrix = Matrix4x4.TRS(new Vector3(-0.012f, -0.02f, -0.03f), Quaternion.Euler(24f, 0f, -6f), Vector3.one);
            model.Part("Esquerda").AddTo(pair, Vector3.zero);
            pair.matrix = Matrix4x4.identity;
            Melee(new ItemInfo(MafiaRules.knuckleId, "Soqueira", "Um par, de latão, com o brasão da Família. Bate rápido com as duas mãos: esquerda no ataque, direita na mira. Aperto de mão da casa.", Rarity.Rare, new Vector2Int(1, 1), 320), ItemCategory.Melee, pair, weapon);
            var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetPaths.itemsFolder + "/" + ItemCategory.Melee + "/" + MafiaRules.knuckleId + ".asset");
            item.material = ArsenalVfx.FamilyMaterial();
            EditorUtility.SetDirty(item);
        }
    }

    public static partial class ArsenalVfx
    {
        static Material familyPolish;

        public static Material FamilyMaterial() => familyPolish != null ? familyPolish : familyPolish = Lamps("Familia", 0.6f, 0f);
    }
}
