using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public abstract partial class Vehicle
    {
        const float recentreDelay = 1.3f;
        const float rightingHeight = 0.9f;

        float nextRight;

        public void ToggleLights()
        {
            if (!IsSpawned) return;
            Sfx.Play(SfxId.UiMove, 0.6f, lights.Value ? 0.9f : 1.3f);
            ToggleLightsRpc();
        }

        [Rpc(SendTo.Server)]
        void ToggleLightsRpc(RpcParams rpcParams = default)
        {
            PlayerAgent sender = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (sender == null || driver != sender) return;
            lights.Value = !lights.Value;
        }

        internal virtual void OnServerBoarded(PlayerAgent player, int seat)
        {
            if (seat != 0 || !isRunnable) return;
            if (fuel.Value <= 0f) TellDriver("Tanque vazio. Use um galão de gasolina ou tente a sorte em outro carro.", UiTheme.bad);
            else if (isBurning) TellDriver("O motor está pegando fogo!", UiTheme.bad);
        }

        public virtual string ControlHints(bool pilot)
        {
            string leave = Key(GameButton.Interact) + " sair";
            string view = Key(GameButton.Perspective) + " câmera";
            if (!pilot) return leave + "   " + view + "   dá para atirar daqui";
            return DriveHints() + leave + "   " + view + LampHint() + "   " + Tag(GameInput.FireLabel()) + " buzina" + LockKeyHint();
        }

        protected static string DriveHints() => Tag(GameInput.MoveKeys()) + " dirigir   " + Key(GameButton.Jump) + " freio de mão   ";

        protected string LampHint() => headlights.Length > 0 || lampsOn != null ? "   " + Key(GameButton.Flashlight) + " faróis" : string.Empty;

        protected string ReloadHint(int seat) => Key(GameButton.Reload) + (armament.CountStations(seat) > 1 ? " trocar arma   " : " carregar   ");

        protected static string Tag(string label) => "<b>" + UiKit.Colored("[" + label + "]", UiTheme.accent) + "</b>";

        public virtual bool ConfirmExit() => true;

        public virtual bool isAircraft => false;

        public virtual bool Ejects(int seat) => false;

        public virtual bool CockpitView(Quaternion view, ref Quaternion rotation) => false;

        static bool Armed(PlayerSeat seat)
        {
            PlayerAgent local = Game.localPlayer;
            return local != null && local.seat == seat && local.weapon != null && local.weapon.isGunHeld;
        }

        protected static string Key(GameButton button) => "<b>" + UiKit.Colored("[" + GameInput.KeyLabel(button) + "]", UiTheme.accent) + "</b>";

        internal void ServerTakeBack(VehiclePose pose)
        {
            if (!IsServer || !IsSpawned || isTowed) return;
            if (!IsOwner) NetworkObject.RemoveOwnership();
            ServerResume(pose);
            if (lights.Value && !hasPassengers) lights.Value = false;
        }

        [Rpc(SendTo.Server)]
        void RequestRightRpc(RpcParams rpcParams = default)
        {
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive || !isTipped || Time.time < nextRight || !InReach(player, boardRange)) return;
            nextRight = Time.time + 1f;
            RightSelf();
        }

        protected void RightSelf()
        {
            if (!simulates) return;
            Vector3 heading = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
            if (heading.sqrMagnitude < 0.01f) heading = Vector3.ProjectOnPlane(transform.up, Vector3.up);
            Quaternion upright = Quaternion.LookRotation(heading.sqrMagnitude > 0.0001f ? heading.normalized : Vector3.forward, Vector3.up);
            Wake();
            Vector3 position = body.position + Vector3.up * rightingHeight;
            body.position = position;
            body.rotation = upright;
            transform.SetPositionAndRotation(position, upright);
            body.linearVelocity = Vector3.down * 0.5f;
            body.angularVelocity = Vector3.zero;
            if (sync != null && sync.CanCommitToTransform) sync.Teleport(position, upright, transform.localScale);
        }

        public virtual void SteerView(
            PlayerSeat seat,
            bool chase,
            float turn,
            float idleTime,
            float step,
            ref float yaw,
            ref float pitch
        )
        {
            bool pilot = seat.isDriver;
            if (!pilot && GunnerOf(seat.index)) return;
            if (!chase)
            {
                yaw += turn;
                if (!pilot || idleTime < 2.5f || speed < 3f) return;
                float ease = Mathf.Clamp01((idleTime - 2.5f) / 0.8f);
                yaw = Mathf.LerpAngle(yaw, transform.eulerAngles.y, 1f - Mathf.Exp(-3f * ease * step));
                pitch = Mathf.Lerp(pitch, 4f, 1f - Mathf.Exp(-2f * ease * step));
                return;
            }
            float patience = pilot ? recentreDelay : recentreDelay * 2.4f;
            if (idleTime < patience || !pilot && seat.canShoot && Armed(seat)) return;
            float settle = Mathf.Clamp01((idleTime - patience) / 0.7f);
            float pace = Mathf.Clamp01((Mathf.Abs(forwardSpeed) - 0.6f) / 6f);
            if (pace <= 0f) return;
            float target = transform.eulerAngles.y;
            if (forwardSpeed > 4f)
            {
                Vector3 course = velocity;
                float drift = Mathf.DeltaAngle(target, Mathf.Atan2(course.x, course.z) * Mathf.Rad2Deg);
                target += Mathf.Clamp(drift, -28f, 28f) * 0.45f;
            }
            yaw += turn * 0.35f * settle * pace;
            yaw = Mathf.LerpAngle(yaw, target, 1f - Mathf.Exp(-Mathf.Lerp(1.6f, 4.2f, pace) * settle * step));
            float slope = -Mathf.Asin(Mathf.Clamp(transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            pitch = Mathf.Lerp(pitch, chasePitch + Mathf.Clamp(slope, -20f, 20f) * 0.55f, 1f - Mathf.Exp(-2.2f * settle * pace * step));
        }
    }
}
