using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot89CRIA
    {
        static bool started;
        static int passed;
        static int failed;
        static Vector2 push;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            started = false;
            passed = 0;
            failed = 0;
            push = Vector2.zero;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("criaProva", (pilot, player, t) => Drive(pilot, player, t, Prove));
            AutoPilot.RegisterMode("criaNoite", (pilot, player, t) => Drive(pilot, player, t, Night));
            AutoPilot.RegisterMode("criaVolta", (pilot, player, t) => Drive(pilot, player, t, Reload));
            AutoPilot.RegisterMode("criaRede", (pilot, player, t) => Drive(pilot, player, t, Game.isHost ? Host : Guest));
            AutoPilot.ShareMode("criaRede");
        }

        static void Drive(AutoPilot pilot, PlayerAgent player, float t, System.Func<AutoPilot, PlayerAgent, IEnumerator> routine)
        {
            GameInput.simulatedMove = push;
            if (t < 2f || started) return;
            started = true;
            AnimalSystem.allowStandIns = true;
            pilot.StartCoroutine(routine(pilot, player));
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void End(AutoPilot pilot)
        {
            Still();
            pilot.Note("CRIA total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static void Still()
        {
            push = Vector2.zero;
            GameInput.simulatedSprint = false;
            GameInput.simulatedCrouch = false;
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static float Rough(Vector3 center, float radius)
        {
            float low = float.MaxValue;
            float high = float.MinValue;
            for (int i = 0; i < 48; i++)
            {
                Vector3 spot = center + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * (radius * (1 + i / 12) * 0.25f);
                if (!Game.terrain.IsLand(spot.x, spot.z) || Game.pois.IsInsidePoi(spot, 5f) || Physics.CheckSphere(Ground(spot) + Vector3.up * 1.6f, 1f, Layers.worldMask)) return 99f;
                float height = Game.terrain.GetHeight(spot.x, spot.z);
                low = Mathf.Min(low, height);
                high = Mathf.Max(high, height);
            }
            return high - low;
        }

        static Vector3 Meadow(Vector3 from, float radius)
        {
            var random = new System.Random(5);
            Vector3 best = from;
            float least = 98f;
            for (int i = 0; i < 2500 && least > 1f; i++)
            {
                float angle = (float)random.NextDouble() * 360f;
                Vector3 spot = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (Game.terrain.boundaryRadius * 0.8f * Mathf.Sqrt((float)random.NextDouble()));
                float rough = Rough(spot, radius);
                if (rough >= least) continue;
                least = rough;
                best = spot;
            }
            return Ground(best);
        }

        static IEnumerator Hold(PlayerAgent player, string id)
        {
            for (int attempt = 0; attempt < 2; attempt++)
            {
                if (attempt > 0) player.inventory.ServerClear();
                if (player.inventory.ServerCount(Game.items.IndexOf(id)) == 0) DebugCheats.Give(player, id, id == "trigo" || id == "milho" ? 20 : 1);
                yield return null;
                for (int slot = 0; slot < 9; slot++)
                {
                    if (player.inventory.heldItem != null && player.inventory.heldItem.id == id) yield break;
                    player.inventory.RequestSelectRpc((byte)slot);
                    yield return new WaitForSeconds(0.12f);
                }
            }
        }

        static void Near(PlayerAgent player, AnimalBehaviour animal, float gap = 1.3f)
        {
            Vector3 side = animal.transform.right * (animal.kind.length * 0.3f + gap);
            player.motor.Teleport(Ground(animal.transform.position + side) + Vector3.up * 0.1f, Mathf.Atan2(-side.x, -side.z) * Mathf.Rad2Deg);
        }

        static AnimalBehaviour Spawn(string id, Vector3 center, float x, float z)
        {
            return AnimalSystem.ServerSpawn(id, Ground(center + new Vector3(x, 0f, z)), 0f);
        }

        static void Fence(Vector3 center, float half, bool gate)
        {
            BuildPiece piece = Game.building.catalog.Find("cerca_madeira");
            if (piece == null) return;
            int count = Mathf.RoundToInt(half * 2f / 2.5f);
            for (int side = 0; side < 4; side++)
            {
                Quaternion turn = Quaternion.Euler(0f, side * 90f, 0f);
                for (int i = 0; i < count; i++)
                {
                    if (gate && side == 0 && i == count / 2) continue;
                    Vector3 place = center + turn * new Vector3((i + 0.5f) * 2.5f - half, 0f, half);
                    Game.building.ServerSpawnFor(piece, Ground(place), turn, Game.localPlayer);
                }
            }
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Vector3 field = Meadow(player.transform.position, 22f);
            player.motor.Teleport(field + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(4f);
            pilot.Note("campo " + field.ToString("F1") + " bichos=" + AnimalSystem.Count() + " modo de teste com vaga=" + !AnimalSystem.Exists("onca"));
            AnimalBehaviour cow = Spawn("vaca", field, 4f, 4f);
            AnimalBehaviour hen = Spawn("galinha", field, -4f, 4f);
            AnimalBehaviour rooster = Spawn("galo", field, -4f, 2f);
            AnimalBehaviour sheep = Spawn("ovelha", field, 4f, -4f);
            AnimalBehaviour horse = Spawn("cavalo", field, -5f, -5f);
            Check(pilot, cow != null && hen != null && rooster != null && sheep != null && horse != null, "os cinco bichos da fazenda nascem");
            if (cow == null || horse == null || hen == null || rooster == null || sheep == null)
            {
                End(pilot);
                yield break;
            }
            yield return new WaitForSeconds(1f);
            AnimalBehaviour[] farm = { cow, sheep, horse, hen, rooster };
            for (int round = 0; round < 6; round++)
            {
                float began = Time.time;
                foreach (AnimalBehaviour animal in farm)
                {
                    if (animal.isTamed) continue;
                    yield return Hold(player, animal == hen || animal == rooster ? "milho" : "trigo");
                    Near(player, animal);
                    yield return new WaitForSeconds(0.25f);
                    animal.ServerAct(player);
                }
                if (round == 1) pilot.Shot("comendo");
                while (Time.time < began + 7.3f) yield return null;
            }
            Check(pilot, cow.isTamed && cow.IsMine(player), "vaca vira minha com trigo: nome " + cow.shownName);
            Check(pilot, sheep.isTamed && horse.isTamed && hen.isTamed && rooster.isTamed, "ovelha, cavalo, galinha e galo tambem");
            yield return Hold(player, "balde");
            cow.ServerFill();
            cow.ServerAge(0.9f, true);
            Near(player, cow);
            yield return new WaitForSeconds(0.3f);
            string prompt = cow.GetPrompt(player);
            int before = player.inventory.ServerCount(Game.items.IndexOf("leite"));
            bool milked = cow.ServerAct(player);
            Check(pilot, milked && player.inventory.ServerCount(Game.items.IndexOf("leite")) > before, "ordenhar com balde: \"" + prompt + "\" pronto=" + cow.hasProduct);
            yield return Hold(player, "tesoura_tosa");
            for (int i = 0; i < 5; i++)
            {
                sheep.ServerFill();
                sheep.ServerAge(0.5f, true);
            }
            Near(player, sheep);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, sheep.ServerAct(player) && player.inventory.ServerCount(Game.items.IndexOf("la")) > 0, "tosar com tesoura");

            yield return Hold(player, "laco");
            AnimalBehaviour wild = Spawn("porco", field, 6f, 0f);
            player.motor.Teleport(field + Vector3.up * 0.2f, 90f);
            yield return new WaitForSeconds(0.5f);
            Vector3 way = wild.transform.position + Vector3.up * 0.5f - player.eyePosition;
            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
            yield return null;
            Check(pilot, AnimalFarm.LassoTarget(player) == wild, "a mira do laço acha o porco a " + way.magnitude.ToString("F1") + " m");
            wild.LassoRpc();
            yield return new WaitForSeconds(0.5f);
            Check(pilot, wild.isLeashed, "porco laçado");
            pilot.Shot("laco");
            push = new Vector2(0f, 1f);
            float limit = Time.time + 26f;
            player.motor.Face(270f, 0f);
            while (Time.time < limit && wild.isLeashed && wild.trustNow < AnimalBehaviour.calmTrust)
            {
                player.motor.Face(Mathf.Repeat(Time.time * 24f, 360f), 0f);
                yield return null;
            }
            yield return new WaitForSeconds(3f);
            Still();
            yield return new WaitForSeconds(2.5f);
            float gap = Vector3.Distance(wild.transform.position, player.transform.position);
            Check(pilot, wild.isLeashed && gap < 6f, "porco cansa de puxar e vem pela corda: distancia " + gap.ToString("F1") + " confianca " + wild.trustNow.ToString("F0"));

            Fence(field, 10f, false);
            yield return new WaitForSeconds(1.5f);
            foreach (AnimalBehaviour animal in new[] { cow, hen, rooster, sheep, wild }) animal.Settle(Ground(field + new Vector3(Random.Range(-4f, 4f), 0f, Random.Range(-4f, 4f))));
            player.motor.Teleport(Ground(field + Vector3.forward * 3f) + Vector3.up * 0.2f, 0f);
            yield return new WaitForSeconds(5f);
            FarmPen pen = FarmFences.PenAt(field);
            bool fenced = Game.building.catalog.Find("cerca_madeira") != null;
            if (fenced) Check(pilot, pen != null && pen.closed, "curral fechado: " + (pen != null ? pen.area.ToString("F0") + " m2" : "nenhum"));
            if (fenced) Check(pilot, wild.isTamed, "porco levado para o curral vira meu");
            foreach (AnimalBehaviour animal in new[] { cow, hen, rooster, sheep, wild }) if (animal.leadBy != null) animal.ServerLead(null);
            if (!wild.isTamed) wild.ServerTame(player);
            foreach (AnimalBehaviour animal in new[] { cow, hen, rooster, sheep, wild }) animal.ServerOrder(false);
            yield return new WaitForSeconds(28f);
            int outside = 0;
            float moved = 0f;
            foreach (AnimalBehaviour animal in new[] { cow, hen, rooster, sheep, wild })
            {
                Vector3 offset = animal.transform.position - field;
                if (Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.z)) > 10.2f) outside++;
                moved += new Vector2(offset.x, offset.z).magnitude;
            }
            Check(pilot, outside == 0, "a cerca segura os cinco por 28 s (fora: " + outside + ", media do centro " + (moved / 5f).ToString("F1") + " m)");
            player.motor.Teleport(Ground(field + new Vector3(0f, 0f, 9f)) + Vector3.up * 0.1f, 180f);
            player.motor.Face(180f, 12f);
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("curral");
            yield return new WaitForSeconds(0.3f);

            hen.ServerAge(0.01f, true);
            for (int i = 0; i < 3; i++)
            {
                hen.ServerFill();
                rooster.ServerFill();
                yield return null;
            }
            int count = AnimalSystem.Count("pintinho");
            hen.Settle(Ground(field));
            rooster.Settle(Ground(field + Vector3.right * 2f));
            limit = Time.time + 75f;
            while (Time.time < limit && !hen.isCarrying) yield return new WaitForSeconds(0.5f);
            Check(pilot, hen.isCarrying, "galinha e galo alimentados formam ninhada");
            hen.ServerAge(0.4f, true);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, AnimalSystem.Count("pintinho") > count, "nascem pintinhos: " + (AnimalSystem.Count("pintinho") - count));
            AnimalBehaviour chick = AnimalSystem.Nearest(field, 20f, "pintinho");
            int adults = AnimalSystem.Count("galinha") + AnimalSystem.Count("galo");
            for (int i = 0; i < 4 && chick != null && chick.IsSpawned; i++)
            {
                chick.ServerFill();
                chick.ServerAge(0.45f, true);
            }
            yield return new WaitForSeconds(0.5f);
            Check(pilot, AnimalSystem.Count("galinha") + AnimalSystem.Count("galo") > adults, "pintinho cresce");

            yield return Ride(pilot, player, horse, field);

            AnimalBehaviour parrot = Spawn("papagaio", field, 2f, 0f);
            if (parrot != null)
            {
                player.motor.Teleport(Ground(field) + Vector3.up * 0.2f, 0f);
                parrot.ServerTame(player);
                parrot.Settle(Ground(player.transform.position + Vector3.right));
                yield return null;
                player.inventory.ServerClear();
                yield return new WaitForSeconds(0.4f);
                bool perched = parrot.ServerAct(player);
                int spoken = SpeechBubbles.spokenCount;
                yield return new WaitForSeconds(10f);
                Check(pilot, perched && parrot.isPerched && Vector3.Distance(parrot.transform.position, player.transform.position) < 2f, "papagaio no ombro");
                Check(pilot, SpeechBubbles.spokenCount > spoken, "papagaio falou: " + SpeechBubbles.lastSpoken);
                player.cameraRig.SetThirdPerson(true);
                player.motor.Face(200f, 8f);
                yield return new WaitForSeconds(1f);
                pilot.Shot("papagaio");
                yield return new WaitForSeconds(0.3f);
                player.cameraRig.SetThirdPerson(false);
            }
            horse.Settle(Ground(field + Vector3.right * 16f));
            yield return new WaitForSeconds(0.5f);
            foreach (AnimalBehaviour animal in AnimalSystem.all) if (animal.isTamed) pilot.Note("GUARDA " + Line(animal));
            Check(pilot, Game.save.SaveSilently(), "mundo salvo em " + Game.save.currentWorldName);
            End(pilot);
        }

        static string Line(AnimalBehaviour animal) => animal.id + "|" + animal.petName.Value + "|" + animal.owner + "|sela=" + animal.isSaddled + "|idade=" + animal.ageDays.ToString("F2") + "|pronto=" + animal.hasProduct + "|" + animal.transform.position.ToString("F0");

        static IEnumerator Ride(AutoPilot pilot, PlayerAgent player, AnimalBehaviour horse, Vector3 field)
        {
            yield return Hold(player, "sela");
            horse.Settle(Ground(field + new Vector3(0f, 0f, -18f)));
            yield return new WaitForSeconds(0.3f);
            Near(player, horse);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, horse.ServerAct(player) && horse.isSaddled, "sela no cavalo");
            player.inventory.RequestSelectRpc(8);
            yield return new WaitForSeconds(0.5f);
            Near(player, horse);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, horse.ServerAct(player), "montar");
            yield return new WaitForSeconds(0.8f);
            Check(pilot, player.seat.isMounted && horse.riderNow == player, "montado, altura do olho " + (player.eyePosition.y - player.transform.position.y).ToString("F2"));
            if (!player.seat.isMounted) yield break;
            pilot.Shot("montado_primeira");
            yield return new WaitForSeconds(0.3f);
            player.cameraRig.SetThirdPerson(true);
            player.motor.Face(player.seat.mountHeading + 125f, 6f);
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("montado_lado");
            yield return new WaitForSeconds(0.3f);
            Vector3 hill = Hill(field);
            player.motor.Teleport(Ground(hill) + Vector3.up * 0.1f, 0f);
            Vector3 up = Uphill(hill);
            float yaw = Mathf.Atan2(up.x, up.z) * Mathf.Rad2Deg;
            player.motor.Face(yaw, 6f);
            yield return new WaitForSeconds(0.5f);
            push = new Vector2(0f, 1f);
            yield return new WaitForSeconds(2f);
            float shake = 0f;
            float top = 0f;
            float rise = player.transform.position.y;
            int frames = 0;
            float lastEye = player.eyePosition.y;
            float lastStep = 0f;
            float lastTime = Time.time;
            for (float until = Time.time + 3.5f; Time.time < until;)
            {
                yield return new WaitForEndOfFrame();
                float dt = Mathf.Max(0.001f, Time.time - lastTime);
                lastTime = Time.time;
                float step = (player.eyePosition.y - lastEye) / dt;
                lastEye = player.eyePosition.y;
                if (frames++ > 2) shake = Mathf.Max(shake, Mathf.Abs(step - lastStep));
                lastStep = step;
                top = Mathf.Max(top, new Vector2(player.motor.velocity.x, player.motor.velocity.z).magnitude);
            }
            rise = player.transform.position.y - rise;
            Check(pilot, top > 2.5f, "trote no morro: " + top.ToString("F1") + " m/s, subiu " + rise.ToString("F1") + " m, maior tranco da vista " + shake.ToString("F2") + " m/s");
            yield return new WaitForEndOfFrame();
            pilot.Shot("trote_morro");
            player.motor.Teleport(Ground(field + new Vector3(0f, 0f, -24f)) + Vector3.up * 0.1f, 0f);
            player.motor.Face(0f, 4f);
            GameInput.simulatedSprint = true;
            top = 0f;
            float peak = -99f;
            float takeoff = 99f;
            bool asked = false;
            for (float until = Time.time + 5.5f; Time.time < until;)
            {
                yield return null;
                top = Mathf.Max(top, new Vector2(player.motor.velocity.x, player.motor.velocity.z).magnitude);
                if (asked) peak = Mathf.Max(peak, player.transform.position.y - takeoff);
                if (!asked && player.transform.position.z > field.z - 14f)
                {
                    asked = true;
                    GameInput.SimulatePress(GameButton.Jump);
                    takeoff = player.transform.position.y;
                    yield return new WaitForSeconds(0.28f);
                    yield return new WaitForEndOfFrame();
                    pilot.Shot("salto");
                }
                if (player.transform.position.z > field.z + 4f) break;
            }
            Still();
            bool over = player.transform.position.z > field.z - 9f;
            Check(pilot, top > 8f, "galope: " + top.ToString("F1") + " m/s, folego " + player.motor.rideBreath.ToString("F2"));
            Check(pilot, peak > 1.2f && over, "salto de " + peak.ToString("F2") + " m, passou a cerca=" + over);
            yield return new WaitForSeconds(2.5f);
            GameInput.SimulatePress(GameButton.Jump);
            player.motor.Face(player.seat.mountHeading + 115f, 4f);
            yield return new WaitForSeconds(0.85f);
            yield return new WaitForEndOfFrame();
            Check(pilot, horse.isRearing, "parado, o pulo empina");
            pilot.Shot("empinar");
            yield return new WaitForSeconds(1.8f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1f);
            Check(pilot, !player.seat.isMounted && !horse.isRidden && player.motor.isGrounded, "descer");
            Near(player, horse, 1.6f);
            player.motor.Teleport(Ground(field + new Vector3(30f, 0f, -30f)) + Vector3.up * 0.2f, 0f);
            horse.Settle(Ground(field + new Vector3(-14f, 0f, -24f)));
            yield return new WaitForSeconds(1f);
            player.seat.AskWhistle();
            yield return new WaitForSeconds(13f);
            float gap = Vector3.Distance(horse.transform.position, player.transform.position);
            Check(pilot, gap < 6f, "assobio traz o cavalo: ficou a " + gap.ToString("F1") + " m");
        }

        static Vector3 Uphill(Vector3 spot)
        {
            float x = Game.terrain.GetHeight(spot.x + 2f, spot.z) - Game.terrain.GetHeight(spot.x - 2f, spot.z);
            float z = Game.terrain.GetHeight(spot.x, spot.z + 2f) - Game.terrain.GetHeight(spot.x, spot.z - 2f);
            return new Vector3(x, 0f, z).normalized;
        }

        static Vector3 Hill(Vector3 fallback)
        {
            var random = new System.Random(9);
            for (int i = 0; i < 4000; i++)
            {
                float angle = (float)random.NextDouble() * 360f;
                Vector3 spot = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * (Game.terrain.boundaryRadius * 0.75f * Mathf.Sqrt((float)random.NextDouble()));
                if (!Game.terrain.IsLand(spot.x, spot.z) || Game.pois.IsInsidePoi(spot, 8f)) continue;
                Vector3 up = Uphill(spot);
                bool good = true;
                for (int step = 0; step <= 8 && good; step++)
                {
                    Vector3 a = Ground(spot + up * (step * 3f));
                    Vector3 b = Ground(spot + up * (step * 3f + 3f));
                    float slope = (b.y - a.y) / 3f;
                    good = slope > 0.22f && slope < 0.55f && !Physics.CheckSphere(a + Vector3.up * 1.8f, 1.1f, Layers.worldMask);
                }
                if (good) return spot;
            }
            return fallback;
        }

        static Vector3 Shore(out Vector3 sea)
        {
            sea = Vector3.forward;
            for (int i = 0; i < 72; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 5f, 0f) * Vector3.forward;
                for (float far = Game.terrain.boundaryRadius; far > 60f; far -= 4f)
                {
                    Vector3 spot = way * far;
                    if (!Game.terrain.IsLand(spot.x, spot.z)) continue;
                    Vector3 deep = spot + way * 34f;
                    if (Game.terrain.GetHeight(deep.x, deep.z) < Game.terrain.WaterLevelAt(deep.x, deep.z) - 2.2f && deep.magnitude < Game.terrain.boundaryRadius - 20f)
                    {
                        sea = way;
                        return Ground(spot);
                    }
                    break;
                }
            }
            return Vector3.zero;
        }

        static StructurePiece Put(string id, Vector3 place, float yaw)
        {
            BuildPiece piece = Game.building.catalog.Find(id);
            return piece != null ? Game.building.ServerSpawnFor(piece, Ground(place), Quaternion.Euler(0f, yaw, 0f), Game.localPlayer) : null;
        }

        static IEnumerator Sharp(AutoPilot pilot, string name)
        {
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Night(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Vector3 field = Meadow(player.transform.position, 22f);
            player.motor.Teleport(field + new Vector3(0f, 0.3f, 4f), 180f);
            yield return new WaitForSeconds(3f);
            Fence(field, 10f, true);
            StructurePiece gatePiece = Put("porteira", field + new Vector3(1.25f, 0f, 10f), 0f);
            StructurePiece lonePiece = Put("porteira", field + new Vector3(0f, 0f, 17f), 0f);
            StructurePiece troughPiece = Put("cocho", field + new Vector3(-5f, 0f, -5f), 0f);
            StructurePiece nestPiece = Put("ninho", field + new Vector3(5f, 0f, -5f), 0f);
            yield return new WaitForSeconds(2f);
            FarmPen pen = FarmFences.PenAt(field);
            Check(pilot, pen != null && pen.closed, "porteira fechada completa o curral");
            AnimalBehaviour cow = Spawn("vaca", field, 2f, 2f);
            AnimalBehaviour hen = Spawn("galinha", field, 3f, -2f);
            AnimalBehaviour horse = Spawn("camelo", field, 0f, -4f);
            foreach (AnimalBehaviour animal in new[] { cow, hen, horse })
            {
                animal.ServerTame(player);
                animal.ServerOrder(false);
            }
            FarmTrough trough = troughPiece != null ? troughPiece.GetComponentInChildren<FarmTrough>() : null;
            yield return Hold(player, "trigo");
            if (trough != null)
            {
                player.motor.Teleport(Ground(trough.transform.position + Vector3.forward * 1.6f) + Vector3.up * 0.1f, 180f);
                yield return new WaitForSeconds(0.4f);
                pilot.Note("cocho: " + trough.GetPrompt(player));
                trough.Interact(player);
                yield return new WaitForSeconds(0.4f);
            }
            player.inventory.ServerClear();
            cow.ServerAge(0.5f, true);
            float hungry = cow.fedNow;
            float limit = Time.time + 45f;
            while (Time.time < limit && cow.fedNow < 90f) yield return new WaitForSeconds(0.5f);
            Check(pilot, cow.fedNow > hungry + 20f, "vaca come sozinha no cocho: " + hungry.ToString("F0") + " para " + cow.fedNow.ToString("F0") + ", sobra " + (trough != null ? trough.amount.Value.ToString("F0") : "sem cocho"));
            Vector3 eat = cow.transform.position + new Vector3(3f, 0f, 2.4f);
            player.motor.Teleport(Ground(eat) + Vector3.up * 0.1f, 0f);
            Vector3 look = cow.transform.position - player.transform.position;
            player.motor.Face(Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg, 14f);
            yield return new WaitForSeconds(0.5f);
            yield return Sharp(pilot, "cocho");
            for (int i = 0; i < 4; i++)
            {
                hen.ServerFill();
                hen.ServerAge(0.3f, true);
            }
            yield return new WaitForSeconds(0.3f);
            Check(pilot, !hen.hasProduct && nestPiece != null, "ovo vai para o ninho");

            Near(player, cow, 1.6f);
            yield return new WaitForSeconds(0.3f);
            Game.ui.animal.Show(cow);
            yield return new WaitForSeconds(0.7f);
            yield return Sharp(pilot, "tela_cuidar");
            Game.ui.animal.Close();

            player.inventory.ServerClear();
            DebugCheats.Give(player, "pistola", 1);
            DebugCheats.Give(player, "sela", 1);
            yield return Hold(player, "sela");
            horse.Settle(Ground(field + new Vector3(0f, 0f, -2f)));
            Near(player, horse);
            yield return new WaitForSeconds(0.3f);
            horse.ServerAct(player);
            yield return Hold(player, "pistola");
            Near(player, horse);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, horse.ServerAct(player), "montar no camelo com pistola na mão");
            yield return new WaitForSeconds(1f);
            player.cameraRig.SetThirdPerson(true);
            player.motor.Face(player.seat.mountHeading + 60f, 4f);
            yield return new WaitForSeconds(1.2f);
            yield return Sharp(pilot, "camelo_pistola");
            int shots = player.inventory.heldStack.data;
            GameInput.simulatedFireFrame = Time.frameCount + 1;
            yield return new WaitForSeconds(0.6f);
            pilot.Note("municao antes " + shots + " depois " + player.inventory.heldStack.data + " bloqueado=" + !player.seat.canShoot);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.5f);
            yield return Sharp(pilot, "camelo_primeira");
            player.motor.Teleport(Ground(field + new Vector3(0f, 0f, 14.4f)) + Vector3.up * 0.1f, 0f);
            player.motor.Face(0f, 22f);
            yield return new WaitForSeconds(0.8f);
            Door gate = lonePiece != null ? lonePiece.GetComponentInChildren<Door>() : null;
            string prompt = player.interactor.currentPrompt;
            if (gate != null) pilot.Note("porteira alcance=" + InteractSight.ServerReaches(player, gate) + " distancia=" + Vector3.Distance(player.eyePosition, gate.transform.position + Vector3.up * (BuildingSystem.doorHeight * 0.5f)).ToString("F2") + " alvo=" + (player.interactor.current == (IInteractable)gate) + " pode=" + player.interactor.canInteract + " dono=" + gate.IsAllowed(player));
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.2f);
            Check(pilot, gate != null && gate.open.Value && player.seat.isMounted, "abre a porteira sem descer: \"" + prompt + "\"");
            yield return Sharp(pilot, "porteira_montado");
            Vector3 shore = Shore(out Vector3 sea);
            if (shore != Vector3.zero)
            {
                player.motor.Teleport(shore + Vector3.up * 0.1f, 0f);
                player.motor.Face(Mathf.Atan2(sea.x, sea.z) * Mathf.Rad2Deg, 8f);
                push = new Vector2(0f, 1f);
                yield return new WaitForSeconds(11f);
                float wet = Game.terrain.WaterLevelAt(player.transform.position.x, player.transform.position.z) - player.transform.position.y;
                float floor = Game.terrain.WaterLevelAt(player.transform.position.x, player.transform.position.z) - Game.terrain.GetHeight(player.transform.position.x, player.transform.position.z);
                Check(pilot, wet < 1.7f && floor > 1.8f, "montado nada no fundo: agua de " + floor.ToString("F1") + " m, afunda " + wet.ToString("F2") + " m");
                player.cameraRig.SetThirdPerson(true);
                yield return new WaitForSeconds(0.6f);
                yield return Sharp(pilot, "nadando");
                push = Vector2.zero;
                player.cameraRig.SetThirdPerson(false);
                player.motor.Teleport(Ground(field) + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.5f);
            }
            player.motor.Face(0f, -20f);
            yield return new WaitForSeconds(0.4f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1f);
            Check(pilot, !player.seat.isMounted, "descer olhando para cima");

            Game.world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value - 20f;
            cow.Settle(Ground(field + new Vector3(0f, 0f, 22f)));
            player.motor.Teleport(Ground(field + new Vector3(4f, 0f, 14f)) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(2f);
            AnimalFarm.ServerProwl(cow, 6f);
            limit = Time.time + 75f;
            bool came = false;
            float nearest = 999f;
            while (Time.time < limit && cow != null && cow.isAlive)
            {
                foreach (AnimalBehaviour animal in AnimalSystem.all)
                {
                    if (animal == null || animal.hunted != cow) continue;
                    came = true;
                    nearest = Mathf.Min(nearest, Vector3.Distance(animal.transform.position, cow.transform.position));
                }
                yield return new WaitForSeconds(0.5f);
            }
            Check(pilot, came, "predador vem atrás da vaca solta: chegou a " + nearest.ToString("F1") + " m, vaca viva=" + (cow != null && cow.isAlive));
            Check(pilot, hen.isAlive && horse.isAlive, "os outros ficam em paz");
            End(pilot);
        }

        static IEnumerator Reload(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            float limit = Time.time + 20f;
            while (AnimalFarm.waitingCount > 0 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(3f);
            int owned = 0;
            int saddled = 0;
            foreach (AnimalBehaviour animal in AnimalSystem.all)
            {
                if (!animal.isTamed) continue;
                owned++;
                if (animal.isSaddled) saddled++;
                pilot.Note("VOLTOU " + Line(animal));
            }
            Check(pilot, owned >= 7 && saddled == 1, "voltaram " + owned + " bichos, com sela " + saddled);
            End(pilot);
        }

        static IEnumerator Host(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Vector3 field = Meadow(player.transform.position, 22f);
            player.motor.Teleport(field + Vector3.up * 0.3f, 0f);
            float limit = Time.time + 90f;
            while (Game.players.Count < 2 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(5f);
            PlayerAgent guest = null;
            foreach (PlayerAgent other in Game.players) if (other != player) guest = other;
            if (guest == null)
            {
                Check(pilot, false, "convidado entrou");
                End(pilot);
                yield break;
            }
            guest.vitals.godMode = true;
            DebugCheats.Give(guest, "sela", 1);
            DebugCheats.Give(guest, "trigo", 20);
            DebugCheats.Give(guest, "laco", 1);
            guest.ServerTeleport(field + new Vector3(3f, 0.3f, 0f), 0f);
            yield return new WaitForSeconds(2f);
            AnimalBehaviour horse = Spawn("cavalo", field, 5f, 2f);
            horse.ServerTame(guest);
            limit = Time.time + 60f;
            while (!horse.isRidden && Time.time < limit) yield return null;
            Check(pilot, horse.isRidden && horse.riderNow == guest, "dono da sala ve o convidado montado");
            float top = 0f;
            float apart = 0f;
            float peak = 0f;
            yield return new WaitForSeconds(1.4f);
            Vector3 last = horse.transform.position;
            int jumps = 0;
            float worst = 0f;
            float shotAt = Time.time + 1.2f;
            for (float until = Time.time + 9f; Time.time < until;)
            {
                yield return new WaitForEndOfFrame();
                if (!horse.isRidden) break;
                float step = (horse.transform.position - last).magnitude;
                worst = Mathf.Max(worst, step - 13f * Time.deltaTime);
                if (step > 13f * Time.deltaTime + 0.25f) jumps++;
                top = Mathf.Lerp(top, step / Mathf.Max(0.001f, Time.deltaTime), 0.1f);
                peak = Mathf.Max(peak, top);
                if (shotAt > 0f && Time.time > shotAt)
                {
                    shotAt = 0f;
                    pilot.Shot("rede_convidado_montado");
                }
                last = horse.transform.position;
                apart = Mathf.Max(apart, Vector3.Distance(horse.transform.position, guest.transform.position));
                Vector3 way = horse.transform.position - player.transform.position;
                player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f);
            }
            pilot.Note("passos maiores que o galope: " + jumps + ", pior sobra " + worst.ToString("F2") + " m");
            Check(pilot, peak > 4f && peak < 16f && apart < 2.5f && jumps < 4, "convidado anda a " + peak.ToString("F1") + " m/s na tela do dono, cavalo longe do cavaleiro no maximo " + apart.ToString("F2") + " m");
            yield return new WaitForSeconds(14f);
            Check(pilot, !horse.isRidden, "convidado desceu");
            End(pilot);
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent player)
        {
            AnimalBehaviour horse = null;
            float limit = Time.time + 80f;
            while (Time.time < limit)
            {
                foreach (AnimalBehaviour animal in AnimalSystem.all) if (animal.isTamed && animal.IsMine(player)) horse = animal;
                if (horse != null) break;
                yield return new WaitForSeconds(0.3f);
            }
            Check(pilot, horse != null, "convidado ve o cavalo dele: " + (horse != null ? horse.shownName : "nenhum"));
            if (horse == null)
            {
                End(pilot);
                yield break;
            }
            yield return new WaitForSeconds(1f);
            for (int slot = 0; slot < 9; slot++)
            {
                if (player.inventory.heldItem != null && player.inventory.heldItem.id == "sela") break;
                player.inventory.RequestSelectRpc((byte)slot);
                yield return new WaitForSeconds(0.5f);
            }
            Near(player, horse);
            yield return new WaitForSeconds(0.6f);
            pilot.Note("aviso: " + horse.GetPrompt(player));
            horse.AskAct();
            yield return new WaitForSeconds(1f);
            Check(pilot, horse.isSaddled, "convidado sela");
            player.inventory.RequestSelectRpc(8);
            yield return new WaitForSeconds(0.6f);
            Near(player, horse);
            yield return new WaitForSeconds(0.6f);
            horse.AskAct();
            yield return new WaitForSeconds(1.2f);
            Check(pilot, player.seat.isMounted, "convidado monta");
            push = new Vector2(0f, 1f);
            GameInput.simulatedSprint = true;
            float top = 0f;
            for (float until = Time.time + 6f; Time.time < until;)
            {
                player.motor.Face(Mathf.Repeat(Time.time * 30f, 360f), 4f);
                top = Mathf.Max(top, new Vector2(player.motor.velocity.x, player.motor.velocity.z).magnitude);
                yield return null;
            }
            pilot.Shot("rede_eu_montado");
            Still();
            Check(pilot, top > 5f, "galope do convidado " + top.ToString("F1") + " m/s");
            yield return new WaitForSeconds(4f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.5f);
            Check(pilot, !player.seat.isMounted && player.motor.isGrounded, "convidado desce no chao: montado=" + player.seat.isMounted + " chao=" + player.motor.isGrounded + " nadando=" + player.motor.isSwimming + " em " + player.transform.position.ToString("F1") + " terreno " + Game.terrain.GetHeight(player.transform.position.x, player.transform.position.z).ToString("F1"));
            yield return new WaitForSeconds(6f);
            End(pilot);
        }
    }
}
