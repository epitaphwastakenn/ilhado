using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot71GARAGEM
    {
        const float labHeight = 300f;
        static readonly string[] kinds = { "colheitadeira", "trator", "carro", "picape", "jipe", "caminhao", "caminhao_misseis", "apc", "tanque", "helicoptero", "heli_militar", "heli_carga", "f16", "f18", "b2" };

        static Keyboard keyboard;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            keyboard = null;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            Mode("garagemCenso", Census);
            Mode("garagemVolta", Returns);
            Mode("garagemSai", Leaves);
            AutoPilot.ShareMode("garagemSai");
            Mode("garagemTeclas", Keys);
            AutoPilot71GARAGEMRevisao.Register();
        }

        static void Mode(string flag, System.Func<AutoPilot, PlayerAgent, IEnumerator> run)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                if (t > 2f && pilot.Once(flag)) pilot.StartCoroutine(run(pilot, player));
            });
        }

        static void Check(AutoPilot pilot, string name, bool ok, string detail)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK " : "FALHA ") + name + ": " + detail);
        }

        static void End(AutoPilot pilot)
        {
            pilot.Note("GARAGEM total OK=" + passed + " FALHA=" + failed);
            pilot.Leave();
        }

        static int CountGroup(VehicleGroup group) => Vehicle.all.Count(one => one.isRunnable && VehicleSystem.GroupOf(one.kind) == group);

        static bool InCity(Vehicle vehicle)
        {
            foreach (VehicleSpot spot in Game.pois.vehicleSpots)
            {
                if (spot.key == vehicle.spotKey) return spot.poi >= 0 && Game.pois.pois[spot.poi].kind == PoiKind.Town;
            }
            return false;
        }

        static string Listing()
        {
            var text = new StringBuilder();
            foreach (var pair in Vehicle.all.GroupBy(one => one.kind).OrderBy(one => one.Key)) text.Append(' ').Append(pair.Key).Append('=').Append(pair.Count());
            return text.ToString();
        }

        static string Places() => string.Join("|", Vehicle.all.Where(one => one.isRunnable).Select(one => one.kind + one.spotKey).OrderBy(one => one, System.StringComparer.Ordinal));

        static IEnumerator Census(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            int wanted = 30;
            int bad = 0;
            var totals = new int[6];
            var most = new int[6];
            var cities = new int[8];
            MapDefinition map = Game.world.map;
            string firstPlaces = null;
            for (int i = 0; i <= wanted; i++)
            {
                int seed = i == wanted ? 1000 : 1000 + i * 137;
                Game.terrain.GenerateWorld(map, seed, 3);
                yield return null;
                yield return null;
                VehicleSystem.instance.ServerPopulate(null);
                yield return null;
                if (i == wanted)
                {
                    Check(pilot, "mesma semente, mesmos veiculos", Places() == firstPlaces, "semente " + seed);
                    break;
                }
                if (i == 0) firstPlaces = Places();
                int city = Vehicle.all.Count(InCity);
                cities[Mathf.Min(7, city)]++;
                bool fine = city >= 2 && city <= 4;
                for (int g = 0; g < 6; g++)
                {
                    int count = CountGroup((VehicleGroup)g);
                    totals[g] += count;
                    most[g] = Mathf.Max(most[g], count);
                    fine &= count <= VehicleSystem.LimitOf((VehicleGroup)g);
                }
                if (!fine) bad++;
                pilot.Note((fine ? "semente " : "RUIM semente ") + seed + " cidade=" + city + " vagas=" + Game.pois.vehicleSpots.Count + " cidadeVagas=" + Game.pois.vehicleSpots.Count(one => one.poi >= 0 && Game.pois.pois[one.poi].kind == PoiKind.Town) + " total=" + Vehicle.all.Count + Listing());
            }
            for (int g = 0; g < 6; g++) pilot.Note((VehicleGroup)g + ": media " + (totals[g] / (float)wanted).ToString("F2") + ", maximo " + most[g] + ", limite " + VehicleSystem.LimitOf((VehicleGroup)g));
            pilot.Note("carros na cidade (0 a 7): " + string.Join(" ", cities));
            Check(pilot, "limites em " + wanted + " sementes", bad == 0, bad + " fora da regra");
            End(pilot);
        }

        static IList Entries() => (IList)typeof(VehicleSystem).GetField("entries", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(VehicleSystem.instance);

        static System.Reflection.FieldInfo Field(object entry, string name) => entry.GetType().GetField(name);

        static object EntryOf(string key)
        {
            foreach (object entry in Entries())
            {
                if (((VehicleSpot)Field(entry, "spot").GetValue(entry)).key == key) return entry;
            }
            return null;
        }

        static IEnumerator Returns(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            VehicleSystem system = VehicleSystem.instance;
            Vehicle lost = Vehicle.all.First(one => VehicleSystem.GroupOf(one.kind) == VehicleGroup.Ground && (one.transform.position - player.transform.position).magnitude > 90f);
            string key = lost.spotKey;
            int before = CountGroup(VehicleGroup.Ground);
            lost.ApplyDamage(new DamageInfo(99999f, lost.center, Vector3.down, DamageSource.Explosion));
            yield return new WaitForSeconds(1f);
            object entry = EntryOf(key);
            float days = (float)(((double)Field(entry, "returnsAt").GetValue(entry) - Time.timeAsDouble) / Game.world.cycleLength);
            Check(pilot, "volta em 6 dias", (bool)Field(entry, "destroyed").GetValue(entry) && days > 5.9f && days <= 6f, days.ToString("F2") + " dias");
            Game.save.SaveSilently();
            yield return new WaitForSeconds(1f);
            string old = Places();
            int slots = Entries().Count;
            system.ServerPopulate((WorldSave)typeof(SaveSystem).GetField("lastWritten", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(Game.save));
            yield return new WaitForSeconds(1f);
            entry = EntryOf(key);
            Check(pilot, "salvar e abrir guarda tudo", Places() == old && Entries().Count == slots && entry != null && (bool)Field(entry, "destroyed").GetValue(entry), "iguais " + (Places() == old) + ", vagas " + slots + " e " + Entries().Count);
            var made = new List<Vehicle>();
            for (int i = 0; i < 12; i++)
            {
                Vehicle one = system.ServerSpawnAdmin("carro", player.transform);
                if (one != null) made.Add(one);
                yield return null;
            }
            Check(pilot, "painel cria sem limite", made.Count == 12, made.Count + " de 12, terrestres " + CountGroup(VehicleGroup.Ground));
            Field(entry, "returnsAt").SetValue(entry, Time.timeAsDouble);
            yield return new WaitForSeconds(11f);
            Check(pilot, "no limite nao volta", Field(entry, "live").GetValue(entry) as Vehicle == null, "terrestres " + CountGroup(VehicleGroup.Ground));
            foreach (Vehicle one in made) one.NetworkObject.Despawn(true);
            Vector3 slot = ((VehicleSpot)Field(entry, "spot").GetValue(entry)).position;
            Vector3 far = (slot.sqrMagnitude > 1f ? new Vector3(-slot.x, 0f, -slot.z).normalized : Vector3.forward) * 420f;
            player.ServerTeleport(new Vector3(far.x, Mathf.Max(Game.terrain.GetHeight(far.x, far.z), Game.terrain.seaLevel) + 0.3f, far.z), Mathf.Atan2(far.x, far.z) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(11f);
            Check(pilot, "abaixo do limite volta", Field(entry, "live").GetValue(entry) as Vehicle != null, "antes " + before + ", agora " + CountGroup(VehicleGroup.Ground));
            End(pilot);
        }

        static void Hold(bool down) => InputSystem.QueueStateEvent(keyboard, down ? new KeyboardState(Key.F) : new KeyboardState());

        static IEnumerator Leaves(AutoPilot pilot, PlayerAgent player)
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            keyboard = InputSystem.AddDevice<Keyboard>("TesteTeclado");
            if (!Game.isHost)
            {
                yield return Rounds(pilot, player, false);
                yield break;
            }
            player.vitals.godMode = true;
            Vector3 middle = new Vector3(0f, labHeight, 0f);
            GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.layer = Layers.world;
            slab.transform.position = middle + Vector3.down * 0.5f;
            slab.transform.localScale = new Vector3(700f, 1f, 200f);
            for (int i = 0; i < kinds.Length; i++)
            {
                Vehicle made = VehicleSystem.instance.Spawn(kinds[i], middle + new Vector3((i - 7) * 45f, 0.1f, 0f), Quaternion.identity, Swatch.ClothRed);
                made.ServerSetup(made.maxHealth, made.tankLiters);
                made.spotKey = "garagem-" + i;
            }
            yield return new WaitForSeconds(2f);
            if (System.Environment.GetCommandLineArgs().Contains("-garagemJatos"))
            {
                yield return Jets(pilot, player);
                End(pilot);
            }
            else yield return Rounds(pilot, player, true);
        }

        static IEnumerator Jets(AutoPilot pilot, PlayerAgent player)
        {
            foreach (Vehicle old in Vehicle.all.ToList())
            {
                if (old is VehicleJet) old.NetworkObject.Despawn(true);
            }
            Vector3 start;
            float yaw;
            if (AirStrip.all.Count > 0)
            {
                start = AirStrip.all[0].middle;
                yaw = AirStrip.all[0].yaw;
            }
            else VehicleSystem.FindStrip(out start, out yaw);
            foreach (string kind in new[] { "f16", "f18", "b2" })
            {
                foreach (float drop in new[] { 0.1f, 1.5f, 4f })
                {
                    var jet = (VehicleJet)VehicleSystem.instance.Spawn(kind, start + Vector3.up * drop, Quaternion.Euler(0f, yaw, 0f), Swatch.ClothRed);
                    jet.ServerSetup(jet.maxHealth, jet.tankLiters);
                    yield return new WaitForSeconds(7f);
                    player.motor.Teleport(jet.transform.TransformPoint(new Vector3(-jet.shape.extents.x - 0.9f, 0.3f, 0.6f)), yaw + 90f);
                    yield return new WaitForSeconds(0.9f);
                    string state = "vida " + jet.health.Value.ToString("F0") + "/" + jet.maxHealth.ToString("F0") + ", no chao " + jet.isLandedShown + ", altura " + jet.altitude.ToString("F1") + ", km/h " + (jet.speed * 3.6f).ToString("F0");
                    player.seat.RequestEnterRpc(jet.NetworkObjectId);
                    yield return new WaitForSeconds(1f);
                    bool entered = player.seat.isSeated;
                    Hold(true);
                    yield return new WaitForSeconds(0.15f);
                    Hold(false);
                    yield return new WaitForSeconds(1.2f);
                    Check(pilot, kind + " solto a " + drop.ToString("F1") + " m", !jet.isRunnable || entered && !player.seat.isLinked, "entrou " + entered + ", " + state);
                    if (jet != null && jet.IsSpawned) jet.NetworkObject.Despawn(true);
                    yield return new WaitForSeconds(0.5f);
                }
            }
        }

        internal static IEnumerator Fallen(AutoPilot pilot, PlayerAgent player)
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            if (keyboard == null) keyboard = InputSystem.AddDevice<Keyboard>("TesteTeclado");
            yield return Jets(pilot, player);
            pilot.Note("GARAGEM total OK=" + passed + " FALHA=" + failed);
        }

        static void Watch(PlayerAgent player, Vehicle vehicle)
        {
            Vector3 way = vehicle.NearestPoint(player.eyePosition) - player.eyePosition;
            if (way.sqrMagnitude < 0.01f) way = vehicle.center - player.eyePosition;
            Vector3 angles = Quaternion.LookRotation(way).eulerAngles;
            player.motor.Face(angles.y, Mathf.DeltaAngle(0f, angles.x));
        }

        static IEnumerator Rounds(AutoPilot pilot, PlayerAgent player, bool host)
        {
            if (!host)
            {
                GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
                slab.layer = Layers.world;
                slab.transform.position = new Vector3(0f, labHeight - 0.5f, 0f);
                slab.transform.localScale = new Vector3(700f, 1f, 200f);
                float limit = Time.time + 40f;
                while (Time.time < limit && Vehicle.all.Count(one => one.transform.position.y > labHeight - 5f) < kinds.Length) yield return null;
            }
            foreach (string kind in host ? kinds : kinds.Reverse())
            {
                Vehicle vehicle = Vehicle.all.FirstOrDefault(one => one.kind == kind && one.transform.position.y > labHeight - 5f);
                if (vehicle == null)
                {
                    Check(pilot, "sai de " + kind, false, "nao achei o veiculo");
                    continue;
                }
                int left = 0;
                int seated = 0;
                int aimed = 0;
                float[] holds = { 0.05f, 0.15f, 0.3f };
                foreach (float hold in holds)
                {
                    player.motor.Teleport(vehicle.transform.TransformPoint(new Vector3(-vehicle.shape.extents.x - 0.9f, 0.3f, 0.6f)), vehicle.transform.eulerAngles.y + 90f);
                    yield return new WaitForSeconds(0.9f);
                    player.seat.RequestEnterRpc(vehicle.NetworkObjectId);
                    float start = Time.time;
                    while (!player.seat.isSeated && Time.time - start < 3f) yield return null;
                    if (player.seat.isSeated) seated++;
                    yield return new WaitForSeconds(0.5f);
                    if (player.cameraRig != null && !player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
                    yield return new WaitForSeconds(0.6f);
                    Hold(true);
                    float pressed = Time.time;
                    while (Time.time - pressed < hold)
                    {
                        if (!player.seat.isLinked) Watch(player, vehicle);
                        yield return null;
                    }
                    Hold(false);
                    start = Time.time;
                    while (player.seat.isLinked && Time.time - start < 2f) yield return null;
                    if (player.interactor != null && player.interactor.current is Vehicle) aimed++;
                    float outside = Time.time;
                    bool stayed = !player.seat.isLinked;
                    while (Time.time - outside < 1.2f)
                    {
                        if (player.seat.isLinked) stayed = false;
                        else Watch(player, vehicle);
                        if (player.interactor != null && player.interactor.current is Vehicle) aimed++;
                        yield return null;
                    }
                    if (stayed && !vehicle.isLocked) left++;
                    if (player.seat.isLinked)
                    {
                        Hold(true);
                        yield return new WaitForSeconds(0.05f);
                        Hold(false);
                        yield return new WaitForSeconds(0.6f);
                    }
                }
                Check(pilot, "sai de " + kind, left == holds.Length && seated == holds.Length, "entrou " + seated + ", ficou fora " + left + " de " + holds.Length + (aimed > 0 ? ", olhando para o veiculo" : ", sem olhar para ele"));
            }
            float patience = Time.time + 200f;
            while (host && Game.players.Count > 1 && Time.time < patience) yield return null;
            End(pilot);
        }

        static IEnumerator Keys(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Game.world.SkipToDay();
            Game.world.cycleAnchor.Value -= Game.world.dayLength.Value * 0.42f;
            GameObject slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.layer = Layers.world;
            slab.transform.position = new Vector3(0f, labHeight - 0.5f, 0f);
            slab.transform.localScale = new Vector3(300f, 1f, 300f);
            bool before = GameSettings.vehicleKeys;
            GameSettings.vehicleKeys = true;
            foreach (string kind in kinds)
            {
                Vehicle vehicle = VehicleSystem.instance.Spawn(kind, new Vector3(0f, labHeight + 0.1f, 0f), Quaternion.identity, Swatch.ClothRed);
                vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
                if (vehicle.armament != null) vehicle.armament.ServerFill();
                yield return new WaitForSeconds(0.6f);
                for (int seat = 0; seat < Mathf.Min(3, vehicle.seats.Length); seat++)
                {
                    player.seat.ServerEnter(vehicle, seat);
                    yield return new WaitForSeconds(kind == "carro" && seat == 0 ? 14f : 1.2f);
                    yield return Snap(pilot, kind + "_lugar" + seat);
                    pilot.Note(kind + " lugar " + seat + ": " + System.Text.RegularExpressions.Regex.Replace(vehicle.SeatHints(seat), "<[^>]*>", string.Empty));
                    if (kind == "carro" && seat == 0)
                    {
                        GameSettings.vehicleKeys = false;
                        yield return new WaitForSeconds(0.6f);
                        yield return Snap(pilot, "carro_sem_teclas");
                        GameSettings.vehicleKeys = true;
                    }
                    player.seat.ServerLeaveTo(new Vector3(-20f, labHeight + 0.2f, 0f), 0f);
                    yield return new WaitForSeconds(0.3f);
                }
                vehicle.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.2f);
            }
            GameSettings.vehicleKeys = before;
            Game.ui.OpenSettings();
            Game.ui.settings.ShowPage(SettingsPage.Game);
            yield return new WaitForSeconds(1f);
            yield return Snap(pilot, "configuracoes");
            End(pilot);
        }

        static IEnumerator Snap(AutoPilot pilot, string name)
        {
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
        }
    }
}
