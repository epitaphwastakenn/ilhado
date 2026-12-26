using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class WeaponBuilder
    {
        static void BuildBlades()
        {
            Material shine = ArsenalVfx.BladeMaterial();
            Blade(new ItemInfo("pe_de_cabra", "Pé de Cabra", "Aço pintado, gancho numa ponta e cunha na outra. Abre porta emperrada, caixote e cabeça de gosma, com a mesma cara de paisagem.", Rarity.Common, new Vector2Int(1, 3), 130), NewMelee(WeaponClass.Melee, 42f, 2.4f, 2.4f, 0.05f), 1.1f, shine);
            Blade(new ItemInfo("espada_curta", "Espada Curta", "Lâmina larga de legionário. Quatro golpes ligeiros, um giro no fim e a melhor janela para aparar.", Rarity.Uncommon, new Vector2Int(1, 3), 260), NewMelee(WeaponClass.Melee, 38f, 2.3f, 3.3f, 0.05f), 1.1f, shine);
            Blade(new ItemInfo("espada_longa", "Espada Longa", "Duas mãos, três cortes limpos. Segure o golpe para um corte cheio que derruba qualquer um.", Rarity.Uncommon, new Vector2Int(1, 4), 420), NewMelee(WeaponClass.Melee, 58f, 2.7f, 2.5f, 0.05f), 1.05f, shine);
            Blade(new ItemInfo("montante", "Montante", "Mais alto que muita gente. Lento, mas varre tudo em volta. Segure para virar um redemoinho.", Rarity.Rare, new Vector2Int(2, 5), 900), NewMelee(WeaponClass.Melee, 88f, 3.2f, 1.7f, 0.05f), 0.72f, shine);
            Blade(new ItemInfo("alabarda", "Alabarda", "Ponta, machado e gancho num cabo só. Fura de longe e ceifa quem chega perto.", Rarity.Rare, new Vector2Int(2, 5), 860), NewMelee(WeaponClass.Melee, 66f, 3.8f, 2.1f, 0.05f), 0.9f, shine);
            Blade(new ItemInfo("martelo_guerra", "Martelo de Guerra", "Resolve discussões. Atordoa, joga longe e, bem carregado, racha o chão em volta.", Rarity.Rare, new Vector2Int(2, 4), 880), NewMelee(WeaponClass.Melee, 92f, 2.8f, 1.6f, 0.05f), 0.78f, shine);
            Blade(new ItemInfo("lamina_azul", "Lâmina de Luz Azul", "Um cabo de metal e um metro de luz sólida. Na guarda, devolve as balas para onde você olha.", Rarity.Epic, new Vector2Int(1, 4), 1900), NewMelee(WeaponClass.Melee, 62f, 2.8f, 3.3f, 0.05f), 0.88f, shine);
            Blade(new ItemInfo("lamina_verde", "Lâmina de Luz Verde", "Zumbe baixinho, corta qualquer coisa. Na guarda, devolve as balas para onde você olha.", Rarity.Epic, new Vector2Int(1, 4), 1900), NewMelee(WeaponClass.Melee, 62f, 2.8f, 3.3f, 0.05f), 0.88f, shine);
            Blade(new ItemInfo("lamina_vermelha", "Lâmina de Luz Vermelha", "Ninguém confia em quem usa a vermelha. Na guarda, devolve as balas para onde você olha.", Rarity.Epic, new Vector2Int(1, 4), 1900), NewMelee(WeaponClass.Melee, 62f, 2.8f, 3.3f, 0.05f), 0.88f, shine);
            Blade(new ItemInfo("presa_venenosa", "Presa Venenosa", "O dente de uma cobra que ninguém quer conhecer. O veneno acumula até o alvo estourar. Segure para dar o bote.", Rarity.Epic, new Vector2Int(1, 4), 2000), NewMelee(WeaponClass.Melee, 44f, 2.4f, 4f, 0.05f), 0.9f, shine);
            Blade(new ItemInfo("espada_do_heroi", "Espada do Herói", "Asas azuis, fio de luz e uma lenda por trás. Com a vida cheia, cada golpe solta uma meia-lua de luz.", Rarity.Legendary, new Vector2Int(2, 4), 5200), NewMelee(WeaponClass.Melee, 84f, 2.9f, 2.9f, 0.05f), 0.62f, shine);
        }

        static void Blade(ItemInfo info, WeaponDefinition weapon, float pvp, Material shine)
        {
            BlenderModel model = BlenderModel.Load("MELEE/" + info.id);
            var whole = new MeshKit();
            model.AddTo(whole);
            weapon.pvpScale = pvp;
            weapon.gatherWood = 0.4f;
            if (model.Has("Fio"))
            {
                var hilt = new MeshKit();
                model.Part("Corpo").AddTo(hilt, model.Part("Corpo").pivot);
                weapon.viewMesh = SaveMesh(hilt, info.id + "_cabo");
            }
            Melee(info, ItemCategory.Melee, whole, weapon);
            var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetPaths.itemsFolder + "/" + ItemCategory.Melee + "/" + info.id + ".asset");
            item.material = shine;
            EditorUtility.SetDirty(item);
        }
    }
}
