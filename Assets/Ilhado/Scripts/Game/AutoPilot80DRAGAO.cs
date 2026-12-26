using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ilhado
{
    public static class AutoPilot80DRAGAO
    {
        static int width => Flag("-grande") ? 1920 : 960;
        static int height => Flag("-grande") ? 1080 : 540;

        static RenderTexture target;
        static Texture2D image;
        static Camera drone;
        static bool chained;
        static string wantedView;
        static string wantedMoves;

        public static void Register()
        {
            AutoPilot.RegisterMode("dragaoPoses", (pilot, player, t) => Begin(pilot, t, () => Poses(pilot, player)));
            AutoPilot.RegisterMode("dragaoFita", (pilot, player, t) => Begin(pilot, t, () => Strips(pilot, player)));
            AutoPilot.RegisterMode("dragaoTudo", (pilot, player, t) => Begin(pilot, t, () => All(pilot, player)));
            AutoPilot.RegisterMode("dragaoFilme", (pilot, player, t) => Begin(pilot, t, () => Film(pilot, player)));
            AutoPilot.RegisterMode("dragaoRede", (pilot, player, t) => Begin(pilot, t, () => Game.isServer ? NetHost(pilot, player) : NetGuest(pilot, player)));
            AutoPilot.ShareMode("dragaoRede");
            AutoPilot.RegisterMode("dragaoReliquia", (pilot, player, t) => Begin(pilot, t, () => Relic(pilot, player)));
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t < 4f || !pilot.Once("dragaoBegin")) return;
            pilot.Once("timeout");
            pilot.StartCoroutine(routine());
        }

        static void Leave(AutoPilot pilot)
        {
            if (!chained) pilot.Leave();
        }

        static IEnumerator All(AutoPilot pilot, PlayerAgent player)
        {
            chained = true;
            foreach (string part in Arg("-dragaoTudo", "reliquia,poses,segue:chegada+bote+canto+morte,jogador:sopro+vendaval+bote").Split(','))
            {
                pilot.Note("parte " + part);
                string[] cut = part.Split(':');
                if (part == "reliquia") yield return Relic(pilot, player);
                else if (part == "poses") yield return Poses(pilot, player);
                else if (cut.Length == 2)
                {
                    wantedView = cut[0];
                    wantedMoves = cut[1].Replace('+', ',');
                    yield return Strips(pilot, player);
                }
                yield return new WaitForSeconds(1f);
            }
            chained = false;
            pilot.Leave();
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static bool Flag(string key) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), key) >= 0;

        static void Hour()
        {
            if (Flag("-escuro")) Game.world.cycleAnchor.Value = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time - Game.world.dayLength.Value - 0.3f * Game.world.nightLength.Value;
        }

        static void SyncClock()
        {
            float missing = Time.deltaTime - Time.unscaledDeltaTime;
            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (Time.captureDeltaTime > 0f && network != null && network.NetworkTimeSystem != null) network.NetworkTimeSystem.Advance(missing);
        }

        static void Snap(AutoPilot pilot, string name, Vector3 eye, Vector3 focus, float fov)
        {
            if (!BossFx.canRender) return;
            if (target == null)
            {
                target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
                image = new Texture2D(width, height, TextureFormat.RGB24, false);
                Camera source = Game.localPlayer != null && Game.localPlayer.cameraRig != null ? Game.localPlayer.cameraRig.worldCamera : Camera.main;
                drone = new GameObject("CameraDoDragao").AddComponent<Camera>();
                drone.CopyFrom(source);
                drone.enabled = false;
                drone.nearClipPlane = 0.2f;
                drone.farClipPlane = 900f;
                drone.gameObject.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;
            }
            eye.y = Mathf.Max(eye.y, BossWorld.TerrainHeight(eye) + 1.1f);
            drone.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focus - eye));
            drone.fieldOfView = fov;
            drone.targetTexture = target;
            drone.Render();
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            RenderTexture.active = active;
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".jpg"), image.EncodeToJPG(88));
        }

        static Vector3 Clear(Vector3 focus, float yaw, float height, float distance)
        {
            for (int i = 0; i < 9; i++)
            {
                float angle = yaw + (i % 2 == 0 ? 1f : -1f) * ((i + 1) / 2) * 7f;
                Vector3 eye = focus + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, height, distance);
                if (!Physics.Linecast(eye, Vector3.Lerp(eye, focus, 0.75f), Layers.groundMask, QueryTriggerInteraction.Ignore) && !Physics.CheckSphere(eye, 1.4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return eye;
            }
            return focus + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0f, height, distance);
        }

        static DragaoGeodo Spawn(AutoPilot pilot, PlayerAgent player, float distance)
        {
            Vector3 arena = Game.pois.bossArena;
            Vector3 spot = arena + new Vector3(0f, 0f, -distance);
            spot.y = BossWorld.TerrainHeight(spot) + 0.4f;
            player.ServerTeleport(spot, 0f);
            var dragon = Game.bosses.ServerSpawnDebug("dragao_geodo", arena) as DragaoGeodo;
            if (dragon == null) pilot.Note("FALHA sem dragão");
            else dragon.scripted = true;
            return dragon;
        }

        static Vector3 FarLand(Vector3 from, float distance)
        {
            for (int i = 0; i < 24; i++)
            {
                Vector3 point = from + Quaternion.Euler(0f, i * 45f + i / 8 * 15f, 0f) * Vector3.forward * (distance - i / 8 * 40f);
                if ((TundraBossKit.Bounded(point) - point).sqrMagnitude > 0.1f || Game.terrain.GetHeight(point.x, point.z) < Game.terrain.seaLevel + 1.5f) continue;
                point.y = BossWorld.TerrainHeight(point) + 0.4f;
                return point;
            }
            return from;
        }

        static IEnumerator Film(AutoPilot pilot, PlayerAgent player)
        {
            Hour();
            yield return AutoPilot80DRAGAOFilme.Direct(pilot, player, () => Spawn(pilot, player, 20f));
        }

        static IEnumerator Poses(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Hour();
            yield return null;
            DragaoGeodo dragon = Spawn(pilot, player, 24f);
            if (dragon == null) yield break;
            while (dragon.isIntro) yield return null;
            yield return new WaitForSeconds(0.5f);
            dragon.StopAllCoroutines();
            dragon.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Vector3 home = dragon.transform.position;
            Report(pilot, dragon);
            foreach (DragonAct act in new[] { DragonAct.Idle, DragonAct.GustWindup, DragonAct.BreathWindup, DragonAct.Tired, DragonAct.Downed, DragonAct.Roar, DragonAct.SlamWindup, DragonAct.TakeOff })
            {
                dragon.animState.Value = (byte)act;
                yield return new WaitForSeconds(act == DragonAct.GustWindup ? 2.2f : act == DragonAct.Roar ? 0.9f : 1.7f);
                Vector3 focus = home + Vector3.up * 6.5f;
                Snap(pilot, $"pose_{(int)act:00}_{act}_a", Clear(focus, 212f, 1.5f, 25f), focus, 58f);
                Snap(pilot, $"pose_{(int)act:00}_{act}_b", Clear(focus, 268f, -1f, 27f), focus, 58f);
                Snap(pilot, $"pose_{(int)act:00}_{act}_c", home + new Vector3(3f, 1.7f, -21f), focus + Vector3.up, 74f);
                if (act == DragonAct.Idle)
                {
                    Vector3 face = dragon.bodyRig.bones[DragonRig.head].position + dragon.transform.forward * 2f;
                    Snap(pilot, "pose_rosto_a", face + new Vector3(4.6f, 0.6f, -5.4f), face, 52f);
                    Snap(pilot, "pose_rosto_b", face + new Vector3(0.6f, -1.6f, -7f), face, 52f);
                    Snap(pilot, "pose_costas", focus + new Vector3(-13f, 6f, 24f), focus, 58f);
                }
                dragon.animState.Value = (byte)DragonAct.Idle;
                yield return new WaitForSeconds(0.8f);
            }
            pilot.Note("OK poses do dragão");
            dragon.ServerVanish();
            Leave(pilot);
        }

        static void Report(AutoPilot pilot, DragaoGeodo dragon)
        {
            long triangles = 0;
            int parts = 0;
            foreach (Renderer part in dragon.GetComponentsInChildren<Renderer>(true))
            {
                Mesh mesh = part is SkinnedMeshRenderer skin ? skin.sharedMesh : part.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                if (mesh == null) continue;
                parts++;
                triangles += mesh.GetIndexCount(0) / 3;
            }
            pilot.Note($"dragao: {parts} malhas, {triangles} triangulos");
        }

        static IEnumerator Strips(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Hour();
            Time.captureDeltaTime = 1f / 30f;
            int every = int.Parse(Arg("-cada", "5"));
            string view = wantedView ?? Arg("-vista", "lado");
            player.cameraRig.SetThirdPerson(view != "jogador");
            var moves = new List<string>((wantedMoves ?? Arg("-golpes", "chegada,sopro,vendaval,rasante")).Split(','));
            foreach (string move in moves)
            {
                DragaoGeodo dragon = Spawn(pilot, player, move == "anda" ? 34f : 21f);
                if (dragon == null) yield break;
                string flaw = null;
                float carriedFor = 0f;
                float heading = dragon.transform.eulerAngles.y;
                if (move != "chegada")
                {
                    while (dragon.isIntro)
                    {
                        SyncClock();
                        yield return null;
                    }
                    if (Flag("-fase2")) dragon.ServerSetHealth01(0.45f);
                    for (int i = 0; i < 24; i++)
                    {
                        SyncClock();
                        yield return null;
                    }
                }
                if (move == "marcha")
                {
                    dragon.scripted = false;
                    player.ServerTeleport(FarLand(Game.pois.bossArena, 210f), 0f);
                    dragon.ServerMarchNow();
                }
                else if (move == "morte") dragon.ServerKill();
                else if (move != "chegada") dragon.forcedMove = move == "derruba" ? "rasante" : move == "solta" ? "bote" : move == "abrigo" ? "sopro" : move;
                float limit = move == "chegada" ? 7f : move == "morte" ? 8f : move == "canto" ? 34f : move == "rasante" ? 24f : move == "derruba" ? 20f : move == "bote" || move == "solta" ? 18f : move == "marcha" ? 26f : 12f;
                float clock = 0f;
                int frame = 0;
                int shot = 0;
                bool started = false;
                Vector3 follow = dragon.transform.position + Vector3.up * 6f;
                while (clock < limit && dragon != null && dragon.IsSpawned)
                {
                    SyncClock();
                    yield return new WaitForEndOfFrame();
                    clock += Time.deltaTime;
                    if (dragon == null) break;
                    byte act = dragon.animState.Value;
                    if (act != 0) started = true;
                    if (move == "derruba" && act == (byte)DragonAct.Aim && clock > 5f && flaw == null)
                    {
                        flaw = "derrubado";
                        dragon.ApplyDamage(new DamageInfo(dragon.maxHealthValue.Value * (dragon.strainShare + 0.01f), dragon.center, Vector3.up, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                    }
                    if (move == "solta" && act == (byte)DragonAct.Carry && flaw == null)
                    {
                        carriedFor += Time.deltaTime;
                        if (carriedFor > 1.9f)
                        {
                            flaw = "solto";
                            dragon.ApplyDamage(new DamageInfo(dragon.maxHealthValue.Value * (dragon.strainShare * dragon.freeShare + 0.01f), dragon.center, Vector3.up, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                        }
                    }
                    Vector3 middle = dragon.bodyRig.bones[DragonRig.body].position;
                    follow = Vector3.Lerp(follow, middle, 0.35f);
                    if (frame++ % every != 0) continue;
                    string name = $"fita_{(view == "jogador" ? "j_" : string.Empty)}{move}_{shot++:000}_{(DragonAct)act}";
                    if (view == "jogador")
                    {
                        Vector3 eye = player.transform.position + Vector3.up * 1.65f;
                        Snap(pilot, name, eye, Vector3.Lerp(middle, eye + (middle - eye).normalized * 10f, 0.2f), 78f);
                    }
                    else
                    {
                        heading = Mathf.LerpAngle(heading, dragon.transform.eulerAngles.y, 0.5f);
                        float angle = view == "frente" ? 205f : view == "segue" ? heading + 62f : 262f;
                        bool near = act == (byte)DragonAct.Carry && view == "segue";
                        Vector3 eye = follow + Quaternion.Euler(0f, angle, 0f) * new Vector3(0f, near ? -1f : 3f, near ? 21f : 30f);
                        if (Physics.Linecast(follow, eye, out RaycastHit wall, Layers.groundMask, QueryTriggerInteraction.Ignore)) eye = Vector3.Lerp(wall.point, follow, 0.05f);
                        Snap(pilot, name, eye, follow, 60f);
                    }
                    if (move == "abrigo" && flaw == null && started && act == 0 && clock > 3f)
                    {
                        flaw = "vento";
                        clock = 0f;
                        started = false;
                        Vector3 back = player.transform.position + TundraBossKit.PlanarDirection(dragon.transform.position, player.transform.position, Vector3.back) * 3.6f;
                        back.y = BossWorld.TerrainHeight(back) + 0.3f;
                        player.ServerTeleport(back, 0f);
                        dragon.forcedMove = "vendaval";
                        continue;
                    }
                    if (started && act == 0 && move != "chegada" && move != "morte" && move != "marcha" && clock > 3f) break;
                }
                pilot.Note($"OK fita {move}: {shot} quadros, {clock:0.0} s");
                if (dragon != null && dragon.IsSpawned) dragon.ServerVanish();
                for (int i = 0; i < 20; i++)
                {
                    SyncClock();
                    yield return null;
                }
            }
            Time.captureDeltaTime = 0f;
            Leave(pilot);
        }

        static PlayerAgent Other(PlayerAgent player)
        {
            for (int i = 0; i < Game.players.Count; i++)
            {
                if (Game.players[i] != null && Game.players[i] != player && Game.players[i].IsSpawned) return Game.players[i];
            }
            return null;
        }

        static IEnumerator NetHost(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Hour();
            float limit = Time.time + 45f;
            while (Other(player) == null && Time.time < limit) yield return null;
            PlayerAgent guest = Other(player);
            Check(pilot, guest != null, "visitante entrou");
            if (guest == null) yield break;
            yield return new WaitForSeconds(4f);
            guest.vitals.godMode = true;
            Vector3 arena = Game.pois.bossArena;
            Vector3 spot = arena + new Vector3(9f, 0f, -20f);
            spot.y = BossWorld.TerrainHeight(spot) + 0.4f;
            guest.ServerTeleport(spot, 0f);
            guest.inventory.ServerAdd(Game.items.Create("reliquia_dragao_geodo", 1));
            DragaoGeodo dragon = Spawn(pilot, player, 22f);
            if (dragon == null) yield break;
            var ride = new GuestRide();
            pilot.StartCoroutine(WatchRide(dragon, guest, ride));
            yield return new WaitForSeconds(7f);
            foreach (string move in new[] { "sopro", "vendaval", "rasante", "canto" })
            {
                if (move == "canto") dragon.ServerSetHealth01(0.45f);
                dragon.forcedMove = move;
                int most = 0;
                float until = Time.time + (move == "canto" ? 24f : 11f);
                while (Time.time < until)
                {
                    most = Mathf.Max(most, dragon.crystals.Count);
                    yield return null;
                }
                pilot.Note($"anfitrião {move}: até {most} cristais, voando={dragon.isFlying}");
            }
            dragon.forcedPrey = guest;
            dragon.forcedMove = "bote";
            float limitCarry = Time.time + 40f;
            while (Time.time < limitCarry && (dragon.forcedMove != null || ride.seconds < 0.5f || dragon.isCarrying)) yield return null;
            yield return new WaitForSeconds(3f);
            Check(pilot, ride.seconds > 1f && ride.farthest < 0.6f && ride.peak > 5f, $"anfitrião vê o visitante nas garras por {ride.seconds:0.0} s, folga {ride.farthest:0.00} m, altura {ride.peak:0.0} m");
            Check(pilot, guest.isAlive && !dragon.isCarrying, "visitante solto e vivo");
            for (int hit = 1; hit <= 10; hit++)
            {
                DamageSystem.Apply(dragon, new DamageInfo(20f, dragon.weakPoint, Vector3.forward, hit <= 5 ? DamageSource.Bullet : DamageSource.Melee).WithAttacker(AttackerKind.Player, guest.OwnerClientId, 0));
                yield return new WaitForSeconds(0.35f);
            }
            Check(pilot, guest.weapon.geodeBursts == 2, "relíquia do visitante estourou " + guest.weapon.geodeBursts + " vezes no anfitrião");
            dragon.ServerKill();
            yield return new WaitForSeconds(9f);
            Leave(pilot);
        }

        class GuestRide
        {
            public float seconds;
            public float farthest;
            public float peak;
        }

        static IEnumerator WatchRide(DragaoGeodo dragon, PlayerAgent guest, GuestRide ride)
        {
            var late = new WaitForEndOfFrame();
            while (dragon != null && dragon.IsSpawned && guest != null && guest.IsSpawned)
            {
                if (CombatLibrary.canRender) yield return late;
                else yield return null;
                if (dragon == null || guest == null || !dragon.isCarrying || dragon.carried != guest) continue;
                ride.seconds += Time.deltaTime;
                ride.farthest = Mathf.Max(ride.farthest, Vector3.Distance(guest.transform.position, dragon.bodyRig.BonePoint(DragonRig.chest, dragon.captivePoint)));
                ride.peak = Mathf.Max(ride.peak, guest.transform.position.y - BossWorld.TerrainHeight(guest.transform.position));
            }
        }

        static IEnumerator NetGuest(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 60f;
            while (player.stats.Get(StatId.GeodeBurst) < 1f && Time.time < limit)
            {
                Wear(player, "reliquia_dragao_geodo");
                yield return new WaitForSeconds(0.5f);
            }
            Check(pilot, player.stats.Get(StatId.GeodeBurst) > 1f, "visitante vestiu a relíquia");
            var acts = new SortedSet<byte>();
            int most = 0;
            int planted = 0;
            int shot = 0;
            float next = 0f;
            float highest = 0f;
            float heldFor = 0f;
            float heldGap = 0f;
            limit = Time.time + 115f;
            DragaoGeodo dragon = null;
            while (Time.time < limit)
            {
                if (dragon == null) dragon = BossBase.all.Count > 0 ? BossBase.all[0] as DragaoGeodo : null;
                if (dragon != null)
                {
                    acts.Add(dragon.animState.Value);
                    if (player.motor.isHeld)
                    {
                        heldFor += Time.deltaTime;
                        if (heldFor > 0.2f) heldGap = Mathf.Max(heldGap, Vector3.Distance(player.transform.position, dragon.bodyRig.BonePoint(DragonRig.chest, dragon.captivePoint)));
                    }
                    most = Mathf.Max(most, dragon.crystals.Count);
                    planted = Mathf.Max(planted, GeodePlants.CountOn(dragon.NetworkObjectId));
                    highest = Mathf.Max(highest, dragon.transform.position.y - BossWorld.TerrainHeight(dragon.transform.position));
                    if (Time.time > next)
                    {
                        next = Time.time + 1.1f;
                        Vector3 middle = dragon.bodyRig.bones[DragonRig.body].position;
                        Vector3 eye = player.transform.position + Vector3.up * 1.7f;
                        Snap(pilot, $"visitante_{shot++:000}_{(DragonAct)dragon.animState.Value}", eye, Vector3.Lerp(middle, eye + (middle - eye).normalized * 10f, 0.2f), 76f);
                    }
                }
                else if (acts.Count > 3) break;
                yield return null;
            }
            Check(pilot, acts.Count >= 12 && acts.Contains(255), "visitante viu os atos " + string.Join(" ", acts));
            Check(pilot, most >= 8, "visitante viu até " + most + " cristais");
            Check(pilot, highest > 8f, $"visitante viu o voo a {highest:0.0} m");
            Check(pilot, heldFor > 3f && heldGap < 0.6f && player.isAlive && !player.motor.isHeld, $"visitante foi levado por {heldFor:0.0} s, folga {heldGap:0.00} m, e voltou ao chão");
            Check(pilot, planted >= 4 || !BossFx.canRender, "visitante viu " + planted + " cristais da relíquia cravados");
            Leave(pilot);
        }

        static void Wear(PlayerAgent player, string id)
        {
            InventoryModel model = player.inventory.model;
            if (model.TryFind(Game.items.IndexOf(id), out ItemLocation location, out _) && model.equipment[(int)EquipSlot.Relic].isEmpty) model.ToggleEquip(location);
        }

        static void Check(AutoPilot pilot, bool good, string text) => pilot.Note((good ? "OK " : "FALHA ") + text);

        static IEnumerator Relic(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Hour();
            ItemDefinition relic = Game.items.Find("reliquia_dragao_geodo");
            Check(pilot, relic != null && relic.icon != null && relic.mesh != null, "relíquia existe com malha e ícone");
            if (relic == null)
            {
                Leave(pilot);
                yield break;
            }
            pilot.Note("texto: " + InventoryText.Stats(relic).Replace("\n", " | "));
            Vector3 arena = Game.pois.bossArena;
            Vector3 spot = arena + new Vector3(0f, 0f, -6f);
            spot.y = BossWorld.TerrainHeight(spot) + 0.4f;
            player.ServerTeleport(spot, 0f);
            DebugCheats.Give(player, relic.id, 1);
            yield return new WaitForSeconds(0.5f);
            Wear(player, relic.id);
            yield return new WaitForSeconds(0.5f);
            Check(pilot, player.stats.Get(StatId.GeodeBurst) > 1f, "efeito ativo no corpo: " + player.stats.Get(StatId.GeodeBurst));
            var foes = new List<Enemy>();
            for (int i = 0; i < 3; i++)
            {
                Vector3 at = arena + new Vector3((i - 1) * 2.4f, 0f, 1f);
                at.y = BossWorld.TerrainHeight(at) + 0.2f;
                Enemy foe = Game.enemies.ServerSpawn("brutamonte", at, 6f, true);
                if (foe != null) foes.Add(foe);
            }
            yield return new WaitForSeconds(0.8f);
            Check(pilot, foes.Count == 3, "três alvos");
            if (foes.Count < 3) yield break;
            foreach (DamageSource source in new[] { DamageSource.Bullet, DamageSource.Melee })
            {
                Enemy main = foes[1];
                float before = main.health.Value;
                float beside = foes[0].health.Value;
                int bursts = player.weapon.geodeBursts;
                for (int hit = 1; hit <= 5; hit++)
                {
                    Vector3 point = main.transform.position + new Vector3(0.12f * (hit - 3), 0.8f + 0.18f * hit, -main.radius);
                    DamageSystem.Apply(main, new DamageInfo(20f, point, Vector3.forward, source).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                    yield return new WaitForSeconds(hit == 5 ? 0.06f : 0.3f);
                    Vector3 focus = main.transform.position + Vector3.up * 1.2f;
                    Snap(pilot, $"reliquia_{source}_{hit}", focus + new Vector3(1.6f, 0.5f, -4.4f), focus, 48f);
                    if (hit < 5) Check(pilot, GeodePlants.CountOn(main.NetworkObjectId) == hit || !BossFx.canRender, $"{source}: {GeodePlants.CountOn(main.NetworkObjectId)} cristais cravados no acerto {hit}");
                }
                yield return new WaitForSeconds(0.12f);
                Snap(pilot, $"reliquia_{source}_6", main.transform.position + new Vector3(1.6f, 1.7f, -4.4f), main.transform.position + Vector3.up * 1.2f, 48f);
                Check(pilot, player.weapon.geodeBursts == bursts + 1 && GeodePlants.CountOn(main.NetworkObjectId) == 0, $"{source}: estourou no quinto; alvo perdeu {before - main.health.Value:0} (100 dos acertos), vizinho perdeu {beside - foes[0].health.Value:0}");
                yield return new WaitForSeconds(0.8f);
            }
            foreach (Enemy foe in foes)
            {
                if (foe != null && foe.IsSpawned) foe.NetworkObject.Despawn(true);
            }
            Leave(pilot);
        }
    }
}
