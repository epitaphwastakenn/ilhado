using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [RequireComponent(typeof(EnemyAnimator))]
    public class AlienBody : MonoBehaviour
    {
        const float detailRange = 48f;
        const float resetDistance = 1.6f;

        [Serializable]
        public class Look
        {
            public string name;
            public Renderer[] renderers = new Renderer[0];
        }

        [Serializable]
        public class Chain
        {
            public Transform[] bones = new Transform[0];
            public float stiffness = 130f;
            public float damping = 11f;
            public float weight = 3f;
            public float swing = 34f;
            [NonSerialized] public Vector3[] tips;
            [NonSerialized] public Vector3[] speeds;
        }

        [Serializable]
        public struct Fold
        {
            public Transform bone;
            public Vector3 turn;
        }

        struct Act
        {
            public AlienClips.Clip clip;
            public float time;
            public float speed;
            public float weight;
            public float fade;
            public bool leaving;
            public bool upper;
        }

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static MaterialPropertyBlock block;

        public TextAsset motion;
        public Transform[] bones = new Transform[0];
        public bool[] lower = new bool[0];
        public Look[] looks = new Look[0];
        public Renderer[] shines = new Renderer[0];
        public Chain[] chains = new Chain[0];
        public Transform[] gazeBones = new Transform[0];
        public Transform[] flinchBones = new Transform[0];
        public float gazeYaw = 58f;
        public float gazePitch = 34f;
        public float flinch = 13f;
        public string idleClip = "parado";
        public string walkClip = "andar";
        public string runClip = "correr";
        public float walkSpeed = 1.6f;
        public float runSpeed = 5f;
        public float slopeFollow;
        public Fold[] folds = new Fold[0];
        public float foldHeight;
        public Transform hips;
        public Transform waist;

        [NonSerialized] public Action<string> marked;
        [NonSerialized] public float shine = 1f;
        [NonSerialized] public float slack = 1f;
        [NonSerialized] public float gazeWeight;
        [NonSerialized] public Vector3 gazePoint;
        [NonSerialized] public bool still;
        [NonSerialized] public float brace;
        [NonSerialized] public float cadence = -1f;

        AlienClips clips;
        AlienClips.Clip idle;
        AlienClips.Clip walk;
        AlienClips.Clip run;
        AlienClips.Clip braceIdle;
        AlienClips.Clip braceWalk;
        float braceTime;
        float braced;
        EnemyAnimator look;
        Vector3[] rests;
        Material[] glowing;
        Color[] tones;
        Quaternion[] turns;
        Vector3[] moves;
        Vector3[] scales;
        Act now;
        Act before;
        float idleTime;
        float gait;
        float pace;
        float stirring;
        float gaze;
        float gazeAcross;
        float gazeUp;
        float shown = -1f;
        float side = 1f;
        float slopeTimer;
        Vector3 slope = Vector3.up;
        Vector3 slopeGoal = Vector3.up;
        bool near;
        float folded;
        float foldTimer;
        bool foldWanted;
        float heading;
        bool reversed;

        public float actTime01 => now.clip != null ? Mathf.Clamp01(now.time / now.clip.seconds) : 0f;
        public bool isActing => now.clip != null && !now.leaving;

        void Awake()
        {
            look = GetComponent<EnemyAnimator>();
            clips = AlienClips.Of(motion);
            idle = clips.Find(idleClip);
            walk = clips.Find(walkClip);
            run = clips.Find(runClip);
            turns = new Quaternion[bones.Length];
            moves = new Vector3[bones.Length];
            scales = new Vector3[bones.Length];
            rests = new Vector3[bones.Length];
            for (int i = 0; i < bones.Length; i++) rests[i] = bones[i].localPosition;
            for (int i = 0; i < chains.Length; i++)
            {
                chains[i].tips = new Vector3[chains[i].bones.Length];
                chains[i].speeds = new Vector3[chains[i].bones.Length];
            }
            glowing = new Material[shines.Length];
            tones = new Color[shines.Length];
            for (int i = 0; i < shines.Length; i++)
            {
                glowing[i] = shines[i].sharedMaterial;
                tones[i] = glowing[i].GetColor(emissionId);
            }
            idleTime = UnityEngine.Random.Range(0f, idle.seconds);
            gait = UnityEngine.Random.value;
        }

        public void Dress(int seed)
        {
            side = (seed / 7 & 1) == 0 ? 1f : -1f;
            now = before = default;
            still = false;
            brace = braced = 0f;
            cadence = -1f;
            shown = -1f;
            slope = slopeGoal = Vector3.up;
            Untangle();
            if (looks.Length == 0) return;
            int chosen = seed % looks.Length;
            for (int i = 0; i < looks.Length; i++) foreach (Renderer part in looks[i].renderers) part.gameObject.SetActive(i == chosen);
        }

        public void Untangle()
        {
            for (int i = 0; i < chains.Length; i++) if (chains[i].speeds != null) for (int k = 0; k < chains[i].bones.Length; k++) chains[i].speeds[k] = new Vector3(float.NaN, 0f, 0f);
        }

        public bool Has(string clip) => clips.Find(clip) != null;

        public void Gait(string idleName, string walkName)
        {
            idle = clips.Find(idleName) ?? idle;
            walk = clips.Find(walkName) ?? walk;
            idleTime = Mathf.Repeat(idleTime, idle.seconds);
        }

        public void Stance(string idleName, string walkName)
        {
            braceIdle = clips.Find(idleName);
            braceWalk = clips.Find(walkName);
            braceTime = idleTime;
        }

        public float Length(string name)
        {
            AlienClips.Clip clip = clips.Find(name);
            return clip != null ? clip.seconds : 0f;
        }

        public bool Plays(string name) => isActing && now.clip.name == name;

        public void Play(string name, float fade = 0.1f, float speed = 1f, bool upper = false)
        {
            AlienClips.Clip clip = clips.Find(name);
            if (clip == null) return;
            if (now.clip != null)
            {
                before = now;
                before.leaving = true;
                before.fade = fade;
            }
            now = new Act { clip = clip, speed = speed, weight = fade <= 0f ? 1f : 0f, fade = fade, upper = upper };
        }

        public void Stop(float fade = 0.15f)
        {
            if (now.clip == null || now.leaving) return;
            now.leaving = true;
            now.fade = fade;
        }

        public void Stop(string name, float fade = 0.15f)
        {
            if (Plays(name)) Stop(fade);
        }

        public void Tick(float dt)
        {
            float distance = Vector3.Distance(CameraPoint(), transform.position);
            near = distance < detailRange;
            Locomotion(dt);
            Advance(ref before, dt, false);
            Advance(ref now, dt, true);
            if (!near && looks.Length > 0 && !Seen() && !look.Watched(70f, true)) return;
            for (int i = 0; i < bones.Length; i++)
            {
                turns[i] = Quaternion.identity;
                moves[i] = Vector3.zero;
                scales[i] = Vector3.one;
            }
            Mix(idle, idleTime / idle.seconds, 1f, false);
            float ready = braceIdle != null && braceWalk != null ? Ease(braced) : 0f;
            if (stirring > 0.001f)
            {
                float quick = run == null ? 0f : walk == null ? 1f : Mathf.InverseLerp(walkSpeed, Mathf.Max(walkSpeed + 0.1f, runSpeed * 0.75f), pace);
                if (quick < 1f && ready < 1f) Mix(walk, gait, stirring, false);
                if (ready > 0f) MixReady(ready);
                if (quick > 0f) Mix(run, gait, quick >= 1f ? stirring : quick * stirring, false);
            }
            else if (ready > 0f) Mix(braceIdle, braceTime / braceIdle.seconds, ready, false);
            if (before.clip != null && before.weight > 0f) Mix(before.clip, before.time / before.clip.seconds, Ease(before.weight), before.upper);
            if (now.clip != null) Mix(now.clip, now.time / now.clip.seconds, Ease(now.weight), now.upper);
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i].localRotation = turns[i];
                if (clips.moving[i]) bones[i].localPosition = rests[i] + moves[i];
                if (clips.growing[i]) bones[i].localScale = scales[i];
            }
            Steer(dt);
            Stoop(dt);
            if (!look.isDead) Flinch();
            Gaze(dt);
            if (near) Sway(Mathf.Min(dt, 0.033f));
            Glow();
        }

        void MixReady(float ready)
        {
            float moved = ready * stirring;
            if (moved < 1f) Mix(braceIdle, braceTime / braceIdle.seconds, ready * (1f - stirring) / (1f - moved), false);
            Mix(braceWalk, gait, moved, false);
        }

        static Vector3 CameraPoint()
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null) return Vector3.zero;
            return local.cameraRig != null && local.cameraRig.worldCamera != null ? local.cameraRig.worldCamera.transform.position : local.transform.position;
        }

        bool Seen()
        {
            for (int i = 0; i < looks.Length; i++) foreach (Renderer part in looks[i].renderers) if (part.isVisible) return true;
            for (int i = 0; i < shines.Length; i++) if (shines[i].isVisible) return true;
            return false;
        }

        void Locomotion(float dt)
        {
            idleTime = Mathf.Repeat(idleTime + dt, idle.seconds);
            if (braceIdle != null) braceTime = Mathf.Repeat(braceTime + dt, braceIdle.seconds);
            braced = Mathf.MoveTowards(braced, brace, dt * 3.4f);
            float speed = still || look.isDead ? 0f : look.planarVelocity.magnitude;
            pace = Mathf.Lerp(pace, speed, 1f - Mathf.Exp(-9f * dt));
            stirring = Mathf.MoveTowards(stirring, speed > 0.25f ? Mathf.Clamp01(speed / (walkSpeed * 0.6f)) : 0f, dt * 6f);
            if (speed <= 0.05f) return;
            float slow = walk != null ? walk.stride : run.stride;
            if (braceWalk != null) slow = Mathf.Lerp(slow, braceWalk.stride, braced);
            float fast = run != null ? run.stride : slow;
            float stride = Mathf.Lerp(slow, fast, Mathf.InverseLerp(walkSpeed, Mathf.Max(walkSpeed + 0.1f, runSpeed * 0.75f), pace));
            float last = gait;
            gait = Mathf.Repeat(gait + (reversed ? -speed : speed) * dt / Mathf.Max(0.1f, stride), 1f);
            if (cadence >= 0f) gait = Mathf.Repeat(gait + Mathf.DeltaAngle(gait * 360f, cadence * 360f) / 360f * Mathf.Min(1f, dt * 3f), 1f);
            if (near && stirring > 0.3f) Report(run != null && (walk == null || pace > (walkSpeed + runSpeed * 0.75f) * 0.5f) ? run : walk, last, gait, reversed);
        }

        void Report(AlienClips.Clip clip, float from, float to, bool back = false)
        {
            if (marked == null || clip == null) return;
            for (int i = 0; i < clip.marks.Length; i++)
            {
                float at = clip.marks[i].time;
                if (back ? to <= from ? at < from && at >= to : at < from || at >= to : from <= to ? at > from && at <= to : at > from || at <= to) marked(clip.marks[i].name);
            }
        }

        void Advance(ref Act act, float dt, bool report)
        {
            if (act.clip == null) return;
            float length = act.clip.seconds;
            float from = act.time / length;
            act.time += dt * act.speed;
            if (act.clip.loop) act.time = Mathf.Repeat(act.time, length);
            else act.time = Mathf.Min(act.time, length);
            if (report && !act.leaving) Report(act.clip, from, act.time / length);
            float rate = act.fade <= 0f ? 1f : dt / act.fade;
            act.weight = Mathf.MoveTowards(act.weight, act.leaving ? 0f : 1f, rate);
            if (act.leaving && act.weight <= 0f) act.clip = null;
        }

        static float Ease(float t) => t * t * (3f - 2f * t);

        void Mix(AlienClips.Clip clip, float at, float weight, bool upper)
        {
            if (weight <= 0f) return;
            float place = Mathf.Clamp01(at) * (clip.frames - 1);
            int a = Mathf.Min((int)place, clip.frames - 1);
            int b = Mathf.Min(a + 1, clip.frames - 1);
            float t = place - a;
            for (int i = 0; i < bones.Length; i++)
            {
                if (upper && lower[i]) continue;
                Quaternion[] spins = clip.turns[i];
                Quaternion goal = spins != null ? Quaternion.LerpUnclamped(spins[a], spins[b], t) : Quaternion.identity;
                turns[i] = weight >= 1f ? goal : Quaternion.SlerpUnclamped(turns[i], goal, weight);
                Vector3[] steps = clip.moves[i];
                if (clips.moving[i]) moves[i] = Vector3.LerpUnclamped(moves[i], steps != null ? Vector3.LerpUnclamped(steps[a], steps[b], t) : Vector3.zero, weight);
                Vector3[] sizes = clip.scales[i];
                if (clips.growing[i]) scales[i] = Vector3.LerpUnclamped(scales[i], sizes != null ? Vector3.LerpUnclamped(sizes[a], sizes[b], t) : Vector3.one, weight);
            }
        }

        void Steer(float dt)
        {
            if (hips == null || waist == null) return;
            Vector3 way = transform.InverseTransformDirection(look.planarVelocity);
            float goal = 0f;
            if (!still && way.x * way.x + way.z * way.z > 0.16f)
            {
                goal = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                reversed = Mathf.Abs(goal) > (reversed ? 85f : 105f);
                if (reversed) goal -= 180f * Mathf.Sign(goal);
            }
            else reversed = false;
            heading = Mathf.Lerp(heading, Mathf.Clamp(goal, -75f, 75f), 1f - Mathf.Exp(-7f * dt));
            float weight = stirring * (now.clip != null && !now.upper ? 1f - Ease(now.weight) : 1f);
            if (weight <= 0.01f || Mathf.Abs(heading) < 1f) return;
            Quaternion held = waist.rotation;
            hips.rotation = Quaternion.AngleAxis(heading * weight, transform.up) * hips.rotation;
            waist.rotation = Quaternion.Slerp(waist.rotation, held, 0.85f);
        }

        void Stoop(float dt)
        {
            if (folds.Length == 0) return;
            foldTimer -= dt;
            if (foldTimer <= 0f)
            {
                foldTimer = 0.12f;
                Vector3 chest = transform.position + Vector3.up * 1.1f;
                Vector3 ahead = Vector3.ClampMagnitude(look.planarVelocity * 0.35f, 0.9f);
                foldWanted = !look.isDead && (Roofed(chest) || Roofed(chest + ahead) || Roofed(chest - ahead * 0.5f));
            }
            folded = Mathf.MoveTowards(folded, foldWanted ? 1f : 0f, dt * 3.2f);
            if (folded <= 0f) return;
            float weight = Ease(folded);
            for (int i = 0; i < folds.Length; i++) folds[i].bone.localRotation = Quaternion.Euler(folds[i].turn * weight) * folds[i].bone.localRotation;
        }

        bool Roofed(Vector3 chest) => Physics.SphereCast(chest, 0.16f, Vector3.up, out _, foldHeight - 1.26f, Layers.groundMask, QueryTriggerInteraction.Ignore);

        void Flinch()
        {
            float hurt = look.hurt01;
            if (hurt <= 0f) return;
            for (int i = 0; i < flinchBones.Length; i++) flinchBones[i].localRotation *= Quaternion.Euler(-flinch * hurt, flinch * 0.7f * hurt * side, flinch * 0.4f * hurt * side);
        }

        void Gaze(float dt)
        {
            if (gazeBones.Length == 0) return;
            float across = 0f;
            float up = 0f;
            float goal = look.isDead ? 0f : gazeWeight;
            if (goal > 0f)
            {
                Vector3 way = transform.InverseTransformDirection(gazePoint - gazeBones[gazeBones.Length - 1].position);
                across = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
                if (Mathf.Abs(across) > 120f) goal = 0f;
                across = Mathf.Clamp(across, -gazeYaw, gazeYaw);
                up = Mathf.Clamp(-Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg, -gazePitch, gazePitch);
            }
            gaze = Mathf.MoveTowards(gaze, goal, dt * 3.5f);
            float blend = 1f - Mathf.Exp(-9f * dt);
            if (goal > 0f)
            {
                gazeAcross = Mathf.Lerp(gazeAcross, across, blend);
                gazeUp = Mathf.Lerp(gazeUp, up, blend);
            }
            if (gaze <= 0.001f) return;
            float share = gaze / gazeBones.Length;
            for (int i = 0; i < gazeBones.Length; i++) gazeBones[i].rotation = Quaternion.AngleAxis(gazeAcross * share, transform.up) * Quaternion.AngleAxis(gazeUp * share, transform.right) * gazeBones[i].rotation;
        }

        void Sway(float dt)
        {
            for (int c = 0; c < chains.Length; c++)
            {
                Chain chain = chains[c];
                for (int i = 0; i < chain.bones.Length; i++)
                {
                    Transform bone = chain.bones[i];
                    Vector3 reach = i + 1 < chain.bones.Length ? chain.bones[i + 1].localPosition : i > 0 ? bone.localPosition : Vector3.down * 0.2f;
                    Vector3 root = bone.position;
                    Vector3 goal = bone.TransformPoint(reach);
                    float length = Vector3.Distance(root, goal);
                    if (length < 0.001f) continue;
                    if (float.IsNaN(chain.speeds[i].x) || (chain.tips[i] - goal).sqrMagnitude > resetDistance * resetDistance)
                    {
                        chain.tips[i] = goal;
                        chain.speeds[i] = Vector3.zero;
                        continue;
                    }
                    Vector3 speed = chain.speeds[i];
                    speed += ((goal - chain.tips[i]) * chain.stiffness - speed * chain.damping + Vector3.down * chain.weight) * dt;
                    Vector3 tip = chain.tips[i] + speed * dt;
                    Vector3 rest = (goal - root) / length;
                    Vector3 way = (tip - root).normalized;
                    float bent = Vector3.Angle(rest, way);
                    float limit = chain.swing * slack;
                    if (bent > limit) way = Vector3.Slerp(rest, way, limit / bent);
                    chain.tips[i] = root + way * length;
                    chain.speeds[i] = Vector3.ClampMagnitude(speed, 30f);
                    bone.rotation = Quaternion.FromToRotation(rest, way) * bone.rotation;
                }
            }
        }

        public void Shine() => Glow();

        void Glow()
        {
            float goal = Mathf.Max(0f, shine);
            if (Mathf.Abs(goal - shown) < 0.01f) return;
            if (block == null) block = new MaterialPropertyBlock();
            for (int i = 0; i < shines.Length; i++) if (shines[i] == null || shines[i].sharedMaterial != glowing[i]) return;
            shown = goal;
            for (int i = 0; i < shines.Length; i++)
            {
                shines[i].GetPropertyBlock(block);
                block.SetColor(emissionId, tones[i] * goal);
                shines[i].SetPropertyBlock(block);
            }
        }

        public Quaternion Lean(float dt)
        {
            if (slopeFollow <= 0f || !near) return Quaternion.identity;
            slopeTimer -= dt;
            if (slopeTimer <= 0f)
            {
                slopeTimer = 0.16f;
                slopeGoal = Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 1.3f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.55f ? hit.normal : Vector3.up;
            }
            slope = Vector3.Slerp(slope, slopeGoal, 1f - Mathf.Exp(-9f * dt));
            return Quaternion.FromToRotation(Vector3.up, Vector3.Slerp(Vector3.up, transform.InverseTransformDirection(slope), slopeFollow));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => block = null;
    }
}
