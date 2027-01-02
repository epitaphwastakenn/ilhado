using UnityEngine;

namespace Ilhado
{
    public class PlayerInteractor : MonoBehaviour
    {
        public float range = 3f;
        public float thirdPersonRange = 3.5f;
        public float proximityRadius = 0.8f;
        public float proximityMinDot = 0.5f;
        public float promptRefresh = 0.2f;

        const float mountedReach = 1.6f;
        const float gateReach = 1.7f;
        const float lampMinDot = 0.93f;

        public IInteractable current { get; private set; }
        public string currentPrompt { get; private set; }
        public bool canInteract { get; private set; }

        PlayerAgent agent;
        readonly RaycastHit[] hits = new RaycastHit[16];
        readonly Collider[] nearby = new Collider[48];
        Collider lastCollider;
        IInteractable lastInteractable;
        float promptTimer;

        void Awake()
        {
            agent = GetComponent<PlayerAgent>();
        }

        void OnDisable()
        {
            Clear();
        }

        void Update()
        {
            if (!CanUse())
            {
                Clear();
                if (agent != null && agent.IsSpawned && agent.IsOwner && agent.isAlive && agent.seat != null) currentPrompt = agent.seat.standPrompt;
                return;
            }
            IInteractable target = FindTarget();
            if (target == null)
            {
                Clear();
                currentPrompt = PlayerInventory.ServeHint(agent);
                return;
            }
            promptTimer -= Time.deltaTime;
            if (!ReferenceEquals(target, current) || promptTimer <= 0f)
            {
                current = target;
                promptTimer = promptRefresh;
                canInteract = SafeCanInteract(target);
                currentPrompt = target.GetPrompt(agent);
            }
            if (canInteract && GameInput.interactPressed)
            {
                target.Interact(agent);
                promptTimer = 0f;
            }
        }

        void Clear()
        {
            current = null;
            currentPrompt = null;
            canInteract = false;
            promptTimer = 0f;
        }

        bool CanUse()
        {
            if (agent == null || !agent.IsSpawned || !agent.IsOwner || !agent.isAlive) return false;
            if (agent.motor != null && !agent.motor.isPlaced || agent.seat != null && agent.seat.isBusy && !agent.seat.isMounted) return false;
            return agent.cameraRig != null && agent.cameraRig.isActive && GameInput.gameplayEnabled;
        }

        bool SafeCanInteract(IInteractable target)
        {
            if (target is Object unityObject && unityObject == null) return false;
            return target.CanInteract(agent);
        }

        IInteractable FindTarget()
        {
            PlayerCameraRig rig = agent.cameraRig;
            Ray ray = rig.AimRay();
            Vector3 eye = rig.eyePosition;
            bool mounted = agent.seat != null && agent.seat.isMounted;
            float limit = (rig.isThirdPerson ? thirdPersonRange : range) + (mounted ? mountedReach : 0f);
            float maxDistance = limit;
            if (rig.isThirdPerson)
            {
                float along = Vector3.Dot(eye - ray.origin, ray.direction);
                maxDistance = Mathf.Max(0.5f, along + limit);
            }
            int count = Physics.RaycastNonAlloc(ray, hits, maxDistance, Layers.interactMask, QueryTriggerInteraction.Collide);
            SortHits(count);
            Transform self = agent.transform;
            for (int i = 0; i < count; i++)
            {
                Collider hitCollider = hits[i].collider;
                if (hitCollider == null || hitCollider.transform.IsChildOf(self)) continue;
                if ((hits[i].point - eye).sqrMagnitude > limit * limit)
                {
                    if (hitCollider.isTrigger) continue;
                    break;
                }
                IInteractable interactable = Resolve(hitCollider);
                if (mounted && !(interactable is Door || interactable is WorldDoor)) interactable = null;
                if (interactable != null && !BehindGlass(interactable, eye, hits[i].point) && (Pointed(interactable, eye, hits[i].point, hitCollider) || InteractSight.Reaches(eye, interactable))) return interactable;
                if (!hitCollider.isTrigger) break;
            }
            if (mounted) return GateAhead(ray.direction);
            IInteractable near = FindNearby(eye, ray.direction);
            if (near != null) return near;
            IInteractable parcel = FamilyDelivery.Beneath(agent.transform.position);
            return parcel != null ? parcel : BoatOrder.Offer(agent, ray);
        }

        IInteractable GateAhead(Vector3 forward)
        {
            if (forward.y > 0.1f) return null;
            Vector3 flat = new Vector3(forward.x, 0f, forward.z).normalized;
            int count = Physics.OverlapSphereNonAlloc(agent.transform.position + Vector3.up + flat * gateReach, gateReach, nearby, Layers.structureMask | Layers.worldMask, QueryTriggerInteraction.Collide);
            IInteractable best = null;
            float limit = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                IInteractable found = nearby[i] != null ? nearby[i].GetComponentInParent<IInteractable>() : null;
                if (!(found is Door || found is WorldDoor)) continue;
                float away = (nearby[i].bounds.center - agent.transform.position).sqrMagnitude;
                if (away >= limit) continue;
                limit = away;
                best = found;
            }
            return best;
        }

        IInteractable FindNearby(Vector3 origin, Vector3 forward)
        {
            float radius = Mathf.Max(0.05f, proximityRadius);
            int count = Physics.OverlapSphereNonAlloc(origin + forward * radius, radius, nearby, Layers.interactMask, QueryTriggerInteraction.Collide);
            IInteractable best = null;
            IInteractable walled = null;
            float bestScore = proximityMinDot;
            Transform self = agent.transform;
            for (int i = 0; i < count; i++)
            {
                Collider nearbyCollider = nearby[i];
                if (nearbyCollider == null || nearbyCollider.transform.IsChildOf(self)) continue;
                IInteractable interactable = Resolve(nearbyCollider);
                if (interactable == null || ReferenceEquals(interactable, walled)) continue;
                Vector3 toTarget = nearbyCollider.bounds.center - origin;
                float score = toTarget.sqrMagnitude < 0.0001f ? 1f : Vector3.Dot(toTarget.normalized, forward);
                if (score <= bestScore || ((interactable is BaseLight || interactable is FurnitureUse) && score < lampMinDot)) continue;
                if (BehindGlass(interactable, origin, nearbyCollider.bounds.center) || !InteractSight.Reaches(origin, interactable))
                {
                    walled = interactable;
                    continue;
                }
                bestScore = score;
                best = interactable;
            }
            return best;
        }

        static bool BehindGlass(IInteractable interactable, Vector3 eye, Vector3 point)
        {
            if (!(interactable is GroundLootView || interactable is WorldItem)) return false;
            return GroundLoot.GlassBetween(eye, point) || GroundLoot.BehindGlass(eye, ((Component)interactable).transform.position);
        }

        static bool Pointed(IInteractable interactable, Vector3 eye, Vector3 point, Collider hit) => !(interactable is ContainerBase || interactable is GroundLootView || interactable is SecretPaper || interactable is WorldItem) && InteractSight.ReachesPoint(eye, interactable, point, hit.bounds.center);

        IInteractable Resolve(Collider hitCollider)
        {
            if (hitCollider == lastCollider && lastInteractable != null && !(lastInteractable is Object cached && cached == null)) return lastInteractable;
            lastCollider = hitCollider;
            lastInteractable = hitCollider.GetComponentInParent<IInteractable>();
            return lastInteractable;
        }

        void SortHits(int count)
        {
            for (int i = 1; i < count; i++)
            {
                RaycastHit hit = hits[i];
                int j = i - 1;
                while (j >= 0 && hits[j].distance > hit.distance)
                {
                    hits[j + 1] = hits[j];
                    j--;
                }
                hits[j + 1] = hit;
            }
        }
    }
}
