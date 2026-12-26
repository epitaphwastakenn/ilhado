using UnityEngine;

namespace Ilhado
{
    public static class Layers
    {
        public const int pane = 2;
        public const int ui = 5;
        public const int world = 8;
        public const int enemy = 9;
        public const int viewModel = 10;
        public const int player = 11;
        public const int structure = 12;
        public const int item = 13;
        public const int boss = 14;
        public const int vehicle = 15;
        public const int vehicleHull = 16;
        public const int stage = 17;

        public const int defaultMask = 1;
        public const int worldMask = 1 << world;
        public const int enemyMask = 1 << enemy;
        public const int viewModelMask = 1 << viewModel;
        public const int playerMask = 1 << player;
        public const int structureMask = 1 << structure;
        public const int itemMask = 1 << item;
        public const int bossMask = 1 << boss;
        public const int vehicleMask = 1 << vehicle;
        public const int vehicleHullMask = 1 << vehicleHull;
        public const int groundMask = defaultMask | worldMask | structureMask;
        public const int shootMask = defaultMask | worldMask | enemyMask | playerMask | structureMask | bossMask | vehicleHullMask;
        public const int interactMask = defaultMask | worldMask | structureMask | itemMask | enemyMask | vehicleHullMask;
        public const int buildBlockMask = defaultMask | worldMask | structureMask | playerMask | enemyMask | bossMask | vehicleHullMask;
        public const int cameraBlockMask = defaultMask | worldMask | structureMask;

        public static void Spread(Transform root, int layer)
        {
            foreach (Transform part in root.GetComponentsInChildren<Transform>(true)) part.gameObject.layer = layer;
        }

        public static string NameOf(int layer)
        {
            switch (layer)
            {
                case world: return "World";
                case enemy: return "Enemy";
                case viewModel: return "ViewModel";
                case player: return "Player";
                case structure: return "Structure";
                case item: return "Item";
                case boss: return "Boss";
                case vehicle: return "Vehicle";
                case vehicleHull: return "VehicleHull";
                case stage: return "Stage";
                default: return null;
            }
        }
    }
}
