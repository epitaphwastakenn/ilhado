using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public struct LoadRequest
    {
        public WorldTicket ticket;
        public MapDefinition map;
        public bool complete;
        public Func<IReadOnlyList<Vector3>, int> guestChooser;
        public Func<IReadOnlyList<DeadzoneDistrict>, int> annexChooser;
        public Func<IReadOnlyList<int>, int> rampChooser;
    }

    [DefaultExecutionOrder(-145)]
    public sealed class WorldLoader : MonoBehaviour
    {
        const float screenBudget = 28f;
        const float screenLimit = 55f;
        const float menuBudget = 9f;
        const float creep = 0.06f;
        const float longFrame = 90f;

        readonly System.Diagnostics.Stopwatch frame = new System.Diagnostics.Stopwatch();
        readonly System.Diagnostics.Stopwatch whole = new System.Diagnostics.Stopwatch();
        readonly LoadMemory memory = new LoadMemory();
        LoadRun run;
        LoadRequest request;
        LoadRequest nextRequest;
        Action<bool> done;
        Action<bool> nextDone;
        bool queued;
        bool cancelled;
        int startedFrame;

        public static WorldLoader instance { get; private set; }
        public LoadPlan plan { get; private set; } = new LoadPlan();
        public bool isRunning => queued || run != null && !cancelled;
        public bool isOpening => isRunning && (queued ? nextRequest.complete : request.complete);
        public MapDefinition map => queued ? nextRequest.map : request.map;
        public float longestFrame { get; private set; }
        readonly System.Text.StringBuilder slowFrames = new System.Text.StringBuilder();
        double worked;
        float overhead;

        void Awake() => instance = this;

        void OnDestroy()
        {
            if (run != null) run.Dispose();
            run = null;
            memory.Release();
            if (instance == this) instance = null;
        }

        public void Begin(LoadRequest wanted, Action<bool> finished)
        {
            Cancel();
            nextRequest = wanted;
            nextDone = finished;
            queued = true;
            plan = new LoadPlan();
        }

        public void Cancel()
        {
            queued = false;
            nextDone = null;
            if (run == null) return;
            cancelled = true;
            done = null;
        }

        void Update()
        {
            if (run != null && cancelled)
            {
                if (run.isWaiting) return;
                run.Dispose();
                run = null;
                memory.Release();
                Debug.Log("[Mundo] carregamento cancelado aos " + Mathf.RoundToInt(plan.progress * 100f) + "%.");
            }
            if (run == null)
            {
                if (!queued)
                {
                    LoadAssets.Pump();
                    return;
                }
                Launch();
            }
            else if (Time.frameCount > startedFrame + 1) Watch();
            LoadAssets.Pump();
            Work(request.complete ? Mathf.Clamp(overhead * 2.5f, screenBudget, screenLimit) : menuBudget);
            worked = frame.Elapsed.TotalMilliseconds;
            plan.Creep(creep);
            if (run.isDone) Conclude();
        }

        void Launch()
        {
            queued = false;
            cancelled = false;
            request = nextRequest;
            done = nextDone;
            nextDone = null;
            longestFrame = 0f;
            slowFrames.Clear();
            overhead = 0f;
            startedFrame = Time.frameCount;
            TerrainGenerator terrain = Game.terrain;
            terrain.guestChooser = request.guestChooser;
            terrain.annexChooser = request.annexChooser;
            terrain.rampChooser = request.rampChooser;
            whole.Restart();
            memory.Hold();
            Application.backgroundLoadingPriority = request.complete ? ThreadPriority.BelowNormal : ThreadPriority.Low;
            run = new LoadRun(terrain.GenerateSteps(request.map, request.ticket.seed, request.ticket.worldGeneration, request.complete, plan, true));
        }

        void Watch()
        {
            float spent = Time.unscaledDeltaTime * 1000f;
            overhead = Mathf.Lerp(overhead, Mathf.Clamp(spent - (float)worked, 0f, 60f), 0.15f);
            if (spent > longFrame) slowFrames.Append(plan.current).Append(' ').Append(spent.ToString("0")).Append(" (").Append(worked.ToString("0")).Append("); ");
            longestFrame = Mathf.Max(longestFrame, spent);
        }

        void Work(float budget)
        {
            frame.Restart();
            memory.Sweep();
            while (!run.isDone)
            {
                float left = budget - (float)frame.Elapsed.TotalMilliseconds;
                if (left <= 0f) return;
                if (run.isWaiting)
                {
                    if (left < 1f) return;
                    run.Rest((int)left);
                    if (run.isWaiting) return;
                }
                if (!run.Step()) return;
            }
        }

        void Conclude()
        {
            LoadRun ended = run;
            run = null;
            memory.Release();
            bool fine = ended.error == null && Game.worldReady;
            if (ended.error != null) Debug.LogException(ended.error);
            Debug.Log($"[Mundo] carregamento {(request.complete ? "do mundo" : "do menu")}: {whole.ElapsedMilliseconds} ms em {Time.frameCount - startedFrame + 1} quadros ({ended.worked:0} ms de trabalho), maior quadro {longestFrame:0} ms, C# {GC.GetTotalMemory(false) / 1048576} MB, passos longos: {ended.slowSteps} quadros longos: {slowFrames}");
            ended.Dispose();
            if (!request.complete) LoadAssets.Prepare();
            Action<bool> callback = done;
            done = null;
            callback?.Invoke(fine);
        }
    }
}
