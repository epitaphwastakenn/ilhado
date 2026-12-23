using System;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class WeaponChecks
    {
        const int minimumPerOrigin = 5;
        const float health = 100f;

        static readonly string[] civilian = { "revolver", "pistola_22", "carabina_22", "pistola_45", "escopeta_simples" };
        static readonly string[] hunter = { "escopeta_dupla", "rifle_caca", "rifle_alavanca", "carabina_sks", "besta" };
        static readonly string[] police = { "pistola", "smg", "escopeta_pump", "carabina_9mm", "rifle_patrulha", "awp" };
        static readonly string[] military = { "fuzil_ak", "fuzil_m4", "fuzil_dmr", "metralhadora", "sniper_50", "smg_militar" };

        [MenuItem("Ilhado/Verificar armas")]
        public static void Run()
        {
            var table = new StringBuilder("[Weapons] id | origem | dano | PvP corpo | acertos | cabeça | TTK s");
            Origin(WeaponOrigin.Civilian, civilian, table);
            Origin(WeaponOrigin.Hunter, hunter, table);
            Origin(WeaponOrigin.Police, police, table);
            Origin(WeaponOrigin.Military, military, table);
            Debug.Log(table.ToString());
        }

        static void Origin(WeaponOrigin origin, string[] ids, StringBuilder table)
        {
            Require(ids.Length >= minimumPerOrigin, origin + " tem poucas armas");
            foreach (string id in ids)
            {
                var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetPaths.itemsFolder + "/" + ItemCategory.Weapon + "/" + id + ".asset");
                Require(item != null && item.weapon != null && item.weapon.isGun, id + " sem arma");
                WeaponDefinition weapon = item.weapon;
                Require(weapon.origin == origin, id + " com origem errada");
                Require(weapon.ammoItem != null && weapon.viewMesh != null && weapon.recoilPattern.Length > 0, id + " incompleta");
                Require(InventoryModel.IsSecondaryItem(item) == (weapon.weaponClass == WeaponClass.Pistol || weapon.weaponClass == WeaponClass.Smg), id + " no espaço errado");
                float body = PvpDamage.BodyDamage(weapon);
                int hits = Mathf.CeilToInt(health / body);
                int heads = Mathf.CeilToInt(health / (body * weapon.headshotMultiplier));
                float time = (hits - 1) / weapon.fireRate + (hits - 1) / weapon.magazineSize * weapon.reloadTime;
                table.Append($"\n[Weapons] {id} | {origin} | {weapon.damage * weapon.pellets:0} | {body:0.0} | {hits} | {heads} | {time:0.00}");
            }
        }

        static void Require(bool ok, string label)
        {
            if (!ok) throw new InvalidOperationException("[Weapons] " + label);
        }
    }
}
