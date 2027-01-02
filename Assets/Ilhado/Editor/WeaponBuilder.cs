using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class WeaponBuilder
    {
        struct ItemInfo
        {
            public string id;
            public string displayName;
            public string description;
            public Rarity rarity;
            public Vector2Int size;
            public int price;
            public int stack;
            public Vector3 iconEuler;

            public ItemInfo(string id, string displayName, string description, Rarity rarity, Vector2Int size, int price)
            {
                this.id = id;
                this.displayName = displayName;
                this.description = description;
                this.rarity = rarity;
                this.size = size;
                this.price = price;
                stack = 1;
                iconEuler = new Vector3(26f, -30f, 0f);
            }
        }

        public const string meshFolder = AssetPaths.meshes + "/Weapons";
        public const string libraryPath = AssetPaths.root + "/Resources/" + CombatLibrary.resourcePath + ".asset";
        public const string scopeSpritePath = AssetPaths.art + "/Combat/ScopeOverlay.png";

        static readonly Vector3 gunIconEuler = new Vector3(6f, -90f, 0f);
        static readonly Vector3 modIconEuler = new Vector3(68f, 0f, 0f);
        static readonly Vector3 meleeHoldEuler = new Vector3(90f, 0f, 0f);

        public static void Run()
        {
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            Material glow = BuildKit.Load<Material>(AssetPaths.paletteGlowMaterial);
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            bareGuns.Clear();
            Dictionary<string, ItemDefinition> ammo = BuildAmmo();
            BuildArsenalAmmo(ammo);
            BuildMagicAmmo(ammo);
            BuildGuns(ammo);
            BuildArsenal(ammo);
            BuildMagic(ammo);
            BuildFamily(ammo);
            BuildMelee();
            BuildBlades();
            BuildAbismoBlades();
            BuildKnuckles();
            CombatLibrary library = BuildLibrary(particle, BuildFists());
            SpecialShotBuilder.Run();
            ArsenalVfx.Run();
            ArsenalVfx.RunMagia();
            ArsenalVfx.RunCristal();
            MeleeVfx.Run();
            MeleeVfx.RunAbismo();
            BuildExplosives(lit, particle, library);
            BuildMods(glow);
            BuildAttachments(lit);
            BuildViewModelRig(lit);
            AssetDatabase.SaveAssets();
            WeaponChecks.Run();
        }

        public static void RunObsidian()
        {
            BuildAmmo();
            BuildMelee();
            AssetDatabase.SaveAssets();
        }

        public static void RunExplosives()
        {
            if (FireMaterials.hearth == null) FireMaterials.Run();
            Material lit = BuildKit.Load<Material>(AssetPaths.paletteLitMaterial);
            Material particle = BuildKit.Load<Material>(AssetPaths.particleMaterial);
            CombatLibrary library = LoadLibrary();
            PhysicsMaterial bounce = GrenadeSurface();
            PhysicsMaterial sticky = StickySurface();
            WeaponVfx.Grenade(ExplosiveMesh("granada"), lit, bounce, ExplosiveWeapon("granada"), library);
            WeaponVfx.C4(ExplosiveMesh("c4"), lit, sticky, ExplosiveWeapon("c4"), library);
            WeaponVfx.Molotov(ExplosiveMesh("molotov"), lit, particle, sticky, ExplosiveWeapon("molotov"), library);
            AssetDatabase.SaveAssets();
        }

        static Mesh ExplosiveMesh(string id) => BuildKit.Load<Mesh>(meshFolder + "/" + id + ".asset");

        static WeaponDefinition ExplosiveWeapon(string id) => BuildKit.Load<WeaponDefinition>(AssetPaths.weaponsFolder + "/" + id + ".asset");

        static PhysicsMaterial GrenadeSurface() => WeaponVfx.SavePhysics("GrenadeBounce", 0.25f, 0.75f);

        static PhysicsMaterial StickySurface() => WeaponVfx.SavePhysics("ExplosiveStick", 0f, 0.9f);

        public static CombatLibrary LoadLibrary() => AssetDatabase.LoadAssetAtPath<CombatLibrary>(libraryPath);

        public static void Configure(ProjectileSystem system)
        {
            if (system != null) system.library = LoadLibrary();
        }

        public static void Configure(WeaponController controller)
        {
            if (controller != null) controller.library = LoadLibrary();
        }

        static Mesh SaveMesh(MeshKit kit, string name) => BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");

        static ItemDefinition NewItem(ItemInfo info, ItemCategory category)
        {
            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            item.id = info.id;
            item.name = info.id;
            item.displayName = info.displayName;
            item.description = info.description;
            item.category = category;
            item.rarity = info.rarity;
            item.width = Mathf.Max(1, info.size.x);
            item.height = Mathf.Max(1, info.size.y);
            item.maxStack = Mathf.Max(1, info.stack);
            item.price = info.price;
            item.iconEuler = info.iconEuler;
            return item;
        }

        static ItemDefinition SaveItem(ItemDefinition item)
        {
            string path = AssetPaths.itemsFolder + "/" + item.category + "/" + item.id + ".asset";
            ItemDefinition existing = AssetDatabase.LoadAssetAtPath<ItemDefinition>(path);
            if (existing != null && item.icon == null) item.icon = existing.icon;
            return BuildKit.SaveAsset(item, path);
        }

        static WeaponDefinition SaveWeapon(WeaponDefinition weapon, string id)
        {
            weapon.name = id;
            return BuildKit.SaveAsset(weapon, AssetPaths.weaponsFolder + "/" + id + ".asset");
        }

        static Dictionary<string, ItemDefinition> BuildAmmo()
        {
            var ammo = new Dictionary<string, ItemDefinition>();
            Ammo(ammo, new ItemInfo("municao_9mm", "Munição 9mm", "Munição para pistola, submetralhadora e carabina da polícia.", Rarity.Common, Vector2Int.one, 1) { stack = 60 }, WeaponModels.AmmoBox(Swatch.ClothYellow, Swatch.Gold, Swatch.MetalLight, 0.012f));
            Ammo(ammo, new ItemInfo("municao_44", "Munição .44", "Munição para revólver e rifle de alavanca.", Rarity.Common, Vector2Int.one, 2) { stack = 30 }, WeaponModels.AmmoBox(Swatch.ClothRed, Swatch.Gold, Swatch.MetalDark, 0.014f));
            Ammo(ammo, new ItemInfo("municao_762", "Munição 7.62", "Munição militar para fuzil AK, metralhadora, minigun e carabina SKS.", Rarity.Common, Vector2Int.one, 2) { stack = 60 }, WeaponModels.AmmoBox(Swatch.ClothOlive, Swatch.Gold, Swatch.Rust, 0.022f));
            Ammo(ammo, new ItemInfo("municao_308", "Munição .308", "Munição de precisão para o rifle de caça, a AWP e o fuzil DMR.", Rarity.Common, Vector2Int.one, 3) { stack = 20 }, WeaponModels.AmmoBox(Swatch.ClothKhaki, Swatch.Gold, Swatch.Rust, 0.026f));
            Ammo(ammo, new ItemInfo("municao_50", "Munição .50", "Munição pesada para a sniper .50. Cada uma vale ouro.", Rarity.Common, Vector2Int.one, 5) { stack = 10 }, WeaponModels.AmmoCan());
            Ammo(ammo, new ItemInfo("municao_22", "Munição .22", "Munição fininha para pistola e carabina .22. Barata e silenciosa.", Rarity.Common, Vector2Int.one, 1) { stack = 80 }, WeaponModels.AmmoBox(Swatch.ClothGreen, Swatch.Gold, Swatch.MetalLight, 0.009f));
            Ammo(ammo, new ItemInfo("municao_45", "Munição .45", "Munição para pistola .45 e submetralhadora militar.", Rarity.Common, Vector2Int.one, 2) { stack = 50 }, WeaponModels.AmmoBox(Swatch.ClothBlue, Swatch.Gold, Swatch.Rust, 0.013f));
            Ammo(ammo, new ItemInfo("municao_556", "Munição 5.56", "Munição para fuzil M4 e rifle de patrulha.", Rarity.Common, Vector2Int.one, 2) { stack = 60 }, WeaponModels.AmmoBox(Swatch.ClothBlack, Swatch.Gold, Swatch.ClothGreen, 0.02f));
            Ammo(ammo, new ItemInfo("cartucho_12", "Cartucho 12", "Cartucho de escopeta calibre 12.", Rarity.Common, Vector2Int.one, 2) { stack = 24 }, WeaponModels.Shells());
            Ammo(ammo, new ItemInfo(Obsidian.boltId, "Virote de Obsidiana", "Ponta de vidro de vulcão. Atravessa colete e armadura como se não existissem, bate bem mais forte e se estilhaça lá dentro. A besta comum carrega este primeiro.", Rarity.Rare, Vector2Int.one, 30) { stack = 12 }, WeaponModels.ObsidianBolts());
            Ammo(ammo, new ItemInfo("virote", "Virote", "Flecha curta e pesada para a besta.", Rarity.Common, Vector2Int.one, 2) { stack = 20 }, WeaponModels.Bolts());
            return ammo;
        }

        static void Ammo(Dictionary<string, ItemDefinition> ammo, ItemInfo info, MeshKit kit)
        {
            ItemDefinition item = NewItem(info, ItemCategory.Ammo);
            item.mesh = BuildKit.SaveMesh(kit, meshFolder + "/Ammo/" + info.id + ".asset");
            ammo[info.id] = SaveItem(item);
        }

        static WeaponDefinition NewGun(WeaponClass weaponClass, FireMode fireMode, ItemDefinition ammo, WeaponModel model, Mesh mesh)
        {
            var weapon = ScriptableObject.CreateInstance<WeaponDefinition>();
            weapon.weaponClass = weaponClass;
            weapon.fireMode = fireMode;
            weapon.ammoItem = ammo;
            weapon.viewMesh = mesh;
            weapon.muzzleLocal = model.muzzle;
            weapon.scopeLens = model.scopeLens;
            weapon.adsPosition = new Vector3(0f, -model.sightHeight, model.sightDistance);
            weapon.hipPosition = HipPosition(weaponClass);
            weapon.adsRecoilMultiplier = 0.7f;
            weapon.crouchRecoilMultiplier = 0.8f;
            weapon.projectileGravity = 1f;
            weapon.burstCount = 3;
            weapon.pellets = 1;
            return weapon;
        }

        static Vector3 HipPosition(WeaponClass weaponClass)
        {
            switch (weaponClass)
            {
                case WeaponClass.Pistol: return new Vector3(0.15f, -0.16f, 0.325f);
                case WeaponClass.Smg: return new Vector3(0.155f, -0.17f, 0.3f);
                case WeaponClass.Shotgun: return new Vector3(0.17f, -0.175f, 0.32f);
                case WeaponClass.Sniper: return new Vector3(0.17f, -0.19f, 0.28f);
                case WeaponClass.Lmg: return new Vector3(0.18f, -0.19f, 0.3f);
                case WeaponClass.Bow: return new Vector3(0.16f, -0.166f, 0.31f);
                default: return new Vector3(0.165f, -0.17f, 0.32f);
            }
        }

        static void Ballistics(WeaponDefinition weapon, float damage, float speed, float range, Vector3 falloff)
        {
            weapon.damage = damage;
            weapon.projectileSpeed = speed;
            weapon.range = range;
            weapon.falloffStart = falloff.x;
            weapon.falloffEnd = falloff.y;
            weapon.falloffMinimum = falloff.z;
        }

        static void Handling(WeaponDefinition weapon, Vector4 spread, Vector3 bloom, Vector3 ads)
        {
            weapon.hipSpread = spread.x;
            weapon.adsSpread = spread.y;
            weapon.moveSpread = spread.z;
            weapon.airSpread = spread.w;
            weapon.bloomPerShot = bloom.x;
            weapon.maxBloom = bloom.y;
            weapon.bloomRecovery = bloom.z;
            weapon.adsFov = ads.x;
            weapon.adsTime = ads.y;
            weapon.adsMoveMultiplier = ads.z;
        }

        static void Feed(WeaponDefinition weapon, int magazine, float reload, float fireRate)
        {
            weapon.magazineSize = magazine;
            weapon.reloadTime = reload;
            weapon.fireRate = fireRate;
        }

        static void Presentation(WeaponDefinition weapon, SfxId sound, Color tracer, float headshot, float structure)
        {
            weapon.fireSound = sound;
            weapon.tracerColor = tracer;
            weapon.headshotMultiplier = headshot;
            weapon.structureDamage = structure;
        }

        static Vector2[] Spray(float first, float sustained, float sway, float frequency, float phase, float bias)
        {
            var pattern = new Vector2[30];
            for (int i = 0; i < pattern.Length; i++)
            {
                float up = sustained + (first - sustained) * Mathf.Exp(-i / 4.5f);
                float side = (Mathf.Sin(phase + i * frequency) * sway + bias) * Mathf.Clamp01(0.15f + i / 6f);
                pattern[i] = new Vector2(side, up);
            }
            return pattern;
        }

        static Vector2[] Kicks(params float[] values)
        {
            var pattern = new Vector2[values.Length / 2];
            for (int i = 0; i < pattern.Length; i++) pattern[i] = new Vector2(values[i * 2], values[i * 2 + 1]);
            return pattern;
        }

        static void Recoil(WeaponDefinition weapon, Vector2[] pattern, float jitter, Vector2 recovery, float ads, float crouch)
        {
            weapon.recoilPattern = pattern;
            weapon.recoilJitter = jitter;
            weapon.recoilRecovery = recovery.x;
            weapon.recoilRecoverySpeed = recovery.y;
            weapon.adsRecoilMultiplier = ads;
            weapon.crouchRecoilMultiplier = crouch;
        }

        static void Voice(WeaponDefinition weapon, GunVoice voice, float pitch, float volume)
        {
            weapon.voice = voice;
            weapon.voicePitch = pitch;
            weapon.voiceVolume = volume;
        }

        static void Layer(WeaponDefinition weapon, GunVoice voice, float pitch, float volume)
        {
            weapon.layerVoice = voice;
            weapon.layerPitch = pitch;
            weapon.layerVolume = volume;
        }

        static void Pvp(WeaponDefinition weapon, float bodyDamage)
        {
            weapon.pvpScale = bodyDamage / (weapon.damage * Mathf.Max(1, weapon.pellets) * PvpDamage.multiplier);
        }

        static WeaponDefinition Arm(string id, WeaponOrigin origin, WeaponClass weaponClass, FireMode fireMode, ItemDefinition ammo, WeaponModel model)
        {
            WeaponDefinition weapon = NewGun(weaponClass, fireMode, ammo, model, SaveMesh(model.kit, WeaponPartsBuilder.IsSplit(model) ? id + "_corpo" : id));
            weapon.origin = origin;
            KeepBare(id, model);
            if (model.bolt != null) FitBolt(weapon, model);
            WeaponPartsBuilder.Fit(weapon, model, id, SaveMesh);
            if (WeaponPartsBuilder.IsSplit(model)) BuildKit.SaveMesh(WeaponPartsBuilder.Whole(weapon), meshFolder + "/" + id + ".asset");
            return weapon;
        }

        static void FitBolt(WeaponDefinition weapon, WeaponModel model)
        {
            weapon.boltMesh = SaveMesh(model.bolt, weapon.viewMesh.name.Replace("_corpo", "_ferrolho"));
            weapon.boltPivot = model.boltPivot;
            weapon.boltTravel = model.boltTravel;
            Vector3[] points = weapon.boltMesh.vertices;
            float reach = 0f;
            foreach (Vector3 point in points) reach = Mathf.Max(reach, Lever(point, model.boltPivot));
            Vector3 sum = Vector3.zero;
            int count = 0;
            foreach (Vector3 point in points)
            {
                if (Lever(point, model.boltPivot) < reach - 0.016f) continue;
                sum += point;
                count++;
            }
            weapon.boltGrip = sum / Mathf.Max(1, count);
        }

        static float Lever(Vector3 point, Vector3 pivot) => new Vector2(point.x - pivot.x, point.y - pivot.y).magnitude;

        static void BuildGuns(Dictionary<string, ItemDefinition> ammo)
        {
            BuildCivilian(ammo);
            BuildHunter(ammo);
            BuildPolice(ammo);
            BuildMilitary(ammo);
            BuildMegabuster();
        }

        static void BuildCivilian(Dictionary<string, ItemDefinition> ammo)
        {
            WeaponDefinition weapon = Arm("revolver", WeaponOrigin.Civilian, WeaponClass.Pistol, FireMode.Semi, ammo["municao_44"], WeaponModels.Revolver());
            Feed(weapon, 6, 2.6f, 2.2f);
            Ballistics(weapon, 46f, 300f, 170f, new Vector3(35f, 120f, 0.6f));
            Handling(weapon, new Vector4(2.4f, 0.3f, 1.4f, 3.5f), new Vector3(0.9f, 2.5f, 5f), new Vector3(58f, 0.16f, 0.75f));
            Presentation(weapon, SfxId.ShootPistol, new Color(1f, 0.85f, 0.45f, 1f), 2.2f, 0.06f);
            Recoil(weapon, Kicks(0.5f, 6.6f, -0.7f, 6.2f, 0.4f, 6.4f), 0.9f, new Vector2(0.6f, 7f), 0.85f, 0.85f);
            Voice(weapon, GunVoice.Revolver, 1f, 1f);
            Pvp(weapon, 17.5f);
            Gun(new ItemInfo("revolver", "Revólver .44", "Seis tiros de pura autoridade. O coice joga a mão pra cima: respire antes do próximo.", Rarity.Uncommon, new Vector2Int(2, 1), 600), weapon);

            weapon = Arm("pistola_22", WeaponOrigin.Civilian, WeaponClass.Pistol, FireMode.Semi, ammo["municao_22"], WeaponModels.Pistol22());
            Feed(weapon, 10, 1.3f, 7f);
            Ballistics(weapon, 15f, 250f, 120f, new Vector3(20f, 60f, 0.5f));
            Handling(weapon, new Vector4(1.4f, 0.3f, 0.8f, 2.6f), new Vector3(0.22f, 1.4f, 8f), new Vector3(60f, 0.1f, 0.8f));
            Presentation(weapon, SfxId.ShootPistol, new Color(1f, 0.95f, 0.7f, 1f), 2f, 0.02f);
            Recoil(weapon, Kicks(0.1f, 1.5f, -0.2f, 1.4f, 0.15f, 1.5f, -0.1f, 1.4f), 0.35f, new Vector2(0.65f, 11f), 0.85f, 0.8f);
            Voice(weapon, GunVoice.Pistol, 1.32f, 0.62f);
            Pvp(weapon, 12.6f);
            Gun(new ItemInfo("pistola_22", "Pistola .22", "Pistolinha de tiro ao alvo. Quase não faz barulho nem estrago, mas é melhor que o punho.", Rarity.Common, new Vector2Int(2, 1), 220), weapon);

            weapon = Arm("carabina_22", WeaponOrigin.Civilian, WeaponClass.Rifle, FireMode.Semi, ammo["municao_22"], WeaponModels.Carbine22());
            Feed(weapon, 15, 2.1f, 5f);
            Ballistics(weapon, 21f, 340f, 260f, new Vector3(50f, 150f, 0.6f));
            Handling(weapon, new Vector4(2f, 0.12f, 1.1f, 3.4f), new Vector3(0.25f, 1.3f, 7f), new Vector3(50f, 0.15f, 0.68f));
            Presentation(weapon, SfxId.ShootRifle, new Color(1f, 0.95f, 0.7f, 1f), 2.2f, 0.02f);
            Recoil(weapon, Kicks(0.1f, 1.6f, -0.12f, 1.5f, 0.15f, 1.6f), 0.3f, new Vector2(0.6f, 10f), 0.8f, 0.75f);
            Voice(weapon, GunVoice.Pistol, 1.18f, 0.72f);
            Layer(weapon, GunVoice.Lever, 1.4f, 0.22f);
            Pvp(weapon, 14.4f);
            Gun(new ItemInfo("carabina_22", "Carabina .22", "Carabina leve de sítio. Coice de estilingue e boa pontaria para caçar bicho pequeno.", Rarity.Common, new Vector2Int(4, 1), 380), weapon);

            weapon = Arm("pistola_45", WeaponOrigin.Civilian, WeaponClass.Pistol, FireMode.Semi, ammo["municao_45"], WeaponModels.Colt45());
            Feed(weapon, 7, 1.6f, 5f);
            Ballistics(weapon, 30f, 235f, 140f, new Vector3(22f, 70f, 0.5f));
            Handling(weapon, new Vector4(1.8f, 0.36f, 1.1f, 3.2f), new Vector3(0.45f, 2.1f, 6.5f), new Vector3(60f, 0.13f, 0.75f));
            Presentation(weapon, SfxId.ShootPistol, new Color(1f, 0.88f, 0.5f, 1f), 2f, 0.05f);
            Recoil(weapon, Kicks(0.25f, 3.7f, -0.35f, 3.5f, 0.3f, 3.6f, 0.15f, 3.5f), 0.6f, new Vector2(0.6f, 8.5f), 0.85f, 0.82f);
            Voice(weapon, GunVoice.Pistol, 0.84f, 1f);
            Layer(weapon, GunVoice.Revolver, 1.12f, 0.3f);
            Pvp(weapon, 14.5f);
            Gun(new ItemInfo("pistola_45", "Pistola .45", "Clássica e pesada. Só sete tiros, mas cada um empurra.", Rarity.Uncommon, new Vector2Int(2, 1), 480), weapon);

            weapon = Arm("escopeta_simples", WeaponOrigin.Civilian, WeaponClass.Shotgun, FireMode.Semi, ammo["cartucho_12"], WeaponModels.SingleShotgun());
            Feed(weapon, 1, 1.7f, 1.5f);
            weapon.pellets = 9;
            Ballistics(weapon, 14f, 225f, 70f, new Vector3(10f, 36f, 0.25f));
            Handling(weapon, new Vector4(4.4f, 3f, 0.6f, 2f), new Vector3(0.6f, 1.2f, 4f), new Vector3(62f, 0.16f, 0.68f));
            Presentation(weapon, SfxId.ShootShotgun, new Color(1f, 0.9f, 0.62f, 1f), 1.5f, 0.05f);
            Recoil(weapon, Kicks(0.6f, 10f), 1.1f, new Vector2(0.65f, 6f), 0.85f, 0.85f);
            Voice(weapon, GunVoice.Shotgun, 1.08f, 0.95f);
            Pvp(weapon, 58f);
            Gun(new ItemInfo("escopeta_simples", "Escopeta de Um Cano", "Um cano, um cartucho, uma chance. Barata e respeitada em qualquer varanda.", Rarity.Common, new Vector2Int(4, 1), 420), weapon);
        }

        static void BuildHunter(Dictionary<string, ItemDefinition> ammo)
        {
            WeaponDefinition weapon = Arm("escopeta_dupla", WeaponOrigin.Hunter, WeaponClass.Shotgun, FireMode.Semi, ammo["cartucho_12"], WeaponModels.DoubleBarrel());
            Feed(weapon, 2, 2.4f, 4f);
            weapon.pellets = 10;
            Ballistics(weapon, 15f, 220f, 65f, new Vector3(10f, 32f, 0.25f));
            Handling(weapon, new Vector4(5f, 3.8f, 0.5f, 2f), new Vector3(0.8f, 1.4f, 4f), new Vector3(64f, 0.16f, 0.65f));
            Presentation(weapon, SfxId.ShootShotgun, new Color(1f, 0.88f, 0.6f, 1f), 1.5f, 0.05f);
            Recoil(weapon, Kicks(0.9f, 11.5f, -1.1f, 11f), 1.3f, new Vector2(0.6f, 5.5f), 0.88f, 0.85f);
            Voice(weapon, GunVoice.Shotgun, 0.9f, 1.1f);
            Pvp(weapon, 60f);
            Gun(new ItemInfo("escopeta_dupla", "Escopeta de Cano Duplo", "Dois canos, dois problemas a menos. O ombro reclama por uma semana.", Rarity.Uncommon, new Vector2Int(4, 2), 800), weapon);

            weapon = Arm("rifle_caca", WeaponOrigin.Hunter, WeaponClass.Sniper, FireMode.Bolt, ammo["municao_308"], WeaponModels.HuntingRifle());
            Feed(weapon, 5, 2.8f, 0.75f);
            weapon.hitscan = true;
            Ballistics(weapon, 85f, 650f, 700f, new Vector3(150f, 500f, 0.8f));
            weapon.projectileGravity = 0f;
            Handling(weapon, new Vector4(4.5f, 0.02f, 2f, 5f), Vector3.zero, new Vector3(24f, 0.26f, 0.5f));
            weapon.bloomRecovery = 10f;
            weapon.scoped = true;
            Presentation(weapon, SfxId.ShootSniper, new Color(1f, 0.95f, 0.75f, 1f), 2.5f, 0.08f);
            Recoil(weapon, Kicks(0.4f, 8f, -0.5f, 7.6f), 0.8f, new Vector2(0.75f, 5.5f), 0.8f, 0.8f);
            Voice(weapon, GunVoice.Hunting, 1f, 1f);
            Pvp(weapon, 62f);
            Gun(new ItemInfo("rifle_caca", "Rifle de Caça", "Ferrolho com luneta de 2x a 8x. O tiro é instantâneo e sempre reto: ignora a distância, balas magnéticas e tudo mais que muda a trajetória.", Rarity.Rare, new Vector2Int(5, 2), 1200), weapon);

            weapon = Arm("rifle_alavanca", WeaponOrigin.Hunter, WeaponClass.Rifle, FireMode.Pump, ammo["municao_44"], WeaponModels.LeverAction());
            Feed(weapon, 8, 3f, 1.6f);
            Ballistics(weapon, 55f, 360f, 300f, new Vector3(60f, 200f, 0.7f));
            Handling(weapon, new Vector4(2.4f, 0.2f, 1.3f, 4f), new Vector3(0.6f, 2f, 5f), new Vector3(50f, 0.18f, 0.62f));
            Presentation(weapon, SfxId.ShootRifle, new Color(1f, 0.85f, 0.45f, 1f), 2.2f, 0.05f);
            Recoil(weapon, Kicks(0.3f, 5.6f, -0.4f, 5.4f, 0.35f, 5.5f), 0.7f, new Vector2(0.65f, 7f), 0.82f, 0.8f);
            Voice(weapon, GunVoice.Lever, 1f, 1f);
            Pvp(weapon, 24f);
            Gun(new ItemInfo("rifle_alavanca", "Rifle de Alavanca", "Rifle do velho oeste. Clack-clack, bang! Bom de perto e de meia distância.", Rarity.Uncommon, new Vector2Int(4, 2), 1000), weapon);

            weapon = Arm("carabina_sks", WeaponOrigin.Hunter, WeaponClass.Rifle, FireMode.Semi, ammo["municao_762"], WeaponModels.Sks());
            Feed(weapon, 10, 2.6f, 4f);
            Ballistics(weapon, 42f, 420f, 450f, new Vector3(80f, 250f, 0.7f));
            Handling(weapon, new Vector4(2.6f, 0.15f, 1.5f, 4f), new Vector3(0.5f, 2f, 6f), new Vector3(48f, 0.18f, 0.6f));
            Presentation(weapon, SfxId.ShootRifle, new Color(1f, 0.84f, 0.42f, 1f), 2f, 0.05f);
            Recoil(weapon, Kicks(0.3f, 3.6f, -0.45f, 3.3f, 0.35f, 3.5f, -0.2f, 3.4f), 0.6f, new Vector2(0.55f, 8f), 0.8f, 0.76f);
            Voice(weapon, GunVoice.Rifle, 0.9f, 1f);
            Layer(weapon, GunVoice.Lever, 1.05f, 0.3f);
            Pvp(weapon, 17f);
            Gun(new ItemInfo("carabina_sks", "Carabina SKS", "Semiautomática de madeira, precisa e com baioneta dobrável. Queridinha dos caçadores.", Rarity.Uncommon, new Vector2Int(4, 2), 1100), weapon);

            weapon = Arm("besta", WeaponOrigin.Hunter, WeaponClass.Bow, FireMode.Semi, ammo["virote"], WeaponModels.Crossbow());
            Feed(weapon, 1, 1.8f, 1.2f);
            weapon.hitscan = true;
            Ballistics(weapon, 30f, 400f, 400f, new Vector3(0f, 0f, 1f));
            weapon.projectileGravity = 0f;
            Handling(weapon, new Vector4(2.5f, 0.02f, 1f, 3f), Vector3.zero, new Vector3(50f, 0.2f, 0.65f));
            weapon.bloomRecovery = 10f;
            Presentation(weapon, SfxId.ShootBow, new Color(0.8f, 0.62f, 0.38f, 1f), 2.5f, 0.03f);
            Recoil(weapon, Kicks(0f, 2.2f), 0.3f, new Vector2(0.8f, 8f), 0.8f, 0.8f);
            Voice(weapon, GunVoice.Bow, 1f, 0.75f);
            Pvp(weapon, 30f);
            Gun(new ItemInfo("besta", "Besta", "Quase não faz barulho e acerta na hora, sempre reto. O corpo mal sente: mire na cabeça.", Rarity.Uncommon, new Vector2Int(4, 2), 700), weapon);
        }

        static void BuildPolice(Dictionary<string, ItemDefinition> ammo)
        {
            WeaponDefinition weapon = Arm("pistola", WeaponOrigin.Police, WeaponClass.Pistol, FireMode.Semi, ammo["municao_9mm"], WeaponModels.Pistol());
            Feed(weapon, 12, 1.5f, 6.5f);
            Ballistics(weapon, 22f, 270f, 150f, new Vector3(25f, 80f, 0.55f));
            Handling(weapon, new Vector4(1.7f, 0.35f, 1f, 3f), new Vector3(0.35f, 2f, 7f), new Vector3(60f, 0.12f, 0.75f));
            Presentation(weapon, SfxId.ShootPistol, new Color(1f, 0.92f, 0.6f, 1f), 2f, 0.04f);
            Recoil(weapon, Kicks(0.15f, 2.6f, -0.3f, 2.4f, 0.25f, 2.5f, -0.1f, 2.4f), 0.5f, new Vector2(0.6f, 9.5f), 0.85f, 0.8f);
            Voice(weapon, GunVoice.Pistol, 1f, 1f);
            Pvp(weapon, 13.4f);
            Gun(new ItemInfo("pistola", "Pistola 9mm", "Pistola de serviço da polícia. Leve, precisa e confiável.", Rarity.Uncommon, new Vector2Int(2, 1), 350), weapon);

            weapon = Arm("smg", WeaponOrigin.Police, WeaponClass.Smg, FireMode.Auto, ammo["municao_9mm"], WeaponModels.Smg());
            Feed(weapon, 30, 2f, 12f);
            Ballistics(weapon, 16f, 280f, 160f, new Vector3(20f, 70f, 0.5f));
            Handling(weapon, new Vector4(2.4f, 0.5f, 1f, 3f), new Vector3(0.13f, 1.4f, 8f), new Vector3(58f, 0.14f, 0.72f));
            Presentation(weapon, SfxId.ShootSmg, new Color(1f, 0.9f, 0.5f, 1f), 1.8f, 0.03f);
            Recoil(weapon, Spray(1.2f, 0.68f, 0.55f, 0.75f, 0.4f, -0.08f), 0.3f, new Vector2(0.4f, 9f), 0.8f, 0.78f);
            Voice(weapon, GunVoice.Smg, 1f, 1f);
            Pvp(weapon, 10.3f);
            Gun(new ItemInfo("smg", "Submetralhadora", "Cospe chumbo a 12 tiros por segundo. Ótima de perto, chora de longe.", Rarity.Rare, new Vector2Int(3, 2), 900), weapon);

            weapon = Arm("escopeta_pump", WeaponOrigin.Police, WeaponClass.Shotgun, FireMode.Pump, ammo["cartucho_12"], WeaponModels.PumpShotgun());
            Feed(weapon, 6, 3.2f, 1.1f);
            weapon.pellets = 9;
            Ballistics(weapon, 14f, 230f, 70f, new Vector3(10f, 35f, 0.25f));
            Handling(weapon, new Vector4(4.5f, 3.2f, 0.6f, 2f), new Vector3(0.6f, 1.2f, 4f), new Vector3(62f, 0.16f, 0.65f));
            Presentation(weapon, SfxId.ShootShotgun, new Color(1f, 0.9f, 0.65f, 1f), 1.5f, 0.05f);
            Recoil(weapon, Kicks(0.5f, 9f, -0.6f, 8.6f), 1f, new Vector2(0.65f, 6f), 0.85f, 0.82f);
            Voice(weapon, GunVoice.Shotgun, 1f, 1f);
            Pvp(weapon, 55f);
            Gun(new ItemInfo("escopeta_pump", "Escopeta Pump", "Nove bagos por disparo. Resolve qualquer discussão de perto.", Rarity.Rare, new Vector2Int(4, 2), 1100), weapon);

            weapon = Arm("carabina_9mm", WeaponOrigin.Police, WeaponClass.Rifle, FireMode.Semi, ammo["municao_9mm"], WeaponModels.Carbine9());
            Feed(weapon, 20, 1.9f, 6.5f);
            Ballistics(weapon, 24f, 320f, 220f, new Vector3(35f, 110f, 0.55f));
            Handling(weapon, new Vector4(2f, 0.22f, 1f, 3.2f), new Vector3(0.24f, 1.4f, 7.5f), new Vector3(54f, 0.14f, 0.7f));
            Presentation(weapon, SfxId.ShootSmg, new Color(1f, 0.92f, 0.55f, 1f), 2f, 0.04f);
            Recoil(weapon, Kicks(0.15f, 1.9f, -0.25f, 1.75f, 0.2f, 1.8f, -0.1f, 1.75f), 0.4f, new Vector2(0.5f, 9f), 0.8f, 0.76f);
            Voice(weapon, GunVoice.Smg, 0.86f, 0.95f);
            Layer(weapon, GunVoice.Pistol, 0.95f, 0.35f);
            Pvp(weapon, 14.4f);
            Gun(new ItemInfo("carabina_9mm", "Carabina 9mm", "Carabina de patrulha com munição de pistola. Mansa no ombro e certeira em corredor.", Rarity.Uncommon, new Vector2Int(3, 2), 850), weapon);

            weapon = Arm("rifle_patrulha", WeaponOrigin.Police, WeaponClass.Rifle, FireMode.Semi, ammo["municao_556"], WeaponModels.PatrolRifle());
            Feed(weapon, 20, 2.3f, 5.5f);
            Ballistics(weapon, 31f, 430f, 420f, new Vector3(70f, 220f, 0.65f));
            Handling(weapon, new Vector4(2.3f, 0.14f, 1.3f, 3.8f), new Vector3(0.32f, 1.6f, 6.5f), new Vector3(48f, 0.17f, 0.62f));
            Presentation(weapon, SfxId.ShootRifle, new Color(1f, 0.88f, 0.5f, 1f), 2f, 0.04f);
            Recoil(weapon, Kicks(0.25f, 2.4f, -0.35f, 2.2f, 0.3f, 2.3f, -0.15f, 2.2f), 0.45f, new Vector2(0.5f, 8.5f), 0.8f, 0.76f);
            Voice(weapon, GunVoice.Rifle, 1.1f, 0.95f);
            Pvp(weapon, 15.5f);
            Gun(new ItemInfo("rifle_patrulha", "Rifle de Patrulha", "O rifle que fica no porta-malas da viatura. Um tiro por clique, limpo e reto.", Rarity.Rare, new Vector2Int(4, 2), 1200), weapon);

            weapon = Arm("awp", WeaponOrigin.Police, WeaponClass.Sniper, FireMode.Bolt, ammo["municao_308"], WeaponModels.Awp());
            Feed(weapon, 5, 3.2f, 0.66f);
            weapon.hitscan = true;
            Ballistics(weapon, 125f, 820f, 900f, new Vector3(250f, 700f, 0.85f));
            weapon.projectileGravity = 0f;
            Handling(weapon, new Vector4(6.5f, 0.012f, 3f, 7f), Vector3.zero, new Vector3(18f, 0.32f, 0.42f));
            weapon.bloomRecovery = 10f;
            weapon.scoped = true;
            weapon.scopeZoom = 5f;
            weapon.boltTime = 0.98f;
            Presentation(weapon, SfxId.ShootSniper, new Color(0.9f, 1f, 0.78f, 1f), 2.5f, 0.14f);
            Recoil(weapon, Kicks(0.5f, 10.2f, -0.6f, 9.8f), 0.95f, new Vector2(0.72f, 4.8f), 0.82f, 0.8f);
            Voice(weapon, GunVoice.Hunting, 0.88f, 1.12f);
            Layer(weapon, GunVoice.Fifty, 1.2f, 0.35f);
            Pvp(weapon, 88f);
            Gun(new ItemInfo("awp", "AWP", "O rifle de precisão da tropa de elite da polícia, com ferrolho e luneta de 2x a 8x. Tiro instantâneo e reto. Na cabeça derruba na hora, no corpo deixa por um fio.", Rarity.Legendary, new Vector2Int(5, 2), 1700), weapon);
        }

        static void BuildMilitary(Dictionary<string, ItemDefinition> ammo)
        {
            WeaponDefinition weapon = Arm("fuzil_ak", WeaponOrigin.Military, WeaponClass.Rifle, FireMode.Auto, ammo["municao_762"], WeaponModels.Ak());
            Feed(weapon, 30, 2.4f, 9f);
            Ballistics(weapon, 28f, 380f, 400f, new Vector3(60f, 200f, 0.6f));
            Handling(weapon, new Vector4(2.8f, 0.25f, 1.6f, 4f), new Vector3(0.18f, 1.4f, 6f), new Vector3(52f, 0.18f, 0.6f));
            Presentation(weapon, SfxId.ShootRifle, new Color(1f, 0.82f, 0.4f, 1f), 2f, 0.04f);
            Recoil(weapon, Spray(2.3f, 1.1f, 0.9f, 0.42f, 3.4f, 0.12f), 0.45f, new Vector2(0.35f, 7f), 0.82f, 0.76f);
            Voice(weapon, GunVoice.Rifle, 0.95f, 1f);
            Pvp(weapon, 16.8f);
            Gun(new ItemInfo("fuzil_ak", "Fuzil AK", "O clássico de guerra. Bate forte e escala o céu: segure a mira ou atire em rajadas curtas.", Rarity.Epic, new Vector2Int(4, 2), 1400), weapon);

            weapon = Arm("fuzil_m4", WeaponOrigin.Military, WeaponClass.Rifle, FireMode.Auto, ammo["municao_556"], WeaponModels.M4());
            Feed(weapon, 30, 2.2f, 11f);
            Ballistics(weapon, 24f, 440f, 420f, new Vector3(65f, 210f, 0.6f));
            Handling(weapon, new Vector4(2.5f, 0.2f, 1.4f, 3.8f), new Vector3(0.14f, 1.3f, 6.5f), new Vector3(50f, 0.17f, 0.62f));
            Presentation(weapon, SfxId.ShootRifle, new Color(1f, 0.9f, 0.5f, 1f), 2f, 0.04f);
            Recoil(weapon, Spray(1.7f, 0.92f, 0.7f, 0.55f, 0.2f, -0.1f), 0.35f, new Vector2(0.4f, 8f), 0.8f, 0.74f);
            Voice(weapon, GunVoice.Rifle, 1.2f, 1f);
            Layer(weapon, GunVoice.Smg, 0.9f, 0.25f);
            Pvp(weapon, 14.5f);
            Gun(new ItemInfo("fuzil_m4", "Fuzil M4", "Fuzil de assalto das forças armadas. Rápido e mais dócil que o AK, mas ainda sobe.", Rarity.Epic, new Vector2Int(4, 2), 1450), weapon);

            weapon = Arm("fuzil_dmr", WeaponOrigin.Military, WeaponClass.Rifle, FireMode.Semi, ammo["municao_308"], WeaponModels.Dmr());
            Feed(weapon, 10, 2.7f, 2.6f);
            Ballistics(weapon, 56f, 560f, 600f, new Vector3(120f, 380f, 0.75f));
            weapon.hitscan = true;
            weapon.projectileGravity = 0f;
            Handling(weapon, new Vector4(4f, 0.05f, 2f, 5f), new Vector3(0.45f, 1.8f, 5f), new Vector3(30f, 0.24f, 0.52f));
            weapon.scoped = true;
            weapon.scopeZoom = 3f;
            Presentation(weapon, SfxId.ShootSniper, new Color(1f, 0.92f, 0.6f, 1f), 2.2f, 0.07f);
            Recoil(weapon, Kicks(0.4f, 4.8f, -0.55f, 4.5f, 0.45f, 4.6f), 0.7f, new Vector2(0.55f, 7f), 0.8f, 0.74f);
            Voice(weapon, GunVoice.Hunting, 1.14f, 0.95f);
            Layer(weapon, GunVoice.Rifle, 0.9f, 0.35f);
            Pvp(weapon, 18f);
            Gun(new ItemInfo("fuzil_dmr", "Fuzil DMR", "Semiautomático de atirador designado, com luneta de 2x a 8x. Dez tiros instantâneos e retos para quem não quer puxar ferrolho.", Rarity.Epic, new Vector2Int(5, 2), 1600), weapon);

            weapon = Arm("metralhadora", WeaponOrigin.Military, WeaponClass.Lmg, FireMode.Auto, ammo["municao_762"], WeaponModels.Lmg());
            Feed(weapon, 100, 5f, 10.5f);
            Ballistics(weapon, 29f, 400f, 450f, new Vector3(60f, 220f, 0.6f));
            Handling(weapon, new Vector4(3.6f, 0.7f, 2.2f, 5f), new Vector3(0.1f, 2f, 4f), new Vector3(55f, 0.32f, 0.45f));
            Presentation(weapon, SfxId.ShootLmg, new Color(1f, 0.45f, 0.25f, 1f), 1.8f, 0.06f);
            Recoil(weapon, Spray(1.9f, 1.05f, 1.1f, 0.33f, 1.2f, 0f), 0.55f, new Vector2(0.35f, 6f), 0.85f, 0.55f);
            Voice(weapon, GunVoice.Lmg, 1f, 1.05f);
            Pvp(weapon, 14.8f);
            Gun(new ItemInfo("metralhadora", "Metralhadora LMG", "Cem tiros sem parar. Em pé ela samba na sua mão; agachado, vira parede de chumbo.", Rarity.Epic, new Vector2Int(5, 3), 1800), weapon);

            weapon = Arm("sniper_50", WeaponOrigin.Military, WeaponClass.Sniper, FireMode.Bolt, ammo["municao_50"], WeaponModels.Sniper50());
            Feed(weapon, 5, 4f, 0.5f);
            Ballistics(weapon, 190f, 950f, 1200f, new Vector3(400f, 900f, 0.85f));
            weapon.hitscan = true;
            weapon.projectileGravity = 0f;
            weapon.boltTime = 1.15f;
            Handling(weapon, new Vector4(9f, 0.01f, 4f, 9f), Vector3.zero, new Vector3(13f, 0.42f, 0.35f));
            weapon.bloomRecovery = 10f;
            weapon.scoped = true;
            weapon.scopeZoom = 7f;
            Presentation(weapon, SfxId.ShootSniper, new Color(1f, 1f, 0.85f, 1f), 2.5f, 0.25f);
            Recoil(weapon, Kicks(0.7f, 13f, -0.8f, 12.5f), 1.2f, new Vector2(0.7f, 4f), 0.85f, 0.78f);
            Voice(weapon, GunVoice.Fifty, 1f, 1.3f);
            Layer(weapon, GunVoice.Hunting, 0.75f, 0.45f);
            Pvp(weapon, 112f);
            Gun(new ItemInfo("sniper_50", "Sniper .50", "Sniper antimaterial do exército, com ferrolho e luneta de 2x a 8x. Tiro instantâneo e reto: um acerto resolve quase tudo, e a ilha inteira escuta.", Rarity.Legendary, new Vector2Int(6, 2), 2000), weapon);

            weapon = Arm("smg_militar", WeaponOrigin.Military, WeaponClass.Smg, FireMode.Auto, ammo["municao_45"], WeaponModels.MilitarySmg());
            Feed(weapon, 25, 2.1f, 10f);
            Ballistics(weapon, 20f, 250f, 170f, new Vector3(25f, 80f, 0.5f));
            Handling(weapon, new Vector4(2.2f, 0.45f, 0.9f, 2.8f), new Vector3(0.14f, 1.4f, 8f), new Vector3(58f, 0.14f, 0.74f));
            Presentation(weapon, SfxId.ShootSmg, new Color(1f, 0.78f, 0.42f, 1f), 1.8f, 0.04f);
            Recoil(weapon, Spray(1.45f, 0.82f, 0.6f, 0.6f, 2.2f, 0.06f), 0.32f, new Vector2(0.42f, 8.5f), 0.8f, 0.76f);
            Voice(weapon, GunVoice.Smg, 0.8f, 1f);
            Layer(weapon, GunVoice.Pistol, 0.8f, 0.35f);
            Pvp(weapon, 11.3f);
            Gun(new ItemInfo("smg_militar", "Submetralhadora Militar", "Compacta, calibre .45. Feita para limpar sala por sala sem perder o controle.", Rarity.Epic, new Vector2Int(3, 2), 1200), weapon);
        }

        static void BuildMegabuster()
        {
            WeaponModel model = WeaponModels.MegaBuster();
            WeaponDefinition weapon = NewGun(WeaponClass.Cannon, FireMode.Semi, null, model, SaveMesh(model.kit, "megabuster"));
            weapon.hipPosition = new Vector3(0.2f, -0.205f, 0.4f);
            weapon.adsPosition = new Vector3(0.16f, -0.175f, 0.42f);
            Feed(weapon, 0, 0f, 5f);
            Ballistics(weapon, 20f, 125f, 130f, new Vector3(50f, 120f, 0.7f));
            weapon.projectileGravity = 0f;
            Handling(weapon, new Vector4(0.9f, 0.2f, 0.7f, 1.6f), Vector3.zero, new Vector3(60f, 0.14f, 0.75f));
            Presentation(weapon, SfxId.PlasmaShot, new Color(1f, 0.85f, 0.35f, 1f), 1.6f, 0.05f);
            Recoil(weapon, Kicks(0f, 0.5f), 0.1f, new Vector2(0.85f, 10f), 0.9f, 0.85f);
            Pvp(weapon, 9f);
            ItemDefinition item = Gun(new ItemInfo("megabuster", "Megabuster", "Canhão de plasma que veste o braço e nunca fica sem munição. Toque para tiros rápidos ou segure para carregar um tiro que atravessa todo mundo. Se exagerar, ele superaquece.", Rarity.Epic, new Vector2Int(3, 2), 1250), weapon);
            item.material = SpecialShotBuilder.BusterMaterial();
            EditorUtility.SetDirty(item);
        }

        static ItemDefinition Gun(ItemInfo info, WeaponDefinition weapon)
        {
            WeaponDefinition saved = SaveWeapon(weapon, info.id);
            ItemDefinition item = NewItem(info, ItemCategory.Weapon);
            item.mesh = weapon.boltMesh != null || weapon.parts.Length > 0 ? BuildKit.Load<Mesh>(meshFolder + "/" + info.id + ".asset") : weapon.viewMesh;
            item.weapon = saved;
            item.iconEuler = gunIconEuler;
            return SaveItem(item);
        }

        static WeaponDefinition NewMelee(WeaponClass weaponClass, float damage, float range, float rate, float structure)
        {
            var weapon = ScriptableObject.CreateInstance<WeaponDefinition>();
            weapon.weaponClass = weaponClass;
            weapon.meleeDamage = damage;
            weapon.meleeRange = range;
            weapon.meleeRate = rate;
            weapon.structureDamage = structure;
            weapon.pvpScale = 1.2f;
            weapon.magazineSize = 0;
            weapon.fireSound = SfxId.Swing;
            return weapon;
        }

        static WeaponDefinition BuildFists()
        {
            WeaponDefinition fists = NewMelee(WeaponClass.Melee, 12f, 1.9f, 2.2f, 0.02f);
            fists.gatherWood = 0.75f;
            fists.gatherStone = 0.5f;
            return SaveWeapon(fists, "punhos");
        }

        static void BuildMelee()
        {
            WeaponDefinition weapon = NewMelee(WeaponClass.Melee, 30f, 2f, 2.2f, 0.05f);
            weapon.gatherWood = 0.3f;
            Melee(new ItemInfo("faca", "Faca", "Pequena, rápida e sempre útil.", Rarity.Common, new Vector2Int(1, 2), 40), ItemCategory.Melee, WeaponModels.Knife(), weapon);

            weapon = NewMelee(WeaponClass.Melee, 56f, 2f, 2.3f, 0.04f);
            Melee(new ItemInfo(Obsidian.daggerId, "Adaga de Obsidiana", "Vidro de vulcão lascado até ficar mais fino que navalha. O corte continua sangrando depois. O fio lasca com o uso: aperte R com obsidiana na mochila para afiar.", Rarity.Epic, new Vector2Int(1, 2), 620), ItemCategory.Melee, WeaponModels.ObsidianDagger(), weapon);

            weapon = NewMelee(WeaponClass.Melee, 45f, 2.3f, 1.6f, 0.08f);
            weapon.gatherWood = 1f;
            Melee(new ItemInfo("facao", "Facão", "Corta mato, galho e o que mais aparecer na frente.", Rarity.Common, new Vector2Int(1, 3), 90), ItemCategory.Melee, WeaponModels.Machete(), weapon);

            weapon = NewMelee(WeaponClass.Tool, 35f, 2.3f, 1.25f, 0.15f);
            weapon.gatherWood = 3f;
            weapon.gatherStone = 0.5f;
            var axe = Melee(new ItemInfo("machado", "Machado", "Derruba árvores rapidinho. Também serve pra se defender.", Rarity.Common, new Vector2Int(2, 3), 120), ItemCategory.Tool, WeaponModels.Axe(), weapon);
            Melee(new ItemInfo("machado_pedra", "Machado de Pedra", "Pedra lascada amarrada num cabo. Derruba árvores e ainda serve pra se defender.", Rarity.Common, new Vector2Int(2, 3), 120), ItemCategory.Tool, WeaponModels.StoneAxe(), axe);

            weapon = NewMelee(WeaponClass.Tool, 30f, 2.3f, 1.2f, 0.15f);
            weapon.gatherStone = 3f;
            weapon.gatherMetal = 1.5f;
            var pickaxe = Melee(new ItemInfo("picareta", "Picareta", "Quebra pedra e arranca sucata de metal das rochas.", Rarity.Common, new Vector2Int(2, 3), 140), ItemCategory.Tool, WeaponModels.Pickaxe(), weapon);
            Melee(new ItemInfo("picareta_pedra", "Picareta de Pedra", "Pedra lascada amarrada num cabo. Quebra pedra e arranca sucata de metal das rochas.", Rarity.Common, new Vector2Int(2, 3), 140), ItemCategory.Tool, WeaponModels.StonePickaxe(), pickaxe);

            weapon = NewMelee(WeaponClass.Tool, 20f, 2.2f, 1.6f, 0.06f);
            weapon.repairsStructures = true;
            Melee(new ItemInfo("martelo", "Martelo", "Conserta suas construções e sobe as de metal até o nível 3, gastando material. Bate fraquinho.", Rarity.Common, new Vector2Int(1, 2), 80), ItemCategory.Tool, WeaponModels.Hammer(), weapon);

            weapon = NewMelee(WeaponClass.Melee, 40f, 2.4f, 1.3f, 0.06f);
            Melee(new ItemInfo("taco", "Taco de Beisebol", "Home run garantido na cabeça de qualquer gosma.", Rarity.Common, new Vector2Int(1, 3), 70), ItemCategory.Melee, WeaponModels.Bat(), weapon);
        }

        static WeaponDefinition Melee(ItemInfo info, ItemCategory category, MeshKit kit, WeaponDefinition weapon)
        {
            Mesh mesh = SaveMesh(kit, info.id);
            WeaponDefinition saved = AssetDatabase.Contains(weapon) ? weapon : SaveWeapon(weapon, info.id);
            ItemDefinition item = NewItem(info, category);
            item.mesh = mesh;
            item.weapon = saved;
            item.iconEuler = gunIconEuler;
            item.holdEuler = meleeHoldEuler;
            SaveItem(item);
            return saved;
        }

        static CombatLibrary BuildLibrary(Material particle, WeaponDefinition fists)
        {
            var library = ScriptableObject.CreateInstance<CombatLibrary>();
            library.name = CombatLibrary.resourcePath;
            library.muzzleFlashView = WeaponVfx.MuzzleFlashView(particle);
            library.muzzleFlashWorld = WeaponVfx.MuzzleFlashWorld(particle);
            library.shellEject = WeaponVfx.ShellEject(particle);
            library.impactDirt = WeaponVfx.Impact(particle, "ImpactDirt", Swatch.Dirt, Swatch.RockMid);
            library.impactWood = WeaponVfx.Impact(particle, "ImpactWood", Swatch.WoodLight, Swatch.BarkDark);
            library.impactMetal = WeaponVfx.ImpactMetal(particle);
            library.impactFlesh = WeaponVfx.ImpactFlesh(particle);
            library.impactGoo = WeaponVfx.ImpactGoo(particle);
            library.seedSprout = WeaponVfx.SeedSprout(particle);
            library.splash = WeaponVfx.Splash(particle);
            library.explosionSmall = BuildKit.Load<GameObject>(FireBuilder.smallBlastPath);
            library.explosionLarge = BuildKit.Load<GameObject>(FireBuilder.largeBlastPath);
            library.rocketPuff = WeaponVfx.RocketPuff();
            library.lifeSteal = WeaponVfx.LifeSteal(particle);
            library.sparks = WeaponVfx.Sparks(particle);
            GameObject tracer = WeaponVfx.Tracer(particle);
            library.tracer = tracer != null ? tracer.GetComponent<Tracer>() : null;
            library.scopeSprite = WeaponVfx.ScopeSprite(scopeSpritePath);
            library.fists = fists;
            return BuildKit.SaveAsset(library, libraryPath);
        }

        static void BuildExplosives(Material lit, Material particle, CombatLibrary library)
        {
            PhysicsMaterial bounce = GrenadeSurface();
            PhysicsMaterial sticky = StickySurface();

            Mesh mesh = SaveMesh(WeaponModels.Grenade(), "granada");
            WeaponDefinition weapon = NewThrowable(18f, 3f, new Vector3(5f, 90f, 120f));
            WeaponDefinition saved = SaveWeapon(weapon, "granada");
            GameObject prefab = WeaponVfx.Grenade(mesh, lit, bounce, saved, library);
            Throwable(new ItemInfo("granada", "Granada", "Puxe o pino e jogue. Explode em 3 segundos.", Rarity.Rare, new Vector2Int(1, 1), 220) { stack = 3, iconEuler = new Vector3(22f, -30f, 0f) }, mesh, saved, prefab);

            mesh = SaveMesh(WeaponModels.C4(), "c4");
            weapon = NewThrowable(9f, 8f, new Vector3(3.5f, 150f, 650f));
            saved = SaveWeapon(weapon, "c4");
            prefab = WeaponVfx.C4(mesh, lit, sticky, saved, library);
            Throwable(new ItemInfo("c4", "C4", "Gruda onde encostar e explode em 8 segundos. Ideal para invadir bases.", Rarity.Epic, new Vector2Int(2, 1), 900) { stack = 5, iconEuler = new Vector3(40f, -20f, 0f) }, mesh, saved, prefab);

            mesh = SaveMesh(WeaponModels.Molotov(), "molotov");
            weapon = NewThrowable(15f, 8f, new Vector3(3.5f, 0f, 0f));
            saved = SaveWeapon(weapon, "molotov");
            prefab = WeaponVfx.Molotov(mesh, lit, particle, sticky, saved, library);
            Throwable(new ItemInfo("molotov", "Coquetel Molotov", "Espalha fogo por 6 segundos e queima construções de madeira.", Rarity.Uncommon, new Vector2Int(1, 2), 120) { stack = 3, iconEuler = new Vector3(12f, -30f, 0f) }, mesh, saved, prefab);
        }

        static WeaponDefinition NewThrowable(float force, float fuse, Vector3 blast)
        {
            var weapon = ScriptableObject.CreateInstance<WeaponDefinition>();
            weapon.weaponClass = WeaponClass.Throwable;
            weapon.throwForce = force;
            weapon.fuseTime = fuse;
            weapon.explosionRadius = blast.x;
            weapon.explosionDamage = blast.y;
            weapon.explosionStructureDamage = blast.z;
            weapon.pvpScale = 1.5f;
            weapon.magazineSize = 0;
            weapon.fireSound = SfxId.Throw;
            return weapon;
        }

        static void Throwable(ItemInfo info, Mesh mesh, WeaponDefinition weapon, GameObject prefab)
        {
            ItemDefinition item = NewItem(info, ItemCategory.Explosive);
            item.mesh = mesh;
            item.weapon = weapon;
            item.spawnPrefab = prefab;
            item.useTime = 0.2f;
            SaveItem(item);
        }

        static void BuildMods(Material glow)
        {
            Mod("mod_balas_magneticas", "Balas Magnéticas", "Suas balas fazem curva até quem estiver por perto, mas batem com 33% menos força. Cada nível devolve parte do dano.", Rarity.Epic, glow, new ModEffect(StatId.MagneticStrength, 6f), new ModEffect(StatId.MagneticRange, 7f));
            Mod("mod_ricochete", "Ricochete", "Ao acertar um alvo, a bala quica para o próximo alvo por perto.", Rarity.Rare, glow, new ModEffect(StatId.Ricochet, 2f));
            Mod("mod_perfurante", "Perfurante", "As balas atravessam até 2 alvos.", Rarity.Rare, glow, new ModEffect(StatId.Pierce, 2f));
            Mod("mod_bala_explosiva", "Bala Explosiva", "As balas explodem no impacto. Cuidado com a parede na sua cara.", Rarity.Epic, glow, new ModEffect(StatId.ExplosionRadius, 2f), new ModEffect(StatId.ExplosionDamagePercent, 35f));
            Mod("mod_chumbo_grosso", "Chumbo Grosso", "Cada disparo solta 2 projéteis extras em leque. O dano em construções continua o mesmo.", Rarity.Rare, glow, new ModEffect(StatId.ExtraPellets, 2f));
            Mod("mod_bumerangue", "Balas Bumerangue", "Depois do alcance máximo, a bala volta.", Rarity.Epic, glow, new ModEffect(StatId.Boomerang, 1f));
            Mod("mod_bala_semente", "Bala-Semente", "Tiros no chão plantam arbustos de frutinhas.", Rarity.Uncommon, glow, new ModEffect(StatId.SeedBulletChance, 25f));
            Mod("mod_recuo_foguete", "Recuo-Foguete", "Atirar no ar te empurra pra trás. Voe!", Rarity.Rare, glow, new ModEffect(StatId.RecoilRocket, 6f));
            Mod("mod_bala_gosma", "Bala de Gosma", "Deixa os alvos lentos.", Rarity.Rare, glow, new ModEffect(StatId.GooSlowPercent, 40f));
            Mod("mod_bala_eletrica", "Bala Elétrica", "Dá choque, deixa o alvo 25% mais lento por meio segundo e salta para até 3 inimigos por perto, perdendo 20% do dano a cada salto.", Rarity.Epic, glow, new ModEffect(StatId.ElectricBullets, 3f));
            Mod("mod_bala_fogo", "Bala Incendiária", "Põe fogo em quem for atingido: 5 de dano por segundo durante 4 segundos. Também queima construções de madeira. Água apaga.", Rarity.Rare, glow, new ModEffect(StatId.FireBullets, 5f));
            Mod("mod_bala_saltitante", "Bala Saltitante", "As balas quicam em paredes e no chão até 2 vezes.", Rarity.Uncommon, glow, new ModEffect(StatId.BouncyBullets, 2f));
            Mod("mod_tiro_duplo", "Tiro Duplo", "A cada 3 disparos, sai um tiro duplo de graça.", Rarity.Epic, glow, new ModEffect(StatId.DoubleShotEvery, 3f));
            Mod("mod_pente_sortudo", "Pente Sortudo", "25% de chance de não gastar munição no disparo.", Rarity.Rare, glow, new ModEffect(StatId.FreeAmmoChance, 25f));
            Mod("mod_vampiro", "Vampiro", "Cada acerto recupera 2 de vida.", Rarity.Rare, glow, new ModEffect(StatId.LifeOnHit, 2f));
            Mod("mod_gatilho_leve", "Gatilho Leve", "+15% de cadência de tiro.", Rarity.Uncommon, glow, new ModEffect(StatId.FireRatePercent, 15f));
            Mod("mod_calibre", "Calibre", "+15% de dano em todas as armas.", Rarity.Uncommon, glow, new ModEffect(StatId.DamagePercent, 15f));
            Mod("mod_mira_firme", "Mira Firme", "-25% de recuo e -20% de dispersão.", Rarity.Uncommon, glow, new ModEffect(StatId.RecoilReductionPercent, 25f), new ModEffect(StatId.SpreadReductionPercent, 20f));
            Mod("mod_botas_mola", "Botas de Mola", "Pulos 60% mais altos e nada de dano de queda.", Rarity.Uncommon, glow, new ModEffect(StatId.JumpHeightPercent, 60f), new ModEffect(StatId.NoFallDamage, 1f));
            Mod("mod_pulo_duplo", "Pulo Duplo", "Permite pular mais uma vez no ar.", Rarity.Epic, glow, new ModEffect(StatId.ExtraJumps, 1f));
            Mod("mod_pes_ligeiros", "Pés Ligeiros", "+12% de velocidade de movimento.", Rarity.Uncommon, glow, new ModEffect(StatId.MoveSpeedPercent, 12f));
            Mod("mod_estomago", "Estômago de Avestruz", "Fome e sede caem 40% mais devagar.", Rarity.Uncommon, glow, new ModEffect(StatId.HungerReductionPercent, 40f), new ModEffect(StatId.ThirstReductionPercent, 40f));
            Mod("mod_sorte", "Pé de Coelho", "+60% de moedas e +30% de sorte no saque.", Rarity.Rare, glow, new ModEffect(StatId.CoinLuckPercent, 60f), new ModEffect(StatId.LootLuckPercent, 30f));
            Mod("mod_lenhador", "Lenhador", "+75% de recursos ao coletar.", Rarity.Common, glow, new ModEffect(StatId.GatherPercent, 75f));
            Mod("mod_espinhos", "Pele de Cacto", "Devolve 30% do dano corpo a corpo recebido para quem te bateu.", Rarity.Rare, glow, new ModEffect(StatId.ThornsPercent, 30f));
            Mod("mod_coracao", "Coração Extra", "+30 de vida máxima.", Rarity.Rare, glow, new ModEffect(StatId.MaxHealth, 30f));
        }

        static void Mod(string id, string displayName, string description, Rarity rarity, Material glow, params ModEffect[] effects)
        {
            Mesh mesh = BuildKit.SaveMesh(WeaponModels.ModChip(rarity, id), meshFolder + "/Mods/" + id + ".asset");
            ItemDefinition item = NewItem(new ItemInfo(id, displayName, description, rarity, Vector2Int.one, ModPrice(rarity)), ItemCategory.Mod);
            item.mesh = mesh;
            item.material = glow;
            item.effects = effects;
            item.iconEuler = modIconEuler;
            SaveItem(item);
        }

        static int ModPrice(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.Uncommon: return 150;
                case Rarity.Rare: return 350;
                case Rarity.Epic: return 800;
                case Rarity.Legendary: return 1600;
                default: return 60;
            }
        }

        static void BuildViewModelRig(Material lit)
        {
            Mesh rightArm = BuildKit.SaveMesh(CharacterArms.Arm(1f, "ArmsRight"), meshFolder + "/ArmsRight.asset");
            Mesh rightSleeve = BuildKit.SaveMesh(CharacterArms.Cuff(1f, "SleeveRight"), meshFolder + "/SleeveRight.asset");
            Mesh leftArm = BuildKit.SaveMesh(CharacterArms.Arm(-1f, "ArmsLeft"), meshFolder + "/ArmsLeft.asset");
            Mesh leftSleeve = BuildKit.SaveMesh(CharacterArms.Cuff(-1f, "SleeveLeft"), meshFolder + "/SleeveLeft.asset");
            WeaponVfx.ViewModelRig(lit, rightArm, rightSleeve, leftArm, leftSleeve);
        }
    }
}
