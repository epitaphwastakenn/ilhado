using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot80CERVO
    {
        const string stagId = "cervo_boreal";

        public static void Register()
        {
            AutoPilot.RegisterMode("cervo80", (pilot, player, t) =>
            {
                if (t > 3f && pilot.Once("cervo80")) pilot.StartCoroutine(Album(pilot, player));
                Pace();
            });
            AutoPilot.RegisterMode("eco80", (pilot, player, t) => { if (t > 3f && pilot.Once("eco80")) pilot.StartCoroutine(Echo(pilot, player)); });
            AutoPilot.RegisterMode("cervo80Rede", (pilot, player, t) => { if (t > 3f && pilot.Once("cervo80Rede")) pilot.StartCoroutine(Pair(pilot, player)); });
            AutoPilot.ShareMode("cervo80Rede");
        }

        static void Pace()
        {
            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (Time.captureDeltaTime > 0f && network != null && network.NetworkTimeSystem != null) network.NetworkTimeSystem.Advance(Time.deltaTime - Time.unscaledDeltaTime);
        }

        static string Arg(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static void Tune(AutoPilot pilot)
        {
            string text = Arg("-veu", null);
            StagFx library = StagFx.instance;
            if (string.IsNullOrEmpty(text) || library == null) return;
            foreach (string piece in text.Split(';'))
            {
                string[] halves = piece.Split(':', '=');
                if (halves.Length != 3) continue;
                foreach (Material material in library.tunable)
                {
                    if (material == null || material.name != halves[0]) continue;
                    string[] numbers = halves[2].Split(',');
                    var values = new float[4];
                    for (int i = 0; i < numbers.Length && i < 4; i++) values[i] = float.Parse(numbers[i], CultureInfo.InvariantCulture);
                    if (numbers.Length == 1) material.SetFloat(halves[1], values[0]);
                    else material.SetVector(halves[1], new Vector4(values[0], values[1], values[2], values[3]));
                    pilot.Note("ajuste " + piece);
                }
            }
        }

        static void Clock(string hour)
        {
            double now = Unity.Netcode.NetworkManager.Singleton.ServerTime.Time;
            float day = Game.world.dayLength.Value;
            float night = Game.world.nightLength.Value;
            Game.world.cycleAnchor.Value = hour == "n" ? now - day - 0.5f * night : now - 0.4f * day;
        }

        static Vector3 Ground(Vector3 point, float up)
        {
            point.y = BossWorld.TerrainHeight(point) + up;
            return point;
        }

        static CervoBoreal Spawn(PlayerAgent player, float away)
        {
            Vector3 arena = Game.pois.bossArena;
            player.ServerTeleport(Ground(arena + new Vector3(0f, 0f, -away), 0.4f), 0f);
            return Game.bosses.ServerSpawnDebug(stagId, arena) as CervoBoreal;
        }

        static void Look(PlayerAgent player, Vector3 point)
        {
            Vector3 way = point - player.eyePosition;
            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
        }

        static void Drone(AutoPilot pilot, BossBase boss, string name, float angle, float distance, float eyeHeight, float aim, float view = 48f)
        {
            Vector3 way = Quaternion.Euler(0f, angle, 0f) * boss.forward;
            Vector3 eye = Ground(boss.transform.position + way * distance, 0f);
            eye.y = Mathf.Max(eye.y + 1.2f, boss.transform.position.y + eyeHeight);
            pilot.DroneShot(name, eye, boss.transform.position + Vector3.up * aim, view, 900f);
        }

        static IEnumerator Album(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            Tune(pilot);
            Time.captureDeltaTime = 1f / 30f;
            string scenes = Arg("-cena", "intro,retrato,andar,ataques,fase2,morte");
            player.vitals.godMode = true;
            Clock(Arg("-hora", "d"));
            yield return new WaitForSeconds(0.6f);
            CervoBoreal stag = Spawn(player, 26f);
            if (stag == null)
            {
                pilot.Note("FALHA sem cervo");
                pilot.Leave();
                yield break;
            }
            if (scenes.Contains("intro"))
            {
                for (int i = 0; i < 7; i++)
                {
                    yield return new WaitForSeconds(0.7f);
                    yield return new WaitForEndOfFrame();
                    Look(player, stag.transform.position + Vector3.up * 9f);
                    Drone(pilot, stag, "a_intro" + i, 28f, 27f, 3f, 8.5f);
                }
            }
            while (stag.isIntro) yield return null;
            if (scenes.Contains("retrato")) yield return Portraits(pilot, stag);
            if (scenes.Contains("andar")) yield return Walk(pilot, player, stag);
            else if (scenes.Contains("retrato"))
            {
                stag.ServerVanish();
                yield return new WaitForSeconds(0.8f);
                stag = Spawn(player, 26f);
                while (stag.isIntro) yield return null;
            }
            if (replacement != null) stag = replacement;
            if (scenes.Contains("ataques")) yield return Attacks(pilot, player, stag, "c", new[] { "eco", "cortinas", "hastes" });
            if (scenes.Contains("fase2"))
            {
                stag.ServerSetHealth01(0.49f);
                float limit = Time.time + 12f;
                while (stag.currentMove != "coroa" && Time.time < limit)
                {
                    yield return new WaitForSeconds(0.6f);
                    yield return new WaitForEndOfFrame();
                    Drone(pilot, stag, "d_empina" + Mathf.RoundToInt(limit - Time.time), 60f, 30f, 3f, 9f);
                }
                for (int i = 0; i < 6; i++)
                {
                    yield return new WaitForSeconds(1.7f);
                    yield return new WaitForEndOfFrame();
                    Look(player, stag.transform.position + Vector3.up * 8f);
                    Drone(pilot, stag, "d_coroa" + i, 20f + i * 25f, 40f, i % 2 == 0 ? 20f : 3f, 7f, 58f);
                    yield return null;
                    pilot.Shot("d_coroa_jogador" + i);
                }
                yield return new WaitForSeconds(3f);
                yield return Attacks(pilot, player, stag, "e", Arg("-golpesFase2", "cortinas,hastes").Split(','));
            }
            if (scenes.Contains("morte"))
            {
                stag.ServerSetHealth01(0.02f);
                yield return new WaitForSeconds(0.5f);
                Vector3 place = stag.transform.position;
                stag.ServerKill();
                for (int i = 0; i < 9; i++)
                {
                    yield return new WaitForSeconds(0.78f);
                    yield return new WaitForEndOfFrame();
                    if (stag == null) break;
                    Drone(pilot, stag, "f_morte" + i, 40f, 27f, 4f, 7f);
                }
                yield return new WaitForSeconds(1.5f);
                pilot.DroneShot("f_morte_fim", Ground(place + new Vector3(18f, 0f, -18f), 4f), place + Vector3.up * 3f, 50f, 900f);
            }
            pilot.Note("OK album do cervo");
            pilot.Leave();
        }

        static IEnumerator Portraits(AutoPilot pilot, CervoBoreal stag)
        {
            stag.StopAllCoroutines();
            stag.animState.Value = 0;
            yield return new WaitForSeconds(1.5f);
            yield return new WaitForEndOfFrame();
            Drone(pilot, stag, "b_0frente", 24f, 25f, 3f, 8.6f);
            Drone(pilot, stag, "b_1lado", 82f, 26f, 5f, 8.4f);
            Drone(pilot, stag, "b_2costas", 205f, 27f, 9f, 8f);
            Drone(pilot, stag, "b_3jogador", 5f, 17f, 1.7f, 9.5f, 62f);
            Drone(pilot, stag, "b_4rosto", 32f, 9.5f, 10.5f, 10.4f, 48f);
            Drone(pilot, stag, "b_5galhada", -30f, 16f, 13f, 13.5f, 50f);
        }

        static IEnumerator Walk(AutoPilot pilot, PlayerAgent player, CervoBoreal stag)
        {
            stag.StopAllCoroutines();
            Vector3 home = Game.pois.bossArena + new Vector3(0f, 0f, 15f);
            foreach ((string name, float speed, float turn) in new[] { ("passo", 3.2f, 0f), ("trote", 7f, 0f), ("galope", 26f, 0f), ("vira", 0f, 55f) })
            {
                stag.animState.Value = name == "galope" ? (byte)CervoAction.Dash : (byte)1;
                float seconds = name == "galope" ? 1.9f : name == "vira" ? 3f : 4.2f;
                stag.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                stag.transform.position = Ground(home - Vector3.right * (speed * seconds * 0.5f), 0f);
                yield return new WaitForSeconds(0.25f);
                stag.body.Plant(stag.transform);
                var marks = new Vector3[4];
                var held = new bool[4];
                float slip = 0f;
                float sunk = 0f;
                float floats = 0f;
                float started = Time.time;
                int shot = 0;
                float first = seconds * 0.45f;
                while (Time.time - started < seconds)
                {
                    stag.transform.rotation *= Quaternion.Euler(0f, turn * Time.deltaTime, 0f);
                    stag.transform.position = Ground(stag.transform.position + stag.transform.forward * (speed * Time.deltaTime), 0f);
                    yield return null;
                    float lowest = 9f;
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 sole = stag.body.Sole(i);
                        float high = sole.y - BossWorld.SurfaceHeight(new Vector3(sole.x, stag.transform.position.y, sole.z), 1.5f);
                        lowest = Mathf.Min(lowest, high);
                        sunk = Mathf.Min(sunk, high);
                        bool down = !stag.body.Swings(i);
                        if (down && held[i]) slip = Mathf.Max(slip, new Vector2(sole.x - marks[i].x, sole.z - marks[i].z).magnitude);
                        if (down && !held[i]) marks[i] = sole;
                        held[i] = down;
                    }
                    if (Time.time - started > 0.6f) floats = Mathf.Max(floats, lowest);
                    if (Time.time - started < first + shot * (name == "galope" ? 0.09f : 0.22f) || shot >= 6) continue;
                    yield return new WaitForEndOfFrame();
                    Vector3 eye = Ground(stag.transform.position + stag.transform.right * 24f, 4f);
                    pilot.DroneShot($"g_{name}{shot++}", eye, stag.transform.position + Vector3.up * 7f, 46f, 900f);
                }
                Check(pilot, slip < 0.6f && sunk > -0.5f, $"{name}: casco apoiado anda no maximo {slip:0.00} m, afunda {sunk:0.00} m, casco mais baixo a {floats:0.00} m do chao");
            }
            stag.animState.Value = 0;
            stag.ServerVanish();
            yield return new WaitForSeconds(0.8f);
            CervoBoreal next = Spawn(player, 26f);
            while (next.isIntro) yield return null;
            replacement = next;
        }

        static CervoBoreal replacement;

        static IEnumerator Attacks(AutoPilot pilot, PlayerAgent player, CervoBoreal stag, string letter, string[] moves)
        {
            if (replacement != null) stag = replacement;
            foreach (string move in moves)
            {
                float limit = Time.time + 26f;
                int before = stag.moveCount;
                while ((stag.currentMove != move || stag.moveCount == before) && Time.time < limit)
                {
                    stag.demand = move;
                    yield return null;
                }
                if (Time.time >= limit)
                {
                    pilot.Note("FALHA golpe nao comecou: " + move);
                    continue;
                }
                int shots = move == "hastes" ? 9 : 11;
                for (int i = 0; i < shots; i++)
                {
                    yield return new WaitForSeconds(move == "hastes" ? 0.55f : 0.72f);
                    yield return new WaitForEndOfFrame();
                    if (stag == null) yield break;
                    Vector3 middle = (stag.transform.position + player.transform.position) * 0.5f;
                    Look(player, stag.transform.position + Vector3.up * 5f);
                    Vector3 eye = Ground(middle + Quaternion.Euler(0f, 90f, 0f) * (stag.transform.position - player.transform.position).normalized * 34f, 13f);
                    pilot.DroneShot($"{letter}_{move}{i:00}", eye, middle + Vector3.up * 3f, 58f, 900f);
                    yield return null;
                    if (i % 2 == 0) pilot.Shot($"{letter}_{move}_jogador{i:00}");
                }
                yield return new WaitForSeconds(3.5f);
            }
        }

        static IEnumerator Echo(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            ItemDefinition relic = Game.items.Find("reliquia_" + stagId);
            Check(pilot, relic != null && relic.mesh != null && relic.icon != null && relic.effects.Length == 3, "item, malha e icone da Galhada Boreal");
            if (relic == null)
            {
                pilot.Leave();
                yield break;
            }
            pilot.Note("texto: " + InventoryText.Stats(relic).Replace("\n", " | "));
            Vector3 arena = Game.pois.bossArena;
            BossBase dummy = Game.bosses.ServerSpawnDebug("golem_gelo", arena);
            while (dummy.isIntro) yield return null;
            dummy.StopAllCoroutines();
            dummy.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            foreach (string id in Arg("-armas", "pistola,besta,escopeta_pump,rifle_caca,smg,machado,espada_longa").Split(','))
            {
                ItemDefinition gun = Game.items.Find(id);
                if (gun == null || gun.weapon == null)
                {
                    pilot.Note("sem a arma " + id);
                    continue;
                }
                bool melee = gun.weapon.weaponClass == WeaponClass.Melee;
                dummy.exposed.Value = melee;
                for (int pass = 0; pass < 2; pass++)
                {
                    PlayerInventory inventory = player.inventory;
                    inventory.ServerClear();
                    yield return new WaitForSeconds(0.2f);
                    DebugCheats.Give(player, id, 1);
                    if (!melee && gun.weapon.ammoItem != null) DebugCheats.Give(player, gun.weapon.ammoItem.id, 60);
                    if (pass == 1) DebugCheats.Give(player, relic.id, 1);
                    yield return new WaitForSeconds(0.4f);
                    if (pass == 1 && inventory.model.equipment[(int)EquipSlot.Relic].isEmpty) inventory.model.ToggleEquip(Find(inventory.model, Game.items.IndexOf(relic.id)));
                    Vector3 leg = dummy.transform.position + dummy.transform.right * -3.1f;
                    player.ServerTeleport(Ground(melee ? leg + dummy.transform.forward * 3.4f : dummy.transform.position + dummy.transform.forward * 16f, 0.5f), 0f);
                    for (int slot = 0; slot < 3 && (player.weapon.heldItem == null || player.weapon.heldItem.id != id); slot++)
                    {
                        GameInput.SimulatePress(slot == 0 ? GameButton.Hotbar1 : slot == 1 ? GameButton.Hotbar2 : GameButton.Hotbar3);
                        yield return new WaitForSeconds(0.5f);
                    }
                    yield return new WaitForSeconds(1.2f);
                    if (!melee && player.weapon.ammoInMagazine == 0)
                    {
                        GameInput.SimulatePress(GameButton.Reload);
                        yield return new WaitForSeconds(4.5f);
                    }
                    Look(player, melee ? leg + Vector3.up * 1.3f : dummy.transform.position + Vector3.up * 8f);
                    yield return new WaitForSeconds(0.2f);
                    float health = dummy.health.Value;
                    int echoes = player.weapon.echoCount;
                    GameInput.simulatedFireFrame = Time.frameCount + 1;
                    float first = 0f;
                    float hitAt = -1f;
                    float end = Time.time + 2.6f;
                    bool shown = false;
                    while (Time.time < end)
                    {
                        yield return null;
                        float gone = health - dummy.health.Value;
                        if (hitAt < 0f && gone > 0f) hitAt = Time.time;
                        if (hitAt > 0f && Time.time - hitAt < 0.22f) first = gone;
                        if (shown || pass == 0 || player.weapon.echoCount == echoes) continue;
                        shown = true;
                        yield return null;
                        pilot.Shot("eco_" + id);
                    }
                    float extra = health - dummy.health.Value - first;
                    if (pass == 0) Check(pilot, first > 0f && extra < 0.01f && player.weapon.echoCount == echoes, $"{id} sem reliquia: golpe {first:0.0}, depois {extra:0.0}");
                    else Check(pilot, first > 0f && player.weapon.echoCount > echoes && Mathf.Abs(extra / Mathf.Max(0.01f, first) - 0.3f) < 0.09f, $"{id} com reliquia: golpe {first:0.0}, eco {extra:0.0} ({extra / Mathf.Max(0.01f, first) * 100f:0}%), ecos {player.weapon.echoCount - echoes}");
                }
            }
            dummy.ServerVanish();
            Game.ui.ShowTab(ScreenTab.Inventory);
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("mochila");
            pilot.Leave();
        }

        static ItemLocation Find(InventoryModel model, ushort item)
        {
            for (int page = 0; page < model.pages.Length; page++)
            {
                foreach (GridItem found in model.pages[page].items) if (found.stack.item == item) return ItemLocation.AtPage((InventoryPage)page, found.x, found.y);
            }
            return ItemLocation.none;
        }

        static IEnumerator Pair(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            if (Game.isHost)
            {
                player.vitals.godMode = true;
                float limit = Time.time + 40f;
                while (Game.players.Count < 2 && Time.time < limit) yield return null;
                yield return new WaitForSeconds(3f);
                Clock(Arg("-hora", "d"));
                PlayerAgent guest = Game.players.Find(one => one != player);
                if (guest != null)
                {
                    guest.vitals.godMode = true;
                    guest.ServerTeleport(Ground(Game.pois.bossArena + new Vector3(9f, 0f, -20f), 0.4f), 0f);
                }
                CervoBoreal stag = Spawn(player, 24f);
                while (stag.isIntro) yield return null;
                foreach (string move in new[] { "eco", "cortinas", "hastes" })
                {
                    int before = stag.moveCount;
                    float end = Time.time + 26f;
                    while ((stag.currentMove != move || stag.moveCount == before) && Time.time < end)
                    {
                        stag.demand = move;
                        yield return null;
                    }
                    yield return new WaitForSeconds(9f);
                }
                stag.ServerSetHealth01(0.49f);
                yield return new WaitForSeconds(16f);
                stag.ServerKill();
                yield return new WaitForSeconds(9f);
                pilot.Note("OK anfitriao terminou");
                pilot.Leave();
                yield break;
            }
            CervoBoreal seen = null;
            float until = Time.time + 60f;
            while (seen == null && Time.time < until)
            {
                foreach (BossBase boss in BossBase.all) seen = seen != null ? seen : boss as CervoBoreal;
                yield return null;
            }
            Check(pilot, seen != null, "convidado enxerga o cervo");
            if (seen == null) yield break;
            var states = new HashSet<byte>();
            var things = new HashSet<string>();
            int shot = 0;
            float next = 0f;
            while (seen != null && seen.IsSpawned)
            {
                states.Add(seen.animState.Value);
                if (Object.FindAnyObjectByType<StagGhost>() != null) things.Add("eco");
                if (Object.FindAnyObjectByType<StagCurtain>() != null) things.Add("cortina");
                if (Object.FindAnyObjectByType<StagRod>() != null) things.Add("haste");
                if (Object.FindAnyObjectByType<StagCrown>() != null) things.Add("coroa");
                if (Time.time > next && shot < 26)
                {
                    next = Time.time + 2.6f;
                    Look(player, seen.transform.position + Vector3.up * 7f);
                    yield return null;
                    pilot.Shot("c" + shot++.ToString("00"));
                }
                yield return null;
            }
            Check(pilot, things.Count == 4, "convidado viu: " + string.Join(", ", things) + "; estados " + string.Join(",", states));
            pilot.Leave();
        }
    }
}
