using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class VehicleHarvester
    {
        static readonly HashSet<string> weeds = new HashSet<string> { "Palma", "Cacto Barril", "Cacto Jovem" };
        static readonly Collider[] brush = new Collider[48];

        protected override void ClearPlants(float pace) => Weed(pace * dt * 3f + 0.35f);

        void Weed(float ahead)
        {
            if (whirl < 0.5f || head == null) return;
            int count = Physics.OverlapBoxNonAlloc(bladeMiddle + transform.forward * ahead, bladeHalf + new Vector3(0.12f, 0f, ahead), brush, head.rotation, Layers.worldMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Collider plant = brush[i];
                brush[i] = null;
                if (plant is CapsuleCollider)
                {
                    if (weeds.Contains(plant.name)) Shred(plant);
                }
                else if (plant is SphereCollider && simulates && plant.TryGetComponent(out ResourceNode node) && node.kind == ResourceKind.Berry) Straddle(plant);
            }
        }

        void Shred(Collider plant)
        {
            Vector3 heart = plant.bounds.center;
            plant.gameObject.SetActive(false);
            harvest = 1f;
            if (CombatLibrary.canRender) ShotFx.Impact(ShotSurface.Foliage, heart, Vector3.up, 90f, null, true);
        }

        void Straddle(Collider plant)
        {
            for (int i = 0; i < chassis.Length; i++)
            {
                if (chassis[i] != null) Physics.IgnoreCollision(chassis[i], plant, true);
            }
        }
    }
}
