using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        sealed class DecorDesign
        {
            public string id;
            public string name;
            public string description;
            public bool masculine;
            public MountKind mount;
            public BuildTier tier;
            public float health = 180f;
            public Vector2Int size = new Vector2Int(2, 2);
            public int stack = 1;
            public int price = 60;
            public float itemScale = 0.4f;
            public Vector3 view = new Vector3(20f, 146f, 0f);
            public Bounds? bounds;
            public Bounds[] boxes;
            public Bounds cloth;
            public Swatch[][] paints = Array.Empty<Swatch[]>();
            public bool faces;
            public string action = "Trocar a cor";
            public Vector2Int slots;
            public float recline;
            public float reach = 0.42f;
            public bool clings = true;
            public bool compound;
            public bool flat;
            public bool overWindow;
            public bool cooks;
            public SfxId openSfx = SfxId.DoorOpen;
            public float pitch = 1.15f;
            public float swing = 105f;
        }

        const float hipRise = 0.1f;
        const float ankleRise = 0.09f;

        static readonly Swatch[] paintSlots = { Swatch.LabTeal, Swatch.AirlinerTeal, Swatch.PlasterMint };
        static readonly Swatch[] tealPaint = { Swatch.LabTeal, Swatch.AirlinerTeal, Swatch.PlasterMint };
        static readonly Swatch[] winePaint = { Swatch.Velvet, Swatch.TimberRedDark, Swatch.PlasterPink };
        static readonly Swatch[] mustardPaint = { Swatch.PlasterOchre, Swatch.Brass, Swatch.PlasterCream };
        static readonly Swatch[] navyPaint = { Swatch.Denim, Swatch.ClothNavy, Swatch.PlasterSky };
        static readonly Swatch[] greenPaint = { Swatch.PaintGreen, Swatch.PineDark, Swatch.PlasterMint };
        static readonly Swatch[] creamPaint = { Swatch.Canvas, Swatch.ClothKhaki, Swatch.PlasterWhite };
        static readonly Swatch[] leatherPaint = { Swatch.Leather, Swatch.BarkDark, Swatch.CharFurDark };
        static readonly Swatch[] redPaint = { Swatch.HullRed, Swatch.TimberRedDark, Swatch.PlasterCream };
        static readonly Swatch[] mintPaint = { Swatch.PlasterMint, Swatch.LabTeal, Swatch.PlasterWhite };
        static readonly Swatch[] whitePaint = { Swatch.LabWhite, Swatch.PlasterWhite, Swatch.PlasterWhite };
        static readonly Swatch[] blackPaint = { Swatch.ClothBlack, Swatch.Black, Swatch.ClothGray };
        static readonly Swatch[] clayPaint = { Swatch.RoofTile, Swatch.Clay, Swatch.PlasterPeach };

        static Swatch[][] fabrics => new[] { tealPaint, winePaint, mustardPaint, navyPaint, greenPaint, creamPaint, leatherPaint };
        static Swatch[][] cabinets => new[] { tealPaint, greenPaint, navyPaint, creamPaint, winePaint };
        static Swatch[][] enamels => new[] { tealPaint, redPaint, mintPaint, whitePaint, blackPaint, mustardPaint };
        static Swatch[][] rugs => new[] { winePaint, tealPaint, navyPaint, greenPaint, mustardPaint };

        const string paintHint = " Com o martelo na mão, o botão de mirar troca a cor.";

        static Vector3 ViewToPose(Vector3 view) => Quaternion.Inverse(Quaternion.Euler(view)).eulerAngles;

        static Bounds Box(float x, float y, float z, float width, float height, float depth) => new Bounds(new Vector3(x, y, z), new Vector3(width, height, depth));

        static IEnumerable<DecorDesign> DecorDesigns()
        {
            Vector3 wallView = new Vector3(4f, 156f, 0f);
            yield return new DecorDesign { id = "mesa_madeira", name = "Mesa de Madeira", description = "Mesa de jantar para seis pessoas. As cadeiras encaixam embaixo.", size = new Vector2Int(3, 2), price = 80, itemScale = 0.26f, compound = true, boxes = new[] { Box(0f, 0.72f, 0f, 1.6f, 0.08f, 0.9f), Box(-0.672f, 0.34f, -0.372f, 0.09f, 0.68f, 0.09f), Box(0.672f, 0.34f, -0.372f, 0.09f, 0.68f, 0.09f), Box(-0.672f, 0.34f, 0.372f, 0.09f, 0.68f, 0.09f), Box(0.672f, 0.34f, 0.372f, 0.09f, 0.68f, 0.09f) } };
            yield return new DecorDesign { id = "mesa_redonda", name = "Mesa Redonda", description = "Mesa redonda de um pé só, boa para um canto da cozinha.", size = new Vector2Int(2, 2), price = 72, itemScale = 0.32f, compound = true, boxes = new[] { Box(0f, 0.725f, 0f, 1.12f, 0.07f, 0.58f), Box(0f, 0.725f, 0f, 0.58f, 0.07f, 1.12f), Box(0f, 0.725f, 0f, 0.86f, 0.07f, 0.86f), Box(0f, 0.4f, 0f, 0.2f, 0.6f, 0.2f), Box(0f, 0.06f, 0f, 0.6f, 0.12f, 0.6f) } };
            yield return new DecorDesign { id = "mesa_centro", name = "Mesa de Centro", description = "Mesinha baixa com livros e frutas na prateleira. Fica bem na frente do sofá.", size = new Vector2Int(2, 2), price = 56, itemScale = 0.34f };
            yield return new DecorDesign { id = "escrivaninha", name = "Escrivaninha", description = "Mesa de trabalho com gavetas, papéis e lápis.", size = new Vector2Int(3, 2), price = 100, itemScale = 0.3f, compound = true, boxes = new[] { Box(0f, 0.735f, 0f, 1.32f, 0.07f, 0.64f), Box(-0.4f, 0.36f, 0f, 0.46f, 0.7f, 0.58f), Box(0.59f, 0.35f, 0f, 0.07f, 0.7f, 0.56f) } };
            yield return new DecorDesign { id = "cadeira_madeira", name = "Cadeira", description = "Cadeira de madeira com almofada." + paintHint, health = 120f, size = new Vector2Int(2, 2), stack = 4, price = 34, itemScale = 0.42f, paints = fabrics, compound = true, reach = 0.4f, recline = 6f, boxes = new[] { Box(0f, 0.24f, 0f, 0.44f, 0.48f, 0.43f), Box(0f, 0.7f, -0.22f, 0.4f, 0.48f, 0.08f) } };
            yield return new DecorDesign { id = "banco_madeira", name = "Banco de Madeira", description = "Banco comprido para duas pessoas.", masculine = true, health = 140f, size = new Vector2Int(3, 1), stack = 2, price = 40, itemScale = 0.32f, compound = true, reach = 0.38f, boxes = new[] { Box(0f, 0.23f, 0f, 1.42f, 0.46f, 0.36f) } };
            yield return new DecorDesign { id = "banqueta", name = "Banqueta", description = "Banquinho de três pés com assento estofado." + paintHint, health = 100f, size = new Vector2Int(1, 2), stack = 4, price = 28, itemScale = 0.56f, paints = fabrics, compound = true, reach = 0.38f, boxes = new[] { Box(0f, 0.255f, 0f, 0.36f, 0.51f, 0.36f) } };
            yield return new DecorDesign { id = "poltrona", name = "Poltrona", description = "Poltrona fofa de braços redondos." + paintHint, size = new Vector2Int(2, 2), price = 96, itemScale = 0.4f, paints = fabrics, compound = true, recline = 9f, boxes = new[] { Box(0f, 0.225f, 0f, 0.9f, 0.45f, 0.74f), Box(0f, 0.7f, -0.29f, 0.74f, 0.6f, 0.22f), Box(-0.355f, 0.53f, 0.03f, 0.18f, 0.24f, 0.66f), Box(0.355f, 0.53f, 0.03f, 0.18f, 0.24f, 0.66f) } };
            yield return new DecorDesign { id = "sofa", name = "Sofá", description = "Sofá de dois lugares, para descansar com os amigos." + paintHint, masculine = true, health = 240f, size = new Vector2Int(4, 2), price = 160, itemScale = 0.25f, paints = fabrics, compound = true, recline = 9f, boxes = new[] { Box(0f, 0.225f, 0f, 1.92f, 0.45f, 0.76f), Box(0f, 0.64f, -0.29f, 1.8f, 0.5f, 0.24f), Box(-0.88f, 0.52f, 0.03f, 0.2f, 0.24f, 0.68f), Box(0.88f, 0.52f, 0.03f, 0.2f, 0.24f, 0.68f) } };
            yield return new DecorDesign { id = "balcao_cozinha", name = "Balcão de Cozinha", description = "Balcão com tampo de pedra, gavetas e 24 espaços. Encosta no fogão e na pia." + paintHint, masculine = true, health = 320f, size = new Vector2Int(2, 2), price = 130, itemScale = 0.36f, paints = cabinets, slots = new Vector2Int(6, 4), bounds = Box(0f, 0.45f, 0f, 0.92f, 0.9f, 0.64f), boxes = new[] { Box(0f, 0.453f, 0f, 0.92f, 0.906f, 0.64f) } };
            yield return new DecorDesign { id = "pia_cozinha", name = "Pia de Cozinha", description = "Pia com torneira de latão e um armário de 12 espaços embaixo." + paintHint, health = 320f, size = new Vector2Int(2, 2), price = 140, itemScale = 0.36f, paints = cabinets, slots = new Vector2Int(6, 2), bounds = Box(0f, 0.45f, 0f, 0.92f, 0.9f, 0.64f), boxes = new[] { Box(0f, 0.453f, 0f, 0.92f, 0.906f, 0.64f) } };
            yield return new DecorDesign { id = "fogao", name = "Fogão", description = "Fogão de quatro bocas. Cozinha tudo o que a fogueira cozinha." + paintHint, masculine = true, tier = BuildTier.Metal, health = 500f, size = new Vector2Int(2, 2), price = 150, itemScale = 0.38f, paints = enamels, cooks = true, bounds = Box(0f, 0.55f, 0f, 0.71f, 1.1f, 0.62f), boxes = new[] { Box(0f, 0.46f, 0f, 0.71f, 0.92f, 0.61f), Box(0f, 1f, -0.28f, 0.7f, 0.2f, 0.05f) } };
            yield return new DecorDesign { id = "geladeira", name = "Geladeira", description = "Geladeira antiga e bonita com 30 espaços." + paintHint, tier = BuildTier.Metal, health = 600f, size = new Vector2Int(2, 3), price = 190, itemScale = 0.3f, paints = enamels, slots = new Vector2Int(6, 5), openSfx = SfxId.CarDoor, pitch = 1.25f, swing = 75f };
            yield return new DecorDesign { id = "guarda_louca", name = "Guarda-Louça", description = "Armário alto com pratos e xícaras à mostra e 30 espaços nas portas." + paintHint, masculine = true, health = 320f, size = new Vector2Int(2, 3), price = 170, itemScale = 0.26f, paints = cabinets, slots = new Vector2Int(6, 5), bounds = Box(0f, 0.97f, 0f, 1.12f, 1.94f, 0.47f), boxes = new[] { Box(0f, 0.447f, 0f, 1.12f, 0.894f, 0.47f), Box(0f, 1.41f, -0.06f, 1.08f, 1.06f, 0.38f) } };
            yield return new DecorDesign { id = "estante_livros", name = "Estante de Livros", description = "Estante cheia de livros, com um globo e uma planta.", health = 260f, size = new Vector2Int(2, 3), price = 130, itemScale = 0.26f };
            yield return new DecorDesign { id = "criado_mudo", name = "Criado-Mudo", description = "Mesinha de cabeceira com gaveta de 8 espaços. Um abajur cabe em cima.", masculine = true, health = 140f, size = new Vector2Int(2, 2), price = 54, itemScale = 0.56f, slots = new Vector2Int(4, 2), paints = new[] { creamPaint }, openSfx = SfxId.ChestOpen, pitch = 1.3f, bounds = Box(0f, 0.285f, 0f, 0.5f, 0.57f, 0.42f) };
            yield return new DecorDesign { id = "prateleira_parede", name = "Prateleira", description = "Prende na parede. Cabem vasos, lampiões e outras coisas pequenas em cima.", mount = MountKind.Wall, health = 90f, size = new Vector2Int(2, 1), stack = 3, price = 30, itemScale = 0.44f, view = wallView, bounds = Box(0f, 0f, 0.13f, 1f, 0.4f, 0.25f), boxes = new[] { Box(0f, -0.0005f, 0.122f, 1f, 0.035f, 0.24f), Box(0f, -0.1f, 0.03f, 0.8f, 0.16f, 0.05f) } };
            yield return new DecorDesign { id = "tapete_grande", name = "Tapete Grande", description = "Tapete tecido de 2,4 por 1,5 metro. Dá para pôr os móveis em cima dele." + paintHint, masculine = true, health = 80f, size = new Vector2Int(3, 1), stack = 2, price = 50, itemScale = 0.22f, view = new Vector3(44f, 146f, 0f), paints = rugs, flat = true, clings = false };
            yield return new DecorDesign { id = "tapete_redondo", name = "Tapete Redondo", description = "Tapete redondo de crochê. Dá para pôr os móveis em cima dele." + paintHint, masculine = true, health = 80f, size = new Vector2Int(2, 2), stack = 2, price = 42, itemScale = 0.28f, view = new Vector3(50f, 146f, 0f), paints = rugs, flat = true, clings = false, boxes = new[] { Box(0f, 0.0062f, 0f, 1.7f, 0.0124f, 0.72f), Box(0f, 0.0062f, 0f, 0.72f, 0.0124f, 1.7f), Box(0f, 0.0062f, 0f, 1.22f, 0.0124f, 1.22f) } };
            yield return new DecorDesign { id = "quadro_grande", name = "Quadro Grande", description = "Quadro de moldura escura com quatro paisagens para escolher. Com o martelo na mão, o botão de mirar troca a pintura.", masculine = true, mount = MountKind.Wall, health = 60f, size = new Vector2Int(2, 2), stack = 3, price = 46, itemScale = 0.46f, view = wallView, faces = true, action = "Trocar a pintura" };
            yield return new DecorDesign { id = "quadro_pequeno", name = "Quadro Pequeno", description = "Quadrinho com três pinturas para escolher. Com o martelo na mão, o botão de mirar troca a pintura.", masculine = true, mount = MountKind.Wall, health = 50f, size = new Vector2Int(1, 2), stack = 5, price = 28, itemScale = 0.7f, view = wallView, faces = true, action = "Trocar a pintura" };
            yield return new DecorDesign { id = "cortina", name = "Cortina", description = "Encaixa sozinha em cima das janelas da base. Abre e fecha." + paintHint, mount = MountKind.Wall, health = 60f, size = new Vector2Int(2, 2), stack = 4, price = 44, itemScale = 0.34f, view = wallView, paints = fabrics, overWindow = true, bounds = Box(0f, -0.62f, 0.107f, 1.7f, 1.36f, 0.15f), boxes = new[] { Box(0f, 0f, 0.1f, 1.8f, 0.07f, 0.12f) }, cloth = Box(0f, -0.66f, 0.12f, 1.42f, 1.24f, 0.05f) };
            yield return new DecorDesign { id = "relogio_parede", name = "Relógio de Parede", description = "Relógio de pêndulo que marca a hora certa da ilha.", masculine = true, mount = MountKind.Wall, tier = BuildTier.Wood, health = 70f, size = new Vector2Int(1, 2), stack = 2, price = 60, itemScale = 0.66f, view = wallView };
            yield return new DecorDesign { id = "trofeu_cervo", name = "Cabeça de Cervo", description = "Troféu de caça feito de madeira e pano. Nenhum bicho se machucou.", mount = MountKind.Wall, health = 90f, size = new Vector2Int(2, 2), stack = 2, price = 70, itemScale = 0.42f, view = new Vector3(4f, 142f, 0f), bounds = Box(0f, 0.16f, 0.245f, 0.62f, 0.94f, 0.48f), boxes = new[] { Box(0f, -0.02f, 0.03f, 0.38f, 0.56f, 0.06f), Box(0f, 0.08f, 0.25f, 0.2f, 0.3f, 0.42f) } };
            yield return new DecorDesign { id = "planta_vaso", name = "Planta no Vaso", description = "Folhagem grande para alegrar a sala." + paintHint, health = 60f, size = new Vector2Int(2, 2), stack = 2, price = 40, itemScale = 0.4f, paints = new[] { clayPaint, whitePaint, tealPaint, navyPaint, mustardPaint }, clings = false, bounds = Box(0f, 0.55f, 0f, 0.62f, 1.1f, 0.62f), boxes = new[] { Box(0f, 0.17f, 0f, 0.42f, 0.34f, 0.42f) } };
            yield return new DecorDesign { id = "vaso_flores", name = "Vaso de Flores", description = "Flores frescas para a mesa ou a prateleira." + paintHint, masculine = true, health = 40f, size = new Vector2Int(1, 2), stack = 4, price = 30, itemScale = 0.72f, paints = new[] { new[] { Swatch.PlasterWhite, Swatch.Denim, Swatch.BlossomPink }, new[] { Swatch.LabTeal, Swatch.AirlinerTeal, Swatch.BlossomYellow }, new[] { Swatch.RoofTile, Swatch.Clay, Swatch.PlasterSky }, new[] { Swatch.ClothNavy, Swatch.Denim, Swatch.HullRed } }, clings = false, bounds = Box(0f, 0.25f, 0f, 0.26f, 0.5f, 0.26f), boxes = new[] { Box(0f, 0.12f, 0f, 0.17f, 0.24f, 0.17f) } };
        }

        static IEnumerable<LampDesign> DecorLamps()
        {
            yield return new LampDesign
            {
                id = "abajur",
                name = "Abajur",
                noun = "o abajur",
                description = "Luz macia para o criado-mudo ou a escrivaninha.",
                group = BuildGroup.Decoration,
                tier = BuildTier.Wood,
                health = 70f,
                price = 70,
                itemScale = 0.8f,
                size = new Vector2Int(1, 2),
                bounds = Box(0f, 0.245f, 0f, 0.3f, 0.49f, 0.3f),
                boxes = new[] { Box(0f, 0.23f, 0f, 0.22f, 0.46f, 0.22f) },
                intensity = 1.75f,
                range = 8.5f,
                flicker = 0f,
                sway = 0f,
                castShadow = false,
                iconEuler = ViewToPose(new Vector3(14f, 0f, 0f))
            };
            yield return new LampDesign
            {
                id = "luminaria_pe",
                name = "Luminária de Pé",
                noun = "a luminária",
                description = "Luminária alta de três pés, para o canto da sala.",
                group = BuildGroup.Decoration,
                tier = BuildTier.Wood,
                health = 100f,
                stack = 2,
                price = 110,
                itemScale = 0.4f,
                size = new Vector2Int(1, 3),
                bounds = Box(0f, 0.755f, 0f, 0.46f, 1.51f, 0.46f),
                boxes = new[] { Box(0f, 0.6f, 0f, 0.26f, 1.2f, 0.26f), Box(0f, 1.34f, 0f, 0.36f, 0.3f, 0.36f) },
                intensity = 2.7f,
                range = 11f,
                flicker = 0f,
                sway = 0f,
                castShadow = false,
                iconEuler = ViewToPose(new Vector3(14f, 0f, 0f))
            };
            yield return new LampDesign
            {
                id = "lustre",
                name = "Lustre",
                noun = "o lustre",
                description = "Roda de carroça com seis velas, presa no teto por correntes. Clareia o salão inteiro.",
                group = BuildGroup.Decoration,
                mount = MountKind.Ceiling,
                tier = BuildTier.Wood,
                health = 160f,
                stack = 2,
                price = 180,
                itemScale = 0.36f,
                size = new Vector2Int(2, 2),
                bounds = Box(0f, -0.4f, 0f, 0.94f, 0.8f, 0.94f),
                boxes = new[] { Box(0f, -0.62f, 0f, 0.8f, 0.26f, 0.8f) },
                intensity = 3.9f,
                range = 13f,
                flicker = 0.12f,
                sway = 0.008f,
                swing = 1f,
                castShadow = false,
                iconEuler = ViewToPose(new Vector3(18f, 20f, 0f)),
                itemEuler = new Vector3(18f, 20f, 0f)
            };
        }

        static void AddDecor(List<BuildPiece> pieces, Context context)
        {
            foreach (DecorDesign design in DecorDesigns()) pieces.Add(CreatePiece(DecorSpec(design, context), context));
            bool background = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;
            foreach (LampDesign design in DecorLamps()) pieces.Add(CreatePiece(LampSpec(design, context), context));
            ShaderUtil.allowAsyncCompilation = background;
        }

        static Vector2[] Painted(BlenderPart part, Swatch[] paint)
        {
            var from = new Vector2[paintSlots.Length];
            for (int i = 0; i < from.Length; i++) from[i] = Palette.Uv(paintSlots[i]);
            var uvs = (Vector2[])part.uvs.Clone();
            for (int i = 0; i < uvs.Length; i++)
            {
                for (int k = 0; k < from.Length; k++)
                {
                    if ((uvs[i] - from[k]).sqrMagnitude > 0.0000001f) continue;
                    uvs[i] = Palette.Uv(paint[k]);
                    break;
                }
            }
            return uvs;
        }

        static bool TakesPaint(BlenderPart part)
        {
            foreach (Swatch slot in paintSlots)
            {
                Vector2 uv = Palette.Uv(slot);
                foreach (Vector2 point in part.uvs)
                {
                    if ((point - uv).sqrMagnitude < 0.0000001f) return true;
                }
            }
            return false;
        }

        static Mesh DecorMesh(DecorDesign design, BlenderPart part, int variant, Dictionary<string, Mesh> meshes)
        {
            bool painted = design.paints.Length > 0 && TakesPaint(part);
            string key = design.id + "_" + part.name.ToLowerInvariant() + (painted && variant > 0 ? "_" + variant : string.Empty);
            if (meshes.TryGetValue(key, out Mesh mesh)) return mesh;
            Mesh made = part.ToMesh(key);
            if (painted) made.SetUVs(0, Painted(part, design.paints[variant]));
            meshes[key] = mesh = BuildKit.SaveMesh(made, meshFolder + "/Decor_" + key + ".asset");
            return mesh;
        }

        static bool IsMarker(BlenderPart part) => part.points.Length == 0;

        static bool ShownClosed(BlenderPart part) => !IsMarker(part) && part.name != "Aberta" && part.name != "Conteudo" && (!part.name.StartsWith("Tela") || part.name == "Tela0");

        static Bounds MeasureDecor(BlenderModel model)
        {
            var box = new Bounds();
            bool any = false;
            foreach (BlenderPart part in model.parts)
            {
                if (!ShownClosed(part)) continue;
                foreach (Vector3 point in part.points)
                {
                    if (!any) box = new Bounds(point + part.pivot, Vector3.zero);
                    any = true;
                    box.Encapsulate(point + part.pivot);
                }
            }
            return box;
        }

        static Spec DecorSpec(DecorDesign design, Context context)
        {
            BlenderModel model = BlenderModel.Load("DECOR/" + design.id);
            var meshes = new Dictionary<string, Mesh>();
            Bounds full = MeasureDecor(model);
            Bounds bounds = design.bounds ?? full;
            ItemDefinition item = PlaceableItem(context, new ItemInfo { id = design.id, name = design.name, description = design.description, size = design.size, stack = design.stack, price = design.price, scale = design.itemScale, build = kit => DecorItem(kit, model, design, full.center) });
            item.iconEuler = design.view;
            EditorUtility.SetDirty(item);
            var rig = new Dictionary<string, GameObject>();
            return new Spec
            {
                id = design.id,
                displayName = design.name,
                description = design.description,
                kind = PieceKind.Placeable,
                mount = design.mount,
                group = BuildGroup.Decoration,
                tier = design.tier,
                maxHealth = design.health,
                cost = Cost(item, 1),
                boundsCenter = bounds.center,
                boundsSize = bounds.size,
                debris = "pequeno",
                puff = "poeira_pequena",
                item = item,
                iconEuler = ViewToPose(design.view),
                visual = (parts, ctx) => DecorVisual(parts, ctx, design, model, meshes, rig),
                colliders = (root, parts) => DecorColliders(root, design, bounds),
                components = (root, parts, ctx) => DecorComponents(root, parts, design, model, meshes, rig)
            };
        }

        static void DecorItem(MeshKit kit, BlenderModel model, DecorDesign design, Vector3 middle)
        {
            foreach (BlenderPart part in model.parts)
            {
                if (!ShownClosed(part)) continue;
                Vector2[] uvs = design.paints.Length > 0 ? Painted(part, design.paints[0]) : part.uvs;
                kit.Weave(part.points, part.normals, uvs, part.triangles, part.pivot - middle);
            }
        }

        static void DecorVisual(Parts parts, Context context, DecorDesign design, BlenderModel model, Dictionary<string, Mesh> meshes, Dictionary<string, GameObject> rig)
        {
            foreach (BlenderPart part in model.parts)
            {
                if (IsMarker(part) || parts.ghost && !ShownClosed(part)) continue;
                GameObject made = AddPart(parts, parts.visual, part.name, DecorMesh(design, part, 0, meshes), context.lit);
                made.transform.localPosition = part.pivot;
                if (parts.ghost) continue;
                rig[part.name] = made;
                if (part.name == "Conteudo") parts.contents.Add(made);
                if (part.name.StartsWith("Tela") && part.name != "Tela0" || part.name == "Aberta") made.SetActive(false);
                if (part.name.StartsWith("PortaE")) parts.movers.Add(new ContainerMover { part = made.transform, openEuler = new Vector3(0f, design.swing, 0f) });
                if (part.name.StartsWith("PortaD")) parts.movers.Add(new ContainerMover { part = made.transform, openEuler = new Vector3(0f, -design.swing, 0f) });
                if (part.name.StartsWith("Gaveta")) parts.movers.Add(new ContainerMover { part = made.transform, openOffset = new Vector3(0f, 0f, 0.24f) });
            }
        }

        static void DecorColliders(GameObject root, DecorDesign design, Bounds bounds)
        {
            foreach (Bounds box in design.boxes ?? new[] { bounds }) AddBox(root, box.center, box.size);
            if (design.cloth.size.sqrMagnitude > 0f) AddBox(root, design.cloth.center, design.cloth.size).isTrigger = true;
        }

        static void DecorComponents(GameObject root, Parts parts, DecorDesign design, BlenderModel model, Dictionary<string, Mesh> meshes, Dictionary<string, GameObject> rig)
        {
            if (design.slots.x > 0)
            {
                var box = root.AddComponent<StorageBox>();
                box.width = design.slots.x;
                box.height = design.slots.y;
                box.title = design.name;
                box.masculine = design.masculine;
                box.visual = CrateBuilder.AddVisual(root, parts.movers, parts.contents);
                box.visual.openSfx = design.openSfx;
                box.visual.pitch = design.pitch;
                box.visual.openSeconds = 0.6f;
            }
            if (design.cooks)
            {
                var station = root.AddComponent<CraftingStation>();
                station.kind = CraftingStationKind.Campfire;
                station.workPoint = new Vector3(0f, 1.05f, 0.1f);
                station.ownPrompt = "[E] Cozinhar no fogão";
                KitchenStations.Equip(root, CraftingStationKind.Campfire, station.workPoint, new Vector3(-0.17f, 0.93f, 0.13f), new Vector3(0.17f, 0.93f, 0.13f), new Vector3(-0.17f, 0.93f, -0.13f), new Vector3(0.17f, 0.93f, -0.13f));
            }
            var furniture = root.AddComponent<Furniture>();
            furniture.flat = design.flat;
            furniture.compound = design.compound;
            furniture.clings = design.clings;
            furniture.overWindow = design.overWindow;
            furniture.variantAction = design.action;
            if (design.paints.Length > 1)
            {
                var skins = new List<FurnitureSkin>();
                foreach (BlenderPart part in model.parts)
                {
                    if (IsMarker(part) || !TakesPaint(part)) continue;
                    var skin = new FurnitureSkin { filter = rig[part.name].GetComponent<MeshFilter>(), meshes = new Mesh[design.paints.Length] };
                    for (int i = 0; i < skin.meshes.Length; i++) skin.meshes[i] = DecorMesh(design, part, i, meshes);
                    skins.Add(skin);
                }
                furniture.skins = skins.ToArray();
                furniture.variants = design.paints.Length;
            }
            if (design.faces)
            {
                var faces = new List<GameObject>();
                for (int i = 0; rig.TryGetValue("Tela" + i, out GameObject face); i++) faces.Add(face);
                furniture.faces = faces.ToArray();
                furniture.variants = faces.Count;
            }
            if (rig.TryGetValue("Fechada", out GameObject drawn))
            {
                furniture.drawnParts = drawn;
                furniture.gatheredParts = rig["Aberta"];
            }
            if (rig.TryGetValue("Horas", out GameObject hours))
            {
                furniture.hourHand = hours.transform;
                furniture.minuteHand = rig["Minutos"].transform;
                furniture.pendulum = rig["Pendulo"].transform;
            }
            var seats = new List<VehicleSeat>();
            foreach (BlenderPart part in model.parts)
            {
                if (part.name.StartsWith("Assento")) seats.Add(DecorSeat(root.transform, part, design));
            }
            furniture.seats = seats.ToArray();
            if (seats.Count > 0 || drawn != null || furniture.hourHand != null) root.AddComponent<FurnitureUse>();
        }

        static VehicleSeat DecorSeat(Transform root, BlenderPart point, DecorDesign design)
        {
            Transform anchor = BuildKit.NewObject(point.name, root, Layers.structure).transform;
            anchor.localPosition = point.pivot + Vector3.up * hipRise;
            var seat = new VehicleSeat { title = "Assento", anchor = anchor, recline = design.recline, armed = true };
            for (int side = -1; side <= 1; side += 2)
            {
                Transform foot = BuildKit.NewObject(point.name + (side < 0 ? "PeE" : "PeD"), root, Layers.structure).transform;
                foot.localPosition = new Vector3(point.pivot.x + side * 0.14f, ankleRise, point.pivot.z + design.reach);
                if (side < 0) seat.footLeft = foot;
                else seat.footRight = foot;
            }
            return seat;
        }
    }
}
