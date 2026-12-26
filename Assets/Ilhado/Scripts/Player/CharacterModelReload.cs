using UnityEngine;

namespace Ilhado
{
    public partial class CharacterModel
    {
        readonly ReloadFrame reload = new ReloadFrame();
        MeshFilter[] reloadFilters;
        MeshRenderer[] reloadRenderers;
        readonly ReloadFrame leaving = new ReloadFrame();
        ReloadOrder reloadOrder;
        float leaveTime = 10f;
        bool reloadSplit;
        bool reloadPosed;

        float cycleTime = 10f;
        ItemDefinition reloadItem;
        bool bowSpent;
        float bowReadyUntil;

        public bool bowEmpty { get; set; }
        bool bowSlack => bowSpent || bowEmpty && Time.time > bowReadyUntil && ReloadMotion.ShowsEmpty(heldGun);

        bool isReloading => actionActive && actionTime >= 0f && currentAction == AvatarAction.Reload && heldItem != null && heldItem == reloadItem && heldGun != null;

        bool settlesReload => leaveTime < ReloadMotion.settleTime && heldItem != null && heldItem == reloadItem && heldGun != null;

        public bool reloadShowing => isReloading;

        public ReloadOrder shownReload => reloadOrder;

        public void PlayReload(ItemDefinition item, in ReloadOrder order)
        {
            EnsureInitialized();
            if (isDead) return;
            currentAction = AvatarAction.Reload;
            actionActive = true;
            actionTime = order.elapsed;
            actionDuration = Mathf.Max(0.25f, order.length);
            reloadOrder = order;
            reloadOrder.length = actionDuration;
            reloadItem = item;
            leaveTime = 10f;
        }

        public void StopReload()
        {
            if (!actionActive || currentAction != AvatarAction.Reload) return;
            if (isReloading && reloadPosed)
            {
                leaving.Copy(reload);
                leaveTime = 0f;
            }
            actionActive = false;
        }

        void SettleReload()
        {
            ReloadMotion.Rest(heldGun, showsRockets ? rocketsLeft : 1, reload);
            ReloadMotion.Settle(leaving, leaveTime / ReloadMotion.settleTime, reload);
            ShowReloadPose();
        }

        bool ReloadsFor(ItemDefinition item) => currentAction == AvatarAction.Reload && item != null && item == reloadItem;

        void ApplyReload(float t)
        {
            ReloadMotion.Sample(heldGun, reloadOrder, t, reload);
            if (t > 0.75f)
            {
                bowSpent = false;
                bowReadyUntil = Time.time + 1.5f;
            }
            ShowReloadPose();
        }

        void ShowReloadPose()
        {
            bool pistol = holdStyle == HoldStyle.Pistol;
            reloadPosed = true;
            bool standing = heldGun.reloadStyle == ReloadStyle.Pour;
            Vector3 station = standing ? poseChest + new Vector3(0.04f, -0.46f, 0.32f) : poseChest + poseAim * (pistol ? new Vector3(-0.01f, -0.02f, 0.36f) : new Vector3(0.05f, -0.1f, 0.27f));
            poseGrip = Vector3.Lerp(poseGrip, station, reload.pose) + poseAim * reload.kick;
            Quaternion tilt = Quaternion.Euler(new Vector3(reload.euler.x * (standing ? 0.86f : 0.8f), reload.euler.y * 0.5f, reload.euler.z * 0.9f) + reload.kickEuler);
            poseRotation = Quaternion.Slerp(poseRotation, standing ? Quaternion.identity : poseAim, reload.pose) * tilt;
            poseLeftItem = reload.left.From(poseLeftItem);
            poseLeftBend = Vector3.Lerp(poseLeftBend, new Vector3(-0.75f, -0.75f, -0.05f), reload.left.weight);
            if (reload.left.stow <= 0f) return;
            poseLeft = Vector3.Lerp(poseGrip + poseRotation * poseLeftItem, poseChest + new Vector3(-0.3f, -0.47f, 0.09f), reload.left.stow);
        }

        void PoseCycle()
        {
            WeaponDefinition weapon = heldGun;
            float interval = 1f / Mathf.Max(0.1f, weapon.fireRate);
            if (weapon.fireMode != FireMode.Pump || cycleTime > ReloadMotion.CycleLength(weapon, interval)) return;
            ReloadMotion.Rest(weapon, 1, reload);
            ReloadMotion.Cycle(weapon, cycleTime, interval, true, reload);
            reloadPosed = true;
            poseGrip += poseAim * reload.kick;
            poseRotation *= Quaternion.Euler(reload.kickEuler);
            poseLeftItem = reload.left.From(poseLeftItem);
        }

        void AttachLeft()
        {
            if (!reloadPosed) return;
            leftAttach = 1f - reload.left.stow;
            leftFree = poseLeft;
        }

        void PoseReloadGun(Vector3 gripWorld)
        {
            if (!reloadPosed || reload.right.weight <= 0f || heldFilter == null) return;
            Vector3 hand = heldFilter.transform.TransformPoint(reload.right.point);
            Vector3 target = Vector3.Lerp(reload.bolt > 0f ? Palm(forearmRight, handRight) : gripWorld, hand, reload.right.weight);
            SolveTwoBone(armRight, forearmRight, WristTarget(armRight, target), transform.TransformDirection(new Vector3(0.95f, -0.45f, -0.35f)), armLengths, false);
        }

        void PoseReloadParts()
        {
            WeaponDefinition weapon = heldGun;
            bool wanted = weapon != null && weapon.parts.Length > 0 && heldFilter != null && (reloadPosed || bowSlack || weapon.boltMesh != null || showsRockets);
            if (!wanted)
            {
                if (reloadSplit) JoinParts();
                return;
            }
            if (!reloadSplit) SplitParts(weapon);
            if (!reloadPosed) ReloadMotion.Rest(weapon, showsRockets ? rocketsLeft : bowSlack ? 0 : 1, reload);
            Transform gun = heldFilter.transform;
            int count = Mathf.Min(weapon.parts.Length, ReloadFrame.capacity);
            for (int i = 0; i < count; i++)
            {
                bool shown = heldRenderer.enabled && reload.parts[i].visible;
                if (reloadRenderers[i].enabled != shown) reloadRenderers[i].enabled = shown;
                if (!shown) continue;
                reloadRenderers[i].sharedMaterial = heldRenderer.sharedMaterial;
                reloadRenderers[i].shadowCastingMode = heldRenderer.shadowCastingMode;
                ReloadFrame.Place(weapon.parts[i], reload.parts[i], out Vector3 position, out Quaternion rotation, out Vector3 scale);
                Vector3 place = gun.localPosition + gun.localRotation * position;
                Quaternion turn = gun.localRotation * rotation;
                int side = reload.parts[i].hand;
                if (side != 0 && handLeft != null && handRight != null)
                {
                    Vector3 palm = hasJoints ? side < 0 ? palmLeft : palmRight : side < 0 ? Palm(forearmLeft, handLeft) : Palm(forearmRight, handRight);
                    Vector3 meant = heldFilter.transform.TransformPoint(side < 0 ? reload.left.point : reload.right.point);
                    place += holdPoint.InverseTransformVector(palm - meant);
                }
                Transform piece = reloadFilters[i].transform;
                piece.SetLocalPositionAndRotation(place, turn);
                piece.localScale = scale;
            }
        }

        Vector3 Palm(Transform forearm, Transform hand)
        {
            Vector3 along = hand.position - forearm.position;
            return hand.position + (along.sqrMagnitude > 0.000001f ? along.normalized : Vector3.down) * handLength;
        }

        void SplitParts(WeaponDefinition weapon)
        {
            reloadSplit = true;
            if (reloadFilters == null)
            {
                reloadFilters = new MeshFilter[ReloadFrame.capacity];
                reloadRenderers = new MeshRenderer[ReloadFrame.capacity];
                for (int i = 0; i < ReloadFrame.capacity; i++)
                {
                    reloadFilters[i] = Instantiate(heldFilter, heldFilter.transform.parent);
                    reloadFilters[i].name = "HeldPart" + i;
                    reloadRenderers[i] = reloadFilters[i].GetComponent<MeshRenderer>();
                }
            }
            for (int i = 0; i < ReloadFrame.capacity; i++)
            {
                reloadFilters[i].sharedMesh = i < weapon.parts.Length ? weapon.parts[i].mesh : null;
                reloadRenderers[i].enabled = false;
            }
            if (weapon.viewMesh != null) heldFilter.sharedMesh = weapon.viewMesh;
        }

        void HideLooseParts()
        {
            if (reloadSplit) JoinParts();
            if (boltRenderer != null) boltRenderer.enabled = false;
        }

        void JoinParts()
        {
            reloadSplit = false;
            for (int i = 0; i < ReloadFrame.capacity; i++) reloadRenderers[i].enabled = false;
            if (heldFilter != null && heldItem != null) heldFilter.sharedMesh = heldGun != null && heldGun.worldMesh != null ? heldGun.worldMesh : heldGun != null && heldGun.boltMesh != null ? heldGun.viewMesh : heldItem.mesh;
        }
    }
}
