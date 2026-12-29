using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public partial class PoiGenerator
    {
        readonly List<GameObject> asleep = new List<GameObject>();
        GameObject looseRoot;
        public bool hasLoose => looseRoot != null;

        public void Rebuild(int poi)
        {
            PoiSite site = sites[poi];
            Discard(ForgetSite(poi));
            var root = new GameObject(site.info.name) { layer = Layers.world };
            root.transform.SetParent(transform, false);
            staticObjects.Add(root);
            build.Begin(this, terrain, poi, map.biome, site.seed, root.transform);
            if (site.piece.Length > 0) site.set = AbismoLibrary.SetFor(site.piece);
            build.site = site;
            build.record = null;
            skinFloor = site.level;
            var kept = new List<PoiCrateSpot>(crates);
            crates.Clear();
            LoadRun.Finish(LayOut(site));
            Dress(root.transform);
            PoiLoot.ThinCrates(crates, sites, terrain.seed, new List<PoiCrateSpot>());
            Physics.SyncTransforms();
            for (int i = 0; i < crates.Count; i++) SpawnCrate(crates[i]);
            crates.AddRange(kept);
        }

        public void RaiseLoose(string label, GameObject prefab, Vector3 spot)
        {
            ClearLoose();
            looseRoot = new GameObject(label) { layer = Layers.world };
            looseRoot.transform.SetParent(transform, false);
            build.Begin(this, terrain, -1, terrain.biome, 77, looseRoot.transform);
            build.record = null;
            build.Frame(spot, 0f);
            skinFloor = spot.y;
            var kept = new List<PoiCrateSpot>(crates);
            crates.Clear();
            LoadRun.Finish(PoiAbismo.Furnish(build, this, prefab, spot, 0f, 0));
            Dress(looseRoot.transform);
            Physics.SyncTransforms();
            for (int i = 0; i < crates.Count && sites.Count > 0; i++)
            {
                PoiCrateSpot crate = crates[i];
                crate.poiIndex = 0;
                SpawnCrate(crate);
            }
            crates.Clear();
            crates.AddRange(kept);
        }

        public void ClearLoose()
        {
            if (looseRoot == null) return;
            Vector3 center = looseRoot.transform.childCount > 0 ? looseRoot.transform.GetChild(0).position : Vector3.zero;
            looseRoot.SetActive(false);
            Destroy(looseRoot);
            looseRoot = null;
            AbismoPlaces.stands.RemoveAll(stand => stand.poi < 0);
            AbismoPlaces.posts.RemoveAll(post => post.poi < 0);
            AbismoPlaces.loots.RemoveAll(spot => spot.poiIndex < 0);
            loot.RemoveAll(room => room.poiIndex < 0);
            tops.RemoveAll(top => top.poiIndex < 0);
            WaterSpots.Forget(center, 140f);
            DropCrates(center, 140f);
        }

        public void ClearAround(Vector3 center, float reach)
        {
            WakeAround();
            for (int i = 0; i < sites.Count; i++)
            {
                Vector3 away = sites[i].info.position - center;
                away.y = 0f;
                if (away.magnitude < sites[i].info.radius + reach) Sleep(RootOf(i));
            }
            for (int i = 0; i < spawnedContent.Count; i++)
            {
                if (spawnedContent[i] == null) continue;
                Vector3 away = spawnedContent[i].transform.position - center;
                away.y = 0f;
                if (away.magnitude < reach) Sleep(spawnedContent[i].gameObject);
            }
        }

        public void WakeAround()
        {
            for (int i = 0; i < asleep.Count; i++) if (asleep[i] != null) asleep[i].SetActive(true);
            asleep.Clear();
        }

        void Sleep(GameObject item)
        {
            if (item == null || !item.activeSelf) return;
            item.SetActive(false);
            asleep.Add(item);
        }

        void Dress(Transform root)
        {
            Material skin = Skin();
            FinishMesh(root, build.kit, skin, "Malha", true);
            FinishMesh(root, build.glow, glowMaterial != null ? glowMaterial : material, "Brilho", false);
            FinishMesh(root, build.shadeless, skin, "Suspenso", false);
            FinishGlass(root);
            FinishDoors(root);
            build.FinishFine();
            for (int i = 0; i < build.details.Count; i++) FinishDetail(root, build.details[i], skin);
            FinishPatches(root);
        }

        GameObject RootOf(int poi)
        {
            for (int i = 0; i < staticObjects.Count; i++) if (staticObjects[i] != null && staticObjects[i].name == sites[poi].info.name) return staticObjects[i];
            return null;
        }

        GameObject ForgetSite(int poi)
        {
            GameObject root = RootOf(poi);
            staticObjects.Remove(root);
            crates.RemoveAll(crate => crate.poiIndex == poi);
            vehicles.RemoveAll(spot => spot.poi == poi);
            loot.RemoveAll(room => room.poiIndex == poi);
            tops.RemoveAll(top => top.poiIndex == poi);
            AbismoPlaces.stands.RemoveAll(stand => stand.poi == poi);
            AbismoPlaces.posts.RemoveAll(post => post.poi == poi);
            AbismoPlaces.loots.RemoveAll(spot => spot.poiIndex == poi);
            WaterSpots.Forget(sites[poi].info.position, sites[poi].info.radius);
            DropCrates(sites[poi].info.position, sites[poi].info.radius);
            return root;
        }

        void DropCrates(Vector3 center, float reach)
        {
            for (int i = spawnedContent.Count - 1; i >= 0; i--)
            {
                if (spawnedContent[i] == null || !spawnedContent[i].TryGetComponent(out LootCrate _)) continue;
                Vector3 away = spawnedContent[i].transform.position - center;
                away.y = 0f;
                if (away.magnitude > reach) continue;
                if (spawnedContent[i].IsSpawned) spawnedContent[i].Despawn(true);
                spawnedContent.RemoveAt(i);
            }
        }
    }
}
