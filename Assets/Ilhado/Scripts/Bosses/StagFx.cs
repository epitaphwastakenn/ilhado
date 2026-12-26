using UnityEngine;

namespace Ilhado
{
    [CreateAssetMenu(menuName = "Ilhado/Stag Fx")]
    public class StagFx : ScriptableObject
    {
        public const string resourcePath = "StagFx";

        static StagFx cached;

        public StagGhost ghost;
        public StagCurtain curtain;
        public StagCrown crown;
        public StagRod rod;
        public ElectricArc bolt;
        public BorealSky sky;
        public GameObject print;
        public GameObject echoHit;
        public GameObject echoShot;
        public Material[] tunable = new Material[0];

        public static StagFx instance
        {
            get
            {
                if (cached == null) cached = Resources.Load<StagFx>(resourcePath);
                return cached;
            }
        }

        public static void Bolt(Vector3 from, Vector3 to, Color color, float scale, float seconds)
        {
            StagFx library = instance;
            if (library == null || library.bolt == null || !BossFx.canRender) return;
            ElectricArc arc = Pools.Spawn(library.bolt, from, Quaternion.identity);
            if (arc != null) arc.Strike(from, to, color, scale, seconds);
        }
    }
}
