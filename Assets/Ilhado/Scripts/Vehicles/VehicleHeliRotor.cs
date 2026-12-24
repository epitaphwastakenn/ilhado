using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleHeli
    {
        const float strikeRotor = 0.3f;
        const float fallShare = 0.3f;
        const float wetCrash = 1.4f;
        const float looseLift = 0.1f;
        const float spunLift = 0.5f;
        const float flareHeight = 3.5f;
        const float flareSink = 2.2f;
        const float flareLift = 1.25f;

        static readonly float[] stubs = { 0.3f, 0.62f, 0.18f, 0.42f };

        public NetworkVariable<bool> rotorBroken = new NetworkVariable<bool>(false);
        public RotorShard shard;
        public float rotorWear = 0.14f;
        public float spinOut = 4.6f;

        bool rotorLost;
        bool rotorShown;
        bool wasWet;
        float spinSide = 1f;

        public bool isRotorGone => rotorLost || IsSpawned && rotorBroken.Value;
        public bool isFalling => isRotorGone && !isLandedShown;

        protected override bool trailsSmoke => isFalling;

        void SpawnRotor()
        {
            rotorBroken.OnValueChanged += OnRotorChanged;
            rotorLost = rotorBroken.Value;
            ShowRotor();
        }

        void DespawnRotor() => rotorBroken.OnValueChanged -= OnRotorChanged;

        protected override void OnOwnershipChanged(ulong previous, ulong current)
        {
            base.OnOwnershipChanged(previous, current);
            rotorLost = rotorBroken.Value;
            ShowRotor();
        }

        void OnRotorChanged(bool previous, bool current)
        {
            rotorLost = current;
            ShowRotor();
        }

        void ShowRotor()
        {
            bool gone = isRotorGone;
            if (rotorShield != null) rotorShield.enabled = !gone && !isWreck;
            if (gone == rotorShown) return;
            rotorShown = gone;
            for (int i = 0; i < blades.Length; i++) blades[i].localScale = new Vector3(1f, 1f, gone ? stubs[i % stubs.Length] : 1f);
        }

        bool StrikeRotor(Collision contact)
        {
            if (!simulates || rotorShield == null || rotor < strikeRotor || isRotorGone || body.isKinematic) return false;
            for (int i = 0; i < contact.contactCount; i++)
            {
                ContactPoint touch = contact.GetContact(i);
                if (touch.thisCollider != rotorShield) continue;
                Debug.Log($"[Rotor] quebrou em {contact.collider.name} a {carriedSpeed:0.0} m/s");
                LoseRotor(touch.point, touch.normal);
                return true;
            }
            return false;
        }

        void LoseRotor(Vector3 point, Vector3 normal)
        {
            rotorLost = true;
            RestoreMomentum(0.92f);
            Vector3 arm = transform.InverseTransformPoint(point);
            spinSide = arm.x < 0f ? -1f : 1f;
            body.angularVelocity += transform.up * (spinSide * 2f) + Random.insideUnitSphere * 0.5f;
            isLanded = false;
            ShowRotor();
            RotorLostRpc(point, normal);
        }

        [Rpc(SendTo.Server)]
        void RotorLostRpc(Vector3 point, Vector3 normal, RpcParams rpcParams = default)
        {
            if (rpcParams.Receive.SenderClientId != OwnerClientId || !isRunnable || rotorBroken.Value || !IsFinite(point) || !IsFinite(normal)) return;
            if ((point - transform.position).sqrMagnitude > 200f) point = transform.position + Vector3.up * 3f;
            ServerBreakRotor(point, normal);
        }

        public void ServerBreakRotor(Vector3 point, Vector3 normal)
        {
            if (!IsServer || !isRunnable || rotorBroken.Value) return;
            rotorBroken.Value = true;
            RotorLostFxRpc(point, normal);
            TellOccupants(isLandedShown ? "O rotor quebrou! Um kit de reparo conserta." : "O rotor quebrou! Vamos cair!", UiTheme.bad);
            ServerWear(maxHealth * rotorWear);
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void RotorLostFxRpc(Vector3 point, Vector3 normal)
        {
            Sfx.PlayAt(SfxId.CarCrash, point, 1f, Random.Range(1.2f, 1.35f));
            Sfx.PlayAt(SfxId.ImpactMetal, point, 1f, 0.55f);
            Rattle(1f);
            if (!CombatLibrary.canRender) return;
            for (int i = 0; i < 6; i++) ShotFx.Impact(ShotSurface.Metal, point + Random.insideUnitSphere * 0.5f, normal, 90f, null, false);
            if (shard == null || mast == null) return;
            for (int i = 0; i < 4; i++)
            {
                Vector3 way = Quaternion.AngleAxis(i * 90f + Random.Range(-30f, 30f), transform.up) * transform.forward;
                RotorShard piece = Instantiate(shard, mast.position + way * 1.8f, Quaternion.LookRotation(way, transform.up));
                piece.Launch(velocity * 0.6f + way * Random.Range(9f, 17f) + Vector3.up * Random.Range(3f, 9f));
            }
        }

        void Fall(Quaternion turn, Vector3 linear, Vector3 top)
        {
            heading = turn.eulerAngles.y;
            goalHeading = heading;
            headingRate = 0f;
            holdHeight = body.position.y;
            pushShown = Vector3.zero;
            climbRamp = 1f;
            anchored = false;
            steerFree = false;
            assist = 0f;
            Vector3 flat = new Vector3(linear.x, 0f, linear.z);
            bool flares = altitude < flareHeight && linear.y < -flareSink && rotor > 0.5f;
            body.AddForce(Vector3.up * (Mathf.Abs(Physics.gravity.y) * (flares ? rotor * flareLift : Mathf.Lerp(looseLift, spunLift, rotor))) - flat * 0.18f, ForceMode.Acceleration);
            Vector3 nose = Vector3.ProjectOnPlane(turn * Vector3.forward, Vector3.up).normalized;
            Vector3 lean = (Vector3.up + nose * 0.3f * Mathf.InverseLerp(2f, 9f, altitude)).normalized;
            body.AddTorque(Vector3.Cross(top, lean) * 3f - body.angularVelocity * 1.3f, ForceMode.Acceleration);
            bool still = linear.sqrMagnitude < 0.25f && altitude < 2f;
            landTimer = still ? landTimer + dt : 0f;
            if (landTimer < 1f && (touching < 2 || linear.sqrMagnitude > 4f)) return;
            touchdown = Mathf.Max(0f, -lastFall);
            isLanded = true;
            landTimer = 0f;
        }

        void Drop(Vector3 linear, Vector3 top)
        {
            Vector3 flat = new Vector3(linear.x, 0f, linear.z);
            body.AddForce(Vector3.up * (Mathf.Abs(Physics.gravity.y) * fallShare) - flat * 0.18f, ForceMode.Acceleration);
            float around = Vector3.Dot(body.angularVelocity, top);
            body.AddTorque(top * ((spinOut * spinSide - around) * 2.2f), ForceMode.Acceleration);
            Vector3 nose = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            Vector3 lean = (Vector3.up + nose * 0.42f).normalized;
            body.AddTorque(Vector3.Cross(top, lean) * 3.2f - Vector3.ProjectOnPlane(body.angularVelocity, top) * 1.4f, ForceMode.Acceleration);
            isLanded = touching >= 2 && linear.sqrMagnitude < 4f;
        }

        void HitWater(bool wet, Vector3 linear)
        {
            bool entered = wet && !wasWet;
            wasWet = wet;
            float hit = Mathf.Max(-linear.y, linear.magnitude * 0.6f);
            if (entered && isRunnable && hit > crashSpeed * wetCrash) ReportCrash(hit, transform.position, Vector3.up);
        }

        internal override void ServerMend()
        {
            base.ServerMend();
            if (rotorBroken.Value) rotorBroken.Value = false;
        }

        internal override void ServerCapture(VehicleSave save)
        {
            base.ServerCapture(save);
            save.rotorBroken = rotorBroken.Value;
        }

        internal override void ServerRestore(VehicleSave save)
        {
            base.ServerRestore(save);
            if (save.rotorBroken) rotorBroken.Value = true;
        }
    }
}
