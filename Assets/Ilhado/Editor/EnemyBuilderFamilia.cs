using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        const float heavyScale = 1.2f;

        static void BuildFamilia()
        {
            BuildCapanga();
            BuildCapangaSerrada();
            BuildCapangaPesado();
            BuildCapangaAtirador();
        }

        static Enemy NewHenchman(string file, HenchmanRole role, string id, string label, float health, float speed)
        {
            Enemy enemy = NewHumanoid(file, Swatch.ClothBlack, Swatch.ClothBlack);
            Body(enemy, id, label, health, speed, 12f);
            enemy.lootTableId = string.Empty;
            enemy.corpseTime = 16f;
            enemy.tracerColor = new Color(1f, 0.78f, 0.42f, 1f);
            enemy.gameObject.AddComponent<EnemyBehaviourHenchman>().role = role;
            return enemy;
        }

        static void Spoils(Enemy enemy, int coinMin, int coinMax, params EnemyDrop[] more)
        {
            enemy.coinMin = coinMin;
            enemy.coinMax = coinMax;
            var drops = new List<EnemyDrop> { DropOf("bandagem", 1, 2, 0.22f) };
            drops.AddRange(more);
            enemy.drops = drops.ToArray();
        }

        static ItemDefinition Either(string wanted, string other) => items.ContainsKey(wanted) ? Item(wanted) : Item(other);

        static EnemyGun FamilyGun(
            ItemDefinition item,
            float damage,
            float spread,
            int burst,
            float interval,
            float range,
            float speed,
            float windup,
            float cooldown,
            int ammoMin,
            int ammoMax,
            float dropChance
        )
        {
            ItemDefinition ammo = item != null && item.weapon != null ? item.weapon.ammoItem : null;
            bool hand = item != null && item.weapon != null && item.weapon.weaponClass == WeaponClass.Pistol;
            return new EnemyGun
            {
                item = item,
                pellets = 1,
                damage = damage,
                spread = spread,
                burst = burst,
                burstInterval = interval,
                range = range,
                speed = speed,
                windup = windup,
                cooldown = cooldown,
                muzzleOffset = hand ? new Vector3(0.2f, 1.36f, 0.6f) : new Vector3(0.18f, 1.4f, 0.85f),
                ammoDrop = ammo != null ? DropOf(ammo.id, ammoMin, ammoMax, 0.75f) : new EnemyDrop { chance = 0f },
                gunDropChance = dropChance
            };
        }

        static void Outfit(Enemy enemy, string model, Swatch shirt, Swatch pants)
        {
            enemy.GetComponent<EnemyAnimator>().costumes = new[] { Suit(model, true, 0, Costume("camiseta", "traje_" + model + "_camisa", shirt), Costume("calca_social", "traje_" + model + "_calca", pants)) };
        }

        static void BuildCapanga()
        {
            Enemy enemy = NewHenchman("Capanga", HenchmanRole.Gunman, MafiaRules.henchmanId, "Capanga", 110f, 3.9f);
            enemy.aggroRange = 32f;
            Spoils(enemy, 9, 16, DropOf(MafiaRules.hatId, 1, 1, 0.03f), DropOf(MafiaRules.pantsId, 1, 1, 0.02f));
            EnemyGun pistol = FamilyGun(Item("pistola"), 12f, 2.3f, 2, 0.26f, 27f, 170f, 0.55f, 1.4f, 6, 14, 0.06f);
            EnemyGun revolver = FamilyGun(Either(MafiaRules.revolverId, "pistola"), 21f, 1.8f, 1, 0.3f, 29f, 190f, 0.7f, 1.6f, 4, 8, 0.02f);
            EnemyGun drum = FamilyGun(Either(MafiaRules.drumId, "smg"), 8f, 4.2f, 7, 0.09f, 23f, 170f, 0.7f, 1.9f, 14, 28, 0.035f);
            enemy.guns = Guns(pistol, pistol, revolver, drum, drum);
            Outfit(enemy, "capanga", Swatch.ClothBlack, Swatch.ClothBlack);
            Effects(enemy, HitVfx("CapangaAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("CapangaMorte", Swatch.ClothBlack, Swatch.Blood, 18, 0.2f, 5f), 0.9f));
            SaveEnemy(enemy, "Capanga");
        }

        static void BuildCapangaSerrada()
        {
            Enemy enemy = NewHenchman("CapangaSerrada", HenchmanRole.Rusher, MafiaRules.sawedManId, "Capanga da Serrada", 135f, 4.7f);
            enemy.aggroRange = 30f;
            Spoils(enemy, 10, 18, DropOf(MafiaRules.shirtId, 1, 1, 0.025f), DropOf(MafiaRules.knuckleId, 1, 1, 0.03f));
            EnemyGun sawed = FamilyGun(Either(MafiaRules.sawedId, "escopeta_pump"), 8f, 8.5f, 2, 0.32f, 10.5f, 140f, 0.65f, 2.1f, 3, 7, 0.05f);
            sawed.pellets = 6;
            sawed.aimSound = SfxId.BoltCycle;
            enemy.guns = Guns(sawed);
            Outfit(enemy, "capanga_serrada", Swatch.ClothWhite, Swatch.ClothBrown);
            Effects(enemy, HitVfx("CapangaSerradaAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("CapangaSerradaMorte", Swatch.ClothWhite, Swatch.Blood, 18, 0.2f, 5f), 0.9f));
            SaveEnemy(enemy, "CapangaSerrada");
        }

        static void BuildCapangaPesado()
        {
            Enemy enemy = NewHenchman("CapangaPesado", HenchmanRole.Heavy, MafiaRules.heavyId, "Capanga Pesado", 380f, 2.5f);
            enemy.aggroRange = 28f;
            enemy.knockbackScale = 0.2f;
            enemy.turnSharpness = 6f;
            enemy.radius = 0.42f;
            enemy.height = 1.8f * heavyScale;
            enemy.headCenter *= heavyScale;
            enemy.headRadius *= heavyScale;
            CharacterController frame = enemy.GetComponent<CharacterController>();
            frame.radius = 0.4f;
            frame.height = 1.95f;
            frame.center = new Vector3(0f, 0.975f, 0f);
            Spoils(enemy, 22, 36, DropOf(MafiaRules.coatId, 1, 1, 0.035f), DropOf("colete_tatico", 1, 1, 0.05f));
            EnemyGun drum = FamilyGun(Either(MafiaRules.drumId, "smg"), 8f, 5.4f, 14, 0.1f, 22f, 160f, 0.95f, 2.6f, 20, 40, 0.06f);
            drum.muzzleOffset *= heavyScale;
            enemy.guns = Guns(drum);
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            if (animator.visual != null) animator.visual.localScale *= heavyScale;
            animator.strideLength *= heavyScale;
            animator.voicePitch = 0.82f;
            Outfit(enemy, "capanga_pesado", Swatch.RootDark, Swatch.ClothBlack);
            Effects(enemy, HitVfx("CapangaPesadoAcerto", Swatch.Blood, Swatch.MetalLight), SaveVfx(DeathVfx("CapangaPesadoMorte", Swatch.RootDark, Swatch.Blood, 24, 0.24f, 5f), 0.9f));
            SaveEnemy(enemy, "CapangaPesado");
        }

        static void BuildCapangaAtirador()
        {
            Enemy enemy = NewHenchman("CapangaAtirador", HenchmanRole.Sniper, MafiaRules.sniperId, "Capanga Atirador", 85f, 3.4f);
            enemy.aggroRange = 52f;
            Spoils(enemy, 12, 20, DropOf(MafiaRules.pantsId, 1, 1, 0.025f));
            EnemyGun rifle = FamilyGun(Item("rifle_caca"), 30f, 0.7f, 1, 0.2f, 58f, 320f, 1.7f, 3.2f, 3, 6, 0.05f);
            rifle.aimSound = SfxId.BoltCycle;
            rifle.muzzleOffset = new Vector3(0.16f, 1.42f, 0.9f);
            enemy.guns = Guns(rifle);
            Outfit(enemy, "capanga_atirador", Swatch.CharFurDark, Swatch.SlateDark);
            GameObject glint = BuildKit.NewObject("BrilhoMira", enemy.transform, Layers.enemy);
            glint.transform.localPosition = new Vector3(0.16f, 1.52f, 0.62f);
            BuildKit.AddMesh(glint, SaveMesh(GlintKit(), "CapangaBrilhoMira"), glow, false);
            glint.SetActive(false);
            enemy.GetComponent<EnemyBehaviourHenchman>().glint = glint.transform;
            Effects(enemy, HitVfx("CapangaAtiradorAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("CapangaAtiradorMorte", Swatch.CharFurDark, Swatch.Blood, 18, 0.2f, 5f), 0.9f));
            SaveEnemy(enemy, "CapangaAtirador");
        }

        static MeshKit GlintKit()
        {
            var kit = new MeshKit();
            const int points = 8;
            for (int side = -1; side <= 1; side += 2)
            {
                var tip = new Vector3(0f, 0f, side * 0.014f);
                for (int i = 0; i < points * 2; i++)
                {
                    Vector3 a = Ray(i, points);
                    Vector3 b = Ray(i + 1, points);
                    if (side > 0) kit.Triangle(tip, b, a, Swatch.Flash);
                    else kit.Triangle(tip, a, b, Swatch.Flash);
                }
            }
            return kit;
        }

        static Vector3 Ray(int index, int points)
        {
            float angle = index * Mathf.PI / points;
            float reach = index % 2 == 1 ? 0.034f : index % 4 == 0 ? 0.2f : 0.09f;
            return new Vector3(Mathf.Cos(angle) * reach, Mathf.Sin(angle) * reach, 0f);
        }
    }
}
