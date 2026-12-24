using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static partial class AutoPilot71MASCARA
    {
        static int passed;
        static int failed;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            passed = 0;
            failed = 0;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Register()
        {
            AutoPilot71REVISAO.Register();
            AutoPilot.RegisterMode("mascaraSorteio", (pilot, player, t) => Begin(pilot, t, () => Draws(pilot, player)));
            AutoPilot.RegisterMode("mascaraVida", (pilot, player, t) => Begin(pilot, t, () => Life(pilot, player)));
            AutoPilot.RegisterMode("mascaraFotos", (pilot, player, t) => Begin(pilot, t, () => Photos(pilot, player)));
            AutoPilot.RegisterMode("mascaraRede", (pilot, player, t) => Begin(pilot, t, () => Shared(pilot, player)));
            AutoPilot.ShareMode("mascaraRede");
        }

        static void Begin(AutoPilot pilot, float t, System.Func<IEnumerator> routine)
        {
            if (t > 1.5f && pilot.Once("mascaraStart")) pilot.StartCoroutine(routine());
        }

        internal static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Close(AutoPilot pilot)
        {
            pilot.Note($"máscara: {passed} certas, {failed} falhas");
            pilot.Leave();
        }

        static ushort maskItem => Game.items.IndexOf(Deadzone.maskId);

        static Vector3 Ground(Vector3 local)
        {
            Vector3 point = Deadzone.World(local);
            return new Vector3(point.x, Game.terrain.GetHeight(point.x, point.z) + 0.1f, point.z);
        }

        internal static bool FreeStand(float from, float to, out Vector3 feet)
        {
            for (float radius = from; radius <= to; radius += 3f)
            {
                for (int k = 0; k < 24; k++)
                {
                    feet = Ground(Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * radius);
                    if (!Deadzone.Clean(feet) && Deadzone.Exposure01(feet) > 0.4f && !Physics.CheckCapsule(feet + Vector3.up * 0.5f, feet + Vector3.up * 1.6f, 0.45f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore)) return true;
                }
            }
            feet = Ground(Vector3.forward * from);
            return false;
        }

        internal static void Calm()
        {
            foreach (Enemy enemy in Object.FindObjectsByType<Enemy>()) if (enemy.IsSpawned) enemy.ServerVanish();
        }

        internal static bool TryMask(PlayerAgent player, out ItemStack mask) => GasMask.TryWorn(player, out mask);

        internal static float LeftOf(PlayerAgent player) => TryMask(player, out ItemStack mask) ? GasMask.Left(mask) : -1f;

        internal static IEnumerator Wear(PlayerAgent player, float left01)
        {
            player.inventory.ServerAdd(GasMask.Used(maskItem, left01));
            yield return null;
            if (GasMask.TrySpare(player, out ItemLocation at)) player.inventory.RequestUseRpc(at);
            yield return new WaitForSeconds(0.3f);
        }

        static IEnumerator Draws(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            while (GroundLoot.instance == null || !GroundLoot.instance.isPopulated) yield return null;
            GroundLoot loot = GroundLoot.instance;
            NoOtherSources(pilot);
            var kinds = new SortedDictionary<string, Vector3Int>();
            foreach (GroundLoot.MaskCache cache in loot.serverMaskCaches)
            {
                bool zone = cache.kind == PoiKind.DeadZone;
                int rounds = zone ? 60 : Rounds();
                int hits = 0;
                int most = 0;
                int wrong = 0;
                int beside = 0;
                bool invented = zone && cache.bodies.Count == 0;
                for (int i = 0; invented && i < cache.spots.Count && cache.bodies.Count < 8; i++) if (!loot.serverSpots[cache.spots[i]].raised) cache.bodies.Add(loot.serverSpots[cache.spots[i]].position);
                float farthest = 0f;
                var all = new List<int>();
                for (int i = 0; i < loot.serverSpots.Count; i++) if (loot.serverSpots[i].poiIndex == cache.poiIndex) all.Add(i);
                for (int round = 0; round < rounds; round++)
                {
                    for (int i = 0; i < all.Count; i++) loot.ServerRoll(all[i], loot.fillChance);
                    loot.ServerRollMasks(cache);
                    int found = 0;
                    for (int i = 0; i < loot.entries.Count; i++)
                    {
                        GroundLootEntry entry = loot.entries[i];
                        if (entry.item != maskItem || entry.isEmpty) continue;
                        bool here = i < loot.serverSpots.Count ? loot.serverSpots[i].poiIndex == cache.poiIndex : zone;
                        if (!here) continue;
                        found++;
                        float left = GasMask.Left01(entry.stack);
                        if (left < cache.leftMin - 0.01f || left > cache.leftMax + 0.01f) wrong++;
                        if (!zone || i < loot.serverSpots.Count) continue;
                        beside++;
                        float nearest = float.MaxValue;
                        foreach (Vector3 body in cache.bodies) nearest = Mathf.Min(nearest, Vector3.Distance(body, entry.position));
                        farthest = Mathf.Max(farthest, nearest);
                    }
                    if (found > 0) hits++;
                    most = Mathf.Max(most, found);
                    if (round % 20 == 0) yield return null;
                }
                string name = zone ? "zona morta" : cache.kind + " " + cache.layout;
                kinds.TryGetValue(name, out Vector3Int sum);
                kinds[name] = new Vector3Int(sum.x + hits, sum.y + rounds, Mathf.Max(sum.z, most));
                if (zone) Check(pilot, most == GroundLoot.zoneMaskCount && hits == rounds && wrong == 0, $"zona: {most} máscaras por renovação, {cache.bodies.Count} {(invented ? "ossadas inventadas para o teste" : "ossadas do cenário")}, {beside} de {rounds * 2} deixadas ao lado de uma, no máximo a {farthest:0.00} m, vida fora de 30 a 60%: {wrong}");
                else if (wrong > 0) Check(pilot, false, $"{name}: {wrong} máscaras com vida fora da faixa");
                pilot.Note($"lugar {name}: {cache.spots.Count} pontos possíveis, {all.Count} pontos de saque");
            }
            int military = 0;
            int visits = 0;
            foreach (KeyValuePair<string, Vector3Int> pair in kinds)
            {
                if (pair.Key == "zona morta") continue;
                float share = pair.Value.x / (float)pair.Value.y;
                bool barracks = pair.Key.StartsWith(PoiKind.Military.ToString()) || pair.Key.StartsWith(PoiKind.Airfield.ToString());
                if (barracks)
                {
                    military += pair.Value.x;
                    visits += pair.Value.y;
                    Check(pilot, share > 0.165f && share < 0.235f && pair.Value.z <= 1, $"{pair.Key}: {share:P1} das {pair.Value.y} visitas com saque completo deram máscara, no máximo {pair.Value.z} por visita");
                }
                else Check(pilot, share < 0.24f && pair.Value.z <= 1, $"{pair.Key}: {share:P1} de {pair.Value.y} visitas, no máximo {pair.Value.z}");
            }
            Check(pilot, visits > 0, $"todos os lugares militares juntos: {military / (float)Mathf.Max(1, visits):P1} em {visits} visitas");
            yield return Renewal(pilot, player, loot);
            Close(pilot);
        }

        static int Rounds()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, "-mascaraRodadas");
            return index >= 0 && index + 1 < args.Length && int.TryParse(args[index + 1], out int value) ? value : 1200;
        }

        static void NoOtherSources(AutoPilot pilot)
        {
            string tables = string.Empty;
            foreach (LootTable table in Game.data.lootTables)
            {
                foreach (LootEntry entry in table.entries) if (GasMask.Is(entry.item)) tables += " " + table.id;
            }
            Check(pilot, tables.Length == 0, "nenhuma tabela de saque ou caixa sorteia máscara" + tables);
            string shops = string.Empty;
            foreach (ShopCatalog shop in Game.data.shops)
            {
                for (int i = 0; i < shop.count; i++) if (shop.Get(i) != null && GasMask.Is(shop.Get(i).item)) shops += " " + shop.id;
            }
            Check(pilot, shops.Length == 0, "nenhum comerciante vende máscara" + shops);
        }

        static IEnumerator Renewal(AutoPilot pilot, PlayerAgent player, GroundLoot loot)
        {
            GroundLoot.MaskCache place = null;
            foreach (GroundLoot.MaskCache cache in loot.serverMaskCaches) if (cache.kind == PoiKind.Military) place = cache;
            if (place == null) yield break;
            for (int i = 0; i < 200 && loot.CountMasks(place) == 0; i++) loot.ServerRollMasks(place);
            int index = -1;
            foreach (int spot in place.spots) if (loot.entries[spot].item == maskItem) index = spot;
            Check(pilot, index >= 0, "máscara posta num lugar militar");
            if (index < 0) yield break;
            loot.ServerExpire(index);
            player.motor.Teleport(place.center + Vector3.up * 400f, 0f);
            player.vitals.godMode = true;
            yield return new WaitForSeconds(2.5f);
            Check(pilot, loot.entries[index].item == maskItem, "máscara não some quando só o ponto dela renova");
            double before = place.due;
            loot.ServerLeave(index, 0);
            double wait = place.due - Time.timeAsDouble;
            Check(pilot, loot.CountMasks(place) == 0 && wait > loot.respawnMinMinutes * 60f - 5f && wait <= loot.respawnMaxMinutes * 60f, $"depois de pegar, o lugar só sorteia de novo em {wait / 60f:0.0} min (antes {(before - Time.timeAsDouble) / 60f:0.0})");
        }

        static IEnumerator Life(AutoPilot pilot, PlayerAgent player)
        {
            while (GroundLoot.instance == null || !GroundLoot.instance.isPopulated) yield return null;
            Calm();
            DeadzoneHorde horde = Object.FindAnyObjectByType<DeadzoneHorde>();
            if (horde != null) horde.enabled = false;
            player.vitals.godMode = false;
            bool open = FreeStand(20f, 88f, out Vector3 inside);
            Vector3 outside = Ground(Vector3.forward * (Deadzone.radius + 40f));
            Check(pilot, open, $"lugar aberto dentro da zona, exposição {Deadzone.Exposure01(inside):0.00}");
            player.motor.Teleport(outside, 0f);
            yield return Wear(player, 1f);
            Check(pilot, Mathf.Approximately(LeftOf(player), GasMask.life), $"máscara nova com {LeftOf(player):0} s");
            yield return new WaitForSeconds(3f);
            Check(pilot, Mathf.Approximately(LeftOf(player), GasMask.life), $"fora da zona não gasta: {LeftOf(player):0.0} s");
            player.motor.Teleport(inside, 0f);
            yield return new WaitForSeconds(1.5f);
            float from = LeftOf(player);
            float began = Time.time;
            yield return new WaitForSeconds(20f);
            float spent = from - LeftOf(player);
            float passedTime = Time.time - began;
            Check(pilot, Mathf.Abs(spent - passedTime) < 1.6f && player.vitals.dose01 < 0.01f, $"dentro da zona gasta {spent:0.0} s em {passedTime:0.0} s, dose {player.vitals.dose01:0.00}");
            Vector3 clean = Vector3.zero;
            foreach (Deadzone.Shelter shelter in Deadzone.shelters) if (shelter.set != null && shelter.set.cleans.Length > 0) clean = shelter.World(shelter.set.cleans[0].position) + Vector3.up * 0.15f;
            if (clean != Vector3.zero)
            {
                player.motor.Teleport(clean, 0f);
                yield return new WaitForSeconds(1f);
                from = LeftOf(player);
                yield return new WaitForSeconds(5f);
                Check(pilot, Deadzone.Clean(player.transform.position) && Mathf.Approximately(from, LeftOf(player)), $"sala limpa pausa a máscara: {from:0.0} s antes, {LeftOf(player):0.0} s depois");
                player.motor.Teleport(inside, 0f);
            }
            else pilot.Note("sem sala limpa neste mapa ainda: pausa não medida");
            InventorySave save = player.inventory.ServerCapture();
            float kept = LeftOf(player);
            player.inventory.ServerRestore(JsonUtility.FromJson<InventorySave>(JsonUtility.ToJson(save)));
            yield return null;
            Check(pilot, Mathf.Abs(LeftOf(player) - kept) < 1.1f, $"salvar e carregar guarda a vida: {kept:0.0} e {LeftOf(player):0.0} s");
            player.inventory.ServerClear();
            yield return Wear(player, 12f / GasMask.life);
            player.inventory.ServerAdd(GasMask.Used(maskItem, 1f));
            yield return null;
            float start = Time.time;
            while (TryMask(player, out _) && Time.time - start < 20f) yield return null;
            float broke = Time.time - start;
            Check(pilot, !TryMask(player, out _) && broke > 9f && broke < 14.5f, $"12 s de vida: quebrou e saiu do rosto em {broke:0.0} s");
            yield return new WaitForSeconds(1f);
            Check(pilot, !TryMask(player, out _) && player.inventory.ServerCount(maskItem) == 1, "a reserva não é vestida sozinha e a quebrada some");
            yield return new WaitForSeconds(3f);
            Check(pilot, player.vitals.dose01 > 0.3f, $"sem máscara a dose sobe: {player.vitals.dose01:0.00}");
            GasMask.TrySpare(player, out ItemLocation at);
            player.inventory.RequestUseRpc(at);
            yield return new WaitForSeconds(0.4f);
            Check(pilot, TryMask(player, out _), "uma ação no inventário veste a reserva");
            float peak = player.vitals.dose01;
            yield return new WaitForSeconds(4f);
            Check(pilot, player.vitals.dose01 < peak - 0.4f, $"com a reserva a dose baixa: {peak:0.00} para {player.vitals.dose01:0.00} em 4 s");
            Close(pilot);
        }

        static IEnumerator Shared(AutoPilot pilot, PlayerAgent player)
        {
            if (Game.isServer)
            {
                PlayerAgent guest = null;
                for (float left = 150f; left > 0f && guest == null; left -= 0.5f)
                {
                    foreach (PlayerAgent agent in Game.players) if (agent != player && agent.isIdentified) guest = agent;
                    yield return new WaitForSeconds(0.5f);
                }
                Check(pilot, guest != null, "convidado entrou");
                if (guest == null)
                {
                    Close(pilot);
                    yield break;
                }
                Calm();
                DeadzoneHorde horde = Object.FindAnyObjectByType<DeadzoneHorde>();
                if (horde != null) horde.enabled = false;
                player.vitals.godMode = true;
                FreeStand(20f, 88f, out Vector3 inside);
                guest.vitals.godMode = false;
                guest.ServerTeleport(inside, 0f);
                player.motor.Teleport(inside + Vector3.up * 0.2f + Vector3.forward * 2f, 180f);
                yield return new WaitForSeconds(3f);
                guest.inventory.ServerAdd(GasMask.Used(maskItem, 40f / GasMask.life));
                for (float until = Time.time + 12f; Time.time < until && !TryMask(guest, out _);) yield return null;
                Check(pilot, TryMask(guest, out _), "convidado vestiu a máscara pelo inventário dele");
                float start = Time.time;
                int worst = 0;
                while (TryMask(guest, out _) && Time.time - start < 60f)
                {
                    worst = Mathf.Max(worst, guest.inventory.visuals.Value.maskWear);
                    yield return null;
                }
                Check(pilot, !TryMask(guest, out _) && worst == GasMask.stages, $"máscara do convidado quebrou em {Time.time - start:0.0} s, amigos viram trinca nível {worst}");
                yield return new WaitForSeconds(12f);
                Close(pilot);
                yield break;
            }
            for (float until = Time.time + 60f; Time.time < until && !GasMask.TrySpare(player, out _) && !TryMask(player, out _);) yield return null;
            if (GasMask.TrySpare(player, out ItemLocation at)) player.inventory.RequestUseRpc(at);
            for (float until = Time.time + 5f; Time.time < until && !TryMask(player, out _);) yield return null;
            Check(pilot, TryMask(player, out _), "convidado se vê de máscara");
            float first = LeftOf(player);
            float clock = Time.time;
            yield return new WaitForSeconds(10f);
            float used = first - LeftOf(player);
            Check(pilot, Mathf.Abs(used - (Time.time - clock)) < 2.1f, $"convidado vê a vida cair {used:0.0} s em {Time.time - clock:0.0} s");
            for (float until = Time.time + 60f; Time.time < until && TryMask(player, out _);) yield return null;
            Check(pilot, !TryMask(player, out _), "convidado viu a máscara sair do rosto");
            yield return new WaitForSeconds(3f);
            Check(pilot, player.vitals.dose01 > 0.2f, $"dose do convidado sobe depois: {player.vitals.dose01:0.00}");
            Close(pilot);
        }
    }
}
