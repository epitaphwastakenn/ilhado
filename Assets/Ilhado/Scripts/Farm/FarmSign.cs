using TMPro;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class FarmSign : FarmPart, IInteractable
    {
        public const int longest = 48;

        public Vector3 center;
        public Vector2 area = new Vector2(1f, 0.4f);

        public NetworkVariable<FixedString128Bytes> text = new NetworkVariable<FixedString128Bytes>();

        TextMeshPro label;

        public string written => text.Value.ToString();

        public override void OnNetworkSpawn()
        {
            text.OnValueChanged += OnText;
            ShowText();
        }

        public override void OnNetworkDespawn() => text.OnValueChanged -= OnText;

        void OnText(FixedString128Bytes previous, FixedString128Bytes next)
        {
            ShowText();
            Sfx.PlayAt(SfxId.InventoryMove, transform.position, 0.5f, 0.9f, 12f);
        }

        void ShowText()
        {
            if (Application.isBatchMode) return;
            if (label == null)
            {
                var holder = new GameObject("Texto") { layer = Layers.structure };
                holder.transform.SetParent(piece != null && piece.visual != null ? piece.visual : transform, false);
                holder.transform.SetLocalPositionAndRotation(center, Quaternion.Euler(0f, 180f, 0f));
                label = holder.AddComponent<TextMeshPro>();
                label.rectTransform.sizeDelta = area;
                label.alignment = TextAlignmentOptions.Center;
                label.enableAutoSizing = true;
                label.fontSizeMin = 0.3f;
                label.fontSizeMax = 2.6f;
                label.richText = false;
                label.fontStyle = FontStyles.Bold;
                label.color = new Color(0.13f, 0.08f, 0.05f, 1f);
            }
            label.text = written;
        }

        public string GetPrompt(PlayerAgent viewer) => viewer == null || !isUsable ? null : BuildingSystem.IsAlly(piece, viewer) ? "[E] Escrever na placa" : null;

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && isUsable && BuildingSystem.IsAlly(piece, viewer);

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer) && Game.ui != null && Game.ui.signWriting != null) Game.ui.signWriting.Ask(this);
        }

        public void AskWrite(string wanted) => WriteRpc(BuildingSystem.ToFixed128(Clean(wanted)));

        static string Clean(string wanted)
        {
            if (string.IsNullOrEmpty(wanted)) return string.Empty;
            var clean = new System.Text.StringBuilder();
            foreach (char letter in wanted)
            {
                if (clean.Length < longest && (letter == '\n' || !char.IsControl(letter))) clean.Append(letter);
            }
            return clean.ToString().Trim();
        }

        [Rpc(SendTo.Server)]
        void WriteRpc(FixedString128Bytes wanted, RpcParams rpcParams = default)
        {
            if (Accepts(rpcParams, true, out _)) text.Value = BuildingSystem.ToFixed128(Clean(wanted.ToString()));
        }

        public override void ServerCapture(StructureSave save) => save.farmText = written;

        public override void ServerPrepare(StructureSave state, bool fresh) => text.Value = BuildingSystem.ToFixed128(fresh ? "Fazenda" : Clean(state.farmText));
    }
}
