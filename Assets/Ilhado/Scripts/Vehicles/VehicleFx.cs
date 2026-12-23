using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly Color soot = new Color(0.17f, 0.15f, 0.14f, 1f);

        public ParticleSystem smokeFx;
        public ParticleSystem fireFx;
        public ParticleSystem dustFx;
        public Renderer[] panes = new Renderer[0];
        public TrailRenderer[] skidTrails = new TrailRenderer[0];
        public UnityEngine.AI.NavMeshObstacle blockade;

        float wreckShown = -1f;
        float dustTint;

        void ShowWreck()
        {
            if (wreckShown < 0f) wreckShown = Time.time;
            var block = new MaterialPropertyBlock();
            block.SetColor(baseColorId, soot);
            foreach (Renderer part in GetComponentsInChildren<Renderer>(true))
            {
                if (part is ParticleSystemRenderer) continue;
                part.SetPropertyBlock(block);
            }
            for (int i = 0; i < panes.Length; i++)
            {
                if (panes[i] != null) panes[i].enabled = false;
            }
        }

        void UpdateFx(float step)
        {
            if (!CombatLibrary.canRender) return;
            PlayerAgent local = Game.localPlayer;
            bool near = local != null && (local.transform.position - transform.position).sqrMagnitude < 170f * 170f;
            float since = wreckShown < 0f ? 0f : Time.time - wreckShown;
            bool wreck = isWreck;
            bool smoking = near && (wreck ? since < 90f : health01 < smokeBelow || trailsSmoke);
            bool burning = near && (wreck ? since < 40f : isBurning);
            Emit(smokeFx, smoking);
            Emit(fireFx, burning);
            if (smoking && smokeFx != null)
            {
                ParticleSystem.EmissionModule emission = smokeFx.emission;
                emission.rateOverTimeMultiplier = wreck ? Mathf.Lerp(9f, 2f, since / 90f) : Mathf.Lerp(8f, 2f, Mathf.InverseLerp(fireBelow, smokeBelow, health01));
            }
            bool marking = near && !wreck && motion.Value.Has(VehicleMotion.flagSlide) && !motion.Value.Has(VehicleMotion.flagAir) && speed > 3f;
            for (int i = 0; i < skidTrails.Length; i++)
            {
                if (skidTrails[i] != null && skidTrails[i].emitting != marking) skidTrails[i].emitting = marking;
            }
            float loose = near && !wreck ? DustAmount() : 0f;
            Emit(dustFx, loose > 0.02f);
            if (loose <= 0.02f || dustFx == null) return;
            ParticleSystem.EmissionModule dust = dustFx.emission;
            dust.rateOverTimeMultiplier = loose * 34f;
            dustTint -= step;
            if (dustTint > 0f || Game.terrain == null) return;
            dustTint = 0.25f;
            Vector3 position = transform.position;
            if (!Game.terrain.TryGroundColorAt(position.x, position.z, out Color ground)) return;
            ParticleSystem.MainModule main = dustFx.main;
            main.startColor = new ParticleSystem.MinMaxGradient(Color.Lerp(ground, Color.white, 0.45f), Color.Lerp(ground, Color.white, 0.12f));
        }

        protected virtual bool trailsSmoke => false;

        protected virtual float DustAmount() => 0f;

        static void Emit(ParticleSystem system, bool on)
        {
            if (system == null || system.isEmitting == on) return;
            if (on) system.Play(true);
            else system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
