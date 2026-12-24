using UnityEngine;

namespace Ilhado
{
    public class BeastMotion : ScriptableObject
    {
        [System.Serializable]
        public class Clip
        {
            public string name;
            public float seconds = 1f;
            public bool loop;
            public float stride;
            public int frames;
            public Vector3[] moves = new Vector3[0];
            public Quaternion[] turns = new Quaternion[0];
        }

        public int boneCount;
        public Clip[] clips = new Clip[0];

        public Clip Find(string clipName)
        {
            for (int i = 0; i < clips.Length; i++) if (clips[i].name == clipName) return clips[i];
            return null;
        }

        public void Sample(Clip clip, float t01, Quaternion[] turns, out Vector3 move)
        {
            float place = clip.loop ? Mathf.Repeat(t01, 1f) * clip.frames : Mathf.Clamp01(t01) * (clip.frames - 1);
            int first = Mathf.Min(Mathf.FloorToInt(place), clip.frames - 1);
            int second = clip.loop ? (first + 1) % clip.frames : Mathf.Min(first + 1, clip.frames - 1);
            float blend = place - first;
            move = Vector3.LerpUnclamped(clip.moves[first], clip.moves[second], blend);
            int a = first * boneCount;
            int b = second * boneCount;
            for (int i = 0; i < boneCount; i++) turns[i] = Quaternion.SlerpUnclamped(clip.turns[a + i], clip.turns[b + i], blend);
        }
    }
}
