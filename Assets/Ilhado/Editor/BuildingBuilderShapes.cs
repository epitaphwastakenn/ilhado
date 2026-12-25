using System.Collections.Generic;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class BuildingBuilder
    {
        const string shapeModel = "CONSTR/formas";
        const float rampDepth = 0.1f;
        const float rampSide = BuildingSystem.halfCell - 0.012f;
        const float rampPlinth = BuildingSystem.halfCell - 0.05f;
        const float rampLip = 0.002f;
        const float rampEdge = BuildingSystem.halfCell + 0.001f;
        const float diagonalDrop = 0.015f;
        const float slopeAngle = 28.072487f;
        const float slopeLength = 3.4f;
        const float diagonalBody = BuildingSystem.diagonalHalf - 0.15f;
        const float diagonalReach = BuildingSystem.diagonalHalf + BuildingSystem.wallHalfLength - BuildingSystem.halfCell;
        const float tallTop = BuildingSystem.halfRise + bodyBottom;
        const float copingHeight = 0.085f;

        static readonly Vector3 diagonalOut = new Vector3(0.70710678f, 0f, 0.70710678f);
        static readonly Quaternion slope = Quaternion.Euler(-slopeAngle, 0f, 0f);
        static readonly Vector3 slopeMiddle = new Vector3(0f, BuildingSystem.halfRise * 0.5f, 0f);

        static void AddShapes(List<Spec> specs, BuildTier tier, Context context)
        {
            specs.Add(HalfWallSpec(tier, context));
            specs.Add(DiagonalWallSpec(tier, PieceKind.DiagonalWall, context));
            specs.Add(DiagonalWallSpec(tier, PieceKind.Doorway, context));
            specs.Add(DiagonalWallSpec(tier, PieceKind.Window, context));
            specs.Add(DiagonalHalfWallSpec(tier, context));
            specs.Add(DiagonalFoundationSpec(tier, context));
            specs.Add(DiagonalFloorSpec(tier, context));
            specs.Add(RampSpec(tier, context));
        }

        static Spec HalfWallSpec(BuildTier tier, Context context)
        {
            return new Spec
            {
                id = "meia_parede_" + TierKey(tier),
                displayName = "Meia Parede de " + BuildText.TierName(tier),
                description = "Mureta para atirar por cima. Duas empilhadas fecham uma parede inteira." + UpgradeNote(tier),
                kind = PieceKind.HalfWall,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 10, 15, 11),
                boundsCenter = new Vector3(0f, BuildingSystem.parapetTop * 0.5f, 0f),
                boundsSize = new Vector3(BuildingSystem.cellSize, BuildingSystem.parapetTop, BuildingSystem.wallThickness),
                debris = "meia",
                puff = "poeira_linha",
                iconEuler = new Vector3(14f, -32f, 0f),
                visual = (parts, ctx) => HalfWallVisual(parts, ctx, tier, false),
                colliders = (root, parts) => HalfWallColliders(root, parts, BuildingSystem.wallHalfLength)
            };
        }

        static Spec DiagonalHalfWallSpec(BuildTier tier, Context context)
        {
            Spec spec = HalfWallSpec(tier, context);
            spec.id = "meia_parede_diagonal_" + TierKey(tier);
            spec.cost = TierCost(context, tier, 13, 20, 15);
            spec.boundsSize = new Vector3(BuildingSystem.diagonalHalf * 2f, BuildingSystem.parapetTop, BuildingSystem.wallThickness);
            spec.debris = "meiadiagonal";
            spec.puff = "poeira_diagonal";
            spec.visual = (parts, ctx) => HalfWallVisual(parts, ctx, tier, true);
            spec.colliders = (root, parts) => HalfWallColliders(root, parts, diagonalReach);
            return spec;
        }

        static Spec DiagonalWallSpec(BuildTier tier, PieceKind kind, Context context)
        {
            Spec straight = WallSpec(tier, kind, context);
            return new Spec
            {
                id = straight.id.Replace("_" + TierKey(tier), "_diagonal_" + TierKey(tier)),
                displayName = straight.displayName,
                description = straight.description,
                kind = kind,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 26, 40, 29),
                boundsCenter = new Vector3(0f, BuildingSystem.wallHeight * 0.5f, 0f),
                boundsSize = new Vector3(BuildingSystem.diagonalHalf * 2f, BuildingSystem.wallHeight, BuildingSystem.wallThickness),
                debris = "diagonal",
                puff = "poeira_diagonal",
                iconEuler = new Vector3(14f, -32f, 0f),
                visual = (parts, ctx) => DiagonalWallVisual(parts, ctx, tier, kind),
                colliders = (root, parts) => WallColliders(root, kind, diagonalReach)
            };
        }

        static Spec DiagonalFoundationSpec(BuildTier tier, Context context)
        {
            return new Spec
            {
                id = "fundacao_diagonal_" + TierKey(tier),
                displayName = "Fundação Diagonal de " + BuildText.TierName(tier),
                description = "Meia fundação, cortada de canto a canto. Encaixa nas outras e, com a outra metade, fecha o quadrado." + UpgradeNote(tier),
                kind = PieceKind.DiagonalFoundation,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 18, 24, 18),
                boundsCenter = new Vector3(-0.7f, -BuildingSystem.foundationThickness * 0.5f, -0.7f),
                boundsSize = new Vector3(1.6f, BuildingSystem.foundationThickness, 1.6f),
                debris = "triangulo",
                puff = "poeira_laje",
                iconEuler = new Vector3(32f, 152f, 0f),
                visual = (parts, ctx) => DiagonalFoundationVisual(parts, ctx, tier),
                colliders = (root, parts) => AddHull(root, "colisor_fundacao_diagonal", TriangleHull(BuildingSystem.foundationThickness))
            };
        }

        static Spec DiagonalFloorSpec(BuildTier tier, Context context)
        {
            return new Spec
            {
                id = "piso_diagonal_" + TierKey(tier),
                displayName = "Piso Diagonal de " + BuildText.TierName(tier),
                description = "Meio piso, cortado de canto a canto. Serve de andar e de telhado." + UpgradeNote(tier),
                kind = PieceKind.DiagonalFloor,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 12, 18, 14),
                boundsCenter = new Vector3(-0.7f, -BuildingSystem.floorThickness * 0.5f, -0.7f),
                boundsSize = new Vector3(1.6f, BuildingSystem.floorThickness, 1.6f),
                debris = "triangulo",
                puff = "poeira_laje",
                iconEuler = new Vector3(40f, 152f, 0f),
                visual = (parts, ctx) => ShapePart(parts, ctx, parts.visual, "Corpo", "pisodiagonal", tier, () => DiagonalSlabKit(tier, false)),
                colliders = (root, parts) => AddHull(root, "colisor_piso_diagonal", TriangleHull(BuildingSystem.floorThickness))
            };
        }

        static Spec RampSpec(BuildTier tier, Context context)
        {
            return new Spec
            {
                id = "rampa_" + TierKey(tier),
                displayName = "Rampa de " + BuildText.TierName(tier),
                description = "Sobe meio andar: duas seguidas chegam ao andar de cima. Também desce do piso até o chão e serve de telhado." + UpgradeNote(tier),
                kind = PieceKind.Ramp,
                tier = tier,
                maxHealth = TierHealth(tier),
                cost = TierCost(context, tier, 20, 28, 20),
                boundsCenter = new Vector3(0f, BuildingSystem.halfRise * 0.4f, 0.2f),
                boundsSize = new Vector3(BuildingSystem.cellSize - 0.2f, BuildingSystem.halfRise * 0.7f, BuildingSystem.cellSize - 0.6f),
                debris = "rampa",
                puff = "poeira_laje",
                iconEuler = new Vector3(-24f, 34f, 0f),
                visual = (parts, ctx) => ShapePart(parts, ctx, parts.visual, "Corpo", "rampa", tier, () => RampKit(tier)),
                colliders = (root, parts) => AddHull(root, "colisor_rampa", RampHull())
            };
        }

        static Mesh ShapeArmor(Context context, string name)
        {
            if (context.shapes == null) context.shapes = new Armor(shapeModel);
            if (context.shapes.meshes.TryGetValue(name, out Mesh mesh)) return mesh;
            mesh = BuildKit.SaveMesh(SealArmor(context.shapes.model.Part(name), name), meshFolder + "/" + name + ".asset");
            context.shapes.meshes[name] = mesh;
            return mesh;
        }

        static GameObject ShapePart(Parts parts, Context context, Transform parent, string name, string shape, BuildTier tier, System.Func<MeshKit> build)
        {
            GameObject body = AddPart(parts, parent, name, CachedMesh(context, shape + "_" + TierKey(tier), build), context.lit);
            if (tier != BuildTier.Metal || parts.ghost) return body;
            parts.levelParts.Add(body);
            parts.partLevels.Add(0);
            for (int level = 1; level <= StructurePiece.maxLevel; level++)
            {
                GameObject part = AddPart(parts, parent, name + "Nivel" + (level + 1), ShapeArmor(context, shape + "_" + (level + 1)), context.lit);
                part.SetActive(false);
                parts.levelParts.Add(part);
                parts.partLevels.Add(level);
            }
            return body;
        }

        static GameObject ShapeHolder(Parts parts, Transform parent, string name)
        {
            GameObject holder = BuildKit.NewObject(name, parent, parts.ghost ? ghostLayer : Layers.structure);
            return holder;
        }

        static void HalfWallVisual(Parts parts, Context context, BuildTier tier, bool slanted)
        {
            string mark = slanted ? "diagonal" : string.Empty;
            float corner = slanted ? BuildingSystem.diagonalHalf : BuildingSystem.halfCell;
            GameObject low = ShapeHolder(parts, parts.visual, "Baixa");
            GameObject tall = ShapeHolder(parts, parts.visual, "Alta");
            ShapePart(parts, context, low.transform, "Corpo", "mureta" + mark, tier, () => HalfWallKit(tier, true, slanted));
            ShapePart(parts, context, tall.transform, "Corpo", "meiaparede" + mark, tier, () => HalfWallKit(tier, false, slanted));
            parts.lowParts.Add(low);
            parts.tallParts.Add(tall);
            for (int end = 0; end < 2; end++)
            {
                GameObject post = ShapeHolder(parts, parts.visual, "Pilar" + end);
                post.transform.localPosition = new Vector3(end == 0 ? -corner : corner, 0f, 0f);
                GameObject lowPost = ShapeHolder(parts, post.transform, "Baixo");
                GameObject tallPost = ShapeHolder(parts, post.transform, "Alto");
                ShapePart(parts, context, lowPost.transform, "Pilar", "pilarbaixo", tier, () => HalfPostKit(tier, true));
                ShapePart(parts, context, tallPost.transform, "Pilar", "pilarmeio", tier, () => HalfPostKit(tier, false));
                parts.lowParts.Add(lowPost);
                parts.tallParts.Add(tallPost);
                parts.posts.Add(post);
            }
            StructurePiece.ShowParts(parts.lowParts.ToArray(), parts.tallParts.ToArray(), parts.ghost);
        }

        static void HalfWallColliders(GameObject root, Parts parts, float reach)
        {
            float length = reach * 2f;
            WallBox(root, 0f, length, colliderBottom, BuildingSystem.parapetTop);
            GameObject top = BuildKit.NewObject("Topo", root.transform, Layers.structure);
            WallBox(top, 0f, length, BuildingSystem.parapetTop - 0.02f, BuildingSystem.halfRise + colliderBottom);
            parts.tallParts.Add(top);
        }

        static void DiagonalWallVisual(Parts parts, Context context, BuildTier tier, PieceKind kind)
        {
            string shape = kind == PieceKind.Doorway ? "batentediagonal" : kind == PieceKind.Window ? "janeladiagonal" : "paredediagonal";
            ShapePart(parts, context, parts.visual, "Corpo", shape, tier, () => WallKit(tier, kind, diagonalBody, diagonalDrop));
            for (int end = 0; end < 2; end++)
            {
                Mesh mesh = CachedMesh(context, "pilar_" + TierKey(tier), () => PostKit(tier));
                bool leveled = tier == BuildTier.Metal && !parts.ghost;
                GameObject post = leveled ? LeveledHolder(parts, parts.visual, "Pilar" + end, mesh, "pilar", context) : AddPart(parts, parts.visual, "Pilar" + end, mesh, context.lit);
                post.transform.localPosition = new Vector3(end == 0 ? -BuildingSystem.diagonalHalf : BuildingSystem.diagonalHalf, 0f, 0f);
                parts.posts.Add(post);
            }
        }

        static void DiagonalFoundationVisual(Parts parts, Context context, BuildTier tier)
        {
            ShapePart(parts, context, parts.visual, "Corpo", "fundacaodiagonal", tier, () => DiagonalSlabKit(tier, true));
            Mesh stilt = CachedMesh(context, "estaca_" + TierKey(tier), () => StiltKit(tier));
            float near = 0.32f - BuildingSystem.halfCell;
            const float far = 0.66f;
            float width = StiltWidth(tier);
            for (int i = 0; i < 3; i++)
            {
                bool leveled = tier == BuildTier.Metal && !parts.ghost;
                GameObject post = leveled ? LeveledHolder(parts, parts.visual, "Estaca" + i, stilt, "estaca", context) : AddPart(parts, parts.visual, "Estaca" + i, stilt, context.lit);
                post.transform.localPosition = new Vector3(i == 1 ? far : near, -BuildingSystem.foundationThickness, i == 2 ? far : near);
                parts.stilts.Add(post.transform);
                if (!parts.ghost) AddBox(post, new Vector3(0f, -0.5f, 0f), new Vector3(width, 1f, width));
            }
        }

        static void AddHull(GameObject root, string name, MeshKit kit)
        {
            var hull = root.AddComponent<MeshCollider>();
            hull.sharedMesh = BuildKit.SaveMesh(kit, meshFolder + "/" + name + ".asset");
            hull.convex = true;
        }

        static MeshKit TriangleHull(float depth)
        {
            float half = BuildingSystem.halfCell;
            return Extrude(new[] { new Vector3(-half, 0f, -half), new Vector3(half, 0f, -half), new Vector3(-half, 0f, half) }, Vector3.down * depth, Swatch.White);
        }

        static MeshKit RampHull()
        {
            float half = BuildingSystem.halfCell;
            return Extrude(new[] { new Vector3(-half, -rampDepth, -half), new Vector3(-half, 0f, -half), new Vector3(-half, BuildingSystem.halfRise, half), new Vector3(-half, -rampDepth, half) }, Vector3.right * BuildingSystem.cellSize, Swatch.White);
        }

        static MeshKit Extrude(Vector3[] outline, Vector3 along, Swatch swatch)
        {
            var kit = new MeshKit();
            Extrude(kit, outline, along, swatch);
            return kit;
        }

        static void Extrude(MeshKit kit, Vector3[] outline, Vector3 along, Swatch swatch)
        {
            Vector3 middle = along * 0.5f;
            foreach (Vector3 point in outline) middle += point / outline.Length;
            for (int i = 0; i < outline.Length; i++)
            {
                Vector3 next = outline[(i + 1) % outline.Length];
                kit.QuadAround(outline[i], next, next + along, outline[i] + along, middle, swatch);
                if (i == 0 || i == outline.Length - 1) continue;
                kit.TriangleAround(outline[0], outline[i], next, middle, swatch);
                kit.TriangleAround(outline[0] + along, outline[i] + along, next + along, middle, swatch);
            }
        }

        static Swatch TrimOf(BuildTier tier) => tier == BuildTier.Wood ? Swatch.WoodDark : tier == BuildTier.Stone ? Swatch.StoneBlockDark : Swatch.MetalPlateDark;

        static Swatch CoreOf(BuildTier tier) => tier == BuildTier.Wood ? Swatch.PlankDark : tier == BuildTier.Stone ? Swatch.ConcreteDark : Swatch.MetalPlateDark;

        static MeshKit HalfWallKit(BuildTier tier, bool low, bool slanted)
        {
            var kit = new MeshKit { matrix = Matrix4x4.Translate(Vector3.down * (slanted ? diagonalDrop : 0f)) };
            var random = new System.Random((low ? 1301 : 1201) + (int)tier * 31 + (slanted ? 7 : 0));
            float reach = slanted ? diagonalBody : bodyHalf;
            float thickness = BuildingSystem.wallThickness;
            float top = low ? BuildingSystem.parapetTop - copingHeight * 0.5f : tallTop;
            if (tier == BuildTier.Stone) Seams(kit, tier, reach + 0.02f, bodyBottom + 0.03f, top - 0.03f);
            Panel(kit, random, tier, new Rect(-reach, bodyBottom, reach * 2f, top - bodyBottom));
            Swatch trim = TrimOf(tier);
            if (low) kit.Box(new Vector3(0f, BuildingSystem.parapetTop - copingHeight * 0.5f, 0f), new Vector3(reach * 2f, copingHeight, thickness + 0.12f), trim);
            else kit.Box(new Vector3(0f, tallTop - 0.05f, 0f), new Vector3(reach * 2f, 0.1f, thickness + 0.034f), trim);
            return kit;
        }

        static MeshKit HalfPostKit(BuildTier tier, bool low)
        {
            var kit = new MeshKit();
            float width = postHalf * 2f;
            float top = low ? BuildingSystem.parapetTop + 0.02f : BuildingSystem.halfRise + postBottom;
            float height = top - postBottom;
            float middle = (top + postBottom) * 0.5f;
            Swatch band = tier == BuildTier.Wood ? Swatch.BarkDark : tier == BuildTier.Stone ? Swatch.StoneBlock : Swatch.MetalPlate;
            if (tier == BuildTier.Stone)
            {
                int blocks = low ? 3 : 4;
                float course = height / blocks;
                kit.Box(new Vector3(0f, middle, 0f), new Vector3(width - 0.04f, height, width - 0.04f), Swatch.ConcreteDark);
                for (int i = 0; i < blocks; i++) kit.Box(new Vector3(0f, postBottom + course * (i + 0.5f), 0f), new Vector3(width, course - 0.03f, width), i % 3 == 1 ? Swatch.StoneBlock : Swatch.StoneBlockDark);
            }
            else
            {
                kit.Box(new Vector3(0f, middle, 0f), new Vector3(width, height, width), TrimOf(tier));
                kit.Box(new Vector3(0f, postBottom + (tier == BuildTier.Wood ? 0.3f : 0.12f), 0f), new Vector3(width + 0.03f, 0.1f, width + 0.03f), band);
                if (!low) kit.Box(new Vector3(0f, top - (tier == BuildTier.Wood ? 0.3f : 0.12f), 0f), new Vector3(width + 0.03f, 0.1f, width + 0.03f), band);
            }
            if (low) kit.Box(new Vector3(0f, top + 0.03f, 0f), new Vector3(width + 0.09f, 0.075f, width + 0.09f), band);
            return kit;
        }

        static void RecutDiagonals(Context context)
        {
            foreach (BuildTier tier in tiers)
            {
                foreach (bool foundation in new[] { true, false })
                {
                    string key = TierKey(tier);
                    Mesh whole = context.meshes[(foundation ? "fundacao_" : "piso_") + key];
                    string name = (foundation ? "fundacaodiagonal_" : "pisodiagonal_") + key;
                    BuildKit.SaveMesh(DiagonalSlabKit(tier, foundation, whole), meshFolder + "/" + name + ".asset");
                }
            }
        }

        static MeshKit DiagonalSlabKit(BuildTier tier, bool foundation, Mesh whole = null)
        {
            var edge = new Plane(diagonalOut, diagonalOut * (foundation ? -0.024f : -0.012f));
            if (whole == null) whole = (foundation ? FoundationKit(tier) : FloorKit(tier)).ToMesh("inteira");
            MeshKit kit = BuildingCutter.Cut(whole, 0.0048f, edge);
            float limit = BuildingSystem.halfCell - 0.004f;
            var random = new System.Random(1501 + (int)tier * 17 + (foundation ? 5 : 0));
            kit.Merge(BuildingCutter.Cut(source => DiagonalEdge(source, random, tier, foundation), new Plane(Vector3.left, new Vector3(-limit, 0f, 0f)), new Plane(Vector3.back, new Vector3(0f, 0f, -limit))));
            return kit;
        }

        static void DiagonalEdge(MeshKit kit, System.Random random, BuildTier tier, bool foundation)
        {
            kit.matrix = Matrix4x4.Rotate(Quaternion.Euler(0f, 45f, 0f));
            float reach = BuildingSystem.diagonalHalf;
            void Beam(float y, float height, float depth, Swatch swatch) => kit.Box(new Vector3(0f, y, -depth * 0.5f), new Vector3(reach * 2f, height, depth), swatch);
            if (!foundation)
            {
                if (tier == BuildTier.Wood) Beam(-0.12f, 0.15f, 0.06f, Swatch.WoodDark);
                else if (tier == BuildTier.Stone) Beam(-0.124f, 0.14f, 0.06f, Swatch.StoneBlockDark);
                else Beam(-0.114f, 0.12f, 0.05f, Swatch.MetalPlate);
            }
            else if (tier == BuildTier.Wood)
            {
                Beam(-0.165f, 0.22f, 0.07f, Swatch.WoodDark);
                Beam(-0.445f, 0.26f, 0.07f, Swatch.BarkDark);
            }
            else if (tier == BuildTier.Stone) DiagonalBlocks(kit, random, reach);
            else DiagonalPlates(kit, random, reach);
            kit.matrix = Matrix4x4.identity;
        }

        static void DiagonalBlocks(MeshKit kit, System.Random random, float reach)
        {
            const float bottom = -BuildingSystem.foundationThickness;
            const float rowHeight = (-0.02f - bottom) * 0.5f;
            for (int row = 0; row < 2; row++)
            {
                float cursor = -reach - row * 0.3f;
                while (cursor < reach - 0.02f)
                {
                    float length = Range(random, 0.5f, 0.9f);
                    float start = Mathf.Max(cursor, -reach);
                    float end = Mathf.Min(cursor + length, reach);
                    cursor += length;
                    if (end - start < 0.12f) continue;
                    float depth = Range(random, 0.06f, 0.09f);
                    kit.Box(new Vector3((start + end) * 0.5f, bottom + rowHeight * (row + 0.5f) - 0.004f, -depth * 0.5f), new Vector3(end - start - 0.045f, rowHeight - 0.045f, depth), Pick(random, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlockDark, Swatch.RockMid));
                }
            }
        }

        static void DiagonalPlates(MeshKit kit, System.Random random, float reach)
        {
            const int count = 3;
            float width = reach * 2f / count;
            const float height = BuildingSystem.foundationThickness - 0.03f;
            for (int i = 0; i < count; i++)
            {
                var center = new Vector3(-reach + width * (i + 0.5f), -0.03f - height * 0.5f, -0.028f);
                kit.Box(center, new Vector3(width - 0.04f, height - 0.04f, 0.04f), Pick(random, Swatch.MetalPlate, Swatch.MetalPlate, Swatch.MetalLight));
                for (int corner = 0; corner < 4; corner++)
                {
                    var offset = new Vector3((corner % 2 == 0 ? -1f : 1f) * (width * 0.5f - 0.13f), (corner < 2 ? -1f : 1f) * (height * 0.5f - 0.08f), 0.018f);
                    kit.Box(center + offset, new Vector3(0.045f, 0.045f, 0.02f), Swatch.MetalPlateDark);
                }
            }
        }

        static float SlopeHeight(float z) => (z + BuildingSystem.halfCell) * BuildingSystem.halfRise / BuildingSystem.cellSize;

        static Plane BelowSlope(float depth) => new Plane(slope * Vector3.up, slopeMiddle - slope * Vector3.up * depth);

        static void SlopeBox(MeshKit kit, Vector3 center, Vector3 size, Swatch swatch) => kit.Box(slopeMiddle + slope * center, slope, size, swatch);

        static float DeckDepth(BuildTier tier) => tier == BuildTier.Wood ? 0.0585f : tier == BuildTier.Stone ? 0.0745f : 0.0605f;

        static MeshKit RampKit(BuildTier tier)
        {
            var random = new System.Random(1601 + (int)tier * 13);
            var kit = new MeshKit();
            float half = BuildingSystem.halfCell;
            Extrude(kit, new[] { new Vector3(-rampPlinth, -rampDepth, -rampPlinth), new Vector3(-rampPlinth, SlopeHeight(-rampPlinth) - 0.06f, -rampPlinth), new Vector3(-rampPlinth, SlopeHeight(rampPlinth) - 0.06f, rampPlinth), new Vector3(-rampPlinth, -rampDepth, rampPlinth) }, Vector3.right * (rampPlinth * 2f), CoreOf(tier));
            var front = new Plane(Vector3.back, new Vector3(0f, 0f, -half + 0.003f));
            Plane Lip(int step) => new Plane(Vector3.down, new Vector3(0f, rampLip + step * 0.0046f, 0f));
            kit.Merge(BuildingCutter.Cut(source => RampDeck(source, random, tier), front, new Plane(Vector3.forward, new Vector3(0f, 0f, half)), Lip(0)));
            kit.Merge(BuildingCutter.Cut(source => RampBands(source, tier), front, new Plane(Vector3.forward, new Vector3(0f, 0f, rampSide - 0.009f)), Lip(1)));
            kit.Merge(BuildingCutter.Cut(source => RampSides(source, random, tier), 0.0046f, front, BelowSlope(DeckDepth(tier) + 0.1f), Lip(2)));
            kit.Merge(BuildingCutter.Cut(source => RampBack(source, random, tier), 0.0046f, Lip(3)));
            RampPosts(kit, tier);
            RampUnder(kit, random, tier);
            return kit;
        }

        static void RampDeck(MeshKit kit, System.Random random, BuildTier tier)
        {
            float width = rampEdge * 2f;
            switch (tier)
            {
                case BuildTier.Stone:
                    const int rows = 5;
                    const int columns = 4;
                    float row = slopeLength / rows;
                    float column = width / columns;
                    for (int z = 0; z < rows; z++)
                    {
                        for (int x = 0; x < columns; x++)
                        {
                            float shift = z % 2 == 0 ? 0f : column * 0.5f;
                            float left = Mathf.Max(-width * 0.5f, -width * 0.5f + column * x - shift);
                            float right = x == columns - 1 ? width * 0.5f : -width * 0.5f + column * (x + 1) - shift;
                            if (x > 0) left += 0.022f;
                            if (x < columns - 1) right -= 0.022f;
                            SlopeBox(kit, new Vector3((left + right) * 0.5f, -0.034f + Range(random, -0.005f, 0f), -slopeLength * 0.5f + row * (z + 0.5f)), new Vector3(right - left, 0.068f, row - 0.04f), Pick(random, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlockDark, Swatch.RockLight));
                        }
                    }
                    break;
                case BuildTier.Metal:
                    for (int x = 0; x < 2; x++)
                    {
                        for (int z = 0; z < 2; z++)
                        {
                            var center = new Vector3((x - 0.5f) * width * 0.5f, -0.03f, (z - 0.5f) * slopeLength * 0.5f);
                            SlopeBox(kit, center + new Vector3((x - 0.5f) * 0.02f, 0f, 0f), new Vector3(width * 0.5f - 0.02f, 0.06f, slopeLength * 0.5f - 0.03f), Pick(random, Swatch.MetalPlate, Swatch.MetalPlate, Swatch.MetalLight));
                            for (int strip = 0; strip < 6; strip++) SlopeBox(kit, center + new Vector3(0f, 0.036f, (strip - 2.5f) * 0.27f), new Vector3(1.12f, 0.022f, 0.045f), Swatch.MetalPlateDark);
                            for (int corner = 0; corner < 4; corner++) SlopeBox(kit, center + new Vector3((corner % 2 == 0 ? -1f : 1f) * 0.67f, 0.034f, (corner < 2 ? -1f : 1f) * 0.74f), new Vector3(0.05f, 0.02f, 0.05f), Swatch.MetalPlateDark);
                            if (random.NextDouble() < 0.6) SlopeBox(kit, center + new Vector3(Range(random, -0.4f, 0.4f), 0.0145f, Range(random, -0.4f, 0.4f)), new Vector3(Range(random, 0.2f, 0.5f), 0.04f, Range(random, 0.15f, 0.4f)), Swatch.Rust);
                        }
                    }
                    break;
                default:
                    const int count = 11;
                    float board = slopeLength / count;
                    for (int i = 0; i < count; i++)
                    {
                        float z = -slopeLength * 0.5f + board * (i + 0.5f);
                        SlopeBox(kit, new Vector3(0f, -0.029f + Range(random, -0.005f, 0f), z), new Vector3(width - Range(random, 0.012f, 0.018f), 0.052f, board - 0.026f), Pick(random, Swatch.PlankLight, Swatch.PlankLight, Swatch.WoodLight));
                        if (i % 2 == 1) SlopeBox(kit, new Vector3(0f, 0.009f, z), new Vector3(2.3f, 0.034f, 0.06f), Swatch.WoodDark);
                    }
                    break;
            }
        }

        static void RampBands(MeshKit kit, BuildTier tier)
        {
            Swatch trim = TrimOf(tier);
            const float thick = 0.07f;
            float tall = tier == BuildTier.Stone ? 0.12f : 0.17f;
            for (int side = -1; side <= 1; side += 2)
            {
                SlopeBox(kit, new Vector3(side * (rampEdge - thick * 0.5f), -DeckDepth(tier) - tall * 0.5f, 0f), new Vector3(thick, tall, slopeLength + 0.4f), trim);
                if (tier != BuildTier.Stone) kit.Box(new Vector3(side * (rampSide - 0.004f - thick * 0.5f), 0.04f, 0.35f), new Vector3(thick, 0.16f, BuildingSystem.cellSize - 0.72f), trim);
            }
        }

        static void RampSides(MeshKit kit, System.Random random, BuildTier tier)
        {
            float back = rampSide - 0.02f;
            float length = back + BuildingSystem.halfCell;
            for (int side = -1; side <= 1; side += 2)
            {
                float SideX(float depth) => side * (rampSide - depth * 0.5f);
                if (tier == BuildTier.Wood)
                {
                    const int planks = 9;
                    float width = length / planks;
                    for (int i = 0; i < planks; i++) kit.Box(new Vector3(side * (rampSide - 0.042f), 0.72f, -BuildingSystem.halfCell + width * (i + 0.5f)), new Vector3(0.05f + Range(random, -0.006f, 0.006f), 1.6f, width - 0.028f), Pick(random, Swatch.PlankLight, Swatch.PlankLight, Swatch.WoodLight));
                    continue;
                }
                if (tier == BuildTier.Metal)
                {
                    for (int i = 0; i < 2; i++) kit.Box(new Vector3(side * (rampSide - 0.045f), 0.72f, -BuildingSystem.halfCell + length * (i + 0.5f) * 0.5f), new Vector3(0.05f, 1.6f, length * 0.5f - 0.03f), Pick(random, Swatch.MetalPlate, Swatch.MetalLight));
                    kit.Box(new Vector3(side * (rampSide - 0.03f), 0.72f, 0.02f), new Vector3(0.05f, 1.6f, 0.11f), Swatch.MetalPlateDark);
                    continue;
                }
                const int courses = 4;
                float height = (BuildingSystem.halfRise + rampDepth) / courses;
                for (int row = 0; row < courses; row++)
                {
                    float cursor = back;
                    while (cursor > -BuildingSystem.halfCell + 0.05f)
                    {
                        float block = Range(random, 0.5f, 0.9f);
                        float start = Mathf.Max(cursor - block, -BuildingSystem.halfCell);
                        float depth = Range(random, 0.06f, 0.085f);
                        kit.Box(new Vector3(SideX(depth) - side * Range(random, 0f, 0.012f), -rampDepth + height * (row + 0.5f), (start + cursor) * 0.5f), new Vector3(depth, height - 0.04f, cursor - start - 0.04f), Pick(random, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlockDark, Swatch.RockMid));
                        cursor = start;
                    }
                }
            }
        }

        static void RampBack(MeshKit kit, System.Random random, BuildTier tier)
        {
            const float bottom = -0.02f;
            const float top = BuildingSystem.halfRise - 0.07f;
            float width = rampSide * 2f;
            Swatch trim = TrimOf(tier);
            switch (tier)
            {
                case BuildTier.Stone:
                    const int courses = 4;
                    float height = (top - bottom) / courses;
                    for (int row = 0; row < courses; row++)
                    {
                        float cursor = -rampSide - (row % 2 == 1 ? 0.3f : 0f);
                        while (cursor < rampSide - 0.02f)
                        {
                            float block = Range(random, 0.5f, 0.9f);
                            float start = Mathf.Max(cursor, -rampSide);
                            float end = Mathf.Min(cursor + block, rampSide);
                            cursor += block;
                            if (end - start < 0.12f) continue;
                            float depth = Range(random, 0.06f, 0.09f);
                            kit.Box(new Vector3((start + end) * 0.5f, bottom + height * (row + 0.5f), rampSide - depth * 0.5f - 0.004f), new Vector3(end - start - 0.045f, height - 0.045f, depth), Pick(random, Swatch.StoneBlock, Swatch.StoneBlock, Swatch.StoneBlockDark, Swatch.RockMid));
                        }
                    }
                    kit.Box(new Vector3(0f, top + 0.005f, BuildingSystem.halfCell - 0.0455f), new Vector3(width - 0.004f, 0.07f, 0.1f), trim);
                    return;
                case BuildTier.Metal:
                    for (int i = 0; i < 2; i++) kit.Box(new Vector3((i - 0.5f) * width * 0.5f, (top + bottom) * 0.5f, rampSide - 0.05f), new Vector3(width * 0.5f - 0.03f, top - bottom - 0.02f, 0.05f), Pick(random, Swatch.MetalPlate, Swatch.MetalLight));
                    break;
                default:
                    const int planks = 9;
                    float plank = width / planks;
                    for (int i = 0; i < planks; i++) kit.Box(new Vector3(-rampSide + plank * (i + 0.5f), (top + bottom) * 0.5f, rampSide - 0.045f + Range(random, -0.004f, 0.004f)), new Vector3(plank - 0.03f, top - bottom - 0.02f, 0.05f), Pick(random, Swatch.PlankLight, Swatch.PlankLight, Swatch.WoodLight));
                    break;
            }
            kit.Box(new Vector3(0f, bottom + 0.06f, rampSide - 0.04f), new Vector3(width - 0.012f, 0.15f, 0.072f), trim);
            kit.Box(new Vector3(0f, top - 0.075f, BuildingSystem.halfCell - 0.0455f), new Vector3(width - 0.004f, 0.15f, 0.1f), trim);
        }

        static void RampPosts(MeshKit kit, BuildTier tier)
        {
            const float bottom = -0.03f;
            float top = tier == BuildTier.Stone ? 1.52f : 1.42f;
            float back = BuildingSystem.halfCell + 0.0035f;
            float front = rampSide - 0.08f;
            for (int side = -1; side <= 1; side += 2) kit.Box(new Vector3(side * (rampSide - 0.052f), (top + bottom) * 0.5f, (front + back) * 0.5f), new Vector3(0.11f, top - bottom, back - front), TrimOf(tier));
        }

        static void RampUnder(MeshKit kit, System.Random random, BuildTier tier)
        {
            const float reach = rampPlinth - 0.012f;
            int boards = tier == BuildTier.Wood ? 9 : tier == BuildTier.Stone ? 4 : 2;
            const float width = reach * 2f;
            float step = width / boards;
            for (int i = 0; i < boards; i++)
            {
                Swatch swatch = tier == BuildTier.Wood ? Pick(random, Swatch.PlankLight, Swatch.WoodLight) : tier == BuildTier.Stone ? Pick(random, Swatch.StoneBlock, Swatch.StoneBlockDark) : Swatch.MetalPlate;
                kit.Box(new Vector3(0f, -rampDepth + 0.006f, -reach + step * (i + 0.5f)), new Vector3(width, 0.024f, step - 0.022f), swatch);
            }
            if (tier == BuildTier.Stone) return;
            for (int i = -1; i <= 1; i++) kit.Box(new Vector3(i, -rampDepth - 0.03f, 0f), new Vector3(0.12f, 0.072f, width - 0.06f), tier == BuildTier.Wood ? Swatch.WoodDark : Swatch.MetalPlateDark);
        }
    }
}
