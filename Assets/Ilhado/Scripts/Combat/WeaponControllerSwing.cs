using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        const float whooshShare = 0.62f;
        const float chainMemory = 0.14f;
        const float clickMemory = 0.3f;

        SlashRibbon viewStreak;
        SlashRibbon worldStreak;
        float lastSwing = -10f;
        bool tapping;

        internal MeleeTool toolHeld => heldTool;
        internal float sincePunch => punchSide < 0 ? 100f : Time.time - swingStart;

        void TakeUpTool()
        {
            heldTool = heldWeapon != null && !knuckled && !heldWeapon.isGun && act.art == null && activeMelee == heldWeapon ? MeleeTools.Of(heldItem.id) : null;
            swing.Stop();
            swingPending = false;
            if (viewStreak != null) viewStreak.Clear();
            if (worldStreak != null) worldStreak.Clear();
        }

        void BeginSwing(float duration, bool goesOn, float whole = 0f)
        {
            whooshed = false;
            tapping = false;
            bool fists = punchSide >= 0;
            float length = fists ? duration * 0.9f : whole > 0f ? whole - 0.03f : MeleeSwing.Length(duration);
            swing.Begin(meleeStep, fists ? length * punchContact : MeleeSwing.Contact(duration), length, goesOn);
        }

        void RunSwing(WeaponDefinition melee)
        {
            if (GameInput.fireHeld && !fireLocked) lastSwing = Time.time;
            swing.chained = Time.time - lastSwing < clickMemory;
            swing.Tick(Time.deltaTime);
            Whoosh(true);
            if (tapping && swing.strikes)
            {
                tapping = false;
                impacted?.Invoke(0.55f);
                if (cameraRig != null) cameraRig.Punch(BlowPush() * 0.6f);
            }
            if (!swingPending || swing.active && !swing.strikes) return;
            swingPending = false;
            if (!IsSpawned || !player.isAlive || melee == null) return;
            Vector3 direction = AimDirection(melee.meleeRange);
            DamageSystem.SyncPhysics();
            if (TraceMelee(player.eyePosition, direction, melee.meleeRange, out _, out MeleeSurface surface, out _)) LandSwing(surface, true);
            else if (cameraRig != null) cameraRig.Punch(BlowPush() * 0.45f);
            MeleeRpc(direction, swingServerTime);
        }

        void WatchSwing(float dt)
        {
            if (!swing.active) return;
            swing.Tick(dt);
            Whoosh(false);
        }

        void ShowSwing(AvatarAction action)
        {
            if (action != AvatarAction.Swing && action != AvatarAction.PunchLeft && action != AvatarAction.PunchRight) return;
            punchSide = action == AvatarAction.PunchLeft ? 0 : action == AvatarAction.PunchRight ? 1 : -1;
            float duration = swingDuration;
            BeginSwing(duration, Time.time - lastSwing < duration + chainMemory);
            lastSwing = Time.time;
        }

        void LandSwing(MeleeSurface surface, bool own)
        {
            if (surface == MeleeSurface.None || swing.landed) return;
            float pause = SwingPause(surface);
            swing.Land(surface, own ? pause : pause * 0.8f);
            if (!own) return;
            float force = heldTool != null ? heldTool.force : 0.7f;
            impacted?.Invoke(force * (surface == MeleeSurface.Flesh || surface == MeleeSurface.Leaves ? 0.75f : 1f));
            if (cameraRig == null) return;
            cameraRig.Punch(BlowPush());
            cameraRig.AddShake((surface == MeleeSurface.Flesh ? 0.06f : 0.045f) * Mathf.Lerp(0.8f, 1.5f, force));
        }

        float SwingPause(MeleeSurface surface)
        {
            if (heldTool == null) return 0.045f;
            if (surface == MeleeSurface.Leaves) return heldTool.pause * 0.4f;
            return surface == heldTool.bites ? heldTool.pause : heldTool.pause * 0.72f;
        }

        Vector3 BlowPush()
        {
            if (heldTool == null) return new Vector3(0.35f, punchSide == 0 ? 0.55f : -0.55f, punchSide == 0 ? -0.5f : 0.5f) * 0.8f;
            Vector3 push = heldTool.blows[swing.step % heldTool.blows.Length].push;
            return new Vector3(push.x, push.y * handSide, push.z * handSide);
        }

        void Whoosh(bool own)
        {
            if (whooshed || !swing.active || swing.elapsed < swing.contact * whooshShare) return;
            whooshed = true;
            bool fists = punchSide >= 0;
            SfxId sound = blade ? SfxId.BladeSwing : SfxId.Swing;
            float pitch = fists ? punchSide == 0 ? 1.18f : 1.1f : heldTool != null ? heldTool.voice : 1f;
            pitch *= Random.Range(0.96f, 1.05f);
            if (own) Sfx.Play(sound, fists ? 0.55f : 0.7f, pitch);
            else Sfx.PlayAt(sound, transform.position + Vector3.up * 1.3f, fists ? 0.5f : 0.6f, pitch);
        }

        void LateStreak(MeleeLibrary library, CharacterModel model, bool first, bool held, float dt)
        {
            bool cut = heldTool != null && swing.active && !swing.landed && swing.elapsed > swing.contact * 0.6f && swing.elapsed < swing.contact + 0.09f && player != null && player.isAlive;
            if (!cut && viewStreak == null && worldStreak == null) return;
            if (first && viewModel != null)
            {
                if (viewStreak == null && library.ribbon != null)
                {
                    viewStreak = Instantiate(library.ribbon, viewModel.transform.parent);
                    viewStreak.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                    viewStreak.Dress(Layers.viewModel);
                }
                Streak(viewStreak, viewModel.transform, viewModel.weaponPivot.localPosition.z, viewModel.transform.parent, cut, 0.16f, 0.07f, dt);
            }
            else if (viewStreak != null) viewStreak.Clear();
            if (model == null || model.holdPoint == null || first)
            {
                if (worldStreak != null) worldStreak.Clear();
                return;
            }
            if (worldStreak == null && library.ribbon != null)
            {
                worldStreak = Instantiate(library.ribbon);
                worldStreak.Dress(0);
            }
            Streak(worldStreak, model.holdPoint, model.heldItemTransform != null ? model.heldItemTransform.localPosition.z : 0f, null, cut && held, 0.3f, 0.11f, dt);
        }

        void Streak(SlashRibbon ribbon, Transform hand, float slide, Transform space, bool emit, float alpha, float life, float dt)
        {
            if (ribbon == null || heldTool == null) return;
            Vector3 root = hand.TransformPoint(Vector3.forward * (slide + heldTool.trailFrom));
            Vector3 tip = hand.TransformPoint(Vector3.forward * (slide + heldTool.trailTo));
            if (space != null)
            {
                root = space.InverseTransformPoint(root);
                tip = space.InverseTransformPoint(tip);
            }
            ribbon.Step(root, tip, emit, life, new Color(0.95f, 0.97f, 1f, alpha), new Color(0.75f, 0.82f, 0.92f, 0f), dt);
        }

        void ClearStreaks()
        {
            if (viewStreak != null) Destroy(viewStreak.gameObject);
            if (worldStreak != null) Destroy(worldStreak.gameObject);
            viewStreak = null;
            worldStreak = null;
        }
    }
}
