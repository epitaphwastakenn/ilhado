using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Unity.Profiling;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot90CPU
    {
        sealed class Line
        {
            public string name;
            public ProfilerRecorder recorder;
            public double sum;
            public double calls;
        }

        internal static IEnumerator Measure(AutoPilot pilot, string title, float seconds)
        {
            var handles = new List<ProfilerRecorderHandle>();
            ProfilerRecorderHandle.GetAvailable(handles);
            var lines = new List<Line>();
            foreach (ProfilerRecorderHandle handle in handles)
            {
                ProfilerRecorderDescription about = ProfilerRecorderHandle.GetDescription(handle);
                if (about.UnitType != ProfilerMarkerDataUnit.TimeNanoseconds) continue;
                var recorder = new ProfilerRecorder(handle, 1, ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.CollectOnlyOnCurrentThread | ProfilerRecorderOptions.WrapAroundWhenCapacityReached);
                recorder.Start();
                lines.Add(new Line { name = about.Name, recorder = recorder });
            }
            yield return null;
            int frames = 0;
            float began = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - began < seconds)
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = -1;
                yield return null;
                frames++;
                foreach (Line line in lines)
                {
                    if (!line.recorder.Valid || line.recorder.Count == 0) continue;
                    ProfilerRecorderSample sample = line.recorder.GetSample(0);
                    line.sum += sample.Value;
                    line.calls += sample.Count;
                }
            }
            foreach (Line line in lines) line.recorder.Dispose();
            pilot.Note($"CPU {title} {frames} quadros, {lines.Count} marcas");
            foreach (Line line in lines.OrderByDescending(one => one.sum).Take(110)) pilot.Note(string.Format(CultureInfo.InvariantCulture, "CPU {0} {1:0.000} ms {2:0.0}x {3}", title, line.sum / frames / 1e6, line.calls / frames, line.name));
        }
    }
}
