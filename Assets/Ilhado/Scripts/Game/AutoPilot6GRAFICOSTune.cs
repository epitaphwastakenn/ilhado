using System.Globalization;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(1100)]
    public sealed class AutoPilot6GRAFICOSTune : MonoBehaviour
    {
        const BindingFlags anywhere = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        string[] lines = new string[0];

        public static void Attach(GameObject holder, string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            holder.AddComponent<AutoPilot6GRAFICOSTune>().lines = File.ReadAllLines(path);
        }

        public static void Add(GameObject holder, string line)
        {
            if (!holder.TryGetComponent(out AutoPilot6GRAFICOSTune tune)) tune = holder.AddComponent<AutoPilot6GRAFICOSTune>();
            System.Array.Resize(ref tune.lines, tune.lines.Length + 1);
            tune.lines[tune.lines.Length - 1] = line;
        }

        void LateUpdate()
        {
            for (int i = 0; i < lines.Length; i++)
            {
                string[] words = lines[i].Split(new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries);
                if (words.Length < 3 || words[0].StartsWith("#")) continue;
                if (words[0] == "g") Shader.SetGlobalVector(words[1], Numbers(words, 2));
                else if (words[0] == "f") Assign(SceneryFeature.current, words[1], Numbers(words, 2));
                else if (words[0] == "v") AssignVolume(words);
                else Assign(GraphicsApplier.current != null ? GraphicsApplier.current.GetComponent(words[0]) : null, words[1], Numbers(words, 2));
            }
        }

        static Vector4 Numbers(string[] words, int from)
        {
            Vector4 result = Vector4.zero;
            for (int i = from; i < words.Length && i - from < 4; i++) result[i - from] = float.Parse(words[i], CultureInfo.InvariantCulture);
            return result;
        }

        static void Assign(object target, string name, Vector4 value)
        {
            FieldInfo field = target?.GetType().GetField(name, anywhere);
            if (field == null) return;
            if (field.FieldType == typeof(float)) field.SetValue(target, value.x);
            else if (field.FieldType == typeof(int)) field.SetValue(target, (int)value.x);
            else if (field.FieldType == typeof(Vector2)) field.SetValue(target, (Vector2)value);
            else if (field.FieldType == typeof(Vector3)) field.SetValue(target, (Vector3)value);
            else if (field.FieldType == typeof(Vector4)) field.SetValue(target, value);
            else if (field.FieldType == typeof(Color)) field.SetValue(target, (Color)value);
        }

        static void AssignVolume(string[] words)
        {
            Volume volume = GraphicsApplier.current != null ? GraphicsApplier.current.GetComponent<Volume>() : null;
            if (volume == null || words.Length < 4) return;
            foreach (VolumeComponent component in volume.sharedProfile.components)
            {
                if (component.GetType().Name != words[1]) continue;
                object parameter = component.GetType().GetField(words[2], anywhere)?.GetValue(component);
                Vector4 value = Numbers(words, 3);
                if (parameter is VolumeParameter<float> number) number.Override(value.x);
                else if (parameter is VolumeParameter<Color> color) color.Override(value);
                else if (parameter is VolumeParameter<Vector4> vector) vector.Override(value);
            }
        }
    }
}
