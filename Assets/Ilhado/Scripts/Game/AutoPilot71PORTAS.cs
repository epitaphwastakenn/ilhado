using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71PORTAS
    {
        static int passed;
        static int failed;
        static Vector3 yard;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            AutoPilot.RegisterMode("segredoFotos", (pilot, player, t) => Begin(pilot, t, () => Photos(pilot, player)));
            AutoPilot.RegisterMode("segredoPapeis", (pilot, player, t) => Begin(pilot, t, () => Papers(pilot, player)));
            AutoPilot.RegisterMode("segredoProva", (pilot, player, t) => Begin(pilot, t, () => Prove(pilot, player)));
            AutoPilot.RegisterMode("segredoVolta", (pilot, player, t) => Begin(pilot, t, () => Reloaded(pilot)));
            AutoPilot.RegisterMode("segredoRede", (pilot, player, t) => Begin(pilot, t, () => Share(pilot, player)));
            AutoPilot.RegisterMode("segredoZona", (pilot, player, t) => Begin(pilot, t, () => Zone(pilot, player)));
            AutoPilot.RegisterMode("segredoSons", (pilot, player, t) => Begin(pilot, t, () => Tones(pilot, player)));
            AutoPilot.ShareMode("segredoRede");
            RegisterReview();
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1f && pilot.Once("segredoStart")) pilot.StartCoroutine(routine());
        }

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
            Debug.Log("[Segredos] " + (ok ? "OK    " : "FALHA ") + text);
        }

        static void Close(AutoPilot pilot)
        {
            pilot.Note($"segredos: {passed} certas, {failed} falhas");
            pilot.Leave();
        }

        static void Arrange()
        {
            TerrainGenerator terrain = Game.terrain;
            float best = float.MaxValue;
            for (float x = -terrain.islandRadius * 0.7f; x < terrain.islandRadius * 0.7f; x += 17f)
            {
                for (float z = -terrain.islandRadius * 0.7f; z < terrain.islandRadius * 0.7f; z += 17f)
                {
                    if (!terrain.IsLand(x, z) || Game.pois.IsInsidePoi(new Vector3(x, 0f, z), 24f)) continue;
                    float low = float.MaxValue;
                    float high = float.MinValue;
                    for (int i = 0; i < 9; i++)
                    {
                        float height = terrain.GetHeight(x + (i % 3 - 1) * 9f, z + (i / 3 - 1) * 7f);
                        low = Mathf.Min(low, height);
                        high = Mathf.Max(high, height);
                    }
                    if (low < terrain.seaLevel + 1f || high - low >= best) continue;
                    best = high - low;
                    yard = new Vector3(x, high + 0.35f, z);
                }
            }
            var kit = new MeshKit();
            kit.Box(new Vector3(0f, -0.5f, 0f), new Vector3(26f, 1f, 20f), Swatch.ConcreteDark);
            float edge = -10f;
            for (int i = 0; i < 4; i++)
            {
                float next = i < 3 ? -5f + i * 5f - 1f : 10f;
                kit.Box(new Vector3((edge + next) * 0.5f, 1.75f, 0f), new Vector3(next - edge, 3.5f, 0.3f), Swatch.Concrete);
                if (i < 3) kit.Box(new Vector3(next + 1f, 3.05f, 0f), new Vector3(2f, 0.9f, 0.3f), Swatch.Concrete);
                edge = next + 2f;
            }
            kit.Box(new Vector3(8.5f, 0.45f, 5f), new Vector3(3.4f, 0.9f, 1.4f), Swatch.WoodLight);
            var stand = new GameObject("Bancada") { layer = Layers.world };
            stand.transform.position = yard;
            Mesh mesh = kit.ToMesh("Bancada");
            stand.AddComponent<MeshFilter>().sharedMesh = mesh;
            stand.AddComponent<MeshRenderer>().sharedMaterial = SecretLibrary.instance.doors[0].GetComponentInChildren<MeshRenderer>().sharedMaterial;
            stand.AddComponent<MeshCollider>().sharedMesh = mesh;
            SecretSpots.extraDoors.Clear();
            SecretSpots.extraCards.Clear();
            SecretSpots.extraPapers.Clear();
            for (int i = 0; i < 3; i++)
            {
                SecretSpots.extraDoors.Add(new SecretPlace { tone = SecretVault.tones[i], position = yard + new Vector3(-5f + i * 5f, 0f, 0f), hasRoom = true, roomCenter = yard + new Vector3(-5f + i * 5f, 0f, -4f), roomSize = new Vector3(4.9f, 4f, 7.6f) });
                SecretSpots.extraCards.Add(new SecretPlace { tone = i == 0 ? SecretSpots.anyTone : SecretVault.tones[i], position = yard + new Vector3(7.4f + i * 0.4f, 0.9f, 5.35f), yaw = 180f });
            }
            for (int i = 0; i < SecretPapers.all.Length - 1; i++) SecretSpots.extraPapers.Add(new SecretPlace { tone = SecretPapers.all[i].id, position = yard + new Vector3(-9f + i % 7 * 0.75f, 0.002f, 5f + i / 7 * 0.7f), yaw = 180f });
            SecretSpots.extraPapers.Add(new SecretPlace { tone = "ilha_solto", position = yard + new Vector3(-7.6f, 1.6f, 0.16f), stand = 1f });
            Physics.SyncTransforms();
            SecretVault.instance.OnWorldReady();
        }

        static IEnumerator Ready()
        {
            while (SecretVault.instance == null || !SecretVault.instance.isRunning) yield return null;
            Arrange();
            yield return new WaitForSeconds(0.5f);
        }

        static IEnumerator Gaze(AutoPilot pilot, PlayerAgent player, string name, Vector3 eye, Vector3 target, float settle) => AutoPilot7ZONAS.Gaze(pilot, player, name, yard + eye, yard + target, settle);

        static SecretDoor DoorOf(string tone) => SecretVault.instance.doorList.Last(door => door.place.tone == tone);

        static LootCrate SpawnCrate(string tone, Vector3 position, float yaw)
        {
            GameObject instance = Object.Instantiate(Game.pois.cratePrefabs[(int)CrateStyle.Sealed], position, Quaternion.Euler(0f, yaw, 0f));
            var crate = instance.GetComponent<LootCrate>();
            crate.lootTableId = Game.world.map.id + "_crate_secreto_" + tone;
            instance.GetComponent<NetworkObject>().Spawn(true);
            return crate;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return Ready();
            Game.ui.hud.gameObject.SetActive(false);
            AutoPilot7ZONAS.SetClock(false, 0.4f);
            for (int i = 0; i < 3; i++) GroundLoot.instance.ServerPlant(SecretSpots.extraCards[i].position, 180f, Game.items.Create(SecretVault.CardId(SecretVault.tones[i])));
            LootCrate crate = SpawnCrate("vermelho", yard + new Vector3(8.2f, 0f, 8f), 180f);
            LootCrate other = SpawnCrate("azul", yard + new Vector3(6.4f, 0f, 8f), 180f);
            yield return Gaze(pilot, player, "a1_portas", new Vector3(0f, 1.9f, 8.6f), new Vector3(0f, 1.5f, 0f), 1.5f);
            yield return Gaze(pilot, player, "a2_azul", new Vector3(-4.3f, 1.7f, 3.4f), new Vector3(-5f, 1.45f, 0f), 0.6f);
            yield return Gaze(pilot, player, "a3_leitor", new Vector3(1.5f, 1.65f, 1.35f), new Vector3(1.22f, 1.35f, 0.3f), 0.6f);
            DoorOf("vermelho").Deny();
            yield return Gaze(pilot, player, "a4_negada", new Vector3(5.6f, 1.7f, 2.9f), new Vector3(5.2f, 1.5f, 0f), 0.35f);
            yield return Gaze(pilot, player, "b1_cartoes", new Vector3(7.8f, 1.42f, 6f), new Vector3(7.8f, 0.9f, 5.3f), 1f);
            yield return Gaze(pilot, player, "b2_papeis", new Vector3(-6.8f, 1.7f, 7.1f), new Vector3(-6.8f, 0f, 5.3f), 0.6f);
            yield return Gaze(pilot, player, "b3_papel_perto", new Vector3(-7.9f, 0.75f, 6.5f), new Vector3(-7.9f, 0f, 5.35f), 0.6f);
            yield return Gaze(pilot, player, "b4_mural", new Vector3(-7.1f, 1.65f, 1.5f), new Vector3(-7.6f, 1.6f, 0.1f), 0.6f);
            yield return Gaze(pilot, player, "b5_cofres", new Vector3(6.2f, 1.6f, 9.8f), new Vector3(7.3f, 0.3f, 8f), 0.6f);
            crate.ServerOpen(player);
            yield return Gaze(pilot, player, "b6_cofre_aberto", new Vector3(7.7f, 1.6f, 9.6f), new Vector3(8.2f, 0.4f, 8f), 1.6f);
            SecretVault.instance.states[DoorOf("amarelo").index] = 1;
            for (int i = 0; i < 5; i++) yield return Gaze(pilot, player, "c" + i + "_abrindo", new Vector3(0.7f, 1.7f, 3.6f), new Vector3(0f, 1.45f, 0f), i == 0 ? 0.7f : 0.8f);
            yield return Gaze(pilot, player, "c5_aberta", new Vector3(1.4f, 1.7f, 3f), new Vector3(0f, 1.3f, 0f), 1.4f);
            yield return Gaze(pilot, player, "c6_batente", new Vector3(0.1f, 1.7f, 1.1f), new Vector3(1.2f, 1.3f, 0f), 0.5f);
            yield return Gaze(pilot, player, "c7_dentro", new Vector3(-4.2f, 1.7f, -3.4f), new Vector3(-5f, 1.4f, 0f), 0.6f);
            AutoPilot7ZONAS.SetClock(true, 0.5f);
            yield return Gaze(pilot, player, "d1_noite", new Vector3(1.5f, 1.8f, 6.4f), new Vector3(0f, 1.4f, 0f), 2f);
            yield return Gaze(pilot, player, "d2_noite_azul", new Vector3(-4.2f, 1.7f, 3.4f), new Vector3(-5f, 1.45f, 0f), 0.6f);
            pilot.Note("fotos das portas prontas; tabela do cofre " + crate.tableId + " e " + other.tableId);
            Close(pilot);
        }

        static bool Shows(UiScreen screen) => screen.GetComponentsInChildren<UnityEngine.UI.Button>(false).Any(button => button.name == "Journal");

        static IEnumerator Menus(AutoPilot pilot, string tag, bool expected)
        {
            Game.ui.mainMenu.Open();
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("m_" + tag + "_inicial");
            yield return null;
            Check(pilot, Shows(Game.ui.mainMenu) == expected, tag + ": Arquivos no menu inicial " + (expected ? "aparece" : "escondido"));
            Game.ui.mainMenu.Close();
            yield return null;
            Game.ui.OpenPause();
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("m_" + tag + "_pausa");
            yield return null;
            Check(pilot, Shows(Game.ui.pause) == expected, tag + ": Arquivos na pausa " + (expected ? "aparece" : "escondido"));
            Game.ui.CloseAll();
            yield return null;
        }

        static IEnumerator Archive(AutoPilot pilot, string name)
        {
            Game.ui.OpenJournal();
            yield return new WaitForSeconds(0.6f);
            pilot.Shot(name);
            yield return null;
            Game.ui.CloseAll();
            yield return null;
        }

        static IEnumerator Papers(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            while (SecretVault.instance == null || !SecretVault.instance.isRunning) yield return null;
            SecretJournal.Forget();
            pilot.Note($"tela {Screen.width}x{Screen.height}");
            yield return Menus(pilot, "vazio", false);
            for (int i = 0; i < SecretPapers.all.Length; i++)
            {
                PaperInfo info = SecretPapers.all[i];
                Game.ui.OpenPaper(info.id, SecretJournal.Learn(info.id));
                yield return new WaitForSeconds(0.8f);
                PaperSheet sheet = Game.ui.paper.current;
                Check(pilot, !sheet.crowded && PenText.Readable(SecretPapers.TextOf(info), true) && PenText.Readable(SecretPapers.TextOf(info), false), $"{info.id}: cabe, letra {sheet.textSize:0} ({sheet.textSize * sheet.rect.lossyScale.x / Game.ui.menuCanvas.transform.lossyScale.x * Game.ui.menuCanvas.scaleFactor:0} px na tela)");
                pilot.Shot("q" + i.ToString("00") + "_" + info.id);
                yield return null;
                Game.ui.paper.Close();
                yield return null;
                if (i == 0) yield return Menus(pilot, "um", true);
                if (i == 0 || i == 3 || i == 6) yield return Archive(pilot, "p_arquivos_" + (i + 1).ToString("00"));
            }
            yield return Archive(pilot, "p_arquivos_todos");
            SecretJournal.Forget();
            Close(pilot);
        }

        static IEnumerator Voice(AutoPilot pilot, PlayerAgent player)
        {
            SecretVault vault = SecretVault.instance;
            foreach (SecretDoor door in vault.doorList)
            {
                SecretRoomTone voice = vault.VoiceOf(door);
                if (voice == null || !door.place.hasRoom) continue;
                string id = SecretVault.VoiceId(door.place.tone);
                vault.states[door.index] = 0;
                yield return Stand(player, door.transform.position + door.transform.forward * 1.6f, 0f);
                yield return new WaitForSeconds(6f);
                float faint = voice.level;
                Check(pilot, voice.output.isPlaying && faint > 0.01f && faint < 0.07f && voice.cutoff < 420f, $"{id}: porta fechada, som quase nada {faint:0.000}, corte {voice.cutoff:0} Hz");
                float last = faint;
                float step = 0f;
                float frame = 1f;
                vault.states[door.index] = 1;
                for (float t = 0f; t < 8f; t += Time.deltaTime)
                {
                    step = Mathf.Max(step, Mathf.Abs(voice.level - last) / Mathf.Max(0.001f, frame));
                    last = voice.level;
                    frame = Time.deltaTime;
                    yield return null;
                }
                float open = voice.level;
                Vector3 middle = door.place.roomCenter;
                middle.y = door.transform.position.y;
                yield return Stand(player, middle, 0f);
                last = voice.level;
                frame = 1f;
                pilot.Note($"{id}: dentro {door.IsInside(player.eyePosition)}, a {Vector3.Distance(player.transform.position, middle):0.0} m do meio, porta a {Vector3.Distance(door.transform.position, middle):0.0} m do meio, sala {door.place.roomSize}");
                for (float t = 0f; t < 12f; t += Time.deltaTime)
                {
                    step = Mathf.Max(step, Mathf.Abs(voice.level - last) / Mathf.Max(0.001f, frame));
                    last = voice.level;
                    frame = Time.deltaTime;
                    yield return null;
                }
                Check(pilot, open > faint && open < 0.45f && voice.level > open + 0.1f && step < 0.2f, $"{id}: aberta {open:0.00}, meio da sala {voice.level:0.00}, volume {voice.output.volume:0.000}, corte {voice.cutoff:0} Hz, maior subida {step:0.00} por segundo");
                Check(pilot, vault.doorList.Count(other => vault.VoiceOf(other) != null && vault.VoiceOf(other) != voice && vault.VoiceOf(other).level > 0.02f) == 0, id + ": nenhuma outra sala tocando junto");
                yield return Stand(player, door.transform.position + door.transform.forward * 30f + Vector3.up * 6f, 0f);
                yield return new WaitForSeconds(24f);
                Check(pilot, !voice.output.isPlaying, id + ": longe, silêncio");
            }
            Check(pilot, !MenuMusic.instance.isPlaying, "sem música de menu durante o jogo");
        }

        static IEnumerator Tones(AutoPilot pilot, PlayerAgent player)
        {
            GameSettings.sessionAmbience = 1f;
            yield return Voice(pilot, player);
            Game.session.Leave();
            yield return new WaitForSecondsRealtime(20f);
            AmbiencePlayer shore = AmbiencePlayer.instance;
            Check(pilot, MenuMusic.instance.isPlaying && MenuMusic.instance.volume > 0.2f && shore.VolumeOf(AmbiencePlayer.Layer.Sea) > 0.05f, $"menu: música {MenuMusic.instance.volume:0.000}, mar {shore.VolumeOf(AmbiencePlayer.Layer.Sea):0.000}, vento {shore.VolumeOf(AmbiencePlayer.Layer.SoftWind):0.000}, noite {shore.VolumeOf(AmbiencePlayer.Layer.NightAir):0.000}");
            Close(pilot);
        }

        static bool Blocked(SecretDoor door)
        {
            Vector3 from = door.transform.position + Vector3.up + door.transform.forward * 1.2f;
            return Physics.SphereCast(from, 0.3f, -door.transform.forward, out _, 2.4f, Layers.worldMask, QueryTriggerInteraction.Ignore);
        }

        static IEnumerator Stand(PlayerAgent player, Vector3 position, float yaw)
        {
            player.motor.Teleport(position + Vector3.up * 0.05f, yaw);
            yield return new WaitForSeconds(0.5f);
        }

        static float Worth(string table)
        {
            var stacks = new List<ItemStack>();
            LootTable loot = Game.data.FindLoot(Game.world.map.id + "_" + table);
            if (loot == null) return -1f;
            float total = 0f;
            for (int i = 0; i < 1500; i++)
            {
                stacks.Clear();
                loot.Roll(stacks, 0f);
                foreach (ItemStack stack in stacks) if ((int)stack.definition.rarity >= (int)Rarity.Epic) total++;
            }
            return total / 1500f;
        }

        static IEnumerator Prove(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return Ready();
            SecretVault vault = SecretVault.instance;
            GroundLoot loot = GroundLoot.instance;
            for (int i = 0; i < 3; i++)
            {
                SecretDoor door = DoorOf(SecretVault.tones[i]);
                string card = SecretVault.CardId(door.place.tone);
                ushort item = Game.items.IndexOf(card);
                yield return Stand(player, door.transform.position + door.transform.forward * 1.7f, 180f);
                var use = door.GetComponentInChildren<SecretDoorUse>(true);
                Check(pilot, Blocked(door), door.place.tone + ": fechada bloqueia a passagem");
                Check(pilot, use.GetPrompt(player) == "Trancada. Precisa do cartão " + door.place.tone + ".", "aviso sem cartão: " + use.GetPrompt(player));
                use.Interact(player);
                yield return new WaitForSeconds(0.3f);
                Check(pilot, !door.isOpen && door.deniedGlow != null && door.isMoving, door.place.tone + ": sem cartão continua fechada e pisca");
                DebugCheats.Give(player, SecretVault.CardId(SecretVault.tones[(i + 1) % 3]), 1);
                use.Interact(player);
                yield return new WaitForSeconds(0.3f);
                Check(pilot, !door.isOpen, door.place.tone + ": cartão de outra cor não abre");
                player.inventory.ServerConsume(Game.items.IndexOf(SecretVault.CardId(SecretVault.tones[(i + 1) % 3])), 1);
                DebugCheats.Give(player, card, 1);
                yield return new WaitForSeconds(0.4f);
                Check(pilot, use.GetPrompt(player) == "[E] Passar o cartão " + door.place.tone, "aviso com cartão: " + use.GetPrompt(player));
                use.Interact(player);
                yield return new WaitForSeconds(5f);
                Check(pilot, door.isOpen && !Blocked(door) && player.inventory.ServerCount(item) == 0, $"{door.place.tone}: abriu, passagem livre {!Blocked(door)}, cartões restantes {player.inventory.ServerCount(item)}");
                if (Blocked(door) && Physics.SphereCast(door.transform.position + Vector3.up + door.transform.forward * 1.2f, 0.3f, -door.transform.forward, out RaycastHit hit, 2.4f, Layers.worldMask, QueryTriggerInteraction.Ignore)) pilot.Note("no caminho: " + hit.collider.name + " em " + hit.point);
            }
            Explosions(pilot, vault);
            LootCrate crate = SpawnCrate("azul", yard + new Vector3(-5f, 0f, -5f), 0f);
            yield return new WaitForSeconds(0.5f);
            crate.ServerOpen(player);
            Check(pilot, !crate.isEmpty, "cofre azul com " + crate.grid.width + "x" + crate.grid.height + " e saque");
            crate.ServerClear();
            yield return new WaitForSeconds(2.5f);
            Check(pilot, crate.isEmpty, "cofre esvaziado continua vazio antes da renovação");
            vault.ServerRenew();
            yield return new WaitForSeconds(4.5f);
            Check(pilot, vault.doorList.All(door => !door.isOpen) && Blocked(DoorOf("azul")), "renovação fecha as portas");
            crate.ServerOpen(player);
            Check(pilot, !crate.isEmpty, "renovação enche o cofre");
            SecretDoor inside = DoorOf("vermelho");
            yield return Stand(player, inside.transform.position - inside.transform.forward * 1.7f, 0f);
            var button = inside.GetComponentInChildren<SecretDoorUse>(true);
            Check(pilot, button.GetPrompt(player) == "[E] Abrir por dentro", "por dentro: " + button.GetPrompt(player));
            button.Interact(player);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, inside.isOpen, "por dentro abre sem cartão");
            yield return Stand(player, yard + new Vector3(140f, 30f, 0f), 0f);
            Lottery(pilot, vault, loot);
            float core = Worth("crate_core");
            float blue = Worth("crate_secreto_azul");
            float yellow = Worth("crate_secreto_amarelo");
            float red = Worth("crate_secreto_vermelho");
            Check(pilot, core > 0f && blue > core && yellow > blue && red > yellow, $"itens épicos ou melhores por cofre: núcleo {core:0.00}, azul {blue:0.00}, amarelo {yellow:0.00}, vermelho {red:0.00}");
            Journal(pilot);
            SecretSpots.extraDoors.Clear();
            vault.OnWorldReady();
            vault.states[0] = 1;
            Game.save.SaveWorld();
            yield return new WaitForSeconds(1f);
            Close(pilot);
        }

        static void Explosions(AutoPilot pilot, SecretVault vault)
        {
            SecretDoor door = DoorOf("azul");
            Check(pilot, door.GetComponentsInChildren<Component>(true).All(part => !(part is IDamageable)), "a porta não recebe dano de nada");
        }

        static void Lottery(AutoPilot pilot, SecretVault vault, GroundLoot loot)
        {
            const int rounds = 400;
            int zone = 0;
            int city = 0;
            int papers = 0;
            int fewest = int.MaxValue;
            var colors = new int[3];
            for (int i = 0; i < rounds; i++)
            {
                vault.ServerRenew();
                if (vault.bulletin.Value != Vector4.zero) papers++;
                int laid = city;
                for (int k = 0; k < loot.entries.Count; k++)
                {
                    GroundLootEntry entry = loot.entries[k];
                    if (!SecretVault.IsCard(entry.item)) continue;
                    colors[System.Array.FindIndex(SecretVault.tones, tone => Game.items.IndexOf(SecretVault.CardId(tone)) == entry.item)]++;
                    if (k >= loot.serverSpots.Count) zone++;
                    else city++;
                }
                fewest = Mathf.Min(fewest, city - laid);
            }
            float total = Mathf.Max(1, zone + city);
            Check(pilot, fewest >= 1 && Mathf.Abs(zone / (float)rounds - 1.5f) < 0.12f, $"sorteio em {rounds} renovações: zona {zone / (float)rounds:0.00} por sorteio, fora da zona {city / (float)rounds:0.00}, no mínimo {fewest}");
            Check(pilot, colors[0] > colors[1] && colors[1] > colors[2] && colors[2] / total > 0.22f, $"cores: azul {colors[0] * 100f / total:0}%, amarelo {colors[1] * 100f / total:0}%, vermelho {colors[2] * 100f / total:0}%");
            Check(pilot, papers > 0, $"boletim numa casa em {papers * 100f / rounds:0}% das renovações");
        }

        static void Journal(AutoPilot pilot)
        {
            SecretJournal.Forget();
            Check(pilot, SecretJournal.foundCount == 0 && !SecretJournal.Knows(SecretPapers.lastId), "diário começa vazio");
            for (int i = 0; i < SecretPapers.all.Length; i++) if (SecretPapers.all[i].id != SecretPapers.bulletinId) SecretJournal.Learn(SecretPapers.all[i].id);
            Check(pilot, !SecretJournal.Knows(SecretPapers.lastId), "ficha escondida com 12 dos 13 primeiros, mesmo com todos os outros");
            SecretJournal.Forget();
            for (int i = 0; i < SecretPapers.coreIds.Count; i++) if (SecretPapers.coreIds[i] != SecretPapers.bulletinId) SecretJournal.Learn(SecretPapers.coreIds[i]);
            SecretJournal.Learn(SecretPapers.bulletinId);
            SecretJournal.Reload();
            Check(pilot, SecretPapers.coreIds.Count == 13 && SecretJournal.foundCount == 13 && SecretJournal.Knows(SecretPapers.lastId), "13 lidos sobrevivem à recarga e revelam a ficha");
            Check(pilot, SecretPapers.TextOf(SecretPapers.Find(SecretPapers.lastId)).Contains(GameSettings.playerName), "ficha com o nome de quem lê");
            int missing = 0;
            foreach (PaperInfo info in SecretPapers.all) if (!PenText.Readable(SecretPapers.TextOf(info), true) || !PenText.Readable(SecretPapers.TextOf(info), false) || SecretLibrary.instance.PaperFor(info.model) == null) missing++;
            Check(pilot, missing == 0, "todos os documentos têm letras e modelo");
            SecretJournal.Forget();
        }

        static IEnumerator Reloaded(AutoPilot pilot)
        {
            while (SecretVault.instance == null || !SecretVault.instance.isRunning) yield return null;
            SecretVault vault = SecretVault.instance;
            string saved = Game.save.current != null ? Game.save.current.secretState : null;
            pilot.Note("estado lido: " + saved);
            Check(pilot, !string.IsNullOrEmpty(saved) && vault.doorList.Count > 0 && vault.states[0] == 1 && vault.doorList[0].isOpen, "porta aberta continua aberta depois de recarregar");
            Close(pilot);
        }

        static IEnumerator Share(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            bool host = Game.isServer;
            while (SecretVault.instance == null || host && !SecretVault.instance.isRunning) yield return null;
            Arrange();
            SecretVault vault = SecretVault.instance;
            SecretDoor blue = DoorOf("azul");
            SecretDoor yellow = DoorOf("amarelo");
            if (host)
            {
                vault.states[yellow.index] = 1;
                PlayerAgent guest = null;
                while (guest == null)
                {
                    yield return null;
                    guest = Game.players.FirstOrDefault(other => other != null && other != player && (other.transform.position - blue.transform.position).sqrMagnitude < 9f);
                }
                yield return new WaitForSeconds(3f);
                DebugCheats.Give(guest, SecretVault.CardId("azul"), 1);
                float until = Time.time + 40f;
                while (!blue.isOpen && Time.time < until) yield return null;
                Check(pilot, blue.isOpen, "anfitrião viu o convidado abrir a porta azul");
                yield return new WaitForSeconds(5f);
                Check(pilot, guest.inventory.ServerCount(Game.items.IndexOf(SecretVault.CardId("azul"))) == 0 && !Blocked(blue), "cartão do convidado gasto e passagem livre no anfitrião");
                yield return new WaitForSeconds(12f);
                Close(pilot);
                yield break;
            }
            yield return new WaitForSeconds(1.5f);
            Check(pilot, yellow.isOpen && !Blocked(yellow), "quem entrou depois vê a porta amarela já aberta");
            yield return Stand(player, blue.transform.position + blue.transform.forward * 1.7f, 180f);
            var use = blue.GetComponentInChildren<SecretDoorUse>(true);
            float wait = Time.time + 30f;
            bool blinked = false;
            use.Interact(player);
            while (!use.GetPrompt(player).StartsWith("[E]") && Time.time < wait)
            {
                blinked |= blue.isMoving;
                yield return null;
            }
            Check(pilot, blinked && !blue.isOpen, "sem cartão a porta nega para o convidado");
            use.Interact(player);
            yield return new WaitForSeconds(5.5f);
            Check(pilot, blue.isOpen && !Blocked(blue), "convidado abriu com o próprio cartão");
            Close(pilot);
        }

        static IEnumerator Zone(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            while (SecretVault.instance == null || !SecretVault.instance.isRunning) yield return null;
            Game.ui.hud.gameObject.SetActive(false);
            SecretVault vault = SecretVault.instance;
            Check(pilot, vault.doorList.Count == 3 && SecretVault.tones.All(tone => vault.doorList.Count(door => door.place.tone == tone) == 1), $"{vault.doorList.Count} portas, uma de cada cor");
            Check(pilot, vault.doorList.All(door => door.place.hasRoom), "toda porta sabe qual é a sua sala");
            Check(pilot, SecretSpots.cards.Count >= 12, $"{SecretSpots.cards.Count} lugares de cartão na zona");
            Check(pilot, SecretSpots.papers.Count >= 4 && SecretSpots.papers.All(place => SecretPapers.Find(place.tone) != null), "documentos: " + string.Join(", ", SecretSpots.papers.Select(place => place.tone)));
            LootCrate[] crates = Object.FindObjectsByType<LootCrate>(FindObjectsInactive.Exclude).Where(crate => crate.style == CrateStyle.Sealed).ToArray();
            foreach (SecretDoor door in vault.doorList) Check(pilot, crates.Count(crate => door.IsInside(crate.transform.position) && crate.tableId.EndsWith(door.place.tone)) >= 2, door.place.tone + ": " + crates.Count(crate => door.IsInside(crate.transform.position)) + " cofres na sala");
            foreach (SecretDoor door in vault.doorList)
            {
                Vector3 front = door.transform.position;
                Vector3 ahead = door.transform.forward;
                Vector3 side = door.transform.right;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, door.place.tone + "_1fora", front + ahead * 3.2f + side * 0.6f + Vector3.up * 1.65f, front + Vector3.up * 1.4f, 1.6f);
                vault.states[door.index] = 1;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, door.place.tone + "_2aberta", front + ahead * 2.4f + Vector3.up * 1.65f, front - ahead * 2f + Vector3.up * 1.3f, 5f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, door.place.tone + "_3dentro", front - ahead * 1.2f + Vector3.up * 1.65f, front - ahead * 5f + Vector3.up * 1.2f, 1f);
                yield return AutoPilot7ZONAS.Gaze(pilot, player, door.place.tone + "_4volta", front - ahead * 3.6f + Vector3.up * 1.65f, front + Vector3.up * 1.4f, 1f);
            }
            for (int i = 0; i < SecretSpots.papers.Count; i++)
            {
                SecretPlace place = SecretSpots.papers[i];
                Vector3 way = Quaternion.Euler(0f, place.yaw, 0f) * Vector3.forward;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "papel_" + place.tone, place.position + (place.stand > 0.5f ? way * 1.2f : Vector3.up * 0.75f - way * 0.8f), place.position, 0.8f);
            }
            for (int i = 0; i < SecretSpots.cards.Count; i++)
            {
                SecretPlace place = SecretSpots.cards[i];
                GroundLoot.instance.ServerPlant(place.position, place.yaw, Game.items.Create(SecretVault.CardId(place.tone == SecretSpots.anyTone ? SecretVault.tones[i % 3] : place.tone)));
                Vector3 way = Quaternion.Euler(0f, place.yaw, 0f) * Vector3.forward;
                yield return AutoPilot7ZONAS.Gaze(pilot, player, "cartao_" + i.ToString("00"), place.position + Vector3.up * 0.8f - way * 0.9f, place.position, 0.8f);
            }
            Close(pilot);
        }
    }
}
