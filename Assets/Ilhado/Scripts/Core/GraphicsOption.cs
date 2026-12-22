using System;
using UnityEngine;

namespace Ilhado
{
    public sealed class GraphicsOption
    {
        readonly Func<string[]> list;
        readonly Func<int> read;
        readonly Action<int> write;
        readonly Func<bool> usable;

        public readonly string key;
        public readonly string section;
        public readonly string label;
        public readonly string help;
        public readonly int[] levels;

        public GraphicsOption(
            string key,
            string section,
            string label,
            string help,
            Func<string[]> list,
            Func<int> read,
            Action<int> write,
            int[] levels = null,
            Func<bool> usable = null
        )
        {
            this.key = key;
            this.section = section;
            this.label = label;
            this.help = help;
            this.list = list;
            this.read = read;
            this.write = write;
            this.levels = levels;
            this.usable = usable;
        }

        public bool followsPreset => levels != null;
        public bool available => usable == null || usable();
        public string[] choices => list();
        public int value => Mathf.Clamp(read(), 0, Mathf.Max(0, choices.Length - 1));
        public string choice => choices[value];

        public void Set(int next) => write(Mathf.Clamp(next, 0, Mathf.Max(0, choices.Length - 1)));

        public void Step(int step)
        {
            int count = choices.Length;
            if (count > 0) write(((value + step) % count + count) % count);
        }
    }
}
