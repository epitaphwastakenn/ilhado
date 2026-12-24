using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class VehicleHarvester : VehicleFarm
    {
        public const float lethalWhirl = 0.35f;
        const float spinUpSeconds = 1.5f;
        const float spinDownSeconds = 2.4f;
        const float reelTurns = 1.5f;
        const float augerTurns = 2.6f;
        const float chopperTurns = 4.2f;
        const float screenTurns = 0.8f;
        const float knifeReach = 0.055f;
        const float knifeBeats = 6.5f;
        const float raisedAngle = 11f;
        const float highestAngle = 19f;
        const float lowestAngle = -7f;
        const float clearance = 0.03f;

        public Transform head;
        public Transform reel;
        public Transform auger;
        public Transform knife;
        public Transform chopper;
        public Transform screen;
        public GameObject alarmOn;
        public Bounds bodyShape = new Bounds(new Vector3(0f, 1.75f, -0.2f), new Vector3(2.8f, 3.2f, 6.2f));
        public Bounds headShape = new Bounds(new Vector3(0f, 0.8f, 3.9f), new Vector3(4.8f, 1.5f, 2f));
        public Vector3 bladeCenter = new Vector3(0f, -0.62f, 2.52f);
        public Vector3 bladeHalf = new Vector3(2.32f, 0.78f, 0.95f);

        readonly HashSet<ulong> warned = new HashSet<ulong>();
        bool reaping;
        bool aimWas;
        float lift;
        float tilt;
        float reelAngle;
        float augerAngle;
        float chopperAngle;
        float screenAngle;
        float knifeClock;
        Vector3 knifeRest;

        public float whirl { get; private set; }
        public bool bladesOn => isRunnable && engineOn && motion.Value.Has(VehicleMotion.flagTool);
        public bool isLethal => isRunnable && whirl > lethalWhirl;
        public Vector3 bladeMiddle => head != null ? head.TransformPoint(bladeCenter) : transform.TransformPoint(headShape.center);

        protected override bool alerting => bladesOn;
        protected override bool isQuiet => whirl <= 0f && !bladesOn;
        protected override Bounds runShape => !isLethal && forwardSpeed > 0f ? headShape : bodyShape;

        protected override void Awake()
        {
            base.Awake();
            if (knife != null) knifeRest = knife.localPosition;
            lift = raisedAngle;
        }

        public override string hudStatus
        {
            get
            {
                string state = base.hudStatus;
                if (!string.IsNullOrEmpty(state)) return state;
                return bladesOn ? "Lâminas ligadas" : "Lâminas paradas";
            }
        }

        public override string ControlHints(bool pilot)
        {
            string hints = base.ControlHints(pilot);
            if (!pilot) return hints;
            return Tag(GameInput.AimLabel()) + " lâminas   " + hints;
        }

        internal override void OnServerBoarded(PlayerAgent player, int seat)
        {
            base.OnServerBoarded(player, seat);
            if (seat != 0 || !canRun || !warned.Add(player.OwnerClientId)) return;
            TellDriver(DamageSystem.pvpEnabled ? "Cuidado: as lâminas matam quem encostar, até do seu grupo." : "As lâminas matam qualquer criatura que encostar.", UiTheme.accent);
        }

        protected override void OnDriverChanged(PlayerAgent next)
        {
            base.OnDriverChanged(next);
            reaping = next != null;
            aimWas = true;
        }

        protected override VehicleMotion BuildMotion()
        {
            VehicleMotion next = base.BuildMotion();
            if (reaping && isDriven && canRun) next.flags |= VehicleMotion.flagTool;
            return next;
        }

        void TickSwitch()
        {
            if (!drivenHere) return;
            bool aim = GameInput.aimHeld;
            if (aim && !aimWas)
            {
                reaping = !reaping;
                Sfx.Play(SfxId.UiMove, 0.7f, reaping ? 1.3f : 0.85f);
            }
            aimWas = aim;
        }

        protected override void ServerWork(float step)
        {
            base.ServerWork(step);
            if (isLethal) Reap();
        }

        protected override void Animate(float step)
        {
            base.Animate(step);
            TickSwitch();
            bool on = bladesOn;
            whirl = Mathf.MoveTowards(whirl, on ? 1f : 0f, step / (on ? spinUpSeconds : spinDownSeconds));
            bool near = Near(150f);
            if (near || IsServer && whirl > 0f) Follow(step, on);
            UpdateBlades(step, on, near);
            Reveal(alarmOn, on && near && Mathf.Repeat(Time.time * 3f, 1f) < 0.5f);
        }

        void Follow(float step, bool on)
        {
            if (head == null) return;
            float rise = 0f;
            float slope = 0f;
            TerrainGenerator terrain = Game.terrain;
            if (terrain != null && terrain.isGenerated)
            {
                float left = Bump(terrain, -headShape.extents.x * 0.85f);
                float middle = Bump(terrain, 0f);
                float right = Bump(terrain, headShape.extents.x * 0.85f);
                rise = Mathf.Max(middle, Mathf.Max((left + right) * 0.5f, Mathf.Max(left, right) - 0.25f));
                slope = (right - left) / (headShape.extents.x * 1.7f);
            }
            float reach = headShape.max.z - head.localPosition.z - 0.4f;
            float wanted = Mathf.Atan2(rise + clearance, reach) * Mathf.Rad2Deg;
            if (!on) wanted = Mathf.Max(wanted, raisedAngle);
            float blend = 1f - Mathf.Exp(-(on ? 9f : 4f) * step);
            lift = Mathf.Lerp(lift, Mathf.Clamp(wanted, lowestAngle, highestAngle), blend);
            tilt = Mathf.Lerp(tilt, on ? Mathf.Clamp(Mathf.Atan(slope) * Mathf.Rad2Deg, -6f, 6f) : 0f, blend);
            head.localRotation = Quaternion.Euler(-lift, 0f, tilt);
        }

        float Bump(TerrainGenerator terrain, float x)
        {
            float best = -1f;
            for (int i = 0; i < 2; i++)
            {
                Vector3 spot = transform.TransformPoint(new Vector3(x, 0f, headShape.max.z - 0.35f - i * 1.1f));
                float ground = terrain.GetHeight(spot.x, spot.z);
                if (Mathf.Abs(ground - spot.y) > 2.2f) return 0f;
                spot.y = ground;
                best = Mathf.Max(best, transform.InverseTransformPoint(spot).y);
            }
            return best;
        }
    }
}
