using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public sealed class TreasureChest : BossChest
    {
        const float riseSeconds = 2.6f;
        const float depth = 1.15f;

        public Transform lifted;
        public ParticleSystem pouring;
        public ParticleSystem gleam;
        public Light shine;
        public float shineIntensity = 2.6f;

        readonly NetworkVariable<double> bornAt = new NetworkVariable<double>();

        LampShade lamp;
        bool pushed;
        bool settled;
        float lit;
        Quaternion lean = Quaternion.identity;

        [System.NonSerialized] public ushort pit;
        [System.NonSerialized] public bool old;

        public bool isRisen => IsSpawned && Age() >= riseSeconds;

        double Now() => NetworkManager != null && NetworkManager.IsListening ? NetworkManager.ServerTime.Time : Time.timeAsDouble;

        float Age() => (float)(Now() - bornAt.Value);

        public override void OnNetworkSpawn()
        {
            if (IsServer) bornAt.Value = Now() - (old ? 60d : 0d);
            base.OnNetworkSpawn();
            Settle();
            Lift();
            if (!BossFx.canRender || Age() > 1f) return;
            Sfx.PlayAt(SfxId.MoleCrumble, transform.position, 0.8f, 1.15f, 45f);
            TreasureLibrary library = TreasureLibrary.instance;
            if (library != null) Vfx.Spawn(library.burst, transform.position + Vector3.up * 0.15f, Quaternion.identity);
        }

        protected override void Announce()
        {
        }

        public override bool CanAccess(PlayerAgent player) => isRisen && base.CanAccess(player);

        public override bool CanInteract(PlayerAgent viewer) => isRisen && base.CanInteract(viewer);

        public override string GetPrompt(PlayerAgent viewer) => isRisen ? base.GetPrompt(viewer) : null;

        protected override void OnServerOpening(PlayerAgent player)
        {
            bool first = !opened.Value;
            base.OnServerOpening(player);
            if (first && TreasureSystem.instance != null) TreasureSystem.instance.ServerOpened(this, player);
        }

        protected override void Update()
        {
            base.Update();
            if (!IsSpawned || !BossFx.canRender) return;
            Settle();
            Lift();
            bool full = opened.Value && !emptied.Value;
            lit = Mathf.MoveTowards(lit, full ? 1f : 0f, Time.deltaTime * 1.4f);
            if (gleam != null && gleam.isEmitting != full)
            {
                if (full) gleam.Play();
                else gleam.Stop();
            }
            if (shine == null) return;
            if (lamp == null) lamp = LampShade.Of(shine, transform);
            lamp.Shine(shineIntensity * lit * (0.88f + 0.12f * Mathf.Sin(Time.time * 2.1f)), lamp.range);
        }

        void Settle()
        {
            if (settled || !Game.worldReady || Game.terrain == null || !Game.terrain.isGenerated) return;
            settled = true;
            Game.terrain.ClearDecor(transform.position);
            lean = Quaternion.Inverse(transform.rotation) * TreasureSpots.Lean(transform.position) * transform.rotation;
            foreach (Transform part in transform)
            {
                if (part.name != "cova" && part.name != "tabuas") continue;
                part.localPosition = lean * part.localPosition;
                part.localRotation = lean * part.localRotation;
            }
        }

        void Lift()
        {
            if (lifted == null) return;
            float t = Mathf.Clamp01(Age() / riseSeconds);
            float eased = 1f - (1f - t) * (1f - t);
            bool moving = t < 1f;
            float shake = moving ? Mathf.Sin(Time.time * 43f) * 2.2f * (1f - t) : 0f;
            lifted.localPosition = lean * new Vector3(0f, -depth * (1f - eased), 0f);
            lifted.localRotation = lean * Quaternion.Euler(shake * 0.6f, 0f, shake);
            if (pouring == null || pushed == moving) return;
            pushed = moving;
            if (moving) pouring.Play();
            else pouring.Stop();
        }
    }
}
