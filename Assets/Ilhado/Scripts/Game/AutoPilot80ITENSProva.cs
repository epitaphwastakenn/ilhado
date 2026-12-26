using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        static ushort Index(string id) => Game.items.IndexOf(id);

        static float Litros(string id)
        {
            float total = 0f;
            for (int p = 0; p < InventoryModel.pageCount; p++)
            {
                foreach (GridItem item in player.inventory.model.pages[p].items) if (item.stack.item == Index(id)) total += FuelCan.Left(item.stack);
            }
            return total;
        }

        static void Pockets()
        {
            player.inventory.ServerClear();
            player.inventory.ServerAdd(new ItemStack(Index("mochila_viagem"), 1));
            for (int p = 0; p < InventoryModel.pageCount; p++)
            {
                foreach (GridItem item in new List<GridItem>(player.inventory.model.pages[p].items))
                {
                    player.inventory.model.ToggleEquip(ItemLocation.AtPage((InventoryPage)p, item.x, item.y));
                    return;
                }
            }
        }

        static IEnumerator Craft(string recipe, string result)
        {
            CraftingDatabase crafting = Game.data.crafting;
            int at = -1;
            for (int i = 0; crafting.Get(i) != null; i++) if (crafting.Get(i).id == recipe) at = i;
            if (at < 0)
            {
                Check(false, "sem receita " + recipe);
                yield break;
            }
            int before = player.inventory.ServerCount(Index(result));
            player.inventory.RequestCraftRpc((ushort)at, 1);
            yield return new WaitForSeconds(0.3f);
            Check(player.inventory.ServerCount(Index(result)) == before + 1, $"fabricar {recipe}: {before} -> {player.inventory.ServerCount(Index(result))}");
        }

        static IEnumerator Tap()
        {
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Wait(float limit)
        {
            yield return new WaitForSeconds(0.3f);
            for (float left = limit; left > 0f && player.inventory.isFueling; left -= Time.deltaTime) yield return null;
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator ItemProof()
        {
            Vector3 site = ItemSite(5, 5);
            yield return Night(false);
            foreach (string id in new[] { FuelCan.largeId, "armario_reforcado", "gerador_industrial", "gerador_silencioso", "gerador_industrial_silencioso" }) Check(Game.items.Find(id) != null && Game.items.Find(id).mesh != null && Game.items.Find(id).icon != null, "item com modelo e ícone: " + id);
            StructurePiece safe = Raise("cofre_reforcado", site + new Vector3(5f, 0f, 5f), 180f);
            StructurePiece strong = Raise("armario_reforcado", site + new Vector3(2f, 0f, 5f), 180f);
            Check(safe.storage.width == 6 && safe.storage.height == 6, $"cofre reforçado {safe.storage.width}x{safe.storage.height}");
            Check(strong.storage.width == 8 && strong.storage.height == 10 && Mathf.Approximately(strong.maxHealth, 6500f), $"armário reforçado {strong.storage.width}x{strong.storage.height}, vida {strong.maxHealth:0}");
            if (Words("-veiculos") != null)
            {
                yield return ProvePours(site);
                yield break;
            }
            yield return ProveCrafts(site);
            yield return ProvePours(site);
            yield return ProvePlants(site);
            yield return ProvePump();
            yield return ProveBag();
        }

        static IEnumerator ProveCrafts(Vector3 site)
        {
            Raise("bigorna", site + new Vector3(-5f, 0f, 4f), 180f);
            yield return Stand(site + new Vector3(-5f, 0.05f, 2.4f), site + new Vector3(-5f, 0.6f, 4f));
            Pockets();
            foreach (float liters in new[] { 30f, 12.5f, 0f, 8f }) Fill(FuelCan.smallId, liters);
            yield return new WaitForSeconds(0.3f);
            Check(Mathf.Abs(Litros(FuelCan.smallId) - 50.5f) < 0.05f, $"quatro galões na mochila somam {Litros(FuelCan.smallId):0.0} L");
            yield return Craft(FuelCan.largeId, FuelCan.largeId);
            Check(Mathf.Abs(Litros(FuelCan.largeId) - 50.5f) < 0.05f && player.inventory.ServerCount(Index(FuelCan.smallId)) == 0, $"o industrial nasce com a soma: {Litros(FuelCan.largeId):0.0} L");
            Pockets();
            player.inventory.ServerAdd(new ItemStack(Index("gerador"), 1));
            player.inventory.ServerAdd(new ItemStack(Index("supressor"), 1));
            yield return Craft("gerador_silencioso", "gerador_silencioso");
            Pockets();
            for (int i = 0; i < 4; i++) player.inventory.ServerAdd(new ItemStack(Index("gerador"), 1));
            yield return Craft("gerador_industrial", "gerador_industrial");
            player.inventory.ServerAdd(new ItemStack(Index("supressor"), 1));
            yield return Craft("gerador_industrial_silencioso", "gerador_industrial_silencioso");
            Pockets();
            for (int i = 0; i < 4; i++) player.inventory.ServerAdd(new ItemStack(Index("gerador_silencioso"), 1));
            yield return Craft("gerador_industrial_silencioso_4", "gerador_industrial_silencioso");
            Pockets();
            player.inventory.ServerAdd(new ItemStack(Index("metal"), 60));
            player.inventory.ServerAdd(new ItemStack(Index("metal"), 60));
            player.inventory.ServerAdd(new ItemStack(Index("teclado"), 1));
            yield return Craft("armario_reforcado", "armario_reforcado");
            Pockets();
            player.inventory.ServerAdd(new ItemStack(Index("metal"), 55));
            player.inventory.ServerAdd(new ItemStack(Index("corda"), 3));
            Fill(FuelCan.smallId, 30f);
            Fill(FuelCan.smallId, 4f);
            yield return Craft("gerador", "gerador");
            Check(Mathf.Abs(Litros(FuelCan.smallId) - 30f) < 0.05f, $"o gerador gasta o galão mais vazio, sobra o de {Litros(FuelCan.smallId):0.0} L");
        }

        static IEnumerator ProvePours(Vector3 site)
        {
            Vector3 lot = site + new Vector3(0f, 0.2f, -1f);
            string[] kinds = (Words("-veiculos") ?? "jipe,helicoptero,f16").Split(',');
            foreach (string kind in kinds)
            {
                Vehicle ride = VehicleSystem.instance.Spawn(kind, lot, Quaternion.Euler(0f, 90f, 0f), Swatch.ClothBlue);
                if (ride == null)
                {
                    Check(false, "sem veículo " + kind);
                    continue;
                }
                ride.ServerSetup(ride.maxHealth, 5f);
                yield return new WaitForSeconds(1.5f);
                bool big = kind != "jipe";
                string id = big ? FuelCan.largeId : FuelCan.smallId;
                player.inventory.ServerClear();
                Fill(id, FuelCan.Capacity(Game.items.Find(id)));
                yield return Hold(id);
                Vector3 side = ride.NearestPoint(ride.center + Vector3.back * 12f);
                yield return Arrive(new Vector3(side.x, site.y + 0.05f, side.z - 1.3f), new Vector3(side.x, Mathf.Max(side.y, site.y + 0.9f), side.z + 0.3f));
                string prompt = player.interactor.currentPrompt;
                float had = Litros(id);
                float tank = ride.fuel.Value;
                yield return Tap();
                pilot.Note($"{kind}: velocidade {ride.speed:0.00}, distância {Vector3.Distance(ride.NearestPoint(player.eyePosition), player.eyePosition):0.00}, chão {player.motor.isGrounded}");
                Check(player.inventory.isPouring, $"{kind}: E começa a despejar, aviso \"{prompt}\", durante \"{player.interactor.currentPrompt}\"");
                yield return Wait(9f);
                float moved = ride.fuel.Value - tank;
                float want = Mathf.Min(had, ride.tankLiters - tank);
                Check(Mathf.Abs(moved - want) < 0.4f && Mathf.Abs(had - Litros(id) - moved) < 0.4f && player.inventory.ServerCount(Index(id)) == 1, $"{kind}: tanque {tank:0.0} -> {ride.fuel.Value:0.0} de {ride.tankLiters:0}, galão {had:0.0} -> {Litros(id):0.0}, e o galão fica");
                if (kind == "jipe")
                {
                    ride.ServerSetup(ride.maxHealth, 5f);
                    player.inventory.ServerSetFuel(player.inventory.heldLocation, player.inventory.heldItem, 30f);
                    yield return new WaitForSeconds(0.5f);
                    GameInput.SimulateHold(GameButton.Interact, true);
                    GameInput.SimulatePress(GameButton.Interact);
                    yield return new WaitForSeconds(1.2f);
                    GameInput.SimulateHold(GameButton.Interact, false);
                    yield return new WaitForSeconds(0.4f);
                    float after = ride.fuel.Value;
                    yield return new WaitForSeconds(0.6f);
                    Check(!player.inventory.isFueling && after > 10f && after < 24f && Mathf.Approximately(after, ride.fuel.Value), $"segurar e soltar para no meio: tanque {after:0.0}");
                }
                ride.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
            player.inventory.ServerClear();
            Fill(FuelCan.smallId, 0f);
            Fill(FuelCan.smallId, 21f);
            yield return Hold(FuelCan.smallId);
            Check(Mathf.Abs(FuelCan.Left(player.inventory.heldStack) - 21f) < 0.05f, $"a tecla traz o galão com gasolina: {FuelCan.Left(player.inventory.heldStack):0.0} L na mão");
        }

        static IEnumerator ProvePlants(Vector3 site)
        {
            var saves = new List<StructureSave>();
            foreach (string id in new[] { "gerador", "gerador_silencioso", "gerador_industrial", "gerador_industrial_silencioso" })
            {
                bool big = id.Contains("industrial");
                Vector3 spot = site + new Vector3(0f, 0f, -2f);
                player.inventory.ServerClear();
                yield return Arrive(spot + new Vector3(0f, 0.05f, big ? 2.6f : 2.2f), spot);
                StructurePiece piece = Fort(id, player.eyePosition, spot, 180f, id);
                if (piece == null) continue;
                var plant = (Generator)piece.device;
                Check(Mathf.Approximately(plant.tankLiters, big ? 240f : 60f) && Mathf.Approximately(plant.powerRange, big ? 40f : 20f) && Mathf.Approximately(plant.litersPerMinute, big ? 1.34f : 0.67f), $"{id}: tanque {plant.tankLiters:0}, alcance {plant.powerRange:0}, gasto {plant.litersPerMinute:0.00} L/min, voz {plant.voice.sound} até {plant.voice.range:0} m");
                string can = big ? FuelCan.largeId : FuelCan.smallId;
                Fill(can, 1000f);
                yield return Hold(can);
                yield return Arrive(piece.transform.position + piece.transform.forward * (big ? 1.9f : 1.6f) + Vector3.up * 0.05f, piece.center);
                string prompt = player.interactor.currentPrompt;
                yield return Tap();
                yield return Wait(9f);
                float full = big ? 120f : 30f;
                Check(plant.isRunning && Mathf.Abs(plant.fuel.Value - full) < 0.6f && Litros(can) < 0.05f, $"{id}: \"{prompt}\" despeja {plant.fuel.Value:0.0} L e liga; galão com {Litros(can):0.0}");
                Vector3 near = piece.transform.position + piece.transform.right * (plant.powerRange - 2f);
                Vector3 far = piece.transform.position + piece.transform.right * (plant.powerRange + 2f);
                Check(Defenses.PowerFor(near) == plant && Defenses.PowerFor(far) == null, $"{id}: energia a {plant.powerRange - 2f:0} m sim, a {plant.powerRange + 2f:0} m não");
                float before = plant.fuel.Value;
                plant.ServerSet(before, true);
                float begin = Time.time;
                yield return new WaitForSeconds(big ? 14f : 24f);
                float used = before - plant.fuel.Value;
                float due = plant.litersPerMinute * (Time.time - begin) / 60f;
                Check(used <= due + 0.02f && used >= due - 0.27f, $"{id}: gastou {used:0.00} L em {Time.time - begin:0} s (esperado perto de {due:0.00})");
                foreach (StructureSave save in Game.building.CaptureStructures()) if (save.pieceId == id) saves.Add(JsonUtility.FromJson<StructureSave>(JsonUtility.ToJson(save)));
                yield return new WaitForSeconds(0.2f);
                int cans = player.inventory.ServerCount(Index(FuelCan.smallId)) + player.inventory.ServerCount(Index(FuelCan.largeId));
                float inside = plant.fuel.Value;
                bool gone = Game.building.ServerDemolish(piece, player, out string reason);
                yield return new WaitForSeconds(0.5f);
                int left = player.inventory.ServerCount(Index(FuelCan.smallId)) + player.inventory.ServerCount(Index(FuelCan.largeId));
                Check(gone && cans == left && Mathf.Abs(Litros(can) - inside) < 0.6f, $"{id}: recolher não cria galão ({cans} -> {left}) e os {inside:0.0} L voltam para ele: {Litros(can):0.0} {reason}");
            }
            for (int i = 0; i < saves.Count; i++) saves[i].position = site + new Vector3(-4f + i * 2.7f, 0f, -5f);
            Game.building.RestoreStructures(saves);
            yield return new WaitForSeconds(3f);
            foreach (StructureSave save in saves)
            {
                Generator back = null;
                foreach (Generator plant in Defenses.generators) if (plant.piece.pieceId == save.pieceId) back = plant;
                Check(back != null && back.isRunning && Mathf.Abs(back.fuel.Value - save.fuel) < 0.4f, $"salvar e carregar {save.pieceId}: {save.fuel:0.0} -> {(back != null ? back.fuel.Value : -1f):0.0} L");
            }
        }

        static IEnumerator ProvePump()
        {
            IReadOnlyList<Vector3> pumps = Game.pois.fuelPumps;
            pilot.Note("bombas no mapa: " + pumps.Count);
            if (pumps.Count == 0) yield break;
            Vector3 pump = pumps[0];
            foreach (string id in new[] { FuelCan.smallId, FuelCan.largeId })
            {
                player.inventory.ServerClear();
                Fill(id, 3f);
                yield return Hold(id);
                bool met = false;
                for (int i = 0; i < 8 && !met; i++)
                {
                    Vector3 feet = pump + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 1.7f;
                    feet.y = pump.y + 0.1f;
                    yield return Arrive(feet, pump + Vector3.up * 0.9f);
                    met = player.interactor.current is FuelPump && player.interactor.currentPrompt != null && player.interactor.currentPrompt.Contains("Encher");
                }
                string prompt = player.interactor.currentPrompt;
                float begin = Time.time;
                yield return Tap();
                yield return Wait(12f);
                float capacity = FuelCan.Capacity(Game.items.Find(id));
                Check(met && Mathf.Abs(Litros(id) - capacity) < 0.05f, $"bomba enche {id}: \"{prompt}\", 3 -> {Litros(id):0.0} L em {Time.time - begin:0.0} s");
                Check(player.interactor.currentPrompt == null || !player.interactor.currentPrompt.Contains("Encher"), $"bomba com galão cheio: \"{player.interactor.currentPrompt}\"");
            }
            Vector3 fake = pump + new Vector3(30f, 0f, 0f);
            player.inventory.ServerSetFuel(player.inventory.heldLocation, player.inventory.heldItem, 2f);
            player.inventory.AskFuel(FuelJob.Pump, null, fake);
            yield return new WaitForSeconds(0.6f);
            Check(!player.inventory.isFueling && Litros(FuelCan.largeId) < 3f, "bomba inventada não enche");
        }

        static IEnumerator ProveBag()
        {
            Pockets();
            Fill(FuelCan.smallId, 17.3f);
            Fill(FuelCan.largeId, 88f);
            yield return new WaitForSeconds(0.3f);
            var save = JsonUtility.FromJson<InventorySave>(JsonUtility.ToJson(player.inventory.ServerCapture()));
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.2f);
            player.inventory.ServerRestore(save);
            yield return new WaitForSeconds(0.3f);
            Check(Mathf.Abs(Litros(FuelCan.smallId) - 17.3f) < 0.06f && Mathf.Abs(Litros(FuelCan.largeId) - 88f) < 0.06f, $"salvar e carregar os galões: {Litros(FuelCan.smallId):0.0} e {Litros(FuelCan.largeId):0.0} L");
            var old = JsonUtility.FromJson<InventorySave>("{\"items\":[{\"id\":\"galao_gasolina\",\"amount\":1,\"data\":0,\"extra\":0,\"kind\":0,\"page\":0,\"slot\":0,\"x\":0,\"y\":0,\"rotated\":false}]}");
            player.inventory.ServerClear();
            player.inventory.ServerRestore(old);
            yield return new WaitForSeconds(0.3f);
            Check(Mathf.Abs(Litros(FuelCan.smallId) - 30f) < 0.05f, $"galão de mundo antigo vira galão cheio de {Litros(FuelCan.smallId):0.0} L");
            int seen = 0;
            float least = 1f;
            float most = 0f;
            var rolled = new List<ItemStack>();
            foreach (LootTable table in Game.data.lootTables)
            {
                for (int i = 0; table != null && i < 60; i++) table.Roll(rolled, 0f);
            }
            foreach (ItemStack stack in rolled)
            {
                if (stack.item != Index(FuelCan.smallId)) continue;
                seen++;
                float share = FuelCan.Left01(stack.definition, stack);
                least = Mathf.Min(least, share);
                most = Mathf.Max(most, share);
            }
            Check(seen > 20 && least >= 0.38f && most > 0.9f, $"{seen} galões achados entre {least * 100f:0}% e {most * 100f:0}%");
            ItemDefinition can = Game.items.Find(FuelCan.smallId);
            Check(Mathf.Abs(FuelCan.Worth(can, new ItemStack(1, 1, 300)) - 0.45f) < 0.01f && FuelCan.Worth(can, new ItemStack(1, 1, 0)) > 0.99f, "galão vazio vale 45% do cheio");
        }

        static IEnumerator ItemReturn()
        {
            yield return new WaitForSeconds(2f);
            foreach (Generator plant in Defenses.generators) pilot.Note($"gerador {plant.piece.pieceId}: {plant.fuel.Value:0.0} de {plant.tankLiters:0} L, ligado={plant.isRunning}");
            int cans = 0;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.storage == null) continue;
                foreach (GridItem item in piece.storage.EnsureGrid().items)
                {
                    if (!FuelCan.Is(item.stack)) continue;
                    cans++;
                    pilot.Note($"{piece.pieceId}: galão com {FuelCan.Left(item.stack):0.0} L");
                }
            }
            pilot.Note($"na mochila: {player.inventory.ServerCount(Index(FuelCan.smallId))} galões, {Litros(FuelCan.smallId):0.0} L");
            Check(Defenses.generators.Count > 0, $"{Defenses.generators.Count} geradores e {cans} galões guardados abriram");
        }

        static IEnumerator ItemShared()
        {
            if (!Game.isHost)
            {
                yield return ItemGuest();
                yield break;
            }
            Vector3 site = ItemSite(5, 4);
            Vehicle car = VehicleSystem.instance.Spawn("jipe", site + new Vector3(3f, 0.2f, 1.5f), Quaternion.Euler(0f, 90f, 0f), Swatch.ClothRed);
            car.ServerSetup(car.maxHealth, 5f);
            PlayerAgent guest = null;
            for (float left = 100f; left > 0f && guest == null; left -= Time.deltaTime)
            {
                foreach (PlayerAgent agent in Game.players) if (agent != player && agent.IsSpawned && !string.IsNullOrEmpty(agent.displayName)) guest = agent;
                yield return null;
            }
            if (guest == null)
            {
                Check(false, "convidado não entrou");
                yield break;
            }
            guest.vitals.godMode = true;
            StructurePiece plant = Game.building.ServerSpawnFor(Game.data.buildCatalog.Find("gerador_industrial"), site + new Vector3(4.5f, 0f, -4.5f), Quaternion.identity, guest);
            yield return new WaitForSeconds(5f);
            yield return Stand(site + new Vector3(0f, 0.05f, -3.5f), site + new Vector3(0f, 1f, 1.5f));
            guest.inventory.ServerClear();
            guest.inventory.ServerAdd(new ItemStack(Index(FuelCan.smallId), 1));
            yield return Bring(guest, site + new Vector3(3f, 0.05f, -0.6f));
            for (float left = 90f; left > 0f && !guest.inventory.isPouring; left -= Time.deltaTime) yield return null;
            Check(guest.inventory.isPouring, "o anfitrião vê o convidado despejando no carro");
            yield return new WaitForSeconds(1.2f);
            Vector3 chest = guest.transform.position + Vector3.up;
            Take("anfitriao_ve_carro", chest + new Vector3(-1.9f, 0.5f, -1.6f), chest, 50f);
            for (float left = 8f; left > 0f && guest.inventory.isPouring; left -= Time.deltaTime) yield return null;
            yield return new WaitForSeconds(0.5f);
            Check(Mathf.Abs(car.fuel.Value - 35f) < 0.4f, $"carro do convidado: 5 -> {car.fuel.Value:0.0} L");
            guest.inventory.ServerClear();
            guest.inventory.ServerAdd(new ItemStack(Index(FuelCan.largeId), 1, 200));
            yield return Bring(guest, site + new Vector3(4.5f, 0.05f, -2.4f));
            for (float left = 90f; left > 0f && !guest.inventory.isPouring; left -= Time.deltaTime) yield return null;
            yield return new WaitForSeconds(1.2f);
            chest = guest.transform.position + Vector3.up;
            Take("anfitriao_ve_gerador", chest + new Vector3(1.9f, 0.5f, -1.6f), chest, 50f);
            for (float left = 9f; left > 0f && guest != null && guest.inventory.isPouring; left -= Time.deltaTime) yield return null;
            yield return new WaitForSeconds(0.5f);
            var engine = (Generator)plant.device;
            Check(engine.isRunning && Mathf.Abs(engine.fuel.Value - 100f) < 0.6f, $"gerador industrial do convidado: {engine.fuel.Value:0.0} L, ligado={engine.isRunning}");
            float limit = Time.time + 30f;
            while (Time.time < limit && guest != null && Game.players.Contains(guest)) yield return null;
            yield return new WaitForSeconds(3f);
        }

        static IEnumerator Bring(PlayerAgent guest, Vector3 mark)
        {
            int still = 0;
            for (float left = 150f; left > 0f && still < 3 && guest != null; left -= 1.5f)
            {
                bool there = Vector3.Distance(guest.transform.position, mark) < 1.2f;
                still = there ? still + 1 : 0;
                if (!there) guest.ServerTeleport(mark, 0f);
                yield return new WaitForSeconds(1.5f);
            }
            Check(still >= 3, $"convidado no lugar {mark:0.0}");
        }

        static IEnumerator ItemGuest()
        {
            Vehicle car = null;
            for (float left = 200f; left > 0f && (car == null || player.inventory.model.Count(Index(FuelCan.smallId)) == 0 || Vector3.Distance(player.transform.position, car.transform.position) > 4f); left -= 0.3f)
            {
                foreach (Vehicle vehicle in Vehicle.all) if (Vector3.Distance(vehicle.transform.position, player.transform.position) < 6f) car = vehicle;
                yield return new WaitForSeconds(0.3f);
            }
            if (car == null)
            {
                Check(false, "o convidado não achou o carro");
                yield break;
            }
            yield return new WaitForSeconds(3f);
            yield return GuestPour(FuelCan.smallId, car.center, () => car.fuel.Value, "carro", 30f, 35f);
            Generator plant = null;
            for (float left = 90f; left > 0f && (plant == null || player.inventory.model.Count(Index(FuelCan.largeId)) == 0); left -= 0.3f)
            {
                foreach (Generator generator in Defenses.generators) if (Vector3.Distance(generator.transform.position, player.transform.position) < 3f) plant = generator;
                yield return new WaitForSeconds(0.3f);
            }
            if (plant == null)
            {
                Check(false, "o convidado não achou o gerador");
                yield break;
            }
            yield return new WaitForSeconds(2f);
            yield return GuestPour(FuelCan.largeId, plant.piece.center, () => plant.fuel.Value, "gerador", 100f, 100f);
            yield return new WaitForSeconds(2f);
            Check(plant.isRunning, "o convidado vê o gerador ligado: \"" + plant.Prompt(player) + "\"");
        }

        static IEnumerator GuestPour(string id, Vector3 target, System.Func<float> tank, string name, float had, float want)
        {
            ushort[] bar = player.inventory.model.hotbar;
            for (int i = 0; i < bar.Length; i++) if (bar[i] == Index(id)) player.inventory.RequestSelectRpc((byte)(i + 1));
            yield return new WaitForSeconds(1f);
            for (float left = 1.5f; left > 0f; left -= Time.deltaTime)
            {
                AutoPilot5ST.Aim(player, target);
                yield return null;
            }
            float before = FuelCan.Left(player.inventory.heldStack);
            string prompt = player.interactor.currentPrompt;
            Ray look = new Ray(player.eyePosition, target - player.eyePosition);
            bool seen = Physics.Raycast(look, out RaycastHit ahead, 5f, Layers.interactMask, QueryTriggerInteraction.Collide);
            pilot.Note($"mira no {name}: {(seen ? ahead.collider.name + " de " + ahead.collider.transform.root.name + $" a {ahead.distance:0.0} m" : "nada")}, alvo a {Vector3.Distance(player.eyePosition, target):0.0} m");
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.3f);
            Check(player.inventory.isPouring, $"convidado despeja no {name}: \"{prompt}\", galão {before:0.0} -> {FuelCan.Left(player.inventory.heldStack):0.0} L no meio");
            pilot.Shot("despeja_" + name);
            for (float left = 9f; left > 0f && player.inventory.isFueling; left -= Time.deltaTime) yield return null;
            yield return new WaitForSeconds(0.6f);
            Check(Mathf.Abs(before - had) < 0.1f && Mathf.Abs(tank() - want) < 0.7f && FuelCan.Left(player.inventory.heldStack) < 0.1f, $"convidado vê o {name} com {tank():0.0} L e o galão com {FuelCan.Left(player.inventory.heldStack):0.0} L");
        }
    }
}
