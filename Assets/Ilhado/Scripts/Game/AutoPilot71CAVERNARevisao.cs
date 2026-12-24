using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        sealed class DrillCase
        {
            public CaveLayout cave;
            public Vector3 floor;
            public MoleRoute route;
            public MoleWreck wreck;
            public int arches;
            public int camp;
            public int stones;
        }

        static void RegisterMoleReview()
        {
            Mode("cvRevisao", MoleReview);
            Mode("cvRevFotos", MoleReviewPhotos);
            Mode("cvRevRede", MoleReviewNet);
            AutoPilot.ShareMode("cvRevRede");
            Mode("cvRevFinal", MoleReviewLast);
            AutoPilot.ShareMode("cvRevFinal");
        }

        static List<CaveProp> PlannedProps(MoleWreck wreck)
        {
            const BindingFlags secret = BindingFlags.Instance | BindingFlags.NonPublic;
            var list = new List<CaveProp>();
            foreach (object hit in (IEnumerable)typeof(MoleWreck).GetField("ahead", secret).GetValue(wreck)) list.Add((CaveProp)hit.GetType().GetField("prop").GetValue(hit));
            return list;
        }

        static List<DrillCase> DrillCases()
        {
            var cases = new List<DrillCase>();
            TerrainGenerator terrain = Game.terrain;
            foreach (CaveLayout cave in terrain.caves)
            {
                DrillCase best = null;
                foreach (CaveProp prop in terrain.CavePropsOf(cave))
                {
                    if (prop.kind != CavePropKind.Wood) continue;
                    for (int k = 0; k < 5; k++)
                    {
                        Vector3 spot = prop.bounds.center + (k == 0 ? Vector3.zero : Quaternion.Euler(0f, k * 90f, 0f) * Vector3.forward * 4f);
                        if (drill.Survey(spot, cave.mouths[0].position, out Vector3 floor, out CaveLayout owner, out MoleRoute route) != null || owner != cave) continue;
                        MoleData mole = MoleScout.Mark(0, cave, floor, route);
                        var item = new DrillCase { cave = cave, floor = floor, route = route, wreck = new MoleWreck(mole, new MolePath(mole)) };
                        foreach (CaveProp piece in PlannedProps(item.wreck))
                        {
                            if (piece.kind != CavePropKind.Wood) item.stones++;
                            else if ((piece.to - piece.from).sqrMagnitude > 1f) item.arches++;
                            else item.camp++;
                        }
                        if (best == null || item.arches * 3 + item.camp > best.arches * 3 + best.camp) best = item;
                    }
                }
                if (best == null)
                {
                    int index = 0;
                    while (terrain.caves[index] != cave) index++;
                    MoleSite site = SiteOf(index, false);
                    if (MoleScout.Find(cave, site.center, site.gate, out MoleRoute route)) best = new DrillCase { cave = cave, floor = site.center, route = route };
                }
                if (best != null) cases.Add(best);
            }
            return cases.OrderByDescending(item => item.arches * 3 + item.camp).ToList();
        }

        static void Skip(int seed, float age)
        {
            for (int i = 0; i < drill.moles.Count; i++)
            {
                MoleData mole = drill.moles[i];
                if (mole.seed != seed) continue;
                mole.time = drill.clock - age;
                drill.moles[i] = mole;
            }
        }

        static MoleShow ShowOfSeed(int seed) => drill.visible.FirstOrDefault(show => show.mole.seed == seed);

        static long Print(CaveLayout cave)
        {
            long sum = 17;
            foreach (CaveProp prop in Game.terrain.CavePropsOf(cave))
            {
                foreach (Mesh mesh in prop.spans.Select(span => span.mesh).Distinct())
                {
                    if (!printed.Add(mesh)) continue;
                    foreach (int index in mesh.triangles) sum = sum * 31 + index;
                }
            }
            printed.Clear();
            return sum;
        }

        static readonly HashSet<Mesh> printed = new HashSet<Mesh>();

        static bool Gone(CaveProp prop) => prop.isBroken && prop.solids.All(solid => solid == null || !solid.enabled) && prop.parts.All(part => part == null || !part.activeSelf);

        static void SurfaceReach()
        {
            TerrainGenerator terrain = Game.terrain;
            int tried = 0;
            int hits = 0;
            float farthest = 0f;
            float thinnest = float.MaxValue;
            foreach (CaveLayout cave in terrain.caves)
            {
                for (float x = cave.minX; x <= cave.maxX; x += 3.1f)
                {
                    for (float z = cave.minZ; z <= cave.maxZ; z += 3.1f)
                    {
                        if (!terrain.IsCaveFootprint(x, z)) continue;
                        if (!MoleScout.Settle(new Vector3(x, terrain.GetHeight(x, z) + 0.2f, z), out Vector3 floor, out CaveLayout owner) || owner != cave || MoleScout.Blocked(floor, cave) != null) continue;
                        Vector3 center = floor + Vector3.up * MoleRig.radius;
                        thinnest = Mathf.Min(thinnest, terrain.SurfaceHeight(floor.x, floor.z) - cave.Ceiling(floor.x, floor.y, floor.z, 16f));
                        for (int i = -4; i <= 4; i++)
                        {
                            for (int k = -4; k <= 4; k++)
                            {
                                var top = new Vector3(floor.x + i * 3f, 0f, floor.z + k * 3f);
                                top.y = terrain.SurfaceHeight(top.x, top.z) + 1.2f;
                                if (terrain.IsInsideCave(top)) continue;
                                tried++;
                                if (drill.SiegeShare(center, top) <= 0.05f) continue;
                                hits++;
                                farthest = Mathf.Max(farthest, cave.mouths.Min(mouth => Vector3.Distance(mouth.position, top)));
                            }
                        }
                    }
                }
            }
            Check(farthest < 11f, $"base na superfície: {hits} de {tried} pontos ao alcance da explosão, o mais longe de uma entrada a {farthest:0.0} m; teto mais fino {thinnest:0.0} m");
        }

        static void ZoneRefusals()
        {
            TerrainGenerator terrain = Game.terrain;
            float nearest = float.MaxValue;
            foreach (CaveLayout cave in terrain.caves)
            {
                foreach (CaveChamber chamber in cave.chambers) nearest = Mathf.Min(nearest, -Deadzone.Depth(chamber.center));
                foreach (CaveMouth mouth in cave.mouths) nearest = Mathf.Min(nearest, -Deadzone.Depth(mouth.position));
            }
            int rooms = 0;
            int accepted = 0;
            foreach (Deadzone.Shelter shelter in Deadzone.shelters)
            {
                for (float x = -60f; x <= 60f; x += 3f)
                {
                    for (float z = -60f; z <= 60f; z += 3f)
                    {
                        for (float y = -18f; y <= 8f; y += 2f)
                        {
                            Vector3 spot = shelter.World(new Vector3(x, y, z));
                            bool clean = Deadzone.Clean(spot);
                            if (!clean && (Mathf.Abs(x) + Mathf.Abs(z)) % 9f > 0.1f) continue;
                            if (clean) rooms++;
                            if (drill.Survey(spot, spot, out _, out _, out _) == null) accepted++;
                        }
                    }
                }
            }
            Check(Deadzone.exists && accepted == 0 && rooms > 0, $"Zona Morta: {accepted} alvos aceitos dentro dela, {rooms} pontos em salas limpas testados; caverna mais perto a {nearest:0} m da borda");
        }

        static IEnumerator MoleReview()
        {
            SetClock(false, 0.4f);
            TerrainGenerator terrain = Game.terrain;
            foreach (CaveLayout cave in terrain.caves)
            {
                IReadOnlyList<CaveProp> props = terrain.CavePropsOf(cave);
                pilot.Note($"{cave.name}: {props.Count} enfeites, madeira {props.Count(prop => prop.kind == CavePropKind.Wood)}, pedra {props.Count(prop => prop.kind == CavePropKind.Stone)}, cristal {props.Count(prop => prop.kind == CavePropKind.Crystal)}, sem malha {props.Count(prop => prop.spans.Count == 0)}");
            }
            yield return MoleSurvey();
            SurfaceReach();
            ZoneRefusals();
            List<DrillCase> cases = DrillCases();
            foreach (DrillCase item in cases) pilot.Note($"alvo em {item.cave.name}: {item.arches} arcos, {item.camp} peças de acampamento, {item.stones} pedras e cristais no caminho");
            yield return MoleCrowd(cases);
            yield return MoleReopen(cases);
        }

        static IEnumerator MoleCrowd(List<DrillCase> cases)
        {
            TerrainGenerator terrain = Game.terrain;
            DrillCase first = cases[0];
            DrillCase second = cases[1];
            long[] prints = { Print(first.cave), Print(second.cave) };
            yield return Descend(first.cave.mouths[0].position);
            MoleData a = drill.ServerLaunch(player.OwnerClientId, first.cave, first.floor, first.route);
            MoleData b = drill.ServerLaunch(player.OwnerClientId, second.cave, second.floor, second.route);
            Check(drill.Busy(first.cave) != null && drill.Busy(second.cave) != null, "segunda na mesma caverna recusada: " + drill.Busy(first.cave));
            Check(cases.Count < 3 || drill.Busy(cases[2].cave) == null, "terceira caverna ainda aceita");
            MolePath road = drill.PathOf(a);
            MolePath other = drill.PathOf(b);
            Game.world.pvp.Value = false;
            var bases = new List<StructurePiece>();
            for (int i = 0; i < 2; i++)
            {
                Vector3 spot = other.At(Mathf.Max(3f, other.run - 1.5f - i * 1.2f)) - Vector3.up * MoleRig.radius * b.scale;
                StructurePiece wall = Game.building.ServerSpawnFor(PieceOf(PieceKind.Wall, BuildTier.Metal), spot, Quaternion.LookRotation(other.direction), player);
                if (i == 1)
                {
                    wall.ownerName.Value = "Rival";
                    wall.groupId.Value = 77;
                }
                bases.Add(wall);
            }
            Vector3 feet = Vector3.up * (MoleRig.radius * a.scale - 0.1f);
            Vehicle car = VehicleSystem.instance.ServerSpawnAdmin("carro", player.transform) ?? VehicleSystem.instance.ServerSpawnAdmin("jipe", player.transform);
            StructurePiece sentry = Game.building.ServerSpawnFor(Game.data.buildCatalog.Find(Defenses.sentryId), road.At(road.run * 0.55f) - feet, Quaternion.identity, player);
            while (drill.clock - a.time < 17.5f) yield return null;
            Enemy beast = Game.enemies.ServerSpawn("gosma", road.At(4f) - feet, 1f);
            if (car != null)
            {
                Vector3 place = road.At(Mathf.Min(road.run, 7f)) - feet + Vector3.up * 0.3f;
                Quaternion turn = Quaternion.LookRotation(Vector3.Cross(Vector3.up, road.direction));
                if (car.TryGetComponent(out Rigidbody body))
                {
                    body.position = place;
                    body.rotation = turn;
                    body.linearVelocity = Vector3.zero;
                }
                car.transform.SetPositionAndRotation(place, turn);
            }
            player.vitals.godMode = true;
            yield return Descend(road.At(0.9f) - feet);
            Vector3 stood = player.transform.position;
            pilot.Note($"jogador a {Vector3.Distance(stood, road.start):0.0} m do rombo, carro {(car != null ? car.kind : "nenhum")}");
            int stuck = 0;
            int inside = 0;
            float longest = 0f;
            float since = -1f;
            float endA = MolePlan.BlastAt(road.run);
            float endB = MolePlan.BlastAt(other.run);
            bool carHit = false;
            while (drill.clock - a.time < endA - 0.1f)
            {
                Vector3 chest = player.transform.position + Vector3.up;
                bool buried = !terrain.IsInsideCave(chest);
                if (buried) stuck++;
                MoleShow show = ShowOfSeed(a.seed);
                bool swallowed = false;
                if (show != null && show.rig != null && show.phase.state > MoleState.Bore) swallowed = show.rig.segments.Any(segment => segment.root.gameObject.activeSelf && Vector3.Distance(segment.root.position, chest) < 1.1f);
                if (swallowed)
                {
                    inside++;
                    if (since < 0f) since = Time.time;
                    longest = Mathf.Max(longest, Time.time - since);
                }
                else since = -1f;
                carHit |= car == null || !car.isAlive;
                yield return null;
            }
            Check(stuck == 0, $"jogador na frente do rombo não entra na rocha: {stuck} quadros fora da caverna, {inside} dentro da máquina, maior sequência {longest:0.00} s, empurrado {Vector3.Distance(stood, player.transform.position):0.0} m");
            while (drill.clock - Mathf.Min(a.time + 0f, b.time) < Mathf.Max(endA, endB) + 1.2f) yield return null;
            Check(beast == null || !beast.isAlive, "criatura na frente do rombo morre");
            Check(sentry == null || !sentry.isAlive, "sentinela no caminho é esmagada");
            Check(carHit || car == null || !car.isAlive, "veículo no caminho é destruído");
            Check(bases[0] == null || !bases[0].isAlive, "sem PvP: a própria parede cai");
            Check(bases[1] != null && bases[1].isAlive, "sem PvP: a parede de rival fica");
            Game.world.pvp.Value = true;
            foreach (MoleData mole in new[] { a, b })
            {
                MoleShow show = ShowOfSeed(mole.seed);
                Check(show != null && show.wreckage != null && show.wreckage.brokenCount >= show.wreckage.expected && show.wreckage.pieces.All(Gone), $"enfeites do caminho quebrados sem colisor: {show?.wreckage?.brokenCount} de {show?.wreckage?.expected} esperados, {show?.wreckage?.crateCount} caixas");
            }
            while (drill.clock - a.time < Mathf.Max(endA, endB) + 16f) yield return null;
            int voices = Object.FindObjectsByType<MoleSound>(FindObjectsInactive.Exclude).Length;
            int lamps = drill.visible.Sum(show => (show.rig != null ? 1 : 0) + (show.blast != null ? 1 : 0));
            int burning = drill.visible.Where(show => show.breach != null).Sum(show => show.breach.GetComponentsInChildren<Light>().Count(light => light.enabled && light.intensity > 0.05f));
            Check(voices == 0 && lamps == 0 && burning == 0 && MoleTremor.At(road.end) < 0.01f, $"16 s depois: {voices} vozes, {lamps} máquinas ou explosões, {burning} luzes, tremor {MoleTremor.At(road.end):0.000}");
            foreach (StructurePiece wall in bases)
            {
                if (wall != null && wall.IsSpawned) wall.NetworkObject.Despawn(true);
            }
            if (car != null && car.IsSpawned) car.NetworkObject.Despawn(true);
            Vector3 stay = ShowOfSeed(a.seed).wreckage.pieces.First(piece => piece.kind != CavePropKind.Pebble).bounds.center;
            yield return Descend(new Vector3(stay.x, terrain.GetHeight(stay.x, stay.z), stay.z));
            Skip(a.seed, 2000f);
            Skip(b.seed, 2000f);
            yield return new WaitForSeconds(3f);
            Check(drill.moles.Count == 0 && drill.visible.Count == 0, "entulho some no fim do prazo");
            int waiting = terrain.CavePropsOf(first.cave).Count(prop => prop.isBroken);
            Check(waiting > 0 && waiting < 6, $"enfeite espera o jogador sair de cima: {waiting} esperando");
            yield return Descend(first.cave.mouths[0].position);
            yield return new WaitForSeconds(3f);
            Check(Print(first.cave) == prints[0] && Print(second.cave) == prints[1], "enfeites voltam iguais nas duas cavernas");
            Check(terrain.caves.All(cave => terrain.CavePropsOf(cave).All(prop => !prop.isBroken && prop.solids.All(solid => solid.enabled) && prop.parts.All(part => part.activeSelf))), "todos com colisor e luz de volta");
            player.vitals.godMode = false;
            a = drill.ServerLaunch(player.OwnerClientId, first.cave, first.floor, first.route);
            Skip(a.seed, 18f);
            yield return Descend(road.At(1.2f) - feet);
            float begin = Time.time;
            while (player.isAlive && Time.time - begin < 14f) yield return null;
            Check(!player.isAlive, $"sem proteção, quem fica na frente do rombo morre em {Time.time - begin:0.0} s");
            Skip(a.seed, 2000f);
            yield return new WaitForSeconds(1f);
            Game.session.RespawnPlayer(player, false);
            yield return new WaitForSeconds(1f);
        }

        static IEnumerator MoleReopen(List<DrillCase> cases)
        {
            player.vitals.godMode = true;
            ushort item = Game.items.IndexOf(MoleSystem.itemId);
            DrillCase done = cases[0];
            DrillCase coming = cases[1];
            DebugCheats.Give(player, MoleSystem.itemId, 2);
            yield return Descend(coming.cave.mouths[0].position);
            MoleData past = drill.ServerLaunch(player.OwnerClientId, done.cave, done.floor, done.route);
            Skip(past.seed, 200f);
            yield return new WaitForSeconds(1f);
            StructurePiece witness = Game.building.ServerSpawnFor(PieceOf(PieceKind.Wall, BuildTier.Wood), drill.PathOf(past).end - Vector3.up * MoleRig.radius, Quaternion.identity, player);
            int broken = ShowOfSeed(past.seed).wreckage.brokenCount;
            for (byte slot = 0; slot < 9 && !MoleAim.Holds(player.weapon.heldItem); slot++)
            {
                player.inventory.RequestBindHotbarRpc(4, item);
                yield return new WaitForSeconds(0.2f);
                player.inventory.RequestSelectRpc(4);
                yield return new WaitForSeconds(0.6f);
            }
            int before = player.inventory.ServerCount(item);
            Vector3 stand = coming.floor + (coming.cave.mouths[0].position - coming.floor).normalized * 2f;
            yield return Descend(new Vector3(stand.x, coming.floor.y, stand.z));
            string refusal = drill.ServerCall(player, coming.floor);
            yield return new WaitForSeconds(9f);
            Check(refusal == null && drill.moles.Count == 2 && player.inventory.ServerCount(item) == before - 1, $"chamada de verdade: {refusal ?? "aceita"}, marcadores {before} para {player.inventory.ServerCount(item)}");
            string world = Game.save.currentWorldName;
            Game.session.Leave();
            float limit = 40f;
            while ((Game.session.state != SessionState.Menu || Game.localPlayer != null) && (limit -= 0.5f) > 0f) yield return new WaitForSecondsRealtime(0.5f);
            yield return new WaitForSecondsRealtime(2f);
            Check(MoleSystem.instance == null || drill.visible.Count == 0, "no menu não sobra máquina, som nem tremor");
            bool opened = false;
            for (limit = 20f; !opened && limit > 0f; limit -= 1f)
            {
                opened = Game.session.HostLoad(world);
                yield return new WaitForSecondsRealtime(1f);
            }
            limit = 90f;
            while ((Game.localPlayer == null || !Game.worldReady || Game.session.state != SessionState.InGame) && (limit -= 0.5f) > 0f) yield return new WaitForSecondsRealtime(0.5f);
            player = Game.localPlayer;
            Check(opened && player != null, "mundo reaberto do arquivo pelo menu");
            if (player == null) yield break;
            player.vitals.godMode = true;
            yield return new WaitForSeconds(4f);
            Check(player.inventory.ServerCount(item) == before, $"marcador devolvido depois de reabrir: {player.inventory.ServerCount(item)} de {before}");
            MoleShow old = drill.visible.FirstOrDefault();
            Check(drill.moles.Count == 1 && old != null && old.phase.state == MoleState.Gone && old.rig == null, $"só o entulho da que explodiu volta: {drill.moles.Count}");
            Check(old != null && old.wreckage.brokenCount == broken && old.wreckage.pieces.All(Gone), $"enfeites quebrados continuam quebrados: {old?.wreckage.brokenCount} de {broken}");
            bool kept = Game.building.structures.Any(piece => piece != null && piece.isAlive && piece.tier == BuildTier.Wood && Vector3.Distance(piece.transform.position, old.route.end) < 4f);
            Check(kept, "parede erguida depois da explosão não leva dano ao reabrir");
            Check(drill.Busy(cases[0].cave) == null, "caverna livre para outra chamada depois de reabrir");
            const BindingFlags secret = BindingFlags.Instance | BindingFlags.NonPublic;
            ((List<string>)typeof(MoleSystem).GetField("refunds", secret).GetValue(drill)).Add("Nome Velho");
            typeof(SaveSystem).GetMethod("ServerRename", secret).Invoke(Game.save, new object[] { "Nome Velho", player.displayName });
            yield return new WaitForSeconds(3f);
            Check(player.inventory.ServerCount(item) == before + 1, "devolução acompanha quem trocou de apelido");
        }
    }
}
