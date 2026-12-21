using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4A
    {
        static IEnumerator<float> script;
        static float resumeAt;
        static int notices;
        static string noticeText;
        static AudioTap tap;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            script = null;
            resumeAt = 0f;
            notices = 0;
            noticeText = string.Empty;
            tap = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("noite", (pilot, player, t) => Run(pilot, t, () => Night(pilot, player)));
            AutoPilot.RegisterMode("lanterna", (pilot, player, t) => Run(pilot, t, () => Flashlight(pilot, player)));
            AutoPilot.RegisterMode("ambiente", (pilot, player, t) => Run(pilot, t, () => Ambience(pilot, player)));
            AutoPilot.RegisterMode("lanternaRede", (pilot, player, t) => Run(pilot, t, () => RemoteFlashlight(pilot, player)));
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-lanternaRede") >= 0)
            {
                var remote = new GameObject("[LanternaRemota]");
                Object.DontDestroyOnLoad(remote);
                remote.AddComponent<RemoteTorch>();
            }
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-ambiente") < 0) return;
            var holder = new GameObject("[EscutaAmbiente]");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<AudioTapWatcher>();
        }

        static void Run(AutoPilot pilot, float t, System.Func<IEnumerator<float>> create)
        {
            if (script == null)
            {
                script = create();
                resumeAt = t + 1f;
            }
            if (t < resumeAt) return;
            if (script.MoveNext()) resumeAt = t + script.Current;
            else pilot.Leave();
        }

        static void SetClock(bool night, float phase, int day)
        {
            WorldState world = Game.world;
            world.day.Value = day;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static Camera View => Game.localPlayer.cameraRig.worldCamera;

        static Color Measure(Vector3 position, Vector3 forward, out float display)
        {
            var holder = new GameObject("Medidor");
            var camera = holder.AddComponent<Camera>();
            camera.CopyFrom(View);
            camera.transform.SetPositionAndRotation(position, Quaternion.LookRotation(forward, Mathf.Abs(forward.y) > 0.95f ? Vector3.forward : Vector3.up));
            camera.fieldOfView = 40f;
            camera.enabled = false;
            holder.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            var texture = new RenderTexture(96, 96, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(96, 96, TextureFormat.RGB24, false);
            RenderTexture active = RenderTexture.active;
            camera.targetTexture = texture;
            camera.Render();
            RenderTexture.active = texture;
            image.ReadPixels(new Rect(16, 16, 64, 64), 0, 0);
            RenderTexture.active = active;
            Color32[] pixels = image.GetPixels32();
            Color sum = Color.black;
            int count = 64 * 64;
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++) sum += (Color)pixels[y * 96 + x];
            sum /= count;
            display = 255f * (0.2126f * sum.r + 0.7152f * sum.g + 0.0722f * sum.b);
            camera.targetTexture = null;
            texture.Release();
            Object.Destroy(texture);
            Object.Destroy(image);
            Object.Destroy(holder);
            return sum;
        }

        static float Display(Vector3 position, Vector3 forward)
        {
            Measure(position, forward, out float display);
            return display;
        }

        static List<Vector3> OpenSpots(int count)
        {
            var spots = new List<Vector3>();
            TerrainGenerator terrain = Game.terrain;
            var random = new System.Random(terrain.islandRadius.GetHashCode() + 5);
            for (int i = 0; i < 4000 && spots.Count < count; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = Mathf.Sqrt((float)random.NextDouble()) * terrain.islandRadius * 0.85f;
                float x = Mathf.Sin(angle) * distance;
                float z = Mathf.Cos(angle) * distance;
                float y = terrain.SurfaceHeight(x, z);
                if (y < terrain.seaLevel + 1.5f || Game.pois.IsInsidePoi(new Vector3(x, y, z), 12f) || terrain.IsCaveFootprint(x, z)) continue;
                spots.Add(new Vector3(x, y, z));
            }
            return spots;
        }

        static float GroundLevel(List<Vector3> spots)
        {
            float total = 0f;
            var levels = new List<float>();
            for (int i = 0; i < 15; i++) levels.Add(Display(spots[i] + Vector3.up * 3f, new Vector3(0.35f, -1f, 0.2f)));
            levels.Sort();
            for (int i = 5; i < 10; i++) total += levels[i];
            return total / 5f;
        }

        static List<Vector3> IndoorSpots()
        {
            var probe = new EnclosureProbe();
            var spots = new List<Vector3>();
            foreach (PoiCrateSpot crate in Game.pois.crateSpots)
            {
                if (Game.terrain.IsCaveFootprint(crate.position.x, crate.position.z)) continue;
                for (int i = 0; i < 4; i++)
                {
                    Vector3 point = crate.position + Quaternion.Euler(0f, crate.yaw + i * 90f, 0f) * new Vector3(0f, 1.6f, 1.1f);
                    if (Physics.CheckSphere(point, 0.3f, Layers.groundMask) || Physics.CheckSphere(point + Vector3.down * 0.9f, 0.3f, Layers.groundMask)) continue;
                    probe.Tick(point, false, 0f);
                    probe.Tick(point, true, 0.01f);
                    if (probe.target > 0.9f) spots.Add(point + Vector3.down * 1.55f);
                    break;
                }
            }
            return spots;
        }

        static void Watch(PlayerAgent player, Vector3 feet, Vector3 target)
        {
            Vector3 look = target - (feet + Vector3.up * 1.6f);
            player.ServerTeleport(feet, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        }

        static string Facing(PlayerAgent player)
        {
            Transform view = player.cameraRig.worldCamera.transform;
            return Physics.Raycast(view.position, view.forward, out RaycastHit hit, 40f, ~Layers.playerMask, QueryTriggerInteraction.Ignore) ? $"{hit.collider.name} camada={hit.collider.gameObject.layer} a {hit.distance:0.00} m" : "nada";
        }

        static void FirstPerson(PlayerAgent player, bool first)
        {
            if (player.cameraRig.isThirdPerson == first) GameInput.SimulatePress(GameButton.Perspective);
        }

        static bool BannerVisible()
        {
            HudBanner banner = Object.FindAnyObjectByType<HudBanner>(FindObjectsInactive.Include);
            Transform root = banner != null ? banner.transform.Find("Root") : null;
            return root != null && root.gameObject.activeInHierarchy;
        }

        static void OnNotice(string text, Color color)
        {
            notices++;
            noticeText += text + " | ";
        }

        static void OnChat(ChatEntry entry)
        {
            notices++;
            noticeText += "chat | ";
        }

        static void OnSound(SfxId id, AudioSource source)
        {
            if (id != SfxId.NightStart && id != SfxId.DayStart) return;
            notices++;
            noticeText += "som " + id + " | ";
        }

        static string Verdict(bool ok) => ok ? "OK" : "FALHA";

        static IEnumerator<float> Night(AutoPilot pilot, PlayerAgent player)
        {
            pilot.GiveKit(player);
            yield return 1.5f;
            pilot.EquipAll(player);
            FirstPerson(player, true);
            yield return 1f;
            GameInput.SimulatePress(GameButton.Hotbar1);
            List<Vector3> spots = OpenSpots(60);
            var probe = new EnclosureProbe();
            int open = 0;
            foreach (Vector3 spot in spots)
            {
                probe.Tick(spot, false, 0f);
                probe.Tick(spot + Vector3.up * 1.6f, true, 0.01f);
                if (probe.target < 0.1f) open++;
            }
            List<Vector3> indoor = IndoorSpots();
            pilot.Note($"abrigo: {open}/{spots.Count} pontos abertos lidos como fora; {indoor.Count}/{Game.pois.crateSpots.Count} caixas lidas como dentro de prédio");

            GameEvents.notified += OnNotice;
            GameEvents.chatReceived += OnChat;
            SfxPlayer.instance.played += OnSound;
            yield return 4f;
            SetClock(false, 1f - 2f / Game.world.dayLength.Value, 1);
            notices = 0;
            noticeText = string.Empty;
            bool banner = false;
            for (int i = 0; i < 14; i++)
            {
                yield return 0.35f;
                banner |= BannerVisible();
            }
            bool night = Game.world.isNight;
            pilot.Shot("a01_virada_para_noite");
            SetClock(true, 1f - 2f / Game.world.nightLength.Value, 1);
            for (int i = 0; i < 14; i++)
            {
                yield return 0.35f;
                banner |= BannerVisible();
            }
            bool day = !Game.world.isNight;
            pilot.Shot("a02_virada_para_dia");
            pilot.Note($"avisos: virou noite={night} virou dia={day} faixa={banner} avisos={notices} [{noticeText}] {Verdict(night && day && !banner && notices == 0)}");
            GameEvents.notified -= OnNotice;
            GameEvents.chatReceived -= OnChat;
            SfxPlayer.instance.played -= OnSound;

            PoiInfo town = Game.pois.pois[0];
            foreach (PoiInfo poi in Game.pois.pois)
                if (poi.kind == PoiKind.Village || poi.kind == PoiKind.Town) town = poi;
            Vector3 outward = new Vector3(town.position.x, 0f, town.position.z).normalized;
            Vector3 stand = town.position - outward * (town.radius + 6f);
            stand.y = Game.terrain.SurfaceHeight(stand.x, stand.z) + 0.1f;
            Watch(player, stand, town.position);
            Vector3 hill = spots[0];
            foreach (Vector3 spot in spots) if (Game.terrain.ForestAt(spot.x, spot.z) > 0.5f) hill = spot;

            SetClock(false, 0.5f, 1);
            yield return 7f;
            float dayGround = GroundLevel(spots);
            float dayInside = indoor.Count > 0 ? Display(indoor[0] + Vector3.up * 1.6f, new Vector3(0.6f, -0.35f, 0.4f)) : 0f;
            pilot.Note($"dia: chao={dayGround:0.0}/255 dentro={dayInside:0.0}/255");
            pilot.Shot("b01_dia");
            Views(pilot, "b", "dia", town, hill, indoor);
            float[] sweep = { 0.9f, 0.94f, 0.97f, 0.98f, 0.99f, 1.0f, 1.01f, 1.02f, 1.04f, 1.06f, 1.09f, 1.12f, 1.16f, 1.5f, 1.86f, 1.92f, 1.97f, 2.0f, 2.01f, 2.02f, 2.03f, 2.04f, 2.06f, 2.08f };
            string curve = string.Empty;
            float previous = -1f;
            float jump = 0f;
            for (int i = 0; i < sweep.Length; i++)
            {
                float point = sweep[i];
                if (point < 1f) SetClock(false, point, 1);
                else if (point < 2f) SetClock(true, point - 1f, 1);
                else SetClock(false, point - 2f, 2);
                yield return i == 0 ? 6f : 2.2f;
                Vector3 eye = stand + Vector3.up * 4f;
                float ground = Display(spots[1] + Vector3.up * 3f, new Vector3(0.35f, -1f, 0.2f));
                float zenith = Display(eye, new Vector3(0.3f, 1f, 0.2f));
                float horizon = Display(eye + Vector3.up * 40f, new Vector3(outward.x, 0.16f, outward.z));
                curve += $"\n   fase {point:0.00} mistura={Game.dayNight.nightBlend:0.00} chao={ground:0.0} zenite={zenith:0.0} horizonte={horizon:0.0}";
                if (previous >= 0f) jump = Mathf.Max(jump, Mathf.Abs(zenith - previous));
                previous = zenith;
                pilot.Shot($"c{i:00}_fase_{point:0.00}");
            }
            pilot.Note($"transicao (maior salto do zenite entre passos {jump:0.0}/255):{curve}");

            foreach (int moonDay in new[] { 1, 5 })
            {
                SetClock(true, 0.5f, moonDay);
                yield return 8f;
                float ground = GroundLevel(spots);
                float inside = indoor.Count > 0 ? Display(indoor[0] + Vector3.up * 1.6f, new Vector3(0.6f, -0.35f, 0.4f)) : 0f;
                Vector3 eye = stand + Vector3.up * 40f;
                float zenith = Display(eye, new Vector3(0.3f, 1f, 0.2f));
                float horizon = Display(eye, new Vector3(outward.x, 0.16f, outward.z));
                float sea = Display(new Vector3(0f, 30f, Game.terrain.islandRadius + 90f), new Vector3(0f, -0.6f, 1f));
                float share = 100f * ground / dayGround;
                pilot.Note($"noite lua={(moonDay == 1 ? "cheia" : "nova")} chao={ground:0.0} ({share:0.0}% do dia) dentro={inside:0.0} zenite={zenith:0.0} horizonte={horizon:0.0} mar={sea:0.0} {Verdict(share <= 5.5f)}");
                pilot.Shot("d_noite_lua" + moonDay);
                Views(pilot, "d" + moonDay, "noite", town, hill, indoor);
            }

            Game.ui.OpenInventory();
            yield return 1.2f;
            pilot.Shot("e01_inventario_noite");
            Game.ui.CloseAll();
            Game.ui.OpenMap();
            yield return 1.2f;
            pilot.Shot("e02_mapa_noite");
            Game.ui.CloseAll();
            Game.ui.OpenSettings();
            yield return 1f;
            pilot.Shot("e03_configuracoes");
            Game.ui.CloseAll();
            yield return 0.5f;
        }

        static void Views(AutoPilot pilot, string prefix, string label, PoiInfo town, Vector3 forest, List<Vector3> indoor)
        {
            float radius = Game.terrain.islandRadius;
            Vector3 center = town.position;
            pilot.DroneShot($"{prefix}_{label}_vila", center + new Vector3(town.radius * 0.8f, 14f, town.radius * 0.8f), center + Vector3.up * 2f, 60f, 900f);
            pilot.DroneShot($"{prefix}_{label}_floresta", forest + Vector3.up * 1.65f, forest + new Vector3(20f, 3f, 14f), 70f, 900f);
            pilot.DroneShot($"{prefix}_{label}_longe", new Vector3(0f, Game.terrain.maxHeight + 22f, -radius * 0.55f), new Vector3(0f, 4f, radius * 0.4f), 60f, 900f);
            Vector3 shore = new Vector3(0f, 14f, radius + 20f);
            pilot.DroneShot($"{prefix}_{label}_mar", shore, shore + new Vector3(6f, -3f, 30f), 65f, 900f);
            if (indoor.Count > 0) pilot.DroneShot($"{prefix}_{label}_dentro", indoor[0] + Vector3.up * 1.6f, indoor[0] + Vector3.up * 1.45f + new Vector3(3f, 0f, 2f), 75f, 900f);
        }

        static IEnumerator<float> Flashlight(AutoPilot pilot, PlayerAgent player)
        {
            pilot.GiveKit(player);
            yield return 1.5f;
            pilot.EquipAll(player);
            FirstPerson(player, true);
            yield return 1f;
            GameInput.SimulatePress(GameButton.Hotbar1);
            SetClock(true, 0.5f, 3);
            List<Vector3> spots = OpenSpots(60);
            List<Vector3> indoor = IndoorSpots();
            Vector3 flat = spots[0];
            float best = float.MaxValue;
            foreach (Vector3 spot in spots)
            {
                float relief = 0f;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 step = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 12f;
                    relief = Mathf.Max(relief, Mathf.Abs(Game.terrain.SurfaceHeight(spot.x + step.x, spot.z + step.z) - spot.y));
                }
                if (relief >= best) continue;
                best = relief;
                flat = spot;
            }
            Vector3 feet = flat + Vector3.up * 0.1f;
            player.ServerTeleport(feet, 0f);
            yield return 8f;
            player.flashlight.Value = false;
            yield return 0.6f;
            Vector3 eye = player.cameraRig.eyePosition;
            Transform view = player.cameraRig.worldCamera.transform;
            foreach (float distance in new[] { 3f, 7f, 14f, 24f, 36f })
            {
                var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.layer = Layers.world;
                wall.transform.position = eye + view.forward * distance + Vector3.up * 0.5f;
                wall.transform.localScale = new Vector3(14f, 9f, 0.3f);
                var renderer = wall.GetComponent<Renderer>();
                renderer.sharedMaterial = Game.terrain.terrainMaterial;
                player.flashlight.Value = false;
                yield return 0.7f;
                float off = Display(eye + view.forward * 0.5f, view.forward);
                player.flashlight.Value = true;
                yield return 1f;
                float on = Display(eye + view.forward * 0.5f, view.forward);
                pilot.Note($"lanterna a {distance:0} m: apagada={off:0.0} acesa={on:0.0} intensidade={player.cameraRig.flashlight.intensity:0.0} {Verdict(on > off + 20f && on < 245f)}");
                if (distance < 20f) pilot.Shot($"f_parede_{distance:00}m");
                Object.Destroy(wall);
            }
            PoiInfo town = Game.pois.pois[0];
            foreach (PoiInfo poi in Game.pois.pois)
                if (poi.kind == PoiKind.Village || poi.kind == PoiKind.Town) town = poi;
            Vector3 stand = town.position + new Vector3(town.radius * 0.75f, 0f, 0f);
            stand.y = Game.terrain.SurfaceHeight(stand.x, stand.z) + 0.2f;
            Watch(player, stand, town.position);
            yield return 2f;
            pilot.Shot("g01_vila_lanterna");
            player.flashlight.Value = false;
            yield return 0.6f;
            pilot.Shot("g02_vila_sem_lanterna");
            float[] rates = new float[4];
            for (int i = 0; i < 4; i++)
            {
                player.flashlight.Value = i % 2 == 1;
                yield return 0.4f;
                int frame = Time.frameCount;
                float start = Time.unscaledTime;
                yield return 1.5f;
                rates[i] = (Time.frameCount - frame) / (Time.unscaledTime - start);
            }
            pilot.Note($"fps de noite na vila: lanterna apagada={(rates[0] + rates[2]) * 0.5f:0} acesa={(rates[1] + rates[3]) * 0.5f:0}");
            player.flashlight.Value = true;
            FirstPerson(player, false);
            yield return 1.2f;
            pilot.Shot("g03_terceira_pessoa");
            Vector3 ahead = player.transform.position + player.transform.forward * 9f + player.transform.right * 3f + Vector3.up * 1.7f;
            pilot.DroneShot("g04_outro_jogador_de_frente", ahead, player.transform.position + Vector3.up * 1.4f, 60f, 900f);
            Vector3 side = player.transform.position + player.transform.right * 11f + player.transform.forward * 5f + Vector3.up * 4f;
            pilot.DroneShot("g05_outro_jogador_de_lado", side, player.transform.position + player.transform.forward * 6f, 65f, 900f);
            FirstPerson(player, true);
            foreach (Vector3 spot in spots) if (Game.terrain.ForestAt(spot.x, spot.z) > 0.6f) feet = spot + Vector3.up * 0.1f;
            player.ServerTeleport(feet, 40f);
            yield return 1.5f;
            pilot.Shot("g06_floresta_lanterna");
            if (indoor.Count > 0)
            {
                player.ServerTeleport(indoor[indoor.Count / 2], 30f);
                yield return 1.5f;
                pilot.Shot("g07_dentro_lanterna");
                pilot.Note($"dentro: indoor={Game.dayNight.indoor:0.00} teto={Game.dayNight.shelter.roofCover:0.00} paredes={Game.dayNight.shelter.wallCover:0.00} intensidade={player.cameraRig.flashlight.intensity:0.00} alvo={Facing(player)}");
            }
            player.flashlight.Value = false;
            player.ServerTeleport(flat + Vector3.up * 0.1f, 0f);
            yield return 1f;
            string[] roster = Game.world.map.roamerEnemies;
            var enemies = new List<Enemy>();
            for (int i = 0; i < 4; i++)
            {
                Vector3 place = flat + new Vector3(-4.5f + i * 3f, 0f, 8f);
                place.y = Game.terrain.SurfaceHeight(place.x, place.z) + 0.1f;
                string id = i < Game.world.map.campEnemies.Length ? Game.world.map.campEnemies[i] : roster[i % roster.Length];
                Enemy enemy = Game.enemies.ServerSpawn(id, place, 5f);
                if (enemy == null) continue;
                enemy.moveSpeed = enemy.lungeSpeed = enemy.aggroRange = enemy.patrolRadius = enemy.attackRange = 0f;
                enemy.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                enemies.Add(enemy);
            }
            yield return 1.2f;
            pilot.Shot("h01_inimigos_no_escuro");
            GameObject fire = Object.Instantiate(Game.pois.campfirePrefab, flat + new Vector3(2.5f, 0.1f, 4.5f), Quaternion.identity);
            yield return 1.5f;
            pilot.Shot("h02_fogueira");
            Vector3 lit = flat + new Vector3(2.5f, 3f, 2.5f);
            float fireLevel = Display(lit, Vector3.down);
            Object.Destroy(fire);
            yield return 0.5f;
            float noFire = Display(lit, Vector3.down);
            pilot.Note($"fogueira: chao a 2 m com={fireLevel:0.0} sem={noFire:0.0} {Verdict(fireLevel > noFire * 4f)}");
            GameInput.simulatedFire = true;
            yield return 0.05f;
            for (int i = 0; i < 3; i++)
            {
                GameInput.simulatedFire = true;
                yield return 0.03f;
                pilot.Shot("h03_tiro_" + i);
            }
            foreach (Enemy enemy in enemies) if (enemy != null) enemy.ServerDismiss();
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>())
            {
                if (!lamp.nightOnly || lamp.spinner != null) continue;
                Vector3 post = lamp.transform.position;
                Vector3 vantage = Vector3.zero;
                for (int i = 0; i < 8 && vantage == Vector3.zero; i++)
                {
                    Vector3 test = Quaternion.Euler(0f, i * 45f + 22f, 0f) * new Vector3(0f, -0.8f, 11f);
                    if (!Physics.Linecast(post + test, post + test * 0.15f, Layers.groundMask)) vantage = test;
                }
                if (vantage == Vector3.zero) continue;
                pilot.DroneShot("h04_poste", post + vantage, post + Vector3.down * 2f, 65f, 900f);
                pilot.Note($"poste: chao embaixo={Display(post + new Vector3(1.2f, -0.4f, 0f), Vector3.down):0.0} a 6 m={Display(post + new Vector3(6f, -0.4f, 0f), Vector3.down):0.0}");
                break;
            }
        }

        static IEnumerator<float> RemoteFlashlight(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            SetClock(true, 0.4f, 1);
            Vector3 flat = OpenSpots(20)[3] + Vector3.up * 0.1f;
            player.ServerTeleport(flat, 0f);
            PlayerAgent friend = null;
            for (int i = 0; i < 90 && friend == null; i++)
            {
                foreach (PlayerAgent agent in Game.players) if (agent != null && agent != player && agent.flashlight.Value) friend = agent;
                yield return 1f;
            }
            if (friend == null)
            {
                pilot.Note("lanterna remota: ninguém entrou FALHA");
                yield break;
            }
            friend.vitals.godMode = true;
            yield return 3f;
            for (int step = 0; step < 8; step++)
            {
                Vector3 place = flat + new Vector3(2f, 0f, 6f);
                place.y = Game.terrain.SurfaceHeight(place.x, place.z) + 0.1f;
                friend.ServerTeleport(place, 90f);
                yield return 2f;
                var model = friend.GetComponentInChildren<CharacterModel>();
                Light light = model != null ? model.flashlight : null;
                Vector3 origin = friend.transform.position;
                Vector3 ahead = origin + friend.transform.forward * 5f + Vector3.up * 2.5f;
                float level = Display(ahead, Vector3.down);
                bool on = friend.flashlight.Value;
                bool lit = light != null && light.enabled && light.intensity > 1f;
                pilot.Note($"lanterna remota: valor={on} luz={lit} intensidade={(light != null ? light.intensity : 0f):0.0} chao a 5 m={level:0.0} {Verdict(on == lit)}");
                pilot.DroneShot("i_remoto_" + step + (on ? "_acesa" : "_apagada"), origin + friend.transform.right * 9f + friend.transform.forward * 4f + Vector3.up * 3.5f, origin + friend.transform.forward * 4f + Vector3.up, 65f, 900f);
            }
        }

        static IEnumerator<float> Ambience(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            AmbiencePlayer ambience = AmbiencePlayer.instance;
            string lengths = string.Empty;
            for (int i = 0; i < 8; i++) lengths += $" {(AmbiencePlayer.Layer)i}={ambience.LengthOf((AmbiencePlayer.Layer)i):0.0}s";
            pilot.Note($"camadas:{lengths} {Verdict(ambience.LengthOf(AmbiencePlayer.Layer.Cave) >= 60f)}");
            List<Vector3> spots = OpenSpots(400);
            List<Vector3> indoor = IndoorSpots();
            TerrainGenerator terrain = Game.terrain;
            Vector3 forest = spots[0], inland = spots[0], coast = spots[0];
            float woods = -1f, center = float.MaxValue, low = float.MaxValue;
            foreach (Vector3 spot in spots)
            {
                float density = terrain.ForestAt(spot.x, spot.z);
                float reach = new Vector2(spot.x, spot.z).magnitude;
                if (density > woods && reach < terrain.islandRadius * 0.6f) { woods = density; forest = spot; }
                if (reach < center && density < 0.2f) { center = reach; inland = spot; }
                if (spot.y < low) { low = spot.y; coast = spot; }
            }
            var places = new List<(string name, Vector3 point)> { ("floresta", forest), ("interior_da_ilha", inland), ("costa", coast) };
            if (indoor.Count > 0) places.Add(("casa", indoor[indoor.Count / 2]));
            if (terrain.caves.Count > 0)
            {
                CaveChamber chamber = terrain.caves[0].chambers[0];
                places.Add(("caverna", new Vector3(chamber.center.x, terrain.GetHeight(chamber.center.x, chamber.center.z) + 0.2f, chamber.center.z)));
            }
            foreach (bool night in new[] { false, true })
            {
                SetClock(night, 0.5f, 1);
                foreach ((string name, Vector3 point) in places)
                {
                    player.ServerTeleport(point + Vector3.up * 0.1f, 0f);
                    yield return 7f;
                    if (tap != null) tap.Begin(12f);
                    yield return 12.3f;
                    string volumes = string.Empty;
                    for (int i = 0; i < 8; i++)
                        if (ambience.VolumeOf((AmbiencePlayer.Layer)i) > 0.001f) volumes += $" {(AmbiencePlayer.Layer)i}={ambience.VolumeOf((AmbiencePlayer.Layer)i):0.000}";
                    string label = (night ? "noite_" : "dia_") + name;
                    if (tap != null) tap.Save(Path.Combine(pilot.shotFolder, label + ".wav"));
                    pilot.Note($"{label}: dentro={Game.dayNight.indoor:0.00} caverna={Game.dayNight.caveDarkness:0.00} mar={ambience.sea:0.00} mata={ambience.forest:0.00} corte={ambience.cutoff:0} Hz avulsos={ambience.callCount} ({ambience.lastCall}):{volumes}");
                }
            }
        }

        class RemoteTorch : MonoBehaviour
        {
            void Update()
            {
                PlayerAgent player = Game.localPlayer;
                if (player == null || player.IsServer || !Game.worldReady) return;
                bool on = Mathf.Repeat(Time.time, 8f) < 4f;
                if (player.flashlight.Value != on) player.flashlight.Value = on;
            }
        }

        class AudioTapWatcher : MonoBehaviour
        {
            void LateUpdate()
            {
                foreach (AudioListener listener in FindObjectsByType<AudioListener>())
                {
                    var found = listener.GetComponent<AudioTap>();
                    if (found == null) found = listener.gameObject.AddComponent<AudioTap>();
                    if (listener.isActiveAndEnabled) tap = found;
                }
            }
        }

        class AudioTap : MonoBehaviour
        {
            float[] buffer;
            int cursor;
            int channelCount = 2;
            volatile bool recording;

            public void Begin(float seconds)
            {
                buffer = new float[Mathf.CeilToInt(seconds * AudioSettings.outputSampleRate) * 2];
                cursor = 0;
                recording = true;
            }

            void OnAudioFilterRead(float[] data, int channels)
            {
                channelCount = channels;
                if (recording)
                {
                    int take = Mathf.Min(data.Length, buffer.Length - cursor);
                    System.Array.Copy(data, 0, buffer, cursor, take);
                    cursor += take;
                    if (cursor >= buffer.Length) recording = false;
                }
                System.Array.Clear(data, 0, data.Length);
            }

            public void Save(string path)
            {
                recording = false;
                if (buffer == null) return;
                using var writer = new BinaryWriter(File.Create(path));
                int bytes = cursor * 2;
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + bytes);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)channelCount);
                writer.Write(AudioSettings.outputSampleRate);
                writer.Write(AudioSettings.outputSampleRate * channelCount * 2);
                writer.Write((short)(channelCount * 2));
                writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(bytes);
                for (int i = 0; i < cursor; i++) writer.Write((short)Mathf.Clamp(buffer[i] * 32767f, -32768f, 32767f));
            }
        }
    }
}
