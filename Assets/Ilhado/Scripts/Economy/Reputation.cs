using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct BountyNews
    {
        public bool paid;
        public int amount;
        public string target;
        public string killer;
        public bool targetIsLocal;
        public bool killerIsLocal;
    }

    [NoAutoStaticsCleanup]
    public static class Reputation
    {
        public const int limit = 200;
        public const int killStep = 10;
        public const int wantedStep = 5;
        public const int coinsPerPoint = 2;
        public const float fightSeconds = 45f;
        public const float repeatSeconds = 600f;
        public const float bountyRestSeconds = 900f;
        public const float lowestRisk = 0.1f;
        public const float highestRisk = 0.5f;
        const float missRange = 2f;
        const float missClosest = 3f;
        const float preyRange = 8f;
        const float bossRange = 30f;
        const float bodyHeight = 1.7f;
        const float flameReach = 25f;

        static readonly int[] tierPoints = { 25, 50, 100, 150 };
        static readonly int[] tierDiscounts = { 5, 10, 20, 30 };
        static readonly string[] badTiers = { "Encrenqueiro", "Bandido", "Fora da lei", "Inimigo público" };
        static readonly string[] goodTiers = { "Confiável", "Respeitado", "Protetor", "Lenda viva" };

        struct Fight
        {
            public string starter;
            public float last;
        }

        static readonly Dictionary<(string, string), Fight> fights = new Dictionary<(string, string), Fight>();
        static readonly Dictionary<(string, string), float> counted = new Dictionary<(string, string), float>();

        public static event Action<BountyNews> newsReceived;

        public static void ResetSession()
        {
            fights.Clear();
            counted.Clear();
        }

        public static int Tier(int points)
        {
            int size = Mathf.Abs(points);
            int tier = 0;
            while (tier < tierPoints.Length && size >= tierPoints[tier]) tier++;
            return points < 0 ? -tier : tier;
        }

        public static string TierName(int points)
        {
            int tier = Tier(points);
            return tier == 0 ? "Sem fama" : tier < 0 ? badTiers[-tier - 1] : goodTiers[tier - 1];
        }

        public static int Discount(int points)
        {
            int tier = Mathf.Abs(Tier(points));
            return tier == 0 ? 0 : tierDiscounts[tier - 1];
        }

        public static float BountyRisk(int points) => points > -tierPoints[0] ? 0f : Mathf.Lerp(lowestRisk, highestRisk, Mathf.InverseLerp(tierPoints[0], limit, -points));

        public static int BountyValue(int points) => points >= 0 ? 0 : Mathf.RoundToInt(-points * coinsPerPoint / 10f) * 10;

        public static string Signed(int points) => points > 0 ? "+" + points : points.ToString();

        public static Color ColorOf(int points) => Tier(points) == 0 ? UiTheme.textSoft : points < 0 ? UiTheme.bad : UiTheme.good;

        public static void ReportHurt(DamageInfo info, PlayerAgent victim)
        {
            if (!info.fromPlayer || victim == null || victim.OwnerClientId == info.attackerClientId) return;
            PlayerAgent attacker = Game.FindPlayer(info.attackerClientId);
            if (attacker != null && Deliberate(info, attacker, victim.transform.position)) Provoke(attacker, victim);
        }

        static bool Deliberate(DamageInfo info, PlayerAgent attacker, Vector3 place) => !info.indirect && (info.source != DamageSource.Fire || (attacker.transform.position - place).sqrMagnitude <= flameReach * flameReach);

        public static void ReportHurt(DamageInfo info, Vehicle vehicle)
        {
            if (!info.fromPlayer || vehicle == null || Game.players.Count < 2) return;
            PlayerAgent attacker = Game.FindPlayer(info.attackerClientId);
            if (attacker == null || !Deliberate(info, attacker, vehicle.transform.position)) return;
            for (int i = 0; i < vehicle.seats.Length; i++)
            {
                PlayerAgent occupant = vehicle.seats[i].occupant;
                if (occupant != null && occupant.isAlive && DamageSystem.PlayersHostile(attacker, occupant)) Provoke(attacker, occupant);
            }
        }

        public static void ReportShot(ulong shooterId, Vector3 from, Vector3 to)
        {
            if (Game.players.Count < 2 || !DamageSystem.pvpEnabled) return;
            Vector3 path = to - from;
            float length = path.sqrMagnitude;
            if (length < 0.0001f) return;
            PlayerAgent shooter = Game.FindPlayer(shooterId);
            if (shooter == null) return;
            for (int i = 0; i < Game.players.Count; i++)
            {
                PlayerAgent victim = Game.players[i];
                if (victim == null || victim.OwnerClientId == shooterId || !victim.IsSpawned || !victim.isAlive) continue;
                Vector3 feet = victim.transform.position;
                Vector3 near = from + path * Mathf.Clamp01(Vector3.Dot(feet + Vector3.up * bodyHeight * 0.5f - from, path) / length);
                var body = new Vector3(feet.x, Mathf.Clamp(near.y, feet.y, feet.y + bodyHeight), feet.z);
                if ((near - body).sqrMagnitude > missRange * missRange) continue;
                if (FightIsLive(shooter, victim) || MeantFor(shooter, victim, near, body)) Provoke(shooter, victim);
            }
        }

        static bool MeantFor(PlayerAgent shooter, PlayerAgent victim, Vector3 near, Vector3 body)
        {
            if ((shooter.transform.position - body).sqrMagnitude < missClosest * missClosest) return false;
            if (!DamageSystem.PlayersHostile(shooter, victim)) return false;
            if (Game.enemies != null && Game.enemies.FindNearest(body, preyRange, null) != null) return false;
            for (int i = 0; i < BossBase.all.Count; i++)
            {
                BossBase boss = BossBase.all[i];
                if (boss != null && boss.IsSpawned && boss.isAlive && (boss.transform.position - body).sqrMagnitude < bossRange * bossRange) return false;
            }
            return !Physics.Linecast(near, body + Vector3.up * 0.05f, DamageSystem.coverMask, QueryTriggerInteraction.Ignore);
        }

        static (string, string) Pair(PlayerAgent one, PlayerAgent two) => string.CompareOrdinal(one.displayName, two.displayName) < 0 ? (one.displayName, two.displayName) : (two.displayName, one.displayName);

        static bool FightIsLive(PlayerAgent one, PlayerAgent two) => fights.TryGetValue(Pair(one, two), out Fight fight) && Time.time - fight.last <= fightSeconds;

        static void Provoke(PlayerAgent attacker, PlayerAgent victim)
        {
            (string, string) key = Pair(attacker, victim);
            float now = Time.time;
            if (!fights.TryGetValue(key, out Fight fight) || now - fight.last > fightSeconds) fight = new Fight { starter = attacker.displayName };
            fight.last = now;
            fights[key] = fight;
        }

        public static bool Started(PlayerAgent attacker, PlayerAgent victim) => !FightIsLive(attacker, victim) || fights[Pair(attacker, victim)].starter == attacker.displayName;

        public static void ServerKilled(DamageInfo info, PlayerAgent victim)
        {
            if (!Game.isServer || !info.fromPlayer || victim == null) return;
            PlayerAgent killer = Game.FindPlayer(info.attackerClientId);
            if (!DamageSystem.PlayersHostile(killer, victim)) return;
            if (victim.bounty.Value > 0)
            {
                Pay(killer, victim);
                return;
            }
            bool wanted = PoliceWatch.IsWanted(victim.OwnerClientId);
            bool started = Started(killer, victim);
            string name = victim.displayName;
            (string, string) key = (killer.displayName, name);
            if (counted.TryGetValue(key, out float last) && Time.time - last < repeatSeconds)
            {
                Tell(killer, "Sua reputação não mudou: você já matou " + name + " há menos de 10 minutos.", UiTheme.textDim);
                return;
            }
            counted[key] = Time.time;
            int change = (started ? wanted ? 0 : -killStep : killStep) + (wanted ? wantedStep : 0);
            if (change < 0 && MafiaRules.FullSuit(killer))
            {
                Tell(killer, "Sua reputação não mudou: a Família apagou o rastro de " + name + ".", UiTheme.accent);
                return;
            }
            int before = killer.reputation.Value;
            killer.ServerSetReputation(before + change);
            int real = killer.reputation.Value - before;
            string reason = started ? wanted ? "a polícia estava atrás de " + name : "você atacou " + name + " primeiro" : wanted ? name + " atacou primeiro e a polícia estava atrás" : name + " atacou primeiro";
            if (real == 0) Tell(killer, "Sua reputação já está no limite (" + Signed(before) + "): " + reason + ".", UiTheme.textDim);
            else Tell(killer, Signed(real) + " de reputação: " + reason + ".", real > 0 ? UiTheme.good : UiTheme.bad);
        }

        static void Tell(PlayerAgent player, string text, Color color)
        {
            if (Game.chat != null) Game.chat.ServerNotify(player.OwnerClientId, text, color);
        }

        public static bool ServerTempt(PlayerAgent customer) => Tempts(customer) && UnityEngine.Random.value < BountyRisk(customer.reputation.Value) && ServerPlaceBounty(customer);

        public static bool Tempts(PlayerAgent customer) => customer != null && DamageSystem.pvpEnabled && customer.bounty.Value == 0 && customer.bountyRest <= 0f && BountyRisk(customer.reputation.Value) > 0f;

        public static bool ServerPlaceBounty(PlayerAgent target)
        {
            if (!Game.isServer || target == null || target.bounty.Value > 0) return false;
            int amount = BountyValue(target.reputation.Value);
            if (amount <= 0) return false;
            target.bounty.Value = amount;
            if (Game.chat != null) Game.chat.ServerAnnounce("Recompensa: " + amount + " moedas pela cabeça de " + target.displayName + ".");
            target.ServerSpreadNews(false, amount, null);
            return true;
        }

        static void Pay(PlayerAgent killer, PlayerAgent victim)
        {
            int amount = victim.bounty.Value;
            victim.ServerSetBounty(0, bountyRestSeconds);
            ItemDatabase items = Game.items;
            ushort coin = items != null ? items.IndexOf(Trader.coinId) : (ushort)0;
            ItemDefinition definition = coin != 0 ? items.Get(coin) : null;
            bool dropped = definition != null && Trader.Give(killer, coin, definition, amount);
            Tell(killer, "Você recebeu " + amount + " moedas pela cabeça de " + victim.displayName + ". Sua reputação não muda." + (dropped ? " Sem espaço: moedas no chão." : string.Empty), UiTheme.accent);
            if (Game.chat != null) Game.chat.ServerAnnounce("Recompensa paga: " + killer.displayName + " recebeu " + amount + " moedas pela cabeça de " + victim.displayName + ".");
            victim.ServerSpreadNews(true, amount, killer);
        }

        public static void RaiseNews(BountyNews news) => newsReceived?.Invoke(news);
    }
}
