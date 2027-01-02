using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class FamilyDelivery : MonoBehaviour, IInteractable
    {
        const float offerSight = 90f;
        const float standing = 1.8f;
        static readonly Color offerColor = new Color(0.86f, 0.3f, 0.36f, 1f);
        static readonly Color targetColor = new Color(1f, 0.78f, 0.36f, 1f);

        static FamilyDelivery point;
        static float timer;

        int target = -1;

        public static FamilyDelivery current => point != null && point.gameObject.activeSelf ? point : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            point = null;
            timer = 0f;
        }

        public static FamilyDelivery Beneath(Vector3 feet)
        {
            if (current == null) return null;
            Vector3 gap = feet - point.transform.position;
            return Mathf.Abs(gap.y) < 2f && gap.x * gap.x + gap.z * gap.z < standing * standing ? point : null;
        }

        public static void Tick()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = 0.3f;
            int wanted = Game.worldReady && FamilyJobs.TryHeld(Game.localPlayer, out _, out ItemStack stack) ? FamilyJobs.TargetOf(stack.data) : -1;
            if (wanted < 0)
            {
                if (point != null && point.gameObject.activeSelf) point.gameObject.SetActive(false);
                return;
            }
            if (point == null) point = Raise();
            point.target = wanted;
            PieceHooks.Hook hook = FamilyJobs.targets[wanted];
            point.transform.SetPositionAndRotation(hook.position, Quaternion.Euler(0f, hook.yaw, 0f));
            if (!point.gameObject.activeSelf) point.gameObject.SetActive(true);
        }

        static FamilyDelivery Raise()
        {
            var holder = new GameObject("EntregaDaFamilia") { layer = Layers.item };
            var box = holder.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.center = new Vector3(0f, 1f, 0f);
            box.size = new Vector3(1.4f, 1.9f, 1.4f);
            return holder.AddComponent<FamilyDelivery>();
        }

        public string GetPrompt(PlayerAgent viewer) => "[E] Entregar o pacote";

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && target >= 0;

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) viewer.DeliverPackageRpc(target);
        }

        public static void AddMarks(List<SupplyMark> marks)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || !Game.worldReady || PieceHooks.all.Count == 0) return;
            ushort item = Game.items != null ? Game.items.IndexOf(MafiaRules.packageId) : (ushort)0;
            if (item == 0) return;
            if (FamilyJobs.TryHeld(local, out _, out ItemStack stack))
            {
                int wanted = FamilyJobs.TargetOf(stack.data);
                if (wanted >= 0) marks.Add(new SupplyMark { position = FamilyJobs.targets[wanted].position, color = targetColor, label = "Entrega: " + FamilyJobs.PlaceName(wanted) });
                return;
            }
            bool insider = MafiaRules.Pieces(local) > 0;
            IReadOnlyList<WorldItem> all = WorldItem.all;
            for (int i = 0; i < all.Count; i++)
            {
                WorldItem parcel = all[i];
                if (parcel == null || !parcel.IsSpawned || parcel.stack.Value.item != item || parcel.stack.Value.data == 0) continue;
                if (!insider && (parcel.transform.position - local.transform.position).sqrMagnitude > offerSight * offerSight) continue;
                marks.Add(new SupplyMark { position = parcel.transform.position, color = offerColor, label = "Pacote da Família" });
            }
        }
    }
}
