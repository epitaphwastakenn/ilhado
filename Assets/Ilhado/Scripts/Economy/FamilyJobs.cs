using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class FamilyJobs
    {
        public const float reach = 4.5f;
        public const float restSeconds = 480f;
        public const float lateShare = 0.4f;
        const int codeStep = 64;
        const float farEnough = 180f;
        const float offerReach = 2.5f;
        const float offerMinutes = 6000f;
        const float baseSeconds = 480f;
        const float secondsPerMeter = 0.6f;
        const int basePay = 80;
        const float payPerMeter = 0.32f;
        const int topPay = 600;

        static readonly List<PieceHooks.Hook> pickups = new List<PieceHooks.Hook>();
        static readonly List<PieceHooks.Hook> deliveries = new List<PieceHooks.Hook>();
        static readonly Dictionary<int, float> restUntil = new Dictionary<int, float>();
        static readonly Dictionary<ushort, float> deadlines = new Dictionary<ushort, float>();
        static int version = -1;
        static float offerTimer;

        public static IReadOnlyList<PieceHooks.Hook> targets { get { Read(); return deliveries; } }
        public static IReadOnlyList<PieceHooks.Hook> origins { get { Read(); return pickups; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetSession()
        {
            restUntil.Clear();
            deadlines.Clear();
            offerTimer = 0f;
            version = -1;
        }

        static void Read()
        {
            if (version == PieceHooks.version) return;
            version = PieceHooks.version;
            pickups.Clear();
            deliveries.Clear();
            PieceHooks.Collect(MafiaRules.packageHook, pickups);
            PieceHooks.Collect(MafiaRules.deliveryHook, deliveries);
            if (deliveries.Count > codeStep) deliveries.RemoveRange(codeStep, deliveries.Count - codeStep);
        }

        public static ushort Code(int pickup, int delivery) => (ushort)(1 + pickup * codeStep + delivery);

        public static int TargetOf(ushort code)
        {
            Read();
            return code == 0 || deliveries.Count == 0 ? -1 : (code - 1) % codeStep % deliveries.Count;
        }

        public static float Distance(ushort code)
        {
            int target = TargetOf(code);
            if (target < 0 || pickups.Count == 0) return 0f;
            Vector3 gap = deliveries[target].position - pickups[(code - 1) / codeStep % pickups.Count].position;
            return new Vector2(gap.x, gap.z).magnitude;
        }

        public static int Pay(ushort code) => Mathf.Min(topPay, Mathf.RoundToInt((basePay + Distance(code) * payPerMeter) / 10f) * 10);

        public static float Seconds(ushort code) => baseSeconds + Distance(code) * secondsPerMeter;

        public static bool TryHeld(PlayerAgent player, out ItemLocation at, out ItemStack stack, int target = -1)
        {
            at = default;
            stack = default;
            InventoryModel model = player != null && player.inventory != null ? player.inventory.model : null;
            ushort item = Game.items != null ? Game.items.IndexOf(MafiaRules.packageId) : (ushort)0;
            if (model == null || item == 0) return false;
            for (int p = 0; p <= (int)InventoryPage.Backpack; p++)
            {
                InventoryModel.Grid page = model.Page((InventoryPage)p);
                if (page == null) continue;
                for (int i = 0; i < page.items.Count; i++)
                {
                    GridItem entry = page.items[i];
                    if (entry.stack.item != item || entry.stack.data == 0 || target >= 0 && TargetOf(entry.stack.data) != target) continue;
                    at = ItemLocation.AtPage((InventoryPage)p, entry.x, entry.y);
                    stack = entry.stack;
                    return true;
                }
            }
            return false;
        }

        public static string PlaceName(int target)
        {
            if (target < 0 || target >= deliveries.Count || Game.pois == null) return "outro lugar";
            int site = deliveries[target].site;
            IReadOnlyList<PoiInfo> pois = Game.pois.pois;
            return pois != null && site >= 0 && site < pois.Count && !string.IsNullOrEmpty(pois[site].name) ? pois[site].name : "outro lugar";
        }

        public static void ServerTick(float dt)
        {
            Read();
            offerTimer -= dt;
            if (offerTimer <= 0f)
            {
                offerTimer = 3f;
                Offer();
            }
            List<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++) if (players[i] != null && players[i].IsSpawned) Follow(players[i], players[i].family, dt);
        }

        static bool Offered(Vector3 place, ushort item)
        {
            IReadOnlyList<WorldItem> all = WorldItem.all;
            for (int i = 0; i < all.Count; i++) if (all[i] != null && all[i].IsSpawned && all[i].stack.Value.item == item && (all[i].transform.position - place).sqrMagnitude < offerReach * offerReach) return true;
            return false;
        }

        static void Offer()
        {
            ushort item = Game.items != null ? Game.items.IndexOf(MafiaRules.packageId) : (ushort)0;
            if (item == 0 || deliveries.Count == 0) return;
            for (int i = 0; i < pickups.Count; i++)
            {
                if (Offered(pickups[i].position, item))
                {
                    restUntil[i] = Time.time + restSeconds;
                    continue;
                }
                if (restUntil.TryGetValue(i, out float until) && Time.time < until) continue;
                int target = Choose(pickups[i].position);
                if (target < 0) continue;
                ushort code = Code(i, target);
                deadlines.Remove(code);
                WorldItem offer = WorldItem.ServerSpawn(new ItemStack(item, 1, code), pickups[i].position + Vector3.up * 0.3f);
                if (offer != null) offer.lifetimeMinutes = offerMinutes;
                restUntil[i] = Time.time + restSeconds;
            }
        }

        static int Choose(Vector3 from)
        {
            int choice = -1;
            int farthest = -1;
            float most = offerReach * 4f;
            int seen = 0;
            for (int i = 0; i < deliveries.Count; i++)
            {
                Vector3 gap = deliveries[i].position - from;
                float distance = new Vector2(gap.x, gap.z).magnitude;
                if (distance > most)
                {
                    most = distance;
                    farthest = i;
                }
                if (distance < farEnough) continue;
                seen++;
                if (Random.Range(0, seen) == 0) choice = i;
            }
            return choice >= 0 ? choice : farthest;
        }

        static void Follow(PlayerAgent player, FamilyRecord record, float dt)
        {
            if (!player.isAlive || !TryHeld(player, out _, out ItemStack stack) || TargetOf(stack.data) < 0)
            {
                if (record.package != 0) record.call = -1f;
                record.package = 0;
                record.packageSeen = 0f;
                record.packageLeft = 0f;
                return;
            }
            ushort code = stack.data;
            if (record.package != code)
            {
                record.package = code;
                bool known = deadlines.TryGetValue(code, out float left);
                if (!known) left = record.packageLeft > 0f ? record.packageLeft : Seconds(code);
                record.packageLeft = left;
                deadlines[code] = left;
                if (!known) record.call = Random.Range(50f, 110f);
                MafiaRules.Tell(player, "Pacote da Família: entregue em " + PlaceName(TargetOf(code)) + " por " + Pay(code) + " moedas. Não deixe a polícia ver.", UiTheme.accent);
            }
            float before = record.packageLeft;
            record.packageLeft = Mathf.Max(0f, before - dt);
            deadlines[code] = record.packageLeft;
            if (before > 0f && record.packageLeft <= 0f) MafiaRules.Tell(player, "O pacote atrasou. A Família ainda paga, mas só " + LatePay(code) + " moedas.", UiTheme.bad);
            Notice(player, record, dt);
        }

        static void Notice(PlayerAgent player, FamilyRecord record, float dt)
        {
            if (PoliceWatch.IsWanted(player.OwnerClientId))
            {
                record.packageSeen = 0f;
                return;
            }
            Enemy officer = FamilyHunt.PackageWitness(player);
            record.packageSeen = officer != null ? record.packageSeen + dt : Mathf.Max(0f, record.packageSeen - dt * 0.4f);
            if (officer != null && !officer.isHostile) officer.Investigate(player.transform.position, false);
            if (record.packageSeen < 1.6f) return;
            record.packageSeen = 0f;
            PoliceWatch.Recognize(player, officer, "A polícia viu o pacote lacrado e está atrás de você!");
        }

        static int LatePay(ushort code) => Mathf.RoundToInt(Pay(code) * lateShare / 10f) * 10;

        public static void ServerDeliver(PlayerAgent player, int target)
        {
            Read();
            if (!Game.isServer || player == null || !player.isAlive || target < 0 || target >= deliveries.Count) return;
            if ((player.transform.position - deliveries[target].position).sqrMagnitude > reach * reach) return;
            if (!TryHeld(player, out ItemLocation at, out ItemStack stack, target)) return;
            ushort code = stack.data;
            bool late = deadlines.TryGetValue(code, out float left) && left <= 0f;
            int amount = late ? LatePay(code) : Pay(code);
            ushort coin = Game.items.IndexOf(Trader.coinId);
            ItemDefinition definition = Game.items.Get(coin);
            if (definition == null || !player.inventory.ServerTake(at, 1, out _)) return;
            deadlines.Remove(code);
            player.family.package = 0;
            player.family.packageLeft = 0f;
            player.family.call = -1f;
            bool dropped = Trader.Give(player, coin, definition, amount);
            MafiaRules.Tell(player, "Pacote entregue. A Família pagou " + amount + " moedas" + (late ? " pelo atraso." : ".") + (dropped ? " Sem espaço: moedas no chão." : string.Empty), UiTheme.good);
        }
    }
}
