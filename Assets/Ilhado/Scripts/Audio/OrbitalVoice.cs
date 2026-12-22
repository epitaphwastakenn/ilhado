using UnityEngine;

namespace Ilhado
{
    public class OrbitalVoice : MonoBehaviour
    {
        const float chargeSeconds = 6f;

        public AudioSource alarm;
        public AudioSource charge;
        public AudioSource impact;
        public AudioSource roar;
        public AudioSource ember;
        public AudioSource echo;
        public AudioSource crack;
        public AudioSource sizzle;
        public float alarmVolume = 0.75f;
        public float chargeVolume = 0.95f;
        public float impactVolume = 1f;
        public float roarVolume = 0.95f;
        public float emberVolume = 0.55f;
        public float echoVolume = 0.5f;
        public float endVolume = 0.62f;
        public float crackVolume = 0.95f;
        public float sizzleVolume = 0.6f;

        OrbitalData strike;
        AudioLowPassFilter[] filters;
        AudioSource[] sources;
        int alarms;
        bool charged;
        bool struck;
        bool echoed;
        bool ended;
        float muffle = 1f;
        float ceiling = 22000f;
        float senseTimer;
        float nextArc;
        Vector3 heardAt;
        bool bent;

        void Awake()
        {
            sources = new[] { alarm, charge, impact, roar, ember, echo, crack, sizzle };
            filters = new AudioLowPassFilter[sources.Length];
            for (int i = 0; i < sources.Length; i++) filters[i] = sources[i] != null ? sources[i].GetComponent<AudioLowPassFilter>() : null;
        }

        public void Begin(OrbitalData data)
        {
            strike = data;
            alarms = 0;
            charged = false;
            struck = false;
            echoed = false;
            ended = false;
            senseTimer = 0f;
            nextArc = 0f;
        }

        public void Silence()
        {
            if (sources == null) return;
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i] != null) sources[i].Stop();
            }
        }

        static AudioClip Clip(SfxId id, int variant = 0)
        {
            SfxPlayer player = SfxPlayer.instance;
            AudioClip[] clips = player != null && player.isReady ? player.ClipsOf(id) : null;
            return clips != null && clips.Length > 0 ? clips[variant % clips.Length] : null;
        }

        static float Carry(float distance, float reach, float power) => 1f / (1f + Mathf.Pow(distance / reach, power));

        public void Pose(Vector3 spot, float age)
        {
            GunAudio ears = GunAudio.instance;
            if (ears == null || !ears.TryListener(out Vector3 ear)) return;
            float distance = Vector3.Distance(ear, spot + Vector3.up * Mathf.Clamp(ear.y - spot.y, 0f, 200f));
            Sense(spot);
            float late = distance / OrbitalPlan.soundSpeed;
            float heard = age - late;
            transform.position = bent ? heardAt : spot + Vector3.up * 6f;
            Alarm(heard, distance);
            Charge(heard, distance);
            Impact(heard, distance);
            Roar(heard, distance);
            Sizzle(heard, distance, spot);
            Echo(heard, distance);
            End(heard, distance);
            Ember(heard, distance);
        }

        void Sense(Vector3 spot)
        {
            senseTimer -= Time.deltaTime;
            if (senseTimer > 0f) return;
            senseTimer = 0.2f;
            bool audible = SoundSpace.Resolve(spot + Vector3.up * 40f, 6000f, true, out SoundSpace.Heard sound);
            muffle = audible ? Mathf.Max(0.3f, sound.gain) : 0.3f;
            ceiling = audible ? Mathf.Max(420f, sound.cutoff) : 420f;
            bent = audible && !sound.direct;
            heardAt = sound.position;
        }

        void Tone(int index, float volume, float cutoff)
        {
            AudioSource source = sources[index];
            source.volume = Mathf.Clamp01(volume * muffle);
            if (filters[index] != null) filters[index].cutoffFrequency = Mathf.Clamp(Mathf.Min(cutoff, ceiling), 120f, 22000f);
        }

        void Alarm(float heard, float distance)
        {
            if (alarm == null) return;
            Tone(0, alarmVolume * Carry(distance, 110f, 1.7f), 22000f * Carry(distance, 160f, 1.2f));
            if (alarms >= 2 || heard < 0.25f + alarms * 2.6f || heard > 5.4f) return;
            alarms++;
            Fire(alarm, SfxId.OrbitalAlarm, 1f, heard - 0.25f - (alarms - 1) * 2.6f);
        }

        void Charge(float heard, float distance)
        {
            if (charge == null || heard > OrbitalPlan.stop) return;
            float start = OrbitalPlan.ignite - OrbitalPlan.hush - chargeSeconds;
            Tone(1, chargeVolume * Carry(distance, 170f, 1.35f), 22000f * Carry(distance, 170f, 1.25f));
            if (charged || heard < start || heard > OrbitalPlan.ignite - 0.6f) return;
            charged = true;
            Fire(charge, SfxId.OrbitalCharge, 1f, heard - start);
        }

        void Impact(float heard, float distance)
        {
            if (impact == null) return;
            float open = 22000f * Carry(distance, 130f, 1.35f) + 500f;
            Tone(2, impactVolume * Carry(distance, 1100f, 1.3f), open);
            if (crack != null) Tone(6, crackVolume * Carry(distance, 900f, 1.3f), open * 1.4f);
            if (struck || heard < OrbitalPlan.ignite || heard > OrbitalPlan.ignite + 2f) return;
            struck = true;
            impact.spread = Mathf.Lerp(150f, 40f, distance / 300f);
            Fire(impact, SfxId.OrbitalImpact, Mathf.Lerp(1f, 0.86f, Mathf.Clamp01(distance / 700f)), heard - OrbitalPlan.ignite);
            if (crack != null) Fire(crack, distance < 380f ? SfxId.ThunderNear : SfxId.ThunderFar, 0.84f, heard - OrbitalPlan.ignite, strike.seed);
        }

        void Roar(float heard, float distance)
        {
            if (roar == null) return;
            float begin = OrbitalPlan.ignite + 0.04f;
            float end = OrbitalPlan.stop + OrbitalPlan.dying;
            bool on = heard > begin && heard < end;
            if (!on)
            {
                if (roar.isPlaying) roar.Stop();
                return;
            }
            float fall = Mathf.Clamp01((heard - OrbitalPlan.stop) / OrbitalPlan.dying);
            float open = Mathf.Clamp01((heard - begin) / 0.25f);
            Tone(3, roarVolume * open * (1f - fall) * Carry(distance, 190f, 1.4f), 22000f * Carry(distance, 120f, 1.3f) + 260f);
            roar.pitch = Mathf.Lerp(1f + 0.05f * Mathf.Sin(heard * 7f), 0.42f, fall);
            if (roar.isPlaying) return;
            roar.clip = Clip(SfxId.OrbitalBeam);
            roar.loop = true;
            roar.spread = Mathf.Lerp(120f, 30f, distance / 250f);
            if (roar.clip != null) roar.Play();
        }

        void Sizzle(float heard, float distance, Vector3 spot)
        {
            if (sizzle == null) return;
            bool on = heard > OrbitalPlan.ignite + 0.1f && heard < OrbitalPlan.stop + OrbitalPlan.dying && distance < 260f;
            if (!on)
            {
                if (sizzle.isPlaying) sizzle.Stop();
                return;
            }
            float open = Mathf.Clamp01((heard - OrbitalPlan.ignite) / 0.6f) * Mathf.Clamp01((OrbitalPlan.stop + OrbitalPlan.dying - heard) / OrbitalPlan.dying);
            Tone(7, sizzleVolume * open * Carry(distance, 48f, 1.8f), 16000f);
            sizzle.pitch = 0.74f + 0.08f * Mathf.PerlinNoise(heard * 3f, 0.7f);
            if (!sizzle.isPlaying)
            {
                sizzle.clip = Clip(SfxId.FlamerLoop);
                sizzle.loop = true;
                if (sizzle.clip != null) sizzle.Play();
            }
            if (distance > 75f || heard < nextArc) return;
            nextArc = heard + Random.Range(0.12f, 0.42f);
            Sfx.PlayAt(SfxId.ElectricArc, spot + new Vector3(Random.Range(-5f, 5f), Random.Range(1f, 9f), Random.Range(-5f, 5f)), Random.Range(0.5f, 0.95f), Random.Range(0.6f, 0.95f));
        }

        void Ember(float heard, float distance)
        {
            if (ember == null || heard < OrbitalPlan.stop + 0.2f) return;
            float cool = 1f - Mathf.Clamp01((heard - OrbitalPlan.stop) / 26f);
            if (cool <= 0f || distance > 120f)
            {
                if (ember.isPlaying) ember.Stop();
                return;
            }
            AudioClip sizzle = FireAudio.Roar();
            if (!ember.isPlaying)
            {
                ember.clip = sizzle;
                ember.loop = true;
                ember.pitch = 1.25f;
                ember.Play();
            }
            Tone(4, emberVolume * cool * cool * Mathf.Clamp01((heard - OrbitalPlan.stop) / 1.2f) * Carry(distance, 26f, 2f), 9000f);
        }

        void Echo(float heard, float distance)
        {
            if (echo == null) return;
            Tone(5, echoVolume * Carry(distance, 1600f, 1.4f), 620f);
            if (echoed || heard < OrbitalPlan.ignite + 1.15f || heard > OrbitalPlan.ignite + 3f) return;
            echoed = true;
            Fire(echo, SfxId.OrbitalImpact, 0.58f, 0f);
        }

        void End(float heard, float distance)
        {
            if (charge == null || heard < OrbitalPlan.stop) return;
            Tone(1, endVolume * Carry(distance, 420f, 1.4f), 5200f * Carry(distance, 200f, 1.2f) + 300f);
            float moment = OrbitalPlan.stop + OrbitalPlan.dying * 0.7f;
            if (ended || heard < moment || heard > moment + 1.5f) return;
            ended = true;
            Fire(charge, SfxId.OrbitalImpact, 0.82f, heard - moment);
        }

        void Fire(AudioSource source, SfxId id, float pitch, float skip, int variant = 0)
        {
            AudioClip clip = Clip(id, variant);
            if (clip == null || skip > clip.length - 0.05f) return;
            source.clip = clip;
            source.pitch = pitch;
            source.time = Mathf.Max(0f, skip);
            source.Play();
        }
    }
}
