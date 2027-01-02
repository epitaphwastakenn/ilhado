using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot88SINAL
    {
        static readonly List<PieceHooks.Hook> placed = new List<PieceHooks.Hook>();
        static AutoPilot pilot;
        static PlayerAgent me;
        static int passed;
        static int failed;

        static AuroraNet net => AuroraNet.instance;

        public static void Register()
        {
            passed = 0;
            failed = 0;
            placed.Clear();
            Mode("sinal88", Alone, false);
            Mode("sinalRede88", Pair, true);
        }

        static void Mode(string flag, System.Func<IEnumerator> run, bool shared)
        {
            AutoPilot.RegisterMode(flag, (owner, player, t) =>
            {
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

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static IEnumerator Until(System.Func<bool> done, float seconds)
        {
            for (float since = Time.realtimeSinceStartup; !done() && Time.realtimeSinceStartup - since < seconds;) yield return null;
        }

        static IEnumerator End(string name)
        {
            GameInput.ClearSimulation();
            GameInput.simulatedTune = 0f;
            pilot.Note($"resultado {name}: {passed} OK, {failed} falhas");
            yield return Wait(0.5f);
            pilot.Leave();
        }

        static bool Dry(Vector3 spot)
        {
            TerrainGenerator terrain = Game.terrain;
            float height = terrain.GetHeight(spot.x, spot.z);
            return height > terrain.seaLevel + 1f && Mathf.Abs(terrain.GetHeight(spot.x + 2f, spot.z) - height) + Mathf.Abs(terrain.GetHeight(spot.x, spot.z + 2f) - height) < 1.1f;
        }

        static void Fake()
        {
            IReadOnlyList<PoiInfo> pois = Game.pois.pois;
            for (int i = 0; i < pois.Count && placed.Count < 4; i++)
            {
                if (pois[i].kind == PoiKind.DeadZone || pois[i].kind == PoiKind.BossArena || pois[i].kind == PoiKind.Military || pois[i].kind == PoiKind.Camp) continue;
                for (int k = 0; k < 12; k++)
                {
                    Vector3 spot = pois[i].position + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * (pois[i].radius + 14f);
                    if (!Dry(spot)) continue;
                    spot.y = Game.terrain.SurfaceHeight(spot.x, spot.z) + 0.4f;
                    string tag = placed.Count == 0 ? AuroraNet.centralHook : AuroraNet.relayHook;
                    PieceHooks.Add(new AbismoSet.Spot { kind = PieceHooks.prefix + tag }, spot, 0f, i);
                    for (int lamp = 0; lamp < 3; lamp++) PieceHooks.Add(new AbismoSet.Spot { kind = PieceHooks.prefix + AuroraNet.lampHook, size = new Vector3(lamp, 0f, 0f) }, spot + new Vector3(lamp * 2f - 2f, 4f, 2f), 0f, i);
                    placed.Add(new PieceHooks.Hook { tag = tag, position = spot, site = i });
                    break;
                }
            }
        }

        static IEnumerator Go(AuroraPoint point)
        {
            Vector3 stand = point.transform.position + point.transform.forward * 1.7f;
            stand.y = Mathf.Max(stand.y, Game.terrain.SurfaceHeight(stand.x, stand.z)) + 0.2f;
            if (Game.isServer) me.ServerTeleport(stand, 180f);
            else me.motor.Teleport(stand, 180f);
            yield return Wait(1.2f);
            Look(point.transform.position + Vector3.up * 0.8f);
            yield return Wait(0.5f);
        }

        static void Look(Vector3 target)
        {
            Vector3 way = target - me.eyePosition;
            me.motor.Face(Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, -Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg);
        }

        static IEnumerator Hold(System.Func<bool> done, string shot)
        {
            GameInput.SimulateHold(GameButton.Interact, true);
            GameInput.SimulatePress(GameButton.Interact);
            yield return Wait(0.6f);
            if (shot != null) pilot.Shot(shot);
            yield return Until(done, 5f);
            GameInput.SimulateHold(GameButton.Interact, false);
        }

        static IEnumerator Solve(string shot)
        {
            AuroraScreen screen = Game.ui.aurora;
            float since = Time.realtimeSinceStartup;
            int taken = 0;
            while (screen.isOpen && Time.realtimeSinceStartup - since < 20f)
            {
                AuroraDial dial = screen.current;
                float away = dial.peak - dial.at;
                GameInput.simulatedTune = dial.isDone ? 0f : Mathf.Clamp(away * 14f, -1f, 1f);
                float age = Time.realtimeSinceStartup - since;
                if (shot != null && (taken == 0 && age > 0.45f || taken == 1 && dial.strength > 0.6f || taken == 2 && dial.lock01 > 0.5f || taken == 3 && dial.isDone)) pilot.Shot(shot + taken++);
                yield return null;
            }
            GameInput.simulatedTune = 0f;
            pilot.Note($"      alinhou em {Time.realtimeSinceStartup - since:0.0} s");
        }

        static void Numbers()
        {
            float slowest = 0f;
            float total = 0f;
            int stuck = 0;
            for (int seed = 1; seed <= 400; seed++)
            {
                var dial = new AuroraDial(seed);
                float way = dial.At(0.05f) > dial.At(0.95f) ? -1f : 1f;
                float best = 0f;
                float bestAt = 0.5f;
                bool back = false;
                float age = 0f;
                for (; !dial.isDone && age < 40f; age += 1f / 60f)
                {
                    if (dial.strength > best)
                    {
                        best = dial.strength;
                        bestAt = dial.at;
                    }
                    if (best < 0.7f && (dial.at <= 0.01f || dial.at >= 0.99f)) way = -way;
                    if (best > 0.7f && dial.strength < best - 0.1f) back = true;
                    float axis = back ? Mathf.Clamp((bestAt - dial.at) * 10f, -1f, 1f) : dial.inZone ? 0f : way;
                    if (back && dial.inZone) axis = 0f;
                    dial.Step(1f / 60f, axis, 0f);
                }
                if (!dial.isDone) stuck++;
                slowest = Mathf.Max(slowest, age);
                total += age;
            }
            Check(stuck == 0, $"400 antenas com jogador simples: média {total / 400f:0.0} s, pior {slowest:0.0} s, presas {stuck}");
            var idle = new AuroraDial(9);
            for (int i = 0; i < 1200; i++) idle.Step(1f / 60f, 0f, 0f);
            Check(!idle.isDone, "parado não alinha sozinho");
            int longest = 0;
            for (int i = 0; i < AuroraNotes.count; i++)
            {
                string text = AuroraNotes.Of(i).text;
                longest = Mathf.Max(longest, text.Length);
                if (text.Contains("\u2014") || text.Contains("\u2013")) Check(false, "travessão na mensagem " + i);
            }
            Check(longest <= 130, $"{AuroraNotes.count} mensagens, a maior com {longest} letras");
        }

        static void Free()
        {
            me.vitals.godMode = true;
            if (!Game.isServer) return;
            Game.world.SkipToDay();
        }

        static IEnumerator Alone()
        {
            yield return Until(() => net != null, 5f);
            Check(net != null, "componente no estado do mundo");
            if (net == null)
            {
                yield return End("sinal");
                yield break;
            }
            Free();
            yield return Wait(1f);
            bool real = net.exists;
            pilot.Note(real ? "ganchos de verdade no mapa" : "mapa sem ganchos");
            if (!real)
            {
                Check(!net.exists && net.centralPoint == null && net.relayPoints.Count == 0 && net.state.Value.Equals(default), "sem ganchos nada acontece");
                Check(Game.save == null || Game.save.current == null || string.IsNullOrEmpty(Game.save.current.auroraState), "sem ganchos o mundo não guarda nada");
                Fake();
                yield return Wait(0.5f);
            }
            Numbers();
            Check(net.exists && net.relayCount == 3 && net.centralPoint != null, "central e três retransmissores de pé");
            if (!net.exists)
            {
                yield return End("sinal");
                yield break;
            }
            for (int i = 0; i < 3; i++) pilot.Note($"      {net.RelayName(i)} em {net.relayPoints[i].transform.position}");
            yield return Go(net.centralPoint);
            Check(ReferenceEquals(me.interactor.current, net.centralPoint) && !me.interactor.canInteract, "central recusa sem sinal: " + me.interactor.currentPrompt);
            pilot.Shot("01_central_muda");
            net.PullRpc();
            net.AlignRpc(0);
            yield return Wait(0.4f);
            Check(!net.isOn && !net.IsAligned(0), "servidor recusa alavanca e antena fora de hora");
            for (int i = 0; i < 3; i++)
            {
                int relay = i;
                AuroraPoint point = net.relayPoints[i];
                yield return Go(point);
                Check(ReferenceEquals(me.interactor.current, point) && me.interactor.canInteract, "mira pega o painel: " + me.interactor.currentPrompt);
                if (i == 0) pilot.Shot("02_rele_apagado");
                yield return Hold(() => net.IsPowered(relay) && Game.ui.aurora.isOpen, i == 0 ? "03_religando" : null);
                Check(net.IsPowered(relay) && Game.ui.aurora.isOpen, "segurar religa a energia e abre a antena");
                if (i == 1)
                {
                    Game.ui.aurora.Close();
                    yield return Wait(0.5f);
                    Check(!net.IsAligned(relay) && GameInput.gameplayEnabled, "sair no meio devolve o controle e a energia fica: " + me.interactor.currentPrompt);
                    GameInput.SimulatePress(GameButton.Interact);
                    yield return Until(() => Game.ui.aurora.isOpen, 2f);
                    Check(Game.ui.aurora.isOpen, "volta direto para a antena, sem segurar de novo");
                }
                yield return Solve(i == 0 ? "04_antena_" : null);
                yield return Until(() => net.IsAligned(relay), 2f);
                Check(net.IsAligned(relay), "antena " + (relay + 1) + " alinhada");
                yield return Wait(0.5f);
                if (i == 0) pilot.Shot("05_alinhada");
            }
            string half = net.ServerCapture();
            net.ServerReset();
            net.ServerRestore(half);
            Check(net.alignedCount == 3 && !net.isOn, "salva e carrega os três retransmissores");
            for (int i = 0; i < 3; i++) if (Game.enemies.PrefabFor(PolicePatrol.officerId) != null) Game.enemies.ServerSpawn(PolicePatrol.officerId, net.relayPoints[0].transform.position + new Vector3(i * 2f, 1f, 6f), 1f);
            yield return Go(net.centralPoint);
            yield return Hold(() => net.isOn, "06_alavanca");
            Check(net.isOn && Mathf.Abs(net.listenLeft - AuroraNet.listenSeconds) < 8f, $"alavanca liga por {net.listenLeft / 60f:0.0} min");
            yield return Wait(1.6f);
            pilot.Shot("07_no_ar");
            Check(!me.interactor.canInteract, "ligada não puxa de novo: " + me.interactor.currentPrompt);
            bool blind = Game.ui.headless;
            yield return Until(() => net.caught.Value.at > 0d && (blind || Game.ui.hud.aurora.isShown), 16f);
            Check(net.caught.Value.at > 0d && (blind || Game.ui.hud.aurora.isShown), blind ? "mensagem captada (sem tela)" : "mensagem captada na tela");
            yield return Wait(4.2f);
            pilot.Shot("08_mensagem");
            AuroraIntel intel = net.intel.Value;
            Check(intel.hasDrop, $"próxima carga prevista {AuroraNet.Soon((float)(intel.dropAt - net.clock))}, {SupplySpots.Region(intel.drop)}");
            Check(intel.sky != WeatherKind.Clear, $"clima previsto: {intel.sky} {AuroraNet.Soon((float)(intel.skyAt - net.clock))}");
            Check(net.patrols.Count > 0, $"{net.patrols.Count} patrulhas captadas");
            Game.ui.map.Open();
            yield return Wait(1.2f);
            Check(Game.ui.map.showsAurora && Game.ui.map.auroraPatrols == net.patrols.Count, "quadro e marcas no mapa");
            pilot.Shot("09_mapa");
            Game.ui.map.Close();
            string longest = null;
            int at = 0;
            for (int i = 0; i < AuroraNotes.count; i++)
            {
                string text = AuroraNotes.Write(i, intel, net.clock);
                if (longest != null && text.Length <= longest.Length) continue;
                longest = text;
                at = i;
            }
            net.ServerCatch(at);
            yield return Wait(6f);
            pilot.Shot("10_mensagem_maior");
            Game.ui.map.Open();
            yield return Wait(1f);
            pilot.Shot("11_mapa_mensagem_maior");
            Game.ui.map.Close();
            string full = net.ServerCapture();
            float left = net.listenLeft;
            net.ServerReset();
            yield return null;
            net.ServerRestore(full);
            yield return Wait(1f);
            Check(net.isOn && Mathf.Abs(net.listenLeft - left) < 4f && net.intel.Value.hasDrop && net.intel.Value.drop == intel.drop && net.intel.Value.sky == intel.sky, $"salva e carrega ligada: faltam {net.listenLeft:0} s, mesma carga e mesmo clima");
            Game.save.SaveSilently();
            yield return Wait(1f);
            Check(Game.save.current == null || !string.IsNullOrEmpty(Game.save.current.auroraState), "vai para o arquivo do mundo");
            WeatherSystem.instance.ServerHurry(0.5f);
            if (WeatherSystem.instance.isLive) WeatherSystem.instance.ServerEnd();
            yield return Until(() => WeatherSystem.instance.isLive && WeatherSystem.instance.now.Value.kind == intel.sky, 6f);
            pilot.Note($"      clima agora: {WeatherSystem.instance.now.Value.kind}, previsto {intel.sky}");
            SupplyDropSystem supply = SupplyDropSystem.instance;
            supply.ServerSetNext(SupplyDropSystem.worldDays - 0.01f);
            yield return Until(() => supply.drops.Count > 0, 6f);
            Check(supply.drops.Count > 0 && (supply.drops[0].target - intel.drop).magnitude < 3f, "a carga caiu onde a rede disse");
            yield return Wait(4f);
            Check(!net.intel.Value.hasDrop, "com a carga no ar a previsão sai do mapa");
            Game.world.SkipToNight();
            yield return Wait(3f);
            for (int i = -1; real && i < 3; i++)
            {
                Transform point = i < 0 ? net.centralPoint.transform : net.relayPoints[i].transform;
                float far = i < 0 ? 78f : 34f;
                Vector3 aim = point.position + Vector3.up * (i < 0 ? 16f : 9f);
                Vector3 from = point.position + Quaternion.Euler(0f, 35f, 0f) * Vector3.forward * far;
                from.y = Mathf.Max(Game.terrain.SurfaceHeight(from.x, from.z), point.position.y) + 8f;
                pilot.DroneShot("13_noite_" + (i < 0 ? "central" : "rele" + i), from, aim, 60f, 600f);
                yield return Wait(1f);
            }
            if (!real)
            {
                Vector3 back = net.relayPoints[0].transform.position + new Vector3(3f, 1f, 11f);
                back.y = Game.terrain.SurfaceHeight(back.x, back.z) + 0.3f;
                me.ServerTeleport(back, 180f);
                yield return Wait(2f);
                Look(net.relayPoints[0].transform.position + Vector3.up * 2.5f);
                yield return Wait(1.2f);
                pilot.Shot("12_luzes_noite");
            }
            net.ServerShorten(1.5f, 6f);
            yield return Until(() => !net.isOn && net.isResting && net.alignedCount == 0, 6f);
            Check(!net.isOn && net.isResting && net.alignedCount == 0 && net.patrols.Count == 0 && !net.intel.Value.hasDrop, "caiu sozinha e apagou tudo");
            yield return Go(net.relayPoints[2]);
            pilot.Note("      descansando: " + me.interactor.currentPrompt);
            yield return Until(() => !net.isResting, 8f);
            yield return Wait(0.4f);
            Check(me.interactor.canInteract, "depois do descanso religa: " + me.interactor.currentPrompt);
            yield return End("sinal");
        }

        static IEnumerator Pair()
        {
            yield return Until(() => net != null && Game.worldReady, 60f);
            Free();
            if (!net.exists) Fake();
            yield return Until(() => net.exists, 5f);
            if (Game.isServer) yield return Lead();
            else yield return Follow();
        }

        static PlayerAgent Guest()
        {
            for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != null && Game.players[i] != me && Game.players[i].isIdentified) return Game.players[i];
            return null;
        }

        static IEnumerator Lead()
        {
            net.ServerRestore("{\"powered\":7,\"aligned\":7}");
            for (int i = 0; i < 2; i++) Game.enemies.ServerSpawn(PolicePatrol.officerId, net.relayPoints[0].transform.position + new Vector3(i * 2f, 1f, 6f), 1f);
            net.ServerStart(600f);
            yield return Until(() => Guest() != null, 90f);
            Check(Guest() != null, "convidado entrou com a rede no ar");
            if (Guest() == null)
            {
                yield return End("rede anfitrião");
                yield break;
            }
            Guest().vitals.godMode = true;
            yield return Wait(24f);
            net.ServerShorten(0.5f, 0.5f);
            yield return Until(() => !net.isOn && !net.isResting, 6f);
            for (int i = 0; i < 3; i++)
            {
                Vector3 stand = net.relayPoints[i].transform.position + new Vector3(0f, 0.6f, 1.7f);
                Guest().ServerTeleport(stand, 180f);
                int relay = i;
                yield return Until(() => net.IsAligned(relay), 26f);
                Check(net.IsAligned(relay), "convidado religou e alinhou o " + (relay + 1));
            }
            Guest().ServerTeleport(net.centralPoint.transform.position + new Vector3(0f, 0.6f, 1.7f), 180f);
            yield return Until(() => net.isOn, 20f);
            Check(net.isOn, "convidado puxou a alavanca");
            yield return Wait(14f);
            yield return End("rede anfitrião");
        }

        static bool Near(AuroraPoint point) => (me.transform.position - point.transform.position).magnitude < 3f;

        static IEnumerator Follow()
        {
            Check(net.exists && net.relayCount == 3, "convidado tem os quatro pontos");
            yield return Wait(5f);
            Check(net.isOn && net.alignedCount == 3, $"entrou depois e a rede está no ar, faltam {net.listenLeft:0} s");
            Check(net.patrols.Count > 0 && net.intel.Value.sky != WeatherKind.Clear, $"vê {net.patrols.Count} patrulhas, clima {net.intel.Value.sky}, carga {net.intel.Value.hasDrop}");
            Game.ui.map.Open();
            yield return Wait(1.2f);
            Check(Game.ui.map.showsAurora, "quadro no mapa do convidado");
            pilot.Shot("mapa");
            Game.ui.map.Close();
            yield return Until(() => !net.isOn && !net.isResting, 60f);
            Check(!net.isOn && net.alignedCount == 0, "viu a rede cair");
            for (int i = 0; i < 3; i++)
            {
                AuroraPoint point = net.relayPoints[i];
                int relay = i;
                yield return Until(() => Near(point), 25f);
                yield return Wait(1.2f);
                Look(point.transform.position + Vector3.up * 0.8f);
                yield return Wait(0.6f);
                pilot.Note("      " + me.interactor.currentPrompt);
                yield return Hold(() => net.IsPowered(relay) && Game.ui.aurora.isOpen, null);
                yield return Solve(i == 0 ? "antena_" : null);
                yield return Until(() => net.IsAligned(relay), 3f);
                Check(net.IsAligned(relay), "alinhou o " + (relay + 1));
            }
            yield return Until(() => Near(net.centralPoint), 20f);
            yield return Wait(1.2f);
            Look(net.centralPoint.transform.position + Vector3.up * 0.8f);
            yield return Wait(0.6f);
            yield return Hold(() => net.isOn, null);
            Check(net.isOn, "ligou a central");
            yield return Until(() => Game.ui.hud.aurora.isShown, 16f);
            Check(net.caught.Value.at > 0d, "captou mensagem: " + AuroraNotes.Write(net.caught.Value.number, net.intel.Value, net.clock));
            pilot.Note($"resultado rede convidado: {passed} OK, {failed} falhas");
        }
    }
}
