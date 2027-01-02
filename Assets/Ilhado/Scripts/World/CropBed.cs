using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public class CropBed : MonoBehaviour
    {
        static readonly List<CropBed> beds = new List<CropBed>();

        public Vector2Int tiles = new Vector2Int(2, 1);
        public float soilHeight = 0.3f;

        StructurePiece piece;

        public static IReadOnlyList<CropBed> all => beds;
        public int count => Mathf.Max(1, tiles.x) * Mathf.Max(1, tiles.y);
        public bool isPlaced => piece == null || piece.IsSpawned && piece.isAlive;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => beds.Clear();

        void Awake() => piece = GetComponentInParent<StructurePiece>();

        void OnEnable() => beds.Add(this);

        void OnDisable() => beds.Remove(this);

        public Vector3 Spot(int index)
        {
            int wide = Mathf.Max(1, tiles.x);
            int deep = Mathf.Max(1, tiles.y);
            var local = new Vector3((index % wide - (wide - 1) * 0.5f) * CropBook.tileSize, soilHeight, (index / wide - (deep - 1) * 0.5f) * CropBook.tileSize);
            return transform.position + transform.rotation * local;
        }
    }
}
