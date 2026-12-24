using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class PlantedBush : NetworkBehaviour, IInteractable
    {
        public Transform body;
        public Transform berries;
        public GameObject harvestVfx;
        public string berryItemId = "frutinhas";
        public int berryAmount = 3;
        public float firstRipenTime = 25f;
        public float regrowTime = 90f;
        public float interactReach = 4f;

        public NetworkVariable<bool> ripe = new NetworkVariable<bool>(false);

        Vector3 bodyScale = Vector3.one;
        Vector3 berriesScale = Vector3.one;
        double ripeAt;
        float growth = 1f;
        float pop = 1f;
        float wobble;

        void Awake()
        {
            if (body == null) body = transform;
            bodyScale = body.localScale;
            if (berries != null) berriesScale = berries.localScale;
        }

        public override void OnNetworkSpawn()
        {
            ripe.OnValueChanged += OnRipeChanged;
            if (IsServer) ripeAt = Time.timeAsDouble + firstRipenTime;
            growth = 0f;
            if (body != null) body.localScale = bodyScale * 0.05f;
            ShowBerries(ripe.Value, true);
        }

        [Rpc(SendTo.ClientsAndHost)]
        public void PlantedFxRpc() => Sfx.PlayAt(SfxId.Pickup, transform.position, 0.6f, 0.75f);

        public override void OnNetworkDespawn()
        {
            ripe.OnValueChanged -= OnRipeChanged;
        }

        void Update()
        {
            float deltaTime = Time.deltaTime;
            if (growth < 1f && body != null)
            {
                growth = Mathf.Min(1f, growth + deltaTime / 1.1f);
                body.localScale = bodyScale * Mathf.Max(0.05f, EaseOutBack(growth));
            }
            else if (wobble > 0f && body != null)
            {
                wobble = Mathf.Max(0f, wobble - deltaTime);
                float squash = Mathf.Sin((0.4f - wobble) * Mathf.PI * 10f) * wobble * 0.35f;
                body.localScale = new Vector3(bodyScale.x * (1f + squash), bodyScale.y * (1f - squash), bodyScale.z * (1f + squash));
            }
            if (pop < 1f && berries != null)
            {
                pop = Mathf.Min(1f, pop + deltaTime / 0.35f);
                berries.localScale = berriesScale * Mathf.Max(0.01f, EaseOutBack(pop));
            }
            if (IsServer && IsSpawned && !ripe.Value)
            {
                ripeAt -= deltaTime * (Weather.growthScale - 1f);
                if (Time.timeAsDouble >= ripeAt) ripe.Value = true;
            }
        }

        public string GetPrompt(PlayerAgent viewer) => ripe.Value ? "[E] Colher frutinhas" : "Frutinhas crescendo...";

        public bool CanInteract(PlayerAgent viewer) => IsSpawned && ripe.Value && viewer != null && viewer.isAlive;

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) HarvestRpc();
        }

        [Rpc(SendTo.Server)]
        void HarvestRpc(RpcParams rpcParams = default)
        {
            if (!ripe.Value) return;
            PlayerAgent player = Game.FindPlayer(rpcParams.Receive.SenderClientId);
            if (player == null || !player.isAlive) return;
            Vector3 offset = player.transform.position - transform.position;
            offset.y = 0f;
            float reach = interactReach + 1f;
            if (offset.sqrMagnitude > reach * reach || !InteractSight.ServerReaches(player, this)) return;
            ResourceSystem.GiveShown(player, berryItemId, berryAmount, transform.position + Vector3.up * 0.8f);
            ripe.Value = false;
            ripeAt = Time.timeAsDouble + regrowTime;
            HarvestFxRpc();
        }

        [Rpc(SendTo.ClientsAndHost)]
        void HarvestFxRpc()
        {
            wobble = 0.4f;
            Vector3 position = berries != null ? berries.position : transform.position + Vector3.up * 0.5f;
            if (harvestVfx != null) Vfx.Spawn(harvestVfx, position, Quaternion.identity);
            Sfx.PlayAt(SfxId.Pickup, position, 0.8f, 1.1f);
        }

        void OnRipeChanged(bool previous, bool current) => ShowBerries(current, false);

        void ShowBerries(bool visible, bool instant)
        {
            if (berries == null) return;
            berries.gameObject.SetActive(visible);
            if (!visible) return;
            pop = instant ? 1f : 0f;
            berries.localScale = instant ? berriesScale : berriesScale * 0.01f;
        }

        static float EaseOutBack(float t)
        {
            const float overshoot = 1.70158f;
            float u = Mathf.Clamp01(t) - 1f;
            return 1f + (overshoot + 1f) * u * u * u + overshoot * u * u;
        }
    }
}
