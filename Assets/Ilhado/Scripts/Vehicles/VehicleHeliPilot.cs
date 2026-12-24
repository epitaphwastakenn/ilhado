using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleHeli
    {
        const float jumpConfirm = 2.6f;
        const float weakHealth = 0.35f;
        const float jumpHeight = 2.2f;
        const float strayShare = 0.2f;

        float jumpAsked = -10f;
        float swapAsked = -10f;
        bool warnedAlone;
        float shownHealth = 1f;
        bool warnedGlide;
        int shownMeters = -1;
        string altitudeText;

        protected override void Bang(Collision contact)
        {
            if (StrikeRotor(contact)) return;
            base.Bang(contact);
        }

        internal override void OnServerBoarded(PlayerAgent player, int seat)
        {
            if (seat == 0 && isRunnable && isRotorGone) TellDriver("Rotor quebrado. Use um kit de reparo no helicóptero.", UiTheme.bad);
            else if (seat == 0 && isRunnable && fuel.Value <= 0f) TellDriver("Tanque vazio. Abasteça o helicóptero com um galão de gasolina.", UiTheme.bad);
            else base.OnServerBoarded(player, seat);
        }

        public override string hudStatus => altitudeText;
        public override float displaySpeed => speed < 0.4f ? 0f : new Vector2(velocity.x, velocity.z).magnitude * 3.6f;

        public override string SeatHints(int seat)
        {
            if (armament == null || !armament.Mans(seat)) return base.SeatHints(seat);
            string arms = Tag(GameInput.FireLabel()) + " atirar   " + ReloadHint(seat);
            string swap = canSwitchSeats ? Key(GameButton.Rotate) + " trocar de lugar   " : string.Empty;
            return seat == 0 ? arms + swap + FlightHints() : base.SeatHints(seat);
        }

        public override string ControlHints(bool pilot) => pilot ? FlightHints() : base.ControlHints(false);

        string FlightHints()
        {
            return Tag(GameInput.RiseLabel()) + " subir   " + Tag(GameInput.CrouchLabel()) + " descer   " + Tag(GameInput.MoveKeys()) + " voar   " + Tag(GameInput.LookKeys()) + " virar   " + Tag(GameInput.BoostKey()) + " acelerar   " + Tag(GameInput.AimLabel()) + " olhar em volta   " + Key(GameButton.Perspective) + " câmera   " + Key(GameButton.Interact) + " sair" + LampHint() + LockKeyHint();
        }

        void Readout()
        {
            if (!drivenHere && (Game.localPlayer == null || Game.localPlayer.seat == null || Game.localPlayer.seat.vehicle != this)) return;
            if (isRotorGone)
            {
                shownMeters = -1;
                altitudeText = "Rotor quebrado";
                return;
            }
            int meters = isLandedShown ? 0 : Mathf.RoundToInt(altitude);
            if (meters == shownMeters && altitudeText != null) return;
            shownMeters = meters;
            altitudeText = meters <= 0 ? "No chão" : "Altura " + meters + " m";
        }

        public override string GetPrompt(PlayerAgent viewer)
        {
            string prompt = base.GetPrompt(viewer);
            return prompt != null ? prompt.Replace("Dirigir", "Pilotar") : null;
        }

        public override bool ConfirmExit()
        {
            if (isLow) return true;
            if (Time.time - jumpAsked < jumpConfirm) return true;
            jumpAsked = Time.time;
            Say(GameInput.FillKeys(drivenHere ? "Sem piloto o helicóptero cai! Aperte {Interact} de novo para pular" : "Você está no ar! Aperte {Interact} de novo para pular"), UiTheme.accent);
            Sfx.Play(SfxId.UiError, 0.6f);
            return false;
        }

        bool isLow => isLandedShown && altitude < 1.5f || altitude < 1.2f;

        protected override bool lacksPilot => isRunnable && !isRotorGone && !isTowed && !isLandedShown && !isDriven;

        public override bool canSwitchSeats => base.canSwitchSeats || seats.Length > 1 && lacksPilot;

        public override bool ConfirmSwitch(int seat)
        {
            if (seat != 0 || isLow || Time.time - swapAsked < jumpConfirm) return true;
            swapAsked = Time.time;
            Say(GameInput.FillKeys("Sem piloto o helicóptero cai! Aperte {Rotate} de novo para trocar de lugar"), UiTheme.accent);
            Sfx.Play(SfxId.UiError, 0.6f);
            return false;
        }

        public override void ApplyDamage(DamageInfo info)
        {
            if (!info.fromPlayer && !hasPassengers && info.source != DamageSource.Laser) info.amount *= strayShare;
            base.ApplyDamage(info);
        }

        public override bool FindExit(int index, out Vector3 point)
        {
            if (isLandedShown || altitude < jumpHeight || index < 0 || index >= seats.Length || seats[index].anchor == null) return base.FindExit(index, out point);
            Vector3 from = transform.InverseTransformPoint(seats[index].anchor.position);
            Quaternion level = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            float side = from.x < 0f ? -1f : 1f;
            for (int i = 0; i < 2; i++)
            {
                point = transform.position + level * new Vector3((i == 0 ? side : -side) * (shape.extents.x + 0.75f), 0.35f, from.z);
                if (!Physics.CheckCapsule(point + Vector3.up * exitRadius, point + Vector3.up * (exitHeight - exitRadius), exitRadius, Layers.groundMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return base.FindExit(index, out point);
        }

        static void Say(string text, Color color)
        {
            if (Game.ui != null && Game.ui.hud != null) Game.ui.hud.Notify(text, color);
        }

        void Alerts()
        {
            Readout();
            bool alone = lacksPilot && altitude > 3f && Game.localPlayer != null && Game.localPlayer.seat != null && Game.localPlayer.seat.vehicle == this;
            if (alone && !warnedAlone) Warn(GameInput.FillKeys("Sem piloto! Aperte {Rotate} para assumir o comando"), UiTheme.bad);
            warnedAlone = alone;
            if (!drivenHere)
            {
                shownHealth = 1f;
                warnedGlide = false;
                return;
            }
            float hull = health01;
            if (hull <= weakHealth && shownHealth > weakHealth && hull > 0f) Warn("Helicóptero muito danificado", UiTheme.bad);
            shownHealth = hull;
            bool gliding = isGliding && !isRotorGone && altitude > 3f;
            if (gliding && !warnedGlide) Warn("Motor parado: ele plana sozinho, escolha onde descer", UiTheme.bad);
            warnedGlide = gliding || warnedGlide && !isLandedShown;
        }

        static void Warn(string text, Color color)
        {
            Say(text, color);
            Sfx.Play(SfxId.Notify, 0.8f, 0.8f);
        }
    }
}
