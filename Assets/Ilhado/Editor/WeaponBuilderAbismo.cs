using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class WeaponBuilder
    {
        static readonly Matrix4x4 shieldBehind = Matrix4x4.TRS(new Vector3(-0.036f, 0.31f, 0f), Quaternion.Euler(0f, 90f, 0f), Vector3.one);

        static void BuildAbismoBlades()
        {
            Material shine = ArsenalVfx.AbismoBladeMaterial();
            AbismoBlade(new ItemInfo("montante_geodo", "Montante de Geodo", "Uma lasca de pedra mais alta que muita gente, rachada ao meio e com o miolo aceso. Cada golpe que acerta acende mais um pouco. Segure o ataque para soltar tudo numa fenda de cristais que corre pelo chão.", Rarity.Legendary, new Vector2Int(2, 5), 4800), NewMelee(WeaponClass.Melee, 96f, 3.3f, 1.7f, 0.05f), 0.66f, shine);
            AbismoBlade(new ItemInfo("lamina_juramento", "Lâmina do Juramento", "Duas metades que não combinam, presas por um fio de luz, e um escudo pequeno no outro braço. A guarda segura pancada e bala. Aparou na hora certa, o clarão deixa todo mundo na sua frente sem enxergar.", Rarity.Epic, new Vector2Int(2, 4), 2500), NewMelee(WeaponClass.Melee, 60f, 2.7f, 2.6f, 0.05f), 0.95f, shine);
            AbismoBlade(new ItemInfo("sabre_sineiro", "Sabre Sineiro", "Leve, curvo e com um sino no lugar da guarda. O combo toca três notas, e a última sai em anel e deixa quem estiver em volta tonto. Péssimo para chegar sem avisar.", Rarity.Epic, new Vector2Int(1, 4), 2300), NewMelee(WeaponClass.Melee, 58f, 2.7f, 3.6f, 0.05f), 0.88f, shine);
            AbismoBlade(new ItemInfo("foice_lume", "Foice de Lume", "Era com isto que se colhia o lume na beira do lago. Os arcos são enormes e puxam para perto quem estiver na ponta. Cada inimigo ceifado devolve um pouco de vida, e a lanterna nunca apaga.", Rarity.Legendary, new Vector2Int(2, 5), 4800), NewMelee(WeaponClass.Melee, 94f, 3.7f, 1.8f, 0.05f), 0.68f, shine);
        }

        static void AbismoBlade(ItemInfo info, WeaponDefinition weapon, float pvp, Material shine)
        {
            BlenderModel model = BlenderModel.Load("MELEE/" + info.id);
            var whole = new MeshKit();
            var hilt = new MeshKit();
            foreach (BlenderPart part in model.parts)
            {
                if (part.name.StartsWith("Broto")) continue;
                whole.matrix = part.name.StartsWith("Escudo") ? shieldBehind : Matrix4x4.identity;
                part.AddTo(whole, part.pivot);
                if (part.name == "Corpo" || part.name == "Pedra") part.AddTo(hilt, part.pivot);
            }
            whole.matrix = Matrix4x4.identity;
            weapon.pvpScale = pvp;
            weapon.gatherWood = 0.4f;
            weapon.viewMesh = SaveMesh(hilt, info.id + "_cabo");
            Melee(info, ItemCategory.Melee, whole, weapon);
            var item = AssetDatabase.LoadAssetAtPath<ItemDefinition>(AssetPaths.itemsFolder + "/" + ItemCategory.Melee + "/" + info.id + ".asset");
            item.material = shine;
            EditorUtility.SetDirty(item);
        }
    }
}
