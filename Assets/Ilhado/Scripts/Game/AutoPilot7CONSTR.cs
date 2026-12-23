using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = System.Random;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot7CONSTR
    {
        const float cell = BuildingSystem.cellSize;
        const float half = BuildingSystem.halfCell;
        const float storey = BuildingSystem.storeyHeight;
        const float rise = BuildingSystem.halfRise;

        static readonly string[] shapeKeys = { "meia_parede_", "parede_diagonal_", "fundacao_diagonal_", "piso_diagonal_", "rampa_" };

        static AutoPilot pilot;
        static PlayerAgent player;
        static Vector3 site;
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            pilot = null;
            player = null;
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("constr7", (owner, agent, t) => Begin(owner, agent, t, Rules));
            AutoPilot.RegisterMode("constr7Look", (owner, agent, t) => Begin(owner, agent, t, Look));
            AutoPilot.RegisterMode("constr7Bate", (owner, agent, t) => Begin(owner, agent, t, BashBoth));
            AutoPilot.RegisterMode("constr7Rev", (owner, agent, t) => Begin(owner, agent, t, Review));
            AutoPilot.RegisterMode("constr7Mp", (owner, agent, t) => { if (Game.isServer) Begin(owner, agent, t, Together); });
            AutoPilot.ShareMode("constr7Mp");
        }

        static void Begin(AutoPilot owner, PlayerAgent agent, float t, Func<IEnumerator> routine)
        {
            if (t < 1.5f || Game.world == null || !owner.Once("constr7")) return;
            pilot = owner;
            player = agent;
            player.vitals.godMode = true;
            pilot.StartCoroutine(Guard(routine()));
        }

        static IEnumerator Guard(IEnumerator routine)
        {
            yield return routine;
            pilot.Note($"TOTAL CONSTR: {passed} OK, {failed} FALHA");
            pilot.Leave();
        }

        static void Check(string label, bool ok, string detail = null)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + label + (string.IsNullOrEmpty(detail) ? string.Empty : ": " + detail));
        }

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static BuildPiece Piece(string id) => Game.building.catalog.Find(id);

        static Vector3 At(float x, float y, float z) => site + new Vector3(x, y, z);

        static StructurePiece Spawn(string id, Vector3 position, float yaw, int level = 0)
        {
            BuildPiece piece = Piece(id);
            if (piece == null)
            {
                Check("peça no catálogo: " + id, false);
                return null;
            }
            var state = new StructureSave { pieceId = id, position = position, rotation = Quaternion.Euler(0f, yaw, 0f), ownerName = player.displayName, level = level };
            StructurePiece made = Game.building.ServerSpawn(piece, state, true);
            Physics.SyncTransforms();
            return made;
        }

        static void ClearAll()
        {
            foreach (StructurePiece piece in Game.building.structures.ToList())
            {
                if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            }
            Physics.SyncTransforms();
        }

        static void Supply(string id, int amount)
        {
            ushort item = Game.items.IndexOf(id);
            int have = player.inventory.ServerCount(item);
            if (have > 0) player.inventory.ServerConsume(item, have);
            if (amount > 0) player.inventory.ServerAdd(new ItemStack(item, amount));
        }

        static bool Snap(string id, Vector3 eye, Vector3 target, float yaw, out Vector3 position, out Quaternion rotation) => Game.building.TrySnap(Piece(id), new Ray(eye, target - eye), yaw, eye + Vector3.down * 40f, out position, out rotation);

        static StructurePiece Build(string label, string id, Vector3 eye, Vector3 target, float yaw, Vector3 expected, float expectedYaw = -1f, float modulo = 360f)
        {
            if (!Snap(id, eye, target, yaw, out Vector3 position, out Quaternion rotation))
            {
                Check(label, false, "sem encaixe");
                return null;
            }
            bool placed = Vector3.Distance(position, expected) < 0.05f;
            float turn = Mathf.Repeat(Mathf.DeltaAngle(rotation.eulerAngles.y, expectedYaw), modulo);
            bool faced = expectedYaw < 0f || turn < 1f || turn > modulo - 1f;
            Supply("madeira", 80);
            bool built = Game.building.ServerBuild(Piece(id), position, rotation, player, out string reason);
            Vector3 offset = position - site;
            Check(label, placed && faced && built, $"em {offset.ToString("0.00")} giro {rotation.eulerAngles.y:0} {reason}");
            Physics.SyncTransforms();
            return built ? Find(Piece(id).kind, position, rotation) : null;
        }

        static void Refuse(string label, string id, Vector3 position, float yaw)
        {
            Supply("madeira", 80);
            bool valid = Game.building.Validate(Piece(id), position, Quaternion.Euler(0f, yaw, 0f), player, out string reason);
            Check(label, !valid, valid ? "aceitou" : reason);
        }

        static StructurePiece Find(PieceKind kind, Vector3 position, Quaternion? rotation = null) => Game.building.structures.FirstOrDefault(piece => piece != null && piece.isAlive && piece.kind == kind && Vector3.Distance(piece.transform.position, position) < 0.1f && (!rotation.HasValue || Quaternion.Angle(piece.transform.rotation, rotation.Value) < 2f));

        static Vector3 OpenSite()
        {
            Vector3 best = AutoPilot4G.TestSite();
            float bestScore = float.MaxValue;
            var random = new Random(11);
            IReadOnlyList<ResourceNode> nodes = Game.terrain.resourceNodes;
            for (int i = 0; i < 500; i++)
            {
                var spot = new Vector3((float)random.NextDouble() * 900f - 450f, 0f, (float)random.NextDouble() * 900f - 450f);
                float low = float.MaxValue;
                float high = float.MinValue;
                for (int k = 0; k < 24; k++)
                {
                    float angle = k * Mathf.PI / 12f;
                    float reach = k % 2 == 0 ? 7f : 14f;
                    float height = Game.terrain.GetHeight(spot.x + 4f + Mathf.Cos(angle) * reach, spot.z + Mathf.Sin(angle) * reach);
                    low = Mathf.Min(low, height);
                    high = Mathf.Max(high, height);
                }
                spot.y = high;
                if (low < Game.terrain.seaLevel + 1f || high - low > 3f || Physics.CheckSphere(spot + new Vector3(4f, 4f, 0f), 13f, Layers.worldMask | Layers.defaultMask) && nodes.Count == 0) continue;
                if (Game.pois != null && Game.pois.pois.Any(poi => Vector2.Distance(new Vector2(poi.position.x, poi.position.z), new Vector2(spot.x, spot.z)) < poi.radius + 30f)) continue;
                int trees = 0;
                for (int n = 0; n < nodes.Count; n++)
                {
                    if (nodes[n] != null && (nodes[n].transform.position - spot - new Vector3(4f, 0f, 0f)).sqrMagnitude < 484f) trees++;
                }
                float score = (high - low) * 3f + trees;
                if (score >= bestScore) continue;
                bestScore = score;
                best = spot;
            }
            pilot.Note($"terreno: {best.ToString("0")} nota {bestScore:0.0}");
            return best + Vector3.up * 0.35f;
        }

        static IEnumerator Prepare()
        {
            site = OpenSite();
            AutoPilot5ST.FreezeEnemies();
            player.ServerTeleport(At(0f, 0.6f, -5.4f), 0f);
            foreach (string id in new[] { "camiseta", "calca_cargo", "mochila_militar" }) player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            yield return Wait(0.8f);
            pilot.EquipAll(player);
            yield return Wait(0.8f);
        }

        static IEnumerator Rules()
        {
            yield return Prepare();
            int missing = 0;
            foreach (string tier in new[] { "madeira", "pedra", "metal" })
            {
                foreach (string key in shapeKeys)
                {
                    BuildPiece piece = Piece(key + tier);
                    if (piece == null || piece.prefab == null || piece.ghostPrefab == null || piece.icon == null || piece.cost.Length == 0) missing++;
                }
            }
            Check("15 peças novas com modelo, prévia, ícone e custo", missing == 0, missing + " faltando");
            if (missing > 0) yield break;
            Foundations();
            yield return Wait(0.3f);
            Walls();
            yield return Wait(0.3f);
            Roofs();
            yield return Wait(0.3f);
            yield return Ramps();
            yield return Parapets();
            yield return Sealed();
            yield return Raid();
            yield return Fuzz();
            yield return Saving();
            yield return Paths();
            Overlaps();
        }

        static void Foundations()
        {
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Vector3 eye = At(0f, 2.2f, -4f);
            StructurePiece first = Build("fundação diagonal na metade mirada", "fundacao_diagonal_madeira", eye, At(2.2f, -0.3f, -0.8f), 0f, At(cell, 0f, 0f), 0f);
            Build("a outra metade fecha o quadrado", "fundacao_diagonal_madeira", eye, At(3.7f, -0.3f, 0.7f), 0f, At(cell, 0f, 0f), 180f);
            Refuse("fundação inteira não entra em cima das metades", "fundacao_madeira", At(cell, 0f, 0f), 0f);
            Build("fundação inteira ao lado da metade", "fundacao_madeira", eye, At(3f, -0.3f, -2.4f), 0f, At(cell, 0f, -cell), 0f, 90f);
            StructurePiece west = Build("metade do lado oeste", "fundacao_diagonal_madeira", eye, At(-2.2f, -0.3f, -0.8f), 0f, At(-cell, 0f, 0f), 270f);
            if (Snap("fundacao_diagonal_madeira", eye, At(-0.7f, -0.3f, 2.4f), 0f, out Vector3 spot, out Quaternion before) && Snap("fundacao_diagonal_madeira", eye, At(-0.7f, -0.3f, 2.4f), 90f, out Vector3 same, out Quaternion after)) Check("R troca a metade sem sair do lugar", Vector3.Distance(spot, same) < 0.01f && Quaternion.Angle(before, after) > 80f, $"{before.eulerAngles.y:0} -> {after.eulerAngles.y:0}");
            else Check("R troca a metade sem sair do lugar", false, "sem encaixe");
            Vector3 free = site;
            if (west != null) Check("a metade deixa livre o lado de fora", !Snap("fundacao_diagonal_madeira", eye, At(-3.9f, -0.3f, -1.1f), 0f, out free, out _) || Vector3.Distance(free, At(-cell, 0f, 0f)) < 0.05f || free.x - site.x < -4f || free.z - site.z < -2f, (free - site).ToString("0.0"));
            Check("fundação diagonal apoiada no chão", first != null && first.stilts.Length == 3 && first.stilts.All(stilt => stilt != null));
        }

        static void Walls()
        {
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Spawn("fundacao_diagonal_madeira", At(cell, 0f, 0f), 0f);
            Vector3 eye = At(0f, 1.6f, -0.6f);
            Build("parede no cateto de trás", "parede_madeira", eye, At(cell, 0.05f, -half + 0.1f), 0f, At(cell, 0f, -half), 0f, 180f);
            Build("parede diagonal no lado comprido", "parede_diagonal_madeira", eye, At(cell - 0.2f, 0.02f, -0.1f), 0f, At(cell, 0f, 0f), 45f, 180f);
            Refuse("parede comum não entra no lado comprido", "parede_madeira", At(cell, 0f, 0f), 45f);
            Refuse("parede comum não entra na borda que não existe", "parede_madeira", At(cell, 0f, half), 0f);
            Refuse("parede diagonal virada para o lado errado", "parede_diagonal_madeira", At(cell, 0f, 0f), 135f);
            Build("parede diagonal em cima de parede diagonal", "parede_diagonal_madeira", eye, At(cell, 2.9f, 0f), 0f, At(cell, storey, 0f), 45f, 180f);
            bool one = Snap("parede_diagonal_madeira", At(-1f, 1.6f, -1.2f), At(0.1f, 0f, 0.1f), 0f, out Vector3 middle, out Quaternion a);
            bool two = Snap("parede_diagonal_madeira", At(-1f, 1.6f, -1.2f), At(0.1f, 0f, 0.1f), 90f, out _, out Quaternion b);
            Check("piso inteiro aceita as duas diagonais, R troca", one && two && Vector3.Distance(middle, site) < 0.05f && Mathf.Abs(Mathf.DeltaAngle(a.eulerAngles.y, b.eulerAngles.y)) is > 80f and < 100f, $"{a.eulerAngles.y:0} e {b.eulerAngles.y:0}");
            Build("meia parede na borda", "meia_parede_madeira", eye, At(0f, 0.05f, half - 0.1f), 0f, At(0f, 0f, half), 0f, 180f);
            StructurePiece lower = Find(PieceKind.HalfWall, At(0f, 0f, half));
            Check("sozinha fica baixa", lower != null && lower.standsLow);
            Refuse("parede inteira não entra na meia parede", "parede_madeira", At(0f, 0f, half), 0f);
            Build("segunda meia parede em cima", "meia_parede_madeira", eye, At(0f, 0.9f, half), 0f, At(0f, rise, half), 0f, 180f);
            StructurePiece upper = Find(PieceKind.HalfWall, At(0f, rise, half));
            Check("empilhadas fecham a altura toda", lower != null && upper != null && !lower.standsLow && !upper.standsLow);
            Build("parede inteira em cima das duas", "parede_madeira", eye, At(0f, 2.6f, half), 0f, At(0f, storey, half), 0f, 180f);
            if (upper != null) upper.ServerDestroy(false);
            Check("sem a de cima, volta a ficar baixa", lower != null && lower.standsLow);
        }

        static void Roofs()
        {
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Spawn("fundacao_diagonal_madeira", At(cell, 0f, 0f), 0f);
            Spawn("meia_parede_madeira", At(0f, 0f, half), 0f);
            Spawn("meia_parede_madeira", At(0f, rise, half), 0f);
            Spawn("parede_diagonal_madeira", At(cell, 0f, 0f), 45f);
            Vector3 eye = At(0f, 1.6f, -0.9f);
            Build("piso apoiado em duas meias paredes", "piso_madeira", eye, At(0f, storey, 0.9f), 0f, At(0f, storey, 0f), 0f, 90f);
            Build("piso diagonal em cima da parede diagonal", "piso_diagonal_madeira", eye, At(cell - 0.8f, storey, -0.5f), 0f, At(cell, storey, 0f), 0f);
            Build("a outra metade do teto", "piso_diagonal_madeira", At(5.5f, 1.6f, 2.5f), At(cell + 0.6f, storey, 0.6f), 0f, At(cell, storey, 0f), 180f);
            Refuse("piso inteiro não entra nas metades", "piso_madeira", At(cell, storey, 0f), 0f);
            Refuse("piso diagonal solto no ar", "piso_diagonal_madeira", At(-cell * 2f, storey, 0f), 0f);
            Refuse("escada não cabe em meia célula", "escada_madeira", At(cell, 0f, 0f), 0f);
        }

        static IEnumerator Ramps()
        {
            ClearAll();
            for (int z = 0; z < 3; z++) Spawn("fundacao_madeira", At(0f, 0f, z * cell), 0f);
            yield return null;
            Vector3 eye = At(0f, 1.6f, -1.2f);
            Check("R gira a rampa", Snap("rampa_madeira", eye, At(0f, 0f, cell), 90f, out _, out Quaternion turned) && Mathf.Abs(Mathf.DeltaAngle(turned.eulerAngles.y, 0f)) > 80f);
            Build("rampa sobe para onde eu olho", "rampa_madeira", eye, At(0f, 0f, 0.3f), 0f, site, 0f);
            Build("mirar na rampa continua a subida", "rampa_madeira", eye, At(0f, 1.2f, 0.75f), 0f, At(0f, rise, cell), 0f);
            Spawn("parede_madeira", At(-half, 0f, cell * 2f), 90f);
            Spawn("piso_madeira", At(0f, storey, cell * 2f), 0f);
            Refuse("piso não entra dentro da rampa", "piso_madeira", At(0f, storey, cell), 0f);
            Refuse("escada não entra na rampa", "escada_madeira", site, 0f);
            yield return Climb("duas rampas levam ao andar de cima", At(0f, 0.1f, -1.3f), Vector3.forward, At(0f, storey, cell * 2f));
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            yield return null;
            Build("rampa desce da fundação para o chão", "rampa_madeira", At(3.6f, 1.6f, -3f), At(2.6f, -0.4f, 0f), 0f, At(cell, -rise, 0f), 270f);
            yield return Climb("subir do chão pela rampa", new Vector3(site.x + cell + 1.3f, 0f, site.z), Vector3.left, At(0.4f, 0f, 0f));
            ClearAll();
            yield return null;
            Spawn("fundacao_madeira", site, 0f);
            Spawn("fundacao_madeira", At(cell, 0f, 0f), 0f);
            Spawn("parede_madeira", At(-half, 0f, 0f), 90f);
            Spawn("parede_madeira", At(cell + half, 0f, 0f), 90f);
            Build("telhado: rampa do lado oeste", "rampa_madeira", At(-3.5f, 1.6f, -3f), At(-0.6f, storey + 0.6f, 0f), 0f, At(0f, storey, 0f), 90f);
            Build("telhado: rampa do lado leste", "rampa_madeira", At(6.5f, 1.6f, -3f), At(cell + 0.6f, storey + 0.6f, 0f), 0f, At(cell, storey, 0f), 270f);
        }

        static IEnumerator Climb(string label, Vector3 from, Vector3 direction, Vector3 goal)
        {
            var body = new GameObject("Teste");
            from.y = Mathf.Max(from.y, Game.terrain.GetHeight(from.x, from.z)) + 0.1f;
            body.transform.position = from;
            var walker = body.AddComponent<CharacterController>();
            walker.height = 1.8f;
            walker.radius = 0.35f;
            walker.center = new Vector3(0f, 0.9f, 0f);
            walker.slopeLimit = 45f;
            walker.stepOffset = 0.45f;
            for (int i = 0; i < 260 && Vector3.Dot(goal - body.transform.position, direction) > 0.05f; i++)
            {
                walker.Move(direction * 0.06f + Vector3.down * 0.05f);
                if (i % 40 == 0) yield return null;
            }
            Vector3 end = body.transform.position;
            Object.Destroy(body);
            Check(label, Vector3.Dot(goal - end, direction) < 0.1f && Mathf.Abs(end.y - goal.y) < 0.2f, $"chegou a {(end - site).ToString("0.0")}, alvo {(goal - site).ToString("0.0")}");
        }

        static IEnumerator Parapets()
        {
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            StructurePiece wall = Spawn("meia_parede_madeira", At(0f, 0f, half), 0f);
            yield return null;
            Vector3 eye = At(0f, 1.6f, 0f);
            Physics.SyncTransforms();
            Check("dá para atirar por cima", !Physics.Raycast(eye, (At(0f, 0.2f, 8f) - eye).normalized, 2.2f, Layers.structureMask));
            Check("agachado fica coberto", Physics.Raycast(At(0f, 1.05f, 0f), Vector3.forward, 3f, Layers.structureMask));
            StructurePiece torch = null;
            BuildPiece lamp = Game.building.catalog.pieces.FirstOrDefault(piece => piece.mount == MountKind.Wall && piece.group == BuildGroup.None && piece.prefab != null);
            Spawn("meia_parede_madeira", At(0f, rise, half), 0f);
            yield return null;
            if (lamp != null) torch = Spawn(lamp.id, At(0f, 1.38f, half - 0.16f), 180f);
            Check("algo preso na parte de cima da meia parede", torch != null && Game.building.HasSupport(torch), lamp != null ? lamp.id : "sem lâmpada");
            Find(PieceKind.HalfWall, At(0f, rise, half)).ServerDestroy(false);
            yield return Wait(0.8f);
            Check("cai quando a parede volta a ficar baixa", wall.standsLow && (torch == null || torch.isDestroyed));
        }

        static void Hut(string tier, int level = 0)
        {
            Spawn("fundacao_diagonal_" + tier, site, 0f, level);
            Spawn("parede_" + tier, At(0f, 0f, -half), 180f, level);
            Spawn("parede_" + tier, At(-half, 0f, 0f), 270f, level);
            Spawn("parede_diagonal_" + tier, site, 45f, level);
            Spawn("piso_diagonal_" + tier, At(0f, storey, 0f), 0f, level);
        }

        static IEnumerator Sealed()
        {
            ClearAll();
            Hut("madeira");
            yield return null;
            int leaks = Leaks(At(-0.6f, 1.4f, -0.6f), 6000, out string where);
            Check("cabana triangular sem fresta", leaks == 0, leaks + " raios escaparam " + where);
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Spawn("fundacao_madeira", At(cell, 0f, 0f), 0f);
            for (int side = -1; side <= 1; side += 2)
            {
                Spawn("parede_madeira", At(0f, 0f, side * half), 0f);
                Spawn("parede_madeira", At(cell, 0f, side * half), 0f);
            }
            Spawn("meia_parede_madeira", At(-half, 0f, 0f), 90f);
            Spawn("meia_parede_madeira", At(-half, rise, 0f), 90f);
            Spawn("parede_madeira", At(cell + half, 0f, 0f), 90f);
            Spawn("rampa_madeira", At(0f, storey, 0f), 90f);
            Spawn("rampa_madeira", At(cell, storey, 0f), 270f);
            yield return null;
            leaks = Leaks(At(half, 1.5f, 0f), 6000, out where);
            Check("casa com telhado de rampas sem fresta", leaks == 0, leaks + " raios escaparam " + where);
        }

        static int Leaks(Vector3 from, int count, out string where)
        {
            Physics.SyncTransforms();
            where = string.Empty;
            int leaks = 0;
            float golden = Mathf.PI * (3f - Mathf.Sqrt(5f));
            for (int i = 0; i < count; i++)
            {
                float y = 1f - 2f * (i + 0.5f) / count;
                float ring = Mathf.Sqrt(1f - y * y);
                var direction = new Vector3(Mathf.Cos(golden * i) * ring, y, Mathf.Sin(golden * i) * ring);
                if (Physics.Raycast(from, direction, 12f, Layers.structureMask, QueryTriggerInteraction.Ignore)) continue;
                if (leaks++ < 3) where += direction.ToString("0.00");
            }
            return leaks;
        }

        static IEnumerator Raid()
        {
            ClearAll();
            Hut("pedra");
            StructurePiece box = Spawn("caixa_madeira", At(-0.75f, 0f, -0.75f), 0f);
            StructurePiece diagonal = Find(PieceKind.DiagonalWall, site);
            StructurePiece floor = Find(PieceKind.DiagonalFoundation, site);
            yield return Wait(0.3f);
            float boxBefore = box.health.Value;
            float wallBefore = diagonal.health.Value;
            var blast = new DamageInfo(0f, site, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.World, DamageInfo.noClient, 0);
            DamageSystem.Explode(At(0.3f, 1.2f, 0.3f), 3.5f, 130f, 650f, blast);
            yield return Wait(0.6f);
            Check("explosão do lado de fora fere a parede diagonal e não o que está atrás", diagonal.health.Value < wallBefore && Mathf.Approximately(box.health.Value, boxBefore), $"parede {wallBefore:0} -> {diagonal.health.Value:0}, caixa {boxBefore:0} -> {box.health.Value:0}");
            float floorBefore = floor.health.Value;
            DamageSystem.Explode(At(-0.5f, 0.04f, -0.5f), 3.5f, 130f, 650f, blast);
            yield return Wait(0.6f);
            Check("explosão em cima da fundação diagonal", floor.health.Value < floorBefore, $"{floorBefore:0} -> {floor.health.Value:0}");
            diagonal.ServerDestroy(false);
            yield return Wait(0.6f);
            Check("sem a parede diagonal o teto continua nas outras", Find(PieceKind.DiagonalFloor, At(0f, storey, 0f)) != null);
        }

        static IEnumerator Fuzz()
        {
            ClearAll();
            float range = Game.building.buildRange;
            Game.building.buildRange = 40f;
            var random = new Random(7);
            Spawn("fundacao_madeira", site, 0f);
            int built = 0;
            int refused = 0;
            var reasons = new Dictionary<string, int>();
            string sample = string.Empty;
            string[] all = { "fundacao_madeira", "parede_madeira", "piso_madeira", "escada_madeira", "meia_parede_madeira", "parede_diagonal_madeira", "fundacao_diagonal_madeira", "piso_diagonal_madeira", "rampa_madeira", "batente_madeira" };
            for (int i = 0; i < 1600 && Game.building.count < 120; i++)
            {
                string id = all[random.Next(all.Length)];
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                Vector3 eye = At(Mathf.Cos(angle) * 5f, 1.6f + random.Next(3) * rise, Mathf.Sin(angle) * 5f);
                Vector3 target = At((float)random.NextDouble() * 9f - 4.5f, (float)random.NextDouble() * 6.6f - 0.4f, (float)random.NextDouble() * 9f - 4.5f);
                if (Vector3.Distance(eye, target) < 0.5f || !Snap(id, eye, target, random.Next(4) * 90f, out Vector3 position, out Quaternion rotation)) continue;
                if (Mathf.Abs(position.x - site.x) > 5f || Mathf.Abs(position.z - site.z) > 5f) continue;
                Supply("madeira", 80);
                if (Game.building.ServerBuild(Piece(id), position, rotation, player, out string reason)) built++;
                else
                {
                    refused++;
                    reasons.TryGetValue(reason, out int times);
                    reasons[reason] = times + 1;
                    if (reason.StartsWith("Sem suporte") && !reason.Contains("paredes embaixo") || reason.StartsWith("Espaço") || reason.StartsWith("Tem uma") || reason.StartsWith("Tem um piso")) sample += $"[{id} {(position - site).ToString("0.0")} {rotation.eulerAngles.y:0}: {reason}] ";
                }
                Physics.SyncTransforms();
                if (i % 60 == 0) yield return null;
            }
            Game.building.buildRange = range;
            Check("encaixe ao acaso só oferece lugar que aceita", sample.Length == 0, $"{built} construídas, recusas: {string.Join(", ", reasons.Select(entry => entry.Value + "x " + entry.Key))} {sample.Substring(0, Mathf.Min(700, sample.Length))}");
            int clashes = 0;
            string first = string.Empty;
            List<StructurePiece> pieces = Game.building.structures.Where(piece => piece != null && piece.isAlive).ToList();
            for (int i = 0; i < pieces.Count; i++)
            {
                for (int j = i + 1; j < pieces.Count; j++)
                {
                    if (!Clash(pieces[i], pieces[j])) continue;
                    if (clashes++ < 4) first += $"[{pieces[i].pieceId} {(pieces[i].transform.position - site).ToString("0.0")} {pieces[i].transform.eulerAngles.y:0} x {pieces[j].pieceId} {(pieces[j].transform.position - site).ToString("0.0")} {pieces[j].transform.eulerAngles.y:0}] ";
                }
            }
            Check("nenhuma peça dentro da outra", clashes == 0, $"{pieces.Count} peças, {clashes} conflitos {first}");
            pilot.Note("peças: " + string.Join(", ", pieces.GroupBy(piece => piece.kind).Select(group => group.Count() + " " + group.Key)));
        }

        static bool Clash(StructurePiece a, StructurePiece b)
        {
            if (BuildText.IsWallLike(a.kind) && BuildText.IsWallLike(b.kind)) return false;
            if (a.kind == PieceKind.DiagonalWall && BuildText.IsSurface(b.kind) || b.kind == PieceKind.DiagonalWall && BuildText.IsSurface(a.kind)) return false;
            foreach (Collider first in a.colliders)
            {
                foreach (Collider second in b.colliders)
                {
                    if (first == null || second == null || !first.enabled || !second.enabled || !first.gameObject.activeInHierarchy || !second.gameObject.activeInHierarchy) continue;
                    if (first.transform != a.transform && a.stilts.Contains(first.transform) || second.transform != b.transform && b.stilts.Contains(second.transform)) continue;
                    if (Physics.ComputePenetration(first, first.transform.position, first.transform.rotation, second, second.transform.position, second.transform.rotation, out _, out float depth) && depth > 0.31f) return true;
                }
            }
            return false;
        }

        static IEnumerator Saving()
        {
            List<StructureSave> saves = Game.building.CaptureStructures();
            var before = saves.Select(save => save.pieceId + save.position.ToString("0.00") + Mathf.RoundToInt(save.rotation.eulerAngles.y) % 360).OrderBy(text => text).ToList();
            var low = Game.building.structures.Where(piece => piece.kind == PieceKind.HalfWall && piece.standsLow).Select(piece => piece.transform.position.ToString("0.00")).OrderBy(text => text).ToList();
            ClearAll();
            yield return Wait(0.3f);
            Game.building.RestoreStructures(JsonUtility.FromJson<Bundle>(JsonUtility.ToJson(new Bundle { list = saves })).list);
            yield return Wait(0.5f);
            var after = Game.building.CaptureStructures().Select(save => save.pieceId + save.position.ToString("0.00") + Mathf.RoundToInt(save.rotation.eulerAngles.y) % 360).OrderBy(text => text).ToList();
            var lowAfter = Game.building.structures.Where(piece => piece.kind == PieceKind.HalfWall && piece.standsLow).Select(piece => piece.transform.position.ToString("0.00")).OrderBy(text => text).ToList();
            Check("salvar e carregar devolve tudo igual", before.SequenceEqual(after) && low.SequenceEqual(lowAfter), $"{before.Count} peças, {low.Count} muretas -> {after.Count} e {lowAfter.Count}");
        }

        [Serializable]
        sealed class Bundle
        {
            public List<StructureSave> list = new List<StructureSave>();
        }

        static IEnumerator Paths()
        {
            ClearAll();
            for (int z = 0; z < 3; z++) Spawn("fundacao_madeira", At(0f, 0f, z * cell), 0f);
            Spawn("fundacao_diagonal_madeira", At(cell, 0f, 0f), 0f);
            Spawn("rampa_madeira", At(0f, -rise, -cell), 0f);
            Spawn("rampa_madeira", site, 0f);
            Spawn("rampa_madeira", At(0f, rise, cell), 0f);
            Spawn("parede_madeira", At(-half, 0f, cell * 2f), 90f);
            Spawn("piso_madeira", At(0f, storey, cell * 2f), 0f);
            EnemyNav nav = Game.enemies != null ? Game.enemies.nav : null;
            if (nav == null)
            {
                pilot.Note("sem navegação de criaturas neste modo");
                yield break;
            }
            float limit = 20f;
            var corners = new Vector3[32];
            NavRoute route = default;
            int count = 0;
            Vector3 ground = At(0.4f, 0f, -9f);
            ground.y = Game.terrain.GetHeight(ground.x, ground.z);
            Vector3 roof = At(0f, storey, cell * 2f);
            while (limit > 0f)
            {
                yield return Wait(1f);
                limit -= 1f;
                if (!nav.idle) continue;
                route = nav.FindRoute(ground, roof, 0, corners, out count);
                if (count > 1 && Vector3.Distance(corners[count - 1], roof) < 1f) break;
            }
            Check("criatura acha caminho do chão ao andar de cima pelas rampas", count > 1 && Vector3.Distance(corners[count - 1], roof) < 1f, $"{route}, {count} pontos, fim {(count > 0 ? (corners[count - 1] - site).ToString("0.0") : "nenhum")}");
        }

        static void Overlaps()
        {
            int total = 0;
            foreach (string tier in new[] { "madeira", "pedra", "metal" })
            {
                for (int level = 0; level < (tier == "metal" ? 3 : 1); level++)
                {
                    ClearAll();
                    Showcase(site, tier, level);
                    var overlap = new MeshOverlap();
                    foreach (StructurePiece piece in Game.building.structures)
                    {
                        foreach (MeshFilter filter in piece.GetComponentsInChildren<MeshFilter>(false))
                        {
                            if (filter.sharedMesh != null && filter.sharedMesh.isReadable) overlap.Add(filter.sharedMesh, filter.transform.localToWorldMatrix, piece.pieceId + "/" + filter.name);
                        }
                    }
                    overlap.Run();
                    total += overlap.between + overlap.within;
                    pilot.Note($"faces coladas {tier} nível {level + 1}: {overlap.faceCount} faces, entre peças {overlap.between}, dentro {overlap.within}");
                    foreach (string sample in overlap.samples.Take(6)) pilot.Note("   " + sample);
                }
            }
            pilot.Note("faces coladas no total: " + total);
        }
    }
}
