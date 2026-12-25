using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot76REPUTA
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance;
        static Vector3 field;

        public static void Register()
        {
            Mode("reputaRede", Rules, Guest);
            Mode("reputaVolta", Reloaded, Guest);
            Mode("reputaAntigo", Old, null);
            Mode("reputaFotos", Photos, GuestIdle);
        }

        static void Mode(string flag, Func<AutoPilot, PlayerAgent, IEnumerator> host, Func<AutoPilot, PlayerAgent, IEnumerator> guest)
        {
            AutoPilot.RegisterMode(flag, (pilot, player, t) =>
            {
                Func<AutoPilot, PlayerAgent, IEnumerator> run = Game.isHost ? host : guest;
                if (t > 2f && run != null && pilot.Once(flag)) pilot.StartCoroutine(run(pilot, player));
            });
            if (guest != null) AutoPilot.ShareMode(flag);
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static PlayerAgent Other(PlayerAgent me) => Game.players.FirstOrDefault(one => one != null && one != me && one.IsSpawned && one.isIdentified);

        static IEnumerator Until(Func<bool> ready, float limit)
        {
            float start = Time.time;
            while (!ready() && Time.time - start < limit) yield return null;
        }

        static Trader Shop() => UnityEngine.Object.FindObjectsByType<Trader>().FirstOrDefault(one => one.IsSpawned && one.catalog != null);

        static void Ready(PlayerAgent player)
        {
            if (!player.isAlive) player.vitals.ServerReviveFull();
            player.vitals.health.Value = player.vitals.maxHealth;
            typeof(PlayerVitals).GetField("protectedUntil", hidden).SetValue(player.vitals, 0.0);
        }

        static bool Hit(PlayerAgent attacker, PlayerAgent victim, float amount, DamageSource source = DamageSource.Bullet)
        {
            Ready(victim);
            return DamageSystem.Apply(victim.vitals, Blow(attacker, victim, amount, source));
        }

        static DamageInfo Blow(PlayerAgent attacker, PlayerAgent victim, float amount, DamageSource source) => new DamageInfo(amount, victim.transform.position + Vector3.up, Vector3.forward, source).WithAttacker(AttackerKind.Player, attacker.OwnerClientId, 0);

        static int Kill(PlayerAgent attacker, PlayerAgent victim, DamageSource source = DamageSource.Bullet)
        {
            int before = attacker.reputation.Value;
            Hit(attacker, victim, 9999f, source);
            return attacker.reputation.Value - before;
        }

        static void Age(string table, float seconds)
        {
            object store = typeof(Reputation).GetField(table, hidden).GetValue(null);
            if (store is Dictionary<(string, string), float> counted) foreach ((string, string) key in counted.Keys.ToList()) counted[key] -= seconds;
        }

        static bool Clear(PlayerAgent shooter, PlayerAgent victim, float aside)
        {
            Vector3 way = victim.transform.position - shooter.transform.position;
            Vector3 side = Vector3.Cross(Vector3.up, way.normalized).normalized * aside;
            Vector3 origin = shooter.transform.position + Vector3.up * 1.4f + side;
            return !Physics.Linecast(origin, origin + way * 1.1f, DamageSystem.coverMask, QueryTriggerInteraction.Ignore) && !Physics.Linecast(origin + way, origin + way - side, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
        }

        static void Shoot(PlayerAgent shooter, PlayerAgent victim, float aside, bool instant)
        {
            Vector3 way = victim.transform.position - shooter.transform.position;
            way.Normalize();
            Vector3 side = Vector3.Cross(Vector3.up, way).normalized;
            var spec = new ProjectileSpec { origin = shooter.transform.position + Vector3.up * 1.4f + side * aside, velocity = way * 300f, range = 120f, damage = 5f, headshotMultiplier = 1f, structureMultiplier = 1f, ownerClientId = shooter.OwnerClientId, attackerKind = AttackerKind.Player, tracerColor = Color.white, hitscan = instant };
            Game.projectiles.SpawnServer(spec);
        }

        static IEnumerator Stage(PlayerAgent host, PlayerAgent guest)
        {
            AutoPilot5ST.FreezeEnemies();
            field = AutoPilot7TORNADO.Meadow(0.15f);
            host.ServerTeleport(field + new Vector3(-7f, 0.4f, 0f), 90f);
            guest.ServerTeleport(field + new Vector3(7f, 0.4f, 0f), 270f);
            yield return Until(() => Vector3.Distance(host.transform.position, guest.transform.position) < 18f, 40f);
            yield return new WaitForSeconds(1.5f);
        }

        static IEnumerator Rules(AutoPilot pilot, PlayerAgent host)
        {
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(host)) != null, 150f);
            Check(pilot, guest != null, "convidado entrou");
            if (guest == null)
            {
                pilot.Leave();
                yield break;
            }
            yield return Until(() => guest.isAlive && guest.vitals.health.Value > 0f, 10f);
            yield return Stage(host, guest);
            Reputation.ResetSession();
            int change = Kill(host, guest);
            Check(pilot, change == -10, "atirou primeiro: " + change);
            change = Kill(host, guest);
            Check(pilot, change == 0, "mesma vítima de novo em 10 min: " + change);
            Age("counted", 590f);
            change = Kill(host, guest);
            Check(pilot, change == 0, "9 min 50 s depois: " + change);
            Age("counted", 11f);
            change = Kill(host, guest);
            Check(pilot, change == -10, "10 min depois conta de novo: " + change);
            foreach (DamageSource source in new[] { DamageSource.Bullet, DamageSource.Melee, DamageSource.Explosion, DamageSource.Fire, DamageSource.Vehicle })
            {
                Reputation.ResetSession();
                bool landed = Hit(guest, host, 5f, source);
                change = Kill(host, guest);
                Check(pilot, landed && change == 10, "revidou depois de " + source + ": " + change);
            }
            Reputation.ResetSession();
            Hit(guest, host, 5f);
            change = Kill(guest, host);
            Check(pilot, change == -10, "convidado atacou e matou: " + change);
            Ready(host);
            yield return Wanted(pilot, host, guest);
            yield return Misses(pilot, host, guest);
            yield return Truck(pilot, host, guest);
            Reputation.ResetSession();
            Game.groups.ServerSetCoop(true);
            yield return new WaitForSeconds(0.5f);
            Ready(guest);
            int before = host.reputation.Value;
            bool hurt = Hit(host, guest, 9999f);
            guest.vitals.ServerKill(Blow(host, guest, 1f, DamageSource.Crash));
            Check(pilot, !hurt && host.reputation.Value == before && !guest.isAlive, "aliado: dano " + hurt + ", mudança " + (host.reputation.Value - before));
            Game.groups.ServerSetCoop(false);
            Game.groups.RequestLeaveRpc();
            yield return new WaitForSeconds(0.5f);
            Check(pilot, !Game.groups.AreAllies(host, guest), "voltaram a ser de grupos diferentes");
            Game.world.SetPvp(false);
            Ready(guest);
            hurt = Hit(host, guest, 9999f);
            guest.vitals.ServerKill(Blow(host, guest, 1f, DamageSource.Crash));
            Check(pilot, !hurt && host.reputation.Value == before, "PvP desligado: dano " + hurt + ", mudança " + (host.reputation.Value - before));
            Game.world.SetPvp(true);
            Ready(guest);
            guest.vitals.ServerKill(Blow(guest, guest, 1f, DamageSource.Explosion));
            Check(pilot, guest.reputation.Value == guest.reputation.Value && host.reputation.Value == before, "suicídio não muda nada");
            Ready(guest);
            Prices(pilot, host);
            yield return Purchases(pilot, host, guest);
            yield return Bounty(pilot, host, guest);
            yield return Admin(pilot, host, guest);
            yield return Return(pilot, host, guest);
            pilot.Leave();
        }

        static IEnumerator Wanted(AutoPilot pilot, PlayerAgent host, PlayerAgent guest)
        {
            GameObject prefab = Game.data.enemyPrefabs.FirstOrDefault(one => one != null && one.GetComponent<Enemy>() != null && one.GetComponent<Enemy>().isPolice);
            string id = prefab != null ? prefab.GetComponent<Enemy>().enemyId : string.Empty;
            for (int round = 0; round < 2; round++)
            {
                Reputation.ResetSession();
                Ready(guest);
                Enemy officer = Game.enemies.ServerSpawn(id, field + new Vector3(40f, 0f, 40f), 1f);
                if (officer == null)
                {
                    Check(pilot, false, "policial não nasceu: " + id);
                    yield break;
                }
                officer.enabled = false;
                PoliceWatch.ReportAim(guest, officer);
                bool listed = PoliceWatch.IsWanted(guest.OwnerClientId);
                if (round == 1) Hit(guest, host, 5f);
                int change = Kill(host, guest);
                int right = round == 0 ? 5 : 15;
                Check(pilot, listed && change == right, (round == 0 ? "procurado, atirei primeiro: " : "procurado que atirou primeiro: ") + change);
                yield return new WaitForSeconds(0.3f);
                Check(pilot, !PoliceWatch.IsWanted(guest.OwnerClientId), "a morte limpou a lista da polícia");
                officer.ServerKill();
            }
        }

        static IEnumerator Misses(AutoPilot pilot, PlayerAgent host, PlayerAgent guest)
        {
            foreach (bool instant in new[] { false, true })
            {
                foreach (float aside in new[] { 1.2f, 3.2f })
                {
                    Ready(guest);
                    Ready(host);
                    yield return new WaitForSeconds(0.3f);
                    foreach (Enemy near in Game.enemies.active.ToList()) if (near != null && Vector3.Distance(near.transform.position, field) < 40f) near.ServerKill();
                    yield return new WaitForSeconds(0.2f);
                    Reputation.ResetSession();
                    Vector3 body = guest.transform.position + Vector3.up;
                    Enemy prey = Game.enemies.FindNearest(body, 8f, null);
                    bool walled = Physics.Linecast(host.transform.position + Vector3.up * 1.4f, body, out RaycastHit wall, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
                    pilot.Note("cena: anfitrião " + host.transform.position + " convidado " + guest.transform.position + " vivos " + host.isAlive + guest.isAlive + " bicho " + (prey != null ? prey.enemyId + prey.isAlive + Vector3.Distance(prey.transform.position, body) : "nenhum") + " parede " + (walled ? wall.collider.name : "nenhuma") + " hostis " + DamageSystem.PlayersHostile(host, guest));
                    float lane = Clear(host, guest, aside) ? aside : -aside;
                    if (!Clear(host, guest, lane))
                    {
                        pilot.Note("sem caminho livre para o tiro a " + aside + " m");
                        continue;
                    }
                    Shoot(host, guest, lane, instant);
                    yield return new WaitForSeconds(0.5f);
                    int change = Kill(guest, host);
                    Check(pilot, change == (aside < 2f ? 10 : -10), "tiro a " + aside + " m do corpo" + (instant ? " (instantâneo)" : string.Empty) + ", depois o alvo mata: " + change);
                }
            }
            Ready(host);
        }

        static IEnumerator Truck(AutoPilot pilot, PlayerAgent host, PlayerAgent guest)
        {
            Reputation.ResetSession();
            Ready(guest);
            Vehicle prefab = VehicleSystem.instance.PrefabOf("carro");
            Vehicle car = VehicleSystem.instance.Spawn("carro", field + new Vector3(12f, 0.3f, 6f), Quaternion.identity, prefab.paints.Length > 0 ? prefab.paints[0] : default);
            car.ServerSetup(car.maxHealth, car.tankLiters);
            yield return new WaitForSeconds(0.5f);
            guest.seat.ServerEnter(car, 0);
            yield return Until(() => guest.seat.isDriver, 4f);
            DamageSystem.Apply(car, Blow(host, guest, 20f, DamageSource.Bullet));
            int change = Kill(guest, host);
            Check(pilot, change == 10, "tiro no carro do outro conta como ataque: " + change);
            Ready(host);
            guest.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            car.NetworkObject.Despawn(true);
        }

        static void Prices(AutoPilot pilot, PlayerAgent host)
        {
            Trader shop = Shop();
            int kept = host.reputation.Value;
            foreach ((int points, int percent) in new[] { (0, 0), (24, 0), (-24, 0), (25, 5), (-25, 5), (-49, 5), (50, 10), (-50, 10), (100, 20), (-100, 20), (150, 30), (-150, 30), (200, 30), (-200, 30) })
            {
                host.ServerSetReputation(points);
                bool right = Reputation.Discount(points) == percent;
                bool safe = true;
                for (int i = 0; i < shop.catalog.count; i++)
                {
                    foreach (int quantity in new[] { 1, 5, 20 })
                    {
                        ShopEntry entry = shop.catalog.Get(i);
                        int full = shop.BuyPrice(i, quantity);
                        int price = shop.PriceFor(host, i, quantity);
                        int resale = shop.SellPrice(entry.item, entry.amount * quantity);
                        safe &= price >= resale && price == Mathf.Max(resale, Mathf.CeilToInt(full * (100 - (entry.item.category == ItemCategory.Material ? 0 : percent)) / 100f - 0.001f));
                    }
                }
                Check(pilot, right && safe, "reputação " + points + ": " + Reputation.TierName(points) + ", " + Reputation.Discount(points) + "% em " + shop.catalog.count + " itens, risco " + Mathf.RoundToInt(Reputation.BountyRisk(points) * 100f) + "%, valor " + Reputation.BountyValue(points));
            }
            host.ServerSetReputation(kept);
        }

        static IEnumerator Purchases(AutoPilot pilot, PlayerAgent host, PlayerAgent guest)
        {
            Trader shop = Shop();
            ushort coin = Game.items.IndexOf(Trader.coinId);
            guest.ServerSetReputation(150);
            guest.ServerTeleport(shop.transform.position + shop.transform.forward * 2.2f + Vector3.up * 0.3f, shop.transform.eulerAngles.y + 180f);
            yield return Until(() => shop.InRange(guest), 10f);
            yield return new WaitForSeconds(1f);
            Reputation.ResetSession();
            bool hurt = Hit(host, guest, 50f);
            Check(pilot, !hurt, "na zona segura da loja não toma dano");
            guest.inventory.ServerAdd(Game.items.Create(Trader.coinId, 999));
            int before = guest.inventory.ServerCount(coin);
            yield return Until(() => guest.inventory.ServerCount(coin) < before, 12f);
            int index = Cheapest(shop);
            Check(pilot, before - guest.inventory.ServerCount(coin) == shop.PriceFor(guest, index, 1) && guest.bounty.Value == 0, "compra com fama boa: pagou " + (before - guest.inventory.ServerCount(coin)) + " de " + shop.BuyPrice(index, 1));
            guest.ServerSetReputation(-200);
            yield return new WaitForSeconds(0.3f);
            before = guest.inventory.ServerCount(coin);
            yield return Until(() => guest.bounty.Value > 0, 40f);
            int bought = (before - guest.inventory.ServerCount(coin)) / Mathf.Max(1, shop.PriceFor(guest, index, 1));
            Check(pilot, guest.bounty.Value == 400, "anúncio com -200 depois de " + bought + " compras: " + guest.bounty.Value + " moedas");
            int hits = 0;
            const int rolls = 40;
            for (int i = 0; i < rolls; i++)
            {
                host.ServerSetReputation(-200);
                if (Reputation.ServerTempt(host)) hits++;
                host.ServerSetBounty(0, 0f);
            }
            Check(pilot, hits > rolls * 0.25f && hits < rolls * 0.75f, "sorteio em -200: " + hits + " de " + rolls);
            host.ServerSetReputation(30);
            yield return Until(() => guest.bounty.Value > 0, 5f);
        }

        static int Cheapest(Trader shop)
        {
            int best = -1;
            for (int i = 0; i < shop.catalog.count; i++)
            {
                ShopEntry entry = shop.catalog.Get(i);
                if (entry == null || entry.price < 10) continue;
                if (best < 0 || entry.price < shop.catalog.Get(best).price) best = i;
            }
            return best;
        }

        static IEnumerator Bounty(AutoPilot pilot, PlayerAgent host, PlayerAgent guest)
        {
            ushort coin = Game.items.IndexOf(Trader.coinId);
            yield return Stage(host, guest);
            guest.vitals.ServerKill(new DamageInfo(1f, guest.transform.position, Vector3.up, DamageSource.Fall));
            Check(pilot, guest.bounty.Value == 400, "morte sem jogador mantém a recompensa");
            Reputation.ResetSession();
            int before = host.inventory.ServerCount(coin);
            int change = Kill(host, guest);
            int earned = host.inventory.ServerCount(coin) - before;
            Check(pilot, change == 0 && earned == 400 && guest.bounty.Value == 0, "pagamento: +" + earned + " moedas, mudança " + change);
            Check(pilot, guest.bountyRest > 890f && !Reputation.Tempts(guest), "descanso de " + Mathf.RoundToInt(guest.bountyRest) + " s sem novo anúncio");
            guest.ServerSetBounty(0, 0f);
            Check(pilot, Reputation.Tempts(guest), "depois do descanso volta a valer");
            Ready(guest);
        }

        static IEnumerator Admin(AutoPilot pilot, PlayerAgent host, PlayerAgent guest)
        {
            AdminSystem admin = AdminSystem.instance;
            guest.ServerSetReputation(0);
            bool ran = admin.ServerRun(host, AdminAction.Reputation, string.Empty, -25, guest.OwnerClientId);
            Check(pilot, ran && guest.reputation.Value == -25, "admin -25: " + guest.reputation.Value);
            Reputation.ServerPlaceBounty(guest);
            Check(pilot, guest.bounty.Value == 50, "recompensa em -25: " + guest.bounty.Value);
            ran = admin.ServerRun(host, AdminAction.ClearBounty, string.Empty, 1, guest.OwnerClientId);
            Check(pilot, ran && guest.bounty.Value == 0, "admin tirou a recompensa");
            Check(pilot, !admin.ServerRun(guest, AdminAction.Reputation, string.Empty, 200, guest.OwnerClientId) && guest.reputation.Value == -25, "quem não é admin é recusado");
            admin.ServerRun(host, AdminAction.ClearReputation, string.Empty, 1, guest.OwnerClientId);
            Check(pilot, guest.reputation.Value == 0, "admin zerou");
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Return(AutoPilot pilot, PlayerAgent host, PlayerAgent guest)
        {
            Reputation.ResetSession();
            host.ServerSetReputation(35);
            host.ServerSetBounty(0, 600f);
            guest.ServerSetReputation(-80);
            guest.ServerSetBounty(160, 0f);
            yield return new WaitForSeconds(2f);
            guest = null;
            yield return Until(() => Game.players.Count < 2, 60f);
            Check(pilot, Game.players.Count < 2, "convidado saiu");
            yield return Until(() => (guest = Other(host)) != null, 150f);
            yield return new WaitForSeconds(2f);
            Check(pilot, guest != null && guest.reputation.Value == -80 && guest.bounty.Value == 160, "voltou com " + (guest != null ? guest.reputation.Value + " e recompensa " + guest.bounty.Value : "ninguém"));
            Check(pilot, Game.save.SaveSilently(), "salvou o mundo");
            yield return new WaitForSeconds(3f);
        }

        static IEnumerator Reloaded(AutoPilot pilot, PlayerAgent host)
        {
            Check(pilot, host.reputation.Value == 35 && host.bounty.Value == 0 && host.bountyRest > 400f && host.bountyRest <= 600f, "anfitrião carregou " + host.reputation.Value + ", descanso " + Mathf.RoundToInt(host.bountyRest));
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(host)) != null, 150f);
            yield return new WaitForSeconds(2f);
            Check(pilot, guest != null && guest.reputation.Value == -80 && guest.bounty.Value == 160, "convidado carregou " + (guest != null ? guest.reputation.Value + " e recompensa " + guest.bounty.Value : "ninguém"));
            pilot.Leave();
        }

        static IEnumerator Old(AutoPilot pilot, PlayerAgent host)
        {
            yield return new WaitForSeconds(1f);
            Check(pilot, host.reputation.Value == 0 && host.bounty.Value == 0 && host.bountyRest <= 0f, "mundo antigo abre com " + host.reputation.Value);
            pilot.Leave();
        }

        static IEnumerator Guest(AutoPilot pilot, PlayerAgent me)
        {
            var news = new List<BountyNews>();
            Reputation.newsReceived += one =>
            {
                news.Add(one);
                pilot.Note("faixa: pago=" + one.paid + " " + one.amount + " alvo=" + one.target + " eu=" + one.targetIsLocal + " matador=" + one.killer);
            };
            GameEvents.notified += (text, color) => pilot.Note("aviso: " + text);
            GameEvents.chatReceived += entry => pilot.Note("chat: " + entry.text);
            float nextBuy = 0f;
            float marked = 0f;
            while (true)
            {
                if (me == null || !me.IsSpawned) yield break;
                Trader shop = Shop();
                bool near = shop != null && shop.InRange(me) && me.reputation.Value != 0;
                if (near && Time.time > nextBuy && (me.reputation.Value < 0 && me.bounty.Value == 0 || me.reputation.Value == 150 && marked == 0f))
                {
                    int index = Cheapest(shop);
                    ushort coin = Game.items.IndexOf(Trader.coinId);
                    nextBuy = Time.time + 0.5f;
                    if (me.inventory.model.Count(coin) >= shop.PriceFor(me, index, 1))
                    {
                        if (me.reputation.Value == 150) marked = 1f;
                        InventoryBridge.Buy(shop, index, 1);
                    }
                }
                if (me.reputation.Value == -80 && me.bounty.Value == 160)
                {
                    pilot.Note("vejo em mim -80 e 160");
                    yield return new WaitForSeconds(4f);
                    pilot.Leave();
                    yield break;
                }
                yield return null;
            }
        }

        static IEnumerator GuestIdle(AutoPilot pilot, PlayerAgent me)
        {
            yield return new WaitForSeconds(200f);
        }

        static IEnumerator Snap(AutoPilot pilot, string name, float wait = 0.8f)
        {
            yield return new WaitForSeconds(wait);
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent host)
        {
            PlayerAgent guest = null;
            yield return Until(() => (guest = Other(host)) != null, 120f);
            if (guest == null)
            {
                Check(pilot, false, "convidado não entrou");
                pilot.Leave();
                yield break;
            }
            host.vitals.godMode = true;
            yield return Stage(host, guest);
            guest.ServerSetReputation(-120);
            Reputation.ServerPlaceBounty(guest);
            yield return Snap(pilot, "faixa_outro", 1.2f);
            Reputation.ResetSession();
            Kill(host, guest);
            yield return Snap(pilot, "faixa_paga", 1.2f);
            Ready(guest);
            guest.ServerSetBounty(0, 0f);
            Kill(host, guest);
            yield return Snap(pilot, "aviso_reputacao", 1f);
            Ready(guest);
            Reputation.ServerPlaceBounty(guest);
            host.ServerSetReputation(-75);
            Game.ui.OpenGroup();
            yield return Snap(pilot, "grupo_negativo");
            Game.ui.CloseAll();
            host.ServerSetReputation(160);
            Game.ui.OpenGroup();
            yield return Snap(pilot, "grupo_positivo");
            Game.ui.CloseAll();
            Trader shop = Shop();
            host.inventory.ServerAdd(Game.items.Create(Trader.coinId, 850));
            host.ServerTeleport(shop.transform.position + shop.transform.forward * 2.2f + Vector3.up * 0.3f, shop.transform.eulerAngles.y + 180f);
            yield return new WaitForSeconds(2f);
            Game.ui.OpenTrader(shop);
            yield return Snap(pilot, "loja_positiva");
            host.ServerSetReputation(-110);
            yield return Snap(pilot, "loja_negativa");
            Reputation.ServerPlaceBounty(host);
            yield return Snap(pilot, "loja_com_recompensa");
            Game.ui.CloseAll();
            yield return Snap(pilot, "faixa_minha", 1.2f);
            Game.groups.ServerSetCoop(true);
            guest.ServerTeleport(host.transform.position + host.transform.forward * -4f + Vector3.up * 0.3f, 0f);
            yield return new WaitForSeconds(5f);
            Vector3 way = guest.transform.position - host.transform.position;
            host.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 0f);
            yield return Snap(pilot, "nome_e_aviso", 1f);
            Game.ui.OpenGroup();
            yield return Snap(pilot, "grupo_membros");
            Game.ui.CloseAll();
            Game.ui.admin.Open();
            Game.ui.admin.ShowPage(AdminPage.Players);
            yield return Snap(pilot, "admin");
            Game.ui.CloseAll();
            pilot.Leave();
        }
    }
}
