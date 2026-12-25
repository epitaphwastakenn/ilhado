using UnityEngine;

namespace Ilhado
{
    public sealed class SecretDoor : MonoBehaviour
    {
        const float openSeconds = 4.4f;
        const float closeSeconds = 3.6f;
        const float leadTravel = 1.045f;
        const float backStart = 0.545f;
        const float clampLift = 0.3f;
        const float denySeconds = 1.1f;
        const float lampReach = 42f;

        public Transform leadLeft;
        public Transform leadRight;
        public Transform backLeft;
        public Transform backRight;
        public Transform clamp;
        public GameObject lockedGlow;
        public GameObject openGlow;
        public GameObject deniedGlow;
        public GameObject reader;
        public Light lamp;
        public Color lockedColor = Color.white;
        public Color openColor = Color.green;
        public Color deniedColor = Color.red;
        public float lampIntensity = 2.2f;
        public ParticleSystem[] steam = new ParticleSystem[0];
        public ParticleSystem dust;

        float clock;
        float denied = -1f;
        bool hissed;
        bool dusted;

        public SecretPlace place { get; private set; }
        public int index { get; private set; }
        public bool isOpen { get; private set; }
        public bool isMoving => enabled;
        public float openness => Mathf.Clamp01(clock / openSeconds);
        public Vector3 center => transform.position + Vector3.up * 1.3f;

        public void Setup(int number, SecretPlace source)
        {
            index = number;
            place = source;
            clock = 0f;
            isOpen = false;
            denied = -1f;
            Pose();
            Light();
            enabled = false;
        }

        public void SetOpen(bool open, bool instant)
        {
            if (open == isOpen && !instant) return;
            isOpen = open;
            denied = -1f;
            hissed = false;
            dusted = false;
            Light();
            if (instant)
            {
                clock = open ? openSeconds : 0f;
                Finish();
                return;
            }
            enabled = true;
            Sfx.PlayAt(open ? SfxId.VaultOpen : SfxId.VaultClose, center);
        }

        public void Deny()
        {
            if (isOpen) return;
            denied = 0f;
            enabled = true;
            Sfx.PlayAt(SfxId.CardDeny, reader.transform.position);
        }

        public void ShowLamp(Vector3 eye)
        {
            bool near = (eye - transform.position).sqrMagnitude < lampReach * lampReach;
            if (lamp != null && lamp.enabled != near) lamp.enabled = near;
        }

        public bool IsInside(Vector3 point)
        {
            if (place.hasRoom) return DeadzoneSet.Holds(new DeadzoneSet.Spot { position = place.roomCenter, yaw = place.roomYaw, size = place.roomSize }, point, 0.25f);
            Vector3 local = Quaternion.Inverse(transform.rotation) * (point - transform.position);
            return local.z < 0f && local.z > -9f && Mathf.Abs(local.x) < 7f && Mathf.Abs(local.y) < 4f;
        }

        public float Depth(Vector3 ear)
        {
            Vector3 middle = place.hasRoom ? place.roomCenter : transform.position - transform.forward * 4.5f;
            middle.y = ear.y;
            Vector3 entry = center;
            entry.y = ear.y;
            return Mathf.SmoothStep(0f, 1f, Vector3.Distance(ear, entry) / Mathf.Max(1f, Vector3.Distance(entry, middle) * 0.6f));
        }

        public bool Owns(Vector3 point)
        {
            const float touch = 0.3f;
            return IsInside(point) || (point - center).sqrMagnitude < touch * touch || reader != null && (point - reader.transform.position).sqrMagnitude < touch * touch;
        }

        public float Distance(Vector3 point)
        {
            Vector3 local = Quaternion.Inverse(transform.rotation) * (point - transform.position);
            return (local - new Vector3(Mathf.Clamp(local.x, -1.66f, 1.66f), Mathf.Clamp(local.y, 0f, 3f), Mathf.Clamp(local.z, -0.4f, 0.5f))).magnitude;
        }

        bool SeesInside(Vector3 point)
        {
            if (!place.hasRoom || !DeadzoneSet.Holds(new DeadzoneSet.Spot { position = place.roomCenter, yaw = place.roomYaw, size = place.roomSize }, point, 0.5f)) return false;
            return !Physics.Linecast(point, center - transform.forward * 0.5f, Layers.worldMask, QueryTriggerInteraction.Ignore);
        }

        public bool IsBehind(Vector3 point)
        {
            Vector3 local = Quaternion.Inverse(transform.rotation) * (point - transform.position);
            if (local.z >= 0f) return false;
            return IsInside(point) || local.z > -1.4f && Mathf.Abs(local.x) < 1f && local.y > 0f && local.y < 2.6f || SeesInside(point);
        }

        void Update()
        {
            if (denied >= 0f)
            {
                denied += Time.deltaTime;
                if (denied >= denySeconds) denied = -1f;
                Light();
            }
            float goal = isOpen ? openSeconds : 0f;
            if (!Mathf.Approximately(clock, goal))
            {
                clock = Mathf.MoveTowards(clock, goal, Time.deltaTime * (isOpen ? 1f : openSeconds / closeSeconds));
                Effects();
                Pose();
                if (Mathf.Approximately(clock, goal)) Finish();
                return;
            }
            if (denied < 0f) enabled = false;
        }

        void Effects()
        {
            if (!hissed && (isOpen ? clock > 0.55f : clock < 0.9f))
            {
                hissed = true;
                for (int i = 0; i < steam.Length; i++) if (steam[i] != null) steam[i].Play(true);
            }
            if (dusted || (isOpen ? clock < 1.45f : clock > 1.5f)) return;
            dusted = true;
            if (dust != null) dust.Play(true);
        }

        void Finish()
        {
            Pose();
            Light();
            if (reader != null) reader.SetActive(!isOpen);
            if (denied < 0f) enabled = false;
            if (Game.building != null) Game.building.MarkPhysicsDirty();
        }

        void Light()
        {
            bool red = denied >= 0f && Mathf.Repeat(denied, 0.28f) < 0.19f;
            if (lockedGlow != null) lockedGlow.SetActive(!isOpen && denied < 0f);
            if (openGlow != null) openGlow.SetActive(isOpen);
            if (deniedGlow != null) deniedGlow.SetActive(red);
            if (lamp == null) return;
            lamp.color = isOpen ? openColor : denied >= 0f ? deniedColor : lockedColor;
            lamp.intensity = denied >= 0f && !red ? 0f : lampIntensity;
        }

        void Pose()
        {
            float lift = Smooth(Mathf.InverseLerp(0.45f, 1.15f, clock));
            clamp.localPosition = Vector3.up * (lift * clampLift);
            float slide = Mathf.InverseLerp(1.3f, 4.2f, clock);
            float lead = Glide(slide) * leadTravel;
            float shake = slide > 0f && slide < 1f ? Mathf.Sin(clock * 71f) * 0.0011f : 0f;
            float back = Mathf.Max(0f, lead - backStart);
            leadRight.localPosition = new Vector3(lead, shake, 0f);
            leadLeft.localPosition = new Vector3(-lead, -shake, 0f);
            backRight.localPosition = new Vector3(back, 0f, 0f);
            backLeft.localPosition = new Vector3(-back, 0f, 0f);
        }

        static float Smooth(float t) => t * t * (3f - 2f * t);

        static float Glide(float t)
        {
            const float ramp = 0.16f;
            float peak = 1f / (1f - ramp);
            if (t < ramp) return peak * t * t / (2f * ramp);
            if (t > 1f - ramp) return 1f - peak * (1f - t) * (1f - t) / (2f * ramp);
            return peak * (t - ramp * 0.5f);
        }
    }
}
