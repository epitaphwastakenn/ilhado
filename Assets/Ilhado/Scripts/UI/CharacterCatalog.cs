using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    public sealed class CatalogTab
    {
        public string title;
        public Trait main;
        public Trait[] colors = new Trait[0];
        public Trait extra = none;
        public PortraitFrame thumb;
        public PortraitFrame focus;
        public bool tall;
        public bool posed;
        public bool bare;
        public bool isCosmetic;
        public bool shortLegs;
        public int columns;
        public Trait[] hidden = new Trait[0];

        public const Trait none = (Trait)255;

        public bool hasExtra => extra != none;
    }

    public sealed class CatalogSection
    {
        public string title;
        public PortraitFrame icon;
        public bool isCosmetic;
        public CatalogTab[] tabs;
    }

    [NoAutoStaticsCleanup]
    public static partial class CharacterCatalog
    {
        public static readonly PortraitFrame wholeBody = new PortraitFrame(20f, 4f, 0f, 0.95f, 2.2f);
        static readonly PortraitFrame wholeHead = new PortraitFrame(18f, 3f, 0f, 1.6f, 0.95f);
        public static readonly PortraitFrame closeFace = new PortraitFrame(12f, 2f, 0f, 1.585f, 0.72f);

        public static readonly CatalogSection[] sections = Create();

        const int noBrows = 13;

        static readonly int[] ownColorPaints = { 4, 6, 8, 13, 15, 16 };

        static PortraitFrame Shot(float yaw, float height, float span, float side = 0f, float pitch = 3f, float depth = 0f) => new PortraitFrame(yaw, pitch, side, height, span, depth);

        static CatalogTab Tab(string title, Trait main, PortraitFrame thumb, PortraitFrame focus, params Trait[] colors) => new CatalogTab { title = title, main = main, thumb = thumb, focus = focus, colors = colors };

        static CatalogTab Bare(CatalogTab tab)
        {
            tab.bare = true;
            return tab;
        }

        static CatalogTab Without(CatalogTab tab, params Trait[] hidden)
        {
            tab.hidden = hidden;
            return tab;
        }

        public static CharacterProfile Clear(CatalogTab tab, CharacterProfile profile)
        {
            const byte shaved = 6;
            const byte shortHair = 1;
            for (int i = 0; i < tab.hidden.Length; i++) profile[tab.hidden[i]] = tab.hidden[i] == Trait.Hair ? shaved : (byte)0;
            if (tab.main == Trait.Streaks && (profile[Trait.Hair] == 0 || profile[Trait.Hair] == shaved)) profile[Trait.Hair] = shortHair;
            if (!tab.posed) profile[Trait.Pose] = 0;
            ClearCosmetics(tab, ref profile);
            return profile;
        }

        public static string Missing(Trait color, CatalogTab tab, in CharacterProfile profile)
        {
            if (IsClothColor(color)) return profile[tab.main] == 0 ? "Escolha uma peça para usar a cor" : null;
            switch (color)
            {
                case Trait.StreakColor:
                    if (profile[Trait.Hair] == 0 || profile[Trait.Hair] == 6) return "Nesse corte as mechas não aparecem";
                    if (profile[Trait.Streaks] == 9) return "O arco-íris já tem as próprias cores";
                    return profile[Trait.Streaks] == 0 ? "Escolha um tipo de mecha para usar a cor" : null;
                case Trait.HairColor:
                    return null;
                case Trait.BeardColor:
                    return profile[Trait.Beard] == 0 ? "Escolha uma barba para usar a cor" : null;
                case Trait.BrowColor:
                    return profile[Trait.Brows] == noBrows ? "Escolha uma sobrancelha para usar a cor" : null;
                case Trait.PaintColor:
                    if (profile[Trait.FacePaint] == 0) return "Escolha uma pintura para usar a cor";
                    return System.Array.IndexOf(ownColorPaints, profile[Trait.FacePaint]) >= 0 ? "Esta pintura já tem as próprias cores" : null;
                case Trait.InkColor:
                    return profile[tab.main] == 0 ? "Escolha uma tatuagem para usar a tinta" : null;
                case Trait.SocksColor:
                    return profile[Trait.Socks] == 0 ? "Escolha uma meia para usar a cor" : null;
                case Trait.Metal:
                    if (profile[tab.main] == 0) return "Escolha um acessório para usar o metal";
                    return CharacterLibrary.Uses(GroupOf(tab.main), profile[tab.main], CharacterLook.jewel, CharacterLook.jewelShade) ? null : "Este acessório não tem partes de metal";
                default:
                    return null;
            }
        }

        static CharacterPartGroup GroupOf(Trait trait)
        {
            switch (trait)
            {
                case Trait.Earrings: return CharacterPartGroup.Earrings;
                case Trait.Piercing: return CharacterPartGroup.Piercing;
                case Trait.FaceGear: return CharacterPartGroup.FaceGear;
                case Trait.Necklace: return CharacterPartGroup.Necklace;
                case Trait.WristRight: return CharacterPartGroup.WristRight;
                case Trait.WristLeft: return CharacterPartGroup.WristLeft;
                default: return CharacterPartGroup.Ring;
            }
        }

        static CatalogSection[] Create()
        {
            CatalogTab silhouette = Bare(Tab("Silhueta", Trait.Silhouette, Shot(20f, 0.965f, 2.02f), wholeBody));
            silhouette.tall = true;
            silhouette.columns = 3;
            CatalogTab build = Tab("Tipo", Trait.Body, Shot(22f, 0.985f, 2.12f), wholeBody);
            build.tall = true;
            build.extra = Trait.Height;
            build.bare = true;
            CatalogTab manner = Tab("Pose parado", Trait.Pose, Shot(20f, 0.985f, 2.2f), wholeBody);
            manner.tall = true;
            manner.posed = true;
            manner.extra = Trait.Voice;
            return new[]
            {
                new CatalogSection
                {
                    title = "Corpo",
                    icon = Shot(22f, 0.985f, 2.05f),
                    tabs = new[]
                    {
                        silhouette,
                        build,
                        Bare(Tab("Pele", Trait.Skin, wholeHead, wholeBody)),
                        Without(Bare(Tab("Pelos", Trait.BodyHair, Shot(14f, 1.1f, 0.92f), Shot(14f, 1.08f, 1.25f))), Trait.Beard, Trait.Top, Trait.TattooChest)
                    }
                },
                new CatalogSection
                {
                    title = "Rosto",
                    icon = Shot(16f, 1.6f, 0.64f),
                    tabs = new[]
                    {
                        Without(Tab("Formato", Trait.FaceShape, Shot(16f, 1.605f, 0.72f), wholeHead), Trait.Beard, Trait.FacePaint),
                        Without(Tab("Nariz", Trait.Nose, Shot(74f, 1.555f, 0.25f, -0.185f, 3f, 0.09f), closeFace), Trait.Beard, Trait.FacePaint, Trait.FaceGear),
                        Without(Tab("Boca", Trait.Mouth, Shot(10f, 1.485f, 0.27f, -0.03f), closeFace, Trait.Lips), Trait.Beard, Trait.FacePaint),
                        Without(Tab("Orelhas", Trait.Ears, Shot(52f, 1.59f, 0.42f, 0.13f, 3f, 0.18f), Shot(48f, 1.6f, 0.8f)), Trait.Hair, Trait.Earrings),
                        Without(Tab("Bochechas", Trait.Blush, Shot(8f, 1.55f, 0.5f), closeFace), Trait.Beard, Trait.FacePaint),
                        Without(Tab("Sardas", Trait.Freckles, Shot(8f, 1.56f, 0.44f), closeFace), Trait.Beard, Trait.FacePaint)
                    }
                },
                new CatalogSection
                {
                    title = "Olhos",
                    icon = Shot(6f, 1.615f, 0.36f),
                    tabs = new[]
                    {
                        Without(Tab("Olhos", Trait.Eyes, Shot(5f, 1.618f, 0.33f), closeFace, Trait.EyeColor, Trait.EyeColorLeft), Trait.FaceGear),
                        Without(Tab("Sobrancelhas", Trait.Brows, Shot(5f, 1.655f, 0.35f), closeFace, Trait.BrowColor), Trait.Hair, Trait.FaceGear, Trait.FacePaint),
                        Without(Tab("Maquiagem", Trait.EyeMakeup, Shot(5f, 1.62f, 0.33f), closeFace), Trait.FaceGear, Trait.FacePaint)
                    }
                },
                new CatalogSection
                {
                    title = "Cabelo",
                    icon = Shot(150f, 1.62f, 0.8f),
                    tabs = new[]
                    {
                        Tab("Corte", Trait.Hair, Shot(26f, 1.63f, 0.82f), Shot(26f, 1.62f, 1.05f), Trait.HairColor),
                        Tab("Mechas", Trait.Streaks, Shot(34f, 1.63f, 0.82f), Shot(34f, 1.62f, 1.05f), Trait.StreakColor, Trait.HairColor)
                    }
                },
                new CatalogSection
                {
                    title = "Barba",
                    icon = Shot(14f, 1.475f, 0.42f),
                    tabs = new[] { Tab("Barba", Trait.Beard, Shot(18f, 1.49f, 0.6f), Shot(18f, 1.5f, 0.85f), Trait.BeardColor) }
                },
                new CatalogSection
                {
                    title = "Marcas e pintura",
                    icon = Shot(-22f, 1.58f, 0.6f),
                    tabs = new[]
                    {
                        Without(Tab("Pintura", Trait.FacePaint, Shot(6f, 1.585f, 0.6f), closeFace, Trait.PaintColor), Trait.Beard, Trait.FaceGear),
                        Without(Tab("Cicatrizes", Trait.Scar, Shot(10f, 1.585f, 0.52f), closeFace), Trait.Beard, Trait.FacePaint, Trait.Freckles),
                        Without(Tab("Marcas", Trait.Mark, Shot(10f, 1.575f, 0.56f), closeFace), Trait.Beard, Trait.FacePaint)
                    }
                },
                new CatalogSection
                {
                    title = "Tatuagens",
                    icon = Shot(-66f, 1.1f, 0.66f, -0.12f),
                    tabs = new[]
                    {
                        Without(Bare(Tab("Braço direito", Trait.TattooArmRight, Shot(-68f, 1.06f, 0.7f, -0.1f), Shot(-60f, 1.08f, 1.1f, -0.06f), Trait.InkColor)), Trait.BodyHair, Trait.Beard),
                        Without(Bare(Tab("Braço esquerdo", Trait.TattooArmLeft, Shot(68f, 1.06f, 0.7f, 0.1f), Shot(60f, 1.08f, 1.1f, 0.06f), Trait.InkColor)), Trait.BodyHair, Trait.Beard),
                        Without(Bare(Tab("Peito", Trait.TattooChest, Shot(0f, 1.2f, 0.56f), Shot(0f, 1.18f, 0.95f), Trait.InkColor)), Trait.BodyHair, Trait.Beard, Trait.Top, Trait.Necklace),
                        Without(Bare(Tab("Costas", Trait.TattooBack, Shot(180f, 1.13f, 0.62f), Shot(180f, 1.12f, 1.05f), Trait.InkColor)), Trait.BodyHair, Trait.Hair, Trait.Top)
                    }
                },
                new CatalogSection
                {
                    title = "Roupa íntima",
                    icon = Shot(18f, 0.83f, 0.56f),
                    tabs = new[]
                    {
                        Bare(Tab("Peça", Trait.Underwear, Shot(20f, 0.74f, 0.78f), Shot(20f, 0.72f, 1.3f), Trait.UnderwearColor, Trait.PatternColor)),
                        Bare(Tab("Estampa", Trait.UnderwearPattern, Shot(16f, 0.83f, 0.42f), Shot(16f, 0.8f, 1f), Trait.UnderwearColor, Trait.PatternColor)),
                        Without(Bare(Tab("Parte de cima", Trait.Top, Shot(16f, 1.13f, 0.74f), Shot(16f, 1.08f, 1.15f), Trait.UnderwearColor, Trait.PatternColor)), Trait.Beard, Trait.Necklace),
                        Bare(Tab("Meias", Trait.Socks, Shot(28f, 0.25f, 0.68f), Shot(28f, 0.3f, 1f), Trait.SocksColor))
                    }
                },
                new CatalogSection
                {
                    title = "Acessórios",
                    icon = Shot(4f, 1.32f, 0.62f),
                    tabs = new[]
                    {
                        Without(Tab("Brincos", Trait.Earrings, Shot(-62f, 1.528f, 0.2f, -0.12f, 3f, 0.22f), Shot(-46f, 1.56f, 0.7f), Trait.Metal), Trait.Hair, Trait.Beard),
                        Without(Tab("Piercing", Trait.Piercing, Shot(-26f, 1.565f, 0.36f), closeFace, Trait.Metal), Trait.Beard, Trait.FacePaint, Trait.FaceGear),
                        Without(Tab("No rosto", Trait.FaceGear, Shot(8f, 1.615f, 0.64f), wholeHead, Trait.Metal), Trait.Beard, Trait.FacePaint),
                        Without(Bare(Tab("Colar", Trait.Necklace, Shot(4f, 1.27f, 0.4f), Shot(4f, 1.25f, 0.8f), Trait.Metal)), Trait.Beard, Trait.Top, Trait.BodyHair, Trait.TattooChest),
                        Bare(Tab("Pulso direito", Trait.WristRight, Shot(-72f, 0.826f, 0.2f, -0.096f, 3f, 0.295f), Shot(-56f, 0.88f, 0.7f, -0.1f), Trait.Metal)),
                        Bare(Tab("Pulso esquerdo", Trait.WristLeft, Shot(72f, 0.826f, 0.2f, 0.096f, 3f, 0.295f), Shot(56f, 0.88f, 0.7f, 0.1f), Trait.Metal)),
                        Tab("Anel", Trait.Ring, Shot(-74f, 0.69f, 0.17f, -0.09f, 3f, 0.3f), Shot(-62f, 0.7f, 0.5f, -0.2f, 3f, 0.33f), Trait.Metal)
                    }
                },
                new CatalogSection
                {
                    title = "Jeito",
                    icon = Shot(30f, 1.25f, 1.2f),
                    tabs = new[] { manner }
                },
                CosmeticSection()
            };
        }
    }
}
