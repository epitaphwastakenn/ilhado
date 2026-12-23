using System;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        struct RoundSession
        {
            public bool open;
            public ushort item;
            public int count;
            public double begun;
            public float scale;
            public ReloadPace pace;
        }

        const float roundSlack = 0.7f;
        const float roundHaste = 0.85f;
        const float longestHitch = 3f;
        const float breakRest = 0.1f;
        const float breakBuffer = 0.3f;

        public bool loadsSingly { get; private set; }
        public bool isLoadingRounds => isReloading && loadsSingly;
        public float reloadFill01 { get; private set; }
        public int reloadBreaks { get; private set; }
        public float sinceReloadBreak => Time.time - reloadBrokenAt;

        ReloadPace roundPace;
        int roundsIn;
        int roundsFrame;
        bool roundsAim;
        bool roundsHalt;
        bool roundsHaltAim;
        float reloadBrokenAt = -10f;
        ushort loadSent;
        ushort loadAcked;
        ushort loadBase;
        ushort loadFrom;
        float lastLoadTime;
        RoundSession session;
        double sessionClock;

        int loadsPending => (ushort)(loadSent - loadAcked);

        float PlanRounds(float speed)
        {
            roundPace = ReloadPace.Of(heldWeapon, reloadOrder.capacity);
            roundsIn = 0;
            loadFrom = loadSent;
            roundsFrame = Time.frameCount;
            roundsAim = GameInput.aimHeld;
            roundsHalt = false;
            reloadFill01 = ammoInMagazine / (float)Mathf.Max(1, magazineSize);
            float whole = roundPace.Total(reloadOrder.rounds, reloadOrder.empty) / speed;
            return reloadLead + Mathf.Max(whole * 0.9f, whole - reloadLead);
        }

        void UpdateRounds(float dt, float time, bool blocked)
        {
            if (Interrupted(blocked)) return;
            float before = reloadStage;
            reloadElapsed += dt;
            reloadProgress01 = Mathf.Clamp01(reloadElapsed / reloadDuration);
            PlayReloadCues(heldWeapon, reloadOrder, before, reloadStage, null);
            float clock = reloadStage * roundPace.Total(reloadOrder.rounds, reloadOrder.empty);
            while (roundsIn < reloadOrder.rounds && clock >= roundPace.Seat(roundsIn))
            {
                if (ammoInMagazine >= magazineSize || ammoInReserve <= 0)
                {
                    BreakReload(false);
                    return;
                }
                SeatRound(time);
                if (!isReloading) return;
                if (!roundsHalt || roundsHaltAim && !GameInput.aimHeld) continue;
                BreakReload(!roundsHaltAim && GameInput.fireHeld);
                return;
            }
            float from = roundsIn > 0 ? roundPace.Seat(roundsIn - 1) : 0f;
            float part = roundsIn < reloadOrder.rounds ? Mathf.Clamp01((clock - from) / (roundPace.Seat(roundsIn) - from)) : 0f;
            reloadFill01 = Mathf.Clamp01((ammoInMagazine + part) / Mathf.Max(1, magazineSize));
            if (reloadElapsed < reloadDuration) return;
            isReloading = false;
            reloadProgress01 = 0f;
            RefreshReserve();
            nextFireTime = Mathf.Max(nextFireTime, time + 0.05f);
        }

        bool Interrupted(bool blocked)
        {
            bool aim = GameInput.aimHeld;
            bool aimed = aim && !roundsAim && !blocked;
            roundsAim = aim;
            bool fired = !blocked && !fireLocked && GameInput.firePressed && Time.frameCount - roundsFrame > 2 && !WaterRules.BlocksShot(player);
            if (!aimed && !fired) return false;
            if (ammoInMagazine <= 0)
            {
                roundsHalt = true;
                roundsHaltAim = aimed && !fired;
                return false;
            }
            BreakReload(fired);
            return true;
        }

        void SeatRound(float time)
        {
            roundsIn++;
            if (loadsPending == 0) lastLoadTime = time;
            loadSent++;
            ammoInMagazine++;
            if (!AdminSystem.endlessAmmo) ammoInReserve--;
            if (IsSpawned) RoundInRpc(heldIndex, loadSent);
        }

        void BreakReload(bool fire)
        {
            if (!isReloading) return;
            float time = Time.time;
            bool begun = reloadStage > 0.02f;
            StopRounds(begun);
            if (begun) reloadBrokenAt = time;
            reloadBreaks++;
            nextFireTime = Mathf.Max(nextFireTime, time + breakRest);
            if (fire) pressBufferUntil = time + breakBuffer;
            if (begun) Sfx.Play(ReloadMotion.ShutSound(heldWeapon, out float pitch), 0.8f, pitch);
        }

        void StopRounds(bool heard)
        {
            isReloading = false;
            reloadProgress01 = 0f;
            reloadBrokenAt = -10f;
            reloadStopped?.Invoke();
            if (IsSpawned) RoundsStopRpc(heard);
        }

        void CheckLoadTimeout(float time)
        {
            if (loadsPending == 0 || time - lastLoadTime < ackTimeout) return;
            loadAcked = loadSent;
            RefreshReserve();
            SyncAmmoFromInventory();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void RoundsBeginRpc(ushort item, byte rounds, byte start, float length, float elapsed, RpcParams rpcParams = default)
        {
            session.open = false;
            if (rpcParams.Receive.SenderClientId != OwnerClientId || player == null || !player.isAlive || inventory == null) return;
            if (float.IsNaN(length) || float.IsNaN(elapsed)) return;
            ItemStack held = inventory.heldStack;
            WeaponDefinition weapon = WeaponFit.Of(held);
            if (held.item != item || !ReloadPace.Singles(weapon)) return;
            int capacity = Mathf.Clamp(MagazineCapacity(weapon, stats), 1, 255);
            float speed = Mathf.Max(0.1f, StatMultiplier(stats, StatId.ReloadSpeedPercent));
            session = new RoundSession { open = true, item = item, begun = Math.Max(Time.realtimeSinceStartupAsDouble - Math.Min(Time.unscaledDeltaTime, longestHitch), sessionClock), scale = roundHaste / speed, pace = ReloadPace.Of(weapon, capacity) };
            length = Mathf.Clamp(length, 0.25f, Mathf.Max(0.25f, weapon.reloadTime * 4f));
            ReloadFxRpc(item, (byte)Mathf.Clamp(rounds, 1, capacity), start, (byte)capacity, length, Mathf.Clamp(elapsed, -1f, length));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void RoundInRpc(ushort item, ushort sequence, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || inventory == null) return;
            bool loaded = false;
            if (session.open && session.item == item && player != null && player.isAlive && inventory.heldStack.item == item)
            {
                double due = session.begun + session.pace.Seat(session.count) * session.scale;
                if (Time.realtimeSinceStartupAsDouble >= due - roundSlack && inventory.ServerLoadRound())
                {
                    loaded = true;
                    session.count++;
                    sessionClock = due;
                }
            }
            if (!loaded) session.open = false;
            RoundAckRpc(sequence, inventory.heldStack.data, inventory.heldStack.item, loaded);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void RoundsStopRpc(bool heard, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId) return;
            session.open = false;
            RoundsStopFxRpc(heard);
        }

        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void RoundsStopFxRpc(bool heard)
        {
            if (heard && watching && watchedWeapon != null) Sfx.PlayAt(ReloadMotion.ShutSound(watchedWeapon, out float pitch), transform.position + Vector3.up * 1.3f, 0.7f, pitch);
            watching = false;
            reloadStopped?.Invoke();
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        void RoundAckRpc(ushort sequence, ushort ammo, ushort item, bool loaded)
        {
            if ((short)(sequence - loadAcked) > 0) loadAcked = sequence;
            lastLoadTime = Time.time;
            if (item != heldIndex || !isGunHeld || (short)(sequence - loadBase) <= 0) return;
            ammoInMagazine = PredictedAmmo(ammo);
            if (loaded) return;
            if (isLoadingRounds && (short)(sequence - loadFrom) > 0) BreakReload(false);
            RefreshReserve();
        }

        int PredictedAmmo(int known)
        {
            int shots = AdminSystem.endlessAmmo ? 0 : (ushort)(sequenceSent - sequenceAcked);
            return Mathf.Clamp(known - shots + loadsPending, 0, magazineSize);
        }
    }
}
