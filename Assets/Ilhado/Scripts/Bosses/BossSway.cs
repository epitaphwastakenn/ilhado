using UnityEngine;

namespace Ilhado
{
    public class BossSway : MonoBehaviour
    {
        [System.Serializable]
        public struct Piece
        {
            public Transform bone;
            public Vector3 swing;
            public Vector3 spin;
            public float pulse;
            public float speed;
            public float delay;
        }

        public Piece[] pieces = new Piece[0];

        Quaternion[] rest;
        Vector3[] size;
        float clock;

        void Awake()
        {
            rest = new Quaternion[pieces.Length];
            size = new Vector3[pieces.Length];
            for (int i = 0; i < pieces.Length; i++)
            {
                if (pieces[i].bone == null) continue;
                rest[i] = pieces[i].bone.localRotation;
                size[i] = pieces[i].bone.localScale;
            }
        }

        void LateUpdate()
        {
            if (!BossFx.canRender) return;
            clock += Time.deltaTime;
            for (int i = 0; i < pieces.Length; i++)
            {
                Piece piece = pieces[i];
                if (piece.bone == null) continue;
                float wave = clock * piece.speed - piece.delay;
                float main = Mathf.Sin(wave);
                float side = Mathf.Sin(wave * 0.73f + 1.7f);
                piece.bone.localRotation = rest[i] * Quaternion.Euler(piece.spin * clock) * Quaternion.Euler(piece.swing.x * main, piece.swing.y * main, piece.swing.z * side);
                if (piece.pulse > 0f) piece.bone.localScale = size[i] * (1f + piece.pulse * Mathf.Sin(wave * 1.9f));
            }
        }
    }
}
