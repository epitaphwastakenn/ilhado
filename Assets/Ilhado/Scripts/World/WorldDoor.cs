using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class WorldDoor : MonoBehaviour, IInteractable, IDamageable
    {
        struct Leaf
        {
            public Transform pivot;
            public BoxCollider box;
            public Renderer renderer;
            public Quaternion closed;
            public float angle;
        }

        const float swingTime = 0.32f;
        const float shakeTime = 0.22f;

        readonly List<Leaf> leaves = new List<Leaf>(2);
        float swing;
        float shakeStart = -1f;
        float shakeAmount;
        Transform[] shown;
        float sway;
        bool easing;
        float askedAt = -10f;
        float passUntil;
        Collider[] boxes;
        readonly DoorPass pass = new DoorPass();

        public PoiDoorway doorway { get; private set; }
        public int id => doorway.id;
        public byte state { get; private set; }
        public bool isOpen => state == WorldDoors.opened;
        public bool isBroken => state == WorldDoors.broken;
        public bool isAlive => state != WorldDoors.broken;
        public Vector3 center => doorway.position + Vector3.up * (doorway.height * 0.5f);
        public int leafCount => leaves.Count;

        public void AddLeaf(Transform pivot, BoxCollider box, Renderer renderer, float angle)
        {
            leaves.Add(new Leaf { pivot = pivot, box = box, renderer = renderer, closed = pivot.localRotation, angle = angle });
        }

        public void Setup(PoiDoorway source)
        {
            doorway = source;
            state = WorldDoors.closed;
            swing = 0f;
            enabled = false;
        }

        public Transform Pivot(int leaf) => leaves[leaf].pivot;

        public BoxCollider Box(int leaf) => leaves[leaf].box;

        public void SetState(byte next, bool instant)
        {
            if (next == state && !instant) return;
            Undouble();
            pass.End();
            passUntil = !instant && next == WorldDoors.opened && Time.time - askedAt < DoorPass.askWindow ? Time.time + DoorPass.openerSeconds : 0f;
            byte previous = state;
            state = next;
            shakeStart = -1f;
            bool broken = next == WorldDoors.broken;
            for (int i = 0; i < leaves.Count; i++)
            {
                leaves[i].renderer.enabled = !broken;
                leaves[i].box.enabled = !broken && instant;
            }
            if (broken || instant)
            {
                swing = next == WorldDoors.opened ? 1f : 0f;
                Pose(0f);
                enabled = false;
                MarkMoved();
                if (broken && !instant) WorldDoors.PlayBreak(this);
                return;
            }
            enabled = true;
            if (previous != WorldDoors.broken) Sfx.PlayAt(next == WorldDoors.opened ? SfxId.DoorOpen : SfxId.DoorClose, center);
        }

        public void Sway(float share)
        {
            if (shown == null && (share <= 0f || enabled || state != WorldDoors.closed)) return;
            if (shown == null) Double();
            easing = false;
            sway = Mathf.Clamp01(share);
            Show();
        }

        public void Unsway()
        {
            if (shown == null) return;
            easing = true;
            enabled = true;
        }

        public void SwayCorners(List<Vector3> into)
        {
            for (int i = 0; i < leaves.Count; i++)
            {
                Leaf leaf = leaves[i];
                Vector3 local = leaf.box.transform.localPosition;
                for (int k = 0; k < 4; k++)
                {
                    Quaternion turn = leaf.pivot.parent.rotation * leaf.closed * Quaternion.Euler(0f, leaf.angle * (k >> 1), 0f);
                    into.Add(leaf.pivot.position + turn * new Vector3(local.x * 2f, local.y * 2f * (k & 1), 0f));
                }
            }
        }

        void Double()
        {
            shown = new Transform[leaves.Count];
            for (int i = 0; i < leaves.Count; i++)
            {
                Leaf leaf = leaves[i];
                var pivot = new GameObject("Folha");
                pivot.transform.SetParent(leaf.pivot.parent, false);
                pivot.transform.SetLocalPositionAndRotation(leaf.pivot.localPosition, leaf.closed);
                var panel = new GameObject("Folha") { layer = leaf.box.gameObject.layer };
                panel.transform.SetParent(pivot.transform, false);
                panel.transform.SetLocalPositionAndRotation(leaf.box.transform.localPosition, leaf.box.transform.localRotation);
                panel.AddComponent<MeshFilter>().sharedMesh = leaf.box.GetComponent<MeshFilter>().sharedMesh;
                panel.AddComponent<MeshRenderer>().sharedMaterial = leaf.renderer.sharedMaterial;
                leaf.renderer.enabled = false;
                shown[i] = pivot.transform;
            }
        }

        void Show()
        {
            float eased = sway * sway * (3f - 2f * sway);
            for (int i = 0; i < shown.Length; i++) shown[i].localRotation = leaves[i].closed * Quaternion.Euler(0f, leaves[i].angle * eased, 0f);
        }

        void Undouble()
        {
            if (shown == null) return;
            for (int i = 0; i < shown.Length; i++)
            {
                Destroy(shown[i].gameObject);
                leaves[i].renderer.enabled = !isBroken;
            }
            shown = null;
            easing = false;
            sway = 0f;
        }

        public void Shake(float amount)
        {
            if (isBroken) return;
            shakeStart = Time.time;
            shakeAmount = Mathf.Clamp(amount, 0.4f, 4f);
            enabled = true;
        }

        void Update()
        {
            if (easing)
            {
                sway = Mathf.MoveTowards(sway, 0f, Time.deltaTime / 1.1f);
                Show();
                if (sway > 0f) return;
                Undouble();
            }
            float goal = state == WorldDoors.opened ? 1f : 0f;
            bool moving = !Mathf.Approximately(swing, goal);
            if (moving) swing = Mathf.MoveTowards(swing, goal, Time.deltaTime / swingTime);
            float shake = 0f;
            if (shakeStart >= 0f)
            {
                float age = (Time.time - shakeStart) / shakeTime;
                if (age >= 1f) shakeStart = -1f;
                else shake = Mathf.Sin(age * 24f) * (1f - age) * shakeAmount;
            }
            Pose(shake);
            if (!Mathf.Approximately(swing, goal)) return;
            pass.Tick(false);
            if (!isBroken && leaves.Count > 0 && !leaves[0].box.enabled)
            {
                if (Occupied()) return;
                for (int i = 0; i < leaves.Count; i++) leaves[i].box.enabled = true;
                if (Time.time < passUntil) pass.Begin(Boxes(), passUntil - Time.time);
                MarkMoved();
            }
            if (shakeStart < 0f && !pass.isActive) enabled = false;
        }

        Collider[] Boxes()
        {
            if (boxes != null && boxes.Length == leaves.Count) return boxes;
            boxes = new Collider[leaves.Count];
            for (int i = 0; i < boxes.Length; i++) boxes[i] = leaves[i].box;
            return boxes;
        }

        void OnDestroy() => pass.End();

        bool Occupied()
        {
            for (int i = 0; i < leaves.Count; i++)
            {
                BoxCollider box = leaves[i].box;
                if (Physics.CheckBox(box.transform.position, box.size * 0.5f, box.transform.rotation, Layers.playerMask | Layers.enemyMask, QueryTriggerInteraction.Ignore)) return true;
            }
            return false;
        }

        static void MarkMoved()
        {
            if (Game.building != null) Game.building.MarkPhysicsDirty();
        }

        void Pose(float shake)
        {
            float eased = swing * swing * (3f - 2f * swing);
            for (int i = 0; i < leaves.Count; i++) leaves[i].pivot.localRotation = leaves[i].closed * Quaternion.Euler(0f, leaves[i].angle * eased + shake, 0f);
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || isBroken || doorway.barred && isOpen) return null;
            if (doorway.barred) return doorway.Shuts(viewer.transform.position) ? "Trancada por dentro" : "[E] Tirar a tranca";
            return isOpen ? "[E] Fechar porta" : "[E] Abrir porta";
        }

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && !isBroken && WorldDoors.instance != null && WorldDoors.instance.Has(id);

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer) || doorway.barred && (isOpen || doorway.Shuts(viewer.transform.position))) return;
            askedAt = Time.time;
            WorldDoors.instance.RequestToggleRpc((ushort)id);
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (WorldDoors.instance != null) WorldDoors.instance.ServerDamage(this, info);
        }
    }
}
