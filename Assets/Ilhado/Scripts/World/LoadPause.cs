using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.Jobs;
using UnityEngine;

namespace Ilhado
{
    public struct LoadPause
    {
        public IEnumerator<LoadPause> child;
        public bool guarded;
        public bool frame;
        Task task;
        AsyncOperation operation;
        JobHandle job;
        bool baking;

        public static LoadPause slice => default;
        public static LoadPause nextFrame => new LoadPause { frame = true };

        public static LoadPause Work(Action action) => new LoadPause { task = Task.Run(action) };

        public static LoadPause Wait(Task task) => new LoadPause { task = task };

        public static LoadPause Wait(AsyncOperation operation) => new LoadPause { operation = operation };

        public static LoadPause Wait(JobHandle job)
        {
            JobHandle.ScheduleBatchedJobs();
            return new LoadPause { job = job, baking = true };
        }

        public static LoadPause Run(IEnumerator<LoadPause> steps) => new LoadPause { child = steps };

        public static LoadPause Try(IEnumerator<LoadPause> steps) => new LoadPause { child = steps, guarded = true };

        public bool isDone
        {
            get
            {
                if (task != null && !task.IsCompleted) return false;
                if (operation != null && !operation.isDone) return false;
                return !baking || job.IsCompleted;
            }
        }

        public void Rest(int milliseconds)
        {
            if (baking)
            {
                for (int i = 0; i < milliseconds && !job.IsCompleted; i++) System.Threading.Thread.Sleep(1);
                return;
            }
            if (task == null || task.IsCompleted) return;
            ((IAsyncResult)task).AsyncWaitHandle.WaitOne(milliseconds);
        }

        public void Complete()
        {
            if (task != null) task.GetAwaiter().GetResult();
            if (baking) job.Complete();
        }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class LoadRun : IDisposable
    {
        struct Level
        {
            public IEnumerator<LoadPause> steps;
            public bool guarded;
        }

        const float longStep = 30f;

        public static Func<double> meter;

        readonly List<Level> levels = new List<Level>();
        readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
        readonly System.Text.StringBuilder slow = new System.Text.StringBuilder();
        LoadPause pause;
        bool paused;

        public Exception error { get; private set; }
        public double worked { get; private set; }
        public bool isDone => levels.Count == 0;
        public string slowSteps => slow.Length == 0 ? "nenhum" : slow.ToString();
        public bool isWaiting => paused && !pause.isDone;

        public LoadRun(IEnumerator<LoadPause> steps)
        {
            levels.Add(new Level { steps = steps });
        }

        public static void Finish(IEnumerator<LoadPause> steps)
        {
            using (var run = new LoadRun(steps))
            {
                while (!run.isDone) run.Step();
                if (run.error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(run.error).Throw();
            }
        }

        public void Rest(int milliseconds)
        {
            if (paused) pause.Rest(milliseconds);
        }

        public bool Step()
        {
            if (isDone) return false;
            try
            {
                if (paused)
                {
                    paused = false;
                    pause.Complete();
                }
                IEnumerator<LoadPause> top = levels[levels.Count - 1].steps;
                clock.Restart();
                double before = meter != null ? meter() : 0d;
                bool more = top.MoveNext();
                double spent = clock.Elapsed.TotalMilliseconds;
                worked += spent;
                if (meter != null) spent = meter() - before;
                if (spent > longStep) Remember(top, spent);
                if (!more)
                {
                    levels.RemoveAt(levels.Count - 1);
                    top.Dispose();
                    return !isDone;
                }
                pause = top.Current;
                paused = true;
            }
            catch (Exception exception)
            {
                Unwind(exception);
                return !isDone;
            }
            if (pause.child == null) return !pause.frame;
            levels.Add(new Level { steps = pause.child, guarded = pause.guarded });
            pause = default;
            paused = false;
            return true;
        }

        void Remember(IEnumerator<LoadPause> steps, double spent)
        {
            Type kind = steps.GetType();
            string name = kind.Name;
            int end = name.IndexOf('>');
            object state = kind.GetField("<>1__state", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)?.GetValue(steps);
            slow.Append(kind.DeclaringType?.Name).Append('.').Append(end > 1 ? name.Substring(1, end - 1) : name).Append('#').Append(state).Append(' ').Append(spent.ToString("0")).Append(" ms; ");
        }

        void Unwind(Exception exception)
        {
            while (levels.Count > 0)
            {
                Level level = Pop();
                if (!level.guarded) continue;
                Debug.LogException(exception);
                return;
            }
            error = exception;
        }

        Level Pop()
        {
            Level level = levels[levels.Count - 1];
            levels.RemoveAt(levels.Count - 1);
            try
            {
                level.steps.Dispose();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            return level;
        }

        public void Dispose()
        {
            if (paused)
            {
                paused = false;
                try
                {
                    pause.Complete();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
            while (levels.Count > 0) Pop();
        }
    }
}
