using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class WaterRules
    {
        public const float bulletReach = 5f;
        public const float bulletKeep = 0.55f;
        public const float bulletSlow = 0.35f;
        const float noticeGap = 2.5f;

        static float nextNotice;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            nextNotice = 0f;
        }

        public static bool BlocksShot(PlayerAgent player)
        {
            PlayerMotor motor = player != null ? player.motor : null;
            return motor != null && (motor.isDiving || motor.eyeDepth > 0.05f && Covered(player));
        }

        public static bool Covered(PlayerAgent player) => player.motor.isSwimming || Deep(player.transform.position, 0.3f);

        public static void NotifyBlocked()
        {
            if (Time.time < nextNotice) return;
            nextNotice = Time.time + noticeGap;
            GameEvents.Notify("Armas de fogo não disparam debaixo d'água", UiTheme.bad);
        }

        public static bool Deep(Vector3 position, float column)
        {
            TerrainGenerator terrain = Game.terrain;
            if (AirPockets.IsDry(position)) return false;
            return terrain != null && terrain.isGenerated && terrain.GetHeight(position.x, position.z) < terrain.WaterLevelAt(position.x, position.z) - column;
        }

        public static bool Floats(ItemDefinition item)
        {
            if (item == null) return true;
            switch (item.category)
            {
                case ItemCategory.Weapon:
                case ItemCategory.Ammo:
                case ItemCategory.Tool:
                case ItemCategory.Explosive:
                case ItemCategory.Currency:
                case ItemCategory.Relic:
                case ItemCategory.Attachment:
                case ItemCategory.Mod: return false;
                case ItemCategory.Melee: return item.id == "taco";
                case ItemCategory.Material: return item.id == "madeira" || item.id == "corda" || item.id == "pano";
                case ItemCategory.Food: return item.id != "enlatado" && item.id != "ensopado" && item.id != "chocolate";
                case ItemCategory.Drink: return item.id != "refrigerante";
                case ItemCategory.Clothing: return item.id == "colete_salva_vidas" || item.clothingSlot != ClothingSlot.Vest && item.armor < 10f;
                case ItemCategory.Placeable: return item.id == null || item.id.IndexOf("metal", System.StringComparison.Ordinal) < 0 && item.id.IndexOf("cofre", System.StringComparison.Ordinal) < 0;
                default: return true;
            }
        }

        public static Vector3 Rest(ItemDefinition item, Vector3 position)
        {
            if (!Deep(position, 0.35f) || position.y > Game.terrain.seaLevel || Floats(item)) return position;
            float floor = Game.terrain.GetHeight(position.x, position.z);
            if (Physics.Raycast(position + Vector3.up * 0.1f, Vector3.down, out RaycastHit hit, 30f, Layers.groundMask, QueryTriggerInteraction.Ignore)) floor = Mathf.Max(floor, hit.point.y);
            position.y = floor;
            return position;
        }
    }
}
