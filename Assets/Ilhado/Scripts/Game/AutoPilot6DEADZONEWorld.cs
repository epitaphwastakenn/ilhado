using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6VEIC
    {
        public static void Steer()
        {
            GameInput.simulatedMove = move;
            GameInput.simulatedRise = brake;
            GameInput.simulatedFire = firing;
        }

        public static IEnumerator Along(AutoPilot pilot, PlayerAgent player, int index, string kind, bool back)
        {
            player.vitals.godMode = true;
            Noon();
            RoadLine line = Game.terrain.roadMap.lines[index];
            var path = new List<Vector3>();
            int count = Mathf.RoundToInt(line.length / 4f);
            for (int k = 2; k <= count - 2; k++) path.Add(Flat3(line.PointAt(line.length * k / count, out _)));
            if (back) path.Reverse();
            Vector3 start = path[0];
            start.y = Game.terrain.GetHeight(start.x, start.z);
            player.motor.Teleport(start + Vector3.up + Vector3.right * 3f, 0f);
            yield return new WaitForSeconds(1.5f);
            Vehicle spawned = VehicleSystem.instance.Spawn(kind, start + Vector3.up * 0.6f, Quaternion.LookRotation(path[2] - path[0], Vector3.up), Swatch.ClothRed);
            spawned.ServerSetup(spawned.maxHealth, spawned.tankLiters);
            yield return new WaitForSeconds(1.2f);
            yield return Board(pilot, player, spawned);
            var ride = new Ride();
            var places = new System.Text.StringBuilder();
            yield return Cruise(pilot, player, (VehicleCar)spawned, path, 90f, ride, places);
            float left = Vector3.Distance(Vector3.ProjectOnPlane(spawned.transform.position, Vector3.up), path[path.Count - 1]);
            Check(pilot, kind + " pela via " + index, left < 20f && ride.flips == 0 && ride.stuck < 3f, Tell(ride) + ", falta " + left.ToString("F0") + " m, vida " + spawned.health.Value.ToString("F0") + places);
            player.seat.ServerLeave(spawned.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            spawned.NetworkObject.Despawn(true);
        }
    }

    public static partial class AutoPilot6BASE
    {
        public static IEnumerator LockCaves(AutoPilot owner, PlayerAgent agent)
        {
            pilot = owner;
            player = agent;
            yield return Caves();
        }
    }

    public static partial class AutoPilot6GRAFICOS
    {
        public static bool Field(out Vector3 spot) => Meadow(out spot);

        public static void Lay(string id, Vector3 position, float yaw, PlayerAgent player) => Put(id, position, yaw, player);
    }

    public static partial class AutoPilot6DEADZONE
    {
        static AutoPilot6GRAFICOS.Tripod lens;
        static int told;
        static bool steering;

        static IEnumerator Ride(AutoPilot pilot, IEnumerator trip)
        {
            bool done = false;
            IEnumerator Whole()
            {
                yield return trip;
                done = true;
            }
            pilot.StartCoroutine(Whole());
            steering = true;
            while (!done) yield return null;
            steering = false;
        }

        static void Tell(AutoPilot pilot, Action<string> write)
        {
            var notes = typeof(AutoPilot).GetField("notes", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(pilot) as List<string>;
            for (; notes != null && told < notes.Count; told++) write(notes[told]);
        }

        static Vector3 OnGround(float x, float above, float z) => new Vector3(x, Game.terrain.GetHeight(x, z) + above, z);

        static Vector3 OnGround(Vector2 point, float above) => OnGround(point.x, above, point.y);

        static IEnumerator Roam(AutoPilot pilot, PlayerAgent player, string[] words, Action<string> write)
        {
            switch (words[0])
            {
                case "lista": Places(write); break;
                case "medir": Survey(write); break;
                case "hud": Game.ui.hud.gameObject.SetActive(words[1] == "1"); break;
                case "jogador":
                    if (lens != null) lens.active = false;
                    break;
                case "olho":
                    yield return Gaze(pilot, player, words[1], OnGround(Value(words, 2, 0f), Value(words, 3, 1.7f), Value(words, 4, 0f)), OnGround(Value(words, 5, 0f), Value(words, 6, 1.7f), Value(words, 7, 0f)), Value(words, 8, 0.8f));
                    break;
                case "livre":
                    yield return Gaze(pilot, player, words[1], Point(words, 2), Point(words, 5), Value(words, 8, 0.8f));
                    break;
                case "estrada": yield return Follow(pilot, player, words); break;
                case "encontro": yield return Crossing(pilot, player, (int)Value(words, 1, 0f)); break;
                case "ponta": yield return Tip(pilot, player, (int)Value(words, 1, 0f)); break;
                case "boca": yield return Mouth(pilot, player, (int)Value(words, 1, 0f), (int)Value(words, 2, 0f)); break;
                case "lugar": yield return Around(pilot, player, words); break;
                case "viagem":
                    if (lens != null) lens.active = false;
                    yield return Ride(pilot, AutoPilot6VEIC.Travel(pilot, player));
                    break;
                case "dirigir":
                    if (lens != null) lens.active = false;
                    yield return Ride(pilot, AutoPilot6VEIC.Along(pilot, player, (int)Value(words, 1, 0f), words.Length > 2 ? words[2] : "carro", words.Length > 3));
                    break;
                case "passeio":
                    if (lens != null) lens.active = false;
                    yield return Ride(pilot, AutoPilot6VEIC.Stroll(pilot, player));
                    break;
                case "trancar":
                    if (lens != null) lens.active = false;
                    yield return AutoPilot6BASE.LockCaves(pilot, player);
                    break;
                case "caixas": yield return Crates(pilot, player); break;
                case "obra": yield return Floor(pilot, player, write); break;
                case "veiculo": yield return Sitting(pilot, player, words[1]); break;
                case "mundo":
                    Game.terrain.guestChooser = spots => PoiDeadZone.FreeSlot(spots, null);
                    Game.terrain.GenerateWorld(Game.data.Map(pilot.mapNumber), (int)Value(words, 1, 7f), (int)Value(words, 2, 1f));
                    write($"mundo semente {Game.terrain.seed} geração {Game.terrain.worldGeneration} em {Game.terrain.lastGenerationMilliseconds} ms");
                    yield return Wait(1f);
                    break;
                case "notas": break;
                default: write("não conheço: " + words[0]); break;
            }
            Tell(pilot, write);
        }

        static IEnumerator Gaze(AutoPilot pilot, PlayerAgent player, string name, Vector3 eye, Vector3 target, float settle)
        {
            if (lens == null) lens = new GameObject("[Olho]").AddComponent<AutoPilot6GRAFICOS.Tripod>();
            lens.pilot = pilot;
            lens.vista = new AutoPilot6GRAFICOS.Vista { name = name, eye = eye, forward = (target - eye).normalized };
            lens.active = true;
            float until = Time.time + settle;
            while (Time.time < until)
            {
                player.motor.Teleport(eye + Vector3.down * 1.62f, YawTo(eye, target));
                yield return null;
            }
            lens.pending = name;
            yield return null;
            yield return null;
        }

        static IEnumerator Follow(AutoPilot pilot, PlayerAgent player, string[] words)
        {
            int index = (int)Value(words, 1, 0f);
            RoadLine line = Game.terrain.roadMap.lines[index];
            float step = Value(words, 2, 40f);
            float height = Value(words, 3, 1.9f);
            float last = Value(words, 5, line.length);
            bool back = words.Length > 6;
            for (float s = Value(words, 4, 0f); s < last; s += step)
            {
                Vector2 from = line.PointAt(s, out Vector2 way);
                Vector2 to = from + way * (back ? -14f : 14f);
                yield return Gaze(pilot, player, $"r{index:00}_{s:000}" + (back ? "v" : string.Empty), OnGround(from, height), OnGround(to, 1.1f), 0.7f);
            }
        }

        static IEnumerator Crossing(AutoPilot pilot, PlayerAgent player, int index)
        {
            RoadNetwork network = Game.terrain.roadMap;
            RoadJoint joint = network.joints[index];
            Vector2 way = network.lines[joint.main].Direction(joint.along);
            Vector2 side = new Vector2(way.y, -way.x) * joint.side;
            yield return Gaze(pilot, player, $"j{index:00}_a", OnGround(joint.point - way * 15f - side * 2f, 1.8f), OnGround(joint.point + side * 5f, 0.6f), 0.8f);
            yield return Gaze(pilot, player, $"j{index:00}_b", OnGround(joint.point + side * 17f, 2.2f), OnGround(joint.point - side * 4f, 0.4f), 0.8f);
            yield return Gaze(pilot, player, $"j{index:00}_c", OnGround(joint.point + way * 11f + side * 11f, 9f), OnGround(joint.point, 0f), 0.8f);
        }

        static IEnumerator Tip(AutoPilot pilot, PlayerAgent player, int index)
        {
            RoadCap cap = Game.terrain.roadMap.caps[index];
            yield return Gaze(pilot, player, $"t{index:00}_a", OnGround(cap.point - cap.outward * 14f, 1.8f), OnGround(cap.point, 0.6f), 0.8f);
            yield return Gaze(pilot, player, $"t{index:00}_b", OnGround(cap.point + cap.outward * 12f + new Vector2(cap.outward.y, -cap.outward.x) * 9f, 6f), OnGround(cap.point, 0f), 0.8f);
        }

        static IEnumerator Mouth(AutoPilot pilot, PlayerAgent player, int cave, int index)
        {
            CaveMouth mouth = Game.terrain.caves[cave].mouths[index];
            Vector2 at = new Vector2(mouth.position.x, mouth.position.z);
            Vector2 way = mouth.approach.sqrMagnitude > 0.01f ? mouth.approach.normalized : mouth.outward.normalized;
            Vector2 side = new Vector2(way.y, -way.x);
            string tag = $"b{cave}{index}";
            Vector3 middle = mouth.position + Vector3.up * mouth.height * 0.45f;
            yield return Gaze(pilot, player, tag + "_longe", OnGround(at + way * 26f, 2.4f), middle, 0.9f);
            yield return Gaze(pilot, player, tag + "_perto", OnGround(at + way * 10f, 1.7f), middle, 0.9f);
            yield return Gaze(pilot, player, tag + "_lado", OnGround(at + way * 9f + side * 9f, 3.2f), middle, 0.9f);
            Vector3 inside = mouth.position - new Vector3(way.x, 0f, way.y) * 5f + Vector3.up * 1.6f;
            yield return Gaze(pilot, player, tag + "_dentro", inside, mouth.position + new Vector3(way.x, 0f, way.y) * 6f + Vector3.up * 1.6f, 0.9f);
        }

        static IEnumerator Around(AutoPilot pilot, PlayerAgent player, string[] words)
        {
            int index = (int)Value(words, 1, 0f);
            float reach = Value(words, 2, 0.95f);
            float height = Value(words, 3, 1.8f);
            int count = (int)Value(words, 4, 4f);
            PoiInfo info = Game.pois.siteList[index].info;
            for (int i = 0; i < count; i++)
            {
                Vector3 offset = Quaternion.Euler(0f, Game.pois.siteList[index].yaw + i * 360f / count, 0f) * Vector3.forward * info.radius * reach;
                yield return Gaze(pilot, player, $"l{index:00}_{info.kind}_{i}", OnGround(info.position.x + offset.x, height, info.position.z + offset.z), info.position + Vector3.up * Mathf.Min(1.8f, height), 0.9f);
            }
        }

        static IEnumerator Peek(AutoPilot pilot, string name, Vector3 eye, Vector3 target)
        {
            if (lens == null) lens = new GameObject("[Olho]").AddComponent<AutoPilot6GRAFICOS.Tripod>();
            lens.pilot = pilot;
            lens.vista = new AutoPilot6GRAFICOS.Vista { name = name, eye = eye, forward = (target - eye).normalized };
            lens.active = true;
            yield return Wait(0.8f);
            lens.pending = name;
            yield return null;
            yield return null;
        }

        static IEnumerator Sitting(AutoPilot pilot, PlayerAgent player, string kind)
        {
            if (lens != null) lens.active = false;
            if (!AutoPilot6GRAFICOS.Field(out Vector3 field)) yield break;
            player.motor.Teleport(field + new Vector3(-6f, 0.3f, 0f), 0f);
            yield return Wait(1.5f);
            Vehicle vehicle = VehicleSystem.instance.Spawn(kind, field + Vector3.up * 0.4f, Quaternion.Euler(0f, 30f, 0f), kind == "jipe" || kind == "caminhao" ? Swatch.ClothOlive : Swatch.ClothBlue);
            if (vehicle == null) yield break;
            vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            yield return Wait(1.5f);
            player.seat.ServerEnter(vehicle, 0);
            yield return Wait(0.6f);
            if (!player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(1f);
            Transform body = vehicle.transform;
            yield return Peek(pilot, "s_" + kind + "_pes", body.TransformPoint(new Vector3(-2.1f, 0.42f, 1.75f)), body.TransformPoint(new Vector3(-0.5f, 0.72f, 0.4f)));
            yield return Peek(pilot, "s_" + kind + "_lado", body.TransformPoint(new Vector3(-3.1f, 1.6f, 0.9f)), body.TransformPoint(new Vector3(0f, 0.95f, 0f)));
            yield return Peek(pilot, "s_" + kind + "_dentro", body.TransformPoint(new Vector3(0.6f, 1.85f, -0.5f)), body.TransformPoint(new Vector3(-0.35f, 0.75f, 0.5f)));
            lens.active = false;
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return Wait(0.8f);
            pilot.Shot("s_" + kind + "_olho");
            player.seat.ServerLeave(vehicle.CurrentPose());
            yield return Wait(0.5f);
            vehicle.NetworkObject.Despawn(true);
        }

        static IEnumerator Floor(AutoPilot pilot, PlayerAgent player, Action<string> write)
        {
            if (!AutoPilot6GRAFICOS.Field(out Vector3 field)) yield break;
            player.motor.Teleport(field + new Vector3(0f, 0.2f, -4f), 0f);
            yield return Wait(1f);
            BuildPiece piece = Game.building.catalog.Find("fundacao_madeira");
            bool snapped = Game.building.TrySnap(piece, new Ray(field + Vector3.up * 1.6f, Vector3.down), 0f, out Vector3 at, out Quaternion turn);
            write($"piso: encaixe {snapped} em {at:F2}, chão {Game.terrain.GetHeight(at.x, at.z):0.00}");
            const float cell = BuildingSystem.cellSize;
            for (int i = 0; i < 9; i++) AutoPilot6GRAFICOS.Lay("fundacao_madeira", at + turn * new Vector3(i % 3 * cell, 0f, i / 3 * cell), turn.eulerAngles.y, player);
            yield return Wait(3f);
            Vector3 middle = at + turn * new Vector3(cell, 0f, cell);
            yield return Gaze(pilot, player, "g_fora", middle + new Vector3(7f, 2.8f, -7f), middle, 1.4f);
            yield return Gaze(pilot, player, "g_dentro", middle + new Vector3(cell * 1.3f, 1.7f, -cell * 1.3f), middle + new Vector3(-1.5f, 0f, 1.5f), 1.4f);
            yield return Gaze(pilot, player, "g_rente", middle + new Vector3(cell * 1.4f, 0.7f, 0f), middle, 1.4f);
        }

        static IEnumerator Crates(AutoPilot pilot, PlayerAgent player)
        {
            int number = 0;
            foreach (LootCrate crate in UnityEngine.Object.FindObjectsByType<LootCrate>())
            {
                if (!Deadzone.Contains(crate.transform.position, 0f)) continue;
                Vector3 front = crate.transform.position - crate.transform.forward * 2.1f + Vector3.up * 1.5f;
                yield return Gaze(pilot, player, $"c{number++:00}_{crate.name.Replace("(Clone)", string.Empty)}", front, crate.transform.position + Vector3.up * 0.4f, 0.8f);
            }
        }

        static void Places(Action<string> write)
        {
            foreach (PoiSite site in Game.pois.siteList) write($"lugar {site.info.index} {site.info.kind} '{site.info.name}' em {site.info.position:F0} raio {site.info.radius:0} giro {site.yaw:0} {site.layout}");
            RoadNetwork network = Game.terrain.roadMap;
            if (network != null)
            {
                foreach (RoadLine line in network.lines) write($"via {line.index} {line.kind} largura {line.width:0.0} metros {line.length:0} de {line.points[0]:F0} ate {line.points[line.points.Length - 1]:F0} lugares {line.startSite} {line.endSite} dono {line.site} pontas {line.startTip} {line.endTip}");
                for (int i = 0; i < network.joints.Count; i++) write($"encontro {i} em {network.joints[i].point:F0} principal {network.joints[i].main} {network.lines[network.joints[i].main].kind} braco {network.joints[i].arm} {network.lines[network.joints[i].arm].kind}");
                for (int i = 0; i < network.caps.Count; i++) write($"ponta {i} em {network.caps[i].point:F0} lugar {network.caps[i].site} raio {network.caps[i].radius:0.0}");
            }
            for (int i = 0; i < Game.terrain.caves.Count; i++)
            {
                CaveLayout cave = Game.terrain.caves[i];
                for (int k = 0; k < cave.mouths.Count; k++) write($"boca {i} {k} '{cave.name}' em {cave.mouths[k].position:F1} para {cave.mouths[k].outward:F2} meia largura {cave.mouths[k].halfWidth:0.0} altura {cave.mouths[k].height:0.0}");
            }
            foreach (ChallengeAltar altar in ChallengeAltar.all) write($"altar em {altar.transform.position:F0}");
            foreach (Vehicle vehicle in Vehicle.all) write($"veiculo {vehicle.name} em {vehicle.transform.position:F0} inclinado {Vector3.Angle(vehicle.transform.up, Vector3.up):0}");
        }

        static void Survey(Action<string> write)
        {
            TerrainGenerator terrain = Game.terrain;
            var odd = new List<(float gap, string text)>();
            int road = 0;
            foreach (ResourceNode node in terrain.resourceNodes)
            {
                if (node == null) continue;
                Vector3 at = node.transform.position;
                float gap = at.y - terrain.GetHeight(at.x, at.z);
                if (Mathf.Abs(gap) > 0.45f) odd.Add((Mathf.Abs(gap), $"{node.kind} {node.name} em {at:F1} chão {gap:0.00}"));
                if (terrain.roadMap != null && terrain.roadMap.Near(at.x, at.z, 0.2f)) road++;
            }
            odd.Sort((a, b) => b.gap.CompareTo(a.gap));
            write($"natureza {terrain.resourceNodes.Count}, longe do chão {odd.Count}, na pista {road}");
            for (int i = 0; i < Mathf.Min(14, odd.Count); i++) write("  " + odd[i].text);
            foreach (LootCrate crate in UnityEngine.Object.FindObjectsByType<LootCrate>())
            {
                Vector3 at = crate.transform.position;
                bool held = Physics.Raycast(at + Vector3.up * 0.4f, Vector3.down, out RaycastHit hit, 3f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore);
                float drop = held ? hit.distance - 0.4f : 9f;
                if (drop > 0.12f || drop < -0.2f) write($"  caixa {crate.name} em {at:F1} folga {drop:0.00}");
            }
            foreach (ChallengeAltar altar in ChallengeAltar.all)
            {
                float low = float.MaxValue;
                float high = float.MinValue;
                for (int i = 0; i < 12; i++)
                {
                    Vector3 rim = altar.transform.position + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * 3f;
                    float level = terrain.GetHeight(rim.x, rim.z) - altar.transform.position.y;
                    low = Mathf.Min(low, level);
                    high = Mathf.Max(high, level);
                }
                write($"  altar em {altar.transform.position:F1} chão em volta de {low:0.00} a {high:0.00}");
            }
        }
    }
}
