using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        sealed class MoleSite
        {
            public CaveLayout cave;
            public Vector3 center;
            public Vector3 gate;
            public float room;
        }

        static MoleSite SiteOf(int index, bool tight)
        {
            TerrainGenerator terrain = Game.terrain;
            CaveLayout cave = terrain.caves[index % terrain.caves.Count];
            MoleField field = MoleScout.FieldOf(cave);
            var site = new MoleSite { cave = cave };
            if (tight)
            {
                CaveTunnel tunnel = cave.tunnels[cave.mouths[0].tunnel];
                int at = 0;
                for (int k = 0; k < tunnel.points.Length; k++)
                {
                    if (cave.Depth(tunnel.points[k].x, tunnel.points[k].z) < 15f) at = k;
                }
                site.center = tunnel.points[Mathf.Min(at + 1, tunnel.points.Length - 1)];
            }
            else
            {
                float widest = 0f;
                foreach (CaveChamber chamber in cave.chambers)
                {
                    float room = -field.Gap(chamber.center.x, chamber.center.z);
                    if (room <= widest) continue;
                    widest = room;
                    site.center = chamber.center;
                }
            }
            site.center.y = terrain.GetHeight(site.center.x, site.center.z);
            site.room = -field.Gap(site.center.x, site.center.z);
            float best = float.MaxValue;
            foreach (CaveMouth mouth in cave.mouths)
            {
                float distance = Vector3.Distance(mouth.position, site.center);
                if (distance >= best) continue;
                best = distance;
                site.gate = mouth.position;
            }
            return site;
        }

        static bool Fits(MoleSite site, Quaternion turn, float edge)
        {
            if (site.cave == null) return edge < 5f;
            TerrainGenerator terrain = Game.terrain;
            for (int i = -2; i <= 2; i++)
            {
                for (int side = 0; side < 4; side++)
                {
                    Vector3 spot = site.center + turn * Quaternion.Euler(0f, side * 90f, 0f) * new Vector3(i * 0.5f * edge, 0f, edge);
                    spot.y = terrain.GetHeight(spot.x, spot.z);
                    if (!terrain.IsInsideCave(spot + Vector3.up) || !terrain.IsInsideCave(spot + Vector3.up * 3.4f)) return false;
                }
            }
            return true;
        }

        static List<StructurePiece> Hideout(MoleSite site, BuildTier tier, float strength, bool furnished)
        {
            var pieces = new List<StructurePiece>();
            TerrainGenerator terrain = Game.terrain;
            Vector3 toGate = site.gate - site.center;
            float yaw = Mathf.Round(Mathf.Atan2(toGate.x, toGate.z) * Mathf.Rad2Deg);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            int half = site.room > 2f ? 2 : 0;
            while (half > 0 && !Fits(site, turn, half * 3f + 1.7f)) half--;
            StructurePiece Raise(PieceKind kind, Vector3 offset, float angle)
            {
                BuildPiece piece = PieceOf(kind, tier);
                Vector3 position = site.center + turn * offset;
                StructurePiece built = piece == null ? null : Game.building.ServerSpawnFor(piece, position, turn * Quaternion.Euler(0f, angle, 0f), player);
                if (built == null) return null;
                if (strength > 3600f) built.ServerSetLevel(strength > 6000f ? 2 : 1);
                if (strength > 0f) built.health.Value = strength;
                pieces.Add(built);
                return built;
            }
            float top = float.MinValue;
            for (int x = -half; x <= half; x++)
            {
                for (int z = -half; z <= half; z++)
                {
                    Vector3 spot = site.center + turn * new Vector3(x * 3f, 0f, z * 3f);
                    top = Mathf.Max(top, terrain.GetHeight(spot.x, spot.z) - site.center.y);
                }
            }
            float rise = top + 0.25f;
            for (int x = -half; x <= half; x++)
            {
                for (int z = -half; z <= half; z++)
                {
                    Raise(PieceKind.Foundation, new Vector3(x * 3f, rise, z * 3f), 0f);
                    Raise(PieceKind.Floor, new Vector3(x * 3f, rise + BuildingSystem.storeyHeight, z * 3f), 0f);
                }
            }
            float edge = half * 3f + 1.5f;
            for (int k = -half; k <= half; k++)
            {
                Raise(k == 0 ? PieceKind.Doorway : PieceKind.Wall, new Vector3(k * 3f, rise, edge), 0f);
                Raise(PieceKind.Wall, new Vector3(k * 3f, rise, -edge), 180f);
                Raise(PieceKind.Wall, new Vector3(edge, rise, k * 3f), 90f);
                Raise(PieceKind.Wall, new Vector3(-edge, rise, k * 3f), 270f);
            }
            if (!furnished) return pieces;
            StructurePiece Place(string id, Vector3 offset, float angle)
            {
                BuildPiece piece = Game.data.buildCatalog.Find(id);
                StructurePiece built = piece == null ? null : Game.building.ServerSpawnFor(piece, site.center + turn * offset, turn * Quaternion.Euler(0f, angle, 0f), player);
                if (built != null) pieces.Add(built);
                return built;
            }
            Place("porta_metal", new Vector3(0f, rise, edge), 0f);
            Place("caixa_metal", new Vector3(half * 3f - 0.4f, rise, -half * 3f - 0.4f), 0f);
            Place("cama", new Vector3(-half * 3f, rise, -half * 3f), 0f);
            Place("tocha_chao", new Vector3(half * 3f + 0.9f, rise, half * 3f), 0f);
            Place("tocha_chao", new Vector3(-half * 3f - 0.9f, rise, half * 3f), 0f);
            return pieces;
        }

        static IEnumerator Descend(Vector3 spot, float yaw = 0f)
        {
            player.motor.Teleport(spot + Vector3.up * 0.3f, yaw);
            yield return new WaitForSeconds(0.6f);
        }

        static Vector3 CaveEye(MoleSite site, Vector3 focus, Vector3 wish, float reach)
        {
            Vector3 best = focus + Vector3.up;
            float most = -1f;
            for (int i = 0; i < 40; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 9f, 0f) * Vector3.forward;
                for (float r = 3f; r <= reach; r += 1f)
                {
                    Vector3 spot = focus + way * r;
                    float ground = Game.terrain.GetHeight(spot.x, spot.z);
                    spot.y = ground + 1.7f;
                    if (!Game.terrain.IsInsideCave(spot) || !Game.terrain.IsInsideCave(spot + way * 0.7f)) break;
                    if (Physics.Linecast(spot, focus, Layers.worldMask, QueryTriggerInteraction.Ignore) || Physics.CheckSphere(spot, 0.5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    float value = r + Vector3.Dot(way, wish) * 5f;
                    if (value <= most) continue;
                    most = value;
                    best = spot;
                }
            }
            return best;
        }

        static IEnumerator MolePhotos()
        {
            Check(drill != null && MoleLibrary.instance != null, "sistema e biblioteca prontos");
            if (drill == null) yield break;
            SetClock(false, 0.4f);
            MoleSite site = SiteOf(int.Parse(Option("-cvCave", "0")), HasFlag("-cvTunel"));
            bool bare = HasFlag("-cvVazio");
            List<StructurePiece> pieces = bare ? new List<StructurePiece>() : Hideout(site, BuildTier.Metal, float.Parse(Option("-cvVida", "3500"), CultureInfo.InvariantCulture), true);
            yield return Descend(site.gate);
            yield return new WaitForSeconds(1.5f);
            if (!MoleScout.Find(site.cave, site.center, site.gate, out MoleRoute route))
            {
                Check(false, "sem caminho até o alvo");
                yield break;
            }
            if (HasFlag("-cvTorto"))
            {
                const System.Reflection.BindingFlags secret = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic;
                typeof(MoleScout).GetField("incidenceFloor", secret).SetValue(null, 0.5f);
                var slanted = new object[] { site.cave, site.center, site.gate, null };
                typeof(MoleScout).GetMethod("Seek", secret).Invoke(null, slanted);
                route = (MoleRoute)slanted[3];
            }
            MoleData mole = drill.ServerLaunch(player.OwnerClientId, site.cave, site.center, route);
            MolePath path = drill.PathOf(mole);
            pilot.Note($"{site.cave.name}: folga {site.room:0.0} m, percurso {path.run:0.0} m, tamanho {mole.scale:0.00}, incidência {route.incidence:0.00}, curva {route.turn:0.0}, peças {pieces.Count}");
            Vector3 wall = path.start;
            Vector3 middle = path.At(path.run * 0.5f);
            Vector3 front = CaveEye(site, wall + path.direction * 2.5f, path.direction, 15f);
            Vector3 side = CaveEye(site, middle, Vector3.Cross(Vector3.up, path.direction), 13f);
            Vector3 near = path.end + Vector3.up * 0.6f;
            Vector3 back = CaveEye(site, near, (site.gate - near).normalized, 16f);
            Vector3 outward = Vector3.zero;
            foreach (CaveMouth mouth in site.cave.mouths)
            {
                if (mouth.position == site.gate) outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            }
            Vector3 gate = site.gate + outward * 16f;
            gate.y = Game.terrain.SurfaceHeight(gate.x, gate.z) + 1.9f;
            Vector3 inner = site.gate + Vector3.up * 2.4f;
            yield return Descend(HasFlag("-cvFora") ? gate - Vector3.up * 1.6f : back - Vector3.up * 1.6f);
            yield return Face(HasFlag("-cvFora") ? inner : near);
            string stamps = Option("-cvTimes", "8,15,18,19.5,20.05,20.2,20.4,20.8,21.4,22.4,23.6,25,26.5,28");
            var times = new List<float>();
            foreach (string stamp in stamps.Split(',')) times.Add(float.Parse(stamp, CultureInfo.InvariantCulture));
            float ready = MolePlan.OverloadAt(path.run);
            float end = MolePlan.BlastAt(path.run);
            foreach (float after in new[] { 0.3f, 2f, 3.4f }) times.Add(ready + after);
            foreach (float after in new[] { 0.06f, 0.15f, 0.3f, 0.55f, 0.9f, 1.5f, 2.5f, 4f, 7f, 12f, 20f }) times.Add(end + after);
            times.Sort();
            foreach (float time in times)
            {
                if (time > ready + 3.5f && time < end) continue;
                while (drill.clock - mole.time < time) yield return null;
                yield return new WaitForEndOfFrame();
                string stamp = Mathf.RoundToInt(time * 100f).ToString("0000");
                MolePhase phase = MolePlan.Phase(mole, path.run, time);
                Vector3 head = path.At(Mathf.Max(0f, phase.tip));
                Snap("a_frente_" + stamp, front, Vector3.Lerp(wall, head, 0.5f), 72f);
                Snap("b_lado_" + stamp, side, head, 72f);
                Snap("c_alvo_" + stamp, back, Vector3.Lerp(head, near, 0.4f), 72f);
                Snap("d_boca_" + stamp, gate, inner, 65f);
                if (time > 5f) pilot.Shot("e_jogador_" + stamp);
            }
            Develop();
            int alive = 0;
            foreach (StructurePiece piece in pieces) alive += piece != null && piece.isAlive ? 1 : 0;
            pilot.Note($"de pé no fim: {alive} de {pieces.Count}");
        }

        static IEnumerator MoleSiege()
        {
            Check(drill != null, "sistema pronto");
            if (drill == null) yield break;
            SetClock(false, 0.4f);
            float[] strengths = { 1600f, 3500f, 5250f, 7000f };
            foreach (bool tight in new[] { false, true })
            {
                string place = tight ? "túnel" : "salão";
                var bases = new List<List<StructurePiece>>();
                var runs = new List<MoleData>();
                yield return Descend(SiteOf(0, tight).gate);
                for (int i = 0; i < strengths.Length; i++)
                {
                    MoleSite site = SiteOf(i, tight);
                    List<StructurePiece> pieces = Hideout(site, strengths[i] > 2000f ? BuildTier.Metal : BuildTier.Stone, strengths[i], false);
                    yield return new WaitForSeconds(0.3f);
                    if (!MoleScout.Find(site.cave, site.center, site.gate, out MoleRoute route)) continue;
                    MoleData mole = drill.ServerLaunch(player.OwnerClientId, site.cave, site.center, route);
                    pilot.Note($"{site.cave.name}, {place}: folga {site.room:0.0} m, {pieces.Count} peças, percurso {route.run:0.0} m, tamanho {mole.scale:0.00}");
                    bases.Add(pieces);
                    runs.Add(mole);
                }
                var crushedCounts = new int[runs.Count];
                float last = 0f;
                for (int i = 0; i < runs.Count; i++) last = Mathf.Max(last, runs[i].time + MolePlan.BlastAt(drill.PathOf(runs[i]).run));
                while (drill.clock < last + 1.5f)
                {
                    for (int i = 0; i < runs.Count; i++)
                    {
                        if (drill.clock - runs[i].time > MolePlan.BlastAt(drill.PathOf(runs[i]).run) - 0.1f) continue;
                        int gone = 0;
                        foreach (StructurePiece piece in bases[i]) gone += piece == null || !piece.isAlive ? 1 : 0;
                        crushedCounts[i] = gone;
                    }
                    yield return null;
                }
                for (int i = 0; i < runs.Count; i++)
                {
                    pilot.Note($"{place} vida {strengths[i]:0}: {crushedCounts[i]} de {bases[i].Count} esmagadas antes da explosão");
                    Tally(place + $" vida {strengths[i]:0} no fim", bases[i], strengths[i], out int alive, out float least, out float most);
                    if (strengths[i] < 4900f) Check(alive <= bases[i].Count / 5, $"{place}: base de vida {strengths[i]:0} cai");
                    else Check(alive == bases[i].Count && least * strengths[i] > strengths[i] - drill.siegeDamage - 1f, $"{place}: base de vida {strengths[i]:0} fica de pé e nenhuma peça perde mais de {drill.siegeDamage:0}, a mais ferida tem {least * strengths[i]:0}");
                    Clean(bases[i]);
                }
                drill.moles.Clear();
                yield return new WaitForSeconds(1f);
            }
        }

        static IEnumerator MoleRivals()
        {
            SetClock(false, 0.4f);
            Vector3 center = Clearing(0);
            yield return MovePlayer(center + new Vector3(0f, 0f, -60f));
            foreach (string rival in new[] { "aéreo", "orbital" })
            {
                foreach (float strength in new[] { 3500f, 7000f })
                {
                    var site = new MoleSite { center = center, gate = center + Vector3.forward * 12f, room = 20f };
                    List<StructurePiece> pieces = Hideout(site, BuildTier.Metal, strength, false);
                    yield return new WaitForSeconds(0.3f);
                    if (rival == "aéreo") air.ServerLaunch(player.OwnerClientId, center + Vector3.back * 30f, center);
                    else orbit.ServerLaunch(player.OwnerClientId, center);
                    yield return new WaitForSeconds(rival == "aéreo" ? StrikePlan.lastImpact + 2f : OrbitalPlan.stop + 2f);
                    Tally($"{rival} na mesma base, vida {strength:0}", pieces, strength, out int _, out float _, out float _);
                    Clean(pieces);
                    orbit.strikes.Clear();
                    fires.ServerExtinguishAll();
                    yield return new WaitForSeconds(1f);
                }
            }
        }

        static IEnumerator MoleSentry()
        {
            SetClock(false, 0.4f);
            MoleSite site = SiteOf(int.Parse(Option("-cvCave", "0")), false);
            yield return Descend(site.gate);
            if (!MoleScout.Find(site.cave, site.center, site.gate, out MoleRoute route)) yield break;
            MoleData probe = MoleScout.Mark(99, site.cave, site.center, route);
            var road = new MolePath(probe);
            Vector3 post = CaveEye(site, road.At(3f), Vector3.Cross(Vector3.up, road.direction), 11f);
            post.y = Game.terrain.GetHeight(post.x, post.z);
            Vector3 way = road.At(2f) - post;
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            StructurePiece Set(string id, Vector3 spot)
            {
                spot.y = Game.terrain.GetHeight(spot.x, spot.z);
                return Game.building.ServerSpawnFor(Game.data.buildCatalog.Find(id), spot, Quaternion.Euler(0f, yaw, 0f), player);
            }
            StructurePiece tower = Set(Defenses.sentryId, post);
            StructurePiece power = Set(Defenses.generatorId, post - way.normalized * 1.6f);
            yield return new WaitForSeconds(0.5f);
            power.GetComponent<Generator>().ServerSet(20f, true);
            tower.storage.ServerAdd(new ItemStack(Game.items.IndexOf("fuzil_ak"), 1, 30));
            tower.storage.ServerAdd(new ItemStack(Game.items.IndexOf("municao_762"), 60));
            var sentry = tower.GetComponent<Sentry>();
            yield return new WaitForSeconds(1.5f);
            pilot.Note($"sentinela: {sentry.state}, a {way.magnitude:0.0} m do rombo");
            MoleData mole = drill.ServerLaunch(99, site.cave, site.center, route);
            float full = 0f;
            bool fired = false;
            Vector3 eye = CaveEye(site, road.At(3f), -Vector3.Cross(Vector3.up, road.direction), 12f);
            var stamps = new Queue<float>(new[] { 20.6f, 22f, 24f });
            while (drill.clock - mole.time < MolePlan.BlastAt(route.run) - 0.1f)
            {
                full = Mathf.Max(full, drill.HullOf(mole.seed));
                fired |= sentry != null && sentry.currentTarget is MoleBody && sentry.state == SentryState.Firing;
                if (stamps.Count > 0 && drill.clock - mole.time > stamps.Peek()) Snap("sentinela_" + Mathf.RoundToInt(stamps.Dequeue() * 10f), eye, road.At(3f), 72f);
                yield return null;
            }
            float left = drill.HullOf(mole.seed);
            Check(fired && left < full, $"sentinela inimiga atira na Toupeira: casco {full:0} para {left:0}");
            yield return new WaitForSeconds(2f);
            Check(tower == null || !tower.isAlive, "sentinela cai na explosão mesmo com quem chamou fora do jogo");
        }

        static IEnumerator MoleSeries()
        {
            foreach (string name in Option("-cvSerie", "parar,item,fotos").Split(','))
            {
                pilot.Note("--- " + name);
                if (name == "mapa") yield return MoleSurvey();
                if (name == "cerco") yield return MoleSiege();
                if (name == "fotos") yield return MolePhotos();
                if (name == "rivais") yield return MoleRivals();
                if (name == "sentinela") yield return MoleSentry();
                if (name == "parar") yield return MoleStop();
                if (name == "item") yield return MoleItem();
                if (drill != null) drill.moles.Clear();
                Develop();
                yield return new WaitForSeconds(1f);
            }
        }

        static IEnumerator MoleItem()
        {
            Check(drill != null, "sistema pronto");
            if (drill == null) yield break;
            SetClock(false, 0.4f);
            ushort item = Game.items.IndexOf(MoleSystem.itemId);
            Check(item != 0, "item toupeira existe");
            MoleSite site = SiteOf(int.Parse(Option("-cvCave", "0")), false);
            Vector3 stand = CaveEye(site, site.center + Vector3.up * 0.4f, (site.gate - site.center).normalized, 13f) - Vector3.up * 1.6f;
            yield return Descend(stand);
            Check(drill.ServerCall(player, site.center) != null, "sem o marcador na mão: " + drill.ServerCall(player, site.center));
            DebugCheats.Give(player, MoleSystem.itemId, 2);
            yield return new WaitForSeconds(0.3f);
            if (!MoleAim.Holds(player.weapon.heldItem))
            {
                player.inventory.RequestBindHotbarRpc(4, item);
                yield return new WaitForSeconds(0.2f);
                player.inventory.RequestSelectRpc(4);
                yield return new WaitForSeconds(1f);
            }
            Check(MoleAim.Holds(player.weapon.heldItem), "marcador na mão");
            Vector3 open = Clearing(0);
            yield return MovePlayer(open);
            yield return Face(open + new Vector3(0f, 0f, 9f));
            yield return new WaitForSeconds(0.6f);
            Check(!MoleAim.isValid && drill.ServerCall(player, open) != null, "a céu aberto: " + MoleAim.reason);
            pilot.Shot("fora");
            Vector3 lip = site.gate;
            yield return Descend(lip);
            Vector3 outside = Vector3.zero;
            foreach (CaveMouth mouth in site.cave.mouths)
            {
                if (mouth.position == site.gate) outside = mouth.trench + new Vector3(mouth.outward.x, 0f, mouth.outward.y) * 5f;
            }
            yield return MovePlayer(outside);
            Vector3 away = (outside - lip).normalized;
            away.y = 0f;
            float turned = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            var barrier = new List<StructurePiece>();
            for (int i = -1; i <= 1; i++)
            {
                for (int level = 0; level < 2; level++)
                {
                    Vector3 spot = lip + Quaternion.Euler(0f, turned, 0f) * new Vector3(i * 3f, level * BuildingSystem.storeyHeight, 0f);
                    barrier.Add(Game.building.ServerSpawnFor(PieceOf(PieceKind.Wall, BuildTier.Metal), spot, Quaternion.Euler(0f, turned, 0f), player));
                }
            }
            yield return new WaitForSeconds(0.5f);
            yield return Face(lip + Vector3.up * 1.4f);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("mira_na_entrada");
            float inward = site.cave.Depth(MoleAim.target.x, MoleAim.target.z);
            Check(MoleAim.isValid && inward > 7f && inward < 15f, $"de fora, mirando a entrada tapada: {MoleAim.prompt}, {inward:0.0} m para dentro");
            if (drill.Survey(lip + Vector3.up * 1.4f, player.transform.position, out Vector3 landing, out CaveLayout burrow, out MoleRoute shortcut) == null)
            {
                MoleData raid = drill.ServerLaunch(player.OwnerClientId, burrow, landing, shortcut);
                while (drill.clock - raid.time < MolePlan.BlastAt(shortcut.run) + 0.35f) yield return null;
                pilot.Shot("entrada_aberta");
                yield return new WaitForSeconds(0.6f);
                pilot.Shot("entrada_jato");
                yield return new WaitForSeconds(1.2f);
                int held = 0;
                foreach (StructurePiece piece in barrier) held += piece != null && piece.isAlive ? 1 : 0;
                Check(held == 0, $"entrada tapada por parede de metal abre: {held} de {barrier.Count} de pé");
                Clean(barrier);
                drill.moles.Clear();
                yield return new WaitForSeconds(0.5f);
            }
            yield return Descend(stand);
            yield return Face(site.center + Vector3.up * 0.1f);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("mira_primeira_pessoa");
            Check(MoleAim.isValid, "mira dentro da caverna vale: " + MoleAim.prompt);
            yield return new WaitForSeconds(0.2f);
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("mira_terceira_pessoa");
            yield return new WaitForSeconds(0.2f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.5f);
            int before = player.inventory.ServerCount(item);
            yield return Face(site.center + Vector3.up * 0.1f);
            GameInput.simulatedFireFrame = Time.frameCount;
            float begin = Time.time;
            yield return new WaitForSeconds(0.5f);
            pilot.Shot("chamando");
            while (drill.moles.Count == 0 && Time.time - begin < 4f) yield return null;
            Check(drill.moles.Count == 1 && player.inventory.ServerCount(item) == before - 1, "Toupeira chamada e um marcador gasto");
            if (drill.moles.Count == 0) yield break;
            Check(drill.ServerCall(player, site.center) != null, "segunda na mesma caverna: " + drill.ServerCall(player, site.center));
            MoleData mole = drill.moles[0];
            float end = MolePlan.BlastAt(drill.PathOf(mole).run);
            Enemy victim = null;
            foreach (float stamp in new[] { 3f, 11f, 18f, 20.4f, 22.5f, end - 1.5f, end + 0.2f })
            {
                while (drill.clock - mole.time < stamp) yield return null;
                if (victim == null && stamp > 17f && stamp < 19f) victim = Game.enemies.ServerSpawn("gosma", drill.PathOf(mole).At(3.5f) - Vector3.up * 1.4f, 1f);
                pilot.Shot("tela_" + Mathf.RoundToInt(stamp * 10f).ToString("000"));
            }
            yield return new WaitForSeconds(1f);
            Check(victim == null || !victim.isAlive, "criatura no caminho morreu");
            foreach (ShopCatalog shop in Game.data.shops)
            {
                bool sold = false;
                foreach (ShopEntry entry in shop.entries) sold |= entry.item != null && entry.item.id == MoleSystem.itemId && entry.price == 6500;
                Check(sold, shop.traderName + " vende a Toupeira por 6500");
            }
            drill.moles.Clear();
            yield return new WaitForSeconds(0.5f);
            player.vitals.godMode = false;
            if (!MoleScout.Find(site.cave, site.center, site.gate, out MoleRoute route)) yield break;
            mole = drill.ServerLaunch(player.OwnerClientId, site.cave, site.center, route);
            yield return Descend(site.center);
            while (drill.clock - mole.time < MolePlan.BlastAt(route.run) + 1f && player.isAlive) yield return null;
            Check(!player.isAlive, "quem fica no alvo morre");
            yield return new WaitForSeconds(1f);
            pilot.Shot("morte");
        }

        static IEnumerator MoleStop()
        {
            Check(drill != null, "sistema pronto");
            if (drill == null) yield break;
            SetClock(false, 0.4f);
            MoleSite site = SiteOf(int.Parse(Option("-cvCave", "0")), false);
            site.room = 1f;
            List<StructurePiece> pieces = Hideout(site, BuildTier.Metal, 3500f, true);
            yield return Descend(site.gate);
            if (!MoleScout.Find(site.cave, site.center, site.gate, out MoleRoute route)) yield break;
            MoleData mole = drill.ServerLaunch(player.OwnerClientId, site.cave, site.center, route);
            MolePath path = drill.PathOf(mole);
            Vector3 stand = CaveEye(site, path.At(2.5f), Vector3.Cross(Vector3.up, path.direction), 12f);
            yield return Descend(stand - Vector3.up * 1.6f);
            DebugCheats.Give(player, "fuzil_ak", 1);
            DebugCheats.Give(player, "municao_762", 300);
            yield return new WaitForSeconds(0.5f);
            for (byte slot = 0; slot < 9 && (player.weapon.heldItem == null || player.weapon.heldItem.id != "fuzil_ak"); slot++)
            {
                player.inventory.RequestSelectRpc(slot);
                yield return new WaitForSeconds(0.6f);
            }
            pilot.Note("arma na mão: " + (player.weapon.heldItem != null ? player.weapon.heldItem.id : "nenhuma"));
            while (drill.clock - mole.time < MolePlan.warning + 0.3f) yield return null;
            float begin = Time.time;
            float full = drill.HullOf(mole.seed);
            float half = 0f;
            float shotAt = 0f;
            float known = full;
            float idle = Time.time;
            float reload = 0f;
            while (drill.HullOf(mole.seed) > 0f && drill.clock - mole.time < MolePlan.BlastAt(path.run) - 0.2f)
            {
                MoleShow show = drill.visible.Count > 0 ? drill.visible[0] : null;
                if (show != null && show.body != null) Point(show.body.center);
                triggerHeld = true;
                float hullNow = drill.HullOf(mole.seed);
                if (hullNow < known)
                {
                    known = hullNow;
                    idle = Time.time;
                }
                if (Time.time - idle > 0.7f && Time.time > reload)
                {
                    reload = Time.time + 3f;
                    GameInput.SimulatePress(GameButton.Reload);
                }
                if (half <= 0f && drill.HullOf(mole.seed) < full * 0.5f) half = Time.time - begin;
                if (Time.time - shotAt > 1.2f)
                {
                    shotAt = Time.time;
                    pilot.Shot("tiro_" + Mathf.RoundToInt((Time.time - begin) * 10f).ToString("000"));
                }
                yield return null;
            }
            triggerHeld = false;
            float left = drill.HullOf(mole.seed);
            pilot.Note($"um jogador com fuzil AK em {Time.time - begin:0.0} s: casco {full:0} para {left:0}" + (half > 0f ? $", metade em {half:0.0} s" : string.Empty));
            Check(left < full, "tiro machuca a Toupeira");
            if (left > 0f) drill.ServerHurt(mole.seed, new DamageInfo(left + 1f, path.At(2f), Vector3.back, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0), false);
            yield return new WaitForSeconds(0.3f);
            int at = 0;
            for (int i = 0; i < drill.moles.Count; i++) at = drill.moles[i].seed == mole.seed ? i : at;
            MoleData after = drill.moles[at];
            Check(after.stopped > 0f, $"parou aos {after.stopped:0.0} s");
            int standing = 0;
            foreach (StructurePiece piece in pieces) standing += piece != null && piece.isAlive ? 1 : 0;
            foreach (float stamp in new[] { 0.5f, 2f, 6f, 11.5f, 12.2f, 13f, 16f })
            {
                while (drill.clock - after.time < after.stopped + stamp) yield return null;
                yield return new WaitForEndOfFrame();
                Snap("morta_" + Mathf.RoundToInt(stamp * 10f).ToString("000"), stand, path.At(2.5f), 72f);
            }
            int later = 0;
            foreach (StructurePiece piece in pieces) later += piece != null && piece.isAlive ? 1 : 0;
            Check(later >= standing - 3, $"base salva: {later} de {pieces.Count} de pé ({standing} quando parou)");
        }

        static void Point(Vector3 target)
        {
            Vector3 way = target - player.eyePosition;
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            float pitch = -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;
            player.motor.AddRecoil(Mathf.DeltaAngle(pitch, player.motor.pitch), Mathf.DeltaAngle(player.motor.yaw, yaw));
        }
    }
}
