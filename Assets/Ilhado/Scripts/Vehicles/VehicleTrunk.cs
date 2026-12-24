using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public class VehicleTrunk : ContainerBase
    {
        public Vehicle vehicle;

        protected override bool canRest => true;

        protected override SfxId openSound => SfxId.CarDoor;

        public override bool CanAccess(PlayerAgent player) => base.CanAccess(player) && vehicle != null && vehicle.isRunnable && vehicle.speed < 2f && vehicle.IsAllowed(player);

        public override bool CanInteract(PlayerAgent viewer) => base.CanInteract(viewer) && vehicle != null && vehicle.isRunnable && !vehicle.isTipped;

        public override string GetPrompt(PlayerAgent viewer)
        {
            if (vehicle == null) return null;
            if (!vehicle.isRunnable || vehicle.isTipped) return vehicle.GetPrompt(viewer);
            if (!vehicle.IsAllowed(viewer)) return vehicle.GetPrompt(viewer);
            return "[E] Abrir " + title;
        }

        public void ServerSpill()
        {
            if (!IsServer) return;
            ServerCloseAll();
            List<ItemStack> items = ServerTakeAll();
            if (items == null || items.Count == 0) return;
            Vector3 spot = transform.position + Vector3.up * 0.4f;
            if (DeathBag.ServerSpawn(spot, items, title) != null) return;
            for (int i = 0; i < items.Count; i++) WorldItem.ServerSpawn(items[i], spot + new Vector3(Random.Range(-1f, 1f), 0.2f, Random.Range(-1f, 1f)));
        }
    }
}
