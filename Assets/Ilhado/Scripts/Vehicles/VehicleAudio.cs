using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(40)]
    [DisallowMultipleComponent]
    public class VehicleAudio : MonoBehaviour
    {
        static readonly float[] gears = { 0f, 0.19f, 0.38f, 0.6f, 0.83f, 1.12f };

        public Vehicle vehicle;
        public Transform engine;
        public float pitch = 1f;
        public float volume = 1f;
        public float driveRange = 95f;
        public float idleRange = 32f;
        public SfxId idleSound = SfxId.EngineIdle;
        public SfxId driveSound = SfxId.EngineDrive;

        SoundLoop idle;
        SoundLoop drive;
        SoundLoop skid;
        SoundLoop horn;
        int gear;
        float rpm;
        float load;
        float slip;
        float shift;
        bool running;
        bool known;

        public int currentGear => gear + 1;
        public float rpm01 => rpm;

        void Update()
        {
            if (vehicle == null || !vehicle.IsSpawned || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            bool on = vehicle.engineOn;
            if (!known)
            {
                known = true;
                running = on;
            }
            if (on != running)
            {
                running = on;
                gear = 0;
                Sfx.PlayAt(on ? vehicle.startSound : vehicle.stopSound, Source().position, 0.75f * volume, pitch);
            }
            if (!Prepare(on)) return;
            float dt = Time.deltaTime;
            VehicleMotion state = vehicle.motion.Value;
            Shift(state, dt);
            bool air = state.Has(VehicleMotion.flagAir);
            float wantedLoad = Mathf.Abs(state.power01) * (state.Has(VehicleMotion.flagBrake) && !air ? 0.6f : 1f);
            load = Mathf.Lerp(load, on ? wantedLoad : 0f, 1f - Mathf.Exp(-7f * dt));
            float moving = Mathf.Clamp01(Mathf.InverseLerp(0.12f, 0.4f, rpm));
            idle.Set(on, (1f - moving * 0.85f) * 0.6f * volume, pitch * (0.92f + rpm * 0.5f));
            drive.Set(on && (moving > 0.02f || load > 0.05f), Mathf.Max(moving, load * 0.6f) * Mathf.Lerp(0.42f, 0.8f, load) * volume, pitch * Mathf.Lerp(0.72f, 1.55f, rpm));
            float target = state.Has(VehicleMotion.flagSlide) && !air ? Mathf.Clamp01(vehicle.speed / 10f) : 0f;
            slip = Mathf.MoveTowards(slip, target, dt * 5f);
            skid.Set(slip > 0.04f, slip * 0.55f, Mathf.Lerp(0.85f, 1.1f, Mathf.Clamp01(vehicle.speed / 20f)));
            horn.Set(vehicle.isRunnable && state.Has(VehicleMotion.flagHorn), 0.85f, pitch > 0.9f ? 1f : 0.78f);
        }

        Transform Source() => engine != null ? engine : transform;

        bool Prepare(bool on)
        {
            if (idle != null) return true;
            if (!on && !vehicle.isDriven) return false;
            idle = SoundLoop.Attach(Source(), idleSound, idleRange);
            drive = SoundLoop.Attach(Source(), driveSound, driveRange);
            skid = SoundLoop.Attach(transform, SfxId.TireSkid, 55f);
            horn = SoundLoop.Attach(Source(), vehicle.hornSound, 150f);
            horn.fadeIn = 0.02f;
            horn.fadeOut = 0.06f;
            horn.randomStart = false;
            return true;
        }

        void Shift(VehicleMotion state, float dt)
        {
            float pace = Mathf.Abs(vehicle.forwardSpeed) / Mathf.Max(1f, vehicle.topSpeed);
            if (state.Has(VehicleMotion.flagReverse)) gear = 0;
            else
            {
                int before = gear;
                while (gear < gears.Length - 2 && pace > gears[gear + 1]) gear++;
                while (gear > 0 && pace < gears[gear] - 0.05f) gear--;
                if (gear > before && load > 0.3f) shift = 0.16f;
            }
            shift = Mathf.Max(0f, shift - dt);
            float inside = Mathf.InverseLerp(gears[gear], gears[gear + 1], pace);
            float target = gear == 0 ? Mathf.Lerp(0.05f, 0.98f, inside) : Mathf.Lerp(0.4f, 0.98f, inside);
            if (state.Has(VehicleMotion.flagReverse)) target = Mathf.Lerp(0.1f, 0.9f, Mathf.Clamp01(pace / 0.34f));
            if (state.Has(VehicleMotion.flagAir) || state.Has(VehicleMotion.flagSlide)) target = Mathf.Max(target, Mathf.Abs(state.power01) * 0.95f);
            else if (pace < 0.03f) target = Mathf.Max(target, Mathf.Abs(state.power01) * 0.3f);
            if (shift > 0f) target *= 0.72f;
            rpm = Mathf.Lerp(rpm, target, 1f - Mathf.Exp(-(target < rpm ? 9f : 7f) * dt));
        }
    }
}
