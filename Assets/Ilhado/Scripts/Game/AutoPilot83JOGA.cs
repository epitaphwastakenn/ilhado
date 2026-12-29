using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot83JOGA
    {
        static AutoPilot pilot;
        static PlayerAgent player;
        static int good;
        static int bad;
        static bool reached;

        internal static void Register()
        {
            Mode("jogaFuncoes", Functions);
            Mode("jogaInimigos", Foes);
            Mode("jogaGuarda", Keep);
            Mode("jogaRoubo", Robbery);
            Mode("jogaSonda", Probe);
            Mode("grutaLuta", DenRun);
            Mode("grutaOuro", DenGold);
            Mode("grutaGuarda", DenKeep);
            Mode("grutaFotos", DenPhotos);
            AutoPilot.RegisterMode("jogaQuadro", (owner, agent, t) =>
            {
                if (t < 3f || !owner.Once("jogaQuadro")) return;
                pilot = owner;
                player = agent;
                owner.Once("timeout");
                agent.vitals.godMode = true;
                owner.StartCoroutine(Frames());
            });
            AutoPilot.RegisterMode("jogaRede", (owner, agent, t) =>
            {
                if (t < 6f || !owner.Once("jogaRede")) return;
                pilot = owner;
                player = agent;
                good = bad = 0;
                owner.Once("timeout");
                agent.vitals.godMode = Game.isServer;
                owner.StartCoroutine(Game.isServer ? Host() : Guest());
            });
            AutoPilot.ShareMode("jogaRede");
            AutoPilot.RegisterMode("grutaRede", (owner, agent, t) =>
            {
                if (t < 6f || !owner.Once("grutaRede")) return;
                pilot = owner;
                player = agent;
                good = bad = 0;
                owner.Once("timeout");
                agent.vitals.godMode = Game.isServer;
                owner.StartCoroutine(Game.isServer ? DenHost() : DenGuest());
            });
            AutoPilot.ShareMode("grutaRede");
        }

        static void Mode(string name, System.Func<IEnumerator> body) => AutoPilot.RegisterMode(name, (owner, agent, t) =>
        {
            if (t < 2f || !owner.Once(name)) return;
            pilot = owner;
            player = agent;
            good = bad = 0;
            owner.Once("timeout");
            agent.vitals.godMode = true;
            Time.captureDeltaTime = 0.02f;
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 0;
            owner.StartCoroutine(body());
        });

        static string Option(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int at = System.Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static bool Wants(string key)
        {
            string only = Option("-joga", string.Empty);
            return only.Length == 0 || only.Split(',').Contains(key);
        }

        static void Say(string text)
        {
            pilot.Note(text);
            Debug.Log("[Joga] " + text);
        }

        static void Check(bool fine, string text)
        {
            if (fine) good++;
            else bad++;
            Say((fine ? "OK    " : "FALHA ") + text);
        }

        static void End()
        {
            Release();
            Say($"JOGA total OK={good} FALHA={bad}");
            Time.captureDeltaTime = 0f;
            pilot.Leave();
        }

        static void Release()
        {
            GameInput.simulatedMove = Vector2.zero;
            GameInput.simulatedSprint = false;
            GameInput.simulatedRise = false;
            GameInput.simulatedCrouch = false;
        }

        static float Heading(Vector3 way) => Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;

        static void Aim(Vector3 target)
        {
            Vector3 gap = target - player.eyePosition;
            player.motor.Face(Heading(gap), -Mathf.Atan2(gap.y, new Vector2(gap.x, gap.z).magnitude) * Mathf.Rad2Deg);
        }

        static void Calm(float reach = 3000f) => Game.enemies.ServerKillAll(Vector3.zero, reach);

        static bool Floor(Vector3 point, float up, float down, out Vector3 floor)
        {
            floor = point;
            if (!Physics.Raycast(point + Vector3.up * up, Vector3.down, out RaycastHit hit, up + down, Layers.groundMask, QueryTriggerInteraction.Ignore)) return false;
            floor = hit.point + Vector3.up * 0.06f;
            return true;
        }

        static bool Room(Vector3 feet) => !Physics.CheckCapsule(feet + Vector3.up * 0.5f, feet + Vector3.up * 1.45f, 0.32f, Layers.worldMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore);

        static IEnumerable<Vector3> Around(Vector3 target, float reach, float up)
        {
            foreach (float far in new[] { reach, reach + 0.5f, reach - 0.4f, reach + 1.2f })
            {
                for (int k = 0; k < 16; k++)
                {
                    Vector3 point = target + Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.forward * far;
                    if (!Floor(point, up, 4f, out Vector3 feet) || !Room(feet)) continue;
                    Vector3 eye = feet + Vector3.up * 1.6f;
                    Vector3 way = target - eye;
                    if (Physics.Raycast(eye, way.normalized, way.magnitude - 0.45f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                    yield return feet;
                }
            }
        }

        static IEnumerator Reach(Vector3 target, float far, System.Func<IInteractable, bool> wanted)
        {
            reached = false;
            int tries = 0;
            foreach (Vector3 feet in Around(target, far, 0.6f))
            {
                player.ServerTeleport(feet, Heading(target - feet));
                yield return new WaitForSeconds(0.3f);
                Aim(target);
                yield return new WaitForSeconds(0.25f);
                if (player.interactor.current != null && wanted(player.interactor.current))
                {
                    reached = true;
                    yield break;
                }
                if (++tries > 14) yield break;
            }
        }

        static int Stock()
        {
            int total = 0;
            for (int i = 1; i < 2000; i++) if (Game.items.Get((ushort)i) != null) total += player.inventory.ServerCount((ushort)i);
            return total;
        }

        static string Name(int poi) => poi >= 0 && poi < Game.pois.siteList.Count ? Piece(Game.pois.siteList[poi]) : "fora";

        static string Piece(PoiSite site) => site.piece.Length > 0 ? site.piece.Replace(AbismoLibrary.mirrorSuffix, string.Empty) : site.info.name;

        static int Home(Vector3 point)
        {
            int best = -1;
            float near = float.MaxValue;
            for (int i = 0; i < Game.pois.siteList.Count; i++)
            {
                PoiSite site = Game.pois.siteList[i];
                Vector3 gap = point - site.info.position;
                float away = new Vector2(gap.x, gap.z).magnitude - site.info.radius;
                if (away >= near) continue;
                near = away;
                best = i;
            }
            return near < 12f ? best : -1;
        }

        static PoiSite Site(string piece) => Game.pois.siteList.FirstOrDefault(one => one.piece.Length > 0 && Piece(one) == piece);

        static IEnumerator Functions()
        {
            yield return new WaitForSeconds(2f);
            AutoPilot5ST.FreezeEnemies();
            Say($"mundo semente {Game.terrain.seed} geracao {Game.terrain.worldGeneration}, {Game.pois.siteList.Count} lugares, {Game.pois.fuelPumps.Count} bombas, {AirStrip.all.Count} pistas");
            Say("veiculos " + string.Join(" | ", Vehicle.all.Select(one => $"{one.kind}@{Name(Home(one.transform.position))}").GroupBy(one => one).Select(one => $"{one.Key}x{one.Count()}")));
            if (Wants("ze")) yield return Trade();
            if (Wants("bombas")) yield return Pumps();
            if (Wants("fazenda")) yield return Farms();
            if (Wants("frutas")) yield return Berries();
            if (Wants("heli")) yield return Helicopters();
            if (Wants("estrada")) yield return Drive();
            if (Wants("policia")) yield return Theft();
            if (Wants("farol")) yield return Diary();
            if (Wants("camas")) Say($"INFO  camas usaveis nos lugares: {Object.FindObjectsByType<Bed>(FindObjectsSortMode.None).Length} (cama so existe construida pelo jogador)");
            End();
        }

        static IEnumerator Trade()
        {
            Trader trader = Object.FindObjectsByType<Trader>(FindObjectsSortMode.None).FirstOrDefault();
            if (trader == null || trader.catalog == null)
            {
                Check(false, "Ze: nao ha comerciante no mundo");
                yield break;
            }
            yield return Reach(trader.transform.position + Vector3.up * 1.3f, 2.2f, one => ReferenceEquals(one, trader));
            Check(reached, $"Ze em {Name(Home(trader.transform.position))}: [{player.interactor.currentPrompt}] olhando de {player.transform.position:0.0}, ele em {trader.transform.position:0.0}");
            ushort coin = Game.items.IndexOf(Trader.coinId);
            player.inventory.ServerAdd(new ItemStack(coin, 60, 0));
            int money = player.inventory.ServerCount(coin);
            int bought = -1;
            for (int i = 0; i < trader.catalog.count; i++)
            {
                ShopEntry entry = trader.catalog.Get(i);
                if (entry == null || entry.item == null || trader.PriceFor(player, i, 1) > money || !trader.CanSell(entry.item)) continue;
                bought = i;
                break;
            }
            if (bought < 0)
            {
                Check(false, $"Ze: nada que caiba em {money} moedas e que ele recompre");
                yield break;
            }
            ShopEntry pick = trader.catalog.Get(bought);
            ushort item = Game.items.IndexOf(pick.item);
            int had = player.inventory.ServerCount(item);
            int price = trader.PriceFor(player, bought, 1);
            trader.RequestBuyRpc(bought, 1);
            yield return new WaitForSeconds(0.6f);
            Check(player.inventory.ServerCount(item) > had && player.inventory.ServerCount(coin) == money - price, $"comprar no Ze: {pick.item.id} x{player.inventory.ServerCount(item) - had} por {price}, moedas {money} -> {player.inventory.ServerCount(coin)}");
            money = player.inventory.ServerCount(coin);
            had = player.inventory.ServerCount(item);
            yield return Sell(trader, item);
            foreach (string id in new[] { "madeira", "pedra", "metal", "peixe" })
            {
                ushort goods = Game.items.IndexOf(id);
                if (goods == 0 || !trader.CanSell(Game.items.Get(goods))) continue;
                player.inventory.ServerAdd(new ItemStack(goods, 40, 0));
                yield return new WaitForSeconds(0.4f);
                yield return Sell(trader, goods);
                break;
            }
            Game.ui.CloseAll();
        }

        static IEnumerator Sell(Trader trader, ushort item)
        {
            ushort coin = Game.items.IndexOf(Trader.coinId);
            int money = player.inventory.ServerCount(coin);
            int had = player.inventory.ServerCount(item);
            ItemDefinition definition = Game.items.Get(item);
            bool found = player.inventory.model.TryFind(item, out ItemLocation at, out ItemStack stack);
            if (found) trader.RequestSellRpc(at);
            yield return new WaitForSeconds(0.8f);
            int worth = found ? Mathf.FloorToInt(trader.catalog.SellValue(definition, stack.amount, trader.sellRatio)) : 0;
            Check(found && player.inventory.ServerCount(item) < had && player.inventory.ServerCount(coin) > money, $"vender ao Ze: {definition.id} {had} -> {player.inventory.ServerCount(item)}, moedas {money} -> {player.inventory.ServerCount(coin)} (onde {(found ? at.kind.ToString() : "nao achado")}, vale {worth}, perto {trader.InRange(player)})");
        }

        static bool Parking(Vector3 pump, out Vector3 spot, out float yaw)
        {
            foreach (float far in new[] { 3.2f, 4f, 4.8f, 5.6f })
            {
                for (int k = 0; k < 24; k++)
                {
                    Vector3 way = Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward;
                    yaw = k * 15f + 90f;
                    if (!Floor(pump + way * far, 1.5f, 3f, out spot) || Mathf.Abs(spot.y - pump.y) > 1.6f) continue;
                    if (Physics.CheckBox(spot + Vector3.up * 1f, new Vector3(1.15f, 0.7f, 2.4f), Quaternion.Euler(0f, yaw, 0f), Layers.worldMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore)) continue;
                    return true;
                }
            }
            spot = pump;
            yaw = 0f;
            return false;
        }

        static string Blockers(Vector3 pump)
        {
            var seen = new List<string>();
            for (int k = 0; k < 8; k++)
            {
                Vector3 way = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                if (!Floor(pump + way * 4f, 1.5f, 3f, out Vector3 spot))
                {
                    seen.Add($"{k * 45}: sem chao");
                    continue;
                }
                string names = string.Join(",", Physics.OverlapBox(spot + Vector3.up * 1f, new Vector3(1.15f, 0.7f, 2.4f), Quaternion.Euler(0f, k * 45f + 90f, 0f), Layers.worldMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore).Select(one => $"{one.transform.root.name}/{one.name}").Distinct().Take(3));
                seen.Add($"{k * 45}: dy {spot.y - pump.y:0.0} {names}");
            }
            return string.Join(" | ", seen);
        }

        static Vehicle Make(string kind, Vector3 position, float yaw, float liters)
        {
            Vehicle prefab = VehicleSystem.instance.PrefabOf(kind);
            if (prefab == null) return null;
            Vehicle made = VehicleSystem.instance.Spawn(kind, position, Quaternion.Euler(0f, yaw, 0f), prefab.paints.Length > 0 ? prefab.paints[0] : default);
            if (made != null) made.ServerSetup(made.maxHealth, liters < 0f ? made.tankLiters : liters);
            return made;
        }

        static void Scrap(Vehicle vehicle)
        {
            if (vehicle != null && vehicle.NetworkObject.IsSpawned) vehicle.NetworkObject.Despawn(true);
        }

        static IEnumerator Pumps()
        {
            var places = Game.pois.fuelPumps.GroupBy(one => Home(one)).ToList();
            Check(places.Count(one => Name(one.Key).StartsWith("posto_")) == 2, "bombas por lugar: " + string.Join(" ", places.Select(one => $"{Name(one.Key)}={one.Count()}")));
            foreach (var place in places)
            {
                int open = 0;
                var shut = new List<string>();
                Vector3 first = Vector3.zero;
                foreach (Vector3 pump in place)
                {
                    yield return Reach(pump + Vector3.up * 0.8f, 1.6f, one => one is FuelPump);
                    if (reached)
                    {
                        open++;
                        if (first == Vector3.zero) first = pump;
                    }
                    else shut.Add(pump.ToString("0.0"));
                }
                Check(open == place.Count(), $"{Name(place.Key)}: {open} de {place.Count()} bombas com aviso de [E] {string.Join(" ", shut)}");
                if (first == Vector3.zero) continue;
                bool parked = false;
                Vector3 spot = first;
                float yaw = 0f;
                foreach (Vector3 pump in place)
                {
                    if (!Parking(pump, out spot, out yaw)) continue;
                    parked = true;
                    first = pump;
                    break;
                }
                if (!parked) Say($"INFO  {Name(place.Key)}: em volta da bomba {first:0.0}: {Blockers(first)}");
                Vehicle car = parked ? Make("carro", spot, yaw, 3f) : null;
                Check(car != null, $"{Name(place.Key)}: vaga livre para o carro a {Vector3.Distance(spot, first):0.0} m da bomba");
                if (car != null)
                {
                    yield return new WaitForSeconds(1.5f);
                    yield return Reach(first + Vector3.up * 0.8f, 1.6f, one => one is FuelPump);
                    float before = car.fuel.Value;
                    string prompt = player.interactor.currentPrompt;
                    if (reached) GameInput.SimulatePress(GameButton.Interact);
                    yield return new WaitForSeconds(6f);
                    Check(car.fuel.Value > before + 10f, $"{Name(place.Key)}: abastecer carro [{prompt}] {before:0.0} -> {car.fuel.Value:0.0} L");
                    Scrap(car);
                    yield return new WaitForSeconds(0.5f);
                }
                yield return Can(Name(place.Key), first);
            }
        }

        static IEnumerator Can(string place, Vector3 pump)
        {
            ushort id = Game.items.IndexOf(FuelCan.smallId);
            ItemDefinition definition = Game.items.Get(id);
            if (!player.inventory.model.TryFind(id, out ItemLocation _, out ItemStack _)) player.inventory.ServerAdd(new ItemStack(id, 1, FuelCan.Used(definition, 0f)));
            else if (player.inventory.heldStack.item == id) player.inventory.ServerSetHeldData(FuelCan.Used(definition, 0f));
            for (int slot = 1; slot <= 9; slot++)
            {
                if (!player.inventory.TryGetSlot(slot, out ItemLocation _, out ItemStack stack) || stack.item != id) continue;
                if (player.inventory.heldStack.item != id) player.inventory.RequestSelectRpc((byte)slot);
                break;
            }
            yield return new WaitForSeconds(0.8f);
            if (player.inventory.heldStack.item == id) player.inventory.ServerSetHeldData(FuelCan.Used(definition, 0f));
            yield return new WaitForSeconds(0.3f);
            yield return Reach(pump + Vector3.up * 0.8f, 1.6f, one => one is FuelPump);
            string prompt = player.interactor.currentPrompt;
            bool held = player.inventory.heldStack.item == id;
            float before = held ? FuelCan.Left(player.inventory.heldStack) : 0f;
            if (reached) GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(5f);
            float after = player.inventory.heldStack.item == id ? FuelCan.Left(player.inventory.heldStack) : 0f;
            Check(held && after > before + 10f, $"{place}: encher galao na mao [{prompt}] {before:0.0} -> {after:0.0} L (na mao={held})");
            player.inventory.RequestSelectRpc(0);
            yield return new WaitForSeconds(0.5f);
        }

        static Bounds Area(CropField field) => field.GetComponent<MeshFilter>().sharedMesh.bounds;

        static IEnumerator Farms()
        {
            foreach (string piece in new[] { "fazenda_palmeiral", "sitio_boa_vista", "fazenda_morro" })
            {
                PoiSite site = Site(piece);
                if (site == null)
                {
                    Say($"INFO  {piece} nao entrou neste mundo");
                    continue;
                }
                player.ServerTeleport(site.info.position + Vector3.up * 30f, 0f);
                yield return new WaitForSeconds(1.5f);
                Physics.SyncTransforms();
                List<CropField> fields = CropField.all.Where(one => one != null && Vector2.Distance(new Vector2(Area(one).center.x, Area(one).center.z), site.center) < site.info.radius + 10f).ToList();
                int plants = fields.Sum(one => one.plantCount);
                Vehicle[] parked = Vehicle.all.Where(one => one.kind == "colheitadeira" && Home(one.transform.position) == site.info.index).ToArray();
                Check(plants > 0, $"{piece}: {fields.Count} lavouras, {plants} pes, colheitadeiras paradas {parked.Length}, vagas {Game.pois.vehicleSpots.Count(one => one.poi == site.info.index && one.kind == "colheitadeira")}");
                if (plants == 0) continue;
                int cut = 0;
                int tries = 0;
                string how = string.Empty;
                foreach (CropField field in fields.OrderByDescending(one => one.plantCount))
                {
                    Bounds area = Area(field);
                    for (int k = 0; k < 8 && cut == 0 && tries < 6; k++)
                    {
                        Vector3 way = Quaternion.Euler(0f, site.yaw + k * 45f, 0f) * Vector3.forward;
                        float half = Mathf.Abs(way.x) * area.extents.x + Mathf.Abs(way.z) * area.extents.z;
                        if (!Floor(area.center - way * (half + 6f), 4f, 8f, out Vector3 start)) continue;
                        Quaternion turn = Quaternion.LookRotation(way);
                        if (Physics.CheckBox(start + turn * new Vector3(0f, 2.1f, 0.8f), new Vector3(2.4f, 1.1f, 4.2f), turn, Layers.worldMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore)) continue;
                        Vehicle combine = Make("colheitadeira", start, turn.eulerAngles.y, -1f);
                        if (combine == null) continue;
                        tries++;
                        yield return new WaitForSeconds(1f);
                        player.ServerTeleport(start + turn * new Vector3(-3.5f, 0.5f, 0f), turn.eulerAngles.y);
                        yield return new WaitForSeconds(0.4f);
                        bool seated = player.seat.ServerEnter(combine, 0);
                        yield return new WaitForSeconds(0.6f);
                        int already = fields.Sum(one => one.cutPlants);
                        Vector3 from = combine.transform.position;
                        for (float t = 0f; t < 10f; t += Time.deltaTime)
                        {
                            GameInput.simulatedMove = new Vector2(0f, 1f);
                            yield return null;
                        }
                        GameInput.simulatedMove = Vector2.zero;
                        cut = fields.Sum(one => one.cutPlants) - already;
                        how = $"sentou={seated}, andou {Vector3.Distance(from, combine.transform.position):0.0} m, vida {combine.health01:0.00}, tentativa {tries}";
                        yield return new WaitForSeconds(1f);
                        if (player.seat.isSeated) player.seat.ServerLeave(combine.CurrentPose());
                        yield return new WaitForSeconds(0.4f);
                        Scrap(combine);
                    }
                    if (cut > 0 || tries >= 6) break;
                }
                Check(cut > 0, $"{piece}: colheitadeira cortou {cut} pes ({how})");
                foreach (Vehicle one in parked)
                {
                    Vector3 forward = one.transform.forward;
                    float free = Physics.BoxCast(one.transform.position + Vector3.up * 1.8f, new Vector3(2.2f, 0.8f, 0.3f), forward, out RaycastHit hit, one.transform.rotation, 25f, Layers.worldMask, QueryTriggerInteraction.Ignore) ? hit.distance : 25f;
                    float back = Physics.BoxCast(one.transform.position + Vector3.up * 1.8f, new Vector3(2.2f, 0.8f, 0.3f), -forward, out hit, one.transform.rotation, 25f, Layers.worldMask, QueryTriggerInteraction.Ignore) ? hit.distance : 25f;
                    Say($"INFO  {piece}: colheitadeira parada tem {free:0.0} m livres a frente e {back:0.0} m atras");
                }
            }
        }

        static IEnumerator Berries()
        {
            PoiSite site = Site("fazenda_palmeiral") ?? Game.pois.siteList.First(one => one.piece.Length > 0);
            BerryBush bush = Object.FindObjectsByType<BerryBush>(FindObjectsSortMode.None).Where(one => one.node != null && !one.node.isDepleted).OrderBy(one => (one.transform.position - site.info.position).sqrMagnitude).FirstOrDefault();
            if (bush == null)
            {
                Say("INFO  nenhum arbusto de frutinhas carregado");
                yield break;
            }
            yield return Reach(bush.transform.position + Vector3.up * 0.6f, 1.6f, one => ReferenceEquals(one, bush));
            int before = Stock();
            if (reached) GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.5f);
            Check(Stock() > before, $"colher frutinhas a mao a {Vector3.Distance(bush.transform.position, site.info.position):0} m de {Piece(site)}: itens {before} -> {Stock()}");
        }

        static IEnumerator Helicopters()
        {
            var spots = Game.pois.vehicleSpots.Where(one => one.kind.StartsWith("heli")).GroupBy(one => one.poi).ToList();
            Say("INFO  vagas de helicoptero: " + string.Join(" ", spots.Select(one => $"{Name(one.Key)}={one.Count()}")));
            foreach (var place in spots)
            {
                VehicleSpot spot = place.First();
                player.ServerTeleport(spot.position + Vector3.up * 25f, 0f);
                yield return new WaitForSeconds(1.5f);
                Vehicle parked = Vehicle.all.FirstOrDefault(one => one.kind.StartsWith("heli") && (one.transform.position - spot.position).sqrMagnitude < 36f);
                Vehicle made = parked != null ? parked : Make(spot.kind, spot.position, spot.rotation.eulerAngles.y, -1f);
                var heli = made as VehicleHeli;
                if (heli == null)
                {
                    Check(false, $"{Name(place.Key)}: helicoptero nao nasceu na vaga");
                    continue;
                }
                heli.ServerSetup(heli.maxHealth, heli.tankLiters);
                yield return new WaitForSeconds(1.5f);
                Vector3 pad = heli.transform.position;
                player.ServerTeleport(heli.transform.TransformPoint(new Vector3(-heli.shape.extents.x - 1.2f, 0.3f, heli.shape.center.z)), 0f);
                yield return new WaitForSeconds(0.4f);
                bool seated = player.seat.ServerEnter(heli, 0);
                yield return new WaitForSeconds(0.6f);
                for (float t = 0f; t < 12f && heli.altitude < 30f; t += Time.deltaTime)
                {
                    GameInput.simulatedRise = true;
                    yield return null;
                }
                GameInput.simulatedRise = false;
                float high = heli.altitude;
                float hurt = heli.health01;
                yield return new WaitForSeconds(1.5f);
                for (float t = 0f; t < 25f && !heli.isLanded; t += Time.deltaTime)
                {
                    GameInput.simulatedCrouch = true;
                    yield return null;
                }
                GameInput.simulatedCrouch = false;
                yield return new WaitForSeconds(1f);
                Vector3 gap = heli.transform.position - pad;
                Check(seated && high > 12f && heli.isLanded && heli.health01 > 0.9f, $"{Name(place.Key)}: {heli.kind} sentou={seated}, subiu {high:0} m (vida {hurt:0.00}), pousou={heli.isLanded} a {new Vector2(gap.x, gap.z).magnitude:0.0} m da vaga, vida {heli.health01:0.00}");
                if (player.seat.isSeated) player.seat.ServerLeave(heli.CurrentPose());
                yield return new WaitForSeconds(0.5f);
                if (parked == null) Scrap(heli);
            }
        }

        static List<Vector3> Route(Vector3 from, Vector3 to)
        {
            RoadNetwork network = Game.terrain.roadMap;
            var nodes = new List<Vector3>();
            var owners = new List<int>();
            for (int i = 0; i < network.lines.Count; i++)
            {
                RoadLine line = network.lines[i];
                int count = Mathf.Max(1, Mathf.RoundToInt(line.length / 4f));
                for (int k = 0; k <= count; k++)
                {
                    Vector2 point = line.PointAt(line.length * k / count, out _);
                    nodes.Add(new Vector3(point.x, 0f, point.y));
                    owners.Add(i);
                }
            }
            from.y = to.y = 0f;
            int start = 0;
            int target = 0;
            for (int i = 1; i < nodes.Count; i++)
            {
                if ((nodes[i] - from).sqrMagnitude < (nodes[start] - from).sqrMagnitude) start = i;
                if ((nodes[i] - to).sqrMagnitude < (nodes[target] - to).sqrMagnitude) target = i;
            }
            var distance = Enumerable.Repeat(float.MaxValue, nodes.Count).ToArray();
            var before = Enumerable.Repeat(-1, nodes.Count).ToArray();
            var done = new bool[nodes.Count];
            distance[start] = 0f;
            while (true)
            {
                int best = -1;
                for (int i = 0; i < nodes.Count; i++) if (!done[i] && distance[i] < float.MaxValue && (best < 0 || distance[i] < distance[best])) best = i;
                if (best < 0 || best == target) break;
                done[best] = true;
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (done[i]) continue;
                    float gap = Vector3.Distance(nodes[i], nodes[best]);
                    bool linked = owners[i] == owners[best] ? Mathf.Abs(i - best) == 1 : gap < 6f;
                    if (!linked || distance[best] + gap >= distance[i]) continue;
                    distance[i] = distance[best] + gap;
                    before[i] = best;
                }
            }
            var path = new List<Vector3>();
            if (distance[target] == float.MaxValue) return path;
            for (int i = target; i >= 0; i = before[i]) path.Add(nodes[i]);
            path.Reverse();
            return path;
        }

        static float Length(List<Vector3> path)
        {
            float total = 0f;
            for (int i = 1; i < path.Count; i++) total += Vector3.Distance(path[i - 1], path[i]);
            return total;
        }

        static IEnumerator Drive()
        {
            PoiSite field = Site("aeroporto");
            PoiSite town = Site("porto");
            if (field == null || town == null || field.gates.Count == 0 || town.gates.Count == 0)
            {
                Check(false, $"estrada: aeroporto {(field == null ? "fora do mundo" : field.gates.Count + " portoes")}, porto {(town == null ? "fora" : town.gates.Count + " portoes")}");
                yield break;
            }
            List<Vector3> path = null;
            foreach (Vector2 a in field.gates)
            {
                foreach (Vector2 b in town.gates)
                {
                    List<Vector3> one = Route(new Vector3(a.x, 0f, a.y), new Vector3(b.x, 0f, b.y));
                    if (one.Count > 1 && (path == null || Length(one) < Length(path))) path = one;
                }
            }
            if (path == null)
            {
                Check(false, "estrada: nao ha caminho de estrada do aeroporto ao porto");
                yield break;
            }
            float total = Length(path);
            float Height(Vector3 point) => Mathf.Max(Game.terrain.GetHeight(point.x, point.z), Game.terrain.seaLevel);
            Vector3 origin = path[0];
            origin.y = Height(origin);
            player.ServerTeleport(origin + Vector3.up * 8f, 0f);
            yield return new WaitForSeconds(2f);
            if (Floor(origin, 3f, 6f, out Vector3 floor)) origin = floor;
            float yaw = Heading(path[Mathf.Min(path.Count - 1, 3)] - path[0]);
            var car = Make("carro", origin + Vector3.up * 0.2f, yaw, -1f) as VehicleCar;
            yield return new WaitForSeconds(1.5f);
            player.ServerTeleport(origin + Quaternion.Euler(0f, yaw, 0f) * new Vector3(-2.4f, 0.4f, 0f), yaw);
            yield return new WaitForSeconds(0.4f);
            bool seated = car != null && player.seat.ServerEnter(car, 0);
            yield return new WaitForSeconds(0.6f);
            int at = 0;
            int stuck = 0;
            float slow = 0f;
            float back = 0f;
            float limit = Time.time + total / 7f + 60f;
            var places = new List<string>();
            while (seated && Time.time < limit && at < path.Count - 1)
            {
                Vector3 position = car.transform.position;
                position.y = 0f;
                float ahead = Mathf.Clamp(4.5f + car.speed * 0.55f, 5f, 14f);
                while (at < path.Count - 1 && (path[at] - position).magnitude < ahead) at++;
                Vector3 way = path[at] - position;
                float turn = Vector3.SignedAngle(Vector3.ProjectOnPlane(car.transform.forward, Vector3.up), way, Vector3.up);
                float bend = 0f;
                for (int k = at; k < Mathf.Min(path.Count - 1, at + 6); k++) bend = Mathf.Max(bend, Vector3.Angle(way, path[k + 1] - path[k]));
                float want = Mathf.Lerp(15f, 4.5f, Mathf.Clamp01(Mathf.Max(bend, Mathf.Abs(turn) * 1.5f) / 70f));
                GameInput.simulatedMove = new Vector2(Mathf.Clamp(turn / 15f, -1f, 1f), car.forwardSpeed < want ? 1f : car.forwardSpeed > want + 2.5f ? -0.7f : 0f);
                slow = car.speed < 0.8f ? slow + Time.deltaTime : 0f;
                if (slow > 2f && back <= 0f)
                {
                    stuck++;
                    places.Add($"{car.transform.position:0} em {Name(Home(car.transform.position))} batendo em {Ahead(car)}");
                    back = 1.6f;
                    slow = 0f;
                }
                if (back > 0f)
                {
                    back -= Time.deltaTime;
                    GameInput.simulatedMove = new Vector2(stuck % 2 == 0 ? 0.8f : -0.8f, -1f);
                }
                if (stuck > 6) break;
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            float left = car != null ? Vector2.Distance(new Vector2(car.transform.position.x, car.transform.position.z), new Vector2(path[path.Count - 1].x, path[path.Count - 1].z)) : -1f;
            Check(seated && left >= 0f && left < 20f && stuck <= 2, $"dirigir aeroporto -> porto: {total:0} m de estrada, faltaram {left:0} m, travou {stuck} vezes, vida {(car != null ? car.health01 : 0f):0.00} {string.Join(" ; ", places.Take(4))}");
            yield return new WaitForSeconds(1f);
            if (player.seat.isSeated) player.seat.ServerLeave(car.CurrentPose());
            yield return new WaitForSeconds(0.5f);
            Scrap(car);
        }

        static string Ahead(Vehicle car) => Physics.BoxCast(car.transform.position + Vector3.up * 0.9f, new Vector3(0.9f, 0.4f, 0.2f), car.transform.forward, out RaycastHit hit, car.transform.rotation, 6f, Layers.worldMask | Layers.vehicleMask, QueryTriggerInteraction.Ignore) ? $"{(hit.collider.transform.parent != null ? hit.collider.transform.parent.name + "/" : string.Empty)}{hit.collider.name}" : "nada";

        static IEnumerator Theft()
        {
            PolicePatrol[] patrols = Object.FindObjectsByType<PolicePatrol>(FindObjectsSortMode.None);
            Say("INFO  patrulhas: " + string.Join(" ", patrols.Select(one => $"{Name(Home(one.center))}({one.postCount} postos)")));
            foreach (PolicePatrol patrol in patrols)
            {
                string where = Name(Home(patrol.center));
                PoliceWatch.Forgive(player.OwnerClientId);
                player.ServerTeleport(patrol.center + Vector3.up * 25f, 0f);
                yield return new WaitForSeconds(9f);
                GroundLoot loot = GroundLoot.instance;
                List<Enemy> officers = Game.enemies.active.Where(one => one.isPolice && one.isAlive && (one.transform.position - patrol.center).magnitude < 130f).ToList();
                var picks = new List<(float near, int index, Vector3 feet, bool station)>();
                int guarded = 0;
                for (int i = 0; i < loot.entries.Count; i++) if (!loot.entries[i].isEmpty && (loot.entries[i].position - patrol.center).magnitude < 120f && PolicePatrol.StationAt(loot.entries[i].position) != null) guarded++;
                for (int i = 0; i < loot.entries.Count; i++)
                {
                    if (loot.entries[i].isEmpty) continue;
                    Vector3 place = loot.entries[i].position;
                    if ((place - patrol.center).magnitude > 120f) continue;
                    bool station = PolicePatrol.StationAt(place) != null;
                    float near = officers.Count > 0 ? officers.Min(one => Vector3.Distance(one.transform.position, place)) : 999f;
                    if (!station && (guarded > 0 || near > 11f)) continue;
                    for (int k = 0; k < 12; k++)
                    {
                        if (!Floor(place + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * 1.1f, 0.5f, 2f, out Vector3 feet) || !Room(feet) || GroundLoot.Blocked(feet + Vector3.up * 1.6f, place)) continue;
                        picks.Add((near, i, feet, station));
                        break;
                    }
                }
                if (picks.Count == 0)
                {
                    if (guarded > 0) Check(false, $"{where}: {officers.Count} policiais, {guarded} saques de delegacia sem lugar para ficar em pe");
                    else Say($"INFO  {where}: {officers.Count} policiais, sem sala de delegacia nem saque perto deles");
                    continue;
                }
                bool wanted = false;
                string note = string.Empty;
                foreach (var pick in picks.OrderByDescending(one => one.station).ThenBy(one => one.near).Take(5))
                {
                    player.ServerTeleport(pick.feet, Heading(loot.entries[pick.index].position - pick.feet));
                    yield return new WaitForSeconds(0.8f);
                    if (loot.entries[pick.index].isEmpty) continue;
                    Vector3 item = loot.entries[pick.index].position;
                    bool reach = loot.ServerReach(player, pick.index, loot.entries[pick.index].item, out _);
                    loot.RequestPickup(pick.index, loot.entries[pick.index].stack);
                    yield return new WaitForSeconds(2.5f);
                    if (pick.station && !loot.entries[pick.index].isEmpty) Say($"INFO  {where}: nao pegou {loot.entries[pick.index].stack.definition.id} em {item:0.0}, jogador {player.transform.position:0.0}, alcanca={reach}");
                    wanted = PoliceWatch.IsWanted(player.OwnerClientId);
                    note = $"delegacia={pick.station}, policial mais perto a {pick.near:0.0} m, pegou={loot.entries[pick.index].isEmpty}";
                    if (wanted) break;
                }
                if (guarded > 0) Check(wanted, $"{where}: roubo em pe -> procurado={wanted} ({note}, {officers.Count} policiais, {guarded} saques guardados)");
                else Say($"INFO  {where}: sem sala de delegacia; pegar saque nao e crime aqui, procurado={wanted} ({note})");
                PoliceWatch.Forgive(player.OwnerClientId);
            }
        }

        static IEnumerator Diary()
        {
            List<SecretPlace> mine = SecretSpots.papers.Concat(AbismoPlaces.papers).Where(one => one.tone == "ilha_faroleiro").ToList();
            if (mine.Count == 0)
            {
                Check(false, "diario do faroleiro: sem lugar no mundo");
                yield break;
            }
            Vector3 spot = mine[0].position;
            player.ServerTeleport(spot + Quaternion.Euler(0f, mine[0].yaw, 0f) * new Vector3(0f, 0.3f, 1.2f), 0f);
            yield return new WaitForSeconds(3f);
            SecretPaper paper = Object.FindObjectsByType<SecretPaper>(FindObjectsSortMode.None).FirstOrDefault(one => one.paperId == "ilha_faroleiro");
            if (paper == null)
            {
                Check(false, $"diario do faroleiro: papel nao apareceu em {spot:0.0}");
                yield break;
            }
            yield return Reach(paper.transform.position + paper.transform.up * 0.03f, 1f, one => ReferenceEquals(one, paper));
            string prompt = player.interactor.currentPrompt;
            if (reached) GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1f);
            Check(reached && SecretJournal.Knows("ilha_faroleiro"), $"diario do faroleiro em {Name(Home(paper.transform.position))} {paper.transform.position:0.0}: [{prompt}], lido={SecretJournal.Knows("ilha_faroleiro")}");
            Game.ui.CloseAll();
        }

        static IEnumerator Foes()
        {
            yield return new WaitForSeconds(2f);
            var places = AbismoPlaces.posts.GroupBy(one => one.poi).Where(one => one.Key >= 0 && one.Key < Game.pois.siteList.Count && Game.pois.siteList[one.Key].piece.Length > 0).ToList();
            Say($"mundo semente {Game.terrain.seed}, {places.Count} lugares com postos, {AbismoPlaces.posts.Count} postos");
            var done = new HashSet<string>();
            foreach (var place in places)
            {
                PoiSite site = Game.pois.siteList[place.Key];
                string name = Piece(site);
                if (!done.Add(name) || !Wants(name) || Wants("soEscadas") && Option("-joga", string.Empty).Length > 0) continue;
                yield return Guards(site, name, place.ToList());
            }
            foreach (string name in Option("-escadas", string.Empty).Split(',')) if (name.Length > 0) yield return Climb(name);
            End();
        }

        static IEnumerator Guards(PoiSite site, string name, List<AbismoPost> posts)
        {
            Calm();
            float wide = site.info.radius;
            Vector3 heart = site.info.position;
            Vector3 rim = posts[0].position + Vector3.up * 40f;
            player.ServerTeleport(rim, 0f);
            yield return new WaitForSeconds(0.2f);
            Floor(posts[0].position + Quaternion.Euler(0f, posts[0].yaw, 0f) * new Vector3(0f, 0f, 4f), 1.5f, 6f, out Vector3 stand);
            player.ServerTeleport(stand, 0f);
            var born = new Dictionary<Enemy, Vector3>();
            for (float t = 0f; t < 20f; t += Time.deltaTime)
            {
                if (born.Count == 0 && t > 10f && Floor(heart + Quaternion.Euler(0f, t * 36f, 0f) * Vector3.forward * (wide + 20f), 30f, 40f, out Vector3 away) && (player.transform.position - heart).magnitude < wide) player.ServerTeleport(away, 0f);
                player.vitals.godMode = true;
                foreach (Enemy enemy in Game.enemies.active) if (enemy.isAlive && !born.ContainsKey(enemy) && (enemy.transform.position - heart).magnitude < wide + 30f && t > 0.1f) born[enemy] = enemy.transform.position;
                yield return null;
            }
            var floating = new List<string>();
            int walked = 0;
            int alive = 0;
            int fallen = 0;
            foreach (var pair in born)
            {
                Enemy enemy = pair.Key;
                if (enemy == null || !enemy.isAlive) continue;
                alive++;
                Vector3 at = enemy.transform.position;
                if ((at - pair.Value).magnitude > 1.5f) walked++;
                if (at.y < site.level - 12f || at.y < Game.terrain.seaLevel - 9f) fallen++;
                else if (!Physics.Raycast(at + Vector3.up * 0.8f, Vector3.down, 2f, Layers.groundMask, QueryTriggerInteraction.Ignore) && at.y > Game.terrain.seaLevel + 0.3f) floating.Add($"{enemy.enemyId} {Quaternion.Euler(0f, -site.yaw, 0f) * (at - heart):0.0}");
            }
            Check(born.Count > 0 && fallen == 0 && floating.Count == 0, $"{name}: {born.Count} inimigos nasceram ({string.Join(" ", born.Keys.Where(one => one != null).Select(one => one.enemyId).Distinct())}), {alive} vivos, {walked} andaram, {fallen} cairam, no ar {floating.Count} {string.Join(" ", floating.Take(3))}");
            Enemy hunter = null;
            Vector3 bait = Vector3.zero;
            foreach (Enemy enemy in born.Keys.Where(one => one != null && one.isAlive && !one.isPolice))
            {
                Vector3 eye = enemy.transform.position + Vector3.up * 1.2f;
                for (int k = 0; k < 16 && hunter == null; k++)
                {
                    Vector3 point = enemy.transform.position + Quaternion.Euler(0f, k * 22.5f, 0f) * enemy.transform.forward * 7f;
                    if (!Floor(point, 0.8f, 2f, out Vector3 feet) || !Room(feet) || Physics.Linecast(eye, feet + Vector3.up * 1.4f, Layers.worldMask, QueryTriggerInteraction.Ignore)) continue;
                    hunter = enemy;
                    bait = feet;
                }
                if (hunter != null) break;
            }
            if (hunter == null) yield break;
            player.ServerTeleport(bait, Heading(hunter.transform.position - bait));
            yield return new WaitForSeconds(0.2f);
            float start = Vector3.Distance(hunter.transform.position, player.transform.position);
            float nearest = start;
            bool noticed = false;
            for (float t = 0f; t < 9f && hunter != null && hunter.isAlive; t += Time.deltaTime)
            {
                player.vitals.godMode = true;
                nearest = Mathf.Min(nearest, Vector3.Distance(hunter.transform.position, player.transform.position));
                noticed |= hunter.target == player;
                yield return null;
            }
            bool shoots = hunter != null && (hunter.isRanged || hunter.gun != null && hunter.gun.item != null);
            Check(noticed && (shoots || nearest < start - 2f || nearest < 4f), $"{name}: perseguir ({(hunter != null ? hunter.enemyId : "sumiu")}) viu={noticed}, de {start:0.0} m chegou a {nearest:0.0} m{(shoots ? ", atira de longe" : string.Empty)}");
        }

        static IEnumerator Climb(string name)
        {
            string path = Path.Combine(Option("-rotas", "."), name + ".txt");
            if (!File.Exists(path) || !AbismoPlaces.TryStand(name, out AbismoStand stand)) yield break;
            float side = stand.set != null && stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            string enemyId = Option("-presa", "pulga");
            var stairs = new List<(Vector3 low, Vector3 high, string label)>();
            foreach (string line in File.ReadAllLines(path))
            {
                string[] route = line.Split(';');
                if (route.Length < 7 || !route[0].EndsWith(" sobe")) continue;
                var points = new List<Vector3>();
                for (int i = 1; i + 2 < route.Length; i += 3) points.Add(stand.World(new Vector3(side * Number(route[i]), Number(route[i + 1]), Number(route[i + 2]))));
                if (points[points.Count - 1].y - points[0].y >= 2.4f) stairs.Add((points[0], points[points.Count - 1], route[0]));
            }
            if (stairs.Count == 0) yield break;
            int most = int.Parse(Option("-porLugar", "2"));
            int fine = 0;
            var lost = new List<string>();
            int tried = 0;
            foreach (var stair in stairs.GroupBy(one => Mathf.RoundToInt(one.low.y)).Select(one => one.First()).Concat(stairs).Distinct().Take(most))
            {
                Calm();
                player.ServerTeleport(stair.high + Vector3.up * 0.06f, Heading(stair.low - stair.high));
                yield return new WaitForSeconds(0.8f);
                Calm();
                Enemy enemy = Game.enemies.ServerSpawnGuest(enemyId, stair.low + Vector3.up * 0.05f, player, 60f, true);
                if (enemy == null) continue;
                tried++;
                float best = float.MaxValue;
                float gain = 0f;
                bool arrived = false;
                for (float t = 0f; t < 30f && !arrived && enemy != null && enemy.isAlive; t += Time.deltaTime)
                {
                    player.vitals.godMode = true;
                    Vector3 gap = enemy.transform.position - player.transform.position;
                    gain = Mathf.Max(gain, enemy.transform.position.y - stair.low.y);
                    best = Mathf.Min(best, gap.magnitude);
                    arrived = gap.magnitude < 2.8f || Mathf.Abs(gap.y) < 1f && gap.magnitude < 8f && gain > stair.high.y - stair.low.y - 1f;
                    yield return null;
                }
                if (arrived) fine++;
                else lost.Add($"{stair.label} subiu {gain:0.0} de {stair.high.y - stair.low.y:0.0} m, ficou a {best:0.0} m");
            }
            Calm();
            Check(tried > 0 && fine == tried, $"{name}: inimigo ({enemyId}) subiu {fine} de {tried} escadas atras do jogador {string.Join(" ; ", lost)}");
        }

        static string Text(Vector3 point) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:0.00} {1:0.00} {2:0.00}", point.x, point.y, point.z);

        static Vector3 Point(string text)
        {
            string[] parts = text.Trim().Split(' ');
            return new Vector3(Number(parts[0]), Number(parts[1]), Number(parts[2]));
        }

        static void Signal(string name, string value) => File.WriteAllText(Path.Combine(Option("-troca", "."), name), value);

        static string heard;

        static IEnumerator Await(string name, float limit = 90f)
        {
            heard = null;
            string path = Path.Combine(Option("-troca", "."), name);
            for (float until = Time.realtimeSinceStartup + limit; Time.realtimeSinceStartup < until;)
            {
                if (File.Exists(path))
                {
                    yield return new WaitForSeconds(0.3f);
                    heard = File.ReadAllText(path);
                    yield break;
                }
                yield return null;
            }
        }

        static bool Spot(string piece, string label, bool highest, out Vector3 point)
        {
            point = Vector3.zero;
            string path = Path.Combine(Option("-rotas", "."), piece + ".txt");
            if (!File.Exists(path) || !AbismoPlaces.TryStand(piece, out AbismoStand stand)) return false;
            float side = stand.set != null && stand.set.name.Contains(AbismoLibrary.mirrorSuffix) ? -1f : 1f;
            bool found = false;
            foreach (string line in File.ReadAllLines(path))
            {
                string[] route = line.Split(';');
                if (route.Length < 4 || label.Length > 0 && route[0] != label) continue;
                for (int i = 1; i + 2 < route.Length; i += 3)
                {
                    Vector3 world = stand.World(new Vector3(side * Number(route[i]), Number(route[i + 1]), Number(route[i + 2])));
                    bool last = i + 5 >= route.Length;
                    if (highest ? found && world.y <= point.y : !last) continue;
                    point = world;
                    found = true;
                }
            }
            return found;
        }

        static LootCrate NearCrate(Vector3 point, float reach) => Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.None).Where(one => (one.transform.position - point).magnitude < reach).OrderBy(one => (one.transform.position - point).sqrMagnitude).FirstOrDefault();

        static IEnumerator Keep()
        {
            yield return new WaitForSeconds(3f);
            int phase = int.Parse(Option("-fase", "1"));
            string[] names = { "porao do navio", "submarino", "topo do farol" };
            string path = Path.Combine(Option("-troca", "."), "guarda.txt");
            List<string> kept = File.Exists(path) && phase > 1 ? File.ReadAllLines(path).ToList() : new List<string>();
            if (kept.Count > 0)
            {
                string[] last = kept[kept.Count - 1].Split(';');
                Vector3 was = Point(last[1]);
                Vector3 before = player.transform.position;
                yield return new WaitForSeconds(3f);
                Vector3 gap = player.transform.position - was;
                Check(gap.magnitude < 1.2f && player.isAlive, $"{names[phase - 2]}: reabriu a {gap.magnitude:0.0} m de onde salvou (ao abrir {(before - was).magnitude:0.0} m), vivo={player.isAlive}, vida {player.vitals.health.Value:0}");
                foreach (string line in kept)
                {
                    Vector3 at = Point(line.Split(';')[2]);
                    if (at == Vector3.zero) continue;
                    player.vitals.godMode = true;
                    player.ServerTeleport(at + Vector3.up * 1.5f, 0f);
                    yield return new WaitForSeconds(2f);
                    LootCrate crate = NearCrate(at, 1.5f);
                    Check(crate != null && crate.isLooted, $"caixa aberta em {line.Split(';')[0]} continua aberta: {(crate == null ? "sumiu" : crate.isLooted.ToString())}");
                }
                player.ServerTeleport(was, 0f);
                yield return new WaitForSeconds(1f);
            }
            if (phase <= names.Length)
            {
                bool got = phase == 1 ? Spot("navio", "sala maquinas", false, out Vector3 goal) : phase == 2 ? Spot("base_naval", "sala torpedos", false, out goal) : Spot("farol_ilha", string.Empty, true, out goal);
                if (!got) Check(false, $"{names[phase - 1]}: sem ponto de prova");
                else
                {
                    player.vitals.godMode = true;
                    player.ServerTeleport(goal + Vector3.up * 0.1f, 0f);
                    yield return new WaitForSeconds(3f);
                    Calm();
                    LootCrate crate = NearCrate(player.transform.position, 70f);
                    if (crate != null) crate.ServerOpen(player);
                    yield return new WaitForSeconds(1f);
                    Check(Vector3.Distance(player.transform.position, goal) < 1.5f, $"{names[phase - 1]}: ficou em {player.transform.position:0.0} (alvo {goal:0.0}), caixa {(crate != null ? crate.transform.position.ToString("0.0") : "nenhuma a 70 m")}");
                    kept.Add($"{names[phase - 1]};{Text(player.transform.position)};{Text(crate != null ? crate.transform.position : Vector3.zero)}");
                    File.WriteAllLines(path, kept);
                    player.vitals.godMode = false;
                    Check(Game.save.SaveSilently(), $"{names[phase - 1]}: salvou");
                    yield return new WaitForSeconds(1f);
                }
            }
            End();
        }

        static PlayerAgent Other() => Game.players.FirstOrDefault(one => one != null && one != player);

        static string Counts() => $"{Game.pois.siteList.Count} lugares, {Game.pois.doorways.Count} portas, {Object.FindObjectsByType<LootCrate>(FindObjectsSortMode.None).Length} caixas, {Vehicle.all.Count} veiculos";

        static int DoorBy(Vector3 point) => Enumerable.Range(0, Game.pois.doorways.Count).Where(i => Game.pois.DoorAt(i) != null && WorldDoors.instance.Has(i)).OrderBy(i => (Game.pois.doorways[i].position - point).sqrMagnitude).DefaultIfEmpty(-1).First();

        static IEnumerator Host()
        {
            for (float until = Time.realtimeSinceStartup + 150f; Other() == null && Time.realtimeSinceStartup < until;) yield return null;
            PlayerAgent guest = Other();
            if (guest == null)
            {
                Check(false, "convidado nao entrou");
                End();
                yield break;
            }
            guest.vitals.godMode = true;
            yield return Await("c_mundo", 150f);
            yield return new WaitForSeconds(2f);
            Calm();
            Check(heard == Counts(), $"mesmo mundo: anfitriao [{Counts()}], convidado [{heard}]");
            if (!Spot("base_naval", "sala torpedos", false, out Vector3 sub) || !Spot("base_naval", "sala maquinas", false, out Vector3 aft))
            {
                Check(false, "submarino: sem pontos");
                sub = aft = guest.transform.position;
            }
            player.ServerTeleport(sub + Vector3.up * 0.1f, 0f);
            guest.ServerTeleport(sub + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(3f);
            Calm();
            Vector3 entry = guest.transform.position;
            Signal("h_sub", Text(sub));
            yield return Await("c_sub");
            yield return new WaitForSeconds(1f);
            Vector3 there = heard != null ? Point(heard) : Vector3.zero;
            Check(heard != null && Vector3.Distance(guest.transform.position, there) < 0.8f && Vector3.Distance(entry, sub) < 1.5f && Vector3.Distance(there, entry) > 1f, $"submarino: convidado entrou em {entry:0.0}, andou {Vector3.Distance(there, entry):0.0} m, anfitriao o ve a {Vector3.Distance(guest.transform.position, there):0.00} m de onde ele se ve");
            int door = DoorBy(sub);
            if (door >= 0)
            {
                PoiDoorway way = Game.pois.doorways[door];
                WorldDoors.instance.states[door] = WorldDoors.closed;
                guest.ServerTeleport(way.position + way.rotation * Vector3.forward * 1.2f + Vector3.up * 0.1f, way.rotation.eulerAngles.y + 180f);
                player.ServerTeleport(way.position + way.rotation * Vector3.forward * 2f + Vector3.up * 0.1f, way.rotation.eulerAngles.y + 180f);
                yield return new WaitForSeconds(1.5f);
                Signal("h_porta", door.ToString());
                yield return Await("c_porta");
                yield return new WaitForSeconds(1f);
                Check(WorldDoors.instance.states[door] == WorldDoors.opened, $"porta {door} aberta pelo convidado: anfitriao ve estado {WorldDoors.instance.states[door]}, convidado [{heard}]");
                Game.pois.DoorAt(door).Interact(player);
                yield return new WaitForSeconds(1f);
                Signal("h_fecha", WorldDoors.instance.states[door].ToString());
                yield return Await("c_fecha");
                Check(heard == WorldDoors.instance.states[door].ToString(), $"porta {door} mexida pelo anfitriao: aqui {WorldDoors.instance.states[door]}, convidado ve {heard}");
            }
            LootCrate crate = NearCrate(sub, 80f);
            if (crate != null)
            {
                crate.opened.Value = false;
                Vector3 beside = Around(crate.transform.position + Vector3.up * 0.4f, 1.3f, 0.8f).FirstOrDefault();
                guest.ServerTeleport(beside, Heading(crate.transform.position - beside));
                yield return new WaitForSeconds(1.5f);
                Calm();
                Signal("h_caixa", Text(crate.transform.position));
                yield return Await("c_caixa");
                yield return new WaitForSeconds(1f);
                Check(crate.opened.Value, $"caixa em {crate.transform.position:0.0} aberta pelo convidado: anfitriao ve {crate.opened.Value}, convidado [{heard}]");
            }
            else Check(false, "nenhuma caixa perto do submarino");
            Vehicle car = Vehicle.all.FirstOrDefault(one => one.kind == "carro" && one.isRunnable);
            if (car != null)
            {
                car.ServerSetup(car.maxHealth, car.tankLiters);
                Vector3 from = car.transform.position;
                player.ServerTeleport(from + Vector3.up * 3f + car.transform.right * 4f, 0f);
                guest.ServerTeleport(car.transform.TransformPoint(new Vector3(-car.shape.extents.x - 1.2f, 0.3f, car.shape.center.z)), car.transform.eulerAngles.y + 90f);
                yield return new WaitForSeconds(3f);
                bool seated = guest.seat.ServerEnter(car, 0);
                yield return new WaitForSeconds(1f);
                Signal("h_carro", seated.ToString());
                yield return Await("c_carro");
                yield return new WaitForSeconds(1.5f);
                Vector3 seen = heard != null ? Point(heard) : Vector3.zero;
                Check(seated && Vector3.Distance(from, car.transform.position) > 2f && Vector3.Distance(seen, car.transform.position) < 2f, $"carro: convidado dirigiu {Vector3.Distance(from, car.transform.position):0.0} m, anfitriao o ve a {Vector3.Distance(seen, car.transform.position):0.0} m de onde ele se ve");
                if (guest.seat.isSeated) guest.seat.ServerLeave(car.CurrentPose());
                yield return new WaitForSeconds(1f);
            }
            else Check(false, "nenhum carro no mundo");
            guest.ServerTeleport(sub + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(2f);
            guest.vitals.godMode = false;
            guest.vitals.ApplyDamage(new DamageInfo(99999f, guest.transform.position, Vector3.down, DamageSource.Debug));
            yield return new WaitForSeconds(2f);
            bool died = !guest.isAlive;
            Signal("h_morto", died.ToString());
            yield return Await("c_vivo");
            yield return new WaitForSeconds(1.5f);
            Check(died && guest.isAlive, $"morrer no submarino e renascer: morreu={died}, vivo={guest.isAlive} em {guest.transform.position:0.0}, convidado [{heard}]");
            Signal("h_fim", "fim");
            yield return new WaitForSeconds(2f);
            End();
        }

        static IEnumerator Guest()
        {
            yield return new WaitForSeconds(6f);
            Signal("c_mundo", Counts());
            yield return Await("h_sub", 150f);
            yield return new WaitForSeconds(1.5f);
            if (!Spot("base_naval", "sala maquinas", false, out Vector3 aft)) aft = player.transform.position + Vector3.forward * 4f;
            Vector3 start = player.transform.position;
            for (float t = 0f; t < 4f && (player.transform.position - start).magnitude < 4f; t += Time.deltaTime)
            {
                Vector3 way = aft - player.transform.position;
                player.motor.Face(Heading(way), 0f);
                GameInput.simulatedMove = Vector2.up;
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            yield return new WaitForSeconds(1.5f);
            Signal("c_sub", Text(player.transform.position));
            yield return Await("h_porta");
            if (heard != null)
            {
                int door = int.Parse(heard);
                yield return new WaitForSeconds(1f);
                Aim(Game.pois.DoorAt(door).center);
                yield return new WaitForSeconds(0.4f);
                string prompt = player.interactor.currentPrompt;
                Game.pois.DoorAt(door).Interact(player);
                yield return new WaitForSeconds(1.5f);
                Signal("c_porta", $"aviso {prompt}, estado {WorldDoors.instance.states[door]}");
                yield return Await("h_fecha");
                yield return new WaitForSeconds(1f);
                Signal("c_fecha", WorldDoors.instance.states[door].ToString());
            }
            yield return Await("h_caixa");
            if (heard != null)
            {
                LootCrate crate = NearCrate(Point(heard), 2f);
                if (crate != null) Aim(crate.transform.position + Vector3.up * 0.3f);
                yield return new WaitForSeconds(0.6f);
                if (crate != null) crate.Interact(player);
                yield return new WaitForSeconds(2f);
                Signal("c_caixa", $"caixa={crate != null}, aberta={crate != null && crate.isLooted}");
                Game.ui.CloseAll();
            }
            yield return Await("h_carro");
            yield return new WaitForSeconds(1f);
            for (float t = 0f; t < 3f; t += Time.deltaTime)
            {
                GameInput.simulatedMove = Vector2.up;
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            for (float t = 0f; t < 20f && player.seat.isSeated && player.seat.vehicle.speed > 0.3f; t += Time.deltaTime) yield return null;
            yield return new WaitForSeconds(1f);
            Signal("c_carro", Text(player.seat.isSeated ? player.seat.vehicle.transform.position : player.transform.position));
            yield return Await("h_morto");
            yield return new WaitForSeconds(2f);
            bool dead = !player.isAlive;
            player.RequestRespawnRpc(false);
            yield return new WaitForSeconds(3f);
            Signal("c_vivo", $"se viu morto={dead}, se ve vivo={player.isAlive}");
            yield return Await("h_fim");
            pilot.Leave();
        }

        static IEnumerator Frames()
        {
            Application.targetFrameRate = -1;
            QualitySettings.vSyncCount = 0;
            Game.world.SkipToNight();
            var places = new List<(string name, Vector3 point)>();
            if (Game.terrain.worldGeneration >= 5)
            {
                foreach (var one in new[] { ("cidade nova", "porto", new Vector3(-2f, 0.2f, 36f)), ("doca da base naval", "base_naval", Vector3.zero), ("aeroporto novo", "aeroporto", new Vector3(10f, 0.2f, 40f)), ("balneario", "balneario", new Vector3(0f, 0.2f, 12f)) })
                {
                    if (one.Item2 == "base_naval" && Spot("base_naval", "sala doca", false, out Vector3 dock)) places.Add((one.Item1, dock));
                    else if (AbismoPlaces.TryStand(one.Item2, out AbismoStand stand)) places.Add((one.Item1, stand.World(one.Item3)));
                }
            }
            else
            {
                foreach (var one in new[] { ("cidade antiga", PoiKind.Town), ("base aerea antiga", PoiKind.Airfield), ("base militar antiga", PoiKind.Military) })
                {
                    if (Game.pois.TryFind(one.Item2, out PoiInfo info)) places.Add((one.Item1, info.position + Vector3.right * 6f));
                }
            }
            foreach (var place in places)
            {
                Vector3 point = place.point;
                if (Floor(point, 2.5f, 8f, out Vector3 floor)) point = floor;
                player.ServerTeleport(point + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(5f);
                Game.world.SkipToNight();
                Calm();
                yield return new WaitForSeconds(1f);
                var times = new List<float>();
                var shares = new List<string>();
                for (int side = 0; side < 4; side++)
                {
                    player.motor.Face(side * 90f, 0f);
                    yield return new WaitForSeconds(0.8f);
                    int from = times.Count;
                    for (float until = Time.realtimeSinceStartup + 1.5f; Time.realtimeSinceStartup < until;)
                    {
                        yield return null;
                        times.Add(Time.unscaledDeltaTime * 1000f);
                    }
                    shares.Add(times.Skip(from).Average().ToString("0.0"));
                    if (side == 0) yield return Snap("quadro_" + place.name.Replace(' ', '_'));
                }
                times.Sort();
                Say($"QUADRO {place.name}: medio {times.Average():0.00} ms, mediana {times[times.Count / 2]:0.00}, pior lado {shares.Max(one => float.Parse(one)):0.0}, lados {string.Join("/", shares)}, luzes {Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Count(one => one.enabled)} ({Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Count(one => one.enabled && one.shadows != LightShadows.None)} com sombra)");
            }
            pilot.Leave();
        }

        static IEnumerator Snap(string name)
        {
            yield return new WaitForEndOfFrame();
            pilot.Shot(name);
            yield return null;
        }

        static IEnumerator Probe()
        {
            string[] want = Option("-jogaSonda", string.Empty).Split(';');
            if (!AbismoPlaces.TryStand(want[0], out AbismoStand stand)) yield break;
            player.ServerTeleport(stand.World(new Vector3(Number(want[1]), Number(want[3]) + 20f, Number(want[5]))), 0f);
            yield return new WaitForSeconds(2f);
            Physics.SyncTransforms();
            float height = Number(want[3]);
            for (float z = Number(want[5]); z <= Number(want[6]) + 0.01f; z += 0.5f)
            {
                var row = new List<string>();
                for (float x = Number(want[1]); x <= Number(want[2]) + 0.01f; x += 0.45f)
                {
                    Vector3 point = stand.World(new Vector3(x, height + 1.9f, z));
                    string low = Physics.Raycast(point, Vector3.down, out RaycastHit hit, Number(want[4]), Layers.groundMask, QueryTriggerInteraction.Ignore) ? stand.Local(hit.point).y.ToString("0.0") : "-";
                    Vector3 feet = stand.World(new Vector3(x, height, z));
                    string body = string.Join(",", Physics.OverlapCapsule(feet + Vector3.up * 0.5f, feet + Vector3.up * 1.5f, 0.33f, ~0, QueryTriggerInteraction.Ignore).Where(one => !one.transform.IsChildOf(player.transform)).Select(one => one.name).Distinct());
                    row.Add($"{x:0.0}:{low}{(body.Length > 0 ? "[" + body + "]" : string.Empty)}");
                }
                Say($"SONDA z {z:0.0}  " + string.Join("  ", row));
            }
            string trail = Option("-trilha", string.Empty);
            if (trail.Length > 0)
            {
                Vector3[] points = trail.Split('>').Select(one => stand.World(Point(one))).ToArray();
                player.ServerTeleport(points[0] + Vector3.up * 0.06f, Heading(points[1] - points[0]));
                yield return new WaitForSeconds(0.6f);
                for (int i = 1; i < points.Length; i++)
                {
                    float said = 0f;
                    for (float t = 0f; t < 3f; t += Time.deltaTime)
                    {
                        Vector3 gap = points[i] - player.transform.position;
                        if (new Vector2(gap.x, gap.z).magnitude < 0.35f && Mathf.Abs(gap.y) < 0.9f) break;
                        player.motor.Face(Heading(gap), 4f);
                        GameInput.simulatedMove = Vector2.up;
                        if (t >= said)
                        {
                            said += 0.25f;
                            Vector3 flat = new Vector3(gap.x, 0f, gap.z).normalized;
                            string ahead = string.Join(",", Physics.CapsuleCastAll(player.transform.position + Vector3.up * 0.4f - flat * 0.2f, player.transform.position + Vector3.up * 1.45f - flat * 0.2f, 0.34f, flat, 0.5f, ~0, QueryTriggerInteraction.Ignore).Where(one => !one.collider.transform.IsChildOf(player.transform)).Select(one => $"{one.collider.name}@{(one.point == Vector3.zero ? "dentro" : stand.Local(one.point).ToString("0.00"))}").Take(4));
                            Say($"TRILHA {i} t{t:0.0} pes {stand.Local(player.transform.position):0.00} chao={player.motor.isGrounded} frente {ahead}");
                        }
                        yield return null;
                    }
                    GameInput.simulatedMove = Vector2.zero;
                }
            }
            End();
        }

        static IEnumerator Robbery()
        {
            yield return new WaitForSeconds(2f);
            PolicePatrol patrol = Object.FindObjectsByType<PolicePatrol>(FindObjectsSortMode.None).FirstOrDefault(one => Name(Home(one.center)) == "porto");
            GroundLoot loot = GroundLoot.instance;
            if (patrol == null)
            {
                Check(false, "sem patrulha no porto");
                End();
                yield break;
            }
            player.ServerTeleport(patrol.center + Vector3.up * 2f, 0f);
            yield return new WaitForSeconds(3f);
            var guarded = new List<int>();
            for (int i = 0; i < loot.entries.Count; i++) if (!loot.entries[i].isEmpty && PolicePatrol.StationAt(loot.entries[i].position) != null) guarded.Add(i);
            Say($"semente {Game.terrain.seed}: {guarded.Count} saques guardados, {patrol.postCount} postos");
            int called = 0;
            int tried = 0;
            foreach (int i in guarded)
            {
                Vector3 place = loot.entries[i].position;
                Vector3 feet = Vector3.zero;
                for (int k = 0; k < 24 && feet == Vector3.zero; k++)
                {
                    if (Floor(place + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * (k < 12 ? 1.1f : 0.8f), 0.5f, 2f, out Vector3 floor) && Room(floor) && !GroundLoot.Blocked(floor + Vector3.up * 1.6f, place)) feet = floor;
                }
                if (feet == Vector3.zero) continue;
                PoliceWatch.Forgive(player.OwnerClientId);
                Calm(0.1f);
                player.inventory.ServerClear();
                player.ServerTeleport(feet, Heading(place - feet));
                yield return new WaitForSeconds(2.5f);
                if (loot.entries[i].isEmpty) continue;
                List<Enemy> officers = Game.enemies.active.Where(one => one.isPolice && one.isAlive).ToList();
                int inside = officers.Count(one => patrol.Covers(one.transform.position, 1.5f));
                loot.RequestPickup(i, loot.entries[i].stack);
                yield return new WaitForSeconds(1f);
                if (!loot.entries[i].isEmpty)
                {
                    Say($"INFO  nao pegou em {place:0.0}: jogador a {Vector3.Distance(player.transform.position, place):0.0} m");
                    continue;
                }
                tried++;
                bool wanted = PoliceWatch.IsWanted(player.OwnerClientId);
                if (wanted) called++;
                else Say($"INFO  roubo sem alarme em {place:0.0}: {officers.Count} policiais, {inside} dentro, mais perto a {(officers.Count > 0 ? officers.Min(one => Vector3.Distance(one.transform.position, place)) : -1f):0.0} m");
                if (tried >= 12) break;
            }
            Check(tried > 0 && called == tried, $"semente {Game.terrain.seed}: roubo em pe na delegacia chamou a policia em {called} de {tried}");
            End();
        }

        static float Number(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
    }
}
