using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Ilhado
{
    public static partial class AutoPilot6BASE
    {
        internal static void ClosedRoom(AutoPilot current, PlayerAgent agent, Vector3 center)
        {
            pilot = current;
            player = agent;
            Room("madeira", center);
        }
    }

    public class FamilyStandIns : MonoBehaviour
    {
        static readonly (string id, string stand, string name)[] all = { (MafiaRules.hatId, "bone", "Chapéu provisório"), (MafiaRules.shirtId, "camiseta", "Camisa provisória"), (MafiaRules.coatId, "colete_tatico", "Sobretudo provisório"), (MafiaRules.pantsId, "calca_cargo", "Calça provisória"), (MafiaRules.packageId, "mapa_tesouro", "Pacote provisório") };

        public static int made { get; private set; }

        public static void Begin()
        {
            if (!Environment.GetCommandLineArgs().Any(arg => arg == "-familia" || arg == "-regrasRede87")) return;
            var holder = new GameObject("FamiliaProvisoria");
            DontDestroyOnLoad(holder);
            holder.AddComponent<FamilyStandIns>();
        }

        void Update()
        {
            if (Game.items == null || Game.items.count < 10) return;
            foreach ((string id, string stand, string name) in all)
            {
                if (Game.items.IndexOf(id) != 0) continue;
                ItemDefinition copy = Instantiate(Game.items.Find(stand));
                copy.id = id;
                copy.name = id;
                copy.displayName = name;
                copy.maxStack = 1;
                Game.items.items = Game.items.items.Append(copy).ToArray();
                Game.items.Rebuild();
                made++;
            }
            Destroy(gameObject);
        }
    }

    public static class AutoPilot88FAMILIA
    {
        static readonly string[] suit = { MafiaRules.hatId, MafiaRules.shirtId, MafiaRules.coatId, MafiaRules.pantsId };

        static AutoPilot pilot;
        static PlayerAgent player;
        static int good;
        static int bad;
        static readonly List<string> heard = new List<string>();

        public static void Register()
        {
            FamilyStandIns.Begin();
            AutoPilot.RegisterMode("familia", (current, agent, t) => Start(current, agent, t, Alone()));
            AutoPilot.RegisterMode("regrasRede87", (current, agent, t) => Start(current, agent, t, Game.isHost ? Hosted() : Visited()));
            AutoPilot.ShareMode("regrasRede87");
        }

        static void Start(AutoPilot current, PlayerAgent agent, float t, IEnumerator script)
        {
            if (t < 2f || !current.Once("familia")) return;
            current.Once("timeout");
            pilot = current;
            player = agent;
            good = bad = 0;
            heard.Clear();
            GameEvents.notified += (text, color) => heard.Add(text);
            current.StartCoroutine(Whole(script));
        }

        static IEnumerator Whole(IEnumerator script)
        {
            pilot.Note("itens provisórios: " + FamilyStandIns.made);
            yield return Guard(script);
            pilot.Note($"FAMILIA concluido: {good} OK, {bad} FALHA");
            pilot.Leave();
        }

        static IEnumerator Guard(IEnumerator script)
        {
            var stack = new Stack<IEnumerator>();
            stack.Push(script);
            while (stack.Count > 0)
            {
                bool more;
                try
                {
                    more = stack.Peek().MoveNext();
                }
                catch (Exception problem)
                {
                    Check(false, "parou no meio: " + problem.Message + " " + problem.StackTrace.Split('\n')[0]);
                    stack.Pop();
                    continue;
                }
                if (!more) stack.Pop();
                else if (stack.Peek().Current is IEnumerator inner) stack.Push(inner);
                else yield return stack.Peek().Current;
            }
        }

        static void Check(bool ok, string text)
        {
            if (ok) good++;
            else bad++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
            Debug.Log("[Familia] " + (ok ? "OK " : "FALHA ") + text);
        }

        static IEnumerator Until(Func<bool> done, float seconds)
        {
            for (float end = Time.time + seconds; Time.time < end && !done();) yield return null;
        }

        static bool Heard(string part) => heard.Any(text => text.Contains(part));

        static void Dress(PlayerAgent who, int pieces)
        {
            ItemStack[] equipment = who.inventory.model.equipment;
            for (int i = 0; i < suit.Length; i++) equipment[(int)ItemRules.SlotFor(Game.items.Find(suit[i]).clothingSlot)] = i < pieces ? Game.items.Create(suit[i], 1) : ItemStack.empty;
            DebugCheats.Give(who, "bandagem", 1);
        }

        static Vector3 Ground(Vector3 point)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z);
            return point;
        }

        static List<Vector3> Sites()
        {
            var found = new List<Vector3>();
            foreach (PoiInfo poi in Game.pois.pois)
            {
                for (int k = 0; k < 24; k++)
                {
                    float angle = k * Mathf.PI / 12f;
                    Vector3 point = Ground(poi.position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (poi.radius + 26f));
                    if (!Game.terrain.IsLand(point.x, point.z) || Game.terrain.IsCaveFootprint(point.x, point.z) || Game.terrain.GetNormal(point.x, point.z).y < 0.97f || Game.pois.IsSafeZone(point) || Deadzone.Contains(point, 90f) || Game.pois.IsInsidePoi(point, 20f) || MafiaRules.InEstate(point) || PieceHooks.all.Any(one => (one.position - point).sqrMagnitude < 14400f)) continue;
                    if (point.y < Game.terrain.WaterLevelAt(point.x, point.z) + 1f || Physics.CheckSphere(point + Vector3.up * 1.6f, 1.2f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) continue;
                    found.Add(point);
                    break;
                }
            }
            float reach = Game.terrain.mapWorldSize * 0.5f - 60f;
            for (float z = -reach; z < reach && found.Count < 12; z += 37f)
            {
                for (float x = -reach; x < reach && found.Count < 12; x += 37f)
                {
                    Vector3 point = Ground(new Vector3(x, 0f, z));
                    if (!Game.terrain.IsLand(x, z) || Game.terrain.IsCaveFootprint(x, z) || Game.terrain.GetNormal(x, z).y < 0.97f || Game.pois.IsSafeZone(point) || Deadzone.Contains(point, 90f) || Game.pois.IsInsidePoi(point, 8f) || MafiaRules.InEstate(point)) continue;
                    if (point.y < Game.terrain.WaterLevelAt(x, z) + 1f || found.Any(one => (one - point).sqrMagnitude < 10000f) || Physics.CheckSphere(point + Vector3.up * 1.6f, 1.2f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) continue;
                    found.Add(point);
                }
            }
            return found;
        }

        static string Officers()
        {
            var near = Game.enemies.active.Where(one => one != null && one.isPolice && one.isAlive && (one.transform.position - player.transform.position).sqrMagnitude < 8100f).Select(one => $"{Vector3.Distance(one.transform.position, player.transform.position):0} m{(one.target == player ? " atrás" : string.Empty)}{(player.family.squad.Contains(one) ? " da patrulha" : string.Empty)}");
            return $"sem ver há {PoliceWatch.Unseen(player.OwnerClientId):0} s, caçada {player.family.phase}, policiais: {string.Join(", ", near)}";
        }

        static void Hook(string tag, Vector3 position, float half = 1f)
        {
            var spot = new AbismoSet.Spot { kind = PieceHooks.prefix + tag, position = Vector3.zero, size = new Vector3(half, half, 0f) };
            PieceHooks.Add(spot, position, 0f, 0);
        }

        static void HookTown(List<Vector3> sites)
        {
            if (RealJobs()) return;
            Hook(MafiaRules.packageHook, sites[0]);
            Hook(MafiaRules.deliveryHook, sites[sites.Count - 1]);
            Hook(MafiaRules.deliveryHook, sites[sites.Count / 2]);
        }

        static bool RealJobs() => FamilyJobs.origins.Count > 0 && FamilyJobs.targets.Count > 1;

        static void Undo(PieceHooks.Hook[] kept)
        {
            PieceHooks.Clear();
            foreach (PieceHooks.Hook hook in kept) PieceHooks.Add(new AbismoSet.Spot { kind = PieceHooks.prefix + hook.tag, size = hook.size }, hook.position, hook.yaw, hook.site);
        }

        static WorldItem Parcel()
        {
            ushort item = Game.items.IndexOf(MafiaRules.packageId);
            return WorldItem.all.FirstOrDefault(one => one != null && one.IsSpawned && one.stack.Value.item == item && one.stack.Value.data != 0);
        }

        static Vector3 Beside(Vector3 spot)
        {
            foreach (float away in new[] { 1.1f, 0.8f, 1.5f })
            {
                for (int k = 0; k < 16; k++)
                {
                    Vector3 place = spot + Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward * away;
                    if (!Physics.Raycast(place + Vector3.up * 0.9f, Vector3.down, out RaycastHit floor, 2.4f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    Vector3 feet = floor.point + Vector3.up * 0.05f;
                    if (Physics.CheckCapsule(feet + Vector3.up * 0.45f, feet + Vector3.up * 1.45f, 0.34f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    if (Physics.Linecast(feet + Vector3.up * 1.5f, spot + Vector3.up * 0.25f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    return feet;
                }
            }
            pilot.Note("AVISO sem lugar livre ao lado de " + spot);
            return spot;
        }

        static string Where(PieceHooks.Hook hook) => hook.site >= 0 && hook.site < Game.pois.pois.Count ? Game.pois.pois[hook.site].name : "?";

        static void Survey()
        {
            ushort item = Game.items.IndexOf(MafiaRules.packageId);
            foreach (PieceHooks.Hook hook in FamilyJobs.origins)
            {
                WorldItem there = WorldItem.all.Where(one => one != null && one.stack.Value.item == item).OrderBy(one => (one.transform.position - hook.position).sqrMagnitude).FirstOrDefault();
                float off = there != null ? Vector3.Distance(there.transform.position, hook.position) : 999f;
                bool free = there != null && Beside(there.transform.position) != there.transform.position;
                Check(off < 1f && free, $"pacote em {Where(hook)}: a {off:0.00} m do gancho, alcançável {free}");
            }
            foreach (PieceHooks.Hook hook in FamilyJobs.targets)
            {
                bool floor = Physics.Raycast(hook.position + Vector3.up * 0.9f, Vector3.down, out RaycastHit hit, 2f, Layers.groundMask, QueryTriggerInteraction.Ignore);
                float step = floor ? hit.point.y - hook.position.y : 9f;
                Vector3 feet = hook.position + Vector3.up * Mathf.Max(0f, step + 0.05f);
                bool free = !Physics.CheckCapsule(feet + Vector3.up * 0.45f, feet + Vector3.up * 1.4f, 0.3f, Layers.groundMask, QueryTriggerInteraction.Ignore);
                Check(floor && Mathf.Abs(step) < 0.4f && free, $"entrega em {Where(hook)}: piso a {step:0.00} m, livre {free}");
            }
        }

        static WorldItem Near() => WorldItem.all.FirstOrDefault(one => one != null && one.IsSpawned && one.stack.Value.item == Game.items.IndexOf(MafiaRules.packageId) && one.stack.Value.data != 0 && (one.transform.position - player.transform.position).sqrMagnitude < 9f);

        static int Coins(PlayerAgent who) => who.inventory.ServerCount(Game.items.IndexOf(Trader.coinId));

        static Enemy Guard(Vector3 place, Vector3 look)
        {
            Enemy guard = Game.enemies.ServerSpawn("bandido", place, 3f);
            if (guard == null) return null;
            guard.enemyId = MafiaRules.henchmanId;
            guard.aggroRange = 0f;
            guard.moveSpeed = 0f;
            guard.ServerFace(look - place);
            return guard;
        }

        static IEnumerator Settle(Vector3 place, float yaw = 0f)
        {
            player.ServerTeleport(place + Vector3.up * 0.15f, yaw);
            yield return new WaitForSeconds(0.8f);
        }

        static IEnumerator Alone()
        {
            player.vitals.godMode = true;
            AutoPilot80ALICERCE.SetPhase(0.35f);
            List<Vector3> sites = Sites();
            Check(sites.Count >= 3, $"lugares de teste: {sites.Count}");
            if (sites.Count < 3) yield break;
            yield return OldWorld();
            yield return Sales();
            yield return Notes();
            yield return Cover(sites[1]);
            yield return Shelter(sites[1]);
            yield return Hunts(sites[1]);
            yield return Jobs(sites);
            yield return Saves();
        }

        static IEnumerator OldWorld()
        {
            Dress(player, 4);
            yield return new WaitForSeconds(4f);
            var marks = new List<SupplyMark>();
            if (PieceHooks.all.Count == 0)
            {
                FamilyDelivery.AddMarks(marks);
                Check(Parcel() == null && marks.Count == 0 && FamilyDelivery.current == null, "mundo sem ganchos: nenhum pacote, marca ou entrega");
            }
            else pilot.Note($"mundo com {PieceHooks.all.Count} ganchos");
            Check(MafiaRules.FullSuit(player) && MafiaRules.Disguised(player), "4 peças: traje completo e disfarce");
            Check(Heard("Traje completo da Família"), "aviso ao completar o traje");
        }

        static IEnumerator Sales()
        {
            Trader trader = Object.FindObjectsByType<Trader>().FirstOrDefault(one => one.catalog != null);
            Check(trader != null, "comerciante no mapa");
            if (trader == null) yield break;
            yield return Settle(trader.transform.position + trader.transform.forward * 2.2f);
            ShopEntry entry = trader.catalog.entries.Where(one => one != null && one.item != null && one.item.weapon == null && !one.item.isClothing && one.price >= 40).OrderByDescending(one => one.price / Mathf.Max(1, one.amount)).First();
            int[] paid = new int[5];
            int[] shown = new int[5];
            for (int pieces = 0; pieces <= 4; pieces++)
            {
                player.inventory.ServerClear();
                Dress(player, pieces);
                DebugCheats.Give(player, entry.item.id, 1);
                yield return new WaitForSeconds(0.4f);
                ushort wanted = Game.items.IndexOf(entry.item);
                ItemLocation at = default;
                ItemStack stack = default;
                for (int p = 0; p <= (int)InventoryPage.Backpack && stack.isEmpty; p++) foreach (GridItem one in player.inventory.model.Page((InventoryPage)p).items) if (one.stack.item == wanted) { at = ItemLocation.AtPage((InventoryPage)p, one.x, one.y); stack = one.stack; }
                Game.ui.OpenTrader(trader);
                yield return null;
                var board = Object.FindAnyObjectByType<TraderScreen>();
                board.ShowTab(true);
                yield return new WaitForSeconds(0.3f);
                shown[pieces] = board.OfferShown(entry.item);
                if (pieces == 2)
                {
                    pilot.Shot("comerciante");
                    yield return new WaitForSeconds(0.5f);
                }
                int before = Coins(player);
                trader.RequestSellRpc(at);
                yield return new WaitForSeconds(0.5f);
                paid[pieces] = Coins(player) - before;
                Game.ui.CloseAll();
            }
            Check(paid[0] > 0 && paid[1] == paid[0], $"venda de {entry.item.displayName}: 0 e 1 peça pagam {paid[0]} e {paid[1]}");
            Check(Mathf.Abs(paid[2] - paid[0] * 1.15f) <= 1.2f && paid[4] == paid[2], $"2 e 4 peças pagam {paid[2]} e {paid[4]} (15% a mais)");
            Check(paid.SequenceEqual(shown), "o valor da tela é o valor pago: " + string.Join(" ", shown));
            int cheapest = int.MaxValue;
            int worst = 0;
            player.ServerSetReputation(200);
            for (int i = 0; i < trader.catalog.count; i++)
            {
                ShopEntry one = trader.catalog.Get(i);
                if (one == null || one.item.category == ItemCategory.Currency) continue;
                int gap = trader.PriceFor(player, i, 1) - trader.SellOffer(player, one.item, new ItemStack(Game.items.IndexOf(one.item), one.amount));
                cheapest = Mathf.Min(cheapest, gap);
                if (gap < 0) worst++;
            }
            player.ServerSetReputation(0);
            Check(worst == 0, $"comprar com 30% de desconto e revender nunca dá lucro (menor folga {cheapest})");
        }

        static IEnumerator Notes()
        {
            Dress(player, 4);
            yield return null;
            string tip = InventoryText.SetTip(ClothingSets.Find(MafiaRules.hatId), player.inventory.model.equipment);
            Check(tip.Contains("15%") && tip.Contains("reputação") && tip.Contains("polícia"), "texto do conjunto: " + tip.Replace("\n", " / "));
        }

        static IEnumerator Cover(Vector3 place)
        {
            PieceHooks.Hook[] kept = PieceHooks.all.ToArray();
            yield return Settle(place);
            yield return RealGuard(place);
            player.ServerSetCover(0f);
            Enemy guard = Guard(Ground(place + Vector3.forward * 30f), place);
            yield return new WaitForSeconds(0.4f);
            Game.enemies.ReportShot(player.eyePosition, AttackerKind.Player, player.OwnerClientId, 0.3f);
            Check(MafiaRules.Disguised(player), "tiro com silenciador a 30 m não quebra o disfarce");
            Game.enemies.ReportShot(player.eyePosition, AttackerKind.Player, player.OwnerClientId);
            Check(!MafiaRules.Disguised(player) && player.coverLeft.Value == 300, $"tiro perto de capanga quebra por {player.coverLeft.Value} s");
            yield return null;
            Check(Heard("Seu disfarce caiu"), "aviso de disfarce caído");
            yield return new WaitForSeconds(1f);
            Check(HudFamily.Compose(player, out _, out _).StartsWith("Disfarce caiu"), "indicador: " + HudFamily.Compose(player, out _, out _));
            pilot.Shot("hud_disfarce");
            player.family.cover = 0.4f;
            yield return Until(() => MafiaRules.Disguised(player), 3f);
            Check(MafiaRules.Disguised(player) && Heard("esqueceu o seu rosto"), "o disfarce volta sozinho no fim do prazo");
            DamageSystem.Apply(guard, new DamageInfo(5f, guard.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            Check(!MafiaRules.Disguised(player), "agredir gente da Família quebra");
            player.ServerSetCover(0f);
            Hook(MafiaRules.vaultHook, place, 2f);
            PoliceWatch.ReportTheft(player, place + Vector3.right * 40f);
            Check(MafiaRules.Disguised(player), "pegar coisa longe do cofre não quebra");
            PoliceWatch.ReportTheft(player, place + Vector3.right);
            Check(!MafiaRules.Disguised(player), "mexer no cofre quebra");
            player.ServerSetCover(0f);
            guard.health.Value = 1f;
            DamageSystem.Apply(guard, new DamageInfo(500f, guard.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            Check(!guard.isAlive && MafiaRules.Disguised(player), "matar de uma vez sem ninguém ver mantém o disfarce");
            Hook(MafiaRules.forbiddenHook, place, 4f);
            yield return new WaitForSeconds(3f);
            Check(MafiaRules.Disguised(player) && Heard("Sala proibida"), "sala proibida sem ninguém olhando: só avisa");
            Enemy back = Guard(Ground(place + Vector3.forward * 11f), Ground(place + Vector3.forward * 40f));
            yield return new WaitForSeconds(3f);
            Check(MafiaRules.Disguised(player), "capanga de costas não vê");
            yield return Until(() =>
            {
                back.ServerFace(place - back.transform.position);
                return !MafiaRules.Disguised(player);
            }, 12f);
            Check(!MafiaRules.Disguised(player), "capanga olhando para a sala proibida quebra");
            back.ServerVanish();
            Check(FamilyHunt.Shielded(player), "lugar da Família protege da patrulha");
            Undo(kept);
            player.ServerSetCover(0f);
        }

        static IEnumerator RealGuard(Vector3 place)
        {
            if (Game.enemies.PrefabFor(MafiaRules.henchmanId) == null)
            {
                pilot.Note("AVISO capanga ainda não existe nesta build");
                yield break;
            }
            Dress(player, 4);
            player.ServerSetCover(0f);
            yield return new WaitForSeconds(0.5f);
            Enemy man = Game.enemies.ServerSpawn(MafiaRules.henchmanId, Ground(place + Vector3.forward * 9f), 3f);
            man.ServerFace(place - man.transform.position);
            yield return new WaitForSeconds(7f);
            Check(man.target == null && MafiaRules.Disguised(player), "capanga de verdade a 9 m não ataca quem está disfarçado");
            pilot.DroneShot("capanga_disfarce", place + new Vector3(3.5f, 2.2f, -4f), place + new Vector3(0f, 1f, 4f), 60f, 400f);
            DamageSystem.Apply(man, new DamageInfo(5f, man.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
            yield return Until(() => man.target == player, 8f);
            Check(man.target == player && !MafiaRules.Disguised(player), "depois do tiro ele ataca e o disfarce cai");
            man.ServerVanish();
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Shelter(Vector3 place)
        {
            Check(!FamilyHunt.Shielded(player), "campo aberto não protege");
            Vector3 spot = place + Vector3.right * 9f;
            spot.y = Mathf.Max(Game.terrain.GetHeight(spot.x, spot.z), place.y) + 0.8f;
            AutoPilot6BASE.ClosedRoom(pilot, player, spot);
            yield return Settle(spot);
            Physics.SyncTransforms();
            Check(FamilyHunt.InClosedBase(player.transform.position), "base com porta fechada protege");
            Door door = Object.FindObjectsByType<Door>().OrderBy(one => (one.transform.position - spot).sqrMagnitude).FirstOrDefault();
            if (door != null) foreach (Collider part in door.GetComponentsInChildren<Collider>()) part.enabled = false;
            Physics.SyncTransforms();
            Check(!FamilyHunt.InClosedBase(player.transform.position), "com a porta aberta não protege");
            foreach (StructurePiece piece in Game.building.structures.ToArray()) if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            if (Game.terrain.caves.Count > 0)
            {
                Vector3 deep = default;
                bool inside = false;
                CaveLayout cave = Game.terrain.caves[0];
                for (int i = 0; i < 4000 && !inside; i++)
                {
                    deep = new Vector3(UnityEngine.Random.Range(cave.minX, cave.maxX), UnityEngine.Random.Range(cave.minY, cave.maxY), UnityEngine.Random.Range(cave.minZ, cave.maxZ));
                    inside = Game.terrain.IsInsideCave(deep);
                }
                if (inside)
                {
                    Vector3 kept = player.transform.position;
                    player.transform.position = deep;
                    bool safe = FamilyHunt.Shielded(player);
                    player.transform.position = kept;
                    Check(safe, "dentro de caverna protege");
                }
                else pilot.Note("AVISO não achei ponto dentro de caverna");
            }
            if (Deadzone.exists)
            {
                Vector3 kept = player.transform.position;
                player.transform.position = Deadzone.center;
                bool safe = FamilyHunt.Shielded(player);
                player.transform.position = kept;
                Check(safe, "Zona Morta protege");
            }
            float low = float.MaxValue;
            float high = 0f;
            for (int i = 0; i < 400; i++)
            {
                float wait = FamilyHunt.RollWait(1 + i % FamilyHunt.highest);
                low = Mathf.Min(low, wait);
                high = Mathf.Max(high, wait / 0.8f);
            }
            pilot.Note($"intervalo sorteado: {low / 60f:0.0} a {high / 60f:0.0} min");
            Check(low >= 359f && high <= 600f, "intervalo dentro do combinado");
        }

        static IEnumerator Call(Vector3 place, int level)
        {
            Dress(player, 4);
            yield return Settle(place);
            PoliceWatch.Forgive(player.OwnerClientId);
            player.family.level = level;
            player.family.wait = 0.05f;
            heard.Clear();
            yield return Until(() => player.family.phase == HuntPhase.Siren, 12f);
        }

        static IEnumerator Hunts(Vector3 place)
        {
            FamilyRecord record = player.family;
            int sirens = player.sirensHeard;
            yield return Call(place, 1);
            Check(record.phase == HuntPhase.Siren && Heard("Sirene ao longe"), "aviso antes da patrulha");
            yield return new WaitForSeconds(1f);
            pilot.Shot("hud_sirene");
            Check(player.huntPhase == HuntPhase.Siren && player.huntLevel == 1, "indicador: " + HudFamily.Compose(player, out _, out _));
            float began = Time.time;
            yield return Until(() => record.phase != HuntPhase.Siren, 40f);
            Check(record.phase == HuntPhase.Search && record.squad.Count == 2, $"patrulha de {record.squad.Count} depois de {Time.time - began + 1f:0} s, {player.sirensHeard - sirens} sirenes");
            float away = record.squad.Count > 0 ? record.squad.Min(one => Vector3.Distance(one.transform.position, player.transform.position)) : 0f;
            Check(away > 35f, $"nasce longe: {away:0} m");
            yield return Until(() => record.phase == HuntPhase.Chase, 70f);
            Check(record.phase == HuntPhase.Chase && PoliceWatch.IsWanted(player.OwnerClientId), $"parado à vista é reconhecido em {Time.time - began:0} s");
            pilot.Shot("hud_cacada");
            foreach (Enemy officer in record.squad.ToArray()) officer.ServerKill();
            yield return Until(() => record.phase == HuntPhase.Calm, 5f);
            Check(record.level == 2 && Heard("vem mais gente"), $"resistir sobe para o nível {record.level}");
            Check(record.wait >= 360f, $"próxima em {record.wait / 60f:0.0} min");

            yield return Call(place, 4);
            yield return Until(() => record.phase == HuntPhase.Search, 40f);
            Check(record.squad.Count == 5, $"nível 4 traz {record.squad.Count}");
            Enemy[] sent = record.squad.ToArray();
            Dress(player, 0);
            yield return new WaitForSeconds(14f);
            bool ignored = !PoliceWatch.IsWanted(player.OwnerClientId) && record.phase == HuntPhase.Search;
            Check(ignored, "sem o terno a patrulha olha e não reconhece");
            record.clock = 0.1f;
            yield return Until(() => record.phase == HuntPhase.Calm, 5f);
            Check(record.level == 3 && Heard("despistou"), $"despistar esfria para o nível {record.level}");
            yield return Until(() => sent.All(one => one == null || !one.IsSpawned || !one.isAlive), 40f);
            Check(sent.All(one => one == null || !one.IsSpawned || !one.isAlive), "a patrulha vai embora e some");

            yield return Call(place, 2);
            Dress(player, 3);
            yield return Until(() => record.phase == HuntPhase.Calm, 5f);
            Check(record.phase == HuntPhase.Calm && Heard("passou direto") && record.level == 1, "trocar de roupa durante a sirene cancela");

            yield return Call(place, 2);
            yield return Until(() => record.phase == HuntPhase.Chase, 110f);
            Check(record.phase == HuntPhase.Chase, "segunda perseguição");
            Dress(player, 2);
            Vector3 hidden = Ground(place + Vector3.right * 260f);
            yield return Settle(hidden);
            float from = Time.time;
            yield return Until(() => record.phase == HuntPhase.Calm, 45f);
            Check(record.phase == HuntPhase.Calm && Heard("Com outra roupa") && !PoliceWatch.IsWanted(player.OwnerClientId), $"fora de vista e com outra roupa: some em {Time.time - from:0} s; {Officers()}");
        }

        static IEnumerator Jobs(List<Vector3> sites)
        {
            FamilyHunt.Clear(player);
            PoliceWatch.Forgive(player.OwnerClientId);
            Dress(player, 1);
            HookTown(sites);
            yield return Until(() => Parcel() != null, 12f);
            WorldItem parcel = Parcel();
            Check(parcel != null, $"o pacote aparece no gancho ({(RealJobs() && FamilyJobs.origins.Count + FamilyJobs.targets.Count > 3 ? "lugares de verdade" : "ganchos de teste")}: {FamilyJobs.origins.Count} de pacote, {FamilyJobs.targets.Count} de entrega)");
            if (parcel == null) yield break;
            ushort code = parcel.stack.Value.data;
            int target = FamilyJobs.TargetOf(code);
            var marks = new List<SupplyMark>();
            FamilyDelivery.AddMarks(marks);
            Check(marks.Count > 0 && marks.All(one => one.label == "Pacote da Família"), "quem usa peça da Família vê o pacote no mapa");
            Dress(player, 0);
            yield return new WaitForSeconds(3.5f);
            Survey();
            yield return Settle(Beside(parcel.transform.position));
            pilot.DroneShot("pacote_chao", parcel.transform.position + new Vector3(0.9f, 0.8f, 0.9f), parcel.transform.position + Vector3.up * 0.08f, 50f, 300f);
            yield return new WaitForSeconds(0.6f);
            parcel.RequestPickupRpc();
            yield return Until(() => player.family.package != 0, 4f);
            Check(player.family.package == code && Heard("Pacote da Família: entregue em"), $"pegou: {FamilyJobs.Distance(code):0} m, {FamilyJobs.Pay(code)} moedas, prazo {FamilyJobs.Seconds(code) / 60f:0.0} min");
            yield return new WaitForSeconds(0.8f);
            marks.Clear();
            FamilyDelivery.AddMarks(marks);
            Check(marks.Count == 1 && (marks[0].position - FamilyJobs.targets[target].position).sqrMagnitude < 1f, "a entrega fica marcada: " + (marks.Count > 0 ? marks[0].label : "nada"));
            Check(FamilyDelivery.current != null && HudFamily.Compose(player, out _, out _).StartsWith("Pacote"), "indicador: " + HudFamily.Compose(player, out _, out _));
            Game.ui.OpenMap();
            yield return new WaitForSeconds(1f);
            pilot.Shot("mapa_entrega");
            yield return new WaitForSeconds(0.5f);
            Game.ui.CloseAll();
            Check(player.family.call > 0f, $"polícia avisada em {player.family.call:0} s");
            int before = Coins(player);
            player.DeliverPackageRpc(target);
            yield return new WaitForSeconds(0.4f);
            Check(Coins(player) == before && player.family.package == code, "entregar de longe não vale");
            Vector3 beat = player.transform.position + Vector3.forward * 4f;
            for (int k = 0; k < 48; k++)
            {
                Vector3 place = Ground(player.transform.position + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * (12f - k / 12 * 2.5f));
                if (Mathf.Abs(place.y - player.transform.position.y) > 2.5f || Physics.Linecast(player.eyePosition, place + Vector3.up * 1.6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                beat = place;
                break;
            }
            Enemy officer = Game.enemies.ServerSpawn(PolicePatrol.officerId, beat, 1f);
            pilot.Note($"policial a {Vector3.Distance(beat, player.transform.position):0} m, caçada {player.family.phase}");
            officer.ServerFace(player.transform.position - officer.transform.position);
            yield return Until(() => PoliceWatch.IsWanted(player.OwnerClientId), 12f);
            Check(PoliceWatch.IsWanted(player.OwnerClientId) && Heard("viu o pacote"), $"polícia que vê o pacote vem atrás; {Officers()}");
            officer.ServerVanish();
            PoliceWatch.Forgive(player.OwnerClientId);
            player.family.call = 0.1f;
            yield return Until(() => player.family.phase == HuntPhase.Siren, 14f);
            Check(player.family.phase == HuntPhase.Siren && Heard("contou do pacote"), "sem terno, o pacote também chama a patrulha");
            FamilyHunt.Clear(player);
            yield return Settle(FamilyJobs.targets[target].position);
            yield return new WaitForSeconds(1f);
            Check(player.interactor.currentPrompt == "[E] Entregar o pacote" && player.interactor.canInteract, "no ponto de entrega aparece: " + player.interactor.currentPrompt);
            pilot.Shot("entrega");
            before = Coins(player);
            FamilyDelivery.current.Interact(player);
            yield return new WaitForSeconds(0.6f);
            Check(Coins(player) - before == FamilyJobs.Pay(code) && player.family.package == 0, $"entregou e recebeu {Coins(player) - before}");
            before = Coins(player);
            player.DeliverPackageRpc(target);
            yield return new WaitForSeconds(0.4f);
            Check(Coins(player) == before, "não paga duas vezes");
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(MafiaRules.packageId), 1, FamilyJobs.Code(0, target)));
            yield return new WaitForSeconds(0.6f);
            player.family.packageLeft = 0.2f;
            yield return new WaitForSeconds(1.2f);
            before = Coins(player);
            player.DeliverPackageRpc(target);
            yield return new WaitForSeconds(0.6f);
            Check(Heard("O pacote atrasou") && Coins(player) - before == Mathf.RoundToInt(FamilyJobs.Pay(code) * 0.04f) * 10, $"atrasado paga {Coins(player) - before}");
        }

        static IEnumerator Saves()
        {
            Dress(player, 4);
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(MafiaRules.packageId), 1, FamilyJobs.Code(0, 1)));
            yield return new WaitForSeconds(0.6f);
            player.family.level = 3;
            player.family.wait = 222f;
            player.family.packageLeft = 345f;
            player.ServerSetCover(120f);
            var record = new PlayerSave { name = "teste" };
            player.ServerStoreFamily(record);
            PlayerSave back = JsonUtility.FromJson<PlayerSave>(JsonUtility.ToJson(record));
            player.family.level = 1;
            player.family.wait = 0f;
            player.ServerSetCover(0f);
            player.ServerRestoreFamily(back);
            Check(player.family.level == 3 && Mathf.Abs(player.family.wait - 222f) < 2f && player.coverLeft.Value >= 118 && Mathf.Abs(player.family.packageLeft - 345f) < 2f, $"salvar e carregar: nível {player.family.level}, espera {player.family.wait:0}, disfarce {player.coverLeft.Value}, prazo {player.family.packageLeft:0}");
            PlayerSave old = JsonUtility.FromJson<PlayerSave>("{\"name\":\"antigo\",\"reputation\":5}");
            player.ServerRestoreFamily(old);
            Check(player.family.level == 1 && player.coverLeft.Value == 0, "save antigo carrega sem os campos novos");
            Check(Game.save.SaveSilently(), "mundo salvo sem erro");
        }

        static PlayerAgent Guest() => Game.players.FirstOrDefault(one => one != null && one != Game.localPlayer && one.isIdentified);

        static IEnumerator Hosted()
        {
            player.vitals.godMode = true;
            AutoPilot80ALICERCE.SetPhase(0.35f);
            List<Vector3> sites = Sites();
            HookTown(sites);
            Dress(player, 4);
            yield return Settle(sites[1]);
            player.ServerSetCover(300f);
            player.family.level = 3;
            yield return Until(() => Guest() != null, 120f);
            PlayerAgent guest = Guest();
            Check(guest != null, "convidado entrou");
            if (guest == null) yield break;
            yield return new WaitForSeconds(8f);
            guest.ServerTeleport(Ground(sites[1] + Vector3.forward * 7f) + Vector3.up * 0.2f, 180f);
            Dress(guest, 4);
            yield return new WaitForSeconds(2f);
            yield return Until(() => !player.vitals.isProtected && !guest.vitals.isProtected, 60f);
            Check(MafiaRules.Disguised(guest) && !MafiaRules.Disguised(player), "disfarce é de cada um");
            yield return Slay(guest, "com o terno", 0);
            Dress(guest, 3);
            yield return new WaitForSeconds(0.5f);
            Reputation.ResetSession();
            yield return Slay(guest, "sem o terno", -10);
            player.vitals.godMode = true;
            Dress(guest, 4);
            yield return new WaitForSeconds(0.5f);
            guest.vitals.godMode = true;
            MafiaRules.ServerBlow(guest);
            yield return new WaitForSeconds(5f);
            guest.family.wait = 0.05f;
            yield return Until(() => guest.family.phase == HuntPhase.Siren, 20f);
            Check(guest.family.phase == HuntPhase.Siren && player.family.phase == HuntPhase.Calm, "patrulha chamada só para o convidado");
            yield return Until(() => guest.family.phase == HuntPhase.Chase, 110f);
            Check(guest.family.phase == HuntPhase.Chase && !PoliceWatch.IsWanted(player.OwnerClientId), "convidado reconhecido, anfitrião não");
            yield return new WaitForSeconds(3f);
            foreach (Enemy officer in guest.family.squad.ToArray()) officer.ServerKill();
            yield return new WaitForSeconds(3f);
            Check(guest.family.level == 2, $"convidado subiu para o nível {guest.family.level}");
            PoliceWatch.Forgive(guest.OwnerClientId);
            WorldItem parcel = Parcel();
            Check(parcel != null, "pacote no gancho");
            if (parcel == null) yield break;
            int target = FamilyJobs.TargetOf(parcel.stack.Value.data);
            int pay = FamilyJobs.Pay(parcel.stack.Value.data);
            guest.ServerTeleport(Beside(parcel.transform.position) + Vector3.up * 0.1f, -90f);
            yield return Until(() => guest.family.package != 0, 25f);
            Check(guest.family.package != 0, "convidado pegou o pacote");
            yield return new WaitForSeconds(5f);
            int before = Coins(guest);
            guest.ServerTeleport(FamilyJobs.targets[target].position + Vector3.up * 0.15f, -90f);
            yield return Until(() => guest.family.package == 0, 25f);
            Check(Coins(guest) - before == pay, $"convidado recebeu {Coins(guest) - before} de {pay}");
            yield return new WaitForSeconds(5f);
        }

        static IEnumerator Slay(PlayerAgent guest, string how, int wanted)
        {
            player.vitals.godMode = false;
            player.vitals.ServerReviveFull();
            yield return Until(() => !player.vitals.isProtected, 40f);
            int before = guest.reputation.Value;
            player.vitals.ApplyDamage(new DamageInfo(900f, player.eyePosition, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, guest.OwnerClientId, 0));
            yield return new WaitForSeconds(1f);
            Check(!player.isAlive && guest.reputation.Value - before == wanted, $"convidado mata jogador {how}: reputação {before} para {guest.reputation.Value}");
            player.vitals.ServerReviveFull();
            yield return new WaitForSeconds(1f);
            Dress(player, 4);
        }

        static IEnumerator Visited()
        {
            HookTown(Sites());
            PlayerAgent host = Game.players.FirstOrDefault(one => one != null && one != player);
            yield return Until(() => (host = Game.players.FirstOrDefault(one => one != null && one != player)) != null, 20f);
            yield return new WaitForSeconds(2f);
            Check(host != null && host.coverLeft.Value > 200 && host.huntLevel == 3, $"entrou depois e vê o estado do anfitrião: disfarce {host.coverLeft.Value}, nível {host.huntLevel}");
            Check(Parcel() != null, "entrou depois e vê o pacote no chão");
            yield return Until(() => MafiaRules.Disguised(player), 30f);
            Check(MafiaRules.Disguised(player), "convidado se sabe disfarçado: " + HudFamily.Compose(player, out _, out _));
            var marks = new List<SupplyMark>();
            FamilyDelivery.AddMarks(marks);
            Check(marks.Count > 0, "convidado de terno vê o pacote no mapa");
            yield return Until(() => Heard("apagou o rastro"), 110f);
            Check(Heard("apagou o rastro"), "convidado é avisado de que não perdeu reputação");
            yield return Until(() => player.coverLeft.Value > 0, 110f);
            yield return new WaitForSeconds(0.5f);
            Check(player.coverLeft.Value > 200 && Heard("Seu disfarce caiu"), "convidado sabe que o disfarce caiu: " + HudFamily.Compose(player, out _, out _));
            yield return Until(() => player.huntPhase == HuntPhase.Siren, 40f);
            yield return new WaitForSeconds(1f);
            Check(player.huntPhase == HuntPhase.Siren && player.sirensHeard > 0 && Heard("Sirene ao longe"), "convidado ouve a sirene e lê o aviso");
            yield return Until(() => player.huntPhase == HuntPhase.Chase, 120f);
            Check(player.huntPhase == HuntPhase.Chase, "convidado: " + HudFamily.Compose(player, out _, out _));
            yield return Until(() => Near() != null, 40f);
            yield return new WaitForSeconds(1.5f);
            if (Near() != null) Near().RequestPickupRpc();
            yield return Until(() => FamilyDelivery.current != null, 8f);
            yield return new WaitForSeconds(0.6f);
            marks.Clear();
            FamilyDelivery.AddMarks(marks);
            Check(FamilyDelivery.current != null && marks.Count == 1 && player.packageLeft.Value > 300, $"convidado vê a entrega marcada e o prazo {HudFamily.Clock(player.packageLeft.Value)}");
            yield return Until(() => FamilyDelivery.current == null || (FamilyDelivery.current.transform.position - player.transform.position).sqrMagnitude < 9f, 30f);
            yield return new WaitForSeconds(1f);
            if (FamilyDelivery.current != null) FamilyDelivery.current.Interact(player);
            yield return Until(() => Heard("Pacote entregue"), 8f);
            Check(Heard("Pacote entregue"), "convidado entrega e recebe");
            yield return new WaitForSeconds(2f);
        }
    }
}
