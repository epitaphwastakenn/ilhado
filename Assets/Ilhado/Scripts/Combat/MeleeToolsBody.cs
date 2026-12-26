using UnityEngine;

namespace Ilhado
{
    public static partial class MeleeTools
    {
        static MeleeTool Bodily(MeleeTool tool)
        {
            tool.rest.body = tool.run.body = tool.low.body = tool.draw.body = true;
            foreach (MeleeBlow blow in tool.blows) Bodily(blow);
            Bodily(tool.stab);
            return tool;
        }

        static void Bodily(MeleeBlow blow) => blow.top.body = blow.hit.body = blow.through.body = blow.bounce.body = true;

        static MeleeTool AxeBody()
        {
            const float butt = -0.128f;
            return Bodily(new MeleeTool
            {
                rest = Hold(V(0.03f, -0.2f, 0.27f), V(0.62f, 0.68f, 0.28f), V(0.3f, -0.4f, 0.8f), 0.06f, butt),
                run = Hold(V(0.02f, -0.24f, 0.22f), V(0.84f, 0.46f, 0.2f), V(0.3f, -0.6f, 0.7f), 0.08f, butt),
                low = Hold(V(0.05f, 0.02f, 0.32f), V(0.1f, 0.5f, 0.85f), V(0f, -0.8f, 0.5f), 0.05f, butt),
                draw = Hold(V(0.16f, 0.1f, -0.1f), V(0.3f, 0.8f, -0.4f), V(0f, 0.3f, 0.9f), 0.05f, butt),
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Hold(V(0.24f, 0.24f, 0.02f), V(0.22f, 0.58f, -0.78f), V(-0.2f, 0.7f, 0.6f), 0.12f, butt).Body(36f, -9f, 16f, 0.12f),
                        hit = Hold(V(-0.05f, -0.1f, 0.4f), V(-0.4f, 0.24f, 0.88f), V(-0.55f, -0.8f, 0f), -0.045f, butt).Body(-8f, 14f, -6f, 0.85f),
                        through = Hold(V(-0.2f, -0.36f, 0.28f), V(-0.66f, -0.52f, 0.54f), V(-0.4f, -0.6f, -0.7f), -0.045f, butt).Body(-26f, 24f, -14f, 1f),
                        bounce = Hold(V(0.0f, -0.14f, 0.36f), V(-0.2f, 0.6f, 0.77f), V(-0.4f, -0.6f, 0.6f), -0.02f, butt).Body(-2f, 8f, -2f, 0.7f),
                        bow = V(0f, 0.1f, 0.12f)
                    },
                    new MeleeBlow
                    {
                        top = Hold(V(0.25f, 0.12f, 0.02f), V(0.6f, 0.36f, -0.7f), V(0.2f, 0.4f, 0.9f), 0.12f, butt).Body(42f, -4f, 20f, 0.12f),
                        hit = Hold(V(-0.05f, -0.12f, 0.4f), V(-0.42f, 0.06f, 0.9f), V(-0.85f, -0.4f, -0.3f), -0.045f, butt).Body(-10f, 11f, -8f, 0.85f),
                        through = Hold(V(-0.24f, -0.24f, 0.28f), V(-0.9f, -0.16f, 0.4f), V(-0.4f, -0.4f, -0.8f), -0.045f, butt).Body(-32f, 16f, -18f, 1f),
                        bounce = Hold(V(0.0f, -0.15f, 0.36f), V(-0.12f, 0.45f, 0.88f), V(-0.8f, -0.4f, 0.2f), -0.02f, butt).Body(-2f, 7f, -2f, 0.7f),
                        bow = V(0.06f, 0f, 0.12f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Hold(V(0.1f, 0.1f, 0.26f), V(0.1f, 0.85f, 0.5f), V(0f, -0.4f, 0.9f), 0.08f, butt),
                    hit = Hold(V(0f, 0.04f, 0.42f), V(-0.15f, 0.2f, 0.97f), V(-0.2f, -0.95f, 0.1f), 0f, butt),
                    through = Hold(V(-0.02f, 0f, 0.42f), V(-0.2f, -0.05f, 0.97f), V(-0.2f, -0.95f, 0f), 0f, butt),
                    bounce = Hold(V(0.03f, 0.04f, 0.36f), V(0f, 0.45f, 0.88f), V(-0.1f, -0.85f, 0.4f), 0.02f, butt)
                }
            });
        }

        static MeleeTool PickBody()
        {
            const float butt = -0.128f;
            return Bodily(new MeleeTool
            {
                rest = Hold(V(0.03f, -0.2f, 0.27f), V(0.6f, 0.7f, 0.26f), V(0.3f, -0.3f, 0.85f), 0.06f, butt),
                run = Hold(V(0.02f, -0.24f, 0.22f), V(0.84f, 0.46f, 0.2f), V(0.3f, -0.6f, 0.7f), 0.08f, butt),
                low = Hold(V(0.05f, 0.02f, 0.32f), V(0.1f, 0.5f, 0.85f), V(0f, -0.8f, 0.5f), 0.05f, butt),
                draw = Hold(V(0.16f, 0.1f, -0.1f), V(0.3f, 0.8f, -0.4f), V(0f, 0.3f, 0.9f), 0.05f, butt),
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Hold(V(0.22f, 0.32f, 0.02f), V(0.12f, 0.5f, -0.86f), V(0f, 0.85f, 0.5f), 0.13f, butt).Body(30f, -13f, 10f, 0.12f),
                        hit = Hold(V(-0.05f, -0.07f, 0.4f), V(-0.1f, 0.46f, 0.88f), V(0f, -0.88f, 0.46f), -0.045f, butt).Body(-3f, 20f, -3f, 0.85f),
                        through = Hold(V(-0.08f, -0.4f, 0.3f), V(-0.14f, -0.5f, 0.85f), V(0f, -0.85f, -0.5f), -0.045f, butt).Body(-10f, 32f, -6f, 1f),
                        bounce = Hold(V(-0.02f, -0.09f, 0.38f), V(-0.04f, 0.74f, 0.67f), V(0f, -0.65f, 0.75f), -0.02f, butt).Body(0f, 11f, 0f, 0.7f),
                        bow = V(0f, 0.14f, 0.12f)
                    },
                    new MeleeBlow
                    {
                        top = Hold(V(0.25f, 0.26f, 0.02f), V(0.3f, 0.5f, -0.8f), V(0f, 0.8f, 0.55f), 0.13f, butt).Body(36f, -11f, 14f, 0.12f),
                        hit = Hold(V(-0.05f, -0.09f, 0.4f), V(-0.24f, 0.4f, 0.88f), V(-0.2f, -0.88f, 0.4f), -0.045f, butt).Body(-6f, 18f, -5f, 0.85f),
                        through = Hold(V(-0.14f, -0.4f, 0.29f), V(-0.34f, -0.5f, 0.8f), V(-0.2f, -0.85f, -0.5f), -0.045f, butt).Body(-16f, 30f, -9f, 1f),
                        bounce = Hold(V(-0.01f, -0.1f, 0.38f), V(-0.1f, 0.7f, 0.7f), V(-0.1f, -0.7f, 0.7f), -0.02f, butt).Body(0f, 11f, 0f, 0.7f),
                        bow = V(0.02f, 0.12f, 0.12f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Hold(V(0.1f, 0.12f, 0.26f), V(0.1f, 0.9f, 0.42f), V(0f, -0.4f, 0.9f), 0.08f, butt),
                    hit = Hold(V(0f, 0.06f, 0.42f), V(-0.12f, 0.4f, 0.9f), V(-0.1f, -0.9f, 0.4f), 0f, butt),
                    through = Hold(V(-0.02f, 0f, 0.42f), V(-0.16f, 0f, 0.98f), V(-0.1f, -0.98f, 0f), 0f, butt),
                    bounce = Hold(V(0.03f, 0.04f, 0.36f), V(0f, 0.6f, 0.8f), V(0f, -0.8f, 0.6f), 0.02f, butt)
                }
            });
        }

        static MeleeTool HammerBody()
        {
            const float hold = -0.022f;
            return Bodily(new MeleeTool
            {
                rest = Single(V(0.17f, -0.3f, 0.2f), V(-0.12f, 0.6f, 0.79f), V(0f, -0.79f, 0.6f), hold),
                run = Single(V(0.17f, -0.27f, 0.2f), V(-0.1f, 0.8f, 0.58f), V(0f, -0.58f, 0.8f), hold),
                low = Single(V(0.12f, 0f, 0.34f), V(0f, 0.4f, 0.92f), V(0f, -0.92f, 0.4f), hold),
                draw = Single(V(0.2f, -0.44f, 0f), V(0f, -0.6f, 0.8f), V(0f, -0.8f, -0.6f), hold),
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Single(V(0.23f, 0.18f, 0.08f), V(0.12f, 0.9f, -0.42f), V(0f, 0.42f, 0.9f), hold).Body(18f, -4f, 7f, 0f),
                        hit = Single(V(0.02f, 0f, 0.44f), V(-0.16f, 0.34f, 0.93f), V(-0.1f, -0.93f, 0.34f), hold).Body(-8f, 8f, -4f, 0.4f),
                        through = Single(V(-0.02f, -0.24f, 0.4f), V(-0.2f, -0.3f, 0.93f), V(-0.1f, -0.93f, -0.3f), hold).Body(-14f, 13f, -6f, 0.5f),
                        bounce = Single(V(0.05f, 0.06f, 0.4f), V(-0.06f, 0.76f, 0.64f), V(0f, -0.64f, 0.76f), hold).Body(-1f, 4f, 0f, 0.3f),
                        bow = V(0f, 0.08f, 0.08f)
                    },
                    new MeleeBlow
                    {
                        top = Single(V(0.27f, 0.12f, 0.08f), V(0.34f, 0.84f, -0.42f), V(0f, 0.42f, 0.9f), hold).Body(22f, -4f, 9f, 0f),
                        hit = Single(V(0.02f, -0.02f, 0.44f), V(-0.26f, 0.28f, 0.92f), V(-0.4f, -0.86f, 0.3f), hold).Body(-9f, 7f, -4f, 0.4f),
                        through = Single(V(-0.06f, -0.22f, 0.39f), V(-0.4f, -0.3f, 0.86f), V(-0.4f, -0.85f, -0.3f), hold).Body(-16f, 12f, -7f, 0.5f),
                        bounce = Single(V(0.06f, 0.05f, 0.4f), V(-0.1f, 0.72f, 0.68f), V(-0.1f, -0.68f, 0.72f), hold).Body(-1f, 4f, 0f, 0.3f),
                        bow = V(0.02f, 0.06f, 0.08f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Single(V(0.14f, 0.12f, 0.26f), V(0f, 0.85f, 0.5f), V(0f, -0.5f, 0.85f), hold),
                    hit = Single(V(0.04f, 0.04f, 0.46f), V(-0.1f, 0.3f, 0.95f), V(0f, -0.95f, 0.3f), hold),
                    through = Single(V(0.03f, 0f, 0.46f), V(-0.1f, 0f, 1f), V(0f, -1f, 0f), hold),
                    bounce = Single(V(0.08f, 0.04f, 0.38f), V(0f, 0.6f, 0.8f), V(0f, -0.8f, 0.6f), hold)
                }
            });
        }

        static MeleeTool BatBody()
        {
            const float right = 0.012f;
            const float left = -0.068f;
            return Bodily(new MeleeTool
            {
                rest = Hold(V(0.1f, -0.2f, 0.22f), V(0.34f, 0.86f, -0.36f), V(-0.8f, 0.3f, 0.4f), right, left),
                run = Hold(V(0.08f, -0.22f, 0.2f), V(0.5f, 0.78f, -0.36f), V(-0.8f, 0.3f, 0.4f), right, left),
                low = Hold(V(0.06f, 0.02f, 0.34f), V(0f, 0.35f, 0.94f), V(-1f, 0f, 0f), right, left),
                draw = Hold(V(0.16f, 0.1f, -0.1f), V(0.3f, 0.8f, -0.5f), V(-1f, 0f, 0f), right, left),
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Hold(V(0.24f, 0.1f, 0.03f), V(0.42f, 0.66f, -0.62f), V(-0.6f, 0.2f, 0.7f), right, left).Body(46f, -5f, 24f, 0.15f),
                        hit = Hold(V(-0.06f, -0.08f, 0.42f), V(0f, 0.08f, 1f), V(-1f, 0f, 0f), right, left).Body(-10f, 8f, -8f, 0.9f),
                        through = Hold(V(-0.3f, 0.06f, 0.24f), V(-0.8f, 0.36f, -0.48f), V(0.4f, 0f, -0.9f), right, left).Body(-54f, 4f, -30f, 1f),
                        bounce = Hold(V(0.02f, -0.08f, 0.38f), V(0.2f, 0.3f, 0.93f), V(-1f, 0f, 0.2f), right, left).Body(2f, 4f, 0f, 0.7f),
                        bow = V(0.04f, -0.06f, 0.1f),
                        past = V(0f, 0f, 0.12f)
                    },
                    new MeleeBlow
                    {
                        top = Hold(V(0.22f, 0.3f, 0.03f), V(0.14f, 0.54f, -0.83f), V(0f, 0.83f, 0.54f), right, left).Body(30f, -12f, 12f, 0.12f),
                        hit = Hold(V(-0.05f, -0.05f, 0.42f), V(-0.06f, 0.24f, 0.97f), V(0f, -0.97f, 0.24f), right, left).Body(-4f, 18f, -4f, 0.9f),
                        through = Hold(V(-0.1f, -0.38f, 0.32f), V(-0.2f, -0.5f, 0.84f), V(0f, -0.84f, -0.5f), right, left).Body(-12f, 30f, -8f, 1f),
                        bounce = Hold(V(0f, -0.07f, 0.38f), V(0f, 0.6f, 0.8f), V(0f, -0.8f, 0.6f), right, left).Body(0f, 10f, 0f, 0.7f),
                        bow = V(0f, 0.12f, 0.12f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Hold(V(0.08f, 0.04f, 0.26f), V(0f, 0.4f, 0.92f), V(-1f, 0f, 0f), right, left),
                    hit = Hold(V(0f, 0.04f, 0.42f), V(0f, 0.12f, 0.99f), V(-1f, 0f, 0f), right, left),
                    through = Hold(V(0f, 0.04f, 0.43f), V(0f, 0.08f, 1f), V(-1f, 0f, 0f), right, left),
                    bounce = Hold(V(0.03f, 0.03f, 0.36f), V(0f, 0.25f, 0.97f), V(-1f, 0f, 0f), right, left)
                }
            });
        }

        static MeleeTool MacheteBody()
        {
            return Bodily(new MeleeTool
            {
                rest = Single(V(0.17f, -0.3f, 0.2f), V(-0.14f, 0.42f, 0.9f), V(0f, -0.9f, 0.42f)),
                run = Single(V(0.17f, -0.28f, 0.2f), V(-0.2f, 0.62f, 0.76f), V(0f, -0.76f, 0.62f)),
                low = Single(V(0.12f, 0f, 0.36f), V(0f, 0.25f, 0.97f), V(0f, -0.97f, 0.25f)),
                draw = Single(V(-0.2f, -0.34f, 0.12f), V(-0.5f, -0.6f, -0.6f), V(0f, -0.7f, 0.7f)),
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Single(V(0.28f, 0.22f, -0.02f), V(0.28f, 0.72f, -0.64f), V(-0.1f, 0.64f, 0.76f)).Body(36f, -5f, 16f, 0.1f),
                        hit = Single(V(0f, -0.02f, 0.47f), V(-0.22f, 0.12f, 0.97f), V(-0.8f, -0.6f, 0f)).Body(-12f, 10f, -7f, 0.75f),
                        through = Single(V(-0.28f, -0.26f, 0.28f), V(-0.88f, -0.3f, 0.36f), V(-0.2f, -0.6f, -0.78f)).Body(-38f, 14f, -18f, 0.9f),
                        bounce = Single(V(0.06f, -0.04f, 0.42f), V(-0.05f, 0.5f, 0.86f), V(-0.8f, -0.55f, 0.2f)).Body(-3f, 5f, -1f, 0.6f),
                        bow = V(0.06f, 0.08f, 0.12f),
                        past = V(0f, 0f, 0.1f)
                    },
                    new MeleeBlow
                    {
                        top = Single(V(-0.3f, 0.04f, 0.24f), V(-0.72f, 0.56f, -0.4f), V(0.2f, 0.6f, 0.77f)).Body(-38f, 0f, -18f, 0.35f),
                        hit = Single(V(0.02f, -0.02f, 0.46f), V(0.16f, 0.12f, 0.98f), V(0.9f, -0.4f, 0f)).Body(8f, 8f, 4f, 0.75f),
                        through = Single(V(0.34f, -0.08f, 0.2f), V(0.92f, 0.08f, -0.1f), V(0.1f, -0.4f, -0.9f)).Body(34f, 6f, 16f, 0.9f),
                        bounce = Single(V(-0.02f, -0.03f, 0.43f), V(-0.12f, 0.4f, 0.9f), V(0.85f, -0.45f, 0.2f)).Body(-2f, 5f, 0f, 0.6f),
                        bow = V(-0.02f, 0.02f, 0.12f),
                        past = V(0f, 0f, 0.08f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Single(V(0.15f, 0.02f, 0.2f), V(0f, 0.1f, 0.99f), V(-0.5f, -0.85f, 0f)),
                    hit = Single(V(0.03f, 0.04f, 0.48f), V(0f, 0.06f, 1f), V(-0.5f, -0.85f, 0f)),
                    through = Single(V(0.02f, 0.04f, 0.49f), V(0f, 0.05f, 1f), V(-0.5f, -0.85f, 0f)),
                    bounce = Single(V(0.08f, 0.02f, 0.38f), V(0f, 0.12f, 0.99f), V(-0.5f, -0.85f, 0f))
                }
            });
        }

        static MeleeTool KnifeBody()
        {
            return Bodily(new MeleeTool
            {
                rest = Single(V(0.13f, -0.2f, 0.28f), V(-0.3f, 0.3f, 0.9f), V(-0.4f, -0.85f, 0.2f)),
                run = Single(V(0.17f, -0.26f, 0.2f), V(-0.3f, 0.3f, 0.9f), V(-0.2f, -0.9f, 0.3f)),
                low = Single(V(0.12f, 0f, 0.36f), V(0f, 0.2f, 0.98f), V(0f, -0.98f, 0.2f)),
                draw = Single(V(0.22f, -0.46f, 0f), V(0f, -0.8f, 0.6f), V(0f, -0.6f, -0.8f)),
                blows = new[]
                {
                    new MeleeBlow
                    {
                        top = Single(V(0.3f, 0.06f, 0.12f), V(0.4f, 0.6f, 0.7f), V(-0.6f, -0.3f, 0.7f)).Body(26f, -3f, 11f, 0f),
                        hit = Single(V(0f, 0.01f, 0.47f), V(-0.3f, 0.14f, 0.94f), V(-0.85f, -0.5f, -0.2f)).Body(-10f, 8f, -5f, 0.6f),
                        through = Single(V(-0.26f, -0.12f, 0.3f), V(-0.9f, -0.1f, 0.4f), V(-0.3f, -0.4f, -0.87f)).Body(-28f, 9f, -13f, 0.7f),
                        bounce = Single(V(0.06f, 0f, 0.4f), V(-0.2f, 0.3f, 0.93f), V(-0.8f, -0.6f, 0f)).Body(-2f, 4f, 0f, 0.4f),
                        bow = V(0.04f, 0f, 0.08f),
                        past = V(0f, 0f, 0.08f)
                    },
                    new MeleeBlow
                    {
                        top = Single(V(-0.26f, 0.04f, 0.26f), V(-0.8f, 0.3f, 0.2f), V(0.2f, -0.2f, 0.95f)).Body(-26f, 0f, -12f, 0.3f),
                        hit = Single(V(0.02f, 0.01f, 0.46f), V(0.2f, 0.14f, 0.97f), V(0.9f, -0.4f, 0f)).Body(6f, 7f, 3f, 0.6f),
                        through = Single(V(0.32f, -0.02f, 0.24f), V(0.92f, 0.1f, 0.2f), V(0.2f, -0.4f, -0.9f)).Body(24f, 6f, 11f, 0.7f),
                        bounce = Single(V(0f, 0f, 0.41f), V(0f, 0.3f, 0.95f), V(0.85f, -0.5f, 0f)).Body(0f, 4f, 0f, 0.4f),
                        bow = V(0f, 0f, 0.1f),
                        past = V(0f, 0f, 0.06f)
                    },
                    new MeleeBlow
                    {
                        top = Single(V(0.24f, -0.12f, 0.02f), V(-0.1f, 0.12f, 0.98f), V(-0.4f, -0.9f, 0f)).Body(38f, -4f, 17f, 0.1f),
                        hit = Single(V(0f, 0.04f, 0.52f), V(-0.05f, 0.08f, 0.99f), V(-0.6f, -0.8f, 0f)).Body(-26f, 13f, -12f, 1f),
                        through = Single(V(0f, 0.04f, 0.53f), V(-0.05f, 0.06f, 0.99f), V(-0.6f, -0.8f, 0f)).Body(-30f, 14f, -13f, 1f),
                        bounce = Single(V(0.05f, 0f, 0.4f), V(-0.1f, 0.14f, 0.98f), V(-0.6f, -0.8f, 0f)).Body(-8f, 7f, -4f, 0.7f)
                    }
                },
                stab = new MeleeBlow
                {
                    top = Single(V(0.15f, 0f, 0.2f), V(0f, 0.1f, 0.99f), V(-0.5f, -0.85f, 0f)),
                    hit = Single(V(0.03f, 0.03f, 0.48f), V(0f, 0.06f, 1f), V(-0.5f, -0.85f, 0f)),
                    through = Single(V(0.02f, 0.03f, 0.49f), V(0f, 0.05f, 1f), V(-0.5f, -0.85f, 0f)),
                    bounce = Single(V(0.08f, 0.01f, 0.38f), V(0f, 0.12f, 0.99f), V(-0.5f, -0.85f, 0f))
                }
            });
        }
    }
}
