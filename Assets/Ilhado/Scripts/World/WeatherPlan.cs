using System;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct WeatherNow : INetworkSerializable, IEquatable<WeatherNow>
    {
        public WeatherKind kind;
        public double start;
        public float duration;
        public float strength;
        public float heading;

        public Vector3 direction => new Vector3(Mathf.Sin(heading * Mathf.Deg2Rad), 0f, Mathf.Cos(heading * Mathf.Deg2Rad));

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref kind);
            serializer.SerializeValue(ref start);
            serializer.SerializeValue(ref duration);
            serializer.SerializeValue(ref strength);
            serializer.SerializeValue(ref heading);
        }

        public bool Equals(WeatherNow other) => kind == other.kind && start == other.start && duration == other.duration && strength == other.strength && heading == other.heading;
    }

    [Serializable]
    public class WeatherSave
    {
        public int kind;
        public float elapsed;
        public float duration;
        public float strength;
        public float heading;
        public float next;
        public int last;
        public float[] route;
        public float pace;
        public float phase;
        public int mined;
    }

    public sealed class WeatherTraits
    {
        public string title;
        public string warning;
        public string effects;
        public string exposed;
        public float vision = 1f;
        public float noise = 1f;
        public float fire = 1f;
        public float grip = 1f;
        public float shake;
        public float stride = 1f;
        public float hunger = 1f;
        public float thirst = 1f;
        public float growth = 1f;
        public float wind = 2f;
        public float gloom;
        public bool severe;
        public bool sweeps;
    }

    [NoAutoStaticsCleanup]
    public static class WeatherPlan
    {
        public const float rise = 16f;
        public const float swell = 16f;
        public const float ease = 22f;
        public const float tail = 46f;
        public const float residue = 190f;
        public const float sweepStart = 3f;
        public const float sweepSeconds = 38f;

        static readonly WeatherTraits[] traits =
        {
            new WeatherTraits { title = "Tempo bom", warning = string.Empty, effects = string.Empty },
            new WeatherTraits
            {
                title = "Chuva",
                warning = "O céu está fechando: vem chuva por aí.",
                effects = "Inimigos veem e ouvem menos. O fogo quase não se espalha e o que está plantado cresce mais rápido.",
                vision = 0.75f,
                noise = 0.7f,
                fire = 0.35f,
                grip = 0.86f,
                shake = 0.15f,
                growth = 2f,
                wind = 3.2f,
                gloom = 0.42f
            },
            new WeatherTraits
            {
                title = "Tempestade",
                warning = "Nuvens negras no horizonte: tempestade chegando!",
                effects = "Raios caem nas árvores e botam fogo nelas: fique longe dos troncos. Inimigos veem e ouvem menos.",
                vision = 0.65f,
                noise = 0.55f,
                fire = 0.35f,
                grip = 0.78f,
                shake = 0.7f,
                growth = 2f,
                wind = 6.5f,
                gloom = 0.8f,
                severe = true
            },
            new WeatherTraits
            {
                title = "Neve",
                warning = "Está começando a nevar.",
                effects = "A neve fofa abafa os passos e o fogo se espalha menos. Inimigos veem um pouco menos.",
                vision = 0.8f,
                noise = 0.6f,
                fire = 0.6f,
                grip = 0.8f,
                shake = 0.1f,
                wind = 1.6f,
                gloom = 0.25f
            },
            new WeatherTraits
            {
                title = "Nevasca",
                warning = "Uma nevasca vem vindo: procure abrigo ou acenda uma fogueira!",
                effects = "Ao relento: passos lentos e muito mais fome. Um teto ou uma fogueira protege. Ninguém enxerga longe.",
                exposed = "Frio: anda devagar e gasta mais comida",
                vision = 0.45f,
                noise = 0.5f,
                fire = 0.4f,
                grip = 0.62f,
                shake = 0.85f,
                stride = 0.88f,
                hunger = 1.5f,
                wind = 11f,
                gloom = 0.62f,
                severe = true,
                sweeps = true
            },
            new WeatherTraits
            {
                title = "Tempestade de areia",
                warning = "Uma parede de areia vem vindo: procure abrigo!",
                effects = "Ao relento: passos lentos e muito mais sede. Entre em algum lugar coberto. Ninguém enxerga longe.",
                exposed = "Areia: anda devagar e gasta mais água",
                vision = 0.4f,
                noise = 0.5f,
                fire = 0.8f,
                grip = 0.8f,
                shake = 1f,
                stride = 0.85f,
                thirst = 1.6f,
                wind = 14f,
                gloom = 0.72f,
                severe = true,
                sweeps = true
            },
            new WeatherTraits
            {
                title = "Onda de calor",
                warning = "O sol está castigando: beba água e procure sombra.",
                effects = "Debaixo do sol a água acaba bem mais rápido. Sombra, teto ou um mergulho aliviam.",
                exposed = "Sol forte: gasta muito mais água",
                fire = 1.3f,
                thirst = 1.8f,
                wind = 1f
            },
            new WeatherTraits
            {
                title = "Neblina",
                warning = "Uma neblina densa está descendo.",
                effects = "Ninguém enxerga longe, nem os inimigos: ótima hora para se esconder ou chegar perto.",
                vision = 0.55f,
                noise = 0.9f,
                fire = 0.8f,
                grip = 0.95f,
                wind = 0.7f,
                gloom = 0.5f
            },
            new WeatherTraits
            {
                title = "Tornado",
                warning = "ALERTA DE TORNADO! Procure uma casa de pedra, uma caverna ou saia do caminho!",
                effects = "O funil puxa e arremessa tudo o que está ao relento. Paredes de pedra, de metal e cavernas seguram; madeira sofre. Deitar no chão ajuda a resistir ao vento.",
                vision = 0.8f,
                noise = 0.6f,
                fire = 0.7f,
                grip = 0.9f,
                shake = 0.35f,
                wind = 7f,
                gloom = 0.62f,
                severe = true
            },
            new WeatherTraits
            {
                title = "Erupção",
                warning = "O CHÃO ESTÁ TREMENDO! O vulcão vai entrar em erupção: saia da encosta!",
                effects = "Pedras em chamas caem perto do vulcão e a lava desce pela encosta. Um teto segura as pedras. Quando esfriar, sobra obsidiana na beira da lava.",
                vision = 0.7f,
                noise = 0.6f,
                fire = 1.2f,
                grip = 0.92f,
                shake = 0.12f,
                thirst = 1.3f,
                wind = 4f,
                gloom = 0.6f,
                severe = true
            }
        };

        public static WeatherTraits Of(WeatherKind kind) => traits[Mathf.Clamp((int)kind, 0, traits.Length - 1)];

        public static float Smooth(float value)
        {
            float t = Mathf.Clamp01(value);
            return t * t * (3f - 2f * t);
        }

        public static float Intensity(float age, float duration) => Smooth((age - rise) / swell) * (1f - Smooth((age - duration) / ease));

        public static float Cover(float age, float duration) => Smooth(age / 22f) * (1f - Smooth((age - duration - 12f) / 32f));

        public static float Wetness(float age, float duration) => Mathf.Clamp01((age - rise - 2f) / 34f) * (1f - Smooth((age - duration - 14f) / 100f));

        public static float Drifts(float age, float duration) => Mathf.Clamp01((age - rise - 4f) / 80f) * (1f - Smooth((age - duration - 20f) / 165f));

        public static bool Over(float age, float duration) => age > duration + tail;

        public static float Front(float age, float reach) => Mathf.Lerp(-reach, reach, (age - sweepStart) / sweepSeconds);

        public static WeatherKind[] KindsFor(Biome biome)
        {
            switch (biome)
            {
                case Biome.Tundra: return new[] { WeatherKind.Snow, WeatherKind.Blizzard, WeatherKind.Fog, WeatherKind.Tornado };
                case Biome.Desert: return new[] { WeatherKind.Sandstorm, WeatherKind.Heat, WeatherKind.Tornado };
                case Biome.Cavern: return new[] { WeatherKind.Fog };
                default: return new[] { WeatherKind.Rain, WeatherKind.Storm, WeatherKind.Fog, WeatherKind.Tornado };
            }
        }

        static float Weight(WeatherKind kind)
        {
            switch (kind)
            {
                case WeatherKind.Rain: return 0.36f;
                case WeatherKind.Storm: return 0.4f;
                case WeatherKind.Snow: return 0.4f;
                case WeatherKind.Blizzard: return 0.4f;
                case WeatherKind.Sandstorm: return 0.58f;
                case WeatherKind.Heat: return 0.42f;
                case WeatherKind.Tornado: return 0.2f;
                default: return 0.22f;
            }
        }

        public static WeatherKind Pick(Biome biome, WeatherKind last, bool mild, bool sunny, float roll)
        {
            WeatherKind[] kinds = KindsFor(biome);
            float total = 0f;
            for (int pass = 0; pass < 2; pass++)
            {
                float sum = 0f;
                for (int i = 0; i < kinds.Length; i++)
                {
                    WeatherKind kind = kinds[i];
                    float weight = Weight(kind) * (kind == last ? 0.3f : 1f);
                    if (mild && Of(kind).severe) weight = 0f;
                    if (kind == WeatherKind.Heat && !sunny) weight = 0f;
                    if (kind == WeatherKind.Sandstorm && mild && !sunny) weight = 0.1f;
                    sum += weight;
                    if (pass == 1 && weight > 0f && roll * total <= sum) return kind;
                }
                total = sum;
            }
            return kinds[0];
        }

        public static bool TryParse(string text, out WeatherKind kind)
        {
            switch ((text ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "limpo":
                case "sol":
                case "bom": kind = WeatherKind.Clear; return true;
                case "chuva": kind = WeatherKind.Rain; return true;
                case "tempestade":
                case "raios": kind = WeatherKind.Storm; return true;
                case "neve": kind = WeatherKind.Snow; return true;
                case "nevasca": kind = WeatherKind.Blizzard; return true;
                case "areia": kind = WeatherKind.Sandstorm; return true;
                case "calor": kind = WeatherKind.Heat; return true;
                case "neblina": kind = WeatherKind.Fog; return true;
                case "tornado":
                case "furacao":
                case "furacão": kind = WeatherKind.Tornado; return true;
                case "vulcao":
                case "vulcão":
                case "erupcao":
                case "erupção": kind = WeatherKind.Eruption; return true;
                default: kind = WeatherKind.Clear; return false;
            }
        }
    }
}
