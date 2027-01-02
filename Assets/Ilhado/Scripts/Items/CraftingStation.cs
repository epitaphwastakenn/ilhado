using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum CraftingStationKind : byte
    {
        Hand,
        Bench,
        WeaponBench,
        Anvil,
        Campfire,
        Oven,
        PrepTable,
        Mill,
        Churn
    }

    [NoAutoStaticsCleanup]
    public class CraftingStation : MonoBehaviour, IInteractable
    {
        public const int kindCount = 9;
        public const float useRange = 4f;
        public const float serverTolerance = 0.75f;
        public const float bodyHeight = 0.9f;

        static readonly List<CraftingStation> active = new List<CraftingStation>();
        static readonly RaycastHit[] sightHits = new RaycastHit[24];

        public CraftingStationKind kind = CraftingStationKind.Bench;
        public Vector3 workPoint = new Vector3(0f, 1.1f, 0f);
        public string ownPrompt;

        StructurePiece piece;
        CookSpot spot;

        public bool isUsable => isActiveAndEnabled && (piece == null || piece.isAlive);
        public Vector3 workPosition => transform.TransformPoint(workPoint);

        void Awake()
        {
            piece = GetComponent<StructurePiece>();
            spot = GetComponent<CookSpot>();
        }

        void OnEnable()
        {
            if (!active.Contains(this)) active.Add(this);
        }

        void OnDisable()
        {
            active.Remove(this);
        }

        public static int ReachableMask(PlayerAgent player, float tolerance)
        {
            int mask = 1 << (int)CraftingStationKind.Hand;
            if (player == null || !player.isAlive) return mask;
            for (int i = 0; i < active.Count; i++)
            {
                CraftingStation station = active[i];
                int bit = 1 << (int)station.kind;
                if ((mask & bit) == 0 && station.CanReach(player, tolerance)) mask |= bit;
            }
            return mask;
        }

        public static bool IsReachable(CraftingStationKind kind, PlayerAgent player, float tolerance)
        {
            if (kind == CraftingStationKind.Hand) return true;
            if (player == null || !player.isAlive) return false;
            for (int i = 0; i < active.Count; i++)
            {
                if (active[i].kind == kind && active[i].CanReach(player, tolerance)) return true;
            }
            return false;
        }

        public static bool TryNearest(CraftingStationKind kind, Vector3 from, float limit, out float distance)
        {
            distance = limit;
            bool found = false;
            for (int i = 0; i < active.Count; i++)
            {
                if (active[i].kind != kind || !active[i].isUsable) continue;
                float away = Vector3.Distance(active[i].workPosition, from + Vector3.up * bodyHeight);
                if (away > distance) continue;
                distance = away;
                found = true;
            }
            return found;
        }

        public bool CanReach(PlayerAgent player, float tolerance)
        {
            if (!isUsable) return false;
            float limit = useRange + tolerance;
            Vector3 target = workPosition;
            if ((player.transform.position + Vector3.up * bodyHeight - target).sqrMagnitude > limit * limit) return false;
            Vector3 eye = player.eyePosition;
            return Sees(eye, target) || Sees(eye, target + Vector3.up * 0.5f);
        }

        bool Sees(Vector3 eye, Vector3 target)
        {
            Vector3 offset = target - eye;
            int count = Physics.RaycastNonAlloc(eye, offset.normalized, sightHits, offset.magnitude, Layers.cameraBlockMask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                if (Blocks(sightHits[i].transform)) return false;
            }
            return true;
        }

        bool Blocks(Transform hit)
        {
            if (hit.IsChildOf(transform) || hit.GetComponentInParent<ResourceNode>() != null) return false;
            StructurePiece other = hit.GetComponentInParent<StructurePiece>();
            return other == null || other.kind != PieceKind.Placeable;
        }

        public string GetPrompt(PlayerAgent viewer)
        {
            if (viewer == null || !isUsable) return null;
            string usual = string.IsNullOrEmpty(ownPrompt) ? UsualPrompt() : ownPrompt;
            return spot != null && spot.IsSpawned ? spot.Prompt(usual) : usual;
        }

        string UsualPrompt()
        {
            switch (kind)
            {
                case CraftingStationKind.WeaponBench: return "[E] Usar bancada de armas";
                case CraftingStationKind.Anvil: return "[E] Usar bigorna";
                case CraftingStationKind.Campfire: return "[E] Cozinhar na fogueira";
                case CraftingStationKind.Oven: return "[E] Assar no forno";
                case CraftingStationKind.PrepTable: return "[E] Preparar comida";
                case CraftingStationKind.Mill: return "[E] Usar o moinho";
                case CraftingStationKind.Churn: return "[E] Bater manteiga";
                default: return "[E] Usar bancada de trabalho";
            }
        }

        public bool CanInteract(PlayerAgent viewer) => viewer != null && viewer.isAlive && isUsable;

        public void Interact(PlayerAgent viewer)
        {
            if (!CanInteract(viewer) || Game.ui == null) return;
            if (spot != null && spot.IsSpawned && spot.DoneSlot() >= 0)
            {
                spot.AskCollect();
                return;
            }
            if (kind == CraftingStationKind.WeaponBench && AttachmentScreen.CarriesParts(viewer)) Game.ui.OpenAttachments(this);
            else Game.ui.OpenCrafting(this);
        }

        public static string NameOf(CraftingStationKind kind)
        {
            switch (kind)
            {
                case CraftingStationKind.Bench: return "Bancada de Trabalho";
                case CraftingStationKind.WeaponBench: return "Bancada de Armas";
                case CraftingStationKind.Anvil: return "Bigorna";
                case CraftingStationKind.Campfire: return "Fogueira";
                case CraftingStationKind.Oven: return "Forno";
                case CraftingStationKind.PrepTable: return "Mesa de Preparo";
                case CraftingStationKind.Mill: return "Moinho";
                case CraftingStationKind.Churn: return "Batedeira";
                default: return "À mão";
            }
        }

        public static string Article(CraftingStationKind kind) => kind == CraftingStationKind.Oven || kind == CraftingStationKind.Mill ? "um" : "uma";

        public static string TabName(CraftingStationKind kind)
        {
            switch (kind)
            {
                case CraftingStationKind.Bench: return "Bancada";
                case CraftingStationKind.WeaponBench: return "Armas";
                case CraftingStationKind.Oven: return "Forno";
                case CraftingStationKind.PrepTable: return "Preparo";
                case CraftingStationKind.Mill: return "Moinho";
                default: return NameOf(kind);
            }
        }

        public static string ItemIdOf(CraftingStationKind kind)
        {
            switch (kind)
            {
                case CraftingStationKind.Bench: return "bancada";
                case CraftingStationKind.WeaponBench: return "bancada_armas";
                case CraftingStationKind.Anvil: return "bigorna";
                case CraftingStationKind.Campfire: return "fogueira";
                case CraftingStationKind.Oven: return "forno_barro";
                case CraftingStationKind.PrepTable: return "mesa_preparo";
                case CraftingStationKind.Mill: return "moinho_mao";
                case CraftingStationKind.Churn: return "batedeira";
                default: return null;
            }
        }

        public static SfxId SoundOf(CraftingStationKind kind)
        {
            switch (kind)
            {
                case CraftingStationKind.Bench: return SfxId.HammerHit;
                case CraftingStationKind.WeaponBench: return SfxId.BoltCycle;
                case CraftingStationKind.Anvil: return SfxId.ImpactMetal;
                case CraftingStationKind.PrepTable: return SfxId.ChopWood;
                default: return SfxId.UiConfirm;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            active.Clear();
        }
    }
}
