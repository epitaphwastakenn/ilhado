using System;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public partial class WeaponController
    {
        const float spireHold = 1.15f;

        BladeShield viewShield;
        BladeShield worldShield;
        Func<Vector3> wispHome;
        Action wispArrived;
        float shieldWindow;

        internal BladeShield ownShield => viewShield;

        static BladeGlow GlowOf(MeleeArt art, MeleeLibrary library)
        {
            if (art.glow >= 0) return art.glow < library.glows.Length ? library.glows[art.glow] : null;
            AbismoBlades blades = AbismoBlades.instance;
            return art.soul >= 0 && blades != null && art.soul < blades.souls.Length ? blades.souls[art.soul] : null;
        }

        static Material TrailOf(MeleeArt art)
        {
            if (art == null || art.soul < 0) return null;
            AbismoBlades blades = AbismoBlades.instance;
            return blades != null && art.soul < blades.trails.Length ? blades.trails[art.soul] : null;
        }

        void Greet()
        {
            MeleeArt art = act.art;
            if (art.soul < 0) return;
            if (viewGlow is BladeSoul mine && viewModel != null) mine.Watch(viewModel.transform.parent);
            SurgeSoul(0.8f);
            if (art.drawVolume <= 0f) return;
            if (IsOwner) Sfx.Play(art.drawVoice, art.drawVolume, art.drawPitch);
            else Sfx.PlayAt(art.drawVoice, transform.position + Vector3.up * 1.2f, art.drawVolume, art.drawPitch);
        }

        void WearShield()
        {
            AbismoBlades blades = AbismoBlades.instance;
            if (!act.art.shield || blades == null || blades.shield == null || player == null || player.model == null) return;
            worldShield = Instantiate(blades.shield, player.model.transform);
            worldShield.Dress(player.model.heldItemTransform != null ? player.model.heldItemTransform.gameObject.layer : 0, false);
            if (!IsOwner || viewModel == null) return;
            viewShield = Instantiate(blades.shield, viewModel.transform.parent);
            viewShield.Dress(Layers.viewModel, true);
        }

        void DropShields()
        {
            if (viewShield != null) Destroy(viewShield.gameObject);
            if (worldShield != null) Destroy(worldShield.gameObject);
            viewShield = null;
            worldShield = null;
        }

        float ArtHeat()
        {
            MeleeArt art = act.art;
            if (art == null) return 0f;
            if (art.embers > 0) return embers.Value / (float)art.embers;
            if (art.flash > 0f) return Mathf.Max(shieldWindow, strengthened ? 0.8f : 0f);
            if (art.soul == 2 && act.move != null) return act.index < art.combo.Length ? (act.index + 1f) / art.combo.Length : 1f;
            return act.charging ? act.charge01 : 0f;
        }

        void LateAbismo(bool first, bool armed, bool held, float dt)
        {
            MeleeArt art = act.art;
            if (art == null || art.soul < 0) return;
            shieldWindow = act.guarding ? Mathf.MoveTowards(shieldWindow, 0f, dt / Mathf.Max(0.05f, art.parry)) : 1f;
            if (!act.guarding && act.shock <= 0f) shieldWindow = 0f;
            float heat = ArtHeat();
            bool shown = first && armed && viewModel != null && viewModel.weaponRenderer != null && viewModel.weaponRenderer.enabled;
            if (viewGlow is BladeSoul mine)
            {
                mine.Warm(heat);
                mine.Appear(shown);
            }
            if (worldGlow is BladeSoul other)
            {
                other.Warm(heat);
                other.Appear(held);
                other.Shade(first ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On);
            }
            if (viewShield != null)
            {
                viewShield.Appear(shown);
                viewShield.Step(act.guarding, shieldWindow, dt);
            }
            if (worldShield == null) return;
            worldShield.Appear(held);
            worldShield.Shade(first ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On);
            worldShield.Step(act.guarding && !first, shieldWindow, dt);
            if (held) player.model.CarryShield(worldShield.transform);
        }

        void SurgeSoul(float strength)
        {
            if (viewGlow is BladeSoul mine) mine.Surge(strength);
            if (worldGlow is BladeSoul other) other.Surge(strength);
        }

        void ArtSwing(MeleeMove move, bool own)
        {
            MeleeArt art = act.art;
            Vector3 mouth = transform.position + Vector3.up * 1.3f;
            if (art.swingLayerVolume > 0f)
            {
                float pitch = art.swingLayerPitch * move.pitch * Random.Range(0.96f, 1.04f);
                if (own) Sfx.Play(art.swingLayer, art.swingLayerVolume, pitch);
                else Sfx.PlayAt(art.swingLayer, mouth, art.swingLayerVolume * 1.2f, pitch);
            }
            if (move.note <= 0f) return;
            if (own) Sfx.Play(SfxId.RelicBell, 0.2f, move.note * 2f);
            else Sfx.PlayAt(SfxId.RelicBell, mouth, 0.24f, move.note * 2f);
        }

        void ArtSpark(MeleeArt art, Vector3 point, Vector3 normal, bool strong)
        {
            AbismoBlades blades = AbismoBlades.instance;
            if (blades == null || art.spark >= blades.hits.Length) return;
            ProjectileSystem.SpawnEffect(blades.hits[art.spark], point, normal, strong ? 1.4f : 1f);
            if (act.move == null || act.move.note <= 0f || blades.chime == null || !CombatLibrary.canRender) return;
            BladeSwell chime = Pools.Spawn(blades.chime, point, Quaternion.LookRotation(normal.sqrMagnitude > 0.001f ? normal : Vector3.up));
            if (chime != null) chime.Play(strong ? 1.5f : 1f, 1f);
        }

        void ArtRing(MeleeMove move, Vector3 feet, float power, bool own)
        {
            AbismoBlades blades = AbismoBlades.instance;
            if (blades == null) return;
            SurgeSoul(1f);
            if (move.toll > 0f)
            {
                Vector3 center = feet + Vector3.up * 1.05f;
                Sfx.PlayAt(SfxId.BellHit, center, 1f, move.note);
                Sfx.PlayAt(SfxId.RelicBell, center, 0.6f, move.note);
                if (own && cameraRig != null) cameraRig.AddShake(0.16f);
                if (blades.toll == null || !CombatLibrary.canRender) return;
                BladeSwell ring = Pools.Spawn(blades.toll, center, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
                if (ring != null) ring.Play(move.toll, 1f);
                return;
            }
            if (move.pull <= 0f || blades.whirl == null || !CombatLibrary.canRender) return;
            BladeSwell whirl = Pools.Spawn(blades.whirl, Floor(feet) + Vector3.up * 0.12f, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
            if (whirl != null) whirl.Play(move.range, 0.8f + 0.2f * power);
            Sfx.PlayAt(SfxId.LumeDraft, feet + Vector3.up, 0.6f, 1.15f);
        }

        void ShowSpires(Vector3[] points, float yaw, bool crown, int seed)
        {
            AbismoBlades blades = AbismoBlades.instance;
            SurgeSoul(1f);
            if (points.Length == 0) return;
            Sfx.PlayAt(SfxId.CrystalCharge, points[0], 0.45f, 1.5f);
            if (IsOwner && cameraRig != null) cameraRig.AddShake(0.1f + 0.02f * points.Length);
            if (blades == null || blades.spire == null || !CombatLibrary.canRender) return;
            for (int i = 0; i < points.Length; i++)
            {
                float turn = crown ? Quaternion.LookRotation(Vector3.ProjectOnPlane(points[i] - transform.position, Vector3.up) + Vector3.forward * 0.001f).eulerAngles.y : yaw;
                int variant = seed * 5 + i * 2 + i / 3;
                float grow = crown ? 0.72f : points.Length == 1 ? 0.7f : Mathf.Lerp(0.72f, 1.18f, i / (points.Length - 1f));
                GeodeSpire spire = Pools.Spawn(blades.spire, points[i], Quaternion.Euler(0f, turn + (variant * 37 % 40 - 20), 0f));
                if (spire != null) spire.Raise(variant, spireSlack * 0.4f + (crown ? 0f : i * spirePace), spireHold + (points.Length - i) * 0.03f, grow, i % 3 == 0 || i == points.Length - 1);
            }
        }

        void ShowImpale(Vector3 point)
        {
            AbismoBlades blades = AbismoBlades.instance;
            CombatLibrary lib = Library();
            if (lib != null) ProjectileSystem.SpawnEffect(lib.impactFlesh, point, Vector3.up, 1f);
            if (blades != null && blades.hits.Length > 0) ProjectileSystem.SpawnEffect(blades.hits[0], point, Vector3.up, 1.1f);
            Sfx.PlayAt(SfxId.GeodeHit, point, 0.6f, Random.Range(1f, 1.2f));
        }

        void ShowHarvest(Vector3 point)
        {
            AbismoBlades blades = AbismoBlades.instance;
            if (IsOwner && player.vitals != null) player.vitals.OwnerRestoreStamina(8f);
            if (blades == null || blades.wisp == null || !CombatLibrary.canRender) return;
            LumeWisp wisp = Pools.Spawn(blades.wisp, point, Quaternion.identity);
            if (wisp == null) return;
            if (wispHome == null) wispHome = WispHome;
            if (wispArrived == null) wispArrived = WispArrived;
            wisp.Fly(point, wispHome, wispArrived);
        }

        Vector3 WispHome()
        {
            bool first = IsOwner && cameraRig != null && cameraRig.isActive && !cameraRig.isThirdPerson && cameraRig.worldCamera != null;
            if (first) return cameraRig.worldCamera.transform.TransformPoint(new Vector3(0.34f, -0.16f, 0.7f));
            if (this == null || player == null) return transform.position;
            return player.model != null && player.model.holdPoint != null ? player.model.holdPoint.TransformPoint(Vector3.forward * 0.9f) : transform.position + Vector3.up * 1.4f;
        }

        void WispArrived()
        {
            if (this == null) return;
            SurgeSoul(0.7f);
            Sfx.PlayAt(SfxId.LumeHit, transform.position + Vector3.up * 1.3f, 0.4f, 1.5f);
        }

        void FlashFx(Vector3 point, Vector3 facing)
        {
            AbismoBlades blades = AbismoBlades.instance;
            SurgeSoul(1.4f);
            if (viewShield != null) viewShield.Surge(1f);
            if (worldShield != null) worldShield.Surge(1f);
            Sfx.PlayAt(SfxId.LumeHit, point, 0.9f, 0.8f);
            if (blades == null || blades.flash == null || !CombatLibrary.canRender) return;
            BladeSwell flash = Pools.Spawn(blades.flash, transform.position + Vector3.up * 1.25f + facing * 0.9f, Quaternion.LookRotation(facing));
            if (flash != null) flash.Play(act.art.flash, IsOwner && cameraRig != null && !cameraRig.isThirdPerson ? 0.55f : 1f);
        }
    }
}
