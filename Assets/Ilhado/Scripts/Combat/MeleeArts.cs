using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum MeleeShape : byte
    {
        Slash,
        Thrust,
        Spin,
        Plunge
    }

    public sealed partial class MeleeMove
    {
        public string title;
        public MeleeShape shape;
        public float length = 0.5f;
        public float wind = 0.26f;
        public float contact = 0.42f;
        public float follow = 0.6f;
        public float next = 0.66f;
        public int hits = 1;
        public float gap;
        public float damage = 1f;
        public float range = 2.4f;
        public float arc = 110f;
        public float radius;
        public float push = 2.5f;
        public float daze = 0.25f;
        public float lunge = 2.5f;
        public float stop = 0.06f;
        public float cost;
        public int targets = 6;
        public float travel = 180f;
        public float from = -74f;
        public float to = 68f;
        public float cone = 30f;
        public float reach = 0.16f;
        public Vector3 center = new Vector3(0.03f, -0.13f, 0.46f);
        public float turn = 34f;
        public float pitch = 1f;
        public float lift = 7f;
        public int stacks = 1;
        public bool heavy;
        public bool trail;
        public bool ring;

        public float ContactAt(int hit) => contact + gap * hit;

        public MeleeMove Settle()
        {
            if (shape != MeleeShape.Spin) return this;
            float total = to - from + 360f * (hits - 1);
            contact = wind + -from / total * (follow - wind);
            gap = 360f / total * (follow - wind);
            return this;
        }
    }

    public sealed partial class MeleeArt
    {
        public const int heavyIndex = 10;
        public const int sprintIndex = 11;
        public const int airIndex = 12;
        public const int lowIndex = 13;

        public string name;
        public MeleeMove[] combo;
        public MeleeMove heavy;
        public MeleeMove sprint;
        public MeleeMove air;
        public MeleeMove low = new MeleeMove { title = "Estocada curta", shape = MeleeShape.Thrust, length = 0.6f, wind = 0.3f, contact = 0.44f, follow = 0.55f, next = 0.72f, damage = 0.85f, arc = 30f, lunge = 0f, targets = 1 };
        public float chargeTime = 0.65f;
        public float support;
        public float slide;
        public float viewSupport = float.NaN;
        public float viewSlide;
        public float carry = 50f;
        public MeleeMoves.Frame rest;
        public MeleeMoves.Frame run;
        public MeleeMoves.Frame guard;
        public float bladeFrom = 0.2f;
        public float bladeTo = 0.9f;
        public float block = 0.7f;
        public float parry = 0.24f;
        public float guardPace = 0.62f;
        public bool deflects;
        public bool blunt;
        public bool venom;
        public bool wave;
        public int glow = -1;
        public Color hot = new Color(0.95f, 0.98f, 1f, 0.5f);
        public Color cold = new Color(0.62f, 0.75f, 0.95f, 0f);
        public float trailLife = 0.13f;
        public SfxId swing = SfxId.SwordSwing;
        public SfxId heavySwing = SfxId.SwordHeavy;
        public SfxId hit = SfxId.SwordHit;
        public float voice = 1f;
        public string hint;

        public MeleeMove Move(int index)
        {
            switch (index)
            {
                case heavyIndex: return heavy;
                case sprintIndex: return sprint;
                case airIndex: return air;
                case lowIndex: return low;
                default: return index >= 0 && index < combo.Length ? combo[index] : null;
            }
        }
    }

    [NoAutoStaticsCleanup]
    public static partial class MeleeArts
    {
        static Dictionary<string, MeleeArt> arts;

        public static MeleeArt Of(ItemDefinition item) => item == null ? null : Of(item.id);

        public static MeleeArt Of(string id)
        {
            if (arts == null) arts = Compose();
            return id != null && arts.TryGetValue(id, out MeleeArt art) ? art : null;
        }

        public static bool Rewards(StatId stat)
        {
            switch (stat)
            {
                case StatId.DamagePercent:
                case StatId.FireRatePercent:
                case StatId.HeadshotDamagePercent:
                case StatId.Pierce:
                case StatId.ExplosionRadius:
                case StatId.GooSlowPercent:
                case StatId.DoubleShotEvery:
                case StatId.PoisonDps:
                case StatId.FrostSlowPercent:
                case StatId.ChainLightning:
                case StatId.EchoShot:
                case StatId.LifeOnHit:
                case StatId.LifeOnKill:
                case StatId.GeodeBurst:
                case StatId.ElectricBullets:
                case StatId.GhostCannon:
                case StatId.JellyFloat:
                case StatId.BellToll:
                case StatId.FireBullets: return true;
                default: return false;
            }
        }

        public static float Speed(PlayerStats stats) => stats == null ? 1f : Mathf.Clamp(stats.Multiplier(StatId.FireRatePercent), 0.6f, 1.6f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            arts = null;
        }
    }
}
