using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class VehicleLauncher : VehicleCar
    {
        const float still = 0.45f;
        const float restAfterShot = 5f;
        const float legShare = 0.22f;
        const float skyGap = 0.4f;
        const float skyReach = 60f;
        const float missileWidth = 0.55f;

        public Transform legs;
        public float legDrop = 0.44f;
        public Transform cylinder;
        public Transform rod;
        public Transform rodEnd;
        public float raiseAngle = 78f;
        public float raiseSeconds = 6f;
        public float lowerSeconds = 4f;
        public float nearLimit = 80f;
        public float blastCircle = 13f;

        public NetworkVariable<Vector3> target = new NetworkVariable<Vector3>();
        public NetworkVariable<bool> aimed = new NetworkVariable<bool>();
        public NetworkVariable<bool> raised = new NetworkVariable<bool>();

        float lift;
        float askStow;
        float firedAt = -100f;
        bool aimWas;
        int shownPercent = -1;
        string percentText;
        Vector3 legRest;
        SoundLoop pump;
        float skyCheck;
        bool covered;
        bool arrived;
        static readonly RaycastHit[] roofs = new RaycastHit[12];

        public float lift01 => lift;
        public bool isErect => lift >= 0.999f;
        protected override bool isQuiet => !isRunnable || lift == (raised.Value ? 1f : 0f);
        public bool isAnchored => lift > 0.02f || IsSpawned && raised.Value;

        public override string hudStatus => !isAnchored ? base.hudStatus : raised.Value ? "Erguido" : "Baixando";

        protected override void Awake()
        {
            base.Awake();
            if (legs != null) legRest = legs.localPosition;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();
            lift = raised.Value ? 1f : 0f;
            arrived = true;
            Pose();
        }

        protected override void Simulate()
        {
            if (isAnchored && isDriven)
            {
                VehicleInput held = input;
                if (held.move.sqrMagnitude > 0.06f && raised.Value && Time.time > askStow)
                {
                    askStow = Time.time + 0.6f;
                    StowRpc();
                }
                held.move = Vector2.zero;
                held.brake = true;
                input = held;
            }
            base.Simulate();
        }

        protected override void Animate(float step)
        {
            base.Animate(step);
            if (arrived && armament != null && armament.turrets.Length > 0) armament.turrets[0].pitchNow = Swing();
            arrived = false;
            if (IsServer) Deploy();
            bool up = raised.Value && isRunnable;
            float before = lift;
            if (isRunnable) lift = Mathf.MoveTowards(lift, up ? 1f : 0f, step / Mathf.Max(0.1f, up ? raiseSeconds : lowerSeconds));
            Pose();
            if (!CombatLibrary.canRender) return;
            bool moving = !Mathf.Approximately(before, lift);
            if (pump == null && !moving) return;
            if (pump == null) pump = SoundLoop.Attach(rodEnd != null ? rodEnd : transform, SfxId.MissileRise, 70f);
            pump.Set(moving, 0.8f, up ? 1f : 0.88f);
        }

        void Pose()
        {
            if (legs != null) legs.localPosition = legRest + Vector3.down * (legDrop * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(lift / legShare)));
            if (cylinder == null || rod == null || rodEnd == null) return;
            Vector3 way = rodEnd.position - cylinder.position;
            float reach = way.magnitude;
            if (reach < 0.05f) return;
            Quaternion turn = Quaternion.LookRotation(way, transform.forward);
            cylinder.rotation = turn;
            rod.SetPositionAndRotation(cylinder.position, turn);
            rod.localScale = new Vector3(1f, 1f, reach);
        }

        float Swing() => raiseAngle * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(legShare, 1f, lift));

        public override bool FreeTurret(int turret) => false;

        public override void StowTurret(int turret, ref float yaw, ref float pitch) => pitch = Swing();

        void Deploy()
        {
            if (!isRunnable || armament == null) return;
            int loaded = armament.RoundsLeft(0);
            bool wants = isDriven && input.move.sqrMagnitude > 0.06f;
            if (!raised.Value && aimed.Value && loaded > 0 && speed < still && !isTipped && !isTowed && !wants && !UnderRoof()) raised.Value = true;
            if (!raised.Value || !isTowed && (loaded > 0 || Time.time - firedAt < restAfterShot)) return;
            raised.Value = false;
            aimed.Value = false;
        }

        bool UnderRoof()
        {
            if (Time.time < skyCheck) return covered;
            skyCheck = Time.time + skyGap;
            covered = false;
            Transform rack = armament != null && armament.turrets.Length > 0 ? armament.turrets[0].pivot : null;
            if (rack == null) return false;
            Vector3 way = transform.rotation * Quaternion.Euler(-raiseAngle, 0f, 0f) * Vector3.forward;
            Vector3 from = rack.position + way * 1.5f;
            int count = Physics.SphereCastNonAlloc(from, missileWidth, way, roofs, skyReach, Layers.groundMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count && !covered; i++) covered = !roofs[i].collider.transform.IsChildOf(transform);
            return covered;
        }

        [Rpc(SendTo.Server)]
        void StowRpc(RpcParams rpcParams = default)
        {
            if (driver == null || rpcParams.Receive.SenderClientId != driver.OwnerClientId || !raised.Value) return;
            raised.Value = false;
            aimed.Value = false;
            TellDriver("Baixando o míssil para poder andar.", UiTheme.accent);
        }

        public override string WeaponBlock(int station)
        {
            if (isTowed) return "Pendurado";
            if (!aimed.Value) return "Escolha o alvo";
            if (UnderRoof()) return "Tem algo em cima";
            if (isErect && raised.Value) return null;
            if (isTipped) return "Tombado";
            if (speed >= still) return "Pare o caminhão";
            int percent = Mathf.RoundToInt(lift * 100f);
            if (percent != shownPercent)
            {
                shownPercent = percent;
                percentText = "Erguendo " + percent + "%";
            }
            return percentText;
        }

        public override Vector3 AimedPoint(int station) => target.Value;

        public override bool InRange(int station, Vector3 point) => FlatDistance(point) >= nearLimit * 0.95f && FlatDistance(point) <= armament.stations[station].range;

        public float FlatDistance(Vector3 point)
        {
            Vector3 way = point - transform.position;
            way.y = 0f;
            return way.magnitude;
        }

        public override bool TakesTrigger(int station)
        {
            bool aim = GameInput.aimHeld;
            bool pressed = aim && !aimWas;
            aimWas = aim;
            if (!pressed && !(GameInput.firePressed && !aimed.Value)) return false;
            if (Game.ui != null && Game.ui.map != null) Game.ui.map.BeginTargeting(this);
            return true;
        }

        public string Refusal(Vector3 point)
        {
            if (FlatDistance(point) < nearLimit) return "Perto demais: o alvo tem que ficar a mais de " + Mathf.RoundToInt(nearLimit) + " m do caminhão";
            if (armament != null && FlatDistance(point) > armament.stations[0].range) return "Longe demais para o míssil";
            return StrikePlan.Blocked(point, blastCircle, "Perto demais do comerciante: ninguém atira ali");
        }

        [Rpc(SendTo.Server)]
        public void TargetRpc(Vector3 point, RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || player.seat == null || player.seat.vehicle != this || armament == null || !armament.Mans(player.seat.index) || !IsFinite(point) || !isRunnable) return;
            string refusal = Refusal(point);
            if (refusal != null)
            {
                Tell(player, refusal, UiTheme.bad);
                return;
            }
            target.Value = StrikePlan.Ground(point.x, point.z, point.y + 60f);
            aimed.Value = true;
            if (armament.RoundsLeft(0) <= 0) Tell(player, "Alvo marcado, mas falta carregar um Míssil Tático.", UiTheme.accent);
            else if (speed >= still) Tell(player, "Alvo marcado. Pare o caminhão para erguer o míssil.", UiTheme.accent);
        }

        public override void OnServerFired(int station) => firedAt = Time.time;

        public override void OnShown(int station, Vector3 muzzle, Vector3 direction)
        {
            Sfx.PlayAt(SfxId.MissileLaunch, muzzle, 1f, Random.Range(0.97f, 1.03f));
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null) return;
            float distance = Vector3.Distance(local.transform.position, muzzle);
            if (distance < 70f) local.cameraRig.AddShake(0.8f * (1f - distance / 70f));
        }

        public override string SeatHints(int seat)
        {
            if (armament == null || !armament.Mans(seat)) return base.SeatHints(seat);
            return Tag(GameInput.AimLabel()) + " escolher alvo   " + Tag(GameInput.FireLabel()) + " lançar   " + Key(GameButton.Reload) + " carregar   " + (seat == 0 ? DriveHints() : string.Empty) + Key(GameButton.Rotate) + " trocar de lugar   " + Key(GameButton.Interact) + " sair   " + Key(GameButton.Perspective) + " câmera" + (seat == 0 ? LampHint() : string.Empty);
        }
    }
}
