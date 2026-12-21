using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterFire()
        {
            Mode("f5Burn", Burn);
            Mode("f5Fire", FireRules);
            Mode("f5Body", Bodies);
            Mode("f5Piece", Pieces);
            Mode("f5Stress", Stress);
        }

        static FireSystem fires => FireSystem.instance;

        static ResourceNode Grove(int skip, out int neighbours)
        {
            IReadOnlyList<ResourceNode> nodes = Game.terrain.resourceNodes;
            ResourceNode best = null;
            neighbours = 0;
            var used = new List<ResourceNode>();
            for (int pass = 0; pass <= skip; pass++)
            {
                best = null;
                float bestScore = -1f;
                for (int i = 0; i < nodes.Count; i++)
                {
                    ResourceNode node = nodes[i];
                    if (node.kind != ResourceKind.Wood || Game.terrain.FuelAt(node.transform.position.x, node.transform.position.z) == FuelKind.None) continue;
                    if (Game.pois.IsInsidePoi(node.transform.position, 25f)) continue;
                    bool near = false;
                    for (int k = 0; k < used.Count && !near; k++) near = (used[k].transform.position - node.transform.position).sqrMagnitude < 6400f;
                    if (near) continue;
                    int count = 0;
                    int grass = 0;
                    fires.plants.Near(node.transform.position, 14f, plants);
                    for (int k = 0; k < plants.Count; k++)
                    {
                        if (plants[k].node.kind == ResourceKind.Wood) count++;
                    }
                    if (count < 4) continue;
                    for (int k = 0; k < 12; k++)
                    {
                        Vector3 around = node.transform.position + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * (3f + k % 3 * 3f);
                        FuelKind fuel = Game.terrain.FuelAt(around.x, around.z);
                        if (fuel == FuelKind.Grass || fuel == FuelKind.Snow) grass++;
                    }
                    float score = Mathf.Min(count, 9) + grass * 0.5f - Mathf.Abs(Game.terrain.GetNormal(node.transform.position.x, node.transform.position.z).y - 1f) * 12f;
                    if (score <= bestScore) continue;
                    bestScore = score;
                    best = node;
                    neighbours = count;
                }
                if (best != null) used.Add(best);
            }
            return best;
        }

        static Vector3 OpenSide(Vector3 center, float distance, float lift)
        {
            Vector3 best = center + Vector3.forward * distance;
            float bestScore = float.MinValue;
            for (int i = 0; i < 16; i++)
            {
                Vector3 spot = Grounded(center + Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward * distance) + Vector3.up * lift;
                Vector3 aim = center + Vector3.up * 3f;
                float score = 0f;
                if (Physics.Linecast(spot, aim, out RaycastHit hit, Layers.groundMask, QueryTriggerInteraction.Ignore)) score -= 10f - Mathf.Min(9f, hit.distance * 0.5f);
                score -= Physics.OverlapSphereNonAlloc(spot, 2.5f, sights, Layers.groundMask, QueryTriggerInteraction.Ignore) * 1.5f;
                score -= Mathf.Abs(spot.y - lift - center.y) * 0.3f;
                score -= Leaves(spot, center, distance);
                if (score <= bestScore) continue;
                bestScore = score;
                best = spot;
            }
            return best;
        }

        static readonly List<BurnPlant> plants = new List<BurnPlant>();

        static float Leaves(Vector3 spot, Vector3 center, float distance)
        {
            if (fires == null || !fires.isReady) return 0f;
            float total = 0f;
            Vector3 way = center - spot;
            way.y = 0f;
            fires.plants.Near(Vector3.Lerp(spot, center, 0.5f), distance * 0.5f + 7f, plants);
            for (int i = 0; i < plants.Count; i++)
            {
                Vector3 offset = plants[i].position - spot;
                offset.y = 0f;
                float along = Mathf.Clamp01(Vector3.Dot(offset, way) / Mathf.Max(1f, way.sqrMagnitude));
                float gap = (offset - way * along).magnitude - plants[i].crown;
                if (gap > 1.5f || along > 0.8f) continue;
                total += along * distance < 10f ? 9f : 4f;
            }
            return total;
        }

        static readonly Collider[] sights = new Collider[32];

        static IEnumerator Burn()
        {
            player.model.gameObject.SetActive(false);
            if (FireView.current != null) FireView.current.leanest = 1f;
            string[] periods = Option("-f5Periods", "dia,noite").Split(',');
            for (int p = 0; p < periods.Length; p++)
            {
                bool night = periods[p] == "noite";
                SetClock(night, night ? 0.4f : periods[p] == "tarde" ? 0.93f : 0.4f);
                ResourceNode tree = Grove(p, out int neighbours);
                if (tree == null) break;
                Vector3 center = tree.transform.position;
                Vector3 near = OpenSide(center, 13f, 2.4f);
                Vector3 far = OpenSide(center, 42f, 14f);
                Vector3 back = near - center;
                back.y = 0f;
                yield return MovePlayer(center + back * 1.5f);
                yield return new WaitForSeconds(night ? 5f : 2.5f);
                pilot.Note($"mata em {center} com {neighbours} árvores em 14 m");
                Snap($"{periods[p]}_perto_antes", near, center + Vector3.up * 2.6f, 65f);
                Snap($"{periods[p]}_longe_antes", far, center + Vector3.up * 2f, 50f);
                fires.ServerIgniteArea(center + Vector3.up * 0.2f, 2.6f, DamageInfo.noClient);
                fires.ServerIgniteNode(tree);
                float begin = Time.time;
                float[] times = { 1.5f, 4f, 7f, 11f, 15f, 20f, 26f, 34f, 45f, 60f };
                for (int i = 0; i < times.Length; i++)
                {
                    while (Time.time - begin < times[i]) yield return null;
                    yield return new WaitForEndOfFrame();
                    Snap($"{periods[p]}_perto_{Mathf.RoundToInt(times[i]):00}", near, center + Vector3.up * 2.6f, 65f);
                    Snap($"{periods[p]}_longe_{Mathf.RoundToInt(times[i]):00}", far, center + Vector3.up * 2f, 50f);
                    float now = fires.clock;
                    FireView view = FireView.current;
                    Develop();
                    pilot.Note($"{times[i]:0} s: chão {fires.FlamingGrounds(now)}/{fires.grounds.Count}, árvores {fires.BurningTrees(now)}/{fires.trees.Count}, partículas {(view != null ? view.flameCount + "+" + view.smokeCount : "-")}, quadros {1f / Mathf.Max(0.0001f, Time.smoothDeltaTime):0}");
                }
                Snap($"{periods[p]}_chao", Grounded(center + back.normalized * 6f) + Vector3.up * 2.2f, center, 60f);
                fires.ServerExtinguishAll();
                yield return new WaitForSeconds(1.5f);
                Snap($"{periods[p]}_voltando", near, center + Vector3.up * 2.6f, 65f);
                yield return new WaitForSeconds(1f);
            }
        }

        static IEnumerator Settle(float limit, System.Action<float> sample)
        {
            float begin = Time.time;
            float next = 0f;
            while (Time.time - begin < limit)
            {
                yield return null;
                if (Time.time - begin < next) continue;
                next += 0.5f;
                sample(Time.time - begin);
                float now = fires.clock;
                if (next > 4f && fires.FlamingGrounds(now) == 0 && fires.BurningTrees(now) == 0) yield break;
            }
        }

        static IEnumerator FireRules()
        {
            Check(fires != null && fires.isReady, "FireSystem pronto");
            if (fires == null) yield break;
            pilot.Note($"plantas que queimam: {fires.plants.count}");
            CountFuel(out int grass, out int snow, out int floor, out int none);
            pilot.Note($"combustível do chão (amostra): mato {grass}, neve {snow}, chão seco {floor}, nada {none}");
            Vector3 dry = FindFuel(FuelKind.Floor);
            Vector3 wet = FindFuel(FuelKind.None);
            fires.ServerIgniteArea(wet + Vector3.up * 0.1f, 3f, DamageInfo.noClient);
            Check(fires.grounds.Count == 0, "água, gelo e rio não pegam fogo");
            int before = fires.grounds.Count;
            fires.ServerIgniteArea(dry + Vector3.up * 0.1f, 3f, DamageInfo.noClient);
            int lit = fires.grounds.Count - before;
            int trees = fires.trees.Count;
            yield return new WaitForSeconds(6f);
            Check(lit > 0 && fires.grounds.Count - before <= lit + trees * 2, $"areia, estrada e pedra queimam só o combustível jogado: {lit} -> {fires.grounds.Count - before}");
            fires.ServerExtinguishAll();
            if (Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader))
            {
                fires.ServerIgniteArea(Grounded(trader.position + new Vector3(12f, 0f, 0f)) + Vector3.up * 0.1f, 3f, DamageInfo.noClient);
                Check(fires.grounds.Count == 0 && fires.trees.Count == 0, "zona segura do comerciante não pega fogo");
                fires.ServerExtinguishAll();
            }
            for (int round = 0; round < 3; round++)
            {
                ResourceNode tree = Grove(round, out int neighbours);
                if (tree == null) break;
                yield return MovePlayer(tree.transform.position + new Vector3(0f, 0f, -22f));
                fires.ServerIgniteArea(tree.transform.position + Vector3.up * 0.2f, 2.6f, DamageInfo.noClient);
                fires.ServerIgniteNode(tree);
                int topGround = 0;
                int topTrees = 0;
                float reach = 0f;
                float lasted = 0f;
                Vector3 center = tree.transform.position;
                yield return Settle(140f, t =>
                {
                    float now = fires.clock;
                    topGround = Mathf.Max(topGround, fires.FlamingGrounds(now));
                    topTrees = Mathf.Max(topTrees, fires.BurningTrees(now));
                    lasted = t;
                });
                for (int i = 0; i < fires.grounds.Count; i++) reach = Mathf.Max(reach, new Vector2(fires.grounds[i].x - center.x, fires.grounds[i].z - center.z).magnitude);
                bool over = fires.FlamingGrounds(fires.clock) == 0 && fires.BurningTrees(fires.clock) == 0;
                Check(over, $"incêndio {round} apagou sozinho em {lasted:0} s: {fires.trees.Count} de {neighbours} árvores, {fires.grounds.Count} focos no chão, alcance {reach:0} m, pico {topGround} focos e {topTrees} árvores");
                Check(fires.trees.Count <= fires.outbreakTrees * 2 + 6 && fires.grounds.Count <= fires.outbreakGrounds * 2, "dois focos juntos dentro do limite de dois incêndios");
                fires.ServerExtinguishAll();
                yield return new WaitForSeconds(0.5f);
            }
            yield return Chop();
        }

        static IEnumerator Chop()
        {
            ResourceNode green = Grove(0, out int _);
            ResourceNode burnt = null;
            foreach (ResourceNode node in Game.terrain.resourceNodes)
            {
                if (node == green || node.name != green.name || node.maxHealth != green.maxHealth || Game.pois.IsInsidePoi(node.transform.position, 20f)) continue;
                burnt = node;
                break;
            }
            if (burnt == null) yield break;
            WeaponDefinition axe = Game.items.Find("machado").weapon;
            ushort wood = Game.items.IndexOf("madeira");
            yield return MovePlayer(green.transform.position + new Vector3(0f, 0f, -1.6f));
            int start = player.inventory.ServerCount(wood);
            int greenHits = 0;
            while (greenHits < 60 && Game.resources.ServerHit(green.nodeId, axe, player)) greenHits++;
            int greenWood = player.inventory.ServerCount(wood) - start;
            yield return MovePlayer(burnt.transform.position + new Vector3(0f, 0f, -9f));
            Check(fires.ServerIgniteNode(burnt), "árvore acesa: " + burnt.name);
            yield return new WaitForSeconds(FireSystem.BurnSeconds(burnt) + 1.5f);
            Check(FireSystem.Charred(burnt.nodeId) && !Game.resources.IsDepleted(burnt.nodeId), "árvore queimou e continua de pé");
            if (CombatLibrary.canRender) Check(burnt.isBurnt, "árvore virou tronco preto sem folhas");
            yield return MovePlayer(burnt.transform.position + new Vector3(0f, 0f, -1.6f));
            start = player.inventory.ServerCount(wood);
            int burntHits = 0;
            while (burntHits < 60 && Game.resources.ServerHit(burnt.nodeId, axe, player)) burntHits++;
            int burntWood = player.inventory.ServerCount(wood) - start;
            Check(burntHits > 0 && burntWood > 0 && burntWood < greenWood && burntWood > greenWood / 2, $"madeira: verde {greenWood} em {greenHits} golpes, queimada {burntWood} em {burntHits} golpes");
            yield return new WaitForSeconds(2.5f);
            Check(!FireSystem.Charred(burnt.nodeId), "árvore queimada derrubada sai da lista e renasce verde");
            fires.ServerExtinguishAll();
        }

        static IEnumerator Stress()
        {
            for (int i = 0; i < 9; i++)
            {
                ResourceNode tree = Grove(i, out int _);
                if (tree == null) continue;
                fires.ServerIgniteArea(tree.transform.position + Vector3.up * 0.2f, 3.5f, (ulong)(1000 + i));
                fires.ServerIgniteNode(tree);
            }
            int topGround = 0;
            int topTrees = 0;
            int total = 0;
            float lasted = 0f;
            yield return Settle(150f, t =>
            {
                float now = fires.clock;
                topGround = Mathf.Max(topGround, fires.FlamingGrounds(now));
                topTrees = Mathf.Max(topTrees, fires.BurningTrees(now));
                total = Mathf.Max(total, fires.grounds.Count + fires.trees.Count);
                lasted = t;
            });
            Check(topGround <= fires.maxFlamingGrounds && topTrees <= fires.maxBurningTrees, $"nove incêndios juntos: pico {topGround}/{fires.maxFlamingGrounds} focos e {topTrees}/{fires.maxBurningTrees} árvores");
            Check(fires.FlamingGrounds(fires.clock) == 0 && fires.BurningTrees(fires.clock) == 0, $"nove incêndios apagaram em {lasted:0} s, {total} registros no total");
            fires.ServerExtinguishAll();
        }

        static void CountFuel(out int grass, out int snow, out int floor, out int none)
        {
            grass = snow = floor = none = 0;
            for (float x = -600f; x <= 600f; x += 15f)
            {
                for (float z = -600f; z <= 600f; z += 15f)
                {
                    switch (Game.terrain.FuelAt(x, z))
                    {
                        case FuelKind.Grass: grass++; break;
                        case FuelKind.Snow: snow++; break;
                        case FuelKind.Floor: floor++; break;
                        default: none++; break;
                    }
                }
            }
        }

        static Vector3 FindFuel(FuelKind kind)
        {
            for (int ring = 1; ring < 60; ring++)
            {
                for (int i = 0; i < 24; i++)
                {
                    Vector3 spot = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward * (ring * 10f);
                    bool all = true;
                    for (int k = 0; k < 9 && all; k++)
                    {
                        Vector3 around = spot + (k == 0 ? Vector3.zero : Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 3.2f);
                        all = Game.terrain.FuelAt(around.x, around.z) == kind;
                    }
                    if (all && !Game.pois.IsInsidePoi(spot, 6f)) return Grounded(spot);
                }
            }
            return Grounded(Vector3.zero);
        }

        static IEnumerator Pieces()
        {
            Vector3 site = Clearing(1);
            yield return MovePlayer(site + new Vector3(0f, 0f, -12f));
            SetClock(false, 0.4f);
            StructurePiece wood = Put(PieceKind.Foundation, BuildTier.Wood, site);
            StructurePiece stone = Put(PieceKind.Foundation, BuildTier.Stone, site + new Vector3(3f, 0f, 0f));
            StructurePiece metal = Put(PieceKind.Foundation, BuildTier.Metal, site + new Vector3(-3f, 0f, 0f));
            yield return new WaitForSeconds(0.5f);
            Check(wood != null && stone != null && metal != null, "peças de madeira, pedra e metal no lugar");
            if (wood == null || stone == null || metal == null) yield break;
            float woodFull = wood.health.Value;
            float stoneFull = stone.health.Value;
            float metalFull = metal.health.Value;
            Vector3 edge = Grounded(site + new Vector3(0f, 0f, -2.4f)) + Vector3.up * 0.1f;
            Fire.ServerIgniteTarget(wood, 5f, 4f, 987654UL);
            Check(fires.bodies.Count == 0, "incendiário que não está no jogo não queima base");
            Fire.ServerIgniteTarget(stone, 5f, 4f, player.OwnerClientId);
            Fire.ServerIgniteTarget(metal, 5f, 4f, player.OwnerClientId);
            Check(fires.bodies.Count == 0, "pedra e metal não pegam fogo");
            Fire.ServerIgniteTarget(wood, 5f, 4f, player.OwnerClientId);
            Check(fires.bodies.Count == 1, "madeira pega fogo");
            fires.ServerIgniteArea(edge, 3f, player.OwnerClientId);
            yield return new WaitForSeconds(3f);
            Snap("base_em_chamas", OpenSide(site, 9f, 2.6f), site + Vector3.up * 0.6f, 60f);
            float begin = Time.time;
            while (Time.time - begin < 40f && (fires.bodies.Count > 0 || fires.FlamingGrounds(fires.clock) > 0)) yield return null;
            float woodLost = woodFull - (wood != null && wood.isAlive ? wood.health.Value : 0f);
            Check(woodLost > 10f && woodLost < 260f, $"madeira perdeu {woodLost:0} de {woodFull:0} em {Time.time - begin + 3f:0} s de fogo ao lado");
            Check(Mathf.Approximately(stone.health.Value, stoneFull) && Mathf.Approximately(metal.health.Value, metalFull), "pedra e metal intactos");
            fires.ServerExtinguishAll();
        }

        static IEnumerator Bodies()
        {
            Vector3 site = Clearing(0);
            yield return MovePlayer(site + new Vector3(0f, 0f, -9f));
            SetClock(false, 0.4f);
            string enemyId = Option("-f5Enemy", "gosma");
            Enemy enemy = Game.enemies.ServerSpawn(enemyId, site + Vector3.up * 0.3f, 6f);
            yield return new WaitForSeconds(0.6f);
            Check(enemy != null, "inimigo criado: " + enemyId);
            if (enemy != null)
            {
                float before = enemy.health.Value;
                Fire.ServerIgniteTarget(enemy, 5f, 4f, DamageInfo.noClient);
                yield return new WaitForSeconds(1f);
                Check(fires.bodies.Count == 1, "inimigo em chamas: " + fires.bodies.Count);
                Fire.ServerIgniteTarget(enemy, 5f, 4f, DamageInfo.noClient);
                yield return Film("inimigo", site + new Vector3(3.2f, 1.6f, -4.2f), site + Vector3.up * 0.8f, 55f, new[] { 0.1f, 0.6f, 1.2f }, null);
                yield return new WaitForSeconds(4.5f);
                float lost = before - enemy.health.Value;
                Check(lost > 18f && lost < 34f, $"queimadura renovada, não somada: {lost:0.0} de dano em 5 s com 5 por segundo");
                Check(fires.bodies.Count == 0, "apagou no tempo certo");
                enemy.NetworkObject.Despawn(true);
            }
            player.vitals.godMode = false;
            while (player.vitals.isProtected) yield return null;
            player.vitals.ServerHeal(100f);
            float full = player.vitals.health.Value;
            Fire.ServerIgniteTarget(player.vitals, 5f, 4f, DamageInfo.noClient);
            yield return new WaitForSeconds(5f);
            float standing = full - player.vitals.health.Value;
            player.vitals.ServerHeal(100f);
            yield return new WaitForSeconds(0.3f);
            full = player.vitals.health.Value;
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
            Fire.ServerIgniteTarget(player.vitals, 5f, 4f, DamageInfo.noClient);
            GameInput.simulatedMove = new Vector2(1f, 0f);
            yield return new WaitForSeconds(4f);
            GameInput.simulatedMove = Vector2.zero;
            float rolling = full - player.vitals.health.Value;
            GameInput.SimulatePress(GameButton.Prone);
            Check(standing > 15f && rolling < standing * 0.45f, $"em pé perdeu {standing:0.0}, rolando no chão perdeu {rolling:0.0}");
            player.vitals.ServerHeal(100f);
            yield return MovePlayer(site + new Vector3(0f, 0f, -4f));
            full = player.vitals.health.Value;
            fires.ServerIgniteArea(player.transform.position + Vector3.up * 0.1f, 2.4f, DamageInfo.noClient);
            yield return new WaitForSeconds(2.6f);
            float stood = full - player.vitals.health.Value;
            Check(stood > 4f && fires.bodies.Count == 1, $"parado no chão em chamas: perdeu {stood:0.0} em 2,6 s e pegou fogo");
            yield return MovePlayer(site + new Vector3(0f, 0f, -26f));
            yield return new WaitForSeconds(3.8f);
            Check(fires.bodies.Count == 0 && player.isAlive, "saiu do fogo e o corpo apagou sozinho");
            fires.ServerExtinguishAll();
            player.vitals.ServerHeal(100f);
            Vector3 sea = Shore();
            player.motor.Teleport(sea, 0f);
            yield return new WaitForSeconds(0.4f);
            Fire.ServerIgniteTarget(player.vitals, 5f, 4f, DamageInfo.noClient);
            yield return new WaitForSeconds(0.4f);
            Check(fires.bodies.Count == 0, "água apaga o fogo do corpo");
            player.vitals.godMode = true;
        }

        static Vector3 Shore()
        {
            TerrainGenerator terrain = Game.terrain;
            for (float r = 300f; r < 700f; r += 4f)
            {
                if (terrain.GetHeight(r, 0f) < terrain.seaLevel - 3f) return new Vector3(r, terrain.seaLevel - 0.6f, 0f);
            }
            return new Vector3(650f, terrain.seaLevel - 0.6f, 0f);
        }
    }
}
