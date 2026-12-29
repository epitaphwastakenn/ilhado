using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot83CIVICO
    {
        const int rolls = 20000;

        internal static void Register() => AutoPilot.RegisterMode("delegaciaTeste", (pilot, player, t) => { if (t > 4f && pilot.Once("delegaciaTeste")) pilot.StartCoroutine(Run(pilot, player)); });

        static void Check(AutoPilot pilot, bool fine, string text) => pilot.Note((fine ? "OK    " : "FALHA ") + text);

        static bool Heavy(ItemStack stack) => !stack.isEmpty && (stack.definition.rarity >= Rarity.Legendary || stack.definition.id == "c4");

        static int Count(string id)
        {
            LootTable table = Game.data.FindLoot(id);
            if (table == null) return -1;
            var rolled = new List<ItemStack>();
            int heavy = 0;
            for (int i = 0; i < rolls; i++)
            {
                rolled.Clear();
                table.Roll(rolled, 50f);
                if (rolled.Any(Heavy)) heavy++;
            }
            return heavy;
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            pilot.Once("timeout");
            player.vitals.godMode = true;
            Game.pois.TryFind(PoiKind.Town, out PoiInfo town);
            foreach (string id in Game.pois.crateSpots.Where(one => one.poiIndex == town.index).Select(one => Game.pois.CrateTableId(one)).Distinct())
            {
                int heavy = Count(id);
                bool guarded = id.Contains("police") || id.Contains("armory");
                Check(pilot, heavy == 0 || !guarded && heavy > 0, $"caixa {id}: {heavy} de {rolls} sorteios com lendária ou C4");
            }
            int common = Count("ilha_crate_armory");
            Check(pilot, common > 0, $"a tabela comum do arsenal, dos mundos antigos, continua com lendária: {common} de {rolls}");
            GroundLoot loot = GroundLoot.instance;
            int spots = 0;
            int found = 0;
            for (int i = 0; i < loot.serverSpots.Count; i++)
            {
                if (loot.serverSpots[i].poiIndex != town.index || loot.serverSpots[i].tag != LootTag.Police && loot.serverSpots[i].tag != LootTag.Armory) continue;
                spots++;
                for (int k = 0; k < 400; k++)
                {
                    loot.ServerRoll(i, 1f);
                    if (Heavy(loot.entries[i].stack)) found++;
                }
            }
            Check(pilot, spots > 0 && found == 0, $"chão da delegacia: {spots} pontos, {found} lendárias ou C4 em {spots * 400} sorteios");
            Vehicle car = Vehicle.all.FirstOrDefault(one => one.isPatrol && PolicePatrol.StationAt(one.transform.position) != null);
            Check(pilot, car != null, "viatura na garagem da delegacia");
            if (car != null)
            {
                car.ServerSetup(car.maxHealth, car.tankLiters);
                Vector3 from = car.transform.position;
                player.ServerTeleport(from + car.transform.right * 2.2f + Vector3.up * 0.3f, 0f);
                yield return new WaitForSeconds(3f);
                bool seated = player.seat.ServerEnter(car, 0);
                yield return new WaitForSeconds(1f);
                float far = 0f;
                float until = Time.time + 6f;
                while (Time.time < until)
                {
                    GameInput.simulatedMove = Vector2.up;
                    far = Mathf.Max(far, Vector3.Distance(car.transform.position, from));
                    yield return null;
                }
                GameInput.simulatedMove = Vector2.zero;
                Check(pilot, seated && far > 12f, $"dirigiu a viatura para fora: sentou={seated}, andou {far:0.0} m");
                Check(pilot, PoliceWatch.IsWanted(player.OwnerClientId), "levar a viatura chama a polícia");
            }
            pilot.Leave();
        }
    }
}
