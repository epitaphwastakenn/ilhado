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
        float voiceTimer;

        void EmitBodies(float now, float dt)
        {
            NetworkManager network = NetworkManager.Singleton;
            if (network == null || network.SpawnManager == null) return;
            for (int i = 0; i < system.bodies.Count; i++)
            {
                BodyBurn burn = system.bodies[i];
                if (now > burn.until + 0.4f) continue;
                if (!network.SpawnManager.SpawnedObjects.TryGetValue(burn.objectId, out NetworkObject body) || body == null) continue;
                float strength = Mathf.Min(Mathf.Clamp01((now - burn.time + 0.15f) / 0.4f), Mathf.Clamp01((burn.until - now + 0.3f) / 0.7f));
                if (strength <= 0f) continue;
                if (IsSelf(body)) Kindle(burn, now, strength);
                float distance = Vector3.Distance(eye, body.transform.position);
                float detail = Detail(distance, flameReach);
                if (detail <= 0f) continue;
                if (body.TryGetComponent(out StructurePiece piece)) BurnPiece(piece, strength, detail, dt);
                else BurnBody(body, strength, detail, dt, (int)(burn.objectId % 100000));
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
            Vector3 feet = body.transform.position;
            if (body.TryGetComponent(out PlayerAgent player))
            {
                BurnPlayer(player, strength, detail, dt, id);
                return;
            }
            if (body.TryGetComponent(out Enemy enemy))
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
            int flames = Count((28f + skin * 10f) * strength * detail * dt);
            for (int k = 0; k < flames; k++)
            {
                float angle = Random.value < 0.3f ? Random.Range(0f, Mathf.PI * 2f) : front + Random.Range(-1.4f, 1.4f);
                Vector3 spot = feet + new Vector3(Mathf.Cos(angle) * radius, Random.Range(0.02f, 0.8f) * height, Mathf.Sin(angle) * radius);
                Flame(spot, width * Random.Range(0.9f, 1.75f) * (0.6f + 0.4f * strength), Random.Range(0.45f, 0.95f), Random.value < 0.15f, Random.Range(0.5f, 1.5f));
            }
            Fume(feet + Vector3.up * (height * 0.95f), radius, strength, dt);
            Crackle(feet + Vector3.up * (height * 0.55f), radius, height, strength * detail, dt);
            Shine(1800000000 + id, feet + Vector3.up * (height * 0.6f), radius, strength);
        }

        void Fume(Vector3 top, float radius, float strength, float dt)
        {
            int puffs = Count(4.2f * strength * dt * Mathf.Clamp(radius * 2f, 0.6f, 1.6f));
            for (int k = 0; k < puffs; k++) Smoke(top + Random.insideUnitSphere * radius * 0.4f, Mathf.Clamp(radius * 1.9f, 0.55f, 3.2f) * Random.Range(0.75f, 1.25f), Random.Range(1.4f, 2.6f), Random.Range(1.1f, 1.9f), Random.Range(0.08f, 0.16f), 0.62f);
        }

        void Crackle(Vector3 middle, float radius, float height, float strength, float dt)
        {
            int sparks = Count(4f * strength * dt);
            for (int k = 0; k < sparks; k++) Ember(middle + Vector3.up * (height * Random.Range(-0.35f, 0.35f)) + Random.insideUnitSphere * radius, Random.Range(0.6f, 2.2f));
        }

        void Shine(int id, Vector3 position, float radius, float strength) => glows.Add(new Glow { id = id, position = position, strength = Mathf.Clamp(3f + radius * 4f, 3f, 12f) * strength, range = Mathf.Clamp(7f + radius * 3f, 7f, 18f) });

        static bool Limb(CharacterModel model, int index, out Vector3 from, out Vector3 to, out float girth)
        {
            Transform a;
            Transform b;
            switch (index)
            {
                case 0: (a, b, girth) = (model.legLeft, model.shinLeft, 0.15f); break;
                case 1: (a, b, girth) = (model.legRight, model.shinRight, 0.15f); break;
                case 2: (a, b, girth) = (model.shinLeft, model.footLeft, 0.13f); break;
                case 3: (a, b, girth) = (model.shinRight, model.footRight, 0.13f); break;
                case 4: (a, b, girth) = (model.armLeft, model.forearmLeft, 0.11f); break;
                case 5: (a, b, girth) = (model.armRight, model.forearmRight, 0.11f); break;
                case 6: (a, b, girth) = (model.forearmLeft, model.handLeft, 0.07f); break;
                case 7: (a, b, girth) = (model.forearmRight, model.handRight, 0.07f); break;
                default: (a, b, girth) = (model.hips, model.head, 0.23f); break;
            }
            bool found = a != null && b != null;
            from = found ? a.position : Vector3.zero;
            to = found ? b.position : Vector3.zero;
            return found;
        }

        void BurnPlayer(PlayerAgent player, float strength, float detail, float dt, int id)
        {
            CharacterModel model = player.model;
            if (model == null || model.hips == null || model.head == null) return;
            bool own = player == Game.localPlayer && player.cameraRig != null && !player.cameraRig.isThirdPerson;
            bool seated = player.seat != null && player.seat.isSeated;
            Vector3 middle = model.hips.position;
            if (own && !seated) BurnFeet(player.transform.position, strength, dt);
            else
            {
                Vector3 drift = seated && player.seat.vehicle != null ? player.seat.vehicle.velocity : player.motor != null ? player.motor.velocity * 0.94f : Vector3.zero;
                drift -= new Vector3(wind.x, 0f, wind.z) * 0.14f;
                float share = Mathf.Lerp(detail, detail / Mathf.Max(0.1f, ease), 0.8f);
                int flames = Count((own ? 26f : 116f) * strength * share * dt);
                for (int k = 0; k < flames; k++)
                {
                    int limb = own ? Random.Range(0, 8) : Random.value < 0.38f ? Random.Range(0, 4) : Random.value < 0.35f ? Random.Range(4, 8) : 8;
                    if (!Limb(model, limb, out Vector3 from, out Vector3 to, out float girth)) continue;
                    float along = limb > 7 ? Random.Range(-0.1f, 0.92f) : Random.value;
                    Vector3 spot = Vector3.LerpUnclamped(from, to, along);
                    Vector3 outward = Random.onUnitSphere;
                    if (Vector3.Dot(outward, eye - spot) < 0f && Random.value < 0.7f) outward = -outward;
                    outward.y *= 0.35f;
                    float width = (limb > 7 ? Random.Range(0.55f, 1f) : Random.Range(0.4f, 0.74f)) * (0.55f + 0.45f * strength) * (own ? 0.6f : 1f);
                    spot += outward * girth;
                    if (!own) spot += (eye - spot).normalized * 0.1f;
                    Flame(spot - Vector3.up * (width * 0.3f), width, Random.Range(0.45f, 0.85f), false, Random.Range(0.35f, 1.2f), false, drift);
                }
                if (!own) Fume(model.head.position + Vector3.up * 0.25f, 0.34f, strength, dt);
            }
            Crackle(middle, 0.34f, 1.7f, strength * detail, dt);
            Shine(1800000000 + id, middle + Vector3.up * 0.15f + (own ? player.transform.forward * 0.35f : Vector3.zero), 0.34f, strength);
        }

        void BurnFeet(Vector3 feet, float strength, float dt)
        {
            int flames = Count(15f * strength * dt);
            for (int k = 0; k < flames; k++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                Flame(feet + new Vector3(Mathf.Cos(angle) * 0.4f, Random.Range(0f, 0.2f), Mathf.Sin(angle) * 0.4f), Random.Range(0.32f, 0.55f), Random.Range(0.4f, 0.65f), Random.value < 0.4f, Random.Range(0.1f, 0.5f));
            }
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
