using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot71ZONA
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("zona71", (pilot, player, t) => { if (t > 1f && pilot.Once("zona71")) pilot.StartCoroutine(Rules(pilot, player)); });
            AutoPilot.RegisterMode("zona71Rede", (pilot, player, t) => { if (t > 1f && pilot.Once("zona71Rede")) pilot.StartCoroutine(Share(pilot, player)); });
            AutoPilot.ShareMode("zona71Rede");
            AutoPilot71ZDESERTO.Register();
            AutoPilot71FINAL.Register();
            AutoPilot72FPS.Register();
            AutoPilot90SURGE.Register();
            AutoPilot89FAUNA.Register();
            AutoPilot90LUZ.Register();
            AutoPilot90CPP.Register();
            AutoPilot89AREIA.Register();
            AutoPilot89MATA.Register();
            AutoPilot89GADO.Register();
            AutoPilot80FPS.Register();
            AutoPilot90GRAMA.Register();
            AutoPilot74SOM.Register();
            AutoPilot76COSMBASE.Register();
            AutoPilot74REGRAS.Register();
            AutoPilot74PAREDE.Register();
            AutoPilot76SUPER.Register();
            AutoPilot76CHAPEU.Register();
            AutoPilot76COSTAS.Register();
            AutoPilot77CINTURA2.Register();
            AutoPilot77PEITO.Register();
            AutoPilot76EFEITO.Register();
            AutoPilot76TRAJE.Register();
            AutoPilot77SISTEMA.Register();
            AutoPilot76CORPO.Register();
            AutoPilot77SILHUETA.Register();
            AutoPilot80REGRAS.Register();
            AutoPilot80PEDIDOS.Register();
            AutoPilot80ITENS.Register();
            AutoPilot80VEICULOS.Register();
            AutoPilot80MARCAS.Register();
            AutoPilot80CARGA.Register();
            AutoPilot80ESTRADA.Register();
            AutoPilot80CORPO.Register();
            AutoPilot80CENA.Register();
            AutoPilot80HISTORIA.Register();
            AutoPilot80GALEAO.Register();
            AutoPilot80CERVO.Register();
            AutoPilot80ALICERCE.Register();
            AutoPilot80MUNDO.Register();
            AutoPilot80MAPA.Register();
            AutoPilot80CIDADELA.Register();
            AutoPilot81VISITA.Register();
            AutoPilot83ILHA.Register();
            AutoPilot83CIVICO.Register();
            AutoPilot83PORTO.Register();
            AutoPilot83FOTO.Register();
            AutoPilot82PASSAGEM.Register();
            AutoPilot82AGUA.Register();
            AutoPilot82TREME.Register();
            AutoPilot83PRENDE.Register();
            AutoPilot83CHUVA.Register();
            AutoPilot81ANDA.Register();
            AutoPilot80CASTELOS.Register();
            AutoPilot80VILA.Register();
            AutoPilot80FLORA.Register();
            AutoPilot80NADIR.Register();
            AutoPilot80OLHOS.Register();
            AutoPilot80A_KIT.Register();
            AutoPilot80REI.Register();
            AutoPilot80DRAGAO.Register();
            AutoPilot80MEDUSA.Register();
            AutoPilot80FORTALEZA.Register();
            AutoPilot80OCOS.Register();
            AutoPilot80BICHOS.Register();
            AutoPilot80NADIRBICHOS.Register();
            AutoPilot80LAMINAS.Register();
            AutoPilot80MAGIA.Register();
            AutoPilot80RELIQUIAS.Register();
            AutoPilot80SAQUE.Register();
            AutoPilot80SONS.Register();
            AutoPilot80FILME.Register();
            AutoPilot80ROCHA.Register();
            AutoPilot87CAPANGAS.Register();
            AutoPilot85CARGA.Register();
            AutoPilot89OCEANO.Register();
            AutoPilot89FUNDO.Register();
            AutoPilot89COZINHA.Register();
            AutoPilot89ROCA.Register();
            AutoPilot.RegisterMode("zona71Som", (pilot, player, t) => { if (t > 1f && pilot.Once("zona71Som")) pilot.StartCoroutine(Hear(pilot, player)); });
        }

        static void Check(AutoPilot pilot, bool ok, string text) => AutoPilot7ZONAS.Check(pilot, ok, text);

        static Vector3 Home()
        {
            DeadzoneSet set = Deadzone.set;
            return Deadzone.World(set.entries.Length > 0 ? set.entries[0].position : new Vector3(0f, 0f, DeadzoneGround.flat));
        }

        static IEnumerator Stand(PlayerAgent player, Vector3 feet, float seconds)
        {
            player.ServerTeleport(feet + Vector3.up * 0.15f, 0f);
            yield return new WaitForSeconds(seconds);
        }

        static bool Shut(DeadzoneSet set, Vector3 place)
        {
            foreach (DeadzoneSet.Spot spot in set.doors) if (Vector3.Distance(Deadzone.World(spot.position), place) < 6.5f) return true;
            foreach (PoiDoorway door in Game.pois.doorways) if (Vector3.Distance(door.position, place) < 5.5f) return true;
            return false;
        }

        public static IEnumerator Reach(AutoPilot pilot, PlayerAgent player)
        {
            DeadzoneSet set = Deadzone.set;
            EnemyNav nav = Game.enemies.nav;
            var goals = new List<(string name, Vector3 point, int size)>();
            foreach (DeadzoneSet.Spot spot in set.rooms) goals.Add(("sala " + spot.kind, spot.position, Mathf.RoundToInt(Mathf.Min(spot.size.x, spot.size.z) * 40f)));
            foreach (DeadzoneSet.Spot spot in set.dens) goals.Add(("toca " + spot.kind, spot.position, 0));
            foreach (DeadzoneSet.Spot spot in set.lairs) goals.Add(("covil " + spot.kind, spot.position, 0));
            foreach (DeadzoneSet.Spot spot in set.cleans) goals.Add(("limpo " + spot.kind, spot.position, 0));
            foreach (DeadzoneSet.Spot spot in set.entries) goals.Add(("entrada " + spot.kind, spot.position, 0));
            foreach (DeadzoneSet.Spot spot in set.cards) goals.Add(("cartao " + spot.kind, spot.position, 0));
            foreach (DeadzoneSet.Spot spot in set.doors) goals.Add(("frente da porta " + spot.kind, spot.position + Quaternion.Euler(0f, spot.yaw, 0f) * Vector3.forward, 0));
            foreach (DeadzoneSet.Spot spot in set.crates) if (!spot.kind.StartsWith("secreto")) goals.Add(("caixa " + spot.kind, spot.position, 0));
            Vector3 home = Home();
            Vector3 middle = Deadzone.World(set.rooms.Length > 0 ? set.rooms[0].position : Vector3.zero);
            nav.opensWards = true;
            nav.Clear();
            yield return Stand(player, middle, 2f);
            for (float until = Time.time + 60f; Time.time < until && (!nav.idle || !nav.Ready(home, 0));) yield return null;
            var corners = new Vector3[256];
            int reached = 0;
            var lost = new StringBuilder();
            var landed = new List<Vector3> { home };
            var waiting = new List<(string name, Vector3 local, float end, float near)>();
            foreach ((string name, Vector3 local, int size) in goals) waiting.Add((name, local, 99f, Mathf.Max(1.6f, size * 0.01f)));
            int direct = 0;
            for (int round = 0; round < 6 && waiting.Count > 0; round++)
            {
                int before = waiting.Count;
                for (int i = waiting.Count - 1; i >= 0; i--)
                {
                    Vector3 point = Deadzone.World(waiting[i].local);
                    landed.Sort((a, b) => (a - point).sqrMagnitude.CompareTo((b - point).sqrMagnitude));
                    float best = waiting[i].end;
                    for (int from = 0; from < Mathf.Min(6, landed.Count) && best >= waiting[i].near; from++)
                    {
                        NavRoute route = NavRoute.Busy;
                        int count = 0;
                        for (int attempt = 0; attempt < 14 && route == NavRoute.Busy; attempt++)
                        {
                            route = nav.FindRoute(round == 0 ? home : landed[from], point, 0, corners, out count);
                            yield return null;
                        }
                        if (count > 0)
                        {
                            Vector3 gap = corners[count - 1] - point;
                            best = Mathf.Min(best, Mathf.Abs(gap.y) < 2.2f ? new Vector2(gap.x, gap.z).magnitude : gap.magnitude);
                        }
                        if (round == 0) break;
                    }
                    if (best < waiting[i].near)
                    {
                        reached++;
                        landed.Add(point);
                        waiting.RemoveAt(i);
                    }
                    else waiting[i] = (waiting[i].name, waiting[i].local, best, waiting[i].near);
                }
                if (round == 0) direct = reached;
                else if (waiting.Count == before) break;
            }
            int shut = waiting.RemoveAll(goal => Shut(set, Deadzone.World(goal.local)));
            reached += shut;
            foreach ((string name, Vector3 local, float end, float near) in waiting) lost.Append(' ').Append(name).Append(' ').Append(local.ToString("0.0")).Append(" falta ").Append(end.ToString("0.0")).Append(';');
            nav.opensWards = false;
            nav.Clear();
            Check(pilot, reached == goals.Count && goals.Count > 0, $"complexo {set.title}: alcançados {reached} de {goals.Count}, {direct} direto da entrada, {shut} atrás de porta trancada e os outros por etapas{lost}");
        }

        static IEnumerator Rules(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            DeadzoneSet set = Deadzone.set;
            TerrainGenerator terrain = Game.terrain;
            Check(pilot, set != null && Mathf.Approximately(Deadzone.radius, 94f) && terrain.deadzoneDistricts.Count == 4, $"raio {Deadzone.radius}, lugares {terrain.deadzoneDistricts.Count}, trilhas {terrain.deadzonePaths.Count}, portas {set.doors.Length}, cartões {set.cards.Length}, documentos {set.documents.Length}, áreas {set.areas.Length}, centro {Deadzone.center.y:0.0} m acima do mar");
            float roughest = 0f;
            for (int i = 0; i < 72; i++)
            {
                Vector3 local = Quaternion.Euler(0f, i * 5f, 0f) * Vector3.forward * (30f + i % 4 * 8f);
                if (Dug(set, local)) continue;
                Vector3 point = Deadzone.World(local);
                roughest = Mathf.Max(roughest, Mathf.Abs(terrain.GetHeight(point.x, point.z) - Deadzone.center.y));
            }
            Check(pilot, roughest < 0.35f, $"chão do disco plano, maior diferença {roughest:0.00} m");
            DeadzoneSet.Spot lowest = set.dens[0];
            foreach (DeadzoneSet.Spot den in set.dens) if (den.position.y < lowest.position.y) lowest = den;
            Vector3 deep = Deadzone.World(lowest.position);
            yield return Stand(player, deep, 2.5f);
            Vector3 feet = player.transform.position;
            Check(pilot, !player.motor.isSwimming && !player.motor.isInWater && Mathf.Abs(feet.y - deep.y) < 0.5f, $"no fundo a {feet.y - terrain.seaLevel:0.0} m do mar: nadando {player.motor.isSwimming}, molhado {player.motor.isInWater}, afundou {feet.y - deep.y:0.00}");
            Check(pilot, Deadzone.Exposure01(feet) > 0.9f && Deadzone.Irradiates(feet), $"radiação no fundo {Deadzone.Exposure01(feet):0.00}");
            foreach (DeadzoneSet.Spot clean in set.cleans)
            {
                yield return Stand(player, Deadzone.World(clean.position), 0.6f);
                Vector3 inside = player.transform.position;
                Vector3 outside = Deadzone.World(clean.position + Quaternion.Euler(0f, clean.yaw, 0f) * new Vector3(clean.size.x * 0.5f + 0.6f, 0f, 0f));
                Check(pilot, Deadzone.Exposure01(inside) == 0f && !Deadzone.Irradiates(inside) && Deadzone.Exposure01(outside) > 0.5f, $"sala limpa {clean.kind}: dentro {Deadzone.Exposure01(inside):0.00}, fora {Deadzone.Exposure01(outside):0.00}");
            }
            yield return Seals(pilot, player);
            yield return Beasts(pilot, player);
            yield return Loot(pilot);
            pilot.Note("resultado zona71 terminado");
            pilot.Leave();
        }

        static bool Dug(DeadzoneSet set, Vector3 local)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector3 near = local + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 3.6f;
                if (set.ReliefAt(near.x, near.z) < 0f) return true;
            }
            return set.ReliefAt(local.x, local.z) < 0f;
        }

        static IEnumerator Hear(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(3f);
            player.vitals.godMode = true;
            var air = Deadzone.set.GetComponent<DeadzoneAtmosphere>();
            int most = 0;
            int silent = 0;
            var text = new StringBuilder();
            foreach (Deadzone.Shelter shelter in Deadzone.shelters)
            {
                foreach (DeadzoneSet.Spot hum in shelter.set.hums)
                {
                    yield return Stand(player, shelter.World(hum.position), 1.6f);
                    most = Mathf.Max(most, air.voiceCount);
                    bool playing = false;
                    foreach (SoundLoop loop in shelter.set.GetComponentsInChildren<SoundLoop>()) if (loop.isPlaying && loop.output != null && loop.output.isPlaying && loop.sound.ToString() == hum.kind) playing = true;
                    if (!playing) silent++;
                    if (!playing) text.Append(' ').Append(hum.kind).Append(' ').Append(hum.position.ToString("0.0")).Append(';');
                }
            }
            Check(pilot, air.humCount > 0 && silent == 0 && most <= 5, $"sons de ambiente {air.humCount}, mudos {silent}{text}, vozes ao mesmo tempo {most}");
            yield return Stand(player, Deadzone.World(new Vector3(0f, 0f, Deadzone.radius + 60f)), 3f);
            Check(pilot, air.voiceCount == 0, $"longe da zona: vozes {air.voiceCount}");
            pilot.Leave();
        }

        static IEnumerator Seals(AutoPilot pilot, PlayerAgent player)
        {
            WorldDoor seal = null;
            for (int i = 0; i < Game.pois.doorways.Count && seal == null; i++) if (Game.pois.doorways[i].airtight) seal = Game.pois.DoorAt(i);
            Check(pilot, seal != null && seal.leafCount == 2, "porta vedada colocada com duas folhas");
            if (seal == null) yield break;
            Vector3 way = seal.doorway.rotation * Vector3.forward;
            yield return Stand(player, seal.doorway.position + way * 1.3f, 0.6f);
            bool toggled = WorldDoors.instance.ServerToggle(seal.id, player);
            yield return new WaitForSeconds(1f);
            bool open = seal.isOpen;
            yield return new WaitForSeconds(3.5f);
            bool waits = seal.isOpen;
            yield return Stand(player, seal.doorway.position + way * 7f, 5f);
            Check(pilot, toggled && open && waits && !seal.isOpen, $"porta vedada: abriu {open}, espera quem está no vão {waits}, fechou sozinha {!seal.isOpen}");
        }

        static IEnumerator Beasts(AutoPilot pilot, PlayerAgent player)
        {
            DeadzoneHorde horde = null;
            foreach (EnemyCamp camp in Object.FindObjectsByType<EnemyCamp>()) if (camp is DeadzoneHorde found) horde = found;
            Check(pilot, horde != null && horde.seatCount > 0, $"criaturas previstas {(horde != null ? horde.seatCount : 0)}");
            if (horde == null) yield break;
            Vector3 home = Home();
            yield return Stand(player, home, 9f);
            int near = horde.awakeCount;
            DeadzoneHorde.Seat victim = null;
            foreach (DeadzoneHorde.Seat seat in horde.places) if (victim == null && seat.placed) victim = seat;
            Check(pilot, near > 0 && victim != null, $"acordadas perto da entrada {near}");
            if (victim == null) yield break;
            int airborne = 0;
            var strays = new StringBuilder();
            foreach (DeadzoneHorde.Seat seat in horde.places)
            {
                if (!seat.placed || Mathf.Abs(seat.enemy.transform.position.y - seat.den.y) <= 1.5f) continue;
                bool floor = Physics.Raycast(seat.enemy.transform.position + Vector3.up * 0.7f, Vector3.down, 1.8f, Layers.groundMask, QueryTriggerInteraction.Ignore);
                if (!floor) airborne++;
                strays.Append(' ').Append(seat.enemyId).Append(" de ").Append(Deadzone.Local(seat.den).ToString("0.0")).Append(" para ").Append(Deadzone.Local(seat.enemy.transform.position).ToString("0.0")).Append(seat.enemy.target != null ? " caçando" : " solta").Append(floor ? " no chão;" : " no ar;");
            }
            Check(pilot, airborne == 0, $"criaturas sem chão {airborne}, em outro andar:{strays}");
            victim.enemy.ServerKill();
            yield return new WaitForSeconds(12f);
            Check(pilot, victim.cleared && !victim.placed, $"lugar limpo continua limpo com jogador na zona: {victim.enemyId}");
            yield return Stand(player, Deadzone.World(new Vector3(0f, 0f, Deadzone.radius + 90f)), 4f);
            for (float until = Time.time + 12f; Time.time < until && horde.awakeCount > 0;) yield return null;
            Check(pilot, horde.awakeCount == 0 && victim.cleared, $"longe da zona: acordadas {horde.awakeCount}");
        }

        static IEnumerator Loot(AutoPilot pilot)
        {
            var text = new StringBuilder();
            int secret = 0;
            foreach (PoiCrateSpot spot in Game.pois.crateSpots)
            {
                if (spot.table == null || !spot.table.StartsWith(PoiDeadZone.secretTable)) continue;
                secret++;
                text.Append(' ').Append(spot.table.Substring(PoiDeadZone.secretTable.Length)).Append('=').Append(Game.pois.CrateTableId(spot));
            }
            Check(pilot, secret >= 6, $"caixas secretas {secret}:{text}");
            yield return null;
        }

        static IEnumerator Share(AutoPilot pilot, PlayerAgent player)
        {
            yield return new WaitForSeconds(4f);
            int mark = 17;
            foreach (DeadzoneDistrict place in Game.terrain.deadzoneDistricts) mark = WorldNoise.Combine(WorldNoise.Combine(mark, place.host * 31 + Mathf.RoundToInt(place.yaw)), Mathf.RoundToInt(place.position.x * 10f) * 7919 + Mathf.RoundToInt(place.position.z * 10f));
            float sum = 0f;
            for (int i = 0; i < 400; i++)
            {
                Vector3 point = Deadzone.World(new Vector3(i % 20 * 9.4f - 89f, 0f, i / 20 * 9.4f - 89f));
                sum += Game.terrain.GetHeight(point.x, point.z);
            }
            pilot.Note($"REDE servidor={Game.isServer} raio={Deadzone.radius} lugares={Deadzone.shelters.Count} portas={Game.pois.doorways.Count} caixas={Game.pois.crateSpots.Count} chao={sum:0.000} marca={mark}");
        }

        public static IEnumerator Tour(AutoPilot pilot, PlayerAgent player)
        {
            DeadzoneSet set = Deadzone.set;
            for (int i = 0; i < set.entries.Length; i++)
            {
                DeadzoneSet.Spot entry = set.entries[i];
                Vector3 way = Quaternion.Euler(0f, entry.yaw, 0f) * Vector3.forward;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "c0_entrada" + i, AutoPilot7ZONAS.Above(Deadzone.World(entry.position + way * 16f), 1.7f), Deadzone.World(entry.position + Vector3.up * 2.4f), 1.6f);
            }
            for (int i = 0; i < set.views.Length; i++)
            {
                DeadzoneSet.Spot view = set.views[i];
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "c1_vista" + i.ToString("00") + "_" + view.kind, Deadzone.World(view.position), Deadzone.World(view.position + Quaternion.Euler(0f, view.yaw, 0f) * Vector3.forward * 4f), 0.8f);
            }
            for (int i = 0; i < set.areas.Length; i++)
            {
                DeadzoneSet.Area area = set.areas[i];
                Quaternion turn = Quaternion.Euler(0f, area.yaw, 0f);
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector3 eye = area.position + turn * new Vector3(area.size.x * 0.42f * side, 1.65f, area.size.z * 0.42f * side);
                    Vector3 aim = area.position + turn * new Vector3(area.size.x * -0.3f * side, Mathf.Min(1.4f, area.size.y * 0.4f), area.size.z * -0.3f * side);
                    yield return AutoPilot7ZONAS.Gaze(pilot, player, "c2_area" + i.ToString("00") + "_" + area.name + (side < 0 ? "_a" : "_b"), Deadzone.World(eye), Deadzone.World(aim), 0.7f);
                }
            }
        }
    }
}
