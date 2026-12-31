using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot86PESCA
    {
        static AutoPilot pilot;
        static PlayerAgent me;
        static int passed;
        static int failed;
        static bool pull;

        static FishingSystem water => FishingSystem.instance;

        public static void Register()
        {
            passed = 0;
            failed = 0;
            pull = false;
            Mode("pescaContas86", Numbers, false);
            Mode("pesca86", Cycle, false);
            Mode("pescaPresas86", Catches, false);
            Mode("pescaTerceira86", Third, false);
            Mode("pescaRede86", Pair, true);
        }

        static void Mode(string flag, System.Func<IEnumerator> run, bool shared)
        {
            AutoPilot.RegisterMode(flag, (owner, player, t) =>
            {
                GameInput.simulatedFire = pull;
                if (t < 2f || !owner.Once(flag)) return;
                pilot = owner;
                me = player;
                owner.Once("timeout");
                owner.StartCoroutine(run());
            });
            if (shared) AutoPilot.ShareMode(flag);
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static IEnumerator End(string name)
        {
            pull = false;
            pilot.Note($"resultado {name}: {passed} OK, {failed} falhas");
            yield return Wait(0.5f);
            pilot.Leave();
        }

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static IEnumerator Until(System.Func<bool> ready, float seconds)
        {
            for (float since = Time.realtimeSinceStartup; !ready() && Time.realtimeSinceStartup - since < seconds;) yield return null;
        }

        static int Count(string id) => me.inventory.model.Count(Game.items.IndexOf(id));

        static bool Mine(out FishingLineState state) => water.TryLine(me.OwnerClientId, out state);

        static bool In(FishPhase phase) => Mine(out FishingLineState state) && state.phase == phase;

        static void Click() => GameInput.simulatedFireFrame = Time.frameCount;

        static void Look(Vector3 target)
        {
            Vector3 way = target - me.eyePosition;
            me.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
        }

        static bool FindShore(FishPlace place, int skip, out Vector3 stand, out Vector3 ahead)
        {
            TerrainGenerator terrain = Game.terrain;
            var random = new System.Random(Game.world.seed.Value + (int)place * 77);
            float reach = terrain.shape != null ? terrain.boundaryRadius : 400f;
            var found = new List<Obstacle>();
            for (int i = 0; i < 60000; i++)
            {
                stand = new Vector3((float)(random.NextDouble() * 2 - 1) * reach, 0f, (float)(random.NextDouble() * 2 - 1) * reach);
                float over = terrain.GetHeight(stand.x, stand.z) - terrain.seaLevel;
                if (over < 0.4f || over > 1.6f || Mathf.Abs(terrain.GetHeight(stand.x + 1.5f, stand.z) - terrain.GetHeight(stand.x - 1.5f, stand.z)) + Mathf.Abs(terrain.GetHeight(stand.x, stand.z + 1.5f) - terrain.GetHeight(stand.x, stand.z - 1.5f)) > 1.1f) continue;
                stand.y = terrain.SurfaceHeight(stand.x, stand.z) + 0.1f;
                for (int k = 0; k < 8; k++)
                {
                    ahead = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                    Vector3 spot = stand + ahead * 11f;
                    if (FishingSpots.DepthAt(spot) < 1.1f || FishingSpots.DepthAt(stand + ahead * 7f) < 0.6f || FishBook.PlaceAt(spot) != place) continue;
                    terrain.QueryObstacles(stand, 2.5f, found);
                    if (found.Count > 0 || Deadzone.Contains(stand, 5f) || Physics.CheckSphere(stand + Vector3.up * 1.4f, 0.8f, Layers.groundMask, QueryTriggerInteraction.Ignore)) continue;
                    spot.y = terrain.seaLevel;
                    if (!FishingSpots.Clear(stand + Vector3.up * 1.6f, spot) || skip-- > 0) continue;
                    return true;
                }
            }
            stand = ahead = default;
            return false;
        }

        static IEnumerator Numbers()
        {
            foreach (FishKind kind in FishBook.all)
            {
                ItemDefinition item = Game.items.Get(Game.items.IndexOf(kind.id));
                Check(item != null && item.mesh != null && item.icon != null, $"{kind.id}: item com malha e ícone, preço {(item != null ? item.price : 0)}");
            }
            ItemDefinition rod = Game.items.Get(Game.items.IndexOf(FishBook.rodId));
            Check(rod != null && rod.mesh != null && rod.mesh.isReadable && rod.icon != null, "vara com malha legível e ícone");
            Check(Resources.Load<GameObject>(FishingSystem.linePath) != null, "linha e boia no lugar");
            foreach (FishPlace place in new[] { FishPlace.Sea, FishPlace.Pond })
            {
                foreach (FishLand land in new[] { FishLand.Island, FishLand.Tundra, FishLand.Desert, FishLand.Cavern })
                {
                    var tally = new Dictionary<string, int>();
                    double worth = 0;
                    for (int i = 0; i < 4000; i++)
                    {
                        FishKind kind = FishBook.all[FishBook.Roll(place, land, 5f, (i + 0.5f) / 4000f)];
                        tally[kind.id] = tally.TryGetValue(kind.id, out int n) ? n + 1 : 1;
                        worth += kind.id == TreasureSystem.itemId ? 0 : Game.items.Get(Game.items.IndexOf(kind.id)).price;
                    }
                    pilot.Note($"{place} {land}: preço médio {worth / 4000:0} | " + string.Join(", ", tally.OrderByDescending(pair => pair.Value).Select(pair => $"{pair.Key} {pair.Value / 40f:0.0}%")));
                }
            }
            foreach (FishKind kind in FishBook.all)
            {
                Play(kind.power, 0.26f, true, out float won, out float seconds, out float longest);
                Play(kind.power, 0.36f, false, out float clumsy, out float slower, out _);
                float greedy = Won(kind.power, (fight, t) => true);
                float lazy = Won(kind.power, (fight, t) => false);
                Check(won > 0.95f && seconds < 30f && slower >= seconds && clumsy > 0.8f && lazy == 0f && (kind.power < 0.2f || greedy < 0.1f), $"{kind.id}: atento ganha {won:P0} em {seconds:0.0} s (pior {longest:0} s), sem mirar na zona {clumsy:P0} em {slower:0.0} s, segurar direto {greedy:P0}, não puxar {lazy:P0}");
            }
            yield return End("contas");
        }

        static void Play(float power, float delay, bool aims, out float won, out float seconds, out float longest)
        {
            int wins = 0;
            seconds = longest = 0f;
            for (int i = 0; i < 300; i++)
            {
                var fight = new FishFight(power, 8f + i % 10, i * 31 + 7);
                var seen = new Queue<bool>();
                bool pull = true;
                FightEnd end = FightEnd.None;
                for (float t = 0f; t < 180f && end == FightEnd.None; t += 0.02f)
                {
                    seen.Enqueue(fight.running && (!aims || fight.tension > 0.3f) || fight.tension > (aims ? fight.zoneCenter : 0.55f) + (pull ? 0.03f : -0.05f));
                    if (seen.Count > delay / 0.02f) pull = !seen.Dequeue();
                    end = fight.Step(0.02f, pull);
                }
                if (end != FightEnd.Landed) continue;
                wins++;
                seconds += fight.elapsed;
                longest = Mathf.Max(longest, fight.elapsed);
            }
            won = wins / 300f;
            seconds /= Mathf.Max(1, wins);
        }

        static float Won(float power, System.Func<FishFight, float, bool> hand)
        {
            int wins = 0;
            for (int i = 0; i < 200; i++)
            {
                var fight = new FishFight(power, 8f + i % 10, i * 17 + 3);
                FightEnd end = FightEnd.None;
                for (float t = 0f; t < 180f && end == FightEnd.None; t += 0.02f) end = fight.Step(0.02f, hand(fight, t));
                if (end == FightEnd.Landed) wins++;
            }
            return wins / 200f;
        }

        static IEnumerator TakeRod()
        {
            me.inventory.RequestBindHotbarRpc(3, Game.items.IndexOf(FishBook.rodId));
            yield return Wait(0.4f);
            me.inventory.RequestSelectRpc(3);
            yield return Until(() => FishingRod.Holds(me.inventory.heldItem), 3f);
            yield return Wait(0.8f);
        }

        static IEnumerator Throw()
        {
            yield return Until(() => FishingRod.prompt != null, 2f);
            Click();
            yield return Until(() => Mine(out _), 3f);
        }

        static IEnumerator Fight(float most, System.Action<float> watch = null)
        {
            pull = false;
            yield return null;
            for (float since = Time.time; In(FishPhase.Fight) && Time.time - since < most;)
            {
                FishFight fight = FishingRod.fight;
                pull = fight != null && !fight.running && fight.tension < fight.zoneCenter + (pull ? 0.03f : -0.05f);
                watch?.Invoke(Time.time - since);
                yield return null;
            }
            pull = false;
        }

        static void Side(string name, Vector3 stand, Vector3 ahead, float along, float away, float lift, float view)
        {
            Vector3 middle = stand + ahead * along;
            Vector3 eye = middle + Vector3.Cross(Vector3.up, ahead) * away;
            eye.y = Mathf.Max(Game.terrain.GetHeight(eye.x, eye.z), Game.terrain.seaLevel) + lift;
            me.model.SetFirstPersonMode(false);
            pilot.DroneShot(name, eye, middle + Vector3.up * 0.8f, view, 900f);
            me.model.SetFirstPersonMode(!me.cameraRig.isThirdPerson);
        }

        static IEnumerator Go(Vector3 stand, Vector3 ahead)
        {
            me.motor.Teleport(stand, 0f);
            yield return Wait(1.2f);
            Look(stand + ahead * 11f);
            yield return Wait(0.4f);
        }

        static IEnumerator Cycle()
        {
            Start();
            yield return Until(() => water != null, 5f);
            bool sea = FindShore(FishPlace.Sea, 0, out Vector3 stand, out Vector3 ahead);
            Check(sea, $"achou praia em {stand}");
            if (!sea)
            {
                yield return End("ciclo");
                yield break;
            }
            yield return Go(stand, ahead);
            yield return TakeRod();
            Check(FishingRod.Holds(me.inventory.heldItem), "vara na mão");
            Check(FishingRod.prompt != null && FishingRod.prompt.Contains("Lançar"), "aviso: " + FishingRod.prompt);
            pilot.Shot("01_vara_na_mao");
            Side("02_vara_de_lado", stand, ahead, 0f, 3.4f, 1.3f, 42f);
            water.forcedKind = FishBook.IndexOf("robalo");
            water.forcedWait = 3f;
            Click();
            yield return Wait(0.17f);
            pilot.Shot("03_armando");
            yield return Until(() => Mine(out _), 2f);
            yield return Wait(0.35f);
            pilot.Shot("04_boia_no_ar");
            yield return Until(() => In(FishPhase.Waiting), 3f);
            Check(In(FishPhase.Waiting), "boia na água");
            FishingLine view = water.ViewOf(me.OwnerClientId);
            yield return Wait(1.2f);
            Check(view != null && view.isVisible && Mathf.Abs(view.bobberPoint.y - Game.terrain.seaLevel) < 1.2f, $"linha à vista, boia em {(view != null ? view.bobberPoint : Vector3.zero)}");
            pilot.Shot("05_esperando");
            Side("06_esperando_lado", stand, ahead, 4.5f, 9f, 2f, 55f);
            yield return Until(() => In(FishPhase.Bite), 9f);
            Check(In(FishPhase.Bite), "mordeu, aviso: " + FishingRod.prompt);
            yield return Wait(0.15f);
            pilot.Shot("07_mordeu");
            Click();
            yield return Until(() => In(FishPhase.Fight), 2f);
            Check(In(FishPhase.Fight), "fisgou");
            int before = Count("robalo");
            bool one = false;
            bool two = false;
            bool three = false;
            float began = Time.time;
            FishFight seen = null;
            yield return Fight(60f, t =>
            {
                seen = FishingRod.fight ?? seen;
                if (!one && t > 0.8f)
                {
                    one = true;
                    pilot.Shot("08_puxando");
                }
                if (!two && t > 1.6f)
                {
                    two = true;
                    Side("09_puxando_lado", stand, ahead, 3.5f, 7f, 1.8f, 50f);
                    Side("09b_puxando_perto", stand, ahead, 0.4f, 2.6f, 1.4f, 45f);
                }
                if (!three && FishingRod.fight != null && FishingRod.fight.running)
                {
                    three = true;
                    pilot.Shot("10_peixe_correndo");
                }
            });
            yield return Wait(0.3f);
            pilot.Shot("11_peixe_no_ar");
            yield return Until(() => Count("robalo") > before, 2f);
            Check(Count("robalo") == before + 1, $"robalo no inventário depois de {Time.time - began:0.0} s de briga");
            Check(!Mine(out _) && water.lineCount == 0, "linha recolhida no fim");
            yield return Wait(1f);

            water.forcedWait = 6f;
            yield return Throw();
            yield return Until(() => In(FishPhase.Waiting), 3f);
            yield return Wait(0.8f);
            Click();
            yield return Until(() => !Mine(out _), 2f);
            Check(!Mine(out _), "clicar antes recolhe a linha");
            yield return Wait(1f);

            water.forcedWait = 0.5f;
            yield return Throw();
            yield return Until(() => In(FishPhase.Bite), 9f);
            yield return Until(() => !In(FishPhase.Bite), 4f);
            Check(In(FishPhase.Waiting), "sem clicar, o peixe vai embora e a boia continua");
            yield return Until(() => In(FishPhase.Bite), 9f);
            Click();
            yield return Until(() => In(FishPhase.Fight), 2f);
            pull = false;
            yield return Wait(0.2f);
            pull = true;
            yield return Until(() => !In(FishPhase.Fight), 12f);
            pull = false;
            Check(!Mine(out _) && Count("robalo") == before + 1, "segurar sem soltar arrebenta a linha");
            yield return Wait(1.2f);

            yield return Throw();
            yield return Until(() => In(FishPhase.Waiting), 3f);
            me.inventory.RequestSelectRpc(3);
            yield return Until(() => !Mine(out _), 2f);
            Check(!Mine(out _), "trocar de item recolhe a linha");
            yield return TakeRod();
            water.forcedWait = 20f;
            yield return Throw();
            yield return Until(() => In(FishPhase.Waiting), 3f);
            me.motor.Teleport(stand - ahead * 24f + Vector3.up * 3f, 0f);
            yield return Until(() => !Mine(out _), 3f);
            Check(!Mine(out _), "ir embora recolhe a linha");

            yield return Go(stand, ahead);
            Look(stand - ahead * 11f);
            yield return Wait(0.5f);
            Check(FishingRod.prompt == null, "de costas para a água não oferece lançar");
            yield return Go(stand, ahead);

            me.cameraRig.SetThirdPerson(true);
            water.forcedKind = FishBook.IndexOf("atum");
            water.forcedWait = 2f;
            yield return Wait(0.6f);
            Side("20_terceira_parado", stand, ahead, 0f, 2.8f, 1.2f, 45f);
            Click();
            yield return Wait(0.45f);
            Side("21_terceira_lancando", stand, ahead, 0.6f, 3.4f, 1.3f, 52f);
            yield return Until(() => In(FishPhase.Waiting), 3f);
            yield return Wait(0.8f);
            pilot.Shot("22_terceira_esperando");
            Side("23_terceira_lado", stand, ahead, 5f, 11f, 2.4f, 58f);
            yield return Until(() => In(FishPhase.Bite), 9f);
            Click();
            yield return Until(() => In(FishPhase.Fight), 2f);
            bool strained = false;
            yield return Fight(60f, t =>
            {
                if (strained || t < 1f || FishingRod.fight == null || FishingRod.fight.tension < 0.62f) return;
                strained = true;
                pilot.Shot("24_terceira_puxando");
                Side("25_terceira_puxando_perto", stand, ahead, 0.2f, 2.9f, 1.2f, 45f);
                Side("26_terceira_puxando_lado", stand, ahead, 4f, 9f, 2f, 58f);
            });
            Check(strained, "fotos da briga em terceira pessoa");
            me.cameraRig.SetThirdPerson(false);
            yield return End("ciclo");
        }

        static void Start()
        {
            me.vitals.godMode = true;
            Game.world.SkipToDay();
            if (Game.isServer) Game.world.cycleAnchor.Value -= 230d;
            me.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("mochila_viagem"), 1));
            DebugCheats.Give(me, FishBook.rodId, 1);
        }

        static IEnumerator Third()
        {
            Start();
            yield return Until(() => water != null, 5f);
            FindShore(FishPlace.Sea, 0, out Vector3 stand, out Vector3 ahead);
            yield return Go(stand, ahead);
            me.cameraRig.SetThirdPerson(true);
            yield return Wait(0.8f);
            pilot.Shot("t1_sem_vara");
            Report("sem vara");
            yield return TakeRod();
            pilot.Shot("t2_com_vara");
            water.forcedKind = FishBook.IndexOf("atum");
            water.forcedWait = 2.5f;
            yield return Throw();
            yield return Until(() => In(FishPhase.Waiting), 3f);
            yield return Wait(1f);
            pilot.Shot("t3_esperando");
            Report("esperando");
            yield return Until(() => In(FishPhase.Bite), 9f);
            Click();
            yield return Until(() => In(FishPhase.Fight), 2f);
            int taken = 0;
            yield return Fight(60f, t =>
            {
                if (t < 1f + taken * 1.6f || taken > 2) return;
                pilot.Shot("t4_puxando_" + taken++);
            });
            yield return Wait(0.25f);
            pilot.Shot("t5_peixe_no_ar");
            me.cameraRig.SetThirdPerson(false);
            yield return End("terceira");
        }

        static void Report(string when)
        {
            Transform eye = me.cameraRig.worldCamera.transform;
            pilot.Note($"camera {when}: {eye.position} giro {eye.eulerAngles} jogador {me.transform.position} visao {me.cameraRig.worldCamera.fieldOfView:0}");
        }

        static IEnumerator Catches()
        {
            Start();
            yield return Until(() => water != null, 5f);
            FindShore(FishPlace.Sea, 1, out Vector3 stand, out Vector3 ahead);
            yield return Go(stand, ahead);
            yield return TakeRod();
            foreach (string id in new[] { "atum", "peixe_ouro", "bota_velha", "metal", TreasureSystem.itemId })
            {
                if (id == TreasureSystem.itemId && Game.world.map.biome != Biome.Island) continue;
                water.forcedKind = FishBook.IndexOf(id);
                water.forcedWait = 0.3f;
                int had = Count(id);
                float at = 0f;
                for (int tries = 0; tries < 3 && Count(id) == had; tries++)
                {
                    yield return Throw();
                    yield return Until(() => In(FishPhase.Bite), 9f);
                    yield return Wait(0.2f);
                    Click();
                    yield return Until(() => In(FishPhase.Fight), 2f);
                    at = Time.time;
                    yield return Fight(75f);
                    if (id == "peixe_ouro")
                    {
                        yield return Wait(0.25f);
                        pilot.Shot("12_peixe_de_ouro");
                    }
                    yield return Until(() => Count(id) > had, 1.5f);
                    yield return Wait(1.3f);
                }
                Check(Count(id) > had, $"pescou {id} em {Time.time - at - 1.3f:0.0} s");
            }
            foreach (FishKind kind in FishBook.all) if (Count(kind.id) == 0 && kind.id != TreasureSystem.itemId) DebugCheats.Give(me, kind.id, 1);
            yield return Wait(0.6f);
            Game.ui.inventory.Open();
            yield return Wait(1f);
            pilot.Shot("13_inventario");
            Game.ui.CloseAll();
            yield return Wait(0.5f);
            foreach (string id in new[] { "atum", "baiacu", "peixe_lume" })
            {
                me.inventory.RequestBindHotbarRpc(4, Game.items.IndexOf(id));
                yield return Wait(0.4f);
                me.inventory.RequestSelectRpc(4);
                yield return Until(() => me.inventory.heldItem != null && me.inventory.heldItem.id == id, 2f);
                yield return Wait(1f);
                pilot.Shot("14_na_mao_" + id);
                me.inventory.RequestSelectRpc(4);
                yield return Wait(0.3f);
            }
            if (FindShore(FishPlace.Pond, 0, out Vector3 bank, out Vector3 inward))
            {
                yield return TakeRod();
                yield return Go(bank, inward);
                water.forcedWait = 4f;
                yield return Throw();
                yield return Until(() => In(FishPhase.Waiting), 3f);
                Check(In(FishPhase.Waiting), $"também pesca na lagoa em {bank}");
                yield return Wait(1f);
                pilot.Shot("15_lagoa");
            }
            else pilot.Note("sem lagoa aberta neste mundo");
            yield return End("presas");
        }

        static IEnumerator Pair()
        {
            me.vitals.godMode = true;
            yield return Until(() => water != null, 8f);
            if (Game.isServer)
            {
                Game.world.SkipToDay();
                water.forcedWait = 3f;
                Game.world.cycleAnchor.Value -= 230d;
                water.forcedKind = FishBook.IndexOf("atum");
                yield return Until(() => Game.players.Count > 1, 45f);
                PlayerAgent guest = Game.players.First(player => player != me);
                guest.vitals.godMode = true;
                guest.inventory.ServerAdd(new ItemStack(Game.items.IndexOf("mochila_viagem"), 1));
                DebugCheats.Give(guest, FishBook.rodId, 1);
                bool shore = FindShore(FishPlace.Sea, 0, out Vector3 stand, out Vector3 ahead);
                Check(shore, $"praia em {stand}");
                me.motor.Teleport(stand - ahead * 2f + Vector3.Cross(Vector3.up, ahead) * 4.5f + Vector3.up, 0f);
                yield return Until(() => water.lineCount > 0, 40f);
                Look(stand + ahead * 3f + Vector3.up);
                yield return Until(() => water.TryLine(guest.OwnerClientId, out FishingLineState state) && state.phase == FishPhase.Waiting, 8f);
                yield return Wait(1f);
                FishingLine view = water.ViewOf(guest.OwnerClientId);
                float apart = view != null ? Vector3.Distance(view.tipPoint, guest.eyePosition) : 99f;
                Check(view != null && view.isVisible && apart < 2.6f && Vector3.Distance(me.transform.position, guest.transform.position) < 9f, $"o host vê a linha sair da vara do convidado ({apart:0.0} m da cabeça dele)");
                pilot.Shot("host_ve_esperando");
                yield return Until(() => water.TryLine(guest.OwnerClientId, out FishingLineState state) && state.phase == FishPhase.Fight, 15f);
                yield return Wait(1.5f);
                float gap = water.TryLine(guest.OwnerClientId, out FishingLineState now) ? now.gap : 0f;
                Check(view != null && view.bendNow > 0.2f && now.strain > 0, $"o host vê a vara envergar {(view != null ? view.bendNow : 0f):0.00}, peixe a {gap:0.0} m");
                Look(guest.transform.position + ahead * 2f + Vector3.up * 1.2f);
                yield return Wait(0.3f);
                pilot.Shot("host_ve_puxando");
                Side("host_lado", stand, ahead, 2f, -5.5f, 1.8f, 50f);
                yield return Wait(1.5f);
                pilot.Shot("host_ve_puxando2");
                ushort tuna = Game.items.IndexOf("atum");
                yield return Until(() => guest.inventory.model.Count(tuna) > 0, 80f);
                Check(guest.inventory.model.Count(tuna) > 0, "o servidor entregou o atum ao convidado");
                yield return Wait(4f);
                Check(water.lineCount == 0, "nenhuma linha sobrando");
                yield return End("host");
                yield break;
            }
            yield return Until(() => Count(FishBook.rodId) > 0, 30f);
            FindShore(FishPlace.Sea, 0, out Vector3 mine, out Vector3 way);
            yield return Go(mine, way);
            yield return TakeRod();
            for (int tries = 0; tries < 3 && Count("atum") == 0; tries++)
            {
                yield return Throw();
                Check(Mine(out _), "convidado lançou");
                yield return Until(() => In(FishPhase.Bite), 14f);
                yield return Wait(0.25f);
                Click();
                yield return Until(() => In(FishPhase.Fight), 3f);
                Check(In(FishPhase.Fight), "convidado fisgou");
                yield return Fight(75f);
                yield return Until(() => Count("atum") > 0, 3f);
                yield return Wait(1f);
            }
            Check(Count("atum") == 1, "atum no inventário do convidado");
            yield return Wait(2f);
            yield return End("convidado");
        }
    }
}
