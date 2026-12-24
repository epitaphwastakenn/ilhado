using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71BTUNDRA
    {
        static PlayerAgent prey;
        static Vector3 field;

        static IEnumerator Proof()
        {
            bool wantsGuest = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-btDupla") >= 0;
            if (!Game.isHost)
            {
                yield return Watch();
                yield break;
            }
            prey = player;
            if (wantsGuest)
            {
                yield return Until(() => Guest() != null && Guest().isAlive, 60f);
                yield return Wait(6f);
                prey = Guest() != null ? Guest() : player;
                Check(prey != player, "convidado entrou");
            }
            Quiet();
            field = FlatGround();
            player.vitals.godMode = prey != player;
            if (prey != player) player.motor.Teleport(field + new Vector3(0f, 0.3f, -26f), 0f);
            if (Wanted("lobo_mutante")) yield return ProveWolf();
            if (Wanted("alce_mutante")) yield return ProveElk();
            if (Wanted("corvos_mutantes")) yield return ProveCrows();
            if (Wanted("liquidador")) yield return ProveSuit();
            if (Wanted("urso_mutante")) yield return ProveBear();
        }

        static PlayerAgent Guest()
        {
            foreach (PlayerAgent other in Game.players) if (other != null && !other.isLocal) return other;
            return null;
        }

        static IEnumerator Watch()
        {
            var seen = new Dictionary<string, HashSet<byte>>();
            float end = Time.time + 260f;
            float next = 0f;
            while (Time.time < end && Unity.Netcode.NetworkManager.Singleton != null && Unity.Netcode.NetworkManager.Singleton.IsConnectedClient)
            {
                IReadOnlyList<Enemy> all = Game.enemies.active;
                for (int i = 0; i < all.Count; i++)
                {
                    if (all[i] == null || all[i].special == null) continue;
                    if (!seen.TryGetValue(all[i].enemyId, out HashSet<byte> acts)) seen[all[i].enemyId] = acts = new HashSet<byte>();
                    acts.Add(all[i].special.phase.Value);
                }
                if (Time.time >= next)
                {
                    next = Time.time + 20f;
                    foreach (KeyValuePair<string, HashSet<byte>> pair in seen) pilot.Note($"visto {pair.Key}: fases {string.Join(" ", pair.Value)}");
                }
                yield return null;
            }
        }

        static Vector3 FlatGround()
        {
            TerrainGenerator terrain = Game.terrain;
            var random = new System.Random(71);
            for (int i = 0; i < 60000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float reach = Mathf.Sqrt((float)random.NextDouble()) * terrain.islandRadius * 0.75f;
                Vector3 spot = EnemyManager.GroundAt(new Vector3(Mathf.Cos(angle) * reach, 0f, Mathf.Sin(angle) * reach));
                if (spot.y < terrain.seaLevel + 3f || terrain.IsCaveFootprint(spot.x, spot.z) || Game.pois.IsSafeZone(spot) || Deadzone.Distance(spot) < Deadzone.radius + 40f) continue;
                float dx = terrain.GetHeight(spot.x + 12f, spot.z) - terrain.GetHeight(spot.x - 12f, spot.z);
                float dz = terrain.GetHeight(spot.x, spot.z + 12f) - terrain.GetHeight(spot.x, spot.z - 12f);
                if (new Vector2(dx, dz).magnitude / 24f > 0.07f) continue;
                if (Physics.CheckSphere(spot + Vector3.up * 17f, 14f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                return spot;
            }
            return EnemyManager.GroundAt(player.transform.position);
        }

        static IEnumerator Ready(Vector3 spot, float yaw)
        {
            Clear();
            if (!prey.isAlive)
            {
                Game.session.RespawnPlayer(prey, false);
                yield return Until(() => prey.isAlive, 5f);
                yield return Wait(1f);
            }
            prey.vitals.godMode = false;
            prey.vitals.health.Value = prey.vitals.maxHealth;
            for (int attempt = 0; attempt < 6; attempt++)
            {
                prey.ServerTeleport(EnemyManager.GroundAt(spot) + Vector3.up * 0.2f, yaw);
                yield return Until(() => Flat(prey.transform.position - spot).magnitude < 2f, 12f);
                yield return Wait(prey == player ? 0.8f : 2.5f);
                if (Flat(prey.transform.position - spot).magnitude < 2f) yield break;
                pilot.Note($"vítima fora do lugar por {Flat(prey.transform.position - spot).magnitude:0} m, de novo");
            }
        }

        sealed class Toll
        {
            public float lost;
            public int hits;
            public float farthest;
            public float jump;
            float last;
            Vector3 start;
            Vector3 before;

            public void Begin()
            {
                last = prey.vitals.health.Value;
                start = before = prey.transform.position;
            }

            public void Tick()
            {
                float now = prey.vitals.health.Value;
                if (now < last - 0.4f)
                {
                    lost += last - now;
                    hits++;
                }
                if (now < prey.vitals.maxHealth * 0.55f && prey.isAlive) prey.vitals.health.Value = prey.vitals.maxHealth;
                last = prey.vitals.health.Value;
                farthest = Mathf.Max(farthest, Flat(prey.transform.position - start).magnitude);
                jump = Mathf.Max(jump, Flat(prey.transform.position - before).magnitude);
                before = prey.transform.position;
            }
        }

        static IEnumerator ProveWolf()
        {
            yield return Ready(field, 0f);
            var pack = new List<Enemy>();
            for (int i = 0; i < 3; i++) pack.Add(Place("lobo_mutante", field + new Vector3((i - 1) * 3f, 0f, 11f), Vector3.back));
            foreach (Enemy wolf in pack) wolf.ServerHunt(prey);
            var toll = new Toll();
            toll.Begin();
            int front = 0;
            int behind = 0;
            var acts = new Dictionary<Enemy, int>();
            int together = 0;
            float turned = 0f;
            float hunting = 0f;
            float seen = 0f;
            float near = 0f;
            float yaw = prey.transform.eulerAngles.y;
            float end = Time.time + 24f;
            while (Time.time < end)
            {
                int attacking = 0;
                turned += Mathf.Abs(Mathf.DeltaAngle(yaw, prey.transform.eulerAngles.y));
                yaw = prey.transform.eulerAngles.y;
                foreach (Enemy wolf in pack)
                {
                    int act = wolf.special.phase.Value & 15;
                    Vector3 apart = Flat(wolf.transform.position - prey.transform.position);
                    if (wolf.target == prey) hunting += Time.deltaTime / 3f;
                    if (Vector3.Angle(prey.transform.forward, apart) < 40f) seen += Time.deltaTime / 3f;
                    near += apart.magnitude * Time.deltaTime / 72f;
                    bool strike = act == 2 || act == 5;
                    if (act == 2 || act == 3 || act == 5) attacking++;
                    bool fresh = strike && (!acts.TryGetValue(wolf, out int old) || old != act);
                    acts[wolf] = act;
                    if (!fresh) continue;
                    if (Vector3.Angle(prey.transform.forward, Flat(wolf.transform.position - prey.transform.position)) < 70f) front++;
                    else behind++;
                }
                together = Mathf.Max(together, attacking);
                toll.Tick();
                yield return null;
            }
            pilot.Note($"lobos caçando a vítima {hunting:0.0} s de 24, à vista dela {seen:0.0} s, distância média {near:0.0} m; a vítima girou {turned:0} graus");
            Check(toll.hits >= 3, $"lobos: {toll.hits} mordidas, {toll.lost:0} de dano em 24 s");
            Check(behind > front, $"lobos atacam mais por trás: {behind} por trás, {front} pela frente");
            Check(toll.farthest < 9f && toll.jump < 1.2f, $"lobos: empurrões somados {toll.farthest:0.0} m, maior passo num quadro {toll.jump:0.00} m");
            pilot.Note($"lobos atacando ao mesmo tempo: até {together}");
            Enemy first = pack[0];
            var twin = (EnemyBehaviourTwinWolf)first.special;
            for (int i = 0; i < 3; i++) first.ApplyDamage(new DamageInfo(20f, first.transform.TransformPoint(twin.secondHead), Vector3.back, DamageSource.Bullet, true).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            Check(first.isAlive && (first.special.phase.Value & 32) != 0 && (first.special.phase.Value & 16) == 0, $"60 de dano na segunda cabeça mata só essa cabeça (fase {first.special.phase.Value}, vida {first.health.Value:0})");
            first.ServerKill();
            yield return Wait(0.4f);
            int howls = 0;
            for (int i = 1; i < 3; i++) if ((pack[i].special.phase.Value & 15) == 6) howls++;
            Check(howls == 1, $"morte de um faz outro uivar: {howls}");
        }

        static IEnumerator ProveElk()
        {
            yield return Ready(field, 0f);
            Enemy elk = Place("alce_mutante", field + Vector3.forward * 13f, Vector3.back);
            elk.ServerHunt(prey);
            var toll = new Toll();
            toll.Begin();
            bool charged = false;
            float end = Time.time + 16f;
            while (Time.time < end)
            {
                charged |= elk.special.phase.Value == 2;
                toll.Tick();
                yield return null;
            }
            Check(charged && toll.hits > 0, $"alce investe e acerta quem fica parado: {toll.hits} golpes, {toll.lost:0} de dano");
            Check(toll.farthest < 14f && toll.jump < 1.2f, $"alce: afastado {toll.farthest:0.0} m em 16 s, maior passo num quadro {toll.jump:0.00} m");
            yield return Ready(field, 0f);
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.world;
            wall.transform.position = field + new Vector3(0f, 1.5f, -3f);
            wall.transform.localScale = new Vector3(14f, 5f, 1f);
            elk = Place("alce_mutante", field + Vector3.forward * 12f, Vector3.back);
            elk.ServerHunt(prey);
            yield return Until(() => elk.special.phase.Value == 2, 10f);
            prey.ServerTeleport(field + new Vector3(7f, 0.3f, 6f), 0f);
            yield return Until(() => elk.special.phase.Value == 3, 4f);
            bool stunned = elk.special.phase.Value == 3;
            float before = elk.health.Value;
            elk.ApplyDamage(new DamageInfo(20f, elk.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            Check(stunned, "alce bate na parede e fica tonto");
            Check(!stunned || before - elk.health.Value > 28f, $"tonto leva mais dano: 20 viraram {before - elk.health.Value:0}");
            Object.Destroy(wall);
        }

        static IEnumerator ProveCrows()
        {
            yield return Ready(field, 0f);
            Enemy crows = Place("corvos_mutantes", field + Vector3.forward * 11f, Vector3.back);
            var flock = (EnemyBehaviourCrowFlock)crows.special;
            yield return Wait(0.5f);
            Check(flock.livingCount == 9, $"nove corvos no bando: {flock.livingCount}");
            crows.ServerHunt(prey);
            var toll = new Toll();
            toll.Begin();
            bool dived = false;
            float low = 99f;
            float high = 0f;
            float end = Time.time + 18f;
            while (Time.time < end)
            {
                dived |= crows.special.phase.Value == 4;
                if (crows.special.phase.Value == 2)
                {
                    float over = crows.transform.position.y - EnemyManager.GroundAt(crows.transform.position).y;
                    low = Mathf.Min(low, over);
                    high = Mathf.Max(high, over);
                }
                toll.Tick();
                yield return null;
            }
            Check(dived && toll.hits > 0, $"corvos mergulham e bicam: {toll.hits} bicadas, {toll.lost:0} de dano em 18 s");
            pilot.Note($"altura do bando {low:0.0} a {high:0.0} m; jogador afastado {toll.farthest:0.0} m");
            crows.ApplyDamage(new DamageInfo(60f, crows.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            Check(flock.livingCount == 4, $"60 de dano derruba cinco: sobram {flock.livingCount}");
            crows.ServerKill();
            Check(flock.livingCount == 0, "bando morto não deixa corvo voando");
            yield return Ready(field, 0f);
            crows = Place("corvos_mutantes", field + Vector3.forward * 8f, Vector3.back);
            flock = (EnemyBehaviourCrowFlock)crows.special;
            crows.Pursue(prey);
            yield return Wait(2.5f);
            Check(crows.special.phase.Value != 0, "corvos levantam voo ao notar alguém");
            crows.aggroRange = 0f;
            prey.ServerTeleport(EnemyManager.GroundAt(field + Vector3.back * 90f) + Vector3.up * 0.2f, 0f);
            float worst = 0f;
            float began = Time.time;
            while (Time.time < began + 60f && crows.special.phase.Value != 0)
            {
                worst = Mathf.Max(worst, Farthest(flock));
                yield return null;
            }
            bool perched = crows.special.phase.Value == 0;
            float took = Time.time - began;
            float settle = Time.time + 1.5f;
            while (Time.time < settle)
            {
                worst = Mathf.Max(worst, Farthest(flock));
                yield return null;
            }
            Check(perched, $"corvos sem alvo voltam e pousam em {took:0} s, a {Flat(crows.transform.position - crows.home).magnitude:0.0} m de casa");
            Check(worst < 5f, $"nenhum corvo sai do bando ao voar e pousar: até {worst:0.0} m do centro");
        }

        static IEnumerator ProveSuit()
        {
            yield return Ready(field, 0f);
            Enemy suit = Place("liquidador", field + Vector3.forward * 5f, Vector3.back);
            suit.ServerHunt(prey);
            var toll = new Toll();
            toll.Begin();
            float end = Time.time + 12f;
            bool sprayed = false;
            while (Time.time < end)
            {
                sprayed |= suit.special.phase.Value == 2;
                toll.Tick();
                yield return null;
            }
            Check(sprayed && toll.hits > 2, $"liquidador lança o jato: {toll.hits} toques, {toll.lost:0} de dano em 12 s");
            Check(toll.farthest < 9f, $"liquidador: jogador afastado {toll.farthest:0.0} m");
            yield return Ready(field, 0f);
            suit = Place("liquidador", field + Vector3.forward * 9f, Vector3.back);
            var tank = (EnemyBehaviourLiquidator)suit.special;
            Enemy other = Place("zumbi", field + new Vector3(1.6f, 0f, 9f), Vector3.back);
            other.aggroRange = 0f;
            yield return Wait(0.4f);
            float before = other.health.Value;
            suit.ApplyDamage(new DamageInfo(70f, suit.transform.TransformPoint(tank.tankCenter), suit.transform.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            Check(suit.isAlive && suit.special.phase.Value == 4, $"furar o tanque arma a bomba sem matar (fase {suit.special.phase.Value})");
            float began = Time.time;
            Vector3 origin = suit.transform.position;
            yield return Until(() => !suit.isAlive, 8f);
            Vector3 blown = suit.transform.position;
            float gap = Vector3.Distance(blown, other.transform.position);
            yield return Wait(0.4f);
            Check(Time.time - began > 1.6f && Time.time - began < 6f, $"do furo ao estouro {Time.time - began - 0.4f:0.0} s, correu {Vector3.Distance(origin, blown):0.0} m");
            pilot.Note($"zumbi a {gap:0.0} m do estouro: vida {before:0} para {(other != null ? other.health.Value : 0f):0}");
            Vector3 clean = field + new Vector3(-11f, 0f, -11f);
            yield return Ready(clean, 0f);
            suit = Place("liquidador", clean + Vector3.forward * 2.2f, Vector3.back);
            suit.aggroRange = 0f;
            yield return Wait(0.3f);
            pilot.Note($"poça mais perto: {Vector3.Distance(blown, prey.transform.position):0.0} m");
            suit.ApplyDamage(new DamageInfo(900f, suit.transform.TransformPoint(suit.headCenter), Vector3.forward, DamageSource.Bullet, true).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            toll = new Toll();
            toll.Begin();
            end = Time.time + 2.8f;
            while (Time.time < end)
            {
                toll.Tick();
                yield return null;
            }
            Check(!suit.isAlive && toll.hits == 0, $"morto com tiro na cabeça não explode ({toll.lost:0} de dano)");
            yield return Ready(clean, 0f);
            suit = Place("liquidador", clean + Vector3.forward * 2.2f, Vector3.back);
            suit.aggroRange = 0f;
            other = Place("zumbi", clean + new Vector3(1.4f, 0f, 3f), Vector3.back);
            other.aggroRange = 0f;
            yield return Wait(0.3f);
            before = other.health.Value;
            suit.ApplyDamage(new DamageInfo(900f, suit.transform.position + Vector3.up + suit.transform.forward * 0.3f, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            toll = new Toll();
            toll.Begin();
            float hitAt = -1f;
            began = Time.time;
            while (Time.time < began + 3f)
            {
                toll.Tick();
                if (hitAt < 0f && toll.hits > 0) hitAt = Time.time - began;
                yield return null;
            }
            Check(hitAt > 1.7f && hitAt < 2.3f, $"morto pelo corpo, o tanque estoura {hitAt:0.0} s depois ({toll.lost:0} de dano a 2,2 m)");
            Check(other == null || other.health.Value < before - 20f, $"estouro fere outras criaturas: {before:0} para {(other != null ? other.health.Value : 0f):0}");
        }

        static IEnumerator ProveBear()
        {
            yield return Ready(field, 0f);
            Enemy bear = Place("urso_mutante", field + Vector3.forward * 11f, Vector3.back);
            bear.ServerHunt(prey);
            var toll = new Toll();
            toll.Begin();
            var acts = new List<int>();
            float end = Time.time + 34f;
            while (Time.time < end)
            {
                int act = bear.special.phase.Value & 15;
                if (act != 0 && (acts.Count == 0 || acts[acts.Count - 1] != act)) acts.Add(act);
                toll.Tick();
                yield return null;
            }
            Check(acts.Contains(6), "urso para e abre a fornalha: " + string.Join(" ", acts));
            Check(toll.hits > 0 && toll.farthest < 26f && toll.jump < 1.4f, $"urso: {toll.hits} golpes, {toll.lost:0} de dano, jogador afastado {toll.farthest:0.0} m em 34 s, maior passo num quadro {toll.jump:0.00} m");
            var furnace = (EnemyBehaviourReactorBear)bear.special;
            bear.special.ServerStage(0);
            yield return null;
            float before = bear.health.Value;
            bear.ApplyDamage(new DamageInfo(40f, bear.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            float hide = before - bear.health.Value;
            bear.special.ServerStage(6);
            yield return null;
            Vector3 spot = bear.transform.TransformPoint(furnace.furnaceCenter);
            bool weak = bear.IsHeadshot(spot);
            before = bear.health.Value;
            bear.ApplyDamage(new DamageInfo(40f, spot, Vector3.forward, DamageSource.Bullet, weak).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            Check(weak && before - bear.health.Value > hide * 2f, $"40 de dano no couro tira {hide:0}, na fornalha aberta {before - bear.health.Value:0}");
            bear.ApplyDamage(new DamageInfo(bear.health.Value * 0.9f, bear.center, Vector3.forward, DamageSource.Explosion).WithAttacker(AttackerKind.Player, prey.OwnerClientId, 0));
            Check(bear.isAlive && (bear.special.phase.Value & 16) != 0, $"abaixo da metade entra em fúria (vida {bear.health.Value:0})");
        }
    }
}
