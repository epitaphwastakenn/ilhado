using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6GRAFICOS
    {
        [DefaultExecutionOrder(1000)]
        sealed class MenuTripod : MonoBehaviour
        {
            float shownFor;
            int taken;

            void LateUpdate()
            {
                if (Game.session == null || Game.ui == null || Game.session.state != SessionState.Menu) return;
                shownFor += Time.unscaledDeltaTime;
                if (shownFor < 2.4f + taken * 1.7f || taken > 5) return;
                var pilot = FindAnyObjectByType<AutoPilot>();
                if (pilot != null) pilot.Shot("menu_" + taken);
                taken++;
            }
        }

        static void WatchMenu()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-fotoMenu") < 0) return;
            var holder = new GameObject("[Tripe do menu]");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<MenuTripod>();
        }

        static float Amount(string[] words, int index, float fallback) => words.Length > index && float.TryParse(words[index], NumberStyles.Float, CultureInfo.InvariantCulture, out float value) ? value : fallback;

        static void Gaze(PlayerAgent player, float yaw, float pitch)
        {
            for (int i = 0; i < 3; i++) AutoPilot5ST.Aim(player, player.cameraRig.eyePosition + Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward * 40f);
        }

        static Vehicle Garage(PlayerAgent player, string kind, float ahead)
        {
            Vector3 way = player.transform.forward;
            Vector3 spot = player.transform.position + way * ahead;
            spot.y = Game.terrain.GetHeight(spot.x, spot.z);
            Vector3 up = Game.terrain.GetNormal(spot.x, spot.z);
            Vehicle vehicle = VehicleSystem.instance.Spawn(kind, spot + Vector3.up * 0.4f, Quaternion.LookRotation(Vector3.ProjectOnPlane(way, up), up), Swatch.ClothRed);
            if (vehicle != null) vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            return vehicle;
        }

        static void Hang(PlayerAgent player, string id, Vector3 from, Vector3 target)
        {
            BuildPiece piece = Game.building.catalog.Find(id);
            if (piece == null) return;
            Physics.SyncTransforms();
            if (Game.building.TrySnap(piece, new Ray(from, (target - from).normalized), 0f, out Vector3 position, out Quaternion rotation)) Game.building.ServerSpawnFor(piece, position, rotation, player);
        }

        static Vector3 Cabin(PlayerAgent player, string tier, float ahead)
        {
            const float cell = BuildingSystem.cellSize;
            Vector3 site = player.transform.position + player.transform.forward * ahead;
            float top = float.MinValue;
            for (int x = -4; x <= 4; x++)
            {
                for (int z = -3; z <= 3; z++) top = Mathf.Max(top, Game.terrain.GetHeight(site.x + x * 1.15f, site.z + z));
            }
            site.y = top + 0.14f;
            for (int x = 0; x < 3; x++)
            {
                for (int z = 0; z < 2; z++)
                {
                    Vector3 middle = site + new Vector3((x - 1) * cell, 0f, (z - 0.5f) * cell);
                    Put("fundacao_" + tier, middle, 0f, player);
                    if (z == 0) Put((x == 1 ? "batente_" : "janela_") + tier, middle + Vector3.back * cell * 0.5f, 0f, player);
                    else Put("parede_" + tier, middle + Vector3.forward * cell * 0.5f, 0f, player);
                    if (x == 0) Put((z > 0 ? "parede_" : "janela_") + tier, middle + Vector3.left * cell * 0.5f, 90f, player);
                    if (x == 2) Put("parede_" + tier, middle + Vector3.right * cell * 0.5f, 90f, player);
                    Put("piso_" + tier, middle + Vector3.up * BuildingSystem.storeyHeight, 0f, player);
                }
            }
            Put("cama", site + new Vector3(-3.7f, 0f, 1.7f), 0f, player);
            Put("bancada", site + new Vector3(-0.6f, 0f, 2.35f), 180f, player);
            Put("caixa_madeira", site + new Vector3(-3.8f, 0f, -0.5f), 90f, player);
            Put("armario_madeira", site + new Vector3(3.9f, 0f, 2.3f), 180f, player);
            Vector3 room = site + new Vector3(0f, 1.7f, 0f);
            Hang(player, "tocha_parede", room, site + new Vector3(-2.4f, 1.75f, 2.9f));
            Hang(player, "tocha_parede", room, site + new Vector3(4.4f, 1.75f, 1.2f));
            Hang(player, "lampiao_mesa", room + Vector3.up * 0.2f, site + new Vector3(-3.8f, 0.76f, -0.5f));
            Hang(player, "lampiao_teto", room, site + new Vector3(0f, 3f, 0.1f));
            Vector3 yard = site + new Vector3(0f, 1.6f, -6f);
            Hang(player, "poste_madeira", yard, OnGround(site + new Vector3(3.4f, 0f, -5.4f)));
            Hang(player, "braseiro", yard, OnGround(site + new Vector3(-3.6f, 0f, -6.2f)));
            return site;
        }

        static IEnumerator<float> Direct(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            player.cameraRig.SetThirdPerson(false);
            tripod = new GameObject("[Tripe]").AddComponent<Tripod>();
            tripod.pilot = pilot;
            List<Vista> plan = null;
            Vehicle car = null;
            Vector3 home = player.transform.position;
            foreach (string raw in File.ReadAllLines(Arg("-roteiro", "roteiro.txt")))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                string[] words = line.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
                switch (words[0])
                {
                    case "mapas":
                        if (System.Array.IndexOf(words, pilot.mapNumber.ToString()) < 1)
                        {
                            pilot.Note("fim do roteiro neste mapa");
                            yield break;
                        }
                        break;
                    case "hora":
                        bool night = words[1][0] == 'n';
                        SetClock(night, float.Parse(words[1].Substring(1), CultureInfo.InvariantCulture), (int)Amount(words, 2, 1f));
                        yield return 4f;
                        break;
                    case "limpo":
                        AutoPilot6CLIMA.Force(WeatherKind.Clear, 0f);
                        yield return 2f;
                        break;
                    case "clima":
                        if (WeatherPlan.TryParse(words[1], out WeatherKind kind)) AutoPilot6CLIMA.Force(kind, Amount(words, 2, 90f), Amount(words, 3, 1f), Amount(words, 4, 35f));
                        yield return 3f;
                        break;
                    case "preset":
                        GraphicsOptions.preset.Set((int)Amount(words, 1, 2f));
                        yield return 1f;
                        break;
                    case "hud": Game.ui.hud.gameObject.SetActive(words[1] == "1"); break;
                    case "vista":
                        plan ??= Plan();
                        foreach (Vista vista in plan)
                        {
                            if (vista.name != words[1]) continue;
                            tripod.vista = vista;
                            tripod.active = true;
                            player.motor.Teleport(vista.eye - Vector3.up * 1.62f, Quaternion.LookRotation(vista.forward).eulerAngles.y);
                        }
                        yield return 1.5f;
                        break;
                    case "lugar":
                        if (AutoPilot6CLIMA.Seat(words[1], out Vector3 position, out float yaw))
                        {
                            tripod.active = false;
                            player.motor.Teleport(position + Vector3.up * 0.25f, yaw + Amount(words, 2, 0f));
                            AutoPilot6CLIMA.OpenDoors(position);
                            yield return 1.2f;
                            Gaze(player, yaw + Amount(words, 2, 0f), Amount(words, 3, 0f));
                            yield return 0.6f;
                        }
                        else pilot.Note("sem lugar " + words[1]);
                        break;
                    case "poi":
                        if (System.Enum.TryParse(words[1], out PoiKind place) && Game.pois.TryFind(place, out PoiInfo info))
                        {
                            Vector3 away = Quaternion.Euler(0f, Amount(words, 3, 0f), 0f) * Flat(-info.position);
                            Vector3 stand = OnGround(info.position + away * Amount(words, 2, info.radius));
                            tripod.active = false;
                            float facing = Quaternion.LookRotation(-away).eulerAngles.y;
                            player.motor.Teleport(stand + Vector3.up * 0.3f, facing);
                            yield return 1.5f;
                            Gaze(player, facing, Amount(words, 4, 0f));
                            yield return 0.5f;
                        }
                        else pilot.Note("sem lugar " + words[1]);
                        break;
                    case "zona":
                        if (Deadzone.exists)
                        {
                            Vector3 away = Quaternion.Euler(0f, Amount(words, 2, 0f), 0f) * Flat(-Deadzone.center);
                            float facing = Quaternion.LookRotation(-away).eulerAngles.y;
                            tripod.active = false;
                            player.motor.Teleport(OnGround(Deadzone.center + away * Amount(words, 1, 55f)) + Vector3.up * 0.3f, facing);
                            yield return 1.5f;
                            Gaze(player, facing, Amount(words, 3, 0f));
                            yield return 0.5f;
                        }
                        else pilot.Note("sem zona morta");
                        break;
                    case "volta":
                        tripod.active = false;
                        player.motor.Teleport(home + Vector3.up * 0.3f, Amount(words, 1, 0f));
                        yield return 1f;
                        break;
                    case "marca": home = player.transform.position; break;
                    case "sitio":
                        tripod.active = false;
                        player.motor.Teleport(OnGround(AutoPilot4G.TestSite() + Vector3.back * 11f) + Vector3.up * 0.3f, 0f);
                        yield return 1.5f;
                        break;
                    case "anda":
                        player.motor.Teleport(OnGround(player.transform.position + player.transform.right * Amount(words, 1, 0f) + player.transform.forward * Amount(words, 2, 0f)) + Vector3.up * 0.3f, player.transform.eulerAngles.y);
                        yield return 1f;
                        break;
                    case "olhar":
                        tripod.active = false;
                        Gaze(player, player.transform.eulerAngles.y + Amount(words, 1, 0f), Amount(words, 2, 0f));
                        yield return 0.7f;
                        break;
                    case "olho":
                        Vector3 eye = player.transform.position + player.transform.right * Amount(words, 1, 0f) + Vector3.up * Amount(words, 2, 1.6f) + player.transform.forward * Amount(words, 3, 0f);
                        tripod.vista = new Vista { name = "olho", eye = eye, forward = Quaternion.Euler(-Amount(words, 5, 0f), player.transform.eulerAngles.y + Amount(words, 4, 0f), 0f) * Vector3.forward };
                        tripod.active = true;
                        yield return 0.7f;
                        break;
                    case "solta": tripod.active = false; break;
                    case "terceira":
                        player.cameraRig.SetThirdPerson(words[1] == "1");
                        yield return 1f;
                        break;
                    case "item":
                        DebugCheats.Give(player, words[1], (int)Amount(words, 2, 1f));
                        yield return 0.3f;
                        player.inventory.RequestBindHotbarRpc(4, Game.items.IndexOf(words[1]));
                        yield return 0.2f;
                        player.inventory.RequestSelectRpc(4);
                        yield return 1.2f;
                        break;
                    case "lanterna":
                        GameInput.SimulatePress(GameButton.Flashlight);
                        yield return 0.8f;
                        break;
                    case "maos":
                        player.inventory.RequestSelectRpc(0);
                        yield return 1f;
                        break;
                    case "veste":
                        DebugCheats.Give(player, words[1], 1);
                        yield return 0.4f;
                        if (player.inventory.model.TryFind(Game.items.IndexOf(words[1]), out ItemLocation where, out _)) player.inventory.RequestUseRpc(where);
                        yield return 0.6f;
                        break;
                    case "carro":
                        car = Garage(player, words[1], Amount(words, 2, 6f));
                        yield return 1.6f;
                        if (car != null) player.seat.ServerEnter(car, 0);
                        yield return 1.2f;
                        break;
                    case "farol":
                        if (car != null) car.ToggleLights();
                        yield return 0.6f;
                        break;
                    case "sai":
                        if (car != null) player.seat.ServerLeave(car.CurrentPose());
                        yield return 0.8f;
                        break;
                    case "casa":
                        home = Cabin(player, words[1], Amount(words, 2, 10f));
                        yield return 1.5f;
                        break;
                    case "chefe":
                        var director = Object.FindAnyObjectByType<BossDirector>();
                        Vector3 den = OnGround(player.transform.position + Quaternion.Euler(0f, Amount(words, 3, 0f), 0f) * player.transform.forward * Amount(words, 2, 26f));
                        if (director != null) director.ServerSpawnDebug(words[1], den);
                        yield return 1.5f;
                        break;
                    case "bicho":
                        Game.enemies.ServerSpawn(words[1], OnGround(player.transform.position + Quaternion.Euler(0f, Amount(words, 3, 0f), 0f) * player.transform.forward * Amount(words, 2, 12f)) + Vector3.up * 0.3f, 1f);
                        yield return 0.6f;
                        break;
                    case "orbital":
                        OrbitalSystem.instance.ServerLaunch(player.OwnerClientId, OnGround(player.transform.position + player.transform.forward * Amount(words, 1, 60f)));
                        break;
                    case "cheio":
                        pilot.GiveKit(player);
                        yield return 0.8f;
                        pilot.EquipAll(player);
                        yield return 1f;
                        GameInput.SimulatePress(GameButton.Hotbar1);
                        yield return 1.2f;
                        break;
                    case "tela":
                        if (words[1] == "inventario") Game.ui.OpenInventory();
                        else if (words[1] == "mapa") Game.ui.OpenMap();
                        else if (words[1] == "construir") Game.ui.OpenBuildMenu();
                        else if (words[1] == "pausa") Game.ui.OpenPause();
                        else Game.ui.CloseAll();
                        yield return 1f;
                        break;
                    case "ajuste": AutoPilot6GRAFICOSTune.Add(tripod.gameObject, line.Substring(7)); break;
                    case "tons": AutoPilot6CLIMA.Adjust(words[1]); break;
                    case "espera": yield return Amount(words, 1, 1f); break;
                    case "luz":
                        Light sun = Game.dayNight.sun;
                        pilot.Note($"sol {sun.intensity:0.000} {sun.color} ambiente {RenderSettings.ambientSkyColor} {RenderSettings.ambientEquatorColor} {RenderSettings.ambientGroundColor} neblina {RenderSettings.fogColor} {RenderSettings.fogDensity:0.0000} dentro {Game.dayNight.indoor:0.00} caverna {Game.dayNight.caveDarkness:0.00} exposto {Weather.exposure01:0.00} clima {Weather.kind} {Weather.intensity01:0.00}");
                        break;
                    case "foto":
                        tripod.pending = $"{pilot.mapNumber}_{words[1]}";
                        yield return 0.2f;
                        break;
                    case "serie":
                        for (int i = 0; i < (int)Amount(words, 2, 4f); i++)
                        {
                            tripod.pending = $"{pilot.mapNumber}_{words[1]}_{i:00}";
                            yield return Amount(words, 3, 1f);
                        }
                        break;
                    default: pilot.Note("ordem desconhecida: " + line); break;
                }
            }
        }
    }
}
