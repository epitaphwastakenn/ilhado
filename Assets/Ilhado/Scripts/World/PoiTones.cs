using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class PoiTones
    {
        static readonly (Swatch swatch, Swatch light, Swatch dark)[] ramps =
        {
            (Swatch.WoodLight, Swatch.PlankLight, Swatch.BarkLight),
            (Swatch.WoodDark, Swatch.BarkLight, Swatch.RootDark),
            (Swatch.PlankLight, Swatch.LogEnd, Swatch.LogLight),
            (Swatch.PlankDark, Swatch.LogLight, Swatch.BarkDark),
            (Swatch.LogLight, Swatch.PlankLight, Swatch.PlankDark),
            (Swatch.LogEnd, Swatch.PlasterCream, Swatch.PlankLight),
            (Swatch.BarkLight, Swatch.LogLight, Swatch.BarkDark),
            (Swatch.BarkDark, Swatch.BarkLight, Swatch.RootDark),
            (Swatch.DeadWood, Swatch.CharCanvas, Swatch.RoofShingleDark),
            (Swatch.Leather, Swatch.BarkLight, Swatch.CharLeatherDark),
            (Swatch.ClothBrown, Swatch.PlankDark, Swatch.CharLeatherDark),
            (Swatch.RootDark, Swatch.BarkDark, Swatch.CharLeatherDark),
            (Swatch.MetalLight, Swatch.MetalPlate, Swatch.MetalPlateDark),
            (Swatch.MetalPlate, Swatch.RockLight, Swatch.MetalLight),
            (Swatch.MetalPlateDark, Swatch.MetalLight, Swatch.MetalDark),
            (Swatch.MetalDark, Swatch.MetalPlateDark, Swatch.ClothBlack),
            (Swatch.ClothBlack, Swatch.MetalDark, Swatch.Black),
            (Swatch.Rubber, Swatch.MetalDark, Swatch.Black),
            (Swatch.Black, Swatch.ClothBlack, Swatch.Black),
            (Swatch.White, Swatch.White, Swatch.ClothWhite),
            (Swatch.ClothWhite, Swatch.White, Swatch.FloorTile),
            (Swatch.PlasterWhite, Swatch.White, Swatch.FloorTile),
            (Swatch.PlasterCream, Swatch.PlasterWhite, Swatch.Canvas),
            (Swatch.PlasterPink, Swatch.PlasterPeach, Swatch.BlossomPinkDark),
            (Swatch.PlasterSky, Swatch.Glass, Swatch.YetiSkin),
            (Swatch.PlasterMint, Swatch.ClothWhite, Swatch.ClothGreen),
            (Swatch.PlasterOchre, Swatch.PlasterCream, Swatch.Clay),
            (Swatch.PlasterPeach, Swatch.PlasterCream, Swatch.AdobeDark),
            (Swatch.Canvas, Swatch.Paper, Swatch.Rope),
            (Swatch.Paper, Swatch.White, Swatch.Canvas),
            (Swatch.FloorTile, Swatch.PlasterWhite, Swatch.StoneDust),
            (Swatch.Marble, Swatch.White, Swatch.FloorTile),
            (Swatch.StoneBlock, Swatch.Concrete, Swatch.RockMid),
            (Swatch.StoneBlockDark, Swatch.RockMid, Swatch.RockDark),
            (Swatch.Concrete, Swatch.FloorTile, Swatch.ConcreteDark),
            (Swatch.ConcreteDark, Swatch.StoneDust, Swatch.Basalt),
            (Swatch.RockLight, Swatch.FloorTile, Swatch.RockMid),
            (Swatch.RockMid, Swatch.RockLight, Swatch.RockDark),
            (Swatch.RockDark, Swatch.RockMid, Swatch.MetalDark),
            (Swatch.TundraRock, Swatch.RockMid, Swatch.SlateDark),
            (Swatch.Brick, Swatch.RedRock, Swatch.RoofTileDark),
            (Swatch.Clay, Swatch.Sandstone, Swatch.RedRockDark),
            (Swatch.Sandstone, Swatch.AdobeLight, Swatch.Clay),
            (Swatch.SandstoneDark, Swatch.Sandstone, Swatch.RedRockDark),
            (Swatch.AdobeLight, Swatch.PaleRock, Swatch.AdobeDark),
            (Swatch.AdobeDark, Swatch.AdobeLight, Swatch.PlankDark),
            (Swatch.Rust, Swatch.Clay, Swatch.DesertVarnish),
            (Swatch.Soil, Swatch.Mud, Swatch.RootDark),
            (Swatch.Red, Swatch.CharTongue, Swatch.ClothRed),
            (Swatch.ClothRed, Swatch.MushroomRed, Swatch.TimberRed),
            (Swatch.TimberRed, Swatch.ClothRed, Swatch.TimberRedDark),
            (Swatch.TimberRedDark, Swatch.TimberRed, Swatch.CharMouth),
            (Swatch.Velvet, Swatch.ClothRed, Swatch.CharMouth),
            (Swatch.ClothBlue, Swatch.Stained, Swatch.RoofBlue),
            (Swatch.ClothNavy, Swatch.RoofBlue, Swatch.CharLens),
            (Swatch.Denim, Swatch.Tarp, Swatch.ClothNavy),
            (Swatch.Tarp, Swatch.YetiSkin, Swatch.Denim),
            (Swatch.RoofBlue, Swatch.YetiSkin, Swatch.ClothNavy),
            (Swatch.ClothGreen, Swatch.PricklyPear, Swatch.PaintGreen),
            (Swatch.PaintGreen, Swatch.ClothGreen, Swatch.PineDark),
            (Swatch.ClothOlive, Swatch.TundraMoss, Swatch.Ichor),
            (Swatch.ClothKhaki, Swatch.Canvas, Swatch.DryBush),
            (Swatch.DryBush, Swatch.ClothKhaki, Swatch.Ichor),
            (Swatch.ClothYellow, Swatch.PlasterCream, Swatch.BlossomYellowDark),
            (Swatch.ClothOrange, Swatch.Fire, Swatch.BruteDark),
            (Swatch.ClothPink, Swatch.PlasterPink, Swatch.BlossomPinkDark),
            (Swatch.ClothGray, Swatch.StoneBlock, Swatch.StoneBlockDark),
            (Swatch.Gold, Swatch.Flash, Swatch.Brass),
            (Swatch.Brass, Swatch.Gold, Swatch.BrassDark),
            (Swatch.BrassDark, Swatch.Brass, Swatch.RootDark),
            (Swatch.Hay, Swatch.DuneLight, Swatch.HayDark),
            (Swatch.HayDark, Swatch.Hay, Swatch.BrassDark),
            (Swatch.Rope, Swatch.Canvas, Swatch.CharCanvas),
            (Swatch.Snow, Swatch.White, Swatch.SnowShadow),
            (Swatch.SnowShadow, Swatch.Snow, Swatch.YetiSkin),
            (Swatch.Ice, Swatch.GlacierIce, Swatch.IceDark),
            (Swatch.IceDark, Swatch.Ice, Swatch.YetiSkin),
            (Swatch.Glass, Swatch.White, Swatch.IceDark),
            (Swatch.RoofTile, Swatch.CrabRed, Swatch.RoofTileDark),
            (Swatch.RoofTileDark, Swatch.RoofTile, Swatch.RedRockDark),
            (Swatch.RoofRed, Swatch.RoofTile, Swatch.TimberRed),
            (Swatch.RoofSlate, Swatch.RockDark, Swatch.RoofSlateDark),
            (Swatch.RoofSlateDark, Swatch.RoofSlate, Swatch.CharLens),
            (Swatch.RoofShingle, Swatch.DeadWood, Swatch.RoofShingleDark),
            (Swatch.RoofShingleDark, Swatch.RoofShingle, Swatch.RootDark),
            (Swatch.RoofGreen, Swatch.PricklyPear, Swatch.PaintGreen),
            (Swatch.Asphalt, Swatch.WormDark, Swatch.MetalDark),
            (Swatch.Bone, Swatch.White, Swatch.MummyCloth),
            (Swatch.MummyCloth, Swatch.Bone, Swatch.Rope),
            (Swatch.LeafLight, Swatch.CropGreen, Swatch.LeafMid),
            (Swatch.LeafMid, Swatch.LeafLight, Swatch.LeafDark),
            (Swatch.LeafDark, Swatch.LeafMid, Swatch.PineDark),
            (Swatch.CropGreen, Swatch.BirchLeaf, Swatch.MossGreen),
            (Swatch.BushGreen, Swatch.FernGreen, Swatch.LeafDark),
            (Swatch.Cactus, Swatch.PricklyPear, Swatch.CactusDark)
        };

        static readonly Swatch[] lights = Table(true);
        static readonly Swatch[] darks = Table(false);

        public static Swatch Light(Swatch swatch) => lights[(int)swatch];

        public static Swatch Dark(Swatch swatch) => darks[(int)swatch];

        static Swatch[] Table(bool light)
        {
            var table = new Swatch[Palette.count];
            for (int i = 0; i < table.Length; i++) table[i] = (Swatch)i;
            foreach ((Swatch swatch, Swatch up, Swatch down) in ramps) table[(int)swatch] = light ? up : down;
            return table;
        }
    }
}
