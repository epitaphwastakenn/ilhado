using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class OceanFloor : MonoBehaviour
    {
        const float chunk = 80f;
        const float near = 215f;
        const float far = 300f;
        const float pause = 0.12f;

        sealed class Block
        {
            public GameObject holder;
            public Mesh mesh;
        }

        readonly Dictionary<int, Block> blocks = new Dictionary<int, Block>();
        readonly List<Vector2> eyes = new List<Vector2>();
        readonly List<int> stale = new List<int>();
        TerrainGenerator terrain;
        float timer;

        public int blockCount => blocks.Count;

        public void Begin(TerrainGenerator owner)
        {
            terrain = owner;
        }

        void OnDestroy()
        {
            foreach (KeyValuePair<int, Block> pair in blocks) if (pair.Value.mesh != null) Destroy(pair.Value.mesh);
            blocks.Clear();
        }

        void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f || terrain == null || !terrain.isGenerated) return;
            eyes.Clear();
            Camera view = Camera.main;
            if (view != null) Look(view.transform.position);
            IReadOnlyList<PlayerAgent> players = Game.players;
            for (int i = 0; i < players.Count; i++) if (players[i] != null) Look(players[i].transform.position);
            timer = pause;
            if (blocks.Count > 0) Drop();
            if (eyes.Count > 0 && Raise()) timer = 0f;
        }

        void Look(Vector3 position)
        {
            if (Mathf.Max(Mathf.Abs(position.x), Mathf.Abs(position.z)) < OceanShape.inner - near || position.y > 260f) return;
            eyes.Add(new Vector2(position.x, position.z));
        }

        static Vector2 Middle(int cx, int cz) => new Vector2((cx + 0.5f) * chunk - OceanShape.side * 0.5f, (cz + 0.5f) * chunk - OceanShape.side * 0.5f);

        float Nearest(Vector2 middle)
        {
            float best = float.MaxValue;
            for (int i = 0; i < eyes.Count; i++) best = Mathf.Min(best, (eyes[i] - middle).sqrMagnitude);
            return Mathf.Sqrt(best);
        }

        bool Raise()
        {
            float best = near;
            int chosen = -1;
            for (int e = 0; e < eyes.Count; e++)
            {
                int ex = Mathf.FloorToInt((eyes[e].x + OceanShape.side * 0.5f) / chunk);
                int ez = Mathf.FloorToInt((eyes[e].y + OceanShape.side * 0.5f) / chunk);
                for (int cz = ez - 3; cz <= ez + 3; cz++)
                {
                    for (int cx = ex - 3; cx <= ex + 3; cx++)
                    {
                        if (!terrain.SeaChunkAt(cx, cz) || blocks.ContainsKey(cz * 1000 + cx)) continue;
                        float away = (eyes[e] - Middle(cx, cz)).magnitude;
                        if (away >= best) continue;
                        best = away;
                        chosen = cz * 1000 + cx;
                    }
                }
            }
            if (chosen < 0) return false;
            GameObject holder = terrain.SeaBlock(chosen % 1000, chosen / 1000, out Mesh mesh);
            holder.AddComponent<MeshCollider>().sharedMesh = mesh;
            blocks.Add(chosen, new Block { holder = holder, mesh = mesh });
            return true;
        }

        void Drop()
        {
            stale.Clear();
            foreach (KeyValuePair<int, Block> pair in blocks) if (eyes.Count == 0 || Nearest(Middle(pair.Key % 1000, pair.Key / 1000)) > far) stale.Add(pair.Key);
            for (int i = 0; i < stale.Count; i++)
            {
                Destroy(blocks[stale[i]].holder);
                Destroy(blocks[stale[i]].mesh);
                blocks.Remove(stale[i]);
            }
        }
    }
}
