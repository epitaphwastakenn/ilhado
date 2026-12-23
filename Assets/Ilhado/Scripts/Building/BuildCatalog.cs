using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class BuildPiece
    {
        public string id;
        public string displayName;
        public PieceKind kind;
        public BuildTier tier;
        public GameObject prefab;
        public Ingredient[] cost = new Ingredient[0];
        public float maxHealth = 400f;
        public Sprite icon;
        public GameObject ghostPrefab;
        public ItemDefinition item;
        [TextArea] public string description;
        public MountKind mount;
        public BuildGroup group;

        public bool isPlaceable => kind == PieceKind.Placeable;
        public bool isGridPiece => kind != PieceKind.Placeable;
    }

    [CreateAssetMenu(menuName = "Ilhado/Build Catalog")]
    public class BuildCatalog : ScriptableObject
    {
        public BuildPiece[] pieces = new BuildPiece[0];
        public Material ghostValidMaterial;
        public Material ghostInvalidMaterial;

        Dictionary<string, int> lookup;

        public int count => pieces != null ? pieces.Length : 0;

        void OnEnable() => lookup = null;

        public BuildPiece Get(int index)
        {
            if (pieces == null || index < 0 || index >= pieces.Length) return null;
            return pieces[index];
        }

        public int IndexOf(string id)
        {
            if (string.IsNullOrEmpty(id) || pieces == null) return -1;
            if (lookup == null || lookup.Count == 0) RebuildLookup();
            return lookup.TryGetValue(id, out int index) ? index : -1;
        }

        public int IndexOf(BuildPiece piece)
        {
            if (piece == null || pieces == null) return -1;
            for (int i = 0; i < pieces.Length; i++)
            {
                if (pieces[i] == piece) return i;
            }
            return -1;
        }

        public BuildPiece Find(string id) => Get(IndexOf(id));

        public int IndexOfItem(ItemDefinition item)
        {
            if (item == null || string.IsNullOrEmpty(item.placeKey)) return -1;
            return IndexOf(item.placeKey);
        }

        public void RebuildLookup()
        {
            if (lookup == null) lookup = new Dictionary<string, int>();
            lookup.Clear();
            if (pieces == null) return;
            for (int i = 0; i < pieces.Length; i++)
            {
                BuildPiece piece = pieces[i];
                if (piece == null || string.IsNullOrEmpty(piece.id) || lookup.ContainsKey(piece.id)) continue;
                lookup.Add(piece.id, i);
            }
        }
    }
}
