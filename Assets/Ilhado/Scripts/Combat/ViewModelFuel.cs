using UnityEngine;

namespace Ilhado
{
    public partial class ViewModel
    {
        static Vector3 canPosition = new Vector3(0.21f, -0.05f, 0.5f);
        static Vector3 canEuler = new Vector3(-6f, -10f, 3f);
        static Vector3 canArm = new Vector3(8f, 0f, -90f);
        static Vector3 canPourOffset = new Vector3(-0.07f, 0.05f, 0f);
        static Vector3 canPourEuler = new Vector3(4f, 4f, 52f);
        static Vector3 canFillOffset = new Vector3(-0.06f, 0.03f, 0.04f);
        static Vector3 canFillEuler = new Vector3(-10f, 6f, 0f);
        static Vector3 drumPosition = new Vector3(0.18f, -0.285f, 0.55f);
        static Vector3 drumEuler = new Vector3(-9f, 0f, 0f);
        static Vector3 drumPourOffset = new Vector3(0.02f, 0.13f, 0.02f);
        static Vector3 drumPourEuler = new Vector3(4f, 0f, 44f);
        static Vector3 drumFillOffset = new Vector3(0f, 0.05f, 0f);
        static Vector3 drumFillEuler = new Vector3(-6f, 0f, 0f);
        static float canScale = 0.62f;
        static float drumScale = 0.54f;

        FuelGauge canGauge;
        FuelCanShape can;
        float canPour;
        float canFill;

        bool PlaceCan(ItemDefinition item)
        {
            can = FuelCan.Is(item) ? FuelCan.ShapeOf(item) : null;
            if (can == null)
            {
                FuelGauge.Show(ref canGauge, weaponRenderer, null, 0f);
                return false;
            }
            float scale = can.twoHands ? drumScale : canScale;
            weaponPivot.localScale = Vector3.one * scale;
            weaponPivot.localRotation = Quaternion.identity;
            weaponPivot.localPosition = itemHandOffset - can.grip * scale;
            canPour = 0f;
            canFill = 0f;
            return true;
        }

        void CanBase(ref Vector3 position, ref Vector3 rotation)
        {
            if (can == null) return;
            position = can.twoHands ? drumPosition : canPosition;
            rotation = can.twoHands ? drumEuler : canEuler;
        }

        void PoseCan(float dt, ref Vector3 targetPosition, ref Vector3 targetRotation)
        {
            if (can == null) return;
            PlayerInventory inventory = weapon.owner != null ? weapon.owner.inventory : null;
            bool pouring = inventory != null && inventory.isPouring;
            canPour = Mathf.MoveTowards(canPour, pouring ? 1f : 0f, dt * 3.2f);
            canFill = Mathf.MoveTowards(canFill, inventory != null && inventory.isFillingCan ? 1f : 0f, dt * 3.2f);
            float pour = Smooth(canPour);
            float fill = Smooth(canFill);
            float glug = pouring ? Mathf.Sin(Time.time * 19f) * 0.6f + Mathf.Sin(Time.time * 7.3f) * 0.9f : 0f;
            targetPosition += (can.twoHands ? drumPourOffset : canPourOffset) * pour + (can.twoHands ? drumFillOffset : canFillOffset) * fill;
            Vector3 tip = (can.twoHands ? drumPourEuler : canPourEuler) * pour + (can.twoHands ? drumFillEuler : canFillEuler) * fill;
            targetRotation += tip + new Vector3(glug * pour, 0f, glug * 0.4f * pour);
        }

        void ShowCan(float dt)
        {
            if (can == null || weaponRenderer == null) return;
            PlayerInventory inventory = weapon.owner != null ? weapon.owner.inventory : null;
            ItemDefinition item = weapon.heldItem;
            FuelGauge.Show(ref canGauge, weaponRenderer, item, inventory != null ? FuelCan.Left01(item, inventory.heldStack) : 1f);
            if (canGauge != null) canGauge.Pour(inventory != null && inventory.isPouring && canPour > 0.75f, dt);
            if (!can.twoHands && rightArm != null) rightArm.localRotation = Quaternion.Euler(canArm);
            if (!can.twoHands || leftArm == null || punchingLeft || swimArms || glideArms) return;
            leftArm.localPosition = new Vector3(-2f * can.grip.x * drumScale, 0f, 0f);
            leftArm.localRotation = Quaternion.Euler(fistEuler);
        }
    }
}
