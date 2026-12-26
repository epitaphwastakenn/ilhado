using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class ChallengeAltar
    {
        const float echoRoom = 1.25f;
        const float lazyRange = 70f;
        const float lazierRange = 160f;
        const float freshSeconds = 4f;

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        static readonly int baseMapId = Shader.PropertyToID("_BaseMap");
        static readonly Color calmColor = new Color(0.62f, 0.3f, 1f, 1f);
        static readonly Color angryColor = new Color(1f, 0.16f, 0.12f, 1f);

        public GameObject[] stones = new GameObject[0];
        public GameObject[] rings = new GameObject[0];
        public Transform halo;
        public Renderer haloGlow;
        public Renderer floorGlow;
        public Renderer[] runes = new Renderer[0];
        public Transform[] crystals = new Transform[0];
        public Renderer[] crystalRenderers = new Renderer[0];
        public Transform[] rays = new Transform[0];
        public Transform beam;
        public Renderer beamRenderer;
        public Transform echoHolder;
        public Material echoMaterial;
        public ParticleSystem motes;
        public ParticleSystem gather;
        public Light lamp;
        public LampShade shade;
        public float lampIntensity = 5f;
        public GameObject burstPrefab;
        public GameObject releasePrefab;

        MaterialPropertyBlock block;
        readonly Vector3[] crystalRest = new Vector3[3];
        Vector3 haloRest;
        float haloTurn;
        float haloDroop;
        readonly float[] crystalGlow = new float[3];
        GameObject echo;
        string echoId;
        CharacterModel echoModel;
        SkinnedMeshRenderer echoSkin;
        float glow;
        float fury;
        float spin;
        float lift;
        float clock;
        float beamWidth;
        float echoSize;
        float rumbleTimer;
        bool looked;
        byte seenState;
        int moteRate = -1;
        float lag;
        float seenDistance;
        Renderer[] raySkins = new Renderer[0];

        void BeginLook()
        {
            looked = true;
            seenState = state.Value;
            Biome biome = Game.world != null && Game.world.map != null ? Game.world.map.biome : Biome.Island;
            int skin = biome == Biome.Tundra ? 1 : biome == Biome.Desert ? 2 : biome == Biome.Cavern ? (stones.Length > 3 ? 3 : 1) : 0;
            for (int i = 0; i < stones.Length; i++) if (stones[i] != null) stones[i].SetActive(i == skin);
            for (int i = 0; i < rings.Length; i++) if (rings[i] != null) rings[i].SetActive(i == skin);
            haloRest = halo.localPosition;
            for (int i = 0; i < crystals.Length && i < 3; i++) crystalRest[i] = crystals[i].localPosition;
            raySkins = new Renderer[rays.Length];
            for (int i = 0; i < rays.Length; i++)
            {
                raySkins[i] = rays[i].GetComponent<Renderer>();
                rays[i].gameObject.SetActive(false);
            }
            lag = 0f;
            seenDistance = 0f;
            glow = phase == AltarState.Cooling ? 0f : 1f;
        }

        void EndLook()
        {
            looked = false;
            strikes.Clear();
            if (echo != null) Destroy(echo);
            echo = null;
            echoId = null;
            HideArena();
        }

        void React(byte previous, byte current)
        {
            Vector3 heart = transform.position + Vector3.up * 2f;
            switch ((AltarState)current)
            {
                case AltarState.Summoning:
                    Color color = omen.Value ? angryColor : calmColor;
                    for (int i = 0; i < 3; i++) BossFx.ShowTelegraph(new BossTelegraphData { shape = BossTelegraphShape.Circle, origin = SpawnSpot(i), size = 2.6f, seconds = summonTime, color = color });
                    Sfx.PlayAt(SfxId.AltarStart, heart, 1f, omen.Value ? 0.86f : 1.12f);
                    Sfx.PlayAt(SfxId.BossWarning, heart, omen.Value ? 1f : 0.55f, omen.Value ? 0.7f : 0.9f, 130f);
                    rumbleTimer = 0f;
                    break;
                case AltarState.Active:
                    Release(heart);
                    break;
                case AltarState.Cooling:
                    if ((AltarState)previous == AltarState.Summoning) Release(heart);
                    else if ((AltarState)previous == AltarState.Active) Conquer(heart);
                    break;
            }
        }

        void Release(Vector3 heart)
        {
            Color color = omen.Value ? angryColor : calmColor;
            for (int i = 0; i < 3; i++)
            {
                GameObject burst = BossFx.Spawn(burstPrefab, SpawnSpot(i), Quaternion.identity, omen.Value ? 2f : 1f);
                if (burst != null && omen.Value) BossFx.Tint(burst, angryColor);
            }
            BossFx.LaunchShockwave(transform.position + Vector3.up * 0.2f, 18f, 24f, color);
            BossFx.Shake(transform.position, 60f, omen.Value ? 0.9f : 0.6f);
            Sfx.PlayAt(SfxId.Thunder, heart, 1f, 1.15f, 170f);
            Sfx.PlayAt(SfxId.BossSlam, heart, 0.8f, 1.2f);
        }

        void Conquer(Vector3 heart)
        {
            BossFx.Spawn(releasePrefab, heart, Quaternion.identity, 1f);
            BossFx.Shake(transform.position, 40f, 0.25f);
            bool won = alive.Value == 0;
            Sfx.PlayAt(won ? SfxId.AltarWin : SfxId.RelicPickup, heart, 1f, won ? 1f : 0.7f);
            if (!won) return;
            PlayerAgent local = Game.localPlayer;
            if (local != null && BossBase.PlanarDistance(local.transform.position, transform.position) < 90f) GameEvents.Notify("Desafio vencido! O altar se apaga por 2 dias.", UiTheme.good);
        }

        void Update()
        {
            if (!IsSpawned || !looked) return;
            if (seenState != state.Value)
            {
                byte previous = seenState;
                seenState = state.Value;
                React(previous, seenState);
            }
            float dt = Time.deltaTime;
            TickCharge(dt);
            TickBounds();
            TickStrikes();
            if (!BossFx.canRender) return;
            clock += dt;
            ShowArena(dt);
            lag += dt;
            if (lag < Patience()) return;
            Animate(lag);
            lag = 0f;
        }

        float Patience()
        {
            AltarState now = phase;
            if (seenDistance < lazyRange || now == AltarState.Summoning || now == AltarState.Active || charge > 0f || phaseTime < freshSeconds) return 0f;
            return seenDistance < lazierRange ? 0.05f : 0.1f;
        }

        void Animate(float dt)
        {
            AltarState now = phase;
            float summon = now == AltarState.Summoning ? Mathf.Clamp01(phaseTime / summonTime) : 0f;
            float goal = now == AltarState.Cooling ? 0.05f : now == AltarState.Active ? 1.5f : now == AltarState.Summoning ? 1.2f + summon * summon * 3.2f : 0.95f + 0.25f * Mathf.Sin(clock * 1.7f) + charge01 * 1.6f;
            glow = Mathf.MoveTowards(glow, goal, dt * (goal > glow ? 4f : 1.6f));
            fury = Mathf.MoveTowards(fury, omen.Value && now == AltarState.Summoning ? 1f : 0f, dt * 1.5f);
            Color tint = Color.Lerp(calmColor, angryColor, fury);
            Camera view = HudProjection.LocalCamera();
            float distance = view != null ? BossBase.PlanarDistance(view.transform.position, transform.position) : 0f;
            seenDistance = distance;
            AnimateBeam(now, summon, distance, tint, dt);
            if (distance > 260f) return;
            spin = Mathf.MoveTowards(spin, now == AltarState.Cooling ? 0f : now == AltarState.Active ? 90f : 28f + summon * 640f + charge01 * 200f, dt * 420f);
            lift = Mathf.MoveTowards(lift, now == AltarState.Cooling ? -0.55f : summon * 1.5f + charge01 * 0.35f, dt * 1.6f);
            for (int i = 0; i < crystals.Length; i++)
            {
                bool lit = now != AltarState.Active || (alive.Value & (1 << i)) != 0;
                crystalGlow[i] = Mathf.MoveTowards(crystalGlow[i], lit ? glow : 0.05f, dt * 4f);
                Transform crystal = crystals[i];
                float bob = now == AltarState.Cooling ? 0f : Mathf.Sin(clock * 1.5f + i * 2.1f) * 0.12f;
                crystal.localPosition = crystalRest[i] + Vector3.up * (lift + bob);
                crystal.localRotation = Quaternion.Euler(0f, crystal.localEulerAngles.y + spin * dt, 0f);
                Shine(crystalRenderers[i], tint, crystalGlow[i] * 1.7f);
                float wave = now == AltarState.Summoning ? 0.65f + 0.35f * Mathf.Sin(clock * 18f - i * 2f) : 0.85f + 0.15f * Mathf.Sin(clock * 2.3f + i);
                Shine(runes[i], tint, Mathf.Max(0.04f, crystalGlow[i] * wave));
            }
            Shine(floorGlow, tint, Mathf.Max(0.04f, glow));
            AnimateHalo(now, summon, tint, dt);
            AnimateRays(now, summon, tint);
            AnimateParticles(now, summon);
            if (lamp != null)
            {
                bool shine = glow > 0.08f && distance < 90f;
                if (lamp.enabled != shine) lamp.enabled = shine;
                lamp.color = Color.Lerp(tint, Color.white, 0.12f);
                lamp.intensity = lampIntensity * glow * (shade != null ? shade.gain : 1f);
            }
            AnimateEcho(now, summon, distance, dt);
            if (now != AltarState.Summoning) return;
            rumbleTimer -= dt;
            if (rumbleTimer > 0f) return;
            rumbleTimer = Mathf.Lerp(0.42f, 0.14f, summon);
            BossFx.Shake(transform.position, 34f, 0.05f + summon * 0.13f);
            Sfx.PlayAt(SfxId.Zap, crystals[Random.Range(0, crystals.Length)].position, 0.25f + summon * 0.4f, 0.6f + summon * 0.7f);
        }

        void AnimateHalo(AltarState now, float summon, Color tint, float dt)
        {
            haloTurn = Mathf.Repeat(haloTurn - spin * 0.22f * dt, 360f);
            haloDroop = Mathf.MoveTowards(haloDroop, now == AltarState.Cooling ? 1f : 0f, dt * 0.7f);
            float bob = Mathf.Sin(clock * 0.9f) * 0.06f * (1f - haloDroop);
            float quake = summon * summon * 0.025f;
            halo.localPosition = haloRest + new Vector3(Mathf.Sin(clock * 41f) * quake, lift * 0.24f + bob - haloDroop * 0.3f, Mathf.Sin(clock * 47f) * quake);
            halo.localRotation = Quaternion.Euler(haloDroop * 7f, haloTurn, haloDroop * 4f);
            Shine(haloGlow, tint, Mathf.Max(0.04f, glow));
        }

        void AnimateBeam(AltarState now, float summon, float distance, Color tint, float dt)
        {
            if (beam == null) return;
            float width = now == AltarState.Cooling ? 0f : now == AltarState.Active ? 0.55f : 1f + summon * summon * 2.6f + charge01 * 0.6f;
            beamWidth = Mathf.MoveTowards(beamWidth, width, dt * 2.4f);
            bool shown = beamWidth > 0.02f;
            if (beam.gameObject.activeSelf != shown) beam.gameObject.SetActive(shown);
            if (!shown) return;
            float reachable = Mathf.Lerp(1f, 3.2f, Mathf.InverseLerp(60f, 420f, distance));
            float pulse = 1f + 0.07f * Mathf.Sin(clock * 3.1f);
            beam.localScale = new Vector3(beamWidth * reachable * pulse, 1f + summon * 0.4f, beamWidth * reachable * pulse);
            beam.localRotation = Quaternion.Euler(0f, clock * 12f, 0f);
            if (block == null) block = new MaterialPropertyBlock();
            beamRenderer.GetPropertyBlock(block);
            float near = Mathf.Lerp(0.34f, 0.92f, Mathf.InverseLerp(12f, 130f, distance));
            tint = Color.Lerp(tint, new Color(0.8f, 0.5f, 1f, 1f), 0.35f * (1f - fury));
            tint.a = Mathf.Clamp01(near + summon * 0.4f);
            block.SetColor(baseColorId, tint);
            beamRenderer.SetPropertyBlock(block);
        }

        void AnimateRays(AltarState now, float summon, Color tint)
        {
            float grown = now == AltarState.Summoning ? Mathf.Clamp01((summon - 0.3f) / 0.45f) : 0f;
            for (int i = 0; i < rays.Length; i++)
            {
                Transform ray = rays[i];
                bool striking = Time.time < flashUntil[i];
                bool shown = grown > 0.01f || striking;
                if (ray.gameObject.activeSelf != shown) ray.gameObject.SetActive(shown);
                if (!shown) continue;
                Vector3 from = crystals[i].position;
                Vector3 to = striking ? flashPoints[i] : Vector3.Lerp(from, SpawnSpot(i), grown * grown);
                Vector3 way = to - from;
                float length = way.magnitude;
                if (length < 0.05f) continue;
                float width = (striking ? 0.42f * (flashUntil[i] - Time.time) / strikeFlash : 0.1f + 0.2f * summon) * (0.75f + 0.25f * Mathf.Sin(clock * 37f + i * 1.7f));
                ray.SetPositionAndRotation(from, Quaternion.LookRotation(way / length));
                ray.localScale = new Vector3(width, width, length);
                Shine(raySkins[i], Color.Lerp(tint, Color.white, 0.35f), 3f);
            }
        }

        void AnimateParticles(AltarState now, float summon)
        {
            int rate = now == AltarState.Cooling ? 0 : now == AltarState.Summoning ? 60 : 14;
            if (rate != moteRate && motes != null)
            {
                moteRate = rate;
                ParticleSystem.EmissionModule emission = motes.emission;
                emission.rateOverTime = rate;
            }
            if (gather == null) return;
            bool gathering = now == AltarState.Summoning && summon < 0.92f;
            if (gathering && !gather.isPlaying) gather.Play();
            else if (!gathering && gather.isPlaying) gather.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void AnimateEcho(AltarState now, float summon, float distance, float dt)
        {
            bool wanted = now == AltarState.Idle && distance < 120f;
            if (wanted && (echo == null || echoId != guardianId)) BuildEcho();
            Camera view = HudProjection.LocalCamera();
            bool crowded = view != null && distance < echoRoom && Mathf.Abs(view.transform.position.y - echoHolder.position.y - 1f) < echoRoom + 0.8f;
            echoSize = Mathf.MoveTowards(echoSize, !wanted || crowded ? 0f : 1f + charge01 * 0.25f, dt * (crowded ? 6f : 2.2f));
            if (echo == null) return;
            if (echoSize <= 0f && !wanted)
            {
                Destroy(echo);
                echo = null;
                return;
            }
            DressEcho();
            float flicker = Mathf.PerlinNoise(clock * 5f, 0.3f) > 0.86f ? 0.94f : 1f;
            echoHolder.localScale = Vector3.one * Mathf.Max(0.001f, echoSize * flicker);
            echoHolder.localPosition = new Vector3(0f, 2.15f + 0.09f * Mathf.Sin(clock * 1.3f), 0f);
            echoHolder.localRotation = Quaternion.Euler(0f, clock * 26f, 0f);
        }

        void DressEcho()
        {
            if (echoModel == null || echoSkin == null || !echoSkin.enabled || echoModel.lookMaterial == null) return;
            Texture cloth = echoModel.lookMaterial.mainTexture;
            if (cloth == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            echoSkin.GetPropertyBlock(block);
            block.SetTexture(baseMapId, cloth);
            echoSkin.SetPropertyBlock(block);
            echoSkin = null;
            block.Clear();
        }

        void BuildEcho()
        {
            if (echo != null) Destroy(echo);
            echo = null;
            echoId = guardianId;
            GameObject prefab = Game.enemies != null ? Game.enemies.PrefabFor(echoId) : null;
            EnemyAnimator look = prefab != null ? prefab.GetComponent<EnemyAnimator>() : null;
            Transform body = look != null ? look.visual : null;
            if (body == null || echoMaterial == null) return;
            Enemy template = prefab.GetComponent<Enemy>();
            echo = Instantiate(body.gameObject, echoHolder);
            echo.SetActive(true);
            echo.transform.localPosition = body.localPosition;
            echo.transform.localRotation = body.localRotation;
            CharacterModel model = echo.GetComponentInChildren<CharacterModel>(true);
            echoModel = model;
            echoSkin = model != null ? model.skin : null;
            if (model != null)
            {
                CharacterProfile face = CharacterProfile.Random(new System.Random(7));
                if (look.costumes != null && look.costumes.Length > 0) look.DressCopy(model, look.costumes[0], ref face);
                model.ApplyProfile(face);
                for (int i = 0; i < look.outfit.Length; i++) if (look.outfit[i] != null && look.outfit[i].isClothing) model.SetClothing(ItemRules.SlotFor(look.outfit[i].clothingSlot), look.outfit[i]);
                if (template.guns != null && template.guns.Length > 0 && template.guns[0] != null) model.SetHeldItem(template.guns[0].item);
                else if (look.heldItem != null) model.SetHeldItem(look.heldItem);
            }
            float size = Mathf.Clamp(1.75f / Mathf.Max(0.3f, Mathf.Max(template.height, template.radius * 2f)), 0.55f, 2f);
            echo.transform.localScale = body.localScale * size;
            echo.transform.localPosition *= size;
            foreach (Collider part in echo.GetComponentsInChildren<Collider>(true)) Destroy(part);
            foreach (Light part in echo.GetComponentsInChildren<Light>(true)) part.enabled = false;
            foreach (ParticleSystem part in echo.GetComponentsInChildren<ParticleSystem>(true)) part.gameObject.SetActive(false);
            var renderers = new List<Renderer>(echo.GetComponentsInChildren<Renderer>(true));
            for (int i = 0; i < renderers.Count; i++)
            {
                Renderer part = renderers[i];
                if (part is ParticleSystemRenderer) continue;
                var skins = new Material[part.sharedMaterials.Length];
                for (int k = 0; k < skins.Length; k++) skins[k] = echoMaterial;
                part.sharedMaterials = skins;
                part.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                part.gameObject.layer = Layers.world;
            }
        }

        void Shine(Renderer target, Color tint, float level)
        {
            if (target == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            target.GetPropertyBlock(block);
            Color shown = Color.Lerp(tint * 0.05f, tint * 1.25f, level);
            if (level > 1f) shown = tint * (0.85f + level * 0.4f);
            shown.a = 1f;
            block.SetColor(emissionId, shown);
            block.SetColor(baseColorId, Color.Lerp(new Color(0.16f, 0.13f, 0.22f, 1f), Color.white, Mathf.Clamp01(level)));
            target.SetPropertyBlock(block);
        }
    }
}
