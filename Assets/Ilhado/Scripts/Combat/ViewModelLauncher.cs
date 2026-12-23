using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        static readonly float[] launcherTimes = { 0f, 0.13f, 0.17f, 0.28f, 0.45f, 0.6f, 0.68f, 0.8f, 0.92f, 1f };

        static readonly Vector3 launcherLift = new Vector3(-0.05f, 0.062f, 0.05f);
        static readonly Vector3 launcherTilt = new Vector3(-11f, -8f, -31f);
        static readonly Vector3 launcherGrab = new Vector3(-0.012f, -0.071f, 0.02f);
        static readonly Vector3 launcherGap = new Vector3(-0.012f, -0.092f, -0.03f);
        static readonly Vector3 launcherPouch = new Vector3(-0.2f, -0.46f, -0.06f);

        bool launcherArms;

        bool loadsLauncher => weapon.loadsGrenade && !weapon.isReloading && !swimArms && (mode == HoldMode.Gun || mode == HoldMode.Pistol);

        void LauncherPose(ref Vector3 position, ref Vector3 rotation)
        {
            if (!loadsLauncher) return;
            float t = weapon.launcherReady01;
            float pose = Smooth(Mathf.InverseLerp(0.08f, 0.24f, t)) * (1f - Smooth(Mathf.InverseLerp(0.84f, 1f, t)));
            position += launcherLift * pose;
            rotation += launcherTilt * pose;
        }

        void PoseLauncher()
        {
            if (leftArm == null) return;
            if (!loadsLauncher)
            {
                if (launcherArms && !weapon.isReloading) leftArm.SetLocalPositionAndRotation(leftRest, leftRestTurn);
                launcherArms = false;
                return;
            }
            launcherArms = true;
            float t = weapon.launcherReady01;
            int step = 0;
            while (step < launcherTimes.Length - 2 && t >= launcherTimes[step + 1]) step++;
            Vector3 point = Vector3.Lerp(LauncherPoint(step), LauncherPoint(step + 1), Smooth(Mathf.InverseLerp(launcherTimes[step], launcherTimes[step + 1], t)));
            float away = Smooth(Mathf.InverseLerp(0f, launcherTimes[1], t)) * (1f - Smooth(Mathf.InverseLerp(launcherTimes[8], 1f, t)));
            Quaternion turn = ReloadMotion.ArmTurn(transform.localPosition, transform.localRotation, point, Vector3.up, -1);
            leftArm.SetLocalPositionAndRotation(point, Quaternion.Slerp(leftRestTurn, turn, away));
        }

        Vector3 LauncherPoint(int step)
        {
            Vector3 under = weapon.heldWeapon.launcherPoint;
            switch (step)
            {
                case 1:
                case 2:
                case 8: return under + launcherGrab;
                case 3:
                case 7: return under + launcherGrab + Vector3.forward * 0.075f;
                case 4: return under + launcherPouch;
                case 5: return under + launcherGap;
                case 6: return under + launcherGap + Vector3.up * 0.022f;
                default: return leftRest;
            }
        }
    }
}
