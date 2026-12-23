using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct GearSet
    {
        public WeaponDefinition weapon;
        public HeavyGear view;
        public HeavyGear world;
    }

    [NoAutoStaticsCleanup]
    public class ArsenalLibrary : ScriptableObject
    {
        public const string resourcePath = "Arsenal";

        static ArsenalLibrary cached;
        static bool searched;

        public GearSet[] gears = new GearSet[0];
        public JudgementBeam beam;
        public GameObject beamBody;
        public GameObject beamBrand;
        public GameObject beamSteam;
        public GameObject beamDeath;
        public FlameStream stream;
        public RailTrail railTrail;
        public GameObject railHit;
        public GameObject railPierce;
        public GameObject railFlashView;
        public GameObject railFlashWorld;
        public PlasmaBolt rocket;
        public GameObject rocketFlashView;
        public GameObject rocketFlashWorld;
        public GameObject backblast;

        public static ArsenalLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<ArsenalLibrary>(resourcePath);
                }
                return cached;
            }
        }

        public HeavyGear GearOf(WeaponDefinition weapon, bool view)
        {
            for (int i = 0; i < gears.Length; i++)
            {
                if (gears[i].weapon == weapon.original) return view ? gears[i].view : gears[i].world;
            }
            return null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
        }
    }
}
