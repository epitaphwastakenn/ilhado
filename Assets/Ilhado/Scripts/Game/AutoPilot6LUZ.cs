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
    public static partial class AutoPilot6LUZ
    {
        const int width = 960;
        const int height = 540;
        const float half = BuildingSystem.halfCell;
        const float storey = BuildingSystem.storeyHeight;

        static bool running;
        static AutoPilot pilot;
        static PlayerAgent player;
        static Camera eye;
        static RenderTexture frame;
        static Texture2D image;
        static int good;
        static int bad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            running = false;
            pilot = null;
            player = null;
            eye = null;
            frame = null;
            image = null;
            good = 0;
            bad = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            Mode("luzCasa", House);
            Mode("luzParede", Leaks);
            Mode("luzCidade", Town);
            Mode("luzModelos", Models);
            Mode("luzRede", Shared);
            Mode("luzCaverna", Cavern);
            Mode("luzFarol", Lighthouse);
            Mode("luzGiro", Turn);
            RegisterProofs();
            RegisterSealed();
            BootGuest();
        }

        static void BootGuest()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int role = System.Array.IndexOf(args, "-autopilot");
            if (role < 0 || role + 1 >= args.Length || args[role + 1] != "client" || System.Array.IndexOf(args, "-luzRede") < 0) return;
            var holder = new GameObject("[LuzConvidado]");
            Object.DontDestroyOnLoad(holder);
            holder.AddComponent<Guest>();
        }

        [DefaultExecutionOrder(1000)]
        sealed class Guest : MonoBehaviour
        {
            float clock;
            int step;

            void Update()
            {
                PlayerAgent agent = Game.localPlayer;
                AutoPilot current = FindAnyObjectByType<AutoPilot>();
                if (agent == null || current == null || !Game.worldReady || Game.building == null) return;
                GameInput.simulatedMove = Vector2.zero;
                var lamps = new List<BaseLight>();
                foreach (StructurePiece piece in Game.building.structures) if (piece.lamp != null) lamps.Add(piece.lamp);
                if (lamps.Count < 3) return;
                clock += Time.unscaledDeltaTime;
                lamps.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
                if (step == 0 && clock > 1.5f)
                {
                    step = 1;
                    Say(current, $"convidado chegou e vê {lamps.Count} luzes: {State(lamps)} (esperado apagada, acesa, acesa)");
                }
                if (step == 1 && clock > 4f && lamps[1].CanInteract(agent) && Vector3.Distance(agent.transform.position, lamps[1].transform.position) < 4.5f)
                {
                    step = 2;
                    Say(current, $"convidado aperta E na dele: aviso=\"{lamps[1].GetPrompt(agent)}\"; na do dono da casa pode={lamps[2].CanInteract(agent)}");
                    lamps[1].Interact(agent);
                    lamps[2].Interact(agent);
                }
                if (step == 2 && clock > 9f)
                {
                    step = 3;
                    Say(current, $"depois do toque: {State(lamps)} (esperado apagada, apagada, acesa)");
                }
            }

            static void Say(AutoPilot current, string text)
            {
                current.Note(text);
                Debug.Log("[LUZ] " + text);
            }

            static string State(List<BaseLight> lamps)
            {
                var text = new System.Text.StringBuilder();
                foreach (BaseLight lamp in lamps) text.Append(text.Length > 0 ? ", " : string.Empty).Append(lamp.lit.Value ? "acesa" : "apagada");
                return text.ToString();
            }
        }

        static IEnumerator Shared()
        {
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 5f) + 0.14f;
            Box(site, 3, 1, "madeira", false);
            yield return new WaitForSeconds(0.5f);
            var lamps = new List<BaseLight>();
            for (int i = 0; i < 3; i++) lamps.Add(Raise("tocha_chao", site + new Vector3(-3f + i * 3f, 0f, 0.9f), 0f).lamp);
            lamps[0].lit.Value = false;
            float begin = Time.time;
            PlayerAgent guest = null;
            while (Time.time - begin < 60f && guest == null)
            {
                foreach (PlayerAgent agent in Game.players) if (agent != player) guest = agent;
                yield return null;
            }
            if (guest == null)
            {
                Check(false, "convidado não entrou");
                yield break;
            }
            guest.vitals.godMode = true;
            var owned = lamps[1].GetComponent<StructurePiece>();
            for (int i = 0; i < 90; i++)
            {
                if (guest == null) break;
                if (owned.ownerDisplayName != guest.displayName) owned.ServerSetup(guest.displayName, guest.groupId.Value, 100f);
                guest.ServerTeleport(site + new Vector3(0f, 0.05f, -0.6f), 0f);
                yield return new WaitForSeconds(1.5f);
                if (!lamps[1].lit.Value) break;
            }
            Check(!lamps[1].lit.Value && lamps[2].lit.Value, $"convidado apagou a luz do meio no servidor: {lamps[0].lit.Value} {lamps[1].lit.Value} {lamps[2].lit.Value}");
            yield return new WaitForSeconds(6f);
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) => Drive(current, agent, t, script));

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> script)
        {
            if (t < 1f || running) return;
            running = true;
            pilot = current;
            player = agent;
            agent.vitals.godMode = true;
            agent.cameraRig.SetThirdPerson(false);
            current.StartCoroutine(Guard(script()));
        }

        static IEnumerator Guard(IEnumerator script)
        {
            yield return script;
            pilot.Note($"LUZ total: {good} OK, {bad} FALHA");
            pilot.Leave();
        }

        static void Tune()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, "-luzTom");
            if (at < 0 || at + 1 >= args.Length) return;
            foreach (string entry in args[at + 1].Split(','))
            {
                string[] parts = entry.Split(':');
                float intensity = float.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);
                float range = float.Parse(parts[2], System.Globalization.CultureInfo.InvariantCulture);
                ColorUtility.TryParseHtmlString("#" + parts[3], out Color color);
                foreach (StructurePiece piece in Game.building.structures)
                {
                    if (piece.pieceId != parts[0]) continue;
                    if (piece.lamp != null)
                    {
                        piece.lamp.intensity = intensity;
                        piece.lamp.range = range;
                        piece.lamp.lamp.color = color;
                        continue;
                    }
                    Campfire fire = piece.GetComponent<Campfire>();
                    if (fire == null) continue;
                    fire.baseIntensity = intensity;
                    fire.baseRange = range;
                    fire.fireLight.color = color;
                }
            }
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            pilot.Note((condition ? "OK " : "FALHA ") + text);
        }

        static void SetClock(bool night, float phase)
        {
            WorldState world = Game.world;
            float time = night ? world.dayLength.Value + phase * world.nightLength.Value : phase * world.dayLength.Value;
            world.cycleAnchor.Value = NetworkManager.Singleton.ServerTime.Time - time;
        }

        static IEnumerator Night(bool night)
        {
            SetClock(night, night ? 0.45f : 0.4f);
            yield return new WaitForSeconds(night ? 5f : 2.5f);
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.SurfaceHeight(point.x, point.z);
            return point;
        }

        static float Level(Vector3 center, float reach)
        {
            float top = float.MinValue;
            for (int x = -4; x <= 4; x++)
            {
                for (int z = -4; z <= 4; z++) top = Mathf.Max(top, Game.terrain.SurfaceHeight(center.x + x * reach / 4f, center.z + z * reach / 4f));
            }
            return top;
        }

        static StructurePiece Raise(string id, Vector3 position, float yaw)
        {
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            return piece == null ? null : Game.building.ServerSpawnFor(piece, position, Quaternion.Euler(0f, yaw, 0f), player);
        }

        static IEnumerator Stand(Vector3 feet, Vector3 target)
        {
            Tune();
            player.motor.Teleport(feet, AutoPilot5ST.Yaw(target - feet));
            yield return new WaitForSeconds(0.35f);
            for (int i = 0; i < 4; i++)
            {
                AutoPilot5ST.Aim(player, target);
                yield return null;
            }
            yield return new WaitForSeconds(0.55f);
        }

        static IEnumerator Photo(string name, Vector3 feet, Vector3 target)
        {
            yield return Stand(feet, target);
            pilot.Shot(name);
            yield return null;
        }

        static void PrepareEye()
        {
            if (eye != null) return;
            var holder = new GameObject("CameraDeFoto");
            eye = holder.AddComponent<Camera>();
            eye.CopyFrom(player.cameraRig.worldCamera);
            eye.cullingMask = ~Layers.viewModelMask;
            eye.enabled = false;
            eye.nearClipPlane = 0.1f;
            var data = holder.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = true;
            data.renderShadows = true;
            frame = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            frame.Create();
            image = new Texture2D(width, height, TextureFormat.RGB24, false);
            eye.targetTexture = frame;
        }

        static byte[] Take(string name, Vector3 position, Vector3 target, float fieldOfView, bool directed = true)
        {
            PrepareEye();
            eye.transform.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            eye.fieldOfView = fieldOfView;
            if (directed && LampDirector.current != null)
            {
                LampDirector.current.Forget();
                for (int i = 0; i < 14; i++) LampDirector.current.Compose(eye, 1f);
            }
            eye.Render();
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = frame;
            image.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
            RenderTexture.active = active;
            if (name != null) File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + ".png"), image.EncodeToPNG());
            return image.GetRawTextureData();
        }

        static float Brighter(byte[] lit, byte[] dark, out float share)
        {
            float sum = 0f;
            int count = 0;
            int pixels = lit.Length / 3;
            for (int i = 0; i < pixels; i++)
            {
                int at = i * 3;
                float gain = (lit[at] - dark[at]) * 0.3f + (lit[at + 1] - dark[at + 1]) * 0.59f + (lit[at + 2] - dark[at + 2]) * 0.11f;
                sum += Mathf.Max(0f, gain);
                if (gain > 5f) count++;
            }
            share = count / (float)pixels;
            return sum / pixels;
        }

        static void Plain(bool plain)
        {
            LampDirector.current.enabled = !plain;
            if (!plain) return;
            foreach (LampShade shade in LampShade.all) shade.Bare();
        }

        static void Switch(IEnumerable<BaseLight> lamps, bool on)
        {
            foreach (BaseLight lamp in lamps) lamp.lit.Value = on;
        }

        static List<StructurePiece> Box(Vector3 center, int cellsX, int cellsZ, string tier, bool closed)
        {
            var list = new List<StructurePiece>();
            const float cell = BuildingSystem.cellSize;
            for (int x = 0; x < cellsX; x++)
            {
                for (int z = 0; z < cellsZ; z++)
                {
                    Vector3 middle = center + new Vector3((x - (cellsX - 1) * 0.5f) * cell, 0f, (z - (cellsZ - 1) * 0.5f) * cell);
                    list.Add(Raise("fundacao_" + tier, middle, 0f));
                    if (z == 0) list.Add(Raise((closed ? "parede_" : x == 0 ? "batente_" : "janela_") + tier, middle + Vector3.back * half, 0f));
                    if (z == cellsZ - 1) list.Add(Raise("parede_" + tier, middle + Vector3.forward * half, 0f));
                    if (x == 0) list.Add(Raise((closed || z > 0 ? "parede_" : "janela_") + tier, middle + Vector3.left * half, 90f));
                    if (x == cellsX - 1) list.Add(Raise("parede_" + tier, middle + Vector3.right * half, 90f));
                    list.Add(Raise("piso_" + tier, middle + Vector3.up * storey, 0f));
                }
            }
            return list;
        }

        static BaseLight Hang(string id, Vector3 from, Vector3 target, float yaw = 0f)
        {
            BuildingSystem building = Game.building;
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            Physics.SyncTransforms();
            string reason = "sem encaixe";
            Vector3 position = Vector3.zero;
            bool fits = piece != null && building.TrySnap(piece, new Ray(from, (target - from).normalized), yaw, out position, out Quaternion rotation) && building.ValidatePlacement(piece, position, rotation, player, false, out reason);
            if (!fits)
            {
                Check(false, $"colocar {id} em {target:0.0}: {reason}");
                return null;
            }
            building.TrySnap(piece, new Ray(from, (target - from).normalized), yaw, out position, out rotation);
            ushort item = Game.items.IndexOf(id);
            player.inventory.ServerAdd(new ItemStack(item, 1));
            int before = building.count;
            bool placed = player.inventory.model.TryFind(item, out ItemLocation where, out _) && building.ServerPlaceItem(player, where, position, rotation, out reason);
            if (!placed || building.count == before)
            {
                Check(false, $"colocar {id}: {reason}");
                return null;
            }
            return building.structures[building.count - 1].lamp;
        }

        static IEnumerator Furnish(Vector3 site, List<BaseLight> lamps)
        {
            Box(site, 3, 2, "madeira", false);
            Raise("batente_madeira", site + new Vector3(1.5f, 0f, -1.5f), 90f);
            Raise("parede_madeira", site + new Vector3(1.5f, 0f, 1.5f), 90f);
            Raise("cama", site + new Vector3(-3.7f, 0f, 1.7f), 0f);
            Raise("bancada", site + new Vector3(-0.6f, 0f, 2.35f), 180f);
            Raise("caixa_madeira", site + new Vector3(-3.8f, 0f, -0.5f), 90f);
            Raise("armario_madeira", site + new Vector3(3.9f, 0f, 2.3f), 180f);
            Raise("caixa_metal", site + new Vector3(3.8f, 0f, -0.2f), -90f);
            yield return Stand(site + new Vector3(-1.5f, 0.05f, 0f), site + new Vector3(-1.5f, 1.6f, 2f));
            Vector3 room = site + new Vector3(-1.5f, 1.7f, 0f);
            lamps.Add(Hang("tocha_parede", room, site + new Vector3(-2.4f, 1.75f, 2.9f)));
            lamps.Add(Hang("tocha_parede", room, site + new Vector3(1.4f, 1.75f, 1.2f)));
            lamps.Add(Hang("lampiao_mesa", room + Vector3.up * 0.2f, site + new Vector3(-3.8f, 0.76f, -0.5f)));
            lamps.Add(Hang("lampiao_teto", room, site + new Vector3(-1.4f, 3f, 0.1f)));
            lamps.Add(Hang("tocha_chao", room, site + new Vector3(0.7f, 0f, -2.2f)));
            yield return Stand(site + new Vector3(3f, 0.05f, 0f), site + new Vector3(4f, 1.6f, 0f));
            lamps.Add(Hang("tocha_parede", site + new Vector3(3f, 1.7f, 0f), site + new Vector3(4.4f, 1.75f, 1.2f)));
            yield return Stand(site + new Vector3(-3f, 0.05f, -5.6f), site + new Vector3(-3f, 0f, -8f));
            Vector3 yard = site + new Vector3(-3f, 1.6f, -5.6f);
            lamps.Add(Hang("poste_madeira", yard, Ground(site + new Vector3(-0.9f, 0f, -5.4f)), 90f));
            lamps.Add(Hang("braseiro", yard, Ground(site + new Vector3(-5.4f, 0f, -7f))));
            lamps.RemoveAll(lamp => lamp == null);
            Check(lamps.Count == 8, $"luzes colocadas pelo caminho do jogador: {lamps.Count} de 8");
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Turn()
        {
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 7f) + 0.14f;
            var lamps = new List<BaseLight>();
            yield return Furnish(site, lamps);
            yield return Night(true);
            yield return Stand(site + new Vector3(-0.6f, 0.05f, -0.4f), site + new Vector3(-3.4f, 1.3f, 2.4f));
            Time.captureDeltaTime = 1f / 30f;
            int swaps = 0;
            var before = new HashSet<LampShade>();
            for (int i = 0; i < 90; i++)
            {
                player.motor.AddRecoil(0f, 4f);
                yield return new WaitForEndOfFrame();
                foreach (LampShade shade in LampShade.all) if (shade.isShadowed != before.Contains(shade))
                {
                    swaps++;
                    if (shade.isShadowed) before.Add(shade);
                    else before.Remove(shade);
                }
                if (i % 4 == 0) pilot.Shot($"giro_{i:00}");
            }
            Time.captureDeltaTime = 0f;
            pilot.Note($"volta completa em 3 s: {swaps} trocas de sombra");
        }

        static IEnumerator House()
        {
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 7f) + 0.14f;
            yield return Night(false);
            var lamps = new List<BaseLight>();
            yield return Furnish(site, lamps);
            yield return Views(site, "dia");
            yield return Night(true);
            yield return Views(site, "noite");
            yield return Toggle(site, lamps);
            yield return Reload(lamps);
        }

        static IEnumerator Reload(List<BaseLight> lamps)
        {
            lamps[1].lit.Value = false;
            yield return null;
            var saves = new List<StructureSave>();
            foreach (StructureSave save in Game.building.CaptureStructures())
            {
                BuildPiece piece = Game.data.buildCatalog.Find(save.pieceId);
                if (piece != null && piece.prefab.GetComponent<BaseLight>() != null) saves.Add(JsonUtility.FromJson<StructureSave>(JsonUtility.ToJson(save)));
            }
            Vector3 dark = lamps[1].transform.position;
            Quaternion turn = lamps[1].transform.rotation;
            foreach (BaseLight lamp in lamps) lamp.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.4f);
            Game.building.RestoreStructures(saves);
            yield return new WaitForSeconds(0.6f);
            var back = new List<BaseLight>();
            int off = 0;
            bool placed = false;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.lamp == null) continue;
                back.Add(piece.lamp);
                if (piece.lamp.lit.Value) continue;
                off++;
                placed = (piece.transform.position - dark).sqrMagnitude < 0.0001f && Quaternion.Angle(piece.transform.rotation, turn) < 0.5f;
            }
            Check(back.Count == saves.Count && off == 1 && placed, $"recarregar o mundo: {back.Count} de {saves.Count} luzes voltaram, {off} apagada, no mesmo lugar={placed}");
            yield return new WaitForSeconds(16f);
            int standing = 0;
            foreach (BaseLight lamp in back) if (lamp != null) standing++;
            Check(standing == back.Count, $"luzes continuam presas depois de recarregar: {standing} de {back.Count}");
            BaseLight torch = back.Find(lamp => lamp.name.StartsWith("tocha_parede"));
            BaseLight hanging = back.Find(lamp => lamp.name.StartsWith("lampiao_teto"));
            yield return Support(torch, hanging);
        }

        static IEnumerator Views(Vector3 site, string period)
        {
            Vector3 up = Vector3.up * 0.05f;
            yield return Photo(period + "_sala_a", site + new Vector3(0.9f, 0f, -0.9f) + up, site + new Vector3(-3.4f, 1.3f, 2.4f));
            yield return Photo(period + "_sala_b", site + new Vector3(-4f, 0f, 0.6f) + up, site + new Vector3(1.2f, 1.3f, -0.6f));
            yield return Photo(period + "_quarto", site + new Vector3(2.4f, 0f, -2.3f) + up, site + new Vector3(4f, 1.2f, 2.2f));
            yield return Photo(period + "_fora_frente", Ground(site + new Vector3(4.5f, 0f, -11f)) + up, site + new Vector3(-1f, 1.2f, -2f));
            yield return Photo(period + "_fora_fundos", Ground(site + new Vector3(-7f, 0f, 8f)) + up, site + new Vector3(0f, 1.2f, 0f));
            yield return Photo(period + "_porta", Ground(site + new Vector3(-3.1f, 0f, -7.6f)) + up, site + new Vector3(-2.6f, 1.4f, 0f));
        }

        static IEnumerator Toggle(Vector3 site, List<BaseLight> lamps)
        {
            BaseLight torch = lamps[0];
            Vector3 feet = torch.transform.position + torch.transform.forward * 1.5f;
            feet.y = site.y + 0.05f;
            yield return Stand(feet, torch.transform.position + torch.transform.forward * 0.12f);
            string prompt = player.interactor.currentPrompt;
            bool aimed = ReferenceEquals(player.interactor.current, torch) && player.interactor.canInteract;
            pilot.Shot("aviso_apagar");
            yield return null;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            Check(aimed && !torch.lit.Value && !torch.lamp.enabled, $"apagar a tocha com E: mirada={aimed} aviso=\"{prompt}\" acesa={torch.lit.Value} luz={torch.lamp.enabled}");
            var saves = Game.building.CaptureStructures();
            int off = 0;
            foreach (StructureSave save in saves) if (save.lightOff) off++;
            Check(off == 1, $"salvamento guarda a tocha apagada: {off} de {saves.Count} estruturas");
            pilot.Shot("aviso_acender");
            yield return null;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            Check(torch.lit.Value && torch.lamp.enabled, $"acender de novo com E: acesa={torch.lit.Value} luz={torch.lamp.enabled}");
            Switch(lamps, false);
            yield return new WaitForSeconds(1f);
            yield return Photo("apagada_sala", site + new Vector3(0.9f, 0.05f, -0.9f), site + new Vector3(-3.4f, 1.3f, 2.4f));
            Switch(lamps, true);
            yield return new WaitForSeconds(0.8f);
        }

        static IEnumerator Support(BaseLight torch, BaseLight hanging)
        {
            StructurePiece wall = null;
            StructurePiece roof = null;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.kind == PieceKind.Wall && piece.Owns(Behind(torch.transform.position, -torch.transform.forward))) wall = piece;
                if (piece.kind == PieceKind.Floor && piece.Owns(Behind(hanging.transform.position, Vector3.up))) roof = piece;
            }
            Check(wall != null && roof != null, "luzes presas em peças da base");
            if (wall != null) wall.ServerDestroy(false);
            if (roof != null) roof.ServerDestroy(false);
            yield return new WaitForSeconds(1.4f);
            Check(torch == null && hanging == null, $"sem a parede e o teto a tocha e o lustre caem: tocha={torch != null} lustre={hanging != null}");
        }

        static Collider Behind(Vector3 from, Vector3 direction) => Physics.Raycast(from - direction * 0.1f, direction, out RaycastHit hit, 0.4f, Layers.structureMask, QueryTriggerInteraction.Ignore) ? hit.collider : null;

        static IEnumerator Leaks()
        {
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 5f) + 0.14f;
            yield return Night(true);
            Box(site, 2, 2, "pedra", true);
            yield return Stand(site + new Vector3(0f, 0.05f, 0f), site + new Vector3(0f, 1.6f, 2f));
            StructurePiece hearth = Raise("fogueira", site + new Vector3(0.6f, 0f, 0.4f), 0f);
            yield return new WaitForSeconds(1.2f);
            player.motor.Teleport(Ground(site + new Vector3(0f, 0f, -16f)) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(1f);
            Vector3 corner = Ground(site + new Vector3(-7f, 0f, -7.5f)) + Vector3.up * 2.4f;
            Vector3 look = site + new Vector3(-1f, 0.4f, -1f);
            Light fire = hearth.GetComponentInChildren<Light>();
            yield return Compare("fogueira", new[] { fire.gameObject }, corner, look);
            if (hearth != null) hearth.ServerDestroy(false);
            yield return Stand(site + new Vector3(0f, 0.05f, 0f), site + new Vector3(0f, 1.6f, 2f));
            var torches = new List<GameObject>();
            for (int i = 0; i < 16; i++)
            {
                Vector3 side = Quaternion.Euler(0f, i / 4 * 90f, 0f) * new Vector3(-2.2f + i % 4 * 1.45f, 1.75f, 2.9f);
                BaseLight torch = Hang("tocha_parede", site + Vector3.up * 1.7f, site + side);
                if (torch != null) torches.Add(torch.gameObject);
            }
            yield return new WaitForSeconds(0.8f);
            yield return Photo("dezesseis_tochas", site + new Vector3(-2f, 0.05f, -2f), site + new Vector3(1.4f, 1.5f, 1.6f));
            pilot.Note($"dentro com {torches.Count} tochas: {LampDirector.current.shadowedCount} com sombra de {LampDirector.current.visibleCount} à vista");
            yield return Rate("16 tochas na sala");
            player.motor.Teleport(Ground(site + new Vector3(0f, 0f, -16f)) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(1f);
            yield return Compare("dezesseis_tochas_fora", torches.ToArray(), corner, look);
            StructurePiece outside = Raise("braseiro", Ground(site + new Vector3(-4.6f, 0f, 0f)), 0f);
            yield return new WaitForSeconds(0.8f);
            foreach (GameObject torch in torches) torch.GetComponent<BaseLight>().lit.Value = false;
            yield return new WaitForSeconds(0.8f);
            yield return Compare("braseiro_de_fora", new[] { outside.gameObject }, site + new Vector3(2.2f, 1.6f, 2.2f), site + new Vector3(-2.4f, 0.6f, -1.4f));
        }

        static IEnumerator Compare(string name, GameObject[] lights, Vector3 from, Vector3 look)
        {
            yield return new WaitForEndOfFrame();
            byte[] lit = Take("vaza_" + name + "_agora", from, look, 62f);
            Plain(true);
            byte[] before = Take("vaza_" + name + "_antes", from, look, 62f, false);
            foreach (GameObject light in lights) light.SetActive(false);
            byte[] dark = Take("vaza_" + name + "_apagado", from, look, 62f, false);
            foreach (GameObject light in lights) light.SetActive(true);
            Plain(false);
            float now = Brighter(lit, dark, out float nowShare);
            float old = Brighter(before, dark, out float oldShare);
            Check(nowShare < 0.004f && oldShare > nowShare * 4f, $"{name}: luz do outro lado da parede agora {now:0.000} em {nowShare * 100f:0.00}% da tela; antes {old:0.000} em {oldShare * 100f:0.0}%");
        }

        static IEnumerator Rate(string label)
        {
            var text = new System.Text.StringBuilder(label + ":");
            for (int pass = 0; pass < 4; pass++)
            {
                Plain(pass % 2 == 1);
                yield return new WaitForSeconds(1.2f);
                int frames = 0;
                float begin = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - begin < 1.5f)
                {
                    frames++;
                    yield return null;
                }
                text.Append(pass % 2 == 0 ? " com sombras " : " sem nada ").Append(((Time.realtimeSinceStartup - begin) * 1000f / frames).ToString("0.0")).Append(" ms");
            }
            Plain(false);
            pilot.Note(text.ToString());
            var watch = new System.Diagnostics.Stopwatch();
            const int laps = 90;
            for (int i = 0; i < laps; i++)
            {
                yield return null;
                watch.Start();
                LampDirector.current.Compose(player.cameraRig.worldCamera, Time.deltaTime);
                watch.Stop();
            }
            pilot.Note($"{label}: escolher as luzes custa {watch.Elapsed.TotalMilliseconds / laps:0.000} ms por quadro com {LampShade.all.Count} luzes");
        }

        static IEnumerator Town()
        {
            yield return Night(true);
            var lamps = new List<PoiLamp>();
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>(FindObjectsInactive.Exclude)) if (lamp.name.StartsWith("Lampiao")) lamps.Add(lamp);
            pilot.Note($"postes no mapa: {lamps.Count}, luzes com sombra possível: {LampShade.all.Count}");
            PoiLamp best = null;
            Vector3 inside = Vector3.zero;
            Vector3 facing = Vector3.forward;
            int crowd = 0;
            foreach (PoiLamp lamp in lamps)
            {
                int near = 0;
                foreach (PoiLamp other in lamps) if ((other.transform.position - lamp.transform.position).sqrMagnitude < 2500f) near++;
                if (near <= crowd || !Behind(lamp.transform.position, out Vector3 room, out Vector3 toward)) continue;
                crowd = near;
                best = lamp;
                inside = room;
                facing = toward;
            }
            if (best == null)
            {
                Check(false, "nenhum poste com casa por perto");
                yield break;
            }
            Vector3 foot = Ground(best.transform.position);
            var views = new List<Vector3>();
            for (int turn = 0; turn < 24 && views.Count < 4; turn++)
            {
                Vector3 spot = Ground(foot + Quaternion.Euler(0f, turn * 15f, 0f) * Vector3.forward * (turn % 2 == 0 ? 9f : 13f));
                if (Physics.Raycast(spot + Vector3.up * 0.5f, Vector3.up, 20f, Layers.groundMask) || Physics.Linecast(spot + Vector3.up * 1.6f, best.transform.position + Vector3.down * 0.5f, Layers.groundMask) || Physics.CheckSphere(spot + Vector3.up, 0.6f, Layers.worldMask)) continue;
                if (views.Count == 0 || (views[views.Count - 1] - spot).magnitude > 5f) views.Add(spot);
            }
            for (int i = 0; i < views.Count; i++) yield return Photo("cidade_rua_" + i, views[i] + Vector3.up * 0.1f, foot + Vector3.up * 1.9f);
            pilot.Note($"rua: {LampDirector.current.shadowedCount} com sombra de {LampDirector.current.visibleCount} à vista, {crowd} postes a até 50 m");
            yield return Rate("rua da cidade à noite");
            yield return Photo("cidade_casa", inside + Vector3.up * 0.05f, inside - facing * 3f + Vector3.up * 1.2f);
            yield return new WaitForEndOfFrame();
            byte[] now = Take("cidade_casa_agora", inside + Vector3.up * 1.6f, inside + facing * 3f + Vector3.up * 0.9f, 70f);
            Plain(true);
            byte[] old = Take("cidade_casa_antes", inside + Vector3.up * 1.6f, inside + facing * 3f + Vector3.up * 0.9f, 70f, false);
            Plain(false);
            float gone = Brighter(old, now, out float share);
            pilot.Note($"casa ao lado do poste: luz que atravessava a parede {gone:0.0} em {share * 100f:0}% da tela");
            foreach (PoiInfo poi in Game.pois.pois)
            {
                if (poi.kind != PoiKind.Camp) continue;
                yield return Photo("acampamento", Ground(poi.position + new Vector3(5f, 0f, -5f)) + Vector3.up * 0.1f, poi.position + Vector3.up);
                break;
            }
        }

        static bool Behind(Vector3 lamp, out Vector3 room, out Vector3 toward)
        {
            room = Vector3.zero;
            toward = Vector3.forward;
            for (int turn = 0; turn < 24; turn++)
            {
                Vector3 way = Quaternion.Euler(0f, turn * 15f, 0f) * Vector3.forward;
                Vector3 from = Ground(lamp) + Vector3.up * 1.4f;
                if (!Physics.Raycast(from, way, out RaycastHit wall, 9f, Layers.worldMask, QueryTriggerInteraction.Ignore) || Mathf.Abs(wall.normal.y) > 0.1f) continue;
                Vector3 point = wall.point + way * 2f;
                if (Physics.CheckSphere(point, 0.4f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                if (!Physics.Raycast(point, Vector3.up, 6f, Layers.worldMask, QueryTriggerInteraction.Ignore) || !Physics.Raycast(point, Vector3.down, out RaycastHit floor, 2.5f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                if (Physics.CheckCapsule(floor.point + Vector3.up * 0.4f, floor.point + Vector3.up * 1.5f, 0.34f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                room = floor.point;
                toward = -way;
                return true;
            }
            return false;
        }

        static bool Nook(Vector3 lamp, float reach, out Vector3 feet)
        {
            feet = Vector3.zero;
            float best = 0f;
            for (int turn = 0; turn < 36; turn++)
            {
                Vector3 way = Quaternion.Euler(0f, turn * 10f, 0f) * Vector3.forward;
                float free = Physics.Raycast(lamp, way, out RaycastHit wall, reach, Layers.groundMask, QueryTriggerInteraction.Ignore) ? wall.distance : reach;
                Vector3 point = lamp + way * (free - 0.8f);
                if (free < 2.6f || free <= best || !Physics.Raycast(point, Vector3.down, out RaycastHit floor, 4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                if (floor.normal.y < 0.8f || Physics.CheckCapsule(floor.point + Vector3.up * 0.45f, floor.point + Vector3.up * 1.5f, 0.34f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                best = free;
                feet = floor.point;
            }
            return best > 0f;
        }

        static IEnumerator Lighthouse()
        {
            yield return Night(true);
            PoiLamp tower = null;
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>(FindObjectsInactive.Exclude)) if (lamp.spinner != null) tower = lamp;
            if (tower == null)
            {
                Check(false, "sem farol neste mapa");
                yield break;
            }
            Vector3 foot = Ground(tower.transform.position);
            Vector3 inland = Vector3.ProjectOnPlane(-foot, Vector3.up).normalized;
            Vector3 spot = Ground(foot + inland * 46f);
            yield return Stand(spot + Vector3.up * 0.1f, foot + Vector3.up * 6f);
            for (int i = 0; i < 6; i++)
            {
                yield return new WaitForSeconds(0.55f);
                yield return new WaitForEndOfFrame();
                Take("farol_" + i, spot + Vector3.up * 9f + inland * 8f, foot + Vector3.up * 5f, 70f);
            }
            LampShade[] beams = tower.GetComponentsInChildren<LampShade>();
            int shadowed = 0;
            foreach (LampShade beam in beams) if (beam.isShadowed) shadowed++;
            Check(beams.Length == 2 && shadowed == 2, $"feixes do farol com sombra: {shadowed} de {beams.Length}, luzes com sombra {LampDirector.current.shadowedCount}");
        }

        static IEnumerator Cavern()
        {
            yield return Night(true);
            int taken = 0;
            foreach (PoiLamp lamp in Object.FindObjectsByType<PoiLamp>(FindObjectsInactive.Exclude))
            {
                if (taken >= 3 || lamp.lamp == null || lamp.flame == null || !Game.terrain.IsInsideCave(lamp.transform.position) || !Nook(lamp.lamp.transform.position, 8f, out Vector3 feet)) continue;
                Vector3 target = lamp.lamp.transform.position + Vector3.down * 0.4f;
                yield return Photo("caverna_" + taken, feet + Vector3.up * 0.05f, target);
                yield return new WaitForEndOfFrame();
                Take("caverna_" + taken + "_agora", feet + Vector3.up * 1.6f, target, 75f);
                Plain(true);
                Take("caverna_" + taken + "_antes", feet + Vector3.up * 1.6f, target, 75f, false);
                Plain(false);
                taken++;
            }
            Check(taken > 0, $"tochas em caverna fotografadas: {taken}");
        }

        static IEnumerator Models()
        {
            Vector3 site = AutoPilot4G.TestSite();
            yield return Stand(site + new Vector3(0f, 0.1f, -14f), site);
            site.y = Level(site, 9f) + 0.14f;
            string[] ids = { "tocha_parede", "tocha_chao", "lampiao_mesa", "lampiao_teto", "poste_madeira", "braseiro" };
            float[] rise = { 1.5f, 0f, 0f, 3f, 0f, 0f };
            float[] look = { 0.1f, 1f, 0.24f, -0.5f, 1.7f, 0.6f };
            float[] away = { 1.1f, 1.5f, 0.85f, 1.35f, 2.2f, 1.7f };
            var stands = new List<Vector3>();
            for (int i = 0; i < ids.Length; i++)
            {
                Vector3 place = site + new Vector3(-10f + i * 4f, 0f, 0f);
                Raise("fundacao_madeira", place, 0f);
                Raise("parede_madeira", place + Vector3.forward * half, 180f);
                if (i == 3) Raise("piso_madeira", place + Vector3.up * storey, 0f);
                Vector3 spot = place + Vector3.up * rise[i];
                if (i == 0) spot = place + new Vector3(0f, rise[i], half - 0.16f);
                Raise(ids[i], spot, 180f);
                stands.Add(spot);
            }
            foreach (bool night in new[] { false, true })
            {
                Tune();
                yield return Night(night);
                player.motor.Teleport(Ground(site + new Vector3(0f, 0f, -9f)) + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.8f);
                for (int i = 0; i < ids.Length; i++)
                {
                    Vector3 target = stands[i] + Vector3.up * look[i];
                    if (i == 0) target += Vector3.back * 0.15f;
                    yield return new WaitForEndOfFrame();
                    Take((night ? "noite_" : "dia_") + ids[i], target + new Vector3(0.62f, 0.3f, -1f).normalized * away[i], target, 48f);
                }
                Take((night ? "noite" : "dia") + "_todas", site + new Vector3(0f, 3.4f, -13f), site + new Vector3(0f, 1.2f, 0f), 62f);
            }
            player.inventory.ServerClear();
            foreach (string id in ids)
            {
                player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            }
            yield return Night(false);
            yield return Stand(Ground(site + new Vector3(0f, 0f, -9f)) + Vector3.up * 0.1f, site + Vector3.up);
            if (Game.ui != null) Game.ui.OpenInventory();
            yield return new WaitForSeconds(0.7f);
            pilot.Shot("inventario");
            yield return null;
            if (Game.ui != null) Game.ui.CloseAll();
        }
    }
}
