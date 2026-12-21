using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class FireBuilder
    {
        public static GameObject MachineBlast(string name, float scale)
        {
            BlastParts parts = Begin(name);
            FillLarge(parts);
            parts.Add(Plates(9, new Vector2(8f, 17f), new Vector2(0.16f, 0.42f), Swatch.MechaYellow, Swatch.MetalDark));
            parts.root.transform.localScale = Vector3.one * scale;
            return End(parts, 9.2f, new FlashSpec { peak = 130f, range = 44f, seconds = 1.9f, height = 2.6f, smoke = 0.33f });
        }

        public static GameObject MachineDeath(string name)
        {
            BlastParts parts = Begin(name);
            FillHeavy(parts);
            parts.Add(Plates(42, new Vector2(11f, 26f), new Vector2(0.3f, 1.1f), Swatch.MechaYellow, Swatch.MetalDark));
            return End(parts, 15f, new FlashSpec { peak = 380f, range = 80f, seconds = 2.8f, height = 6f, smoke = 0.24f });
        }

        static FxSpec Plates(int count, Vector2 speed, Vector2 size, Swatch paint, Swatch frame)
        {
            Color bright = Palette.ColorOf(paint);
            Color dark = Palette.ColorOf(frame);
            bright.a = 0f;
            dark.a = 0f;
            FxSpec plates = Clods(count, speed, size);
            plates.name = "Chapas";
            plates.mesh = shard;
            plates.colorA = bright;
            plates.colorB = dark;
            plates.life = new Vector2(2f, 4.2f);
            return plates;
        }

        public static GameObject Rage(string name)
        {
            BlastParts parts = Begin(name);
            parts.Add(Flash(10f, 0.12f, 0.8f));
            FxSpec ring = Fireball("Anel", 14, new Vector2(1.6f, 2.8f), new Vector2(0.7f, 1.25f), new Vector2(8f, 13f));
            ring.shape = ParticleSystemShapeType.Circle;
            ring.shapeTurn = new Vector3(-90f, 0f, 0f);
            ring.radius = 1.4f;
            ring.thickness = 0f;
            ring.drag = 0.12f;
            ring.dragSpeed = 1f;
            ring.rise = new Vector2(0.4f, 1.6f);
            parts.Add(ring);
            parts.Add(Sparks(64, new Vector2(8f, 22f), new Vector2(0.06f, 0.11f)));
            parts.Add(Embers(40, new Vector2(2f, 8f), 1.4f));
            parts.Add(Shock(15f, 0.34f));
            return End(parts, 4.2f, new FlashSpec { peak = 60f, range = 30f, seconds = 1.1f, height = 0.5f, smoke = 0.5f });
        }

        public static GameObject TreeFire(string name)
        {
            BlastParts parts = Begin(name);
            FxSpec tongues = FlameSpec("Linguas", false, new Vector2(1.5f, 2.7f), new Vector2(0.8f, 1.5f), 0f);
            tongues.loop = false;
            tongues.play = false;
            tongues.count = 5;
            tongues.waves = 3;
            tongues.waveGap = 0.22f;
            tongues.duration = 0.8f;
            tongues.radius = 1.3f;
            tongues.rise = new Vector2(0.3f, 1.3f);
            parts.Add(tongues);
            FxSpec ball = Fireball("Bola", 4, new Vector2(1.5f, 2.5f), new Vector2(0.8f, 1.4f), new Vector2(0.4f, 2.2f));
            ball.radius = 0.8f;
            ball.rise = new Vector2(0.8f, 2f);
            parts.Add(ball);
            parts.Add(Embers(22, new Vector2(1f, 5f), 1f));
            FxSpec smoke = Column(2, 2, 0.24f, new Vector2(1.7f, 2.8f), new Vector2(2.2f, 3.8f), new Vector2(1.2f, 2.4f));
            smoke.position = new Vector3(0f, 0.8f, 0f);
            parts.Add(smoke, parts.drifting);
            return End(parts, 4.6f, new FlashSpec { peak = 34f, range = 20f, seconds = 1.4f, height = 0.6f, smoke = 0.7f });
        }

        public static GameObject Steam(string name)
        {
            BlastParts parts = Begin(name);
            FxSpec jet = Column(5, 3, 0.1f, new Vector2(1.1f, 2f), new Vector2(0.9f, 1.8f), new Vector2(1.6f, 4f));
            jet.name = "Vapor";
            jet.delay = 0f;
            jet.position = Vector3.zero;
            jet.shape = ParticleSystemShapeType.Cone;
            jet.shapeTurn = new Vector3(-90f, 0f, 0f);
            jet.angle = 32f;
            jet.radius = 0.6f;
            jet.speed = new Vector2(2f, 6f);
            jet.drag = 0.1f;
            jet.dragSpeed = 0.6f;
            jet.colorA = new Color(0.86f, 0.87f, 0.88f, 1f);
            jet.colorB = new Color(1f, 1f, 1f, 1f);
            parts.Add(jet, parts.drifting);
            parts.Add(Sparks(10, new Vector2(4f, 9f), new Vector2(0.03f, 0.06f)));
            return End(parts, 3f, new FlashSpec { peak = 4f, range = 6f, seconds = 0.2f, height = 0.4f, smoke = 0.5f });
        }

        public static void Exhaust(Transform parent, Vector3 position, float width)
        {
            FxSpec smoke = Column(0, 1, 0.1f, new Vector2(width * 2.4f, width * 4f), new Vector2(0.8f, 1.5f), new Vector2(0.1f, 0.5f));
            smoke.name = "Fumaca";
            smoke.count = 0;
            smoke.loop = true;
            smoke.play = true;
            smoke.delay = 0f;
            smoke.rate = 42f;
            smoke.radius = 0.05f;
            smoke.speed = new Vector2(0f, 0.4f);
            smoke.position = position;
            smoke.startFrame = new Vector2(0.2f, 0.32f);
            smoke.frameSpan = 0.64f;
            smoke.colorA = new Color(0.5f, 0.49f, 0.48f, 1f);
            smoke.colorB = new Color(0.72f, 0.71f, 0.69f, 1f);
            FxParticles.Add(parent, smoke);
            FxSpec fire = Sparks(0, new Vector2(3f, 9f), new Vector2(0.04f, 0.08f));
            fire.name = "Faiscas";
            fire.count = 0;
            fire.loop = true;
            fire.play = true;
            fire.rate = 34f;
            fire.life = new Vector2(0.12f, 0.4f);
            fire.shapeTurn = new Vector3(0f, 180f, 0f);
            fire.angle = 16f;
            fire.radius = 0.06f;
            fire.position = position;
            FxParticles.Add(parent, fire);
        }
    }
}
