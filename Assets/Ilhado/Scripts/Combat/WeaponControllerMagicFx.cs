using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        static readonly Vector3 bookOffset = new Vector3(0f, 0.045f, 0.02f);
        static readonly Vector3 orbOffset = new Vector3(0f, 0.17f, 0.01f);
        static readonly Color fallTint = new Color(0.3f, 0.78f, 1f, 1f);
        static readonly Color haloLume = new Color(0.42f, 0.82f, 1f, 1f);
        static readonly Color haloVoid = new Color(0.62f, 0.44f, 1f, 1f);
        static readonly Color deniedTint = new Color(1f, 0.25f, 0.2f, 1f);

        WeaponDefinition magicWeapon;
        int magicVersion = -1;
        MagicGear handView;
        MagicGear handWorld;
        MagicGear palmView;
        MagicGear palmWorld;
        MagicSigil aimSigil;
        MagicHalo halo;
        float aimStrength;
        Vector3 aimPoint;
        Vector3 aimNormal = Vector3.up;
        bool aimValid;

        public bool fallAims => aimValid;

        void UpdateMagicFx()
        {
            WeaponDefinition weapon = heldWeapon;
            bool magical = weapon != null && weapon.isMagic && standing;
            if (!IsOwner) WatchMagic(weapon, magical);
            if (!CombatLibrary.canRender) return;
            if (magicWeapon != null && (!magical || magicVersion != heldVersionValue)) DropMagicGear();
            AimFall(weapon, magical);
            if (!magical) return;
            if (magicWeapon == null) FitMagicGear(weapon);
            MagicState state = magicState;
            bool first = ownFirstPerson;
            bool book = weapon.magic == MagicKind.Fall;
            bool shownWorld = !first && player.model != null && !player.model.isDead;
            Drive(handView, first && !(book ? viewModel.hidesPalm : viewModel.hidesMagic), state);
            Drive(palmView, first && !viewModel.hidesPalm, state);
            Drive(handWorld, shownWorld, state);
            Drive(palmWorld, shownWorld && player.model.palmFree, state);
            GlowMagic(first);
            CastHalo(weapon, first);
        }

        void CastHalo(WeaponDefinition weapon, bool first)
        {
            if (halo == null) return;
            Transform view = cameraRig != null && cameraRig.worldCamera != null ? cameraRig.worldCamera.transform : null;
            MagicGear lit = handView != null && weapon.magic != MagicKind.Fall ? handView : palmView;
            if (!first || view == null || lit == null || !lit.gameObject.activeSelf)
            {
                halo.Hide();
                return;
            }
            float reach = weapon.magic == MagicKind.Lume ? 1f : 0.7f;
            halo.Shine(view, cameraRig.viewModelCamera, weapon.magic == MagicKind.Void ? haloVoid : haloLume, (0.55f + 0.5f * lit.glow + 1.6f * lit.flare) * reach, 9f * reach + 3f * lit.flare);
        }

        void GlowMagic(bool first)
        {
            MagicGear lit = first ? handView != null ? handView : palmView : handWorld != null ? handWorld : palmWorld;
            if (lit == null) return;
            if (heavyBlock == null) heavyBlock = new MaterialPropertyBlock();
            heavyBlock.SetColor(emissionId, Color.white * lit.glow);
            Renderer held = player.model != null ? player.model.heldRenderer : null;
            if (first) (paintedView = viewModel.weaponRenderer).SetPropertyBlock(heavyBlock);
            else if (held != null) (paintedWorld = held).SetPropertyBlock(heavyBlock);
        }

        static void Drive(MagicGear gear, bool visible, in MagicState state)
        {
            if (gear == null) return;
            if (gear.gameObject.activeSelf != visible) gear.gameObject.SetActive(visible);
            if (visible) gear.Show(state, Mathf.Min(Time.deltaTime, 0.05f));
        }

        void FitMagicGear(WeaponDefinition weapon)
        {
            magicWeapon = weapon;
            magicVersion = heldVersionValue;
            MagicLibrary fx = MagicLibrary.instance;
            if (fx == null || !fx.TrySet(weapon.magic, out MagicSet set)) return;
            Transform hold = player.model != null ? player.model.holdPoint : null;
            if (IsOwner && viewModel != null)
            {
                viewModel.ReadyMagic();
                if (fx.halo != null) halo = Instantiate(fx.halo).gameObject.AddComponent<MagicHalo>();
                handView = Fit(set.handView, viewModel.magicHand);
                palmView = Fit(set.palmView, viewModel.magicPalm);
            }
            if (hold == null) return;
            handWorld = Fit(set.handWorld, hold);
            palmWorld = Fit(set.palmWorld, player.model.transform);
        }

        static MagicGear Fit(MagicGear prefab, Transform parent)
        {
            if (prefab == null || parent == null) return null;
            MagicGear gear = Instantiate(prefab, parent, false);
            if (parent.gameObject.layer == Layers.player) Layers.Spread(gear.transform, Layers.player);
            gear.gameObject.SetActive(false);
            return gear;
        }

        void DropMagicGear()
        {
            if (handView != null) Destroy(handView.gameObject);
            if (handWorld != null) Destroy(handWorld.gameObject);
            if (palmView != null) Destroy(palmView.gameObject);
            if (palmWorld != null) Destroy(palmWorld.gameObject);
            if (halo != null) Destroy(halo.gameObject);
            if (paintedView != null) paintedView.SetPropertyBlock(null);
            if (paintedWorld != null) paintedWorld.SetPropertyBlock(null);
            handView = null;
            handWorld = null;
            palmView = null;
            palmWorld = null;
            halo = null;
            paintedView = null;
            paintedWorld = null;
            magicWeapon = null;
        }

        void ClearMagic()
        {
            DropMagicGear();
            if (aimSigil != null) Pools.Despawn(aimSigil.gameObject);
            aimSigil = null;
        }

        internal void LateMagic()
        {
            if (palmWorld == null || !palmWorld.gameObject.activeSelf || player.model == null) return;
            if (!player.model.TryPalm(out Vector3 palm, out Quaternion facing)) return;
            bool book = magicWeapon != null && magicWeapon.magic == MagicKind.Fall;
            Quaternion turn = book ? facing * Quaternion.Euler(-34f + 8f * magicPower, 0f, 0f) : facing;
            palmWorld.transform.SetPositionAndRotation(palm + facing * (book ? bookOffset : orbOffset), turn);
        }

        void AimFall(WeaponDefinition weapon, bool magical)
        {
            bool aims = IsOwner && magical && weapon.magic == MagicKind.Fall && (isWeaving || isAiming);
            if (aims)
            {
                aimValid = FindFall(weapon, out Vector3 point, out Vector3 normal);
                if (aimValid)
                {
                    bool leap = aimStrength < 0.02f || (point - aimPoint).sqrMagnitude > 36f;
                    aimPoint = leap ? point : Vector3.Lerp(aimPoint, point, 1f - Mathf.Exp(-26f * Time.deltaTime));
                    aimNormal = leap ? normal : Vector3.Slerp(aimNormal, normal, 1f - Mathf.Exp(-14f * Time.deltaTime));
                }
            }
            bool keeps = magical && castAge < 0.28f;
            aimStrength = Mathf.MoveTowards(aimStrength, aims && aimValid ? isWeaving ? 1f : 0.45f : keeps ? aimStrength : 0f, Time.deltaTime * (aims ? 6f : 5f));
            MagicLibrary fx = MagicLibrary.instance;
            if (aimStrength <= 0f || fx == null || fx.aim == null)
            {
                if (aimSigil != null) Pools.Despawn(aimSigil.gameObject);
                aimSigil = null;
                return;
            }
            if (aimSigil == null) aimSigil = Pools.Spawn(fx.aim, aimPoint, Quaternion.identity);
            if (aimSigil == null) return;
            bool ready = weapon != null && weapon.isMagic && Afford(weapon, weapon.energyCost.x);
            aimSigil.Place(aimPoint + Vector3.up * 0.05f, aimNormal, weapon != null && weapon.explosionRadius > 0f ? weapon.explosionRadius : 4f);
            aimSigil.Hurry(1f + 2f * magicPower);
            aimSigil.Paint(ready || keeps ? fallTint : deniedTint, Mathf.Clamp01(0.3f + aimStrength), 0.55f * aimStrength, 0f);
        }

        Vector3 PalmPoint(Vector3 fallback)
        {
            Transform view = cameraRig != null && cameraRig.worldCamera != null ? cameraRig.worldCamera.transform : null;
            if (ownFirstPerson && view != null) return fallback;
            return palmWorld != null && palmWorld.gameObject.activeSelf ? palmWorld.transform.position : fallback;
        }

        void CastFx(MagicKind kind, int power, Vector3 from, Vector3 direction, bool own)
        {
            SfxId sound = kind == MagicKind.Lume ? SfxId.LumeCast : kind == MagicKind.Void ? SfxId.VoidCast : SfxId.TomeOpen;
            float pitch = (kind == MagicKind.Lume ? power > 0 ? 0.86f : 1.12f : 1f) * Random.Range(0.97f, 1.03f);
            float volume = kind == MagicKind.Lume && power == 0 ? 0.75f : 1f;
            if (own) Sfx.Play(sound, volume, pitch);
            else Sfx.PlayAt(sound, from, volume, pitch);
            MagicLibrary fx = MagicLibrary.instance;
            if (fx == null || !CombatLibrary.canRender) return;
            bool first = own && ownFirstPerson;
            GameObject flash = fx.FlashOf(kind, first);
            if (flash == null) return;
            Transform parent = first ? viewModel.muzzle : null;
            Vector3 at = first ? viewModel.muzzle.position : from;
            Vfx.Spawn(flash, at, first ? viewModel.muzzle.rotation : Quaternion.LookRotation(direction), power > 0 ? 1.35f : 1f, parent);
        }
    }
}
