using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot6JOGADORSaves
    {
        static AutoPilot pilot;
        static PlayerAgent player;

        public static void Register()
        {
            AutoPilot.RegisterMode("jogSalvaTudo", (current, agent, t) => Begin(current, agent, t, Fill()));
            AutoPilot.RegisterMode("jogConfereTudo", (current, agent, t) => Begin(current, agent, t, Review()));
            AutoPilot.RegisterMode("jogPerfilReal", (current, agent, t) => Begin(current, agent, t, Visits()));
        }

        static void Begin(AutoPilot current, PlayerAgent agent, float t, IEnumerator routine)
        {
            if (t < 2f || !current.Once("jogSaves")) return;
            pilot = current;
            player = agent;
            current.StartCoroutine(routine);
        }

        static void Expect(bool right, string what) => AutoPilot6JOGADOR.Expect(pilot, right, what);

        static string PathOf(string name) => Path.Combine(SaveFolders.root, name);

        static VehicleHeli Heli()
        {
            foreach (Vehicle vehicle in Object.FindObjectsByType<Vehicle>())
            {
                if (vehicle is VehicleHeli heli && heli.IsSpawned && heli.isRunnable) return heli;
            }
            return null;
        }

        static IEnumerator Fill()
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(1f);
            Vector3 site = Site(player.transform.position);
            string me = player.displayName;
            var chest = new InventorySave();
            chest.items.Add(new InventorySaveItem { id = "metal", amount = 77 });
            var pieces = new List<StructureSave>
            {
                new StructureSave { pieceId = "fundacao_pedra", position = site, ownerName = me },
                new StructureSave { pieceId = "parede_metal", position = site + new Vector3(0f, 0.3f, 1.5f), ownerName = me },
                new StructureSave { pieceId = "parede_metal", position = site + new Vector3(3f, 0.3f, 1.5f), ownerName = me, level = 1, health = 4000f, healthMax = 5250f },
                new StructureSave { pieceId = "parede_metal", position = site + new Vector3(6f, 0.3f, 1.5f), ownerName = me, level = 2 },
                new StructureSave { pieceId = "porta_metal", position = site + new Vector3(9f, 0.3f, 1.5f), ownerName = me, level = 2, lockKind = 2, lockOwner = me, lockCode = "4321", lockUsers = new List<string> { "Vizinha" } },
                new StructureSave { pieceId = "cama", position = site + new Vector3(0f, 0.3f, -4f), ownerName = me, bedOwner = me },
                new StructureSave { pieceId = "caixa_metal", position = site + new Vector3(3f, 0.3f, -4f), ownerName = me, storage = chest },
                new StructureSave { pieceId = "tocha_chao", position = site + new Vector3(6f, 0.3f, -4f), ownerName = me },
                new StructureSave { pieceId = "braseiro", position = site + new Vector3(8f, 0.3f, -4f), ownerName = me, lightOff = true },
                new StructureSave { pieceId = "poste_madeira", position = site + new Vector3(10f, 0.3f, -4f), ownerName = me, lightOff = true }
            };
            Game.building.RestoreStructures(pieces);
            DebugCheats.Give(player, "madeira", 123);
            player.inventory.model.equipment[(int)EquipSlot.Mod1] = Game.items.Create("mod_calibre", 1, 3);
            InventorySave bag = player.inventory.ServerCapture();
            player.inventory.ServerRestore(bag);
            player.vitals.food.Value = 61f;
            player.vitals.water.Value = 47f;
            DeathBag dropped = DeathBag.ServerSpawn(site + new Vector3(-6f, 1f, 0f), new List<ItemStack> { Game.items.Create("pedra", 55), Game.items.Create("mod_calibre", 1, 2) }, me);
            Expect(dropped != null, "mochila no chão");
            Vehicle car = null;
            Vehicle wreck = null;
            foreach (Vehicle vehicle in Object.FindObjectsByType<Vehicle>())
            {
                if (vehicle is VehicleHeli || !vehicle.IsSpawned || vehicle.trunk == null) continue;
                if (car == null) car = vehicle;
                else if (wreck == null) wreck = vehicle;
            }
            if (car != null)
            {
                car.ServerSetup(car.maxHealth * 0.6f, 12.5f);
                car.trunk.ServerAdd(Game.items.Create("madeira", 40));
            }
            Expect(car != null, "carro com carga: " + (car != null ? car.kind + " " + car.spotKey : "nenhum"));
            if (wreck != null) wreck.ApplyDamage(new DamageInfo(99999f, wreck.center, Vector3.up, DamageSource.Explosion));
            VehicleHeli heli = Heli();
            Expect(heli != null, "helicóptero no mapa");
            IReadOnlyList<ChallengeAltar> altars = ChallengeAltar.all;
            Expect(altars.Count == AltarSystem.altarCount, altars.Count + " altares");
            if (altars.Count > 0)
            {
                altars[0].readyDay.Value = Game.world.day.Value + 2;
                altars[0].ServerEnter(AltarState.Cooling);
            }
            string[] bosses = Game.world.map.bosses;
            BossBase boss = Game.bosses.ServerSpawnDebug(bosses[0], Game.pois.bossArena);
            yield return new WaitForSeconds(1f);
            if (boss != null)
            {
                boss.ServerSetHealth01(0.63f);
                boss.ServerMarchNow();
            }
            Biome biome = Game.terrain.biome;
            WeatherSystem.instance.ServerBegin(biome == Biome.Tundra ? WeatherKind.Blizzard : biome == Biome.Desert ? WeatherKind.Sandstorm : WeatherKind.Rain, 0.9f, 400f, 90f);
            if (heli != null)
            {
                player.ServerTeleport(heli.transform.position + heli.transform.right * 3f, 0f);
                yield return new WaitForSeconds(2.5f);
                heli.ServerSetup(heli.maxHealth * 0.8f, 33f);
                heli.Interact(player);
                for (float waited = 0f; waited < 26f && heli.altitude < 24f; waited += Time.deltaTime)
                {
                    GameInput.simulatedRise = heli.spool > 0.99f;
                    yield return null;
                }
                GameInput.simulatedRise = false;
                Expect(player.seat.isSeated && heli.altitude > 15f, $"salva em voo a {heli.altitude:0} m, sentado={player.seat.isSeated}");
            }
            else yield return new WaitForSeconds(12f);
            Finish("antes");
        }

        static Vector3 Site(Vector3 around)
        {
            TerrainGenerator terrain = Game.terrain;
            for (int i = 0; i < 600; i++)
            {
                float angle = i * 2.39996f;
                float distance = 12f + 6f * Mathf.Sqrt(i);
                float x = around.x + Mathf.Cos(angle) * distance;
                float z = around.z + Mathf.Sin(angle) * distance;
                if (!terrain.IsLand(x, z) || terrain.IsCaveFootprint(x, z) || terrain.GetNormal(x, z).y < 0.98f || Game.pois.IsInsidePoi(new Vector3(x, 0f, z), 14f)) continue;
                return new Vector3(x, terrain.GetHeight(x, z) + 0.4f, z);
            }
            return around;
        }

        static IEnumerator Review()
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(3f);
            yield return Placement();
            Finish("depois");
        }

        static void Finish(string name)
        {
            Expect(Game.save.SaveSilently(), "mundo salvo");
            string written = Path.Combine(Game.save.savesFolder, SaveSystem.FileStem(Game.save.currentWorldName) + ".json");
            File.Copy(written, PathOf(name + ".json"), true);
            string facts = Facts();
            File.WriteAllText(PathOf(name + ".txt"), facts, new UTF8Encoding(false));
            pilot.Note("FATOS\n" + facts);
            pilot.Leave();
        }

        static IEnumerator Visits()
        {
            player.vitals.godMode = true;
            var known = new HashSet<ulong>();
            string first = null;
            string firstFacts = null;
            float until = Time.time + AutoPilot6JOGADOR.AutoPilotDuration() - 8f;
            Probe();
            pilot.Note(Game.save.DescribeProfiles());
            pilot.Note("anfitrião: " + Belongings(player));
            while (Time.time < until)
            {
                yield return new WaitForSeconds(0.5f);
                PlayerAgent guest = null;
                foreach (PlayerAgent other in Game.players)
                {
                    if (other != null && other != player && other.isIdentified && !known.Contains(other.OwnerClientId)) guest = other;
                }
                if (guest == null) continue;
                known.Add(guest.OwnerClientId);
                guest.vitals.godMode = true;
                yield return new WaitForSeconds(2.5f);
                if (guest == null || !guest.IsSpawned) continue;
                string name = guest.displayName;
                string facts = Belongings(guest);
                pilot.Note("chegou " + known.Count + ": " + name + " | " + facts);
                if (known.Count == 1)
                {
                    first = name;
                    firstFacts = facts;
                }
                if (known.Count == 2) Expect(facts == firstFacts && name != first, "trocou de nome e manteve tudo");
                if (known.Count == 3)
                {
                    Expect(facts != firstFacts, "quem usa o nome antigo chega sem nada");
                    string owner = null;
                    foreach (PlayerSave record in Game.save.current.players)
                    {
                        if (owner == null && !NetText.SameName(record.name, player.displayName) && !NetText.SameName(record.name, first) && record.inventory != null && record.inventory.items.Count > 2) owner = record.name;
                    }
                    pilot.Note("devolver: " + owner + " para " + name);
                    Game.chat.Send("/perfis", ChatChannel.Global);
                    Game.chat.Send("/devolver " + owner + " " + name, ChatChannel.Global);
                    yield return new WaitForSeconds(1.5f);
                    pilot.Note("depois: " + guest.displayName + " | " + Belongings(guest));
                    Expect(!Game.save.HasRecord(owner), "registro antigo saiu da lista");
                }
            }
            pilot.Note(Game.save.DescribeProfiles());
            Finish("depois");
        }

        static void Probe()
        {
            Physics.SyncTransforms();
            pilot.Note("zona " + (Deadzone.exists ? Deadzone.center.ToString("0") : "não"));
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.kind != PieceKind.Foundation) continue;
                Vector3 at = piece.transform.position;
                Measure(piece);
                foreach (Collider other in Physics.OverlapBox(at + Vector3.up * 1.15f, new Vector3(1.4f, 1f, 1.4f), piece.transform.rotation, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) Tell(piece, "encosta", other);
                foreach (RaycastHit hit in Physics.RaycastAll(at + Vector3.up * 60f, Vector3.down, 59.5f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) Tell(piece, "por cima a " + (hit.point.y - at.y).ToString("0.0"), hit.collider);
            }
        }

        static void Measure(StructurePiece piece)
        {
            Vector3 at = piece.transform.position;
            var line = new StringBuilder("rocha dentro da fundação " + at.ToString("0.0") + ":");
            foreach (float height in new[] { 0.05f, 0.15f, 0.3f, 0.5f, 0.8f, 1.2f, 1.8f, 2.5f })
            {
                int hits = 0;
                for (int x = 0; x < 7; x++)
                {
                    for (int z = 0; z < 7; z++)
                    {
                        Vector3 point = at + piece.transform.rotation * new Vector3((x - 3) * 0.45f, height, (z - 3) * 0.45f);
                        foreach (Collider other in Physics.OverlapSphere(point, 0.2f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore))
                        {
                            if (!other.transform.IsChildOf(Game.pois.transform)) continue;
                            hits++;
                            break;
                        }
                    }
                }
                line.Append(' ').Append(height.ToString("0.00")).Append("m=").Append(hits).Append("/49");
            }
            line.Append(" dentro da caverna=").Append(Game.terrain.IsInsideCave(at + Vector3.up * 0.5f));
            pilot.Note(line.ToString());
        }

        static void Tell(StructurePiece piece, string how, Collider other)
        {
            if (!other.transform.IsChildOf(Game.pois.transform)) return;
            Transform top = other.transform;
            while (top.parent != null && top.parent != Game.pois.transform) top = top.parent;
            pilot.Note($"{piece.pieceId} {piece.transform.position:0.0} {how}: {top.name}/{other.name} centro {other.bounds.center:0.0} tamanho {other.bounds.size:0.0}");
        }

        static string Belongings(PlayerAgent who)
        {
            int items = 0;
            foreach (InventorySaveItem item in who.inventory.ServerCapture().items) items += item.amount;
            int owned = 0;
            int doors = 0;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (NetText.SameName(piece.ownerDisplayName, who.displayName)) owned++;
                if (piece.door != null && piece.door.IsAllowed(who)) doors++;
            }
            return $"itens {items}, peças {owned}, portas {doors}, cama {Game.building.FindBed(who.displayName).HasValue}, em {who.transform.position:0}";
        }

        static IEnumerator Placement()
        {
            Probe();
            List<StructureSave> pieces = Game.building.CaptureStructures();
            float car = Nearest(pieces, out string carNote);
            int onBase = 0;
            foreach (Vehicle vehicle in Object.FindObjectsByType<Vehicle>())
            {
                Vector3 half = vehicle.shape.extents * 0.9f;
                if (Physics.CheckBox(vehicle.transform.TransformPoint(vehicle.shape.center), half, vehicle.transform.rotation, Layers.structureMask, QueryTriggerInteraction.Ignore)) onBase++;
            }
            Expect(onBase == 0, $"{Object.FindObjectsByType<Vehicle>().Length} veículos, {onBase} em cima de construção, o mais perto a {car:0.0} m {carNote}");
            float altar = float.MaxValue;
            foreach (ChallengeAltar item in ChallengeAltar.all) altar = Mathf.Min(altar, Closest(pieces, item.transform.position));
            Expect(ChallengeAltar.all.Count > 0 && altar > ChallengeAltar.keepOut, $"{ChallengeAltar.all.Count} altares, construção mais perto a {altar:0} m");
            float zone = Deadzone.exists ? Closest(pieces, Deadzone.center) : float.MaxValue;
            Expect(Deadzone.exists && zone > Deadzone.radius + 20f, $"Zona Morta existe={Deadzone.exists}, construção mais perto a {zone:0} m, jogador a {(player.transform.position - Deadzone.center).magnitude:0} m");
            int buried = 0;
            foreach (StructureSave piece in pieces)
            {
                if (Game.terrain.GroundHeight(piece.position.x, piece.position.z, piece.position.y) > piece.position.y + 0.4f) buried++;
            }
            pilot.Note($"construções={pieces.Count} enterradas={buried} clima={Weather.kind} dia={Game.world.day.Value} geração={Game.world.worldGeneration.Value}");
            Vector3 middle = pieces.Count > 0 ? pieces[0].position : player.transform.position;
            for (int i = 0; i < pieces.Count && i < 40; i++)
            {
                if (!pieces[i].pieceId.StartsWith("fundacao")) continue;
                player.ServerTeleport(pieces[i].position + Vector3.up * 0.6f, 0f);
                yield return new WaitForSeconds(1.2f);
                Vector3 eye = pieces[i].position + Vector3.up * 1.7f;
                pilot.DroneShot("f" + i + "_a", eye, eye + pieces[i].rotation * new Vector3(1f, -0.45f, 0.2f), 85f, 600f);
                pilot.DroneShot("f" + i + "_b", eye, eye + pieces[i].rotation * new Vector3(-1f, -0.45f, -0.2f), 85f, 600f);
                pilot.DroneShot("f" + i + "_longe", eye + new Vector3(9f, 7f, -9f), eye, 60f, 600f);
            }
            pilot.DroneShot("base", middle + new Vector3(14f, 10f, -14f), middle, 60f, 600f);
            pilot.Shot("jogador");
            yield return new WaitForSeconds(0.5f);
        }

        static float Nearest(List<StructureSave> pieces, out string note)
        {
            float best = float.MaxValue;
            note = string.Empty;
            foreach (Vehicle vehicle in Object.FindObjectsByType<Vehicle>())
            {
                float distance = Closest(pieces, vehicle.transform.position);
                if (distance >= best) continue;
                best = distance;
                note = vehicle.kind + " " + vehicle.spotKey;
            }
            return best;
        }

        static float Closest(List<StructureSave> pieces, Vector3 point)
        {
            float best = float.MaxValue;
            foreach (StructureSave piece in pieces) best = Mathf.Min(best, Vector3.Distance(piece.position, point));
            return best;
        }

        static string Facts()
        {
            var lines = new List<string>();
            foreach (StructurePiece piece in Game.building.structures)
            {
                var line = new StringBuilder("peça ").Append(piece.pieceId).Append(' ').Append(piece.transform.position.ToString("0.0")).Append(" nível ").Append(piece.level.Value + 1).Append(" vida ").Append(piece.health.Value.ToString("0")).Append('/').Append(piece.fullHealth.ToString("0")).Append(" dono ").Append(piece.ownerDisplayName);
                if (piece.lamp != null) line.Append(" acesa=").Append(piece.lamp.lit.Value);
                if (piece.door != null) line.Append(" abre=").Append(piece.door.IsAllowed(player));
                lines.Add(line.ToString());
            }
            int stones = 0;
            foreach (DeathBag bag in DeathBag.all) stones += bag.ServerCapture().items.Count;
            lines.Add("mochilas " + DeathBag.all.Count + " com " + stones + " pilhas");
            foreach (ChallengeAltar altar in ChallengeAltar.all) lines.Add("altar " + altar.guardianId + " " + altar.transform.position.ToString("0") + " " + altar.phase + " volta " + altar.readyDay.Value);
            foreach (Vehicle vehicle in Object.FindObjectsByType<Vehicle>())
            {
                if (!vehicle.isRunnable) continue;
                Vector3 kept = vehicle.SavePosition();
                lines.Add("veículo " + vehicle.kind + " " + vehicle.spotKey + " vida " + vehicle.health.Value.ToString("0") + " gasolina " + vehicle.fuel.Value.ToString("0") + " carga " + (vehicle.trunk != null ? vehicle.trunk.ServerCapture().items.Count : 0) + " em " + kept.ToString("0"));
            }
            BossBase boss = Game.bosses.activeBoss;
            lines.Add("chefe " + (boss != null ? boss.bossId + " vida " + boss.health01.ToString("0.00") + " marcha=" + boss.marches : "nenhum"));
            lines.Add("clima " + Weather.kind + " zona " + (Deadzone.exists ? Deadzone.center.ToString("0") : "não") + " vaga " + Game.world.deadzoneSlot.Value);
            lines.Add("jogador madeira " + player.inventory.model.Count(Game.items.IndexOf("madeira")) + " melhoria nível " + ItemLevels.Level(player.inventory.model.equipment[(int)EquipSlot.Mod1]) + " comida " + player.vitals.food.Value.ToString("0") + " cama=" + Game.building.FindBed(player.displayName).HasValue);
            lines.Sort(System.StringComparer.Ordinal);
            return string.Join("\n", lines);
        }
    }
}
