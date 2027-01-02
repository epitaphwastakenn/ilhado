using UnityEngine;

namespace Ilhado
{
    public class GroundLootView : MonoBehaviour, IInteractable
    {
        public MeshFilter meshFilter;
        public MeshRenderer meshRenderer;
        public BoxCollider pickupCollider;
        public MeshFilter ringFilter;
        public MeshRenderer ringRenderer;
        public Mesh[] rarityRings = new Mesh[0];

        GroundLoot owner;
        ItemStack shown;
        string prompt;
        FuelGauge gauge;

        public int index { get; private set; }

        public void Show(GroundLoot loot, int slot, ItemStack stack, Vector3 position, float yaw)
        {
            owner = loot;
            index = slot;
            shown = stack;
            prompt = null;
            ItemDefinition item = stack.definition;
            Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
            if (Physics.Raycast(position + Vector3.up * 0.12f, Vector3.down, out RaycastHit hit, 0.4f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore) && hit.normal.y > 0.7f) rotation = Quaternion.FromToRotation(Vector3.up, hit.normal) * rotation;
            transform.SetPositionAndRotation(position, rotation);
            Mesh mesh = Meals.Shares(item) ? Meals.MeshOf(item, stack) : WeaponFit.WholeMesh(item, stack.extra);
            meshFilter.sharedMesh = mesh;
            if (item != null && item.material != null) meshRenderer.sharedMaterial = item.material;
            if (mesh == null) return;
            Bounds bounds = ItemPose.Place(meshFilter.transform, item, mesh);
            FuelGauge.Show(ref gauge, meshRenderer, item, FuelCan.Left01(item, stack));
            float width = Mathf.Max(0.3f, bounds.size.x + 0.08f);
            float depth = Mathf.Max(0.3f, bounds.size.z + 0.08f);
            float height = Mathf.Max(0.2f, bounds.size.y + 0.06f);
            pickupCollider.center = new Vector3(0f, height * 0.5f, 0f);
            pickupCollider.size = new Vector3(width, height, depth);
            int rarity = (int)item.rarity;
            Mesh ring = rarity < rarityRings.Length ? rarityRings[rarity] : null;
            ringRenderer.enabled = ring != null;
            if (ring == null) return;
            ringFilter.sharedMesh = ring;
            ringFilter.transform.localScale = new Vector3(bounds.size.x * 0.5f + 0.07f, 1f, bounds.size.z * 0.5f + 0.07f);
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (owner == null || GroundLoot.Blocked(viewer, transform.position)) return null;
            if (prompt != null) return prompt;
            ItemDefinition item = shown.definition;
            string label = ItemText.NameOf(item);
            if (item != null && item.rarity != Rarity.Common) label = UiKit.Colored(label, ItemRules.RarityColor(item.rarity));
            prompt = "[E] Pegar " + label;
            if (shown.amount > 1) prompt += " x" + shown.amount;
            if (item != null && item.weapon != null && item.weapon.usesAmmo) prompt += " (" + shown.data + "/" + item.weapon.magazineSize + ")";
            prompt += GasMask.Tag(item, shown) + FuelCan.Tag(item, shown);
            return prompt;
        }

        public bool CanInteract(PlayerAgent viewer) => owner != null && owner.IsSpawned && viewer != null && viewer.isAlive && !GroundLoot.Blocked(viewer, transform.position);

        public void Interact(PlayerAgent viewer)
        {
            if (owner != null) owner.RequestPickup(index, shown);
        }
    }
}
