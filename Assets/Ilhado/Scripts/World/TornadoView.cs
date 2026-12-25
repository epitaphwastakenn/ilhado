using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ilhado
{
    public class TornadoView : MonoBehaviour
    {
        [Serializable]
        public struct Skin
        {
            public Color body;
            public Color dirt;
            public Color glow;
            public float ember;
            public Color wood;
            public Color leaf;
            public Color rock;
            public Color sheet;
        }

        static readonly int baseId = Shader.PropertyToID("_TnBase");
        static readonly int shapeId = Shader.PropertyToID("_TnShape");
        static readonly int leanId = Shader.PropertyToID("_TnLean");
        static readonly int bodyId = Shader.PropertyToID("_TnBody");
        static readonly int dirtId = Shader.PropertyToID("_TnDirt");
        static readonly int cloudId = Shader.PropertyToID("_TnCloud");
        static readonly int glowId = Shader.PropertyToID("_TnGlow");
        static readonly int eyeId = Shader.PropertyToID("_TnEye");
        static readonly int whirlId = Shader.PropertyToID("_PlantWhirl");
        static readonly int skyHighId = Shader.PropertyToID("_WxSkyHigh");
        static readonly int skyLowId = Shader.PropertyToID("_WxSkyLow");
        static readonly int skyToneId = Shader.PropertyToID("_WxSkyTone");
        static readonly int woodId = Shader.PropertyToID("_Wood");
        static readonly int leafId = Shader.PropertyToID("_Leaf");
        static readonly int rockId = Shader.PropertyToID("_Rock");
        static readonly int sheetId = Shader.PropertyToID("_Sheet");

        const float stripReach = 34f;
        const float roarRange = 1100f;
        const float howlRange = 170f;
        const float trailReach = 130f;

        public MeshRenderer funnel;
        public MeshRenderer debris;
        public Skin[] skins = new Skin[0];
        public Color spray = new Color(0.82f, 0.88f, 0.92f, 1f);

        const float leafSeconds = 480f;
        const float farGirth = 1.42f;
        const float roomReach = 11f;
        const float nightFloor = 0.26f;
        const float nightDeck = 2.4f;
        const float nightEmber = 0.16f;
        const float nightFlash = 1.5f;
        const float nightDirt = 0.26f;

        readonly List<BurnPlant> plants = new List<BurnPlant>();
        readonly List<(ResourceNode node, float at)> bare = new List<(ResourceNode node, float at)>();
        SoundLoop roar;
        SoundLoop howl;
        Material chunks;
        float flash;
        float nextFlash;
        float flashTurn;
        float flashRise = 190f;
        float nextStrip;
        float wetness;
        Vector3 mownAt;
        bool shown;
        bool behind;

        void Awake()
        {
            var everywhere = new Bounds(Vector3.zero, Vector3.one * 24000f);
            if (funnel != null) funnel.localBounds = everywhere;
            if (debris != null) debris.localBounds = everywhere;
            chunks = debris != null ? debris.material : null;
            roar = SoundLoop.Attach(transform, SfxId.TornadoRoar, roarRange);
            howl = SoundLoop.Attach(transform, SfxId.TornadoHowl, howlRange);
            roar.carries = true;
            roar.fadeIn = 3f;
            roar.fadeOut = 4f;
            howl.fadeIn = 1.5f;
            howl.fadeOut = 2.5f;
            Rest();
        }

        void OnDestroy()
        {
            Rest();
            if (chunks != null) Destroy(chunks);
        }

        void Rest()
        {
            shown = false;
            if (funnel != null) funnel.enabled = false;
            if (debris != null) debris.enabled = false;
            Shader.SetGlobalVector(whirlId, Vector4.zero);
            Shader.SetGlobalVector(bodyId, Vector4.zero);
            Shader.SetGlobalVector(baseId, Vector4.zero);
            if (roar != null) roar.Stop();
            if (howl != null) howl.Stop();
        }

        void Regrow()
        {
            for (int i = 0; i < 4 && bare.Count > 0; i++)
            {
                (ResourceNode node, float at) = bare[0];
                if (Time.time < at && node != null) return;
                bare.RemoveAt(0);
                if (node != null) node.Leaf();
            }
        }

        void LateUpdate()
        {
            Regrow();
            if (!Tornado.isLive || Tornado.grow <= 0.001f || Tornado.power <= 0.001f || Game.terrain == null || skins.Length == 0)
            {
                if (shown) Rest();
                return;
            }
            if (!shown) Appear();
            transform.position = Tornado.foot + Vector3.up * 5f;
            Paint(Time.deltaTime);
            Speak();
            Shake();
            CatchUp();
            Strip();
            Trail();
        }

        void Appear()
        {
            shown = true;
            if (funnel != null) funnel.enabled = true;
            if (debris != null) debris.enabled = true;
            wetness = Tornado.wet ? 1f : 0f;
            nextFlash = Time.time + 1.5f;
            mownAt = Tornado.foot;
            behind = Tornado.time > TornadoPlan.walkStart + 6f;
            Skin skin = Current();
            if (chunks == null) return;
            chunks.SetColor(woodId, skin.wood);
            chunks.SetColor(leafId, skin.leaf);
            chunks.SetColor(rockId, skin.rock);
            chunks.SetColor(sheetId, skin.sheet);
        }

        Skin Current() => skins[Mathf.Clamp((int)Game.terrain.biome, 0, skins.Length - 1)];

        void Paint(float dt)
        {
            Skin skin = Current();
            wetness = Mathf.MoveTowards(wetness, Tornado.wet ? 1f : 0f, dt * 0.35f);
            Vector4 high = Shader.GetGlobalVector(skyHighId);
            Vector4 low = Shader.GetGlobalVector(skyLowId);
            Vector4 tone = Shader.GetGlobalVector(skyToneId);
            Vector4 dark = high * tone.x;
            Vector4 light = Vector4.Lerp(high, low, tone.y);
            float night = Game.dayNight != null ? Mathf.Clamp01(Game.dayNight.nightBlend) : 0f;
            Vector4 deck = Vector4.Lerp(dark, light, 0.42f) * Mathf.Lerp(1f, nightDeck, night);
            if (Time.time >= nextFlash)
            {
                nextFlash = Time.time + Mathf.Lerp(Random.Range(1.8f, 6.5f), Random.Range(0.8f, 2.8f), night);
                flash = Random.Range(0.6f, 1.4f) * Mathf.Lerp(1f, nightFlash, night);
                flashTurn = Random.Range(0f, Mathf.PI * 2f);
                flashRise = Random.Range(120f, 225f);
                if (Random.value < 0.45f) Sfx.PlayAt(SfxId.ThunderFar, Tornado.Middle(180f), 0.55f * SoundSpace.lull, Random.Range(0.8f, 0.95f));
            }
            float spark = Mathf.Max(flash * (0.6f + 0.4f * Mathf.Sin(Time.time * 71f)), nightEmber * night);
            float lift = Mathf.Clamp(nightFloor / Mathf.Max(0.001f, Daylight()), 1f, 90f);
            flash = Mathf.MoveTowards(flash, 0f, dt * 3.4f);
            Color body = skin.body.linear * lift;
            Color dirt = Color.Lerp(skin.dirt.linear, spray.linear, wetness);
            dirt *= lift * Mathf.Lerp(1f, Mathf.Min(1f, nightDirt / Mathf.Max(0.01f, dirt.maxColorComponent)), night);
            Vector3 foot = Tornado.foot;
            Shader.SetGlobalVector(baseId, new Vector4(foot.x, foot.y, foot.z, Tornado.grow));
            float gap = WeatherLook.eye.sqrMagnitude > 0.01f ? Tornado.Distance(WeatherLook.eye) : 0f;
            float girth = Mathf.Lerp(1f, farGirth, WeatherPlan.Smooth((gap - 150f) / 420f));
            Shader.SetGlobalVector(shapeId, new Vector4(Tornado.time, girth, Tornado.rope, TornadoPlan.height));
            Shader.SetGlobalVector(leanId, new Vector4(Tornado.lean.x, Tornado.lean.y, Tornado.swayWidth, Tornado.phase));
            Shader.SetGlobalVector(bodyId, new Vector4(body.r, body.g, body.b, Tornado.power));
            Shader.SetGlobalVector(dirtId, new Vector4(dirt.r, dirt.g, dirt.b, 1f - Tornado.rope * 0.7f));
            Shader.SetGlobalVector(cloudId, new Vector4(deck.x, deck.y, deck.z, spark));
            Shader.SetGlobalVector(glowId, new Vector4(skin.glow.r, skin.glow.g, skin.glow.b, skin.ember * (1f - wetness)));
            Shader.SetGlobalVector(whirlId, new Vector4(foot.x, foot.z, 78f, Tornado.force));
            PlayerAgent player = Game.localPlayer;
            bool roofed = player != null && player.isAlive && (player.seat == null || !player.seat.isLinked);
            Shader.SetGlobalVector(eyeId, new Vector4(roofed ? (1f - Mathf.Clamp01(Weather.exposure01)) * roomReach : 0f, Mathf.Clamp01(2f - 2f * GraphicsOptions.effectScale), flashTurn, flashRise));
        }

        static float Daylight()
        {
            Color above = RenderSettings.ambientSkyColor.linear;
            float glow = above.maxColorComponent;
            Light sun = Game.dayNight != null ? Game.dayNight.sun : null;
            if (sun != null && sun.isActiveAndEnabled) glow += sun.color.linear.maxColorComponent * sun.intensity * 0.6f;
            return glow;
        }

        void Speak()
        {
            float loud = Mathf.Lerp(0.15f, 1f, Tornado.grow) * Tornado.power * (1f - 0.55f * Tornado.rope);
            roar.Set(true, loud * SoundSpace.lull, Mathf.Lerp(0.82f, 1f, Tornado.grow));
            howl.Set(Tornado.force > 0.02f, loud * SoundSpace.lull, 1f + Mathf.Sin(Tornado.time * 0.7f) * 0.05f);
        }

        void Shake()
        {
            PlayerAgent player = Game.localPlayer;
            if (player == null || player.cameraRig == null || !player.isAlive) return;
            float grip = Tornado.Grip(player.transform.position);
            if (grip > 0.03f) player.cameraRig.ShakeAtLeast(Mathf.Lerp(0.05f, 0.42f, grip) * Mathf.Lerp(0.35f, 1f, Weather.exposure01));
        }

        void Strip()
        {
            if (Tornado.force < 0.3f || Time.time < nextStrip) return;
            nextStrip = Time.time + 0.35f;
            FireSystem fires = FireSystem.instance;
            if (fires == null || !fires.isReady) return;
            StripAround(fires, Tornado.foot, false);
        }

        void StripAround(FireSystem fires, Vector3 spot, bool quiet)
        {
            fires.plants.Near(spot, stripReach, plants);
            for (int i = 0; i < plants.Count; i++)
            {
                ResourceNode node = plants[i].node;
                if (node != null && node.kind == ResourceKind.Wood && !node.isDepleted && node.Strip(quiet)) bare.Add((node, Time.time + leafSeconds + Random.Range(0f, 90f)));
            }
        }

        void CatchUp()
        {
            FireSystem fires = FireSystem.instance;
            WeatherSystem weather = WeatherSystem.instance;
            if (!behind || weather == null || fires == null || !fires.isReady) return;
            behind = false;
            for (float seconds = TornadoPlan.walkStart; seconds < Tornado.time; seconds += 3f)
            {
                Vector2 at = TornadoPlan.At(weather.route.Value, seconds);
                StripAround(fires, new Vector3(at.x, 0f, at.y), true);
            }
        }

        void Trail()
        {
            if (Tornado.force < 0.3f || Tornado.wet) return;
            Vector3 step = Tornado.foot - mownAt;
            step.y = 0f;
            if (step.sqrMagnitude < 9f) return;
            mownAt = Tornado.foot;
            PlayerAgent player = Game.localPlayer;
            if (player == null || (player.transform.position - Tornado.foot).sqrMagnitude > trailReach * trailReach) return;
            GrassField.Mow(Tornado.foot, Quaternion.LookRotation(step), new Vector2(6.5f, 2.4f));
        }
    }
}
