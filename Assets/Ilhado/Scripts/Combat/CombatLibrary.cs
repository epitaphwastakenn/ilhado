using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [CreateAssetMenu(menuName = "Ilhado/Combat Library")]
    public class CombatLibrary : ScriptableObject
    {
        public const string resourcePath = "CombatLibrary";

        static CombatLibrary cached;
        static bool searched;

        public GameObject muzzleFlashView;
        public GameObject muzzleFlashWorld;
        public GameObject shellEject;
        public GameObject impactDirt;
        public GameObject impactWood;
        public GameObject impactMetal;
        public GameObject impactFlesh;
        public GameObject impactGoo;
        public GameObject seedSprout;
        public GameObject splash;
        public GameObject explosionSmall;
        public GameObject explosionLarge;
        public GameObject rocketPuff;
        public GameObject lifeSteal;
        public GameObject sparks;
        public Tracer tracer;
        public Sprite scopeSprite;
        public WeaponDefinition fists;

        public static CombatLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<CombatLibrary>(resourcePath);
                }
                return cached;
            }
        }

        public static bool canRender => SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;

        public static CombatLibrary Resolve(CombatLibrary assigned) => assigned != null ? assigned : instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
        }
    }
}
