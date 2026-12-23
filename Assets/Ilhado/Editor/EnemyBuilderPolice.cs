using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class EnemyBuilder
    {
        static void BuildPolicial()
        {
            Enemy enemy = NewHumanoid("Policial", Swatch.ClothBlue, Swatch.ClothNavy);
            Body(enemy, PolicePatrol.officerId, "Policial", 120f, 4.3f, 14f);
            enemy.isPolice = true;
            enemy.coinMin = 5;
            enemy.coinMax = 12;
            enemy.lootTableId = string.Empty;
            enemy.aggroRange = 34f;
            enemy.leashRange = 110f;
            enemy.tracerColor = new Color(1f, 0.86f, 0.5f, 1f);
            var drops = new List<EnemyDrop> { DropOf("bandagem", 1, 2, 0.35f), DropOf("bone", 1, 1, 0.2f), DropOf("colete_policia", 1, 1, 0.12f) };
            if (items.ContainsKey("awp")) drops.Add(DropOf("awp", 1, 1, 0.012f));
            enemy.drops = drops.ToArray();
            EnemyGun pistol = PoliceGun("pistola", 11f, 2.4f, 2, 0.24f, 27f, 170f, 0.55f, 1.35f, DropOf("municao_9mm", 8, 18, 1f));
            EnemyGun smg = PoliceGun("smg", 8f, 3.4f, 4, 0.1f, 22f, 170f, 0.6f, 1.6f, DropOf("municao_9mm", 12, 24, 1f));
            EnemyGun carbine = PoliceGun("carabina_9mm", 13f, 1.6f, 2, 0.3f, 32f, 200f, 0.65f, 1.5f, DropOf("municao_9mm", 10, 20, 1f));
            EnemyGun rifle = PoliceGun("rifle_patrulha", 16f, 1.4f, 2, 0.34f, 34f, 260f, 0.75f, 1.7f, DropOf("municao_556", 8, 16, 1f));
            EnemyGun shotgun = PoliceGun("escopeta_pump", 6.5f, 5.5f, 1, 0.2f, 15f, 150f, 0.7f, 1.7f, DropOf("cartucho_12", 4, 8, 1f));
            shotgun.pellets = 6;
            shotgun.aimSound = SfxId.BoltCycle;
            enemy.guns = Guns(pistol, pistol, pistol, pistol, pistol, smg, shotgun, carbine, carbine, rifle);
            EnemyAnimator animator = enemy.GetComponent<EnemyAnimator>();
            animator.outfit = Wardrobe(Costume("camiseta", "traje_policial_camisa", Swatch.ClothBlue), Costume("calca_cargo", "traje_policial_calca", Swatch.ClothNavy), Costume("colete_policia", "traje_policial_colete", Swatch.ClothNavy), Costume("bone", "traje_policial_bone", Swatch.ClothNavy));
            animator.optionalOutfit = Wardrobe(Costume("oculos_sol", "traje_policial_oculos", Swatch.ClothBlack));
            animator.optionalChance = 0.3f;
            Effects(enemy, HitVfx("PolicialAcerto", Swatch.Blood, Swatch.Red), SaveVfx(DeathVfx("PolicialMorte", Swatch.ClothBlue, Swatch.Blood, 18, 0.2f, 5f), 0.9f));
            AddSigns(enemy);
            SaveEnemy(enemy, "Policial");
        }

        static void AddSigns(Enemy enemy)
        {
            BlenderModel model = BlenderModel.Load("POLICIA/sinais");
            var sign = enemy.gameObject.AddComponent<EnemyPoliceSign>();
            sign.question = AddSign(enemy.transform, model, "Duvida");
            sign.alarm = AddSign(enemy.transform, model, "Alarme");
        }

        static Transform AddSign(Transform parent, BlenderModel model, string part)
        {
            GameObject holder = BuildKit.NewObject("Sinal" + part, parent, Layers.enemy);
            BuildKit.AddMesh(holder, BuildKit.SaveMesh(model.Part(part).ToMesh("Sinal" + part), meshFolder + "/Sinal" + part + ".asset"), glow, false);
            holder.SetActive(false);
            return holder.transform;
        }

        static EnemyGun PoliceGun(
            string itemId,
            float damage,
            float spread,
            int burst,
            float interval,
            float range,
            float speed,
            float windup,
            float cooldown,
            EnemyDrop ammo
        )
        {
            bool pistol = itemId == "pistola";
            return new EnemyGun
            {
                item = Item(itemId),
                pellets = 1,
                damage = damage,
                spread = spread,
                burst = burst,
                burstInterval = interval,
                range = range,
                speed = speed,
                windup = windup,
                cooldown = cooldown,
                muzzleOffset = pistol ? new Vector3(0.2f, 1.36f, 0.6f) : new Vector3(0.18f, 1.4f, 0.85f),
                ammoDrop = ammo,
                gunDropChance = 0.5f
            };
        }
    }
}
