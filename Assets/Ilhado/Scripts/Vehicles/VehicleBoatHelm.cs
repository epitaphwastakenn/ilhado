using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleBoat
    {
        public const float strokeSeconds = 1.45f;
        const float pullFrom = 0.08f;
        const float pullTo = 0.5f;
        const float beatRoom = 0.17f;
        const float ironsAngle = 146f;

        float stroke;
        float rhythm;
        bool rowHeld;
        bool beatTaken;
        float sailSet;
        float sailShown;
        float sailPull;
        bool holdPressed;
        bool netPressed;

        public float strokePhase => stroke;
        public float rhythm01 => rhythm;
        public float sailAmount => sailShown;

        void ReadHelm()
        {
            bool live = isDriven && isRunnable;
            Vector2 move = live ? input.move : Vector2.zero;
            steer = Mathf.MoveTowards(steer, Mathf.Clamp(move.x, -1f, 1f), dt * (spec.kind == BoatBook.trawler ? 1.5f : spec.kind == BoatBook.sail ? 2.2f : 4.5f));
            bool free = !hold.Value.isFixed;
            float wanted = isRow ? move.y : canRun && free ? move.y : 0f;
            if (!free) wanted = 0f;
            throttle = Mathf.MoveTowards(throttle, wanted, dt * (spec.kind == BoatBook.trawler ? 0.8f : spec.kind == BoatBook.ski ? 6f : 2.6f));
            if (isSail) sailSet = live && free ? Mathf.Clamp01(sailSet + move.y * dt * (aground && move.y < 0f ? 2.5f : 0.55f)) : Mathf.MoveTowards(sailSet, 0f, dt * 0.5f);
            if (isRow) Row(free ? move.y : 0f, dt);
        }

        void Row(float pull, float step)
        {
            bool rowing = Mathf.Abs(pull) > 0.1f || Mathf.Abs(steer) > 0.2f && isDriven;
            bool pressed = Mathf.Abs(pull) > 0.4f;
            if (!rowing)
            {
                stroke = Mathf.MoveTowards(stroke, stroke > 0.5f ? 1f : 0f, step / strokeSeconds);
                if (stroke >= 1f) stroke = 0f;
                rhythm = Mathf.MoveTowards(rhythm, 0f, step * 0.35f);
                rowHeld = false;
                beatTaken = false;
                return;
            }
            float off = Mathf.Min(stroke, 1f - stroke);
            if (pressed && !rowHeld && !beatTaken)
            {
                rhythm = Mathf.Clamp01(off < beatRoom ? rhythm + 0.28f : rhythm - 0.16f);
                beatTaken = true;
            }
            rowHeld = pressed;
            float before = stroke;
            stroke += step / strokeSeconds * (input.boost ? 1.18f : 1f);
            if (before < 0.5f && stroke >= 0.5f)
            {
                if (!beatTaken) rhythm = Mathf.Clamp01(rhythm - 0.12f);
                beatTaken = false;
            }
            if (stroke >= 1f) stroke -= 1f;
        }

        void Sail(Quaternion turn, Vector3 linear)
        {
            Vector3 ahead = Vector3.ProjectOnPlane(turn * Vector3.forward, Vector3.up).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, ahead);
            float along = Vector3.Dot(linear, ahead);
            float side = Vector3.Dot(linear, right);
            float ratio = Mathf.Clamp01(Mathf.Abs(along) / spec.top);
            bool braking = isDriven && input.brake;
            float change = 0f;
            if (isSail) change = Wind(ahead, right, along);
            else if (isRow) change = Stroke(along);
            else if (throttle > 0.02f)
            {
                float hump = spec.plane > 0f ? 1f - 0.35f * Mathf.Clamp01(1f - Mathf.Abs(ratio - 0.3f) / 0.16f) : 1f;
                change = along < 0f ? spec.accel : along > spec.top ? -2f : spec.accel * throttle * hump * (1f - ratio * ratio * ratio) * (braking ? 0.35f : 1f);
            }
            else if (throttle < -0.02f) change = along > 0.3f ? spec.accel * 0.8f * throttle : spec.accel * 0.55f * throttle * (1f - Mathf.Clamp01(-along / spec.reverse));
            float idle = Mathf.Clamp01(1f - Mathf.Abs(throttle) * 1.4f);
            if (isSail) idle = Mathf.Clamp01(1f - sailSet * 1.2f);
            change -= along * spec.glide * idle * (isRow ? 0.6f : 1f);
            if (braking && spec.kind != BoatBook.ski) change -= Mathf.Clamp(along * 1.4f, -spec.accel * 0.8f, spec.accel * 0.8f);
            float keel = spec.grip * (braking && spec.kind == BoatBook.ski ? 0.3f : 1f) * Mathf.Lerp(0.55f, 1f, touch);
            float fix = Mathf.Clamp(-side * 3.2f, -keel, keel);
            float force = Mathf.Min(1f, touch * 1.35f);
            Vector3 current = SeaMap.CurrentAt(body.position);
            body.AddForce((ahead * change + right * fix + current * 0.55f) * force, ForceMode.Acceleration);
            Turn(turn, ahead, along, ratio, keel, braking, force);
        }

        void Turn(Quaternion turn, Vector3 ahead, float along, float ratio, float keel, bool braking, float force)
        {
            float flow = Mathf.Clamp01(Mathf.Abs(along) / (spec.top * 0.28f));
            float wash = hasMotor ? Mathf.Abs(throttle) * 0.55f : isRow ? 0.75f : 0.5f;
            float rate = steer * spec.turn * Mathf.Max(flow, wash);
            if (along < -0.5f && hasMotor) rate = -rate;
            float most = keel * 1.25f / Mathf.Max(1f, Mathf.Abs(along));
            float least = isSail ? 0.42f : 0.22f;
            if (!braking) rate = Mathf.Clamp(rate, -Mathf.Max(most, least), Mathf.Max(most, least));
            float around = body.angularVelocity.y;
            float answer = spec.kind == BoatBook.trawler ? 1.3f : spec.kind == BoatBook.sail ? 1.7f : spec.kind == BoatBook.ski ? 5.5f : 3.4f;
            body.AddTorque(Vector3.up * ((rate - around) * (1f - Mathf.Exp(-answer * dt)) * force), ForceMode.VelocityChange);
            if (spec.bank > 0f) body.AddTorque(ahead * (-steer * spec.bank * ratio * force), ForceMode.Acceleration);
            if (spec.plane <= 0f || !hasMotor) return;
            float bowUp = Mathf.Clamp01(throttle) * Mathf.Clamp01(1f - Mathf.Abs(ratio - 0.32f) / 0.34f);
            body.AddTorque(turn * Vector3.right * (-(bowUp * 2.6f + Mathf.Clamp01(throttle) * 0.5f) * force), ForceMode.Acceleration);
        }

        float Stroke(float along)
        {
            bool pulling = stroke > pullFrom && stroke < pullTo;
            if (!pulling || Mathf.Abs(throttle) < 0.05f) return 0f;
            float curve = Mathf.Sin((stroke - pullFrom) / (pullTo - pullFrom) * Mathf.PI);
            float most = throttle > 0f ? 4.3f * (1f + rhythm * 0.45f) * (input.boost ? 1.15f : 1f) : spec.reverse;
            float room = Mathf.Clamp01(1f - Mathf.Abs(along) / most);
            return throttle * curve * 5.4f * (0.35f + 0.65f * room) * (along * throttle > most ? 0f : 1f);
        }

        float Wind(Vector3 ahead, Vector3 right, float along)
        {
            Vector3 wind = SeaWind.Now();
            float force = wind.magnitude;
            Vector3 way = force > 0.01f ? wind / force : ahead;
            float angle = Vector3.Angle(ahead, way);
            float target = spec.top * PolarAt(angle) * sailSet * Mathf.Lerp(0.5f, 1.08f, Mathf.Clamp01(force / 10f));
            sailPull = PolarAt(angle) * sailSet;
            if (isDriven && input.move.y > 0.1f) target = Mathf.Max(target, 1.3f);
            if (isDriven && input.move.y < -0.1f && sailSet < 0.05f) target = -spec.reverse;
            float across = Vector3.Dot(way, right);
            body.AddTorque(ahead * (-across * sailSet * Mathf.Clamp01(force / 12f) * 1.15f * Mathf.Min(1f, touch)), ForceMode.Acceleration);
            return Mathf.Clamp((target - along) * 0.75f, sailSet > 0.05f ? -0.35f : -0.8f, spec.accel);
        }

        public static float PolarAt(float angle)
        {
            if (angle >= ironsAngle) return 0f;
            if (angle < 75f) return Mathf.Lerp(0.74f, 1f, angle / 75f);
            if (angle < 105f) return 1f;
            return Mathf.Lerp(1f, 0.42f, (angle - 105f) / (ironsAngle - 105f));
        }

        string SailStatus()
        {
            if (sailShown < 0.05f) return "Vela recolhida";
            Vector3 wind = SeaWind.Now();
            float angle = Vector3.Angle(Vector3.ProjectOnPlane(transform.forward, Vector3.up), wind);
            return angle >= ironsAngle ? "Contra o vento: vire" : angle < 75f ? "Vento em popa" : angle < 105f ? "Vento de lado: no máximo!" : "Contravento";
        }

        protected override void TickCrew(float step)
        {
            if (simulates) RideAlong();
            TellRide();
            if (!drivenHere || !isRunnable) return;
            bool tie = GameInput.crouchHeld;
            if (tie && !holdPressed) AskHold();
            holdPressed = tie;
            bool net = GameInput.aimHeld;
            if (net && !netPressed && hasNet) NetRpc(!netDown.Value);
            netPressed = net;
            if (hold.Value.mode == BoatHold.resting && (Mathf.Abs(input.move.y) > 0.2f || isRow && Mathf.Abs(input.move.x) > 0.3f)) AskRelease();
            if (isRow && input.boost && Mathf.Abs(throttle) > 0.1f && driver.vitals != null) driver.vitals.OwnerDrainStamina(4f * step);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Everyone, Delivery = RpcDelivery.Unreliable)]
        void SlamRpc(byte pace) => ShowSlam(pace / 20f);
    }
}
