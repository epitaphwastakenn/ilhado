using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [Flags]
    public enum FishPlace : byte
    {
        Sea = 1,
        Pond = 2,
        Both = 3
    }

    [Flags]
    public enum FishLand : byte
    {
        Island = 1,
        Tundra = 2,
        Desert = 4,
        Cavern = 8,
        Warm = 5,
        Surface = 7,
        All = 15
    }

    public readonly struct FishKind
    {
        public readonly string id;
        public readonly FishPlace place;
        public readonly FishLand land;
        public readonly float weight;
        public readonly float power;
        public readonly float depth;
        public readonly int most;

        public FishKind(string id, FishPlace place, FishLand land, float weight, float power, float depth = 0f, int most = 1)
        {
            this.id = id;
            this.place = place;
            this.land = land;
            this.weight = weight;
            this.power = power;
            this.depth = depth;
            this.most = most;
        }
    }

    [NoAutoStaticsCleanup]
    public static class FishBook
    {
        public const string rodId = "vara_pesca";
        public const string bootId = "bota_velha";
        public const string commonId = "peixe";

        public static readonly FishKind[] all =
        {
            new FishKind("sardinha", FishPlace.Sea, FishLand.Warm, 30f, 0.08f),
            new FishKind("peixe", FishPlace.Both, FishLand.All, 22f, 0.15f),
            new FishKind("tilapia", FishPlace.Pond, FishLand.Warm, 34f, 0.2f),
            new FishKind("truta", FishPlace.Both, FishLand.Tundra, 32f, 0.22f),
            new FishKind("robalo", FishPlace.Sea, FishLand.Warm, 13f, 0.45f),
            new FishKind("tucunare", FishPlace.Pond, FishLand.Warm, 13f, 0.5f),
            new FishKind("salmao", FishPlace.Both, FishLand.Tundra, 13f, 0.55f),
            new FishKind("baiacu", FishPlace.Sea, FishLand.Warm, 7f, 0.3f),
            new FishKind("atum", FishPlace.Sea, FishLand.Surface, 5f, 1f, 3.5f),
            new FishKind("bagre_cego", FishPlace.Both, FishLand.Cavern, 34f, 0.25f),
            new FishKind("peixe_lume", FishPlace.Both, FishLand.Cavern, 8f, 0.7f),
            new FishKind("peixe_ouro", FishPlace.Both, FishLand.All, 0.6f, 0.9f),
            new FishKind(bootId, FishPlace.Both, FishLand.All, 4f, 0.05f),
            new FishKind("corda", FishPlace.Both, FishLand.All, 2f, 0.05f, 0f, 2),
            new FishKind("metal", FishPlace.Both, FishLand.All, 3f, 0.05f, 0f, 4),
            new FishKind(TreasureSystem.itemId, FishPlace.Sea, FishLand.Island, 1f, 0.1f)
        };

        public static FishLand LandOf(Biome biome) => biome == Biome.Tundra ? FishLand.Tundra : biome == Biome.Desert ? FishLand.Desert : biome == Biome.Cavern ? FishLand.Cavern : FishLand.Island;

        public static bool Bites(in FishKind kind, FishPlace place, FishLand land, float depth) => (kind.place & place) != 0 && (kind.land & land) != 0 && depth >= kind.depth;

        public static int Roll(FishPlace place, FishLand land, float depth, float dice)
        {
            float total = 0f;
            for (int i = 0; i < all.Length; i++) if (Bites(all[i], place, land, depth)) total += all[i].weight;
            float left = Mathf.Clamp01(dice) * total;
            int last = 1;
            for (int i = 0; i < all.Length; i++)
            {
                if (!Bites(all[i], place, land, depth)) continue;
                last = i;
                left -= all[i].weight;
                if (left <= 0f) return i;
            }
            return last;
        }

        public static int IndexOf(string id)
        {
            for (int i = 0; i < all.Length; i++) if (all[i].id == id) return i;
            return -1;
        }

        public static FishPlace PlaceAt(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            TerrainShape shape = terrain != null ? terrain.shape : null;
            if (shape == null) return FishPlace.Sea;
            for (int i = 0; i < shape.pondCount; i++)
            {
                TerrainPond pond = shape.Pond(i);
                if (!pond.frozen && (pond.center - new Vector2(spot.x, spot.z)).sqrMagnitude < pond.radius * pond.radius * 1.7f) return FishPlace.Pond;
            }
            return FishPlace.Sea;
        }
    }
}
