using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class ArsenalTools
    {
        static readonly string[] ids = { "railgun", "lanca_chamas", "minigun", "bazuca_quadrupla", "cajado_julgamento", "celula_trilho", "combustivel", "foguete" };

        public static void Arm()
        {
            FireMaterials.Run();
            WeaponBuilder.Run();
            ItemDatabaseBuilder.Run();
            Texture2D palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetPaths.paletteTexture);
            var index = LootBuilder.IndexItems();
            foreach (string id in ids)
            {
                ItemDefinition item = index[id];
                item.icon = IconBuilder.RenderIcon(item.mesh, item.material, item.iconEuler, new Vector2Int(item.width, item.height), AssetPaths.icons + "/" + id + ".png", palette);
                EditorUtility.SetDirty(item);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[Build] Arsenal pronto");
        }

        public static void Quick()
        {
            Arm();
            BuildTools.BuildWindows();
        }
    }
}
