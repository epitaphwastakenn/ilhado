using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public partial class ViewModel
    {
        sealed class JointedHand
        {
            public Transform forearm;
            public SkinnedMeshRenderer sleeve;
            public SkinnedMeshRenderer palm;
            public Quaternion bend = Quaternion.identity;
        }

        const float swayKept = 0.12f;
        const float fistsLinger = 1.15f;
        const float closedHand = 0.004f;

        readonly MeleePoser meleePoser = new MeleePoser();
        readonly MeleeFists fistPoser = new MeleeFists();
        readonly JointedHand[] hands = new JointedHand[2];
        readonly MeleeGrip[] grips = new MeleeGrip[2];
        bool fistsUp;
        bool rightJointed;
        bool leftJointed;
        float handleSize = 0.018f;

        internal MeleeMoves.Frame meleeFrame { get; private set; }

        public Transform rightForearm => hands[1]?.forearm;
        public Transform leftForearm => hands[0]?.forearm;
        public bool rightHandShown => hands[1] != null && hands[1].palm.enabled || rightArmRenderer != null && rightArmRenderer.enabled;
        public bool leftHandShown => hands[0] != null && hands[0].palm.enabled || leftArmRenderer != null && leftArmRenderer.enabled;

        void EnterMelee()
        {
            meleePoser.Forget();
            fistPoser.Forget();
            shieldPoser.Forget();
            grips[0].Forget();
            grips[1].Forget();
            fistsUp = false;
            handleSize = mode == HoldMode.Melee ? MeleeTools.Handle(weapon.heldItem.id) : closedHand;
        }

        void PoseMelee(Vector3 sway, Vector3 swayTurn, float dt)
        {
            float low = motor == null ? 0f : motor.isSwimming ? 1f : motor.proneBlend;
            MeleeMoves.Frame frame = weapon.act.art != null ? meleePoser.Step(weapon.act, false, Smooth(sprintWeight), low, dt) : meleePoser.Step(weapon.toolHeld ?? MeleeTools.Of(weapon.heldItem.id), weapon.swing, false, Smooth(sprintWeight), low, dt);
            meleeFrame = frame;
            leftVisible = Place(frame, sway, swayTurn, kickPosition, kickRotation);
            if (weapon.act.art != null && weapon.act.art.shield) leftVisible = PlaceShield(sway, swayTurn, low, dt);
        }

        public bool Place(MeleeMoves.Frame frame, Vector3 sway = default, Vector3 swayTurn = default, Vector3 kick = default, Vector3 kickTurn = default)
        {
            Transform root = transform;
            float loose = Mathf.Lerp(1f, swayKept, frame.weight);
            root.localPosition = frame.grip + sway * loose + kick;
            root.localRotation = Quaternion.Euler(swayTurn * loose + kickTurn) * frame.rotation;
            weaponPivot.localRotation = Quaternion.Euler(90f, 0f, 0f);
            weaponPivot.localPosition = Vector3.forward * frame.slide;
            Grip(rightArm, 1, Vector3.zero, frame.rightElbow);
            if (!frame.both) return false;
            Grip(leftArm, -1, Vector3.forward * frame.support, frame.leftElbow);
            return true;
        }

        void Grip(Transform arm, int side, Vector3 local, Vector3 shift)
        {
            Vector3 hand = transform.localPosition + transform.localRotation * local;
            ref MeleeGrip grip = ref grips[side > 0 ? 1 : 0];
            grip.Solve(hand, transform.localRotation, MeleeGrip.Elbow(hand, side, shift), side, Time.deltaTime);
            arm.localPosition = local;
            arm.localRotation = Quaternion.Inverse(transform.localRotation) * grip.palm;
            Bend(side, grip.forearm);
        }

        void Bend(int side, Quaternion forearm)
        {
            JointedHand hand = hands[side > 0 ? 1 : 0];
            if (hand != null) hand.bend = forearm;
        }

        void PoseFists(float dt)
        {
            float idle = weapon.knuckled ? 0f : weapon.sincePunch;
            fistsUp = idle < fistsLinger + 0.35f && !swimmingNow;
            if (!fistsUp)
            {
                fistPoser.Forget();
                return;
            }
            fistPoser.Step(weapon.swing, punchSide, idle < fistsLinger, dt);
            float loose = 1f - fistPoser.strain;
            Vector3 sway = transform.localPosition * loose + kickPosition;
            PlaceFist(rightArm, 1, fistPoser.right, sway);
            PlaceFist(leftArm, -1, fistPoser.left, sway);
        }

        void PoseLeftFist(float dt)
        {
            fistPoser.Step(weapon.swing, 0, true, dt);
            PlaceFist(leftArm, -1, fistPoser.left, kickPosition);
        }

        void PlaceFist(Transform arm, int side, MeleeFists.Hand hand, Vector3 sway)
        {
            Quaternion inverse = Quaternion.Inverse(transform.localRotation);
            hand.Solve(side, out Quaternion palm, out Quaternion forearm);
            arm.localPosition = inverse * (hand.position + sway - transform.localPosition);
            arm.localRotation = inverse * palm;
            Bend(side, forearm);
        }

        void SettleHands()
        {
            if (swimArms)
            {
                Bend(-1, Quaternion.identity);
                if (mode == HoldMode.Fists) Bend(1, Quaternion.identity);
            }
            if (!glideArms) return;
            Bend(-1, Quaternion.identity);
            Bend(1, Quaternion.identity);
        }

        void ShowHands(bool right, bool left)
        {
            bool fighting = mode == HoldMode.Melee || mode == HoldMode.Fists || fineHands;
            PlayerAgent player = weapon.owner;
            CharacterModel model = player != null ? player.model : null;
            bool ready = (right || left) && model != null && model.viewMaterial != null && model.ViewSleeve(1) != null;
            rightJointed = ready && right && fighting;
            leftJointed = ready && left && (fighting || mode == HoldMode.Item && punchingLeft);
            ShowHand(1, rightArm, rightArmRenderer, rightJointed, model);
            ShowHand(0, leftArm, leftArmRenderer, leftJointed, model);
        }

        void ShowHand(int index, Transform arm, MeshRenderer rigid, bool shown, CharacterModel model)
        {
            JointedHand hand = hands[index];
            bool spread = false;
            if (shown)
            {
                if (hand == null) hands[index] = hand = Joint(arm, rigid);
                int side = index == 1 ? 1 : -1;
                Mesh open = fineHands ? model.ViewPalm(side, side > 0 ? rightShape : leftShape) : null;
                spread = open != null;
                Wear(hand.sleeve, model.ViewSleeve(side), model.viewMaterial);
                Wear(hand.palm, spread ? open : MeleeHand.Mesh(HandleOf(side), side, mirrored), model.viewMaterial);
                hand.forearm.localRotation = hand.bend;
            }
            if (hand == null) return;
            if (hand.sleeve.enabled != (shown && !spread)) hand.sleeve.enabled = shown && !spread;
            if (hand.palm.enabled != shown) hand.palm.enabled = shown;
        }

        static void Wear(SkinnedMeshRenderer skin, Mesh mesh, Material material)
        {
            if (skin.sharedMesh != mesh) skin.sharedMesh = mesh;
            if (skin.sharedMaterial != material) skin.sharedMaterial = material;
        }

        static JointedHand Joint(Transform arm, MeshRenderer rigid)
        {
            var hand = new JointedHand { forearm = new GameObject("Antebraco") { layer = arm.gameObject.layer }.transform };
            hand.forearm.SetParent(arm, false);
            Vector3 wrist = CharacterLook.viewWrist;
            if (arm.name.StartsWith("Left")) wrist.x = -wrist.x;
            hand.forearm.localPosition = wrist;
            var bones = new[] { arm, hand.forearm };
            hand.sleeve = Skin("Manga", arm, bones, rigid);
            hand.palm = Skin("Punho", arm, bones, rigid);
            return hand;
        }

        static SkinnedMeshRenderer Skin(string name, Transform arm, Transform[] bones, MeshRenderer rigid)
        {
            var holder = new GameObject(name) { layer = arm.gameObject.layer };
            holder.transform.SetParent(arm, false);
            var skin = holder.AddComponent<SkinnedMeshRenderer>();
            skin.bones = bones;
            skin.rootBone = arm;
            skin.updateWhenOffscreen = false;
            skin.localBounds = new Bounds(new Vector3(0f, -0.1f, -0.2f), Vector3.one * 1.1f);
            skin.shadowCastingMode = ShadowCastingMode.Off;
            skin.receiveShadows = rigid.receiveShadows;
            skin.lightProbeUsage = rigid.lightProbeUsage;
            skin.reflectionProbeUsage = rigid.reflectionProbeUsage;
            skin.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            skin.renderingLayerMask = rigid.renderingLayerMask;
            return skin;
        }
    }
}
