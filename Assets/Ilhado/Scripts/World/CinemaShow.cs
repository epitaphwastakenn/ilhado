using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class CinemaShow : MonoBehaviour
    {
        public const string reel = "filme";

        const float reach = 420f;
        const float check = 0.4f;

        static readonly Color pale = new Color(0.72f, 0.84f, 1f);

        readonly List<Renderer> frames = new List<Renderer>();
        LightRibbon beam;
        Vector3 aim;
        float pace = 1.4f;
        float clock;
        float timer;
        int current = -1;
        bool running;
        bool matinee;

        public static bool Owns(AbismoSet.Skin skin) => skin.block.StartsWith(reel);

        public static void Raise(PoiBuild b, AbismoSet set, GameObject piece)
        {
            if (!System.Array.Exists(set.strips, spot => spot.kind == AbismoSet.lens)) return;
            var show = piece.AddComponent<CinemaShow>();
            var order = new SortedList<string, Renderer>(System.StringComparer.Ordinal);
            foreach (AbismoSet.Skin skin in set.skins)
            {
                if (skin.renderer == null || !Owns(skin)) continue;
                skin.renderer.enabled = false;
                order[skin.block + skin.renderer.name] = skin.renderer;
            }
            show.frames.AddRange(order.Values);
            Vector3 lens = piece.transform.position;
            Vector3 screen = lens;
            float wide = 12f;
            foreach (AbismoSet.Spot spot in set.strips)
            {
                if (spot.kind == AbismoSet.lens)
                {
                    lens = b.World(spot.position);
                    if (spot.size.x > 0.1f) show.pace = spot.size.x;
                    show.matinee = spot.size.y > 0.5f;
                }
                else if (spot.kind == AbismoSet.screen)
                {
                    screen = b.World(spot.position);
                    if (spot.size.x > 1f) wide = spot.size.x;
                }
            }
            show.aim = (screen - lens).normalized;
            show.beam = LightRibbon.Beam(piece.transform, piece.transform.InverseTransformPoint(lens), Quaternion.identity, Vector3.Distance(lens, screen), 0.08f, wide * 0.4f, pale, 0.8f);
        }

        void OnEnable() => AbismoReach.settled += Settle;

        void OnDisable() => AbismoReach.settled -= Settle;

        void Settle(Camera view)
        {
            timer = 0f;
            clock += pace * 2.4f;
            Show(view);
        }

        void Update() => Show(LightRibbon.view);

        void Show(Camera view)
        {
            if (view == null) return;
            Vector3 eye = view.transform.position;
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer = check;
                running = Game.dayNight != null && (matinee || Game.dayNight.isNight) && (eye - transform.position).sqrMagnitude < reach * reach;
            }
            int next = -1;
            if (running && frames.Count > 0)
            {
                clock = Mathf.Repeat(clock + Time.deltaTime, pace * frames.Count);
                next = Mathf.Min(frames.Count - 1, Mathf.FloorToInt(clock / pace));
            }
            if (next != current)
            {
                if (current >= 0 && frames[current] != null) frames[current].enabled = false;
                if (next >= 0 && frames[next] != null) frames[next].enabled = true;
                current = next;
            }
            if (beam == null) return;
            beam.Glow(running ? 0.75f + 0.25f * Mathf.PerlinNoise(Time.time * 7f, 0.3f) : 0f);
            if (running) beam.Face(eye, aim);
        }
    }
}
