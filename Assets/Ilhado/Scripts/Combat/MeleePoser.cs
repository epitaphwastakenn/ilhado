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
        MeleeMoves.Frame now;
        MeleeMoves.Frame start;
        MeleeArt art;
        int serial = -1;
        float guard;
        float clock;

        public MeleeMoves.Frame Step(MeleeAct act, bool world, float sprint, float low, float dt)
        {
            clock += dt;
            guard = Mathf.Lerp(guard, act.guarding ? 1f : 0f, 1f - Mathf.Exp(-22f * dt));
            MeleeMoves.Frame rest = world ? MeleeMoves.Blend(Carry(act.art.rest, act.art.carry, 40f, new Vector3(0.1f, 0f, 0f)), Carry(act.art.run, 24f, 62f, new Vector3(0.1f, 0.02f, 0f)), sprint * (1f - guard)) : MeleeMoves.Blend(act.art.rest, act.art.run, sprint * (1f - guard));
            rest = MeleeMoves.Blend(rest, Low(), low);
            MeleeMoves.Frame shield = world ? Carry(act.art.guard, 20f, -78f, new Vector3(0.05f, 0.02f, 0f)) : act.art.guard;
            shield.weight = 0.6f;
            shield.grip += new Vector3(0f, -0.02f, -0.07f) * act.shock;
            shield.rotation = shield.rotation * Quaternion.Euler(-14f * act.shock, 9f * act.shock, 0f);
            rest = MeleeMoves.Blend(rest, shield, guard);
            if (art != act.art)
            {
                art = act.art;
                now = rest;
                serial = act.serial;
            }
            if (serial != act.serial)
            {
                serial = act.serial;
                start = now;
            }
            if (act.move == null) now = MeleeMoves.Blend(now, rest, 1f - Mathf.Exp(-17f * dt));
            else if (act.charging) now = MeleeMoves.Blend(now, Ready(act, world), 1f - Mathf.Exp(-13f * dt));
            else now = Follow(act.move, act.progress, start, rest, world);
            now.support = act.art.support * (world || act.art.support < 0f ? 1f : 0.45f);
            now.both = act.art.support != 0f;
            now.slide = world ? act.art.slide : 0f;
            return now;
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
            MeleeMove heavy = act.art.heavy;
            MeleeMoves.Frame frame = Draw(heavy, world);
            float power = act.charge01;
            float shake = 0.0032f * power * power;
            frame.grip += new Vector3(Mathf.Sin(clock * 71f), Mathf.Sin(clock * 83f + 1.7f), Mathf.Sin(clock * 59f)) * shake;
            frame.turn *= Mathf.Lerp(0.7f, 1.15f, power);
            frame.weight = 0.8f;
            return frame;
        }

        static MeleeMoves.Frame Draw(MeleeMove move, bool world) => move.shape == MeleeShape.Thrust ? Stab(move, 0f, world) : Cut(move, move.from, world);

        static MeleeMoves.Frame Follow(MeleeMove move, float t, MeleeMoves.Frame start, MeleeMoves.Frame rest, bool world)
        {
            if (t < move.wind)
            {
                float k = t / move.wind;
                MeleeMoves.Frame ready = Draw(move, world);
                ready.weight = 0.8f;
                return MeleeMoves.Blend(start, ready, 1f - (1f - k) * (1f - k));
            }
            if (t < move.follow)
            {
                MeleeMoves.Frame cut = Strike(move, t, world);
                cut.weight = 1f;
                return cut;
            }
            MeleeMoves.Frame last = Strike(move, move.follow, world);
            last.weight = 1f;
            last.spin = 0f;
            float back = (t - move.follow) / (1f - move.follow);
            return MeleeMoves.Blend(last, rest, back * back * (3f - 2f * back));
        }

        static MeleeMoves.Frame Strike(MeleeMove move, float t, bool world)
        {
            if (move.shape == MeleeShape.Thrust)
            {
                float reach = t < move.contact ? Mathf.InverseLerp(move.wind, move.contact, t) : 1f;
                return Stab(move, reach * reach * (3f - 2f * reach), world);
            }
            if (move.shape == MeleeShape.Spin)
            {
                float k = Mathf.InverseLerp(move.wind, move.follow, t);
                float total = move.to - move.from + 360f * (move.hits - 1);
                if (!world) return Cut(move, move.from + total * k, false);
                float lead = Mathf.Clamp01(k * 6f);
                float tail = Mathf.Clamp01((k - 0.86f) / 0.14f);
                MeleeMoves.Frame body = Cut(move, Mathf.Lerp(Mathf.Lerp(move.from, -24f, lead), move.to, tail), true);
                float whole = 360f * Mathf.Max(1, move.hits);
                body.spin = (Mathf.Cos(move.travel * Mathf.Deg2Rad) < 0f ? -1f : 1f) * whole * (k * k * (3f - 2f * k));
                return body;
            }
            if (t < move.contact)
            {
                float k = Mathf.InverseLerp(move.wind, move.contact, t);
                return Cut(move, move.from * (1f - Mathf.Pow(k, 1.7f)), world);
            }
            float after = Mathf.InverseLerp(move.contact, move.follow, t);
            return Cut(move, move.to * (1f - (1f - after) * (1f - after)), world);
        }

        static MeleeMoves.Frame Stab(MeleeMove move, float k, bool world)
        {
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
            float heading = move.travel * Mathf.Deg2Rad;
            var along = new Vector3(Mathf.Cos(heading), Mathf.Sin(heading), 0f);
            if (world && move.shape != MeleeShape.Spin) along = (along + Vector3.down * (0.34f * (1f - Mathf.Clamp01(Mathf.Abs(along.y) / 0.4f)))).normalized;
            float wide = world && move.shape != MeleeShape.Spin ? Mathf.Lerp(0.84f, 1.32f, Mathf.Abs(along.x)) : 1f;
            angle *= wide;
            var side = new Vector3(-along.y, along.x, 0f);
            if (side.y < -0.02f || Mathf.Abs(side.y) <= 0.02f && side.x > 0f) side = -side;
            float theta = angle * Mathf.Deg2Rad;
            float cone = move.cone * (world ? 0.55f : 1f) * Mathf.Deg2Rad;
            Vector3 flat = Vector3.forward * Mathf.Cos(theta) + along * Mathf.Sin(theta);
            Vector3 blade = flat * Mathf.Cos(cone) + side * Mathf.Sin(cone);
            Vector3 edge = along * Mathf.Cos(theta) - Vector3.forward * Mathf.Sin(theta);
            Vector3 grip = move.center + along * (move.reach * (world ? 1.45f : 1f) * Mathf.Sin(theta)) + Vector3.forward * (0.09f * (Mathf.Cos(theta) - 1f));
            if (move.shape != MeleeShape.Spin) grip += (world ? new Vector3(0.18f, 0f, 0.14f) : new Vector3(0.13f, -0.1f, 0.09f)) * (Mathf.Clamp01(-along.y * 1.6f - 0.6f) * Mathf.Clamp01(-Mathf.Sin(theta)));
            return new MeleeMoves.Frame { grip = grip, rotation = Quaternion.LookRotation(blade, -edge), turn = move.turn * (world ? 1.4f : 1f) * along.x * Mathf.Sin(theta), lean = 5f - 15f * along.y * Mathf.Sin(theta) };
        }
    }
}
