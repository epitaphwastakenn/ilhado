using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class FarmWell : FarmPart, IInteractable
    {
        const float pullSeconds = 1.6f;
        const float drop = 1.7f;

        public Transform bucket;
        public Transform rope;
        public Transform crank;

        float pulledAt = -10f;
        float rest;
        float ropeLength = 1f;

        void Awake()
        {
            if (bucket != null) rest = bucket.localPosition.y;
            if (bucket != null && rope != null) ropeLength = Mathf.Max(0.1f, rope.localPosition.y - rest);
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || !isUsable) return null;
            if (!FarmBucket.IsHeld(viewer)) return "Poço de água limpa: traga um balde";
            return FarmBucket.IsHeldFull(viewer) ? "O balde já está cheio" : "[E] Encher o balde";
        }

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && isUsable && FarmBucket.IsHeld(viewer) && !FarmBucket.IsHeldFull(viewer);

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) PullRpc();
        }

        [Rpc(SendTo.Server)]
        void PullRpc(RpcParams rpcParams = default)
        {
            if (Accepts(rpcParams, false, out PlayerAgent player) && FarmBucket.ServerFill(player)) PulledRpc();
        }

        [Rpc(SendTo.ClientsAndHost)]
        void PulledRpc()
        {
            pulledAt = Time.time;
            enabled = true;
            Sfx.PlayAt(SfxId.BucketFill, transform.position, 0.7f, 0.85f, 18f);
        }

        void Update()
        {
            float t = (Time.time - pulledAt) / pullSeconds;
            float low = t >= 1f ? 0f : Mathf.Sin(t * Mathf.PI) * drop;
            if (bucket != null) bucket.localPosition = new Vector3(bucket.localPosition.x, rest - low, bucket.localPosition.z);
            if (rope != null) rope.localScale = new Vector3(1f, 1f + low / ropeLength, 1f);
            if (crank != null) crank.localRotation = Quaternion.Euler(low * 620f, 0f, 0f);
            if (t >= 1f) enabled = false;
        }
    }
}
