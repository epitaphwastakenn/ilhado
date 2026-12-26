using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class MeleeMove
    {
        public float pull;
        public float gather = 1.7f;
        public int spires;
        public float spireGap = 1.15f;
        public float spireDamage = 0.5f;
        public bool crown;
        public float toll;
        public float tollDamage;
        public float tollDaze = 0.9f;
        public float tollPush = 4f;
        public float note;
        public bool bash;
        public MeleeMoves.Frame chamber;
        public float viewArc = 1f;
        public float linger;
        public float raise = 1f;
        public SfxId voiceSwing;
        public SfxId voiceHit;
        public bool ownVoice;

        public float Seen(float angle) => shape == MeleeShape.Spin ? angle - linger * Mathf.Rad2Deg * Mathf.Sin(angle * Mathf.Deg2Rad) : angle * viewArc;

        public float Shown(float angle) => angle < 0f ? angle * raise : angle;
    }

    public sealed partial class MeleeArt
    {
        public int soul = -1;
        public int spark = -1;
        public bool shield;
        public float shotBlock;
        public float flash;
        public float flashDamage = 24f;
        public int embers;
        public float harvest;
        public float hook;
        public float hookBack;
        public float hookRoot = 0.35f;
        public float riposte = 1.6f;
        public SfxId swingLayer;
        public float swingLayerVolume;
        public float swingLayerPitch = 1f;
        public SfxId drawVoice;
        public float drawVolume;
        public float drawPitch = 1f;
        public bool braced;
        public MeleeMoves.Frame brace;
    }

    public static partial class MeleeArts
    {
        static readonly Color geodeHot = new Color(0.95f, 0.4f, 0.98f, 0.82f);
        static readonly Color geodeCold = new Color(0.42f, 0.2f, 0.86f, 0f);
        static readonly Color oathHot = new Color(0.66f, 0.95f, 1f, 0.76f);
        static readonly Color oathCold = new Color(0.62f, 0.16f, 0.26f, 0f);
        static readonly Color bellHot = new Color(1f, 0.75f, 0.32f, 0.76f);
        static readonly Color bellCold = new Color(0.86f, 0.42f, 0.12f, 0f);
        static readonly Color lumeHot = new Color(0.62f, 0.97f, 1f, 0.82f);
        static readonly Color lumeCold = new Color(0.08f, 0.32f, 0.95f, 0f);

        static void ComposeAbismo(Dictionary<string, MeleeArt> book)
        {
            book["montante_geodo"] = Upright(GeodeSword());
            book["lamina_juramento"] = Upright(OathBlade());
            book["sabre_sineiro"] = Upright(BellSabre());
            book["foice_lume"] = Upright(LumeScythe());
        }

        static MeleeArt Upright(MeleeArt art)
        {
            float raise = art.support != 0f ? 0.76f : 0.9f;
            foreach (MeleeMove move in art.combo) Upright(move, raise);
            Upright(art.heavy, raise);
            Upright(art.sprint, raise);
            Upright(art.air, raise);
            return art;
        }

        static void Upright(MeleeMove move, float raise)
        {
            if (move.shape != MeleeShape.Spin && Mathf.Abs(Mathf.DeltaAngle(move.travel, 270f)) < 20f) move.raise = raise;
        }

        static MeleeArt GeodeSword()
        {
            return new MeleeArt
            {
                name = "Montante de Geodo",
                soul = 0,
                spark = 0,
                embers = 5,
                carry = 62f,
                support = -0.16f,
                bladeFrom = 0.3f,
                bladeTo = 1.24f,
                parry = 0.18f,
                block = 0.85f,
                guardPace = 0.5f,
                chargeTime = 0.95f,
                voice = 0.82f,
                swing = SfxId.GeodeSwing,
                heavySwing = SfxId.GeodeSwing,
                hit = SfxId.GeodeHit,
                drawVoice = SfxId.CrystalCharge,
                drawVolume = 0.32f,
                drawPitch = 1.4f,
                hot = geodeHot,
                cold = geodeCold,
                trailLife = 0.2f,
                rest = Pose(0.27f, -0.26f, 0.57f, 53f, -13f, -66f),
                run = Pose(0.23f, -0.27f, 0.44f, 62f, -34f, -62f),
                guard = Pose(0.25f, -0.17f, 0.52f, 32f, -62f, -16f),
                braced = true,
                brace = Pose(0.2f, -0.1f, 0.48f, 76f, 6f, -84f),
                combo = new[]
                {
                    With(Slash("Rachadura", 206f, 0.86f, 1f, 3.3f, 155f), move => { Big(move, 0.92f); move.stop = 0.11f; }),
                    With(Slash("Lasca", 24f, 0.84f, 1f, 3.3f, 155f), move => { Big(move, 0.98f); move.stop = 0.11f; }),
                    With(Slash("Partir a pedra", 268f, 1f, 1.7f, 3.3f, 60f), move => { Big(move, 0.8f); move.from = -94f; move.to = 20f; move.reach = 0.12f; move.cone = 6f; move.radius = 2.2f; move.center = new Vector3(0.1f, -0.2f, 0.58f); move.turn = 10f; move.daze = 0.9f; move.stop = 0.14f; move.spires = 1; move.spireDamage = 0.4f; })
                },
                heavy = With(Slash("Fenda de cristal", 268f, 1.12f, 1.9f, 3.4f, 50f), move => { Big(move, 0.7f); move.from = -98f; move.to = 22f; move.reach = 0.12f; move.cone = 5f; move.radius = 1.9f; move.center = new Vector3(0.1f, -0.2f, 0.58f); move.turn = 9f; move.push = 7f; move.daze = 1.2f; move.stop = 0.17f; move.cost = 20f; move.lunge = 2f; move.spires = 4; move.spireDamage = 0.62f; }),
                sprint = With(Slash("Avalanche", 262f, 0.9f, 1.8f, 3.3f, 80f), move => { Big(move, 0.84f); move.from = -94f; move.to = 20f; move.reach = 0.12f; move.cone = 6f; move.radius = 2.4f; move.lunge = 8f; move.center = new Vector3(0.1f, -0.2f, 0.58f); move.turn = 10f; move.daze = 1f; move.cost = 14f; move.spires = 2; move.spireDamage = 0.45f; }),
                air = With(Plunge("Meteorito", 0.88f, 2.1f, 3f), move => { move.center = new Vector3(0.1f, -0.2f, 0.58f); move.to = 18f; move.push = 8f; move.stop = 0.16f; move.spires = 6; move.crown = true; move.spireDamage = 0.42f; }),
                hint = "Cada golpe que acerta acende o geodo. O carregado gasta essa luz e abre uma fenda de cristais no chão: quanto mais aceso, mais longe ela vai."
            };
        }

        static MeleeArt OathBlade()
        {
            return new MeleeArt
            {
                name = "Lâmina do Juramento",
                soul = 1,
                spark = 1,
                shield = true,
                shotBlock = 0.75f,
                flash = 6.5f,
                riposte = 1.75f,
                bladeFrom = 0.14f,
                bladeTo = 0.8f,
                parry = 0.38f,
                block = 0.95f,
                guardPace = 0.82f,
                chargeTime = 0.65f,
                voice = 1.02f,
                drawVoice = SfxId.LumeCast,
                drawVolume = 0.28f,
                drawPitch = 1.5f,
                hot = oathHot,
                cold = oathCold,
                trailLife = 0.17f,
                rest = Pose(0.2f, -0.2f, 0.42f, 44f, -10f, -30f),
                run = Pose(0.19f, -0.25f, 0.34f, 22f, -44f, -46f),
                guard = Pose(0.25f, -0.13f, 0.4f, 30f, -30f, -58f),
                combo = new[]
                {
                    With(Slash("Promessa", 214f, 0.5f, 1f, 2.7f, 112f), move => { move.viewArc = 0.8f; move.reach = 0.19f; move.stop = 0.07f; }),
                    With(Slash("Palavra dada", 20f, 0.48f, 1f, 2.7f, 112f), move => { move.viewArc = 0.8f; move.pitch = 1.05f; move.stop = 0.07f; }),
                    With(Slash("Escudada", 90f, 0.54f, 0.9f, 2.3f, 90f), move => { move.shape = MeleeShape.Thrust; move.bash = true; move.chamber = Pose(0.27f, -0.13f, 0.26f, 40f, -14f, -46f); move.wind = 0.26f; move.contact = 0.4f; move.follow = 0.54f; move.arc = 84f; move.targets = 3; move.push = 7f; move.daze = 0.85f; move.lunge = 4.5f; move.stop = 0.09f; move.ownVoice = true; move.voiceSwing = SfxId.HollowSwing; move.voiceHit = SfxId.HollowShield; move.pitch = 0.9f; }),
                    With(Thrust("Juramento", 0.54f, 1.55f, 3.2f), move => { move.pitch = 1.08f; move.targets = 3; move.lunge = 6f; move.stop = 0.1f; move.push = 4f; move.next = 0.76f; })
                },
                heavy = With(Slash("Veredito", 264f, 0.8f, 2.6f, 3f, 70f), move => { move.from = -96f; move.to = 22f; move.reach = 0.12f; move.cone = 8f; move.center = new Vector3(0.1f, -0.19f, 0.56f); move.turn = 14f; move.lunge = 6f; move.push = 7f; move.daze = 1.1f; move.stop = 0.15f; move.cost = 14f; move.pitch = 0.82f; move.targets = 4; }),
                sprint = With(Slash("Carga do escudo", 90f, 0.66f, 1.5f, 2.6f, 100f), move => { move.shape = MeleeShape.Thrust; move.bash = true; move.chamber = Pose(0.27f, -0.13f, 0.26f, 40f, -14f, -46f); move.wind = 0.2f; move.contact = 0.36f; move.follow = 0.62f; move.arc = 104f; move.targets = 5; move.push = 9f; move.daze = 1.1f; move.lunge = 13f; move.stop = 0.1f; move.cost = 10f; move.ownVoice = true; move.voiceSwing = SfxId.HollowSwing; move.voiceHit = SfxId.HollowShield; move.pitch = 0.78f; }),
                air = With(Plunge("Queda da sentença", 0.68f, 2.1f, 2.4f), move => { move.center = new Vector3(0.1f, -0.19f, 0.56f); move.to = 18f; move.stop = 0.12f; }),
                hint = "A melhor guarda que existe: o escudo segura pancada e bala, e protege também o amigo colado nas suas costas. Aparou na hora certa, o clarão cega quem estiver na frente."
            };
        }

        static MeleeArt BellSabre()
        {
            return new MeleeArt
            {
                name = "Sabre Sineiro",
                soul = 2,
                spark = 2,
                bladeFrom = 0.16f,
                bladeTo = 0.82f,
                parry = 0.27f,
                block = 0.62f,
                guardPace = 0.95f,
                chargeTime = 0.6f,
                voice = 1.1f,
                swing = SfxId.SwordSwing,
                heavySwing = SfxId.SwordHeavy,
                hit = SfxId.BellHit,
                drawVoice = SfxId.RelicBell,
                drawVolume = 0.16f,
                drawPitch = 2.8f,
                hot = bellHot,
                cold = bellCold,
                trailLife = 0.19f,
                rest = Pose(0.21f, -0.19f, 0.46f, 48f, -20f, -58f),
                run = Pose(0.2f, -0.25f, 0.4f, 30f, -48f, -62f),
                guard = Pose(0.23f, -0.09f, 0.42f, 40f, -74f, -22f),
                combo = new[]
                {
                    With(Slash("Primeira badalada", 202f, 0.42f, 1f, 2.7f, 120f), move => { move.reach = 0.2f; move.lunge = 3f; move.note = 1f; }),
                    With(Slash("Segunda badalada", 338f, 0.4f, 1f, 2.7f, 120f), move => { move.reach = 0.2f; move.lunge = 3f; move.pitch = 1.07f; move.note = 1.26f; }),
                    With(Slash("Terceira badalada", 180f, 0.64f, 1.35f, 2.9f, 360f), move => { move.shape = MeleeShape.Spin; move.from = -100f; move.to = 104f; move.linger = 0.45f; move.wind = 0.17f; move.follow = 0.64f; move.next = 0.78f; move.push = 4f; move.daze = 0.6f; move.stop = 0.09f; move.targets = 8; move.pitch = 1.12f; move.note = 0.75f; move.ring = true; move.toll = 4.2f; move.tollDamage = 0.35f; move.tollDaze = 1f; })
                },
                heavy = With(Slash("Dobre", 266f, 0.84f, 2.2f, 2.9f, 70f), move => { move.from = -96f; move.to = 20f; move.reach = 0.12f; move.cone = 8f; move.center = new Vector3(0.1f, -0.18f, 0.54f); move.turn = 13f; move.lunge = 4f; move.push = 5f; move.daze = 1f; move.stop = 0.14f; move.cost = 16f; move.pitch = 0.86f; move.targets = 4; move.note = 0.5f; move.ring = true; move.toll = 7f; move.tollDamage = 0.6f; move.tollDaze = 1.5f; move.tollPush = 6f; }),
                sprint = With(Slash("Passo do sineiro", 184f, 0.5f, 1.55f, 2.8f, 140f), move => { move.lunge = 12f; move.push = 4f; move.daze = 0.6f; move.cost = 8f; move.pitch = 1.1f; move.note = 1.5f; }),
                air = With(Plunge("Badalo", 0.6f, 1.8f, 2.4f), move => { move.center = new Vector3(0.1f, -0.18f, 0.54f); move.to = 18f; move.note = 0.6f; move.ring = true; move.toll = 4f; move.tollDamage = 0.3f; move.tollDaze = 0.9f; move.stop = 0.11f; }),
                hint = "Cada golpe do combo toca uma nota. A terceira badalada sai em anel e deixa todo mundo em volta tonto."
            };
        }

        static MeleeArt LumeScythe()
        {
            return new MeleeArt
            {
                name = "Foice de Lume",
                soul = 3,
                spark = 3,
                harvest = 6f,
                carry = 66f,
                slide = 0.46f,
                support = 0.34f,
                bladeFrom = 0.88f,
                bladeTo = 0.9f,
                hook = 0.7f,
                hookBack = 0.22f,
                hookRoot = 0.3f,
                parry = 0.2f,
                block = 0.72f,
                guardPace = 0.6f,
                chargeTime = 0.8f,
                voice = 0.84f,
                swing = SfxId.SwordHeavy,
                heavySwing = SfxId.SwordHeavy,
                hit = SfxId.LumeHit,
                drawVoice = SfxId.LumeCast,
                drawVolume = 0.4f,
                drawPitch = 0.8f,
                swingLayer = SfxId.LumeCast,
                swingLayerVolume = 0.34f,
                swingLayerPitch = 0.72f,
                hot = lumeHot,
                cold = lumeCold,
                trailLife = 0.24f,
                rest = Pose(0.3f, -0.28f, 0.4f, 42f, -3f, -70f),
                run = Pose(0.25f, -0.29f, 0.34f, 42f, -22f, -62f),
                guard = Pose(0.27f, -0.22f, 0.44f, 25f, -56f, -34f),
                braced = true,
                brace = Pose(0.17f, -0.21f, 0.36f, 32f, 36f, -84f),
                combo = new[]
                {
                    With(Slash("Ceifa", 186f, 0.78f, 1f, 3.7f, 190f), move => { Sweeping(move, 0.88f); }),
                    With(Slash("Contraceifa", 8f, 0.76f, 1f, 3.7f, 190f), move => { Sweeping(move, 0.94f); }),
                    With(Slash("Lua cheia", 180f, 0.94f, 1.5f, 3.9f, 360f), move => { Sweeping(move, 0.82f); move.shape = MeleeShape.Spin; move.from = -100f; move.to = 100f; move.wind = 0.16f; move.follow = 0.7f; move.next = 0.8f; move.pull = 1.5f; move.stop = 0.09f; move.targets = 12; })
                },
                heavy = With(Slash("Colheita", 180f, 1.18f, 1.3f, 4.4f, 360f), move => { Sweeping(move, 0.7f); move.shape = MeleeShape.Spin; move.hits = 2; move.from = -100f; move.to = 100f; move.wind = 0.12f; move.follow = 0.76f; move.next = 0.86f; move.pull = 1.55f; move.gather = 1.5f; move.daze = 0.9f; move.stop = 0.06f; move.cost = 22f; move.targets = 14; move.lunge = 1f; move.ring = true; }),
                sprint = With(Slash("Rasteira", 182f, 0.72f, 1.6f, 3.6f, 170f), move => { Sweeping(move, 0.96f); move.center = new Vector3(0.04f, -0.3f, 0.34f); move.cone = 4f; move.lunge = 8f; move.daze = 0.9f; move.cost = 11f; }),
                air = With(Plunge("Lua minguante", 0.8f, 2.1f, 3f), move => { move.center = new Vector3(0.05f, -0.1f, 0.36f); move.pull = 1.4f; move.push = 0f; }),
                hint = "Arcos enormes que puxam os inimigos para perto. Cada um que cai na lâmina devolve um pouco de vida."
            };
        }

        static void Sweeping(MeleeMove move, float pitch)
        {
            Big(move, pitch);
            move.wind = 0.3f;
            move.contact = 0.45f;
            move.follow = 0.64f;
            move.next = 0.7f;
            move.from = -86f;
            move.to = 80f;
            move.center = new Vector3(0.04f, -0.2f, 0.34f);
            move.cone = 22f;
            move.reach = 0.24f;
            move.viewArc = 0.6f;
            move.linger = 0.55f;
            move.pull = 1.15f;
            move.push = 0f;
            move.daze = 0.5f;
            move.stop = 0.075f;
            move.lunge = 2.5f;
            move.targets = 10;
        }
    }
}
