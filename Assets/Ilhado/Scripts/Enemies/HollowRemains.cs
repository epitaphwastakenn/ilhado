using UnityEngine;

namespace Ilhado
{
    public sealed class HollowRemains
    {
        const float gravity = -17f;
        const float probeInterval = 0.09f;
        const float restSpeed = 0.12f;

        struct Body
        {
            public Vector3 center;
            public Quaternion turn;
            public Vector3 velocity;
            public Vector3 spin;
            public float release;
            public float floor;
            public float probe;
            public float size;
            public bool round;
            public bool rests;
            public bool rang;
        }

        HollowGear.Piece[] pieces;
        Body[] bodies;
        float age;
        int rings;

        public bool active { get; private set; }
        public bool settled { get; private set; }
        public float seconds => age;

        static float ReleaseOf(string bone)
        {
            if (bone.StartsWith("arma") || bone.StartsWith("haste") || bone.StartsWith("besta") || bone.StartsWith("arco")) return 0.04f;
            if (bone.StartsWith("escudo")) return 0.1f;
            if (bone.StartsWith("mao")) return 0.05f;
            if (bone.StartsWith("antebraco")) return 0.09f;
            if (bone.StartsWith("braco")) return 0.14f;
            if (bone.StartsWith("ombreira")) return 0.17f;
            if (bone == "peito") return 0.24f;
            if (bone == "tronco") return 0.28f;
            if (bone == "quadril") return 0.33f;
            if (bone.StartsWith("coxa")) return 0.42f;
            if (bone.StartsWith("canela")) return 0.52f;
            if (bone.StartsWith("pe")) return 0.62f;
            return 0.86f;
        }

        public void Begin(HollowGear.Piece[] parts, Vector3 origin, Vector3 push, Vector3 drift, float violence)
        {
            pieces = parts;
            if (bodies == null || bodies.Length != parts.Length) bodies = new Body[parts.Length];
            age = 0f;
            rings = 0;
            active = true;
            settled = false;
            push.y = 0f;
            Vector3 way = push.sqrMagnitude > 0.001f ? push.normalized : Vector3.zero;
            for (int i = 0; i < parts.Length; i++)
            {
                Transform bone = parts[i].bone;
                Vector3 center = bone.TransformPoint(parts[i].center);
                Vector3 outward = center - origin;
                outward.y = 0f;
                float scale = bone.lossyScale.x;
                Vector3 half = parts[i].half * scale;
                float low = Mathf.Min(half.x, Mathf.Min(half.y, half.z));
                float high = Mathf.Max(half.x, Mathf.Max(half.y, half.z));
                bool feet = bone.name.StartsWith("pe") && bone.name.Length < 4;
                bodies[i] = new Body
                {
                    center = center,
                    turn = bone.rotation,
                    velocity = drift * 0.6f + way * (Random.Range(0.5f, 1.5f) * (feet ? 0.3f : 1f) * violence) + outward * (Random.Range(1.2f, 3.4f) * violence) + Random.insideUnitSphere * (0.5f * violence) + Vector3.up * (Random.Range(0.1f, 1.1f) * (feet ? 0.2f : 1f) * violence),
                    spin = Random.insideUnitSphere * ((feet ? 1.2f : 6.5f) * violence),
                    release = ReleaseOf(bone.name) / Mathf.Max(1f, violence * violence),
                    floor = float.NegativeInfinity,
                    probe = Random.Range(0f, probeInterval),
                    size = high,
                    round = low > high * 0.62f
                };
            }
        }

        public void Tick(float dt, bool detailed)
        {
            if (!active) return;
            age += dt;
            float step = Mathf.Min(dt, 0.034f);
            bool still = true;
            for (int i = 0; i < bodies.Length; i++)
            {
                if (!bodies[i].rests && age >= bodies[i].release) Move(ref bodies[i], pieces[i], step, detailed);
                still &= bodies[i].rests;
                Transform bone = pieces[i].bone;
                bone.rotation = bodies[i].turn;
                bone.position = bodies[i].center - bone.TransformVector(pieces[i].center);
            }
            settled = still;
        }

        public Vector3 CenterOf(int index) => index >= 0 && index < bodies.Length ? bodies[index].center : Vector3.zero;

        public int IndexOf(string bone)
        {
            for (int i = 0; i < pieces.Length; i++) if (pieces[i].bone.name == bone) return i;
            return -1;
        }

        void Move(ref Body body, HollowGear.Piece piece, float dt, bool detailed)
        {
            body.velocity.y += gravity * dt;
            body.probe -= dt;
            if (body.probe <= 0f || body.floor == float.NegativeInfinity)
            {
                body.probe = probeInterval;
                Vector3 top = body.center + Vector3.up * 0.35f;
                body.floor = Physics.Raycast(top, Vector3.down, out RaycastHit hit, 12f, Layers.groundMask, QueryTriggerInteraction.Ignore) ? hit.point.y : body.floor == float.NegativeInfinity ? body.center.y - 1f : body.floor;
                Vector3 flat = new Vector3(body.velocity.x, 0f, body.velocity.z);
                float pace = flat.magnitude;
                if (detailed && pace > 0.8f && Physics.Raycast(body.center, flat / pace, out RaycastHit wall, body.size + pace * probeInterval, Layers.groundMask, QueryTriggerInteraction.Ignore) && wall.normal.y < 0.5f)
                {
                    Vector3 bounced = Vector3.Reflect(flat, new Vector3(wall.normal.x, 0f, wall.normal.z).normalized) * 0.4f;
                    body.velocity = new Vector3(bounced.x, body.velocity.y, bounced.z);
                }
            }
            body.center += body.velocity * dt;
            float turn = body.spin.magnitude;
            if (turn > 0.01f) body.turn = Quaternion.AngleAxis(turn * dt * Mathf.Rad2Deg, body.spin / turn) * body.turn;
            Vector3 half = piece.half * piece.bone.lossyScale.x;
            Vector3 right = body.turn * Vector3.right;
            Vector3 up = body.turn * Vector3.up;
            Vector3 fore = body.turn * Vector3.forward;
            float reach = Mathf.Abs(right.y) * half.x + Mathf.Abs(up.y) * half.y + Mathf.Abs(fore.y) * half.z;
            reach = body.round ? Mathf.Min(reach, (half.x + half.y + half.z) / 3f) : reach * 0.94f;
            float depth = body.floor + reach - body.center.y;
            if (depth < 0f) return;
            body.center.y += depth;
            float impact = -body.velocity.y;
            if (impact > 0.9f)
            {
                body.velocity = new Vector3(body.velocity.x * 0.72f, impact * (body.round ? 0.34f : 0.24f), body.velocity.z * 0.72f);
                body.spin = body.spin * 0.6f + Random.insideUnitSphere * Mathf.Min(4f, impact * 1.1f);
                if (!body.rang && rings < 5 && detailed)
                {
                    rings++;
                    Sfx.PlayAt(rings == 1 ? SfxId.HollowFall : SfxId.HollowShield, body.center, Mathf.Clamp01(impact * 0.16f) * (rings == 1 ? 1f : 0.42f), Random.Range(0.86f, 1.25f), 30f);
                }
                body.rang = true;
                return;
            }
            if (body.velocity.y < 0f) body.velocity.y = 0f;
            float grip = Mathf.Exp(-(body.round ? 1.5f : 5.5f) * dt);
            body.velocity = new Vector3(body.velocity.x * grip, body.velocity.y, body.velocity.z * grip);
            Vector3 roll = Vector3.Cross(Vector3.up, body.velocity) / Mathf.Max(0.06f, reach);
            body.spin = Vector3.Lerp(body.spin, body.round ? roll : roll * 0.35f, 1f - Mathf.Exp(-9f * dt));
            Vector3 flatWay = half.x <= half.y && half.x <= half.z ? right : half.y <= half.z ? up : fore;
            if (!body.round)
            {
                Quaternion lay = Quaternion.FromToRotation(flatWay, flatWay.y >= 0f ? Vector3.up : Vector3.down);
                body.turn = Quaternion.Slerp(body.turn, lay * body.turn, 1f - Mathf.Exp(-7f * dt));
            }
            float speed = new Vector2(body.velocity.x, body.velocity.z).magnitude;
            body.rests = speed < restSpeed && body.spin.sqrMagnitude < 0.6f && (body.round || Mathf.Abs(flatWay.y) > 0.985f);
        }

        public void Stop() => active = false;
    }
}
