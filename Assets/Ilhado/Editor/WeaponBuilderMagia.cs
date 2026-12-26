using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class WeaponBuilder
    {
        const float limbFlex = 7f;
        const float hammerFall = 58f;

        static readonly Vector3 castStaffIcon = new Vector3(8f, -146f, 0f);
        static readonly Vector3 castTomeIcon = new Vector3(52f, -28f, 0f);
        static readonly Vector3 castOrbIcon = new Vector3(8f, -140f, -15f);

        static readonly string[] magicIds = { "cajado_lume", "grimorio_queda", "cetro_vazio", "besta_pesada", "arcabuz_cristal" };

        public static void RunMagia()
        {
            var ammo = new Dictionary<string, ItemDefinition>();
            BuildMagicAmmo(ammo);
            BuildMagic(ammo);
            ArsenalVfx.RunMagia();
            AssetDatabase.SaveAssets();
            ItemDatabaseBuilder.Run();
            IconBuilder.Run(new List<string>(magicIds) { "virote_lume", "estilhaco_geodo" });
        }

        static void BuildMagicAmmo(Dictionary<string, ItemDefinition> ammo)
        {
            BlenderModel model = BlenderModel.Load("MAGIA/municao");
            ArsenalAmmo(ammo, new ItemInfo("virote_lume", "Virote de Lume", "Virote grosso com ponta de lume bruto. O arsenal de Candeia guardava cada um embrulhado em pano úmido, para a ponta não acordar antes da hora.", Rarity.Uncommon, Vector2Int.one, 14) { stack = 12 }, model, "Virotes", new Vector3(12f, -66f, -40f), Quaternion.identity);
            ArsenalAmmo(ammo, new ItemInfo("estilhaco_geodo", "Estilhaço de Geodo", "Um punhado de cristal rosa lascado das paredes. A Meridiano pagava por quilo, e os mineiros guardavam no bolso o que cortava melhor.", Rarity.Uncommon, Vector2Int.one, 9) { stack = 20 }, model, "Estilhacos", new Vector3(22f, 24f, 0f), Quaternion.identity);
        }

        static void BuildMagic(Dictionary<string, ItemDefinition> ammo)
        {
            BuildLumeStaff();
            BuildFallTome();
            BuildVoidSceptre();
            BuildSiegeBow(ammo);
            BuildShardGun(ammo);
        }

        static WeaponDefinition Spell(string id, MagicKind kind, WeaponModel frame, Vector2 cost, float rate, float rest, float pace)
        {
            WeaponDefinition weapon = Heavy(id, WeaponOrigin.None, WeaponClass.Magic, FireMode.Semi, null, frame, WeaponAction.Normal);
            weapon.magic = kind;
            weapon.energyCost = cost;
            weapon.energyRate = rate;
            weapon.energyRest = rest;
            weapon.projectileGravity = 0f;
            weapon.supportPoint = Vector3.zero;
            Feed(weapon, 0, 0f, pace);
            Recoil(weapon, Kicks(0f, 0.4f), 0.1f, new Vector2(0.9f, 9f), 0.9f, 0.9f);
            return weapon;
        }

        static void BuildLumeStaff()
        {
            BlenderModel model = BlenderModel.Load("MAGIA/cajado_lume");
            Matrix4x4 tilt = Matrix4x4.Rotate(Quaternion.Euler(-staffTilt, 0f, 0f));
            Matrix4x4 roll = Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, 90f));
            Vector3 heart = tilt.MultiplyPoint3x4(model.Part("Cristal").pivot);
            WeaponDefinition weapon = Spell("cajado_lume", MagicKind.Lume, Frame(Gather(model, tilt, "Corpo"), heart, heart.y, 0.37f), new Vector2(0.06f, 0.06f), 0.2f, 0.55f, 3.4f);
            Ballistics(weapon, 32f, 58f, 75f, new Vector3(45f, 75f, 0.75f));
            weapon.chargeDamage = new Vector2(1.25f, 1.25f);
            Handling(weapon, new Vector4(0.35f, 0.1f, 0.4f, 1f), Vector3.zero, new Vector3(64f, 0.18f, 0.82f));
            Presentation(weapon, SfxId.LumeCast, new Color(0.36f, 0.82f, 1f, 1f), 1.5f, 0.02f);
            Pvp(weapon, 12f);
            Finish(weapon, new ItemInfo("cajado_lume", "Cajado de Lume", "Com um destes, uma pessoa só acendia Candeia inteira. O lume sai torto e vai atrás do que você olha. Segure para juntar até três. Não usa munição: a pedra bebe a luz da caverna.", Rarity.Epic, new Vector2Int(5, 2), 2600), Gather(model, roll, "Corpo", "Fita", "Cristal", "Aro1", "Aro2", "Lascas"), ArsenalVfx.CandleMaterial());
            Icon("cajado_lume", castStaffIcon);
        }

        static MeshKit ShutTome(BlenderModel model)
        {
            var kit = new MeshKit();
            Matrix4x4 lay = Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, -90f));
            foreach (string name in new[] { "Lombada", "Marcador" }) Put(kit, model.Part(name), lay, model.Part(name).pivot, 0f);
            foreach (string name in new[] { "CapaE", "BlocoE" }) Put(kit, model.Part(name), lay, model.Part(name).pivot, -81f);
            foreach (string name in new[] { "CapaD", "BlocoD" }) Put(kit, model.Part(name), lay, model.Part(name).pivot, 81f);
            kit.matrix = Matrix4x4.identity;
            return kit;
        }

        static void Put(MeshKit kit, BlenderPart part, Matrix4x4 whole, Vector3 pivot, float shut)
        {
            kit.matrix = whole * Matrix4x4.TRS(pivot, Quaternion.Euler(0f, 0f, shut), Vector3.one);
            part.AddTo(kit, Vector3.zero);
        }

        static void BuildFallTome()
        {
            BlenderModel model = BlenderModel.Load("MAGIA/grimorio_queda");
            WeaponDefinition weapon = Spell("grimorio_queda", MagicKind.Fall, Frame(ShutTome(model), new Vector3(0f, 0.12f, 0.2f), 0.1f, 0.4f), new Vector2(0.42f, 0.42f), 0.095f, 1f, 1.05f);
            Ballistics(weapon, 150f, 40f, 46f, new Vector3(0f, 0f, 1f));
            weapon.explosionRadius = 4.2f;
            Handling(weapon, Vector4.zero, Vector3.zero, new Vector3(64f, 0.2f, 0.8f));
            Presentation(weapon, SfxId.TomeOpen, new Color(0.34f, 0.78f, 1f, 1f), 1f, 0f);
            Pvp(weapon, 55f);
            Finish(weapon, new ItemInfo("grimorio_queda", "Grimório da Queda", "Saiu do armário 9 da biblioteca da Cidadela. O Fábio só chegou a traduzir o título: O que o teto deve. Segure para marcar o chão e solte: um cristal cai de onde houver pedra, ou do céu. A tinta volta às páginas sozinha.", Rarity.Epic, new Vector2Int(2, 2), 2900), ShutTome(model), ArsenalVfx.CandleMaterial());
            Icon("grimorio_queda", castTomeIcon);
        }

        static void BuildVoidSceptre()
        {
            BlenderModel model = BlenderModel.Load("MAGIA/cetro_vazio");
            Matrix4x4 tilt = Matrix4x4.Rotate(Quaternion.Euler(-staffTilt, 0f, 0f));
            Matrix4x4 roll = Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, 90f));
            Vector3 heart = tilt.MultiplyPoint3x4(model.Part("Nucleo").pivot);
            WeaponDefinition weapon = Spell("cetro_vazio", MagicKind.Void, Frame(Gather(model, tilt, "Corpo"), heart, heart.y, 0.39f), new Vector2(0.46f, 0.46f), 0.09f, 1f, 0.9f);
            Ballistics(weapon, 125f, 17f, 40f, new Vector3(0f, 0f, 1f));
            weapon.explosionRadius = 3.6f;
            Handling(weapon, Vector4.zero, Vector3.zero, new Vector3(64f, 0.2f, 0.8f));
            Presentation(weapon, SfxId.VoidCast, new Color(0.62f, 0.36f, 1f, 1f), 1f, 0f);
            Pvp(weapon, 42f);
            Finish(weapon, new ItemInfo("cetro_vazio", "Cetro do Vazio", "Peça CAND-0112, sala do trono. Na ficha a E. Lins escreveu uma linha só: não olhar por muito tempo. A esfera puxa tudo para perto e depois se fecha. Toque de novo com ela no ar para abrir antes.", Rarity.Epic, new Vector2Int(3, 2), 3100), Gather(model, roll, "Corpo", "Nucleo", "Anel"), ArsenalVfx.CandleMaterial());
            Icon("cetro_vazio", castOrbIcon);
        }

        static void Piece(WeaponModel frame, BlenderModel model, PartKind kind, string part, Vector3 grip, Vector3 travel, float turn = 0f, bool loose = false)
        {
            frame.parts.Add(new ModelPart { kind = kind, kit = Gather(model, Matrix4x4.identity, part), pivot = model.Part(part).pivot, grip = grip, travel = travel, turn = turn, loose = loose });
        }

        static void BuildSiegeBow(Dictionary<string, ItemDefinition> ammo)
        {
            BlenderModel model = BlenderModel.Load("MAGIA/besta_pesada");
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo"), new Vector3(0f, 0.072f, 0.47f), 0.1225f, 0.3f);
            float cord = model.Part("Corda").pivot.z;
            Piece(frame, model, PartKind.Slide, "Corda", new Vector3(0f, 0.073f, cord), new Vector3(0f, 0f, 0.03f - cord));
            Piece(frame, model, PartKind.Spinner, "BracoE", Vector3.zero, Vector3.zero, limbFlex);
            Piece(frame, model, PartKind.Spinner, "BracoD", Vector3.zero, Vector3.zero, -limbFlex);
            Piece(frame, model, PartKind.Lever, "Manivela", model.Part("Manivela").pivot + new Vector3(-0.028f, -0.0161f, -0.0495f), Vector3.zero);
            Piece(frame, model, PartKind.Pump, "Gancho", Vector3.zero, Vector3.zero);
            Piece(frame, model, PartKind.Round, "Virote", new Vector3(-0.004f, 0.078f, 0.27f), new Vector3(0f, 0.022f, 0.08f));
            frame.reloadStyle = ReloadStyle.Crank;
            WeaponDefinition weapon = Heavy("besta_pesada", WeaponOrigin.None, WeaponClass.Bow, FireMode.Semi, ammo["virote_lume"], frame, WeaponAction.Normal);
            weapon.magic = MagicKind.Quarrel;
            Feed(weapon, 1, 3.2f, 1f);
            weapon.projectileGravity = 0.45f;
            Ballistics(weapon, 80f, 115f, 300f, new Vector3(0f, 0f, 1f));
            weapon.explosionRadius = 3.2f;
            weapon.explosionDamage = 50f;
            Handling(weapon, new Vector4(2.2f, 0.03f, 1f, 3f), Vector3.zero, new Vector3(50f, 0.26f, 0.55f));
            weapon.bloomRecovery = 10f;
            Presentation(weapon, SfxId.CrossbowShot, new Color(0.4f, 0.85f, 1f, 1f), 2f, 0.03f);
            Recoil(weapon, Kicks(0.4f, 5.4f, -0.4f, 5.2f), 0.5f, new Vector2(0.72f, 6f), 0.82f, 0.8f);
            Voice(weapon, GunVoice.SiegeBow, 1f, 1f);
            Pvp(weapon, 34f);
            weapon.flashScale = 1f;
            weapon.hipPosition = new Vector3(0.155f, -0.188f, 0.34f);
            weapon.supportPoint = new Vector3(0f, -0.034f, 0.262f);
            weapon.supportUp = new Vector3(0f, 1f, 0.1f);
            Finish(weapon, new ItemInfo("besta_pesada", "Besta Pesada", "Besta de cerco da guarda de Candeia, armada na manivela. O virote crava e, um respiro depois, a ponta de lume se abre em luz. Cabe um por vez, e um costuma bastar.", Rarity.Rare, new Vector2Int(4, 2), 1900), Gather(model, Matrix4x4.identity, "Corpo", "BracoE", "BracoD", "Corda", "Manivela", "Gancho", "Virote"), ArsenalVfx.CandleMaterial());
            Icon("besta_pesada", new Vector3(20f, -120f, -5f));
        }

        static void BuildShardGun(Dictionary<string, ItemDefinition> ammo)
        {
            BlenderModel model = BlenderModel.Load("MAGIA/arcabuz_cristal");
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo"), new Vector3(0f, 0.066f, 0.56f), 0.158f, 0.3f);
            Piece(frame, model, PartKind.Magazine, "Carga", Vector3.zero, Vector3.zero);
            Piece(frame, model, PartKind.Lever, "Cao", Vector3.zero, Vector3.zero, hammerFall);
            Piece(frame, model, PartKind.Round, "Punhado", model.Part("Punhado").pivot + new Vector3(0f, 0f, 0.03f), new Vector3(0f, 0.035f, 0.13f), 0f, true);
            frame.reloadStyle = ReloadStyle.Pour;
            WeaponDefinition weapon = Heavy("arcabuz_cristal", WeaponOrigin.None, WeaponClass.Shotgun, FireMode.Semi, ammo["estilhaco_geodo"], frame, WeaponAction.Normal);
            weapon.magic = MagicKind.Shard;
            weapon.rebounds = 1;
            Feed(weapon, 2, 3f, 1.65f);
            weapon.pellets = 10;
            Ballistics(weapon, 15f, 165f, 75f, new Vector3(11f, 38f, 0.35f));
            Handling(weapon, new Vector4(5.2f, 4f, 0.5f, 2f), new Vector3(0.6f, 1.2f, 4f), new Vector3(64f, 0.18f, 0.65f));
            Presentation(weapon, SfxId.ShardShot, new Color(1f, 0.5f, 0.86f, 1f), 1.5f, 0.05f);
            Recoil(weapon, Kicks(0.7f, 10.5f, -0.8f, 10f), 1.2f, new Vector2(0.62f, 5.6f), 0.88f, 0.85f);
            Voice(weapon, GunVoice.Shards, 1f, 1f);
            Pvp(weapon, 56f);
            weapon.hipPosition = new Vector3(0.165f, -0.19f, 0.32f);
            weapon.supportPoint = new Vector3(0f, -0.022f, 0.25f);
            weapon.supportUp = new Vector3(0f, 1f, 0.1f);
            Finish(weapon, new ItemInfo("arcabuz_cristal", "Arcabuz de Cristal", "Invenção dos mineiros da Meridiano: cano velho de Candeia, boca de geodo. Engole estilhaço e devolve uma nuvem cor-de-rosa que ainda quica uma vez antes de sossegar. Em corredor de pedra, conte com a volta.", Rarity.Rare, new Vector2Int(4, 2), 1750), Gather(model, Matrix4x4.identity, "Corpo", "Cao", "Carga"), ArsenalVfx.CandleMaterial());
            Icon("arcabuz_cristal", new Vector3(12f, -118f, 0f));
        }

        static void Icon(string id, Vector3 euler)
        {
            ItemDefinition item = BuildKit.Load<ItemDefinition>(AssetPaths.itemsFolder + "/" + ItemCategory.Weapon + "/" + id + ".asset");
            item.iconEuler = euler;
            EditorUtility.SetDirty(item);
        }
    }
}
