using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4B
    {
        const float cell = BuildingSystem.cellSize;
        const float half = BuildingSystem.halfCell;
        const float storey = BuildingSystem.storeyHeight;

        static readonly string[] tierKeys = { "madeira", "pedra", "metal" };
        static readonly string[] tools = { "", "faca", "taco", "martelo", "picareta", "machado" };
        static readonly List<StructurePiece> built = new List<StructurePiece>();
        static readonly List<StructurePiece> targets = new List<StructurePiece>();
        static readonly List<Enemy> raiders = new List<Enemy>();
        static Vector3 site;
        static float siteYaw;
        static int failures;
        static float healthBefore;
        static float stoneBefore;
        static float woodBefore;
        static StructurePiece hut;
        static StructurePiece crate;
        static StructurePiece bed;
        static int bashSamples;
        static int chaseSamples;
        static float hutTime;
        static int standing;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            built.Clear();
            targets.Clear();
            raiders.Clear();
            failures = 0;
            hut = null;
            crate = null;
            bed = null;
            bashSamples = 0;
            chaseSamples = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("buildTest", RunBuild);
            AutoPilot.RegisterMode("toolTest", RunTools);
            AutoPilot.RegisterMode("raidTest", RunRaid);
        }

        static BuildPiece Piece(string id) => Game.building.catalog.Find(id);

        static Quaternion SiteRotation() => Quaternion.Euler(0f, siteYaw, 0f);

        public static Vector3 At(float x, float y, float z) => site + SiteRotation() * new Vector3(x, y, z);

        static void Expect(AutoPilot pilot, bool ok, string text)
        {
            if (!ok) failures++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Supply(PlayerAgent player)
        {
            foreach (string id in tierKeys)
            {
                ushort item = Game.items.IndexOf(Game.items.Find(id));
                if (player.inventory.ServerCount(item) < 60) DebugCheats.Give(player, id, 100);
            }
        }

        public static bool ChooseSite(AutoPilot pilot, PlayerAgent player, int skip)
        {
            foreach (Vector2 center in Game.terrain.buildingSites)
            {
                Vector3 position = new Vector3(center.x, 0f, center.y);
                if (Game.pois.IsSafeZone(position) || skip-- > 0) continue;
                site = new Vector3(center.x, 0f, center.y);
                site.y = Game.terrain.GetHeight(site.x, site.z);
                siteYaw = 20f;
                Stand(player, At(0f, 0.4f, -6f), At(0f, 1f, 0f));
                pilot.Note("terreno em " + site.ToString("0"));
                return true;
            }
            pilot.Note("FALHA sem clareira livre");
            return false;
        }

        static void Stand(PlayerAgent player, Vector3 feet, Vector3 look)
        {
            Vector3 flat = look - feet;
            player.motor.Teleport(feet, Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg);
            Physics.SyncTransforms();
        }

        static StructurePiece Build(
            AutoPilot pilot,
            PlayerAgent player,
            string id,
            Vector3 feet,
            Vector3 aim,
            float yaw,
            Vector3 expected,
            string label
        )
        {
            Supply(player);
            Stand(player, feet, aim);
            Vector3 eye = player.eyePosition;
            BuildingSystem building = Game.building;
            BuildPiece piece = Piece(id);
            int before = building.count;
            if (!building.TrySnap(piece, new Ray(eye, aim - eye), yaw, player.transform.position, out Vector3 position, out Quaternion rotation))
            {
                Expect(pilot, false, label + ": sem encaixe");
                return null;
            }
            bool placed = building.ServerBuild(piece, position, rotation, player, out string reason);
            bool right = expected == Vector3.zero || (position - expected).magnitude < 0.12f;
            if (label != null || !placed || !right) Expect(pilot, placed && right, (label ?? id) + (placed ? "" : " recusado: " + reason) + (right ? "" : " caiu em " + (Quaternion.Inverse(SiteRotation()) * (position - site)).ToString("0.00")));
            return placed && building.count > before ? building.structures[building.count - 1] : null;
        }

        static StructurePiece Spawn(PlayerAgent player, string id, Vector3 position, float yaw)
        {
            var state = new StructureSave { pieceId = id, position = position, rotation = Quaternion.Euler(0f, siteYaw + yaw, 0f), health = Piece(id).maxHealth, ownerName = player.displayName, groupId = player.groupId.Value };
            return Game.building.ServerSpawn(Piece(id), state, true);
        }

        static void ClearAll()
        {
            var all = new List<StructurePiece>(Game.building.structures);
            foreach (StructurePiece piece in all)
            {
                if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            }
        }

        static void MeasureOverlap(AutoPilot pilot, string label)
        {
            var overlap = new MeshOverlap();
            foreach (StructurePiece piece in Game.building.structures)
            {
                foreach (MeshFilter filter in piece.GetComponentsInChildren<MeshFilter>()) overlap.Add(filter.sharedMesh, filter.transform.localToWorldMatrix, piece.pieceId + "/" + filter.name);
            }
            overlap.Run();
            Expect(pilot, overlap.between + overlap.within == 0, $"{label}: {Game.building.count} peças reais, {overlap.faceCount} faces, coplanares sobrepostas entre={overlap.between} dentro={overlap.within}");
            for (int i = 0; i < Mathf.Min(6, overlap.samples.Count); i++) pilot.Note("      " + overlap.samples[i]);
        }

        static void Tower(AutoPilot pilot, PlayerAgent player)
        {
            StructurePiece foundation = Build(pilot, player, "fundacao_madeira", At(0f, 0.3f, -5f), new Vector3(site.x, Game.terrain.GetHeight(site.x, site.z), site.z), 0f, Vector3.zero, "fundação");
            if (foundation == null) return;
            site = foundation.transform.position;
            siteYaw = foundation.transform.eulerAngles.y;
            Vector3 inside = At(0f, 0.1f, 0f);
            Build(pilot, player, "batente_madeira", inside, At(0f, 1.2f, -half), 0f, At(0f, 0f, -half), "batente no térreo");
            Build(pilot, player, "parede_madeira", inside, At(-half, 1.2f, 0f), 0f, At(-half, 0f, 0f), "parede esquerda no térreo");
            Build(pilot, player, "parede_madeira", inside, At(half, 1.2f, 0f), 0f, At(half, 0f, 0f), "parede direita no térreo");
            Build(pilot, player, "janela_madeira", inside, At(0f, 1.2f, half), 0f, At(0f, 0f, half), "janela no térreo");
            Build(pilot, player, "escada_madeira", At(0f, 0.3f, -4.4f), At(0f, 0.02f, -0.2f), 0f, At(0f, 0f, 0f), "escada dentro da célula, vista pela porta");
            Vector3 landing = At(-0.7f, 1.75f, 0.95f);
            Build(pilot, player, "parede_madeira", landing, At(-half, storey + 0.9f, 0.4f), 0f, At(-half, storey, 0f), "PARTE 1 parede sobre parede sem piso (mirando no vazio acima)");
            Build(pilot, player, "parede_madeira", landing, At(half, storey - 0.7f, 0.4f), 0f, At(half, storey, 0f), "parede sobre parede mirando no topo da parede de baixo");
            Build(pilot, player, "janela_madeira", landing, At(0.3f, storey + 0.8f, -half), 0f, At(0f, storey, -half), "janela sobre batente sem piso");
            Build(pilot, player, "batente_madeira", landing, At(0.4f, storey + 0.7f, half), 0f, At(0f, storey, half), "batente sobre janela sem piso");
            Build(pilot, player, "porta_madeira", At(0f, 0.3f, -4.2f), At(0f, 1.1f, -half), 0f, At(0f, 0f, -half), "porta no batente do térreo");
            Build(pilot, player, "escada_madeira", landing, At(0f, storey, -0.2f), 0f, At(0f, storey, 0f), "escada sobre escada no poço");
            Vector3 upper = At(-0.7f, storey + 1.75f, 0.95f);
            Build(pilot, player, "parede_pedra", upper, At(-half, 2f * storey + 0.9f, 0.4f), 0f, At(-half, 2f * storey, 0f), "3º andar: parede de pedra sobre madeira");
            Build(pilot, player, "parede_metal", upper, At(half, 2f * storey + 0.9f, 0.4f), 0f, At(half, 2f * storey, 0f), "3º andar: parede de metal sobre madeira");
            Build(pilot, player, "janela_pedra", upper, At(0.3f, 2f * storey + 0.8f, -half), 0f, At(0f, 2f * storey, -half), "3º andar: janela de pedra");
            Build(pilot, player, "batente_metal", upper, At(0.4f, 2f * storey + 0.7f, half), 0f, At(0f, 2f * storey, half), "3º andar: batente de metal");
            Build(pilot, player, "piso_madeira", At(-0.7f, 2f * storey + 0.3f, -0.9f), At(0.1f, 3f * storey, 0.2f), 0f, At(0f, 3f * storey, 0f), "teto do 3º andar");
            Build(pilot, player, "parede_madeira", At(0f, 3f * storey + 0.1f, 0f), At(0f, 3f * storey + 1f, half), 0f, At(0f, 3f * storey, half), "4º andar: parede na borda do teto");
            Build(pilot, player, "piso_madeira", At(-0.7f, storey + 1.75f, 0.95f), At(0f, 2f * storey, cell), 0f, Vector3.zero, "sacada: piso do lado de fora da parede do 2º andar");
            Expect(pilot, true, "torre com " + Game.building.count + " peças");
        }

        static void WallSeam(AutoPilot pilot)
        {
            Physics.SyncTransforms();
            float[] heights = { storey - 0.19f, storey - 0.1f, storey - 0.03f, storey - 0.01f, storey + 0.03f };
            int solid = 0;
            foreach (float y in heights)
            {
                bool blocked = Physics.Raycast(At(-half - 1f, y, 0.4f), SiteRotation() * Vector3.right, out RaycastHit hit, 1.2f, Layers.structureMask, QueryTriggerInteraction.Ignore);
                StructurePiece piece = blocked ? hit.collider.GetComponentInParent<StructurePiece>() : null;
                if (piece != null && piece.kind == PieceKind.Wall) solid++;
            }
            Expect(pilot, solid == heights.Length, "junção entre paredes empilhadas sem piso barra tiros: " + solid + " de " + heights.Length + " alturas");
        }

        static void Stability(AutoPilot pilot, PlayerAgent player)
        {
            standing = Game.building.count;
            StructurePiece foundation = Find(PieceKind.Foundation, At(0f, 0f, 0f));
            foundation.ServerDestroy(false);
            pilot.Note("fundação destruída com " + standing + " peças em pé");
        }

        static StructurePiece Find(PieceKind kind, Vector3 position)
        {
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece != null && piece.isAlive && piece.kind == kind && (piece.transform.position - position).magnitude < 0.3f) return piece;
            }
            return null;
        }

        static void MixedHouse(PlayerAgent player)
        {
            int index = 0;
            string Mixed(string prefix) => prefix + "_" + tierKeys[index++ % 3];
            for (int x = 0; x < 2; x++)
            {
                for (int z = 0; z < 2; z++) built.Add(Spawn(player, Mixed("fundacao"), At(x * cell, 0f, z * cell), 0f));
            }
            for (int level = 0; level < 2; level++)
            {
                float y = level * storey;
                for (int x = 0; x < 2; x++)
                {
                    StructurePiece doorway = Spawn(player, Mixed("batente"), At(x * cell, y, -half), 0f);
                    Spawn(player, Mixed("porta"), doorway.transform.position, 0f);
                    Spawn(player, Mixed("parede"), At(x * cell, y, half), 180f);
                    Spawn(player, Mixed("janela"), At(x * cell, y, cell + half), 0f);
                }
                for (int z = 0; z < 2; z++)
                {
                    Spawn(player, Mixed("parede"), At(-half, y, z * cell), 90f);
                    Spawn(player, Mixed("janela"), At(half, y, z * cell), 270f);
                    Spawn(player, Mixed("parede"), At(cell + half, y, z * cell), 90f);
                }
                Spawn(player, Mixed("escada"), At(0f, y, 0f), 0f);
                Spawn(player, Mixed("piso"), At(cell, y + storey, 0f), 0f);
                Spawn(player, Mixed("piso"), At(cell, y + storey, cell), 90f);
                Spawn(player, Mixed("piso"), At(0f, y + storey, cell), 180f);
            }
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.door != null) piece.door.ServerInstallLock(piece.transform.position.y > site.y + 1f || piece.tier == BuildTier.Wood ? DoorLockKind.Keypad : DoorLockKind.Padlock, player);
            }
        }

        static void Openings(AutoPilot pilot, PlayerAgent player)
        {
            ClearAll();
            Vector3 foot = At(8f, 0f, 0f);
            foot.y = Game.terrain.GetHeight(foot.x, foot.z) + 0.1f;
            Quaternion outward = Quaternion.Euler(0f, siteYaw + 180f, 0f);
            Game.pois.AddDoorway(new PoiDoorway { position = foot, rotation = outward, width = 1.32f, height = 2.42f });
            Vector3 stand = foot + outward * new Vector3(0f, 0.2f, 3f);
            StructurePiece door = Build(pilot, player, "porta_madeira", stand, foot + Vector3.up * 1.1f, 0f, foot, "porta do jogador no vão livre de uma casa");
            if (door != null) Expect(pilot, (door.transform.localScale - new Vector3(1.1f, 1.1f, 1f)).magnitude < 0.001f, "porta ajustada ao vão de 1,32 x 2,42: escala " + door.transform.localScale.ToString("0.00"));
            ClearAll();
            BuildPiece piece = Piece("porta_madeira");
            Stand(player, stand, foot);
            var ray = new Ray(player.eyePosition, foot + Vector3.up * 1.1f - player.eyePosition);
            PoiDoorHook.isFree = id => false;
            Expect(pilot, !Game.building.TrySnap(piece, ray, 0f, out _, out _), "vão com a porta original ainda no lugar não aceita porta");
            PoiDoorHook.isFree = id => true;
            Vector3 barracks = foot + outward * new Vector3(6f, 0f, 0f);
            Game.pois.AddDoorway(new PoiDoorway { position = barracks, rotation = outward, width = 1.2f, height = 2.2f, military = true });
            Stand(player, barracks + outward * new Vector3(0f, 0.2f, 3f), barracks);
            ray = new Ray(player.eyePosition, barracks + Vector3.up * 1.1f - player.eyePosition);
            Expect(pilot, !Game.building.TrySnap(piece, ray, 0f, out _, out _), "vão militar não aceita porta");
        }

        static void SaveRoundTrip(AutoPilot pilot, PlayerAgent player)
        {
            ClearAll();
            Spawn(player, "batente_madeira", At(0f, 2f, 0f), 0f);
            StructurePiece door = Spawn(player, "porta_madeira", At(0f, 2f, 0f), 0f);
            door.door.ServerInstallLock(DoorLockKind.Keypad, player);
            StructurePiece other = Spawn(player, "porta_pedra", At(6f, 2f, 0f), 0f);
            other.door.ServerInstallLock(DoorLockKind.Padlock, player);
            other.door.lockShared.Value = true;
            var save = new WorldSave { structures = Game.building.CaptureStructures() };
            StructureSave locked = save.structures.Find(entry => entry.lockKind == (int)DoorLockKind.Keypad);
            locked.lockCode = "4821";
            locked.lockUsers.Add("Fulano");
            locked.scale = new Vector3(1.1f, 1.05f, 1f);
            string json = JsonUtility.ToJson(save);
            ClearAll();
            Game.building.RestoreStructures(JsonUtility.FromJson<WorldSave>(json).structures);
            List<StructureSave> again = Game.building.CaptureStructures();
            StructureSave back = again.Find(entry => entry.lockKind == (int)DoorLockKind.Keypad);
            StructureSave shared = again.Find(entry => entry.lockKind == (int)DoorLockKind.Padlock);
            Expect(pilot, again.Count == 3, "salvar/carregar mantém peças flutuando: " + again.Count + " de 3");
            Expect(pilot, back != null && back.lockCode == "4821" && back.lockUsers.Contains("Fulano") && back.lockOwner == player.displayName && Mathf.Abs(back.scale.x - 1.1f) < 0.001f, "teclado, código, lembrados e escala voltam do save");
            Expect(pilot, shared != null && shared.lockShared && shared.lockOwner == player.displayName, "cadeado com grupo liberado volta do save");
        }

        static void Cheats(PlayerAgent player)
        {
            player.vitals.godMode = true;
            QualitySettings.vSyncCount = 0;
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar" }) DebugCheats.Give(player, id, 1);
        }

        static void RunBuild(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (t > 1f && pilot.Once("kit")) Cheats(player);
            if (t > 2f && pilot.Once("equip")) pilot.EquipAll(player);
            if (t > 3f && pilot.Once("site")) ChooseSite(pilot, player, 0);
            if (t > 5f && pilot.Once("tower")) Tower(pilot, player);
            if (t > 6f && pilot.Once("towerOverlap"))
            {
                MeasureOverlap(pilot, "torre montada pelo jogo");
                WallSeam(pilot);
            }
            if (t > 6.2f && pilot.Once("towerShots"))
            {
                pilot.DroneShot("torre", At(-9f, 7f, -10f), At(0f, 4.5f, 0f), 50f, 400f);
                pilot.DroneShot("torre_dentro", At(-0.9f, 3.4f, 1f), At(1.2f, storey + 0.4f, -1.2f), 80f, 400f);
            }
            if (t > 7f && pilot.Once("destroy")) Stability(pilot, player);
            if (t > 9f && pilot.Once("afterDestroy"))
            {
                Expect(pilot, Find(PieceKind.Foundation, site) == null && Game.building.count == standing - 1, "sem a fundação, continuam em pé " + Game.building.count + " de " + (standing - 1) + " peças");
                pilot.DroneShot("sem_fundacao", At(-9f, 5f, -10f), At(0f, 4f, 0f), 50f, 400f);
                Build(pilot, player, "fundacao_pedra", At(0f, 0.3f, -4.5f) + Vector3.down * 0.2f, At(0f, -0.4f, 0f), 0f, site, "nova fundação encaixa embaixo das paredes que ficaram");
                Find(PieceKind.Doorway, At(0f, 0f, -half)).ServerDestroy(false);
            }
            if (t > 10.5f && pilot.Once("doorGone"))
            {
                Expect(pilot, Find(PieceKind.Door, At(0f, 0f, -half)) == null, "a porta cai junto com o batente");
                Expect(pilot, Find(PieceKind.Window, At(0f, storey, -half)) != null, "a janela de cima do batente destruído continua");
                StructurePiece roof = Find(PieceKind.Floor, At(0f, 3f * storey, 0f));
                Spawn(player, "caixa_madeira", At(0f, 3f * storey, 0f), 0f);
                Physics.SyncTransforms();
                roof.ServerDestroy(false);
            }
            if (t > 12f && pilot.Once("roofGone"))
            {
                Expect(pilot, Find(PieceKind.Placeable, At(0f, 3f * storey, 0f)) == null, "a caixa cai junto com o piso em que estava");
                Expect(pilot, Find(PieceKind.Wall, At(0f, 3f * storey, half)) != null, "a parede em cima do piso destruído continua");
                ClearAll();
            }
            if (t > 13f && pilot.Once("mixed")) MixedHouse(player);
            if (t > 14f && pilot.Once("mixedOverlap"))
            {
                MeasureOverlap(pilot, "casa mista de 2 andares");
                pilot.DroneShot("casa_mista", At(-8f, 7f, -9f), At(1.5f, 2.6f, 1.5f), 50f, 400f);
                pilot.DroneShot("canto_topo", At(-3.2f, 7.8f, -3f), At(-1.5f, 6.2f, -1.5f), 45f, 400f);
                pilot.DroneShot("canto_base", At(-3.4f, 1.2f, -3.6f), At(-1.4f, 0.2f, -1.5f), 45f, 400f);
                pilot.DroneShot("juncao_meio", At(1.5f, 4.4f, -4.2f), At(1.5f, 3.1f, -1.5f), 45f, 400f);
                pilot.DroneShot("porta_teclado", At(3.5f, 1.5f, -3.4f), At(3.4f, 1.25f, -1.5f), 40f, 400f);
                pilot.DroneShot("porta_cadeado", At(0.5f, 1.5f, -3.4f), At(0.4f, 1.25f, -1.5f), 40f, 400f);
                pilot.DroneShot("interior", At(3.9f, 1.7f, 3.9f), At(2f, 1.2f, 1.6f), 75f, 400f);
            }
            if (t > 15f && pilot.Once("doorView")) Stand(player, At(cell + 0.4f, 0.2f, -3.2f), At(cell + 0.4f, 1.2f, -1.5f));
            if (t > 15.6f && pilot.Once("keypadUi")) Game.ui.OpenDoorLock(Find(PieceKind.Door, At(cell, 0f, -half)).door);
            if (t > 16.2f && pilot.Once("keypadType"))
            {
                Game.ui.doorLock.Press(4);
                Game.ui.doorLock.Press(8);
            }
            if (t > 16.8f && pilot.Once("keypadShot")) pilot.Shot("ui_teclado_dono");
            if (t > 17f && pilot.Once("keypadDone"))
            {
                Game.ui.doorLock.Press(2);
                Game.ui.doorLock.Press(1);
                Game.ui.doorLock.Press(-2);
            }
            if (t > 17.8f && pilot.Once("keypadSaved"))
            {
                Door door = Find(PieceKind.Door, At(cell, 0f, -half)).door;
                Expect(pilot, door.lockHasCode.Value && !Game.ui.doorLock.isOpen, "código definido pela tela do teclado");
                Game.ui.OpenDoorLock(door);
            }
            if (t > 18.4f && pilot.Once("manageShot")) pilot.Shot("ui_teclado_gerenciar");
            if (t > 18.8f && pilot.Once("openings"))
            {
                Game.ui.CloseAll();
                Openings(pilot, player);
                SaveRoundTrip(pilot, player);
                ClearAll();
            }
            if (t > 19.6f && pilot.Once("secondTower"))
            {
                Tower(pilot, player);
                Find(PieceKind.Window, At(0f, 2f * storey, -half)).ServerDestroy(false);
                Find(PieceKind.Doorway, At(0f, storey, half)).ServerDestroy(false);
            }
            if (t > 20.5f && pilot.Once("realAim"))
            {
                Stand(player, At(0.7f, storey + 1.75f, 0.95f), At(0f, storey + 2f, -half));
                Supply(player);
                player.buildTool.Select(Game.building.catalog.IndexOf("parede_madeira"));
            }
            if (t > 20.7f && t < 23f && player.buildTool.isActive) LookAt(player, At(0.2f, 2f * storey + 0.8f, -half));
            if (t > 22f && pilot.Once("realShot"))
            {
                Expect(pilot, player.buildTool.lastValid && (player.buildTool.previewPosition - At(0f, 2f * storey, -half)).magnitude < 0.1f, "mira real do jogador no poço da escada: válido=" + player.buildTool.lastValid + " " + player.buildTool.lastReason);
                pilot.Shot("mira_parede_sobre_parede");
                player.buildTool.PlaceCurrent();
            }
            if (t > 23f && pilot.Once("realPlaced"))
            {
                Expect(pilot, Find(PieceKind.Wall, At(0f, 2f * storey, -half)) != null, "parede colocada pelo fluxo real (BuildTool)");
                pilot.Note("FALHAS=" + failures);
                pilot.Leave();
            }
        }

        public static void LookAt(PlayerAgent player, Vector3 target)
        {
            Transform view = player.cameraRig.worldCamera.transform;
            Vector3 direction = (target - view.position).normalized;
            Vector3 forward = view.forward;
            float turn = Mathf.DeltaAngle(Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg, Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg);
            float lift = (Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) - Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f))) * Mathf.Rad2Deg;
            player.motor.AddRecoil(lift * 0.5f, turn * 0.5f);
        }

        static void RunTools(AutoPilot pilot, PlayerAgent player, float t)
        {
            const float start = 6f;
            const float step = 2.6f;
            if (t > 1f && pilot.Once("kit")) Cheats(player);
            if (t > 2f && pilot.Once("equip")) pilot.EquipAll(player);
            if (t > 3f && pilot.Once("site")) ChooseSite(pilot, player, 0);
            if (t > 4.5f && pilot.Once("walls"))
            {
                for (int i = 0; i < 3; i++) targets.Add(Spawn(player, "parede_" + tierKeys[i], At(i * 8f, 0.1f, 0f), 0f));
                Physics.SyncTransforms();
            }
            if (t < start) return;
            int index = Mathf.FloorToInt((t - start) / step);
            float local = t - start - index * step;
            int tool = index / 3;
            int tier = index % 3;
            if (tool >= tools.Length)
            {
                FinishTools(pilot, player);
                return;
            }
            StructurePiece wall = targets[tier];
            if (pilot.Once("tool" + index))
            {
                if (tier == 0) SwapTool(player, tools[tool]);
                Vector3 feet = wall.transform.position - wall.transform.forward * 1.3f;
                feet.y = Game.terrain.GetHeight(feet.x, feet.z) + 0.05f;
                Stand(player, feet, wall.transform.position);
                healthBefore = wall.health.Value;
            }
            if (local < 0.9f) LookAt(player, wall.transform.position + Vector3.up * 1.5f);
            if (local > 0.35f && tools[tool].Length > 0 && tier == 0 && pilot.Once("slot" + index)) GameInput.SimulatePress(GameButton.Hotbar2);
            if (local > 1.1f && local < 1.3f) GameInput.simulatedFire = true;
            if (local > 1.36f && pilot.Once("toolShot" + index) && (tool == 0 || tool == 5)) pilot.Shot("golpe_" + (tools[tool].Length > 0 ? tools[tool] : "punho") + "_" + tierKeys[tier]);
            if (local < step - 0.1f || !pilot.Once("toolNote" + index)) return;
            float dealt = healthBefore - wall.health.Value;
            float expected = tools[tool] == "machado" && tier == 0 ? 2f : tools[tool] == "picareta" && tier == 1 ? 1f : 0f;
            string held = player.weapon.heldItem != null ? player.weapon.heldItem.id : "mãos vazias";
            Expect(pilot, Mathf.Abs(dealt - expected) < 0.001f, $"{held} em {tierKeys[tier]}: tirou {dealt:0.##} (esperado {expected:0})");
        }

        static void SwapTool(PlayerAgent player, string id)
        {
            player.inventory.RequestSelectRpc(0);
            foreach (string old in tools)
            {
                ItemDefinition item = old.Length > 0 ? Game.items.Find(old) : null;
                if (item != null) player.inventory.ServerConsume(Game.items.IndexOf(item), 1);
            }
            if (id.Length > 0) DebugCheats.Give(player, id, 1);
        }

        static void FinishTools(AutoPilot pilot, PlayerAgent player)
        {
            if (!pilot.Once("matrix")) return;
            float Hurt(int tier, DamageInfo info)
            {
                float before = targets[tier].health.Value;
                targets[tier].ApplyDamage(info);
                return before - targets[tier].health.Value;
            }
            Vector3 point = targets[0].center;
            var bullet = new DamageInfo(1.6f, point, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
            pilot.Note($"tiro de 32 (5% em estruturas): madeira {Hurt(0, bullet):0.00}, pedra {Hurt(1, bullet):0.00}, metal {Hurt(2, bullet):0.00}");
            Enemy slime = Game.enemies.ServerSpawn("gosma", At(0f, 1f, -20f), 1f);
            var bite = new DamageInfo(9f, point, Vector3.forward, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, slime.NetworkObjectId, 0);
            pilot.Note($"mordida de 9 de inimigo comum: madeira {Hurt(0, bite):0.00}, pedra {Hurt(1, bite):0.00}, metal {Hurt(2, bite):0.00}");
            var slam = new DamageInfo(50f, point, Vector3.forward, DamageSource.Boss).WithAttacker(AttackerKind.Enemy, slime.NetworkObjectId, 0);
            pilot.Note($"golpe de chefe de 50: madeira {Hurt(0, slam):0.0}, pedra {Hurt(1, slam):0.0}, metal {Hurt(2, slam):0.0}");
            var blast = new DamageInfo(120f, point, Vector3.forward, DamageSource.Explosion).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
            pilot.Note($"granada de 120: madeira {Hurt(0, blast):0.0}, pedra {Hurt(1, blast):0.0}, metal {Hurt(2, blast):0.0}");
            pilot.Note($"vida das paredes: madeira {targets[0].maxHealth}, pedra {targets[1].maxHealth}, metal {targets[2].maxHealth}");
            ResourceNode ore = null;
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node != null && node.kind == ResourceKind.Metal && !node.isDepleted) ore = node;
            }
            if (ore != null)
            {
                player.motor.Teleport(ore.transform.position + Vector3.right * 1.5f + Vector3.up, 0f);
                bool byHand = Game.resources.ServerHit(ore.nodeId, null, player);
                bool byAxe = Game.resources.ServerHit(ore.nodeId, Game.items.Find("machado").weapon, player);
                bool byPick = Game.resources.ServerHit(ore.nodeId, Game.items.Find("picareta").weapon, player);
                Expect(pilot, !byHand && !byAxe && byPick, $"minério de metal: mão={byHand} machado={byAxe} picareta={byPick}");
            }
            pilot.Note("FALHAS=" + failures);
            pilot.Leave();
        }

        static void Hut(PlayerAgent player, string key)
        {
            Spawn(player, "fundacao_" + key, site, 0f);
            Spawn(player, "parede_" + key, At(0f, 0f, half), 0f);
            Spawn(player, "parede_" + key, At(half, 0f, 0f), 90f);
            Spawn(player, "parede_" + key, At(-half, 0f, 0f), 90f);
            Spawn(player, "parede_" + key, At(0f, 0f, -half), 0f);
            hut = Spawn(player, "piso_" + key, At(0f, storey, 0f), 0f);
            Stand(player, At(0f, 0.1f, 0f), At(0f, 0f, 1f));
        }

        static void Furnish(PlayerAgent player)
        {
            const float innerFace = half - BuildingSystem.wallThickness * 0.5f;
            crate = Spawn(player, "caixa_madeira", At(0f, 0f, innerFace - Game.building.TemplateOf(Piece("caixa_madeira")).boundsSize.z * 0.5f), 0f);
            bed = Spawn(player, "cama", At(0f, 0f, Game.building.TemplateOf(Piece("cama")).boundsSize.x * 0.5f - innerFace), 90f);
            Stand(player, At(0f, 0.1f, 0.12f), At(0f, 0f, 1f));
        }

        static bool Untouched(StructurePiece piece) => piece != null && piece.isAlive && Mathf.Approximately(piece.health.Value, piece.maxHealth);

        static float TotalHealth()
        {
            float total = 0f;
            foreach (StructurePiece piece in Game.building.structures) total += piece.health.Value;
            return total;
        }

        static void Raiders(string[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
            {
                Vector3 spot = At(0f, 0f, 0f) + Quaternion.Euler(0f, i * 360f / ids.Length, 0f) * Vector3.forward * 6f;
                spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 0.3f;
                Enemy enemy = Game.enemies.ServerSpawn(ids[i], spot, 5f);
                if (enemy == null) continue;
                enemy.ServerMakeRoamer(Game.localPlayer);
                raiders.Add(enemy);
            }
        }

        static void KillRaiders()
        {
            foreach (Enemy enemy in raiders)
            {
                if (enemy != null && enemy.isAlive) enemy.ServerKill();
            }
            raiders.Clear();
        }

        static void RunRaid(AutoPilot pilot, PlayerAgent player, float t)
        {
            string[] squad = { "gosma", "gosma", "pulga", "brutamonte" };
            if (t > 1f && pilot.Once("kit")) Cheats(player);
            if (t > 3f && pilot.Once("site"))
            {
                ChooseSite(pilot, player, 0);
                site.y += 0.45f;
            }
            if (t > 5f && pilot.Once("stoneHut"))
            {
                Hut(player, "pedra");
                Furnish(player);
                Raiders(squad);
            }
            if (t > 6f && pilot.Once("stoneBefore")) stoneBefore = TotalHealth();
            if (t > 6f && t < 60f && t >= hutTime)
            {
                hutTime = t + 0.5f;
                foreach (Enemy enemy in raiders)
                {
                    if (enemy == null || !enemy.isAlive) continue;
                    if (enemy.target != null) chaseSamples++;
                    else bashSamples++;
                }
            }
            if (t > 20f && pilot.Once("stoneShot")) pilot.DroneShot("cerco_pedra", At(-8f, 6f, -8f), At(0f, 1f, 0f), 55f, 300f);
            if (t > 60f && pilot.Once("stoneResult"))
            {
                Expect(pilot, Mathf.Approximately(TotalHealth(), stoneBefore), $"cabana de pedra cercada por 54 s: vida {stoneBefore:0} -> {TotalHealth():0}");
                Expect(pilot, Untouched(crate) && Untouched(bed), $"caixa e cama de madeira encostadas por dentro da parede de pedra ficam intactas: caixa {(crate != null ? crate.health.Value : 0f):0}, cama {(bed != null ? bed.health.Value : 0f):0}");
                Expect(pilot, bashSamples > 0, $"inimigos desistem da parede de pedra: {bashSamples} amostras afastados, {chaseSamples} perseguindo");
                KillRaiders();
                ClearAll();
            }
            if (t > 62f && pilot.Once("woodHut"))
            {
                Hut(player, "madeira");
                Raiders(squad);
            }
            if (t > 63f && pilot.Once("woodBefore")) woodBefore = TotalHealth();
            if (t > 85f && pilot.Once("woodShot")) pilot.DroneShot("cerco_madeira", At(-8f, 6f, -8f), At(0f, 1f, 0f), 55f, 300f);
            if (t > 103f && pilot.Once("woodResult"))
            {
                Expect(pilot, woodBefore - TotalHealth() > 1f, $"cabana de madeira cercada por 40 s: vida {woodBefore:0} -> {TotalHealth():0}, peças em pé {Game.building.count}");
                pilot.Note("FALHAS=" + failures);
                pilot.Leave();
            }
        }
    }
}
