using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public static class PoiAbismo
    {
        const string patrolCar = "viatura";
        static readonly Swatch[] carPaints = { Swatch.MetalPlate, Swatch.ClothYellow, Swatch.ClothBlue, Swatch.ClothRed, Swatch.ClothGreen, Swatch.White };
        const int deepest = 4;
        const float lightReach = 15f;
        const float torchStrength = 8f;
        const float fireStrength = 11f;
        const float hangingLift = 30f;
        const float hangingRoof = 30f;

        public static IEnumerator<LoadPause> Steps(PoiBuild b, PoiSite site, PoiGenerator owner, GameObject[] variants)
        {
            GameObject piece = AbismoLibrary.Choose(site.layout, site.seed, b.terrain.shape.cavernMirrored);
            yield return LoadPause.Run(Furnish(b, owner, piece, site.info.position, site.yaw, 0));
            b.Frame(site.info.position, site.yaw);
        }

        public static IEnumerator<LoadPause> Raise(PoiBuild b, PoiSite site, PoiGenerator owner)
        {
            PoiLayouts.Home(b, site);
            yield return LoadPause.Run(Furnish(b, owner, AbismoLibrary.PieceFor(site.piece), site.info.position, site.yaw, 0));
            b.Frame(site.info.position, site.yaw);
        }

        public static IEnumerator<LoadPause> Furnish(PoiBuild b, PoiGenerator owner, GameObject prefab, Vector3 position, float yaw, int depth)
        {
            yield return LoadPause.Run(AbismoPack.Ready(prefab));
            b.Frame(position, yaw);
            GameObject instance = b.Place(prefab, Vector3.zero, 0f);
            AbismoSet set = instance != null ? instance.GetComponent<AbismoSet>() : null;
            if (set == null) yield break;
            yield return LoadPause.slice;
            AbismoPlaces.raised++;
            AbismoPlaces.stands.Add(new AbismoStand { id = set.id, set = set, position = position, yaw = yaw, poi = b.poiIndex });
            if (Hanging(b.terrain, position)) Unshade(instance);
            Skins(set);
            foreach (PoiLamp lamp in instance.GetComponentsInChildren<PoiLamp>(true)) lamp.Belong(0f, 0f);
            for (int i = 0; i < set.earth.Length; i++) b.terrain.LayEarth(set.earth[i]);
            Loot(b, owner, set);
            for (int i = 0; i < set.leaves.Length; i++) Hang(b, owner, set.leaves[i]);
            for (int i = 0; i < set.posts.Length; i++)
            {
                AbismoSet.Spot post = set.posts[i];
                AbismoPlaces.posts.Add(new AbismoPost { enemyId = PieceLocals.Enemy(owner.plannedMap, post.kind, i), position = b.World(post.position), yaw = b.yaw + post.yaw, leash = post.size.x > 0.5f ? post.size.x : 24f, sturdy = post.size.y, poi = b.poiIndex });
            }
            for (int i = 0; i < set.papers.Length; i++)
            {
                AbismoSet.Spot paper = set.papers[i];
                AbismoPlaces.papers.Add(new SecretPlace { tone = paper.kind, position = b.World(paper.position), yaw = b.yaw + paper.yaw, stand = paper.size.x });
            }
            for (int i = 0; i < set.torches.Length; i++) Torch(b, owner, set.torches[i]);
            for (int i = 0; i < set.fires.Length; i++) Fire(b, owner, set.fires[i]);
            for (int i = 0; i < set.banners.Length; i++) BannerCloth.Hang(b.root, b.World(set.banners[i].position), b.yaw + set.banners[i].yaw, set.banners[i].kind, set.banners[i].size, owner.material);
            for (int i = 0; i < set.traders.Length; i++)
            {
                if (set.traders[i].kind == "mar") owner.AddTrader(b.World(set.traders[i].position), b.yaw + set.traders[i].yaw);
                else owner.SetTraderSpot(b.World(set.traders[i].position), b.yaw + set.traders[i].yaw);
            }
            PieceLocals.Bring(b, owner, set, instance);
            for (int i = 0; i < set.solids.Length; i++) b.Obstacle(set.solids[i].position, set.solids[i].size.x);
            for (int i = 0; i < set.marks.Length; i++) Mark(b, set.marks[i]);
            for (int i = 0; i < set.hums.Length; i++) Hum(b, set.hums[i]);
            for (int i = 0; i < set.vehicles.Length; i++) Vehicle(b, owner, set.vehicles[i], i);
            for (int i = 0; i < set.pockets.Length; i++) AirPockets.Add(b.World(set.pockets[i].position), b.yaw + set.pockets[i].yaw, set.pockets[i].size);
            for (int i = 0; i < set.movers.Length; i++) Mover(b, set.movers[i]);
            for (int i = 0; i < set.lifts.Length; i++) if (!string.IsNullOrEmpty(set.lifts[i].kind)) Lift(b, set.lifts[i]);
            for (int i = 0; i < set.smokes.Length; i++) AbismoSmoke.Add(b.root, b.World(set.smokes[i].position), Mathf.Max(0.4f, set.smokes[i].size.x), Mathf.Max(3f, set.smokes[i].size.y) * (set.smokes[i].kind == "neve" ? -1f : 1f));
            AbismoWaters.Raise(b, set);
            yield return LoadPause.slice;
            if (depth >= deepest) yield break;
            for (int i = 0; i < set.lifts.Length; i++)
            {
                if (!string.IsNullOrEmpty(set.lifts[i].kind)) continue;
                b.Frame(position, yaw);
                yield return LoadPause.Run(AbismoLift.Raise(b, owner, set.lifts[i], depth));
            }
            for (int i = 0; i < set.pieces.Length; i++) AbismoPack.Begin(Child(b, set, i));
            for (int i = 0; i < set.pieces.Length; i++)
            {
                AbismoSet.Spot child = set.pieces[i];
                GameObject chosen = Child(b, set, i);
                if (chosen == null) continue;
                b.Frame(position, yaw);
                Vector3 place = b.World(child.position);
                if (child.size.x > 0.5f)
                {
                    place.y = b.terrain.GetHeight(place.x, place.z) + TerrainGenerator.pieceSettle;
                    if (b.terrain.shape.NearStream(place.x, place.z, 7f)) place.y = Mathf.Min(place.y, Mathf.Min(Mathf.Min(b.terrain.GetHeight(place.x + 3f, place.z), b.terrain.GetHeight(place.x - 3f, place.z)), Mathf.Min(b.terrain.GetHeight(place.x, place.z + 3f), b.terrain.GetHeight(place.x, place.z - 3f))));
                }
                yield return LoadPause.Run(Furnish(b, owner, chosen, place, yaw + child.yaw, depth + 1));
            }
            b.Frame(position, yaw);
        }

        static GameObject Child(PoiBuild b, AbismoSet set, int order)
        {
            GameObject[] variants = AbismoLibrary.Variants(set.pieces[order].kind);
            if (variants.Length == 0) return null;
            GameObject chosen = variants[Mathf.Abs(WorldNoise.Combine(b.poiIndex * 31 + 7, order)) % variants.Length];
            GameObject twin = set.name.Contains(AbismoLibrary.mirrorSuffix) ? AbismoLibrary.PieceFor(chosen.name + AbismoLibrary.mirrorSuffix) : null;
            return twin != null ? twin : chosen;
        }

        public static bool Hanging(TerrainGenerator terrain, Vector3 position)
        {
            if (terrain == null || !terrain.hasCeiling) return false;
            float ground = Mathf.Max(terrain.GetHeight(position.x, position.z), terrain.seaLevel);
            return position.y - ground > hangingLift && terrain.CeilingAt(position.x, position.z) - position.y < hangingRoof;
        }

        public static void Unshade(GameObject piece)
        {
            foreach (Renderer shown in piece.GetComponentsInChildren<Renderer>(true)) shown.shadowCastingMode = ShadowCastingMode.Off;
        }

        static Transform Loose(PoiBuild b, AbismoSet.Spot spot)
        {
            GameObject prefab = AbismoLibrary.PieceFor(spot.kind);
            GameObject instance = prefab != null ? b.Place(prefab, spot.position, spot.yaw) : null;
            if (instance == null) return null;
            var set = instance.GetComponent<AbismoSet>();
            foreach (AbismoSet.Skin skin in set.skins)
            {
                if (skin.layer == AbismoSet.farLayer) continue;
                Bounds room = skin.renderer.bounds;
                room.Expand(2f);
                if (skin.layer == AbismoSet.nearLayer)
                {
                    AbismoReach.AddPair(skin.renderer, FarOf(set, skin), room);
                    continue;
                }
                AbismoReach.Add(skin.renderer, room, skin.layer == AbismoSet.furnitureLayer ? AbismoReach.furnitureReach : AbismoReach.detailReach * (skin.layer == AbismoSet.shellLayer ? 3f : 1f));
            }
            return instance.transform;
        }

        static void Lift(PoiBuild b, AbismoSet.Spot spot)
        {
            Transform cage = Loose(b, spot);
            if (cage != null) CastleLift.Raise(cage, spot.size.x, spot.size.z);
        }

        static void Mover(PoiBuild b, AbismoSet.Spot spot)
        {
            Transform whole = Loose(b, spot);
            if (whole == null) return;
            Transform moving = new GameObject("Movel").transform;
            moving.SetParent(whole, false);
            for (int i = whole.childCount - 1; i >= 0; i--)
            {
                Transform child = whole.GetChild(i);
                if (child != moving && child.GetComponent<Collider>() == null) child.SetParent(moving, true);
            }
            CastleMotion.Bring(moving, (CastleMove)Mathf.Clamp(Mathf.RoundToInt(spot.size.x), 0, 4), spot.size.y, spot.size.z);
        }

        static Renderer FarOf(AbismoSet set, AbismoSet.Skin near)
        {
            for (int i = 0; i < set.skins.Length; i++) if (set.skins[i].layer == AbismoSet.farLayer && set.skins[i].block == near.block) return set.skins[i].renderer;
            return null;
        }

        public static void Skins(AbismoSet set)
        {
            for (int i = 0; i < set.skins.Length; i++)
            {
                AbismoSet.Skin skin = set.skins[i];
                if (skin.renderer == null || CinemaShow.Owns(skin)) continue;
                if (skin.layer == AbismoSet.shellLayer)
                {
                    AbismoJoin.Add(skin.renderer, 0f);
                    continue;
                }
                if (skin.layer == AbismoSet.detailLayer || skin.layer == AbismoSet.flameLayer)
                {
                    AbismoJoin.Add(skin.renderer, skin.layer == AbismoSet.flameLayer ? AbismoReach.flameReach : AbismoReach.detailReach);
                    continue;
                }
                Bounds room = skin.renderer.bounds;
                if (skin.layer == AbismoSet.farLayer) continue;
                if (skin.layer == AbismoSet.nearLayer)
                {
                    AbismoReach.AddPair(skin.renderer, FarOf(set, skin), room);
                    continue;
                }
                if (skin.layer == AbismoSet.duskLayer)
                {
                    AbismoReach.AddDusk(skin.renderer, room, skin.block.StartsWith("baliza") ? -8f : AbismoReach.duskNear);
                    continue;
                }
                float reach = AbismoReach.furnitureReach;
                for (int a = 0; a < set.areas.Length; a++)
                {
                    if (set.areas[a].open || set.areas[a].name != skin.block) continue;
                    reach = AbismoReach.roomReach;
                    break;
                }
                AbismoReach.Add(skin.renderer, room, reach);
            }
        }

        static void Loot(PoiBuild b, PoiGenerator owner, AbismoSet set)
        {
            for (int i = 0; i < set.crates.Length; i++)
            {
                AbismoSet.Spot crate = set.crates[i];
                owner.AddCrateSpot(b.poiIndex, b.World(crate.position), b.yaw + crate.yaw + 180f, crate.kind == "militar", PieceLocals.Table(owner.plannedMap, crate.kind));
            }
            for (int i = 0; i < set.rooms.Length; i++)
            {
                AbismoSet.Spot room = set.rooms[i];
                owner.AddLootRoom(new PoiLootRoom { poiIndex = b.poiIndex, tag = RoomTag(room.kind), center = b.World(room.position), yaw = b.yaw + room.yaw, half = new Vector2(room.size.x * 0.5f, room.size.z * 0.5f), spots = Mathf.RoundToInt(room.size.y) });
            }
            for (int i = 0; i < set.tops.Length; i++)
            {
                AbismoSet.Spot top = set.tops[i];
                owner.AddLootTop(new PoiLootTop { poiIndex = b.poiIndex, center = b.World(top.position), yaw = b.yaw + top.yaw, half = new Vector2(top.size.x * 0.5f, top.size.z * 0.5f) });
            }
            for (int i = 0; i < set.loots.Length; i++)
            {
                AbismoSet.Spot loot = set.loots[i];
                AbismoPlaces.loots.Add(new LootSpot { position = b.World(loot.position), yaw = b.yaw + loot.yaw, space = Mathf.Max(0.6f, loot.size.x), tag = RoomTag(loot.kind), poiIndex = b.poiIndex, raised = loot.size.y > 0.5f });
            }
        }

        public static string TableOf(string kind)
        {
            switch (kind)
            {
                case "castelo": return "crate_castelo";
                case "nobre": return "crate_nobre";
                case "mina": return "crate_mina";
                case "vila": return "crate_vila";
                case "medica": return "crate_pharmacy";
                case "militar": return "military";
                case "farmacia": return "crate_pharmacy";
                case "mercado": return "crate_market";
                case "roupas": return "crate_clothing";
                case "policia": return "crate_police";
                case "ferramentas": return "crate_tools";
                case "arsenal": return "crate_armory";
                case "familia": return "crate_familia";
                case "tesouro": return DenLoot.chest;
                case "tesouro_final": return DenLoot.hoard;
                case "cofre_ouro": return DenLoot.vaultGold;
                case "cofre_armas": return DenLoot.vaultArms;
                default: return null;
            }
        }

        static LootTag RoomTag(string kind) => !string.IsNullOrEmpty(kind) && System.Enum.TryParse(kind, out LootTag tag) ? tag : LootTag.General;

        static void Torch(PoiBuild b, PoiGenerator owner, AbismoSet.Spot torch)
        {
            GameObject instance = b.Place(owner.torchPrefab, torch.position, torch.yaw);
            if (instance == null) return;
            if (instance.TryGetComponent(out PoiLamp lamp)) lamp.Belong(torch.size.y > 0.05f ? torch.size.y : torchStrength, torch.size.x > 0.5f ? torch.size.x : lightReach);
        }

        static void Fire(PoiBuild b, PoiGenerator owner, AbismoSet.Spot fire)
        {
            GameObject instance = b.Place(owner.campfirePrefab, fire.position, fire.yaw);
            if (instance == null) return;
            if (instance.TryGetComponent(out PoiLamp lamp)) lamp.Belong(fireStrength, 0f);
            if (instance.TryGetComponent(out CraftingStation station)) station.ownPrompt = fire.kind == "lareira" ? "[E] Cozinhar na lareira" : fire.kind == "forja" ? "[E] Cozinhar na forja" : null;
        }

        static void Mark(PoiBuild b, AbismoSet.Spot mark)
        {
            if (PieceLocals.Sow(b, mark)) return;
            if (!System.Enum.TryParse(mark.kind, out Swatch swatch)) swatch = Swatch.CastleStoneDark;
            if (mark.size.y > 0f) b.MarkRound(mark.position, mark.size.x * 0.5f, swatch);
            else b.Mark(mark.position, mark.size.x, mark.size.z, mark.yaw, swatch);
        }

        static void Hum(PoiBuild b, AbismoSet.Spot hum)
        {
            if (!System.Enum.TryParse(hum.kind, out SfxId id)) return;
            var host = new GameObject("Som " + hum.kind);
            host.transform.SetParent(b.root, false);
            host.transform.position = b.World(hum.position);
            if (id == SfxId.CastleBell)
            {
                host.AddComponent<AbismoBell>().Setup(hum.size.x > 0.5f ? hum.size.x : 200f, hum.size.y > 0.01f ? hum.size.y : 0.8f);
                return;
            }
            host.AddComponent<AbismoHum>().Setup(id, hum.size.x > 0.5f ? hum.size.x : 14f, hum.size.y > 0.01f ? hum.size.y : 0.5f);
        }

        static void Vehicle(PoiBuild b, PoiGenerator owner, AbismoSet.Spot spot, int order)
        {
            bool patrol = spot.kind == patrolCar;
            int seed = PoiGoods.Seed(b, spot.position);
            bool settled = Game.terrain != null && Game.terrain.biome != Biome.Cavern;
            owner.AddVehicleSpot(new VehicleSpot { kind = patrol ? "carro" : spot.kind, key = spot.kind + ":" + b.poiIndex + (settled ? ":" + seed : string.Empty), position = b.World(spot.position), rotation = b.rotation * Quaternion.Euler(0f, spot.yaw, 0f), paint = patrol ? Swatch.ClothNavy : order > 0 ? carPaints[order % carPaints.Length] : Swatch.MetalPlate, seed = seed, poi = b.poiIndex });
        }

        public static void Hang(PoiBuild b, PoiGenerator owner, AbismoSet.Spot leaf)
        {
            Quaternion facing = Quaternion.Euler(0f, leaf.yaw, 0f);
            Vector3 outward = facing * Vector3.forward;
            Vector3 along = facing * Vector3.right;
            float width = leaf.size.x;
            float height = leaf.size.y;
            bool barred = leaf.kind == "tranca";
            bool metal = leaf.kind == "ferro";
            bool shelf = leaf.kind == "estante";
            bool painted = System.Enum.TryParse(leaf.kind, out Swatch paint);
            bool wide = width > 1.45f;
            int doorway = owner.AddDoorway(new PoiDoorway { poiIndex = b.poiIndex, position = b.World(leaf.position), rotation = Quaternion.LookRotation(b.WorldDirection(outward), Vector3.up), width = width, height = height, military = metal, interior = true, barred = barred });
            float leafWidth = wide ? width * 0.5f - PoiDoors.gap * 1.5f : width - PoiDoors.gap * 2f;
            for (int side = 0; side < (wide ? 2 : 1); side++)
            {
                Vector3 toward = side == 0 ? along : -along;
                Vector3 hinge = leaf.position - toward * (width * 0.5f - PoiDoors.gap) + Vector3.up * PoiDoors.gap;
                owner.AddDoorLeaf(new PoiDoorLeaf { doorway = doorway, hinge = b.World(hinge), along = b.WorldDirection(toward), outward = b.WorldDirection(outward), width = leafWidth, height = height - PoiDoors.gap * 2f, swatch = metal ? Swatch.MetalPlateDark : painted ? paint : Swatch.WoodDark, metal = metal, shelf = shelf, seal = wide ? PoiDoors.gap * 1.5f : 0f, strip = wide && side == 0 });
            }
        }
    }
}
