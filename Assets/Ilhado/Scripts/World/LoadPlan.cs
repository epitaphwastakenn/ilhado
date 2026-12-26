using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public enum LoadStep
    {
        Clean,
        Relief,
        Plan,
        Roads,
        CavePlan,
        Ground,
        Caves,
        Plants,
        Cover,
        Places,
        Ways,
        Water
    }

    public enum TileState : byte
    {
        Empty,
        Relief,
        Ground,
        Built
    }

    public struct LoadTile
    {
        public Vector2 center;
        public float radius;
        public TileState state;
    }

    public sealed class LoadPlan
    {
        struct Entry
        {
            public float weight;
            public string label;
        }

        static readonly Entry[] entries =
        {
            new Entry { weight = 2f, label = "Limpando o terreno" },
            new Entry { weight = 1f, label = "Montando o relevo" },
            new Entry { weight = 5f, label = "Escolhendo os lugares" },
            new Entry { weight = 6f, label = "Abrindo as estradas" },
            new Entry { weight = 4f, label = "Procurando cavernas" },
            new Entry { weight = 6f, label = "Montando o terreno" },
            new Entry { weight = 14f, label = "Cavando as cavernas" },
            new Entry { weight = 13f, label = "Plantando a mata" },
            new Entry { weight = 5f, label = "Espalhando a vegetação" },
            new Entry { weight = 34f, label = "Erguendo as cidades" },
            new Entry { weight = 6f, label = "Asfaltando as estradas" },
            new Entry { weight = 4f, label = "Enchendo o mar" }
        };

        public readonly List<LoadTile> tiles = new List<LoadTile>();
        readonly float[] weights = new float[entries.Length];
        readonly string[] labels = new string[entries.Length];
        readonly StringBuilder report = new StringBuilder();
        readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
        float total;
        float done;
        float units;
        float spent;
        float promised;
        int step = -1;

        public float progress { get; private set; }
        public string label => step < 0 ? string.Empty : labels[step];
        public LoadStep current => (LoadStep)Mathf.Max(0, step);
        public string laps => report.ToString();

        public LoadPlan()
        {
            for (int i = 0; i < entries.Length; i++)
            {
                SetWeight((LoadStep)i, entries[i].weight);
                labels[i] = entries[i].label;
            }
        }

        public void Rename(LoadStep step, string label) => labels[(int)step] = label;

        public void SetWeight(LoadStep step, float weight)
        {
            total += weight - weights[(int)step];
            weights[(int)step] = weight;
        }

        public void Begin(LoadStep next, float count = 1f)
        {
            Close();
            step = (int)next;
            units = Mathf.Max(0.0001f, count);
            spent = 0f;
            promised = 0f;
            clock.Restart();
        }

        public void Advance(float count = 1f) => Reach(spent + count);

        public void Reach(float count)
        {
            if (step < 0) return;
            spent = Mathf.Clamp(count, spent, units);
            progress = Mathf.Max(progress, Mathf.Clamp01((done + weights[step] * spent / units) / total));
        }

        public void Promise(float count) => promised = Mathf.Min(count, units);

        public void Creep(float share)
        {
            if (promised > spent) Reach(spent + (promised - spent) * share);
        }

        public void Finish()
        {
            Close();
            progress = 1f;
        }

        public void Paint(Vector2 center, float radius, TileState state) => tiles.Add(new LoadTile { center = center, radius = radius, state = state });

        void Close()
        {
            if (step < 0) return;
            done += weights[step];
            progress = Mathf.Max(progress, Mathf.Clamp01(done / total));
            if (report.Length > 0) report.Append(", ");
            report.Append(((LoadStep)step).ToString()).Append(' ').Append(clock.ElapsedMilliseconds).Append(" ms");
            step = -1;
        }
    }
}
