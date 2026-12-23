using UnityEngine;

namespace Ilhado
{
    public class JetSound : MonoBehaviour
    {
        public SoundLoop roar;
        public SoundLoop whine;
        public SoundLoop burner;
        public SoundLoop wind;
        public float depth = 1f;

        float spin;
        float load;
        float inside;
        bool ready;

        void Prepare()
        {
            ready = true;
            if (roar != null) roar.clip = HeliAudio.Wind();
            if (whine != null) whine.clip = HeliAudio.Turbine();
            if (burner != null) burner.clip = FireAudio.Roar();
            if (wind != null) wind.clip = HeliAudio.Wind();
        }

        public void Tick(VehicleJet jet, float step)
        {
            if (!ready)
            {
                if (!jet.engineOn) return;
                Prepare();
            }
            PlayerAgent local = Game.localPlayer;
            bool riding = local != null && local.seat != null && local.seat.isSeated && local.seat.vehicle == jet;
            bool enclosed = riding && local.cameraRig != null && !local.cameraRig.isThirdPerson;
            inside = Mathf.Lerp(inside, enclosed ? 1f : 0f, 1f - Mathf.Exp(-6f * step));
            spin = Mathf.MoveTowards(spin, jet.engineOn ? 1f : 0f, step / (jet.engineOn ? 1.6f : 3.5f));
            float power = Mathf.Clamp01(jet.motion.Value.power01 + (jet.isBoosting ? 0.35f : 0f));
            load = Mathf.Lerp(load, power * spin, 1f - Mathf.Exp(-2.6f * step));
            float ride = riding ? Mathf.Lerp(0.62f, 0.4f, inside) : 1f;
            Drive(roar, spin * (0.38f + load * 0.62f) * ride, (0.36f + load * 0.34f) * depth);
            Drive(whine, spin * (0.34f + load * 0.16f) * ride, (0.7f + spin * 0.55f + load * 0.75f) * depth);
            Drive(burner, jet.isBoosting ? 0.85f * ride : 0f, 0.62f * depth);
            Drive(wind, riding ? Mathf.Clamp01((jet.speed - 16f) / 60f) * Mathf.Lerp(0.5f, 0.32f, inside) : 0f, 0.75f + jet.speed * 0.006f);
        }

        static void Drive(SoundLoop loop, float volume, float pitch)
        {
            if (loop != null) loop.Set(volume > 0.004f, volume, pitch);
        }
    }
}
