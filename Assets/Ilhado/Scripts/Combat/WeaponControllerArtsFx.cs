using UnityEngine;

namespace Ilhado
{
    public partial class WeaponController
    {
        SlashRibbon viewRibbon;
        SlashRibbon worldRibbon;
        BladeGlow viewGlow;
        BladeGlow worldGlow;
        bool dressed;

        void DressArt()
        {
            Undress(ref viewGlow);
            Undress(ref worldGlow);
            DropShields();
            if (viewRibbon != null) viewRibbon.Clear();
            if (worldRibbon != null) worldRibbon.Clear();
            dressed = false;
        }

        static void Undress(ref BladeGlow glow)
        {
            if (glow != null) Destroy(glow.gameObject);
            glow = null;
        }

        void ClearArtFx()
        {
            Undress(ref viewGlow);
            Undress(ref worldGlow);
            DropShields();
            if (viewRibbon != null) Destroy(viewRibbon.gameObject);
            if (worldRibbon != null) Destroy(worldRibbon.gameObject);
            viewRibbon = null;
            worldRibbon = null;
            ClearStreaks();
        }

        void WearArt(MeleeLibrary library)
        {
            dressed = true;
            WearShield();
            BladeGlow prefab = GlowOf(act.art, library);
            if (prefab == null) return;
            Transform held = player != null && player.model != null ? player.model.heldItemTransform : null;
            if (held != null) worldGlow = Wear(prefab, held, false);
            if (IsOwner && viewModel != null && viewModel.weaponPivot != null) viewGlow = Wear(prefab, viewModel.weaponPivot, true);
            Greet();
            if (act.art.deflects) Sfx.PlayAt(SfxId.LightOn, transform.position + Vector3.up * 1.2f, 0.7f, act.art.voice);
        }

        BladeGlow Wear(BladeGlow prefab, Transform holder, bool view)
        {
            BladeGlow glow = Instantiate(prefab, holder);
            glow.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            glow.Dress(view ? Layers.viewModel : holder.gameObject.layer, view);
            glow.Snap();
            return glow;
        }

        internal void LateArts()
        {
            if (act.art == null && heldTool == null && viewRibbon == null && worldRibbon == null && viewStreak == null && worldStreak == null) return;
            MeleeLibrary library = MeleeLibrary.instance;
            if (library == null || !CombatLibrary.canRender) return;
            bool armed = act.art != null && player != null && player.isAlive;
            if (armed && !dressed) WearArt(library);
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            bool first = IsOwner && cameraRig != null && cameraRig.isActive && !cameraRig.isThirdPerson;
            CharacterModel model = player != null ? player.model : null;
            bool held = armed && model != null && model.heldRenderer != null && model.heldRenderer.enabled && model.heldItem == heldItem;
            bool full = act.art == null || !act.art.wave || player != null && player.vitals != null && player.vitals.health01 >= waveHealth;
            LateStreak(library, model, first, model != null && model.heldRenderer != null && model.heldRenderer.enabled && model.heldItem == heldItem, dt);
            float effort = act.move == null ? 0f : act.charging ? act.charge01 * 0.8f : act.cutting ? 1f : 0.3f;
            if (viewGlow != null)
            {
                viewGlow.Light(armed && full && Time.time > drawUntil - drawLength * 0.7f);
                viewGlow.Step(first && armed, effort, dt);
            }
            if (worldGlow != null)
            {
                worldGlow.Light(armed && full);
                worldGlow.Step(held && !first, effort, dt);
            }
            LateAbismo(first, armed, held, dt);
            bool cut = armed && act.cutting && !act.move.bash;
            if (act.hold > 0f) dt *= 0.2f;
            if (first && viewModel != null)
            {
                if (viewRibbon == null && library.ribbon != null)
                {
                    viewRibbon = Instantiate(library.ribbon, viewModel.transform.parent);
                    viewRibbon.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                    viewRibbon.Dress(Layers.viewModel);
                }
                Trace(viewRibbon, viewModel.transform, viewRibbon.transform, cut, 0.62f, dt);
            }
            else if (viewRibbon != null) viewRibbon.Clear();
            if (model == null || model.holdPoint == null || first)
            {
                if (worldRibbon != null) worldRibbon.Clear();
                return;
            }
            if (worldRibbon == null && library.ribbon != null)
            {
                worldRibbon = Instantiate(library.ribbon);
                worldRibbon.Dress(0);
            }
            Trace(worldRibbon, model.holdPoint, null, cut && held, 1.8f, dt);
        }

        void Trace(SlashRibbon ribbon, Transform hand, Transform space, bool emit, float share, float dt)
        {
            if (ribbon == null) return;
            MeleeArt art = act.art;
            ribbon.Wear(TrailOf(art));
            float slide = art == null ? 0f : space == null ? art.slide : art.viewSlide;
            float hook = art != null ? art.hook : 0f;
            Vector3 root = hand.TransformPoint(Vector3.forward * (slide + (art != null ? Mathf.Lerp(art.bladeFrom, art.bladeTo, 0.25f) : 0.2f)) + Vector3.down * (hook > 0f ? hook * art.hookRoot : 0f));
            Vector3 tip = hand.TransformPoint(Vector3.forward * (slide + (art != null ? art.bladeTo - art.hookBack : 0.9f)) + Vector3.down * hook);
            if (space != null)
            {
                root = space.InverseTransformPoint(root);
                tip = space.InverseTransformPoint(tip);
            }
            Color hot = art != null ? art.hot : Color.white;
            hot.a = Mathf.Min(1f, hot.a * share);
            ribbon.Step(root, tip, emit, (art != null ? art.trailLife : 0.13f) * (space != null ? 1f : 1.6f), hot, art != null ? art.cold : Color.clear, dt);
        }

        void SwingSound(MeleeMove move, bool own)
        {
            MeleeArt art = act.art;
            SfxId sound = move.ownVoice ? move.voiceSwing : move.heavy ? art.heavySwing : art.swing;
            float pitch = art.voice * move.pitch * Random.Range(0.97f, 1.03f);
            ArtSwing(move, own);
            if (own) Sfx.Play(sound, move.heavy ? 0.85f : 0.65f, pitch);
            else Sfx.PlayAt(sound, transform.position + Vector3.up * 1.3f, move.heavy ? 0.9f : 0.7f, pitch);
        }

        void ChargeGlint()
        {
            Sfx.Play(act.art.wave ? SfxId.HeroCharge : SfxId.SwordReady, 0.8f, act.art.voice);
            kicked?.Invoke(0.05f);
            SurgeSoul(1f);
            MeleeLibrary library = MeleeLibrary.instance;
            if (library == null || library.chargeGlint == null || !CombatLibrary.canRender) return;
            bool first = cameraRig != null && !cameraRig.isThirdPerson && viewModel != null;
            Transform hand = first ? viewModel.transform : player.model != null ? player.model.holdPoint : null;
            if (hand == null) return;
            GameObject glint = Vfx.Spawn(library.chargeGlint, hand.TransformPoint(Vector3.forward * (act.art.bladeTo * 0.8f + (first ? act.art.viewSlide : act.art.slide))), Quaternion.identity, first ? 0.6f : 1f, hand);
            if (glint == null) return;
            foreach (Transform part in glint.GetComponentsInChildren<Transform>(true)) part.gameObject.layer = first ? Layers.viewModel : 0;
        }

        void FoeFx(Vector3 point, Vector3 normal, MeleeArt art, bool strong, bool local)
        {
            CombatLibrary lib = Library();
            MeleeLibrary library = MeleeLibrary.instance;
            if (lib != null) ProjectileSystem.SpawnEffect(lib.impactFlesh, point, normal, strong ? 1.35f : 1f);
            if (art.spark >= 0) ArtSpark(art, point, normal, strong);
            else if (library != null) ProjectileSystem.SpawnEffect(art.venom ? library.venomHit : art.deflects ? library.lightSpark : library.cutSpark, point, normal, strong ? 1.4f : 1f);
            MeleeMove move = act.move;
            SfxId sound = move != null && move.ownVoice ? move.voiceHit : art.hit;
            float pitch = move != null && move.note > 0f ? move.note : art.voice * (strong ? 0.86f : 1f) * Random.Range(0.94f, 1.06f);
            if (local) Sfx.Play(sound, strong ? 1f : 0.85f, pitch);
            else Sfx.PlayAt(sound, point, strong ? 1f : 0.85f, pitch);
        }

        void SurfaceFx(Vector3 point, Vector3 normal, MeleeSurface surface)
        {
            CombatLibrary lib = Library();
            MeleeLibrary library = MeleeLibrary.instance;
            bool wood = surface == MeleeSurface.Wood || surface == MeleeSurface.Leaves;
            if (lib != null) ProjectileSystem.SpawnEffect(wood ? lib.impactWood : surface == MeleeSurface.Metal ? lib.impactMetal : lib.impactDirt, point, normal, 1f);
            if (library != null && (act.art.deflects || !wood)) ProjectileSystem.SpawnEffect(act.art.deflects ? library.lightSpark : library.cutSpark, point, normal, 1f);
            Sfx.PlayAt(act.art.deflects ? SfxId.LightHit : wood ? SfxId.ChopWood : SfxId.GuardBlock, point, 0.6f, Random.Range(1.05f, 1.25f));
            if (act.move == null || !Plants(act.move, normal)) Scrape(IsOwner);
        }

        void GroundFx(MeleeMove move, Vector3 feet, Vector3 forward, float power, bool own)
        {
            MeleeLibrary library = MeleeLibrary.instance;
            float reach = move.radius > 0f ? move.radius : move.range;
            if (move.radius > 0f)
            {
                Vector3 place = Floor(feet + forward * (move.arc >= 300f || move.shape == MeleeShape.Plunge ? 0.4f : 1.4f));
                if (library != null) ProjectileSystem.SpawnEffect(library.slamDust, place, Vector3.up, reach / 3f);
                Sfx.PlayAt(SfxId.SlamGround, place, Mathf.Clamp(0.45f + reach * 0.12f, 0.5f, 1f), Mathf.Lerp(1.15f, 0.8f, reach / 4.6f));
                if (own && cameraRig != null) cameraRig.AddShake(0.12f + reach * 0.07f);
            }
            if (move.ring && act.art != null && act.art.wave && library != null) ProjectileSystem.SpawnEffect(library.lightRing, feet + Vector3.up * 0.9f, Vector3.up, reach / 4f);
            if (move.ring && act.art != null && act.art.soul >= 0) ArtRing(move, feet, power, own);
            if (own && IsSpawned) GroundRpc(act.index);
        }

        [Unity.Netcode.Rpc(Unity.Netcode.SendTo.NotMe, InvokePermission = Unity.Netcode.RpcInvokePermission.Owner)]
        void GroundRpc(int index)
        {
            MeleeMove move = act.art != null ? act.art.Move(index) : null;
            if (move != null) GroundFx(move, transform.position, transform.forward, 1f, false);
        }

        void GuardSpark(Vector3 point, Vector3 facing, byte kind)
        {
            MeleeLibrary library = MeleeLibrary.instance;
            if (act.art == null) return;
            bool light = act.art.deflects;
            if (library != null) ProjectileSystem.SpawnEffect(kind == 1 ? library.parrySpark : light ? library.lightSpark : library.blockSpark, point, facing, kind == 1 ? 1.2f : 1f);
            if (kind == 1 && act.art.flash > 0f) FlashFx(point, facing);
            SfxId sound = kind == 2 ? SfxId.LightDeflect : kind == 1 ? SfxId.ParryClang : light ? SfxId.LightHit : SfxId.GuardBlock;
            Sfx.PlayAt(sound, point, kind == 1 ? 1f : 0.8f, Random.Range(0.95f, 1.06f));
        }

        void ShowWave(Vector3 origin, Vector3 direction, float roll, float scale)
        {
            Sfx.PlayAt(SfxId.HeroBeam, origin, 0.8f, scale > 1.2f ? 0.86f : Random.Range(0.98f, 1.05f));
            MeleeLibrary library = MeleeLibrary.instance;
            if (library == null || library.wave == null || !CombatLibrary.canRender) return;
            BladeWave wave = Pools.Spawn(library.wave, origin, Quaternion.LookRotation(direction));
            if (wave != null) wave.Launch(roll, scale);
        }
    }
}
