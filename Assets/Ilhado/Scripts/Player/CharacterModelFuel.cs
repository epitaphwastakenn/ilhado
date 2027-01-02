using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        FuelGauge heldGauge;
        ItemDefinition canItem;
        FuelCanShape can;
        float canPour;
        bool canPouring;

        public void ShowPortion(ItemDefinition item, int eaten)
        {
            Mesh mesh = Meals.MeshOf(item, new ItemStack(1, 1, eaten));
            if (heldFilter != null && heldItem == item && heldFilter.sharedMesh != mesh) heldFilter.sharedMesh = mesh;
        }

        public void ShowFuel(ItemDefinition item, int level, bool pouring)
        {
            if (item != canItem)
            {
                canItem = item;
                can = FuelCan.Is(item) ? FuelCan.ShapeOf(item) : null;
                canPour = 0f;
                if (can == null) FuelGauge.Show(ref heldGauge, heldRenderer, null, 0f);
            }
            canPouring = can != null && pouring && level > 0;
            if (can == null || heldRenderer == null) return;
            FuelGauge.Show(ref heldGauge, heldRenderer, item, level / (float)FuelCan.levels);
            if (heldGauge != null) heldGauge.Pour(canPouring && canPour > 0.75f, Time.deltaTime);
        }

        void PoseCan(Vector3 shoulder, float dt)
        {
            if (can == null) return;
            canPour = Mathf.MoveTowards(canPour, canPouring ? 1f : 0f, dt * 3.2f);
            float pour = Smooth(canPour);
            float glug = canPouring ? Mathf.Sin(clock * 19f) * 1.2f : 0f;
            if (can.twoHands)
            {
                float half = can.grip.x * can.bodyScale;
                Vector3 middle = poseChest - new Vector3(0.09f, 0f, 0f);
                poseGrip = middle + new Vector3(half, Mathf.Lerp(-0.3f, -0.08f, pour), 0.32f);
                poseRotation = Quaternion.Euler(Mathf.Lerp(-6f, 4f, pour), 0f, pour * 46f + glug);
                poseRightBend = new Vector3(0.9f, -0.7f, -0.35f);
                poseLeftBend = new Vector3(-0.9f, -0.7f, -0.35f);
                poseLeftOnItem = true;
                poseLeftItem = new Vector3(-2f * half, 0f, 0f);
                return;
            }
            float reach = (armLengths.x + armLengths.y) * 0.975f + handLength;
            float swing = (Mathf.Cos(gaitPhase * tau) * Mathf.Lerp(7f, 13f, sprintBlend) * gaitAmount + Mathf.Sin(clock * 1.3f) * 1.2f) * Mathf.Deg2Rad;
            Vector3 hanging = shoulder + new Vector3(armSpread + 0.1f, -Mathf.Cos(swing) * reach + crouchBlend * 0.3f, Mathf.Sin(swing) * reach + 0.02f + crouchBlend * 0.12f);
            poseGrip = Vector3.Lerp(hanging, poseChest + new Vector3(0.08f, -0.07f, 0.46f), pour);
            poseRotation = Quaternion.Euler(Mathf.Lerp(-swing * Mathf.Rad2Deg * 0.6f, 52f + glug, pour), Mathf.Lerp(0f, -8f, pour), 0f);
            poseRightBend = Vector3.Lerp(new Vector3(0.3f, -0.2f, -1f), new Vector3(0.6f, -0.8f, -0.3f), pour);
            if (pour < 0.35f) return;
            poseLeftOnItem = true;
            poseLeftItem = new Vector3(-0.05f, -0.4f, -0.05f);
            poseLeftBend = new Vector3(-0.6f, -0.8f, -0.2f);
        }

        bool SeatCan()
        {
            if (can == null) return false;
            Transform held = heldFilter.transform;
            Quaternion turn = can.twoHands ? Quaternion.identity : Quaternion.Euler(0f, 90f, 0f);
            held.localRotation = turn;
            held.localScale = Vector3.one * can.bodyScale;
            held.localPosition = -(turn * can.grip) * can.bodyScale;
            itemGirth = 0.016f;
            return true;
        }
    }
}
