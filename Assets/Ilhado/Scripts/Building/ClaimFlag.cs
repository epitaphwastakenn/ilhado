using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class ClaimFlag : NetworkBehaviour, IInteractable
    {
        static readonly Swatch[] ownerColors =
        {
            Swatch.ClothRed,
            Swatch.ClothBlue,
            Swatch.ClothGreen,
            Swatch.ClothYellow,
            Swatch.ClothOrange,
            Swatch.ClothPink,
            Swatch.ClothNavy,
            Swatch.ClothOlive,
            Swatch.ClothWhite,
            Swatch.ClothBlack,
            Swatch.Neon,
            Swatch.Magic
        };

        public float radius = 32f;
        public Transform[] clothSegments = new Transform[0];
        public Renderer[] clothRenderers = new Renderer[0];
        public float waveSpeed = 3.4f;
        public float waveAngle = 16f;

        StructurePiece piece;
        Quaternion[] baseRotations = new Quaternion[0];
        float phase;
        string cachedPrompt;
        string cachedOwner;
        int cachedRule;

        public StructurePiece structure => piece;
        public string ownerName => piece != null ? piece.ownerDisplayName : "";
        public bool isActiveClaim => IsSpawned && piece != null && piece.isAlive;

        void Awake()
        {
            piece = GetComponent<StructurePiece>();
            if (clothSegments == null) clothSegments = new Transform[0];
            baseRotations = new Quaternion[clothSegments.Length];
            for (int i = 0; i < clothSegments.Length; i++) baseRotations[i] = clothSegments[i] != null ? clothSegments[i].localRotation : Quaternion.identity;
            phase = Random.Range(0f, 10f);
        }

        public override void OnNetworkSpawn()
        {
            if (Game.building != null) Game.building.RegisterFlag(this);
            if (piece == null) return;
            piece.ownerName.OnValueChanged += OnOwnerChanged;
            ApplyColor(piece.ownerName.Value.ToString());
        }

        public override void OnNetworkDespawn()
        {
            if (Game.building != null) Game.building.UnregisterFlag(this);
            if (piece != null) piece.ownerName.OnValueChanged -= OnOwnerChanged;
        }

        void Update()
        {
            if (clothSegments.Length == 0) return;
            if (clothRenderers.Length > 0 && clothRenderers[0] != null && !clothRenderers[0].isVisible) return;
            float time = Time.time * waveSpeed + phase;
            for (int i = 0; i < clothSegments.Length; i++)
            {
                Transform segment = clothSegments[i];
                if (segment == null) continue;
                float wave = Mathf.Sin(time - i * 1.1f) * waveAngle * (0.55f + i * 0.35f);
                float flutter = Mathf.Sin(time * 2.3f - i * 0.7f) * 3f;
                segment.localRotation = baseRotations[i] * Quaternion.Euler(flutter, wave, 0f);
            }
        }

        public bool Covers(Vector3 position)
        {
            Vector3 delta = position - transform.position;
            return delta.x * delta.x + delta.z * delta.z <= radius * radius;
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (!isActiveClaim) return null;
            string owner = ownerName;
            int rule = GroupManager.isCoop ? 0 : BuildingSystem.IsAlly(piece, viewer) ? 1 : 2;
            if (cachedPrompt == null || cachedOwner != owner || cachedRule != rule)
            {
                cachedOwner = owner;
                cachedRule = rule;
                string reach = Mathf.RoundToInt(radius) + " m";
                cachedPrompt = "Território de " + (string.IsNullOrEmpty(owner) ? "ninguém" : owner) + " · " + (rule == 0 ? "no co-op todos constroem aqui" : rule == 1 ? "só você e o seu grupo constroem em " + reach : "você não constrói em " + reach);
            }
            return cachedPrompt;
        }

        public bool CanInteract(PlayerAgent viewer) => false;

        public void Interact(PlayerAgent viewer)
        {
        }

        public static Color OwnerColor(string owner)
        {
            if (string.IsNullOrEmpty(owner)) return Palette.ColorOf(Swatch.ClothWhite);
            uint hash = 2166136261;
            for (int i = 0; i < owner.Length; i++)
            {
                hash ^= owner[i];
                hash *= 16777619;
            }
            return Palette.ColorOf(ownerColors[hash % (uint)ownerColors.Length]);
        }

        void OnOwnerChanged(FixedString32Bytes previous, FixedString32Bytes current)
        {
            ApplyColor(current.ToString());
        }

        void ApplyColor(string owner)
        {
            if (piece == null || clothRenderers == null) return;
            Color color = OwnerColor(owner);
            for (int i = 0; i < clothRenderers.Length; i++) piece.SetRendererTint(clothRenderers[i], color);
        }
    }
}
