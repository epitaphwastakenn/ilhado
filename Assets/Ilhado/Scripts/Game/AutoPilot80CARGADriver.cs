using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80CARGA
    {
        static IEnumerator Generate(MapDefinition map, int seed, int age)
        {
            Game.terrain.GenerateWorld(map, seed, age);
            yield return null;
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern System.IntPtr GetCurrentThread();

        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool QueryThreadCycleTime(System.IntPtr thread, out ulong cycles);

        static double cyclesPerMillisecond;

        static ulong Cycles()
        {
            QueryThreadCycleTime(GetCurrentThread(), out ulong cycles);
            return cycles;
        }

        static void Calibrate()
        {
            double best = 0d;
            for (int round = 0; round < 12; round++)
            {
                var clock = System.Diagnostics.Stopwatch.StartNew();
                ulong start = Cycles();
                while (clock.Elapsed.TotalMilliseconds < 4d) { }
                best = System.Math.Max(best, (Cycles() - start) / clock.Elapsed.TotalMilliseconds);
            }
            cyclesPerMillisecond = best;
            LoadRun.meter = () => Cycles() / cyclesPerMillisecond;
        }

        public static bool Watch(AutoPilot pilot)
        {
            if (Has("-cargaCpu")) Calibrate();
            if (Has("-cargaFotos")) pilot.StartCoroutine(Photos(pilot));
            if (Has("-cargaPerfil")) pilot.StartCoroutine(Costs(pilot));
            if (Has("-cargaFatias")) pilot.StartCoroutine(Slices(pilot));
            else if (Has("-cargaCancela")) pilot.StartCoroutine(Cancels(pilot));
            else return false;
            pilot.Once("timeout");
            return true;
        }

        static readonly string[] costs = { "PlayerLoop", "Physics.Simulate", "Physics.Processing", "FixedUpdate.PhysicsFixedUpdate", "Update.ScriptRunBehaviourUpdate", "PreLateUpdate.ScriptRunBehaviourLateUpdate", "PostLateUpdate.PlayerUpdateCanvases", "PostLateUpdate.FinishFrameRendering", "PostLateUpdate.PlayerSendFrameComplete", "PostLateUpdate.UpdateAllRenderers", "PostLateUpdate.PresentAfterDraw", "Gfx.WaitForPresentOnGfxThread", "Gfx.WaitForGfxCommandsFromMainThread", "Initialization.AsyncUploadTimeSlicedUpdate", "EarlyUpdate.UpdatePreloading", "GC.Collect", "GarbageCollector.CollectIncremental", "WaitForTargetFPS", "UpdateRendererBoundingVolumes", "Physics.UpdateBodies", "Physics.SyncTransforms", "Camera.Render", "Destroy", "PreUpdate.PhysicsUpdate", "TimeUpdate.WaitForLastPresentationAndUpdateTime" };

        static IEnumerator Costs(AutoPilot pilot)
        {
            foreach (bool opening in new[] { false, true })
            {
                while (WorldLoader.instance == null || !WorldLoader.instance.isRunning || WorldLoader.instance.isOpening != opening) yield return null;
                var recorders = new Unity.Profiling.ProfilerRecorder[costs.Length];
                var sums = new double[costs.Length];
                var tops = new double[costs.Length];
                for (int i = 0; i < costs.Length; i++) recorders[i] = new Unity.Profiling.ProfilerRecorder(costs[i], 1, Unity.Profiling.ProfilerRecorderOptions.Default | Unity.Profiling.ProfilerRecorderOptions.StartImmediately);
                int frames = 0;
                while (WorldLoader.instance.isRunning && WorldLoader.instance.isOpening == opening)
                {
                    yield return null;
                    frames++;
                    for (int i = 0; i < costs.Length; i++)
                    {
                        double spent = recorders[i].LastValue * 1e-6;
                        sums[i] += spent;
                        tops[i] = System.Math.Max(tops[i], spent);
                    }
                }
                pilot.Note("PERFIL " + (opening ? "mundo" : "menu") + " quadros=" + frames);
                for (int i = 0; i < costs.Length; i++)
                {
                    if (recorders[i].Valid) pilot.Note($"  {costs[i]}: soma {sums[i]:0} ms, maior {tops[i]:0.0} ms");
                    recorders[i].Dispose();
                }
            }
        }

        static IEnumerator Photos(AutoPilot pilot)
        {
            foreach (string mark in Text("-marcas", "1,6,14,22,34,48,62,78,90,95").Split(','))
            {
                float share = float.Parse(mark) * 0.01f;
                while (WorldLoader.instance == null || !WorldLoader.instance.isOpening || WorldLoader.instance.plan.progress < share) yield return null;
                pilot.Shot("carga_" + mark.PadLeft(2, '0'));
            }
            while (Game.session.state != SessionState.InGame)
            {
                if (!WorldLoader.instance.isOpening && pilot.Once("tail")) pilot.Shot("carga_99");
                yield return null;
            }
        }

        static IEnumerator Settled(float limit)
        {
            for (float until = Time.realtimeSinceStartup + limit; Time.realtimeSinceStartup < until && (Game.session == null || Game.ui == null || WorldLoader.instance.isRunning || Game.session.state != SessionState.Menu || Game.network.ShutdownInProgress);) yield return null;
            yield return null;
        }

        static IEnumerator Slices(AutoPilot pilot)
        {
            yield return new WaitForSecondsRealtime(2f);
            foreach (int map in Numbers("-checkMaps", "0,1,2"))
            {
                foreach (int age in Numbers("-checkGens", "1,2,3"))
                {
                    foreach (int seed in Numbers("-checkSeeds", "7,42"))
                    {
                        foreach (bool menu in new[] { false, true })
                        {
                            if (menu && (!Has("-checkMenu") || map != 0)) continue;
                            bool ready = false;
                            var request = new LoadRequest { ticket = new WorldTicket { mapIndex = map, seed = seed, worldGeneration = age }, map = Game.data.Map(map), complete = !menu };
                            if (!menu)
                            {
                                request.guestChooser = spots => PoiDeadZone.FreeSlot(spots, null);
                                request.annexChooser = spots => PoiDeadZone.FreeAnnexes(spots, null);
                            }
                            WorldLoader.instance.Begin(request, fine => ready = true);
                            while (!ready) yield return null;
                            yield return null;
                            yield return null;
                            string label = "mapa=" + map + " geracao=" + age + " semente=" + seed + (menu ? " menu" : string.Empty);
                            var dump = Has("-detalhe") ? new System.Text.StringBuilder() : null;
                            string line = "MUNDO " + label + " " + Print(dump);
                            File.AppendAllText(Path.Combine(pilot.shotFolder, "marcas.txt"), line + "\n");
                            if (dump != null) File.WriteAllText(Path.Combine(pilot.shotFolder, label.Replace(' ', '_').Replace('=', '-') + ".txt"), dump.ToString());
                        }
                    }
                }
            }
            pilot.Conclude("ok");
        }

        static IEnumerator Cancels(AutoPilot pilot)
        {
            yield return Settled(60f);
            SessionManager session = Game.session;
            WorldConfig config = WorldConfig.Default();
            config.worldName = "carga-cancela";
            config.mapIndex = pilot.mapNumber;
            config.seed = pilot.worldSeed;
            config.worldGeneration = pilot.worldGeneration;
            session.port = (ushort)Numbers("-port", "17890")[0];
            float still = 0f;
            foreach (int mark in Numbers("-marcas", "1,4,9,14,20,35,50,60,75,88,94"))
            {
                bool started = session.HostNew(config);
                float share = mark * 0.01f;
                while (WorldLoader.instance.isOpening && WorldLoader.instance.plan.progress < share) yield return null;
                float reached = WorldLoader.instance.plan.progress;
                bool opening = WorldLoader.instance.isOpening;
                float clock = Time.realtimeSinceStartup;
                session.Leave();
                float spent = (Time.realtimeSinceStartup - clock) * 1000f;
                still = Mathf.Max(still, spent);
                pilot.Note((started && opening && session.state == SessionState.Menu ? "OK    " : "FALHA ") + "cancelou aos " + (reached * 100f).ToString("0") + "% em " + spent.ToString("0") + " ms, estado " + session.state);
                if (mark % 2 == 0) yield return new WaitForSecondsRealtime(0.4f);
            }
            for (int round = 0; round < 2; round++)
            {
                bool started = round == 0 ? session.HostNew(config) : session.HostLoad(config.worldName);
                while (session.state != SessionState.InGame && session.state != SessionState.Menu) yield return null;
                yield return new WaitForSecondsRealtime(3f);
                string line = Print(null);
                File.AppendAllText(Path.Combine(pilot.shotFolder, "marcas.txt"), line + "\n");
                pilot.Note((started && session.state == SessionState.InGame ? "OK    " : "FALHA ") + "entrada " + round + ": " + line);
                session.Leave();
                yield return Settled(90f);
                yield return new WaitForSecondsRealtime(1f);
            }
            string[] lines = File.ReadAllLines(Path.Combine(pilot.shotFolder, "marcas.txt"));
            pilot.Note((lines[0] == lines[1] ? "OK    " : "FALHA ") + "o mundo reaberto é igual ao primeiro");
            pilot.Conclude("ok");
        }
    }
}
