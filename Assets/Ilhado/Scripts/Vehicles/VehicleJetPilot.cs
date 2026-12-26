using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleJet
    {
        const float ejectConfirm = 2.6f;
        const float weakHealth = 0.35f;
        const float strayShare = 0.2f;
        const float leadChase = 115f;
        const float leadCabin = 78f;

        float ejectAsked = -10f;
        float shownHealth = 1f;
        float dangerTold = -10f;
        float lostTold = -10f;
        int shownMeters = -1;
        bool shownSafe = true;
        string altitudeText;
        Vector3 homePosition;
        Quaternion homeRotation = Quaternion.identity;
        bool homeKnown;

        public override float displaySpeed => pace < 0.4f && speed < 0.4f ? 0f : speed * 7.2f;

        public override string hudStatus => altitudeText;

        void Readout()
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.seat == null || local.seat.vehicle != this) return;
            int meters = isLandedShown ? 0 : Mathf.Max(1, Mathf.RoundToInt(altitude));
            bool safe = GameSettings.safeFlight;
            if (meters == shownMeters && safe == shownSafe && altitudeText != null) return;
            shownMeters = meters;
            shownSafe = safe;
            altitudeText = meters <= 0 ? "No chão" : "Altura " + meters + (safe ? " m" : " m, voo livre");
        }

        internal override void OnServerBoarded(PlayerAgent player, int seat)
        {
            if (seat == 0 && isRunnable && fuel.Value <= 0f) TellDriver("Tanque vazio. Abasteça o avião com um galão de gasolina.", UiTheme.bad);
            else base.OnServerBoarded(player, seat);
        }

        public override string GetPrompt(PlayerAgent viewer)
        {
            string prompt = base.GetPrompt(viewer);
            return prompt != null ? prompt.Replace("Dirigir", "Pilotar") : null;
        }

        public override float SightLift(int seat) => seat > 0 ? 0.62f : 0f;

        public override string ControlHints(bool pilot)
        {
            if (!pilot) return Key(GameButton.Interact) + " sair   " + Key(GameButton.Perspective) + " câmera";
            return Tag(GameInput.LookKeys()) + " direção   " + Tag(GameInput.ThrottleKeys()) + " motor/freio   " + Tag(GameInput.BoostKey()) + " turbo   " + Tag(GameInput.AimLabel()) + " olhar em volta   " + (!isLandedShown ? Key(GameButton.Rotate) + " pilotagem segura   " : canSwitchSeats ? Key(GameButton.Rotate) + " trocar de lugar   " : string.Empty) + Key(GameButton.Perspective) + " câmera   " + Key(GameButton.Interact) + " sair" + LampHint() + LockKeyHint();
        }

        public override string SeatHints(int seat)
        {
            if (armament == null || !armament.Mans(seat)) return ControlHints(seat == 0);
            string arms = Tag(GameInput.FireLabel()) + " atirar   " + ReloadHint(seat);
            return seat == 0 ? arms + ControlHints(true) : arms + Tag(GameInput.LookKeys()) + " mirar   " + Key(GameButton.Perspective) + " câmera   " + Key(GameButton.Interact) + " sair";
        }

        public override bool canSwitchSeats => isLandedShown && base.canSwitchSeats;

        public override bool ConfirmExit()
        {
            if (isLandedShown && speed < 9f) return true;
            if (Time.time - ejectAsked < ejectConfirm) return true;
            ejectAsked = Time.time;
            Say(GameInput.FillKeys(isLandedShown ? "Freie antes. Aperte {Interact} de novo para pular" : "Aperte {Interact} de novo para ejetar"), UiTheme.accent);
            Sfx.Play(SfxId.UiError, 0.6f);
            return false;
        }

        public override bool Ejects(int seat) => IsSpawned && !isLandedShown && altitude > 1.6f;

        public override bool FindExit(int index, out Vector3 point)
        {
            if (!Ejects(index) || index < 0 || index >= seats.Length || seats[index].anchor == null) return base.FindExit(index, out point);
            point = seats[index].anchor.position + transform.up * 2.3f - transform.forward * (0.6f + index * 0.4f);
            return true;
        }

        public override void ApplyDamage(DamageInfo info)
        {
            if (!info.fromPlayer && !hasPassengers && info.source != DamageSource.Laser) info.amount *= strayShare;
            base.ApplyDamage(info);
        }

        static void Say(string text, Color color)
        {
            if (Game.ui != null && Game.ui.hud != null) Game.ui.hud.Notify(text, color);
        }

        void Alerts()
        {
            Readout();
            if (!drivenHere)
            {
                shownHealth = 1f;
                return;
            }
            float hull = health01;
            if (hull <= weakHealth && shownHealth > weakHealth && hull > 0f)
            {
                Say("Avião muito danificado", UiTheme.bad);
                Sfx.Play(SfxId.Notify, 0.8f, 0.8f);
            }
            shownHealth = hull;
            if (danger > 0.45f && !isGuided && Time.time - dangerTold > 0.42f)
            {
                dangerTold = Time.time;
                Sfx.Play(SfxId.C4Beep, 0.5f, 1.15f);
            }
            if (!isLost || Time.time - lostTold < 7f) return;
            lostTold = Time.time;
            Say("Fim do mapa: voltando para a terra", UiTheme.accent);
        }

        void SwitchSafety()
        {
            if (isLandedShown || !GameInput.rotatePressed) return;
            bool safe = !GameSettings.safeFlight;
            GameSettings.safeFlight = safe;
            Sfx.Play(SfxId.UiMove, 0.7f, safe ? 1.3f : 0.8f);
            Say(safe ? "Pilotagem segura ligada" : "Pilotagem segura desligada: o avião não desvia mais de nada", safe ? UiTheme.good : UiTheme.bad);
        }

        void KeepHome()
        {
            if (homeKnown && (!isLandedShown || speed > 1.5f || isTowed)) return;
            homeKnown = true;
            homePosition = transform.position;
            homeRotation = transform.rotation;
        }

        public override Vector3 SavePosition() => isTowed ? base.SavePosition() : homeKnown && !isLandedShown ? homePosition : transform.position;

        public override Quaternion SaveRotation() => isTowed ? base.SaveRotation() : homeKnown && !isLandedShown ? homeRotation : transform.rotation;

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Owner, Delivery = RpcDelivery.Unreliable)]
        void TouchRpc(Vector3 point, float force)
        {
            Sfx.PlayAt(SfxId.TireSkid, point, 0.55f + force * 0.4f, Random.Range(1.15f, 1.3f));
            Rattle(0.14f + force * 0.3f);
            if (touchDust != null && CombatLibrary.canRender) touchDust.Play(true);
        }

        public override void SteerView(
            PlayerSeat seat,
            bool chase,
            float turn,
            float idleTime,
            float step,
            ref float yaw,
            ref float pitch
        )
        {
            if (!seat.isDriver)
            {
                if (armament != null && armament.TurretOf(seat.index) != null) return;
                yaw += turn;
                return;
            }
            if (isLanded)
            {
                steerFree = false;
                base.SteerView(seat, chase, turn, idleTime, step, ref yaw, ref pitch);
                return;
            }
            if (GameInput.aimHeld)
            {
                steerFree = true;
                yaw += turn;
                return;
            }
            if (steerFree)
            {
                float ease = 1f - Mathf.Exp(-9f * step);
                yaw = Mathf.LerpAngle(yaw + turn, heading, ease);
                pitch = Mathf.Lerp(pitch, -climb, ease);
                if (Mathf.Abs(Mathf.DeltaAngle(yaw, heading)) < 2.5f && Mathf.Abs(pitch + climb) < 3f) steerFree = false;
                return;
            }
            float follow = 1f - Mathf.Exp(-4.5f * step);
            if (Mathf.Abs(input.move.x) > 0.08f) yaw = Mathf.LerpAngle(yaw, heading + input.move.x * 14f, follow);
            else if (isLost) yaw = Mathf.LerpAngle(yaw, heading, follow);
            if (isLeaving && idleTime > 0.2f) pitch = Mathf.MoveTowards(pitch, -climb, 40f * step);
            else if (Mathf.Abs(input.lift) > 0.05f) pitch = Mathf.Lerp(pitch, -climb - input.lift * 6f, follow);
            else if (danger > 0.35f && GameSettings.safeFlight) pitch = Mathf.MoveTowards(pitch, Mathf.Min(pitch, -climb), 34f * step);
            float lead = Mathf.DeltaAngle(heading, yaw);
            float most = chase ? leadChase : leadCabin;
            if (Mathf.Abs(lead) > most) yaw = heading + Mathf.Sign(lead) * most;
            bool safe = GameSettings.safeFlight;
            pitch = Mathf.Clamp(pitch, safe ? -climbLimit - 8f : -freeAngle, safe ? diveLimit + 8f : freeAngle);
        }

        public override bool CockpitView(Quaternion view, ref Quaternion rotation)
        {
            Vector3 forward = view * Vector3.forward;
            Vector3 up = Vector3.Slerp(Vector3.up, transform.up, isLandedShown ? 0.6f : 0.86f);
            if (Mathf.Abs(Vector3.Dot(forward, up)) > 0.98f) return false;
            rotation = Quaternion.LookRotation(forward, up);
            return true;
        }
    }
}
