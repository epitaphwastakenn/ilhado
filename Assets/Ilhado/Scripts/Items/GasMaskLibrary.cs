using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class GasMaskLibrary : ScriptableObject
    {
        public const string resourcePath = "Mascara";

        static GasMaskLibrary cached;
        static bool searched;

        public Material visor;
        public GameObject burst;

        public static GasMaskLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<GasMaskLibrary>(resourcePath);
                }
                return cached;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
        }

        public static void Shatter(PlayerAgent player)
        {
            if (player == null) return;
            bool firstPerson = player.IsOwner && player.cameraRig != null && player.cameraRig.isActive && !player.cameraRig.isThirdPerson;
            CharacterModel model = player.avatar != null ? player.avatar.model : null;
            if (player.IsOwner) Sfx.Play(SfxId.MaskBreak);
            else Sfx.PlayAt(SfxId.MaskBreak, player.eyePosition);
            if (player.IsOwner && Game.ui != null && Game.ui.hud != null && Game.ui.hud.hazard != null) Game.ui.hud.hazard.Shatter();
            GasMaskLibrary library = instance;
            if (firstPerson || model == null || library == null || library.burst == null || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            player.StartCoroutine(Fall(library.burst, player, model));
        }

        static IEnumerator Fall(GameObject burst, PlayerAgent player, CharacterModel model)
        {
            bool rushed = model.rushLook;
            model.rushLook = true;
            for (float until = Time.time + 0.7f; Time.time < until && (model.CurrentWear().mask == 1 || model.lookBusy);) yield return null;
            if (model == null) yield break;
            model.rushLook = rushed;
            Transform head = model.head;
            if (head != null) Pools.Spawn(burst, head.TransformPoint(0f, 0.15f, 0.24f), head.rotation);
            else Pools.Spawn(burst, player.eyePosition, player.transform.rotation);
        }
    }
}
