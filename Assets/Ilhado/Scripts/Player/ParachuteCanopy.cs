using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class ParachuteCanopy : MonoBehaviour, IDamageable
    {
        enum Phase : byte
        {
            Idle,
            Open,
            Folding
        }

        public MeshFilter cloth;
        public MeshRenderer clothRenderer;
        public Transform slider;
        public Transform drogue;
        public Transform toggleLeft;
        public Transform toggleRight;
        public Transform cordLeft;
        public Transform cordRight;
        public Collider[] targets = new Collider[0];

        const float reach = 5.7f;
        const float shoulderHeight = 1.4f;
        const float foldTime = 1.5f;
        const float insideLean = 0.32f;

        static readonly Vector3 ringLeft = new Vector3(-0.4f, 0.6f, -0.1f);
        static readonly Vector3 ringRight = new Vector3(0.4f, 0.6f, -0.1f);

        PlayerMotor motor;
        Phase phase;
        Mesh mesh;
        Vector3[] rest;
        Vector3[] shape;
        Vector4[] polar;
        float[] tail;
        float age;
        float folded;
        float open;
        float openSpeed;
        float width;
        float stretch;
        float brakeLeft;
        float brakeRight;
        float ruffle;
        float torn;
        float pitch;
        float pitchSpeed;
        float roll;
        float rollSpeed;
        float yaw;
        float lastYaw;
        float turning;
        float lastForward;
        float clock;
        bool creased;
        bool tearHeard;
        SoundLoop wind;
        Vector3 foldFrom;
        Quaternion foldTurn = Quaternion.identity;

        public bool isShown => phase != Phase.Idle;
        public bool isAlive => phase == Phase.Open && motor != null && motor.isGliding;
        public float brakeLeft01 => brakeLeft;
        public float brakeRight01 => brakeRight;
        public float openness => Mathf.Clamp01(open);
        public float sway => pitch;
        public float bank => roll;
        public Vector3 gripLeft => Hand(-1f, brakeLeft);
        public Vector3 gripRight => Hand(1f, brakeRight);

        static Vector3 Grip(float side, float brake) => new Vector3(side * 0.41f, Mathf.Lerp(0.27f, -0.24f, brake), Mathf.Lerp(0.17f, 0.22f, brake));

        PlayerCameraRig InsideView()
        {
            PlayerCameraRig rig = motor != null && motor.IsOwner ? motor.view : null;
            return rig == null || !rig.isActive || rig.isThirdPerson || rig.worldCamera == null || rig.viewModelCamera == null ? null : rig;
        }

        Vector3 Hand(float side, float brake)
        {
            PlayerCameraRig rig = InsideView();
            if (rig == null) return transform.TransformPoint(Grip(side, brake));
            Vector3 local = ViewModel.GlideHand(side, brake);
            float spread = Mathf.Tan(rig.worldCamera.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Tan(rig.viewModelCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            return rig.worldCamera.transform.TransformPoint(new Vector3(local.x * spread, local.y * spread, local.z));
        }

        void Prepare()
        {
            if (mesh != null || cloth == null || cloth.sharedMesh == null || !cloth.sharedMesh.isReadable) return;
            mesh = Instantiate(cloth.sharedMesh);
            mesh.MarkDynamic();
            rest = mesh.vertices;
            shape = new Vector3[rest.Length];
            polar = new Vector4[rest.Length];
            tail = new float[rest.Length];
            for (int i = 0; i < rest.Length; i++)
            {
                Vector3 point = rest[i];
                float distance = Mathf.Sqrt(point.x * point.x + point.y * point.y);
                polar[i] = new Vector4(Mathf.Atan2(point.x, point.y), distance, point.z, Smooth(Mathf.InverseLerp(0.76f, 2.8f, distance)));
                float back = Mathf.InverseLerp(-0.25f, -1.35f, point.z);
                tail[i] = back * back * Mathf.InverseLerp(reach * 0.55f, reach * 0.97f, distance);
            }
            mesh.bounds = new Bounds(new Vector3(0f, 3f, 0f), new Vector3(12f, 12f, 9f));
            cloth.sharedMesh = mesh;
        }

        void OnDestroy()
        {
            if (mesh != null) Destroy(mesh);
            if (motor != null) motor.canopyStruck -= OnStruck;
        }

        public void Begin(PlayerMotor owner)
        {
            Prepare();
            if (motor != owner)
            {
                if (motor != null) motor.canopyStruck -= OnStruck;
                motor = owner;
                motor.canopyStruck += OnStruck;
            }
            gameObject.SetActive(true);
            phase = Phase.Open;
            age = 0f;
            open = 0f;
            openSpeed = 0f;
            width = 0f;
            stretch = 0f;
            brakeLeft = 0f;
            brakeRight = 0f;
            ruffle = 1f;
            torn = 0f;
            tearHeard = false;
            pitch = -42f;
            pitchSpeed = 0f;
            roll = 0f;
            rollSpeed = 0f;
            yaw = owner.canopyHeading;
            lastYaw = yaw;
            turning = 0f;
            lastForward = Forward();
            foreach (Collider target in targets) target.enabled = false;
            if (Application.isBatchMode && !CombatLibrary.canRender) return;
            Sfx.PlayAt(SfxId.ParachuteOpen, transform.position + Vector3.up * 3f, 1f, Random.Range(0.96f, 1.04f));
            if (wind == null) wind = SoundLoop.Attach(transform, SfxId.ParachuteWind, 45f, 0.5f);
        }

        void OnStruck()
        {
            ruffle = Mathf.Min(1f, ruffle + 0.35f);
        }

        float Forward()
        {
            Vector3 velocity = motor.velocity;
            return Vector3.Dot(velocity, Quaternion.Euler(0f, yaw, 0f) * Vector3.forward);
        }

        public void Follow(float dt)
        {
            if (phase == Phase.Idle || motor == null) return;
            clock += dt;
            if (phase == Phase.Folding)
            {
                Fold(dt);
                return;
            }
            if (!motor.isGliding)
            {
                phase = Phase.Folding;
                folded = 0f;
                foldFrom = transform.position;
                foldTurn = transform.rotation;
                foreach (Collider target in targets) target.enabled = false;
                if (wind != null) wind.Stop();
                Sfx.PlayAt(SfxId.ParachuteFold, transform.position, 0.85f, Random.Range(0.96f, 1.04f));
                return;
            }
            age += dt;
            float heading = motor.canopyHeading;
            yaw = Mathf.LerpAngle(yaw, heading, 1f - Mathf.Exp(-14f * dt));
            float rate = dt > 0f ? Mathf.DeltaAngle(lastYaw, yaw) / dt : 0f;
            lastYaw = yaw;
            turning = Mathf.Lerp(turning, Mathf.Clamp(rate / 78f, -1.3f, 1.3f), 1f - Mathf.Exp(-6f * dt));
            float forward = Forward();
            float surge = dt > 0f ? Mathf.Clamp((forward - lastForward) / dt, -14f, 14f) : 0f;
            lastForward = forward;
            bool ripped = motor.isCanopyTorn;
            torn = Mathf.MoveTowards(torn, ripped ? 1f : 0f, dt * 3f);
            if (ripped && !tearHeard)
            {
                tearHeard = true;
                Sfx.PlayAt(SfxId.ParachuteTear, transform.position + transform.up * 4f, 1f);
            }
            Inflate(dt);
            float brake = Mathf.Clamp01(Mathf.InverseLerp(9.5f, 4.2f, forward) * openness);
            if (motor.IsOwner) brake = motor.canopyBrake;
            brakeLeft = Mathf.MoveTowards(brakeLeft, Mathf.Clamp01(brake * 0.9f + Mathf.Max(0f, -turning) * 0.6f), dt * 3.5f);
            brakeRight = Mathf.MoveTowards(brakeRight, Mathf.Clamp01(brake * 0.9f + Mathf.Max(0f, turning) * 0.6f), dt * 3.5f);
            float wishPitch = Mathf.Clamp(Mathf.InverseLerp(11f, 17f, forward) * 16f + surge * 1.6f, -24f, 24f) + torn * 14f;
            float wishRoll = -turning * 30f + torn * Mathf.Sin(clock * 5f) * 16f;
            Swing(ref pitch, ref pitchSpeed, wishPitch, 26f, 5.2f, dt);
            Swing(ref roll, ref rollSpeed, wishRoll, 30f, 7f, dt);
            Vector3 anchor = motor.transform.position + Vector3.up * shoulderHeight + Quaternion.Euler(0f, yaw, 0f) * Vector3.back * 0.05f;
            float lean = InsideView() != null ? insideLean : 1f;
            transform.SetPositionAndRotation(anchor, Quaternion.Euler(pitch * lean, yaw, roll * lean));
            bool solid = openness > 0.6f;
            if (targets.Length > 0 && targets[0].enabled != solid)
            {
                foreach (Collider target in targets) target.enabled = solid;
            }
            ruffle = Mathf.MoveTowards(ruffle, 0f, dt * 0.9f);
            if (wind != null) wind.Set(openness > 0.2f, Mathf.Lerp(0.3f, 0.75f, Mathf.InverseLerp(3f, 18f, motor.velocity.magnitude)) + torn * 0.4f, Mathf.Lerp(0.85f, 1.2f, Mathf.InverseLerp(3f, 18f, motor.velocity.magnitude)));
            Shape();
            Parts();
        }

        void Inflate(float dt)
        {
            stretch = Mathf.MoveTowards(stretch, 1f, dt / 0.2f);
            if (age < 0.12f) return;
            float step = Mathf.Min(dt, 0.03f);
            openSpeed += ((1f - open) * 130f - openSpeed * 13f) * step;
            open = Mathf.Max(0f, open + openSpeed * step);
            width = Mathf.Lerp(width, 1f, 1f - Mathf.Exp(-5f * dt));
        }

        static void Swing(ref float value, ref float speed, float target, float stiffness, float damping, float dt)
        {
            float step = Mathf.Min(dt, 0.04f);
            speed += ((target - value) * stiffness - speed * damping) * step;
            value += speed * step;
        }

        void Fold(float dt)
        {
            folded += dt / foldTime;
            if (folded >= 1f)
            {
                phase = Phase.Idle;
                gameObject.SetActive(false);
                return;
            }
            float drop = Smooth(Mathf.Clamp01(folded / 0.55f));
            float pull = Smooth(Mathf.Clamp01((folded - 0.5f) / 0.5f));
            Vector3 pack = motor.transform.position + Vector3.up * (motor.isGrounded ? 1.15f : 1.35f) - motor.transform.forward * 0.25f;
            Vector3 lying = foldFrom + Vector3.down * 1.05f * drop;
            Quaternion down = Quaternion.Euler(0f, foldTurn.eulerAngles.y, 0f) * Quaternion.Euler(-84f, 0f, 0f);
            Vector3 place = motor.isGrounded ? Vector3.Lerp(lying, pack, pull) : pack;
            transform.SetPositionAndRotation(place, Quaternion.Slerp(foldTurn, down, drop));
            transform.localScale = Vector3.one * Mathf.Max(0.01f, 1f - pull * 0.97f);
            open = Mathf.Lerp(openness, 0.16f, 1f - Mathf.Exp(-4.5f * dt));
            width = Mathf.Lerp(width, 0.22f + 0.5f * (1f - drop), 1f - Mathf.Exp(-5f * dt));
            ruffle = Mathf.Max(ruffle, 0.55f * (1f - pull));
            Shape();
            Parts();
        }

        void OnDisable()
        {
            transform.localScale = Vector3.one;
        }

        void Shape()
        {
            if (mesh == null || !CombatLibrary.canRender || clothRenderer != null && !clothRenderer.isVisible && age > 1f) return;
            float span = Mathf.LerpUnclamped(0.05f, 1f, open);
            float chord = Mathf.Lerp(0.3f, 1f, width);
            float length = Mathf.Lerp(0.2f, 1f, stretch);
            float shake = 0.016f + ruffle * 0.16f + torn * 0.2f;
            float beat = clock * (9f + ruffle * 9f);
            float left = brakeLeft * 0.62f;
            float right = brakeRight * 0.62f;
            float lines = torn;
            for (int i = 0; i < rest.Length; i++)
            {
                Vector4 p = polar[i];
                float w = p.w;
                float side = Mathf.Clamp01(p.x * 0.75f + 0.5f);
                float angle = p.x * (1f + (span - 1f) * w);
                float along = p.z * (1f + (chord - 1f) * w);
                float pull = tail[i] * (left + (right - left) * side);
                float distance = p.y * (1f + (length - 1f) * w) - pull;
                if (w > 0.02f) distance += Mathf.Sin(beat + p.x * 11f + p.z * 2.6f) * shake * w * (0.35f + tail[i]);
                if (lines > 0f)
                {
                    float gap = Mathf.Clamp01(1f - Mathf.Abs(p.x - 0.32f) * 3.4f);
                    distance -= gap * lines * w * (1.5f + 0.35f * Mathf.Sin(beat * 0.7f + p.z * 3f));
                    angle -= gap * lines * w * 0.12f;
                }
                shape[i] = new Vector3(Mathf.Sin(angle) * distance, Mathf.Cos(angle) * distance, along - pull * 0.35f);
            }
            mesh.SetVertices(shape);
            bool crease = openness < 0.97f || ruffle > 0.3f || torn > 0f || brakeLeft + brakeRight > 0.15f || width < 0.97f;
            if (crease || creased) mesh.RecalculateNormals();
            creased = crease;
        }

        void Parts()
        {
            float height = Mathf.Lerp(reach * 0.86f * stretch, 1.02f, Smooth(Mathf.Clamp01(open * 1.05f)));
            slider.localPosition = new Vector3(0f, Mathf.Max(0.7f, height), 0f);
            slider.localScale = Vector3.one * Mathf.Lerp(0.55f, 1.15f, Mathf.InverseLerp(0.8f, 3f, height));
            float lead = Mathf.Lerp(0.4f, 1f, stretch);
            drogue.localPosition = new Vector3(Mathf.Sin(clock * 3.1f) * 0.08f, (reach + 0.4f) * lead - torn, -0.55f * openness);
            drogue.localRotation = Quaternion.Euler(-52f * openness + Mathf.Sin(clock * 4.3f) * 7f, 0f, Mathf.Sin(clock * 3.1f) * 9f);
            bool shown = phase == Phase.Open && openness > 0.4f;
            Toggle(toggleLeft, cordLeft, ringLeft, gripLeft, shown);
            Toggle(toggleRight, cordRight, ringRight, gripRight, shown);
        }

        void Toggle(Transform toggle, Transform cord, Vector3 ring, Vector3 grip, bool shown)
        {
            if (toggle.gameObject.activeSelf != shown)
            {
                toggle.gameObject.SetActive(shown);
                cord.gameObject.SetActive(shown);
            }
            if (!shown) return;
            Vector3 top = transform.TransformPoint(ring);
            Vector3 way = top - grip;
            float far = way.magnitude;
            if (far < 0.01f) return;
            Quaternion turn = Quaternion.FromToRotation(Vector3.up, way / far) * Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            toggle.SetPositionAndRotation(grip, turn);
            cord.SetPositionAndRotation(grip + way / far * 0.07f, turn);
            cord.localScale = new Vector3(1f, Mathf.Max(0.01f, far - 0.07f), 1f);
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (motor != null && info.source != DamageSource.Poison) motor.ServerHitCanopy(info.amount);
        }

        static float Smooth(float t) => t * t * (3f - 2f * t);
    }
}
