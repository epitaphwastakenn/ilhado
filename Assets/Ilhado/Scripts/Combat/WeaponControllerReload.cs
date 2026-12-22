using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public struct ReloadOrder
    {
        public ushort item;
        public byte rounds;
        public bool empty;
        public float length;
        public float elapsed;
    }

    public partial class WeaponController
    {
        public byte reloadRounds { get; private set; }
        public bool reloadFromEmpty { get; private set; }
        public float reloadLead { get; private set; }
        public float reloadLength => Mathf.Max(0.1f, reloadDuration - reloadLead);
        public float reloadStage => (reloadElapsed - reloadLead) / reloadLength;
        public float sinceShot => shotWeapon != null && shotWeapon == heldWeapon ? Time.time - lastShotTime : 10f;
        public float shotInterval => heldWeapon != null ? ShotInterval(heldWeapon, stats) : 1f;

        public event Action<ReloadOrder> reloadShown;

        ReloadOrder watched;
        WeaponDefinition watchedWeapon;
        bool watching;
        float swapPatience;
        WeaponDefinition shotWeapon;
        WeaponDefinition caseWeapon;
        float caseTime = -1f;

        void HoldCase(WeaponDefinition weapon)
        {
            caseWeapon = weapon;
            caseTime = Time.time + Mathf.Min(0.33f, 0.42f / Mathf.Max(0.1f, weapon.fireRate));
        }

        void UpdateCase()
        {
            if (caseTime < 0f || Time.time < caseTime) return;
            caseTime = -1f;
            if (caseWeapon == null || heldWeapon != caseWeapon) return;
            bool firstPerson = IsOwner && viewModel != null && viewModel.ejector != null && (cameraRig == null || !cameraRig.isThirdPerson);
            if (firstPerson) EjectViewShell(caseWeapon);
            else EjectWorldShell(caseWeapon, transform.forward);
            if (!IsOwner) Sfx.PlayAt(SfxId.BoltCycle, transform.position + Vector3.up * 1.3f, 0.55f, UnityEngine.Random.Range(0.95f, 1.05f));
        }

        void PlanReload()
        {
            reloadFromEmpty = ammoInMagazine <= 0;
            reloadRounds = (byte)Mathf.Clamp(Mathf.Min(magazineSize - ammoInMagazine, ammoInReserve), 1, 255);
            reloadLead = Mathf.Max(0f, ReloadMotion.CycleLength(heldWeapon, shotInterval) - sinceShot);
        }

        void ShowReload(float elapsed)
        {
            var order = new ReloadOrder { item = heldIndex, rounds = reloadRounds, empty = reloadFromEmpty, length = reloadLength, elapsed = elapsed - reloadLead };
            reloadShown?.Invoke(order);
            if (IsSpawned) ReloadRpc(order.rounds, order.empty, order.length, order.elapsed);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void ReloadRpc(byte rounds, bool empty, float length, float elapsed, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || player == null || !player.isAlive || inventory == null) return;
            if (float.IsNaN(length) || float.IsNaN(elapsed)) return;
            float now = Time.time;
            if (now < serverNextAction) return;
            ItemStack held = inventory.heldStack;
            ItemDefinition item = held.isEmpty || Game.items == null ? null : Game.items.Get(held.item);
            if (item == null || item.weapon == null || !item.weapon.usesAmmo) return;
            serverNextAction = now + 0.08f;
            length = Mathf.Clamp(length, 0.25f, Mathf.Max(0.25f, item.weapon.reloadTime * 4f));
            ReloadFxRpc(held.item, (byte)Mathf.Max(1, (int)rounds), empty, length, Mathf.Clamp(elapsed, -1f, length));
        }

        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void ReloadFxRpc(ushort item, byte rounds, bool empty, float length, float elapsed)
        {
            watched = new ReloadOrder { item = item, rounds = rounds, empty = empty, length = length, elapsed = elapsed };
            ItemDefinition definition = Game.items != null ? Game.items.Get(item) : null;
            watchedWeapon = definition != null ? definition.weapon : null;
            watching = watchedWeapon != null;
            reloadShown?.Invoke(watched);
        }

        void WatchReload(float dt)
        {
            if (!watching) return;
            float from = watched.elapsed / watched.length;
            watched.elapsed += dt;
            swapPatience = heldWeapon == watchedWeapon ? 0f : swapPatience + dt;
            if (swapPatience > 0.4f || player != null && !player.isAlive)
            {
                swapPatience = 0f;
                watching = false;
                return;
            }
            if (swapPatience > 0f) return;
            float to = watched.elapsed / watched.length;
            PlayReloadCues(watchedWeapon, from, to, watched.length, watched.rounds, watched.empty, transform.position + Vector3.up * 1.3f);
            if (to >= 1f) watching = false;
        }

        void PlayReloadCues(WeaponDefinition weapon, float from, float to, float length, int rounds, bool empty, Vector3? at)
        {
            Span<ReloadMark> marks = stackalloc ReloadMark[ReloadMotion.maxMarks];
            int count = ReloadMotion.Marks(weapon, length, rounds, empty, marks);
            for (int i = 0; i < count; i++)
            {
                if (marks[i].time <= from || marks[i].time > to) continue;
                float pitch = marks[i].pitch * UnityEngine.Random.Range(0.97f, 1.03f);
                if (at.HasValue) Sfx.PlayAt(marks[i].sound, at.Value, marks[i].volume * 0.85f, pitch);
                else Sfx.Play(marks[i].sound, marks[i].volume, pitch);
            }
        }
    }
}
