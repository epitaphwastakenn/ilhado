using UnityEngine;

namespace Ilhado
{
    public sealed class MeleeAct
    {
        public MeleeArt art;
        public MeleeMove move;
        public int index = -1;
        public int serial;
        public float elapsed;
        public float speed = 1f;
        public float hold;
        public float charge;
        public bool charging;
        public bool guarding;
        public float shock;
        public bool clash;
        public float clashAt;

        public float length => move == null ? 1f : move.length / Mathf.Max(0.1f, speed);
        public float progress => move == null ? 0f : Mathf.Clamp01(elapsed / length);
        public float charge01 => art == null ? 0f : Mathf.Clamp01(charge / art.chargeTime);
        public bool cutting => move != null && !charging && progress >= move.wind * 0.9f && progress <= move.follow + 0.1f;

        public void Reset(MeleeArt next)
        {
            art = next;
            Stop();
            guarding = false;
            shock = 0f;
        }

        public void Stop()
        {
            move = null;
            index = -1;
            elapsed = 0f;
            hold = 0f;
            charge = 0f;
            charging = false;
            clash = false;
        }

        public void Clash()
        {
            if (clash || move == null) return;
            clash = true;
            clashAt = elapsed;
        }

        public void Begin(int next, float pace, float from = 0f)
        {
            move = art.Move(next);
            index = next;
            speed = pace;
            serial++;
            elapsed = from * length;
            hold = 0f;
            charging = false;
            clash = false;
        }

        public void Tick(float dt)
        {
            shock = Mathf.MoveTowards(shock, 0f, dt * 5f);
            if (move == null) return;
            if (charging)
            {
                charge += dt * speed;
                return;
            }
            if (hold > 0f)
            {
                hold -= dt;
                return;
            }
            elapsed += dt;
        }
    }

    public sealed class MeleePoser
    {
        enum Stage
        {
            Rest,
            Wind,
            Strike,
            Linger,
            Return,
            Charge,
            Guard,
            Clash
        }

        const float drawPace = 12f;
        const float gazeEvery = 13f;
        const float gazeLength = 1.9f;

        MeleeGlide glide;
        MeleeArt art;
        MeleeTool tool;
        Stage stage;
        int serial = -1;
        float clock;
        float restful;
        float jolt;
        float joltClock;
        bool struck;
        bool flowed;

        public void Forget()
        {
            art = null;
            tool = null;
            jolt = 0f;
        }

        void Enter(MeleeMoves.Frame drawn, MeleeMoves.Frame rest, int now, float pace)
        {
            serial = now;
            stage = Stage.Rest;
            struck = false;
            jolt = 0f;
            glide.Snap(drawn);
            glide.Catch(rest, 0f);
            glide.Throw(pace, 1.75f);
        }

        public MeleeMoves.Frame Step(MeleeTool next, MeleeSwing swing, bool world, float sprint, float low, float dt)
        {
            if (world && next.body != null) next = next.body;
            clock += dt;
            art = null;
            MeleeMoves.Frame rest = MeleeMoves.Blend(next.rest, next.run, sprint * (1f - low));
            if (low > 0f) rest = MeleeMoves.Blend(rest, next.low, low);
            if (tool != next)
            {
                tool = next;
                Enter(next.draw, rest, swing.serial, next.drawPace);
            }
            MeleeBlow blow = next.Blow(swing.step, low);
            float wind = swing.contact * blow.wind;
            float end = swing.contact + (swing.struck ? blow.back : blow.after);
            bool flows = swing.chained && low <= 0f && sprint < 0.5f;
            Stage now = !swing.active ? Stage.Rest : swing.elapsed < wind ? Stage.Wind : swing.elapsed < end ? Stage.Strike : Stage.Return;
            MeleeMoves.Frame target = rest;
            float pace = 4.8f / wind;
            if (now == Stage.Wind)
            {
                float k = swing.elapsed / wind;
                target = blow.top;
                target.grip += blow.sweep * Mathf.Sin(k * Mathf.PI);
                target.rotation *= Quaternion.Euler(-4f * k * k, 0f, 0f);
                target.weight = 0.75f;
            }
            else if (now == Stage.Strike) target = Strike(blow, swing, wind);
            else if (now == Stage.Return)
            {
                if (flows) target = MeleeMoves.Blend(rest, next.Blow(swing.step + 1, 0f).top, blow.flow);
                pace = blow.loose;
            }
            else
            {
                target = world ? target : Breathe(target, next.heft, sprint + low, dt);
                pace = stage == Stage.Rest ? next.drawPace : blow.loose;
            }
            bool turned = serial != swing.serial || now == Stage.Return && stage == Stage.Strike || now == Stage.Rest && stage != Stage.Rest || swing.struck && !struck && swing.elapsed > swing.contact + 0.004f;
            if (turned) glide.Catch(target, serial != swing.serial ? 0.5f : swing.struck ? 0.4f : 0.9f);
            else if (now == Stage.Return && flows != flowed) glide.Catch(target);
            flowed = flows;
            if (swing.struck && !struck)
            {
                jolt = 1f;
                joltClock = 0f;
            }
            serial = swing.serial;
            struck = swing.struck;
            stage = now;
            MeleeMoves.Frame frame = glide.Ease(target, pace, dt);
            return jolt > 0f ? Shiver(frame, dt) : frame;
        }

        MeleeMoves.Frame Breathe(MeleeMoves.Frame frame, float heft, float busy, float dt)
        {
            restful = stage != Stage.Rest || busy > 0.05f ? 0f : Mathf.Repeat(restful + dt, gazeEvery);
            float gaze = Mathf.Clamp01((restful - gazeEvery + gazeLength) / gazeLength);
            if (gaze > 0f && gaze < 1f)
            {
                float rise = Mathf.Sin(gaze * Mathf.PI);
                rise *= rise;
                frame.grip += new Vector3(-0.035f, 0.03f, -0.03f) * rise;
                frame.rotation = Quaternion.Euler(5f * rise, -9f * rise, 0f) * frame.rotation * Quaternion.Euler(0f, 0f, Mathf.Sin(gaze * Mathf.PI * 2f) * 34f * rise);
            }
            float slow = clock * 1.55f;
            frame.grip += new Vector3(Mathf.Sin(slow * 0.5f) * 0.0022f, Mathf.Sin(slow) * 0.0026f, 0f) * (0.6f + heft);
            frame.rotation = Quaternion.Euler(Mathf.Sin(slow - 0.7f) * 0.7f * (0.5f + heft), Mathf.Sin(slow * 0.5f - 0.5f) * 0.8f * (0.5f + heft), 0f) * frame.rotation;
            return frame;
        }

        static MeleeMoves.Frame Strike(MeleeBlow blow, MeleeSwing swing, float wind)
        {
            if (swing.elapsed < swing.contact)
            {
                float k = Mathf.InverseLerp(wind, swing.contact, swing.elapsed);
                MeleeMoves.Frame top = blow.top;
                top.rotation *= Quaternion.Euler(-4f, 0f, 0f);
                MeleeMoves.Frame falling = MeleeMoves.Curve(top, blow.hit, blow.bow, Mathf.Pow(k, blow.rush), Mathf.Pow(k, blow.lag));
                falling.weight = Mathf.Lerp(0.75f, 1f, k);
                return falling;
            }
            float past = swing.elapsed - swing.contact;
            if (swing.struck)
            {
                float r = Mathf.Clamp01(past / blow.back);
                r = r * (2f - r);
                MeleeMoves.Frame back = MeleeMoves.Curve(blow.hit, blow.bounce, Vector3.zero, r, r);
                back.weight = 1f - r * 0.4f;
                return back;
            }
            float f = 1f - Mathf.Pow(1f - Mathf.Clamp01(past / blow.after), 2.2f);
            MeleeMoves.Frame gone = MeleeMoves.Curve(blow.hit, blow.through, blow.past, f, f);
            gone.weight = 1f;
            return gone;
        }

        MeleeMoves.Frame Shiver(MeleeMoves.Frame frame, float dt)
        {
            joltClock += dt;
            jolt = Mathf.Exp(-joltClock * 17f);
            float wave = Mathf.Sin(joltClock * 118f) * jolt;
            frame.rotation *= Quaternion.Euler(wave * 2.1f, Mathf.Sin(joltClock * 87f + 1f) * jolt * 1.1f, 0f);
            frame.grip += new Vector3(0f, wave * 0.0022f, -jolt * 0.004f);
            if (jolt < 0.01f) jolt = 0f;
            return frame;
        }

        public MeleeMoves.Frame Step(MeleeAct act, bool world, float sprint, float low, float dt)
        {
            clock += dt;
            tool = null;
            MeleeArt next = act.art;
            MeleeMove move = act.move;
            MeleeMoves.Frame rest = world ? MeleeMoves.Blend(Carry(next.rest, next.carry, 40f, new Vector3(0.1f, 0f, 0f)), Carry(next.run, 24f, 62f, new Vector3(0.1f, 0.02f, 0f)), sprint) : MeleeMoves.Blend(next.rest, next.run, sprint);
            rest = MeleeMoves.Blend(rest, Low(), low);
            if (art != next)
            {
                art = next;
                Enter(Held(Drawn(world), next, world), Held(rest, next, world), act.serial, drawPace);
            }
            Stage now = move == null ? act.guarding ? Stage.Guard : Stage.Rest : act.charging ? Stage.Charge : act.progress < move.wind ? Stage.Wind : act.progress < move.follow ? Stage.Strike : act.progress < move.next ? Stage.Linger : Stage.Return;
            if (act.clash && move != null && now != Stage.Wind && now != Stage.Charge) now = act.elapsed < act.clashAt + 0.13f ? Stage.Clash : Stage.Return;
            MeleeMoves.Frame target = rest;
            float pace = 12f;
            float wind = move == null ? 0f : 5.6f / Mathf.Max(0.05f, move.wind * act.length);
            switch (now)
            {
                case Stage.Guard:
                    target = Shield(act, world);
                    pace = 27f;
                    break;
                case Stage.Charge:
                    target = Ready(act, world);
                    pace = 15f;
                    break;
                case Stage.Wind:
                    float k = act.progress / move.wind;
                    target = Draw(move, 1f + 0.05f * k, world);
                    target.weight = 0.8f;
                    pace = Mathf.Clamp(wind, 14f, 60f);
                    break;
                case Stage.Strike:
                    target = Strike(move, act.progress, world);
                    target.weight = Mathf.Lerp(0.8f, 1f, Mathf.InverseLerp(move.wind, move.contact, act.progress));
                    pace = Mathf.Clamp(wind, 14f, 60f);
                    break;
                case Stage.Linger:
                    target = Settle(move, act.progress, world);
                    target.weight = 0.9f;
                    pace = 16f;
                    break;
                case Stage.Clash:
                    target = Rebound(move, world);
                    pace = 24f;
                    break;
                case Stage.Return:
                    pace = Mathf.Clamp(5.5f / Mathf.Max(0.05f, (1f - move.next) * act.length), 11f, 20f);
                    break;
                default:
                    if (!world) target = Breathe(rest, 0.4f, sprint + low, dt);
                    pace = stage == Stage.Rest ? drawPace : 13f;
                    break;
            }
            target = Held(target, next, world);
            bool blow = now == Stage.Wind || now == Stage.Strike || now == Stage.Linger;
            bool before = stage == Stage.Wind || stage == Stage.Strike || stage == Stage.Linger;
            if (now != stage && !(blow && before) || serial != act.serial) glide.Catch(target, now == Stage.Guard ? 0.3f : now == Stage.Clash ? -0.18f : 0.8f);
            if (now == Stage.Clash && stage != Stage.Clash)
            {
                jolt = 0.8f;
                joltClock = 0f;
            }
            serial = act.serial;
            stage = now;
            MeleeMoves.Frame frame = glide.Ease(target, pace, dt);
            frame.spin = now == Stage.Strike || now == Stage.Linger ? target.spin : 0f;
            return jolt > 0f ? Shiver(frame, dt) : frame;
        }

        static MeleeMoves.Frame Held(MeleeMoves.Frame frame, MeleeArt art, bool world)
        {
            frame.support = world ? art.support : art.viewSupport;
            if (!world && art.viewSupport > 0f) frame.support = Mathf.Lerp(art.viewSupport, -0.2f, ((frame.rotation * Vector3.forward).y - 0.58f) * 4f);
            frame.slide = world ? art.slide : art.viewSlide;
            frame.both = art.support != 0f;
            if (world && !frame.both)
            {
                Vector3 points = frame.rotation * Vector3.forward;
                frame.grip += new Vector3(0.12f, -0.02f, -0.05f) * (Mathf.Clamp01(points.y * 1.5f - 0.35f) * Mathf.Clamp01(0.55f - points.z * 1.4f));
            }
            frame.hips = frame.turn * 0.35f;
            return frame;
        }

        static MeleeMoves.Frame Drawn(bool world) => MeleeMoves.Pose(0.02f, world ? -0.4f : -0.46f, 0.26f, -42f, -38f, 30f);

        static MeleeMoves.Frame Shield(MeleeAct act, bool world)
        {
            MeleeMoves.Frame shield = !world ? act.art.guard : act.art.shield ? Carry(act.art.guard, 50f, 16f, new Vector3(0.12f, -0.03f, -0.06f)) : Carry(act.art.guard, 20f, -78f, new Vector3(0.05f, 0.02f, 0f));
            shield.weight = 0.6f;
            shield.grip += new Vector3(0f, -0.02f, -0.07f) * act.shock;
            shield.rotation = shield.rotation * Quaternion.Euler(-14f * act.shock, 9f * act.shock, 0f);
            return shield;
        }

        static MeleeMoves.Frame Carry(MeleeMoves.Frame frame, float lift, float yaw, Vector3 shift)
        {
            Vector3 blade = Quaternion.Euler(-lift, yaw, 0f) * Vector3.forward;
            Vector3 flat = Vector3.ProjectOnPlane(Vector3.back, blade).normalized;
            frame.grip += shift;
            frame.rotation = Quaternion.LookRotation(blade, Vector3.Cross(blade, flat));
            return frame;
        }

        static MeleeMoves.Frame Low() => new MeleeMoves.Frame { grip = new Vector3(0.17f, -0.18f, 0.38f), rotation = Quaternion.Euler(-16f, -18f, -54f) };

        MeleeMoves.Frame Ready(MeleeAct act, bool world)
        {
            float power = act.charge01;
            MeleeMoves.Frame frame = act.art.braced && !world ? act.art.brace : Draw(act.art.heavy, 1f + 0.08f * power, world);
            float shake = 0.0032f * power * power;
            frame.grip += new Vector3(Mathf.Sin(clock * 71f), Mathf.Sin(clock * 83f + 1.7f), Mathf.Sin(clock * 59f)) * shake;
            frame.turn *= Mathf.Lerp(0.7f, 1.15f, power);
            frame.weight = 0.8f;
            return frame;
        }

        static MeleeMoves.Frame Draw(MeleeMove move, float far, bool world) => move.shape == MeleeShape.Thrust ? Stab(move, (1f - far) * 1.2f, world) : Cut(move, move.from * far, world);

        static MeleeMoves.Frame Rebound(MeleeMove move, bool world)
        {
            MeleeMoves.Frame back = move.shape == MeleeShape.Thrust ? Stab(move, 0.55f, world) : Cut(move, Mathf.Clamp(move.from * 0.36f, -32f, 32f), world);
            back.weight = 0.55f;
            back.step = 0.7f;
            return back;
        }

        static MeleeMoves.Frame Settle(MeleeMove move, float t, bool world)
        {
            float k = Mathf.InverseLerp(move.follow, 1f, t);
            k = 1f - Mathf.Exp(-k * 9f);
            MeleeMoves.Frame last = move.shape == MeleeShape.Thrust ? Stab(move, 1f - 0.16f * k, world) : Cut(move, move.to * (1f + 0.09f * k), world);
            last.spin = 0f;
            last.step = 1f;
            return last;
        }

        static MeleeMoves.Frame Strike(MeleeMove move, float t, bool world)
        {
            MeleeMoves.Frame frame = Sweep(move, t, world);
            frame.step = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(move.wind, move.contact, t));
            return frame;
        }

        static MeleeMoves.Frame Sweep(MeleeMove move, float t, bool world)
        {
            const float lead = 1.05f;
            if (move.shape == MeleeShape.Thrust)
            {
                float reach = t < move.contact ? Mathf.InverseLerp(move.wind, move.contact, t) : 1f;
                return Stab(move, Mathf.Lerp((1f - lead) * 1.2f, 1f, reach * reach * (3f - 2f * reach)), world);
            }
            if (move.shape == MeleeShape.Spin)
            {
                float k = Mathf.InverseLerp(move.wind, move.follow, t);
                float total = move.to - move.from + 360f * (move.hits - 1);
                if (!world) return Cut(move, move.from + total * k, false);
                float early = Mathf.Clamp01(k * 6f);
                float tail = Mathf.Clamp01((k - 0.86f) / 0.14f);
                MeleeMoves.Frame body = Cut(move, Mathf.Lerp(Mathf.Lerp(move.from, -24f, early), move.to, tail), true);
                float whole = 360f * Mathf.Max(1, move.hits);
                body.spin = (Mathf.Cos(move.travel * Mathf.Deg2Rad) < 0f ? -1f : 1f) * whole * (k * k * (3f - 2f * k));
                return body;
            }
            if (t < move.contact)
            {
                float k = Mathf.InverseLerp(move.wind, move.contact, t);
                return Cut(move, move.from * lead * (1f - Mathf.Pow(k, 1.7f)), world);
            }
            float after = Mathf.InverseLerp(move.contact, move.follow, t);
            return Cut(move, move.to * (1f - (1f - after) * (1f - after)), world);
        }

        static MeleeMoves.Frame Ram(MeleeMove move, float k, bool world)
        {
            MeleeMoves.Frame frame = world ? Carry(move.chamber, 34f, 30f, new Vector3(0.1f, 0f, 0f)) : move.chamber;
            frame.grip += new Vector3(0.015f, -0.02f, -0.05f) * k;
            frame.turn = Mathf.LerpUnclamped(-16f, 32f, k);
            frame.lean = Mathf.LerpUnclamped(-4f, 16f, k);
            return frame;
        }

        static MeleeMoves.Frame Stab(MeleeMove move, float k, bool world)
        {
            if (move.bash) return Ram(move, k, world);
            return new MeleeMoves.Frame
            {
                grip = Vector3.LerpUnclamped(new Vector3(0.2f, -0.17f, 0.2f), new Vector3(0.045f, world ? -0.1f : -0.16f, 0.6f), k),
                rotation = Quaternion.Euler(Mathf.Lerp(-5f, world ? -7f : -move.lift, k), Mathf.Lerp(-7f, -5f, k), Mathf.Lerp(-42f, -78f, k)),
                turn = Mathf.Lerp(30f, -24f, k),
                lean = Mathf.Lerp(-5f, 17f, k)
            };
        }

        static MeleeMoves.Frame Cut(MeleeMove move, float angle, bool world)
        {
            angle = world ? move.Shown(angle) : move.Seen(angle);
            float heading = move.travel * Mathf.Deg2Rad;
            var along = new Vector3(Mathf.Cos(heading), Mathf.Sin(heading), 0f);
            if (world && move.shape != MeleeShape.Spin) along = (along + Vector3.down * (0.34f * (1f - Mathf.Clamp01(Mathf.Abs(along.y) / 0.4f)))).normalized;
            float wide = world && move.shape != MeleeShape.Spin ? Mathf.Lerp(angle < 0f && along.y < 0f ? 1.22f : 0.84f, 1.32f, Mathf.Abs(along.x)) : 1f;
            angle *= wide;
            var side = new Vector3(-along.y, along.x, 0f);
            if (side.y < -0.02f || Mathf.Abs(side.y) <= 0.02f && side.x > 0f) side = -side;
            float theta = angle * Mathf.Deg2Rad;
            float cone = move.cone * (world ? 0.55f : 1f) * Mathf.Deg2Rad;
            Vector3 flat = Vector3.forward * Mathf.Cos(theta) + along * Mathf.Sin(theta);
            Vector3 blade = flat * Mathf.Cos(cone) + side * Mathf.Sin(cone);
            Vector3 edge = along * Mathf.Cos(theta) - Vector3.forward * Mathf.Sin(theta);
            Vector3 grip = move.center + along * (move.reach * (world ? 1.45f : 1f) * Mathf.Sin(theta)) + Vector3.forward * (0.09f * (Mathf.Cos(theta) - 1f));
            if (!world)
            {
                float sine = Mathf.Sin(theta);
                grip += new Vector3(0.05f, -0.17f, 0.08f) * (Mathf.Clamp01(-along.y * 1.6f - 0.6f) * Mathf.Clamp01(sine));
                grip += new Vector3(0.05f, -0.19f, 0.1f) * (Mathf.Clamp01(along.y * 1.6f - 0.6f) * Mathf.Clamp01(-sine * 1.3f));
            }
            if (move.shape != MeleeShape.Spin) grip += (world ? new Vector3(0.18f, 0f, 0.14f) : new Vector3(0.13f, -0.1f, 0.09f)) * (Mathf.Clamp01(-along.y * 1.6f - 0.6f) * Mathf.Clamp01(-Mathf.Sin(theta)));
            return new MeleeMoves.Frame { grip = grip, rotation = Quaternion.LookRotation(blade, -edge), turn = move.turn * (world ? 1.4f : 1f) * along.x * Mathf.Sin(theta), lean = 5f - 15f * along.y * Mathf.Sin(theta) };
        }
    }
}
