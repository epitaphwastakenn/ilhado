using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class BoatOrder : IInteractable
    {
        const float reach = 16f;

        static readonly BoatOrder order = new BoatOrder();

        string kind;
        Vector3 spot;
        float yaw;
        bool clear;

        public static IInteractable Offer(PlayerAgent player, Ray aim)
        {
            ItemDefinition held = player != null && player.inventory != null ? player.inventory.heldItem : null;
            string kind = held != null ? BoatBook.FromVoucher(held.id) : null;
            if (kind == null || !SeaMap.isReady) return null;
            BoatSpec spec = BoatBook.Of(kind);
            order.kind = kind;
            order.clear = false;
            Vector3 ahead = Vector3.ProjectOnPlane(aim.direction, Vector3.up).normalized;
            order.yaw = Mathf.Atan2(ahead.x, ahead.z) * Mathf.Rad2Deg;
            for (float away = 2.5f + spec.length * 0.5f; away <= reach + spec.length * 0.5f; away += 1f)
            {
                Vector3 place = player.transform.position + ahead * away;
                place.y = SeaMap.level;
                if (SeaMap.DepthAt(place - ahead * spec.length * 0.5f) < spec.keel + 0.15f || SeaMap.DepthAt(place + ahead * spec.length * 0.5f) < spec.keel + 0.15f) continue;
                order.spot = place;
                order.clear = true;
                break;
            }
            return order;
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            string name = BoatBook.Of(kind).title;
            return clear ? "[E] Pôr na água: " + name : name + ": chegue perto da água e olhe para ela";
        }

        public bool CanInteract(PlayerAgent viewer) => clear && VehicleSystem.instance != null;

        public void Interact(PlayerAgent viewer)
        {
            if (CanInteract(viewer)) VehicleSystem.instance.AskLaunch(spot, yaw);
        }
    }
}
