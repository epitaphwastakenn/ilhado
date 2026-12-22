using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class FireView
    {
        struct Noise
        {
            public Vector3 position;
            public float power;
        }

        const float voiceReach = 60f;

        readonly List<Noise> noises = new List<Noise>(32);
        ParticleSystem[] closeFire;
        bool eyesBurning;
        float voiceTimer;

        void EmitBodies(float now, float dt)
        {
            NetworkManager network = NetworkManager.Singleton;
            if (network == null || network.SpawnManager == null) return;
            bool eyes = false;
            for (int i = 0; i < system.bodies.Count; i++)
            {
                BodyBurn burn = system.bodies[i];
                if (now > burn.until + 0.4f) continue;
                if (!network.SpawnManager.SpawnedObjects.TryGetValue(burn.objectId, out NetworkObject body) || body == null) continue;
                float strength = Mathf.Min(Mathf.Clamp01((now - burn.time + 0.15f) / 0.4f), Mathf.Clamp01((burn.until - now + 0.3f) / 0.7f));
                if (strength <= 0f) continue;
                float distance = Vector3.Distance(eye, body.transform.position);
                float detail = Detail(distance, flameReach);
                if (detail <= 0f) continue;
                if (body.TryGetComponent(out StructurePiece piece)) BurnPiece(piece, strength, detail, dt);
                else BurnBody(body, strength, detail, dt, (int)(burn.objectId % 100000));
                eyes |= strength > 0.3f && OwnEyes(body);
            }
            ShowCloseFire(eyes);
        }

        static bool OwnEyes(NetworkObject body)
        {
            PlayerAgent player = Game.localPlayer;
            return player != null && player.NetworkObject == body && player.isAlive && player.cameraRig != null && !player.cameraRig.isThirdPerson;
        }

        void ShowCloseFire(bool visible)
        {
            if (visible == eyesBurning && (!visible || closeFire != null)) return;
            eyesBurning = visible;
            PlayerAgent player = Game.localPlayer;
            if (closeFire == null)
            {
                FireLibrary library = FireLibrary.instance;
                if (!visible || library == null || library.closeFire == null || player == null || player.cameraRig == null || player.cameraRig.worldCamera == null) return;
                closeFire = Instantiate(library.closeFire, player.cameraRig.worldCamera.transform, false).GetComponentsInChildren<ParticleSystem>(true);
            }
            for (int i = 0; i < closeFire.Length; i++)
            {
                if (closeFire[i] == null)
                {
                    closeFire = null;
                    return;
                }
                if (visible) closeFire[i].Play(false);
                else closeFire[i].Stop(false, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        void BurnPiece(StructurePiece piece, float strength, float detail, float dt)
        {
            Vector3 half = piece.boundsSize * 0.5f;
            float face = Mathf.Max(1f, piece.boundsSize.x * piece.boundsSize.y + piece.boundsSize.x * piece.boundsSize.z);
            float facing = Vector3.Dot(piece.transform.forward, eye - piece.center) >= 0f ? 1f : -1f;
            int flames = Count(Mathf.Clamp(face * 2.6f, 8f, 30f) * strength * detail * dt);
            for (int k = 0; k < flames; k++)
            {
                float side = Random.value < 0.8f ? facing : -facing;
                var local = new Vector3(Random.Range(-half.x, half.x), Random.Range(-half.y, half.y * 0.55f), side * (half.z + 0.1f));
                if (half.y < 0.4f) local = new Vector3(Random.Range(-half.x, half.x), half.y, Random.Range(-half.z, half.z));
                Vector3 spot = piece.transform.TransformPoint(piece.boundsCenter + local);
                Flame(spot, Random.Range(0.75f, 1.5f) * (0.6f + 0.4f * strength), Random.Range(0.7f, 1.3f), Random.value < 0.3f, Random.Range(0.2f, 0.9f));
            }
            int puffs = Count(0.8f * strength * dt);
            for (int k = 0; k < puffs; k++) Smoke(piece.center + Vector3.up * (half.y * 0.9f), Random.Range(1.6f, 2.8f), Random.Range(3f, 5.5f), Random.Range(1f, 1.8f), Random.Range(0.22f, 0.36f), 0.75f);
            if (Random.value < 1.8f * strength * detail * dt) Ember(piece.center + Random.insideUnitSphere * half.y, Random.Range(0.8f, 2f));
            glows.Add(new Glow { id = 1900000000 + (int)(piece.NetworkObjectId % 1000000), position = piece.center + Vector3.up * 0.2f, strength = 4f * strength, range = 9f });
        }

        void BurnBody(NetworkObject body, float strength, float detail, float dt, int id)
        {
            float height = 1.7f;
            float radius = 0.34f;
            float width = 0.42f;
            bool own = false;
            Vector3 feet = body.transform.position;
            Vector3 along = Vector3.zero;
            if (body.TryGetComponent(out PlayerAgent player))
            {
                own = player == Game.localPlayer && player.cameraRig != null && !player.cameraRig.isThirdPerson;
                if (player.motor != null && player.motor.isProne)
                {
                    height = 0.45f;
                    along = -player.transform.forward;
                }
                else if (player.motor != null && (player.motor.isCrouching || player.motor.isSliding)) height = 1.15f;
            }
            else if (body.TryGetComponent(out Enemy enemy))
            {
                height = enemy.height;
                radius = enemy.radius * 0.75f;
                width = Mathf.Clamp(enemy.radius * 0.95f, 0.35f, 1.4f);
            }
            else if (body.TryGetComponent(out BossBase boss))
            {
                height = boss.height;
                radius = boss.radius * 0.7f;
                width = Mathf.Clamp(boss.radius * 0.5f, 0.9f, 2.4f);
            }
            float skin = Mathf.Clamp(height * radius * 5f, 1f, 14f);
            float front = Mathf.Atan2(eye.z - feet.z, eye.x - feet.x);
            int flames = Count((28f + skin * 10f) * strength * detail * dt * (own ? 0.25f : 1f));
            for (int k = 0; k < flames; k++)
            {
                float angle = own || Random.value < 0.3f ? Random.Range(0f, Mathf.PI * 2f) : front + Random.Range(-1.4f, 1.4f);
                float y = Random.Range(0.02f, own ? 0.5f : 0.8f) * height;
                Vector3 spot = feet + new Vector3(Mathf.Cos(angle) * radius, y, Mathf.Sin(angle) * radius) + along * Random.Range(0f, 1.3f);
                Flame(spot, width * Random.Range(0.9f, 1.75f) * (0.6f + 0.4f * strength), Random.Range(0.45f, 0.95f), Random.value < 0.15f, Random.Range(0.5f, 1.5f));
            }
            int puffs = Count(1.5f * strength * dt * Mathf.Clamp(radius * 2f, 0.6f, 2.5f));
            for (int k = 0; k < puffs; k++) Smoke(feet + Vector3.up * (height * 0.95f), Mathf.Clamp(radius * 2.4f, 0.7f, 3.4f) * Random.Range(0.8f, 1.2f), Random.Range(1.8f, 3.2f), Random.Range(1f, 1.9f), Random.Range(0.22f, 0.36f), 0.7f);
            int sparks = Count(4f * strength * detail * dt);
            for (int k = 0; k < sparks; k++) Ember(feet + Vector3.up * (height * Random.Range(0.2f, 0.9f)) + Random.insideUnitSphere * radius, Random.Range(0.6f, 2.2f));
            glows.Add(new Glow { id = 1800000000 + id, position = feet + Vector3.up * (height * 0.6f), strength = Mathf.Clamp(3f + radius * 4f, 3f, 12f) * strength, range = Mathf.Clamp(7f + radius * 3f, 7f, 18f) });
        }

        void BeginVoices()
        {
            StrikeAudio.Prepare();
            for (int i = 0; i < voices.Length; i++)
            {
                AudioClip clip = i == 0 ? FireAudio.Roar() : FireAudio.Crackle();
                voices[i].clip = clip;
                voices[i].loop = true;
                voices[i].volume = 0f;
                voices[i].time = clip != null ? Random.Range(0f, clip.length * 0.9f) : 0f;
                voices[i].Play();
            }
        }

        void UpdateVoices(float dt)
        {
            voiceTimer -= dt;
            if (voiceTimer <= 0f)
            {
                voiceTimer = 0.12f;
                Listen();
            }
        }

        void Listen()
        {
            noises.Clear();
            Vector3 middle = Vector3.zero;
            float total = 0f;
            for (int i = 0; i < glows.Count; i++)
            {
                float distance = Vector3.Distance(glows[i].position, eye);
                if (distance > voiceReach) continue;
                float power = glows[i].strength * (1f - distance / voiceReach);
                noises.Add(new Noise { position = glows[i].position, power = power });
                middle += glows[i].position * power;
                total += power;
            }
            noises.Sort((a, b) => b.power.CompareTo(a.power));
            for (int i = 0; i < voices.Length; i++)
            {
                float goal = 0f;
                if (i == 0 && total > 7f)
                {
                    voices[0].transform.position = middle / total;
                    goal = Mathf.Clamp01((total - 7f) / 60f) * 0.85f;
                }
                else if (i > 0 && noises.Count > i - 1)
                {
                    voices[i].transform.position = noises[i - 1].position;
                    goal = Mathf.Clamp01(noises[i - 1].power / 9f) * 0.75f;
                }
                if (voices[i].TryGetComponent(out SoundMuffle muffle)) goal *= muffle.gain;
                voices[i].volume = Mathf.MoveTowards(voices[i].volume, goal, 0.12f);
            }
        }
    }
}
