using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot89ROCA
    {
        static bool started;
        static bool firing;
        static int held;
        static Vector2 walk;
        static int passed;
        static int failed;
        static AutoPilot pilot;
        static PlayerAgent me;

        static FarmSystem farm => FarmSystem.instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            started = false;
            passed = 0;
            failed = 0;
        }

        public static void Register()
        {
            ResetStatics();
            AutoPilot89ROCAMoldes.Begin();
            AutoPilot.RegisterMode("rocaProva", (owner, player, t) => Drive(owner, player, t, Prove));
            AutoPilot.RegisterMode("rocaFotos", (owner, player, t) => Drive(owner, player, t, Show));
            AutoPilot.RegisterMode("rocaVolta", (owner, player, t) => Drive(owner, player, t, Back));
            AutoPilot.RegisterMode("rocaRede", (owner, player, t) => Drive(owner, player, t, () => Game.isHost ? Host() : Guest()));
            AutoPilot.ShareMode("rocaRede");
            AutoPilot.RegisterMode("rocaFinal", (owner, player, t) => Drive(owner, player, t, Last));
        }

        static void Drive(AutoPilot owner, PlayerAgent player, float t, System.Func<IEnumerator> routine)
        {
            GameInput.simulatedFire = firing;
            GameInput.simulatedMove = walk;
            if (Game.isHost) player.vitals.godMode = true;
            if (t > 280f && owner.Once("rocaLimite"))
            {
                Say("resultado passou do tempo");
                owner.Leave();
            }
            if (t < 2f || started) return;
            started = true;
            pilot = owner;
            me = player;
            owner.Once("timeout");
            owner.StartCoroutine(routine());
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            Say((ok ? "OK    " : "FALHA ") + text);
        }

        static void Say(string text)
        {
            pilot.Note(text);
            Debug.Log("[Roca] " + text);
        }

        static IEnumerator End(string name)
        {
            GameInput.simulatedFire = false;
            GameInput.SimulateHold(GameButton.Interact, false);
            Say($"resultado {name}: {passed} OK, {failed} falhas");
            yield return new WaitForSecondsRealtime(0.5f);
            pilot.Leave();
        }

        static void Snap(string name)
        {
            farm.DrawNow();
            pilot.Shot(name);
        }

        static void Drone(string name, Vector3 eye, Vector3 target, float wide, float far)
        {
            farm.DrawNow();
            pilot.DroneShot(name, eye, target, wide, far);
        }

        static IEnumerator Until(System.Func<bool> ready, float seconds)
        {
            for (float since = Time.realtimeSinceStartup; !ready() && Time.realtimeSinceStartup - since < seconds;) yield return null;
        }

        static IEnumerator Press(System.Func<bool> done)
        {
            GameInput.simulatedFireFrame = Time.frameCount;
            for (float since = Time.realtimeSinceStartup; !done() && Time.realtimeSinceStartup - since < 2.5f;)
            {
                firing = true;
                yield return null;
            }
            firing = false;
            if (!done())
            {
                Snap("travou" + failed);
                Say($"clique sem efeito: vivo {me.isAlive}, livre {GameInput.gameplayEnabled}, mao {me.inventory.heldItem?.id}, perto {me.interactor?.current}, assento {me.seat?.isBusy}, obra {me.buildTool?.isActive}, ladrilhos {farm.all.Count}, olho {me.cameraRig.AimRay()}, pos {me.transform.position}, primeiro {(farm.all.Count > 0 ? farm.all[0].spot : Vector3.zero)}, aviso {FarmHand.prompt}");
            }
        }

        static int Count(string id) => me.inventory.model.Count(Game.items.IndexOf(id));

        static IEnumerator Hold(string id, int amount = 1)
        {
            if (Game.isHost && Count(id) < amount && me.inventory.model.Count(Game.items.IndexOf(id)) == 0 && ++held % 5 == 0) me.inventory.ServerClear();
            if (Game.isHost && Count(id) < amount) DebugCheats.Give(me, id, amount - Count(id));
            yield return new WaitForSeconds(0.2f);
            for (int slot = 0; slot < 10; slot++)
            {
                if (me.inventory.heldItem != null && me.inventory.heldItem.id == id) yield break;
                me.inventory.RequestSelectRpc((byte)slot);
                yield return new WaitForSeconds(0.15f);
            }
        }

        static void Pass(float days) => Game.world.cycleAnchor.Value -= days * Game.world.cycleLength;

        static bool Field(out Vector3 center, int wide, int deep)
        {
            var random = new System.Random(11);
            for (int i = 0; i < 9000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float away = Game.terrain.boundaryRadius * 0.85f * Mathf.Sqrt((float)random.NextDouble());
                center = new Vector3(Mathf.Cos(angle) * away, 0f, Mathf.Sin(angle) * away);
                center.y = Game.terrain.GetHeight(center.x, center.z);
                bool good = true;
                for (int x = 0; x < wide && good; x += Mathf.Max(1, wide / 4))
                {
                    for (int z = 0; z < deep && good; z += Mathf.Max(1, deep / 4)) good = FarmGround.Check(Spot(center, x, z, wide, deep), 0f, out _, out _, out _);
                }
                if (good) return true;
            }
            center = Vector3.zero;
            return false;
        }

        static Vector3 Spot(Vector3 center, int x, int z, int wide, int deep)
        {
            Vector3 spot = center + new Vector3((x - (wide - 1) * 0.5f) * CropBook.tileSize, 0f, (z - (deep - 1) * 0.5f) * CropBook.tileSize);
            spot.y = Game.terrain.GetHeight(spot.x, spot.z);
            return spot;
        }

        static IEnumerator Stand(Vector3 spot, Vector3 look)
        {
            Vector3 way = look - spot;
            me.motor.Teleport(spot + Vector3.up * 0.1f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(0.35f);
            for (int i = 0; i < 25; i++)
            {
                AutoPilot4B.LookAt(me, look);
                yield return null;
            }
            yield return new WaitForSeconds(0.1f);
        }

        static IEnumerator Prove()
        {
            Check(farm != null && farm.IsSpawned, "sistema da roça vivo");
            FarmLibrary library = FarmLibrary.instance;
            Check(library != null && library.plant != null && library.soilDry != null && library.frame != null, "biblioteca da roça carregada");
            int shapes = 0;
            for (int c = 1; library != null && c <= CropBook.all.Count; c++) for (int s = 0; s < CropBook.stages; s++) if (library.Crop(c, s) != null || library.Glow(c, s) != null) shapes++;
            Check(shapes == CropBook.all.Count * CropBook.stages, $"formas de planta {shapes}/{CropBook.all.Count * CropBook.stages}");
            var ids = CropBook.all.Select(plant => plant.id).Concat(CropBook.all.Select(plant => plant.seed)).Concat(CropBook.products).Concat(CropBook.tools).Append(FarmRules.manure).ToList();
            List<string> bad = ids.Where(id => Game.items.Find(id) == null || Game.items.Find(id).mesh == null || Game.items.Find(id).icon == null).ToList();
            Check(bad.Count == 0, $"itens com malha e ícone: {ids.Count - bad.Count}/{ids.Count} {string.Join(",", bad.Take(12))}");
            if (farm == null || bad.Count > 20)
            {
                yield return End("rocaProva");
                yield break;
            }
            int map = FarmSystem.mapIndex;
            bool found = Field(out Vector3 center, 8, 5);
            Check(found, "achei chão para a roça em " + center);
            if (!found)
            {
                yield return End("rocaProva");
                yield break;
            }
            yield return Hands(center);
            yield return Growth(center, map);
            yield return Pests(center);
            yield return Machine(center);
            yield return Beds(center);
            yield return Ground();
            yield return End("rocaProva");
        }

        static IEnumerator Hands(Vector3 center)
        {
            yield return Hold(CropBook.hoe);
            Check(FarmRules.IsHoe(me.inventory.heldItem), "enxada na mão");
            Vector3 first = Spot(center, 0, 0, 8, 5);
            yield return Stand(first + new Vector3(0f, 0f, -1.6f), first);
            string asked = FarmHand.prompt;
            yield return Press(() => farm.all.Count > 0);
            Check(farm.all.Count == 1, $"um golpe abre um ladrilho ({farm.all.Count}), aviso: {asked}");
            yield return new WaitForSeconds(0.5f);
            if (farm.all.Count == 0)
            {
                Snap("sem_ladrilho");
                bool can = farm.Seek(first, 0f, out Vector3 place, out _, out _, out string why);
                Say($"alvo {first}, jogador {me.transform.position}, olho {me.cameraRig.AimRay()}, pode {can} {place} {why}, mao {me.inventory.heldItem?.id}, foco {GameInput.gameplayEnabled}, perto {me.interactor?.current}, aviso {FarmHand.prompt}");
                farm.TillRpc(first, 0f);
                yield return new WaitForSeconds(0.5f);
                Say("depois do pedido direto " + farm.all.Count);
                if (farm.all.Count == 0) yield break;
            }
            int before = farm.all.Count;
            yield return Stand(first + new Vector3(0f, 0f, -1.2f), first + new Vector3(1.3f, 0f, 0.1f));
            yield return Press(() => farm.all.Count > before);
            yield return null;
            if (farm.all.Count >= 2)
            {
                Vector3 local = farm.all[0].Local(farm.all[1].spot);
                Check(Mathf.Abs(Mathf.Repeat(local.x + 0.75f, CropBook.tileSize) - 0.75f) < 0.02f && Mathf.Abs(Mathf.Repeat(local.z + 0.75f, CropBook.tileSize) - 0.75f) < 0.02f, "segundo ladrilho encaixou ao lado " + local);
            }
            else Check(false, "segundo ladrilho não abriu: " + FarmHand.prompt);
            yield return Hold("semente_trigo", 6);
            int seeds = Count("semente_trigo");
            yield return Stand(first + new Vector3(0f, 0f, -1.4f), farm.all[0].spot);
            yield return Press(() => farm.all[0].crop != 0);
            yield return new WaitForSeconds(0.3f);
            Check(farm.all[0].plant != null && farm.all[0].plant.id == CropBook.wheat && Count("semente_trigo") == seeds - 1, "plantar trigo gasta uma semente");
            yield return Hold(CropBook.wateringCan);
            yield return Stand(first + new Vector3(0f, 0f, -1.4f), farm.all[0].spot);
            yield return Press(() => farm.all[0].Has(FarmMark.Wet));
            yield return new WaitForSeconds(0.3f);
            Check(farm.all[0].Has(FarmMark.Wet) && me.inventory.heldStack.data >= 1, "regar molha e gasta água, regador " + FarmRules.CanLeft(me.inventory.heldStack));
            yield return Hold(FarmRules.manure, 2);
            yield return Stand(first + new Vector3(0f, 0f, -1.4f), farm.all[0].spot);
            yield return Press(() => farm.all[0].Has(FarmMark.Rich));
            Check(farm.all[0].Has(FarmMark.Rich), "adubar marca a terra");
            for (int i = 0; i < 12 && farm.all.Count > 0 && !farm.all[0].ripe; i++)
            {
                Pass(0.12f);
                yield return new WaitForSeconds(1.2f);
            }
            if (farm.all.Count == 0) yield break;
            Check(farm.all[0].ripe, "trigo maduro pelo relógio do mundo, " + farm.all[0].grown + "%");
            int crop = Count(CropBook.wheat);
            yield return Stand(first + new Vector3(0f, 0f, -1.4f), farm.all[0].spot);
            Snap("trigo_maduro");
            yield return new WaitForSeconds(0.4f);
            string told = FarmHand.prompt;
            GameInput.SimulateHold(GameButton.Interact, true);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(1.2f);
            GameInput.SimulateHold(GameButton.Interact, false);
            Check(Count(CropBook.wheat) > crop, $"colher rendeu {Count(CropBook.wheat) - crop} trigo, aviso: {told}");
            Check(farm.all[0].plant != null && farm.all[0].grown < 20, "segurar a tecla replanta");
        }

        static IEnumerator Growth(Vector3 center, int map)
        {
            List<CropPlant> here = CropBook.all.Where(plant => CropBook.GrowsIn(plant, map, false)).ToList();
            int put = 0;
            for (int i = 0; i < here.Count; i++)
            {
                int x = i % 8;
                int z = 1 + i / 8;
                Vector3 spot = Spot(center, x, z, 8, 5);
                if (farm.ServerPut(spot, 0f, here[i].id, 0f, 1f)) put++;
            }
            yield return new WaitForSeconds(1.5f);
            Say($"plantas postas {put}/{here.Count}");
            me.motor.Teleport(Spot(center, 4, 0, 8, 5) + new Vector3(6f, 0.1f, -9f), 0f);
            for (int step = 0; step < 4; step++)
            {
                yield return new WaitForSeconds(0.8f);
                yield return new WaitForSeconds(0.8f);
                for (int k = 0; k < (step == 2 ? 12 : 1); k++)
                {
                    Pass(0.3f);
                    for (int i = 0; i < farm.all.Count; i += 3) farm.WaterAll();
                    yield return new WaitForSeconds(1.1f);
                }
            }
            int ripe = farm.all.Count(tile => tile.ripe);
            int planted = farm.all.Count(tile => tile.crop != 0);
            Check(ripe >= planted - 1, $"maduras {ripe}/{planted}");
            int regrown = 0;
            int regrowers = 0;
            int got = 0;
            foreach (FarmTileState tile in farm.all.Where(tile => tile.ripe).ToList())
            {
                me.motor.Teleport(tile.spot + Vector3.up * 0.3f, 0f);
                me.inventory.ServerClear();
                yield return new WaitForSeconds(0.12f);
                int had = Count(tile.plant.id);
                farm.HarvestRpc(tile.id, false);
                yield return new WaitForSeconds(0.12f);
                if (Count(tile.plant.id) > had || me.inventory.model == null) got++;
                FarmTileState now = farm.all.FirstOrDefault(other => other.id == tile.id);
                if (!tile.plant.regrows) continue;
                regrowers++;
                if (now.crop == tile.crop && !now.ripe) regrown++;
            }
            Check(got >= ripe - 3, $"colheitas que entraram na mochila {got}/{ripe}");
            Check(regrown == regrowers, $"plantas que continuam {regrown}/{regrowers}");
        }

        static IEnumerator Pests(Vector3 center)
        {
            if (FarmSystem.mapIndex == CropBook.caveMap) yield break;
            foreach (FarmTileState tile in farm.all.Where(tile => tile.crop == 0).Take(8).ToList()) farm.ServerFill(tile.id, CropBook.carrot, 0.7f);
            farm.pestPace = 80f;
            me.motor.Teleport(center + new Vector3(0f, 0.3f, -24f), 0f);
            yield return Until(() => farm.pestCount > 0, 45f);
            Check(farm.pestCount > 0, "praga apareceu na roça sem guarda");
            yield return new WaitForSeconds(5f);
            Drone("praga", center + new Vector3(3f, 2.6f, -5f), center, 50f, 800f);
            yield return Until(() => farm.all.Any(tile => tile.bites > 0), 50f);
            Check(farm.all.Any(tile => tile.bites > 0) && farm.all.All(tile => tile.bites <= FarmRules.mostBites), "beliscou e não sumiu nada");
            farm.pestPace = 0.05f;
        }

        static IEnumerator Machine(Vector3 center)
        {
            foreach (FarmTileState tile in farm.all.ToList()) farm.ServerFill(tile.id, CropBook.wheat, 1f);
            yield return new WaitForSeconds(0.5f);
            int ripe = farm.all.Count(tile => tile.ripe);
            int cut = FarmSystem.Reap(center, Quaternion.identity, new Vector3(3f, 1.5f, 2f), null);
            yield return new WaitForSeconds(0.5f);
            Check(cut > 0 && farm.all.Count(tile => tile.ripe) == ripe - cut, $"lâmina da colheitadeira ceifou {cut} de {ripe}");
            CropField near = CropField.all.OrderBy(field => (field.GetComponent<MeshRenderer>().bounds.center - center).sqrMagnitude).FirstOrDefault();
            if (near == null)
            {
                Say("este mapa não tem lavoura pronta");
                yield break;
            }
            Vector3 stalk = near.PlantAt(near.plantCount / 2, out CropKind kind);
            yield return Stand(stalk + new Vector3(0f, 0f, -1.3f), stalk + Vector3.up * 0.4f);
            int before = Count(CropField.ItemOf(kind));
            Say("aviso na lavoura: " + FarmHand.prompt);
            farm.PickFieldRpc(stalk);
            yield return new WaitForSeconds(0.5f);
            Check(near.cutPlants > 0 && Count(CropField.ItemOf(kind)) > before, $"colher na fazenda do mapa deu {Count(CropField.ItemOf(kind)) - before} {CropField.ItemOf(kind)}");
        }

        static IEnumerator Last()
        {
            bool cold = FarmSystem.mapIndex == CropBook.tundraMap;
            if (!Field(out Vector3 center, 4, 14))
            {
                Check(false, "sem campo");
                yield return End("rocaFinal");
                yield break;
            }
            for (int i = 0; i < 56; i++) farm.ServerPut(Spot(center, i % 4, i / 4, 4, 14), 0f, i < 8 ? string.Empty : CropBook.wheat, 1f, i % 8 < 4 ? 0f : 1f);
            yield return new WaitForSeconds(2f);
            Vector3 near = Spot(center, 0, 0, 4, 14);
            yield return Stand(near + new Vector3(-1.1f, 0f, -1.6f), near + new Vector3(0.3f, 0f, -0.3f));
            yield return new WaitForSeconds(0.8f);
            Snap("borda_perto");
            Drone("borda_lado", near + new Vector3(-3f, 1.5f, -2.6f), near + new Vector3(0.6f, 0f, 0.8f), 50f, 800f);
            if (cold) yield return Glasshouse(center);
            yield return Guarded(center);
            if (!cold) yield return Drive(center);
            yield return Trade();
            LootTable[] tables = Game.data.lootTables.Where(table => table != null && table.entries.Any(entry => entry.item != null && FarmRules.SeedOf(entry.item) != null)).ToArray();
            int seeds = 0;
            var rolled = new List<ItemStack>();
            for (int i = 0; i < 100 && tables.Length > 0; i++)
            {
                rolled.Clear();
                tables[i % tables.Length].Roll(rolled, 0f);
                if (rolled.Any(stack => FarmRules.SeedOf(stack.definition) != null)) seeds++;
            }
            Check(seeds > 10, $"semente em {seeds} de 100 caixas de fazenda, tabelas {tables.Length}");
            yield return End("rocaFinal");
        }

        static IEnumerator Guarded(Vector3 center)
        {
            foreach (FarmTileState tile in farm.all.ToList()) farm.ServerFill(tile.id, CropBook.carrot, 0.7f);
            me.motor.Teleport(center + new Vector3(0f, 0.5f, -30f), 0f);
            var built = new List<StructurePiece>();
            BuildPiece scare = Game.building.catalog.Find("espantalho");
            BuildPiece fence = Game.building.catalog.Find("cerca_madeira");
            Check(scare != null && fence != null, "peças espantalho e cerca existem");
            if (scare == null || fence == null) yield break;
            built.Add(Game.building.ServerSpawnFor(scare, Low(center + Vector3.right * 4.4f), Quaternion.identity, me));
            for (int i = 0; i < 9; i++) for (int side = -1; side <= 1; side += 2) built.Add(Game.building.ServerSpawnFor(fence, Low(center + new Vector3(side * 5.5f, 0f, -11.25f + (i + 0.5f) * 2.5f)), Quaternion.Euler(0f, 90f, 0f), me));
            for (int i = 0; i < 4; i++) for (int side = -1; side <= 1; side += 2) built.Add(Game.building.ServerSpawnFor(fence, Low(center + new Vector3(-5f + (i + 0.5f) * 2.5f, 0f, side * 11.6f)), Quaternion.identity, me));
            yield return new WaitForSeconds(1f);
            Check(farm.all.All(tile => tile.Has(FarmMark.Bed) || CropScarecrow.Guards(tile.spot)), "espantalho cobre a roça");
            Check(farm.all.All(tile => tile.Has(FarmMark.Bed) || FarmGround.Fenced(tile.spot)), $"cerca fecha a roça ({farm.all.Count(tile => FarmGround.Fenced(tile.spot))}/{farm.all.Count})");
            farm.pestPace = 200f;
            int came = 0;
            for (float since = Time.time; Time.time - since < 20f;)
            {
                came = Mathf.Max(came, farm.pestCount);
                yield return null;
            }
            Check(came == 0, "com espantalho e cerca nenhuma praga em 20 s de ataque seguido");
            foreach (StructurePiece piece in built) if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            yield return Until(() => farm.pestCount > 0, 20f);
            Check(farm.pestCount > 0, "sem eles a praga volta");
            farm.pestPace = 0.05f;
        }

        static Vector3 Low(Vector3 spot)
        {
            spot.y = Game.terrain.GetHeight(spot.x, spot.z);
            return spot;
        }

        static IEnumerator Glasshouse(Vector3 center)
        {
            Vector3 spot = Low(center + new Vector3(-9f, 0f, 0f));
            BuildPiece bed = Game.building.catalog.Find("canteiro");
            BuildPiece roof = Game.building.catalog.Find("estufa_telhado");
            Check(bed != null && roof != null, "peças canteiro e telhado de estufa existem");
            if (bed == null || roof == null) yield break;
            Game.building.ServerSpawnFor(bed, spot, Quaternion.identity, me);
            yield return Until(() => farm.all.Count(tile => tile.Has(FarmMark.Bed)) >= 2, 8f);
            FarmTileState soil = farm.all.FirstOrDefault(tile => tile.Has(FarmMark.Bed));
            yield return Hold("semente_abacaxi", 4);
            me.motor.Teleport(spot + new Vector3(0f, 0.2f, -2f), 0f);
            yield return new WaitForSeconds(0.5f);
            farm.PlantRpc(soil.id);
            yield return new WaitForSeconds(0.6f);
            Check(farm.all.First(tile => tile.id == soil.id).crop == 0, "abacaxi recusado na neve sem estufa");
            Game.building.ServerSpawnFor(roof, spot + new Vector3(0f, 3f, -1.5f), Quaternion.identity, me);
            Game.building.ServerSpawnFor(roof, spot + new Vector3(0f, 3f, 1.5f), Quaternion.Euler(0f, 180f, 0f), me);
            yield return Until(() => farm.all.Any(tile => tile.id == soil.id && tile.Has(FarmMark.Roofed)), 40f);
            Check(farm.all.Any(tile => tile.id == soil.id && tile.Has(FarmMark.Roofed)), "telhado de vidro vira estufa");
            farm.PlantRpc(soil.id);
            yield return new WaitForSeconds(0.6f);
            Check(farm.all.First(tile => tile.id == soil.id).plant?.id == CropBook.pineapple, "abacaxi pega na estufa da Tundra");
            Drone("estufa", spot + new Vector3(-4.5f, 2.6f, -6.5f), spot + Vector3.up * 1.2f, 55f, 800f);
        }

        static IEnumerator Drive(Vector3 center)
        {
            foreach (FarmTileState tile in farm.all.ToList()) farm.ServerFill(tile.id, CropBook.wheat, 1f);
            me.inventory.ServerClear();
            Vector3 spot = Low(center + new Vector3(0f, 0f, -18f)) + Vector3.up * 0.6f;
            var machine = VehicleSystem.instance.Spawn("colheitadeira", spot, Quaternion.identity, Swatch.ClothRed) as VehicleHarvester;
            Check(machine != null, "colheitadeira no campo");
            if (machine == null) yield break;
            machine.ServerSetup(machine.maxHealth, machine.tankLiters);
            me.motor.Teleport(machine.transform.TransformPoint(new Vector3(-machine.shape.extents.x - 0.9f, 0.4f, 0.6f)), 90f);
            yield return new WaitForSeconds(1f);
            me.seat.RequestEnterRpc(machine.NetworkObjectId);
            yield return Until(() => me.seat.isDriver, 4f);
            Check(me.seat.isDriver, "entrei na colheitadeira");
            yield return new WaitForSeconds(2f);
            int ripe = farm.all.Count(tile => tile.ripe);
            walk = Vector2.up;
            yield return new WaitForSeconds(5f);
            Snap("colheitadeira");
            yield return Until(() => farm.all.Count(tile => tile.ripe) < 6, 9f);
            walk = Vector2.zero;
            yield return new WaitForSeconds(4f);
            int left = farm.all.Count(tile => tile.ripe);
            Check(left < ripe, $"dirigindo, ceifou {ripe - left} de {ripe} quadrados");
            Check(Count(CropBook.wheat) > 0, $"motorista recebeu {Count(CropBook.wheat)} trigo, {Count(CropBook.hay)} feno, {Count("semente_trigo")} sementes");
            me.seat.ServerLeave(machine.CurrentPose());
            yield return new WaitForSeconds(1f);
        }

        static IEnumerator Trade()
        {
            Trader trader = Object.FindObjectsByType<Trader>(FindObjectsInactive.Exclude).FirstOrDefault(shop => shop.IsSpawned && shop.catalog != null);
            Check(trader != null, "achei o vendedor");
            if (trader == null) yield break;
            me.inventory.ServerClear();
            me.motor.Teleport(trader.transform.position + trader.transform.forward * 1.6f + Vector3.up * 0.2f, trader.transform.eulerAngles.y + 180f);
            yield return new WaitForSeconds(1.5f);
            DebugCheats.Give(me, "coin", 200);
            int entry = System.Array.FindIndex(trader.catalog.entries, sold => sold.item != null && sold.item.id == "semente_trigo");
            int coins = Count("coin");
            if (entry >= 0) trader.RequestBuyRpc(entry, 1);
            yield return new WaitForSeconds(0.6f);
            Check(Count("semente_trigo") > 0 && Count("coin") < coins, $"comprei {Count("semente_trigo")} sementes por {coins - Count("coin")} moedas");
            DebugCheats.Give(me, CropBook.pumpkin, 5);
            yield return new WaitForSeconds(0.4f);
            coins = Count("coin");
            if (me.inventory.model.TryFind(Game.items.IndexOf(CropBook.pumpkin), out ItemLocation at, out _)) trader.RequestSellRpc(at);
            yield return new WaitForSeconds(0.6f);
            Check(Count(CropBook.pumpkin) == 0 && Count("coin") > coins, $"vendi 5 abóboras por {Count("coin") - coins} moedas");
        }

        static IEnumerator Beds(Vector3 center)
        {
            BuildPiece piece = Game.building.catalog.Find("canteiro");
            Check(piece != null, "peça canteiro existe");
            if (piece == null) yield break;
            int before = farm.all.Count(tile => tile.Has(FarmMark.Bed));
            Vector3 spot = center + new Vector3(0f, 0f, -9f);
            spot.y = Game.terrain.GetHeight(spot.x, spot.z);
            StructurePiece made = Game.building.ServerSpawnFor(piece, spot, Quaternion.identity, me);
            yield return Until(() => farm.all.Count(tile => tile.Has(FarmMark.Bed)) > before, 8f);
            List<FarmTileState> beds = farm.all.Where(tile => tile.Has(FarmMark.Bed)).ToList();
            Check(beds.Count == 2, "canteiro abriu " + beds.Count + " ladrilhos");
            if (beds.Count == 0) yield break;
            foreach (FarmTileState bed in beds) farm.ServerFill(bed.id, CropBook.tomato, 1f);
            yield return Stand(spot + new Vector3(0f, 0f, -2f), beds[0].spot + Vector3.up * 0.3f);
            Snap("canteiro");
            Check(FarmHand.prompt != null && FarmHand.prompt.Contains("Colher"), "aviso no canteiro: " + FarmHand.prompt);
            made.NetworkObject.Despawn(true);
            yield return Until(() => !farm.all.Any(tile => tile.Has(FarmMark.Bed)), 8f);
            Check(!farm.all.Any(tile => tile.Has(FarmMark.Bed)), "desmontar o canteiro leva a terra junto");
        }

        static IEnumerator Ground()
        {
            var reasons = new Dictionary<string, int>();
            var random = new System.Random(3);
            int good = 0;
            for (int i = 0; i < 3000; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float away = Game.terrain.boundaryRadius * 0.9f * Mathf.Sqrt((float)random.NextDouble());
                var spot = new Vector3(Mathf.Cos(angle) * away, 0f, Mathf.Sin(angle) * away);
                spot.y = Game.terrain.GetHeight(spot.x, spot.z);
                if (!Game.terrain.IsLand(spot.x, spot.z)) continue;
                if (FarmGround.Check(spot, 0f, out _, out _, out string why)) good++;
                else reasons[why ?? "sem motivo"] = reasons.TryGetValue(why ?? "sem motivo", out int n) ? n + 1 : 1;
                if (i % 300 == 0) yield return null;
            }
            Say($"chão que dá roça: {good}; recusas: " + string.Join(" | ", reasons.Select(pair => pair.Key + "=" + pair.Value)));
            Check(good > 60, "há terra para plantar neste mapa");
        }

        static IEnumerator Show()
        {
            int wide = 10;
            int deep = 8;
            if (!Field(out Vector3 center, wide, deep))
            {
                Check(false, "sem campo para a foto");
                yield return End("rocaFotos");
                yield break;
            }
            List<CropPlant> here = CropBook.all.Where(plant => CropBook.GrowsIn(plant, FarmSystem.mapIndex, false)).ToList();
            for (int x = 0; x < wide; x++)
            {
                for (int z = 0; z < deep; z++)
                {
                    CropPlant plant = here[(x + z / 4 * wide) % here.Count];
                    if (!plant.tree || z % 4 == 1) farm.ServerPut(Spot(center, x, z, wide, deep), 0f, plant.id, z % 4 == 3 || plant.tree ? 1f : z % 4 == 2 ? 0.8f : z % 4 == 1 ? 0.4f : 0.1f, x % 3 == 0 ? 0f : 1f);
                }
            }
            me.motor.Teleport(center + new Vector3(0f, 0.3f, -7.4f), 0f);
            yield return new WaitForSeconds(2.5f);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-rocaTinta") >= 0)
            {
                Material kept = FarmLibrary.instance.plant;
                foreach (string name in new[] { "PaletteLit", "FloraWood" })
                {
                    Material paint = name == "PaletteLit" ? kept : Resources.FindObjectsOfTypeAll<Material>().FirstOrDefault(material => material.name == name);
                    Say($"tinta {name}: {(paint != null ? paint.shader.name + " " + paint.enableInstancing : "ausente")}");
                    if (paint == null) continue;
                    FarmView.single = false;
                    FarmLibrary.instance.plant = paint;
                    farm.ForgetLook();
                    yield return new WaitForSeconds(1.5f);
                    Drone("tinta_" + name, center + new Vector3(-5f, 2.2f, -8f), center + Vector3.up * 0.5f, 55f, 800f);
                    yield return new WaitForSeconds(0.8f);
                }
                FarmLibrary.instance.plant = kept;
            }
            Drone("campo_perto", center + new Vector3(-5f, 2.2f, -8f), center + Vector3.up * 0.5f, 55f, 800f);
            yield return new WaitForSeconds(0.8f);
            Drone("campo_cima", center + new Vector3(2f, 9f, -10f), center, 60f, 800f);
            yield return new WaitForSeconds(0.8f);
            Drone("campo_longe", center + new Vector3(18f, 6f, -45f), center, 45f, 800f);
            yield return new WaitForSeconds(0.8f);
            Say("desenhadas " + farm.drawn);
            foreach (string id in new[] { CropBook.hoe, CropBook.wateringCan, "semente_tomate", "semente_maca", CropBook.pumpkin, CropBook.wheat, CropBook.bucket, CropBook.shears, CropBook.lasso, CropBook.saddle, CropBook.hay, FarmRules.manure, CropBook.egg, CropBook.milk })
            {
                yield return Hold(id, 3);
                yield return Stand(center + new Vector3(0f, 0f, -7f), center + new Vector3(0f, 0.1f, -4.4f));
                yield return new WaitForSeconds(0.5f);
                Snap("mao_" + id);
                yield return new WaitForSeconds(0.3f);
                if (id != CropBook.hoe && id != CropBook.wateringCan && id != CropBook.saddle) continue;
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.8f);
                if (id != CropBook.saddle) me.model.PlayFarm(id == CropBook.hoe ? FarmFx.Till : FarmFx.Water);
                yield return new WaitForSeconds(0.22f);
                Snap("corpo_" + id);
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.5f);
            }
            yield return End("rocaFotos");
        }

        static IEnumerator Back()
        {
            yield return new WaitForSeconds(2f);
            if (farm.all.Count == 0)
            {
                Field(out Vector3 center, 5, 3);
                for (int i = 0; i < 15; i++) farm.ServerPut(Spot(center, i % 5, i / 5, 5, 3), 0f, i < 12 ? CropBook.all[i].id : string.Empty, i * 0.07f, 0.6f);
                yield return new WaitForSeconds(2f);
                Say("salvei " + Sum());
                Check(farm.all.Count >= 12, "roça montada para salvar");
                Game.save.SaveWorld();
                yield return new WaitForSeconds(3f);
                yield return End("rocaVolta ida");
                yield break;
            }
            Say("voltou " + Sum());
            Check(farm.all.Count >= 12 && farm.all.Count(tile => tile.crop != 0) >= 10, "roça voltou do arquivo");
            Check(farm.all.Any(tile => tile.Has(FarmMark.Wet)), "água voltou do arquivo");
            float before = farm.all.Sum(tile => tile.growth);
            Pass(0.3f);
            yield return new WaitForSeconds(2.5f);
            Check(farm.all.Sum(tile => tile.growth) > before, "continua crescendo depois de carregar");
            yield return End("rocaVolta volta");
        }

        static string Sum() => $"ladrilhos {farm.all.Count}, plantados {farm.all.Count(tile => tile.crop != 0)}, soma {farm.all.Sum(tile => tile.growth):0.00}";

        static IEnumerator Host()
        {
            yield return Until(() => Game.players.Count > 1, 60f);
            Check(Game.players.Count > 1, "convidado chegou");
            yield return new WaitForSeconds(7f);
            Field(out Vector3 center, 5, 3);
            for (int i = 0; i < 6; i++) farm.ServerPut(Spot(center, i % 5, i / 5, 5, 3), 0f, CropBook.wheat, i < 2 ? 1f : 0.3f, 1f);
            PlayerAgent guest = Game.players.FirstOrDefault(player => player != me);
            DebugCheats.Give(guest, CropBook.hoe, 1);
            DebugCheats.Give(guest, "semente_milho", 8);
            DebugCheats.Give(guest, CropBook.wateringCan, 1);
            guest.ServerTeleport(Spot(center, 2, 0, 5, 3) + Vector3.up * 0.3f, 0f);
            me.motor.Teleport(Spot(center, 0, 0, 5, 3) + new Vector3(-4f, 0.3f, 0f), 0f);
            yield return Until(() => farm.all.Any(tile => tile.plant != null && tile.plant.id == CropBook.corn), 50f);
            Check(farm.all.Any(tile => tile.plant != null && tile.plant.id == CropBook.corn), "anfitrião vê o milho do convidado");
            yield return Until(() => farm.all.Count(tile => tile.ripe) < 2, 30f);
            Check(farm.all.Count(tile => tile.ripe) < 2, "anfitrião vê a colheita do convidado");
            yield return new WaitForSeconds(8f);
            yield return End("rocaRede anfitrião");
        }

        static IEnumerator Guest()
        {
            yield return Until(() => farm != null && farm.all.Count >= 5, 60f);
            Check(farm != null && farm.all.Count >= 5, "convidado recebe a roça");
            yield return Until(() => Count(CropBook.hoe) > 0 && farm.all.Count > 0 && (farm.all[0].spot - me.transform.position).sqrMagnitude < 36f, 20f);
            FarmTileState ripe = farm.all.FirstOrDefault(tile => tile.ripe);
            Check(ripe.crop != 0, "convidado vê trigo maduro");
            yield return Hold(CropBook.hoe);
            int before = farm.all.Count;
            FarmTileState edge = farm.all[2];
            farm.TillRpc(edge.spot + Quaternion.Euler(0f, edge.yaw, 0f) * new Vector3(0f, 0f, -1.5f), 0f);
            yield return Until(() => farm.all.Count > before, 5f);
            Check(farm.all.Count > before, "convidado ara");
            yield return Hold("semente_milho");
            FarmTileState empty = farm.all.FirstOrDefault(tile => tile.crop == 0);
            farm.PlantRpc(empty.id);
            yield return Until(() => farm.all.Any(tile => tile.id == empty.id && tile.crop != 0), 5f);
            Check(farm.all.Any(tile => tile.id == empty.id && tile.crop != 0), "convidado planta");
            yield return Hold(CropBook.wateringCan);
            farm.WaterRpc(empty.spot);
            yield return Until(() => farm.all.Any(tile => tile.id == empty.id && tile.Has(FarmMark.Wet)), 5f);
            Check(farm.all.Any(tile => tile.id == empty.id && tile.Has(FarmMark.Wet)), "convidado rega");
            int had = Count(CropBook.wheat);
            farm.HarvestRpc(ripe.id, false);
            yield return Until(() => Count(CropBook.wheat) > had, 5f);
            Check(Count(CropBook.wheat) > had, "convidado colhe " + (Count(CropBook.wheat) - had));
            yield return End("rocaRede convidado");
        }
    }
}
