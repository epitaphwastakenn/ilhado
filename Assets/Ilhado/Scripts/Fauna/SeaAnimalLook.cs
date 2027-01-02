using UnityEngine;

namespace Ilhado
{
    public partial class SeaAnimal
    {
        const float fxReach = 110f;

        static readonly int glowId = Shader.PropertyToID("_EmissionColor");
        static readonly int tintId = Shader.PropertyToID("_BaseColor");

        Transform spout;
        Transform[] spine;
        Transform hull;
        Vector3 hullRest;
        Quaternion tilt = Quaternion.identity;
        float lean;
        float lastYaw;
        float wakeTimer;
        float spin;
        float flatten = 1f;
        float shownAge;
        bool above;
        bool tested;
        int blows;
        float deathLift;
        float landSlope;
        float song;
        float lampShown = -1f;
        Renderer[] lamps;
        Color[] lampTones;
        MaterialPropertyBlock paint;
        Renderer[] skins;
        Color tint = Color.white;
        Color tintShown = Color.white;

        public Color tintGoal { get; set; } = Color.white;
        public byte shownPhase => phase.Value;

        void AwakeLook()
        {
            hull = transform.Find("Hitbox");
            if (hull != null) hullRest = hull.localPosition;
            if (body == null || body.motion == null) return;
            landSlope = body.slopeFollow;
            if (isMarine)
            {
                body.slopeFollow = 0f;
                body.walkClip = First("nadar", "andar", "parado");
                body.runClip = First("correr", "nadar", "andar", "parado");
                body.idleClip = First("parado", "nadar");
                body.walkSpeed = kind.walk;
                body.runSpeed = kind.run;
            }
        }

        void FindLamps()
        {
            lamps = System.Array.FindAll(GetComponentsInChildren<SkinnedMeshRenderer>(true), skin => skin.sharedMaterial != null && skin.sharedMaterial.IsKeywordEnabled("_EMISSION") && System.Array.IndexOf(body.glows, skin) < 0);
            lampTones = System.Array.ConvertAll(lamps, skin => skin.sharedMaterial.GetColor(glowId));
            if (lamps.Length == 0) lamps = null;
        }

        string First(params string[] names)
        {
            for (int i = 0; i < names.Length; i++) if (body.Has(names[i])) return names[i];
            return body.motion.clips.Length > 0 ? body.motion.clips[0].name : names[0];
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            if (body != null)
            {
                spout = body.Bone("sopro");
                if (isMarine && kind.id != "arraia" && kind.id != "jamanta" && kind.id != "polvo" && kind.id != "agua_viva" && body.Bone("cauda1") != null) spine = new[] { body.Bone("peito"), body.Bone("cauda1"), body.Bone("cauda2"), body.Bone("cauda3") };
            }
            lastYaw = transform.eulerAngles.y;
            if (kind.id == "agua_viva" || kind.id == "enguia_lume") FindLamps();
            if (kind.id == "polvo") skins = GetComponentsInChildren<Renderer>(true);
        }

        protected override void ShowPhase(byte value)
        {
            base.ShowPhase(value);
            shownAge = 0f;
            spin = 0f;
            blows = 0;
            if (body != null && !isMarine) body.slopeFollow = value >= swimming && value != crawling ? 0f : landSlope;
            if (body == null || value != 0 && value < swimming) return;
            switch (value)
            {
                case leaping: if (body.Has("saltar")) body.PlayFor("saltar", Mathf.Lerp(1.3f, 3f, Mathf.InverseLerp(2f, 12f, kind.length)), 0.15f); break;
                case blowing: Act("soprar", 0.25f); break;
                case slapping: if (body.Has("cauda")) body.PlayFor("cauda", 5f, 0.3f); break;
                case biting: Act("atacar", 0.08f); break;
                case buried: Act("enterrar", 0.4f); break;
                case charging: Act("armar", 0.2f); break;
                case inking: SeaFx.Ink(middle, enemy.height * 2f); Act("jato", 0.08f); break;
                case crawling when isMarine: Act("andar", 0.3f); break;
                case swimming when !isMarine: Act("nadar", 0.25f); break;
                case crawling:
                case 0: if (!isMarine) Quiet(); break;
                default: if (isMarine) Quiet(); break;
            }
        }

        void Act(string clip, float blend)
        {
            if (body.Has(clip)) body.Play(clip, blend);
            else Quiet();
        }

        void Quiet()
        {
            if (body.action != null) body.Stop(0.25f);
        }

        protected override void Animate(float dt)
        {
            bool marine = isMarine || phase.Value >= swimming && phase.Value != crawling;
            if (!marine)
            {
                if (tilt != Quaternion.identity) Settle(dt);
                base.Animate(dt);
                above = true;
                return;
            }
            if (body == null) return;
            shownAge += dt;
            if (look.isDead)
            {
                Sink(dt);
                body.Fall(dt);
                return;
            }
            bool near = LocalNear(fxReach);
            if (!isMarine && phase.Value == swimming && body.action == null) Act("nadar", 0.2f);
            Pose(dt);
            Glow(dt);
            if (near)
            {
                Spray(dt);
                Sing(dt);
            }
            body.gazeWeight = phase.Value == peeking || kind.length < 1.5f ? 1f : 0.3f;
            body.Tick(dt);
            Bend(dt);
            if (hull != null && enemy.headHit is SphereCollider skull) skull.center = hull.InverseTransformPoint(transform.TransformPoint(enemy.headCenter));
            Paint(dt);
        }

        void Settle(float dt)
        {
            tilt = Quaternion.Slerp(tilt, Quaternion.identity, 1f - Mathf.Exp(-6f * dt));
            if (Quaternion.Angle(tilt, Quaternion.identity) < 0.5f) tilt = Quaternion.identity;
            flatten = 1f;
            Apply();
        }

        void Pose(float dt)
        {
            byte now = phase.Value;
            Vector3 speed = look.worldVelocity;
            float flat = new Vector2(speed.x, speed.z).magnitude;
            float pitch = speed.magnitude > 0.35f && now != crawling ? Mathf.Atan2(speed.y, Mathf.Max(0.35f, flat)) * Mathf.Rad2Deg : 0f;
            float yaw = transform.eulerAngles.y;
            float rate = dt > 0f ? Mathf.DeltaAngle(lastYaw, yaw) / dt : 0f;
            lastYaw = yaw;
            lean = Mathf.Lerp(lean, Mathf.Clamp(-rate * 0.32f, -38f, 38f), 1f - Mathf.Exp(-3f * dt));
            float roll = now == crawling ? 0f : lean;
            float quick = Mathf.Lerp(7f, 2.2f, Mathf.InverseLerp(1f, 10f, kind.length));
            if (now == leaping)
            {
                quick = 9f;
                if (kind.id == "jamanta" && !body.Has("saltar")) spin += 300f * dt;
                roll = spin;
            }
            else if (now == peeking)
            {
                pitch = manner.peekPitch;
                roll = Mathf.Sin(Time.time * 1.3f + body.seed) * 5f;
                quick = 2.5f;
            }
            else if (now == rolling) pitch = Mathf.Sin(shownAge * 1.5f) * 62f;
            else if (now == slapping) pitch = body.Has("cauda") ? 0f : -24f;
            tilt = Quaternion.Slerp(tilt, Quaternion.Euler(-Mathf.Clamp(pitch, -85f, 85f), 0f, roll), 1f - Mathf.Exp(-quick * dt));
            float wanted = now == buried && !body.Has("enterrar") ? 0.55f : 1f;
            flatten = Mathf.MoveTowards(flatten, wanted, dt * 1.6f);
            Apply();
        }

        void Apply()
        {
            Vector3 pivot = Vector3.up * (enemy.height * 0.5f);
            Vector3 shift = isMarine ? pivot : pivot - tilt * pivot;
            if (phase.Value == buried) shift += Vector3.down * (enemy.height * 0.35f);
            look.poseTilt = tilt;
            look.poseOffset = shift;
            Vector3 size = look.poseScale;
            if (!Mathf.Approximately(size.y, size.x * flatten)) look.poseScale = new Vector3(size.x, size.x * flatten, size.z);
            if (hull == null) return;
            hull.localRotation = tilt;
            hull.localPosition = hullRest + shift;
        }

        void Bend(float dt)
        {
            if (spine == null || body.shown != null && !body.shown.isVisible) return;
            float strike = phase.Value == slapping && !body.Has("cauda") ? Mathf.Sin(Mathf.Repeat(shownAge / 1.5f, 1f) * Mathf.PI * 2f) * 24f - 8f : 0f;
            for (int i = 0; i < spine.Length; i++)
            {
                if (spine[i] == null) continue;
                float side = (i == 0 ? 0.3f : -0.38f) * lean * (isMarine ? 1f : 0.5f);
                spine[i].localRotation *= Quaternion.Euler(i == 0 ? 0f : strike, side, 0f);
            }
        }

        void Sink(float dt)
        {
            tilt = Quaternion.Slerp(tilt, isMarine && !body.Has(body.deathClip) ? Quaternion.Euler(0f, 0f, 165f) : Quaternion.identity, 1f - Mathf.Exp(-1.2f * dt));
            if (isMarine && SeaRoom.isReady)
            {
                float room = Mathf.Max(0f, SeaRoom.Top(transform.position) - enemy.height * 0.8f - transform.position.y);
                deathLift = Mathf.MoveTowards(deathLift, kind.extra == "gosma_lume" ? 0f : room, dt * 0.7f);
            }
            Vector3 pivot = Vector3.up * (enemy.height * 0.5f);
            look.poseTilt = tilt;
            look.poseOffset = (isMarine ? pivot : pivot - tilt * pivot) + Vector3.up * deathLift;
        }

        void Glow(float dt)
        {
            if (body.glows.Length == 0 && lamps == null) return;
            float night = Game.dayNight != null ? Mathf.Max(Game.dayNight.nightBlend, Game.dayNight.caveDarkness) : 0f;
            float beat = 0.75f + 0.25f * Mathf.Sin(Time.time * (phase.Value == charging ? 22f : 1.7f) + body.seed);
            float power = kind.id == "agua_viva" ? Mathf.Lerp(0.15f, 2.2f, night) * beat : phase.Value == charging || phase.Value == biting ? 4.5f * beat : 1.1f * beat;
            for (int i = 0; i < body.glows.Length; i++) body.Glow(i, power);
            if (lamps == null || Mathf.Abs(power - lampShown) < 0.04f) return;
            lampShown = power;
            paint ??= new MaterialPropertyBlock();
            for (int i = 0; i < lamps.Length; i++)
            {
                lamps[i].GetPropertyBlock(paint);
                paint.SetColor(glowId, lampTones[i] * power);
                lamps[i].SetPropertyBlock(paint);
            }
        }

        void Paint(float dt)
        {
            if (skins == null) return;
            Color wanted = phase.Value == buried ? new Color(0.86f, 0.78f, 0.6f) : phase.Value == inking ? new Color(1f, 0.42f, 0.36f) : Color.Lerp(Color.white, new Color(0.9f, 0.62f, 0.95f), 0.5f + 0.5f * Mathf.Sin(Time.time * 0.6f + body.seed));
            tint = Color.Lerp(tint, wanted, 1f - Mathf.Exp(-3.5f * dt));
            if (Mathf.Abs(tint.r - tintShown.r) + Mathf.Abs(tint.g - tintShown.g) + Mathf.Abs(tint.b - tintShown.b) < 0.015f) return;
            tintShown = tint;
            paint ??= new MaterialPropertyBlock();
            for (int i = 0; i < skins.Length; i++)
            {
                if (skins[i] == null || System.Array.IndexOf(body.glows, skins[i]) >= 0) continue;
                skins[i].GetPropertyBlock(paint);
                paint.SetColor(tintId, tint);
                skins[i].SetPropertyBlock(paint);
            }
        }

        void Spray(float dt)
        {
            if (!SeaRoom.isReady || phase.Value == crawling) return;
            Vector3 at = transform.position;
            float top = SeaRoom.Top(at);
            bool now = at.y + enemy.height * 0.5f > top + 0.1f;
            if (!tested)
            {
                tested = true;
                above = now;
            }
            if (now != above)
            {
                above = now;
                float fall = Mathf.Abs(look.worldVelocity.y);
                if (phase.Value == leaping || fall > 2.2f) Burst(at, top, now, fall);
            }
            wakeTimer -= dt;
            float ridge = at.y + enemy.height - top;
            if (wakeTimer <= 0f && ridge > -0.1f && !now && look.worldVelocity.sqrMagnitude > 0.5f)
            {
                wakeTimer = Mathf.Clamp(1.6f / Mathf.Max(1f, look.worldVelocity.magnitude), 0.16f, 0.6f);
                var ring = new Vector3(at.x, top, at.z);
                WaterRings.Add(ring, Mathf.Clamp(0.25f + enemy.height * 0.2f, 0.25f, 1.1f));
                if (look.worldVelocity.sqrMagnitude > 20f && ridge > 0.1f) WaterFx.SplashAt(ring + transform.forward * (kind.length * 0.2f), 0.3f);
            }
            if (phase.Value == blowing && blows == 0 && shownAge > 0.25f) Blow(top);
            if (phase.Value == slapping) Slaps(top);
        }

        void Sing(float dt)
        {
            if (!isMarine) return;
            if (song <= 0f) song = AnimalVoice.NextCall(kind.id) * Random.Range(0.3f, 1f) + 0.1f;
            song -= dt;
            if (song > 0f) return;
            AnimalVoice.Play(kind.id, AnimalMood.Calm, middle);
        }

        void Blow(float top)
        {
            blows++;
            Vector3 from = spout != null ? spout.position : middle + transform.forward * (kind.length * 0.3f);
            from.y = Mathf.Max(from.y, top + 0.05f);
            SeaFx.Blow(from, Mathf.Clamp(kind.length * 0.28f, 0.5f, 3.6f));
            Sfx.PlayAt(kind.length > 4f ? SfxId.WhaleBlow : SfxId.DolphinBlow, from, Mathf.Clamp(0.3f + kind.length * 0.06f, 0.3f, 1f), Mathf.Lerp(1.2f, 0.9f, Mathf.InverseLerp(1f, 12f, kind.length)), 30f + kind.length * 5f);
        }

        void Slaps(float top)
        {
            int due = body.Has("cauda") ? shownAge > 2.95f ? 1 : 0 : Mathf.FloorToInt((shownAge + 0.2f) / 1.5f);
            if (due <= blows || due > 3) return;
            blows = due;
            Vector3 tail = transform.position - transform.forward * (kind.length * 0.42f);
            tail.y = top;
            Crash(tail, 0.8f, 0.45f);
        }

        void Burst(Vector3 at, float top, bool rising, float fall)
        {
            at.y = top;
            if (kind.length > 5f)
            {
                Vector3 along = transform.forward * (kind.length * 0.3f);
                if (rising) WaterFx.SplashAt(at, 1f);
                else
                {
                    WaterFx.SplashAt(at + along, 1f);
                    WaterFx.SplashAt(at - along, 1f);
                    Crash(at, kind.length / 12f, kind.length > 10f ? 0.9f : 0.35f);
                }
                return;
            }
            float power = Mathf.Clamp(0.3f + fall * 0.05f + kind.length * 0.08f, 0.3f, 1f) * (rising ? 0.7f : 1f);
            WaterFx.SplashAt(at, power);
            Sfx.PlayAt(power > 0.6f ? SfxId.SplashBig : SfxId.Splash, at, power * 0.7f, Random.Range(0.95f, 1.2f), 45f);
        }

        static void Crash(Vector3 at, float size, float wave)
        {
            SeaFx.Crash(at, size);
            SeaPulse.Add(at, wave);
            Sfx.PlayAt(SfxId.WhaleSlap, at, 1f, Mathf.Lerp(1.15f, 0.95f, size), 140f);
            BossFx.Shake(at, 45f, 0.25f * size);
            for (int i = 0; i < 6; i++) WaterRings.Add(at + Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward * (size * 3f), 1.6f);
        }
    }
}
