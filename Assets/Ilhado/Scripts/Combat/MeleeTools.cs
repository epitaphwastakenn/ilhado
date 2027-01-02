using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public sealed class MeleeBlow
    {
        public MeleeMoves.Frame top;
        public MeleeMoves.Frame hit;
        public MeleeMoves.Frame through;
        public MeleeMoves.Frame bounce;
        public Vector3 sweep;
        public Vector3 bow;
        public Vector3 past;
        public Vector3 push = new Vector3(0.9f, -0.5f, 0.5f);
        public float rush = 1.55f;
        public float lag = 1.8f;
        public float wind = 0.58f;
        public float after = 0.17f;
        public float back = 0.1f;
        public float loose = 12f;
        public float flow = 0.5f;
    }

    public sealed class MeleeTool
    {
        public MeleeBlow[] blows;
        public MeleeBlow stab;
        public MeleeTool body;
        public MeleeMoves.Frame rest;
        public MeleeMoves.Frame run;
        public MeleeMoves.Frame low;
        public MeleeMoves.Frame draw;
        public MeleeSurface bites = MeleeSurface.Flesh;
        public float drawPace = 13f;
        public float heft = 0.5f;
        public float force = 1f;
        public float pause = 0.06f;
        public float voice = 0.93f;
        public float trailFrom = 0.2f;
        public float trailTo = 0.4f;

        public MeleeBlow Blow(int step, float prone) => prone > 0.5f ? stab : blows[step % blows.Length];
    }

    [NoAutoStaticsCleanup]
    public static partial class MeleeTools
    {
        static MeleeTool axe;
        static MeleeTool pick;
        static MeleeTool hammer;
        static MeleeTool bat;
        static MeleeTool machete;
        static MeleeTool knife;

        public static MeleeTool Of(string id)
        {
            switch (id)
            {
                case "machado":
                case "machado_pedra": return axe ??= Axe().With(AxeBody());
                case "picareta":
                case "picareta_pedra": return pick ??= Pick().With(PickBody());
                case "martelo": return hammer ??= Hammer().With(HammerBody());
                case "taco": return bat ??= Bat().With(BatBody());
                case Obsidian.daggerId:
                case "faca": return knife ??= Knife().With(KnifeBody());
                default: return machete ??= Machete().With(MacheteBody());
            }
        }

        public static float Handle(string id)
        {
            switch (id)
            {
                case "taco":
                case "machado":
                case "machado_pedra":
                case "picareta":
                case "picareta_pedra":
                case "montante_geodo":
                case "lamina_juramento":
                case "foice_lume": return 0.019f;
                case Obsidian.daggerId:
                case "faca":
                case "facao":
                case "martelo":
                case "sabre_sineiro": return 0.0175f;
                default: return 0.016f;
            }
        }

        static MeleeTool With(this MeleeTool tool, MeleeTool body)
        {
            tool.body = body;
            for (int i = 0; i < tool.blows.Length; i++) Follow(tool.blows[i], body.blows[i]);
            Follow(tool.stab, body.stab);
            return tool;
        }

        static void Follow(MeleeBlow blow, MeleeBlow body)
        {
            body.wind = blow.wind;
            body.after = blow.after;
            body.back = blow.back;
            body.loose = blow.loose;
            body.flow = blow.flow;
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static MeleeMoves.Frame Hold(Vector3 hand, Vector3 points, Vector3 edge, float right, float left)
        {
            return new MeleeMoves.Frame { grip = hand, rotation = Quaternion.LookRotation(points, -edge), slide = -right, support = left - right, both = true };
        }

        static MeleeMoves.Frame Single(Vector3 hand, Vector3 points, Vector3 edge, float right = 0f)
        {
            return new MeleeMoves.Frame { grip = hand, rotation = Quaternion.LookRotation(points, -edge), slide = -right };
        }

        static MeleeMoves.Frame Body(this MeleeMoves.Frame frame, float turn, float lean, float hips, float step)
        {
            frame.turn = turn;
            frame.lean = lean;
            frame.hips = hips;
            frame.step = step;
            return frame;
        }

        static MeleeMoves.Frame Elbows(this MeleeMoves.Frame frame, Vector3 right, Vector3 left = default)
        {
            frame.rightElbow = right;
            frame.leftElbow = left;
            return frame;
        }

        static MeleeMoves.Frame Onto(this MeleeMoves.Frame frame, float length, float edge, float depth) => MeleeMoves.Land(frame, edge, length, new Vector3(0f, 0f, depth));

        static MeleeTool Axe()
        {
            const float butt = -0.128f;
            const float edge = 0.13f;
            const float length = 0.378f;
            return new MeleeTool
            {
                rest = Hold(V(0.19f, -0.185f, 0.46f), V(-0.17f, 0.83f, 0.53f), V(-0.62f, -0.2f, 0.74f), 0.03f, butt),
                run = Hold(V(0.13f, -0.2f, 0.42f), V(-0.62f, 0.5f, 0.6f), V(-0.5f, -0.8f, 0.2f), 0.06f, butt),
                low = Hold(V(0.17f, -0.17f, 0.4f), V(-0.32f, 0.35f, 0.88f), V(-0.6f, -0.7f, 0.1f), 0.05f, butt),
                draw = Hold(V(0.16f, -0.5f, 0.32f), V(0.5f, -0.2f, 0.84f), V(-0.3f, -0.9f, 0f), 0.05f, butt),
                heft = 0.75f,
                force = 1.15f,
                pause = 0.09f,
                voice = 0.9f,
                bites = MeleeSurface.Wood,
                trailFrom = 0.3f,
                trailTo = 0.44f,
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Hold(V(0.22f, -0.01f, 0.41f), V(0.3f, 0.88f, -0.36f), V(-0.3f, 0.35f, 0.9f), 0.12f, butt).Body(24f, -6f, 10f, 0.1f),
                        hit = Hold(default, V(-0.42f, 0.4f, 0.81f), V(-0.6f, -0.62f, 0.2f), -0.045f, butt).Onto(length, edge, 0.72f).Body(-16f, 12f, -8f, 0.8f).Elbows(V(0f, -0.08f, 0.16f)),
                        through = Hold(V(-0.05f, -0.2f, 0.46f), V(-0.8f, -0.36f, 0.48f), V(-0.35f, -0.8f, -0.5f), -0.045f, butt).Body(-30f, 18f, -14f, 1f),
                        bounce = Hold(V(0.18f, -0.17f, 0.36f), V(-0.26f, 0.7f, 0.66f), V(-0.7f, -0.4f, 0.55f), -0.02f, butt).Body(-8f, 8f, -4f, 0.7f).Elbows(V(0.02f, -0.04f, 0.1f)),
                        bow = V(0.04f, 0.02f, 0.04f)
                    },
                    new MeleeBlow
                    {
                        top = Hold(V(0.25f, -0.05f, 0.4f), V(0.62f, 0.72f, -0.3f), V(-0.4f, 0.1f, 0.9f), 0.12f, butt).Body(28f, -4f, 12f, 0.1f),
                        hit = Hold(default, V(-0.5f, 0.24f, 0.83f), V(-0.74f, -0.45f, -0.1f), -0.045f, butt).Onto(length, edge, 0.72f).Body(-18f, 10f, -9f, 0.8f).Elbows(V(0f, -0.08f, 0.16f)),
                        through = Hold(V(-0.1f, -0.17f, 0.44f), V(-0.92f, -0.12f, 0.36f), V(-0.4f, -0.5f, -0.76f), -0.045f, butt).Body(-34f, 14f, -16f, 1f),
                        bounce = Hold(V(0.2f, -0.16f, 0.36f), V(-0.24f, 0.55f, 0.8f), V(-0.8f, -0.4f, 0.3f), -0.02f, butt).Body(-8f, 8f, -4f, 0.7f).Elbows(V(0.02f, -0.04f, 0.1f)),
                        bow = V(0.05f, 0f, 0.04f),
                        push = V(0.6f, -0.8f, 0.6f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Hold(V(0.2f, -0.12f, 0.36f), V(0.02f, 0.75f, 0.66f), V(-0.4f, -0.4f, 0.8f), 0.08f, butt),
                    hit = Hold(default, V(-0.4f, 0.25f, 0.88f), V(-0.5f, -0.85f, 0f), 0f, butt).Onto(length, edge, 0.72f),
                    through = Hold(V(0.06f, -0.18f, 0.46f), V(-0.45f, -0.1f, 0.88f), V(-0.4f, -0.9f, -0.2f), 0f, butt),
                    bounce = Hold(V(0.17f, -0.15f, 0.38f), V(-0.3f, 0.45f, 0.84f), V(-0.5f, -0.75f, 0.2f), 0.02f, butt)
                }
            };
        }

        static MeleeTool Pick()
        {
            const float butt = -0.128f;
            const float edge = 0.245f;
            const float length = 0.316f;
            return new MeleeTool
            {
                rest = Hold(V(0.2f, -0.185f, 0.47f), V(-0.12f, 0.85f, 0.51f), V(-0.72f, -0.25f, 0.6f), 0.03f, butt),
                run = Hold(V(0.13f, -0.2f, 0.42f), V(-0.62f, 0.5f, 0.6f), V(-0.5f, -0.8f, 0.2f), 0.06f, butt),
                low = Hold(V(0.17f, -0.17f, 0.4f), V(-0.32f, 0.35f, 0.88f), V(-0.6f, -0.7f, 0.1f), 0.05f, butt),
                draw = Hold(V(0.16f, -0.5f, 0.32f), V(0.5f, -0.2f, 0.84f), V(-0.3f, -0.9f, 0f), 0.05f, butt),
                heft = 0.85f,
                force = 1.3f,
                pause = 0.075f,
                voice = 0.84f,
                bites = MeleeSurface.Rock,
                trailFrom = 0.28f,
                trailTo = 0.4f,
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Hold(V(0.17f, 0.0f, 0.42f), V(0.16f, 0.86f, -0.5f), V(-0.15f, 0.45f, 0.88f), 0.13f, butt).Body(14f, -9f, 6f, 0.1f),
                        hit = Hold(default, V(-0.24f, 0.78f, 0.58f), V(-0.12f, -0.6f, 0.79f), -0.045f, butt).Onto(length, edge, 0.74f).Body(-8f, 16f, -4f, 0.8f),
                        through = Hold(V(0.05f, -0.21f, 0.46f), V(-0.2f, -0.42f, 0.88f), V(-0.05f, -0.9f, -0.42f), -0.045f, butt).Body(-14f, 24f, -7f, 1f),
                        bounce = Hold(V(0.12f, -0.15f, 0.38f), V(-0.2f, 0.9f, 0.36f), V(-0.2f, -0.3f, 0.92f), -0.02f, butt).Body(-3f, 9f, -2f, 0.7f),
                        bow = V(0.02f, 0.03f, 0.05f),
                        push = V(1.3f, -0.15f, 0.2f)
                    },
                    new MeleeBlow
                    {
                        top = Hold(V(0.2f, -0.01f, 0.42f), V(0.32f, 0.82f, -0.46f), V(-0.25f, 0.4f, 0.88f), 0.13f, butt).Body(18f, -8f, 8f, 0.1f),
                        hit = Hold(default, V(-0.36f, 0.72f, 0.6f), V(-0.25f, -0.6f, 0.75f), -0.045f, butt).Onto(length, edge, 0.74f).Body(-11f, 15f, -5f, 0.8f),
                        through = Hold(V(0.0f, -0.21f, 0.46f), V(-0.42f, -0.38f, 0.82f), V(-0.2f, -0.88f, -0.42f), -0.045f, butt).Body(-18f, 22f, -9f, 1f),
                        bounce = Hold(V(0.14f, -0.15f, 0.38f), V(-0.28f, 0.86f, 0.42f), V(-0.3f, -0.3f, 0.9f), -0.02f, butt).Body(-4f, 9f, -2f, 0.7f),
                        bow = V(0.03f, 0.02f, 0.05f),
                        push = V(1.2f, -0.4f, 0.4f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Hold(V(0.19f, -0.12f, 0.36f), V(0.05f, 0.85f, 0.52f), V(-0.3f, -0.4f, 0.86f), 0.08f, butt),
                    hit = Hold(default, V(-0.32f, 0.6f, 0.73f), V(-0.2f, -0.75f, 0.63f), 0f, butt).Onto(length, edge, 0.74f),
                    through = Hold(V(0.08f, -0.18f, 0.46f), V(-0.35f, 0f, 0.93f), V(-0.2f, -0.97f, 0f), 0f, butt),
                    bounce = Hold(V(0.17f, -0.15f, 0.38f), V(-0.25f, 0.65f, 0.72f), V(-0.4f, -0.65f, 0.5f), 0.02f, butt)
                }
            };
        }

        static MeleeTool Hammer()
        {
            const float hold = -0.022f;
            const float edge = 0.08f;
            const float length = 0.221f;
            return new MeleeTool
            {
                rest = Single(V(0.19f, -0.15f, 0.42f), V(-0.24f, 0.78f, 0.58f), V(-0.72f, -0.3f, 0.62f), hold),
                run = Single(V(0.17f, -0.17f, 0.37f), V(-0.45f, 0.45f, 0.77f), V(-0.5f, -0.8f, 0.3f), hold),
                low = Single(V(0.17f, -0.15f, 0.38f), V(-0.3f, 0.4f, 0.86f), V(-0.5f, -0.8f, 0.2f), hold),
                draw = Single(V(0.24f, -0.4f, 0.26f), V(0.4f, -0.5f, 0.77f), V(-0.3f, -0.9f, 0f), hold),
                drawPace = 17f,
                heft = 0.3f,
                force = 0.75f,
                pause = 0.045f,
                voice = 1.06f,
                bites = MeleeSurface.Wood,
                trailFrom = 0.16f,
                trailTo = 0.24f,
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Single(V(0.19f, -0.05f, 0.38f), V(0.14f, 0.96f, -0.24f), V(-0.2f, 0.25f, 0.95f), hold).Body(10f, -3f, 4f, 0f),
                        hit = Single(default, V(-0.32f, 0.6f, 0.73f), V(-0.2f, -0.72f, 0.66f), hold).Onto(length, edge, 0.66f).Body(-7f, 7f, -3f, 0.4f),
                        through = Single(V(0.06f, -0.17f, 0.45f), V(-0.4f, -0.1f, 0.91f), V(-0.2f, -0.97f, -0.1f), hold).Body(-10f, 10f, -4f, 0.5f),
                        bounce = Single(V(0.12f, -0.085f, 0.41f), V(-0.2f, 0.88f, 0.42f), V(-0.3f, -0.3f, 0.9f), hold).Body(-2f, 3f, 0f, 0.3f),
                        bow = V(0.01f, 0.02f, 0.03f),
                        push = V(0.7f, -0.25f, 0.2f),
                        after = 0.13f,
                        back = 0.075f,
                        loose = 15f
                    },
                    new MeleeBlow
                    {
                        top = Single(V(0.22f, -0.07f, 0.37f), V(0.4f, 0.88f, -0.2f), V(-0.35f, 0.2f, 0.9f), hold).Body(13f, -3f, 5f, 0f),
                        hit = Single(default, V(-0.45f, 0.5f, 0.74f), V(-0.4f, -0.7f, 0.58f), hold).Onto(length, edge, 0.66f).Body(-8f, 6f, -3f, 0.4f),
                        through = Single(V(0.02f, -0.17f, 0.45f), V(-0.6f, -0.1f, 0.79f), V(-0.35f, -0.92f, -0.1f), hold).Body(-12f, 9f, -5f, 0.5f),
                        bounce = Single(V(0.15f, -0.085f, 0.41f), V(-0.22f, 0.84f, 0.48f), V(-0.45f, -0.3f, 0.84f), hold).Body(-2f, 3f, 0f, 0.3f),
                        bow = V(0.02f, 0.01f, 0.03f),
                        push = V(0.6f, -0.4f, 0.3f),
                        after = 0.13f,
                        back = 0.075f,
                        loose = 15f
                    }
                },
                stab = new MeleeBlow
                {
                    top = Single(V(0.18f, -0.1f, 0.35f), V(0f, 0.85f, 0.52f), V(-0.3f, -0.3f, 0.9f), hold),
                    hit = Single(default, V(-0.32f, 0.5f, 0.8f), V(-0.2f, -0.8f, 0.57f), hold).Onto(length, edge, 0.66f),
                    through = Single(V(0.07f, -0.16f, 0.46f), V(-0.35f, 0f, 0.93f), V(-0.2f, -0.97f, 0f), hold),
                    bounce = Single(V(0.15f, -0.12f, 0.39f), V(-0.25f, 0.6f, 0.76f), V(-0.35f, -0.7f, 0.6f), hold)
                }
            };
        }

        static MeleeTool Bat()
        {
            const float right = 0.012f;
            const float left = -0.068f;
            return new MeleeTool
            {
                rest = Hold(V(0.17f, -0.18f, 0.44f), V(0.12f, 0.84f, 0.53f), V(-0.8f, 0f, 0.6f), right, left),
                run = Hold(V(0.14f, -0.195f, 0.42f), V(0.45f, 0.7f, 0.55f), V(-0.8f, 0f, 0.6f), right, left),
                low = Hold(V(0.16f, -0.16f, 0.4f), V(-0.2f, 0.3f, 0.93f), V(-0.8f, 0f, 0f), right, left),
                draw = Hold(V(0.14f, -0.5f, 0.32f), V(0.6f, -0.1f, 0.8f), V(-0.8f, 0f, 0.6f), right, left),
                heft = 0.6f,
                force = 1.2f,
                pause = 0.07f,
                voice = 0.88f,
                trailFrom = 0.34f,
                trailTo = 0.6f,
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Hold(V(0.21f, -0.06f, 0.36f), V(0.72f, 0.6f, -0.35f), V(-0.4f, 0.2f, 0.9f), right, left).Body(34f, -3f, 16f, 0.1f),
                        hit = Hold(default, V(-0.32f, 0.22f, 0.92f), V(-0.95f, 0f, -0.3f), right, left).Onto(0.48f, 0.035f, 0.8f).Body(-12f, 7f, -8f, 0.8f),
                        through = Hold(V(-0.15f, -0.1f, 0.4f), V(-0.93f, 0.3f, -0.15f), V(0.1f, 0f, -0.99f), right, left).Body(-46f, 6f, -22f, 1f),
                        bounce = Hold(V(0.16f, -0.12f, 0.36f), V(-0.05f, 0.4f, 0.91f), V(-0.95f, 0f, -0.1f), right, left).Body(-4f, 4f, -3f, 0.7f),
                        bow = V(0f, -0.03f, 0.03f),
                        past = V(0f, 0f, 0.05f),
                        push = V(0.15f, -1.3f, 0.7f),
                        after = 0.2f
                    },
                    new MeleeBlow
                    {
                        top = Hold(V(0.16f, 0f, 0.4f), V(0.2f, 0.86f, -0.46f), V(-0.2f, 0.4f, 0.9f), right, left).Body(18f, -9f, 8f, 0.1f),
                        hit = Hold(default, V(-0.2f, 0.3f, 0.93f), V(-0.3f, -0.9f, 0.2f), right, left).Onto(0.48f, 0.035f, 0.8f).Body(-9f, 15f, -5f, 0.9f),
                        through = Hold(V(0f, -0.2f, 0.45f), V(-0.45f, -0.45f, 0.77f), V(-0.2f, -0.8f, -0.5f), right, left).Body(-18f, 22f, -9f, 1f),
                        bounce = Hold(V(0.13f, -0.13f, 0.38f), V(-0.12f, 0.6f, 0.79f), V(-0.3f, -0.7f, 0.5f), right, left).Body(-4f, 9f, -2f, 0.7f),
                        bow = V(0.01f, 0.03f, 0.04f),
                        push = V(1.3f, -0.2f, 0.3f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Hold(V(0.18f, -0.13f, 0.3f), V(-0.12f, 0.35f, 0.93f), V(-0.8f, 0f, 0f), right, left),
                    hit = Hold(V(0.1f, -0.13f, 0.46f), V(-0.1f, 0.13f, 0.98f), V(-0.8f, 0f, 0f), right, left),
                    through = Hold(V(0.08f, -0.13f, 0.48f), V(-0.12f, 0.1f, 0.98f), V(-0.8f, 0f, 0f), right, left),
                    bounce = Hold(V(0.13f, -0.14f, 0.4f), V(-0.12f, 0.22f, 0.97f), V(-0.8f, 0f, 0f), right, left)
                }
            };
        }

        static MeleeTool Machete()
        {
            const float middle = 0.35f;
            const float edge = 0.035f;
            return new MeleeTool
            {
                rest = Single(V(0.19f, -0.165f, 0.42f), V(-0.24f, 0.78f, 0.58f), V(-0.7f, -0.35f, 0.62f)),
                run = Single(V(0.17f, -0.17f, 0.37f), V(-0.6f, 0.35f, 0.72f), V(-0.4f, -0.88f, 0.1f)),
                low = Single(V(0.17f, -0.15f, 0.38f), V(-0.28f, 0.28f, 0.92f), V(-0.6f, -0.78f, 0f)),
                draw = Single(V(-0.04f, -0.36f, 0.26f), V(-0.55f, -0.6f, 0.58f), V(0.5f, -0.8f, 0f)),
                drawPace = 15f,
                heft = 0.3f,
                force = 0.8f,
                pause = 0.05f,
                voice = 0.96f,
                trailFrom = 0.2f,
                trailTo = 0.48f,
                blows = new[]
                {
                    new MeleeBlow
                    {
                        flow = 0.85f,
                        top = Single(V(0.24f, -0.01f, 0.37f), V(0.5f, 0.82f, -0.28f), V(-0.3f, 0.45f, 0.84f)).Body(26f, -4f, 11f, 0.1f),
                        hit = Single(default, V(-0.42f, 0.34f, 0.84f), V(-0.75f, -0.66f, 0f)).Onto(middle, edge, 0.74f).Body(-14f, 9f, -7f, 0.7f),
                        through = Single(V(-0.1f, -0.145f, 0.44f), V(-0.86f, -0.24f, 0.45f), V(-0.3f, -0.6f, -0.74f)).Body(-34f, 12f, -15f, 0.9f),
                        bounce = Single(V(0.13f, -0.11f, 0.4f), V(-0.2f, 0.6f, 0.77f), V(-0.75f, -0.55f, 0.2f)).Body(-5f, 6f, -2f, 0.6f),
                        bow = V(0.02f, 0.02f, 0.05f),
                        past = V(0f, 0f, 0.04f),
                        push = V(0.5f, -0.9f, 0.6f)
                    },
                    new MeleeBlow
                    {
                        flow = 0.85f,
                        top = Single(V(-0.12f, -0.05f, 0.39f), V(-0.78f, 0.6f, -0.15f), V(0.2f, 0.5f, 0.84f)).Body(-28f, 0f, -12f, 0.3f).Elbows(V(-0.05f, 0.05f, 0.05f)),
                        hit = Single(default, V(0.2f, 0.3f, 0.93f), V(0.85f, -0.5f, 0f)).Onto(middle, edge, 0.74f).Body(8f, 8f, 4f, 0.7f),
                        through = Single(V(0.21f, -0.13f, 0.44f), V(0.72f, 0.06f, 0.69f), V(0.45f, -0.5f, -0.74f)).Body(28f, 8f, 12f, 0.9f),
                        bounce = Single(V(0.02f, -0.12f, 0.4f), V(-0.05f, 0.55f, 0.83f), V(0.8f, -0.5f, 0.3f)).Body(2f, 6f, 1f, 0.6f),
                        bow = V(-0.02f, 0.01f, 0.04f),
                        past = V(0f, 0f, 0.04f),
                        push = V(0.35f, 0.9f, -0.6f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Single(V(0.19f, -0.14f, 0.3f), V(-0.12f, 0.24f, 0.96f), V(-0.6f, -0.8f, 0f)),
                    hit = Single(V(0.07f, -0.1f, 0.5f), V(-0.1f, 0.13f, 0.98f), V(-0.6f, -0.8f, 0f)),
                    through = Single(V(0.055f, -0.1f, 0.52f), V(-0.12f, 0.1f, 0.98f), V(-0.6f, -0.8f, 0f)),
                    bounce = Single(V(0.12f, -0.12f, 0.42f), V(-0.16f, 0.2f, 0.96f), V(-0.6f, -0.8f, 0f))
                }
            };
        }

        static MeleeTool Knife()
        {
            const float middle = 0.18f;
            return new MeleeTool
            {
                rest = Single(V(0.18f, -0.14f, 0.38f), V(-0.24f, 0.78f, 0.58f), V(-0.72f, -0.5f, 0.4f)).Elbows(V(0.1f, 0.06f, 0.04f)),
                run = Single(V(0.17f, -0.155f, 0.33f), V(-0.55f, 0.3f, 0.78f), V(-0.4f, -0.9f, 0f)),
                low = Single(V(0.16f, -0.13f, 0.36f), V(-0.3f, 0.25f, 0.92f), V(-0.6f, -0.78f, 0f)),
                draw = Single(V(0.05f, -0.34f, 0.22f), V(-0.3f, -0.8f, 0.5f), V(-0.4f, 0.3f, 0.86f)),
                drawPace = 19f,
                heft = 0.12f,
                force = 0.55f,
                pause = 0.035f,
                voice = 1.14f,
                trailFrom = 0.09f,
                trailTo = 0.22f,
                blows = new[]
                {
                    new MeleeBlow
                    {
                        flow = 0.85f,
                        top = Single(V(0.23f, -0.05f, 0.32f), V(0.35f, 0.75f, 0.55f), V(-0.6f, 0.2f, 0.77f)).Body(18f, -2f, 7f, 0f),
                        hit = Single(default, V(-0.35f, 0.32f, 0.88f), V(-0.8f, -0.6f, 0f)).Onto(middle, 0.012f, 0.62f).Body(-9f, 6f, -4f, 0.6f),
                        through = Single(V(-0.13f, -0.14f, 0.4f), V(-0.85f, -0.2f, 0.48f), V(-0.35f, -0.5f, -0.79f)).Body(-24f, 8f, -10f, 0.7f),
                        bounce = Single(V(0.09f, -0.09f, 0.41f), V(-0.2f, 0.45f, 0.87f), V(-0.8f, -0.55f, 0.1f)).Body(-3f, 4f, 0f, 0.4f),
                        push = V(0.25f, -0.7f, 0.45f),
                        wind = 0.45f,
                        after = 0.12f,
                        back = 0.07f,
                        loose = 17f
                    },
                    new MeleeBlow
                    {
                        flow = 0.85f,
                        top = Single(V(-0.12f, -0.07f, 0.35f), V(-0.8f, 0.45f, 0.4f), V(0.4f, 0.1f, 0.9f)).Body(-20f, 0f, -8f, 0.3f),
                        hit = Single(default, V(0.18f, 0.28f, 0.94f), V(0.88f, -0.45f, 0f)).Onto(middle, 0.012f, 0.62f).Body(6f, 6f, 3f, 0.6f),
                        through = Single(V(0.24f, -0.11f, 0.38f), V(0.85f, 0f, 0.52f), V(0.45f, -0.4f, -0.8f)).Body(20f, 6f, 8f, 0.7f),
                        bounce = Single(V(0f, -0.09f, 0.41f), V(-0.02f, 0.42f, 0.9f), V(0.85f, -0.45f, 0.2f)).Body(2f, 4f, 0f, 0.4f),
                        push = V(0.2f, 0.7f, -0.45f),
                        wind = 0.45f,
                        after = 0.12f,
                        back = 0.07f,
                        loose = 17f
                    },
                    new MeleeBlow
                    {
                        flow = 0.85f,
                        top = Single(V(0.2f, -0.11f, 0.24f), V(-0.15f, 0.2f, 0.97f), V(-0.3f, -0.95f, 0f)).Body(24f, -4f, 10f, 0f),
                        hit = Single(V(0.045f, -0.065f, 0.55f), V(-0.06f, 0.1f, 0.99f), V(-0.55f, -0.83f, 0f)).Body(-18f, 10f, -8f, 0.9f),
                        through = Single(V(0.035f, -0.065f, 0.57f), V(-0.07f, 0.08f, 0.99f), V(-0.6f, -0.8f, 0f)).Body(-20f, 11f, -9f, 0.9f),
                        bounce = Single(V(0.08f, -0.085f, 0.46f), V(-0.1f, 0.16f, 0.98f), V(-0.55f, -0.83f, 0f)).Body(-8f, 6f, -3f, 0.6f),
                        push = V(-0.5f, -0.35f, 0.2f),
                        wind = 0.5f,
                        lag = 1.5f,
                        after = 0.1f,
                        back = 0.07f,
                        loose = 17f
                    }
                },
                stab = new MeleeBlow
                {
                    top = Single(V(0.18f, -0.12f, 0.28f), V(-0.12f, 0.2f, 0.97f), V(-0.6f, -0.8f, 0f)),
                    hit = Single(V(0.05f, -0.075f, 0.53f), V(-0.07f, 0.1f, 0.99f), V(-0.6f, -0.8f, 0f)),
                    through = Single(V(0.04f, -0.075f, 0.55f), V(-0.08f, 0.08f, 0.99f), V(-0.6f, -0.8f, 0f)),
                    bounce = Single(V(0.1f, -0.1f, 0.43f), V(-0.14f, 0.18f, 0.97f), V(-0.6f, -0.8f, 0f)),
                    loose = 16f
                }
            };
        }
    }
}
