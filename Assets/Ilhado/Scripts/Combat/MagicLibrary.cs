using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public struct MagicSet
    {
        public MagicKind kind;
        public MagicGear handView;
        public MagicGear handWorld;
        public MagicGear palmView;
        public MagicGear palmWorld;
    }

    [NoAutoStaticsCleanup]
    public class MagicLibrary : ScriptableObject
    {
        public const string resourcePath = "Magia";

        static MagicLibrary cached;
        static bool searched;

        public MagicSet[] sets = new MagicSet[0];
        public PlasmaBolt lumeTap;
        public PlasmaBolt lumeHeld;
        public PlasmaBolt orb;
        public PlasmaBolt quarrel;
        public PlasmaBolt shard;
        public GameObject lumeHit;
        public GameObject lumeBurst;
        public GameObject lumeFlashView;
        public GameObject lumeFlashWorld;
        public GameObject quarrelHit;
        public GameObject quarrelBurst;
        public GameObject quarrelFlashView;
        public GameObject quarrelFlashWorld;
        public GameObject shardHit;
        public GameObject shardBounce;
        public GameObject shardFlashView;
        public GameObject shardFlashWorld;
        public StuckBolt stuckQuarrel;
        public MagicMeteor meteor;
        public MagicPit pit;
        public MagicSigil aim;
        public Light halo;

        public static MagicLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<MagicLibrary>(resourcePath);
                }
                return cached;
            }
        }

        public bool TrySet(MagicKind kind, out MagicSet set)
        {
            for (int i = 0; i < sets.Length; i++)
            {
                if (sets[i].kind != kind) continue;
                set = sets[i];
                return true;
            }
            set = default;
            return false;
        }

        public PlasmaBolt BoltOf(MagicKind kind, bool held)
        {
            switch (kind)
            {
                case MagicKind.Lume: return held ? lumeHeld : lumeTap;
                case MagicKind.Void: return orb;
                case MagicKind.Quarrel: return quarrel;
                case MagicKind.Shard: return shard;
                default: return null;
            }
        }

        public GameObject FlashOf(MagicKind kind, bool view)
        {
            switch (kind)
            {
                case MagicKind.Lume: return view ? lumeFlashView : lumeFlashWorld;
                case MagicKind.Quarrel: return view ? quarrelFlashView : quarrelFlashWorld;
                case MagicKind.Shard: return view ? shardFlashView : shardFlashWorld;
                default: return null;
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
