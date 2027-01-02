using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class VehicleHarvester
    {
        const float stainSeconds = 45f;
        const float spitSeconds = 1.1f;
        static readonly int stainColorId = Shader.PropertyToID("_BaseColor");
        static readonly Color stainColor = new Color(0.86f, 0.24f, 0.2f, 1f);

        public ParticleSystem strawFx;
        public ParticleSystem cutFx;
        public ParticleSystem shredFx;
        public ParticleSystem mistFx;
        public ParticleSystem spitFx;
        public Renderer[] stained = new Renderer[0];

        SoundLoop bladeLoop;
        MaterialPropertyBlock stainBlock;
        float stain;
        float stainShown = -1f;
        float spitUntil;
        float harvest;
        float cropCheck;
        bool wasOn;

        void UpdateBlades(float step, bool on, bool near)
        {
            if (on != wasOn)
            {
                wasOn = on;
                if (on) Sfx.PlayAt(SfxId.HarvesterStart, bladeMiddle, 0.9f, 1f);
            }
            UpdateBladeSound(near);
            if (!near) return;
            float pace = whirl * 360f * step;
            reelAngle = Mathf.Repeat(reelAngle + pace * reelTurns, 360f);
            augerAngle = Mathf.Repeat(augerAngle + pace * augerTurns, 360f);
            chopperAngle = Mathf.Repeat(chopperAngle + pace * chopperTurns, 360f);
            screenAngle = Mathf.Repeat(screenAngle + spool * 360f * screenTurns * step, 360f);
            knifeClock = Mathf.Repeat(knifeClock + whirl * knifeBeats * step, 1f);
            if (reel != null) reel.localRotation = Quaternion.Euler(reelAngle, 0f, 0f);
            if (auger != null) auger.localRotation = Quaternion.Euler(augerAngle, 0f, 0f);
            if (chopper != null) chopper.localRotation = Quaternion.Euler(-chopperAngle, 0f, 0f);
            if (screen != null) screen.localRotation = Quaternion.Euler(screenAngle, 0f, 0f);
            if (knife != null) knife.localPosition = knifeRest + Vector3.right * (Mathf.Sin(knifeClock * Mathf.PI * 2f) * knifeReach * whirl);
            if (!CombatLibrary.canRender) return;
            UpdateHarvest(step);
            UpdateStain(step);
        }

        void UpdateBladeSound(bool near)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            if (bladeLoop == null)
            {
                if (!near || whirl <= 0f || head == null) return;
                bladeLoop = SoundLoop.Attach(reel != null ? reel : head, SfxId.HarvesterBlades, 95f);
                bladeLoop.fadeOut = 0.15f;
            }
            bladeLoop.Set(whirl > 0.02f, Mathf.Lerp(0.15f, 1f, whirl), Mathf.Lerp(0.45f, 1f, whirl) * (1f + harvest * 0.06f));
        }

        void UpdateHarvest(float step)
        {
            cropCheck -= step;
            if (whirl > 0.5f && cropCheck <= 0f)
            {
                cropCheck = 0.07f;
                int cut = CropField.Reap(bladeMiddle, head.rotation, bladeHalf + new Vector3(0f, 0.7f, -0.25f));
                FarmSystem.ReapField(this);
                cut += FarmSystem.Reap(bladeMiddle, head.rotation, bladeHalf + new Vector3(0f, 0.7f, -0.25f), this);
                float lawn = Lawn();
                harvest = cut > 0 ? 1f : Mathf.Max(Mathf.MoveTowards(harvest, 0f, 0.12f), lawn);
                if (!simulates) Weed(0.15f);
            }
            else if (whirl <= 0.5f) harvest = Mathf.MoveTowards(harvest, 0f, step * 2f);
            Carry(cutFx);
            Flow(strawFx, whirl > 0.5f && (harvest > 0.05f || Mathf.Abs(forwardSpeed) > 1.5f), Mathf.Lerp(16f, 120f, harvest));
            Flow(cutFx, whirl > 0.5f && harvest > 0.05f, 95f * harvest);
            Flow(spitFx, Time.time < spitUntil, 46f);
        }

        float Lawn()
        {
            TerrainGenerator terrain = Game.terrain;
            if (terrain == null || !terrain.isGenerated || !Near(70f)) return 0f;
            Vector3 middle = bladeMiddle;
            if (middle.y - terrain.GetHeight(middle.x, middle.z) > 2.2f || GrassField.Mow(middle, head.rotation, new Vector2(bladeHalf.x, 0.6f)) < 3) return 0f;
            return terrain.TryGroundColorAt(middle.x, middle.z, out Color ground) && ground.g > Mathf.Max(ground.r, ground.b) * 1.08f ? 0.4f : 0f;
        }

        void UpdateStain(float step)
        {
            if (isWreck) return;
            stain = Mathf.MoveTowards(stain, 0f, step / stainSeconds);
            if (Mathf.Abs(stain - stainShown) < 0.02f && (stain > 0f || stainShown <= 0f)) return;
            stainShown = stain;
            if (stainBlock == null) stainBlock = new MaterialPropertyBlock();
            stainBlock.SetColor(stainColorId, Color.Lerp(Color.white, stainColor, Mathf.Clamp01(stain * 1.4f)));
            for (int i = 0; i < stained.Length; i++)
            {
                if (stained[i] != null) stained[i].SetPropertyBlock(stain > 0f ? stainBlock : null);
            }
        }

        void Splash(Vector3 point, bool soft)
        {
            if (mistFx != null)
            {
                Carry(mistFx);
                mistFx.transform.position = point;
                mistFx.Emit(soft ? 18 : 6);
            }
            if (shredFx != null)
            {
                Carry(shredFx);
                shredFx.transform.position = point;
                shredFx.Emit(34);
            }
            spitUntil = Time.time + spitSeconds;
            if (soft) stain = 1f;
        }

        void Carry(ParticleSystem system)
        {
            if (system == null) return;
            ParticleSystem.MainModule main = system.main;
            main.emitterVelocity = velocity;
        }

        static void Flow(ParticleSystem system, bool on, float rate)
        {
            if (system == null) return;
            if (on)
            {
                ParticleSystem.EmissionModule emission = system.emission;
                emission.rateOverTimeMultiplier = rate;
                if (!system.isEmitting) system.Play(true);
                return;
            }
            if (system.isEmitting) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
