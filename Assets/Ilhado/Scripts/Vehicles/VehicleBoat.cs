using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class VehicleBoat : Vehicle
    {
        public const float farAway = 190f;

        static readonly List<VehicleBoat> fleet = new List<VehicleBoat>();
        public static IReadOnlyList<VehicleBoat> boats => fleet;

        public Transform bow;
        public Transform stern;
        public Transform[] cleats = new Transform[0];

        public NetworkVariable<bool> motorFitted = new NetworkVariable<bool>(false);
        public NetworkVariable<byte> cargoLoad = new NetworkVariable<byte>(0);

        public BoatSpec spec { get; private set; }
        public bool isSail => spec != null && spec.kind == BoatBook.sail;
        public bool isRow => spec != null && spec.kind == BoatBook.row && !motorFitted.Value;
        public bool hasMotor => spec != null && !isSail && !isRow;
        public bool isAground => motion.Value.Has(VehicleMotion.flagStall);
        public bool isAfloat => simulates && !isParked ? touch > 0.05f : WaterDepthHere() > 0.1f;
        public Vector3 Bow => bow != null ? bow.position : transform.TransformPoint(new Vector3(0f, 0.3f, spec != null ? spec.length * 0.5f : 2f));

        float throttle;
        float steer;
        float farCheck;
        float cargoCheck;
        bool spilled;
        float launchedAt;

        public float steerShown { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetFleet()
        {
            fleet.Clear();
        }

        public override bool canRun => isRunnable && hasMotor && fuel.Value > 0f;
        public override bool holdsCrew => spec != null && spec.deck;
        public override bool canSwitchSeats => seats.Length > 1;
        protected override bool crewRotates => true;
        protected override bool burns => hasMotor;
        protected override bool sinks => isTipped;
        public override float displaySpeed => speed < 0.4f ? 0f : speed * 3.6f;
        public override float roomNeeded => shape.extents.z;
        public override string bodyTitle => "Casco";
        public override string fuelTitle => isSail ? "Vela" : isRow ? "Ritmo" : "Gasolina";
        public override float fuelShown => isSail ? sailShown : isRow ? rhythm : fuel01;
        public override float fuelAlarm => hasMotor ? 0.15f : -1f;
        public override bool isTipped => transform.up.y < 0.3f;
        public override bool canBoard => isRunnable && !isTipped && (speed < boardSpeed || holdsCrew);
        protected override bool isQuiet => !rides.riding && !isAfloat;
        protected override bool canRest => touch <= 0.05f && airTime < 0.1f || isTipped && speed < 0.05f;

        protected override void Awake()
        {
            base.Awake();
            spec = BoatBook.Of(kind);
            Vector3 size = new Vector3(spec.beam, spec.board + spec.draft, spec.length);
            float share = spec.mass / 12f;
            body.automaticInertiaTensor = false;
            body.inertiaTensor = new Vector3(share * (size.y * size.y + size.z * size.z), share * (size.x * size.x + size.z * size.z), share * (size.x * size.x + size.y * size.y) * 1.25f);
            body.inertiaTensorRotation = Quaternion.identity;
            body.angularDamping = 0.25f;
            body.maxDepenetrationVelocity = 3.5f;
            PrepareFloats();
            PrepareLook();
            RaiseGuards();
        }

        public override void OnNetworkSpawn()
        {
            if (!fleet.Contains(this)) fleet.Add(this);
            motorFitted.OnValueChanged += OnMotorChanged;
            hold.OnValueChanged += OnHoldChanged;
            FitTank();
            launchedAt = Time.time;
            base.OnNetworkSpawn();
            ShowMotor();
        }

        public override void OnNetworkDespawn()
        {
            fleet.Remove(this);
            motorFitted.OnValueChanged -= OnMotorChanged;
            hold.OnValueChanged -= OnHoldChanged;
            rides.Release(Game.localPlayer != null ? Game.localPlayer.motor : null);
            base.OnNetworkDespawn();
        }

        public override void OnDestroy()
        {
            fleet.Remove(this);
            base.OnDestroy();
        }

        void OnMotorChanged(bool previous, bool next)
        {
            FitTank();
            ShowMotor();
        }

        void FitTank() => tankLiters = hasMotor ? spec.tank : 0f;

        protected override float CrashWear(float jolt) => Time.time - launchedAt < 4f ? 0f : base.CrashWear(jolt);

        protected override void CheckGround(float step)
        {
        }

        protected override void ServerWork(float step)
        {
            base.ServerWork(step);
            WorkNet(step);
            if (isWreck && !spilled)
            {
                spilled = true;
                if (holdTrunk != null) holdTrunk.ServerSpill();
            }
            cargoCheck -= step;
            if (cargoCheck <= 0f)
            {
                cargoCheck = 1.5f;
                byte load = CargoShare();
                if (cargoLoad.Value != load) cargoLoad.Value = load;
            }
            farCheck -= step;
            if (farCheck > 0f || !simulates || isDriven || isWreck) return;
            farCheck = 1f;
            bool lonely = Lonely();
            if (lonely && !isParked && !hasPassengers)
            {
                body.linearVelocity = Vector3.zero;
                Park();
            }
            else if (!lonely && isParked && WaterDepthHere() > 0.02f) Wake();
        }

        bool Lonely()
        {
            Vector3 here = transform.position;
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && (Game.players[i].transform.position - here).sqrMagnitude < farAway * farAway) return false;
            return true;
        }

        byte CargoShare()
        {
            VehicleTrunk main = holdTrunk != null ? holdTrunk : trunk;
            if (main == null) return 0;
            InventoryModel.Grid grid = main.EnsureGrid();
            return (byte)Mathf.Clamp(Mathf.RoundToInt(grid.count * 300f / Mathf.Max(1, grid.capacity)), 0, 100);
        }

        protected override VehicleMotion BuildMotion()
        {
            VehicleMotion next = base.BuildMotion();
            next.steer = (sbyte)Mathf.RoundToInt(steer * 100f);
            next.power = (sbyte)Mathf.RoundToInt((isSail ? sailSet : throttle) * 100f);
            next.flags &= unchecked((byte)~VehicleMotion.flagBrake);
            if (isDriven && input.brake) next.flags |= VehicleMotion.flagBrake;
            if (hasMotor && throttle < -0.05f) next.flags |= VehicleMotion.flagReverse;
            if (touch <= 0.02f && !aground) next.flags |= VehicleMotion.flagAir;
            if (aground) next.flags |= VehicleMotion.flagStall;
            return next;
        }

        protected override void OnDriverChanged(PlayerAgent next)
        {
            base.OnDriverChanged(next);
            holdPressed = true;
            throttle = 0f;
            stroke = 0f;
        }

        internal override void OnServerBoarded(PlayerAgent player, int seat)
        {
            if (seat != 0 || !isRunnable) return;
            if (hasMotor && fuel.Value <= 0f) TellDriver("Tanque vazio. Use um galão de gasolina.", UiTheme.bad);
            else if (isBurning) TellDriver("O motor está pegando fogo!", UiTheme.bad);
        }

        public override string hudStatus
        {
            get
            {
                if (isBurning) return "Pegando fogo!";
                if (isAground) return "Encalhado";
                BoatHold held = hold.Value;
                if (held.mode == BoatHold.moored) return "Amarrado";
                if (held.mode == BoatHold.anchored) return "Ancorado";
                if (netDown.Value) return "Rede na água";
                if (hasMotor && fuel.Value <= 0f) return "Sem gasolina";
                if (health01 < smokeBelow && !hasMotor) return "Fazendo água";
                if (isSail) return SailStatus();
                if (isRow && rhythm > 0.6f) return "No ritmo!";
                return string.Empty;
            }
        }

        public override string ControlHints(bool pilot)
        {
            string leave = Key(GameButton.Interact) + (holdsCrew ? " levantar" : " sair");
            string view = Key(GameButton.Perspective) + " câmera";
            if (!pilot) return leave + "   " + view + "   dá para atirar e pescar daqui";
            string drive = isSail ? Tag(GameInput.ForwardKey()) + " abrir vela   " + Tag(GameInput.BackKey()) + " recolher   " + Tag(GameInput.TurnKeys()) + " leme" : isRow ? Tag(GameInput.ForwardKey()) + " remar (no ritmo rende mais)   " + Tag(GameInput.TurnKeys()) + " virar   " + Tag(GameInput.SprintLabel()) + " força" : Tag(GameInput.MoveKeys()) + " dirigir   " + Key(GameButton.Jump) + (spec.kind == BoatBook.ski ? " derrapar" : " frear");
            string tie = Tag(GameInput.CrouchLabel()) + (hold.Value.isFixed ? " soltar" : " âncora ou amarrar");
            string net = hasNet ? "   " + Tag(GameInput.AimLabel()) + (netDown.Value ? " puxar rede" : " lançar rede") : string.Empty;
            return drive + "   " + tie + net + "   " + leave + "   " + view + LampHint() + "   " + Tag(GameInput.FireLabel()) + " buzina" + LockKeyHint();
        }

        internal override void ServerCapture(VehicleSave save)
        {
            base.ServerCapture(save);
            save.boatMotor = motorFitted.Value;
            save.boatHold = hold.Value.mode;
            save.boatHoldPoint = hold.Value.point;
            save.boatSleeper = sleeper.Value.ToString();
            if (holdTrunk != null) save.boatStorage = holdTrunk.ServerCapture();
        }

        internal override void ServerRestore(VehicleSave save)
        {
            base.ServerRestore(save);
            if (!IsServer) return;
            motorFitted.Value = save.boatMotor;
            FitTank();
            if (hasMotor) fuel.Value = Mathf.Clamp(save.fuel, 0f, tankLiters);
            if (save.boatHold != 0) hold.Value = new BoatHold { mode = (byte)Mathf.Clamp(save.boatHold, 0, 3), point = save.boatHoldPoint };
            sleeper.Value = BuildingSystem.ToFixed32(save.boatSleeper ?? string.Empty);
            if (holdTrunk != null && save.boatStorage != null) holdTrunk.ServerRestore(save.boatStorage);
        }

        public void ServerFitMotor(float liters)
        {
            if (!IsServer) return;
            motorFitted.Value = true;
            FitTank();
            fuel.Value = Mathf.Clamp(liters, 0f, tankLiters);
        }

        public override Quaternion SaveRotation() => Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
    }
}
