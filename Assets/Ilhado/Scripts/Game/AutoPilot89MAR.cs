using System.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot89MAR
    {
        static AutoPilot pilot;
        static PlayerAgent me;
        static string night = "";

        public static void Register()
        {
            AutoPilot.RegisterMode("marFotos", (owner, player, t) =>
            {
                if (t < 2f || !owner.Once("marFotos")) return;
                pilot = owner;
                me = player;
                owner.Once("timeout");
                owner.StartCoroutine(Shoot());
            });
        }

        static Vector3 Open(float minimum)
        {
            var random = new System.Random(Game.world.seed.Value + 5);
            Vector3 spot = Vector3.zero;
            float best = -1f;
            float reach = Mathf.Min(SeaMap.limit, Game.terrain.boundaryRadius + 20f) - 25f;
            for (int i = 0; i < 9000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float far = Mathf.Sqrt((float)random.NextDouble()) * reach;
                var point = new Vector3(Mathf.Cos(angle) * far, 0f, Mathf.Sin(angle) * far);
                float depth = SeaRoom.Depth(point);
                if (depth < minimum || !SeaRoom.IsSea(point)) continue;
                float room = Mathf.Min(depth, 16f) * 0.3f;
                for (int k = 0; k < 8; k++) if (SeaRoom.Depth(point + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 18f) > minimum) room += 1f;
                if (room <= best) continue;
                best = room;
                spot = point;
            }
            return spot;
        }

        static void Breathe(Vector3 at)
        {
            me.GetComponent<PlayerBreath>().holdSeconds = 100000f;
            if (!me.isAlive) me.vitals.ServerReviveFull();
            else if (me.vitals.health01 < 0.9f) me.vitals.ServerHeal(500f);
            at.y = SeaRoom.Level(at.x, at.z) - 2.5f;
            me.ServerTeleport(at, 0f);
        }

        static IEnumerator Shoot()
        {
            SeaSystem.paused = true;
            SeaSystem.instance.Clear();
            AnimalSystem.directing = false;
            Vector3 sea = Open(3f);
            pilot.Note($"mar em {sea}, fundo {SeaRoom.Depth(sea):0.0}");
            string asked = System.Environment.GetEnvironmentVariable("MAR_BICHOS");
            foreach (AnimalKind kind in AnimalBook.all)
            {
                if (!kind.swims || !AnimalBook.LivesIn(kind, pilot.mapNumber) && System.Array.IndexOf((asked ?? "").Split(','), kind.id) < 0) continue;
                if (kind.home != AnimalHome.OpenSea && kind.home != AnimalHome.Deep && kind.home != AnimalHome.Shallows) continue;
                if (asked != null && System.Array.IndexOf(asked.Split(','), kind.id) < 0) continue;
                yield return Portrait(kind, sea);
            }
            WorldState world = Game.world;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - world.dayLength.Value - 0.5f * world.nightLength.Value;
            night = "noite_";
            foreach (string id in new[] { "agua_viva", "enguia_lume", "golfinho", "orca" }) if (AnimalBook.LivesIn(AnimalBook.Find(id), pilot.mapNumber)) yield return Portrait(AnimalBook.Find(id), sea);
            night = "";
            pilot.Leave();
        }

        static IEnumerator Portrait(AnimalKind kind, Vector3 sea)
        {
            SeaSystem.instance.Clear();
            Breathe(sea + Vector3.back * (14f + kind.length * 2f));
            SeaPod pod = SeaSystem.instance.Place(kind, sea, 1, false);
            yield return new WaitForSeconds(2.5f);
            SeaAnimal star = null;
            foreach (SeaAnimal animal in pod.members) star = animal;
            if (star == null)
            {
                pilot.Note(kind.id + " nao nasceu");
                yield break;
            }
            Renderer skin = star.GetComponentInChildren<SkinnedMeshRenderer>();
            float size = Mathf.Max(kind.length, 0.8f);
            pilot.Note($"{kind.id} origem {star.position.y:0.00} nivel {SeaRoom.Level(star.position.x, star.position.z):0.00} fundo {SeaRoom.Floor(star.position.x, star.position.z):0.00} visual {skin.transform.parent.localPosition.y:0.00} material {skin.sharedMaterial.name} {skin.sharedMaterial.mainTexture}");
            for (int shot = 0; shot < 4; shot++)
            {
                Vector3 at = star.position;
                Vector3 front = star.transform.forward;
                Vector3 side = star.transform.right;
                float level = SeaRoom.Level(at.x, at.z);
                Vector3 eye = shot == 0 ? at + side * size * 1.15f + front * size * 0.35f : shot == 1 ? at + front * size * 0.95f + side * size * 0.5f - Vector3.up * size * 0.25f : shot == 2 ? at - Vector3.up * size * 0.5f + side * size * 0.9f - front * size * 0.2f : at + side * size * 1.5f + front * size * 0.5f;
                if (shot < 3) eye.y = Mathf.Clamp(eye.y, SeaRoom.Floor(eye.x, eye.z) + 0.35f, level - 0.35f);
                else eye.y = level + Mathf.Max(1.3f, size * 0.45f);
                pilot.DroneShot($"{night}{kind.id}_{shot}", eye, at, 58f, 400f);
                yield return new WaitForSeconds(0.8f);
            }
            if (night.Length > 0 || kind.length < 2f || kind.home == AnimalHome.Shallows || VehicleSystem.instance == null) yield break;
            Vector3 berth = star.position + star.transform.forward * size * 0.8f + star.transform.right * (3.2f + size * 0.16f);
            berth.y = SeaRoom.Level(berth.x, berth.z);
            var boat = VehicleSystem.instance.ServerSpawnBoat(BoatBook.row, berth, star.transform.eulerAngles.y);
            for (int shot = 0; shot < 8 && star != null; shot++)
            {
                if (shot == 2 && star.phase.Value == SeaAnimal.swimming) star.Show(SeaAnimal.blowing);
                Vector3 off = boat.transform.position - star.position;
                off.y = 0f;
                Vector3 eye = boat.transform.position + off.normalized * (5f + size * 0.35f) + Vector3.up * (2.4f + size * 0.12f);
                pilot.DroneShot($"bote_{kind.id}_{shot}", eye, Vector3.Lerp(star.position, boat.transform.position, 0.4f), 60f, 500f);
                yield return new WaitForSeconds(1.3f);
            }
            if (boat != null && boat.IsSpawned) boat.NetworkObject.Despawn(true);
        }
    }
}
