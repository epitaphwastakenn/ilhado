using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        public float boltDelay = 0.2f;

        float boltStart = -10f;
        float boltLength = 1f;
        int boltStage;
        WeaponDefinition boltWeapon;
        ushort firedItem;
        float firedReady;

        public bool isCyclingBolt => boltStage > 0;

        public float boltProgress01 => boltStage == 0 ? 0f : Mathf.Clamp01((Time.time - boltStart) / Mathf.Max(0.1f, boltLength));

        bool boltHoldsAim => boltStage > 0 && Time.time >= boltStart && boltProgress01 < BoltMotion.aimAgain;

        void StartBolt(WeaponDefinition weapon, float wait)
        {
            if (weapon == null || weapon.fireMode != FireMode.Bolt) return;
            float interval = ShotInterval(weapon, stats);
            boltWeapon = weapon;
            boltLength = Mathf.Min(weapon.boltTime, interval * 0.72f);
            boltStart = Time.time + wait;
            boltStage = 1;
        }

        void CancelBolt()
        {
            boltStage = 0;
            boltWeapon = null;
        }

        void RememberShot(float ready)
        {
            firedItem = heldIndex;
            firedReady = ready;
        }

        void ResumeBolt(float now)
        {
            if (heldWeapon == null || heldWeapon.fireMode != FireMode.Bolt || heldIndex != firedItem || now >= firedReady) return;
            StartBolt(heldWeapon, drawLength);
            nextFireTime = Mathf.Max(firedReady, boltStart + boltLength);
        }

        void UpdateBolt(float time)
        {
            if (boltStage == 0) return;
            if (heldWeapon != boltWeapon || player != null && !player.isAlive)
            {
                CancelBolt();
                return;
            }
            float elapsed = time - boltStart;
            if (elapsed < 0f) return;
            if (boltStage == 1 && elapsed >= BoltMotion.OpenSound(boltLength)) BoltClack(SfxId.BoltOpen, 2);
            if (boltStage == 2 && elapsed >= BoltMotion.eject * boltLength)
            {
                boltStage = 3;
                EjectBoltCase();
            }
            if (boltStage == 3 && elapsed >= BoltMotion.CloseSound(boltLength)) BoltClack(SfxId.BoltClose, 4);
            if (elapsed >= boltLength) CancelBolt();
        }

        void BoltClack(SfxId sound, int next)
        {
            boltStage = next;
            float pitch = Random.Range(0.96f, 1.04f) * (boltWeapon.boltTime > 1f ? 0.86f : 1f);
            if (IsOwner) Sfx.Play(sound, 0.85f, pitch);
            else Sfx.PlayAt(sound, transform.position + Vector3.up * 1.3f, 0.8f, pitch);
        }

        void EjectBoltCase()
        {
            bool firstPerson = IsOwner && viewModel != null && viewModel.ejector != null && (cameraRig == null || !cameraRig.isThirdPerson);
            if (firstPerson) EjectViewShell(boltWeapon);
            else EjectWorldShell(boltWeapon, transform.forward);
        }
    }
}
