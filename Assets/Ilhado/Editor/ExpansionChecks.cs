using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class ExpansionChecks
    {
        static void Check(bool ok, string label)
        {
            if (!ok) throw new InvalidOperationException(label);
        }

        static void VerifyBindings()
        {
            var jump = GameInput.Bindings.First(b => b.action.name == "Jump" && !b.pad);
            var interact = GameInput.Bindings.First(b => b.action.name == "Interact" && !b.pad);
            string a = jump.path, b = interact.path;
            bool hadA = PlayerPrefs.HasKey(jump.key), hadB = PlayerPrefs.HasKey(interact.key);
            try
            {
                GameInput.Rebind(jump, b);
                Check(jump.path == b && interact.path == a && PlayerPrefs.GetString(jump.key) == b, "Binding swap");
                Debug.Log("[Check] Binding swap and persistence OK");
            }
            finally
            {
                GameInput.Rebind(jump, a);
                if (!hadA) PlayerPrefs.DeleteKey(jump.key);
                if (!hadB) PlayerPrefs.DeleteKey(interact.key);
                PlayerPrefs.Save();
            }
        }

        [MenuItem("Ilhado/Verificar expansão")]
        public static void Run()
        {
            foreach (SfxId id in Enum.GetValues(typeof(SfxId)))
            {
                var clips = Resources.LoadAll<AudioClip>("FieldAudio/" + id);
                if (clips.Length == 0) Check(SfxLibrary.RecipeOf(id, 0) != null, "SFX " + id);
                else Check(clips.All(clip => clip.samples > 0), "Empty sound " + id);
            }
            foreach (string loop in new[] { "VentoLeve", "ArDaNoite", "VentoGelado", "VentoSeco", "Mar", "Folhas", "Interior", "Caverna" })
            {
                AudioClip clip = Resources.Load<AudioClip>("Ambience/Loops/" + loop);
                Check(clip != null && clip.length >= 60f, "Ambience " + loop);
            }
            Debug.Log("[Check] Audio banks OK");
            VerifyBindings();
            var db = AssetDatabase.LoadAssetAtPath<ItemDatabase>(AssetPaths.itemDatabase);
            var inventory = new InventoryModel(db);
            var crate = new InventoryModel.Grid(10, 10, db);
            void Loot(string id, bool drag = false)
            {
                var stack = db.Create(id);
                Check(!stack.isEmpty && crate.Insert(stack) == 0, id);
                var cell = crate.items[0];
                var to = drag ? ItemLocation.AtPage(InventoryPage.Hands, 0, 0) : ItemLocation.AnyInInventory();
                Check(inventory.Move(ItemLocation.AtContainer(null, cell.x, cell.y), to, 1, crate, null), id + " " + inventory.lastError);
            }
            Loot("camiseta", true);
            Loot("mochila_militar");
            Loot("mod_balas_magneticas", true);
            Loot("mod_bala_semente");
            Loot("mod_pes_ligeiros");
            Loot("camiseta");
            Loot("mod_pes_ligeiros");
            Check(inventory.Equipped(EquipSlot.Shirt).item == db.IndexOf("camiseta") &&
                  inventory.Equipped(EquipSlot.Backpack).item == db.IndexOf("mochila_militar") &&
                  inventory.Equipped(EquipSlot.Mod1).item == db.IndexOf("mod_balas_magneticas") &&
                  inventory.Equipped(EquipSlot.Mod2).item == db.IndexOf("mod_bala_semente") &&
                  inventory.Equipped(EquipSlot.Mod3).item == db.IndexOf("mod_pes_ligeiros") &&
                  inventory.Count(db.IndexOf("camiseta")) == 2 && inventory.Count(db.IndexOf("mod_pes_ligeiros")) == 2, "Loot");
            Debug.Log("[Check] Loot OK");
            int irons = 0;
            foreach (var item in db.items)
            {
                if (item == null || item.weapon == null || !item.weapon.usesAmmo || item.weapon.scoped || item.weapon.isHeavy || item.weapon.magic != default) continue;
                var w = item.weapon;
                var v = item.mesh.vertices.Select(p => p + w.adsPosition).ToArray();
                string id = item.id;
                if (id == MafiaRules.sawedId || id == MafiaRules.drumId || id == MafiaRules.revolverId)
                {
                    float muzzle = v.Max(p => p.z);
                    Vector3 bead = v.Where(p => p.z > muzzle - .2f && Mathf.Abs(p.x) < .02f).OrderByDescending(p => p.y).First();
                    Debug.Log($"[Check] {id}: ponta da mira em {bead.x * 1000f:0.0}, {bead.y * 1000f:0.0} mm, a {bead.z:0.00} m");
                    Check(Mathf.Abs(bead.x) < .008f && bead.y > -.02f && bead.y < .008f, item.name + " bead");
                    irons++;
                    continue;
                }
                Check(v.Any(p => p.z > w.adsPosition.z + .1f && Mathf.Abs(p.x - .003f) < .0001f && Mathf.Abs(p.y) < .0001f), item.name + " front");
                Check(v.Any(p => Mathf.Abs(p.x + .006f) < .0001f && Mathf.Abs(p.y) < .0001f), item.name + " rear");
                irons++;
            }
            Debug.Log("[Check] Iron sights aligned " + irons);
            Check(irons >= 9, "Iron sight count");
            foreach (string path in new[] { AssetPaths.mapIlha, AssetPaths.mapTundra, AssetPaths.mapDeserto, AssetPaths.mapAbismo })
            {
                var map = AssetDatabase.LoadAssetAtPath<MapDefinition>(path);
                foreach (int seed in new[] { 42, 1337, 7777 })
                {
                    var shape = new TerrainShape(new TerrainShapeSettings { biome = map.biome, islandRadius = map.islandRadius, boundaryRadius = map.boundaryRadius, seaLevel = map.seaLevel, maxHeight = map.maxHeight }, WorldNoise.Combine(seed, WorldNoise.StableHash(map.id)));
                    Debug.Log($"[Check] {map.id} seed={seed} lakes={shape.pondCount} radius={map.islandRadius} POI={map.pois.Sum(x => x.count)}");
                    Check(shape.pondCount > 0 && map.islandRadius >= 176 * Mathf.Sqrt(3), map.id);
                }
            }
            MittenCheck.Run();
            Debug.Log("[Check] Expansion OK");
        }
    }
}
