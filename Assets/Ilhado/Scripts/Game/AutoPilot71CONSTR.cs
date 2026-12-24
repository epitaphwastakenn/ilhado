using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7CONSTR
    {
        static readonly string[] slantKeys = { "parede", "batente", "janela", "meia_parede" };
        static readonly string[] slantTiers = { "madeira", "pedra", "metal" };

        static void RegisterSlants()
        {
            AutoPilot.RegisterMode("constr71", (owner, agent, t) => Begin(owner, agent, t, SlantRules));
            AutoPilot.RegisterMode("constr71Look", (owner, agent, t) => Begin(owner, agent, t, SlantLook));
            AutoPilot.RegisterMode("constr71Mp", (owner, agent, t) => { if (Game.isServer) Begin(owner, agent, t, SlantTogether); });
            AutoPilot.ShareMode("constr71Mp");
            AutoPilot.RegisterMode("constr71Rev", (owner, agent, t) => Begin(owner, agent, t, Inspect));
            AutoPilot.RegisterMode("constr71Casa", (owner, agent, t) => Begin(owner, agent, t, Inspect));
            AutoPilot.RegisterMode("constr71RevMp", (owner, agent, t) => { if (Game.isServer) Begin(owner, agent, t, Inspect); });
            AutoPilot.ShareMode("constr71RevMp");
        }

        static string SlantId(string key, string tier) => key + "_diagonal_" + tier;

        static StructurePiece Near(string id, Vector3 position) => Game.building.structures.FirstOrDefault(piece => piece != null && piece.isAlive && piece.pieceId == id && Vector3.Distance(piece.transform.position, position) < 0.1f);

        static StructurePiece BuildSlant(string label, string id, string expected, Vector3 eye, Vector3 target, Vector3 place, float yaw = 0f)
        {
            string material = BuildText.MaterialId(Piece(id).tier);
            Supply(material, 80);
            if (!Snap(id, eye, target, yaw, out Vector3 position, out Quaternion rotation))
            {
                Check(label, false, "sem encaixe");
                return null;
            }
            bool built = Game.building.ServerBuild(Piece(id), position, rotation, player, out string reason);
            Physics.SyncTransforms();
            StructurePiece made = Near(expected, place);
            int spent = 80 - player.inventory.ServerCount(Game.items.IndexOf(material));
            int price = Piece(expected).cost[0].amount;
            float turn = Mathf.Repeat(rotation.eulerAngles.y, 180f);
            Check(label, built && made != null && spent == price && (made == null || !made.slanted || Mathf.Abs(turn - 45f) < 1f), $"em {(position - site).ToString("0.00")} giro {rotation.eulerAngles.y:0} custo {spent}/{price} {reason}");
            return made;
        }

        static IEnumerator SlantRules()
        {
            yield return Prepare();
            int missing = 0;
            foreach (string tier in slantTiers)
            {
                foreach (string key in slantKeys)
                {
                    BuildPiece piece = Piece(SlantId(key, tier));
                    if (piece == null || piece.prefab == null || piece.ghostPrefab == null || !piece.prefab.GetComponent<StructurePiece>().slanted || piece.displayName != Piece(key + "_" + tier).displayName) missing++;
                }
            }
            Check("12 versões diagonais com modelo, prévia e o nome da peça comum", missing == 0, missing + " faltando");
            if (missing > 0) yield break;
            SlantPlacing();
            yield return Wait(0.3f);
            yield return SlantDoors();
            yield return SlantMounts();
            yield return SlantRaid();
            yield return SlantSaving();
            yield return SlantSeals();
        }

        static void SlantPlacing()
        {
            Vector3 inside = At(cell - 1f, 1.6f, -1f);
            Vector3 outside = At(cell + 1.8f, 1.6f, 1.8f);
            foreach (string tier in slantTiers)
            {
                foreach (string key in slantKeys)
                {
                    ClearAll();
                    Spawn("fundacao_" + tier, site, 0f);
                    Spawn("fundacao_diagonal_" + tier, At(cell, 0f, 0f), 0f);
                    string id = key + "_" + tier;
                    BuildSlant(id + " na borda diagonal, por dentro", id, SlantId(key, tier), inside, At(cell - 0.1f, 0f, -0.1f), At(cell, 0f, 0f));
                    Near(SlantId(key, tier), At(cell, 0f, 0f))?.NetworkObject.Despawn(true);
                    BuildSlant(id + " na borda diagonal, por fora", id, SlantId(key, tier), outside, At(cell + 0.2f, 0f, 0.2f), At(cell, 0f, 0f));
                    BuildSlant(id + " no cateto continua reta", id, id, inside, At(cell, 0f, -half + 0.1f), At(cell, 0f, -half));
                    float top = BuildingSystem.RiseOf(Piece(id).kind);
                    BuildSlant(id + " em cima da diagonal", id, SlantId(key, tier), inside, At(cell - 0.05f, top - 0.2f, -0.05f), At(cell, top, 0f));
                }
            }
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Spawn("fundacao_diagonal_madeira", At(cell, 0f, 0f), 0f);
            Refuse("parede atravessada na metade errada", "parede_madeira", At(cell, 0f, 0f), 135f);
            Snap("batente_madeira", inside, At(cell - 0.1f, 0f, -0.1f), 0f, out _, out Quaternion one);
            Snap("batente_madeira", inside, At(cell - 0.1f, 0f, -0.1f), 90f, out _, out Quaternion two);
            Check("R inverte o lado na diagonal", Quaternion.Angle(one, two) > 175f, $"{one.eulerAngles.y:0} e {two.eulerAngles.y:0}");
            bool edge = Snap("parede_madeira", At(0f, 1.6f, -1f), At(0f, 0f, 1.1f), 0f, out Vector3 spot, out _);
            Check("piso inteiro: perto da borda a parede fica na borda", edge && Vector3.Distance(spot, At(0f, 0f, half)) < 0.05f, (spot - site).ToString("0.0"));
            BuildSlant("piso inteiro: mirar no centro divide de canto a canto", "batente_madeira", "batente_diagonal_madeira", At(-1f, 1.6f, -1.2f), At(0.05f, 0f, 0.05f), site);
            StructurePiece low = Spawn("meia_parede_diagonal_madeira", At(cell, 0f, 0f), 45f);
            Check("meia parede diagonal sozinha é mureta", low.standsLow);
            StructurePiece high = Spawn("meia_parede_diagonal_madeira", At(cell, rise, 0f), 45f);
            Check("com outra em cima as duas fecham", !low.standsLow && !high.standsLow);
            Build("piso diagonal apoiado nas meias paredes diagonais", "piso_diagonal_madeira", inside, At(cell - 0.6f, storey, -0.6f), 0f, At(cell, storey, 0f), 0f);
            high.ServerDestroy(false);
            Check("sem a de cima volta a ser mureta", low.standsLow);
        }

        static bool Crosses(Vector3 from, Vector3 to, float radius) => !Physics.CapsuleCast(from + Vector3.up * (radius + 0.12f), from + Vector3.up * 1.75f, radius, (to - from).normalized, Vector3.Distance(from, to), Layers.structureMask, QueryTriggerInteraction.Ignore);

        static IEnumerator SlantDoors()
        {
            Vector3 inside = At(-1.1f, 0f, -1.1f);
            Vector3 outside = At(1.3f, 0f, 1.3f);
            foreach (string tier in slantTiers)
            {
                ClearAll();
                Spawn("fundacao_diagonal_" + tier, site, 0f);
                Spawn(SlantId("batente", tier), site, 45f);
                player.ServerTeleport(At(-1f, 0.1f, -1f), 45f);
                yield return Wait(0.5f);
                Vector3 eye = At(-1f, 1.6f, -1f);
                Supply(tier, 80);
                bool snapped = Snap("porta_" + tier, eye, At(0f, 1.1f, 0f), 0f, out Vector3 position, out Quaternion rotation);
                bool built = Game.building.ServerBuild(Piece("porta_" + tier), position, rotation, player, out string reason);
                Door door = Near("porta_" + tier, site)?.door;
                Check("porta de " + tier + " no batente diagonal", snapped && built && door != null && Game.building.HasSupport(door.structure), reason);
                if (door == null) continue;
                Physics.SyncTransforms();
                Check("fechada não passa", !Crosses(inside, outside, 0.35f));
                door.Interact(player);
                yield return Wait(1.2f);
                Physics.SyncTransforms();
                Check("aberta passa", door.isOpen && Crosses(inside, outside, 0.35f), $"aberta={door.isOpen} caminho livre={Crosses(inside, outside, 0.35f)}");
                door.Interact(player);
                yield return Wait(1f);
                door.ServerInstallLock(tier == "pedra" ? DoorLockKind.Keypad : DoorLockKind.Padlock, player);
                yield return null;
                GameObject model = tier == "pedra" ? door.keypadModels[0] : door.padlockModels[0];
                Check("tranca na porta diagonal", door.isLocked && model.activeSelf && !Game.building.CanLock(door, player, out _));
                Near(SlantId("batente", tier), site).ServerDestroy(false);
                yield return Wait(0.8f);
                Check("sem o batente a porta cai", door == null || door.structure.isDestroyed);
            }
        }

        static StructurePiece Hang(string id, Vector3 eye, Vector3 target, string label)
        {
            if (!Snap(id, eye, target, 0f, out Vector3 position, out Quaternion rotation))
            {
                Check(label, false, "sem encaixe");
                return null;
            }
            bool valid = Game.building.ValidatePlacement(Piece(id), position, rotation, player, false, out string reason);
            StructurePiece made = valid ? Game.building.ServerSpawnFor(Piece(id), position, rotation, player) : null;
            Physics.SyncTransforms();
            Check(label, valid && Game.building.HasSupport(made) && Mathf.Abs(Mathf.Repeat(rotation.eulerAngles.y, 90f) - 45f) < 1f, $"em {(position - site).ToString("0.00")} giro {rotation.eulerAngles.y:0} {reason}");
            return made;
        }

        static IEnumerator SlantMounts()
        {
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Spawn("fundacao_diagonal_madeira", At(cell, 0f, 0f), 0f);
            StructurePiece wall = Spawn("parede_diagonal_madeira", At(cell, 0f, 0f), 45f);
            yield return null;
            Vector3 inside = At(cell - 1.2f, 1.6f, -1.2f);
            Vector3 outside = At(cell + 1.6f, 1.6f, 1.6f);
            var hung = new List<StructurePiece>
            {
                Hang("tocha_parede", inside, At(cell - 0.7f, 1.7f, 0.7f), "tocha por dentro da parede diagonal"),
                Hang("tocha_parede", outside, At(cell + 0.7f, 1.7f, -0.7f), "tocha por fora da parede diagonal"),
                Hang("prateleira_parede", inside, At(cell + 0.5f, 1.4f, -0.5f), "prateleira na parede diagonal"),
                Hang("quadro_grande", outside, At(cell - 0.5f, 1.6f, 0.5f), "quadro por fora da parede diagonal")
            };
            wall.ServerDestroy(false);
            yield return Wait(0.8f);
            Check("sem a parede, o que estava preso cai", hung.All(piece => piece == null || piece.isDestroyed));
            Spawn("janela_diagonal_madeira", At(cell, 0f, 0f), 45f);
            yield return null;
            Hang("cortina", inside, At(cell, 1.6f, 0f), "cortina na janela diagonal, por dentro");
            Hang("cortina", outside, At(cell, 1.6f, 0f), "cortina na janela diagonal, por fora");
            ClearAll();
            Spawn("fundacao_diagonal_madeira", At(cell, 0f, 0f), 0f);
            Spawn("meia_parede_diagonal_madeira", At(cell, 0f, 0f), 45f);
            yield return null;
            StructurePiece wire = Hang(Defenses.wireId, outside, At(cell, 1.14f, 0f), "arame em cima da mureta diagonal");
            Check("arame cobre a mureta toda", wire != null && wire.transform.localScale.x > 1.35f, wire != null ? wire.transform.localScale.x.ToString("0.00") : null);
        }

        static IEnumerator SlantRaid()
        {
            var blast = new DamageInfo(0f, site, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.World, DamageInfo.noClient, 0);
            foreach (string key in slantKeys)
            {
                ClearAll();
                Hut("pedra");
                Find(PieceKind.DiagonalWall, site).NetworkObject.Despawn(true);
                StructurePiece wall = Spawn(SlantId(key, "pedra"), site, 45f);
                yield return Wait(0.2f);
                float before = wall.health.Value;
                DamageSystem.Explode(At(0.35f, 0.7f, 0.35f), 3f, 130f, 650f, blast);
                yield return Wait(0.4f);
                float after = wall.health.Value;
                DamageSystem.Explode(At(0.35f, 0.7f, 0.35f), 3f, 130f, 9000f, blast);
                yield return Wait(0.8f);
                Check("explosão fere e derruba: " + key, after < before && (wall == null || wall.isDestroyed), $"{before:0} -> {after:0}");
            }
            ClearAll();
            Spawn("fundacao_diagonal_metal", site, 0f);
            foreach (string key in slantKeys)
            {
                StructurePiece wall = Spawn(SlantId(key, "metal"), site, 45f);
                bool grown = true;
                for (int level = 1; level <= StructurePiece.maxLevel; level++)
                {
                    wall.ServerSetLevel(level);
                    grown &= Mathf.Approximately(wall.health.Value, wall.maxHealth * StructurePiece.LevelScale(level));
                    for (int i = 0; i < wall.levelParts.Length; i++) grown &= wall.levelParts[i] != null && wall.levelParts[i].activeSelf == (wall.partLevels[i] == level);
                }
                Check("níveis 2 e 3 do metal: " + key, grown && wall.levelParts.Length >= 9, wall.levelParts.Length + " partes");
                wall.NetworkObject.Despawn(true);
            }
        }

        static IEnumerator SlantSaving()
        {
            ClearAll();
            for (int i = 0; i < slantKeys.Length; i++)
            {
                Spawn("fundacao_diagonal_metal", At(i * cell, 0f, 0f), 0f);
                Spawn(SlantId(slantKeys[i], "metal"), At(i * cell, 0f, 0f), 45f, i % 3);
            }
            Door door = Spawn("porta_metal", At(cell, 0f, 0f), 45f).door;
            door.ServerInstallLock(DoorLockKind.Padlock, player);
            door.open.Value = true;
            yield return Wait(0.2f);
            List<string> Names() => Game.building.structures.Select(piece => $"{piece.pieceId} {piece.transform.position.ToString("0.00")} {Mathf.RoundToInt(piece.transform.eulerAngles.y)} n{piece.level.Value} {piece.health.Value:0} {piece.standsLow} {(piece.door != null ? piece.door.isOpen + " " + piece.door.lockKind.Value : string.Empty)}").OrderBy(text => text).ToList();
            List<string> before = Names();
            string saved = JsonUtility.ToJson(new Bundle { list = Game.building.CaptureStructures() });
            ClearAll();
            yield return Wait(0.3f);
            Game.building.RestoreStructures(JsonUtility.FromJson<Bundle>(saved).list);
            yield return Wait(0.5f);
            List<string> after = Names();
            Check("salvar e carregar devolve as diagonais, os níveis, a porta aberta e a tranca", before.Count == 9 && before.SequenceEqual(after), string.Join(" | ", before.Except(after).Concat(after.Except(before)).Take(4)));
        }

        static IEnumerator SlantSeals()
        {
            ClearAll();
            Hut("madeira");
            Find(PieceKind.DiagonalWall, site).NetworkObject.Despawn(true);
            Spawn("meia_parede_diagonal_madeira", site, 45f);
            Spawn("meia_parede_diagonal_madeira", At(0f, rise, 0f), 45f);
            yield return null;
            int leaks = Leaks(At(-0.6f, 1.4f, -0.6f), 6000, out string where);
            Check("duas meias paredes diagonais sem fresta", leaks == 0, leaks + " raios escaparam " + where);
            foreach (StructurePiece piece in Game.building.structures.Where(piece => piece.kind == PieceKind.HalfWall).ToList()) piece.NetworkObject.Despawn(true);
            Spawn("batente_diagonal_madeira", site, 45f);
            yield return null;
            int open = Leaks(At(-0.6f, 1.4f, -0.6f), 6000, out _);
            Spawn("porta_madeira", site, 45f);
            int shut = Leaks(At(-0.6f, 1.4f, -0.6f), 6000, out _);
            Check("batente abre passagem e a porta fecha", open > 200 && shut < open / 15, $"{open} raios sem porta, {shut} com porta");
        }

        static readonly float[] cornerTurns = { 0f, 90f, 180f, 270f };

        static Vector3 CornerAt(Vector3 at, int corner, float y = 0f) => at + Quaternion.Euler(0f, cornerTurns[corner], 0f) * new Vector3(cell, 0f, cell) + Vector3.up * y;

        static void SlantShowcase(Vector3 at, string tier, int level)
        {
            void Put(string id, Vector3 place, float yaw) => Spawn(id + "_" + tier, place, yaw, level);
            Put("fundacao", at, 0f);
            for (int i = 0; i < 4; i++)
            {
                float turn = cornerTurns[i];
                Vector3 side = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
                Put("fundacao", at + side * cell, 0f);
                Put("fundacao_diagonal", CornerAt(at, i), turn);
                Put(slantKeys[i] + "_diagonal", CornerAt(at, i), turn + 45f);
                Put(i == 0 ? "meia_parede" : i == 2 ? "batente" : "parede", at + side * (cell + half), turn);
                if (i == 3) continue;
                Put("piso_diagonal", CornerAt(at, i, storey), turn);
                Put("piso", at + side * cell + Vector3.up * storey, 0f);
                string above = i == 0 ? "meia_parede" : i == 1 ? "janela" : "batente";
                Put(above + "_diagonal", CornerAt(at, i, storey), turn + 45f);
            }
            Put("porta", CornerAt(at, 1), 135f);
        }

        static IEnumerator SlantLook()
        {
            yield return Prepare();
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Clock(0.4f);
            string[] names = { "madeira", "pedra", "metal1", "metal2", "metal3" };
            for (int look = 0; look < names.Length; look++)
            {
                ClearAll();
                string tier = look < 2 ? names[look] : "metal";
                SlantShowcase(site, tier, Mathf.Max(0, look - 2));
                player.ServerTeleport(At(1.2f, 0.1f, 1.2f), 0f);
                yield return Wait(0.5f);
                Vector3 Local(int corner, float outward, float y, float side = 0f) => CornerAt(site, corner, y) + Quaternion.Euler(0f, cornerTurns[corner] + 45f, 0f) * new Vector3(side, 0f, outward);
                Hang("tocha_parede", Local(0, -1.6f, 1.6f), Local(0, 0f, 1.8f, 0.9f), names[look] + ": tocha por dentro");
                Hang("tocha_parede", Local(0, 1.8f, 1.6f), Local(0, 0f, 1.8f, -0.9f), names[look] + ": tocha por fora");
                Hang("prateleira_parede", Local(0, -1.6f, 1.6f), Local(0, 0f, 1.4f, -0.5f), names[look] + ": prateleira");
                Hang("cortina", Local(2, -1.6f, 1.6f), Local(2, 0f, 1.6f), names[look] + ": cortina");
                Door door = Game.building.structures.First(piece => piece.kind == PieceKind.Door).door;
                door.ServerInstallLock(look % 2 == 0 ? DoorLockKind.Padlock : DoorLockKind.Keypad, player);
                yield return Wait(1f);
                pilot.DroneShot(names[look] + "_a_geral", At(9f, 6.5f, 9f), At(0f, 1.4f, 0f), 55f, 400f);
                pilot.DroneShot(names[look] + "_b_geral", At(-9f, 6.5f, -9f), At(0f, 1.4f, 0f), 55f, 400f);
                for (int i = 0; i < 4; i++)
                {
                    pilot.DroneShot(names[look] + "_c_fora_" + slantKeys[i], Local(i, 4.6f, 1.9f, 0.8f), Local(i, 0f, 1.5f), 58f, 400f);
                    pilot.DroneShot(names[look] + "_d_dentro_" + slantKeys[i], Local(i, -3.4f, 1.7f), Local(i, 0f, 1.5f), 66f, 400f);
                }
                pilot.DroneShot(names[look] + "_e_canto", Local(1, 1.2f, 2.4f, 3.3f), Local(1, 0f, 1.5f, 2.1f), 55f, 400f);
                pilot.DroneShot(names[look] + "_f_canto_dentro", Local(1, -1.9f, 1.7f, 0.6f), Local(1, 0f, 1.6f, 2.1f), 60f, 400f);
                pilot.DroneShot(names[look] + "_g_canto_alto", Local(0, 1.6f, 6.4f, 3.2f), Local(0, 0f, 3.8f, 1.6f), 55f, 400f);
                door.open.Value = true;
                yield return Wait(1.2f);
                pilot.DroneShot(names[look] + "_h_porta_aberta", Local(1, 4.2f, 1.7f, -1f), Local(1, 0f, 1.2f), 55f, 400f);
            }
            yield return SlantGhosts();
        }

        static IEnumerator SlantGhosts()
        {
            ClearAll();
            Spawn("fundacao_madeira", site, 0f);
            Spawn("fundacao_diagonal_madeira", At(cell, 0f, 0f), 0f);
            foreach (string key in slantKeys)
            {
                foreach (string material in slantTiers) Supply(material, 80);
                yield return Ghost("diagonal_" + key, key + "_madeira", At(cell - 1.9f, 0.1f, -0.9f), At(cell - 0.1f, 0.05f, -0.1f));
                StructurePiece made = Near(SlantId(key, "madeira"), At(cell, 0f, 0f));
                Check("clique com a peça comum fez a diagonal: " + key, made != null);
                if (key != "batente")
                {
                    if (made != null) made.NetworkObject.Despawn(true);
                    continue;
                }
                yield return Ghost("diagonal_porta", "porta_madeira", At(cell - 1.9f, 0.1f, -0.9f), At(cell, 1.1f, 0f));
                foreach (StructurePiece piece in Game.building.structures.Where(piece => piece.kind == PieceKind.Door || piece.slanted).ToList()) piece.NetworkObject.Despawn(true);
            }
            yield return Ghost("parede_reta", "parede_madeira", At(cell - 1.9f, 0.1f, 0.4f), At(cell, 0.05f, -half + 0.1f), false);
            Game.ui.OpenBuildMenu();
            yield return Wait(0.6f);
            pilot.Shot("menu_madeira");
            Game.ui.CloseAll();
            player.buildTool.Cancel();
        }

        static IEnumerator SlantTogether()
        {
            yield return Prepare();
            SlantShowcase(site, "metal", 2);
            Hang("tocha_parede", CornerAt(site, 0, 1.6f) - new Vector3(1.1f, 0f, 1.1f), CornerAt(site, 0, 1.8f) + new Vector3(0.6f, 0f, -0.6f), "tocha para o convidado ver");
            Door door = Game.building.structures.First(piece => piece.kind == PieceKind.Door).door;
            door.open.Value = true;
            pilot.Note("anfitrião: " + SlantSummary());
            float limit = 150f;
            while (Game.players.Count(other => other.isIdentified) < 2 && limit > 0f)
            {
                limit -= 0.5f;
                yield return Wait(0.5f);
            }
            PlayerAgent guest = Game.players.FirstOrDefault(other => other != player && other.isIdentified);
            Check("convidado conectado", guest != null);
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            Vector3 field = At(-11f, 0f, 0f);
            field.y = Mathf.Max(Game.terrain.GetHeight(field.x, field.z), Game.terrain.GetHeight(field.x + cell, field.z)) + 0.8f;
            StructurePiece Own(string id, Vector3 place, float yaw = 0f) => Game.building.ServerSpawn(Piece(id), new StructureSave { pieceId = id, position = place, rotation = Quaternion.Euler(0f, yaw, 0f), ownerName = guest.displayName }, true);
            for (int i = 0; i < slantKeys.Length; i++) Own("fundacao_diagonal_madeira", field + new Vector3(0f, 0f, i * -cell));
            for (int i = 0; i < 4; i++) guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("madeira"), 100));
            for (int i = 0; i < 20; i++)
            {
                yield return Wait(0.5f);
                if (Vector3.Distance(guest.transform.position, field) > 14f) guest.ServerTeleport(field + new Vector3(-0.8f, 0.1f, -0.8f), 0f);
            }
            limit = 90f;
            int Mine() => Game.building.structures.Count(piece => (piece.slanted || piece.kind == PieceKind.Door) && BuildingSystem.SameName(piece.ownerDisplayName, guest.displayName));
            for (int i = 0; i < slantKeys.Length; i++)
            {
                guest.ServerTeleport(field + new Vector3(-0.8f, 0.1f, i * -cell - 0.8f), 45f);
                int goal = i == 0 ? 1 : i + 2;
                while (Mine() < goal && limit > 0f)
                {
                    limit -= 0.25f;
                    yield return Wait(0.25f);
                }
            }
            string[] made = Game.building.structures.Where(piece => (piece.slanted || piece.kind == PieceKind.Door) && BuildingSystem.SameName(piece.ownerDisplayName, guest.displayName)).Select(piece => piece.pieceId).ToArray();
            Check("convidado constrói as quatro diagonais e a porta pela rede", made.Length == 5, string.Join(", ", made));
            yield return Wait(5f);
        }

        static string SlantSummary() => string.Join(" | ", Game.building.structures.Where(piece => piece.slanted || piece.door != null || piece.lamp != null).Select(piece => $"{piece.pieceId} n{piece.shownLevel} {piece.transform.eulerAngles.y:0} baixa={piece.standsLow} {(piece.door != null ? "aberta=" + piece.door.isOpen : string.Empty)}").OrderBy(text => text));

        static void BootSlantGuest(string[] args)
        {
            int role = Array.IndexOf(args, "-autopilot");
            if (role < 0 || role + 1 >= args.Length || args[role + 1] != "client" || Array.IndexOf(args, "-constr71Mp") < 0) return;
            var holder = new GameObject("[Constr71Convidado]");
            UnityEngine.Object.DontDestroyOnLoad(holder);
            holder.AddComponent<SlantGuest>();
        }

        [DefaultExecutionOrder(1000)]
        sealed class SlantGuest : MonoBehaviour
        {
            bool started;

            void Update()
            {
                PlayerAgent local = Game.localPlayer;
                AutoPilot owner = FindAnyObjectByType<AutoPilot>();
                if (started || local == null || owner == null || !Game.worldReady) return;
                started = true;
                StartCoroutine(Act(owner, local));
            }

            IEnumerator Act(AutoPilot owner, PlayerAgent local)
            {
                yield return new WaitForSecondsRealtime(4f);
                owner.Note("convidado: " + SlantSummary());
                Vector3 middle = Game.building.structures.Where(piece => piece.kind == PieceKind.Foundation && piece.tier == BuildTier.Metal).Aggregate(Vector3.zero, (sum, piece) => sum + piece.transform.position / 5f);
                owner.DroneShot("convidado_a", middle + new Vector3(9f, 6.5f, 9f), middle + Vector3.up * 1.4f, 55f, 400f);
                owner.DroneShot("convidado_b", middle + new Vector3(8f, 2.5f, -8f), middle + new Vector3(2f, 1.4f, -2f), 55f, 400f);
                for (int i = 0; i < slantKeys.Length; i++)
                {
                    StructurePiece floor = null;
                    yield return new WaitUntil(() => (floor = Game.building.structures.FirstOrDefault(piece => piece != null && local != null && piece.kind == PieceKind.DiagonalFoundation && BuildingSystem.SameName(piece.ownerDisplayName, local.displayName) && Vector3.Distance(piece.transform.position, local.transform.position) < 1.8f)) != null);
                    yield return new WaitForSecondsRealtime(1f);
                    Vector3 at = floor.transform.position;
                    for (int attempt = 0; attempt < 3 && Near(SlantId(slantKeys[i], "madeira"), at) == null; attempt++) yield return Put(owner, local, slantKeys[i] + "_madeira", at + new Vector3(-0.05f, 0.05f, -0.05f));
                    if (slantKeys[i] == "batente") yield return Put(owner, local, "porta_madeira", at + Vector3.up * 1.1f);
                    owner.Shot("convidado_" + slantKeys[i]);
                    yield return new WaitUntil(() => local == null || Vector3.Distance(local.transform.position, at) > 1.8f);
                }
            }

            IEnumerator Put(AutoPilot owner, PlayerAgent local, string id, Vector3 target)
            {
                local.buildTool.Select(Game.building.catalog.IndexOf(id));
                float until = Time.realtimeSinceStartup + 1.5f;
                while (Time.realtimeSinceStartup < until)
                {
                    AutoPilot4B.LookAt(local, target);
                    yield return null;
                }
                int before = Game.building.count;
                bool placed = local.buildTool.PlaceCurrent();
                string reason = local.buildTool.lastReason;
                yield return new WaitForSecondsRealtime(1f);
                owner.Note($"{id}: pediu={placed} {reason} peças {before} -> {Game.building.count}");
            }
        }
    }
}
