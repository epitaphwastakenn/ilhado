using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyAnimator))]
    public class BeastBody : MonoBehaviour
    {
        const float stepRange = 26f;
        const float slopeInterval = 0.2f;

        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

        [System.Serializable]
        public struct Sway
        {
            public Transform bone;
            public Vector3 gain;
            public float drift;
            public float rate;
        }

        [System.Serializable]
        public struct Gaze
        {
            public Transform bone;
            public float share;
        }

        [System.Serializable]
        public struct Droop
        {
            public int bone;
            public int group;
            public Vector3 euler;
        }

        struct Shell
        {
            public Collider part;
            public Transform bone;
            public Vector3 offset;
        }

        public BeastMotion motion;
        public Transform[] bones = new Transform[0];
        public string idleClip = "parado";
        public string walkClip = "andar";
        public string runClip = "correr";
        public string deathClip = "morrer";
        public float walkSpeed = 1.6f;
        public float runSpeed = 6f;
        public Sway[] sways = new Sway[0];
        public Gaze[] gazes = new Gaze[0];
        public Droop[] droops = new Droop[0];
        public Vector2 gazeLimit = new Vector2(55f, 30f);
        public float gazeRange = 18f;
        public float slopeFollow = 0.8f;
        public float stiffness = 80f;
        public float damping = 6f;
        public Vector3 flinch = new Vector3(-6f, 8f, 4f);
        public float[] walkSteps = new float[0];
        public float[] runSteps = new float[0];
        public SfxId stepSound = SfxId.StepPaw;
        public SfxId? runStepSound { get; set; }
        public float stepVolume = 0.4f;
        public float stepPitch = 1f;
        public float stepShake;
        public float variety = 0.05f;
        public Renderer[] glows = new Renderer[0];
        public Renderer shown;

        [System.NonSerialized] public readonly float[] limp = new float[2];
        public float gazeWeight { get; set; } = 1f;
        public string action => playing != null ? playing.name : null;
        public float actionTime { get; private set; }
        public float actionAge01 => playing != null ? Mathf.Clamp01(actionTime / Mathf.Max(0.01f, playing.seconds)) : 0f;
        public float running { get; private set; }
        public float seed { get; private set; }

        EnemyAnimator look;
        Enemy enemy;
        BeastMotion.Clip idle;
        BeastMotion.Clip walk;
        BeastMotion.Clip run;
        BeastMotion.Clip playing;
        Quaternion[] pose;
        Quaternion[] buffer;
        Quaternion[] from;
        Quaternion[] shownPose;
        Vector3 move;
        Vector3 fromMove;
        Vector3 shownMove;
        Vector3 rootRest;
        float fade;
        float fadeLength;
        float playRate = 1f;
        float clock;
        float phase;
        float walking;
        Vector3 springOffset;
        Vector3 springSpeed;
        Vector3 lastVelocity;
        float lastYaw;
        Vector2 gaze;
        float slopeTimer;
        Vector3 slope = Vector3.up;
        Vector3 slopeGoal = Vector3.up;
        MaterialPropertyBlock block;
        Color[] glowBase;
        float[] glowShown;
        bool falling;
        readonly List<Shell> shells = new List<Shell>(4);
        Transform skull;
        Vector3 skullOffset;
        Transform focus;
        Vector3 focusOffset;
        float watchTimer;
        bool watched;

        void Awake()
        {
            look = GetComponent<EnemyAnimator>();
            enemy = GetComponent<Enemy>();
            look.frozen = true;
            idle = motion.Find(idleClip);
            walk = motion.Find(walkClip);
            run = motion.Find(runClip) ?? walk;
            trot = motion.Find(trotClip);
            pose = new Quaternion[bones.Length];
            buffer = new Quaternion[bones.Length];
            from = new Quaternion[bones.Length];
            shownPose = new Quaternion[bones.Length];
            for (int i = 0; i < bones.Length; i++) shownPose[i] = Quaternion.identity;
            rootRest = bones[0].localPosition;
            block = new MaterialPropertyBlock();
            glowBase = new Color[glows.Length];
            glowShown = new float[glows.Length];
            for (int i = 0; i < glows.Length; i++)
            {
                glowBase[i] = glows[i].sharedMaterial.GetColor(emissionId);
                glowShown[i] = 1f;
            }
            skull = Bone("cabeca");
            if (skull == null) return;
            skullOffset = OffsetOf(skull, enemy.headCenter);
            Focus(skull, enemy.headCenter);
        }

        public Transform Bone(string boneName)
        {
            for (int i = 0; i < bones.Length; i++) if (bones[i].name == boneName) return bones[i];
            return null;
        }

        public Vector3 OffsetOf(Transform bone, Vector3 local) => bone.InverseTransformPoint(transform.TransformPoint(local));

        public Vector3 LocalOf(Transform bone, Vector3 offset) => transform.InverseTransformPoint(bone.TransformPoint(offset));

        public void Focus(Transform bone, Vector3 local) => FocusOffset(bone, OffsetOf(bone, local));

        public void FocusOffset(Transform bone, Vector3 offset)
        {
            focus = bone;
            focusOffset = offset;
            if (bone != null) enemy.headCenter = LocalOf(bone, offset);
        }

        public void Crown(string boneName)
        {
            skull = Bone(boneName);
            if (skull == null) return;
            skullOffset = OffsetOf(skull, enemy.headCenter);
            Focus(skull, enemy.headCenter);
        }

        public void FocusHead() => FocusOffset(skull, skullOffset);

        public T[] Parts<T>() where T : Collider
        {
            Transform holder = transform.Find("Hitbox");
            return holder != null ? holder.GetComponents<T>() : System.Array.Empty<T>();
        }

        public void Cling(Collider part, string boneName)
        {
            Transform bone = Bone(boneName);
            if (part == null || bone == null) return;
            shells.Add(new Shell { part = part, bone = bone, offset = OffsetOf(bone, CenterOf(part)) });
        }

        static Vector3 CenterOf(Collider part) => part is BoxCollider box ? box.center : part is CapsuleCollider capsule ? capsule.center : ((SphereCollider)part).center;

        void Follow()
        {
            for (int i = 0; i < shells.Count; i++) Move(shells[i].part, LocalOf(shells[i].bone, shells[i].offset));
            if (skull != null && enemy.headHit != null) Move(enemy.headHit, LocalOf(skull, skullOffset));
            if (focus != null) enemy.headCenter = LocalOf(focus, focusOffset);
        }

        static void Move(Collider part, Vector3 center)
        {
            if ((CenterOf(part) - center).sqrMagnitude < 0.0004f) return;
            if (part is BoxCollider box) box.center = center;
            else if (part is CapsuleCollider capsule) capsule.center = center;
            else if (part is SphereCollider sphere) sphere.center = center;
        }

        bool SeenByGuest(float dt)
        {
            watchTimer -= dt;
            if (watchTimer > 0f) return watched;
            watchTimer = 0.4f;
            watched = enemy.IsServer && look.Watched(70f, true);
            return watched;
        }

        public void Dress(int number)
        {
            seed = number % 997 * 0.731f;
            clock = seed;
            playing = null;
            falling = false;
            fade = 0f;
            phase = Mathf.Repeat(seed, 1f);
            springOffset = springSpeed = Vector3.zero;
            slope = slopeGoal = Vector3.up;
            System.Array.Clear(limp, 0, limp.Length);
            float size = 1f + variety * (Mathf.Repeat(seed * 1.37f, 2f) - 1f);
            look.poseScale = Vector3.one * size;
        }

        public bool Has(string clip) => motion.Find(clip) != null;

        public float Length(string clip) => motion.Find(clip)?.seconds ?? 0f;

        public void Play(string clip, float blend = 0.12f, float rate = 1f)
        {
            BeastMotion.Clip next = motion.Find(clip);
            if (next == null) return;
            BeginFade(blend);
            playing = next;
            actionTime = 0f;
            playRate = rate;
        }

        public void PlayFor(string clip, float seconds, float blend = 0.12f) => Play(clip, blend, Length(clip) / Mathf.Max(0.05f, seconds));

        public void Stop(float blend = 0.2f)
        {
            if (playing == null) return;
            BeginFade(blend);
            playing = null;
        }

        public void Glow(int index, float strength)
        {
            if (index >= glows.Length || Mathf.Abs(glowShown[index] - strength) < 0.01f) return;
            glowShown[index] = strength;
            glows[index].GetPropertyBlock(block);
            block.SetColor(emissionId, glowBase[index] * strength);
            glows[index].SetPropertyBlock(block);
        }

        public void Tone(int index, Color tone)
        {
            if (index >= glows.Length) return;
            glowBase[index] = glows[index].sharedMaterial.GetColor(emissionId) * tone;
            glowShown[index] = -1f;
        }

        public void Hurry(float rate) => playRate = rate;

        public void Kick(Vector3 worldDirection, float strength) => springSpeed += transform.InverseTransformDirection(worldDirection) * strength;

        void BeginFade(float blend)
        {
            System.Array.Copy(shownPose, from, from.Length);
            fromMove = shownMove;
            fade = blend;
            fadeLength = Mathf.Max(0.001f, blend);
        }

        public void Fall(float dt)
        {
            if (!falling)
            {
                falling = true;
                slopeGoal = GroundNormal();
                Play(deathClip, 0.1f);
            }
            Tick(dt);
        }

        public void Tick(float dt)
        {
            clock += dt;
            float speed = Vector3.Dot(look.planarVelocity, transform.forward);
            float pace = look.planarVelocity.magnitude;
            Advance(dt, speed, pace);
            Spring(dt);
            FollowSlope(dt);
            if (playing != null) actionTime += playing.stride > 0f ? pace * dt / (playing.stride * look.poseScale.x * transform.localScale.x) * playing.seconds : dt * playRate;
            if (fade > 0f) fade -= dt;
            if (shown != null && !shown.isVisible && !falling && !SeenByGuest(dt)) return;
            Compose();
            Apply(dt);
        }

        const string trotClip = "trotar";
        const float trotFrom = 2.3f;
        const float trotTo = 6.2f;

        BeastMotion.Clip trot;
        float trotting;

        void Advance(float dt, float speed, float pace)
        {
            walking = Mathf.MoveTowards(walking, pace > 0.25f && !falling ? Mathf.Clamp01(pace / (walkSpeed * 0.6f)) : 0f, dt * 5f);
            running = Mathf.MoveTowards(running, trot != null ? Mathf.InverseLerp(trotTo, trotTo + 1.4f, pace) : Mathf.InverseLerp(Mathf.Lerp(walkSpeed, runSpeed, 0.25f), Mathf.Lerp(walkSpeed, runSpeed, 0.7f), pace), dt * 4f);
            if (trot != null) trotting = Mathf.MoveTowards(trotting, Mathf.InverseLerp(trotFrom, trotFrom + 0.9f, pace), dt * 5f);
            float stride = Mathf.Lerp(trot != null ? Mathf.Lerp(walk.stride, trot.stride, trotting) : walk.stride, run.stride, running) * look.poseScale.x * transform.localScale.x;
            float before = phase;
            phase += (speed < -0.2f ? -pace : pace) * dt / Mathf.Max(0.1f, stride);
            if (pace > 0.3f && playing == null) Steps(before, phase, running > 0.5f ? runSteps : walkSteps, pace);
            phase = Mathf.Repeat(phase, 1f);
        }

        void Steps(float before, float after, float[] marks, float pace)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || (local.transform.position - transform.position).sqrMagnitude > stepRange * stepRange) return;
            for (int i = 0; i < marks.Length; i++)
            {
                if (Mathf.Floor(after - marks[i]) == Mathf.Floor(before - marks[i])) continue;
                Sfx.PlayAt(running > 0.5f && runStepSound.HasValue ? runStepSound.Value : stepSound, transform.position, stepVolume * Mathf.Lerp(0.6f, 1f, pace / runSpeed), stepPitch * Random.Range(0.94f, 1.06f), stepRange);
                if (stepShake > 0f) BossFx.Shake(transform.position, 14f, stepShake);
                return;
            }
        }

        void Compose()
        {
            motion.Sample(idle, clock / idle.seconds, pose, out move);
            if (walking > 0.001f)
            {
                Mix(walk, phase, walking);
                if (trot != null && trotting > 0.001f && running < 0.999f) Mix(trot, phase, trotting * walking);
                if (running > 0.001f) Mix(run, phase, running * walking);
            }
            if (playing != null) motion.Sample(playing, actionTime / playing.seconds, pose, out move);
            if (fade <= 0f) return;
            float t = 1f - fade / fadeLength;
            t = t * t * (3f - 2f * t);
            for (int i = 0; i < pose.Length; i++) pose[i] = Quaternion.SlerpUnclamped(from[i], pose[i], t);
            move = Vector3.LerpUnclamped(fromMove, move, t);
        }

        void Mix(BeastMotion.Clip clip, float at, float weight)
        {
            motion.Sample(clip, at, buffer, out Vector3 shift);
            for (int i = 0; i < pose.Length; i++) pose[i] = Quaternion.SlerpUnclamped(pose[i], buffer[i], weight);
            move = Vector3.LerpUnclamped(move, shift, weight);
        }

        void Apply(float dt)
        {
            System.Array.Copy(pose, shownPose, pose.Length);
            shownMove = move;
            bones[0].localPosition = rootRest + move;
            for (int i = 0; i < bones.Length; i++) bones[i].localRotation = pose[i];
            for (int i = 0; i < droops.Length; i++)
            {
                float weight = limp[droops[i].group];
                if (weight > 0f) bones[droops[i].bone].localRotation = Quaternion.Slerp(pose[droops[i].bone], Quaternion.Euler(droops[i].euler), weight);
            }
            if (falling) return;
            if (look.hurt01 > 0f) bones[0].localRotation *= Quaternion.Euler(flinch * look.hurt01);
            for (int i = 0; i < sways.Length; i++)
            {
                Sway sway = sways[i];
                float drift = Mathf.Sin(clock * sway.rate + i * 1.9f) * sway.drift;
                sway.bone.localRotation *= Quaternion.Euler(springOffset.z * sway.gain.x + drift * 0.5f, springOffset.x * sway.gain.y + drift, springOffset.x * sway.gain.z);
            }
            LookAround(dt);
            Follow();
        }

        void LookAround(float dt)
        {
            if (gazes.Length == 0) return;
            Vector2 goal = Vector2.zero;
            PlayerAgent seen = gazeWeight > 0.01f ? Nearest() : null;
            if (seen != null)
            {
                Vector3 local = transform.InverseTransformPoint(seen.transform.position + Vector3.up * 1.4f) - Vector3.up * (enemy.height * 0.75f);
                float side = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
                if (Mathf.Abs(side) < 115f) goal = new Vector2(Mathf.Clamp(side, -gazeLimit.x, gazeLimit.x), Mathf.Clamp(-Mathf.Atan2(local.y, new Vector2(local.x, local.z).magnitude) * Mathf.Rad2Deg, -gazeLimit.y, gazeLimit.y)) * gazeWeight;
            }
            gaze = Vector2.Lerp(gaze, goal, 1f - Mathf.Exp(-6f * dt));
            if (gaze.sqrMagnitude < 0.01f) return;
            for (int i = 0; i < gazes.Length; i++)
            {
                Transform bone = gazes[i].bone;
                Quaternion turn = Quaternion.AngleAxis(gaze.x * gazes[i].share, transform.up) * Quaternion.AngleAxis(gaze.y * gazes[i].share, transform.right);
                bone.rotation = turn * bone.rotation;
            }
        }

        PlayerAgent Nearest()
        {
            PlayerAgent best = null;
            float limit = gazeRange * gazeRange;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent player = Game.players[i];
                if (player == null || !player.isAlive) continue;
                float distance = (player.transform.position - transform.position).sqrMagnitude;
                if (distance >= limit) continue;
                limit = distance;
                best = player;
            }
            return best;
        }

        void Spring(float dt)
        {
            float step = Mathf.Min(dt, 0.034f);
            Vector3 velocity = look.worldVelocity;
            Vector3 push = transform.InverseTransformDirection(lastVelocity - velocity);
            lastVelocity = velocity;
            float yaw = transform.eulerAngles.y;
            float turn = Mathf.DeltaAngle(lastYaw, yaw);
            lastYaw = yaw;
            springSpeed += Vector3.ClampMagnitude(push, 6f) * 2f;
            springSpeed.x -= Mathf.Clamp(turn, -25f, 25f) * 0.12f;
            springSpeed += (-springOffset * stiffness - springSpeed * damping) * step;
            springOffset = Vector3.ClampMagnitude(springOffset + springSpeed * step, 1f);
        }

        void FollowSlope(float dt)
        {
            if (slopeFollow <= 0f) return;
            slopeTimer -= dt;
            if (slopeTimer <= 0f && !falling)
            {
                slopeTimer = slopeInterval;
                slopeGoal = GroundNormal();
            }
            slope = Vector3.Slerp(slope, slopeGoal, 1f - Mathf.Exp(-8f * dt));
            Vector3 normal = transform.InverseTransformDirection(slope);
            look.poseTilt = Quaternion.FromToRotation(Vector3.up, Vector3.Slerp(Vector3.up, normal, falling ? 1f : slopeFollow));
        }

        Vector3 GroundNormal() => Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 1.4f, Layers.groundMask, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.6f ? hit.normal : Vector3.up;
    }
}
