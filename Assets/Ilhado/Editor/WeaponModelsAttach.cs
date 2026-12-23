using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class WeaponModels
    {
        public static WeaponModel BackupIrons(string id)
        {
            switch (id)
            {
                case "rifle_caca": return Backup(98, -12, 744, 72, 58);
                case "awp": return Backup(121, -40, 206, 92, 92);
                case "fuzil_dmr": return Backup(114, -52, 458, 84, 80);
                case "sniper_50": return Backup(127, -30, 262, 97, 97);
                case "railgun": return Backup(136, -44, 164, 107, 107);
                default: return null;
            }
        }

        static WeaponModel Backup(float height, float rear, float front, float rearBase, float frontBase) => new Gun(0, 0, height).Irons(rear, front, rearBase, frontBase);
    }
}
