using UnityEngine;

namespace Ilhado
{
    public partial class EnemyBehaviourForeman
    {
        const float cableRest = 1.15f;
        const float hookReach = 0.6f;
        const float hookToBall = 1.3f;

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int beamPowerId = Shader.PropertyToID("_Power");

        public Transform pulley;
        public Transform hook;
        public Transform ball;
        public Transform cable;
        public Renderer flame;
        public GameObject[] glassParts = new GameObject[0];
        public Light halo;
        public Transform beam;
        public Renderer beamShell;
        public Light beamLight;
        public ParticleSystem smoke;
        public ParticleSystem steam;
        public GameObject ballPrefab;
        public GameObject rockPrefab;
        public GameObject ballVfx;
        public GameObject slamVfx;
        public GameObject liftVfx;
        public GameObject roofVfx;
        public GameObject sparkVfx;
        public GameObject glassVfx;
        public GameObject fallVfx;

        MaterialPropertyBlock lampBlock;
        Color flameTone;
        Vector3 hookAt;
        Vector3 hookSpeed;
        Vector3 hookFrom;
        Vector3 ballAt;
        Vector3 beamTo;
        float cableNow = cableRest;
        float ballSpin;
        float flamePower = 1f;
        float haloPower;
        float beamPower;
        float beamLightPower;
        bool released;
        bool thrown;
        bool slammed;
        bool freed;
        bool lifted;
        bool carrying;
        bool lampDead;

        public Vector3 lampPoint => headBone.TransformPoint(headOffset);
        public Vector3 hookPoint => hookAt;

        void PrepareCrane()
        {
            lampBlock = new MaterialPropertyBlock();
            if (flame != null) flameTone = flame.sharedMaterial.GetColor(emissionId);
            if (halo != null) haloPower = halo.intensity;
            if (beamLight != null) beamLightPower = beamLight.intensity;
            if (beam != null) beam.gameObject.SetActive(false);
            if (beamLight != null) beamLight.enabled = false;
        }

        void ResetCrane()
        {
            hookAt = pulley.position + Vector3.down * cableRest;
            hookSpeed = Vector3.zero;
            cableNow = cableRest;
            carrying = false;
            released = false;
            lampDead = false;
            flamePower = 1f;
            ball.gameObject.SetActive(false);
            glass.OnValueChanged -= OnGlass;
            glass.OnValueChanged += OnGlass;
            ShowGlass(glass.Value);
        }

        void ShowGlass(int stage)
        {
            for (int i = 0; i < glassParts.Length; i++)
            {
                bool shown = i == 0 ? stage < 3 : i == 3 ? stage >= 3 : stage >= i && stage < 3;
                if (glassParts[i].activeSelf != shown) glassParts[i].SetActive(shown);
            }
        }

        void OnGlass(byte before, byte now)
        {
            ShowGlass(now);
            if (now <= before) return;
            Vector3 at = lampPoint;
            if (now < 3)
            {
                Sfx.PlayAt(SfxId.PortholeCrack, at, 1f, Random.Range(1f, 1.1f));
                Vfx.Spawn(sparkVfx, at + transform.forward * 0.3f, Quaternion.LookRotation(transform.forward));
                return;
            }
            Sfx.PlayAt(SfxId.PortholeBreak, at, 1f, 0.9f);
            if (LocalNear(70f)) BossFx.Spawn(glassVfx, at, transform.rotation, 1f);
            Shake(at, 0.35f, 16f);
        }

        protected override void ShowPhase(byte value)
        {
            if (look.isDead) return;
            slammed = false;
            thrown = false;
            freed = false;
            lifted = false;
            if (value == lifting) released = false;
            float span = Span(value);
            switch (value)
            {
                case whipping: body.Play("mangual", 0.15f, body.Length("mangual") / span); break;
                case hauling: body.Play("recolhe", 0.08f, body.Length("recolhe") / span); break;
                case lifting: body.Play("ergue", 0.15f, body.Length("ergue") / span); break;
                case swinging: body.Play("desfila", 0.2f, body.Length("desfila") / span); break;
                case hurling: body.Play("arremessa", 0.12f, body.Length("arremessa") / span); break;
                case quaking: body.Play("teto", 0.15f, body.Length("teto") / span); break;
                case inspecting:
                    beamTo = transform.position + transform.forward * 5f;
                    body.Play("inspeciona", 0.15f, body.Length("inspeciona") / span);
                    Sfx.PlayAt(SfxId.LampSwitch, lampPoint, 1f, 0.6f);
                    break;
                case slapping: body.Play("tapa", 0.1f, body.Length("tapa") / span); break;
                case whistling: body.Play("apito", 0.15f, body.Length("apito") / span); break;
                case blackout:
                    if (carrying) Shatter(ballAt);
                    released = true;
                    body.Play("apagao", 0.05f, body.Length("apagao") / span);
                    Sfx.PlayAt(SfxId.ForemanRoar, lampPoint, 1f, 1.3f);
                    Sfx.PlayAt(SfxId.LureOut, lampPoint, 1f, 0.8f);
                    break;
                default: body.Stop(0.25f); break;
            }
        }

        protected override void Collapse()
        {
            if (carrying) Shatter(ballAt);
        }

        void Shatter(Vector3 at)
        {
            carrying = false;
            Vfx.Spawn(ballVfx, at, Quaternion.identity);
            Sfx.PlayAt(SfxId.ForemanSlam, at, 0.8f, 1.2f);
        }

        protected override void Marked(string name)
        {
            switch (name)
            {
                case "passo":
                    base.Marked(name);
                    Shake(transform.position, 0.1f, 11f);
                    break;
                case "vento":
                    Sfx.PlayAt(SfxId.AnchorSwing, hookAt, 1f, Random.Range(0.72f, 0.8f));
                    break;
                case "range":
                    Sfx.PlayAt(SfxId.ChainRattle, pulley.position, 1f, Random.Range(0.8f, 0.92f));
                    if (phase.Value == hauling) Vfx.Spawn(sparkVfx, hookAt, Quaternion.LookRotation(Vector3.up));
                    break;
                case "apito":
                    Sfx.PlayAt(SfxId.WarHorn, lampPoint, 1f, 1.62f);
                    Sfx.PlayAt(SfxId.MoleSteam, lampPoint, 0.8f, 1.3f);
                    if (steam != null) steam.Play(true);
                    break;
                case "urra":
                    Sfx.PlayAt(SfxId.ForemanRoar, lampPoint, 1f, Random.Range(0.96f, 1.02f));
                    Shake(transform.position, 0.4f, 22f);
                    break;
                case "joelho":
                    Sfx.PlayAt(SfxId.ForemanSlam, transform.position, 0.7f, 1.15f);
                    Vfx.Spawn(fallVfx, GroundBelow(transform.position) + Vector3.up * 0.1f, Quaternion.identity, 0.7f);
                    Shake(transform.position, 0.3f, 15f);
                    break;
                case "cai":
                    Sfx.PlayAt(SfxId.ForemanSlam, transform.position, 1f, 0.8f);
                    Vfx.Spawn(fallVfx, GroundBelow(transform.position + transform.forward * 1.2f) + Vector3.up * 0.1f, Quaternion.identity, 1.3f);
                    Shake(transform.position, 0.55f, 22f);
                    break;
                default:
                    base.Marked(name);
                    break;
            }
        }

        protected override void Behold(float dt)
        {
            PlayerAgent near = NearestPlayer(transform.position, 20f);
            body.gazeWeight = near != null && phase.Value == 0 ? 1f : 0f;
            if (near != null) body.gazePoint = near.eyePosition + Vector3.down * 0.2f;
        }

        protected override void Move(float dt) => body.shine = 0.55f + 0.45f * flamePower;

        protected override float DyingShine() => Mathf.Lerp(1f, 0.05f, Mathf.Clamp01((look.deathSeconds - 1.4f) / 1.6f));

        protected override void Animate(float dt)
        {
            base.Animate(dt);
            Crane(dt);
            Lamp(dt);
        }

        Vector3 Ring(Vector3 point, Vector3 tip, float gap)
        {
            Vector3 way = tip - point;
            return way.sqrMagnitude > 0.01f ? point + way.normalized * gap : point + Vector3.up * gap;
        }

        static Vector3 Bend(Vector3 a, Vector3 b, Vector3 c, float t) => Vector3.LerpUnclamped(Vector3.LerpUnclamped(a, b, t), Vector3.LerpUnclamped(b, c, t), t);

        static float Smooth(float t)
        {
            t = Mathf.Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        void Crane(float dt)
        {
            Vector3 tip = pulley.position;
            float size = transform.localScale.x;
            byte now = look.isDead ? (byte)0 : phase.Value;
            float f = now == 0 ? 0f : phaseAge / Span(now);
            float reach = hookReach * size;
            float wanted = cableRest * size;
            bool held = false;
            bool load = false;
            Vector3 goal = hookAt;
            switch (now)
            {
                case whipping:
                    if (f >= whipContact)
                    {
                        held = true;
                        goal = Ring(mark.Value, tip, reach);
                        if (!slammed) Land();
                    }
                    else if (f > 0.64f)
                    {
                        if (!thrown)
                        {
                            thrown = true;
                            hookFrom = hookAt;
                        }
                        float u = (f - 0.64f) / (whipContact - 0.64f);
                        held = true;
                        goal = Bend(hookFrom, tip + (Vector3.up * 1.5f + transform.forward * 0.9f) * size, mark.Value + Vector3.up * reach, u * u * (1.5f - 0.5f * u));
                    }
                    else wanted = Mathf.Lerp(cableRest, 1.9f, f * 2f) * size;
                    break;
                case hauling:
                    if (f < 0.62f)
                    {
                        held = true;
                        float tug = Mathf.Sin(phaseAge * 47f) * 0.02f;
                        goal = Ring(mark.Value, tip, reach + tug);
                    }
                    else if (!freed)
                    {
                        freed = true;
                        cableNow = Vector3.Distance(tip, hookAt);
                        hookSpeed = (tip - hookAt).normalized * 5f + Vector3.up * 2.5f;
                        Vfx.Spawn(sparkVfx, hookAt, Quaternion.LookRotation(Vector3.up));
                        Sfx.PlayAt(SfxId.ImpactMetal, hookAt, 0.8f, 0.7f);
                    }
                    break;
                case lifting:
                    held = true;
                    load = f > 0.36f;
                    float dug = Mathf.Lerp(-0.62f, 0.34f, Smooth((f - 0.36f) / 0.14f)) * size;
                    if (f < 0.36f)
                    {
                        if (!thrown)
                        {
                            thrown = true;
                            hookFrom = hookAt;
                        }
                        goal = Bend(hookFrom, (hookFrom + mark.Value) * 0.5f + Vector3.up * 1.2f * size, mark.Value + Vector3.up * (0.68f * size), Smooth(f / 0.34f));
                    }
                    else
                    {
                        if (!lifted)
                        {
                            lifted = true;
                            Vfx.Spawn(liftVfx, mark.Value + Vector3.up * 0.05f, Quaternion.identity);
                            Sfx.PlayAt(SfxId.RockBreak, mark.Value, 1f, 0.7f);
                            Shake(mark.Value, 0.3f, 14f);
                        }
                        float k = Smooth((f - 0.5f) / 0.46f);
                        ballAt = Vector3.Lerp(mark.Value + Vector3.up * dug, BallAt(0f), k) + Vector3.up * (Mathf.Sin(k * Mathf.PI) * 0.5f * size);
                        goal = Ring(ballAt, tip, hookToBall * size);
                    }
                    break;
                case swinging:
                    held = true;
                    load = true;
                    ballAt = BallAt(f);
                    goal = Ring(ballAt, tip, hookToBall * size);
                    break;
                case hurling:
                    if (released || f >= hurlRelease + 0.04f) break;
                    held = true;
                    load = true;
                    if (!thrown)
                    {
                        thrown = true;
                        hookFrom = transform.InverseTransformPoint(ballAt);
                    }
                    Vector3 back = new Vector3(2.5f, 1.75f, -1.3f);
                    Vector3 local = f < 0.4f ? Bend(hookFrom, new Vector3(2.7f, 0.75f, 1.4f), back, Smooth(f / 0.38f)) : Bend(back, new Vector3(2.2f, 0.1f, 2.2f), hurlPoint, Mathf.Pow(Mathf.Clamp01((f - 0.4f) / (hurlRelease - 0.4f)), 1.5f));
                    ballAt = transform.TransformPoint(local);
                    goal = Ring(ballAt, tip, hookToBall * size);
                    break;
                case quaking:
                    if (f >= 0.3f && f < 0.71f)
                    {
                        held = true;
                        if (!thrown)
                        {
                            thrown = true;
                            hookFrom = hookAt;
                        }
                        float up = 1f - Mathf.Pow(1f - Mathf.Clamp01((f - 0.3f) / 0.06f), 2f);
                        goal = Vector3.Lerp(hookFrom, Ring(mark.Value, tip, reach), up);
                        if (up >= 1f && !slammed)
                        {
                            slammed = true;
                            Vfx.Spawn(roofVfx, mark.Value + Vector3.down * 0.05f, Quaternion.LookRotation(Vector3.down));
                            Sfx.PlayAt(SfxId.ForemanSlam, mark.Value, 0.7f, 1.4f);
                        }
                    }
                    else if (f >= 0.71f && !freed)
                    {
                        freed = true;
                        cableNow = Vector3.Distance(tip, hookAt);
                        hookSpeed = Vector3.down * 2f;
                    }
                    break;
            }
            if (held)
            {
                hookSpeed = dt > 0f ? Vector3.ClampMagnitude((goal - hookAt) / dt, 16f) : Vector3.zero;
                hookAt = goal;
                cableNow = Vector3.Distance(tip, hookAt);
            }
            else Dangle(dt, tip, wanted);
            load &= !released;
            if (carrying != load)
            {
                carrying = load;
                ball.gameObject.SetActive(load);
            }
            Vector3 upright = tip - hookAt;
            upright = upright.sqrMagnitude > 0.001f ? upright.normalized : Vector3.up;
            Vector3 ahead = Vector3.ProjectOnPlane(transform.forward, upright);
            if (ahead.sqrMagnitude < 0.01f) ahead = Vector3.ProjectOnPlane(transform.right, upright);
            Quaternion turn = Quaternion.LookRotation(ahead.normalized, upright);
            hook.SetPositionAndRotation(hookAt, turn);
            if (carrying)
            {
                ballSpin += dt * (now == swinging ? 150f * Mathf.Cos(f * Mathf.PI * 2f) : 30f);
                ball.SetPositionAndRotation(ballAt, turn * Quaternion.Euler(0f, ballSpin, 0f));
            }
            Vector3 line = hookAt - tip;
            float length = line.magnitude;
            cable.SetPositionAndRotation(tip, length > 0.01f ? Quaternion.LookRotation(line) : Quaternion.identity);
            cable.localScale = new Vector3(1f, 1f, length / Mathf.Max(0.01f, size));
        }

        void Land()
        {
            slammed = true;
            Vector3 at = mark.Value;
            Vfx.Spawn(slamVfx, at + Vector3.up * 0.06f, Quaternion.identity);
            Sfx.PlayAt(SfxId.ForemanSlam, at, 1f, Random.Range(0.94f, 1.02f));
            Shake(at, 0.6f, 20f);
        }

        void Dangle(float dt, Vector3 tip, float wanted)
        {
            if ((hookAt - tip).sqrMagnitude > 400f)
            {
                hookAt = tip + Vector3.down * wanted;
                hookSpeed = Vector3.zero;
                cableNow = wanted;
                return;
            }
            cableNow = Mathf.MoveTowards(cableNow, wanted, dt * 6.5f);
            float step = Mathf.Min(dt, 0.033f);
            if (step <= 0f) return;
            hookSpeed = (hookSpeed + Vector3.down * (15f * step)) * Mathf.Exp(-(cableNow > wanted + 0.3f ? 1.3f : 2.6f) * step);
            Vector3 next = hookAt + hookSpeed * step;
            Vector3 line = next - tip;
            float gap = line.magnitude;
            if (gap > cableNow) next = tip + line * (cableNow / gap);
            if (look.isDead || cableNow > 2.2f)
            {
                float floor = GroundBelow(next).y + 0.16f;
                if (next.y < floor && floor - next.y < 1.5f) next.y = floor;
            }
            hookSpeed = Vector3.ClampMagnitude((next - hookAt) / step, cableNow > wanted + 0.3f ? 16f : 5.5f);
            hookAt = next;
        }

        void Lamp(float dt)
        {
            byte now = phase.Value;
            float f = now == 0 ? 0f : phaseAge / Span(now);
            float noise = Mathf.PerlinNoise(Time.time * 7f, enemy.lookSeed * 0.013f);
            float goal = 0.85f + noise * 0.3f + (overtime.Value ? 0.35f : 0f);
            float rate = 6f;
            switch (now)
            {
                case whipping: goal += f < whipContact ? 1.5f * f / whipContact : 0f; break;
                case lifting: goal += 0.8f * f; break;
                case swinging: goal += 0.9f; break;
                case hurling: goal += f < hurlRelease ? 1.3f : 0f; break;
                case quaking: goal += f > 0.3f && f < 0.7f ? 1.2f : 0.3f; break;
                case inspecting: goal += 1.9f * Smooth((f - 0.08f) / 0.14f) * Smooth((0.92f - f) / 0.08f); break;
                case slapping: goal += f < slapContact ? 1.1f * f / slapContact : 0f; break;
                case whistling: goal += 1.1f; break;
                case blackout:
                    goal = f < 0.76f ? noise > 0.72f ? 0.55f : 0.03f : 1.8f * Smooth((f - 0.76f) / 0.16f);
                    rate = 14f;
                    break;
            }
            if (look.isDead)
            {
                float t = look.deathSeconds;
                goal = t < 0.8f ? 2.2f : t < 2.6f ? noise > 0.5f ? 0.7f : 0.1f : 0f;
                rate = 14f;
                if (t > 2.62f && !lampDead)
                {
                    lampDead = true;
                    Vfx.Spawn(glassVfx, lampPoint, transform.rotation);
                    Sfx.PlayAt(SfxId.LureOut, lampPoint, 1f, 0.65f);
                }
            }
            flamePower = Mathf.MoveTowards(flamePower, goal, dt * rate);
            Vector3 lamp = lampPoint;
            if (flame != null)
            {
                lampBlock.SetColor(emissionId, flameTone * flamePower);
                flame.SetPropertyBlock(lampBlock);
            }
            if (halo != null)
            {
                bool lit = flamePower > 0.02f && LocalNear(48f);
                if (halo.enabled != lit) halo.enabled = lit;
                halo.transform.position = lamp + transform.forward * 0.3f;
                halo.intensity = haloPower * flamePower;
            }
            Beam(dt, now, f, lamp);
            if (smoke == null) return;
            bool puffing = !look.isDead && now != blackout;
            if (puffing != smoke.isPlaying)
            {
                if (puffing) smoke.Play(true);
                else smoke.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
        }

        void Beam(float dt, byte now, float f, Vector3 lamp)
        {
            float goal = now == inspecting && !look.isDead ? 0.3f * Smooth((f - 0.08f) / 0.08f) + 0.7f * Smooth((f - 0.2f) / 0.04f) : 0f;
            if (now == inspecting) goal *= Smooth((0.88f - f) / 0.05f);
            beamPower = Mathf.MoveTowards(beamPower, goal, dt * 6f);
            bool shown = beamPower > 0.01f && LocalNear(70f);
            if (beam != null && beam.gameObject.activeSelf != shown) beam.gameObject.SetActive(shown);
            if (beamLight != null && beamLight.enabled != shown) beamLight.enabled = shown;
            if (!shown) return;
            if (now == inspecting) beamTo = Vector3.Lerp(beamTo, mark.Value, 1f - Mathf.Exp(-12f * dt));
            Vector3 way = beamTo - lamp;
            Quaternion turn = Quaternion.LookRotation(way.sqrMagnitude > 0.01f ? way : transform.forward);
            float flicker = 0.88f + 0.12f * Mathf.PerlinNoise(Time.time * 23f, 0.4f);
            if (beam != null)
            {
                beam.SetPositionAndRotation(lamp + turn * Vector3.forward * 0.12f, turn);
                lampBlock.Clear();
                lampBlock.SetFloat(beamPowerId, beamPower * flicker);
                beamShell.SetPropertyBlock(lampBlock);
            }
            if (beamLight == null) return;
            beamLight.transform.SetPositionAndRotation(lamp, turn);
            beamLight.intensity = beamLightPower * beamPower * flicker;
        }
    }
}
