using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        const float comboMemory = 0.75f;
        const float holdToCharge = 0.2f;
        const float parryRest = 0.45f;

        internal readonly MeleeAct act = new MeleeAct();
        int comboStep;
        int strikesDone;
        float lastMoveEnd = -10f;
        float guardBrokenUntil;
        float chargePress;
        float plungeStart;
        float strongUntil;
        bool lunged;
        bool plunging;
        bool chargeRung;
        bool artTaught;

        public bool isGuarding => act.guarding;
        public float meleeCharge01 => act.charging ? act.charge01 : 0f;
        bool strengthened => Time.time < strongUntil;

        void TakeUpArt()
        {
            MeleeArt next = heldWeapon != null && !heldWeapon.isGun ? MeleeArts.Of(heldItem) : null;
            if (next == act.art && next == null) return;
            act.Reset(next);
            comboStep = 0;
            strikesDone = 0;
            lastMoveEnd = -10f;
            plunging = false;
            strongUntil = 0f;
            riposteUntil = 0f;
            if (IsServer) ServerDropGuard();
            ServerCoolEmbers();
            DressArt();
            if (IsOwner && next != null) TeachArt();
        }

        void TeachArt()
        {
            if (artTaught) return;
            artTaught = true;
            GameEvents.Notify(GameInput.FillKeys("Clique: combo. Segure e solte: golpe carregado. {Aim}: guarda; na hora certa, apara."), UiTheme.good);
        }

        void StopArt()
        {
            if (act.art == null) return;
            if (act.charging && IsSpawned && IsOwner) MoveRpc(byte.MaxValue, 100, false, false);
            act.Stop();
            RaiseGuard(false);
            plunging = false;
        }

        float ArtPace() => act.art == null ? 1f : act.guarding ? act.art.guardPace : act.charging ? 0.7f : 1f;

        void UpdateArts(float time, bool blocked)
        {
            float dt = Time.deltaTime;
            act.Tick(dt);
            bool held = !blocked && GameInput.fireHeld;
            bool aim = !blocked && GameInput.aimHeld;
            if (blocked)
            {
                fireLocked = true;
                aimLocked = true;
                pressBufferUntil = -1f;
            }
            else if (fireLocked)
            {
                if (!held) fireLocked = false;
                held = false;
            }
            else if (GameInput.firePressed) pressBufferUntil = time + 0.24f;
            if (aimLocked && !blocked)
            {
                if (!aim) aimLocked = false;
                aim = false;
            }
            if (time < drawUntil)
            {
                RaiseGuard(false);
                return;
            }
            if (act.move != null) RunMove(held, aim, time);
            bool free = act.move == null || !act.charging && !plunging && act.progress >= act.move.next;
            if (free && time <= pressBufferUntil)
            {
                pressBufferUntil = -1f;
                RaiseGuard(false);
                BeginNext(time);
                return;
            }
            bool low = motor != null && (motor.isSwimming || motor.isProne);
            bool wants = aim && free && !low && time >= guardBrokenUntil;
            if (wants && act.move != null)
            {
                lastMoveEnd = time;
                act.Stop();
            }
            RaiseGuard(wants);
        }

        void BeginNext(float time)
        {
            MeleeArt art = act.art;
            bool swimming = motor != null && motor.isSwimming;
            bool low = motor != null && (swimming || motor.isProne);
            bool grounded = motor == null || motor.isGrounded;
            if (low) BeginMove(MeleeArt.lowIndex, time);
            else if (!grounded && !motor.isGliding && Altitude() > 1.1f && Spend(art.air.cost)) BeginMove(MeleeArt.airIndex, time);
            else if (grounded && time < lastSprintTime + 0.12f && Spend(art.sprint.cost)) BeginMove(MeleeArt.sprintIndex, time);
            else
            {
                comboStep = time - lastMoveEnd > comboMemory && act.move == null ? 0 : (comboStep + 1) % art.combo.Length;
                BeginMove(comboStep, time);
            }
        }

        float Altitude() => Physics.Raycast(transform.position + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 12f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.distance - 0.2f : 12f;

        bool Spend(float cost)
        {
            if (cost <= 0f || player == null || player.vitals == null) return true;
            if (player.vitals.currentStamina < cost) return false;
            player.vitals.OwnerSpendStamina(cost);
            return true;
        }

        void BeginMove(int index, float time, float from = 0f)
        {
            if (index >= act.art.combo.Length) comboStep = -1;
            act.Begin(index, MeleeArts.Speed(stats), from);
            act.charge = index == MeleeArt.heavyIndex ? act.charge : 0f;
            strikesDone = 0;
            lunged = false;
            plunging = false;
            chargeRung = false;
            chargePress = time;
            punchSide = -1;
            if (IsSpawned) MoveRpc((byte)index, (byte)Mathf.RoundToInt(act.speed * 100f), from > 0f, false);
        }

        void RunMove(bool held, bool aim, float time)
        {
            MeleeMove move = act.move;
            bool light = act.index < act.art.combo.Length;
            if (act.charging)
            {
                if (aim)
                {
                    act.Stop();
                    lastMoveEnd = time;
                    MoveRpc(byte.MaxValue, 100, false, false);
                    return;
                }
                if (!chargeRung && act.charge01 >= 1f)
                {
                    chargeRung = true;
                    ChargeGlint();
                }
                if (held) return;
                act.charging = false;
                if (act.charge >= 0.12f && Spend(act.art.heavy.cost))
                {
                    BeginMove(MeleeArt.heavyIndex, time, act.art.heavy.wind);
                    move = act.move;
                }
                else act.charge = 0f;
            }
            else if (light && strikesDone == 0 && !lunged && held && act.progress >= move.wind && !strengthened)
            {
                act.elapsed = move.wind * act.length;
                if (time - chargePress < holdToCharge) return;
                act.charging = true;
                act.charge = 0f;
                chargeRung = false;
                if (IsSpawned) MoveRpc((byte)act.index, (byte)Mathf.RoundToInt(act.speed * 100f), false, true);
                return;
            }
            if (!lunged && act.progress >= move.wind)
            {
                lunged = true;
                Lunge(move);
                SwingSound(move, true);
            }
            if (move.shape == MeleeShape.Plunge && strikesDone == 0 && act.progress >= move.contact - 0.02f && Falling(time))
            {
                act.elapsed = (move.contact - 0.02f) * act.length;
                return;
            }
            while (strikesDone < move.hits && act.progress >= move.ContactAt(strikesDone))
            {
                Strike(strikesDone, time);
                strikesDone++;
            }
            if (act.progress < 1f) return;
            lastMoveEnd = time;
            act.Stop();
        }

        void Lunge(MeleeMove move)
        {
            if (motor == null || motor.isSeated) return;
            if (move.shape == MeleeShape.Plunge)
            {
                motor.AddImpulse(transform.forward * move.lunge + Vector3.down * 9f);
                return;
            }
            if (move.lunge <= 0f || motor.isSwimming || motor.isProne) return;
            motor.AddImpulse(transform.forward * (move.lunge * (move.heavy && act.charge > 0f ? Mathf.Lerp(0.7f, 1f, act.charge01) : 1f)));
        }

        bool Falling(float time)
        {
            if (motor == null || motor.isGrounded || motor.isSwimming) return false;
            if (!plunging)
            {
                plunging = true;
                plungeStart = time;
            }
            return time - plungeStart < 2.5f;
        }

        void Strike(int hit, float time)
        {
            MeleeMove move = act.move;
            plunging = false;
            Vector3 direction = AimDirection(move.range);
            byte charge = act.index == MeleeArt.heavyIndex ? (byte)Mathf.RoundToInt(act.charge01 * 255f) : (byte)255;
            DamageSystem.SyncPhysics();
            int count = Sweep(move, player.eyePosition, direction, 0f);
            for (int i = 0; i < count; i++) FoeFx(touches[i].point, -direction, act.art, move.heavy || strengthened, true);
            if (IsSpawned) StrikeRpc((byte)act.index, (byte)hit, direction, charge, NetworkManager != null ? NetworkManager.ServerTime.Time : 0.0);
            if (move.radius > 0f || move.ring) GroundFx(move, transform.position, transform.forward, act.charge01, true);
            if (count == 0)
            {
                Whiff(move, direction);
                return;
            }
            if (act.art.blunt && move.shape != MeleeShape.Spin) act.Clash();
            SurgeSoul(0.35f);
            act.hold = move.stop * (count > 2 ? 1.25f : 1f) * (move.heavy ? Mathf.Lerp(0.75f, 1.1f, act.charge01) : 1f);
            impacted?.Invoke(move.heavy ? 0.5f : 0.3f);
            if (cameraRig != null)
            {
                cameraRig.AddShake(move.heavy ? 0.2f : 0.07f + move.stop * 0.45f);
                cameraRig.Punch(MovePush(move) * (move.heavy ? 1.9f : 1.15f));
            }
            if (strengthened) strongUntil = 0f;
        }

        void Whiff(MeleeMove move, Vector3 direction)
        {
            bool scrapes = move.shape != MeleeShape.Spin && TraceMelee(player.eyePosition, direction, Mathf.Min(move.range, heldWeapon.meleeRange), out RaycastHit hit, out MeleeSurface surface, out _) && surface != MeleeSurface.Flesh && surface != MeleeSurface.Leaves && !Plants(move, hit.normal);
            if (scrapes) Scrape(true);
            else if (cameraRig != null) cameraRig.Punch(MovePush(move) * (move.heavy ? 0.9f : 0.45f));
        }

        static bool Plants(MeleeMove move, Vector3 normal) => move.radius > 0f && normal.y > 0.6f;

        void Scrape(bool own)
        {
            if (act.clash) return;
            act.Clash();
            act.hold = Mathf.Max(act.hold, 0.045f);
            if (!own) return;
            impacted?.Invoke(0.55f);
            if (cameraRig == null) return;
            cameraRig.AddShake(0.07f);
            if (act.move != null) cameraRig.Punch(MovePush(act.move));
        }

        Vector3 MovePush(MeleeMove move)
        {
            if (move.shape == MeleeShape.Thrust) return new Vector3(-0.7f, -0.3f * handSide, 0.2f * handSide);
            float heading = move.travel * Mathf.Deg2Rad;
            float across = Mathf.Cos(heading) * handSide;
            return new Vector3(-Mathf.Sin(heading) * 1.1f, across * 0.9f, -across * 0.6f);
        }

        void RaiseGuard(bool up)
        {
            if (act.guarding == up) return;
            act.guarding = up;
            if (up) Sfx.Play(act.art.deflects ? SfxId.LightSwing : SfxId.SwordReady, 0.35f, 1.25f);
            if (IsSpawned) GuardRpc(up);
        }

        void BreakGuard()
        {
            guardBrokenUntil = Time.time + 1.4f;
            RaiseGuard(false);
            Sfx.Play(SfxId.GuardBlock, 1f, 0.66f);
            if (cameraRig != null) cameraRig.AddShake(0.4f);
            GameEvents.Notify("Guarda quebrada!", UiTheme.bad);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        void MoveRpc(byte index, byte pace, bool released, bool charging, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || act.art == null) return;
            if (index != byte.MaxValue && act.art.Move(index) == null) return;
            if (!IsOwner) ShowMove(index, pace, released, charging);
            MoveFxRpc(index, pace, released, charging);
        }

        [Rpc(SendTo.NotOwner, InvokePermission = RpcInvokePermission.Server)]
        void MoveFxRpc(byte index, byte pace, bool released, bool charging)
        {
            if (!IsServer) ShowMove(index, pace, released, charging);
        }

        void ShowMove(byte index, byte pace, bool released, bool charging)
        {
            if (act.art == null) return;
            if (index == byte.MaxValue)
            {
                act.Stop();
                return;
            }
            MeleeMove move = act.art.Move(index);
            if (move == null) return;
            if (charging)
            {
                if (act.move == null) act.Begin(index, pace * 0.01f, move.wind);
                act.charging = true;
                act.charge = 0f;
                return;
            }
            act.Begin(index, pace * 0.01f, released ? move.wind : 0f);
            lunged = false;
        }

        void WatchArts(float dt)
        {
            if (act.art == null) return;
            act.guarding = guardUp.Value;
            act.Tick(dt);
            if (act.move == null) return;
            MeleeMove move = act.move;
            if (!lunged && !act.charging && act.progress >= move.wind)
            {
                lunged = true;
                SwingSound(move, false);
            }
            if (move.shape == MeleeShape.Plunge && motor != null && !motor.isGrounded && act.progress >= move.contact - 0.02f && act.progress < move.follow && act.elapsed < 3f) act.elapsed = Mathf.Min(act.elapsed, (move.contact - 0.02f) * act.length);
            if (act.progress >= 1f) act.Stop();
        }
    }
}
