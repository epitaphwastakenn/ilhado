using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot7REGRAS
    {
        static bool running;
        static AutoPilot pilot;
        static PlayerAgent player;
        static int good;
        static int bad;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Register()
        {
            running = false;
            pilot = null;
            player = null;
            good = 0;
            bad = 0;
            Mode("reRegras", Rules);
            Mode("reAltar", Altar);
            Mode("reDuelo", Duel);
            Mode("reRede", Network);
            Mode("reVisita", Late);
            Mode("reAr", Air);
            Mode("reSalva", Keep);
            Mode("reCarrega", Reload);
            Mode("reJunta", Reunion);
            AutoPilot.ShareMode("reRede");
            AutoPilot.ShareMode("reVisita");
        }

        static void Mode(string flag, System.Func<IEnumerator> script) => AutoPilot.RegisterMode(flag, (current, agent, t) => Drive(current, agent, t, script));

        static void Drive(AutoPilot current, PlayerAgent agent, float t, System.Func<IEnumerator> script)
        {
            if (t < 2f || running) return;
            running = true;
            pilot = current;
            player = agent;
            pilot.Once("timeout");
            current.StartCoroutine(Whole(script()));
        }

        static IEnumerator Whole(IEnumerator script)
        {
            yield return script;
            GameInput.simulatedMove = Vector2.zero;
            pilot.Note($"REGRAS total: {good} OK, {bad} FALHA");
            yield return new WaitForSeconds(1f);
            pilot.Leave();
        }

        static void Check(bool condition, string text)
        {
            if (condition) good++;
            else bad++;
            pilot.Note((condition ? "OK " : "FALHA ") + text);
        }

        static IEnumerator Go(Vector3 point, float yaw = 0f)
        {
            point.y = Game.terrain.GetHeight(point.x, point.z) + 0.2f;
            player.ServerTeleport(point, yaw);
            yield return new WaitForSeconds(0.7f);
        }

        static IEnumerator Photo(string name)
        {
            pilot.Shot(name);
            yield return new WaitForSeconds(0.5f);
        }

        static void Shops()
        {
            foreach (ShopCatalog shop in Game.data.shops)
            {
                string guns = string.Empty;
                foreach (ShopEntry entry in shop.entries) if (entry.item.weapon != null && entry.item.weapon.isGun && entry.item.rarity == Rarity.Legendary) guns += entry.item.id + " ";
                Check(guns.Length == 0, shop.id + ": nenhuma arma lendária à venda " + guns);
                bool ammo = shop.Sells(Game.items.Find("celula_trilho")) && shop.Sells(Game.items.Find("foguete")) && shop.Sells(Game.items.Find("combustivel"));
                Check(ammo && shop.Sells(Game.items.Find(AirstrikeSystem.itemId)) && shop.Sells(Game.items.Find(OrbitalSystem.itemId)), shop.id + ": munição especial, ataque aéreo e canhão orbital continuam");
                ItemDefinition rail = Game.items.Find("railgun");
                Check(!shop.Sells(rail) && shop.Buys(rail) && shop.SellValue(rail, 1, 0.4f) == 3800, shop.id + ": railgun achada ainda pode ser vendida");
            }
        }

        static IEnumerator Slots()
        {
            foreach (string id in new[] { "smg", "smg_militar" })
            {
                ItemDefinition gun = Game.items.Find(id);
                ushort index = Game.items.IndexOf(gun);
                player.inventory.ServerClear();
                yield return null;
                player.inventory.ServerAdd(Game.items.Create(id, 1));
                yield return new WaitForSeconds(0.3f);
                InventoryModel model = player.inventory.model;
                Check(model.Equipped(EquipSlot.Secondary).item == index && model.Equipped(EquipSlot.Primary).isEmpty, id + " pega do chão vai para a secundária");
                Check(InventoryModel.CanUseKey(gun, 2, out string reason) && InventoryModel.CanEquip(gun, EquipSlot.Primary) && InventoryRules.IsSecondaryItem(gun), id + " aceita nos dois espaços e listada como secundária");
            }
        }

        static IEnumerator Relief()
        {
            PlayerVitals vitals = player.vitals;
            vitals.godMode = false;
            ItemDefinition pill = Game.items.Find("analgesico");
            yield return new WaitForSeconds(5f);
            vitals.health.Value = 60f;
            vitals.ServerBreakLeg(30f);
            yield return new WaitForSeconds(0.5f);
            Check(vitals.isLegBroken && player.motor.isLimping, "perna quebrada manca");
            yield return Photo("perna_quebrada");
            vitals.ServerConsume(pill);
            yield return new WaitForSeconds(0.6f);
            Check(Mathf.Abs(vitals.health.Value - 60f) < 1f && vitals.temporaryHealth.Value > 38f, $"analgésico não cura ({vitals.health.Value:0}) e dá {vitals.temporaryHealth.Value:0.0} de vida temporária");
            Check(vitals.isLegBroken && !player.motor.isLimping, "perna continua quebrada, mas sem mancar");
            yield return Photo("analgesico");
            float before = vitals.temporaryHealth.Value;
            DamageSystem.Apply(vitals, new DamageInfo(20f, player.transform.position, Vector3.forward, DamageSource.Radiation));
            Check(Mathf.Abs(vitals.health.Value - 60f) < 1f && Mathf.Abs(before - 20f - vitals.temporaryHealth.Value) < 0.6f, $"dano come a temporária primeiro: {before:0.0} para {vitals.temporaryHealth.Value:0.0}");
            DamageSystem.Apply(vitals, new DamageInfo(30f, player.transform.position, Vector3.forward, DamageSource.Radiation));
            Check(vitals.temporaryHealth.Value <= 0f && vitals.health.Value < 51f && vitals.health.Value > 45f, $"o que sobra vai na vida: {vitals.health.Value:0}");
            vitals.health.Value = 100f;
            vitals.ServerConsume(pill);
            float started = Time.time;
            float real = Time.realtimeSinceStartup;
            yield return new WaitForSeconds(1f);
            yield return Photo("vida_cheia_mais_temporaria");
            while (vitals.isNumb) yield return null;
            Check(Time.realtimeSinceStartup - real > 14f && Time.realtimeSinceStartup - real < 16f && player.motor.isLimping, $"efeito dura {Time.realtimeSinceStartup - real:0.0} s e a perna volta a mancar");
            yield return Photo("dor_voltou");
            Time.timeScale = 4f;
            while (vitals.temporaryHealth.Value > 0f && Time.time - started < 80f) yield return null;
            Time.timeScale = 1f;
            Check(Time.time - started > 52f && Time.time - started < 66f && vitals.health.Value > 99f, $"vida temporária some em {Time.time - started:0} s");
        }

        static IEnumerator FirstBoss()
        {
            player.vitals.godMode = true;
            for (int i = 0; i < 3; i++)
            {
                Game.bosses.SpawnBossNow();
                yield return new WaitForSeconds(1f);
                BossBase boss = Game.bosses.activeBoss;
                float wanted = i == 0 ? 0.5f : i == 1 ? 1f : 1.4f;
                Check(boss != null && Mathf.Abs(boss.maxHealthValue.Value / boss.baseHealth - wanted) < 0.01f, $"chefe {i + 1}: vida x{(boss != null ? boss.maxHealthValue.Value / boss.baseHealth : 0f):0.00}");
            }
        }

        static IEnumerator Rules()
        {
            Shops();
            yield return Slots();
            yield return Relief();
            yield return FirstBoss();
        }

        static List<Enemy> Giants()
        {
            var found = new List<Enemy>();
            IReadOnlyList<Enemy> list = Game.enemies.active;
            for (int i = 0; i < list.Count; i++) if (list[i] != null && list[i].isAlive && list[i].isChampion) found.Add(list[i]);
            return found;
        }

        static IEnumerator Summon(ChallengeAltar altar)
        {
            AltarSystem.instance.forcedRoll = 0.5f;
            yield return Go(altar.transform.position + altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward * 3f);
            altar.holdForTest = true;
            altar.Interact(player);
            yield return new WaitForSeconds(ChallengeAltar.holdSeconds + 0.4f);
            altar.holdForTest = false;
        }

        static DamageInfo Shot(Enemy target, float amount) => new DamageInfo(amount, target.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);

        static IEnumerator Altar()
        {
            PlayerVitals vitals = player.vitals;
            vitals.godMode = true;
            ChallengeAltar altar = ChallengeAltar.all[0];
            Vector3 middle = altar.transform.position;
            Vector3 side = altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward;
            yield return Go(middle + side * 4f, Mathf.Atan2(-side.x, -side.z) * Mathf.Rad2Deg);
            yield return new WaitForSeconds(1.5f);
            pilot.Note("aviso: " + altar.GetPrompt(player));
            yield return Photo("aviso_antes");
            pilot.DroneShot("circulo_antes", middle + new Vector3(30f, 26f, -44f), middle, 62f, 900f);
            yield return new WaitForSeconds(0.5f);
            yield return Summon(altar);
            yield return new WaitForSeconds(altar.summonTime + 1f);
            List<Enemy> three = Giants();
            Check(three.Count == 3 && altar.phase == AltarState.Active, $"{altar.guardianId}: {three.Count} gigantes, vida {three[0].healthMax.Value:0}, dano x{three[0].championPower:0.0}");
            pilot.DroneShot("luta", middle + new Vector3(26f, 18f, -34f), middle, 62f, 900f);
            yield return new WaitForSeconds(0.5f);
            yield return Go(middle + side * 24f);
            float limit = Time.time + 25f;
            Enemy leaper = null;
            while (leaper == null && Time.time < limit)
            {
                leaper = three.Find(one => one != null && one.isLeaping);
                yield return null;
            }
            while (GameObject.Find("Raio1") == null && Time.time < limit) yield return null;
            pilot.DroneShot("raio", middle + new Vector3(30f, 20f, -30f), middle, 62f, 900f);
            if (BossFx.canRender) Check(GameObject.Find("Raio1") != null, "cristais disparam raios em quem está longe");
            Check(leaper != null, "gigante salta em cima de quem foge");
            if (leaper != null)
            {
                Vector3 feet = player.transform.position;
                pilot.DroneShot("salto", feet + new Vector3(11f, 6f, -13f), feet + Vector3.up * 2f, 62f, 900f);
                while (leaper.isLeaping) yield return null;
                pilot.DroneShot("pouso", feet + new Vector3(11f, 6f, -13f), feet + Vector3.up * 1f, 62f, 900f);
                yield return new WaitForSeconds(0.3f);
                Check(Mathf.Abs(leaper.transform.position.y - EnemyManager.GroundAt(leaper.transform.position).y) < 1.2f, "pousa no chão");
            }
            yield return Go(middle + side * (ChallengeAltar.arenaRadius + 12f));
            Enemy first = three[0];
            float before = first.health.Value;
            DamageSystem.Apply(first, Shot(first, 200f));
            Check(Mathf.Approximately(first.health.Value, before), "tiro de fora do círculo não fere");
            yield return new WaitForSeconds(0.4f);
            yield return Photo("fora_do_circulo");
            first.health.Value = first.healthMax.Value * 0.4f;
            yield return new WaitForSeconds(13f);
            Check(first.health01 > 0.6f, $"sem ninguém dentro ele se cura: {first.health01 * 100f:0}%");
            float strayed = 0f;
            foreach (Enemy one in Giants()) strayed = Mathf.Max(strayed, BossBase.PlanarDistance(one.transform.position, middle));
            Check(strayed < ChallengeAltar.arenaRadius + 9f, $"gigantes ficam na área: o mais longe a {strayed:0} m");
            yield return Go(middle + side * 14f);
            before = first.health.Value;
            DamageSystem.Apply(first, Shot(first, 50f));
            Check(first.health.Value < before - 40f, "de dentro fere");
            int crowd = Game.enemies.aliveCount;
            DamageSystem.Apply(first, Shot(first, 99999f));
            yield return new WaitForSeconds(1.2f);
            Check(Giants().TrueForAll(one => one.rage == 1) && Giants().Count == 2, "quando um cai, os outros enfurecem");
            Check(Game.enemies.aliveCount > crowd, $"lacaios chegam: {crowd} para {Game.enemies.aliveCount}");
            pilot.DroneShot("furia", middle + new Vector3(18f, 11f, -24f), middle, 62f, 900f);
            yield return new WaitForSeconds(0.5f);
            foreach (Enemy one in Giants())
            {
                DamageSystem.Apply(one, Shot(one, 99999f));
                yield return new WaitForSeconds(0.5f);
            }
            yield return new WaitForSeconds(1f);
            Check(altar.phase == AltarState.Cooling, "vitória apaga o altar");
            ChallengeAltar second = ChallengeAltar.all[1];
            yield return Summon(second);
            yield return new WaitForSeconds(second.summonTime + 1f);
            yield return Go(second.transform.position + side * 80f);
            yield return new WaitForSeconds(49f);
            Check(second.phase == AltarState.Idle && Giants().Count == 0, "abandonado: gigantes somem em 45 s");
        }

        static IEnumerator Duel()
        {
            float armour = 0f;
            string[] ids = AltarSystem.GuardiansOf(Game.world.map.biome);
            for (int i = 0; i < Mathf.Min(ids.Length, ChallengeAltar.all.Count); i++)
            {
                ChallengeAltar altar = ChallengeAltar.all[i];
                PlayerVitals vitals = player.vitals;
                vitals.godMode = true;
                if (!player.isAlive) vitals.ServerReviveFull();
                yield return Summon(altar);
                yield return new WaitForSeconds(altar.summonTime + 0.3f);
                Vector3 middle = altar.transform.position;
                yield return Go(middle + altar.transform.forward * 18f);
                if (i == 0)
                {
                    player.inventory.ServerClear();
                    foreach (string id in new[] { "colete_tatico", "capacete" }) if (Game.items.Find(id) != null) player.inventory.ServerAdd(Game.items.Create(id, 1));
                    yield return new WaitForSeconds(0.4f);
                    armour = player.stats.Get(StatId.DamageReductionPercent);
                }
                vitals.ServerReviveFull();
                yield return new WaitForSeconds(5.2f);
                vitals.health.Value = vitals.maxHealth;
                vitals.godMode = false;
                float started = Time.time;
                float taken = 0f;
                float last = vitals.health.Value;
                float firstDeath = -1f;
                float reload = 0f;
                float fire = 0f;
                int rounds = 30;
                Time.timeScale = 2f;
                while (Time.time - started < 120f && altar.phase == AltarState.Active)
                {
                    float dt = Time.deltaTime;
                    if (vitals.health.Value < last) taken += last - vitals.health.Value;
                    if (firstDeath < 0f && taken >= vitals.maxHealth) firstDeath = Time.time - started;
                    if (vitals.health.Value < 60f) vitals.health.Value = vitals.maxHealth;
                    last = vitals.health.Value;
                    Vector3 offset = player.transform.position - middle;
                    offset.y = 0f;
                    Vector3 wish = Vector3.Cross(Vector3.up, offset.normalized) + offset.normalized * Mathf.Clamp((20f - offset.magnitude) * 0.15f, -1f, 1f);
                    player.motor.AddRecoil(0f, Mathf.DeltaAngle(player.motor.yaw, Mathf.Atan2(wish.x, wish.z) * Mathf.Rad2Deg));
                    GameInput.simulatedMove = Vector2.up;
                    reload -= dt;
                    fire -= dt;
                    List<Enemy> giants = Giants();
                    if (reload <= 0f && fire <= 0f && giants.Count > 0)
                    {
                        fire = 1f / 9f;
                        if (Random.value < 0.6f) DamageSystem.Apply(giants[0], Shot(giants[0], 28f));
                        if (--rounds <= 0)
                        {
                            rounds = 30;
                            reload = 2.6f;
                        }
                    }
                    yield return null;
                }
                Time.timeScale = 1f;
                GameInput.simulatedMove = Vector2.zero;
                vitals.godMode = true;
                string end = altar.phase == AltarState.Active ? "não venceu em 120 s" : $"venceu em {Time.time - started:0} s";
                pilot.Note($"{altar.guardianId}: correndo em volta com fuzil e proteção {armour:0}%, {end}; tomou {taken:0} de dano, primeira morte aos {(firstDeath < 0f ? "nunca" : firstDeath.ToString("0") + " s")}");
                foreach (Enemy one in Giants()) one.ServerVanish();
                yield return new WaitForSeconds(2f);
            }
        }

        static PlayerAgent Other()
        {
            foreach (PlayerAgent one in Game.players) if (one != null && one != player && one.IsSpawned && one.isIdentified) return one;
            return null;
        }

        static IEnumerator Network()
        {
            while (Other() == null) yield return null;
            PlayerAgent other = Other();
            player.vitals.godMode = true;
            yield return new WaitForSeconds(3f);
            if (!Game.isHost)
            {
                yield return Visitor(other);
                yield break;
            }
            Vector3 spot = ChallengeAltar.all[0].transform.position + ChallengeAltar.all[0].transform.forward * 16f;
            spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 0.2f;
            other.vitals.godMode = true;
            player.ServerTeleport(spot, 0f);
            other.ServerTeleport(spot + Vector3.forward * 7f, 180f);
            yield return new WaitForSeconds(14f);
            Check(!Game.ui.hud.nameplates.Shows(other), "anfitrião não vê nome de estranho a 7 m");
            Game.groups.RequestInviteRpc(other.OwnerClientId);
            float limit = Time.time + 12f;
            while (!Game.groups.AreAllies(player, other) && Time.time < limit) yield return null;
            Check(Game.groups.AreAllies(player, other), "convite pela lista funciona");
            yield return new WaitForSeconds(2f);
            other.vitals.health.Value = 60f;
            other.vitals.ServerBreakLeg(30f);
            yield return new WaitForSeconds(0.4f);
            other.vitals.ServerConsume(Game.items.Find("analgesico"));
            yield return new WaitForSeconds(4f);
            AltarSystem.instance.forcedRoll = 0.5f;
            AltarSystem.instance.ServerActivate(ChallengeAltar.all[0], player);
            yield return new WaitForSeconds(6f);
            List<Enemy> three = Giants();
            float alone = Enemy.ChampionHealth(three[0].maxHealth, 1);
            Check(three.Count == 3 && Mathf.Abs(three[0].healthMax.Value / alone - 1.5f) < 0.01f, $"dois jogadores: vida dos gigantes x{three[0].healthMax.Value / alone:0.00}");
            yield return new WaitForSeconds(14f);
        }

        static IEnumerator Visitor(PlayerAgent host)
        {
            yield return new WaitForSeconds(9f);
            Check(!Game.ui.hud.nameplates.Shows(host), "visitante não vê nome de estranho a 7 m");
            yield return Photo("visitante_estranho");
            float limit = Time.time + 15f;
            while (Game.ui.hud.groupHints.shownInvite.Length == 0 && Time.time < limit) yield return null;
            Check(Game.ui.hud.groupHints.shownInvite.Contains("te convidou"), "convite aparece: " + Game.ui.hud.groupHints.shownInvite);
            GroupKeys.Simulate(true);
            yield return new WaitForSeconds(1.2f);
            Check(Game.ui.hud.nameplates.Shows(host), "aliado tem nome");
            limit = Time.time + 12f;
            while (!player.vitals.isNumb && Time.time < limit) yield return null;
            yield return new WaitForSeconds(0.5f);
            Check(player.vitals.temporaryHealth.Value > 35f && player.vitals.isLegBroken && !player.motor.isLimping, $"visitante recebe {player.vitals.temporaryHealth.Value:0} de vida temporária e anda sem mancar");
            yield return Photo("visitante_analgesico");
            limit = Time.time + 20f;
            while (Giants().Count < 3 && Time.time < limit) yield return null;
            limit = Time.time + 12f;
            bool jumped = false;
            while (Time.time < limit && !jumped)
            {
                foreach (Enemy one in Giants()) jumped |= one.transform.position.y - EnemyManager.GroundAt(one.transform.position).y > 2f;
                yield return null;
            }
            Check(Giants().Count == 3, "visitante vê os gigantes; salto visto: " + jumped);
            yield return Photo("visitante_luta");
        }

        static ChallengeAltar AltarOf(string guardian)
        {
            foreach (ChallengeAltar one in ChallengeAltar.all) if (one.guardianId == guardian) return one;
            return ChallengeAltar.all[0];
        }

        static void LookAt(Vector3 point)
        {
            Vector3 way = point - player.eyePosition;
            player.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
        }

        static IEnumerator Air()
        {
            player.vitals.godMode = true;
            ChallengeAltar altar = AltarOf("assombracao");
            pilot.Note($"{ChallengeAltar.all.Count} altares; luta com {altar.guardianId}");
            Vector3 middle = altar.transform.position;
            Vector3 side = altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward;
            yield return Summon(altar);
            yield return Go(middle + side * 27f);
            yield return new WaitForSeconds(1.6f);
            LookAt(middle + Vector3.up * 2f);
            yield return Photo("invocacao_dia");
            yield return new WaitForSeconds(2.4f);
            LookAt(middle + Vector3.up * 2f);
            yield return Photo("gigantes_longe_dia");
            Game.world.SkipToNight();
            yield return new WaitForSeconds(5f);
            LookAt(Giants()[0].center);
            yield return Photo("luta_noite_primeira");
            GameInput.SimulatePress(GameButton.Perspective);
            float limit = Time.time + 14f;
            Enemy leaper = null;
            while (leaper == null && Time.time < limit)
            {
                leaper = Giants().Find(one => one.isLeaping);
                yield return null;
            }
            if (leaper != null) LookAt(leaper.center);
            yield return Photo("salto_noite_terceira");
            limit = Time.time + 8f;
            while (GameObject.Find("Raio1") == null && Time.time < limit) yield return null;
            LookAt(middle + Vector3.up * 3f);
            yield return Photo("raio_noite_terceira");
            GameInput.SimulatePress(GameButton.Perspective);
            Enemy first = Giants()[0];
            Vehicle heli = VehicleSystem.instance.Spawn("helicoptero", middle + side * 18f + Vector3.up * 14f, Quaternion.identity, Swatch.ClothRed);
            heli.ServerSetup(heli.maxHealth, heli.tankLiters);
            heli.GetComponent<Rigidbody>().isKinematic = true;
            yield return null;
            player.seat.ServerEnter(heli, 0);
            yield return new WaitForSeconds(0.5f);
            float whole = heli.health.Value;
            yield return new WaitForSeconds(11f);
            Check(player.seat.isSeated && heli.health.Value < whole - 80f, $"helicóptero parado no círculo leva raio: {whole:0} para {heli.health.Value:0}");
            heli.transform.position += Vector3.up * 24f;
            heli.GetComponent<Rigidbody>().position = heli.transform.position;
            yield return new WaitForSeconds(1f);
            float before = first.health.Value;
            DamageSystem.Apply(first, Shot(first, 100f));
            Check(first.health.Value >= before, $"de muito alto não fere: {player.transform.position.y - middle.y:0} m acima");
            player.seat.ServerLeaveTo(middle + side * 12f + Vector3.up, 0f);
            heli.NetworkObject.Despawn(true);
        }

        static IEnumerator Keep()
        {
            PlayerVitals vitals = player.vitals;
            vitals.godMode = true;
            ItemDefinition gun = Game.items.Find("smg");
            player.inventory.ServerClear();
            yield return null;
            player.inventory.model.equipment[(int)EquipSlot.Primary] = Game.items.Create("smg", 1);
            player.inventory.ServerRestore(player.inventory.ServerCapture());
            ChallengeAltar altar = ChallengeAltar.all[0];
            yield return Summon(altar);
            yield return new WaitForSeconds(altar.summonTime + 1f);
            DamageSystem.Apply(Giants()[0], Shot(Giants()[0], 99999f));
            yield return new WaitForSeconds(1f);
            vitals.ServerBreakLeg(30f);
            vitals.ServerRelieve(40f, 15f);
            yield return new WaitForSeconds(3f);
            Check(Game.save.SaveSilently(), "salvou no meio do desafio");
            pilot.Note($"MUNDO={Game.save.currentWorldName} temporaria={vitals.temporaryHealth.Value:0.0} dor={vitals.numbRemaining:0.0}");
        }

        static Vehicle Locked(string kind)
        {
            for (int i = 0; i < Vehicle.all.Count; i++) if (Vehicle.all[i].kind == kind && Vehicle.all[i].isLocked) return Vehicle.all[i];
            return null;
        }

        static IEnumerator Reunion()
        {
            player.vitals.godMode = true;
            int shut = 0;
            int mine = 0;
            for (int i = 0; i < Vehicle.all.Count; i++)
            {
                if (!Vehicle.all[i].isLocked) continue;
                shut++;
                if (Vehicle.all[i].IsAllowed(player)) mine++;
            }
            Check(shut > 0 && mine == shut, $"{player.displayName} abre {mine} de {shut} veículos trancados");
            Vehicle truck = Locked("picape");
            var crane = (VehicleHeliCarga)Nearest("heli_carga", truck.transform.position);
            StructurePiece roof = null;
            foreach (StructurePiece piece in Object.FindObjectsByType<StructurePiece>(FindObjectsInactive.Exclude)) if (piece.pieceId == "fundacao_metal") roof = piece;
            Vector3 above = roof.transform.position + Vector3.up * 24f;
            crane.body.isKinematic = true;
            crane.transform.SetPositionAndRotation(above, Quaternion.identity);
            truck.Wake();
            truck.transform.position = above + Vector3.down * 9f;
            Physics.SyncTransforms();
            Check(crane.ServerCatch(truck), "helicóptero de carga pega a picape trancada");
            float limit = Time.time + 4f;
            while (Time.time < limit)
            {
                crane.body.isKinematic = true;
                crane.transform.position = above;
                yield return null;
            }
            Vector3 kept = truck.SavePosition();
            Physics.Raycast(kept + Vector3.up * 3f, Vector3.down, out RaycastHit under, 60f, Layers.structureMask, QueryTriggerInteraction.Ignore);
            Check(truck.isTowed && truck.transform.position.y > kept.y + 3f && (under.collider == null || kept.y >= under.point.y), $"pendurada a {truck.transform.position.y - kept.y:0.0} m, guardada em {kept.y:0.0} com construção em {(under.collider != null ? under.point.y : 0f):0.0}");
            crane.ServerRelease(false);
            float top = 0f;
            float ground = Game.terrain.GetHeight(Tornado.foot.x, Tornado.foot.z);
            truck.Wake();
            truck.transform.position = new Vector3(Tornado.foot.x, ground + 1.5f, Tornado.foot.z);
            truck.body.position = truck.transform.position;
            if (!truck.body.isKinematic) truck.body.linearVelocity = Vector3.zero;
            yield return new WaitForSeconds(0.4f);
            limit = Time.time + 8f;
            while (Time.time < limit && top < 5f)
            {
                yield return null;
                Vector3 place = truck.transform.position;
                top = place.y - Mathf.Max(Game.terrain.GetHeight(place.x, place.z), Game.terrain.seaLevel);
            }
            kept = truck.SavePosition();
            float rest = kept.y - Mathf.Max(Game.terrain.GetHeight(kept.x, kept.z), Game.terrain.seaLevel - 0.4f);
            Check(Tornado.isLive && top >= 4f && rest < 0.6f, $"tornado ligado={Tornado.isLive}, picape a {top:0.0} m do chão, guardada a {rest:0.0} m");
            Check(Game.save.SaveSilently(), "salvou");
        }

        static Vehicle Nearest(string kind, Vector3 point)
        {
            Vehicle best = null;
            for (int i = 0; i < Vehicle.all.Count; i++)
            {
                Vehicle one = Vehicle.all[i];
                if (one.kind == kind && one.isRunnable && (best == null || (one.transform.position - point).sqrMagnitude < (best.transform.position - point).sqrMagnitude)) best = one;
            }
            return best;
        }

        static IEnumerator Reload()
        {
            PlayerVitals vitals = player.vitals;
            float start = vitals.temporaryHealth.Value;
            Check(start > 28f && start < 40f, $"vida temporária volta do save: {start:0.0}");
            Check(player.inventory.model.Equipped(EquipSlot.Primary).item == Game.items.IndexOf(Game.items.Find("smg")), "submetralhadora antiga continua no espaço primário");
            ChallengeAltar altar = ChallengeAltar.all[0];
            Check(altar.phase == AltarState.Cooling && altar.readyDay.Value == Game.world.day.Value + AltarSystem.cooldownDays && Giants().Count == 0, "altar com gigante morto volta apagado por " + (altar.readyDay.Value - Game.world.day.Value) + " dias");
            yield return new WaitForSeconds(9f);
            float lost = start - vitals.temporaryHealth.Value;
            Check(lost > 4.5f && lost < 8f, $"continua sumindo no mesmo ritmo: {lost:0.0} em 9 s");
        }

        static IEnumerator Late()
        {
            player.vitals.godMode = true;
            if (Game.isHost)
            {
                ChallengeAltar altar = ChallengeAltar.all[0];
                yield return Summon(altar);
                yield return Go(altar.transform.position + altar.transform.forward * 14f);
                yield return new WaitForSeconds(4f);
                DamageSystem.Apply(Giants()[0], Shot(Giants()[0], 99999f));
                while (Other() == null) yield return null;
                PlayerAgent other = Other();
                other.vitals.godMode = true;
                yield return new WaitForSeconds(2f);
                Vector3 spot = altar.transform.position + altar.transform.forward * 22f;
                spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 0.2f;
                other.ServerTeleport(spot, altar.transform.eulerAngles.y + 180f);
                yield return new WaitForSeconds(24f);
                yield break;
            }
            float limit = Time.time + 20f;
            while (Giants().Count < 2 && Time.time < limit) yield return null;
            yield return new WaitForSeconds(5f);
            List<Enemy> giants = Giants();
            Check(giants.Count == 2 && giants.TrueForAll(one => one.rage == 1 && one.bodyScale > 1.5f), $"quem entra depois vê {giants.Count} gigantes grandes e enfurecidos");
            ChallengeAltar fight = ChallengeAltar.all[0];
            foreach (ChallengeAltar one in ChallengeAltar.all) if (one.phase == AltarState.Active) fight = one;
            LookAt(fight.transform.position + Vector3.up * 3f);
            yield return Photo("tarde_primeira");
            limit = Time.time + 10f;
            while (GameObject.Find("Raio1") == null && GameObject.Find("Raio2") == null && GameObject.Find("Raio0") == null && Time.time < limit) yield return null;
            Check(Time.time < limit, "raio aparece para quem entrou depois");
            LookAt(fight.transform.position + Vector3.up * 3f);
            yield return Photo("tarde_raio");
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(1.5f);
            yield return Photo("tarde_terceira");
        }
    }
}
