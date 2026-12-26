using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class CavernLume
    {
        struct Singer
        {
            public Vector3 position;
            public float pitch;
        }

        struct Puff
        {
            public Vector3 position;
            public float radius;
            public float ready;
        }

        const int choirCount = 2;
        const float singReach = 21f;
        const float puffReach = 32f;
        const float puffPause = 14f;

        readonly List<Singer> singers = new List<Singer>();
        readonly List<Puff> puffs = new List<Puff>();
        readonly List<int> nearPuffs = new List<int>();
        readonly SoundLoop[] choir = new SoundLoop[choirCount];
        readonly int[] choirAt = { -1, -1 };

        void Listen(LumeBody body, Vector3 root, float scale)
        {
            if (body.hums) singers.Add(new Singer { position = root + Vector3.up * (1.4f * scale), pitch = 0.86f + 0.07f * (singers.Count % 5) });
            if (body.puffs) puffs.Add(new Puff { position = root, radius = body.pool.radius * scale * 0.42f + 0.45f });
        }

        void Hush()
        {
            singers.Clear();
            puffs.Clear();
            nearPuffs.Clear();
        }

        void Attend(Vector3 eye)
        {
            for (int c = 0; c < choirCount; c++)
            {
                int best = -1;
                float least = singReach * singReach;
                for (int i = 0; i < singers.Count; i++)
                {
                    if (c > 0 && choirAt[0] == i) continue;
                    float gap = (singers[i].position - eye).sqrMagnitude;
                    if (gap >= least) continue;
                    least = gap;
                    best = i;
                }
                if (choir[c] == null)
                {
                    if (best < 0) continue;
                    choir[c] = SoundLoop.Attach(transform, SfxId.CrystalHum, singReach, 0.5f);
                    choir[c].fadeIn = 1.4f;
                    choir[c].fadeOut = 1f;
                    choirAt[c] = -1;
                }
                bool settled = best == choirAt[c] && best >= 0;
                if (!settled && !choir[c].isPlaying && best >= 0)
                {
                    choirAt[c] = best;
                    choir[c].transform.position = singers[best].position;
                    settled = true;
                }
                choir[c].Set(settled, 0.5f, settled ? singers[choirAt[c]].pitch : choir[c].pitch);
            }
            nearPuffs.Clear();
            for (int i = 0; i < puffs.Count; i++)
            {
                if ((puffs[i].position - eye).sqrMagnitude < puffReach * puffReach) nearPuffs.Add(i);
            }
        }

        void Brush()
        {
            if (library.spores == null) return;
            for (int n = 0; n < nearPuffs.Count; n++)
            {
                Puff puff = puffs[nearPuffs[n]];
                if (Time.time < puff.ready) continue;
                for (int p = 0; p < Game.players.Count; p++)
                {
                    PlayerAgent player = Game.players[p];
                    if (player == null || !player.isAlive) continue;
                    Vector3 gap = player.transform.position - puff.position;
                    if (Mathf.Abs(gap.y) > 2.2f || gap.x * gap.x + gap.z * gap.z > puff.radius * puff.radius) continue;
                    puff.ready = Time.time + puffPause;
                    puffs[nearPuffs[n]] = puff;
                    Vfx.Spawn(library.spores, puff.position + Vector3.up * 0.7f, Quaternion.identity);
                    Sfx.PlayAt(SfxId.FungusPuff, puff.position + Vector3.up * 0.6f, 0.45f, Random.Range(1.15f, 1.35f));
                    break;
                }
            }
        }
    }
}
