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

        public void Shake(float amount)
        {
            if (isBroken) return;
            shakeStart = Time.time;
            shakeAmount = Mathf.Clamp(amount, 0.4f, 4f);
            enabled = true;
        }

        void Update()
        {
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
            if (!isBroken && leaves.Count > 0 && !leaves[0].box.enabled)
            {
                if (Occupied()) return;
                for (int i = 0; i < leaves.Count; i++) leaves[i].box.enabled = true;
                MarkMoved();
            }
            if (shakeStart < 0f) enabled = false;
        }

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
            if (viewer == null || isBroken) return null;
            return isOpen ? "[E] Fechar porta" : "[E] Abrir porta";
        }

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && !isBroken && WorldDoors.instance != null && WorldDoors.instance.Has(id);

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            WorldDoors.instance.RequestToggleRpc((ushort)id);
        }

        public void ApplyDamage(DamageInfo info)
        {
            if (WorldDoors.instance != null) WorldDoors.instance.ServerDamage(this, info);
        }
    }
}
