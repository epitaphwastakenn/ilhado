using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class SupplyFlare
    {
        const float checkStep = 0.25f;

        static string text;
        static string blocked;
        static int frame = -10;
        static float nextCheck;

        public static string prompt => frame >= Time.frameCount - 1 ? text : null;

        public static bool Holds(ItemDefinition item) => item != null && item.id == SupplyDropSystem.itemId;

        public static bool Aim(PlayerAgent player)
        {
            SupplyDropSystem system = SupplyDropSystem.instance;
            if (system == null) return false;
            if (Time.time >= nextCheck || Time.time < nextCheck - checkStep)
            {
                nextCheck = Time.time + checkStep;
                blocked = system.isBusy ? "Já tem uma carga a caminho. Espere ela cair" : SupplySpots.Refuse(player.transform.position, out _);
                text = blocked ?? "[Clique] Acender e chamar uma carga para cá";
            }
            frame = Time.frameCount;
            if (!GameInput.firePressed) return false;
            if (blocked != null)
            {
                Sfx.Play(SfxId.UiError, 0.6f);
                return false;
            }
            system.RequestCall();
            nextCheck = 0f;
            return true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            text = null;
            blocked = null;
            frame = -10;
            nextCheck = 0f;
        }
    }
}
