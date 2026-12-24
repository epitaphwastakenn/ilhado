using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class MoleLibrary : ScriptableObject
    {
        public const string resourcePath = "MoleFx";

        static MoleLibrary cached;
        static bool searched;

        [Header("Peças")]
        public MoleRig machine;
        public MoleBreach breach;
        public MoleBlast blast;
        public MoleMarker marker;
        public GameObject[] rubble = new GameObject[0];
        public GameObject[] scrap = new GameObject[0];
        public GameObject dustLight;
        public GameObject dustHeavy;
        public GameObject crush;
        public GameObject rut;
        public GameObject scorch;
        public GameObject mouthJet;

        [Header("Sons")]
        public AudioClip rumble;
        public AudioClip bore;
        public AudioClip engine;
        public AudioClip crushLoop;
        public AudioClip alarm;
        public AudioClip breachBoom;
        public AudioClip overload;
        public AudioClip detonate;
        public AudioClip detonateFar;
        public AudioClip shutdown;
        public AudioClip[] crumble = new AudioClip[0];
        public AudioClip[] clang = new AudioClip[0];
        public AudioClip[] crack = new AudioClip[0];
        public AudioClip[] claw = new AudioClip[0];
        public AudioClip[] stress = new AudioClip[0];
        public AudioClip[] steam = new AudioClip[0];
        public AudioClip[] debris = new AudioClip[0];

        public static MoleLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<MoleLibrary>(resourcePath);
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
