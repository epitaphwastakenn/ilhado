using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class MeleeArts
    {
        static readonly Color blue = new Color(0.2f, 0.46f, 1f, 1f);
        static readonly Color green = new Color(0.2f, 0.95f, 0.36f, 1f);
        static readonly Color red = new Color(1f, 0.16f, 0.12f, 1f);

        static MeleeMoves.Frame Pose(float x, float y, float z, float lift, float yaw, float roll) => MeleeMoves.Pose(x, y, z, lift, yaw, roll);

        static Dictionary<string, MeleeArt> Compose()
        {
            var book = new Dictionary<string, MeleeArt>
            {
                { "espada_curta", ShortSword() },
                { "espada_longa", LongSword() },
                { "montante", GreatSword() },
                { "alabarda", Halberd() },
                { "martelo_guerra", WarHammer() },
                { "lamina_azul", LightBlade(0, blue, 1f) },
                { "lamina_verde", LightBlade(1, green, 0.94f) },
                { "lamina_vermelha", LightBlade(2, red, 0.86f) },
                { "presa_venenosa", VenomFang() },
                { "espada_do_heroi", HeroSword() },
                { "pe_de_cabra", Crowbar() }
            };
            ComposeAbismo(book);
            foreach (MeleeArt art in book.Values)
            {
                if (float.IsNaN(art.viewSupport)) art.viewSupport = art.support;
                foreach (MeleeMove move in art.combo) move.Settle();
                art.heavy.Settle();
                art.sprint.Settle();
                art.air.Settle();
                art.heavy.heavy = art.sprint.heavy = art.air.heavy = true;
                float lift = Mathf.Asin(0.14f / art.bladeTo) * Mathf.Rad2Deg;
                foreach (MeleeMove move in art.combo) move.lift = lift;
                art.heavy.lift = art.sprint.lift = art.air.lift = art.low.lift = lift;
            }
            return book;
        }

        static MeleeMove Slash(string title, float travel, float length, float damage, float range, float arc) => new MeleeMove { title = title, travel = travel, length = length, damage = damage, range = range, arc = arc };

        static MeleeMove Thrust(string title, float length, float damage, float range) => new MeleeMove { title = title, shape = MeleeShape.Thrust, length = length, damage = damage, range = range, arc = 24f, wind = 0.3f, contact = 0.42f, follow = 0.52f, targets = 2, lunge = 4f };

        static MeleeMove Plunge(string title, float length, float damage, float radius) => new MeleeMove { title = title, shape = MeleeShape.Plunge, travel = 262f, length = length, damage = damage, range = 2.6f, radius = radius, from = -94f, to = 24f, cone = 10f, reach = 0.12f, wind = 0.24f, contact = 0.4f, follow = 0.5f, next = 0.78f, push = 6f, daze = 0.9f, lunge = 2f, stop = 0.11f, cost = 10f, center = new Vector3(0.06f, -0.13f, 0.5f), turn = 12f };

        static MeleeArt ShortSword()
        {
            return new MeleeArt
            {
                name = "Espada Curta",
                bladeFrom = 0.12f,
                bladeTo = 0.55f,
                parry = 0.32f,
                block = 0.6f,
                guardPace = 0.8f,
                chargeTime = 0.45f,
                voice = 1.14f,
                rest = Pose(0.19f, -0.17f, 0.4f, 46f, -10f, -34f),
                run = Pose(0.18f, -0.185f, 0.36f, 26f, -46f, -50f),
                guard = Pose(0.21f, -0.09f, 0.4f, 34f, -76f, -24f),
                combo = new[]
                {
                    With(Slash("Corte", 196f, 0.44f, 1f, 2.3f, 105f), move => move.reach = 0.19f),
                    With(Slash("Revés", 12f, 0.42f, 1f, 2.3f, 105f), move => move.pitch = 1.06f),
                    With(Thrust("Estocada", 0.42f, 1.15f, 2.7f), move => move.pitch = 1.12f),
                    With(Slash("Giro", 180f, 0.56f, 1.7f, 2.5f, 360f), move => { move.shape = MeleeShape.Spin; move.from = -100f; move.to = 100f; move.wind = 0.18f; move.follow = 0.66f; move.next = 0.78f; move.push = 5f; move.daze = 0.4f; move.stop = 0.09f; move.targets = 8; })
                },
                heavy = With(Thrust("Investida", 0.6f, 2.6f, 3.4f), move => { move.lunge = 15f; move.targets = 4; move.push = 5f; move.daze = 0.8f; move.stop = 0.12f; move.cost = 12f; move.pitch = 0.94f; }),
                sprint = With(Slash("Corte rasteiro", 186f, 0.52f, 1.5f, 2.6f, 130f), move => { move.lunge = 7f; move.center = new Vector3(0.03f, -0.27f, 0.42f); move.cone = 6f; move.push = 5f; move.daze = 0.7f; move.cost = 8f; }),
                air = With(Plunge("Cravada", 0.6f, 1.9f, 1.8f), move => move.stop = 0.09f),
                hint = "Rápida: 4 golpes e um giro. A janela de aparar é a maior de todas."
            };
        }

        static MeleeArt Crowbar()
        {
            return new MeleeArt
            {
                name = "Pé de Cabra",
                bladeFrom = 0.2f,
                bladeTo = 0.43f,
                parry = 0.27f,
                block = 0.65f,
                guardPace = 0.8f,
                chargeTime = 0.55f,
                blunt = true,
                swing = SfxId.CrowbarSwing,
                heavySwing = SfxId.CrowbarSwing,
                hit = SfxId.CrowbarHit,
                hot = new Color(0.86f, 0.97f, 1f, 0.3f),
                cold = new Color(0.3f, 0.7f, 0.74f, 0f),
                trailLife = 0.1f,
                rest = Pose(0.19f, -0.165f, 0.43f, 54f, -20f, -40f),
                run = Pose(0.17f, -0.21f, 0.36f, 26f, -46f, -56f),
                guard = Pose(0.21f, -0.1f, 0.42f, 26f, -78f, -8f),
                combo = new[]
                {
                    With(Slash("Pancada", 212f, 0.6f, 1f, 2.4f, 95f), move => { move.wind = 0.3f; move.contact = 0.42f; move.reach = 0.14f; move.to = 40f; move.center = new Vector3(0.09f, -0.13f, 0.47f); move.cone = 22f; move.push = 3.5f; move.daze = 0.4f; move.stop = 0.075f; move.targets = 3; }),
                    With(Slash("Revés", 18f, 0.58f, 1f, 2.4f, 95f), move => { move.wind = 0.3f; move.contact = 0.42f; move.reach = 0.17f; move.cone = 22f; move.push = 3.5f; move.daze = 0.4f; move.stop = 0.075f; move.pitch = 1.06f; move.targets = 3; }),
                    With(Slash("Martelada", 262f, 0.74f, 1.55f, 2.4f, 60f), move => { move.wind = 0.34f; move.contact = 0.46f; move.follow = 0.6f; move.next = 0.7f; move.from = -96f; move.to = 13f; move.reach = 0.12f; move.cone = 10f; move.center = new Vector3(0.07f, -0.1f, 0.48f); move.turn = 14f; move.push = 5f; move.daze = 0.8f; move.stop = 0.11f; move.pitch = 0.88f; move.targets = 2; })
                },
                heavy = With(Slash("Arrombada", 236f, 0.8f, 2.5f, 2.6f, 80f), move => { move.wind = 0.3f; move.contact = 0.44f; move.follow = 0.6f; move.from = -100f; move.to = 26f; move.reach = 0.14f; move.cone = 14f; move.center = new Vector3(0.08f, -0.11f, 0.48f); move.lunge = 6f; move.push = 8f; move.daze = 1.2f; move.stop = 0.14f; move.cost = 13f; move.pitch = 0.78f; move.targets = 3; }),
                sprint = With(Slash("Rasteira", 188f, 0.6f, 1.45f, 2.5f, 120f), move => { move.lunge = 6.5f; move.center = new Vector3(0.03f, -0.26f, 0.44f); move.cone = 4f; move.push = 4f; move.daze = 1f; move.stop = 0.08f; move.cost = 9f; move.targets = 3; }),
                air = With(Plunge("Cravada", 0.62f, 1.9f, 1.7f), move => move.stop = 0.1f),
                hint = "Firme e sem frescura: três pancadas que travam o alvo. Segure para arrombar qualquer guarda."
            };
        }

        static MeleeArt LongSword()
        {
            return new MeleeArt
            {
                name = "Espada Longa",
                support = -0.105f,
                bladeFrom = 0.16f,
                bladeTo = 0.88f,
                parry = 0.27f,
                block = 0.75f,
                rest = Pose(0.16f, -0.18f, 0.42f, 48f, -8f, -24f),
                run = Pose(0.15f, -0.2f, 0.38f, 34f, -50f, -44f),
                guard = Pose(0.22f, -0.12f, 0.42f, 34f, -70f, -20f),
                combo = new[]
                {
                    With(Slash("Diagonal", 222f, 0.58f, 1f, 2.7f, 110f), move => move.stop = 0.07f),
                    With(Slash("Contragolpe", 38f, 0.56f, 1.05f, 2.7f, 110f), move => { move.stop = 0.07f; move.pitch = 1.05f; }),
                    With(Slash("Arco largo", 180f, 0.7f, 1.55f, 2.9f, 160f), move => { move.from = -80f; move.to = 74f; move.push = 5f; move.daze = 0.45f; move.stop = 0.1f; move.pitch = 0.92f; move.targets = 8; })
                },
                heavy = With(Slash("Corte cheio", 264f, 0.78f, 2.7f, 3f, 70f), move => { move.from = -94f; move.to = 34f; move.reach = 0.12f; move.cone = 9f; move.center = new Vector3(0.05f, -0.13f, 0.5f); move.turn = 14f; move.lunge = 6f; move.push = 7f; move.daze = 1f; move.stop = 0.14f; move.cost = 14f; move.pitch = 0.82f; move.targets = 4; }),
                sprint = With(Thrust("Carga", 0.62f, 1.9f, 3.5f), move => { move.lunge = 9f; move.targets = 3; move.push = 7f; move.daze = 0.7f; move.stop = 0.1f; move.cost = 10f; }),
                air = Plunge("Queda da lâmina", 0.7f, 2.2f, 2.4f),
                hint = "Equilibrada: três cortes, um corte cheio que abre a guarda de qualquer um."
            };
        }

        static MeleeArt GreatSword()
        {
            return new MeleeArt
            {
                name = "Montante",
                carry = 60f,
                support = -0.17f,
                bladeFrom = 0.24f,
                bladeTo = 1.16f,
                parry = 0.18f,
                block = 0.85f,
                guardPace = 0.5f,
                chargeTime = 0.9f,
                voice = 0.8f,
                trailLife = 0.18f,
                rest = Pose(0.18f, -0.2f, 0.44f, 58f, 2f, -30f),
                run = Pose(0.18f, -0.21f, 0.4f, 52f, -40f, -36f),
                guard = Pose(0.22f, -0.15f, 0.44f, 38f, -66f, -14f),
                combo = new[]
                {
                    With(Slash("Varredura", 188f, 0.86f, 1f, 3.2f, 160f), move => Big(move, 0.92f)),
                    With(Slash("Volta", 8f, 0.84f, 1f, 3.2f, 160f), move => Big(move, 0.98f)),
                    With(Slash("Esmagar", 268f, 1f, 1.75f, 3.2f, 60f), move => { Big(move, 0.8f); move.from = -94f; move.to = 30f; move.reach = 0.12f; move.cone = 6f; move.radius = 2.4f; move.center = new Vector3(0.04f, -0.13f, 0.5f); move.turn = 10f; move.daze = 0.9f; move.stop = 0.14f; })
                },
                heavy = With(Slash("Redemoinho", 180f, 1.15f, 1.45f, 3.4f, 360f), move => { move.shape = MeleeShape.Spin; move.hits = 3; move.from = -100f; move.to = 100f; move.wind = 0.12f; move.follow = 0.8f; move.next = 0.88f; move.lunge = 5f; move.push = 6f; move.daze = 0.6f; move.stop = 0.05f; move.cost = 22f; move.targets = 10; move.pitch = 0.78f; }),
                sprint = With(Slash("Salto do montante", 264f, 0.86f, 1.9f, 3.3f, 80f), move => { Big(move, 0.84f); move.from = -94f; move.to = 30f; move.reach = 0.12f; move.cone = 6f; move.radius = 2.8f; move.lunge = 8f; move.center = new Vector3(0.04f, -0.13f, 0.5f); move.turn = 10f; move.daze = 1f; move.cost = 14f; }),
                air = With(Plunge("Terremoto", 0.86f, 2.3f, 3.4f), move => { move.push = 8f; move.stop = 0.15f; }),
                hint = "Lenta e enorme: varre todo mundo em volta. Segure para o redemoinho."
            };
        }

        static MeleeArt Halberd()
        {
            return new MeleeArt
            {
                name = "Alabarda",
                carry = 64f,
                slide = 0.5f,
                support = 0.34f,
                viewSupport = 0.2f,
                bladeFrom = 0.8f,
                bladeTo = 1.2f,
                parry = 0.2f,
                block = 0.7f,
                guardPace = 0.6f,
                chargeTime = 0.75f,
                voice = 0.9f,
                rest = Pose(0.17f, -0.25f, 0.24f, 30f, -8f, -30f),
                run = Pose(0.16f, -0.27f, 0.22f, 48f, -24f, -36f),
                guard = Pose(0.24f, -0.17f, 0.36f, 24f, -66f, -24f),
                combo = new[]
                {
                    With(Thrust("Ponta", 0.62f, 1f, 3.9f), move => { move.lunge = 3f; move.stop = 0.07f; }),
                    With(Thrust("Ponta dupla", 0.56f, 1f, 3.9f), move => { move.lunge = 3f; move.stop = 0.07f; move.pitch = 1.08f; }),
                    With(Slash("Ceifada", 184f, 0.86f, 1.5f, 3.8f, 150f), move => { move.from = -58f; move.to = 50f; move.reach = 0.12f; move.center = new Vector3(0.05f, -0.2f, 0.36f); move.push = 6f; move.daze = 0.5f; move.stop = 0.1f; move.pitch = 0.88f; move.targets = 8; })
                },
                heavy = With(Slash("Machadada", 266f, 0.92f, 2.8f, 3.9f, 44f), move => { move.from = -94f; move.to = 24f; move.reach = 0.12f; move.cone = 6f; move.center = new Vector3(0.05f, -0.12f, 0.36f); move.turn = 12f; move.lunge = 4f; move.push = 5f; move.daze = 1.3f; move.stop = 0.15f; move.cost = 16f; move.pitch = 0.78f; move.targets = 4; }),
                sprint = With(Thrust("Carga de lança", 0.74f, 2f, 4.3f), move => { move.lunge = 12f; move.targets = 6; move.push = 9f; move.daze = 0.8f; move.stop = 0.08f; move.cost = 12f; }),
                air = With(Plunge("Queda do machado", 0.8f, 2.2f, 2.6f), move => move.center = new Vector3(0.05f, -0.1f, 0.36f)),
                hint = "A de maior alcance: fure de longe e ceife quem chegar perto."
            };
        }

        static MeleeArt WarHammer()
        {
            return new MeleeArt
            {
                name = "Martelo de Guerra",
                carry = 58f,
                slide = 0.18f,
                support = 0.2f,
                viewSlide = -0.05f,
                viewSupport = -0.19f,
                bladeFrom = 0.58f,
                bladeTo = 0.78f,
                parry = 0.18f,
                block = 0.7f,
                blunt = true,
                guardPace = 0.55f,
                chargeTime = 0.85f,
                voice = 0.86f,
                hit = SfxId.HammerBlow,
                hot = new Color(1f, 0.92f, 0.78f, 0.42f),
                cold = new Color(0.9f, 0.7f, 0.45f, 0f),
                rest = Pose(0.18f, -0.19f, 0.42f, 52f, -4f, -32f),
                run = Pose(0.18f, -0.2f, 0.4f, 46f, -38f, -40f),
                guard = Pose(0.22f, -0.17f, 0.38f, 32f, -66f, -24f),
                combo = new[]
                {
                    With(Slash("Marretada", 192f, 0.9f, 1f, 2.8f, 105f), move => { Big(move, 0.9f); move.push = 8f; move.daze = 0.6f; move.targets = 4; }),
                    With(Slash("Marretada de volta", 14f, 0.88f, 1f, 2.8f, 105f), move => { Big(move, 0.95f); move.push = 8f; move.daze = 0.6f; move.targets = 4; }),
                    With(Slash("Bate-estaca", 266f, 1.04f, 1.7f, 2.8f, 60f), move => { Big(move, 0.78f); move.from = -94f; move.to = 24f; move.reach = 0.12f; move.cone = 7f; move.radius = 2.6f; move.center = new Vector3(0.05f, -0.13f, 0.5f); move.turn = 10f; move.push = 7f; move.daze = 1f; move.stop = 0.16f; })
                },
                heavy = With(Slash("Abalo", 268f, 1.05f, 2.5f, 2.9f, 360f), move => { Big(move, 0.7f); move.from = -94f; move.to = 26f; move.reach = 0.12f; move.cone = 5f; move.radius = 4.6f; move.center = new Vector3(0.05f, -0.13f, 0.5f); move.turn = 8f; move.push = 11f; move.daze = 1.6f; move.stop = 0.18f; move.cost = 20f; move.targets = 12; move.ring = true; }),
                sprint = With(Slash("Gancho", 96f, 0.78f, 1.7f, 2.8f, 70f), move => { Big(move, 0.92f); move.from = -70f; move.to = 62f; move.cone = 10f; move.lunge = 7f; move.push = 12f; move.daze = 1f; move.cost = 12f; }),
                air = With(Plunge("Meteoro", 0.9f, 2.4f, 4f), move => { move.push = 10f; move.stop = 0.17f; move.ring = true; }),
                hint = "Joga longe e atordoa. Segure para rachar o chão em volta de você."
            };
        }

        static MeleeArt LightBlade(int glow, Color color, float voice)
        {
            return new MeleeArt
            {
                name = "Lâmina de Luz",
                support = -0.075f,
                bladeFrom = 0.16f,
                bladeTo = 0.98f,
                parry = 0.28f,
                block = 0.8f,
                guardPace = 0.75f,
                chargeTime = 0.55f,
                deflects = true,
                glow = glow,
                voice = voice,
                swing = SfxId.LightSwing,
                heavySwing = SfxId.LightSwing,
                hit = SfxId.LightHit,
                hot = new Color(color.r, color.g, color.b, 0.95f),
                cold = new Color(color.r * 0.7f, color.g * 0.7f, color.b * 0.7f, 0f),
                trailLife = 0.2f,
                rest = Pose(0.16f, -0.175f, 0.42f, 56f, -16f, -16f),
                run = Pose(0.18f, -0.205f, 0.39f, 28f, -58f, -34f),
                guard = Pose(0.2f, -0.14f, 0.44f, 40f, -68f, -8f),
                combo = new[]
                {
                    With(Slash("Corte", 206f, 0.46f, 1f, 2.8f, 115f), move => move.cone = 28f),
                    With(Slash("Revés", 344f, 0.44f, 1f, 2.8f, 115f), move => { move.cone = 28f; move.pitch = 1.06f; }),
                    With(Slash("Ascendente", 62f, 0.46f, 1.1f, 2.8f, 95f), move => move.pitch = 1.12f),
                    With(Slash("Pirueta", 180f, 0.72f, 1.05f, 3f, 360f), move => { move.shape = MeleeShape.Spin; move.hits = 2; move.from = -96f; move.to = 96f; move.wind = 0.14f; move.follow = 0.74f; move.next = 0.82f; move.push = 4f; move.daze = 0.4f; move.stop = 0.05f; move.pitch = 0.9f; move.targets = 8; })
                },
                heavy = With(Slash("Corte em X", 228f, 0.66f, 2.7f, 3.2f, 130f), move => { move.from = -84f; move.to = 72f; move.lunge = 11f; move.push = 6f; move.daze = 0.9f; move.stop = 0.13f; move.cost = 14f; move.pitch = 0.8f; move.targets = 8; }),
                sprint = With(Slash("Passo cortante", 176f, 0.52f, 1.6f, 3f, 140f), move => { move.lunge = 11f; move.push = 5f; move.daze = 0.6f; move.cost = 8f; move.pitch = 1.1f; }),
                air = With(Plunge("Mergulho de luz", 0.6f, 2f, 2.4f), move => move.pitch = 0.9f),
                hint = "Na guarda, devolve balas para onde você olha."
            };
        }

        static MeleeArt VenomFang()
        {
            return new MeleeArt
            {
                name = "Presa Venenosa",
                bladeFrom = 0.12f,
                bladeTo = 0.74f,
                parry = 0.26f,
                block = 0.55f,
                guardPace = 0.9f,
                chargeTime = 0.4f,
                venom = true,
                voice = 1.08f,
                hit = SfxId.VenomBite,
                hot = new Color(0.62f, 1f, 0.28f, 0.75f),
                cold = new Color(0.16f, 0.6f, 0.12f, 0f),
                trailLife = 0.2f,
                rest = Pose(0.19f, -0.18f, 0.38f, 36f, -30f, -52f),
                run = Pose(0.19f, -0.175f, 0.36f, 26f, -52f, -62f),
                guard = Pose(0.22f, -0.09f, 0.4f, 24f, -78f, -34f),
                combo = new[]
                {
                    With(Slash("Arranhão", 200f, 0.38f, 1f, 2.4f, 110f), move => move.lunge = 3.5f),
                    With(Slash("Arranhão de volta", 340f, 0.36f, 1f, 2.4f, 110f), move => { move.lunge = 3.5f; move.pitch = 1.08f; }),
                    With(Thrust("Picada", 0.38f, 1.1f, 2.8f), move => { move.pitch = 1.16f; move.stacks = 2; }),
                    With(Slash("Bote", 230f, 0.5f, 1.45f, 2.7f, 130f), move => { move.lunge = 6f; move.push = 4f; move.daze = 0.4f; move.stop = 0.09f; move.next = 0.74f; move.stacks = 2; })
                },
                heavy = With(Thrust("Mordida", 0.56f, 2.1f, 3.2f), move => { move.lunge = 22f; move.wind = 0.16f; move.contact = 0.5f; move.follow = 0.62f; move.targets = 6; move.stacks = 3; move.trail = true; move.daze = 0.7f; move.stop = 0.1f; move.cost = 14f; move.pitch = 0.9f; }),
                sprint = With(Slash("Rasante", 190f, 0.5f, 1.5f, 2.7f, 150f), move => { move.lunge = 12f; move.stacks = 2; move.trail = true; move.cost = 8f; }),
                air = With(Plunge("Bote do alto", 0.56f, 1.8f, 2.4f), move => move.stacks = 3),
                hint = "Cada corte acumula veneno. Com 5 cargas, o alvo estoura e contamina quem está perto."
            };
        }

        static MeleeArt HeroSword()
        {
            return new MeleeArt
            {
                name = "Espada do Herói",
                support = -0.09f,
                bladeFrom = 0.16f,
                bladeTo = 0.94f,
                parry = 0.3f,
                block = 0.85f,
                guardPace = 0.75f,
                chargeTime = 0.8f,
                wave = true,
                glow = 3,
                swing = SfxId.SwordSwing,
                hit = SfxId.SwordHit,
                hot = new Color(0.6f, 0.92f, 1f, 0.8f),
                cold = new Color(0.25f, 0.5f, 1f, 0f),
                trailLife = 0.2f,
                rest = Pose(0.17f, -0.175f, 0.42f, 50f, -10f, -26f),
                run = Pose(0.18f, -0.19f, 0.38f, 30f, -48f, -46f),
                guard = Pose(0.21f, -0.13f, 0.43f, 38f, -68f, -14f),
                combo = new[]
                {
                    With(Slash("Corte do vento", 214f, 0.5f, 1f, 2.8f, 120f), move => move.stop = 0.07f),
                    With(Slash("Corte da maré", 26f, 0.48f, 1f, 2.8f, 120f), move => { move.stop = 0.07f; move.pitch = 1.05f; }),
                    With(Thrust("Ponta da coragem", 0.48f, 1.2f, 3.1f), move => { move.stop = 0.07f; move.pitch = 1.1f; move.targets = 3; }),
                    With(Slash("Corte do sol", 262f, 0.66f, 1.8f, 3f, 80f), move => { move.from = -94f; move.to = 32f; move.reach = 0.12f; move.cone = 9f; move.center = new Vector3(0.05f, -0.13f, 0.5f); move.turn = 14f; move.push = 6f; move.daze = 0.6f; move.stop = 0.12f; move.pitch = 0.88f; move.next = 0.74f; })
                },
                heavy = With(Slash("Giro do herói", 180f, 0.95f, 1.8f, 4f, 360f), move => { move.shape = MeleeShape.Spin; move.hits = 2; move.from = -100f; move.to = 100f; move.wind = 0.12f; move.follow = 0.7f; move.next = 0.82f; move.lunge = 2f; move.push = 9f; move.daze = 0.9f; move.stop = 0.07f; move.cost = 18f; move.targets = 12; move.pitch = 0.82f; move.ring = true; }),
                sprint = With(Thrust("Avanço do herói", 0.56f, 1.8f, 3.4f), move => { move.lunge = 14f; move.targets = 6; move.push = 6f; move.daze = 0.6f; move.stop = 0.09f; move.cost = 10f; }),
                air = With(Plunge("Estrela cadente", 0.66f, 2.2f, 3.2f), move => { move.push = 8f; move.ring = true; }),
                hint = "Com a vida cheia, cada golpe solta uma meia-lua de luz."
            };
        }

        static void Big(MeleeMove move, float pitch)
        {
            move.wind = 0.32f;
            move.contact = 0.46f;
            move.follow = 0.62f;
            move.next = 0.68f;
            move.from = -78f;
            move.to = 70f;
            move.push = 5f;
            move.daze = 0.45f;
            move.stop = 0.1f;
            move.lunge = 3f;
            move.targets = 9;
            move.pitch = pitch;
        }

        static MeleeMove With(MeleeMove move, System.Action<MeleeMove> change)
        {
            change(move);
            return move;
        }
    }
}
