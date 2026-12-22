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

        public float rotorWear = 32f;

        float jumpAsked = -10f;
        float nextStrike;
        float shownHealth = 1f;
        bool warnedGlide;
        int shownMeters = -1;
        string altitudeText;

        protected override void Bang(Collision contact)
        {
            base.Bang(contact);
            if (!simulates || rotorShield == null || rotor < 0.3f || Time.time < nextStrike) return;
            for (int i = 0; i < contact.contactCount; i++)
            {
                ContactPoint touch = contact.GetContact(i);
                if (touch.thisCollider != rotorShield) continue;
                nextStrike = Time.time + 0.9f;
                padScare = !isDriven;
                Vector3 away = Vector3.ProjectOnPlane(touch.normal, Vector3.up).normalized;
                body.AddForce(away * 3f + Vector3.up * 1.6f, ForceMode.VelocityChange);
                body.AddTorque(Vector3.up * Random.Range(-0.8f, 0.8f) + Vector3.Cross(Vector3.up, away) * 0.7f, ForceMode.VelocityChange);
                RotorStrikeRpc(touch.point, touch.normal);
                return;
            }
        }

        [Rpc(SendTo.Server)]
        void RotorStrikeRpc(Vector3 point, Vector3 normal, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || !isRunnable || !IsFinite(point) || !IsFinite(normal)) return;
            if ((point - transform.position).sqrMagnitude > 81f) return;
            RotorStrikeFxRpc(point, normal);
            ServerWear(rotorWear);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void RotorStrikeFxRpc(Vector3 point, Vector3 normal)
        {
            Sfx.PlayAt(SfxId.CarCrash, point, 0.75f, Random.Range(1.2f, 1.35f));
            Rattle(0.55f);
            if (!CombatLibrary.canRender) return;
            for (int i = 0; i < 3; i++) ShotFx.Impact(ShotSurface.Metal, point + Random.insideUnitSphere * 0.25f, normal, 70f, null, false);
        }

        internal override void OnServerBoarded(PlayerAgent player, int seat)
        {
            if (seat == 0 && isRunnable && fuel.Value <= 0f) TellDriver("Tanque vazio. Abasteça o helicóptero com um galão de gasolina.", UiTheme.bad);
            else base.OnServerBoarded(player, seat);
        }

        public override string hudStatus => altitudeText;
        public override float displaySpeed => speed < 0.4f ? 0f : new Vector2(velocity.x, velocity.z).magnitude * 3.6f;

        public override string ControlHints(bool pilot)
        {
            if (!pilot) return base.ControlHints(false);
            string Tag(string label) => "<b>" + UiKit.Colored("[" + label + "]", UiTheme.accent) + "</b>";
            return Tag(GameInput.RiseLabel()) + " subir   " + Tag(GameInput.CrouchLabel()) + " descer   " + Tag(GameInput.MoveKeys()) + " voar   " + Tag(GameInput.LookKeys()) + " virar   " + Tag(GameInput.BoostKey()) + " acelerar   " + Key(GameButton.Perspective) + " câmera   " + Key(GameButton.Interact) + " sair";
        }

        void Readout()
        {
            if (!drivenHere && (Game.localPlayer == null || Game.localPlayer.seat == null || Game.localPlayer.seat.vehicle != this)) return;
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
            if (isLandedShown && altitude < 1.5f || altitude < 1.2f) return true;
            if (Time.time - jumpAsked < jumpConfirm) return true;
            jumpAsked = Time.time;
            Say(GameInput.FillKeys("Você está no ar! Aperte {Interact} de novo para pular"), UiTheme.accent);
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
            if (!drivenHere)
            {
                shownHealth = 1f;
                warnedGlide = false;
                return;
            }
            float hull = health01;
            if (hull <= weakHealth && shownHealth > weakHealth && hull > 0f) Warn("Helicóptero muito danificado", UiTheme.bad);
            shownHealth = hull;
            bool gliding = isGliding && altitude > 3f;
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
