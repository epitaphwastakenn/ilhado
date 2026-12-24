using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71REGRAS
    {
        static readonly float[] ranges = { 5f, 30f, 60f, 150f };
        static readonly WeatherKind[] skies = { WeatherKind.Clear, WeatherKind.Fog, WeatherKind.Rain };
        static readonly string[] skyNames = { "limpo", "neblina", "chuva" };

        static uint LaserKit()
        {
            uint extra = 0;
            ItemDefinition gun = Game.items.Find("fuzil_m4");
            extra = Attachments.Install(gun, extra, Attachments.Find("mira_laser"));
            return extra;
        }

        static void Noon()
        {
            WorldState world = Game.world;
            world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - 0.42f * world.dayLength.Value;
        }

        static IEnumerator Arm()
        {
            player.vitals.godMode = true;
            player.inventory.ServerClear();
            yield return null;
            player.inventory.ServerAdd(Game.items.Create("fuzil_m4", 1, 30, LaserKit()));
            yield return new WaitForSeconds(0.3f);
            player.inventory.ServerSelect(1);
            yield return new WaitForSeconds(0.6f);
            if (!player.weapon.isGunHeld) player.inventory.ServerSelect(0);
            yield return new WaitForSeconds(0.8f);
        }

        static GameObject Board(Vector3 at, Vector3 facing)
        {
            GameObject board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "Alvo de teste";
            board.layer = Layers.world;
            board.transform.SetPositionAndRotation(at, Quaternion.LookRotation(facing));
            board.transform.localScale = new Vector3(6f, 4f, 0.3f);
            Wear(board);
            return board;
        }

        static void Wear(GameObject box)
        {
            if (Game.terrain.terrainMaterial != null) box.GetComponent<Renderer>().sharedMaterial = Game.terrain.terrainMaterial;
        }

        static void AimAt(Vector3 point)
        {
            Vector3 way = point - player.eyePosition;
            Vector3 angles = Quaternion.LookRotation(way).eulerAngles;
            player.motor.Face(angles.y, Mathf.DeltaAngle(0f, angles.x));
        }

        static LaserDot Beam(PlayerAgent owner)
        {
            var found = (LaserDot)typeof(WeaponController).GetField("laser", hidden).GetValue(owner.weapon);
            return found != null && found.gameObject.activeInHierarchy ? found : null;
        }

        static string Strength(PlayerAgent owner)
        {
            LaserDot beam = Beam(owner);
            return beam == null ? "apagado" : $"ponto {beam.dotStrength:0.00} feixe {beam.beamStrength:0.00}";
        }

        static IEnumerator Shooter()
        {
            Quiet();
            yield return Arm();
            Vector3 flat = Find(0f, 6f) + Vector3.up * 60f;
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.layer = Layers.world;
            floor.transform.position = flat + Vector3.down * 0.5f;
            floor.transform.localScale = new Vector3(8f, 1f, 8f);
            Wear(floor);
            player.cameraRig.SetThirdPerson(false);
            foreach (int sky in new[] { 0, 1, 2 })
            {
                Noon();
                if (sky == 0) WeatherSystem.instance.ServerEnd();
                else WeatherSystem.instance.ServerBegin(skies[sky], 1f, 400f, 0f);
                player.ServerTeleport(flat + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(sky == 0 ? 2f : 14f);
                foreach (float range in ranges)
                {
                    GameObject board = Board(player.eyePosition + Vector3.forward * range, Vector3.forward);
                    AimAt(board.transform.position + Vector3.back * 0.15f);
                    yield return new WaitForSeconds(0.8f);
                    pilot.Note($"dono {skyNames[sky]} {range:0} m: {Strength(player)} neblina {RenderSettings.fogDensity:0.0000} chuva {Weather.intensity01:0.00}");
                    pilot.Shot($"dono_{skyNames[sky]}_{range:000}");
                    yield return new WaitForSeconds(0.5f);
                    Object.Destroy(board);
                }
            }
        }

        static IEnumerator Duel()
        {
            if (!Game.isHost)
            {
                yield return Watcher();
                yield break;
            }
            Quiet();
            yield return Until(() => Guest() != null && Guest().motor.isPlaced | Guest().isAlive, 60f);
            yield return new WaitForSeconds(5f);
            yield return Arm();
            PlayerAgent guest = Guest();
            guest.vitals.godMode = true;
            Vector3 flat = Find(0f, 4f);
            foreach (int sky in new[] { 0, 1, 2 })
            {
                Noon();
                if (sky == 0) WeatherSystem.instance.ServerEnd();
                else WeatherSystem.instance.ServerBegin(skies[sky], 1f, 400f, 0f);
                yield return new WaitForSeconds(sky == 0 ? 1f : 12f);
                for (int i = 0; i < ranges.Length; i++)
                {
                    Vector3 here = Ground(flat + Vector3.back * ranges[i] * 0.5f);
                    Vector3 there = Ground(flat + Vector3.forward * ranges[i] * 0.5f);
                    float high = Mathf.Max(here.y, there.y) + 40f;
                    here.y = there.y = high;
                    Pad(here);
                    player.ServerTeleport(here + Vector3.up * 0.1f, 0f);
                    guest.ServerTeleport(there + Vector3.up * 0.1f, 180f);
                    yield return Until(() => (guest.transform.position - there).magnitude < 3f, 8f);
                    float until = Time.time + 4.5f;
                    while (Time.time < until)
                    {
                        AimAt(guest.eyePosition + Vector3.down * 0.25f);
                        yield return null;
                    }
                    until = Time.time + 4.5f;
                    while (Time.time < until)
                    {
                        AimAt(guest.eyePosition + new Vector3(1.6f, -0.9f, 0.6f));
                        yield return null;
                    }
                }
            }
        }

        static void Pad(Vector3 at)
        {
            GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.layer = Layers.world;
            pad.transform.position = at + Vector3.down * 0.5f;
            pad.transform.localScale = new Vector3(4f, 1f, 4f);
            Wear(pad);
        }

        static IEnumerator Watcher()
        {
            player.cameraRig.SetThirdPerson(false);
            Vector3 last = player.transform.position;
            while (true)
            {
                yield return null;
                PlayerAgent rival = Guest();
                if (rival == null) continue;
                Vector3 now = player.transform.position;
                if ((now - last).sqrMagnitude < 4f || Mathf.Abs(now.y - Game.terrain.GetHeight(now.x, now.z)) < 15f)
                {
                    last = now;
                    continue;
                }
                last = now;
                Pad(now + Vector3.down * 0.1f);
                GameObject back = Board(now + new Vector3(0f, 1f, 1.6f), Vector3.forward);
                back.transform.localScale = new Vector3(7f, 4f, 0.3f);
                player.motor.Teleport(now + Vector3.up * 0.1f, 180f);
                for (int part = 0; part < 2; part++)
                {
                    yield return new WaitForSeconds(part == 0 ? 2.8f : 4f);
                    AimAt(part == 0 ? rival.eyePosition : player.eyePosition + new Vector3(1.6f, -0.9f, 1.4f));
                    yield return new WaitForSeconds(0.25f);
                    float range = Vector3.Distance(rival.eyePosition, player.eyePosition);
                    string name = $"{Weather.kind}_{range:000}_{(part == 0 ? "nele" : "perto")}";
                    pilot.Note($"alvo {name}: {Strength(rival)} neblina {RenderSettings.fogDensity:0.0000} chuva {Weather.intensity01:0.00}");
                    pilot.Shot(name);
                    yield return new WaitForSeconds(0.3f);
                }
                last = player.transform.position;
                Object.Destroy(back, 0.2f);
            }
        }
    }
}
