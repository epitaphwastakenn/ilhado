using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class PlayerMotor
    {
        const float jellySink = 1.9f;
        const float tideSink = 1.15f;
        const float jellyBrake = 58f;
        const float jellyBeat = 1.05f;

        float tideUntil = -1f;
        bool floating;
        float floatAge;
        float remoteFloat;
        JellyBell jellyBell;

        public bool isFloating => simulating ? floating : remoteFloat > 0.12f;
        public float floatSeconds => floatAge;
        public bool isAloft => !isGrounded && !isSwimming && !isSeated;
        public bool inTide => Time.time < tideUntil;

        public void ServerLumeLift(float speed, float seconds)
        {
            if (!IsServer || !IsSpawned || isSeated || float.IsNaN(speed) || speed <= 0f) return;
            LumeLiftRpc(Mathf.Min(speed, 30f), Mathf.Clamp(seconds, 0f, 8f));
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        void LumeLiftRpc(float speed, float seconds)
        {
            if (isSeated || isGliding || isTossed || IsOwner && detached) return;
            tideUntil = Time.time + seconds;
            if (!IsOwner || localSwimming) return;
            ResetStance();
            softLanding = true;
            launched = true;
            localGrounded = false;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
            verticalVelocity = Mathf.Max(verticalVelocity, speed);
            Sfx.Play(SfxId.LumeDraft, 0.8f, 1.1f);
        }

        void FloatStep(PlayerStats stats, bool control, float dt)
        {
            bool tidal = inTide;
            bool held = control && GameInput.gameplayEnabled && GameInput.RawHeld(GameButton.Jump);
            bool wished = held && (tidal || stats != null && stats.Has(StatId.JellyFloat)) && !localGrounded && !localSwimming && !gliding && verticalVelocity < 0.6f;
            if (!wished)
            {
                floating = false;
                floatAge = 0f;
                return;
            }
            if (!floating) OpenJelly();
            floating = true;
            floatAge += dt;
            float beat = Mathf.Repeat(floatAge / jellyBeat, 1f);
            float sink = (tidal ? tideSink : jellySink) * (1.32f - 0.85f * MedusaShape.Contraction(beat));
            if (verticalVelocity < -sink) verticalVelocity = Mathf.MoveTowards(verticalVelocity, -sink, jellyBrake * dt);
            fallPeak = Mathf.Min(fallPeak, transform.position.y + 2f);
        }

        void TrackRemoteFloat(float dt)
        {
            bool gentle = !isGrounded && !isSwimming && !isSeated && !isGliding && remoteVelocity.y < 0.5f && remoteVelocity.y > -3.2f && (inTide || CarriesJelly());
            remoteFloat = gentle ? remoteFloat + dt : 0f;
            floatAge = remoteFloat;
            if (remoteFloat > 0.12f && (jellyBell == null || !jellyBell.isOpen)) OpenJelly();
        }

        bool CarriesJelly()
        {
            if (agent == null || agent.inventory == null || Game.items == null) return false;
            ItemDefinition relic = Game.items.Get(agent.inventory.visuals.Value.relic);
            if (relic == null || relic.effects == null) return false;
            for (int i = 0; i < relic.effects.Length; i++) if (relic.effects[i].stat == StatId.JellyFloat) return true;
            return false;
        }

        void OpenJelly()
        {
            LumeLibrary library = LumeLibrary.instance;
            if (library == null || library.jellyBell == null || !CombatLibrary.canRender) return;
            if (jellyBell == null)
            {
                GameObject made = Instantiate(library.jellyBell, transform.position, Quaternion.identity);
                jellyBell = made.GetComponent<JellyBell>();
            }
            if (jellyBell != null) jellyBell.Open(this);
        }

        public override void OnDestroy()
        {
            if (jellyBell != null) Destroy(jellyBell.gameObject);
            base.OnDestroy();
        }
    }
}
