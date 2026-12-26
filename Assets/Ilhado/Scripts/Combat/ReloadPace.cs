using UnityEngine;

namespace Ilhado
{
    public readonly struct ReloadPace
    {
        const int fullPalm = 4;

        public readonly float intro;
        public readonly float close;
        public readonly float calm;
        public readonly float fetch;
        public readonly float again;
        public readonly int palm;

        ReloadPace(float whole, int capacity, float intro, float close, float calm, float quickest, float share)
        {
            float fit = Mathf.Min(1f, whole * 0.55f / (intro + close));
            this.intro = intro * fit;
            this.close = close * fit;
            this.calm = calm * fit;
            float room = whole - this.intro - this.close;
            int rounds = Mathf.Max(1, capacity);
            int held = 1;
            while (held < Mathf.Min(fullPalm, rounds) && room / Loads(rounds, held, share) * First(held, share) < quickest * fit) held++;
            float each = room / Loads(rounds, held, share);
            palm = held;
            fetch = First(held, share) * each;
            again = share * each;
        }

        static float First(int palm, float share) => palm - (palm - 1) * share;

        static float Loads(int rounds, int palm, float share)
        {
            int rest = rounds % palm;
            return rounds - rest + (rest > 0 ? First(palm, share) + (rest - 1) * share : 0f);
        }

        public float Begin(int round)
        {
            int rest = round % palm;
            return intro + round / palm * (fetch + (palm - 1) * again) + (rest > 0 ? fetch + (rest - 1) * again : 0f);
        }

        public float End(int round) => Begin(round + 1);

        public float Seat(int round)
        {
            float end = End(round);
            return end - Mathf.Min(0.06f, (end - Begin(round)) * 0.14f);
        }

        public float Total(int rounds, bool empty) => Begin(rounds) + (empty ? close : calm);

        public static bool Singles(WeaponDefinition weapon)
        {
            if (weapon == null || !weapon.usesAmmo || weapon.ammoItem == null) return false;
            switch (weapon.reloadStyle)
            {
                case ReloadStyle.Shells:
                case ReloadStyle.Pour: return true;
                case ReloadStyle.Rockets: return ReloadMotion.Find(weapon, PartKind.Round) >= 0;
                case ReloadStyle.Break: return ReloadMotion.Find(weapon, PartKind.Barrels) >= 0;
                case ReloadStyle.Cylinder: return ReloadMotion.Find(weapon, PartKind.Cylinder) >= 0;
                case ReloadStyle.TopLoad: return !ReloadMotion.LoadsClip(weapon);
                default: return false;
            }
        }

        public static ReloadPace Of(WeaponDefinition weapon, int capacity)
        {
            float whole = Mathf.Max(0.3f, weapon.reloadTime);
            switch (weapon.reloadStyle)
            {
                case ReloadStyle.Rockets: return new ReloadPace(whole, capacity, 0.5f, 0.42f, 0.42f, 0.55f, 0.8f);
                case ReloadStyle.Pour: return new ReloadPace(whole, capacity, 0.42f, 0.55f, 0.42f, 0.7f, 1f);
                case ReloadStyle.Break: return new ReloadPace(whole, capacity, 0.62f, 0.46f, 0.46f, 0.36f, 0.7f);
                case ReloadStyle.Cylinder: return new ReloadPace(whole, capacity, 0.72f, 0.36f, 0.36f, 0.38f, 0.75f);
                case ReloadStyle.TopLoad: return new ReloadPace(whole, capacity, 0.52f, 0.46f, 0.46f, 0.5f, 0.64f);
                default: return ReloadMotion.Find(weapon, PartKind.Lever) >= 0 ? new ReloadPace(whole, capacity, 0.32f, 0.6f, 0.3f, 0.48f, 0.66f) : new ReloadPace(whole, capacity, 0.32f, 0.6f, 0.28f, 0.34f, 0.66f);
            }
        }
    }
}
