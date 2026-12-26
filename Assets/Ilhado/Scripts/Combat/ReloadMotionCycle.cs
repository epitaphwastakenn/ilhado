using UnityEngine;

namespace Ilhado
{
    public static partial class ReloadMotion
    {
        static readonly Vector3 cradle = new Vector3(-0.72f, 0.69f, 0.05f);

        const float blowback = 0.022f;
        const float blowforward = 0.055f;
        const float strokeLength = 0.42f;

        static float StrokeStart(float interval) => Mathf.Min(0.2f, interval * 0.24f);

        static float StrokeTime(float interval) => Mathf.Min(strokeLength, interval * 0.66f);

        public static float CycleLength(WeaponDefinition weapon, float interval)
        {
            if (weapon == null) return 0f;
            if (weapon.reloadStyle == ReloadStyle.Pour) return Mathf.Min(interval, recockTo + 0.06f);
            return weapon.fireMode == FireMode.Pump ? StrokeStart(interval) + StrokeTime(interval) : blowback + blowforward;
        }

        public static void Cycle(WeaponDefinition weapon, float since, float interval, bool loaded, ReloadFrame frame)
        {
            if (weapon == null || since < 0f || since > CycleLength(weapon, interval)) return;
            if (weapon.reloadStyle == ReloadStyle.Pour) Recock(weapon, since, loaded, frame);
            else if (weapon.fireMode == FireMode.Pump) Stroke(weapon, (since - StrokeStart(interval)) / StrokeTime(interval), frame);
            else if (loaded) Blow(weapon, since, frame);
        }

        static void Blow(WeaponDefinition weapon, float since, ReloadFrame frame)
        {
            float open = since < blowback ? Mathf.Sqrt(since / blowback) : 1f - Smooth((since - blowback) / blowforward);
            int bolt = Find(weapon, PartKind.Bolt);
            if (bolt >= 0) frame.parts[bolt].squash = Mathf.Lerp(1f, OpenBolt(weapon.parts[bolt]), open);
            int slide = Find(weapon, PartKind.Slide);
            if (slide < 0 || weapon.reloadStyle is ReloadStyle.Bow or ReloadStyle.Crank || weapon.fireMode == FireMode.Bolt) return;
            bool moves = weapon.weaponClass == WeaponClass.Pistol || weapon.parts[slide].grip.x > 0f;
            if (moves) frame.parts[slide].shift = weapon.parts[slide].travel * open;
        }

        static void Stroke(WeaponDefinition weapon, float u, ReloadFrame frame)
        {
            if (u <= 0f || u >= 1f) return;
            float back = Smooth((u - 0.12f) / 0.32f);
            float forth = Mathf.Clamp01((u - 0.5f) / 0.32f);
            float amount = back * (1f - forth * forth * (3f - 2f * forth));
            int pump = Find(weapon, PartKind.Pump);
            int lever = Find(weapon, PartKind.Lever);
            int bolt = Find(weapon, PartKind.Bolt);
            if (bolt >= 0) frame.parts[bolt].squash = Mathf.Lerp(1f, OpenBolt(weapon.parts[bolt]), amount);
            if (pump >= 0)
            {
                frame.parts[pump].shift = weapon.parts[pump].travel * amount;
                frame.left.point = Forend(weapon) + weapon.parts[pump].travel * amount;
                frame.left.up = cradle;
                frame.left.weight = Window(0f, 0.1f, 0.9f, 1f, u);
            }
            if (lever >= 0)
            {
                Quaternion swing = Quaternion.Euler(weapon.parts[lever].turn * amount, 0f, 0f);
                Follow(frame, lever, swing, Vector3.zero);
                frame.right.point = Around(weapon.parts[lever], swing, Vector3.zero);
                frame.right.up = swing * new Vector3(0f, 1f, -0.28f);
                frame.right.weight = Window(0f, 0.1f, 0.9f, 1f, u);
            }
            float lift = Window(0.05f, 0.4f, 0.55f, 0.95f, u);
            frame.kick += new Vector3(-0.006f, 0.004f, -0.012f) * lift;
            frame.kickEuler += new Vector3(lever >= 0 ? -5f : -2.5f, 0f, -5f) * lift;
        }

        public static Vector3 Forend(WeaponDefinition weapon) => new Vector3(-0.017f, -0.036f, Mathf.Clamp(weapon.muzzleLocal.z * 0.5f, 0.12f, 0.38f));
    }
}
