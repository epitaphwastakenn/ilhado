using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class VolcanoView
    {
        struct Flying
        {
            public VolcanoBomb bomb;
            public VolcanoRock rock;
            public bool landed;
        }

        const float restSeconds = 11f;

        readonly List<Flying> flying = new List<Flying>(24);

        public int landedCount { get; private set; }

        void Drop()
        {
            for (int i = 0; i < flying.Count; i++) if (flying[i].rock != null) Pools.Despawn(flying[i].rock.gameObject);
            flying.Clear();
        }

        void Throw(Vector3 eye, float dt)
        {
            float age = Volcano.age;
            if (Volcano.isAngry || flying.Count > 0)
            {
                int first = Mathf.Max(0, Mathf.FloorToInt((before - VolcanoPlan.bombsFrom) / VolcanoPlan.bombGap) - 1);
                for (int i = first; i < Volcano.bombs.Length; i++)
                {
                    VolcanoBomb bomb = Volcano.bombs[i];
                    if (bomb.launch > age) break;
                    if (bomb.launch <= before || bomb.size <= 0f || bomb.launch > Volcano.duration - 8f) continue;
                    if ((bomb.land - eye).sqrMagnitude > bombSight * bombSight) continue;
                    bomb.land = Volcano.Roofed(bomb);
                    GameObject made = Pools.Spawn(VolcanoLibrary.instance.bomb, Volcano.vent, Random.rotation);
                    if (made == null || !made.TryGetComponent(out VolcanoRock rock)) continue;
                    rock.Launch(bomb.size);
                    flying.Add(new Flying { bomb = bomb, rock = rock });
                }
            }
            for (int i = flying.Count - 1; i >= 0; i--)
            {
                Flying one = flying[i];
                float t = (age - one.bomb.launch) / one.bomb.flight;
                if (one.rock == null || age > one.bomb.hitAt + restSeconds)
                {
                    if (one.rock != null) Pools.Despawn(one.rock.gameObject);
                    flying.RemoveAt(i);
                    continue;
                }
                if (t < 1f)
                {
                    Vector3 spot = one.bomb.At(Volcano.vent, t);
                    one.rock.Fly(spot, one.bomb.turn * dt, one.bomb.hitAt - age, one.bomb.land);
                    continue;
                }
                if (!one.landed)
                {
                    one.landed = true;
                    flying[i] = one;
                    Land(one, eye);
                }
                one.rock.Cool((age - one.bomb.hitAt) / restSeconds);
            }
        }

        void Land(Flying one, Vector3 eye)
        {
            landedCount++;
            Vector3 point = one.bomb.land;
            float radius = VolcanoPlan.blastRadius * one.bomb.size;
            one.rock.Land(point);
            float gap = Vector3.Distance(eye, point);
            Explosions.Show(point + Vector3.up * 0.4f, radius, true, false);
            Sfx.PlayAt(gap < 130f ? SfxId.VolcanoBomb : SfxId.ExplosionFar, point, Mathf.Clamp(0.55f + one.bomb.size * 0.35f, 0.5f, 1f), Random.Range(0.86f, 1.1f));
            ProjectileSystem.Rumble(point, radius * 2.2f, 0.7f * one.bomb.size);
        }
    }
}
