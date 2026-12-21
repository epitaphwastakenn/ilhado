using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class SpecialShotLibrary : ScriptableObject
    {
        public const string resourcePath = "SpecialShots";

        static SpecialShotLibrary cached;
        static bool searched;

        public ElectricArc arc;
        public GameObject electricHit;
        public ShotTrail sparkTrail;
        public GameObject fireHit;
        public ShotTrail emberTrail;
        public PlasmaBolt[] plasma = new PlasmaBolt[0];
        public GameObject plasmaHit;
        public GameObject plasmaBurst;
        public GameObject[] plasmaFlashView = new GameObject[0];
        public GameObject[] plasmaFlashWorld = new GameObject[0];
        public ChargeGlow chargeView;
        public ChargeGlow chargeWorld;
        public GameObject ventView;
        public GameObject ventWorld;

        public static SpecialShotLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<SpecialShotLibrary>(resourcePath);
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
    }
}
