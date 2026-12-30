using UnityEngine;

namespace Ilhado
{
    public sealed class TreasureMark : MonoBehaviour, IInteractable
    {
        public Transform mound;
        public Transform planks;
        public Transform hole;
        public Collider zone;

        [System.NonSerialized] public ushort id;

        float shown;
        float wanted;
        float sent;
        float swing;
        bool digging;
        bool mine;

        public bool isDigging => digging;

        public void Place(TreasurePitState state, bool holdsMap)
        {
            id = state.id;
            mine = holdsMap;
            wanted = state.dug / 100f;
            if (zone.enabled != holdsMap) zone.enabled = holdsMap;
            if (transform.position == state.position) return;
            Vector3 position = state.position;
            transform.SetPositionAndRotation(position, TreasureSpots.Lean(position) * Quaternion.Euler(0f, state.yaw, 0f));
            shown = wanted;
            Pose();
            Game.terrain.ClearDecor(position);
        }

        void Update()
        {
            TickDig();
            if (Mathf.Approximately(shown, wanted)) return;
            shown = Mathf.MoveTowards(shown, wanted, Time.deltaTime * 0.7f);
            Pose();
        }

        void Pose()
        {
            float off = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.04f, 0.22f, shown));
            planks.localPosition = new Vector3(1.15f * off, -0.12f * off + Mathf.Sin(off * Mathf.PI) * 0.4f, 0.25f * off);
            planks.localRotation = Quaternion.Euler(0f, off * 70f, -9f * off);
            float left = 1f - Mathf.InverseLerp(0.1f, 1f, shown);
            mound.localScale = new Vector3(1f, Mathf.Lerp(0.35f, 1f, left), 1f);
            float open = Mathf.InverseLerp(0.06f, 0.9f, shown);
            hole.gameObject.SetActive(open > 0f);
            hole.localScale = new Vector3(Mathf.Lerp(0.6f, 1f, open), Mathf.Lerp(0.15f, 1f, open), Mathf.Lerp(0.6f, 1f, open));
        }

        void TickDig()
        {
            if (!digging) return;
            PlayerAgent local = Game.localPlayer;
            bool held = mine && local != null && local.isAlive && GameInput.gameplayEnabled && (GameInput.RawHeld(GameButton.Interact)) && (local.transform.position - transform.position).sqrMagnitude < TreasureSystem.digReach * TreasureSystem.digReach;
            if (!held)
            {
                digging = false;
                return;
            }
            if (Time.time >= swing)
            {
                swing = Time.time + TreasureSystem.strokeSeconds;
                if (local.weapon != null) local.weapon.DigStroke();
            }
            if (Time.time < sent) return;
            sent = Time.time + TreasureSystem.digBeat;
            TreasureSystem.instance.DigRpc(id);
        }

        public string GetPrompt(PlayerAgent viewer) => !mine ? null : digging || wanted > 0f ? "[E] Segure para cavar   " + Mathf.RoundToInt(wanted * 100f) + "%" : "[E] Segure para cavar";

        public bool CanInteract(PlayerAgent viewer) => mine && viewer != null && viewer.isAlive && TreasureSystem.instance != null;

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer)) return;
            digging = true;
        }
    }
}
