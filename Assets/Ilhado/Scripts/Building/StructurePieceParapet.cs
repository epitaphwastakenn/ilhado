using UnityEngine;

namespace Ilhado
{
    public partial class StructurePiece
    {
        public GameObject[] lowParts = new GameObject[0];
        public GameObject[] tallParts = new GameObject[0];

        public bool standsLow { get; private set; }

        public void SetLow(bool low)
        {
            bool dropped = low && !standsLow;
            if (standsLow == low && (lowParts.Length == 0 || lowParts[0].activeSelf == low)) return;
            standsLow = low;
            ShowParts(lowParts, tallParts, low);
            if (Game.building == null) return;
            Game.building.MarkPhysicsDirty();
            Game.building.RefreshPosts(this);
            if (dropped && IsServer) Game.building.ServerCheckLoose(transform.position, BuildingSystem.storeyHeight);
        }

        public static void ShowParts(GameObject[] lowParts, GameObject[] tallParts, bool low)
        {
            for (int i = 0; i < lowParts.Length; i++) lowParts[i].SetActive(low);
            for (int i = 0; i < tallParts.Length; i++) tallParts[i].SetActive(!low);
        }
    }
}
