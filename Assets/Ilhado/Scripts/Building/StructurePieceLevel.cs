using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class StructurePiece
    {
        public const int maxLevel = 2;
        const float placePop = 0.82f;
        const float upgradePop = 0.93f;

        public GameObject[] levelParts = new GameObject[0];
        public int[] partLevels = new int[0];
        public GameObject[] upgradeFxPrefabs = new GameObject[0];
        public GameObject[] levelDebris = new GameObject[0];

        public NetworkVariable<byte> level = new NetworkVariable<byte>();

        float popFrom = placePop;

        public float fullHealth => maxHealth * LevelScale(level.Value);
        public bool hasLevels => HasLevels(kind, tier);
        public int shownLevel => level.Value + 1;
        public int repairPrice => repairCost << Mathf.Min((int)level.Value, maxLevel);

        GameObject debris => level.Value > 0 && level.Value <= levelDebris.Length ? levelDebris[level.Value - 1] : debrisPrefab;

        public static bool HasLevels(PieceKind kind, BuildTier tier) => tier == BuildTier.Metal && kind != PieceKind.Placeable && kind != PieceKind.Lock;

        public static float LevelScale(int level) => level <= 0 ? 1f : level == 1 ? 1.5f : 2f;

        public void ServerSetLevel(int target)
        {
            if (!IsServer || !isAlive || !hasLevels) return;
            target = Mathf.Clamp(target, 0, maxLevel);
            if (target == level.Value) return;
            float share = health01;
            level.Value = (byte)target;
            health.Value = Mathf.Max(1f, fullHealth * share);
        }

        public void ServerPlayUpgraded() => UpgradedFxRpc();

        public void Nudge(float amount)
        {
            if (destroyed) return;
            wobbleStart = Time.time;
            wobbleAmount = amount;
            Stir();
        }

        void WatchLevel()
        {
            level.OnValueChanged += OnLevelChanged;
            ShowLevel();
        }

        void ForgetLevel() => level.OnValueChanged -= OnLevelChanged;

        void OnLevelChanged(byte previous, byte current)
        {
            ShowLevel();
            UpdateShade(true);
            if (Game.building != null) Game.building.RefreshPosts(this);
        }

        void ShowLevel()
        {
            for (int i = 0; i < levelParts.Length && i < partLevels.Length; i++)
            {
                GameObject part = levelParts[i];
                bool shown = partLevels[i] == level.Value;
                if (part != null && part.activeSelf != shown) part.SetActive(shown);
            }
        }

        [Rpc(SendTo.ClientsAndHost)]
        void UpgradedFxRpc()
        {
            if (destroyed) return;
            popStart = Time.time;
            popFrom = upgradePop;
            Stir();
            GameObject effect = upgradeFxPrefabs.Length > 0 ? upgradeFxPrefabs[Mathf.Clamp(level.Value - 1, 0, upgradeFxPrefabs.Length - 1)] : repairFxPrefab;
            if (effect != null) Vfx.Spawn(effect, transform.position, transform.rotation);
            Sfx.PlayAt(SfxId.UpgradeMetal, center, 1f, 1f - 0.05f * level.Value);
            Sfx.PlayAt(SfxId.BuildPlace, center, 0.55f, 0.85f);
        }
    }
}
