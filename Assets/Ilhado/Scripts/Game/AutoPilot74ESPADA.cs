using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static IEnumerator VenomPictures(AutoPilot pilot, PlayerAgent player)
        {
            const string id = "presa_venenosa";
            player.vitals.godMode = true;
            BuildRange(player, 40f);
            yield return new WaitForSeconds(0.6f);
            yield return Equip(player, id);
            ItemDefinition item = Game.items.Find(id);
            Bounds bounds = item.mesh.bounds;
            Expect(bounds.max.y > 0.7f && bounds.max.y < 0.76f, $"ponta a {bounds.max.y:0.000} m da mão, rastro até {player.weapon.act.art.bladeTo:0.00}, {item.mesh.triangles.Length / 3} triângulos");
            yield return new WaitForSeconds(0.5f);
            Picture("mao");
            yield return null;
            Vector3 ahead = player.transform.forward;
            Vector3 side = player.transform.right;
            var stage = new GameObject("Vitrine");
            stage.AddComponent<MeshFilter>().sharedMesh = item.mesh;
            stage.AddComponent<MeshRenderer>().sharedMaterial = item.material;
            Vector3 center = player.transform.position + ahead * 3f + Vector3.up * 1.6f;
            for (int turn = 0; turn < 4; turn++)
            {
                stage.transform.rotation = Quaternion.LookRotation(-ahead) * Quaternion.Euler(0f, 0f, 46.5f) * Quaternion.Euler(0f, 90f * turn + 20f, 0f);
                stage.transform.position = center - stage.transform.rotation * bounds.center;
                yield return null;
                pilot.DroneShot("vitrine" + turn, center - ahead * 2.4f, center, 22f, 200f);
                yield return null;
            }
            Object.Destroy(stage);
            WorldItem dropped = WorldItem.ServerSpawn(Game.items.Create(id), player.transform.position + ahead * 1.6f + side * 0.3f + Vector3.up);
            yield return new WaitForSeconds(1.2f);
            Expect(dropped != null && dropped.meshFilter.sharedMesh == item.mesh, "espada no chão com o modelo novo");
            if (dropped != null) pilot.DroneShot("chao", dropped.transform.position + new Vector3(0.7f, 0.9f, 0.7f), dropped.transform.position, 44f, 60f);
            yield return null;
            Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.8f);
            Picture("inventario");
            yield return new WaitForSeconds(0.3f);
        }
    }
}
