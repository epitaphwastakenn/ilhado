using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class WeaponBuilder
    {
        public const string arsenalFolder = meshFolder + "/Arsenal";
        public const float staffTilt = 52f;

        static readonly Vector3 diagonalIcon = new Vector3(14f, -62f, 38f);
        static readonly Vector3 staffIcon = new Vector3(10f, -138f, 0f);

        static Mesh Piece(BlenderModel model, string part, string name) => BuildKit.SaveMesh(model.Part(part).ToMesh(name), arsenalFolder + "/" + name + ".asset");

        static MeshKit Gather(BlenderModel model, Matrix4x4 turn, params string[] parts)
        {
            var kit = new MeshKit { matrix = turn };
            foreach (string name in parts)
            {
                BlenderPart part = model.Part(name);
                part.AddTo(kit, part.pivot);
            }
            kit.matrix = Matrix4x4.identity;
            return kit;
        }

        static void BuildArsenalAmmo(Dictionary<string, ItemDefinition> ammo)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/municao");
            ArsenalAmmo(ammo, new ItemInfo("celula_trilho", "Célula de Trilho", "Bateria de alta tensão do Railgun. Cada célula vale um tiro.", Rarity.Rare, Vector2Int.one, 40) { stack = 8 }, model, "Celula", diagonalIcon, Quaternion.identity);
            ArsenalAmmo(ammo, new ItemInfo("combustivel", "Combustível em Gel", "Gasolina gelificada para o lança-chamas. O tanque leva 100.", Rarity.Uncommon, Vector2Int.one, 1) { stack = 100 }, model, "Combustivel", new Vector3(16f, -28f, 0f), Quaternion.Euler(-90f, 0f, 0f));
            ArsenalAmmo(ammo, new ItemInfo("foguete", "Foguete", "Foguete explosivo da Bazuca Quádrupla. Manuseie com carinho.", Rarity.Rare, new Vector2Int(2, 1), 70) { stack = 4 }, model, "Foguete", new Vector3(10f, -78f, 0f), Quaternion.identity);
        }

        static void ArsenalAmmo(
            Dictionary<string, ItemDefinition> ammo,
            ItemInfo info,
            BlenderModel model,
            string part,
            Vector3 icon,
            Quaternion turn
        )
        {
            var kit = new MeshKit { matrix = Matrix4x4.Rotate(turn) };
            model.Part(part).AddTo(kit, Vector3.zero);
            kit.matrix = Matrix4x4.identity;
            info.iconEuler = icon;
            Ammo(ammo, info, kit);
        }

        static WeaponDefinition Heavy(
            string id,
            WeaponOrigin origin,
            WeaponClass weaponClass,
            FireMode fireMode,
            ItemDefinition ammo,
            WeaponModel frame,
            WeaponAction action
        )
        {
            WeaponDefinition weapon = NewGun(weaponClass, fireMode, ammo, frame, SaveMesh(frame.kit, id + "_corpo"));
            weapon.origin = origin;
            weapon.action = action;
            WeaponPartsBuilder.Fit(weapon, frame, id, SaveMesh);
            weapon.worldMesh = weapon.parts.Length > 0 ? BuildKit.SaveMesh(WeaponPartsBuilder.Whole(weapon), arsenalFolder + "/" + id + "_mundo.asset") : weapon.viewMesh;
            return weapon;
        }

        static void Split(WeaponModel frame, BlenderModel model, PartKind kind, string part, Vector3 grip, Vector3 travel) => frame.parts.Add(new ModelPart { kind = kind, kit = Gather(model, Matrix4x4.identity, part), pivot = model.Part(part).pivot, grip = grip, travel = travel });

        static WeaponModel Frame(MeshKit kit, Vector3 muzzle, float sightHeight, float sightDistance)
        {
            var frame = new WeaponModel { muzzle = muzzle, sightHeight = sightHeight, sightDistance = sightDistance };
            frame.kit.Merge(kit);
            return frame;
        }

        static void Finish(WeaponDefinition weapon, ItemInfo info, MeshKit whole, Material material)
        {
            SaveMesh(whole, info.id);
            ItemDefinition item = Gun(info, weapon);
            item.mesh = BuildKit.Load<Mesh>(meshFolder + "/" + info.id + ".asset");
            item.material = material;
            if (weapon.action == WeaponAction.Beam) item.iconEuler = staffIcon;
            EditorUtility.SetDirty(item);
        }

        static void BuildArsenal(Dictionary<string, ItemDefinition> ammo)
        {
            BuildRailgun(ammo);
            BuildFlamer(ammo);
            BuildMinigun(ammo);
            BuildQuad(ammo);
            BuildStaff();
        }

        static void BuildRailgun(Dictionary<string, ItemDefinition> ammo)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/railgun");
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo", "Luneta"), new Vector3(0f, 0.06f, 0.94f), 0.158f, 0.25f);
            KeepBare("railgun", BuildKit.SaveMesh(Gather(model, Matrix4x4.identity, "Corpo"), attachFolder + "/railgun_nua.asset"), new Mesh[0]);
            Split(frame, model, PartKind.Magazine, "Celula", new Vector3(0f, -0.094f, 0.134f), new Vector3(0f, -0.1f, 0f));
            frame.reloadStyle = ReloadStyle.Magazine;
            WeaponDefinition weapon = Heavy("railgun", WeaponOrigin.Military, WeaponClass.Sniper, FireMode.Semi, ammo["celula_trilho"], frame, WeaponAction.Charge);
            Feed(weapon, 4, 3.4f, 0.62f);
            weapon.spinTime = 0.9f;
            weapon.hitscan = true;
            weapon.projectileGravity = 0f;
            weapon.scoped = true;
            weapon.scopeZoom = 5f;
            weapon.scopeLens = new Vector3(0f, 0.158f, 0.238f);
            Ballistics(weapon, 160f, 1500f, 1400f, new Vector3(600f, 1300f, 0.9f));
            Handling(weapon, new Vector4(2.6f, 0.006f, 1.6f, 5f), Vector3.zero, new Vector3(18f, 0.32f, 0.4f));
            weapon.bloomRecovery = 10f;
            Presentation(weapon, SfxId.RailShot, new Color(0.45f, 0.92f, 1f, 1f), 2.5f, 1f);
            Recoil(weapon, Kicks(0.6f, 12.5f, -0.7f, 12f), 1f, new Vector2(0.74f, 4.6f), 0.85f, 0.8f);
            Voice(weapon, GunVoice.Railgun, 1f, 1.2f);
            Pvp(weapon, 130f);
            weapon.hipPosition = new Vector3(0.175f, -0.205f, 0.3f);
            weapon.supportPoint = new Vector3(0f, -0.052f, 0.34f);
            weapon.supportUp = new Vector3(0f, 1f, 0.1f);
            Finish(weapon, new ItemInfo("railgun", "Railgun", "Acelerador magnético arrancado de um laboratório militar. Segure até carregar e solte: a agulha atravessa pessoas, paredes e até morros, perdendo força no caminho. Não estraga construções.", Rarity.Legendary, new Vector2Int(6, 2), 5200), Gather(model, Matrix4x4.identity, "Corpo", "Luneta", "Celula"), ArsenalVfx.RailMaterial());
        }

        static void BuildFlamer(Dictionary<string, ItemDefinition> ammo)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/lanca");
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo"), new Vector3(0f, 0.056f, 0.775f), 0.128f, 0.3f);
            Split(frame, model, PartKind.Magazine, "Tanque", new Vector3(0f, -0.122f, 0.23f), new Vector3(0f, -0.13f, 0f));
            frame.reloadStyle = ReloadStyle.Tank;
            WeaponDefinition weapon = Heavy("lanca_chamas", WeaponOrigin.Military, WeaponClass.Lmg, FireMode.Auto, ammo["combustivel"], frame, WeaponAction.Stream);
            Feed(weapon, 100, 3.6f, 10f);
            weapon.spinTime = 0.16f;
            weapon.projectileGravity = 0f;
            weapon.coneAngle = 7.5f;
            weapon.burnDps = 6f;
            Ballistics(weapon, 11f, 20f, 10.5f, new Vector3(0f, 0f, 1f));
            Handling(weapon, new Vector4(3f, 2f, 0.4f, 0.6f), Vector3.zero, new Vector3(64f, 0.2f, 0.7f));
            Presentation(weapon, SfxId.FlamerStart, new Color(1f, 0.55f, 0.2f, 1f), 1f, 0.9f);
            Recoil(weapon, Kicks(0f, 0.05f), 0.02f, new Vector2(0.9f, 10f), 1f, 1f);
            Pvp(weapon, 5f);
            weapon.hipPosition = new Vector3(0.175f, -0.195f, 0.31f);
            weapon.supportPoint = new Vector3(0f, -0.018f, 0.392f);
            weapon.supportUp = new Vector3(0f, 1f, 0.1f);
            Finish(weapon, new ItemInfo("lanca_chamas", "Lança-Chamas", "Cospe um jato de fogo que gruda em tudo. Alcance curto, nenhuma piedade. Cuidado com a mata e com a sua própria base.", Rarity.Legendary, new Vector2Int(5, 2), 3200), Gather(model, Matrix4x4.identity, "Corpo", "Tanque"), null);
        }

        static void BuildMinigun(Dictionary<string, ItemDefinition> ammo)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/minigun");
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo"), new Vector3(0f, 0.046f, 0.89f), 0.241f, 0.36f);
            Split(frame, model, PartKind.Magazine, "Caixa", new Vector3(-0.058f, -0.12f, 0.12f), new Vector3(0f, -0.2f, 0f));
            Split(frame, model, PartKind.Belt, "Cinta", new Vector3(-0.104f, 0.012f, 0.12f), new Vector3(-0.02f, -0.07f, 0f));
            frame.reloadStyle = ReloadStyle.Belt;
            WeaponDefinition weapon = Heavy("minigun", WeaponOrigin.Military, WeaponClass.Lmg, FireMode.Auto, ammo["municao_762"], frame, WeaponAction.Spin);
            Feed(weapon, 300, 6.4f, 20f);
            weapon.spinTime = 0.8f;
            Ballistics(weapon, 17f, 430f, 420f, new Vector3(55f, 200f, 0.55f));
            Handling(weapon, new Vector4(2.5f, 1.25f, 1.1f, 4f), new Vector3(0.03f, 0.8f, 5f), new Vector3(62f, 0.32f, 0.5f));
            Presentation(weapon, SfxId.MinigunShot, new Color(1f, 0.52f, 0.2f, 1f), 1.7f, 0.06f);
            Recoil(weapon, Spray(0.62f, 0.36f, 0.34f, 0.6f, 1f, 0f), 0.22f, new Vector2(0.5f, 8f), 0.9f, 0.6f);
            Voice(weapon, GunVoice.Minigun, 1f, 1f);
            Pvp(weapon, 7.5f);
            weapon.hipPosition = new Vector3(0.19f, -0.268f, 0.32f);
            weapon.supportPoint = new Vector3(-0.012f, -0.03f, 0.27f);
            weapon.supportUp = new Vector3(0f, 1f, 0.1f);
            weapon.carryPoint = new Vector3(0f, 0.174f, 0.17f);
            Finish(weapon, new ItemInfo("minigun", "Minigun", "Seis canos, trezentas balas e nenhuma sutileza. Os canos precisam de um instante para girar: segure a mira para deixá-los no ponto.", Rarity.Legendary, new Vector2Int(6, 3), 4500), Gather(model, Matrix4x4.identity, "Corpo", "Caixa", "Cinta", "Canos"), null);
        }

        static void BuildQuad(Dictionary<string, ItemDefinition> ammo)
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/bazuca");
            WeaponModel frame = Frame(Gather(model, Matrix4x4.identity, "Corpo"), new Vector3(0f, 0.088f, 0.62f), 0.214f, 0.3f);
            for (int i = 1; i <= 4; i++) Split(frame, model, PartKind.Round, "Foguete" + i, model.Part("Foguete" + i).pivot + new Vector3(0f, 0f, 0.125f), new Vector3(0f, 0f, 0.3f));
            frame.reloadStyle = ReloadStyle.Rockets;
            WeaponDefinition weapon = Heavy("bazuca_quadrupla", WeaponOrigin.Military, WeaponClass.Lmg, FireMode.Semi, ammo["foguete"], frame, WeaponAction.Rocket);
            Feed(weapon, 4, 5.6f, 1.7f);
            weapon.projectileGravity = 0.16f;
            Ballistics(weapon, 25f, 46f, 320f, new Vector3(0f, 0f, 1f));
            weapon.explosionRadius = 4.5f;
            weapon.explosionDamage = 110f;
            weapon.explosionStructureDamage = 330f;
            Handling(weapon, new Vector4(0.55f, 0.1f, 0.5f, 2.2f), new Vector3(0.25f, 0.75f, 3f), new Vector3(56f, 0.28f, 0.5f));
            Presentation(weapon, SfxId.RocketLaunch, new Color(1f, 0.6f, 0.25f, 1f), 1f, 0.2f);
            Recoil(weapon, Kicks(0.4f, 5.4f, -0.5f, 5.2f), 0.7f, new Vector2(0.6f, 6f), 0.85f, 0.75f);
            Voice(weapon, GunVoice.Rocket, 1f, 1f);
            weapon.pvpScale = 1.72f;
            weapon.hipPosition = new Vector3(0.225f, -0.225f, 0.3f);
            weapon.supportPoint = new Vector3(0f, -0.034f, 0.234f);
            weapon.supportUp = new Vector3(0f, 1f, 0.1f);
            Finish(weapon, new ItemInfo("bazuca_quadrupla", "Bazuca Quádrupla", "Quatro tubos, quatro foguetes, um clique para cada. Resolve parede, chefe e amizade.", Rarity.Legendary, new Vector2Int(5, 3), 4200), Gather(model, Matrix4x4.identity, "Corpo", "Foguete1", "Foguete2", "Foguete3", "Foguete4"), null);
        }

        static void BuildStaff()
        {
            BlenderModel model = BlenderModel.Load("ARSENAL/cajado");
            Matrix4x4 tilt = Matrix4x4.Rotate(Quaternion.Euler(-staffTilt, 0f, 0f));
            Matrix4x4 roll = Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, 90f));
            Vector3 stone = tilt.MultiplyPoint3x4(model.Part("Pedra").pivot);
            WeaponModel frame = Frame(Gather(model, tilt, "Corpo"), stone, stone.y, 0.36f);
            frame.reloadStyle = ReloadStyle.None;
            WeaponDefinition weapon = Heavy("cajado_julgamento", WeaponOrigin.None, WeaponClass.Rifle, FireMode.Auto, null, frame, WeaponAction.Beam);
            Feed(weapon, 2000, 0f, 10f);
            weapon.spinTime = 0.4f;
            weapon.ignoresMods = true;
            weapon.hitscan = true;
            weapon.projectileGravity = 0f;
            Ballistics(weapon, 45f, 1000f, 120f, new Vector3(0f, 0f, 1f));
            Handling(weapon, Vector4.zero, Vector3.zero, new Vector3(62f, 0.22f, 0.8f));
            Presentation(weapon, SfxId.BeamStart, new Color(0.68f, 0.3f, 1f, 1f), 1.4f, 0.25f);
            Recoil(weapon, Kicks(0f, 0.02f), 0f, new Vector2(1f, 10f), 1f, 1f);
            Pvp(weapon, 20f);
            weapon.hipPosition = new Vector3(0.2f, -0.215f, 0.36f);
            weapon.adsPosition = new Vector3(0.15f, -0.235f, 0.4f);
            weapon.supportPoint = tilt.MultiplyPoint3x4(new Vector3(0f, 0f, -0.21f));
            weapon.supportUp = Vector3.up;
            Finish(weapon, new ItemInfo("cajado_julgamento", "Cajado do Julgamento", "Um cajado negro com uma pedra que pulsa sozinha. Segure para soltar um feixe reto que desfaz tudo o que toca. São 2000 cargas, e nada neste mundo recarrega a pedra.", Rarity.Legendary, new Vector2Int(6, 2), 9000), Gather(model, roll, "Corpo", "Pedra", "Lascas"), ArsenalVfx.StaffMaterial());
        }
    }
}
